using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using AlmacenCorzo.Views;

namespace AlmacenCorzo
{
    public partial class MainWindow : Window
    {
        private Button[] _navButtons = [];
        private bool _modoOscuro;

        public MainWindow()
        {
            InitializeComponent();
            _navButtons = [BtnRepuesto, BtnTipoRepuesto, BtnMarca, BtnModelo, BtnMotor];
            ContenidoPrincipal.Content = new RepuestoView();

            _modoOscuro = Application.Current?.ActualThemeVariant == ThemeVariant.Dark;
            ActualizarBotonTema();
        }

        private void ActualizarBotonTema()
        {
            IcoTema.Text = _modoOscuro ? "🌙" : "☀";
            LblTema.Text = _modoOscuro ? "Modo oscuro" : "Modo claro";
        }

        private void BtnTema_Click(object? sender, RoutedEventArgs e)
        {
            _modoOscuro = !_modoOscuro;
            Application.Current!.RequestedThemeVariant = _modoOscuro ? ThemeVariant.Dark : ThemeVariant.Light;
            ActualizarBotonTema();
        }

        private void Navegar_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            foreach (var b in _navButtons)
                b.Classes.Remove("Active");
            btn.Classes.Add("Active");

            ContenidoPrincipal.Content = btn.Tag?.ToString() switch
            {
                "Repuesto"     => new RepuestoView(),
                "TipoRepuesto" => new TipoRepuestoView(),
                "Marca"        => new MarcaView(),
                "Modelo"       => new ModeloView(),
                "Motor"        => new MotorView(),
                _              => ContenidoPrincipal.Content
            };
        }
    }
}
