namespace TurnosConsultorioMedico.DTOs
{
    public class TurnoDto
    {
        public int Id { get; set; }
        public string Paciente { get; set; } = null!;

        public string Estado { get; set; } = null!;
        public virtual ICollection<DetalleTurnoDto> TDetallesTurnos { get; set; } = new List<DetalleTurnoDto>(); // Relación con DetalleTurnoDto
    }
}
