using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models;

namespace LifeNode.Controllers
{
    [Authorize(Roles = "Admin")] // حماية الصفحة: للأدمن فقط
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

       
       
        public async Task<IActionResult> PendingDoctors()
        {
            // جلب كل المستخدمين الذين يحملون دور "Doctor" (بدون فلترة IsApproved)
            var allDoctors = await _userManager.GetUsersInRoleAsync("Doctor");
            return View(allDoctors.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> ToggleApproval(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // عكس الحالة الحالية: إذا True تصبح False والعكس
                user.IsApproved = !user.IsApproved;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction(nameof(PendingDoctors));
        }
        // كود الموافقة على الطبيب
        [HttpPost]
        public async Task<IActionResult> ApproveDoctor(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return NotFound();

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsApproved = true;
                var updateResult = await _userManager.UpdateAsync(user);

                // التأكد من نجاح التحديث قبل الانتقال
                if (!updateResult.Succeeded)
                {
                    ModelState.AddModelError("", "حدث خطأ أثناء تفعيل الحساب.");
                }
            }
            return RedirectToAction(nameof(PendingDoctors));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dashboard()
        {
            // 1. جلب عدد المستخدمين الكلي من UserManager
            ViewBag.TotalUsersCount = _userManager.Users.Count();

            // 2. جلب عدد الأطباء بانتظار التفعيل
            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            ViewBag.PendingDoctorsCount = doctors.Count(u => !u.IsApproved);

            // 3. جلب أعداد الطلبات والمعدات من الـ Context
            ViewBag.BloodRequestsCount = _context.BloodRequests.Count();
            ViewBag.MedicalEquipmentCount = _context.MedicalDevices.Count();
          

            return View();
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisteredUsers()
        {
            // جلب كل المستخدمين
            var users = await _userManager.Users.ToListAsync();

            var userListWithRoles = new List<UserWithRoleViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userListWithRoles.Add(new UserWithRoleViewModel
                {
                    User = user,
                    Role = roles.FirstOrDefault() ?? "No Role"
                });
            }

            // هذا السطر هو الذي يفتح صفحة RegisteredUsers.cshtml ويرسل لها الموديل
            return View(userListWithRoles);
        }



        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MigrateDoctorsData()
        {
            // 1. جلب كل المستخدمين الذين هم في دور "Doctor" وموافق عليهم
            var oldDoctors = await _userManager.GetUsersInRoleAsync("Doctor");
            oldDoctors = oldDoctors.Where(u => u.IsApproved).ToList(); // أزلنا شرط التخصص من هنا

            int newProfilesCreated = 0;

            foreach (var doctorUser in oldDoctors)
            {
                var existingProfile = await _context.DoctorProfiles.FirstOrDefaultAsync(dp => dp.UserId == doctorUser.Id);

                if (existingProfile == null)
                {
                    // ▼▼▼ هذا هو التعديل المهم ▼▼▼
                    // إذا كان التخصص فارغًا، نضع قيمة افتراضية
                    string specialty = !string.IsNullOrEmpty(doctorUser.Specialty) ? doctorUser.Specialty : "General Practice";

                    var newProfile = new DoctorProfile
                    {
                        UserId = doctorUser.Id,
                        Specialty = specialty, // استخدام المتغير الجديد
                        Bio = "Experienced medical professional dedicated to patient care.",
                        YearsOfExperience = 5,
                        ProfilePictureUrl = null
                    };

                    _context.DoctorProfiles.Add(newProfile);
                    newProfilesCreated++;
                }
            }

            if (newProfilesCreated > 0)
            {
                await _context.SaveChangesAsync();
            }

            TempData["MigrationResult"] = $"{newProfilesCreated} new doctor profiles were created. {oldDoctors.Count - newProfilesCreated} doctors already had a profile.";

            return RedirectToAction("Index", "Home");
        }


    }
}