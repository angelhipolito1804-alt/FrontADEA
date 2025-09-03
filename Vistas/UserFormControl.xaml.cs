using FrontADEA.Modelos;
using FrontADEA.Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FrontADEA.Vistas
{
    /// <summary>
    /// Lógica de interacción para UserFormControl.xaml
    /// </summary>
    public partial class UserFormControl : UserControl
    {
        private readonly AppiClient _api;
        private readonly Users? _user;

        public Action? ShowDialogReload { get; set; }
        public UserFormControl(AppiClient api, Users? user = null)
        {
            InitializeComponent();
            _api = api;
            _user = user;
            if (_user != null) CargarDatos();
        }

        private void CargarDatos()
        {
            txtLogin.Text = _user.Login;
            txtLogin.IsEnabled = false;
            txtNombre.Text = _user.Nombre;
            txtApellidoPaterno.Text = _user.ApellidoPaterno;
            txtApellidoMaterno.Text = _user.ApellidoMaterno;
            txtEmail.Text = _user.Email;
            txtCliente.Text = _user.Cliente.ToString();
            cmbStatus.SelectedIndex = _user.Status switch
            {
                "A" => 0,
                "B" => 1,
                "R" => 2,
                _ => 0
            };
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("El login es obligatorio.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("El email es obligatorio.");
                return;
            }

            // Crear objeto user
            var user = new Users
            {
                Login = txtLogin.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                ApellidoPaterno = txtApellidoPaterno.Text.Trim(),
                ApellidoMaterno = txtApellidoMaterno.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Cliente = float.TryParse(txtCliente.Text, out var c) ? c : 0f,
                Area = int.TryParse(txtArea.Text, out var a) ? a : (int?)null,
                Status = ((ComboBoxItem)cmbStatus.SelectedItem)?.Tag?.ToString() ?? "A",
                FechaModificacion = DateTime.Now
            };

            // Solo asignar contraseña si se ingresó
            if (!string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                user.Password = txtPassword.Password;
            }

            try
            {
                Users? resultado;

                if (_user == null) // Crear nuevo usuario
                {
                    if (string.IsNullOrWhiteSpace(txtPassword.Password))
                    {
                        MessageBox.Show("Debe ingresar una contraseña para un nuevo usuario.");
                        return;
                    }
                    user.FchAlta = DateTime.Now;
                    resultado = await _api.CreateUserAsync(user);
                }
                else // Editar usuario existente
                {
                    resultado = await _api.UpdateUserAsync(_user.Login, user);
                }

                if (resultado != null)
                {
                    ShowDialogReload?.Invoke();
                    Window.GetWindow(this)?.Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar usuario", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error al guardar usuario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this.Parent)?.Close();
        }
    }
}
