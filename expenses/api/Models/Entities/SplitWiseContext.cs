using Microsoft.EntityFrameworkCore;

namespace SplitWise.Models.Entities
{
    public class SplitWiseContext : DbContext
    {
        public SplitWiseContext(DbContextOptions<SplitWiseContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<UserExpense> UserExpenses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            // N: M User to Group

            modelBuilder.Entity<Group>()
                .HasMany(g => g.Users)
                .WithMany(u => u.Groups)
                .UsingEntity(j => j.ToTable("UserGroups"));

            // User : Expense : UserExpense

            modelBuilder.Entity<UserExpense>()
                 .HasOne(ue => ue.User)
                 .WithMany()
                 .HasForeignKey(ue => ue.UserId)
                 .OnDelete(DeleteBehavior.Restrict); // Or .NoAction()

            modelBuilder.Entity<UserExpense>()
                .HasOne(ue => ue.Expense)
                .WithMany(e => e.Expenses)
                .HasForeignKey(ue => ue.ExpenseId)
                .OnDelete(DeleteBehavior.Restrict);




            base.OnModelCreating(modelBuilder);
        }
    }
}
