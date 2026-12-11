namespace Ariza.Usuarios
{
    partial class FrmUsuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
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
            ((System.ComponentModel.ISupportInitialize)DatosUsuarios).BeginInit();
            SuspendLayout();
            // 
            // btnMenuPrincipal
            // 
            btnMenuPrincipal.Location = new Point(622, 20);
            btnMenuPrincipal.Name = "btnMenuPrincipal";
            btnMenuPrincipal.Size = new Size(166, 23);
            btnMenuPrincipal.TabIndex = 0;
            btnMenuPrincipal.Text = "Menu Principal";
            btnMenuPrincipal.UseVisualStyleBackColor = true;
            btnMenuPrincipal.Click += btnMenuPrincipal_Click;
            // 
            // DatosUsuarios
            // 
            DatosUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DatosUsuarios.Location = new Point(12, 303);
            DatosUsuarios.Name = "DatosUsuarios";
            DatosUsuarios.RowHeadersWidth = 51;
            DatosUsuarios.Size = new Size(778, 148);
            DatosUsuarios.TabIndex = 1;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Location = new Point(622, 131);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(166, 23);
            btnAgregarUsuario.TabIndex = 2;
            btnAgregarUsuario.Text = "Agregar Usuario";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnEliminarUsuario
            // 
            btnEliminarUsuario.Location = new Point(622, 189);
            btnEliminarUsuario.Name = "btnEliminarUsuario";
            btnEliminarUsuario.Size = new Size(166, 23);
            btnEliminarUsuario.TabIndex = 4;
            btnEliminarUsuario.Text = "Eliminar Usuario";
            btnEliminarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnActualizarUsuario
            // 
            btnActualizarUsuario.Location = new Point(622, 160);
            btnActualizarUsuario.Name = "btnActualizarUsuario";
            btnActualizarUsuario.Size = new Size(166, 23);
            btnActualizarUsuario.TabIndex = 5;
            btnActualizarUsuario.Text = "Actualizar Usuario";
            btnActualizarUsuario.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(377, 28);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 6;
            label1.Text = "Usuarios";
            // 
            // cmbRoles
            // 
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(367, 101);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(121, 23);
            cmbRoles.TabIndex = 7;
            cmbRoles.SelectedIndexChanged += cmbRoles_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(191, 71);
            label2.Name = "label2";
            label2.Size = new Size(107, 15);
            label2.TabIndex = 8;
            label2.Text = "Nombre Completo";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(191, 101);
            label3.Name = "label3";
            label3.Size = new Size(110, 15);
            label3.TabIndex = 9;
            label3.Text = "Nombre de Usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(192, 135);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 10;
            label4.Text = "Contraseña";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(66, 66);
            txtNombreCompleto.Margin = new Padding(3, 2, 3, 2);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(110, 23);
            txtNombreCompleto.TabIndex = 11;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(66, 99);
            txtNombreUsuario.Margin = new Padding(3, 2, 3, 2);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(110, 23);
            txtNombreUsuario.TabIndex = 12;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(66, 130);
            txtContrasena.Margin = new Padding(3, 2, 3, 2);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.Size = new Size(110, 23);
            txtContrasena.TabIndex = 13;
            // 
            // btnGuardarUsuario
            // 
            btnGuardarUsuario.Location = new Point(115, 176);
            btnGuardarUsuario.Margin = new Padding(3, 2, 3, 2);
            btnGuardarUsuario.Name = "btnGuardarUsuario";
            btnGuardarUsuario.Size = new Size(150, 22);
            btnGuardarUsuario.TabIndex = 14;
            btnGuardarUsuario.Text = "Guardar Usuario";
            btnGuardarUsuario.UseVisualStyleBackColor = true;
            btnGuardarUsuario.Click += btnGuardarUsuario_Click;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 740);
            Controls.Add(btnGuardarUsuario);
            Controls.Add(txtContrasena);
            Controls.Add(txtNombreUsuario);
            Controls.Add(txtNombreCompleto);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbRoles);
            Controls.Add(label1);
            Controls.Add(btnActualizarUsuario);
            Controls.Add(btnEliminarUsuario);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(DatosUsuarios);
            Controls.Add(btnMenuPrincipal);
            Name = "FrmUsuarios";
            Text = "Ariza - Usuarios";
            Load += FrmUsuarios_Load;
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
    }
}