using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories.Interfaces
{
    public interface IMedicoRepository
    {
        public Task<List<TMedico>?> GetAllMedicos();
    }
}
