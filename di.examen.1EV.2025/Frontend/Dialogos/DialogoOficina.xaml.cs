using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen._1EV._2025.MVVM;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace di.examen._1EV._2025.Frontend.Dialogos
{
    /// <summary>
    /// Lógica de interacción para DialogoOficina.xaml
    /// </summary>
    public partial class DialogoOficina : Window
    {
        private JardineriaContext _context;
        private OficinaRepository _oficinaRepository;

        public DialogoOficina()
        {
            InitializeComponent();

            _context = new JardineriaContext();

            _oficinaRepository = new OficinaRepository(
              _context,
              NullLogger<GenericRepository<Oficina>>.Instance
          );
                        
            DataContext = new MVOficina(_oficinaRepository);
        }

        private async void ventanaOficina_Loaded(object sender, RoutedEventArgs e)
        {
            await(DataContext as MVOficina).Inicializa();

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
        private async void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            bool ok = await (DataContext as MVOficina).GuardarAsync();
            if (ok)
                this.DialogResult = true;
        }
        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
