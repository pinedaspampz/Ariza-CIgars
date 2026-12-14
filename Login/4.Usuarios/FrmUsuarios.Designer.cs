
namespace Ariza.Usuarios
{
    partial class FrmUsuarios
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnMenuPrincipal = new Button();
            DatosUsuarios = new DataGridView();
            btnAgregarUsuario = new Button();
            btnEliminarUsuario = new Button();
            btnActualizarUsuario = new Button();
            label1 = new Label();
            cmbRoles = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombreCompleto = new TextBox();
            txtNombreUsuario = new TextBox();
            txtContrasena = new TextBox();
            btnGuardarUsuario = new Button();

            encabezado = new Panel();
            logoAriza = new PictureBox();
            marcaAriza = new Label();
            lblRol = new Label();

            ((System.ComponentModel.ISupportInitialize)DatosUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoAriza).BeginInit();

            encabezado.SuspendLayout();
            SuspendLayout();

            // 
            // ENCABEZADO
            // 
            encabezado.BackColor = Color.FromArgb(234, 220, 185);
            encabezado.Dock = DockStyle.Top;
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(914, 108);
            encabezado.TabIndex = 0;

            // 
            // LOGO ARIZA
            // 
            logoAriza.Image = Properties.Resources.arizat;
            logoAriza.Location = new Point(30, 8);
            logoAriza.Name = "logoAriza";
            logoAriza.Size = new Size(78, 92);
            logoAriza.SizeMode = PictureBoxSizeMode.Zoom;
            logoAriza.TabStop = false;

            // 
            // MARCA ARIZA
            // 
            marcaAriza.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            marcaAriza.Font = new Font(
                "Segoe UI", 34F, FontStyle.Bold);

            marcaAriza.Location = new Point(220, 0);
            marcaAriza.Name = "marcaAriza";
            marcaAriza.Size = new Size(474, 108);
            marcaAriza.TabIndex = 1;
            marcaAriza.Text = "ARIZA";
            marcaAriza.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // BOTON MENU PRINCIPAL
            // 
            btnMenuPrincipal.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnMenuPrincipal.Location = new Point(734, 35);
            btnMenuPrincipal.Name = "btnMenuPrincipal";
            btnMenuPrincipal.Size = new Size(160, 38);
            btnMenuPrincipal.TabIndex = 2;
            btnMenuPrincipal.Text = "Menu Principal";
            btnMenuPrincipal.UseVisualStyleBackColor = true;
            btnMenuPrincipal.Click += btnMenuPrincipal_Click;

            encabezado.Controls.Add(logoAriza);
            encabezado.Controls.Add(marcaAriza);
            encabezado.Controls.Add(btnMenuPrincipal);

            // 
            // TITULO USUARIOS
            // 
            label1.AutoSize = true;
            label1.Font = new Font(
                "Segoe UI", 18F, FontStyle.Bold);

            label1.Location = new Point(30, 125);
            label1.Name = "label1";
            label1.Size = new Size(100, 32);
            label1.TabIndex = 3;
            label1.Text = "Usuarios";

            // 
            // NOMBRE COMPLETO
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 176);
            label2.Name = "label2";
            label2.Size = new Size(107, 15);
            label2.TabIndex = 4;
            label2.Text = "Nombre Completo";
            label2.Click += label2_Click;

            txtNombreCompleto.Location = new Point(30, 200);
            txtNombreCompleto.Margin = new Padding(3, 2, 3, 2);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(410, 28);
            txtNombreCompleto.TabIndex = 5;

            // 
            // NOMBRE DE USUARIO
            // 
            label3.AutoSize = true;
            label3.Location = new Point(470, 176);
            label3.Name = "label3";
            label3.Size = new Size(110, 15);
            label3.TabIndex = 6;
            label3.Text = "Nombre de Usuario";

            txtNombreUsuario.Location = new Point(470, 200);
            txtNombreUsuario.Margin = new Padding(3, 2, 3, 2);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(414, 28);
            txtNombreUsuario.TabIndex = 7;

            // 
            // CONTRASEÑA
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 238);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 8;
            label4.Text = "Contraseña";

            txtContrasena.Location = new Point(30, 262);
            txtContrasena.Margin = new Padding(3, 2, 3, 2);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.Size = new Size(410, 28);
            txtContrasena.TabIndex = 9;

            // 
            // ROL
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(470, 238);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(22, 15);
            lblRol.TabIndex = 10;
            lblRol.Text = "Rol";

            cmbRoles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(470, 262);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(414, 28);
            cmbRoles.TabIndex = 11;
            cmbRoles.SelectedIndexChanged += cmbRoles_SelectedIndexChanged;

            // 
            // AGREGAR USUARIO
            // 
            btnAgregarUsuario.Location = new Point(30, 312);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(206, 38);
            btnAgregarUsuario.TabIndex = 12;
            btnAgregarUsuario.Text = "Agregar Usuario";
            btnAgregarUsuario.UseVisualStyleBackColor = true;

            // 
            // GUARDAR USUARIO
            // 
            btnGuardarUsuario.BackColor = Color.FromArgb(234, 220, 185);
            btnGuardarUsuario.Location = new Point(246, 312);
            btnGuardarUsuario.Name = "btnGuardarUsuario";
            btnGuardarUsuario.Size = new Size(206, 38);
            btnGuardarUsuario.TabIndex = 13;
            btnGuardarUsuario.Text = "Guardar Usuario";
            btnGuardarUsuario.UseVisualStyleBackColor = false;
            btnGuardarUsuario.Click += btnGuardarUsuario_Click;

            // 
            // ACTUALIZAR USUARIO
            // 
            btnActualizarUsuario.Location = new Point(462, 312);
            btnActualizarUsuario.Name = "btnActualizarUsuario";
            btnActualizarUsuario.Size = new Size(206, 38);
            btnActualizarUsuario.TabIndex = 14;
            btnActualizarUsuario.Text = "Actualizar Usuario";
            btnActualizarUsuario.UseVisualStyleBackColor = true;

            // 
            // ELIMINAR USUARIO
            // 
            btnEliminarUsuario.Location = new Point(678, 312);
            btnEliminarUsuario.Name = "btnEliminarUsuario";
            btnEliminarUsuario.Size = new Size(206, 38);
            btnEliminarUsuario.TabIndex = 15;
            btnEliminarUsuario.Text = "Eliminar Usuario";
            btnEliminarUsuario.UseVisualStyleBackColor = true;

            // 
            // DATOS USUARIOS
            // 
            DatosUsuarios.AllowUserToAddRows = false;
            DatosUsuarios.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DatosUsuarios.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            DatosUsuarios.Location = new Point(30, 370);
            DatosUsuarios.MultiSelect = false;
            DatosUsuarios.Name = "DatosUsuarios";
            DatosUsuarios.ReadOnly = true;
            DatosUsuarios.RowHeadersWidth = 51;
            DatosUsuarios.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DatosUsuarios.Size = new Size(854, 200);
            DatosUsuarios.TabIndex = 16;

            DatosUsuarios.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // 
            // FORMULARIO
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            BackColor = Color.FromArgb(248, 246, 241);

            ClientSize = new Size(914, 740);

            Controls.Add(DatosUsuarios);
            Controls.Add(btnEliminarUsuario);
            Controls.Add(btnActualizarUsuario);
            Controls.Add(btnGuardarUsuario);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(cmbRoles);
            Controls.Add(lblRol);
            Controls.Add(txtContrasena);
            Controls.Add(txtNombreUsuario);
            Controls.Add(txtNombreCompleto);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(encabezado);

            Name = "FrmUsuarios";
            Text = "Ariza - Usuarios";

            Load += FrmUsuarios_Load;

            encabezado.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)logoAriza).EndInit();
            ((System.ComponentModel.ISupportInitialize)DatosUsuarios).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMenuPrincipal;
        private DataGridView DatosUsuarios;
        private Button btnAgregarUsuario;
        private Button btnEliminarUsuario;
        private Button btnActualizarUsuario;
        private Label label1;
        private ComboBox cmbRoles;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombreCompleto;
        private TextBox txtNombreUsuario;
        private TextBox txtContrasena;
        private Button btnGuardarUsuario;

        private Panel encabezado;
        private PictureBox logoAriza;
        private Label marcaAriza;
        private Label lblRol;
    }
}
