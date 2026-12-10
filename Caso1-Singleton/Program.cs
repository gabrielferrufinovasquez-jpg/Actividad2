using System.Text;
using Caso1_Singleton;

Console.OutputEncoding = Encoding.UTF8;

var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

administracion.CambiarImpuesto(0.15m);

Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

// Verificaciones del "cambio que debe soportar"
Console.WriteLine();
Console.WriteLine("--- Verificaciones ---");
Console.WriteLine($"¿Misma instancia en todos los accesos? {ReferenceEquals(Configuracion.Instancia, Configuracion.Instancia)}");
Console.WriteLine($"¿Ventas ve el 15 %? {ventas.TotalConImpuesto(100m) == 115m}");
Console.WriteLine($"¿Reportes ve el 15 %? {reportes.Encabezado().Contains("15")}");
