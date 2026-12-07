namespace StudentWeb.Data
{
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data.Models;
    using StudentWeb.Models;

    public class StudentWebDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public StudentWebDbContext(DbContextOptions<StudentWebDbContext> options)
            : base(options)
        {
        }
        public virtual DbSet<Event> Events { get; set; } = null!;
        public virtual DbSet<Message> Messages { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<ToDoTask> ToDoTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(StudentWebDbContext).Assembly);
        }
    }
}
