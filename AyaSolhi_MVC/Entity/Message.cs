using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.Entity
{
    public class Message
    {
        public int Id { get; set; }

        [Required, MaxLength(4000)]
        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsFromBot { get; set; }

        public int ConversationId { get; set; }
        public Conversation Conversation { get; set; } = null!;
    }
}