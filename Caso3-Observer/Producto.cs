namespace Caso3_Observer;

/// <summary>
/// Sujeto del patrón Observer. Ya no conoce a Compras, Panel ni Bitácora:
/// solo mantiene una lista de observadores y los avisa cuando el stock baja del mínimo.
/// </summary>
public class Producto
{
    private readonly List<IObservadorStock> _observadores = new();

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Suscribir(IObservadorStock observador)
    {
        if (!_observadores.Contains(observador)) _observadores.Add(observador);
    }

    public void Desuscribir(IObservadorStock observador) => _observadores.Remove(observador);

    public void Vender(int cantidad)
    {
        Stock -= cantidad;
        if (Stock < StockMinimo) Notificar();
    }

    private void Notificar()
    {
        // Se recorre una copia: un observador podría darse de baja durante el aviso.
        foreach (var observador in _observadores.ToList())
            observador.StockBajo(Nombre, Stock);
    }
}
