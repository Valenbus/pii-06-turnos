using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Helper;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Implementation;

namespace TurnosConsultorioMedico.Services.Interfaces
{
    public interface ITurnoService
    {
        public Task<ResponseBase> PostTurno(TurnoDto turno); //response api es para devolver un mensaje y un codigo de estado http 
        public Task<ResponseBase> GetCantidadTurnos(string fecha, string hora, int matricula);
        public Task<ResponseBase> GetAll();
        public Task<TTurno?> GetById(int id);

        //Task<ActionResult<ResponseBase>> Delete(int id);

        //public Task<int> Put(Object entity);
    }
}
