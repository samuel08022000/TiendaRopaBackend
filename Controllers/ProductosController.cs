using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TiendaRopaBackend.Data;
using TiendaRopaBackend.Models;
using TiendaRopaBackend.Services;

namespace TiendaRopaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly DatabaseConnection _dbConnection;
        private readonly HistorialService _historialService;

        public ProductosController(DatabaseConnection dbConnection, HistorialService historialService)
        {
            _dbConnection = dbConnection;
            _historialService = historialService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerProductos()
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = @"SELECT p.*, c.Nombre as CategoriaNombre 
                             FROM Productos p 
                             INNER JOIN Categorias c ON p.CategoriaId = c.Id 
                             WHERE p.Activo = 1
                             ORDER BY p.FechaCreacion DESC";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                var productos = new List<object>();
                while (await reader.ReadAsync())
                {
                    productos.Add(new
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Precio = reader.GetDecimal(3),
                        CategoriaId = reader.GetInt32(4),
                        Talla = reader.GetString(5),
                        Color = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Cantidad = reader.GetInt32(7),
                        ImagenUrl = reader.IsDBNull(8) ? null : reader.GetString(8),
                        CategoriaNombre = reader.GetString(12)
                    });
                }

                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerProducto(int id)
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = @"SELECT p.*, c.Nombre as CategoriaNombre 
                             FROM Productos p 
                             INNER JOIN Categorias c ON p.CategoriaId = c.Id 
                             WHERE p.Id = @Id AND p.Activo = 1";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var producto = new
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Precio = reader.GetDecimal(3),
                        CategoriaId = reader.GetInt32(4),
                        Talla = reader.GetString(5),
                        Color = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Cantidad = reader.GetInt32(7),
                        ImagenUrl = reader.IsDBNull(8) ? null : reader.GetString(8),
                        CategoriaNombre = reader.GetString(12)
                    };

                    return Ok(producto);
                }

                return NotFound(new { Mensaje = "Producto no encontrado" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearProducto([FromBody] Producto producto, [FromHeader] int usuarioId)
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = @"INSERT INTO Productos (Nombre, Descripcion, Precio, CategoriaId, Talla, Color, Cantidad, ImagenUrl) 
                             VALUES (@Nombre, @Descripcion, @Precio, @CategoriaId, @Talla, @Color, @Cantidad, @ImagenUrl);
                             SELECT SCOPE_IDENTITY();";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                command.Parameters.AddWithValue("@Descripcion", (object)producto.Descripcion ?? DBNull.Value);
                command.Parameters.AddWithValue("@Precio", producto.Precio);
                command.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
                command.Parameters.AddWithValue("@Talla", producto.Talla);
                command.Parameters.AddWithValue("@Color", (object)producto.Color ?? DBNull.Value);
                command.Parameters.AddWithValue("@Cantidad", producto.Cantidad);
                command.Parameters.AddWithValue("@ImagenUrl", (object)producto.ImagenUrl ?? DBNull.Value);

                var nuevoId = Convert.ToInt32(await command.ExecuteScalarAsync());

                await _historialService.RegistrarAccion(usuarioId, "Crear", "Productos", nuevoId, $"Producto creado: {producto.Nombre}");

                return Ok(new { Id = nuevoId, Mensaje = "Producto creado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto(int id, [FromBody] Producto producto, [FromHeader] int usuarioId)
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = @"UPDATE Productos SET 
                             Nombre = @Nombre, Descripcion = @Descripcion, Precio = @Precio,
                             CategoriaId = @CategoriaId, Talla = @Talla, Color = @Color,
                             Cantidad = @Cantidad, ImagenUrl = @ImagenUrl, FechaModificacion = GETDATE()
                             WHERE Id = @Id";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                command.Parameters.AddWithValue("@Descripcion", (object)producto.Descripcion ?? DBNull.Value);
                command.Parameters.AddWithValue("@Precio", producto.Precio);
                command.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
                command.Parameters.AddWithValue("@Talla", producto.Talla);
                command.Parameters.AddWithValue("@Color", (object)producto.Color ?? DBNull.Value);
                command.Parameters.AddWithValue("@Cantidad", producto.Cantidad);
                command.Parameters.AddWithValue("@ImagenUrl", (object)producto.ImagenUrl ?? DBNull.Value);

                var resultado = await command.ExecuteNonQueryAsync();

                if (resultado == 0)
                    return NotFound(new { Mensaje = "Producto no encontrado" });

                await _historialService.RegistrarAccion(usuarioId, "Actualizar", "Productos", id, $"Producto actualizado: {producto.Nombre}");

                return Ok(new { Mensaje = "Producto actualizado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id, [FromHeader] int usuarioId)
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = "UPDATE Productos SET Activo = 0 WHERE Id = @Id";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                var resultado = await command.ExecuteNonQueryAsync();

                if (resultado == 0)
                    return NotFound(new { Mensaje = "Producto no encontrado" });

                await _historialService.RegistrarAccion(usuarioId, "Eliminar", "Productos", id, "Producto eliminado");

                return Ok(new { Mensaje = "Producto eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }
    }
}