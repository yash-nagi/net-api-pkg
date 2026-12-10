using Microsoft.EntityFrameworkCore;
using TaskApi.Models;

namespace TaskApi.Services
{
    public class TaskAppDbContext : DbContext
    {
        public TaskAppDbContext(DbContextOptions<TaskAppDbContext> options)
            : base(options)
        {
        }
        public DbSet<UserTask> Usertasks { get; set; }
    }
}