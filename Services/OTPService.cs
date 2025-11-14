using Microsoft.Data.SqlClient;
using TiendaRopaBackend.Data;
using TiendaRopaBackend.Models;

namespace TiendaRopaBackend.Services
{
    public class OTPService
    {
        private readonly DatabaseConnection _dbConnection;

        public OTPService(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public string GenerarOTP()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<bool> GuardarOTP(string email, string otp)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            // Invalidar OTPs anteriores
            var invalidarQuery = "UPDATE OTPCodes SET Utilizado = 1 WHERE Email = @Email";
            using var invalidarCommand = new SqlCommand(invalidarQuery, connection);
            invalidarCommand.Parameters.AddWithValue("@Email", email);
            await invalidarCommand.ExecuteNonQueryAsync();

            // Guardar nuevo OTP - CORREGIDO: usar 'MINUTE' en inglés
            var query = @"INSERT INTO OTPCodes (Email, OTPCode, FechaExpiracion) 
                         VALUES (@Email, @OTPCode, DATEADD(MINUTE, 10, GETDATE()))";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@OTPCode", otp);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ValidarOTP(string email, string otp)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = "SELECT 1 FROM OTPCodes WHERE Email = @Email AND OTPCode = @OTPCode AND FechaExpiracion > GETDATE() AND Utilizado = 0";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@OTPCode", otp);

            return await command.ExecuteScalarAsync() != null;
        }

        public async Task<bool> ActualizarContraseña(string email, string nuevaContraseña)
        {
            using var connection = _dbConnection.GetConnection();
            await connection.OpenAsync();

            var query = "UPDATE Usuarios SET Contraseña = @Contraseña WHERE Email = @Email";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Contraseña", nuevaContraseña);

            // Marcar OTP como utilizado
            var updateOTPQuery = "UPDATE OTPCodes SET Utilizado = 1 WHERE Email = @Email";
            using var updateOTPCommand = new SqlCommand(updateOTPQuery, connection);
            updateOTPCommand.Parameters.AddWithValue("@Email", email);
            await updateOTPCommand.ExecuteNonQueryAsync();

            return await command.ExecuteNonQueryAsync() > 0;
        }
    }
}