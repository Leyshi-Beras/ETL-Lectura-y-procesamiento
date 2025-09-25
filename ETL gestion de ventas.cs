namespace ConsoleApp1;

// 1. Modelo para Productos (Simplified for CSV)
public class ProductoCsv
{
    public string Nombre { get; set; } // Para ProductoNombre
    public string Descripcion { get; set; } // Para ProductoDescripcion
    public string Inventario { get; set; } // Necesitará limpieza y conversión a int
    public string CostoVenta { get; set; } // Necesitará limpieza y conversión a MONEY/decimal
    public string CostoCompra { get; set; }
}

// 2. Modelo para Clientes (Simplified for CSV)
public class ClienteCsv
{
    public string Nombre { get; set; } // Para ClienteNombre
    public string RncCedula { get; set; } // Necesitará limpieza y conversión a BIGINT
    public string Contacto { get; set; }
    public string DireccionCompleta { get; set; } // Para ClienteDireccion
}

// 3. Modelo para Ventas (Detalle de Factura)
public class VentaCsv
{
    public string ClienteRncCedula { get; set; } // Para FK a Cliente
    public string ProductoNombre { get; set; } // Para FK a Producto
    public string NumeroFactura { get; set; }
    public string Cantidad { get; set; }
    public string PrecioUnitario { get; set; }
    public string FechaFactura { get; set; }
}