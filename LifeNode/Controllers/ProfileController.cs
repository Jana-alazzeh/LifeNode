using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;

namespace LifeNode.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ProfileController(UserManager<ApplicationUser> userManager, AppDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _userManager = userManager;
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: /Profile/Index
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var viewModel = new ProfileViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                BloodType = user.BloodType
            };

            // التحقق إذا كان المستخدم طبيبًا وجلب معلوماته الإضافية
            if (await _userManager.IsInRoleAsync(user, "Doctor"))
            {
                viewModel.IsDoctor = true;
                var doctorProfile = await _context.DoctorProfiles.FirstOrDefaultAsync(dp => dp.UserId == user.Id);
                if (doctorProfile != null)
                {
                    viewModel.Specialty = doctorProfile.Specialty;
                    viewModel.YearsOfExperience = doctorProfile.YearsOfExperience;
                    viewModel.Bio = doctorProfile.Bio;
                    viewModel.ProfilePictureUrl = doctorProfile.ProfilePictureUrl;
                }
            }

            return View(viewModel);
        }

        // POST: /Profile/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // تحديث البيانات الأساسية
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.BloodType = model.BloodType; // يمكن للمستخدم تحديث فصيلة دمه

            // تحديث بيانات الطبيب إذا كان طبيبًا
            if (model.IsDoctor)
            {
                var doctorProfile = await _context.DoctorProfiles.FirstOrDefaultAsync(dp => dp.UserId == user.Id);
                if (doctorProfile != null)
                {
                    doctorProfile.Specialty = model.Specialty;
                    doctorProfile.YearsOfExperience = model.YearsOfExperience ?? doctorProfile.YearsOfExperience;
                    doctorProfile.Bio = model.Bio;

                    // معالجة رفع صورة البروفايل
                    if (model.ProfilePictureFile != null)
                    {
                        string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads/avatars");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfilePictureFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.ProfilePictureFile.CopyToAsync(fileStream);
                        }
                        doctorProfile.ProfilePictureUrl = uniqueFileName; // نحفظ فقط اسم الملف
                    }
                }
            }

            var result = await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Your profile has been updated successfully.";
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
