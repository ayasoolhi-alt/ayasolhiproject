
namespace AyaSolhi_MVC.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsFromBot { get; set; }

        public int ConversationId { get; set; }
        public Conversation Conversation { get; set; } = null!;
    }
}
