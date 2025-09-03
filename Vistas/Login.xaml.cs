using FrontADEA.Modelos;
using FrontADEA.Servicios;
using System.Windows;
using System.Windows.Input;

namespace FrontADEA.Vistas
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        private readonly AppiClient _api;
        public Login()
        {
            InitializeComponent();
           _api = new AppiClient("http://localhost:8080/api/");
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = txtUsuario.Text.Trim();
            var pass = txtContraseña.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Usuario y contraseña son requeridos.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            btnLogin.IsEnabled = false;
            try
            {
                LoginResponse? response = await _api.LoginAsync(login, pass);

                if (response == null || !response.Ok)
                {
                    string errorMsg = response?.Error ?? "Error desconocido al conectar con la API";
                    MessageBox.Show($"Login fallido: {errorMsg}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Login exitoso
                Users user = response.User!;
                MessageBox.Show($"Bienvenido {user.Nombre}", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                // Abrir MainWindow pasando el usuario logueado
                MainWindow main = new MainWindow(_api, user);
                main.Show();
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al conectar con la API: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnLogin.IsEnabled = true;
            }
        }
    }
}
