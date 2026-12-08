using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Helper;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;
using TurnosConsultorioMedico.Services.Interfaces;

namespace TurnosConsultorioMedico.Services.Implementation
{
    public class MedicoService : IMedicoService
    {
        IMedicoRepository _repo; // inyecto el repositorio para usar sus metodos

        public MedicoService(IMedicoRepository repo)
        {
                _repo = repo;
        }

        public MedicoDto MapToDto(TMedico m) // mapeo el modelo de la base de datos al dto
        {
            return new MedicoDto
            {
                Nombre = m.Nombre,
                Apellido = m.Apellido,
                Matricula = m.Matricula, 
                Especialidad = m.Especialidad
            };
        }
        public async Task<ResponseBase> GetAllMedicos()
        {
            List<TMedico>? medicos = await _repo.GetAllMedicos(); // llamo al metodo del repositorio para traer todos los medicos
            if(medicos != null && medicos.Count > 0)
            {
                return new ResponseBase(200, "Medicos encontrados", medicos.Select(m => MapToDto(m)).ToList());// si hay medicos, mapeo cada medico al dto y lo devuelvo
                //basicammente hago un select el cual despues lo paso a lista 

            }
            else
            {
                return new ResponseBase(404, "No se encontraron medicos");
            }
        }
    }
}
