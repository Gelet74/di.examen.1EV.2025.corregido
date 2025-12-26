using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen._1EV._2025.MVVM;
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
    /// Lógica de interacción para DialogoProducto.xaml
    /// </summary>
    public partial class DialogoProducto : Window
    {
        private JardineriaContext _context;
        private ProductoRepository _productoRepository;
        public DialogoProducto()
        {
            InitializeComponent();
            _context = new JardineriaContext();
            _productoRepository = new ProductoRepository(
                _context, 
                Microsoft.Extensions.Logging.Abstractions.NullLogger<GenericRepository<Producto>>.Instance
                );

            DataContext = new MVVM.MVProducto(_productoRepository);
        }

        private async void ventanaProducto_Loaded(object sender, RoutedEventArgs e)
        {
            await (DataContext as MVVM.MVProducto).Inicializa();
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
            bool ok = await(DataContext as MVProducto).GuardarAsync();
            if (ok)
                this.DialogResult = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
