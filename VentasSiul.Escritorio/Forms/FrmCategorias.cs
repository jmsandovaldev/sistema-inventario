using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VentasSiul.Escritorio.Helpers;
using VentasSiul.Escritorio.Services;
using VentasSiul.Models.DTOs;

namespace VentasSiul.Escritorio.Forms
{
    public partial class FrmCategorias : Form
    {
        private readonly ApiClient _api;
        private List<CategoriaDTO> _categorias;
        private CategoriaDTO? _categoriaSeleccionada;

        public FrmCategorias()
        {
            InitializeComponent();
            _api = new ApiClient();
            _categorias = new List<CategoriaDTO>();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            this.Load += async (s, e) => await CargarCategorias();

            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnGuardar.Click += async (s, e) => await GuardarCategoria();
            btnEliminar.Click += async (s, e) => await EliminarCategoria();
            btnCancelar.Click += (s, e) => this.Close();
            btnBuscar.Click += (s, e) => FiltrarCategorias();

            dgvCategorias.SelectionChanged += (s, e) => SeleccionarCategoria();
            dgvCategorias.CellDoubleClick += (s, e) => SeleccionarCategoria();

            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    FiltrarCategorias();
                    e.SuppressKeyPress = true;
                }
            };
        }

        private async Task CargarCategorias()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                var resultado = await _api.GetCategoriasAsync();

                _categorias = resultado ?? new List<CategoriaDTO>();

                MostrarCategorias(_categorias);
                lblTotal.Text = $"Total: {_categorias.Count} categorias";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorias: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void MostrarCategorias(List<CategoriaDTO> categorias)
        {
            if (categorias == null) return;

            dgvCategorias.Rows.Clear();

            foreach (var cat in categorias)
            {
                dgvCategorias.Rows.Add(
                    cat.Id,
                    cat.Nombre ?? "",
                    cat.Descripcion ?? "",
                    cat.Activo ? "Activa" : "Inactiva",
                    cat.CantidadProductos
                );
            }

            if (dgvCategorias.Rows.Count > 0)
                dgvCategorias.Rows[0].Selected = false;
        }

        private void FiltrarCategorias()
        {
            if (_categorias == null) return;

            var busqueda = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(busqueda))
            {
                MostrarCategorias(_categorias);
                return;
            }

            var filtradas = _categorias
                .Where(c => (c.Nombre ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                           (c.Descripcion ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();

            MostrarCategorias(filtradas);
        }

        private void SeleccionarCategoria()
        {
            if (dgvCategorias.SelectedRows.Count == 0) return;
            if (_categorias == null) return;

            var id = Convert.ToInt32(dgvCategorias.SelectedRows[0].Cells["Id"].Value);
            _categoriaSeleccionada = _categorias.FirstOrDefault(c => c.Id == id);

            if (_categoriaSeleccionada != null)
            {
                txtNombre.Text = _categoriaSeleccionada.Nombre ?? "";
                txtDescripcion.Text = _categoriaSeleccionada.Descripcion ?? "";
                chkActiva.Checked = _categoriaSeleccionada.Activo;
                btnEliminar.Enabled = true;
                lblModo.Text = $"Editando: {_categoriaSeleccionada.Nombre}";
                lblModo.ForeColor = Color.FromArgb(241, 196, 15);
            }
        }

        private void LimpiarFormulario()
        {
            _categoriaSeleccionada = null;
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkActiva.Checked = true;
            btnEliminar.Enabled = false;
            lblModo.Text = "Nueva categoria";
            lblModo.ForeColor = Color.FromArgb(46, 204, 113);
            dgvCategorias.ClearSelection();
            txtNombre.Focus();
        }

        private async Task GuardarCategoria()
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

                if (_categoriaSeleccionada == null)
                {
                    var nueva = new CategoriaCreateDTO
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim()
                    };

                    await _api.CrearCategoriaAsync(nueva);
                    MessageBox.Show("Categoria creada correctamente", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var actualizada = new CategoriaUpdateDTO
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim()
                    };

                    await _api.ActualizarCategoriaAsync(_categoriaSeleccionada.Id, actualizada);
                    MessageBox.Show("Categoria actualizada correctamente", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarFormulario();
                await CargarCategorias();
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

        private async Task EliminarCategoria()
        {
            if (_categoriaSeleccionada == null) return;

            var result = MessageBox.Show(
                $"Seguro que deseas eliminar la categoria '{_categoriaSeleccionada.Nombre}'?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                btnEliminar.Enabled = false;

                await _api.EliminarCategoriaAsync(_categoriaSeleccionada.Id);

                MessageBox.Show("Categoria eliminada correctamente", "Exito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                await CargarCategorias();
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
    }
}