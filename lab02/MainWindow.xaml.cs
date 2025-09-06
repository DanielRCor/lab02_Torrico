using System.Windows;

namespace SistemaTransporte
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text;
            string password = txtPassword.Password;

            // Validación de credenciales
            if (ValidarCredenciales(usuario, password))
            {
                // Credenciales correctas - abrir menú principal
                MenuPrincipal menuPrincipal = new MenuPrincipal();
                menuPrincipal.Show();
                this.Close();
            }
            else
            {
                // Credenciales incorrectas - mostrar mensaje de validación
                lblMensaje.Text = "Usuario o contraseña incorrectos. Intente nuevamente.";
                txtPassword.Password = "";
                txtUsuario.Focus();
            }
        }

        private bool ValidarCredenciales(string usuario, string password)
        {
            // Aquí puedes implementar tu lógica de validación
            // Por ejemplo, validar contra una base de datos
            // Para este ejemplo, usaremos credenciales predeterminadas
            return usuario == "admin" && password == "123456";
        }
    }
}