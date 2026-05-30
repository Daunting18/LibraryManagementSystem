using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;
using Microsoft.Identity.Client;

namespace LibraryManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowingRecord> BorrowingRecords { get; set; }
        public DbSet<Member> Member { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BorrowingRecord>().HasOne(b => b.Book).WithMany(b => b.BorrowingRecords).HasForeignKey(b => b.BookId);
            modelBuilder.Entity<BorrowingRecord>().HasOne(m => m.Member).WithMany(m => m.BorrowingRecords).HasForeignKey(m => m.MemberId);
        }


    }
}
