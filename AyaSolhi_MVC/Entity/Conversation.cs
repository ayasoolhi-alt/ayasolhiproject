using AyaSolhi_MVC.Models;

namespace AyaSolhi_MVC.Entity
{
    public class Conversation
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
