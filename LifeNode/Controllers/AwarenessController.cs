using Microsoft.AspNetCore.Mvc;
using LifeNode; // استدعاء مجلد البيانات
using LifeNode.Models; // استدعاء الموديلات مثل AwarenessArticle

namespace LifeNode.Controllers
{
    public class AwarenessController : Controller
    {
        private readonly AppDbContext _context; 

        public AwarenessController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var articles = _context.AwarenessArticles.OrderByDescending(a => a.PublishDate).ToList();
            return View(articles);
        }

        public IActionResult Details(int id)
        {
            var article = _context.AwarenessArticles.FirstOrDefault(a => a.Id == id);
            if (article == null) return NotFound();
            return View(article);
        }
    }

}
