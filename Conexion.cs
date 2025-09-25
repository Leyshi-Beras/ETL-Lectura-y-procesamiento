using System.Data.SqlClient;

public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(string connectionString)
    {
        _connectionString = connectionString;
    }

    // --- Funciones de Búsqueda de Claves (Para Integridad y Normalización) ---

    // Busca el ID de un nombre de producto. Si no existe, lo inserta y retorna el nuevo ID.
    public int GetOrCreateProductoNombreId(string nombre)
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            conn.Open();
            // 1. Intentar obtener el ID existente
            var selectCmd = new SqlCommand("SELECT ID_Nom FROM ProductoNombre WHERE Nombre = @Nombre", conn);
            selectCmd.Parameters.AddWithValue("@Nombre", nombre);
            var result = selectCmd.ExecuteScalar();

            if (result != null)
                return (int)(short)result; // Retorna el ID existente

            // 2. Si no existe, insertar nuevo nombre
            var insertCmd = new SqlCommand("INSERT INTO ProductoNombre (Nombre) OUTPUT INSERTED.ID_Nom VALUES (@Nombre)", conn);
            insertCmd.Parameters.AddWithValue("@Nombre", nombre);
            return (int)(short)insertCmd.ExecuteScalar(); // Retorna el nuevo ID
        }
    }
    
    // De manera similar, se crearían métodos para:
    // public int GetOrCreateProductoDescripcionId(string descripcion)
    // public int GetOrCreateClienteNombreId(string nombre)
    // public int GetOrCreateClienteDireccionId(string direccion)
    // public int GetClienteIdByRNC(long rnc) // Solo buscar, ya que el cliente debe estar cargado
    
    // --- Funciones de Carga de Datos (LOAD) ---
    
    // Ejemplo de inserción de un producto principal (debe usar los IDs obtenidos)
    public void InsertarProducto(int nombreId, int descripcionId, int inventario, decimal costoVenta, decimal costoCompra)
    {
        // Implementación del INSERT en la tabla [Producto]
    }

    // Ejemplo de inserción de una Factura (Cabecera)
    public int InsertarFactura(long numFactura, int clienteId, int direccionId, DateTime fecha, decimal pagado, decimal adeudado, string estado)
    {
        // Implementación del INSERT en [Factura] con OUTPUT INSERTED.ID_Fac
        // (Devuelve el ID_Fac generado para usarlo en DetalleFactura)
        return 0; 
    }

    // Ejemplo de inserción de DetalleFactura (Líneas de Venta)
    public void InsertarDetalleFactura(int facturaId, int productoId, int cantidad, decimal precioUnitario, decimal subtotal)
    {
        // Implementación del INSERT en [DetalleFactura]
    }
}