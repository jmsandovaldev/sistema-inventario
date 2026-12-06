using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VentasSiul.Escritorio.Helpers;
using VentasSiul.Escritorio.Services;
using VentasSiul.Models.DTOs;

namespace VentasSiul.Escritorio.Forms
{
    public partial class FrmProductos : Form
    {
        private readonly ApiClient _api;
        private List<ProductoDTO> _productos;
        private List<CategoriaDTO> _categorias;
        private ProductoDTO? _productoSeleccionado;
        private string? _imagenUrlActual;
        private string? _rutaImagenLocal;

        public FrmProductos()
        {
            InitializeComponent();
            _api = new ApiClient();
            _productos = new List<ProductoDTO>();
            _categorias = new List<CategoriaDTO>();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            this.Load += async (s, e) => await CargarDatos();

            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnGuardar.Click += async (s, e) => await GuardarProducto();
            btnEliminar.Click += async (s, e) => await EliminarProducto();
            btnCancelar.Click += (s, e) => this.Close();
            btnBuscar.Click += (s, e) => FiltrarProductos();

            dgvProductos.SelectionChanged += (s, e) => SeleccionarProducto();
            dgvProductos.CellDoubleClick += (s, e) => SeleccionarProducto();

            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    FiltrarProductos();
                    e.SuppressKeyPress = true;
                }
            };

            txtCodigoBarras.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    await BuscarPorCodigo();
                    e.SuppressKeyPress = true;
                }
            };

            // ✅ Eventos de imagen
            btnSeleccionarImagen.Click += (s, e) => SeleccionarImagen();
            btnQuitarImagen.Click += (s, e) => QuitarImagen();

            // ✅ NUEVO: Calcular precio sugerido al cambiar precio compra
            txtPrecioCompra.TextChanged += (s, e) => CalcularPrecioSugerido();
        }

        private async Task CargarDatos()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                var categoriasTask = _api.GetCategoriasAsync();
                var productosTask = _api.GetProductosAsync();

                await Task.WhenAll(categoriasTask, productosTask);

                _categorias = categoriasTask.Result ?? new List<CategoriaDTO>();
                _productos = productosTask.Result ?? new List<ProductoDTO>();

                cboCategoria.DataSource = null;
                cboCategoria.DataSource = _categorias;
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "Id";

                MostrarProductos(_productos);
                lblTotal.Text = $"Total: {_productos.Count} productos";

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void MostrarProductos(List<ProductoDTO> productos)
        {
            if (productos == null) return;

            dgvProductos.Rows.Clear();

            foreach (var prod in productos)
            {
                dgvProductos.Rows.Add(
                    prod.Id,
                    prod.CodigoBarras,
                    prod.Nombre,
                    prod.CategoriaNombre ?? "",
                    prod.PrecioVenta.ToString("C2"),
                    prod.Stock,
                    prod.Stock <= prod.StockMinimo ? "Bajo" : "OK"
                );
            }

            if (dgvProductos.Rows.Count > 0)
                dgvProductos.Rows[0].Selected = false;
        }

        private void FiltrarProductos()
        {
            if (_productos == null) return;

            var busqueda = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(busqueda))
            {
                MostrarProductos(_productos);
                return;
            }

            var filtradas = _productos
                .Where(p => (p.Nombre ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                           (p.CodigoBarras ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                           (p.Descripcion ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();

            MostrarProductos(filtradas);
        }

        private async Task BuscarPorCodigo()
        {
            var codigo = txtCodigoBarras.Text.Trim();
            if (string.IsNullOrEmpty(codigo)) return;

            try
            {
                var producto = await _api.GetProductoPorCodigoAsync(codigo);

                if (producto != null)
                {
                    foreach (DataGridViewRow row in dgvProductos.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["Id"].Value) == producto.Id)
                        {
                            row.Selected = true;
                            dgvProductos.FirstDisplayedScrollingRowIndex = row.Index;
                            break;
                        }
                    }

                    txtCodigoBarras.Clear();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarProducto()
        {
            if (dgvProductos.SelectedRows.Count == 0) return;
            if (_productos == null) return;

            var id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["Id"].Value);
            _productoSeleccionado = _productos.FirstOrDefault(p => p.Id == id);

            if (_productoSeleccionado != null)
            {
                txtCodigoBarras.Text = _productoSeleccionado.CodigoBarras ?? "";
                txtNombre.Text = _productoSeleccionado.Nombre ?? "";
                txtDescripcion.Text = _productoSeleccionado.Descripcion ?? "";
                cboCategoria.SelectedValue = _productoSeleccionado.CategoriaId;
                txtPrecioCompra.Text = _productoSeleccionado.PrecioCompra.ToString("F2");
                txtPrecioVenta.Text = _productoSeleccionado.PrecioVenta.ToString("F2");
                txtStock.Text = _productoSeleccionado.Stock.ToString();
                txtStockMinimo.Text = _productoSeleccionado.StockMinimo.ToString();
                txtStockMaximo.Text = _productoSeleccionado.StockMaximo.ToString();
                txtUnidadMedida.Text = _productoSeleccionado.UnidadVenta ?? "Pieza";

                CargarImagenDesdeUrl(_productoSeleccionado.ImagenUrl);

                btnEliminar.Enabled = true;
                lblModo.Text = $"Editando: {_productoSeleccionado.Nombre}";
                lblModo.ForeColor = Color.FromArgb(241, 196, 15);
            }
        }

        private void LimpiarFormulario()
        {
            _productoSeleccionado = null;
            txtCodigoBarras.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            cboCategoria.SelectedIndex = -1;
            txtPrecioCompra.Text = "0.00";
            txtPrecioVenta.Text = "0.00";
            txtStock.Text = "0";
            txtStockMinimo.Text = "0";
            txtStockMaximo.Text = "0";
            txtUnidadMedida.Text = "Pieza";

            picImagen.Image = null;
            _imagenUrlActual = null;
            _rutaImagenLocal = null;

            btnEliminar.Enabled = false;
            lblModo.Text = "Nuevo producto";
            lblModo.ForeColor = Color.FromArgb(46, 204, 113);
            dgvProductos.ClearSelection();
            txtCodigoBarras.Focus();
        }

        private async Task GuardarProducto()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoBarras.Text))
            {
                MessageBox.Show("El codigo de barras es requerido", "Validacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoBarras.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es requerido", "Validacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("Selecciona una categoria", "Validacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategoria.Focus();
                return;
            }

            try
            {
                btnGuardar.Enabled = false;
                btnGuardar.Text = "Guardando...";

                // ✅ Subir imagen si hay una nueva
                string? urlFinal = _imagenUrlActual;

                if (!string.IsNullOrEmpty(_rutaImagenLocal))
                {
                    btnGuardar.Text = "Subiendo imagen...";
                    urlFinal = await _api.SubirImagenAsync(_rutaImagenLocal);
                }

                if (_productoSeleccionado == null)
                {
                    var nuevo = new ProductoCreateDTO
                    {
                        CodigoBarras = txtCodigoBarras.Text.Trim(),
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        CategoriaId = (int)cboCategoria.SelectedValue,
                        Tipo = 1,
                        UnidadVenta = txtUnidadMedida.Text.Trim(),
                        UnidadBase = txtUnidadMedida.Text.Trim(),
                        FactorConversion = 1,
                        PrecioCompra = decimal.Parse(txtPrecioCompra.Text),
                        PrecioVenta = decimal.Parse(txtPrecioVenta.Text),
                        Stock = int.Parse(txtStock.Text),
                        StockMinimo = int.Parse(txtStockMinimo.Text),
                        StockMaximo = int.Parse(txtStockMaximo.Text),
                        ImagenUrl = urlFinal
                    };

                    await _api.CrearProductoAsync(nuevo);
                    MessageBox.Show("Producto creado correctamente", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var actualizado = new ProductoUpdateDTO
                    {
                        CodigoBarras = txtCodigoBarras.Text.Trim(),
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        CategoriaId = (int)cboCategoria.SelectedValue,
                        Tipo = 1,
                        UnidadVenta = txtUnidadMedida.Text.Trim(),
                        UnidadBase = txtUnidadMedida.Text.Trim(),
                        FactorConversion = 1,
                        PrecioCompra = decimal.Parse(txtPrecioCompra.Text),
                        PrecioVenta = decimal.Parse(txtPrecioVenta.Text),
                        Stock = int.Parse(txtStock.Text),
                        StockMinimo = int.Parse(txtStockMinimo.Text),
                        StockMaximo = int.Parse(txtStockMaximo.Text),
                        Estado = 1,
                        ImagenUrl = urlFinal
                    };

                    await _api.ActualizarProductoAsync(_productoSeleccionado.Id, actualizado);
                    MessageBox.Show("Producto actualizado correctamente", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarFormulario();
                await CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
                btnGuardar.Text = "Guardar";
            }
        }

        private async Task EliminarProducto()
        {
            if (_productoSeleccionado == null) return;

            var result = MessageBox.Show(
                $"Seguro que deseas eliminar el producto '{_productoSeleccionado.Nombre}'?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                btnEliminar.Enabled = false;

                await _api.EliminarProductoAsync(_productoSeleccionado.Id);

                MessageBox.Show("Producto eliminado correctamente", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                await CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEliminar.Enabled = true;
            }
        }

        private void CalcularPrecioSugerido()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPrecioCompra.Text))
                    return;

                if (!decimal.TryParse(txtPrecioCompra.Text, out decimal precioCompra))
                    return;

                if (precioCompra <= 0)
                    return;

                // Calcular +50%
                decimal precioConGanancia = precioCompra * 1.50m;

                // Redondear hacia arriba al siguiente múltiplo de 0.50
                decimal precioSugerido = Math.Ceiling(precioConGanancia * 2) / 2;

                // Asignar al precio de venta
                txtPrecioVenta.Text = precioSugerido.ToString("F2");
            }
            catch
            {
                // Ignorar errores de formato
            }
        }

        // ==================== MANEJO DE IMAGEN ====================

        private void SeleccionarImagen()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Seleccionar imagen del producto",
                Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.gif;*.webp"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _rutaImagenLocal = dialog.FileName;
                picImagen.Image = Image.FromFile(_rutaImagenLocal);
                _imagenUrlActual = null;
            }
        }

        private void QuitarImagen()
        {
            picImagen.Image = null;
            _rutaImagenLocal = null;
            _imagenUrlActual = null;
        }

        private void CargarImagenDesdeUrl(string? url)
        {
            picImagen.Image = null;

            if (string.IsNullOrEmpty(url))
            {
                _imagenUrlActual = null;
                return;
            }

            try
            {
                var urlCompleta = $"http://localhost:5091{url}";
                using var client = new System.Net.Http.HttpClient();
                var bytes = client.GetByteArrayAsync(urlCompleta).Result;
                using var ms = new MemoryStream(bytes);
                picImagen.Image = Image.FromStream(ms);
                _imagenUrlActual = url;
                _rutaImagenLocal = null;
            }
            catch
            {
                picImagen.Image = null;
                _imagenUrlActual = null;
            }
        }


        private async void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "Nueva Categoría",
                Size = new Size(450, 350),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = ThemeColors.FondoPrincipal,
                ForeColor = ThemeColors.TextoPrincipal,
                AutoScaleMode = AutoScaleMode.None
            };

            var lblNombre = new Label
            {
                Text = "Nombre: *",
                Location = new Point(20, 20),
                Size = new Size(200, 40), 
                AutoSize = false,
                ForeColor = ThemeColors.TextoPrincipal,
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft 
            };

            var txtNombre = new TextBox
            {
                Location = new Point(20, 60),
                Size = new Size(390, 30),
                BackColor = ThemeColors.FondoInput,
                ForeColor = ThemeColors.TextoPrincipal,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F)
            };

            var lblDescripcion = new Label
            {
                Text = "Descripción:",
                Location = new Point(20, 100),
                Size = new Size(200, 40),
                AutoSize = false,
                ForeColor = ThemeColors.TextoPrincipal,
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var txtDescripcion = new TextBox
            {
                Location = new Point(20, 140),
                Size = new Size(390, 30),
                BackColor = ThemeColors.FondoInput,
                ForeColor = ThemeColors.TextoPrincipal,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F)
            };

            var btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(20, 200),
                Size = new Size(190, 55),
                BackColor = ThemeColors.BotonExito,
                ForeColor = ThemeColors.TextoPrincipal,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                DialogResult = DialogResult.None
            };

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(220, 200),
                Size = new Size(190, 55),
                BackColor = ThemeColors.BotonSecundario,
                ForeColor = ThemeColors.TextoPrincipal,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };

           
            btnGuardar.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es requerido", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                try
                {
                    btnGuardar.Enabled = false;
                    btnGuardar.Text = "Guardando...";

                    var nueva = new CategoriaCreateDTO
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim()
                    };

                    var categoriaCreada = await _api.CrearCategoriaAsync(nueva);

                    MessageBox.Show("Categoría creada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al crear categoría: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnGuardar.Enabled = true;
                    btnGuardar.Text = "Guardar";
                }
            };

            dialog.Controls.Add(lblNombre);
            dialog.Controls.Add(txtNombre);
            dialog.Controls.Add(lblDescripcion);
            dialog.Controls.Add(txtDescripcion);
            dialog.Controls.Add(btnGuardar);
            dialog.Controls.Add(btnCancelar);

            var resultado = dialog.ShowDialog(this);

            if (resultado == DialogResult.OK)
            {
                await RecargarCategorias();
            }
        }

        private async Task RecargarCategorias()
        {
            try
            {
                _categorias = await _api.GetCategoriasAsync() ?? new List<CategoriaDTO>();

                cboCategoria.DataSource = null;
                cboCategoria.DataSource = _categorias;
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "Id";

                // Seleccionar la última categoría creada (la más reciente)
                if (_categorias.Count > 0)
                {
                    var ultima = _categorias.OrderByDescending(c => c.Id).FirstOrDefault();
                    if (ultima != null)
                        cboCategoria.SelectedValue = ultima.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al recargar categorias: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}