using System;
using System.Collections.Generic;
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

using System.Collections.Generic;
using System.Data.SqlClient;
using WpfAppProyectoProyecto3A.clases;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinListaVuelos.xaml
    /// </summary>
    public partial class WinListaVuelos : Window
    {
        int idUsuarioActual;
        public WinListaVuelos()
        {
            InitializeComponent();
            CargarVuelos();
        }
        public WinListaVuelos(int idUsuario)
        {
            InitializeComponent();
            idUsuarioActual = idUsuario;
            CargarVuelos();
        }
        private void CargarVuelos()
        {
            List<Vuelo> listaVuelos = new List<Vuelo>();

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"SELECT 
                                            V.idVuelo,
                                            CONVERT(varchar, V.fechaSalida, 103) AS fechaSalida,
                                            CONVERT(varchar, V.horaSalida, 108) AS horaSalida,
                                            AO.ciudad AS origen,
                                            AD.ciudad AS destino,
                                            P.nombre AS piloto,
                                            A.modelo AS avion,
                                            V.precio
                                        FROM Vuelo V
                                        INNER JOIN Piloto P ON V.idPiloto = P.idPiloto
                                        INNER JOIN Avion A ON V.idAvion = A.idAvion
                                        INNER JOIN Aeropuerto AO ON V.idAeropuertoOrigen = AO.idAeropuerto
                                        INNER JOIN Aeropuerto AD ON V.idAeropuertoDestino = AD.idAeropuerto";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Vuelo vuelo = new Vuelo();

                        vuelo.idVuelo = Convert.ToInt32(lector["idVuelo"]);
                        vuelo.fechaSalida = lector["fechaSalida"].ToString();
                        vuelo.horaSalida = lector["horaSalida"].ToString();
                        vuelo.origen = lector["origen"].ToString();
                        vuelo.destino = lector["destino"].ToString();
                        vuelo.piloto = lector["piloto"].ToString();
                        vuelo.avion = lector["avion"].ToString();
                        vuelo.precio = Convert.ToDecimal(lector["precio"]);

                        listaVuelos.Add(vuelo);
                    }
                }

                dgVuelos.ItemsSource = listaVuelos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar vuelos: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            WinMenu menu = new WinMenu(idUsuarioActual, "", "");
            menu.Show();
            this.Close();
        }

        private void btnDetalle_Click(object sender, RoutedEventArgs e)
        {
            if (dgVuelos.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un vuelo.");
                return;
            }

            Vuelo vueloSeleccionado = (Vuelo)dgVuelos.SelectedItem;

            WinDetalleVuelo ventana = new WinDetalleVuelo(idUsuarioActual, vueloSeleccionado.idVuelo);
            ventana.Show();
            this.Close();
        }
    }
}
