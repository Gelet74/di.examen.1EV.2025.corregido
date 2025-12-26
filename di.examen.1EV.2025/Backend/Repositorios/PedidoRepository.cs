using di.examen._1EV._2025.Backend.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NLog;

namespace di.examen._1EV._2025.Backend.Repositorios
{
    public class PedidoRepository : GenericRepository<Pedido>, IPedidoRepository
    {
        private JardineriaContext _context;
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        private List<string> estados = new List<string> { "Entregado", "Rechazado", "Pendiente" };
        public PedidoRepository(JardineriaContext context, ILogger<GenericRepository<Pedido>> logger) : base(context, logger)
        {
            _context = context;
        }

        // Métodos específicos de Pedido aquí.
        /// <summary>
        /// Obtiene el mayor CódigoEmpleado actualmente en la tabla Empleados.
        /// </summary>
        /// <returns>El código si la tabla no está vacía, cero en caso contrario</returns>
        public async Task<int> GetLastCodigoPedidoAsync()
        {
            Logger.Info("GetLastCodigoPedidoAsync: buscando máximo CodigoPedido");
            try
            {
                int codigo;
                var list = await QueryAsync(q => q.OrderByDescending(e => e.CodigoPedido).Take(1)).ConfigureAwait(false);
                var first = list.FirstOrDefault();
                if (first == null)
                {
                    codigo = 0;
                    Logger.Info("GetLastCodigoPedidoAsync: no hay pedidos, se asigna CodigoPedido={0}", codigo);
                }
                else { codigo = first.CodigoPedido; }
                return codigo;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "GetLastCodigoPedidoAsync fallo.");
                throw;
            }
        }
        public List<string> listaEstados
        {
            get
            {
                return estados;
            }
        }
    }
}
