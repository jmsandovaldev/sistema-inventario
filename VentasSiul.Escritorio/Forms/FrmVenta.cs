using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VentasSiul.Models.Entities;  
using VentasSiul.Escritorio.Helpers;
using VentasSiul.Models.DTOs;

namespace VentasSiul.Escritorio.Forms
{
    public partial class FrmVenta : Form
    {
        private readonly List<DetalleVenta> _detalles;
        private decimal _subtotal;
        private decimal _iva;
        private decimal _total;
        private Cliente? _clienteActual;

        public FrmVenta()
        {
            InitializeComponent();
            _detalles = new List<DetalleVenta>();
            ConfigurarEventos();
            ConfigurarFormato();
            txtCodigoBarras.Focus();
        }

        private void ConfigurarEventos()
        {
            // Agregar producto con Enter
            txtCodigoBarras.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    AgregarProductoPorCodigo(txtCodigoBarras.Text);
                    txtCodigoBarras.Clear();
                    e.SuppressKeyPress = true;
                }
            };

            // Botones
            btnAgregar.Click += (s, e) =>
            {
                AgregarProductoPorCodigo(txtCodigoBarras.Text);
                txtCodigoBarras.Clear();
            };

            btnEliminar.Click += (s, e) => EliminarProductoSeleccionado();
            btnLimpiar.Click += (s, e) => LimpiarVenta();
            btnCobrar.Click += (s, e) => ProcesarVenta();
            btnCancelar.Click += (s, e) => this.Close();
            btnBuscarCliente.Click += (s, e) => BuscarCliente();
            btnQuitarCliente.Click += (s, e) => QuitarCliente();

            // Evento del grid
            dgvDetalles.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    dgvDetalles.Rows[e.RowIndex].Selected = true;
                }
            };

            // Tecla Suprimir para eliminar
            dgvDetalles.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete)
                {
                    EliminarProductoSeleccionado();
                    e.SuppressKeyPress = true;
                }
            };
        }

        private void ConfigurarFormato()
        {
            // Configurar grid
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.Columns.Clear();

            dgvDetalles.Columns.Add("Codigo", "Código");
            dgvDetalles.Columns.Add("Producto", "Producto");
            dgvDetalles.Columns.Add("Cantidad", "Cantidad");
            dgvDetalles.Columns.Add("Precio", "Precio Unit.");
            dgvDetalles.Columns.Add("Subtotal", "Subtotal");

            // Usar ! para decirle al compilador que NO es null
            dgvDetalles.Columns["Codigo"]!.Width = 100;
            dgvDetalles.Columns["Producto"]!.Width = 200;
            dgvDetalles.Columns["Cantidad"]!.Width = 80;
            dgvDetalles.Columns["Precio"]!.Width = 100;
            dgvDetalles.Columns["Subtotal"]!.Width = 100;

            // Formato de moneda
            dgvDetalles.Columns["Precio"]!.DefaultCellStyle.Format = "C2";
            dgvDetalles.Columns["Subtotal"]!.DefaultCellStyle.Format = "C2";

            // ==================== TEMA OSCURO ====================
            dgvDetalles.BackgroundColor = ThemeColors.FondoGrid;
            dgvDetalles.GridColor = ThemeColors.BordePanel;
            dgvDetalles.ForeColor = ThemeColors.TextoPrincipal;
            dgvDetalles.DefaultCellStyle.BackColor = ThemeColors.FondoGrid;
            dgvDetalles.DefaultCellStyle.ForeColor = ThemeColors.TextoPrincipal;
            dgvDetalles.DefaultCellStyle.SelectionBackColor = ThemeColors.BotonPrimario;
            dgvDetalles.DefaultCellStyle.SelectionForeColor = ThemeColors.TextoPrincipal;
            dgvDetalles.ColumnHeadersDefaultCellStyle.BackColor = ThemeColors.FondoGridHeader;
            dgvDetalles.ColumnHeadersDefaultCellStyle.ForeColor = ThemeColors.TextoPrincipal;
            dgvDetalles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvDetalles.EnableHeadersVisualStyles = false;

            // Alineación
            // Alineación
            dgvDetalles.Columns["Cantidad"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetalles.Columns["Precio"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDetalles.Columns["Subtotal"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private async void AgregarProductoPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingresa un código de barras", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var producto = await BuscarProducto(codigo);

                if (producto == null)
                {
                    MessageBox.Show("Producto no encontrado", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (producto.Stock <= 0)
                {
                    MessageBox.Show("Producto sin stock disponible", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var detalleExistente = _detalles.Find(d => d.ProductoId == producto.Id);

                if (detalleExistente != null)
                {
                    detalleExistente.Cantidad++;
                    detalleExistente.Subtotal = detalleExistente.Cantidad * detalleExistente.PrecioUnitario;
                }
                else
                {
                    _detalles.Add(new DetalleVenta
                    {
                        ProductoId = producto.Id,
                        Producto = producto,
                        Cantidad = 1,
                        PrecioUnitario = producto.PrecioVenta,
                        Subtotal = producto.PrecioVenta
                    });
                }

                ActualizarGrid();
                CalcularTotales();
                txtCodigoBarras.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar producto: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static async Task<Producto?> BuscarProducto(string codigo)
        {
            await Task.Delay(100);

            var productos = new List<Producto>
            {
                new Producto { Id = 1, CodigoBarras = "123456", Nombre = "Martillo", PrecioVenta = 15.99m, Stock = 50 },
                new Producto { Id = 2, CodigoBarras = "789012", Nombre = "Clavos 1kg", PrecioVenta = 5.99m, Stock = 100 },
                new Producto { Id = 3, CodigoBarras = "345678", Nombre = "Papel Bond", PrecioVenta = 8.50m, Stock = 200 },
                new Producto { Id = 4, CodigoBarras = "901234", Nombre = "Lapicero", PrecioVenta = 2.50m, Stock = 150 }
            };

            return productos.FirstOrDefault(p => p.CodigoBarras == codigo);
        }

        private void ActualizarGrid()
        {
            dgvDetalles.Rows.Clear();

            foreach (var detalle in _detalles)
            {
                dgvDetalles.Rows.Add(
                    detalle.Producto?.CodigoBarras ?? "",
                    detalle.Producto?.Nombre ?? "",
                    detalle.Cantidad,
                    detalle.PrecioUnitario,
                    detalle.Subtotal
                );
            }
        }

        private void CalcularTotales()
        {
            _subtotal = _detalles.Sum(d => d.Subtotal);
            _iva = _subtotal * 0.16m;
            _total = _subtotal + _iva;

            lblSubtotal.Text = _subtotal.ToString("C2");
            lblIva.Text = _iva.ToString("C2");
            lblTotal.Text = _total.ToString("C2");
            lblArticulos.Text = _detalles.Count.ToString();
        }

        private void EliminarProductoSeleccionado()
        {
            if (dgvDetalles.SelectedRows.Count > 0)
            {
                var index = dgvDetalles.SelectedRows[0].Index;
                if (index < _detalles.Count)
                {
                    _detalles.RemoveAt(index);
                    ActualizarGrid();
                    CalcularTotales();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para eliminar", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LimpiarVenta()
        {
            var result = MessageBox.Show("¿Seguro que deseas limpiar la venta?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _detalles.Clear();
                _clienteActual = null;
                ActualizarGrid();
                CalcularTotales();
                lblCliente.Text = "Cliente: General";
                txtCodigoBarras.Focus();
            }
        }

        private void BuscarCliente()
        {
            _clienteActual = new Cliente
            {
                Id = 1,
                NombreCompleto = "Cliente Ejemplo",
                Email = "cliente@email.com"
            };
            lblCliente.Text = $"Cliente: {_clienteActual.NombreCompleto}";
        }

        private void QuitarCliente()
        {
            _clienteActual = null;
            lblCliente.Text = "Cliente: General";
        }

        private async void ProcesarVenta()
        {
            if (_detalles.Count == 0)
            {
                MessageBox.Show("Agrega productos a la venta", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cboFormaPago.Text))
            {
                MessageBox.Show("Selecciona una forma de pago", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Total a cobrar: {_total:C2}\n¿Confirmar venta?",
                "Confirmar Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    btnCobrar.Enabled = false;
                    btnCobrar.Text = "⏳ Procesando...";

                    await Task.Delay(1500);

                    MessageBox.Show($"✅ Venta realizada con éxito\nTotal: {_total:C2}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _detalles.Clear();
                    _clienteActual = null;
                    ActualizarGrid();
                    CalcularTotales();
                    lblCliente.Text = "Cliente: General";
                    txtCodigoBarras.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al procesar venta: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnCobrar.Enabled = true;
                    btnCobrar.Text = "💰 Cobrar";
                }
            }
        }
    }
}