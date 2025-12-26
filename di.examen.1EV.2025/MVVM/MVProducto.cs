using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen_1EV._2025.MVVM.Base;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace di.examen._1EV._2025.MVVM
{
    internal class MVProducto : MVBase
    {
        private readonly ProductoRepository _productoRepository;

        public MVProducto(ProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }
        private string _gama;
        public string Gama
        {
            get => _gama;
            set => SetProperty(ref _gama, value);
        }
        private string _dimensiones;
        public string Dimensiones
        {
            get => _dimensiones;
            set => SetProperty(ref _dimensiones, value);
        }
        private string _proveedor;  
        public string Proveedor
        {
            get => _proveedor;
            set => SetProperty(ref _proveedor, value);
        }
        private string _descripcion;
        public string Descripcion
        {
            get => _descripcion;
            set => SetProperty(ref _descripcion, value);
        }
        private short _cantidadEnStock;
        public short CantidadEnStock
        {
            get => _cantidadEnStock;
            set => SetProperty(ref _cantidadEnStock, value);
        }
        private List<Gamasproducto> _listaGama;

        public List<Gamasproducto> ListaGamas
        {
             get => _listaGama;
            set => SetProperty(ref _listaGama, value);
        }
        private decimal _precioVenta;
        public decimal PrecioVenta
        {
            get => _precioVenta;
            set => SetProperty(ref _precioVenta, value);
        }
        private decimal _precioProveedor;
        public decimal PrecioProveedor
        {
            get => _precioProveedor;
            set => SetProperty(ref _precioProveedor, value);
        }

        public async Task Inicializa()
        {
            ListaGamas = await _productoRepository.GetGamasAsync();
            LimpiarCampos();
        }
        public void LimpiarCampos()
        {
            Nombre = "";
            Gama = "";
            Dimensiones = "";
            Proveedor = "";
            Descripcion = "";
            CantidadEnStock = 0;
            PrecioVenta = 0;
            PrecioProveedor = 0;
        }

        public async Task<bool> ValidarProductoAsync()
        {
            if (string.IsNullOrWhiteSpace(Nombre)) return false;
            if (Nombre.Length > 70) return false;
            if (string.IsNullOrWhiteSpace(Gama)) return false;
            if (Gama.Length > 50) return false;
            if (!string.IsNullOrEmpty(Dimensiones) && Dimensiones.Length > 25) return false;
            if (!string.IsNullOrEmpty(Proveedor) && Proveedor.Length > 50) return false;
            if (CantidadEnStock <= 0) return false;
            if (PrecioVenta <= 0) return false;
            return true;
        }

        public async Task<bool> GuardarAsync()
        {
            try
            {
                
                bool esValido = await ValidarProductoAsync();
                if (!esValido) return false;
                string codigo = _productoRepository.getId(Gama);

                Producto nuevoProducto = new Producto
                {
                    CodigoProducto = codigo,
                    Nombre = Nombre,
                    Gama = Gama,
                    Dimensiones = Dimensiones,
                    Proveedor = Proveedor,
                    Descripcion = Descripcion,
                    CantidadEnStock = CantidadEnStock,
                    PrecioVenta = PrecioVenta,
                    PrecioProveedor = PrecioProveedor
                };
                await _productoRepository.AddAsync(nuevoProducto);
                LimpiarCampos();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
