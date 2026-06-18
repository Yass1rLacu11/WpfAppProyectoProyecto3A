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
    /// Lógica de interacción para WinAviones.xaml
    /// </summary>
    public partial class WinAviones : Window
    {
        int idUsuarioActual;
        string nombreUsuarioActual;
        string tipoUsuarioActual;
        public WinAviones(int idUsuario, string nombre, string tipoUsuario)
        {
            InitializeComponent();

            idUsuarioActual = idUsuario;
            nombreUsuarioActual = nombre;
            tipoUsuarioActual = tipoUsuario;

            CargarAviones();
        }
        public WinAviones()
        {
            InitializeComponent();
            CargarAviones();
        }
        private void CargarAviones()
        {
            List<Avion> listaAviones = new List<Avion>();

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"SELECT idAvion, modelo, capacidad
                                        FROM Avion";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Avion avion = new Avion();

                        avion.idAvion = Convert.ToInt32(lector["idAvion"]);
                        avion.modelo = lector["modelo"].ToString();
                        avion.capacidad = Convert.ToInt32(lector["capacidad"]);

                        listaAviones.Add(avion);
                    }
                }

                dgAviones.ItemsSource = listaAviones;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar aviones: " + ex.Message);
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
