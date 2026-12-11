namespace Ariza._8.Pedidos
{
    partial class FrmPedidos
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
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnMenuPrincipal = new Button();
            label2 = new Label();
            panel1 = new Panel();
            btnActualizar = new Button();
            btnLimpiar = new Button();
            nUDCantidadpuros = new NumericUpDown();
            btnRegistrar = new Button();
            label11 = new Label();
            cmbEstado = new ComboBox();
            cmbVitola = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            cmbCliente = new ComboBox();
            label5 = new Label();
            label3 = new Label();
            dgvPedidos = new DataGridView();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nUDCantidadpuros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(234, 220, 185);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(btnMenuPrincipal);
            panel2.Location = new Point(0, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(801, 159);
            panel2.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 69F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(252, 23);
            label1.Name = "label1";
            label1.Size = new Size(319, 107);
            label1.TabIndex = 3;
            label1.Text = "ARIZA";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(234, 220, 185);
            pictureBox1.Image = Properties.Resources.arizat;
            pictureBox1.Location = new Point(3, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(156, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnMenuPrincipal
            // 
            btnMenuPrincipal.Location = new Point(596, 68);
            btnMenuPrincipal.Name = "btnMenuPrincipal";
            btnMenuPrincipal.Size = new Size(158, 23);
            btnMenuPrincipal.TabIndex = 7;
            btnMenuPrincipal.Text = "Menu Principal";
            btnMenuPrincipal.UseVisualStyleBackColor = true;
            btnMenuPrincipal.Click += btnMenuPrincipal_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 210);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnActualizar);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(nUDCantidadpuros);
            panel1.Controls.Add(btnRegistrar);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(cmbEstado);
            panel1.Controls.Add(cmbVitola);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(cmbCliente);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(26, 187);
            panel1.Name = "panel1";
            panel1.Size = new Size(748, 298);
            panel1.TabIndex = 11;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(402, 201);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(158, 23);
            btnActualizar.TabIndex = 33;
            btnActualizar.Text = "Actualizar Campos";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(402, 159);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(158, 23);
            btnLimpiar.TabIndex = 20;
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // nUDCantidadpuros
            // 
            nUDCantidadpuros.Location = new Point(38, 185);
            nUDCantidadpuros.Name = "nUDCantidadpuros";
            nUDCantidadpuros.Size = new Size(120, 23);
            nUDCantidadpuros.TabIndex = 32;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(402, 115);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(158, 23);
            btnRegistrar.TabIndex = 19;
            btnRegistrar.Text = "Registrar Pedido";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(367, 251);
            label11.Name = "label11";
            label11.Size = new Size(0, 15);
            label11.TabIndex = 30;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(40, 245);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(338, 23);
            cmbEstado.TabIndex = 27;
            // 
            // cmbVitola
            // 
            cmbVitola.FormattingEnabled = true;
            cmbVitola.Location = new Point(40, 106);
            cmbVitola.Name = "cmbVitola";
            cmbVitola.Size = new Size(321, 23);
            cmbVitola.TabIndex = 22;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(40, 88);
            label8.Name = "label8";
            label8.Size = new Size(37, 15);
            label8.TabIndex = 19;
            label8.Text = "Vitola";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(40, 150);
            label7.Name = "label7";
            label7.Size = new Size(104, 15);
            label7.TabIndex = 18;
            label7.Text = "Cantidad de Puros";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(40, 227);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 17;
            label6.Text = "Estado";
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(40, 49);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(665, 23);
            cmbCliente.TabIndex = 15;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 31);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 14;
            label5.Text = "Cliente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 169);
            label3.Name = "label3";
            label3.Size = new Size(121, 15);
            label3.TabIndex = 16;
            label3.Text = "Parametro del pedido";
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToOrderColumns = true;
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Location = new Point(29, 519);
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.Size = new Size(745, 208);
            dgvPedidos.TabIndex = 18;
            dgvPedidos.CellContentClick += dgvPedidos_CellContentClick;
            // 
            // FrmPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(801, 740);
            Controls.Add(dgvPedidos);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(panel2);
            Name = "FrmPedidos";
            Text = "Ariza - Pedidos";
            Load += FrmPedidos_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nUDCantidadpuros).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btnMenuPrincipal;
        private Label label2;
        private Panel panel1;
        private ComboBox cmbCliente;
        private Label label5;
        private Label label3;
        private ComboBox cmbVitola;
        private Label label8;
        private Label label7;
        private Label label6;
        private ComboBox cmbEstado;
        private Label label11;
        private DataGridView dgvPedidos;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private NumericUpDown nUDCantidadpuros;
        private Button btnActualizar;
    }
}