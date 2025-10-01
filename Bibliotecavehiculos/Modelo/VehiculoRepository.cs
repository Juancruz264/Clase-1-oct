using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bibliotecavehiculos.Modelo
{
    public static class VehiculoRepository
    {
        public static void Agrergarvehiculo(Vehiculo vehiculo) 
        {
            using var context = new ApplicationDbContext();
            context.vehiculos.Add(vehiculo);

            context.SaveChanges();
        }
        public static List <Vehiculo> ObtenerTodos()
        {
            using var context = new ApplicationDbContext();
            return context.vehiculos.ToList();

        }
    }
}
