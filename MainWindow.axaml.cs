using Avalonia.Controls;
using Avalonia.Interactivity;
using AlmacenCorzo.Views;

namespace AlmacenCorzo
{
    public partial class MainWindow : Window
    {
        private Button[] _navButtons = [];

        public MainWindow()
        {
            InitializeComponent();
            _navButtons = [BtnRepuesto, BtnTipoRepuesto, BtnMarca, BtnModelo, BtnMotor];
            ContenidoPrincipal.Content = new RepuestoView();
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
