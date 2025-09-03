using FrontADEA.Modelos;
using FrontADEA.Servicios;
using System.Windows;
using System.Windows.Input;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System;
using FrontADEA.Vistas;

namespace FrontADEA
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AppiClient _api;
        private readonly Users? _user;
        public MainWindow(AppiClient api, Users users)
        {
            InitializeComponent();
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
           _api = api;
            _user = users;
            TxtWelcome.Text = $"Bienvenido, {_user?.Nombre ?? _user?.Login}";
        }

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void panelCtrlBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowInteropHelper helper = new WindowInteropHelper(this);
            SendMessage(helper.Handle, 161, 2, 0);
            //DragMove();
        }

        private void panelCtrlBar_MouseEnter(object sender, MouseEventArgs e)
        {
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnMaximizar_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
                this.WindowState = WindowState.Maximized;
            else this.WindowState = WindowState.Normal;
        }

        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnGestion_Checked(object sender, RoutedEventArgs e)
        {
            var gestion = new Tablero(_api);
            ContentMain.Content = gestion;
        }

        private void Tablero_Checked(object sender, RoutedEventArgs e)
        {
            var tablero = new TableroUser(_api);
            ContentMain.Content = tablero;
        }
    }
}
