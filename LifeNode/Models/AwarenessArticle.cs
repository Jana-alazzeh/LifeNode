namespace LifeNode.Models
{
    public class AwarenessArticle
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string FullContent { get; set; } // النص الكامل للمجلة
        public string ImagePath { get; set; }
        public string? VideoUrl { get; set; } // رابط يوتيوب
        public DateTime PublishDate { get; set; }
    }
}
