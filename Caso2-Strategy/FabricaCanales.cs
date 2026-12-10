namespace Caso2_Strategy;

public class CanalNoSoportadoException : Exception
{
    public CanalNoSoportadoException(string canal, IEnumerable<string> disponibles)
        : base($"El canal '{canal}' no está registrado. Canales disponibles: {string.Join(", ", disponibles)}.")
    { }
}

public interface IFabricaCanales
{
    ICanalNotificacion Crear(string canal);
}

/// <summary>
/// Fábrica de apoyo: traduce el nombre del canal a la estrategia concreta.
/// Es el único lugar que conoce las clases concretas; si el canal no existe, falla con un error claro.
/// </summary>
public class FabricaCanales : IFabricaCanales
{
    private readonly Dictionary<string, Func<ICanalNotificacion>> _canales =
        new(StringComparer.OrdinalIgnoreCase);

    public void Registrar(string nombre, Func<ICanalNotificacion> creador)
        => _canales[nombre] = creador;

    public ICanalNotificacion Crear(string canal)
    {
        if (!_canales.TryGetValue(canal, out var creador))
            throw new CanalNoSoportadoException(canal, _canales.Keys.OrderBy(k => k));
        return creador();
    }
}
