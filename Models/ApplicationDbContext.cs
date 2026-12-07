using Microsoft.EntityFrameworkCore;

namespace SchoolManagmentSystem.Models
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Students> Students { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<Departments> Departments { get; set; }



    }
}
