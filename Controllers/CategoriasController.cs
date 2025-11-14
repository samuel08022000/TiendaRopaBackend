using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TiendaRopaBackend.Data;

namespace TiendaRopaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly DatabaseConnection _dbConnection;

        public CategoriasController(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategorias()
        {
            try
            {
                using var connection = _dbConnection.GetConnection();
                await connection.OpenAsync();

                var query = "SELECT Id, Nombre, Descripcion FROM Categorias ORDER BY Nombre";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                var categorias = new List<object>();
                while (await reader.ReadAsync())
                {
                    categorias.Add(new
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2)
                    });
                }

                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = "Error interno del servidor", Error = ex.Message });
            }
        }
    }
}
