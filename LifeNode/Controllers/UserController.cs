using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LifeNode.Models;

namespace LifeNode.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;


        public UserController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment webHostEnvironment)

        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                string? certificateFileName = null;

                // منطق رفع الملف إذا كان المستخدم "دكتور"
                if (model.Role == "Doctor" && model.MedicalCertificate != null)
                {
                    // تحديد مسار المجلد (wwwroot/uploads)
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                    // إنشاء المجلد إذا لم يكن موجوداً
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    // توليد اسم فريد للملف لمنع التكرار
                    certificateFileName = Guid.NewGuid().ToString() + "_" + model.MedicalCertificate.FileName;
                    string filePath = Path.Combine(uploadsFolder, certificateFileName);

                    // حفظ الملف فعلياً على السيرفر
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.MedicalCertificate.CopyToAsync(fileStream);
                    }
                }

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    BloodType = model.BloodType,
                    Specialty = model.Specialty,
                    // هنا نخزن "اسم الملف" المرفوع بدلاً من مجرد نص الرخصة
                    MedicalLicense = certificateFileName ?? model.License,
                    IsApproved = model.Role == "Doctor" ? false : true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.Role);

                    if (user.IsApproved)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        TempData["Message"] = "Registration successful! Please wait for admin approval.";
                        return RedirectToAction("Login");
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }


        [HttpGet]
        public IActionResult Login()
        {
            // إذا كان المستخدم مسجل دخوله أصلاً، نرسله للرئيسية
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

      [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // البحث عن المستخدم باستخدام البريد الإلكتروني
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    // 1. التحقق إذا كان الحساب "دكتور" وهل تمت الموافقة عليه (IsApproved)
                    var isDoctor = await _userManager.IsInRoleAsync(user, "Doctor");

                    if (isDoctor && !user.IsApproved)
                    {
                        // هذه الرسالة لن تظهر إلا إذا أضفتِ asp-validation-summary في الـ View
                        ModelState.AddModelError("", "عذراً، حسابك كطبيب لا يزال قيد المراجعة. لن تتمكن من الدخول حتى يتم التأكد من الشهادة الطبية المرفوعة من قبل الإدارة.");
                        return View(model);
                    }

                    // 2. محاولة تسجيل الدخول إذا كان مفعلاً أو ليس دكتوراً
                    var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                // رسالة الخطأ العامة في حال فشل تسجيل الدخول
                ModelState.AddModelError("", "خطأ في البريد الإلكتروني أو كلمة المرور.");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // حماية إضافية لمشروعك
        public async Task<IActionResult> Logout()
        {
            // مسح جلسة المستخدم (Sign-out)
            await _signInManager.SignOutAsync();

            // التوجه لصفحة اللوجن أو الرئيسية بعد الخروج
            return RedirectToAction("Login", "User");
        }

    }

}