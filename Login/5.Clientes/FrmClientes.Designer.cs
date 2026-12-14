
namespace Ariza.Clientes
{
    partial class FrmClientes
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
            panelEncabezado = new Panel();
            logoAriza = new PictureBox();
            marcaAriza = new Label();
            btnMenuPrincpal = new Button();
            txtNombreCompleto = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            txtBuscarCliente = new TextBox();
            btnGuardarCliente = new Button();
            btnLimpiar = new Button();
            btnEditarCliente = new Button();
            btnActualizarCliente = new Button();
            btnBuscarCliente = new Button();
            btnEliminarCliente = new Button();
            dvgClientes = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            panelEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logoAriza).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dvgClientes).BeginInit();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(234, 220, 185);
            panelEncabezado.Controls.Add(logoAriza);
            panelEncabezado.Controls.Add(marcaAriza);
            panelEncabezado.Controls.Add(btnMenuPrincpal);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(914, 108);
            panelEncabezado.TabIndex = 0;
            // 
            // logoAriza
            // 
            logoAriza.Image = Properties.Resources.arizat;
            logoAriza.Location = new Point(30, 8);
            logoAriza.Name = "logoAriza";
            logoAriza.Size = new Size(78, 92);
            logoAriza.SizeMode = PictureBoxSizeMode.Zoom;
            logoAriza.TabIndex = 0;
            logoAriza.TabStop = false;
            // 
            // marcaAriza
            // 
            marcaAriza.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            marcaAriza.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            marcaAriza.Location = new Point(220, 0);
            marcaAriza.Name = "marcaAriza";
            marcaAriza.Size = new Size(474, 108);
            marcaAriza.TabIndex = 1;
            marcaAriza.Text = "ARIZA";
            marcaAriza.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMenuPrincpal
            // 
            btnMenuPrincpal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMenuPrincpal.Location = new Point(734, 35);
            btnMenuPrincpal.Name = "btnMenuPrincpal";
            btnMenuPrincpal.Size = new Size(160, 38);
            btnMenuPrincpal.TabIndex = 0;
            btnMenuPrincpal.Text = "Menú Principal";
            btnMenuPrincpal.UseVisualStyleBackColor = true;
            btnMenuPrincpal.Click += btnMenuPrincpal_Click;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(30, 200);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(410, 27);
            txtNombreCompleto.TabIndex = 1;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(30, 262);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(410, 27);
            txtCorreo.TabIndex = 3;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(470, 200);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(414, 27);
            txtTelefono.TabIndex = 2;
            // 
            // txtBuscarCliente
            // 
            txtBuscarCliente.Location = new Point(470, 262);
            txtBuscarCliente.Name = "txtBuscarCliente";
            txtBuscarCliente.Size = new Size(264, 27);
            txtBuscarCliente.TabIndex = 4;
            // 
            // btnGuardarCliente
            // 
            btnGuardarCliente.Location = new Point(248, 315);
            btnGuardarCliente.Name = "btnGuardarCliente";
            btnGuardarCliente.Size = new Size(200, 38);
            btnGuardarCliente.TabIndex = 7;
            btnGuardarCliente.Text = "Guardar cliente";
            btnGuardarCliente.UseVisualStyleBackColor = true;
            btnGuardarCliente.Visible = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(902, 315);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(200, 38);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Cancelar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Visible = false;
            // 
            // btnEditarCliente
            // 
            btnEditarCliente.Location = new Point(30, 315);
            btnEditarCliente.Name = "btnEditarCliente";
            btnEditarCliente.Size = new Size(200, 38);
            btnEditarCliente.TabIndex = 6;
            btnEditarCliente.Text = "Agregar cliente";
            btnEditarCliente.UseVisualStyleBackColor = true;
            // 
            // btnActualizarCliente
            // 
            btnActualizarCliente.Location = new Point(466, 315);
            btnActualizarCliente.Name = "btnActualizarCliente";
            btnActualizarCliente.Size = new Size(200, 38);
            btnActualizarCliente.TabIndex = 8;
            btnActualizarCliente.Text = "Actualizar cliente";
            btnActualizarCliente.UseVisualStyleBackColor = true;
            btnActualizarCliente.Visible = false;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.Location = new Point(744, 260);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(140, 32);
            btnBuscarCliente.TabIndex = 5;
            btnBuscarCliente.Text = "Buscar Cliente";
            btnBuscarCliente.UseVisualStyleBackColor = true;
            // 
            // btnEliminarCliente
            // 
            btnEliminarCliente.Location = new Point(684, 315);
            btnEliminarCliente.Name = "btnEliminarCliente";
            btnEliminarCliente.Size = new Size(200, 38);
            btnEliminarCliente.TabIndex = 9;
            btnEliminarCliente.Text = "Eliminar cliente";
            btnEliminarCliente.UseVisualStyleBackColor = true;
            btnEliminarCliente.Visible = false;
            // 
            // dvgClientes
            // 
            dvgClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dvgClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgClientes.Location = new Point(30, 378);
            dvgClientes.Name = "dvgClientes";
            dvgClientes.RowHeadersWidth = 51;
            dvgClientes.Size = new Size(854, 242);
            dvgClientes.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 176);
            label1.Name = "label1";
            label1.Size = new Size(132, 20);
            label1.TabIndex = 1;
            label1.Text = "Nombre completo";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(470, 176);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Teléfono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 238);
            label3.Name = "label3";
            label3.Size = new Size(132, 20);
            label3.TabIndex = 3;
            label3.Text = "Correo electrónico";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label4.Location = new Point(30, 125);
            label4.Name = "label4";
            label4.Size = new Size(130, 41);
            label4.TabIndex = 0;
            label4.Text = "Clientes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(470, 238);
            label5.Name = "label5";
            label5.Size = new Size(100, 20);
            label5.TabIndex = 4;
            label5.Text = "Buscar cliente";
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 246, 241);
            ClientSize = new Size(914, 650);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(txtNombreCompleto);
            Controls.Add(txtTelefono);
            Controls.Add(txtCorreo);
            Controls.Add(txtBuscarCliente);
            Controls.Add(btnBuscarCliente);
            Controls.Add(btnEditarCliente);
            Controls.Add(btnGuardarCliente);
            Controls.Add(btnActualizarCliente);
            Controls.Add(btnEliminarCliente);
            Controls.Add(btnLimpiar);
            Controls.Add(dvgClientes);
            Controls.Add(panelEncabezado);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ariza - Clientes";
            panelEncabezado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logoAriza).EndInit();
            ((System.ComponentModel.ISupportInitialize)dvgClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEncabezado;
        private PictureBox logoAriza;
        private Label marcaAriza;

        private Button btnMenuPrincpal;
        private TextBox txtNombreCompleto;
        private TextBox txtCorreo;
        private TextBox txtTelefono;
        private TextBox txtBuscarCliente;

        private Button btnGuardarCliente;
        private Button btnLimpiar;
        private DataGridView dvgClientes;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;

        private Button btnEditarCliente;
        private Button btnActualizarCliente;
        private Button btnBuscarCliente;
        private Button btnEliminarCliente;

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
