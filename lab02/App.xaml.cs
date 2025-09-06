using System.Windows;

namespace SistemaTransporte
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Configuraciones adicionales de la aplicación si es necesario
            // Por ejemplo, configurar la cultura, temas, etc.
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

            // Limpiar recursos si es necesario antes de cerrar la aplicación
        }
    }
}