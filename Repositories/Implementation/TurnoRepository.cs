using Microsoft.EntityFrameworkCore;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;

namespace TurnosConsultorioMedico.Repositories.Implementation
{
    public class TurnoRepository : ITurnoRepository
    {
        //primero, hacemos las inyecciones de dependencias
        private readonly TurnosContext _context;
        private readonly DbSet<TTurno> _turnos;
        private readonly DbSet<TDetallesTurno> _detallesTurnos;

        //ahora el constructor donde inyectamos el contexto
        //aca hago la inyeccion de dependencias, pongo el Context como parametro del constructor porque es la dependencia que necesito parqa crear los dbset
        public TurnoRepository(TurnosContext context) 
        {
             _context = context;
            _turnos = _context.Set<TTurno>();//aca el set es para obtener la tabla de la base de datos
            _detallesTurnos = _context.Set<TDetallesTurno>();
        }
        public async Task<int> GetCantidadTurnos(string fecha, string hora, int matricula)
        {
            return await _detallesTurnos // uso el dbset de detalles turnos para hacer la consulta, porque ahi se guardan los turnos con fecha, hora y matricula
                .CountAsync(d => d.Fecha == fecha && d.Hora == hora && d.Matricula == matricula);// uso el metodo countasync para contar los registros que cumplen
                                                                                                 // con la condicion que le paso por parametro
                  // d es cada registro de la tabla, donde comparo los campos fecha, hora y matricula con los parametros que me pasan

        }

        public async Task<bool> Post(TTurno turno)
        {
            await _turnos.AddAsync(turno); // agrego el turno al dbset de turnos el add es para agregar un registro
            return await _context.SaveChangesAsync() > 0; // guardo los cambios en la base de datos y retorno true si se guardo correctamente (>0 es que se guardo al menos un registro)
        }

        public async Task<List<TTurno>?> GetAll()
        {
            return await _turnos.AsNoTracking().Include(t => t.TDetallesTurnos).ToListAsync(); // traigo todos los turnos con sus detalles
        }

        public async Task<TTurno?> GetById(int id)
        {
            TTurno? turno = await _context.TTurnos.FindAsync(id);
            return turno;
        }

        //public async Task<bool> ActualizarEstado(int id, string nuevoEstado)
        //{
        //    try
        //    {
        //        TTurno? turno = await _turnos.FirstOrDefaultAsync(e => e.Id == id);
        //        if (turno != null)
        //        {
        //            turno.Estado = nuevoEstado;
        //            return await _context.SaveChangesAsync() > 0;
        //        }
        //        else { return false; }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error: " + ex.Message);
        //        return false;
        //        throw;
        //    }
        //}

        //public async Task<bool> Put(TTurno t)
        //{
        //    try
        //    {
        //        Factura? factura = await _dbContext.Facturas.FindAsync(f.NroFactura);

        //        if (factura != null)
        //        {
        //            if (!string.IsNullOrEmpty(f.Cliente))
        //                factura.Cliente = f.Cliente;
        //            if (f.IdFormaPago > 0)
        //                factura.IdFormaPago = f.IdFormaPago;

        //            return await _dbContext.SaveChangesAsync() > 0;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error al Ejecutar la Operacion: " + ex.Message);
        //        return false;
        //    }
        //}




        public async Task<bool> ValidarExistencia(int id)
        //{
        //    if (await _facturaRepo.GetById(id) != null) { return true; }
        //    else { return false; }
        //}


        //    public async Task<int> Put(Factura f)
        //    {
        //        if (await ValidarExistencia(f.NroFactura))
        //        {
        //            if (await _formasPagoRepo.GetById(f.IdFormaPago) != null)
        //            {
        //                if (await _facturaRepo.Put(f))
        //                {
        //                    return 1;
        //                }
        //                else { return 2; }
        //            }
        //            else { return 4; }
        //        }
        //        else { return 3; }
        //    }
        //}
    }
}
