using CampusEventRegistration.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRegistration.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<EventRegistration> Registrations { get; set; }

    }
}
