using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.Entity
{
    public class Shelf
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string ShelfNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Location { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }
        public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
    }
}
