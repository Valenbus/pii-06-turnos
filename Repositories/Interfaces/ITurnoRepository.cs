using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories.Interfaces
{
    public interface ITurnoRepository
    {
        public Task<bool> Post(TTurno turno);

        //////GET POR PARAMETROS
        public Task<int> GetCantidadTurnos (string fecha, string hora, int matricula); 

        //////GET ALL
        public Task<List<TTurno>?> GetAll();

     //////GET BY ID
        public Task<TTurno?> GetById(int id);

        //Task<bool> ActualizarEstado(int id, string nuevoEstado);

        //public Task<bool> Put(Object entity);
    }
}
