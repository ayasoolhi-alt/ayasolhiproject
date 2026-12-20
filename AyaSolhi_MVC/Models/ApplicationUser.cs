
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace AyaSolhi_MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public ICollection<BorrowRequest> BorrowRequests { get; set; }
            = new List<BorrowRequest>();

        public ICollection<Loan> Loans { get; set; }
            = new List<Loan>();

        public ICollection<Reservation> Reservations { get; set; }
            = new List<Reservation>();

        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();

        public ICollection<Favorite> Favorites { get; set; }
            = new List<Favorite>();

        public ICollection<Notification> Notifications { get; set; }
            = new List<Notification>();

        public ICollection<Conversation> Conversations { get; set; }
            = new List<Conversation>();
    }
}
