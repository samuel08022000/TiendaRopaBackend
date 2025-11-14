namespace TiendaRopaBackend.Models
{
    public class HistorialAccion
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Accion { get; set; }
        public string TablaAfectada { get; set; }
        public int? RegistroId { get; set; }
        public string Detalles { get; set; }
        public DateTime FechaAccion { get; set; }
    }
}