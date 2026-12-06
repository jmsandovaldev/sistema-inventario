using System;
using System.Windows.Forms;
using VentasSiul.Escritorio.Helpers;

namespace VentasSiul.Escritorio.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            this.Text = "VentasSiul - Sistema de Punto de Venta";
            this.WindowState = FormWindowState.Maximized;
            ConfigurarEventos();
            ConfigurarPorRol();
        }

        private void ConfigurarEventos()
        {
            btnCategorias.Click += (s, e) => AbrirFormulario<FrmCategorias>();
            btnProductos.Click += (s, e) => AbrirFormulario<FrmProductos>();

            btnProveedores.Click += (s, e) =>
                MessageBox.Show("Proximamente: Proveedores", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnClientes.Click += (s, e) =>
                MessageBox.Show("Proximamente: Clientes", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnVenta.Click += (s, e) => AbrirFormulario<FrmVenta>();

            btnCompras.Click += (s, e) =>
                MessageBox.Show("Proximamente: Compras", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDevoluciones.Click += (s, e) =>
                MessageBox.Show("Proximamente: Devoluciones", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnReporteVentas.Click += (s, e) =>
                MessageBox.Show("Proximamente: Reporte Ventas", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnReporteStock.Click += (s, e) =>
                MessageBox.Show("Proximamente: Reporte Stock", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnCierreCaja.Click += (s, e) =>
                MessageBox.Show("Proximamente: Cierre de Caja", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnCerrarSesion.Click += (s, e) => CerrarSesion();
            btnSalir.Click += (s, e) => Application.Exit();
        }

        private void ConfigurarPorRol()
        {
            var rol = SessionHelper.Rol;

            if (rol == "Vendedor")
            {
                btnCategorias.Enabled = false;
                btnProveedores.Enabled = false;
                btnCompras.Enabled = false;
                btnReporteVentas.Enabled = false;
                btnCierreCaja.Enabled = false;
                btnCerrarSesion.Visible = false;
            }
            else if (rol == "Almacenista")
            {
                btnVenta.Enabled = false;
                btnDevoluciones.Enabled = false;
                btnCierreCaja.Enabled = false;
                btnReporteVentas.Enabled = false;
            }
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            var form = new T();
            form.ShowDialog();
        }

        private void CerrarSesion()
        {
            var result = MessageBox.Show("Seguro que deseas cerrar sesion?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SessionHelper.Token = string.Empty;
                SessionHelper.Usuario = string.Empty;
                SessionHelper.NombreCompleto = string.Empty;
                SessionHelper.Rol = string.Empty;

                var login = new FrmLogin();
                login.Show();
                this.Close();
            }
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            var usuario = SessionHelper.Usuario;
            if (!string.IsNullOrEmpty(usuario))
            {
                lblBienvenida.Text = $"Bienvenido, {SessionHelper.NombreCompleto} ({SessionHelper.Rol})";
                lblFecha.Text = $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}";
            }
        }
    }
}