using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinComprobante.xaml
    /// </summary>
    public partial class WinComprobante : Window
    {
        int idReservaActual;
        int idUsuarioActual;

        public WinComprobante()
        {
            InitializeComponent();
        }

        public WinComprobante(int idReserva)
        {
            InitializeComponent();

            idReservaActual = idReserva;

            CargarComprobante();
        }

        public WinComprobante(int idReserva, int idUsuario)
        {
            InitializeComponent();

            idReservaActual = idReserva;
            idUsuarioActual = idUsuario;

            CargarComprobante();
        }

        private void CargarComprobante()
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.Cadena))
                {
                    conexion.Open();

                    string consulta = @"SELECT 
                                            R.idReserva,
                                            CONVERT(varchar, R.fechaReserva, 103) AS fechaReserva,
                                            R.estado,
                                            R.nombrePasajero + ' ' + R.apellidoPasajero AS pasajero,
                                            R.correoPasajero AS correo,
                                            R.celularPasajero AS celular,
                                            CONVERT(varchar, V.fechaSalida, 103) AS fechaSalida,
                                            CONVERT(varchar, V.horaSalida, 108) AS horaSalida,
                                            AO.ciudad AS origen,
                                            AD.ciudad AS destino,
                                            A.modelo AS avion,
                                            V.precio
                                        FROM Reserva R
                                        INNER JOIN Vuelo V ON R.idVuelo = V.idVuelo
                                        INNER JOIN Avion A ON V.idAvion = A.idAvion
                                        INNER JOIN Aeropuerto AO ON V.idAeropuertoOrigen = AO.idAeropuerto
                                        INNER JOIN Aeropuerto AD ON V.idAeropuertoDestino = AD.idAeropuerto
                                        WHERE R.idReserva = @idReserva";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@idReserva", idReservaActual);

                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                lblIdReserva.Content = lector["idReserva"].ToString();
                                lblFechaReserva.Content = lector["fechaReserva"].ToString();
                                lblEstado.Content = lector["estado"].ToString();
                                lblPasajero.Content = lector["pasajero"].ToString();
                                lblCorreo.Content = lector["correo"].ToString();
                                lblCelular.Content = lector["celular"].ToString();
                                lblFechaSalida.Content = lector["fechaSalida"].ToString();
                                lblHoraSalida.Content = lector["horaSalida"].ToString();
                                lblOrigen.Content = lector["origen"].ToString();
                                lblDestino.Content = lector["destino"].ToString();
                                lblAvion.Content = lector["avion"].ToString();
                                lblPrecio.Content = "Bs " + lector["precio"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No se encontró la reserva generada.",
                                                "Aviso",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el comprobante: " + ex.Message,
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void btnMenu_Click(object sender, RoutedEventArgs e)
        {
            if (idUsuarioActual > 0)
            {
                WinMenu menu = new WinMenu(idUsuarioActual, "", "");
                menu.Show();
                this.Close();
            }
            else
            {
                MainWindow login = new MainWindow();
                login.Show();
                this.Close();
            }
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        private void btnImprimir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();

                if (printDialog.ShowDialog() == true)
                {
                    borderComprobante.UpdateLayout();

                    double anchoImprimible = printDialog.PrintableAreaWidth;
                    double altoImprimible = printDialog.PrintableAreaHeight;

                    double anchoComprobante = borderComprobante.ActualWidth;
                    double altoComprobante = borderComprobante.ActualHeight;

                    if (anchoComprobante <= 0 || altoComprobante <= 0)
                    {
                        MessageBox.Show("No se pudo obtener el tamaño del comprobante.",
                                        "Error",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);
                        return;
                    }

                    double escalaAncho = anchoImprimible / anchoComprobante;
                    double escalaAlto = altoImprimible / altoComprobante;

                    double escala = Math.Min(escalaAncho, escalaAlto);

                    double anchoFinal = anchoComprobante * escala;
                    double altoFinal = altoComprobante * escala;

                    double posicionX = (anchoImprimible - anchoFinal) / 2;
                    double posicionY = 20;

                    DrawingVisual visualImpresion = new DrawingVisual();

                    using (DrawingContext dc = visualImpresion.RenderOpen())
                    {
                        VisualBrush brush = new VisualBrush(borderComprobante);

                        dc.DrawRectangle(
                            brush,
                            null,
                            new Rect(posicionX, posicionY, anchoFinal, altoFinal)
                        );
                    }

                    printDialog.PrintVisual(visualImpresion, "Comprobante de Reserva");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message,
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}