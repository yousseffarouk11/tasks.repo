using Microsoft.EntityFrameworkCore;
using todo.Models;

namespace todo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ToDoTask> Tasks { get; set; }
    }
} 