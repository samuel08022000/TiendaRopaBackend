using Microsoft.Data.SqlClient;
using TiendaRopaBackend.Data;

namespace TiendaRopaBackend.Services
{
    public class HistorialService
    {
        private readonly DatabaseConnection _dbConnection;

        public HistorialService(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task RegistrarSesion(int usuarioId, string accion)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = "INSERT INTO HistorialSesiones (UsuarioId, Accion) VALUES (@UsuarioId, @Accion)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UsuarioId", usuarioId);
            command.Parameters.AddWithValue("@Accion", accion);

            await command.ExecuteNonQueryAsync();
        }

        public async Task RegistrarAccion(int usuarioId, string accion, string tablaAfectada = null, int? registroId = null, string detalles = null)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = @"INSERT INTO HistorialAcciones (UsuarioId, Accion, TablaAfectada, RegistroId, Detalles) 
                         VALUES (@UsuarioId, @Accion, @TablaAfectada, @RegistroId, @Detalles)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UsuarioId", usuarioId);
            command.Parameters.AddWithValue("@Accion", accion);
            command.Parameters.AddWithValue("@TablaAfectada", (object)tablaAfectada ?? DBNull.Value);
            command.Parameters.AddWithValue("@RegistroId", (object)registroId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Detalles", (object)detalles ?? DBNull.Value);

            await command.ExecuteNonQueryAsync();
        }
    }
}
