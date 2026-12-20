
using AyaSolhi_MVC.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AyaSolhi_MVC.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<Shelf> Shelves { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<BorrowRequest> BorrowRequests { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clé primaire composée
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookId, ba.AuthorId });

            // Index uniques
            modelBuilder.Entity<Book>().HasIndex(b => b.ISBN).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Shelf>().HasIndex(s => s.ShelfNumber).IsUnique();
            modelBuilder.Entity<BookCopy>().HasIndex(bc => bc.CopyCode).IsUnique();
            modelBuilder.Entity<Review>().HasIndex(r => new { r.UserId, r.BookId }).IsUnique();
            modelBuilder.Entity<Favorite>().HasIndex(f => new { f.UserId, f.BookId }).IsUnique();

            // Enums enregistrés en texte
            modelBuilder.Entity<BookCopy>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<BorrowRequest>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Loan>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Reservation>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            // Note entre 1 et 5
            modelBuilder.Entity<Review>()
                .ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));

            // Catalogue
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category).WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookCopy>()
                .HasOne(bc => bc.Book).WithMany(b => b.Copies)
                .HasForeignKey(bc => bc.BookId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookCopy>()
                .HasOne(bc => bc.Shelf).WithMany(s => s.BookCopies)
                .HasForeignKey(bc => bc.ShelfId).OnDelete(DeleteBehavior.Restrict);

            // Emprunts
            modelBuilder.Entity<BorrowRequest>()
                .HasOne(br => br.User).WithMany(u => u.BorrowRequests)
                .HasForeignKey(br => br.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BorrowRequest>()
                .HasOne(br => br.ProcessedByUser).WithMany()
                .HasForeignKey(br => br.ProcessedByUserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BorrowRequest>()
                .HasOne(br => br.Book).WithMany(b => b.BorrowRequests)
                .HasForeignKey(br => br.BookId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.User).WithMany(u => u.Loans)
                .HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.BookCopy).WithMany(bc => bc.Loans)
                .HasForeignKey(l => l.BookCopyId).OnDelete(DeleteBehavior.Restrict);

            // Relation 1-1
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.BorrowRequest).WithOne(br => br.Loan)
                .HasForeignKey<Loan>(l => l.BorrowRequestId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User).WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Book).WithMany(b => b.Reservations)
                .HasForeignKey(r => r.BookId).OnDelete(DeleteBehavior.Restrict);

            // Avis, favoris, notifications, conversations
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User).WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Book).WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User).WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Book).WithMany(b => b.Favorites)
                .HasForeignKey(f => f.BookId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User).WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.User).WithMany(u => u.Conversations)
                .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
