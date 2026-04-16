using Microsoft.EntityFrameworkCore;
using test1.Models;

namespace test1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Reservation> Reservations  { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
            
        }

    }
}
