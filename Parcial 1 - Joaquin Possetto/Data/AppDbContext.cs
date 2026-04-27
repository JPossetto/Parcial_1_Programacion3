using Microsoft.EntityFrameworkCore;
using Parcial_1___Joaquin_Possetto.Models;

namespace Parcial_1___Joaquin_Possetto.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}