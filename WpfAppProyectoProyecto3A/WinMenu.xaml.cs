using System;
using System.Windows;

namespace WpfAppProyectoProyecto3A
{
    /// <summary>
    /// Lógica de interacción para WinMenu.xaml
    /// </summary>
    public partial class WinMenu : Window
    {
        int idUsuarioActual;
        string nombreUsuarioActual;
        string tipoUsuarioActual;

        public WinMenu()
        {
            InitializeComponent();

            MessageBox.Show("No se recibió un usuario válido. Debe iniciar sesión nuevamente.");

            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        public WinMenu(int idUsuario, string nombre, string tipoUsuario)
        {
            InitializeComponent();

            idUsuarioActual = idUsuario;
            nombreUsuarioActual = nombre;
            tipoUsuarioActual = tipoUsuario;

            if (idUsuarioActual <= 0)
            {
                MessageBox.Show("El usuario activo no es válido. Debe iniciar sesión nuevamente.");

                MainWindow login = new MainWindow();
                login.Show();
                this.Close();
                return;
            }

            lblBienvenida.Content = "Bienvenido " + nombreUsuarioActual + " al panel principal :)";
        }

        private void btnVuelos_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarUsuarioActivo())
                return;

            WinListaVuelos ventana = new WinListaVuelos(idUsuarioActual);
            ventana.Show();
            this.Close();
        }

        private void btnReservas_Click(object sender, RoutedEventArgs e)
        {
            if (idUsuarioActual <= 0)
            {
                MessageBox.Show("No existe un usuario activo. Debe iniciar sesión nuevamente.");
                return;
            }

            WinListaVuelos ventana = new WinListaVuelos(idUsuarioActual);
            ventana.Show();
            this.Close();
        }

        private void btnPilotos_Click(object sender, RoutedEventArgs e)
        {
            WinPilotos ventana = new WinPilotos(idUsuarioActual, nombreUsuarioActual, tipoUsuarioActual);
            ventana.Show();
            this.Close();
        }

        private void btnAviones_Click(object sender, RoutedEventArgs e)
        {
            WinAviones ventana = new WinAviones(idUsuarioActual, nombreUsuarioActual, tipoUsuarioActual);
            ventana.Show();
            this.Close();
        }

        private void btnAeropuertos_Click(object sender, RoutedEventArgs e)
        {
            WinAeropuertos ventana = new WinAeropuertos(idUsuarioActual, nombreUsuarioActual, tipoUsuarioActual);
            ventana.Show();
            this.Close();
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        private bool ValidarUsuarioActivo()
        {
            if (idUsuarioActual <= 0)
            {
                MessageBox.Show("No existe un usuario activo. Debe iniciar sesión nuevamente.");
                return false;
            }

            return true;
        }
    }
}