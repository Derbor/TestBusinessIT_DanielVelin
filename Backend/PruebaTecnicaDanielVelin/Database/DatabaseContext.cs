using Microsoft.EntityFrameworkCore;
using PruebaTecnicaDanielVelin.Domain.Models;

namespace PruebaTecnicaDanielVelin.Database
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Service> Services { get; set; }

    }
}
