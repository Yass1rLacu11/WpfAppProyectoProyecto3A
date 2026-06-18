using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using WpfAppProyectoProyecto3A.clases;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinPilotos.xaml
    /// </summary>
    public partial class WinPilotos : Window
    {
        private List<Piloto> lstPilotos = new List<Piloto>();

        int idUsuarioActual;
        string nombreUsuarioActual;
        string tipoUsuarioActual;

        public WinPilotos()
        {
            InitializeComponent();
            ObtenerDatosDeBaseDatos();
        }

        public WinPilotos(int idUsuario, string nombre, string tipoUsuario)
        {
            InitializeComponent();

            idUsuarioActual = idUsuario;
            nombreUsuarioActual = nombre;
            tipoUsuarioActual = tipoUsuario;

            ObtenerDatosDeBaseDatos();
        }

        private void ObtenerDatosDeBaseDatos()
        {
            try
            {
                lstPilotos.Clear();

                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = "SELECT idPiloto, nombre, licencia, horasVuelo FROM Piloto";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        SqlDataReader lector = comando.ExecuteReader();

                        while (lector.Read())
                        {
                            lstPilotos.Add(new Piloto
                            {
                                idPiloto = Convert.ToInt32(lector["idPiloto"]),
                                nombre = lector["nombre"].ToString(),
                                licencia = lector["licencia"].ToString(),
                                horasVuelo = Convert.ToInt32(lector["horasVuelo"])
                            });
                        }
                    }
                }

                dgPilotos.ItemsSource = null;
                dgPilotos.ItemsSource = lstPilotos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la Base de Datos: " + ex.Message);
            }
        }

        private void btnAgregarPiloto_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombrePiloto.Text.Trim();
            string licencia = txtLicenciaPiloto.Text.Trim().ToUpper();
            string horasTexto = txtHorasVuelo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Debe ingresar el nombre del piloto.");
                txtNombrePiloto.Focus();
                return;
            }

            if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                MessageBox.Show("El nombre del piloto solo debe contener letras.");
                txtNombrePiloto.Focus();
                return;
            }

            if (nombre.Length < 3 || nombre.Length > 50)
            {
                MessageBox.Show("El nombre del piloto debe tener entre 3 y 50 caracteres.");
                txtNombrePiloto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(licencia))
            {
                MessageBox.Show("Debe ingresar la licencia del piloto.");
                txtLicenciaPiloto.Focus();
                return;
            }

            if (!Regex.IsMatch(licencia, @"^[A-Z0-9\-]+$"))
            {
                MessageBox.Show("La licencia solo puede contener letras, números y guiones. Ejemplo: LIC-BOA-004");
                txtLicenciaPiloto.Focus();
                return;
            }

            if (licencia.Length < 5 || licencia.Length > 30)
            {
                MessageBox.Show("La licencia debe tener entre 5 y 30 caracteres.");
                txtLicenciaPiloto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(horasTexto))
            {
                MessageBox.Show("Debe ingresar las horas de vuelo.");
                txtHorasVuelo.Focus();
                return;
            }

            if (!int.TryParse(horasTexto, out int horasVuelo))
            {
                MessageBox.Show("Las horas de vuelo deben ser un número entero.");
                txtHorasVuelo.Focus();
                return;
            }

            if (horasVuelo < 0)
            {
                MessageBox.Show("Las horas de vuelo no pueden ser negativas.");
                txtHorasVuelo.Focus();
                return;
            }

            if (horasVuelo > 50000)
            {
                MessageBox.Show("Las horas de vuelo ingresadas son demasiado altas.");
                txtHorasVuelo.Focus();
                return;
            }

            try
            {
                if (LicenciaExiste(licencia))
                {
                    MessageBox.Show("Ya existe un piloto registrado con esa licencia.");
                    txtLicenciaPiloto.Focus();
                    return;
                }

                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"INSERT INTO Piloto
                                        (nombre, licencia, horasVuelo)
                                        VALUES
                                        (@nombre, @licencia, @horasVuelo)";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@nombre", nombre);
                        comando.Parameters.AddWithValue("@licencia", licencia);
                        comando.Parameters.AddWithValue("@horasVuelo", horasVuelo);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Piloto registrado correctamente.");

                LimpiarCamposPiloto();
                ObtenerDatosDeBaseDatos();

                rbTodos.IsChecked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar piloto: " + ex.Message);
            }
        }

        private bool LicenciaExiste(string licencia)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
            {
                conexion.Open();

                string consulta = "SELECT COUNT(*) FROM Piloto WHERE licencia = @licencia";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@licencia", licencia);

                    int cantidad = Convert.ToInt32(comando.ExecuteScalar());

                    return cantidad > 0;
                }
            }
        }

        private void LimpiarCamposPiloto()
        {
            txtNombrePiloto.Clear();
            txtLicenciaPiloto.Clear();
            txtHorasVuelo.Clear();
        }

        private void rbTodos_Checked(object sender, RoutedEventArgs e)
        {
            if (lstPilotos != null)
            {
                dgPilotos.ItemsSource = null;
                dgPilotos.ItemsSource = lstPilotos;
            }
        }

        private void rbAltasHoras_Checked(object sender, RoutedEventArgs e)
        {
            if (lstPilotos != null)
            {
                var qryAltasHoras = from p in lstPilotos
                                    where p.horasVuelo > 1000
                                    select new
                                    {
                                        p.idPiloto,
                                        p.nombre,
                                        p.licencia,
                                        p.horasVuelo
                                    };

                dgPilotos.ItemsSource = null;
                dgPilotos.ItemsSource = qryAltasHoras.ToList();
            }
        }

        private void rbLicenciaA_Checked(object sender, RoutedEventArgs e)
        {
            if (lstPilotos != null)
            {
                var qryLicenciaA = from p in lstPilotos
                                   where p.licencia.Contains("001")
                                   select new
                                   {
                                       p.idPiloto,
                                       p.nombre,
                                       p.licencia,
                                       p.horasVuelo
                                   };

                dgPilotos.ItemsSource = null;
                dgPilotos.ItemsSource = qryLicenciaA.ToList();
            }
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            WinMenu menu = new WinMenu(idUsuarioActual, nombreUsuarioActual, tipoUsuarioActual);
            menu.Show();
            this.Close();
        }
    }
}