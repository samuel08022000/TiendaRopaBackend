namespace TiendaRopaBackend.Models
{
    public class VerificarLoginRequest
    {
        public string Email { get; set; }
        public string OTPCode { get; set; }
    }
}