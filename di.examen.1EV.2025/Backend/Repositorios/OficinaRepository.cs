using di.examen._1EV._2025.Backend.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace di.examen._1EV._2025.Backend.Repositorios
{
    public class OficinaRepository : GenericRepository<Oficina>, IOficinaRepository
    {
        public OficinaRepository(JardineriaContext context, ILogger<GenericRepository<Oficina>> logger) : base(context, logger)
        {
        }
        public async Task<Oficina?> GetByCodigoAsync(string codigo) 
        { 
            return await FirstOrDefaultAsync(o => o.CodigoOficina == codigo); 
        }
    }
}
