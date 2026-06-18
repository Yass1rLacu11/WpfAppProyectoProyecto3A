using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinReserva.xaml
    /// </summary>
    public partial class WinReserva : Window
    {
        int idUsuarioActual;
        int idVueloActual;

        public WinReserva()
        {
            InitializeComponent();

            MessageBox.Show("Debe seleccionar un vuelo antes de realizar una reserva.",
                            "Aviso",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

            btnConfirmar.IsEnabled = false;
        }

        public WinReserva(int idUsuario, int idVuelo)
        {
            InitializeComponent();

            if (idUsuario <= 0)
            {
                MessageBox.Show("No se recibió un usuario válido. Debe iniciar sesión nuevamente.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);

                btnConfirmar.IsEnabled = false;
                return;
            }

            if (idVuelo <= 0)
            {
                MessageBox.Show("No se recibió un vuelo válido. Debe seleccionar un vuelo.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);

                btnConfirmar.IsEnabled = false;
                return;
            }

            idUsuarioActual = idUsuario;
            idVueloActual = idVuelo;

            lblIdVuelo.Content = idVueloActual.ToString();
            lblFechaReserva.Content = DateTime.Now.ToString("dd/MM/yyyy");

            cmbEstado.SelectedIndex = 0;
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            WinDetalleVuelo ventana = new WinDetalleVuelo(idUsuarioActual, idVueloActual);
            ventana.Show();
            this.Close();
        }

        private void btnConfirmar_Click(object sender, RoutedEventArgs e)
        {
            if (idUsuarioActual <= 0)
            {
                MessageBox.Show("No existe un usuario válido para registrar la reserva.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            if (idVueloActual <= 0)
            {
                MessageBox.Show("No existe un vuelo válido para registrar la reserva.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            string nombrePasajero = txtNombrePasajero.Text.Trim();
            string apellidoPasajero = txtApellidoPasajero.Text.Trim();
            string celularPasajero = txtCelularPasajero.Text.Trim();
            string correoPasajero = txtCorreoPasajero.Text.Trim().ToLower();

            string estado = "";

            if (cmbEstado.SelectedItem != null)
            {
                ComboBoxItem item = (ComboBoxItem)cmbEstado.SelectedItem;
                estado = item.Content.ToString();
            }

            if (!ValidarDatosReserva(nombrePasajero, apellidoPasajero, celularPasajero, correoPasajero, estado))
            {
                return;
            }

            try
            {
                int idReservaGenerada = 0;

                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"INSERT INTO Reserva
                                        (fechaReserva, estado, idUsuario, idVuelo, nombrePasajero, apellidoPasajero, celularPasajero, correoPasajero)
                                        OUTPUT INSERTED.idReserva
                                        VALUES
                                        (@fechaReserva, @estado, @idUsuario, @idVuelo, @nombrePasajero, @apellidoPasajero, @celularPasajero, @correoPasajero)";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@fechaReserva", DateTime.Now.Date);
                        comando.Parameters.AddWithValue("@estado", estado);

                        // Usuario del sistema que está registrando la reserva
                        comando.Parameters.AddWithValue("@idUsuario", idUsuarioActual);

                        // Vuelo seleccionado
                        comando.Parameters.AddWithValue("@idVuelo", idVueloActual);

                        // Datos del pasajero
                        comando.Parameters.AddWithValue("@nombrePasajero", nombrePasajero);
                        comando.Parameters.AddWithValue("@apellidoPasajero", apellidoPasajero);
                        comando.Parameters.AddWithValue("@celularPasajero", celularPasajero);
                        comando.Parameters.AddWithValue("@correoPasajero", correoPasajero);

                        idReservaGenerada = Convert.ToInt32(comando.ExecuteScalar());
                    }
                }

                MessageBox.Show("Reserva registrada correctamente.",
                                "Registro exitoso",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                WinComprobante ventana = new WinComprobante(idReservaGenerada, idUsuarioActual);
                ventana.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la reserva: " + ex.Message,
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private bool ValidarDatosReserva(string nombre, string apellido, string celular, string correo, string estado)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Debe ingresar el nombre del pasajero.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtNombrePasajero.Focus();
                return false;
            }

            if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                MessageBox.Show("El nombre del pasajero solo debe contener letras.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtNombrePasajero.Focus();
                return false;
            }

            if (nombre.Length < 2 || nombre.Length > 40)
            {
                MessageBox.Show("El nombre del pasajero debe tener entre 2 y 40 caracteres.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtNombrePasajero.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("Debe ingresar el apellido del pasajero.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtApellidoPasajero.Focus();
                return false;
            }

            if (!Regex.IsMatch(apellido, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                MessageBox.Show("El apellido del pasajero solo debe contener letras.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtApellidoPasajero.Focus();
                return false;
            }

            if (apellido.Length < 2 || apellido.Length > 40)
            {
                MessageBox.Show("El apellido del pasajero debe tener entre 2 y 40 caracteres.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtApellidoPasajero.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(celular))
            {
                MessageBox.Show("Debe ingresar el celular del pasajero.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtCelularPasajero.Focus();
                return false;
            }

            if (!Regex.IsMatch(celular, @"^[0-9]+$"))
            {
                MessageBox.Show("El celular solo debe contener números.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtCelularPasajero.Focus();
                return false;
            }

            if (celular.Length != 8)
            {
                MessageBox.Show("El celular debe tener exactamente 8 dígitos.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtCelularPasajero.Focus();
                return false;
            }

            if (!celular.StartsWith("6") && !celular.StartsWith("7"))
            {
                MessageBox.Show("El celular debe iniciar con 6 o 7.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtCelularPasajero.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Debe ingresar el correo del pasajero.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtCorreoPasajero.Focus();
                return false;
            }

            if (!Regex.IsMatch(correo, @"^[a-zA-Z0-9._%+-]+@boa\.com$"))
            {
                MessageBox.Show("El correo debe tener formato válido y terminar en @boa.com. Ejemplo: pasajero@boa.com",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtCorreoPasajero.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(estado))
            {
                MessageBox.Show("Debe seleccionar el estado de la reserva.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                cmbEstado.Focus();
                return false;
            }

            return true;
        }
    }
}