using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.Entity
{
    public class BookCopy
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string CopyCode { get; set; } = string.Empty;

        public CopyStatus Status { get; set; } = CopyStatus.Available;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int ShelfId { get; set; }
        public Shelf Shelf { get; set; } = null!;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}