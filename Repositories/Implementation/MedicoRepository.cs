using Microsoft.EntityFrameworkCore;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;

namespace TurnosConsultorioMedico.Repositories.Implementation
{
    public class MedicoRepository : IMedicoRepository
    {
        private readonly TurnosContext _context;
        private readonly DbSet<TMedico> _medicos;
        public MedicoRepository(TurnosContext context)
        {
            _context = context;
            _medicos = _context.Set<TMedico>();
        }
       public async Task<List<TMedico>?> GetAllMedicos()
        {
            return await _medicos.AsNoTracking().ToListAsync();// el asnotracking es para que no haga seguimiento de los cambios en los objetos,
                                                               // porque solo quiero leer los datos el seguimiento es para cuando quiero modificar los datos
        }
    }
}
