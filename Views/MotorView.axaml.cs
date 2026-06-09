using Avalonia.Controls;
using Avalonia.Interactivity;
using AlmacenCorzo.Models;
using AlmacenCorzo.Repositories;
using MsBox.Avalonia;
using MessageBox.Avalonia.Enums;
using MsBox.Avalonia.Enums;

namespace AlmacenCorzo.Views
{
    public partial class MotorView : UserControl
    {
        private readonly MotorRepository _repo = new();
        private int _idSeleccionado = 0;
        private bool _actualizandoFormula = false;

        public MotorView()
        {
            InitializeComponent();
            SetModoNuevo();
            _ = CargarAsync();
        }

        private async Task CargarAsync()
        {
            Grid.ItemsSource = await _repo.ObtenerTodosAsync();
        }

        private void SetModoNuevo()
        {
            BadgeNuevo.IsVisible    = true;
            BadgeEditando.IsVisible = false;
            BtnEliminar.IsVisible   = false;
            TxtModoDetalle.Text     = "Completa los campos para agregar un motor";
        }

        private void SetModoEditando(string detalle)
        {
            BadgeNuevo.IsVisible    = false;
            BadgeEditando.IsVisible = true;
            BtnEliminar.IsVisible   = true;
            TxtModoDetalle.Text     = detalle;
        }

        private void Grid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (Grid.SelectedItem is Motor m)
            {
                _idSeleccionado = m.Id;
                TxtCodigo.Text  = m.Codigo;
                SetModoEditando($"Editando motor: {m.Codigo}");
            }
        }

        private void Grid_CurrentCellChanged(object? sender, EventArgs e)
        {
            var column = Grid.CurrentColumn as DataGridBoundColumn;
            var item   = Grid.SelectedItem;
            if (column == null || item == null)
            {
                FormulaBarCampo.Text = "—";
                _actualizandoFormula = true;
                FormulaBarValor.Text = string.Empty;
                _actualizandoFormula = false;
                return;
            }
            FormulaBarCampo.Text = column.Header?.ToString() ?? "—";
            string value = string.Empty;
            if (column.Binding is Avalonia.Data.Binding binding)
            {
                var prop = item.GetType().GetProperty(binding.Path);
                value = prop?.GetValue(item)?.ToString() ?? string.Empty;
            }
            _actualizandoFormula = true;
            FormulaBarValor.Text = value;
            _actualizandoFormula = false;
        }

        private void FormulaBarValor_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (_actualizandoFormula) return;
            var column = Grid.CurrentColumn as DataGridBoundColumn;
            var propName = (column?.Binding as Avalonia.Data.Binding)?.Path;
            if (propName == nameof(Motor.Codigo) || FormulaBarCampo.Text == "Código")
            {
                _actualizandoFormula = true;
                TxtCodigo.Text = FormulaBarValor.Text;
                _actualizandoFormula = false;
            }
        }

        private void TxtCodigo_GotFocus(object? sender, RoutedEventArgs e)
        {
            FormulaBarCampo.Text = "Código";
            _actualizandoFormula = true;
            FormulaBarValor.Text = TxtCodigo.Text;
            _actualizandoFormula = false;
        }

        private void TxtCodigo_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (_actualizandoFormula || !TxtCodigo.IsFocused) return;
            _actualizandoFormula = true;
            FormulaBarValor.Text = TxtCodigo.Text;
            _actualizandoFormula = false;
        }

        private void Limpiar_Click(object? sender, RoutedEventArgs e)
        {
            _idSeleccionado      = 0;
            TxtCodigo.Text       = string.Empty;
            Grid.SelectedItem    = null;
            FormulaBarCampo.Text = "—";
            FormulaBarValor.Text = string.Empty;
            SetModoNuevo();
        }

        private void Nuevo_Click(object? sender, RoutedEventArgs e)
        {
            Limpiar_Click(sender, e);
            TxtCodigo.Focus();
        }

        private async void Guardar_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtCodigo.Text))
                {
                    await MessageBoxManager
                        .GetMessageBoxStandard("Validación", "El código es obligatorio.", ButtonEnum.Ok, Icon.Warning)
                        .ShowAsync();
                    return;
                }

                if (_idSeleccionado == 0)
                    await _repo.InsertarAsync(new Motor { Codigo = TxtCodigo.Text.Trim() });
                else
                    await _repo.ActualizarAsync(new Motor { Id = _idSeleccionado, Codigo = TxtCodigo.Text.Trim() });

                Nuevo_Click(sender, e);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                await MsBox.Avalonia.MessageBoxManager
                    .GetMessageBoxStandard("Error", $"No se pudo guardar: {ex.Message}",
                        MessageBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error)
                    .ShowAsync();
            }
        }

        private async void Eliminar_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (_idSeleccionado == 0)
                {
                    await MessageBoxManager
                        .GetMessageBoxStandard("Aviso", "Selecciona un motor para eliminar.", ButtonEnum.Ok, Icon.Info)
                        .ShowAsync();
                    return;
                }

                var result = await MessageBoxManager
                    .GetMessageBoxStandard("Confirmar", "¿Eliminar este motor?", ButtonEnum.YesNo, Icon.Question)
                    .ShowAsync();
                if (result != ButtonResult.Yes) return;

                await _repo.EliminarAsync(_idSeleccionado);
                Nuevo_Click(sender, e);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                await MsBox.Avalonia.MessageBoxManager
                    .GetMessageBoxStandard("Error", $"No se pudo eliminar: {ex.Message}",
                        MessageBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error)
                    .ShowAsync();
            }
        }
    }
}
