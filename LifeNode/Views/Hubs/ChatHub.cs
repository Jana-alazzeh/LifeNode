using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using LifeNode.Models; 
using System;
namespace LifeNode.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;  
         
        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task SendMessage(string consultationIdStr, string senderId, string message)
        {
            if (!int.TryParse(consultationIdStr, out int consultationId))
            {
                
                return;
            }

            
            var chatMessage = new ChatMessage
            {
                ConsultationRequestId = consultationId,
                SenderId = senderId,
                MessageContent = message,
                Timestamp = DateTime.Now,
                IsRead = false
            };

            
            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            
            await Clients.Group(consultationIdStr).SendAsync("ReceiveMessage", senderId, message);
        }

        public async Task JoinGroup(string consultationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, consultationId);
        }
    }
}
