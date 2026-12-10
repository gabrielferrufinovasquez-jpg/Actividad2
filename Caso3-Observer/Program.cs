using System.Text;
using Caso3_Observer;

Console.OutputEncoding = Encoding.UTF8;

var compras = new AreaCompras();
var panel = new PanelGerente();
var bitacora = new Bitacora();
var proveedor = new AvisoProveedor("ventas@proveedor.com");

var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);
cemento.Suscribir(compras);
cemento.Suscribir(panel);
cemento.Suscribir(bitacora);
cemento.Suscribir(proveedor);   // nuevo aviso: Producto no cambió

Console.WriteLine("--- Venta de 1 (stock 11, sobre el mínimo: nadie recibe aviso) ---");
cemento.Vender(1);

Console.WriteLine("--- Venta de 3 (stock 8, bajo el mínimo: reciben aviso los 4) ---");
cemento.Vender(3);

Console.WriteLine("--- El panel del gerente se da de baja en ejecución ---");
cemento.Desuscribir(panel);

Console.WriteLine("--- Venta de 2 (stock 6: el panel ya no recibe aviso) ---");
cemento.Vender(2);
