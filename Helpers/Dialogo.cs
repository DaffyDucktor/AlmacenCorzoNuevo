using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace AlmacenCorzo.Helpers
{
    public static class Dialogo
    {
        public static Task Aviso(Control origen, string titulo, string mensaje)
            => Mostrar(origen, titulo, mensaje, false);

        public static async Task<bool> Confirmar(Control origen, string titulo, string mensaje)
            => await Mostrar(origen, titulo, mensaje, true);

        private static async Task<bool> Mostrar(Control origen, string titulo, string mensaje, bool esConfirmacion)
        {
            var tcs = new TaskCompletionSource<bool>();

            var txtMensaje = new TextBlock
            {
                Text = mensaje,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13,
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            };

            var botones = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8
            };

            if (esConfirmacion)
            {
                var btnNo = new Button { Content = "No", Width = 80, Height = 32 };
                btnNo.Click += (_, _) => { tcs.TrySetResult(false); };
                botones.Children.Add(btnNo);
            }

            var btnOk = new Button
            {
                Content = esConfirmacion ? "Sí" : "Aceptar",
                Width = 80,
                Height = 32,
                Background = new SolidColorBrush(Color.Parse("#7B8CDE")),
                Foreground = Brushes.White
            };
            botones.Children.Add(btnOk);

            var contenido = new StackPanel
            {
                Margin = new Avalonia.Thickness(24),
                Children = { txtMensaje, botones }
            };

            var ventana = new Window
            {
                Title = titulo,
                Content = contenido,
                Width = 380,
                MinHeight = 140,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                ShowInTaskbar = false
            };

            btnOk.Click += (_, _) => { tcs.TrySetResult(true); ventana.Close(); };
            if (esConfirmacion)
                (botones.Children[0] as Button)!.Click += (_, _) => ventana.Close();

            ventana.Closed += (_, _) => tcs.TrySetResult(false);

            var owner = TopLevel.GetTopLevel(origen) as Window;
            if (owner != null)
                await ventana.ShowDialog(owner);
            else
            {
                ventana.Show();
                await tcs.Task;
            }

            return await tcs.Task;
        }
    }
}
