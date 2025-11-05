using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Data
{
    public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Comment> Comments { get; set; }
    //setting up connection
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;");
    }

    //Fluent API COnfiguring Relations
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //User to Task(one to many)
        modelBuilder.Entity<User>()
        .HasMany(u => u.Tasks)
        .WithOne(t => t.User)
        .HasForeignKey(t => t.AssignedTo)
        .OnDelete(DeleteBehavior.Cascade);//deletion of related entities when parent entity is deleted, when user is deleted all his tasks also deleted

        //Task to Comment (one to many)
        modelBuilder.Entity<TaskItem>()
        .HasMany(t => t.Comments)
        .WithOne(c => c.Task)
        .HasForeignKey(c => c.TaskId)
        .OnDelete(DeleteBehavior.Cascade);

        //User to Comments(one to many)
        modelBuilder.Entity<User>()
        .HasMany(u => u.Comments)
        .WithOne(c => c.User)
        .HasForeignKey(c => c.CreatedBy)
        .OnDelete(DeleteBehavior.NoAction);
    }
}
}
// DeleteBehavior.Cascade:
// Automatically deletes related entities.
// Example: If a User is deleted, all their Tasks will also be deleted.


// DeleteBehavior.Restrict:
// Prevents deletion if related entities exist.
// Example: You can't delete a User if they have tasks assigned.


// DeleteBehavior.SetNull:
// Sets foreign key to null in related entities.
// Example: If a User is deleted, AssignedTo in TaskItem becomes null.


// DeleteBehavior.NoAction:
// EF Core doesn’t do anything automatically. You must handle it manually.