namespace Caso2_Strategy;

/// <summary>
/// Contexto del patrón Strategy. No contiene if/switch por canal, no hace "new" de ningún
/// canal concreto y no sabe cómo se envía por cada uno.
/// </summary>
public class ServicioCitas
{
    private readonly IFabricaCanales _fabrica;

    public ServicioCitas(IFabricaCanales fabrica) => _fabrica = fabrica;

    public void ConfirmarCita(string paciente, string contacto, string canal)
        => Notificar(canal, contacto, $"Estimado/a {paciente}, su cita fue confirmada.");

    public void CancelarCita(string paciente, string contacto, string canal)
        => Notificar(canal, contacto, $"Estimado/a {paciente}, su cita fue cancelada.");

    private void Notificar(string canal, string contacto, string mensaje)
        => _fabrica.Crear(canal).Enviar(contacto, mensaje);
}
