using CsvHelper;
using System.Globalization;
using System.IO;
using System.Collections.Generic;

static List<T> ReadCsv<T>(string filePath)
{
    using (var reader = new StreamReader(filePath))
    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
    {
        // Mapeo automático de columnas del CSV a las propiedades de la clase T
        return csv.GetRecords<T>().ToList();
    }
}

// Ejemplo de extracción de API:
// Aquí usaría HttpClient para llamar a un endpoint (ej. para obtener tasas de cambio o precios actualizados).
static decimal GetExchangeRateFromApi(string currency)
{
    // Lógica para llamar a la API y parsear la respuesta JSON (ej. usando System.Text.Json)
    return 0.9m; // Valor de ejemplo
}

static void ProcesoTransformacionYNormalizacion(DbHelper db)
{
    var ventasOrigen = ReadCsv<VentaCsv>("ventas.csv");

    foreach (var venta in ventasOrigen)
    {
        // 1. Limpieza y Normalización
        if (!long.TryParse(venta.ClienteRncCedula, out long rnc) || string.IsNullOrEmpty(venta.ProductoNombre))
        {
            // Omitir o registrar error: datos clave faltantes/inválidos
            continue;
        }

        if (!int.TryParse(venta.Cantidad, out int cantidad) || !decimal.TryParse(venta.PrecioUnitario, out decimal precioUnitario))
        {
            // Omitir o registrar error: valores numéricos inválidos
            continue;
        }

        if (!DateTime.TryParse(venta.FechaFactura, out DateTime fechaFactura))
        {
            // Aplicar formato estándar o usar una fecha de fallback.
            fechaFactura = DateTime.Now; 
        }

        // 2. Integridad y Obtención de FKs (PK de las tablas de normalización)
        
        // Obtener Cliente_ID (Debe existir previamente en la BD)
        int clienteId = db.GetClienteIdByRNC(rnc);
        if (clienteId == 0) continue; // Cliente no encontrado, no se puede registrar la venta.
        
        // Obtener Producto_ID (Asumiendo que el producto ya fue cargado)
        int productoId = db.GetProductoIdByNombre(venta.ProductoNombre);
        if (productoId == 0) continue;

        // 3. Cálculo de Campos Derivados
        decimal subtotal = cantidad * precioUnitario;
        
        // Carga a la base de datos (Paso C)
        // ...
    }
}