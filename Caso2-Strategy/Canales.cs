namespace Caso2_Strategy;

/// <summary>Estrategia: contrato común de todos los canales de aviso.</summary>
public interface ICanalNotificacion
{
    void Enviar(string contacto, string mensaje);
}

public class CanalCorreo : ICanalNotificacion
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor de correo...");
        Console.WriteLine($"Correo a {contacto}: {mensaje}");
    }
}

public class CanalSms : ICanalNotificacion
{
    public void Enviar(string contacto, string mensaje)
    {
        string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
        Console.WriteLine($"SMS a {contacto}: {corto}");
    }
}

public class CanalWhatsApp : ICanalNotificacion
{
    public void Enviar(string contacto, string mensaje)
        => Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
}

/// <summary>Canal nuevo: se agrega sin tocar ServicioCitas.</summary>
public class CanalTelegram : ICanalNotificacion
{
    public void Enviar(string contacto, string mensaje)
        => Console.WriteLine($"Telegram a @{contacto}: {mensaje}");
}
