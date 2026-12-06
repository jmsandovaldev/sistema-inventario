using System.Drawing;
using VentasSiul.Escritorio.Helpers;

namespace VentasSiul.Escritorio.Forms
{
    partial class FrmCategorias
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.CheckBox chkActiva;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.DataGridView dgvCategorias;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlGrid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();

            pnlTitulo = new Panel();
            lblTitulo = new Label();
            pnlFormulario = new Panel();
            lblModo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            chkActiva = new CheckBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            pnlBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            pnlGrid = new Panel();
            dgvCategorias = new DataGridView();
            lblTotal = new Label();

            pnlTitulo.SuspendLayout();
            pnlFormulario.SuspendLayout();
            pnlBusqueda.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            SuspendLayout();

            // ==================== pnlTitulo ====================
            pnlTitulo.BackColor = Color.FromArgb(52, 73, 94);
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(1684, 128);
            pnlTitulo.TabIndex = 0;

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(37, 32);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(348, 65);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "🏷️ Categorías";

            // ==================== pnlFormulario ====================
            pnlFormulario.BackColor = Color.FromArgb(45, 45, 50);
            pnlFormulario.Controls.Add(lblModo);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblDescripcion);
            pnlFormulario.Controls.Add(txtDescripcion);
            pnlFormulario.Controls.Add(chkActiva);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnCancelar);
            pnlFormulario.Location = new Point(22, 160);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(743, 853);
            pnlFormulario.TabIndex = 1;

            // lblModo
            lblModo.AutoSize = true;
            lblModo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblModo.ForeColor = Color.FromArgb(46, 204, 113);
            lblModo.Location = new Point(28, 29);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(264, 45);
            lblModo.TabIndex = 0;
            lblModo.Text = "Nueva categoría";

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(28, 128);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(139, 37);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre: *";

            // txtNombre
            txtNombre.BackColor = Color.FromArgb(35, 35, 40);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(28, 181);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(685, 47);
            txtNombre.TabIndex = 2;

            // lblDescripcion
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.ForeColor = Color.White;
            lblDescripcion.Location = new Point(28, 267);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(161, 37);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción:";

            // txtDescripcion
            txtDescripcion.BackColor = Color.FromArgb(35, 35, 40);
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.Font = new Font("Segoe UI", 11F);
            txtDescripcion.ForeColor = Color.White;
            txtDescripcion.Location = new Point(28, 320);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(685, 168);
            txtDescripcion.TabIndex = 4;

            // chkActiva
            chkActiva.AutoSize = true;
            chkActiva.Checked = true;
            chkActiva.CheckState = CheckState.Checked;
            chkActiva.Font = new Font("Segoe UI", 10F);
            chkActiva.ForeColor = Color.White;
            chkActiva.Location = new Point(28, 523);
            chkActiva.Name = "chkActiva";
            chkActiva.Size = new Size(121, 41);
            chkActiva.TabIndex = 5;
            chkActiva.Text = "Activa";
            chkActiva.UseVisualStyleBackColor = true;

            // btnNuevo
            btnNuevo.BackColor = Color.FromArgb(52, 152, 219);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(28, 619);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(325, 85);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "➕ Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;

            // btnGuardar
            btnGuardar.BackColor = Color.FromArgb(46, 204, 113);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(390, 619);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(325, 85);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = false;

            // btnEliminar
            btnEliminar.BackColor = Color.FromArgb(231, 76, 60);
            btnEliminar.Enabled = false;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(28, 725);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(325, 85);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;

            // btnCancelar
            btnCancelar.BackColor = Color.FromArgb(149, 165, 166);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(390, 725);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(325, 85);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "❌ Cerrar";
            btnCancelar.UseVisualStyleBackColor = false;

            // ==================== pnlBusqueda ====================
            pnlBusqueda.BackColor = Color.FromArgb(45, 45, 50);
            pnlBusqueda.Controls.Add(lblBuscar);
            pnlBusqueda.Controls.Add(txtBuscar);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Location = new Point(789, 160);
            pnlBusqueda.Name = "pnlBusqueda";
            pnlBusqueda.Size = new Size(860, 107);
            pnlBusqueda.TabIndex = 2;

            // lblBuscar
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F);
            lblBuscar.ForeColor = Color.White;
            lblBuscar.Location = new Point(19, 32);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(143, 37);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "🔍 Buscar:";

            // txtBuscar
            txtBuscar.BackColor = Color.FromArgb(35, 35, 40);
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 11F);
            txtBuscar.ForeColor = Color.White;
            txtBuscar.Location = new Point(165, 34);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(502, 47);
            txtBuscar.TabIndex = 1;

            // btnBuscar
            btnBuscar.BackColor = Color.FromArgb(52, 152, 219);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(687, 21);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(149, 64);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;

            // ==================== pnlGrid ====================
            pnlGrid.Controls.Add(dgvCategorias);
            pnlGrid.Location = new Point(789, 288);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Size = new Size(860, 640);
            pnlGrid.TabIndex = 3;

            // dgvCategorias
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.BackgroundColor = Color.FromArgb(40, 40, 45);
            dgvCategorias.BorderStyle = BorderStyle.None;

            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;

            dgvCategorias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // ✅ SOLO AQUÍ se crean las columnas (sin duplicados)
            dgvCategorias.Columns.Add("Id", "ID");
            dgvCategorias.Columns.Add("Nombre", "Nombre");
            dgvCategorias.Columns.Add("Descripcion", "Descripción");
            dgvCategorias.Columns.Add("Estado", "Estado");
            dgvCategorias.Columns.Add("Productos", "Productos");

            // Anchos
            dgvCategorias.Columns["Id"].Width = 80;
            dgvCategorias.Columns["Nombre"].Width = 180;
            dgvCategorias.Columns["Descripcion"].Width = 220;
            dgvCategorias.Columns["Estado"].Width = 120;
            dgvCategorias.Columns["Productos"].Width = 120;

            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(40, 40, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;

            dgvCategorias.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCategorias.Dock = DockStyle.Fill;
            dgvCategorias.EnableHeadersVisualStyles = false;
            dgvCategorias.GridColor = Color.FromArgb(50, 50, 55);
            dgvCategorias.Location = new Point(0, 0);
            dgvCategorias.MultiSelect = false;
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.RowHeadersVisible = false;
            dgvCategorias.RowHeadersWidth = 82;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(860, 640);
            dgvCategorias.TabIndex = 0;

            // ==================== lblTotal ====================
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(150, 150, 150);
            lblTotal.Location = new Point(1078, 953);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(253, 37);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: 0 categorías";

            // ==================== FrmCategorias ====================
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(1684, 1024);
            Controls.Add(lblTotal);
            Controls.Add(pnlGrid);
            Controls.Add(pnlBusqueda);
            Controls.Add(pnlFormulario);
            Controls.Add(pnlTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmCategorias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Categorías - VentasSiul";

            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}