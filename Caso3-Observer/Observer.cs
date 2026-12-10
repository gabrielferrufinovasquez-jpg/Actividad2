namespace Caso3_Observer;

/// <summary>Observador: cualquier interesado en el aviso de stock bajo implementa esta interfaz.</summary>
public interface IObservadorStock
{
    void StockBajo(string producto, int stock);
}
