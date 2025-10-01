using System.Reflection;
using Bibliotecavehiculos;
using Bibliotecavehiculos.Modelo;




Vehiculo vehiculo = new Vehiculo();
vehiculo.Marca;



VehiculoRepository.Agrergarvehiculo(vehiculo);
Console.WriteLine("Vehiculo guardado con exito");

List<Vehiculo> vehiculos = VehiculoRepository.ObtenerTodos();





