using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;

namespace ModernApiProject.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Card> Cards { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Rent> Rents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map entities to their lowercase table names
            modelBuilder.Entity<Card>().ToTable("card");
            modelBuilder.Entity<Location>().ToTable("location");
            modelBuilder.Entity<Branch>().ToTable("branch");
            modelBuilder.Entity<Customer>().ToTable("customer");
            modelBuilder.Entity<Employee>().ToTable("employee");
            modelBuilder.Entity<Book>().ToTable("book");
            modelBuilder.Entity<Video>().ToTable("video");
            modelBuilder.Entity<Rent>().ToTable("rent");

            // --- RELATIONSHIP CONFIGURATION (CORRECTED) ---

            // A Customer has one Card, and a Card is associated with one Customer.
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Card)
                .WithOne(c => c.Customer) // CORRECTED: A card is for one customer, so it's a 1-to-1 relationship.
                .HasForeignKey<Customer>(c => c.CardNumber);

            // An Employee has one Card, and a Card is associated with one Employee.
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Card)
                .WithOne(c => c.Employee) // CORRECTED: A card is for one employee, so it's a 1-to-1 relationship.
                .HasForeignKey<Employee>(e => e.CardNumber);

            // An Employee works at one Branch, a Branch can have many Employees.
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchName);

            // A Branch is at one Location, a Location can have many Branches.
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Location)
                .WithMany(l => l.Branches) 
                .HasForeignKey(b => b.Address);

            // A Book is stored at one Location, a Location can have many Books.
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Location)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.Address);

            // A Video is stored at one Location, a Location can have many Videos.
            modelBuilder.Entity<Video>()
                .HasOne(v => v.Location)
                .WithMany(l => l.Videos)
                .HasForeignKey(v => v.Address);

            // A Rent record is for one Card, a Card can have many Rents.
            modelBuilder.Entity<Rent>()
                .HasOne(r => r.Card)
                .WithMany(c => c.Rents)
                .HasForeignKey(r => r.CardID);

            // A Rent record is for one Book.
            modelBuilder.Entity<Rent>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Rents)
                .HasForeignKey(r => r.BookID);

            // A Rent record is for one Video.
            modelBuilder.Entity<Rent>()
                .HasOne(r => r.Video)
                .WithMany(v => v.Rents)
                .HasForeignKey(r => r.VideoID);
        }
    }
}