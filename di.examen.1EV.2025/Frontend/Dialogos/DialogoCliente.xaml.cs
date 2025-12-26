using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen._1EV._2025.MVVM;
using Microsoft.Extensions.Logging.Abstractions;
using System.Windows;

namespace di.examen._1EV._2025.Frontend.Dialogos
{
    /// <summary>
    /// Lógica de interacción para DialogoCliente.xaml
    /// </summary>
    public partial class DialogoCliente : Window
    {
        private JardineriaContext _context;
        private EmpleadoRepository _empleadoRepository;
        private ClienteRepository _clienteRepository;
        public DialogoCliente()
        {
            InitializeComponent();
            _context = new JardineriaContext();
            _clienteRepository = new ClienteRepository(_context, NullLogger<GenericRepository<Cliente>>.Instance);
            
            DataContext = new MVCliente(_clienteRepository, new EmpleadoRepository(_context, NullLogger<GenericRepository<Empleado>>.Instance));
        }

        private async void ventanaCliente_Loaded(object sender, RoutedEventArgs e)
        {
            await(DataContext as MVCliente).Inicializa();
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

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private async void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as MVCliente;
            if (vm == null)
            {
                MessageBox.Show("DataContext es null");
                return;
            }

            bool ok = await vm.GuardarAsync();

            if (ok)
            {
                this.DialogResult = true;
            }
            else
            {
                MessageBox.Show("No se pudo guardar el cliente. Revisa los datos.");
            }
        }

    }
}
