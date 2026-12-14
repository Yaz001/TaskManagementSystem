using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Models;


//connaction class to the database
public class AppDbContext : DbContext
{
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<User> Users { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}
}
