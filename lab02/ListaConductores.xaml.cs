using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace SistemaTransporte
{
    public partial class ListaConductores : Window
    {
        public ObservableCollection<Conductor> Conductores { get; set; }
        private int _siguienteId = 1;

        public ListaConductores()
        {
            InitializeComponent();
            Conductores = new ObservableCollection<Conductor>();
            dgConductores.ItemsSource = Conductores;

            // Agregar algunos datos de ejemplo
            CargarDatosEjemplo();
        }

        private void CargarDatosEjemplo()
        {
            Conductores.Add(new Conductor
            {
                Id = _siguienteId++,
                PesoMaximo = 15000,
                Placa = "ABC-123",
                PesoVacio = 3500,
                FechaRegistro = DateTime.Now.AddDays(-10)
            });

            Conductores.Add(new Conductor
            {
                Id = _siguienteId++,
                PesoMaximo = 20000,
                Placa = "DEF-456",
                PesoVacio = 4200,
                FechaRegistro = DateTime.Now.AddDays(-5)
            });

            Conductores.Add(new Conductor
            {
                Id = _siguienteId++,
                PesoMaximo = 12000,
                Placa = "GHI-789",
                PesoVacio = 3000,
                FechaRegistro = DateTime.Now.AddDays(-2)
            });
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (ValidarFormulario())
            {
                var nuevoConductor = new Conductor
                {
                    Id = _siguienteId++,
                    PesoMaximo = double.Parse(txtPesoMaximo.Text),
                    Placa = txtPlaca.Text.ToUpper(),
                    PesoVacio = double.Parse(txtPesoVacio.Text),
                    FechaRegistro = DateTime.Now
                };

                Conductores.Add(nuevoConductor);

                MessageBox.Show("Conductor agregado exitosamente.", "Éxito",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                LimpiarFormulario();
            }
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var conductor = button?.Tag as Conductor;

            if (conductor != null)
            {
                // Cargar datos en el formulario para edición
                txtPesoMaximo.Text = conductor.PesoMaximo.ToString();
                txtPlaca.Text = conductor.Placa;
                txtPesoVacio.Text = conductor.PesoVacio.ToString();

                // Cambiar el botón agregar por actualizar temporalmente
                btnAgregar.Content = "ACTUALIZAR";
                btnAgregar.Background = System.Windows.Media.Brushes.Orange;
                btnAgregar.Tag = conductor; // Guardar referencia al conductor
            }
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var conductor = button?.Tag as Conductor;

            if (conductor != null)
            {
                var result = MessageBox.Show($"¿Está seguro que desea eliminar el conductor con placa {conductor.Placa}?",
                                           "Confirmar Eliminación",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Conductores.Remove(conductor);
                    MessageBox.Show("Conductor eliminado exitosamente.", "Éxito",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private bool ValidarFormulario()
        {
            // Validar Peso Máximo
            if (string.IsNullOrEmpty(txtPesoMaximo.Text))
            {
                MessageBox.Show("Debe ingresar el peso máximo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoMaximo.Focus();
                return false;
            }

            if (!double.TryParse(txtPesoMaximo.Text, out double pesoMaximo) || pesoMaximo <= 0)
            {
                MessageBox.Show("El peso máximo debe ser un valor numérico mayor a cero.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoMaximo.Focus();
                return false;
            }

            // Validar Placa
            if (string.IsNullOrEmpty(txtPlaca.Text))
            {
                MessageBox.Show("Debe ingresar la placa.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPlaca.Focus();
                return false;
            }

            string placaPattern = @"^[A-Z]{3}[-]?[0-9]{3}$";
            if (!Regex.IsMatch(txtPlaca.Text.ToUpper(), placaPattern))
            {
                MessageBox.Show("La placa debe tener el formato ABC-123 o ABC123.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPlaca.Focus();
                return false;
            }

            // Validar que la placa no exista (solo para nuevos registros)
            if (btnAgregar.Content.ToString() == "AGREGAR")
            {
                if (Conductores.Any(c => c.Placa.ToUpper() == txtPlaca.Text.ToUpper()))
                {
                    MessageBox.Show("Ya existe un conductor con esta placa.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPlaca.Focus();
                    return false;
                }
            }

            // Validar Peso Vacío
            if (string.IsNullOrEmpty(txtPesoVacio.Text))
            {
                MessageBox.Show("Debe ingresar el peso vacío.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoVacio.Focus();
                return false;
            }

            if (!double.TryParse(txtPesoVacio.Text, out double pesoVacio) || pesoVacio <= 0)
            {
                MessageBox.Show("El peso vacío debe ser un valor numérico mayor a cero.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoVacio.Focus();
                return false;
            }

            if (pesoVacio >= pesoMaximo)
            {
                MessageBox.Show("El peso vacío debe ser menor al peso máximo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoVacio.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            txtPesoMaximo.Clear();
            txtPlaca.Clear();
            txtPesoVacio.Clear();

            // Restaurar el botón agregar
            btnAgregar.Content = "AGREGAR";
            btnAgregar.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#FF27AE60");
            btnAgregar.Tag = null;

            txtPesoMaximo.Focus();
        }
    }

    // Clase modelo para Conductor
    public class Conductor
    {
        public int Id { get; set; }
        public double PesoMaximo { get; set; }
        public string Placa { get; set; }
        public double PesoVacio { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}