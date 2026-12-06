using System.Drawing;
using VentasSiul.Escritorio.Helpers;

namespace VentasSiul.Escritorio.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Button btnCategorias;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnProveedores;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnVenta;
        private System.Windows.Forms.Button btnCompras;
        private System.Windows.Forms.Button btnDevoluciones;
        private System.Windows.Forms.Button btnReporteVentas;
        private System.Windows.Forms.Button btnReporteStock;
        private System.Windows.Forms.Button btnCierreCaja;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpCatalogos;
        private System.Windows.Forms.GroupBox grpMovimientos;
        private System.Windows.Forms.GroupBox grpReportes;
        private System.Windows.Forms.GroupBox grpSistema;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.grpCatalogos = new System.Windows.Forms.GroupBox();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnProveedores = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnCategorias = new System.Windows.Forms.Button();
            this.grpMovimientos = new System.Windows.Forms.GroupBox();
            this.btnVenta = new System.Windows.Forms.Button();
            this.btnCompras = new System.Windows.Forms.Button();
            this.btnDevoluciones = new System.Windows.Forms.Button();
            this.grpReportes = new System.Windows.Forms.GroupBox();
            this.btnReporteVentas = new System.Windows.Forms.Button();
            this.btnReporteStock = new System.Windows.Forms.Button();
            this.btnCierreCaja = new System.Windows.Forms.Button();
            this.grpSistema = new System.Windows.Forms.GroupBox();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpCatalogos.SuspendLayout();
            this.grpMovimientos.SuspendLayout();
            this.grpReportes.SuspendLayout();
            this.grpSistema.SuspendLayout();
            this.SuspendLayout();

            // ==================== lblBienvenida ====================
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = ThemeColors.TextoPrincipal;  // ← BLANCO
            this.lblBienvenida.Location = new System.Drawing.Point(20, 20);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(150, 30);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "¡Bienvenido!";

            // ==================== lblFecha ====================
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFecha.ForeColor = ThemeColors.TextoSecundario;  // ← GRIS CLARO
            this.lblFecha.Location = new System.Drawing.Point(20, 55);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(0, 19);
            this.lblFecha.TabIndex = 1;

            // ==================== grpCatalogos ====================
            this.grpCatalogos.BackColor = ThemeColors.FondoPanel;  // ← FONDO OSCURO
            this.grpCatalogos.Controls.Add(this.btnClientes);
            this.grpCatalogos.Controls.Add(this.btnProveedores);
            this.grpCatalogos.Controls.Add(this.btnProductos);
            this.grpCatalogos.Controls.Add(this.btnCategorias);
            this.grpCatalogos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCatalogos.ForeColor = ThemeColors.TextoPrincipal;  // ← TEXTO BLANCO
            this.grpCatalogos.Location = new System.Drawing.Point(20, 90);
            this.grpCatalogos.Name = "grpCatalogos";
            this.grpCatalogos.Size = new System.Drawing.Size(200, 250);
            this.grpCatalogos.TabIndex = 2;
            this.grpCatalogos.TabStop = false;
            this.grpCatalogos.Text = "📋 Catálogos";

            // ==================== btnCategorias ====================
            this.btnCategorias.BackColor = ThemeColors.FondoPanel;
            this.btnCategorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategorias.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCategorias.ForeColor = ThemeColors.TextoPrincipal;
            this.btnCategorias.Location = new System.Drawing.Point(15, 30);
            this.btnCategorias.Name = "btnCategorias";
            this.btnCategorias.Size = new System.Drawing.Size(170, 40);
            this.btnCategorias.TabIndex = 0;
            this.btnCategorias.Text = "🏷️ Categorías";
            this.btnCategorias.UseVisualStyleBackColor = false;

            // ==================== btnProductos ====================
            this.btnProductos.BackColor = ThemeColors.FondoPanel;
            this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProductos.ForeColor = ThemeColors.TextoPrincipal;
            this.btnProductos.Location = new System.Drawing.Point(15, 80);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Size = new System.Drawing.Size(170, 40);
            this.btnProductos.TabIndex = 1;
            this.btnProductos.Text = "📦 Productos";
            this.btnProductos.UseVisualStyleBackColor = false;

            // ==================== btnProveedores ====================
            this.btnProveedores.BackColor = ThemeColors.FondoPanel;
            this.btnProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProveedores.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProveedores.ForeColor = ThemeColors.TextoPrincipal;
            this.btnProveedores.Location = new System.Drawing.Point(15, 130);
            this.btnProveedores.Name = "btnProveedores";
            this.btnProveedores.Size = new System.Drawing.Size(170, 40);
            this.btnProveedores.TabIndex = 2;
            this.btnProveedores.Text = "🏢 Proveedores";
            this.btnProveedores.UseVisualStyleBackColor = false;

            // ==================== btnClientes ====================
            this.btnClientes.BackColor = ThemeColors.FondoPanel;
            this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClientes.ForeColor = ThemeColors.TextoPrincipal;
            this.btnClientes.Location = new System.Drawing.Point(15, 180);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(170, 40);
            this.btnClientes.TabIndex = 3;
            this.btnClientes.Text = "👤 Clientes";
            this.btnClientes.UseVisualStyleBackColor = false;

            // ==================== grpMovimientos ====================
            this.grpMovimientos.BackColor = ThemeColors.FondoPanel;
            this.grpMovimientos.Controls.Add(this.btnVenta);
            this.grpMovimientos.Controls.Add(this.btnCompras);
            this.grpMovimientos.Controls.Add(this.btnDevoluciones);
            this.grpMovimientos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpMovimientos.ForeColor = ThemeColors.TextoPrincipal;
            this.grpMovimientos.Location = new System.Drawing.Point(240, 90);
            this.grpMovimientos.Name = "grpMovimientos";
            this.grpMovimientos.Size = new System.Drawing.Size(200, 250);
            this.grpMovimientos.TabIndex = 3;
            this.grpMovimientos.TabStop = false;
            this.grpMovimientos.Text = "🔄 Movimientos";

            // ==================== btnVenta ====================
            this.btnVenta.BackColor = ThemeColors.BotonExito;  // ← VERDE
            this.btnVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVenta.ForeColor = ThemeColors.TextoPrincipal;
            this.btnVenta.Location = new System.Drawing.Point(15, 30);
            this.btnVenta.Name = "btnVenta";
            this.btnVenta.Size = new System.Drawing.Size(170, 40);
            this.btnVenta.TabIndex = 0;
            this.btnVenta.Text = "💰 Venta";
            this.btnVenta.UseVisualStyleBackColor = false;

            // ==================== btnCompras ====================
            this.btnCompras.BackColor = ThemeColors.FondoPanel;
            this.btnCompras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompras.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCompras.ForeColor = ThemeColors.TextoPrincipal;
            this.btnCompras.Location = new System.Drawing.Point(15, 80);
            this.btnCompras.Name = "btnCompras";
            this.btnCompras.Size = new System.Drawing.Size(170, 40);
            this.btnCompras.TabIndex = 1;
            this.btnCompras.Text = "📥 Compras";
            this.btnCompras.UseVisualStyleBackColor = false;

            // ==================== btnDevoluciones ====================
            this.btnDevoluciones.BackColor = ThemeColors.FondoPanel;
            this.btnDevoluciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevoluciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDevoluciones.ForeColor = ThemeColors.TextoPrincipal;
            this.btnDevoluciones.Location = new System.Drawing.Point(15, 130);
            this.btnDevoluciones.Name = "btnDevoluciones";
            this.btnDevoluciones.Size = new System.Drawing.Size(170, 40);
            this.btnDevoluciones.TabIndex = 2;
            this.btnDevoluciones.Text = "↩️ Devoluciones";
            this.btnDevoluciones.UseVisualStyleBackColor = false;

            // ==================== grpReportes ====================
            this.grpReportes.BackColor = ThemeColors.FondoPanel;
            this.grpReportes.Controls.Add(this.btnReporteVentas);
            this.grpReportes.Controls.Add(this.btnReporteStock);
            this.grpReportes.Controls.Add(this.btnCierreCaja);
            this.grpReportes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReportes.ForeColor = ThemeColors.TextoPrincipal;
            this.grpReportes.Location = new System.Drawing.Point(460, 90);
            this.grpReportes.Name = "grpReportes";
            this.grpReportes.Size = new System.Drawing.Size(200, 250);
            this.grpReportes.TabIndex = 4;
            this.grpReportes.TabStop = false;
            this.grpReportes.Text = "📊 Reportes";

            // ==================== btnReporteVentas ====================
            this.btnReporteVentas.BackColor = ThemeColors.FondoPanel;
            this.btnReporteVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporteVentas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReporteVentas.ForeColor = ThemeColors.TextoPrincipal;
            this.btnReporteVentas.Location = new System.Drawing.Point(15, 30);
            this.btnReporteVentas.Name = "btnReporteVentas";
            this.btnReporteVentas.Size = new System.Drawing.Size(170, 40);
            this.btnReporteVentas.TabIndex = 0;
            this.btnReporteVentas.Text = "📈 Ventas";
            this.btnReporteVentas.UseVisualStyleBackColor = false;

            // ==================== btnReporteStock ====================
            this.btnReporteStock.BackColor = ThemeColors.FondoPanel;
            this.btnReporteStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporteStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReporteStock.ForeColor = ThemeColors.TextoPrincipal;
            this.btnReporteStock.Location = new System.Drawing.Point(15, 80);
            this.btnReporteStock.Name = "btnReporteStock";
            this.btnReporteStock.Size = new System.Drawing.Size(170, 40);
            this.btnReporteStock.TabIndex = 1;
            this.btnReporteStock.Text = "📦 Stock";
            this.btnReporteStock.UseVisualStyleBackColor = false;

            // ==================== btnCierreCaja ====================
            this.btnCierreCaja.BackColor = ThemeColors.FondoPanel;
            this.btnCierreCaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCierreCaja.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCierreCaja.ForeColor = ThemeColors.TextoPrincipal;
            this.btnCierreCaja.Location = new System.Drawing.Point(15, 130);
            this.btnCierreCaja.Name = "btnCierreCaja";
            this.btnCierreCaja.Size = new System.Drawing.Size(170, 40);
            this.btnCierreCaja.TabIndex = 2;
            this.btnCierreCaja.Text = "💰 Cierre de Caja";
            this.btnCierreCaja.UseVisualStyleBackColor = false;

            // ==================== grpSistema ====================
            this.grpSistema.BackColor = ThemeColors.FondoPanel;
            this.grpSistema.Controls.Add(this.btnCerrarSesion);
            this.grpSistema.Controls.Add(this.btnSalir);
            this.grpSistema.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSistema.ForeColor = ThemeColors.TextoPrincipal;
            this.grpSistema.Location = new System.Drawing.Point(680, 90);
            this.grpSistema.Name = "grpSistema";
            this.grpSistema.Size = new System.Drawing.Size(200, 250);
            this.grpSistema.TabIndex = 5;
            this.grpSistema.TabStop = false;
            this.grpSistema.Text = "⚙️ Sistema";

            // ==================== btnCerrarSesion ====================
            this.btnCerrarSesion.BackColor = ThemeColors.FondoPanel;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCerrarSesion.ForeColor = ThemeColors.TextoPrincipal;
            this.btnCerrarSesion.Location = new System.Drawing.Point(15, 30);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(170, 40);
            this.btnCerrarSesion.TabIndex = 0;
            this.btnCerrarSesion.Text = "🚪 Cerrar Sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;

            // ==================== btnSalir ====================
            this.btnSalir.BackColor = ThemeColors.BotonPeligro;  // ← ROJO
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = ThemeColors.TextoPrincipal;
            this.btnSalir.Location = new System.Drawing.Point(15, 80);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(170, 40);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "❌ Salir";
            this.btnSalir.UseVisualStyleBackColor = false;

            // ==================== FrmPrincipal ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = ThemeColors.FondoPrincipal;  // ← FONDO OSCURO
            this.ClientSize = new System.Drawing.Size(920, 380);
            this.Controls.Add(this.grpSistema);
            this.Controls.Add(this.grpReportes);
            this.Controls.Add(this.grpMovimientos);
            this.Controls.Add(this.grpCatalogos);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblBienvenida);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VentasSiul - Principal";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.grpCatalogos.ResumeLayout(false);
            this.grpMovimientos.ResumeLayout(false);
            this.grpReportes.ResumeLayout(false);
            this.grpSistema.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}