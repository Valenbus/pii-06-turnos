namespace TurnosConsultorioMedico.Helper
{
    public record ResponseBase
        (int code,
        string message,
        object? data = null);
}