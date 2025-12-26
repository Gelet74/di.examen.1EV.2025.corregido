using di.examen._1EV._2025.Frontend.Dialogos;
using System.Windows;

namespace di.examen._1EV._2025
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnEmpleados_Click(object sender, RoutedEventArgs e)
        {
            new DialogoEmpleado().ShowDialog();

        }

        private void btnMin_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnMax_Click(object sender, RoutedEventArgs e)
        {
            if(this.WindowState == WindowState.Normal)
            {
                this.WindowState = WindowState.Maximized;
            }
            else
            {
                this.WindowState = WindowState.Normal;
            }
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnOficinas_Click(object sender, RoutedEventArgs e)
        {
            new DialogoOficina().ShowDialog();
        }

        private void Pedidos_Click(object sender, RoutedEventArgs e)
        {
            new DialogoPedido().ShowDialog();
        }

        private void btnProductos_Click(object sender, RoutedEventArgs e)
        {
            new DialogoProducto().ShowDialog();
        }

        private void btnClientes_Click(object sender, RoutedEventArgs e)
        {
            new DialogoCliente().ShowDialog();
        }
    }
}