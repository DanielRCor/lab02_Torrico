using System.Windows;

namespace SistemaTransporte
{
    public partial class MenuPrincipal : Window
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnIngresos_Click(object sender, RoutedEventArgs e)
        {
            // Abrir ventana de ingresos
            // RegistroIngresos ventana = new RegistroIngresos();
            // ventana.Show();
            MessageBox.Show("Funcionalidad de Ingresos - En desarrollo", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSalidas_Click(object sender, RoutedEventArgs e)
        {
            // Abrir ventana de registro de salidas
            RegistroSalidas ventana = new RegistroSalidas();
            ventana.ShowDialog();
        }

        private void btnConductores_Click(object sender, RoutedEventArgs e)
        {
            // Abrir ventana de conductores
            ListaConductores ventana = new ListaConductores();
            ventana.ShowDialog();
        }

        private void btnTransportistas_Click(object sender, RoutedEventArgs e)
        {
            // Abrir ventana de transportistas
            // ListaTransportistas ventana = new ListaTransportistas();
            // ventana.ShowDialog();
            MessageBox.Show("Funcionalidad de Transportistas - En desarrollo", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnCamiones_Click(object sender, RoutedEventArgs e)
        {
            // Abrir ventana de camiones
            RegistroCamiones ventana = new RegistroCamiones();
            ventana.ShowDialog();
        }

        private void btnProductos_Click(object sender, RoutedEventArgs e)
        {
            // Abrir ventana de productos
            // ListaProductos ventana = new ListaProductos();
            // ventana.ShowDialog();
            MessageBox.Show("Funcionalidad de Productos - En desarrollo", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnReporteCargas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reporte de Cargas - En desarrollo", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnReporteIngresos_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reporte de Ingresos - En desarrollo", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnReporteSalidas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reporte de Salidas - En desarrollo", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro que desea salir del sistema?",
                                       "Confirmar Salida",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}