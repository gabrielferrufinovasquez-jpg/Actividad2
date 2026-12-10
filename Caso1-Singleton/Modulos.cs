namespace Caso1_Singleton;

public class ModuloVentas
{
    public decimal TotalConImpuesto(decimal importe)
        => importe * (1 + Configuracion.Instancia.Impuesto);
}

public class ModuloReportes
{
    public string Encabezado()
        => $"Sucursal {Configuracion.Instancia.Sucursal} - impuesto {Configuracion.Instancia.Impuesto:P0}";
}

public class ModuloAdministracion
{
    public void CambiarImpuesto(decimal nuevo)
        => Configuracion.Instancia.Impuesto = nuevo;
}
