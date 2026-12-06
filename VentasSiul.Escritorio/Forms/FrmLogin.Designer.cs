using System.Drawing;
using VentasSiul.Escritorio.Helpers;

namespace VentasSiul.Escritorio.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnMinimizar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblIcono;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Panel pnlUsuario;
        private System.Windows.Forms.Panel pnlPassword;
        private System.Windows.Forms.Label lblUsuarioIcon;
        private System.Windows.Forms.Label lblPasswordIcon;
        private System.Windows.Forms.Button btnMostrarPassword; // ← DECLARADO AQUÍ

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTitulo = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnCerrar = new Button();
            btnMinimizar = new Button();
            pnlLogo = new Panel();
            lblIcono = new Label();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnSalir = new Button();
            lblMensaje = new Label();
            pnlUsuario = new Panel();
            lblUsuarioIcon = new Label();
            pnlPassword = new Panel();
            lblPasswordIcon = new Label();
            btnMostrarPassword = new Button();
            pnlTitulo.SuspendLayout();
            pnlUsuario.SuspendLayout();
            pnlPassword.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitulo
            // 
            pnlTitulo.BackColor = Color.FromArgb(52, 73, 94);
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Controls.Add(lblSubtitulo);
            pnlTitulo.Controls.Add(btnCerrar);
            pnlTitulo.Controls.Add(btnMinimizar);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Margin = new Padding(6);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(706, 213);
            pnlTitulo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(37, 43);
            lblTitulo.Margin = new Padding(6, 0, 6, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(291, 72);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "VentasSiul";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 200, 200);
            lblSubtitulo.Location = new Point(45, 128);
            lblSubtitulo.Margin = new Padding(6, 0, 6, 0);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(231, 37);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema de Ventas";
            // 
            // btnCerrar
            // 
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 12F);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(631, 21);
            btnCerrar.Margin = new Padding(6);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(56, 64);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "✕";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnSalir_Click;
            // 
            // btnMinimizar
            // 
            btnMinimizar.FlatAppearance.BorderSize = 0;
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.Font = new Font("Segoe UI", 12F);
            btnMinimizar.ForeColor = Color.White;
            btnMinimizar.Location = new Point(566, 21);
            btnMinimizar.Margin = new Padding(6);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(56, 64);
            btnMinimizar.TabIndex = 3;
            btnMinimizar.Text = "─";
            btnMinimizar.UseVisualStyleBackColor = true;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(52, 73, 94);
            pnlLogo.Location = new Point(248, 235);
            pnlLogo.Margin = new Padding(6);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(226, 213);
            pnlLogo.TabIndex = 1;
            // 
            // lblIcono
            // 
            lblIcono.AutoSize = true;
            lblIcono.Font = new Font("Segoe UI", 40F);
            lblIcono.ForeColor = Color.White;
            lblIcono.Location = new Point(273, 272);
            lblIcono.Margin = new Padding(6, 0, 6, 0);
            lblIcono.Name = "lblIcono";
            lblIcono.Size = new Size(183, 142);
            lblIcono.TabIndex = 0;
            lblIcono.Text = "VS";
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(35, 35, 40);
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.Location = new Point(93, 21);
            txtUsuario.Margin = new Padding(6);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(399, 43);
            txtUsuario.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(35, 35, 40);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(93, 21);
            txtPassword.Margin = new Padding(6);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(399, 43);
            txtPassword.TabIndex = 0;
            txtPassword.KeyDown += txtPassword_KeyDown;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(74, 725);
            btnLogin.Margin = new Padding(6);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(557, 96);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "🔑 Iniciar Sesión";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(231, 76, 60);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(0, 0);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 0;
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10F);
            lblMensaje.ForeColor = Color.FromArgb(150, 150, 150);
            lblMensaje.Location = new Point(74, 853);
            lblMensaje.Margin = new Padding(6, 0, 6, 0);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 37);
            lblMensaje.TabIndex = 5;
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.FromArgb(45, 45, 50);
            pnlUsuario.Controls.Add(lblUsuarioIcon);
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Location = new Point(74, 491);
            pnlUsuario.Margin = new Padding(6);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Size = new Size(557, 85);
            pnlUsuario.TabIndex = 2;
            // 
            // lblUsuarioIcon
            // 
            lblUsuarioIcon.AutoSize = true;
            lblUsuarioIcon.Font = new Font("Segoe UI", 14F);
            lblUsuarioIcon.ForeColor = Color.FromArgb(150, 150, 150);
            lblUsuarioIcon.Location = new Point(19, 21);
            lblUsuarioIcon.Margin = new Padding(6, 0, 6, 0);
            lblUsuarioIcon.Name = "lblUsuarioIcon";
            lblUsuarioIcon.Size = new Size(74, 51);
            lblUsuarioIcon.TabIndex = 1;
            lblUsuarioIcon.Text = "👤";
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.FromArgb(45, 45, 50);
            pnlPassword.Controls.Add(lblPasswordIcon);
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Controls.Add(btnMostrarPassword);
            pnlPassword.Location = new Point(74, 597);
            pnlPassword.Margin = new Padding(6);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(557, 85);
            pnlPassword.TabIndex = 3;
            // 
            // lblPasswordIcon
            // 
            lblPasswordIcon.AutoSize = true;
            lblPasswordIcon.Font = new Font("Segoe UI", 14F);
            lblPasswordIcon.ForeColor = Color.FromArgb(150, 150, 150);
            lblPasswordIcon.Location = new Point(19, 21);
            lblPasswordIcon.Margin = new Padding(6, 0, 6, 0);
            lblPasswordIcon.Name = "lblPasswordIcon";
            lblPasswordIcon.Size = new Size(74, 51);
            lblPasswordIcon.TabIndex = 1;
            lblPasswordIcon.Text = "🔒";
            // 
            // btnMostrarPassword
            // 
            btnMostrarPassword.BackColor = Color.FromArgb(45, 45, 50);
            btnMostrarPassword.FlatAppearance.BorderSize = 0;
            btnMostrarPassword.FlatStyle = FlatStyle.Flat;
            btnMostrarPassword.Font = new Font("Segoe UI", 10F);
            btnMostrarPassword.ForeColor = Color.FromArgb(150, 150, 150);
            btnMostrarPassword.Location = new Point(504, 21);
            btnMostrarPassword.Margin = new Padding(6);
            btnMostrarPassword.Name = "btnMostrarPassword";
            btnMostrarPassword.Size = new Size(47, 43);
            btnMostrarPassword.TabIndex = 1;
            btnMostrarPassword.Text = "👁️";
            btnMostrarPassword.UseVisualStyleBackColor = false;
            btnMostrarPassword.Click += btnMostrarPassword_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(706, 939);
            Controls.Add(lblIcono);
            Controls.Add(lblMensaje);
            Controls.Add(btnLogin);
            Controls.Add(pnlPassword);
            Controls.Add(pnlUsuario);
            Controls.Add(pnlLogo);
            Controls.Add(pnlTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(6);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VentasSiul - Login";
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}