using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfAppProyectoProyecto3A.clases;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinAeropuertos.xaml
    /// </summary>
    public partial class WinAeropuertos : Window
    {
        int idUsuarioActual;
        string nombreUsuarioActual;
        string tipoUsuarioActual;
        public WinAeropuertos(int idUsuario, string nombre, string tipoUsuario)
        {
            InitializeComponent();

            idUsuarioActual = idUsuario;
            nombreUsuarioActual = nombre;
            tipoUsuarioActual = tipoUsuario;

            CargarAeropuertos();
        }
        public WinAeropuertos()
        {
            InitializeComponent();
            CargarAeropuertos();
        }
        private void CargarAeropuertos()
        {
            List<Aeropuerto> listaAeropuertos = new List<Aeropuerto>();

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"SELECT idAeropuerto, nombre, ciudad
                                        FROM Aeropuerto";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Aeropuerto aeropuerto = new Aeropuerto();

                        aeropuerto.idAeropuerto = Convert.ToInt32(lector["idAeropuerto"]);
                        aeropuerto.nombre = lector["nombre"].ToString();
                        aeropuerto.ciudad = lector["ciudad"].ToString();

                        listaAeropuertos.Add(aeropuerto);
                    }
                }

                dgAeropuertos.ItemsSource = listaAeropuertos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar aeropuertos: " + ex.Message);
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
