using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Eventing.Reader;
using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Helper;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;
using TurnosConsultorioMedico.Services.Interfaces;

namespace TurnosConsultorioMedico.Services.Implementation
{
    public class TurnoService : ITurnoService
    {
        ITurnoRepository _repo; // inyecto el repositorio para usar sus metodos

        // inyecto el repositorio en el constructor
        public TurnoService(ITurnoRepository repo)
        {
            _repo = repo;
        }

        // metodo para crear un turno y devolver un response api
        public TTurno MapToBD(TurnoDto t) // mapeo el dto al modelo de la base de datos
        {
            return new TTurno // creo un nuevo objeto de tipo TTurno (modelo de la base de datos)
            {
                Estado = t.Estado,// mapeo cada propiedad del dto a la propiedad del modelo
                Paciente = t.Paciente,
                TDetallesTurnos = t.TDetallesTurnos
                .Select(dt => MapDetailsToBD(dt))
                .ToList()

            };
        }

        public TDetallesTurno MapDetailsToBD(DetalleTurnoDto dt) //mapeo el detalle al modelo de bd
        {
            return new TDetallesTurno
            {
                Fecha = dt.Fecha,
                Hora = dt.Hora,
                Matricula = dt.Matricula,
                MotivoConsulta = dt.MotivoConsulta
            };
        }

        // metodo para traer cantidad de turnos
        public async Task<ResponseBase> GetCantidadTurnos(string fecha, string hora, int matriculas)
        {
            if (string.IsNullOrEmpty(fecha)// que la fecha no sea nula
            || string.IsNullOrEmpty(hora) // que la hora no sea nula
            || string.IsNullOrEmpty(matriculas.ToString())) // que la matricula no sea nula
            {
                return new ResponseBase(400, "Deben ingresarse todos los datos requeridos.");// si alguno es nulo, devuelvo un error 400
            }
            else
            {
                int cantidad = await _repo.GetCantidadTurnos(fecha, hora, matriculas);// llamo al metodo del repositorio para traer la cantidad de turnos
                return new ResponseBase(200, "Cantidad de trunos:" + cantidad, cantidad);// devuelvo un mensaje con la cantidad de turnos
            }
        }

        public async Task<int> Validaciones(TurnoDto t)
        {
            if (t.TDetallesTurnos.Any(d => Convert.ToDateTime(d.Fecha) < DateTime.Today.AddDays(1)))//Si alguna fecha de Tdetallesturnos es menor a la decha actual + 1 
                                                                                                    //es decir que sea posterior a mañana 
                                                                                                    //d, se convierte a datetime para poder comparar adddays(1) es para sumar un dia a la fecha actual
                                                                                                    //entonces sumo un dia a la fecha actual y comparo que la fecha del turno sea mayor a esa fecha
            {
                return 2;
            }
            if (string.IsNullOrEmpty(t.Paciente) || string.IsNullOrEmpty(t.Estado)) // si el paciente o el estado estan vacios
            {
                return 3;
            }
            if (t.TDetallesTurnos.GroupBy(d => new { d.Matricula }).Any(d => d.Count() > 1)) // si hay mas de un detalle con la misma matricula
                                                                                             //agrupando por matricula y contando si hay mas de uno, 
                                                                                             //si es asi, es porque hay un medico repetido en los detalles 
                                                                                             //si hay dos matreiculas iguales, al ser una pk compuesta, da error 
            {
                return 4;
            }

            foreach (DetalleTurnoDto dt in t.TDetallesTurnos)
            {
                if (await _repo.GetCantidadTurnos(dt.Fecha, dt.Hora, dt.Matricula) > 0)
                {
                    return 5; // si ya existe un turno para esa fecha, hora y matricula
                }

            }
            return 1;
        }

        public async Task<ResponseBase> PostTurno(TurnoDto turno)
        {
            switch (await Validaciones(turno)) //llamo al metodo y verico las validaciones 
            {
                case 1:
                    if (await _repo.Post(MapToBD(turno))) //mapeo el dto a la bd y lo envio al repo para guardarlo en la bd
                    {
                        return new ResponseBase(200, "Turno agregado con exito", turno);
                    }
                    else
                    {
                        return new ResponseBase(400, "Error al agregar el turno"); // si no se pudo guardar, devuelvo un error 500
                    }
                case 2:
                    return new ResponseBase(400, "La fecha del turno debe ser posterior a la fecha actual");
                case 3: return new ResponseBase(400, "los campos son obligatorios");
                case 4: return new ResponseBase(400, "No se pueden ingresar dos turnos con el mismo medico");
                case 5: return new ResponseBase(400, "El turno ya existe para la fecha, hora y medico ingresados");
                default:
                    throw new InvalidCastException();
            }
        }
        public TurnoDto MapToDto(TTurno t) // mapeo el modelo de la base de datos al dto
        {
            return new TurnoDto
            {
                Paciente = t.Paciente,
                Estado = t.Estado
            };
        }

        public async Task<ResponseBase> GetAll()
        {
            List<TTurno>? turnos = await _repo.GetAll(); // llamo al metodo del repositorio para traer todos los medicos
            if (turnos != null && turnos.Count > 0)
            {
                return new ResponseBase(200, "turnos encontrados", turnos.Select(m => MapToDto(m)).ToList());// si hay medicos, mapeo cada medico al dto y lo devuelvo
                //basicammente hago un select el cual despues lo paso a lista 

            }
            else
            {
                return new ResponseBase(404, "No se encontraron medicos");
            }
        }



        public async Task<TTurno?> GetById(int id)
        {
            return await _repo.GetById(id);
        }





        //public async Task<ResponseBase> Delete(int id)
        //{
        //    TTurno? turno = await _repo.GetById(id);

        //    if (turno != null)
        //    {
        //        if (turno.Estado != "Cancelado")
        //        {
        //            if (await _repo.ActualizarEstado(id, "Cancelado"))
        //            {
        //                return new ObjectResult(new ResponseBase(204, "Envio cancelado con Exito", turno));
        //            }
        //            else { return new ObjectResult(new ResponseBase(400, "Error al Cancelar el Envio", turno)); }
        //        }
        //        else { return new ObjectResult(new ResponseBase(400, "El Envio ya se encuentra Cancelado", turno)); }
        //    }
        //    else { return new ObjectResult(new ResponseBase(404, "No se Encontro un Envio con ese ID")); }

        //}




    }
}
