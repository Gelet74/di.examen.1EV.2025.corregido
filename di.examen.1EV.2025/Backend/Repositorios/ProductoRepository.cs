using di.examen._1EV._2025.Backend.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace di.examen._1EV._2025.Backend.Repositorios
{
    /// <summary>
    /// Implementación del repositorio para Producto, reutiliza GenericRepository.
    /// </summary>
    public class ProductoRepository : GenericRepository<Producto>, IProductoRepository
    {
        private JardineriaContext _context;
        private List<Producto> listaProductos;
        public ProductoRepository(JardineriaContext context, ILogger<GenericRepository<Producto>> logger) : base(context, logger)
        {
            _context = context;
            listaProductos = new List<Producto>();
        }

        // Implementa aquí métodos específicos usando QueryAsync si es necesario.
        public string getId(string gamaPro)
        {
            string idProducto = "";
            // Obtenemos los productos por gama 
            getProductosPorGama(gamaPro);
            // Obtenemos los dos primeros caracteres y añadimos el guión
            idProducto = gamaPro.Substring(0, 2) + "-";
            idProducto = idProducto + getUltimoNumero().ToString();
            return idProducto.ToUpper();
        }
        private void getProductosPorGama(string gamaPro)
        {
            listaProductos = _context.Set<Producto>().Where(p => p.GamaNavigation.Gama.Equals(gamaPro)).ToList();
        }

        public async Task<List<Gamasproducto>> GetGamasAsync()
        {
            return await _context.Gamasproductos.ToListAsync();
        }


        private int getUltimoNumero()
        {
            int max = 0;
            int numaux = 0;
            string[] palabras;
            foreach (Producto p in listaProductos)
            {
                palabras = p.CodigoProducto.Split('-');
                if (palabras.Length > 1)
                {
                    numaux = Int32.Parse(palabras[1]);
                }
                else
                {
                    numaux = Int32.Parse(p.CodigoProducto);
                }
                if (numaux > max)
                    max = numaux;
            }
            return max + 1;
        }
    }
}
