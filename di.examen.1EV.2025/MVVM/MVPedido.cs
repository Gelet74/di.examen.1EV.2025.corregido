using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen_1EV._2025.MVVM.Base;

namespace di.examen._1EV._2025.MVVM
{
    internal class MVPedido : MVBase
    {
        private readonly PedidoRepository _pedidoRepository;
        private readonly ClienteRepository _clienteRepository;
        public MVPedido(PedidoRepository pedidoRepository, ClienteRepository clienteRepository)
        {
                _pedidoRepository = pedidoRepository;
                _clienteRepository = clienteRepository;
        }

        public async Task Inicializa()
        {
            ListaPedidos = await _pedidoRepository.GetAllAsync();
            ListaClientes = await _clienteRepository.GetAllAsync();
            LimpiarCampos();
        }
     
        private DateTime _fechaPedido;
        public DateTime FechaPedido
        {
            get => _fechaPedido;
            set => SetProperty(ref _fechaPedido, value);
        }
        private DateTime _fechaEntrega;
        public DateTime FechaEntrega
        {
            get => _fechaEntrega;
            set => SetProperty(ref _fechaEntrega, value);
        }
        private DateTime _fechaEsperada;
        public DateTime FechaEsperada
        {
            get => _fechaEsperada;
            set => SetProperty(ref _fechaEsperada, value);
        }

        private string _estado;
        public string Estado
        {
            get => _estado;
            set => SetProperty(ref _estado, value);
        }

        private string _comentarios;
        public string Comentarios
        {
            get => _comentarios;
            set => SetProperty(ref _comentarios, value);
        }
        private Cliente _clienteSeleccionado;
        public Cliente ClienteSeleccionado
        {
            get => _clienteSeleccionado;
            set => SetProperty(ref _clienteSeleccionado, value);
        }

        public List<string> ListaEstados
        {
            get => _pedidoRepository.listaEstados;
        }

        private List<Pedido> _listaPedidos;
        public List<Pedido> ListaPedidos
        {
            get => _listaPedidos;
            set => SetProperty(ref _listaPedidos, value);
        }
        private List<Cliente> _listaClientes;
        public List<Cliente> ListaClientes
        {
            get => _listaClientes;
            set => SetProperty(ref _listaClientes, value);
        }

        public void LimpiarCampos()
        {
            FechaPedido = DateTime.Now;
            FechaEntrega = DateTime.Now;
            FechaEsperada = DateTime.Now;
            Estado = "";
            Comentarios = "";
            ClienteSeleccionado = null;
        }

        public async Task<bool> ValidarPedidoAsync()
        {
            if (FechaPedido == default(DateTime)) return false;
            if (FechaEsperada == default(DateTime)) return false;
            if (string.IsNullOrWhiteSpace(Estado)) return false;
            if (ClienteSeleccionado == null) return false;
            return true;
        }

        public async Task<bool> GuardarAsync()
        {
            if (!await ValidarPedidoAsync())
                return false;

            int nuevoCodigo = await _pedidoRepository.GetLastCodigoPedidoAsync() + 1;
            Pedido nuevoPedido = new Pedido
            {   
                CodigoPedido = nuevoCodigo,
                FechaPedido = FechaPedido,
                FechaEsperada = FechaEsperada,
                FechaEntrega = FechaEntrega,
                Estado = Estado,
                Comentarios = Comentarios,
                CodigoCliente = ClienteSeleccionado.CodigoCliente
            };
            await _pedidoRepository.AddAsync(nuevoPedido);
            return true;
        }

    }
}
