namespace Caso1_Singleton;

/// <summary>
/// Patrón Singleton: una única instancia de la configuración y un punto de acceso global.
/// - Constructor privado: nadie puede hacer "new Configuracion()".
/// - Lazy&lt;T&gt;: la instancia se crea la primera vez que se usa y es segura entre hilos.
/// </summary>
public sealed class Configuracion
{
    private static readonly Lazy<Configuracion> _instancia =
        new(() => new Configuracion());

    public static Configuracion Instancia => _instancia.Value;

    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    private Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}
