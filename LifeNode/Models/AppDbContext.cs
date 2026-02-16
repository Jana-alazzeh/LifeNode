using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models;

namespace LifeNode.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets for the existing and new modules
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<BloodRequest> BloodRequests { get; set; }
        public DbSet<MedicalDevice> MedicalDevices { get; set; }
        public DbSet<AwarenessArticle> AwarenessArticles { get; set; }

        // DbSets for the new consultation system
        public DbSet<DoctorProfile> DoctorProfiles { get; set; }
        public DbSet<ConsultationRequest> ConsultationRequests { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // يمكنك ترك هذا السطر أو حذفه، base.OnModelCreating يقوم بنفس العمل
            builder.Entity<ApplicationUser>().ToTable("AspNetUsers");

            // --- تم حذف إعدادات العلاقة الخاصة بـ DoctorResponse من هنا ---

            // ▼▼▼ سنضيف هنا إعدادات العلاقات الجديدة للنظام الجديد ▼▼▼
            builder.Entity<ConsultationRequest>()
                .HasOne(cr => cr.Patient)
                .WithMany()
                .HasForeignKey(cr => cr.PatientId)
                .OnDelete(DeleteBehavior.Restrict); // لا تحذف المريض عند حذف الطلب

            builder.Entity<ConsultationRequest>()
                .HasOne(cr => cr.Doctor)
                .WithMany()
                .HasForeignKey(cr => cr.DoctorId)
                .OnDelete(DeleteBehavior.Restrict); // لا تحذف الطبيب عند حذف الطلب
        }
    }
}
