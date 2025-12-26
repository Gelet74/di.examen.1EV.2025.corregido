using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen._1EV._2025.MVVM;
using Microsoft.Extensions.Logging.Abstractions;
using System.Windows;

namespace di.examen._1EV._2025.Frontend.Dialogos
{
    /// <summary>
    /// Lógica de interacción para DialogoPedido.xaml
    /// </summary>
    public partial class DialogoPedido : Window
    {
        private JardineriaContext _context;
        private PedidoRepository _pedidoRepository;
        private ClienteRepository _clienteRepository;
        public DialogoPedido()
        {
            InitializeComponent();
            _context = new JardineriaContext();

            _pedidoRepository = new PedidoRepository(
            _context,
             NullLogger<GenericRepository<Pedido>>.Instance);

            _clienteRepository = new ClienteRepository(
            _context,
            NullLogger<GenericRepository<Cliente>>.Instance);


            DataContext = new MVPedido(_pedidoRepository, _clienteRepository);
        }

        private void btnMin_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnMax_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Normal
                ? WindowState.Maximized
                : WindowState.Normal;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void ventanaPedido_Loaded(object sender, RoutedEventArgs e)
        {
            await(DataContext as MVPedido).Inicializa();
        }
        private async void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            bool ok = await (DataContext as MVPedido).GuardarAsync();
            if (ok)
                this.DialogResult = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
