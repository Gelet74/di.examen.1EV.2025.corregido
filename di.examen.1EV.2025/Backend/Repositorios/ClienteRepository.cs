using di.examen._1EV._2025.Backend.Modelos;
using Microsoft.Extensions.Logging;
using NLog;

namespace di.examen._1EV._2025.Backend.Repositorios
{
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private JardineriaContext _context;
        public ClienteRepository(JardineriaContext context, ILogger<GenericRepository<Cliente>> logger) : base(context, logger)
        {
            _context = context;
        }

        // Métodos específicos de Cliente aquí. Usa QueryAsync para consultas personalizadas.
        public List<string> getCiudades()
        {
            var ciu = from cli in _context.Clientes
                      group cli by cli.Ciudad into c
                      select c.Key;
            return ciu.ToList();
        }

       
        public async Task<int> GetLastCodigoClienteAsync()
        {
            Logger.Info("GetLastCodigoClienteAsync: buscando máximo CodigoCliente");
            try
            {
                int codigo;
                var list = await QueryAsync(q => q.OrderByDescending(e => e.CodigoCliente).Take(1)).ConfigureAwait(false);
                var first = list.FirstOrDefault();
                if (first == null)
                {
                    codigo = 0;
                    Logger.Info("GetLastCodigoClientesync: no hay clientes, se asigna CodigoCliente={0}", codigo);
                }
                else { codigo = first.CodigoCliente; }
                return codigo;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "GetLastCodigoClienteAsync fallo.");
                throw;
            }
        }
    }
}
