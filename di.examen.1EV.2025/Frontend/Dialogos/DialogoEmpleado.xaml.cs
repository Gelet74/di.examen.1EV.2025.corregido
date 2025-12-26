using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen._1EV._2025.MVVM;
using Microsoft.Extensions.Logging.Abstractions;
using System.Windows;

namespace di.examen._1EV._2025.Frontend.Dialogos
{
    public partial class DialogoEmpleado : Window
    {
        private JardineriaContext _context;
        private EmpleadoRepository _empleadoRepository;
        private OficinaRepository _oficinaRepository;

        public DialogoEmpleado()
        {
            InitializeComponent();

            _context = new JardineriaContext();

            // Repositorios con logger nulo (para evitar el error del constructor)
            _empleadoRepository = new EmpleadoRepository(
                _context,
                NullLogger<GenericRepository<Empleado>>.Instance
            );

            _oficinaRepository = new OficinaRepository(
                _context,
                NullLogger<GenericRepository<Oficina>>.Instance
            );

            // Asignar ViewModel
            DataContext = new MVEmpleado(_empleadoRepository, _oficinaRepository);
        }

        private async void ventanaEmpleado_Loaded(object sender, RoutedEventArgs e)
        {
          await (DataContext as MVEmpleado).Inicializa();
        }

        private async void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            bool ok = await (DataContext as MVEmpleado).GuardarAsync();
            if (ok)
                this.DialogResult = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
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
    }
}