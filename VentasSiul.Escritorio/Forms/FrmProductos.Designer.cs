using System.Drawing;
using VentasSiul.Escritorio.Helpers;

namespace VentasSiul.Escritorio.Forms
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;

        // Controles existentes
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblCodigoBarras;
        private System.Windows.Forms.TextBox txtCodigoBarras;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblPrecioCompra;
        private System.Windows.Forms.TextBox txtPrecioCompra;
        private System.Windows.Forms.Label lblPrecioVenta;
        private System.Windows.Forms.TextBox txtPrecioVenta;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblStockMinimo;
        private System.Windows.Forms.TextBox txtStockMinimo;
        private System.Windows.Forms.Label lblStockMaximo;
        private System.Windows.Forms.TextBox txtStockMaximo;
        private System.Windows.Forms.Label lblUnidadMedida;
        private System.Windows.Forms.TextBox txtUnidadMedida;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnAgregarCategoria;
        private System.Windows.Forms.PictureBox picImagen;
        private System.Windows.Forms.Button btnSeleccionarImagen;
        private System.Windows.Forms.Button btnQuitarImagen;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFormulario = new System.Windows.Forms.Panel();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblCodigoBarras = new System.Windows.Forms.Label();
            this.txtCodigoBarras = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.lblPrecioCompra = new System.Windows.Forms.Label();
            this.txtPrecioCompra = new System.Windows.Forms.TextBox();
            this.lblPrecioVenta = new System.Windows.Forms.Label();
            this.txtPrecioVenta = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblStockMinimo = new System.Windows.Forms.Label();
            this.txtStockMinimo = new System.Windows.Forms.TextBox();
            this.lblStockMaximo = new System.Windows.Forms.Label();
            this.txtStockMaximo = new System.Windows.Forms.TextBox();
            this.lblUnidadMedida = new System.Windows.Forms.Label();
            this.txtUnidadMedida = new System.Windows.Forms.TextBox();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pnlBusqueda = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.picImagen = new System.Windows.Forms.PictureBox();
            this.btnSeleccionarImagen = new System.Windows.Forms.Button();
            this.btnQuitarImagen = new System.Windows.Forms.Button();
            this.btnAgregarCategoria = new System.Windows.Forms.Button();
            this.pnlTitulo.SuspendLayout();
            this.pnlFormulario.SuspendLayout();
            this.pnlBusqueda.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImagen)).BeginInit();
            this.SuspendLayout();

            // ==================== pnlTitulo ====================
            this.pnlTitulo.BackColor = ThemeColors.BotonNeutro;
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitulo.Location = new System.Drawing.Point(0, 0);
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.Size = new System.Drawing.Size(1100, 60);
            this.pnlTitulo.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = ThemeColors.TextoPrincipal;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(200, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Productos";

            // ==================== pnlFormulario ====================
            this.pnlFormulario.BackColor = ThemeColors.FondoPanel;
            this.pnlFormulario.Controls.Add(this.lblModo);
            this.pnlFormulario.Controls.Add(this.lblCodigoBarras);
            this.pnlFormulario.Controls.Add(this.txtCodigoBarras);
            this.pnlFormulario.Controls.Add(this.lblNombre);
            this.pnlFormulario.Controls.Add(this.txtNombre);
            this.pnlFormulario.Controls.Add(this.lblDescripcion);
            this.pnlFormulario.Controls.Add(this.txtDescripcion);
            this.pnlFormulario.Controls.Add(this.lblCategoria);
            this.pnlFormulario.Controls.Add(this.cboCategoria);
            this.pnlFormulario.Controls.Add(this.lblPrecioCompra);
            this.pnlFormulario.Controls.Add(this.txtPrecioCompra);
            this.pnlFormulario.Controls.Add(this.lblPrecioVenta);
            this.pnlFormulario.Controls.Add(this.txtPrecioVenta);
            this.pnlFormulario.Controls.Add(this.lblStock);
            this.pnlFormulario.Controls.Add(this.txtStock);
            this.pnlFormulario.Controls.Add(this.lblStockMinimo);
            this.pnlFormulario.Controls.Add(this.txtStockMinimo);
            this.pnlFormulario.Controls.Add(this.lblStockMaximo);
            this.pnlFormulario.Controls.Add(this.txtStockMaximo);
            this.pnlFormulario.Controls.Add(this.lblUnidadMedida);
            this.pnlFormulario.Controls.Add(this.txtUnidadMedida);
            this.pnlFormulario.Controls.Add(this.btnNuevo);
            this.pnlFormulario.Controls.Add(this.btnGuardar);
            this.pnlFormulario.Controls.Add(this.btnEliminar);
            this.pnlFormulario.Controls.Add(this.btnCancelar);
            this.pnlFormulario.Controls.Add(this.picImagen);
            this.pnlFormulario.Controls.Add(this.btnSeleccionarImagen);
            this.pnlFormulario.Controls.Add(this.btnQuitarImagen);
            this.pnlFormulario.Location = new System.Drawing.Point(12, 75);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(400, 850);
            this.pnlFormulario.TabIndex = 1;
            this.pnlFormulario.Controls.Add(this.btnAgregarCategoria);

            // lblModo
            this.lblModo.AutoSize = true;
            this.lblModo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblModo.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblModo.Location = new System.Drawing.Point(15, 15);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(150, 21);
            this.lblModo.TabIndex = 0;
            this.lblModo.Text = "Nuevo producto";

            // lblCodigoBarras
            this.lblCodigoBarras.AutoSize = true;
            this.lblCodigoBarras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCodigoBarras.ForeColor = ThemeColors.TextoPrincipal;
            this.lblCodigoBarras.Location = new System.Drawing.Point(15, 50);
            this.lblCodigoBarras.Name = "lblCodigoBarras";
            this.lblCodigoBarras.Size = new System.Drawing.Size(100, 15);
            this.lblCodigoBarras.TabIndex = 1;
            this.lblCodigoBarras.Text = "Codigo de Barras: *";

            // txtCodigoBarras
            this.txtCodigoBarras.BackColor = ThemeColors.FondoInput;
            this.txtCodigoBarras.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodigoBarras.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCodigoBarras.ForeColor = ThemeColors.TextoPrincipal;
            this.txtCodigoBarras.Location = new System.Drawing.Point(15, 70);
            this.txtCodigoBarras.Name = "txtCodigoBarras";
            this.txtCodigoBarras.Size = new System.Drawing.Size(370, 25);
            this.txtCodigoBarras.TabIndex = 2;

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombre.ForeColor = ThemeColors.TextoPrincipal;
            this.lblNombre.Location = new System.Drawing.Point(15, 105);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(100, 15);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "Nombre: *";

            // txtNombre
            this.txtNombre.BackColor = ThemeColors.FondoInput;
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.ForeColor = ThemeColors.TextoPrincipal;
            this.txtNombre.Location = new System.Drawing.Point(15, 125);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(370, 25);
            this.txtNombre.TabIndex = 4;

            // lblDescripcion
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescripcion.ForeColor = ThemeColors.TextoPrincipal;
            this.lblDescripcion.Location = new System.Drawing.Point(15, 160);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(100, 15);
            this.lblDescripcion.TabIndex = 5;
            this.lblDescripcion.Text = "Descripcion:";

            // txtDescripcion
            this.txtDescripcion.BackColor = ThemeColors.FondoInput;
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescripcion.ForeColor = ThemeColors.TextoPrincipal;
            this.txtDescripcion.Location = new System.Drawing.Point(15, 180);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(370, 60);
            this.txtDescripcion.TabIndex = 6;

            // lblCategoria
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategoria.ForeColor = ThemeColors.TextoPrincipal;
            this.lblCategoria.Location = new System.Drawing.Point(15, 250);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(100, 15);
            this.lblCategoria.TabIndex = 7;
            this.lblCategoria.Text = "Categoria: *";

            // cboCategoria
            this.cboCategoria.BackColor = ThemeColors.FondoInput;
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCategoria.ForeColor = ThemeColors.TextoPrincipal;
            this.cboCategoria.Location = new System.Drawing.Point(15, 270);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new System.Drawing.Size(335, 25);
            this.cboCategoria.TabIndex = 8;

            // btnAgregarCategoria
            this.btnAgregarCategoria.BackColor = Color.FromArgb(46, 204, 113); // Verde
            this.btnAgregarCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarCategoria.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnAgregarCategoria.ForeColor = Color.White;
            this.btnAgregarCategoria.Location = new Point(350, 270);
            this.btnAgregarCategoria.Name = "btnAgregarCategoria";
            this.btnAgregarCategoria.Size = new Size(32, 22);
            this.btnAgregarCategoria.TabIndex = 9;
            this.btnAgregarCategoria.Text = "+";
            this.btnAgregarCategoria.UseVisualStyleBackColor = false;
            this.btnAgregarCategoria.Click += new System.EventHandler(this.btnAgregarCategoria_Click);

            // lblPrecioCompra
            this.lblPrecioCompra.AutoSize = true;
            this.lblPrecioCompra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrecioCompra.ForeColor = ThemeColors.TextoPrincipal;
            this.lblPrecioCompra.Location = new System.Drawing.Point(15, 305);
            this.lblPrecioCompra.Name = "lblPrecioCompra";
            this.lblPrecioCompra.Size = new System.Drawing.Size(100, 15);
            this.lblPrecioCompra.TabIndex = 9;
            this.lblPrecioCompra.Text = "Precio Compra:";

            // txtPrecioCompra
            this.txtPrecioCompra.BackColor = ThemeColors.FondoInput;
            this.txtPrecioCompra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrecioCompra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrecioCompra.ForeColor = ThemeColors.TextoPrincipal;
            this.txtPrecioCompra.Location = new System.Drawing.Point(15, 325);
            this.txtPrecioCompra.Name = "txtPrecioCompra";
            this.txtPrecioCompra.Size = new System.Drawing.Size(175, 25);
            this.txtPrecioCompra.TabIndex = 10;
            this.txtPrecioCompra.Text = "0.00";

            // lblPrecioVenta
            this.lblPrecioVenta.AutoSize = true;
            this.lblPrecioVenta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrecioVenta.ForeColor = ThemeColors.TextoPrincipal;
            this.lblPrecioVenta.Location = new System.Drawing.Point(210, 305);
            this.lblPrecioVenta.Name = "lblPrecioVenta";
            this.lblPrecioVenta.Size = new System.Drawing.Size(100, 15);
            this.lblPrecioVenta.TabIndex = 11;
            this.lblPrecioVenta.Text = "Precio Venta: *";

            // txtPrecioVenta
            this.txtPrecioVenta.BackColor = ThemeColors.FondoInput;
            this.txtPrecioVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrecioVenta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrecioVenta.ForeColor = ThemeColors.TextoPrincipal;
            this.txtPrecioVenta.Location = new System.Drawing.Point(210, 325);
            this.txtPrecioVenta.Name = "txtPrecioVenta";
            this.txtPrecioVenta.Size = new System.Drawing.Size(175, 25);
            this.txtPrecioVenta.TabIndex = 12;
            this.txtPrecioVenta.Text = "0.00";

            // lblStock
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStock.ForeColor = ThemeColors.TextoPrincipal;
            this.lblStock.Location = new System.Drawing.Point(15, 360);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(50, 15);
            this.lblStock.TabIndex = 13;
            this.lblStock.Text = "Stock:";

            // txtStock
            this.txtStock.BackColor = ThemeColors.FondoInput;
            this.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStock.ForeColor = ThemeColors.TextoPrincipal;
            this.txtStock.Location = new System.Drawing.Point(15, 380);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(110, 25);
            this.txtStock.TabIndex = 14;
            this.txtStock.Text = "0";

            // lblStockMinimo
            this.lblStockMinimo.AutoSize = true;
            this.lblStockMinimo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockMinimo.ForeColor = ThemeColors.TextoPrincipal;
            this.lblStockMinimo.Location = new System.Drawing.Point(145, 360);
            this.lblStockMinimo.Name = "lblStockMinimo";
            this.lblStockMinimo.Size = new System.Drawing.Size(50, 15);
            this.lblStockMinimo.TabIndex = 15;
            this.lblStockMinimo.Text = "Minimo:";

            // txtStockMinimo
            this.txtStockMinimo.BackColor = ThemeColors.FondoInput;
            this.txtStockMinimo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStockMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStockMinimo.ForeColor = ThemeColors.TextoPrincipal;
            this.txtStockMinimo.Location = new System.Drawing.Point(145, 380);
            this.txtStockMinimo.Name = "txtStockMinimo";
            this.txtStockMinimo.Size = new System.Drawing.Size(110, 25);
            this.txtStockMinimo.TabIndex = 16;
            this.txtStockMinimo.Text = "0";

            // lblStockMaximo
            this.lblStockMaximo.AutoSize = true;
            this.lblStockMaximo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockMaximo.ForeColor = ThemeColors.TextoPrincipal;
            this.lblStockMaximo.Location = new System.Drawing.Point(275, 360);
            this.lblStockMaximo.Name = "lblStockMaximo";
            this.lblStockMaximo.Size = new System.Drawing.Size(50, 15);
            this.lblStockMaximo.TabIndex = 17;
            this.lblStockMaximo.Text = "Maximo:";

            // txtStockMaximo
            this.txtStockMaximo.BackColor = ThemeColors.FondoInput;
            this.txtStockMaximo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStockMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStockMaximo.ForeColor = ThemeColors.TextoPrincipal;
            this.txtStockMaximo.Location = new System.Drawing.Point(275, 380);
            this.txtStockMaximo.Name = "txtStockMaximo";
            this.txtStockMaximo.Size = new System.Drawing.Size(110, 25);
            this.txtStockMaximo.TabIndex = 18;
            this.txtStockMaximo.Text = "0";

            // lblUnidadMedida
            this.lblUnidadMedida.AutoSize = true;
            this.lblUnidadMedida.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUnidadMedida.ForeColor = ThemeColors.TextoPrincipal;
            this.lblUnidadMedida.Location = new System.Drawing.Point(15, 415);
            this.lblUnidadMedida.Name = "lblUnidadMedida";
            this.lblUnidadMedida.Size = new System.Drawing.Size(100, 15);
            this.lblUnidadMedida.TabIndex = 19;
            this.lblUnidadMedida.Text = "Unidad de Medida:";

            // txtUnidadMedida
            this.txtUnidadMedida.BackColor = ThemeColors.FondoInput;
            this.txtUnidadMedida.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUnidadMedida.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUnidadMedida.ForeColor = ThemeColors.TextoPrincipal;
            this.txtUnidadMedida.Location = new System.Drawing.Point(15, 435);
            this.txtUnidadMedida.Name = "txtUnidadMedida";
            this.txtUnidadMedida.Size = new System.Drawing.Size(370, 25);
            this.txtUnidadMedida.TabIndex = 20;
            this.txtUnidadMedida.Text = "Pieza";

            // picImagen
            this.picImagen.BackColor = Color.FromArgb(35, 35, 40);
            this.picImagen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picImagen.Location = new Point(15, 480);
            this.picImagen.Name = "picImagen";
            this.picImagen.Size = new Size(370, 200);
            this.picImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagen.TabIndex = 21;
            this.picImagen.TabStop = false;

            // btnSeleccionarImagen
            this.btnSeleccionarImagen.BackColor = Color.FromArgb(52, 152, 219);
            this.btnSeleccionarImagen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeleccionarImagen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSeleccionarImagen.ForeColor = Color.White;
            this.btnSeleccionarImagen.Location = new Point(15, 690);
            this.btnSeleccionarImagen.Name = "btnSeleccionarImagen";
            this.btnSeleccionarImagen.Size = new Size(180, 35);
            this.btnSeleccionarImagen.TabIndex = 22;
            this.btnSeleccionarImagen.Text = "Seleccionar Imagen";
            this.btnSeleccionarImagen.UseVisualStyleBackColor = false;

            // btnQuitarImagen
            this.btnQuitarImagen.BackColor = Color.FromArgb(231, 76, 60);
            this.btnQuitarImagen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarImagen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnQuitarImagen.ForeColor = Color.White;
            this.btnQuitarImagen.Location = new Point(205, 690);
            this.btnQuitarImagen.Name = "btnQuitarImagen";
            this.btnQuitarImagen.Size = new Size(180, 35);
            this.btnQuitarImagen.TabIndex = 23;
            this.btnQuitarImagen.Text = "Quitar Imagen";
            this.btnQuitarImagen.UseVisualStyleBackColor = false;

            // btnNuevo
            this.btnNuevo.BackColor = ThemeColors.BotonPrimario;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = ThemeColors.TextoPrincipal;
            this.btnNuevo.Location = new System.Drawing.Point(15, 740);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(175, 40);
            this.btnNuevo.TabIndex = 24;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;

            // btnGuardar
            this.btnGuardar.BackColor = ThemeColors.BotonExito;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = ThemeColors.TextoPrincipal;
            this.btnGuardar.Location = new System.Drawing.Point(210, 740);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(175, 40);
            this.btnGuardar.TabIndex = 25;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;

            // btnEliminar
            this.btnEliminar.BackColor = ThemeColors.BotonPeligro;
            this.btnEliminar.Enabled = false;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = ThemeColors.TextoPrincipal;
            this.btnEliminar.Location = new System.Drawing.Point(15, 790);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(175, 40);
            this.btnEliminar.TabIndex = 26;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;

            // btnCancelar
            this.btnCancelar.BackColor = ThemeColors.BotonSecundario;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = ThemeColors.TextoPrincipal;
            this.btnCancelar.Location = new System.Drawing.Point(210, 790);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(175, 40);
            this.btnCancelar.TabIndex = 27;
            this.btnCancelar.Text = "Cerrar";
            this.btnCancelar.UseVisualStyleBackColor = false;

            // ==================== pnlBusqueda ====================
            this.pnlBusqueda.BackColor = ThemeColors.FondoPanel;
            this.pnlBusqueda.Controls.Add(this.lblBuscar);
            this.pnlBusqueda.Controls.Add(this.txtBuscar);
            this.pnlBusqueda.Controls.Add(this.btnBuscar);
            this.pnlBusqueda.Location = new System.Drawing.Point(425, 75);
            this.pnlBusqueda.Name = "pnlBusqueda";
            this.pnlBusqueda.Size = new System.Drawing.Size(663, 50);
            this.pnlBusqueda.TabIndex = 2;

            // lblBuscar
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBuscar.ForeColor = ThemeColors.TextoPrincipal;
            this.lblBuscar.Location = new System.Drawing.Point(10, 15);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(60, 19);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar:";

            // txtBuscar
            this.txtBuscar.BackColor = ThemeColors.FondoInput;
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBuscar.ForeColor = ThemeColors.TextoPrincipal;
            this.txtBuscar.Location = new System.Drawing.Point(80, 11);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(480, 27);
            this.txtBuscar.TabIndex = 1;

            // btnBuscar
            this.btnBuscar.BackColor = ThemeColors.BotonPrimario;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = ThemeColors.TextoPrincipal;
            this.btnBuscar.Location = new System.Drawing.Point(570, 10);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(80, 30);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;

            // ==================== pnlGrid ====================
            this.pnlGrid.Controls.Add(this.dgvProductos);
            this.pnlGrid.Location = new System.Drawing.Point(425, 135);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(663, 700);
            this.pnlGrid.TabIndex = 3;

            // dgvProductos
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.BackgroundColor = ThemeColors.FondoGrid;
            this.dgvProductos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductos.GridColor = ThemeColors.BordePanel;
            this.dgvProductos.Location = new System.Drawing.Point(0, 0);
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.Size = new System.Drawing.Size(663, 700);
            this.dgvProductos.TabIndex = 0;

            // Columnas
            this.dgvProductos.Columns.Add("Id", "ID");
            this.dgvProductos.Columns.Add("CodigoBarras", "Codigo");
            this.dgvProductos.Columns.Add("Nombre", "Nombre");
            this.dgvProductos.Columns.Add("Categoria", "Categoria");
            this.dgvProductos.Columns.Add("PrecioVenta", "Precio Venta");
            this.dgvProductos.Columns.Add("Stock", "Stock");
            this.dgvProductos.Columns.Add("Estado", "Estado");

            this.dgvProductos.Columns["Id"].Width = 50;
            this.dgvProductos.Columns["CodigoBarras"].Width = 100;
            this.dgvProductos.Columns["Nombre"].Width = 180;
            this.dgvProductos.Columns["Categoria"].Width = 120;
            this.dgvProductos.Columns["PrecioVenta"].Width = 90;
            this.dgvProductos.Columns["Stock"].Width = 60;
            this.dgvProductos.Columns["Estado"].Width = 60;

            // Tema oscuro
            this.dgvProductos.DefaultCellStyle.BackColor = ThemeColors.FondoGrid;
            this.dgvProductos.DefaultCellStyle.ForeColor = ThemeColors.TextoPrincipal;
            this.dgvProductos.DefaultCellStyle.SelectionBackColor = ThemeColors.BotonPrimario;
            this.dgvProductos.DefaultCellStyle.SelectionForeColor = ThemeColors.TextoPrincipal;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = ThemeColors.FondoGridHeader;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = ThemeColors.TextoPrincipal;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvProductos.EnableHeadersVisualStyles = false;

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = ThemeColors.TextoSecundario;
            this.lblTotal.Location = new System.Drawing.Point(425, 845);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(150, 19);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "Total: 0 productos";

            // ==================== FrmProductos ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = ThemeColors.FondoPrincipal;
            this.ClientSize = new System.Drawing.Size(1100, 950);
            this.AutoScroll = true;
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlBusqueda);
            this.Controls.Add(this.pnlFormulario);
            this.Controls.Add(this.pnlTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmProductos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Productos - VentasSiul";

            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.pnlBusqueda.ResumeLayout(false);
            this.pnlBusqueda.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImagen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}