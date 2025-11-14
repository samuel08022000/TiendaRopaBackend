using Microsoft.Data.SqlClient;
using TiendaRopaBackend.Models;

namespace TiendaRopaBackend.Data
{
    public class UsuarioRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public UsuarioRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Usuario> ValidarCredenciales(string email, string contraseña)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT Id, Nombre, Email, Rol, FechaRegistro, Activo FROM Usuarios WHERE Email = @Email AND Contraseña = @Contraseña AND Activo = 1";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Contraseña", contraseña);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Usuario
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Email = reader.GetString(2),
                    Rol = reader.GetString(3),
                    FechaRegistro = reader.GetDateTime(4),
                    Activo = reader.GetBoolean(5)
                };
            }

            return null;
        }

        public async Task<Usuario> ObtenerUsuarioPorEmail(string email)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT Id, Nombre, Email, Rol, FechaRegistro, Activo FROM Usuarios WHERE Email = @Email AND Activo = 1";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Usuario
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Email = reader.GetString(2),
                    Rol = reader.GetString(3),
                    FechaRegistro = reader.GetDateTime(4),
                    Activo = reader.GetBoolean(5)
                };
            }

            return null;
        }

        public async Task<bool> RegistrarUsuario(Usuario usuario)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = @"INSERT INTO Usuarios (Nombre, Email, Contraseña, Rol) 
                         VALUES (@Nombre, @Email, @Contraseña, 'Usuario')";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@Email", usuario.Email);
            command.Parameters.AddWithValue("@Contraseña", usuario.Contraseña);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ExisteEmail(string email)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT 1 FROM Usuarios WHERE Email = @Email";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);

            return await command.ExecuteScalarAsync() != null;
        }
    }
}