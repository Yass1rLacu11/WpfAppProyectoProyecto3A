using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinSignUp.xaml
    /// </summary>
    public partial class WinSignUp : Window
    {
        public WinSignUp()
        {
            InitializeComponent();
        }

        private void btnGrabar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtBNomUsrSignUp.Text.Trim();
            string apellido = txtBApeUsr.Text.Trim();
            string contrasena = pwBContraSignUp.Password.Trim();
            string confirmarContrasena = pwBConfirmarContraSignUp.Password.Trim();
            string celular = txtBCelular.Text.Trim();
            string correo = txtBCorreo.Text.Trim().ToLower();

            string pais = "";

            if (cmBPais.SelectedItem != null)
            {
                ComboBoxItem item = (ComboBoxItem)cmBPais.SelectedItem;
                pais = item.Content.ToString();
            }

            string genero = "";

            if (rdBMasculino.IsChecked == true)
            {
                genero = "Masculino";
            }
            else if (rdBFemenino.IsChecked == true)
            {
                genero = "Femenino";
            }
            else if (rdBOtro.IsChecked == true)
            {
                genero = "Otro";
            }

            if (!ValidarCampos(nombre, apellido, contrasena, confirmarContrasena, celular, correo, pais, genero))
            {
                return;
            }

            try
            {
                if (CorreoExiste(correo))
                {
                    MessageBox.Show("El correo ingresado ya se encuentra registrado.",
                                    "Validación",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);

                    txtBCorreo.Focus();
                    return;
                }

                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"INSERT INTO Usuario 
                                        (nombre, apellido, correo, contrasena, celular, pais, genero, tipoUsuario)
                                        VALUES 
                                        (@nombre, @apellido, @correo, @contrasena, @celular, @pais, @genero, @tipoUsuario)";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = nombre;
                        comando.Parameters.Add("@apellido", SqlDbType.VarChar).Value = apellido;
                        comando.Parameters.Add("@correo", SqlDbType.VarChar).Value = correo;
                        comando.Parameters.Add("@contrasena", SqlDbType.VarChar).Value = contrasena;
                        comando.Parameters.Add("@celular", SqlDbType.VarChar).Value = celular;
                        comando.Parameters.Add("@pais", SqlDbType.VarChar).Value = pais;
                        comando.Parameters.Add("@genero", SqlDbType.VarChar).Value = genero;

                        // Importante:
                        // El SignUp crea usuarios del sistema, no pasajeros.
                        comando.Parameters.Add("@tipoUsuario", SqlDbType.VarChar).Value = "Usuario";

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Usuario del sistema registrado correctamente.",
                                "Registro exitoso",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                MainWindow login = new MainWindow();
                login.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar usuario: " + ex.Message,
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private bool ValidarCampos(string nombre, string apellido, string contrasena, string confirmarContrasena,
                                   string celular, string correo, string pais, string genero)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Debe ingresar el nombre.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBNomUsrSignUp.Focus();
                return false;
            }

            if (nombre.Length < 2 || nombre.Length > 30)
            {
                MessageBox.Show("El nombre debe tener entre 2 y 30 caracteres.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBNomUsrSignUp.Focus();
                return false;
            }

            if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                MessageBox.Show("El nombre solo debe contener letras. No se permiten números ni signos.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBNomUsrSignUp.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("Debe ingresar el apellido.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBApeUsr.Focus();
                return false;
            }

            if (apellido.Length < 2 || apellido.Length > 30)
            {
                MessageBox.Show("El apellido debe tener entre 2 y 30 caracteres.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBApeUsr.Focus();
                return false;
            }

            if (!Regex.IsMatch(apellido, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                MessageBox.Show("El apellido solo debe contener letras. No se permiten números ni signos.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBApeUsr.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Debe ingresar el correo electrónico.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBCorreo.Focus();
                return false;
            }

            if (!Regex.IsMatch(correo, @"^[a-zA-Z0-9._%+-]+@boa\.com$"))
            {
                MessageBox.Show("El correo debe tener formato válido y terminar obligatoriamente en @boa.com. Ejemplo: usuario@boa.com",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBCorreo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Debe ingresar una contraseña.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContraSignUp.Focus();
                return false;
            }

            if (contrasena.Length < 6 || contrasena.Length > 12)
            {
                MessageBox.Show("La contraseña debe tener entre 6 y 12 caracteres.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContraSignUp.Focus();
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"[A-Z]"))
            {
                MessageBox.Show("La contraseña debe contener al menos una letra mayúscula.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContraSignUp.Focus();
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"[a-z]"))
            {
                MessageBox.Show("La contraseña debe contener al menos una letra minúscula.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContraSignUp.Focus();
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"[\W_]"))
            {
                MessageBox.Show("La contraseña debe contener al menos un símbolo. Ejemplo: @, #, $, %, *.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContraSignUp.Focus();
                return false;
            }

            if (contrasena.Contains(" "))
            {
                MessageBox.Show("La contraseña no debe contener espacios.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContraSignUp.Focus();
                return false;
            }

            if (contrasena != confirmarContrasena)
            {
                MessageBox.Show("Las contraseñas no coinciden.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBConfirmarContraSignUp.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(celular))
            {
                MessageBox.Show("Debe ingresar el número de celular.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBCelular.Focus();
                return false;
            }

            if (!Regex.IsMatch(celular, @"^[0-9]+$"))
            {
                MessageBox.Show("El celular solo debe contener números. No se permiten letras ni signos.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBCelular.Focus();
                return false;
            }

            if (pais == "Bolivia")
            {
                if (celular.Length != 8)
                {
                    MessageBox.Show("En Bolivia el celular debe tener exactamente 8 dígitos.",
                                    "Validación",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    txtBCelular.Focus();
                    return false;
                }

                if (!celular.StartsWith("6") && !celular.StartsWith("7"))
                {
                    MessageBox.Show("En Bolivia el número de celular debe iniciar con 6 o 7.",
                                    "Validación",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    txtBCelular.Focus();
                    return false;
                }
            }
            else
            {
                if (celular.Length < 7 || celular.Length > 15)
                {
                    MessageBox.Show("El celular debe tener entre 7 y 15 dígitos.",
                                    "Validación",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    txtBCelular.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(pais))
            {
                MessageBox.Show("Debe seleccionar un país.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                cmBPais.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(genero))
            {
                MessageBox.Show("Debe seleccionar un género.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private bool CorreoExiste(string correo)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
            {
                conexion.Open();

                string consulta = "SELECT COUNT(*) FROM Usuario WHERE correo = @correo";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.Add("@correo", SqlDbType.VarChar).Value = correo;

                    int cantidad = Convert.ToInt32(comando.ExecuteScalar());

                    return cantidad > 0;
                }
            }
        }

        private void SoloLetras_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");
        }

        private void SoloNumeros_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}