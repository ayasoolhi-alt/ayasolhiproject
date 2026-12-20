
namespace AyaSolhi_MVC.Models
{
    public class Shelf
    {
        public int Id { get; set; }
        public string ShelfNumber { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? Description { get; set; }

        public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
    }
}
