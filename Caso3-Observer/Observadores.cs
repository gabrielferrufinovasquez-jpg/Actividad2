namespace Caso3_Observer;

public class AreaCompras : IObservadorStock
{
    public void StockBajo(string producto, int stock) => PedirReposicion(producto, stock);

    public void PedirReposicion(string producto, int stock)
        => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerente : IObservadorStock
{
    public void StockBajo(string producto, int stock) => MostrarAlerta(producto, stock);

    public void MostrarAlerta(string producto, int stock)
        => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
}

public class Bitacora : IObservadorStock
{
    public void StockBajo(string producto, int stock)
        => Escribir($"Stock bajo de {producto}: {stock}");

    public void Escribir(string texto)
        => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} {texto}");
}

/// <summary>Observador nuevo: se agrega sin modificar Producto.</summary>
public class AvisoProveedor : IObservadorStock
{
    private readonly string _correo;
    public AvisoProveedor(string correo) => _correo = correo;

    public void StockBajo(string producto, int stock)
        => Console.WriteLine($"[Proveedor] Correo a {_correo}: necesitamos {producto} (stock actual {stock})");
}
