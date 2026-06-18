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

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinDetalleVuelo.xaml
    /// </summary>
    public partial class WinDetalleVuelo : Window
    {
        int idUsuarioActual;
        int idVueloActual;
        public WinDetalleVuelo()
        {
            InitializeComponent();
        }
        public WinDetalleVuelo(int idUsuario, int idVuelo)
        {
            InitializeComponent();

            idUsuarioActual = idUsuario;
            idVueloActual = idVuelo;

            CargarDetalleVuelo();
        }

        private void CargarDetalleVuelo()
        {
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
                                        INNER JOIN Aeropuerto AD ON V.idAeropuertoDestino = AD.idAeropuerto
                                        WHERE V.idVuelo = @idVuelo";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@idVuelo", idVueloActual);

                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read())
                    {
                        lblIdVuelo.Content = lector["idVuelo"].ToString();
                        lblFecha.Content = lector["fechaSalida"].ToString();
                        lblHora.Content = lector["horaSalida"].ToString();
                        lblOrigen.Content = lector["origen"].ToString();
                        lblDestino.Content = lector["destino"].ToString();
                        lblPiloto.Content = lector["piloto"].ToString();
                        lblAvion.Content = lector["avion"].ToString();
                        lblPrecio.Content = "Bs " + lector["precio"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el vuelo seleccionado. ID recibido: " + idVueloActual);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el detalle del vuelo: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            WinListaVuelos ventana = new WinListaVuelos(idUsuarioActual);
            ventana.Show();
            this.Close();
        }

        private void btnReservar_Click(object sender, RoutedEventArgs e)
        {
            WinReserva ventana = new WinReserva(idUsuarioActual, idVueloActual);
            ventana.Show();
            this.Close();
        }
    }
}
