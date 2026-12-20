using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.Entity
{
    public class BorrowRequest
    {
        public int Id { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        [MaxLength(500)]
        public string? Message { get; set; }

        public DateTime? ProcessedAt { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public string? ProcessedByUserId { get; set; }
        public ApplicationUser? ProcessedByUser { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public Loan? Loan { get; set; }
    }
}