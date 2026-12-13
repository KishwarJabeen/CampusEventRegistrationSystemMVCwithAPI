
using Microsoft.EntityFrameworkCore;
using CampusEventRegistrationSystem.Models;

namespace CampusEventRegistrationSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }

        public DbSet<Registration> Registrations { get; set; }
    }
}
