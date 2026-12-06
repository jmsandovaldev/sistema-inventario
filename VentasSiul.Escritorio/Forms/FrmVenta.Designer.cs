namespace VentasSiul.Escritorio.Forms
{
    partial class FrmVenta
    {
        private System.ComponentModel.IContainer components = null;

        // Controles del formulario
        private System.Windows.Forms.Panel pnlSuperior;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigoBarras;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Panel pnlCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.Button btnQuitarCliente;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvDetalles;
        private System.Windows.Forms.Panel pnlTotales;
        private System.Windows.Forms.Label lblSubtotalEtiqueta;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblIvaEtiqueta;
        private System.Windows.Forms.Label lblIva;
        private System.Windows.Forms.Label lblTotalEtiqueta;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblArticulosEtiqueta;
        private System.Windows.Forms.Label lblArticulos;
        private System.Windows.Forms.Panel pnlAcciones;
        private System.Windows.Forms.Label lblFormaPago;
        private System.Windows.Forms.ComboBox cboFormaPago;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            pnlBusqueda = new Panel();
            btnAgregar = new Button();
            txtCodigoBarras = new TextBox();
            lblCodigo = new Label();
            pnlCliente = new Panel();
            btnQuitarCliente = new Button();
            btnBuscarCliente = new Button();
            lblCliente = new Label();
            pnlGrid = new Panel();
            dgvDetalles = new DataGridView();
            pnlTotales = new Panel();
            lblArticulos = new Label();
            lblArticulosEtiqueta = new Label();
            lblTotal = new Label();
            lblTotalEtiqueta = new Label();
            lblIva = new Label();
            lblIvaEtiqueta = new Label();
            lblSubtotal = new Label();
            lblSubtotalEtiqueta = new Label();
            pnlAcciones = new Panel();
            btnCancelar = new Button();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnCobrar = new Button();
            cboFormaPago = new ComboBox();
            lblFormaPago = new Label();
            pnlSuperior.SuspendLayout();
            pnlBusqueda.SuspendLayout();
            pnlCliente.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            pnlTotales.SuspendLayout();
            pnlAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(52, 73, 94);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Margin = new Padding(6);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1671, 128);
            pnlSuperior.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(37, 32);
            lblTitulo.Margin = new Padding(6, 0, 6, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(394, 65);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "💰 Nueva Venta";
            // 
            // pnlBusqueda
            // 
            pnlBusqueda.BackColor = Color.FromArgb(45, 45, 50);
            pnlBusqueda.Controls.Add(btnAgregar);
            pnlBusqueda.Controls.Add(txtCodigoBarras);
            pnlBusqueda.Controls.Add(lblCodigo);
            pnlBusqueda.Location = new Point(22, 149);
            pnlBusqueda.Margin = new Padding(6);
            pnlBusqueda.Name = "pnlBusqueda";
            pnlBusqueda.Size = new Size(929, 107);
            pnlBusqueda.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(46, 204, 113);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(801, 21);
            btnAgregar.Margin = new Padding(6);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(113, 52);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "➕ Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.BackColor = Color.FromArgb(35, 35, 40);
            txtCodigoBarras.BorderStyle = BorderStyle.None;
            txtCodigoBarras.Font = new Font("Segoe UI", 14F);
            txtCodigoBarras.ForeColor = Color.White;
            txtCodigoBarras.Location = new Point(356, 26);
            txtCodigoBarras.Margin = new Padding(6);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(433, 50);
            txtCodigoBarras.TabIndex = 1;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 12F);
            lblCodigo.ForeColor = Color.White;
            lblCodigo.Location = new Point(19, 28);
            lblCodigo.Margin = new Padding(6, 0, 6, 0);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(325, 45);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "🔍 Código de barras:";
            // 
            // pnlCliente
            // 
            pnlCliente.BackColor = Color.FromArgb(45, 45, 50);
            pnlCliente.Controls.Add(btnQuitarCliente);
            pnlCliente.Controls.Add(btnBuscarCliente);
            pnlCliente.Controls.Add(lblCliente);
            pnlCliente.Location = new Point(966, 149);
            pnlCliente.Margin = new Padding(6);
            pnlCliente.Name = "pnlCliente";
            pnlCliente.Size = new Size(683, 107);
            pnlCliente.TabIndex = 2;
            // 
            // btnQuitarCliente
            // 
            btnQuitarCliente.BackColor = Color.FromArgb(231, 76, 60);
            btnQuitarCliente.FlatStyle = FlatStyle.Flat;
            btnQuitarCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuitarCliente.ForeColor = Color.White;
            btnQuitarCliente.Location = new Point(520, 26);
            btnQuitarCliente.Margin = new Padding(6);
            btnQuitarCliente.Name = "btnQuitarCliente";
            btnQuitarCliente.Size = new Size(139, 53);
            btnQuitarCliente.TabIndex = 2;
            btnQuitarCliente.Text = "Quitar";
            btnQuitarCliente.UseVisualStyleBackColor = false;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.BackColor = Color.FromArgb(52, 152, 219);
            btnBuscarCliente.FlatStyle = FlatStyle.Flat;
            btnBuscarCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscarCliente.ForeColor = Color.White;
            btnBuscarCliente.Location = new Point(371, 26);
            btnBuscarCliente.Margin = new Padding(6);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(130, 53);
            btnBuscarCliente.TabIndex = 1;
            btnBuscarCliente.Text = "Buscar";
            btnBuscarCliente.UseVisualStyleBackColor = false;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 12F);
            lblCliente.ForeColor = Color.White;
            lblCliente.Location = new Point(19, 30);
            lblCliente.Margin = new Padding(6, 0, 6, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(297, 45);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "👤 Cliente: General";
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvDetalles);
            pnlGrid.Location = new Point(22, 277);
            pnlGrid.Margin = new Padding(6);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Size = new Size(1627, 640);
            pnlGrid.TabIndex = 3;
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.BackgroundColor = Color.FromArgb(40, 40, 45);
            dgvDetalles.BorderStyle = BorderStyle.None;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Dock = DockStyle.Fill;
            dgvDetalles.GridColor = Color.FromArgb(60, 60, 65);
            dgvDetalles.Location = new Point(0, 0);
            dgvDetalles.Margin = new Padding(6);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.RowHeadersWidth = 82;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(1627, 640);
            dgvDetalles.TabIndex = 0;
            // 
            // pnlTotales
            // 
            pnlTotales.BackColor = Color.FromArgb(30, 30, 35);
            pnlTotales.Controls.Add(lblArticulos);
            pnlTotales.Controls.Add(lblArticulosEtiqueta);
            pnlTotales.Controls.Add(lblTotal);
            pnlTotales.Controls.Add(lblTotalEtiqueta);
            pnlTotales.Controls.Add(lblIva);
            pnlTotales.Controls.Add(lblIvaEtiqueta);
            pnlTotales.Controls.Add(lblSubtotal);
            pnlTotales.Controls.Add(lblSubtotalEtiqueta);
            pnlTotales.Location = new Point(22, 939);
            pnlTotales.Margin = new Padding(6);
            pnlTotales.Name = "pnlTotales";
            pnlTotales.Size = new Size(1114, 171);
            pnlTotales.TabIndex = 4;
            // 
            // lblArticulos
            // 
            lblArticulos.AutoSize = true;
            lblArticulos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArticulos.ForeColor = Color.White;
            lblArticulos.Location = new Point(501, 21);
            lblArticulos.Margin = new Padding(6, 0, 6, 0);
            lblArticulos.Name = "lblArticulos";
            lblArticulos.Size = new Size(33, 37);
            lblArticulos.TabIndex = 7;
            lblArticulos.Text = "0";
            // 
            // lblArticulosEtiqueta
            // 
            lblArticulosEtiqueta.AutoSize = true;
            lblArticulosEtiqueta.Font = new Font("Segoe UI", 10F);
            lblArticulosEtiqueta.ForeColor = Color.FromArgb(150, 150, 150);
            lblArticulosEtiqueta.Location = new Point(371, 21);
            lblArticulosEtiqueta.Margin = new Padding(6, 0, 6, 0);
            lblArticulosEtiqueta.Name = "lblArticulosEtiqueta";
            lblArticulosEtiqueta.Size = new Size(126, 37);
            lblArticulosEtiqueta.TabIndex = 6;
            lblArticulosEtiqueta.Text = "Artículos:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(46, 204, 113);
            lblTotal.Location = new Point(854, 21);
            lblTotal.Margin = new Padding(6, 0, 6, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(153, 65);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "$0.00";
            // 
            // lblTotalEtiqueta
            // 
            lblTotalEtiqueta.AutoSize = true;
            lblTotalEtiqueta.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalEtiqueta.ForeColor = Color.FromArgb(52, 152, 219);
            lblTotalEtiqueta.Location = new Point(743, 32);
            lblTotalEtiqueta.Margin = new Padding(6, 0, 6, 0);
            lblTotalEtiqueta.Name = "lblTotalEtiqueta";
            lblTotalEtiqueta.Size = new Size(120, 51);
            lblTotalEtiqueta.TabIndex = 4;
            lblTotalEtiqueta.Text = "Total:";
            // 
            // lblIva
            // 
            lblIva.AutoSize = true;
            lblIva.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblIva.ForeColor = Color.White;
            lblIva.Location = new Point(149, 75);
            lblIva.Margin = new Padding(6, 0, 6, 0);
            lblIva.Name = "lblIva";
            lblIva.Size = new Size(88, 37);
            lblIva.TabIndex = 3;
            lblIva.Text = "$0.00";
            // 
            // lblIvaEtiqueta
            // 
            lblIvaEtiqueta.AutoSize = true;
            lblIvaEtiqueta.Font = new Font("Segoe UI", 10F);
            lblIvaEtiqueta.ForeColor = Color.FromArgb(150, 150, 150);
            lblIvaEtiqueta.Location = new Point(19, 75);
            lblIvaEtiqueta.Margin = new Padding(6, 0, 6, 0);
            lblIvaEtiqueta.Name = "lblIvaEtiqueta";
            lblIvaEtiqueta.Size = new Size(62, 37);
            lblIvaEtiqueta.TabIndex = 2;
            lblIvaEtiqueta.Text = "IVA:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.White;
            lblSubtotal.Location = new Point(149, 21);
            lblSubtotal.Margin = new Padding(6, 0, 6, 0);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(88, 37);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "$0.00";
            // 
            // lblSubtotalEtiqueta
            // 
            lblSubtotalEtiqueta.AutoSize = true;
            lblSubtotalEtiqueta.Font = new Font("Segoe UI", 10F);
            lblSubtotalEtiqueta.ForeColor = Color.FromArgb(150, 150, 150);
            lblSubtotalEtiqueta.Location = new Point(19, 21);
            lblSubtotalEtiqueta.Margin = new Padding(6, 0, 6, 0);
            lblSubtotalEtiqueta.Name = "lblSubtotalEtiqueta";
            lblSubtotalEtiqueta.Size = new Size(123, 37);
            lblSubtotalEtiqueta.TabIndex = 0;
            lblSubtotalEtiqueta.Text = "Subtotal:";
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(btnCancelar);
            pnlAcciones.Controls.Add(btnLimpiar);
            pnlAcciones.Controls.Add(btnEliminar);
            pnlAcciones.Controls.Add(btnCobrar);
            pnlAcciones.Controls.Add(cboFormaPago);
            pnlAcciones.Controls.Add(lblFormaPago);
            pnlAcciones.Location = new Point(1151, 939);
            pnlAcciones.Margin = new Padding(6);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Size = new Size(498, 277);
            pnlAcciones.TabIndex = 5;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(149, 165, 166);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(334, 181);
            btnCancelar.Margin = new Padding(6);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(139, 64);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "❌ Cerrar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(52, 152, 219);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(176, 181);
            btnLimpiar.Margin = new Padding(6);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(139, 64);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "🔄 Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(231, 76, 60);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(19, 181);
            btnEliminar.Margin = new Padding(6);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(139, 64);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.FromArgb(46, 204, 113);
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(19, 96);
            btnCobrar.Margin = new Padding(6);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(455, 75);
            btnCobrar.TabIndex = 2;
            btnCobrar.Text = "💰 Cobrar";
            btnCobrar.UseVisualStyleBackColor = false;
            // 
            // cboFormaPago
            // 
            cboFormaPago.BackColor = Color.FromArgb(35, 35, 40);
            cboFormaPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPago.FlatStyle = FlatStyle.Flat;
            cboFormaPago.Font = new Font("Segoe UI", 10F);
            cboFormaPago.ForeColor = Color.White;
            cboFormaPago.Items.AddRange(new object[] { "Efectivo", "Tarjeta Crédito", "Tarjeta Débito", "Transferencia", "Crédito" });
            cboFormaPago.Location = new Point(226, 17);
            cboFormaPago.Margin = new Padding(6);
            cboFormaPago.Name = "cboFormaPago";
            cboFormaPago.Size = new Size(244, 45);
            cboFormaPago.TabIndex = 1;
            // 
            // lblFormaPago
            // 
            lblFormaPago.AutoSize = true;
            lblFormaPago.Font = new Font("Segoe UI", 10F);
            lblFormaPago.ForeColor = Color.FromArgb(150, 150, 150);
            lblFormaPago.Location = new Point(19, 21);
            lblFormaPago.Margin = new Padding(6, 0, 6, 0);
            lblFormaPago.Name = "lblFormaPago";
            lblFormaPago.Size = new Size(204, 37);
            lblFormaPago.TabIndex = 0;
            lblFormaPago.Text = "Forma de pago:";
            // 
            // FrmVenta
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(40, 40, 45);
            ClientSize = new Size(1671, 1259);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlTotales);
            Controls.Add(pnlGrid);
            Controls.Add(pnlCliente);
            Controls.Add(pnlBusqueda);
            Controls.Add(pnlSuperior);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "FrmVenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva Venta - VentasSiul";
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlCliente.ResumeLayout(false);
            pnlCliente.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            pnlTotales.ResumeLayout(false);
            pnlTotales.PerformLayout();
            pnlAcciones.ResumeLayout(false);
            pnlAcciones.PerformLayout();
            ResumeLayout(false);
        }
    }
}