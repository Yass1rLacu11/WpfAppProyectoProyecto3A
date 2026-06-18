using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            string correo = txtBNomUsr.Text.Trim().ToLower();
            string contrasena = pwBContrasena.Password.Trim();

            if (!ValidarLogin(correo, contrasena))
            {
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"SELECT idUsuario, nombre, apellido, tipoUsuario 
                                        FROM Usuario 
                                        WHERE correo = @correo 
                                        AND contrasena = @contrasena
                                        AND tipoUsuario IN ('Admin', 'Usuario')";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@correo", correo);
                        comando.Parameters.AddWithValue("@contrasena", contrasena);

                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                int idUsuario = Convert.ToInt32(lector["idUsuario"]);
                                string nombre = lector["nombre"].ToString();
                                string apellido = lector["apellido"].ToString();
                                string tipoUsuario = lector["tipoUsuario"].ToString();

                                string nombreCompleto = nombre + " " + apellido;

                                MessageBox.Show("Bienvenido " + nombreCompleto,
                                                "Inicio de sesión correcto",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Information);

                                WinMenu ventana = new WinMenu(idUsuario, nombreCompleto, tipoUsuario);
                                ventana.Show();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Correo o contraseña incorrectos, o el usuario no tiene permiso para ingresar al sistema.",
                                                "Acceso denegado",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message,
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private bool ValidarLogin(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Debe ingresar el correo electrónico.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBNomUsr.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Debe ingresar la contraseña.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContrasena.Focus();
                return false;
            }

            if (!Regex.IsMatch(correo, @"^[a-zA-Z0-9._%+-]+@boa\.com$"))
            {
                MessageBox.Show("El correo debe tener formato válido y terminar en @boa.com.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtBNomUsr.Focus();
                return false;
            }

            if (contrasena.Length < 6 || contrasena.Length > 12)
            {
                MessageBox.Show("La contraseña debe tener entre 6 y 12 caracteres.",
                                "Validación",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                pwBContrasena.Focus();
                return false;
            }

            return true;
        }

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            WinSignUp ventana = new WinSignUp();
            ventana.Show();
            this.Close();
        }
    }
}