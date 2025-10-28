using Microsoft.EntityFrameworkCore;
using OneToOneAPI_Demo.Models;

namespace OneToOneAPI_Demo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Passport> Passports { get; set; }

    }
}
