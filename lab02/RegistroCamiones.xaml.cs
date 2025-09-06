using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace SistemaTransporte
{
    public partial class RegistroCamiones : Window
    {
        public RegistroCamiones()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (ValidarFormulario())
            {
                // Aquí puedes implementar la lógica para guardar en base de datos
                MessageBox.Show($"Camión registrado exitosamente:\n\n" +
                              $"Placa: {txtPlaca.Text}\n" +
                              $"Peso Máximo: {txtPesoMaximo.Text} Kg\n" +
                              $"Peso Vacío: {txtPesoVacio.Text} Kg\n" +
                              $"Estado: {((ComboBoxItem)cmbEstado.SelectedItem).Content}",
                              "Éxito",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                LimpiarFormulario();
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
                MessageBox.Show("Debe ingresar el peso máximo del camión.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                MessageBox.Show("Debe ingresar la placa del camión.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPlaca.Focus();
                return false;
            }

            // Validar formato de placa peruana (ABC-123 o ABC123)
            string placaPattern = @"^[A-Z]{3}[-]?[0-9]{3}$";
            if (!Regex.IsMatch(txtPlaca.Text, placaPattern))
            {
                MessageBox.Show("La placa debe tener el formato ABC-123 o ABC123.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPlaca.Focus();
                return false;
            }

            // Validar Peso Vacío
            if (string.IsNullOrEmpty(txtPesoVacio.Text))
            {
                MessageBox.Show("Debe ingresar el peso vacío del camión.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoVacio.Focus();
                return false;
            }

            if (!double.TryParse(txtPesoVacio.Text, out double pesoVacio) || pesoVacio <= 0)
            {
                MessageBox.Show("El peso vacío debe ser un valor numérico mayor a cero.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoVacio.Focus();
                return false;
            }

            // Validar que el peso vacío sea menor al peso máximo
            if (pesoVacio >= pesoMaximo)
            {
                MessageBox.Show("El peso vacío debe ser menor al peso máximo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoVacio.Focus();
                return false;
            }

            // Validar Estado
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un estado para el camión.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbEstado.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            txtPesoMaximo.Clear();
            txtPlaca.Clear();
            txtPesoVacio.Clear();
            cmbEstado.SelectedIndex = 0; // Seleccionar "Activo" por defecto

            txtPesoMaximo.Focus();
        }
    }
}