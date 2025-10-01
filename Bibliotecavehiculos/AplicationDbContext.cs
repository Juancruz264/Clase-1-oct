using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bibliotecavehiculos.Modelo;
using Microsoft.EntityFrameworkCore;

namespace Bibliotecavehiculos
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Vehiculo> vehiculos { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=Oct1;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}

