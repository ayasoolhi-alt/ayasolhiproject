
namespace AyaSolhi_MVC.Models
{
    public class BookCopy
    {
        public int Id { get; set; }
        public string CopyCode { get; set; } = string.Empty;
        public string Status { get; set; } = "Available";

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int ShelfId { get; set; }
        public Shelf Shelf { get; set; } = null!;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
