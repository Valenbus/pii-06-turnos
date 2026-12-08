namespace TurnosConsultorioMedico.DTOs
{
    public class DetalleTurnoDto
    {
        public int Matricula { get; set; }

        public string? MotivoConsulta { get; set; }
        public string Fecha { get; set; } = null!;
        public string Hora { get; set; } = null!;
    }
}
