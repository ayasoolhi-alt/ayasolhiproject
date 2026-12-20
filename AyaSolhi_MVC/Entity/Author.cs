using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.Entity
{
    public class Author
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Biography { get; set; }
    }
}