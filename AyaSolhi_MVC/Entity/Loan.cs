namespace AyaSolhi_MVC.Entity
{
    public class Loan
    {
        public int Id { get; set; }

        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }

        public LoanStatus Status { get; set; } = LoanStatus.Active;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int BookCopyId { get; set; }
        public BookCopy BookCopy { get; set; } = null!;

        public int? BorrowRequestId { get; set; }
        public BorrowRequest? BorrowRequest { get; set; }
    }
}