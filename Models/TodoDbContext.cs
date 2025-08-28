using Microsoft.EntityFrameworkCore;

namespace TodoList.Models
{
    public class TodoDbContext: DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Email)
                .IsUnique();
        }

        public DbSet<Todo> Todos { get; set; }
        public DbSet<User> Users { get; set; }
       
    }
}
