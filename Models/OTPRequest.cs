namespace TiendaRopaBackend.Models
{
    public class OTPRequest
    {
        public string Email { get; set; }
        public string OTPCode { get; set; }
        public string NuevaContraseña { get; set; }
    }
}
