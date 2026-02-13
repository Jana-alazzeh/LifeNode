using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using LifeNode.Models; // أضيفي هذا
using System; // أضيفي هذا

namespace LifeNode.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context; // أضيفي هذا

        // أضيفي هذا الـ Constructor
        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        // تعديل دالة SendMessage
        public async Task SendMessage(string consultationIdStr, string senderId, string message)
        {
            if (!int.TryParse(consultationIdStr, out int consultationId))
            {
                // معالجة الخطأ إذا كان الرقم غير صحيح
                return;
            }

            // 1. إنشاء كائن الرسالة الجديد
            var chatMessage = new ChatMessage
            {
                ConsultationRequestId = consultationId,
                SenderId = senderId,
                MessageContent = message,
                Timestamp = DateTime.Now,
                IsRead = false
            };

            // 2. حفظ الرسالة في قاعدة البيانات
            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            // 3. إرسال الرسالة إلى المجموعة في الوقت الفعلي
            await Clients.Group(consultationIdStr).SendAsync("ReceiveMessage", senderId, message);
        }

        public async Task JoinGroup(string consultationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, consultationId);
        }
    }
}
