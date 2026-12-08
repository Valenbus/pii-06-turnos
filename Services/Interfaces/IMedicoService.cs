using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Helper;

namespace TurnosConsultorioMedico.Services.Interfaces
{
    public interface IMedicoService
    {
        public Task<ResponseBase> GetAllMedicos();
    }
}
