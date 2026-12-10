using System.Text;
using Caso2_Strategy;

Console.OutputEncoding = Encoding.UTF8;

// Raíz de composición: único lugar donde se eligen los canales concretos.
var fabrica = new FabricaCanales();
fabrica.Registrar("correo", () => new CanalCorreo());
fabrica.Registrar("sms", () => new CanalSms());
fabrica.Registrar("whatsapp", () => new CanalWhatsApp());

var servicio = new ServicioCitas(fabrica);

void Intentar(Action accion)
{
    try { accion(); }
    catch (CanalNoSoportadoException ex) { Console.WriteLine($"ERROR: {ex.Message}"); }
}

Console.WriteLine("=== Antes de registrar Telegram ===");
servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
Intentar(() => servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram"));

Console.WriteLine();
Console.WriteLine("=== Se agrega Telegram: clase nueva + una línea de registro ===");
fabrica.Registrar("telegram", () => new CanalTelegram());
servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");
