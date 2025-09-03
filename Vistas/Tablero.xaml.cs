using FrontADEA.Modelos;
using FrontADEA.Servicios;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace FrontADEA.Vistas
{
    /// <summary>
    /// Lógica de interacción para Tablero.xaml
    /// </summary>
    public partial class Tablero : UserControl
    {
        private readonly AppiClient _api;
        private ObservableCollection<Users> usuarios;

        public Tablero(AppiClient api)
        {
            InitializeComponent();
            _api = api;
            CargarUsuarios("A");
        }

        private async void CargarUsuarios(string status)
        {
            var lista = await _api.GetUsersAsync();

            if (status != "ALL")
                lista = lista.Where(u => u.Status == status).ToList();

            usuarios = new ObservableCollection<Users>(lista);
            dgUsuarios.ItemsSource = usuarios;
        }

        private string filtroActual = "A";
        private void BtnActivos_Click(object sender, RoutedEventArgs e) { filtroActual = "A"; CargarUsuarios(filtroActual); }
        private void BtnInactivos_Click(object sender, RoutedEventArgs e) { filtroActual = "B"; CargarUsuarios(filtroActual); }
        private void BtnRevocados_Click(object sender, RoutedEventArgs e) { filtroActual = "R"; CargarUsuarios(filtroActual); }


        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBuscar.Text))
                CargarUsuariosBuscador(txtBuscar.Text);
        }

        private async void CargarUsuariosBuscador(string query)
        {
            var lista = await _api.GetUsersAsync();

            var filtrados = lista.Where(u =>
                (!string.IsNullOrEmpty(u.Login) && u.Login.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(u.Nombre) && u.Nombre.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            usuarios = new ObservableCollection<Users>(filtrados);
            dgUsuarios.ItemsSource = usuarios;
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            var form = new UserFormControl(_api);
            form.ShowDialogReload += () => CargarUsuarios(filtroActual);
            ShowForm(form);
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsuarios.SelectedItem is Users selected)
            {
                var form = new UserFormControl(_api, selected);
                form.ShowDialogReload += () => CargarUsuarios(filtroActual);
                ShowForm(form);
            }
        }

        private async void BtnBorrar_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsuarios.SelectedItem is Users selected)
            {
                var ok = await _api.DeleteUserAsync(selected.Login);
                if (ok) CargarUsuarios(selected.Status);
            }
        }

        private void ShowForm(UserFormControl form)
        {
            var w = new Window
            {
                Title = "Formulario Usuario",
                Content = form,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Owner = Application.Current.MainWindow
            };
            w.ShowDialog();
        }
    }
}
