using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AlmacenCorzo.Models;
using AlmacenCorzo.Repositories;
using MsBox.Avalonia;
using MessageBox.Avalonia.Enums;
using MsBox.Avalonia.Enums;

namespace AlmacenCorzo.Views
{
    public partial class RepuestoView : UserControl
    {
        private readonly RepuestoRepository       _repoRepuesto = new();
        private readonly TipoRepuestoRepository   _repoTipo     = new();
        private readonly MarcaRepository          _repoMarca    = new();
        private readonly ModeloRepository         _repoModelo   = new();
        private readonly MotorRepository          _repoMotor    = new();
        private readonly RepuestoMarcaRepository  _repoRM       = new();
        private readonly RepuestoModeloRepository _repoRMo      = new();
        private readonly RepuestoMotorRepository  _repoRMot     = new();

        private List<TipoRepuesto> _tipos   = [];
        private List<Marca>        _marcas  = [];
        private List<Modelo>       _modelos = [];
        private List<Motor>        _motores = [];

        private TipoRepuesto? _tipoSeleccionado    = null;
        private Marca?        _marcaSeleccionada   = null;
        private HashSet<int>  _modelosSeleccionados = [];
        private HashSet<int>  _motoresSeleccionados = [];

        private int  _idSeleccionado     = 0;
        private bool _actualizandoFormula = false;

        private record RepuestoRow(int Id, string CodigoDistro, string CodigoInterno,
            string NombreTipo, string? Year, string Medida, string UnidadMedida,
            string Cantidad, string Precio, int IdTipoRepuesto)
        {
            public string MedidaDisplay => string.IsNullOrWhiteSpace(Medida)
                ? string.Empty
                : $"{Medida} {UnidadMedida}";
        }

        public RepuestoView()
        {
            InitializeComponent();
            PopupTipo.PlacementTarget    = BtnTipo;
            PopupMarca.PlacementTarget   = BtnMarca;
            PopupModelos.PlacementTarget = BtnModelos;
            PopupMotores.PlacementTarget = BtnMotores;
            CmbUnidad.SelectedIndex = 0;
            _ = InicializarAsync();
        }

        // ── Inicialización ───────────────────────────────────────────────────

        private async Task InicializarAsync()
        {
            _tipos   = await _repoTipo.ObtenerTodosAsync();
            _marcas  = await _repoMarca.ObtenerTodosAsync();
            _modelos = await _repoModelo.ObtenerTodosAsync();
            _motores = await _repoMotor.ObtenerTodosAsync();

            ListTipo.ItemsSource  = _tipos;
            ListMarca.ItemsSource = _marcas;
            ActualizarFiltroModelos(string.Empty);
            ActualizarFiltroMotores(string.Empty);
            SetModoNuevo();

            await CargarGridAsync();
        }

        private async Task CargarGridAsync(List<TipoRepuesto>? tipos = null)
        {
            tipos ??= _tipos.Count > 0 ? _tipos : await _repoTipo.ObtenerTodosAsync();
            var tipoMap   = tipos.ToDictionary(t => t.Id, t => t.Nombre);
            var repuestos = await _repoRepuesto.ObtenerTodosAsync();
            Grid.ItemsSource = repuestos.Select(r => new RepuestoRow(
                r.Id, r.CodigoDistro, r.CodigoInterno,
                tipoMap.TryGetValue(r.IdTipoRepuesto, out var n) ? n : r.IdTipoRepuesto.ToString(),
                r.Year, r.Medida, r.UnidadMedida, r.Cantidad, r.Precio, r.IdTipoRepuesto
            )).ToList();
        }

        // ── Popups de selección única (ListBox) ──────────────────────────────

        private void ActualizarResumenTipo()
            => TxtResumenTipo.Text = _tipoSeleccionado?.Nombre ?? "Sin selección";

        private void ActualizarResumenMarca()
            => TxtResumenMarca.Text = _marcaSeleccionada?.Nombre ?? "Sin selección";

        private void SetTipoSeleccionado(TipoRepuesto? tipo)
        {
            _tipoSeleccionado    = tipo;
            ListTipo.SelectedItem = tipo;
            ActualizarResumenTipo();
        }

        private void SetMarcaSeleccionada(Marca? marca)
        {
            _marcaSeleccionada    = marca;
            ListMarca.SelectedItem = marca;
            ActualizarResumenMarca();
        }

        private void ListTipo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!PopupTipo.IsOpen) return;
            if (ListTipo.SelectedItem is TipoRepuesto tipo)
            {
                _tipoSeleccionado = tipo;
                ActualizarResumenTipo();
                PopupTipo.IsOpen = false;
            }
        }

        private void ListMarca_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!PopupMarca.IsOpen) return;
            if (ListMarca.SelectedItem is Marca marca)
            {
                _marcaSeleccionada = marca;
                ActualizarResumenMarca();
                PopupMarca.IsOpen = false;
            }
        }

        private void BuscarTipo_TextChanged(object? sender, TextChangedEventArgs e)
        {
            var filtro = TxtBuscarTipo.Text ?? string.Empty;
            ListTipo.ItemsSource = string.IsNullOrWhiteSpace(filtro)
                ? _tipos
                : _tipos.Where(t => t.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();
            ListTipo.SelectedItem = _tipoSeleccionado;
        }

        private void BuscarMarca_TextChanged(object? sender, TextChangedEventArgs e)
        {
            var filtro = TxtBuscarMarca.Text ?? string.Empty;
            ListMarca.ItemsSource = string.IsNullOrWhiteSpace(filtro)
                ? _marcas
                : _marcas.Where(m => m.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();
            ListMarca.SelectedItem = _marcaSeleccionada;
        }

        // ── Popups de selección múltiple (CheckBox) ──────────────────────────

        private void ActualizarFiltroModelos(string filtro)
        {
            PanelCheckModelos.Children.Clear();
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _modelos
                : _modelos.Where(m => m.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var m in lista)
            {
                var cb = new CheckBox
                {
                    Content   = m.Nombre,
                    Tag       = m.Id,
                    IsChecked = _modelosSeleccionados.Contains(m.Id),
                    FontSize  = 12,
                    Padding   = new Avalonia.Thickness(4, 2)
                };
                cb.IsCheckedChanged += (_, _) =>
                {
                    if (cb.IsChecked == true) _modelosSeleccionados.Add((int)cb.Tag!);
                    else                      _modelosSeleccionados.Remove((int)cb.Tag!);
                    ActualizarResumenModelos();
                };
                PanelCheckModelos.Children.Add(cb);
            }
        }

        private void ActualizarFiltroMotores(string filtro)
        {
            PanelCheckMotores.Children.Clear();
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _motores
                : _motores.Where(m => m.Codigo.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var m in lista)
            {
                var cb = new CheckBox
                {
                    Content   = m.Codigo,
                    Tag       = m.Id,
                    IsChecked = _motoresSeleccionados.Contains(m.Id),
                    FontSize  = 12,
                    Padding   = new Avalonia.Thickness(4, 2)
                };
                cb.IsCheckedChanged += (_, _) =>
                {
                    if (cb.IsChecked == true) _motoresSeleccionados.Add((int)cb.Tag!);
                    else                      _motoresSeleccionados.Remove((int)cb.Tag!);
                    ActualizarResumenMotores();
                };
                PanelCheckMotores.Children.Add(cb);
            }
        }

        private void ActualizarResumenModelos()
        {
            TxtResumenModelos.Text = _modelosSeleccionados.Count == 0
                ? "Sin selección"
                : $"{_modelosSeleccionados.Count} seleccionado(s)";
        }

        private void ActualizarResumenMotores()
        {
            TxtResumenMotores.Text = _motoresSeleccionados.Count == 0
                ? "Sin selección"
                : $"{_motoresSeleccionados.Count} seleccionado(s)";
        }

        private void SetModelosSeleccionados(HashSet<int> ids)
        {
            _modelosSeleccionados = ids;
            ActualizarFiltroModelos(TxtBuscarModelos.Text ?? string.Empty);
            ActualizarResumenModelos();
        }

        private void SetMotoresSeleccionados(HashSet<int> ids)
        {
            _motoresSeleccionados = ids;
            ActualizarFiltroMotores(TxtBuscarMotores.Text ?? string.Empty);
            ActualizarResumenMotores();
        }

        // ── Eventos de popup ─────────────────────────────────────────────────

        private void BtnTipo_Click(object? sender, RoutedEventArgs e)
            => PopupTipo.IsOpen = !PopupTipo.IsOpen;

        private void BtnMarca_Click(object? sender, RoutedEventArgs e)
            => PopupMarca.IsOpen = !PopupMarca.IsOpen;

        private void BtnModelos_Click(object? sender, RoutedEventArgs e)
            => PopupModelos.IsOpen = !PopupModelos.IsOpen;

        private void BtnMotores_Click(object? sender, RoutedEventArgs e)
            => PopupMotores.IsOpen = !PopupMotores.IsOpen;

        private void PopupTipo_Closed(object? sender, EventArgs e)    => ActualizarResumenTipo();
        private void PopupMarca_Closed(object? sender, EventArgs e)   => ActualizarResumenMarca();
        private void PopupModelos_Closed(object? sender, EventArgs e) => ActualizarResumenModelos();
        private void PopupMotores_Closed(object? sender, EventArgs e) => ActualizarResumenMotores();

        private void BuscarModelos_TextChanged(object? sender, TextChangedEventArgs e)
            => ActualizarFiltroModelos(TxtBuscarModelos.Text ?? string.Empty);

        private void BuscarMotores_TextChanged(object? sender, TextChangedEventArgs e)
            => ActualizarFiltroMotores(TxtBuscarMotores.Text ?? string.Empty);

        // ── Indicador de modo ────────────────────────────────────────────────

        private void SetModoNuevo()
        {
            BadgeNuevo.IsVisible    = true;
            BadgeEditando.IsVisible = false;
            TxtModoDetalle.Text     = "Completa los campos para agregar un repuesto";
            BtnEliminar.IsVisible   = false;
        }

        private void SetModoEditando()
        {
            BadgeNuevo.IsVisible    = false;
            BadgeEditando.IsVisible = true;
            TxtModoDetalle.Text     = $"Modificando ID #{_idSeleccionado}";
            BtnEliminar.IsVisible   = true;
        }

        // ── Barra de fórmula ─────────────────────────────────────────────────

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
            var label    = FormulaBarCampo.Text;
            _actualizandoFormula = true;
            switch (propName ?? label)
            {
                case nameof(RepuestoRow.CodigoDistro):
                case "Cód. Distro":  TxtCodDistro.Text  = FormulaBarValor.Text; break;
                case nameof(RepuestoRow.CodigoInterno):
                case "Cód. Interno": TxtCodInterno.Text = FormulaBarValor.Text; break;
                case nameof(RepuestoRow.Year):
                case "Año":          TxtYear.Text       = FormulaBarValor.Text; break;
                case nameof(RepuestoRow.Medida):   TxtMedida.Text   = FormulaBarValor.Text; break;
                case nameof(RepuestoRow.Cantidad): TxtCantidad.Text = FormulaBarValor.Text; break;
                case nameof(RepuestoRow.Precio):   TxtPrecio.Text   = FormulaBarValor.Text; break;
            }
            _actualizandoFormula = false;
        }

        private void ActualizarFormulaDesde(string label, string valor)
        {
            FormulaBarCampo.Text = label;
            _actualizandoFormula = true;
            FormulaBarValor.Text = valor;
            _actualizandoFormula = false;
        }

        private void TxtCodDistro_GotFocus(object? sender, RoutedEventArgs e)  => ActualizarFormulaDesde("Cód. Distro",  TxtCodDistro.Text  ?? string.Empty);
        private void TxtCodInterno_GotFocus(object? sender, RoutedEventArgs e) => ActualizarFormulaDesde("Cód. Interno", TxtCodInterno.Text ?? string.Empty);
        private void TxtYear_GotFocus(object? sender, RoutedEventArgs e)       => ActualizarFormulaDesde("Año",          TxtYear.Text       ?? string.Empty);
        private void TxtMedida_GotFocus(object? sender, RoutedEventArgs e)     => ActualizarFormulaDesde("Medida",       TxtMedida.Text     ?? string.Empty);
        private void TxtCantidad_GotFocus(object? sender, RoutedEventArgs e)   => ActualizarFormulaDesde("Cantidad",     TxtCantidad.Text   ?? string.Empty);
        private void TxtPrecio_GotFocus(object? sender, RoutedEventArgs e)     => ActualizarFormulaDesde("Precio",       TxtPrecio.Text     ?? string.Empty);

        private void SincronizarCampoAFormula(TextBox campo, string label)
        {
            if (_actualizandoFormula || !campo.IsFocused) return;
            ActualizarFormulaDesde(label, campo.Text ?? string.Empty);
        }

        private void TxtCodDistro_TextChanged(object? sender, TextChangedEventArgs e)  => SincronizarCampoAFormula(TxtCodDistro,  "Cód. Distro");
        private void TxtCodInterno_TextChanged(object? sender, TextChangedEventArgs e) => SincronizarCampoAFormula(TxtCodInterno, "Cód. Interno");
        private void TxtYear_TextChanged(object? sender, TextChangedEventArgs e)       => SincronizarCampoAFormula(TxtYear,       "Año");
        private void TxtMedida_TextChanged(object? sender, TextChangedEventArgs e)     => SincronizarCampoAFormula(TxtMedida,     "Medida");
        private void TxtCantidad_TextChanged(object? sender, TextChangedEventArgs e)   => SincronizarCampoAFormula(TxtCantidad,   "Cantidad");
        private void TxtPrecio_TextChanged(object? sender, TextChangedEventArgs e)     => SincronizarCampoAFormula(TxtPrecio,     "Precio");

        // ── Selección en tabla ───────────────────────────────────────────────

        private async void Grid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Grid.SelectedItem is not RepuestoRow row) return;

                _idSeleccionado    = row.Id;
                TxtCodDistro.Text  = row.CodigoDistro;
                TxtCodInterno.Text = row.CodigoInterno;
                TxtYear.Text       = row.Year ?? string.Empty;
                TxtMedida.Text     = row.Medida;
                CmbUnidad.SelectedItem = CmbUnidad.Items
                    .OfType<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content?.ToString() == row.UnidadMedida)
                    ?? CmbUnidad.Items.OfType<ComboBoxItem>().First();
                TxtCantidad.Text   = row.Cantidad;
                TxtPrecio.Text     = row.Precio;

                SetTipoSeleccionado(_tipos.FirstOrDefault(t => t.Id == row.IdTipoRepuesto));

                var marcasRel  = await _repoRM.ObtenerPorRepuestoAsync(row.Id);
                var modelosRel = await _repoRMo.ObtenerPorRepuestoAsync(row.Id);
                var motoresRel = await _repoRMot.ObtenerPorRepuestoAsync(row.Id);

                var idMarca = marcasRel.Select(x => x.IdMarca).FirstOrDefault();
                SetMarcaSeleccionada(idMarca != 0 ? _marcas.FirstOrDefault(m => m.Id == idMarca) : null);
                SetModelosSeleccionados(modelosRel.Select(x => x.IdModelo).ToHashSet());
                SetMotoresSeleccionados(motoresRel.Select(x => x.IdMotor).ToHashSet());

                SetModoEditando();
            }
            catch (Exception ex)
            {
                await MessageBoxManager
                    .GetMessageBoxStandard("Error", $"Operación fallida: {ex.Message}", ButtonEnum.Ok, Icon.Error)
                    .ShowAsync();
            }
        }

        // ── Botón Limpiar ────────────────────────────────────────────────────

        private void Limpiar_Click(object? sender, RoutedEventArgs e)
        {
            _idSeleccionado    = 0;
            TxtCodDistro.Text  = string.Empty;
            TxtCodInterno.Text = string.Empty;
            TxtYear.Text       = string.Empty;
            TxtMedida.Text     = string.Empty;
            TxtCantidad.Text   = string.Empty;
            TxtPrecio.Text     = string.Empty;
            CmbUnidad.SelectedIndex = 0;
            SetTipoSeleccionado(null);
            SetMarcaSeleccionada(null);
            SetModelosSeleccionados([]);
            SetMotoresSeleccionados([]);
            TxtBuscarTipo.Text    = string.Empty;
            TxtBuscarMarca.Text   = string.Empty;
            TxtBuscarModelos.Text = string.Empty;
            TxtBuscarMotores.Text = string.Empty;
            Grid.SelectedItem     = null;
            FormulaBarCampo.Text  = "—";
            FormulaBarValor.Text  = string.Empty;
            SetModoNuevo();
        }

        // ── Botones CRUD ─────────────────────────────────────────────────────

        private void Nuevo_Click(object? sender, RoutedEventArgs e)
        {
            Limpiar_Click(sender, e);
            TxtCodDistro.Focus();
        }

        private async void Guardar_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtCodDistro.Text) ||
                    string.IsNullOrWhiteSpace(TxtCodInterno.Text) ||
                    _tipoSeleccionado == null ||
                    string.IsNullOrWhiteSpace(TxtCantidad.Text) ||
                    string.IsNullOrWhiteSpace(TxtPrecio.Text))
                {
                    await MessageBoxManager
                        .GetMessageBoxStandard("Validación", "Completa todos los campos obligatorios.", ButtonEnum.Ok, Icon.Warning)
                        .ShowAsync();
                    return;
                }

                if (!int.TryParse(TxtCantidad.Text, out _))
                {
                    await MessageBoxManager
                        .GetMessageBoxStandard("Validación", "La cantidad debe ser un número entero.", ButtonEnum.Ok, Icon.Warning)
                        .ShowAsync();
                    return;
                }

                if (!decimal.TryParse(TxtPrecio.Text,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out _))
                {
                    await MessageBoxManager
                        .GetMessageBoxStandard("Validación", "El precio debe ser un número válido (ej: 19.99).", ButtonEnum.Ok, Icon.Warning)
                        .ShowAsync();
                    return;
                }

                var repuesto = new Repuesto
                {
                    Id             = _idSeleccionado,
                    CodigoDistro   = TxtCodDistro.Text!.Trim(),
                    CodigoInterno  = TxtCodInterno.Text!.Trim(),
                    IdTipoRepuesto = _tipoSeleccionado!.Id,
                    Year           = string.IsNullOrWhiteSpace(TxtYear.Text) ? null : TxtYear.Text.Trim(),
                    Medida         = TxtMedida.Text?.Trim() ?? string.Empty,
                    UnidadMedida   = (CmbUnidad.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "cm",
                    Cantidad       = TxtCantidad.Text!.Trim(),
                    Precio         = TxtPrecio.Text!.Trim(),
                };

                int idRepuesto;
                if (_idSeleccionado == 0)
                {
                    idRepuesto = await _repoRepuesto.InsertarAsync(repuesto);
                }
                else
                {
                    idRepuesto = _idSeleccionado;
                    await _repoRepuesto.ActualizarAsync(repuesto);
                    await _repoRM.EliminarPorRepuestoAsync(idRepuesto);
                    await _repoRMo.EliminarPorRepuestoAsync(idRepuesto);
                    await _repoRMot.EliminarPorRepuestoAsync(idRepuesto);
                }

                if (_marcaSeleccionada != null)
                    await _repoRM.InsertarAsync(new RepuestoMarca { IdRepuesto = idRepuesto, IdMarca = _marcaSeleccionada.Id });

                foreach (var id in _modelosSeleccionados)
                    await _repoRMo.InsertarAsync(new RepuestoModelo { IdRepuesto = idRepuesto, IdModelo = id });

                foreach (var id in _motoresSeleccionados)
                    await _repoRMot.InsertarAsync(new RepuestoMotor { IdRepuesto = idRepuesto, IdMotor = id });

                Limpiar_Click(sender, e);
                await CargarGridAsync();
            }
            catch (Exception ex)
            {
                await MessageBoxManager
                    .GetMessageBoxStandard("Error", $"No se pudo guardar: {ex.Message}", ButtonEnum.Ok, Icon.Error)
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
                        .GetMessageBoxStandard("Aviso", "Selecciona un repuesto para eliminar.", ButtonEnum.Ok, Icon.Info)
                        .ShowAsync();
                    return;
                }

                var result = await MessageBoxManager
                    .GetMessageBoxStandard("Confirmar", "¿Eliminar este repuesto y todas sus relaciones?", ButtonEnum.YesNo, Icon.Question)
                    .ShowAsync();
                if (result != ButtonResult.Yes) return;

                await _repoRM.EliminarPorRepuestoAsync(_idSeleccionado);
                await _repoRMo.EliminarPorRepuestoAsync(_idSeleccionado);
                await _repoRMot.EliminarPorRepuestoAsync(_idSeleccionado);
                await _repoRepuesto.EliminarAsync(_idSeleccionado);

                Limpiar_Click(sender, e);
                await CargarGridAsync();
            }
            catch (Exception ex)
            {
                await MessageBoxManager
                    .GetMessageBoxStandard("Error", $"No se pudo eliminar: {ex.Message}", ButtonEnum.Ok, Icon.Error)
                    .ShowAsync();
            }
        }
    }
}
