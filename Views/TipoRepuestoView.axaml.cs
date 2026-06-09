using Avalonia.Controls;
using Avalonia.Interactivity;
using AlmacenCorzo.Models;
using AlmacenCorzo.Repositories;
using MsBox.Avalonia;
using MessageBox.Avalonia.Enums;
using MsBox.Avalonia.Enums;

namespace AlmacenCorzo.Views
{
    public partial class TipoRepuestoView : UserControl
    {
        private readonly TipoRepuestoRepository _repo = new();
        private int _idSeleccionado = 0;
        private bool _actualizandoFormula = false;

        public TipoRepuestoView()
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
            TxtModoDetalle.Text     = "Completa los campos para agregar un tipo";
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
            if (Grid.SelectedItem is TipoRepuesto t)
            {
                _idSeleccionado = t.Id;
                TxtNombre.Text  = t.Nombre;
                SetModoEditando($"Editando tipo: {t.Nombre}");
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
            if (propName == nameof(TipoRepuesto.Nombre) || FormulaBarCampo.Text == "Nombre")
            {
                _actualizandoFormula = true;
                TxtNombre.Text = FormulaBarValor.Text;
                _actualizandoFormula = false;
            }
        }

        private void TxtNombre_GotFocus(object? sender, RoutedEventArgs e)
        {
            FormulaBarCampo.Text = "Nombre";
            _actualizandoFormula = true;
            FormulaBarValor.Text = TxtNombre.Text;
            _actualizandoFormula = false;
        }

        private void TxtNombre_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (_actualizandoFormula || !TxtNombre.IsFocused) return;
            _actualizandoFormula = true;
            FormulaBarValor.Text = TxtNombre.Text;
            _actualizandoFormula = false;
        }

        private void Limpiar_Click(object? sender, RoutedEventArgs e)
        {
            _idSeleccionado      = 0;
            TxtNombre.Text       = string.Empty;
            Grid.SelectedItem    = null;
            FormulaBarCampo.Text = "—";
            FormulaBarValor.Text = string.Empty;
            SetModoNuevo();
        }

        private void Nuevo_Click(object? sender, RoutedEventArgs e)
        {
            Limpiar_Click(sender, e);
            TxtNombre.Focus();
        }

        private async void Guardar_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtNombre.Text))
                {
                    await MessageBoxManager
                        .GetMessageBoxStandard("Validación", "El nombre es obligatorio.", ButtonEnum.Ok, Icon.Warning)
                        .ShowAsync();
                    return;
                }

                if (_idSeleccionado == 0)
                    await _repo.InsertarAsync(new TipoRepuesto { Nombre = TxtNombre.Text.Trim() });
                else
                    await _repo.ActualizarAsync(new TipoRepuesto { Id = _idSeleccionado, Nombre = TxtNombre.Text.Trim() });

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
                        .GetMessageBoxStandard("Aviso", "Selecciona un tipo para eliminar.", ButtonEnum.Ok, Icon.Info)
                        .ShowAsync();
                    return;
                }

                var result = await MessageBoxManager
                    .GetMessageBoxStandard("Confirmar", "¿Eliminar este tipo de repuesto?", ButtonEnum.YesNo, Icon.Question)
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
