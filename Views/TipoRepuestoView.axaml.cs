using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AlmacenCorzo.Models;
using AlmacenCorzo.Repositories;
using AlmacenCorzo.Helpers;

namespace AlmacenCorzo.Views
{
    public partial class TipoRepuestoView : UserControl
    {
        private readonly TipoRepuestoRepository _repo = new();
        private int                _idSeleccionado   = 0;
        private bool               _actualizandoFormula = false;
        private List<TipoRepuesto> _todos  = [];
        private string             _filtro = string.Empty;
        private int                _pagina = 0;
        private const int          TamanoPagina = 20;

        public TipoRepuestoView()
        {
            InitializeComponent();
            SetModoNuevo();
            _ = CargarAsync();
        }

        private async Task CargarAsync()
        {
            _todos = await _repo.ObtenerTodosAsync();
            AplicarFiltroYPagina();
        }

        private void AplicarFiltroYPagina()
        {
            var filtrado = string.IsNullOrWhiteSpace(_filtro)
                ? _todos
                : _todos.Where(t =>
                    t.Id.ToString().Contains(_filtro, StringComparison.OrdinalIgnoreCase) ||
                    t.Nombre.Contains(_filtro, StringComparison.OrdinalIgnoreCase)
                  ).ToList();
            var total     = filtrado.Count;
            var totalPags = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
            _pagina = Math.Clamp(_pagina, 0, totalPags - 1);
            Grid.ItemsSource = filtrado.Skip(_pagina * TamanoPagina).Take(TamanoPagina).ToList();
            TxtPagina.Text = $"Pág. {_pagina + 1}/{totalPags}  ({total} registros)";
            BtnAnterior.IsEnabled  = _pagina > 0;
            BtnSiguiente.IsEnabled = _pagina < totalPags - 1;
        }

        private void Anterior_Click(object? sender, RoutedEventArgs e) { _pagina--; AplicarFiltroYPagina(); }
        private void Siguiente_Click(object? sender, RoutedEventArgs e) { _pagina++; AplicarFiltroYPagina(); }

        private void TxtBuscarGlobal_TextChanged(object? sender, TextChangedEventArgs e)
        {
            _filtro = TxtBuscarGlobal.Text ?? string.Empty;
            _pagina = 0;
            AplicarFiltroYPagina();
        }

        private void LimpiarBusqueda_Click(object? sender, RoutedEventArgs e)
        {
            TxtBuscarGlobal.Text = string.Empty;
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
            var column   = Grid.CurrentColumn as DataGridBoundColumn;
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
            _idSeleccionado   = 0;
            TxtNombre.Text    = string.Empty;
            Grid.SelectedItem = null;
            FormulaBarCampo.Text = "—";
            _actualizandoFormula = true;
            FormulaBarValor.Text = string.Empty;
            _actualizandoFormula = false;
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
                    await Dialogo.Aviso(this, "Validación", "El nombre es obligatorio.");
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
                await Dialogo.Aviso(this, "Error", $"No se pudo guardar: {ex.Message}");
            }
        }

        private async void Eliminar_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (_idSeleccionado == 0) { await Dialogo.Aviso(this, "Aviso", "Selecciona un tipo para eliminar."); return; }
                if (await _repo.TieneRepuestosAsync(_idSeleccionado))
                {
                    await Dialogo.Aviso(this, "No permitido", "Este tipo tiene repuestos asociados. Reasígnalos antes de eliminar.");
                    return;
                }
                if (!await Dialogo.Confirmar(this, "Confirmar", "¿Eliminar este tipo de repuesto?")) return;
                await _repo.EliminarAsync(_idSeleccionado);
                Nuevo_Click(sender, e);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                await Dialogo.Aviso(this, "Error", $"No se pudo eliminar: {ex.Message}");
            }
        }
    }
}
