using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TiendaRopaBackend.Data;

namespace TiendaRopaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistorialController : ControllerBase
    {
        private readonly DatabaseConnection _dbConnection;

        public HistorialController(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        [HttpGet("sesiones")]
        public async Task<IActionResult> ObtenerHistorialSesiones()
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = @"SELECT hs.*, u.Nombre as UsuarioNombre 
                             FROM HistorialSesiones hs 
                             INNER JOIN Usuarios u ON hs.UsuarioId = u.Id 
                             ORDER BY hs.FechaAccion DESC";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                var historial = new List<object>();
                while (await reader.ReadAsync())
                {
                    historial.Add(new
                    {
                        Id = reader.GetInt32(0),
                        UsuarioId = reader.GetInt32(1),
                        Accion = reader.GetString(2),
                        FechaAccion = reader.GetDateTime(3),
                        UsuarioNombre = reader.GetString(4)
                    });
                }

                return Ok(historial);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }

        [HttpGet("acciones")]
        public async Task<IActionResult> ObtenerHistorialAcciones()
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = @"SELECT ha.*, u.Nombre as UsuarioNombre 
                             FROM HistorialAcciones ha 
                             INNER JOIN Usuarios u ON ha.UsuarioId = u.Id 
                             ORDER BY ha.FechaAccion DESC";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                var historial = new List<object>();
                while (await reader.ReadAsync())
                {
                    historial.Add(new
                    {
                        Id = reader.GetInt32(0),
                        UsuarioId = reader.GetInt32(1),
                        Accion = reader.GetString(2),
                        TablaAfectada = reader.IsDBNull(3) ? null : reader.GetString(3),
                        RegistroId = reader.IsDBNull(4) ? null : (int?)reader.GetInt32(4),
                        Detalles = reader.IsDBNull(5) ? null : reader.GetString(5),
                        FechaAccion = reader.GetDateTime(6),
                        UsuarioNombre = reader.GetString(7)
                    });
                }

                return Ok(historial);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }
    }
}
