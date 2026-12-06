using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using VentasSiul.Escritorio.Services;
using VentasSiul.Escritorio.Helpers;

namespace VentasSiul.Escritorio.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly ApiClient _api;

        public FrmLogin()
        {
            InitializeComponent();
            _api = new ApiClient();
            this.AcceptButton = btnLogin;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Ingresa usuario y contrasena", "Validacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Iniciando...";
                lblMensaje.Text = "Verificando credenciales...";
                lblMensaje.ForeColor = Color.FromArgb(100, 200, 255);

                var result = await _api.LoginAsync(txtUsuario.Text, txtPassword.Text);

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    SessionHelper.Token = result.Token;
                    SessionHelper.Usuario = result.Usuario;
                    SessionHelper.NombreCompleto = result.NombreCompleto;
                    SessionHelper.Rol = result.Rol;
                    SessionHelper.ExpiraEn = result.ExpiraEn;

                    lblMensaje.Text = "Bienvenido!";
                    lblMensaje.ForeColor = Color.LimeGreen;

                    await Task.Delay(500);

                    var principal = new FrmPrincipal();
                    principal.Show();
                    this.Hide();
                }
                else
                {
                    lblMensaje.Text = "Credenciales incorrectas";
                    lblMensaje.ForeColor = Color.FromArgb(255, 100, 100);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblMensaje.Text = "Error de conexion";
                lblMensaje.ForeColor = Color.FromArgb(255, 100, 100);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesion";
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void btnMostrarPassword_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '*' ? '\0' : '*';
        }
    }
}