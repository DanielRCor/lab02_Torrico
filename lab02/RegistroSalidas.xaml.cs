using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SistemaTransporte
{
    public partial class RegistroSalidas : Window
    {
        private int _numeroConsecutivo = 1;

        public RegistroSalidas()
        {
            InitializeComponent();
            InicializarFormulario();
            ConfigurarEventos();
        }

        private void InicializarFormulario()
        {
            // Establecer fecha y hora actual
            dpFechaHora.SelectedDate = DateTime.Now;
            EstablecerHoraActual();

            // Seleccionar primeros items por defecto
            cmbTipoDocumento.SelectedIndex = 0;
            cmbTipoAuto.SelectedIndex = 0;

            // Enfocar el primer campo
            txtNumeroDocumento.Focus();

            // Actualizar estado inicial
            ActualizarEstadoFormulario();
        }

        private void ConfigurarEventos()
        {
            // Eventos para validación en tiempo real
            txtNumeroDocumento.TextChanged += (s, e) => ActualizarEstadoFormulario();
            txtNombreTransportista.TextChanged += (s, e) => ActualizarEstadoFormulario();
            txtPeso.TextChanged += (s, e) => ActualizarEstadoFormulario();
            txtPesoIngreso.TextChanged += (s, e) => ActualizarEstadoFormulario();
            txtPesoSalida.TextChanged += (s, e) => ActualizarEstadoFormulario();

            // Eventos para ComboBox
            cmbTipoDocumento.SelectionChanged += (s, e) => ActualizarEstadoFormulario();
            cmbTipoAuto.SelectionChanged += (s, e) => ActualizarEstadoFormulario();
            dpFechaHora.SelectedDateChanged += (s, e) => ActualizarEstadoFormulario();
        }

        private void EstablecerHoraActual()
        {
            DateTime ahora = DateTime.Now;
            cmbHora.SelectedIndex = ahora.Hour;
            cmbMinuto.SelectedIndex = ahora.Minute / 15; // Redondear a 15 minutos más cercanos
        }

        private void btnAhora_Click(object sender, RoutedEventArgs e)
        {
            EstablecerHoraActual();
            dpFechaHora.SelectedDate = DateTime.Now;
        }

        private void btnCalcularPeso_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtPesoIngreso.Text, out double pesoIngreso) &&
                double.TryParse(txtPeso.Text, out double pesoTotal))
            {
                double pesoSalida = pesoTotal - pesoIngreso;
                txtPesoSalida.Text = pesoSalida.ToString("F2");
                CalcularDiferenciaPeso();
            }
            else
            {
                MessageBox.Show("Ingrese valores válidos para el peso de ingreso y peso total.",
                              "Cálculo de Peso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void txtPesoSalida_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalcularDiferenciaPeso();
            ActualizarEstadoFormulario();
        }

        private void CalcularDiferenciaPeso()
        {
            if (double.TryParse(txtPesoIngreso.Text, out double pesoIngreso) &&
                double.TryParse(txtPesoSalida.Text, out double pesoSalida))
            {
                double diferencia = Math.Abs(pesoSalida - pesoIngreso);
                txtDiferenciaPeso.Text = diferencia.ToString("F2");

                // Cambiar color basado en la diferencia
                if (diferencia > 100) // Si la diferencia es muy alta
                {
                    txtDiferenciaPeso.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238)); // Rojo claro
                    txtDiferenciaPeso.Foreground = new SolidColorBrush(Color.FromRgb(211, 47, 47));
                }
                else if (diferencia > 50)
                {
                    txtDiferenciaPeso.Background = new SolidColorBrush(Color.FromRgb(255, 248, 225)); // Amarillo claro
                    txtDiferenciaPeso.Foreground = new SolidColorBrush(Color.FromRgb(255, 143, 0));
                }
                else
                {
                    txtDiferenciaPeso.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233)); // Verde claro
                    txtDiferenciaPeso.Foreground = new SolidColorBrush(Color.FromRgb(46, 125, 50));
                }
            }
            else
            {
                txtDiferenciaPeso.Clear();
                txtDiferenciaPeso.Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));
                txtDiferenciaPeso.Foreground = new SolidColorBrush(Color.FromRgb(33, 37, 41));
            }
        }

        private void ActualizarEstadoFormulario()
        {
            bool formularioValido = ValidarFormularioSilencioso();

            if (formularioValido)
            {
                lblEstado.Text = "✅ Formulario completo - Listo para guardar";
                lblEstado.Foreground = new SolidColorBrush(Color.FromRgb(46, 125, 50));
                btnGuardar.IsEnabled = true;
                btnImprimir.IsEnabled = true;
            }
            else
            {
                lblEstado.Text = "⚠️ Complete todos los campos requeridos";
                lblEstado.Foreground = new SolidColorBrush(Color.FromRgb(245, 124, 0));
                btnGuardar.IsEnabled = false;
                btnImprimir.IsEnabled = false;
            }
        }

        private bool ValidarFormularioSilencioso()
        {
            return !string.IsNullOrWhiteSpace(txtNumeroDocumento.Text) &&
                   !string.IsNullOrWhiteSpace(txtPeso.Text) &&
                   !string.IsNullOrWhiteSpace(txtNombreTransportista.Text) &&
                   !string.IsNullOrWhiteSpace(txtPesoIngreso.Text) &&
                   !string.IsNullOrWhiteSpace(txtPesoSalida.Text) &&
                   dpFechaHora.SelectedDate.HasValue &&
                   cmbHora.SelectedItem != null &&
                   cmbMinuto.SelectedItem != null &&
                   cmbTipoDocumento.SelectedItem != null &&
                   cmbTipoAuto.SelectedItem != null;
        }

        private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Permitir solo números y punto decimal
            Regex regex = new Regex(@"^[0-9]*\.?[0-9]*$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (ValidarFormulario())
            {
                try
                {
                    // Crear objeto con los datos del formulario
                    var registroSalida = CrearRegistroSalida();

                    // Aquí normalmente guardarías en base de datos
                    // GuardarEnBaseDatos(registroSalida);

                    // Simular guardado exitoso
                    string mensaje = GenerarResumenRegistro(registroSalida);

                    MessageBox.Show($"✅ Registro de salida guardado exitosamente.\n\n{mensaje}",
                                  "Guardado Exitoso",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);

                    // Incrementar número consecutivo para próximo registro
                    _numeroConsecutivo++;

                    // Preguntar si desea limpiar el formulario
                    var result = MessageBox.Show("¿Desea limpiar el formulario para un nuevo registro?",
                                                "Nuevo Registro",
                                                MessageBoxButton.YesNo,
                                                MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        LimpiarFormulario();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar el registro: {ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
        }

        private RegistroSalidaModel CrearRegistroSalida()
        {
            return new RegistroSalidaModel
            {
                NumeroRegistro = _numeroConsecutivo,
                TipoDocumento = ((ComboBoxItem)cmbTipoDocumento.SelectedItem).Content.ToString(),
                NumeroDocumento = txtNumeroDocumento.Text.Trim(),
                Peso = double.Parse(txtPeso.Text),
                TipoAuto = ((ComboBoxItem)cmbTipoAuto.SelectedItem).Content.ToString(),
                NombreTransportista = txtNombreTransportista.Text.Trim(),
                FechaHora = CombinarFechaYHora(),
                PesoIngreso = double.Parse(txtPesoIngreso.Text),
                PesoSalida = double.Parse(txtPesoSalida.Text),
                DiferenciaPeso = Math.Abs(double.Parse(txtPesoSalida.Text) - double.Parse(txtPesoIngreso.Text)),
                Observaciones = txtObservaciones.Text.Trim(),
                FechaCreacion = DateTime.Now
            };
        }

        private DateTime CombinarFechaYHora()
        {
            var fecha = dpFechaHora.SelectedDate.Value;
            var hora = int.Parse(((ComboBoxItem)cmbHora.SelectedItem).Content.ToString());
            var minuto = int.Parse(((ComboBoxItem)cmbMinuto.SelectedItem).Content.ToString());

            return new DateTime(fecha.Year, fecha.Month, fecha.Day, hora, minuto, 0);
        }

        private string GenerarResumenRegistro(RegistroSalidaModel registro)
        {
            return $"🚛 Registro N°: {registro.NumeroRegistro:000}\n" +
                   $"📋 Documento: {registro.TipoDocumento} - {registro.NumeroDocumento}\n" +
                   $"👤 Transportista: {registro.NombreTransportista}\n" +
                   $"🚚 Vehículo: {registro.TipoAuto}\n" +
                   $"⚖️ Peso Total: {registro.Peso:F2} Kg\n" +
                   $"📅 Fecha/Hora: {registro.FechaHora:dd/MM/yyyy HH:mm}\n" +
                   $"📊 Diferencia: {registro.DiferenciaPeso:F2} Kg";
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro que desea limpiar todos los campos del formulario?",
                                       "Limpiar Formulario",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                LimpiarFormulario();
            }
        }

        private void btnImprimir_Click(object sender, RoutedEventArgs e)
        {
            if (ValidarFormulario())
            {
                try
                {
                    var registro = CrearRegistroSalida();
                    var reporte = GenerarReporteImpresion(registro);

                    // Aquí implementarías la lógica de impresión real
                    // Por ahora, mostrar vista previa
                    MessageBox.Show($"📄 VISTA PREVIA DE IMPRESIÓN\n\n{reporte}",
                                  "Imprimir Registro",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al generar el reporte: {ex.Message}",
                                  "Error de Impresión",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Complete todos los campos antes de imprimir.",
                              "Formulario Incompleto",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
        }

        private string GenerarReporteImpresion(RegistroSalidaModel registro)
        {
            return $"═══════════════════════════════════════════\n" +
                   $"        REGISTRO DE SALIDA N° {registro.NumeroRegistro:000}\n" +
                   $"═══════════════════════════════════════════\n\n" +
                   $"INFORMACIÓN DEL DOCUMENTO:\n" +
                   $"• Tipo: {registro.TipoDocumento}\n" +
                   $"• Número: {registro.NumeroDocumento}\n\n" +
                   $"INFORMACIÓN DEL TRANSPORTISTA:\n" +
                   $"• Nombre: {registro.NombreTransportista}\n" +
                   $"• Tipo de Vehículo: {registro.TipoAuto}\n\n" +
                   $"INFORMACIÓN DE PESOS:\n" +
                   $"• Peso Total: {registro.Peso:F2} Kg\n" +
                   $"• Peso Ingreso: {registro.PesoIngreso:F2} Kg\n" +
                   $"• Peso Salida: {registro.PesoSalida:F2} Kg\n" +
                   $"• Diferencia: {registro.DiferenciaPeso:F2} Kg\n\n" +
                   $"FECHA Y HORA:\n" +
                   $"• Salida: {registro.FechaHora:dddd, dd 'de' MMMM 'de' yyyy 'a las' HH:mm}\n" +
                   $"• Registro: {registro.FechaCreacion:dd/MM/yyyy HH:mm}\n\n" +
                   $"OBSERVACIONES:\n" +
                   $"{(string.IsNullOrWhiteSpace(registro.Observaciones) ? "Sin observaciones" : registro.Observaciones)}\n\n" +
                   $"═══════════════════════════════════════════\n" +
                   $"        Sistema de Transporte v1.0\n" +
                   $"═══════════════════════════════════════════";
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            if (HayCambiosSinGuardar())
            {
                var result = MessageBox.Show("Hay cambios sin guardar. ¿Está seguro que desea cerrar?",
                                           "Cambios sin Guardar",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }

            this.Close();
        }

        private bool HayCambiosSinGuardar()
        {
            return !string.IsNullOrWhiteSpace(txtNumeroDocumento.Text) ||
                   !string.IsNullOrWhiteSpace(txtPeso.Text) ||
                   !string.IsNullOrWhiteSpace(txtNombreTransportista.Text) ||
                   !string.IsNullOrWhiteSpace(txtPesoIngreso.Text) ||
                   !string.IsNullOrWhiteSpace(txtPesoSalida.Text) ||
                   !string.IsNullOrWhiteSpace(txtObservaciones.Text);
        }

        private bool ValidarFormulario()
        {
            // Validar Tipo de Documento
            if (cmbTipoDocumento.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de documento.",
                              "Validación - Tipo de Documento",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbTipoDocumento.Focus();
                return false;
            }

            // Validar Número de Documento
            if (string.IsNullOrWhiteSpace(txtNumeroDocumento.Text))
            {
                MessageBox.Show("Debe ingresar el número de documento.",
                              "Validación - Número de Documento",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNumeroDocumento.Focus();
                return false;
            }

            if (txtNumeroDocumento.Text.Length < 8)
            {
                MessageBox.Show("El número de documento debe tener al menos 8 caracteres.",
                              "Validación - Número de Documento",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNumeroDocumento.Focus();
                return false;
            }

            // Validar Peso Total
            if (string.IsNullOrWhiteSpace(txtPeso.Text))
            {
                MessageBox.Show("Debe ingresar el peso total.",
                              "Validación - Peso Total",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPeso.Focus();
                return false;
            }

            if (!double.TryParse(txtPeso.Text, out double peso) || peso <= 0)
            {
                MessageBox.Show("El peso total debe ser un valor numérico mayor a cero.",
                              "Validación - Peso Total",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPeso.Focus();
                return false;
            }

            if (peso > 50000) // Límite máximo razonable
            {
                MessageBox.Show("El peso total parece excesivamente alto. Verifique el valor ingresado.",
                              "Validación - Peso Total",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPeso.Focus();
                return false;
            }

            // Validar Tipo de Vehículo
            if (cmbTipoAuto.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de vehículo.",
                              "Validación - Tipo de Vehículo",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbTipoAuto.Focus();
                return false;
            }

            // Validar Nombre del Transportista
            if (string.IsNullOrWhiteSpace(txtNombreTransportista.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del transportista.",
                              "Validación - Transportista",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombreTransportista.Focus();
                return false;
            }

            if (txtNombreTransportista.Text.Length < 3)
            {
                MessageBox.Show("El nombre del transportista debe tener al menos 3 caracteres.",
                              "Validación - Transportista",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombreTransportista.Focus();
                return false;
            }

            // Validar Fecha
            if (!dpFechaHora.SelectedDate.HasValue)
            {
                MessageBox.Show("Debe seleccionar una fecha de salida.",
                              "Validación - Fecha",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                dpFechaHora.Focus();
                return false;
            }

            if (dpFechaHora.SelectedDate.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("La fecha de salida no puede ser futura.",
                              "Validación - Fecha",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                dpFechaHora.Focus();
                return false;
            }

            if (dpFechaHora.SelectedDate.Value.Date < DateTime.Now.Date.AddDays(-30))
            {
                var result = MessageBox.Show("La fecha seleccionada es de hace más de 30 días. ¿Está seguro?",
                                           "Confirmar Fecha",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    dpFechaHora.Focus();
                    return false;
                }
            }

            // Validar Hora
            if (cmbHora.SelectedItem == null || cmbMinuto.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar la hora de salida.",
                              "Validación - Hora",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbHora.Focus();
                return false;
            }

            // Validar Peso de Ingreso
            if (string.IsNullOrWhiteSpace(txtPesoIngreso.Text))
            {
                MessageBox.Show("Debe ingresar el peso de ingreso.",
                              "Validación - Peso de Ingreso",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoIngreso.Focus();
                return false;
            }

            if (!double.TryParse(txtPesoIngreso.Text, out double pesoIngreso) || pesoIngreso <= 0)
            {
                MessageBox.Show("El peso de ingreso debe ser un valor numérico mayor a cero.",
                              "Validación - Peso de Ingreso",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoIngreso.Focus();
                return false;
            }

            // Validar Peso de Salida
            if (string.IsNullOrWhiteSpace(txtPesoSalida.Text))
            {
                MessageBox.Show("Debe ingresar el peso de salida.",
                              "Validación - Peso de Salida",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoSalida.Focus();
                return false;
            }

            if (!double.TryParse(txtPesoSalida.Text, out double pesoSalida) || pesoSalida <= 0)
            {
                MessageBox.Show("El peso de salida debe ser un valor numérico mayor a cero.",
                              "Validación - Peso de Salida",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoSalida.Focus();
                return false;
            }

            // Validar coherencia de pesos
            if (pesoSalida > peso)
            {
                MessageBox.Show("El peso de salida no puede ser mayor al peso total.",
                              "Validación - Coherencia de Pesos",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoSalida.Focus();
                return false;
            }

            if (pesoIngreso > peso)
            {
                MessageBox.Show("El peso de ingreso no puede ser mayor al peso total.",
                              "Validación - Coherencia de Pesos",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPesoIngreso.Focus();
                return false;
            }

            // Validar diferencia excesiva de pesos
            double diferencia = Math.Abs(pesoSalida - pesoIngreso);
            if (diferencia > peso * 0.5) // Si la diferencia es más del 50% del peso total
            {
                var result = MessageBox.Show($"La diferencia de peso ({diferencia:F2} Kg) parece muy alta. ¿Desea continuar?",
                                           "Diferencia de Peso Alta",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return false;
                }
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            // Limpiar campos de texto
            txtNumeroDocumento.Clear();
            txtPeso.Clear();
            txtNombreTransportista.Clear();
            txtPesoIngreso.Clear();
            txtPesoSalida.Clear();
            txtObservaciones.Clear();
            txtDiferenciaPeso.Clear();

            // Restablecer ComboBoxes
            cmbTipoDocumento.SelectedIndex = 0;
            cmbTipoAuto.SelectedIndex = 0;

            // Restablecer fecha y hora actual
            dpFechaHora.SelectedDate = DateTime.Now;
            EstablecerHoraActual();

            // Restablecer colores
            txtDiferenciaPeso.Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));
            txtDiferenciaPeso.Foreground = new SolidColorBrush(Color.FromRgb(33, 37, 41));

            // Enfocar primer campo
            txtNumeroDocumento.Focus();

            // Actualizar estado
            ActualizarEstadoFormulario();
        }

        // Manejar el cierre de la ventana
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (HayCambiosSinGuardar())
            {
                var result = MessageBox.Show("Hay cambios sin guardar. ¿Está seguro que desea cerrar?",
                                           "Cambios sin Guardar",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnClosing(e);
        }
    }

    // Modelo para el registro de salida
    public class RegistroSalidaModel
    {
        public int NumeroRegistro { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public double Peso { get; set; }
        public string TipoAuto { get; set; }
        public string NombreTransportista { get; set; }
        public DateTime FechaHora { get; set; }
        public double PesoIngreso { get; set; }
        public double PesoSalida { get; set; }
        public double DiferenciaPeso { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}