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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FrontADEA.Vistas
{
    /// <summary>
    /// Lógica de interacción para TableroUser.xaml
    /// </summary>
    public partial class TableroUser : UserControl
    {
        private readonly AppiClient _api;
        private ObservableCollection<Users> usuarios;
        public TableroUser(AppiClient api)
        {
            InitializeComponent();
            _api = api;
            CargarUsuarios("A");
        }
        private async void CargarUsuarios(string status)
        {
            var lista = await _api.GetUsersAsync(); // Traer todos
            // Filtrar por status en cliente
            var filtrados = lista.Where(u => u.Status != null && u.Status.Equals(status, System.StringComparison.OrdinalIgnoreCase)).ToList();
            usuarios = new ObservableCollection<Users>(filtrados);
            dgUsuarios.ItemsSource = usuarios;
        }

        private void BtnActivos_Click(object sender, RoutedEventArgs e) => CargarUsuarios("A");
        private void BtnInactivos_Click(object sender, RoutedEventArgs e) => CargarUsuarios("B");
        private void BtnRevocados_Click(object sender, RoutedEventArgs e) => CargarUsuarios("R");
        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBuscar.Text))
                CargarUsuariosBuscador(txtBuscar.Text);
        }

        private async void CargarUsuariosBuscador(string query)
        {
            var lista = await _api.GetUsersAsync(); // Traer todos
            var filtrados = lista.Where(u =>
                (!string.IsNullOrEmpty(u.Login) && u.Login.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(u.Nombre) && u.Nombre.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            usuarios = new ObservableCollection<Users>(filtrados);
            dgUsuarios.ItemsSource = usuarios;
        }
    }
}
