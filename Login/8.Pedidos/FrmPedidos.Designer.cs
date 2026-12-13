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
            btnAgregarItem = new Button();
            btnLimpiar = new Button();
            nUDCantidadpuros = new NumericUpDown();
            btnRegistrar = new Button();
            label11 = new Label();
            cmbVitola = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            cmbCliente = new ComboBox();
            label5 = new Label();
            label3 = new Label();
            dgvPedidos = new DataGridView();
            dgvDetalleActual = new DataGridView();
            dgvResumenInsumos = new DataGridView();
            lblTotalCapa = new Label();
            lblTotalBanda = new Label();
            lblTotalTripa = new Label();
            lblTotalPicadura = new Label();
            txtPrecioCapa = new TextBox();
            txtPrecioBanda = new TextBox();
            txtPrecioTripa = new TextBox();
            txtPrecioPicadura = new TextBox();
            lblCostoProduccion = new Label();
            btnEliminarItem = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nUDCantidadpuros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleActual).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResumenInsumos).BeginInit();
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
            panel2.Size = new Size(1353, 159);
            panel2.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 69F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(452, 20);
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
            pictureBox1.Size = new Size(174, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnMenuPrincipal
            // 
            btnMenuPrincipal.Location = new Point(1130, 65);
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
            panel1.Controls.Add(btnEliminarItem);
            panel1.Controls.Add(btnAgregarItem);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(nUDCantidadpuros);
            panel1.Controls.Add(btnRegistrar);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(cmbVitola);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cmbCliente);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(20, 169);
            panel1.Name = "panel1";
            panel1.Size = new Size(626, 232);
            panel1.TabIndex = 11;
            // 
            // btnAgregarItem
            // 
            btnAgregarItem.Location = new Point(187, 150);
            btnAgregarItem.Margin = new Padding(2);
            btnAgregarItem.Name = "btnAgregarItem";
            btnAgregarItem.Size = new Size(156, 28);
            btnAgregarItem.TabIndex = 34;
            btnAgregarItem.Text = "Agregar Item";
            btnAgregarItem.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(408, 103);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(158, 27);
            btnLimpiar.TabIndex = 20;
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // nUDCantidadpuros
            // 
            nUDCantidadpuros.Location = new Point(38, 185);
            nUDCantidadpuros.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nUDCantidadpuros.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nUDCantidadpuros.Name = "nUDCantidadpuros";
            nUDCantidadpuros.Size = new Size(120, 23);
            nUDCantidadpuros.TabIndex = 32;
            nUDCantidadpuros.ThousandsSeparator = true;
            nUDCantidadpuros.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(408, 151);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(158, 27);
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
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(40, 49);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(526, 23);
            cmbCliente.TabIndex = 15;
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
            dgvPedidos.Location = new Point(26, 553);
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.RowHeadersWidth = 62;
            dgvPedidos.Size = new Size(620, 94);
            dgvPedidos.TabIndex = 18;
            dgvPedidos.CellClick += dgvPedidos_CellClick;
            // 
            // dgvDetalleActual
            // 
            dgvDetalleActual.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleActual.Location = new Point(26, 427);
            dgvDetalleActual.Margin = new Padding(2);
            dgvDetalleActual.Name = "dgvDetalleActual";
            dgvDetalleActual.RowHeadersWidth = 62;
            dgvDetalleActual.Size = new Size(620, 110);
            dgvDetalleActual.TabIndex = 19;
            // 
            // dgvResumenInsumos
            // 
            dgvResumenInsumos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResumenInsumos.Location = new Point(724, 169);
            dgvResumenInsumos.Margin = new Padding(2);
            dgvResumenInsumos.Name = "dgvResumenInsumos";
            dgvResumenInsumos.RowHeadersWidth = 62;
            dgvResumenInsumos.Size = new Size(485, 130);
            dgvResumenInsumos.TabIndex = 20;
            // 
            // lblTotalCapa
            // 
            lblTotalCapa.AutoSize = true;
            lblTotalCapa.Location = new Point(724, 318);
            lblTotalCapa.Margin = new Padding(2, 0, 2, 0);
            lblTotalCapa.Name = "lblTotalCapa";
            lblTotalCapa.Size = new Size(63, 15);
            lblTotalCapa.TabIndex = 21;
            lblTotalCapa.Text = "Total Capa";
            // 
            // lblTotalBanda
            // 
            lblTotalBanda.AutoSize = true;
            lblTotalBanda.Location = new Point(724, 347);
            lblTotalBanda.Margin = new Padding(2, 0, 2, 0);
            lblTotalBanda.Name = "lblTotalBanda";
            lblTotalBanda.Size = new Size(69, 15);
            lblTotalBanda.TabIndex = 22;
            lblTotalBanda.Text = "Total Banda";
            // 
            // lblTotalTripa
            // 
            lblTotalTripa.AutoSize = true;
            lblTotalTripa.Location = new Point(724, 376);
            lblTotalTripa.Margin = new Padding(2, 0, 2, 0);
            lblTotalTripa.Name = "lblTotalTripa";
            lblTotalTripa.Size = new Size(62, 15);
            lblTotalTripa.TabIndex = 23;
            lblTotalTripa.Text = "Total Tripa";
            // 
            // lblTotalPicadura
            // 
            lblTotalPicadura.AutoSize = true;
            lblTotalPicadura.Location = new Point(724, 405);
            lblTotalPicadura.Margin = new Padding(2, 0, 2, 0);
            lblTotalPicadura.Name = "lblTotalPicadura";
            lblTotalPicadura.Size = new Size(82, 15);
            lblTotalPicadura.TabIndex = 24;
            lblTotalPicadura.Text = "Total Picadura";
            // 
            // txtPrecioCapa
            // 
            txtPrecioCapa.Location = new Point(1094, 315);
            txtPrecioCapa.Name = "txtPrecioCapa";
            txtPrecioCapa.Size = new Size(100, 23);
            txtPrecioCapa.TabIndex = 25;
            txtPrecioCapa.TextChanged += PrecioInsumo_TextChanged;
            // 
            // txtPrecioBanda
            // 
            txtPrecioBanda.Location = new Point(1094, 344);
            txtPrecioBanda.Name = "txtPrecioBanda";
            txtPrecioBanda.Size = new Size(100, 23);
            txtPrecioBanda.TabIndex = 26;
            txtPrecioBanda.TextChanged += PrecioInsumo_TextChanged;
            // 
            // txtPrecioTripa
            // 
            txtPrecioTripa.Location = new Point(1094, 373);
            txtPrecioTripa.Name = "txtPrecioTripa";
            txtPrecioTripa.Size = new Size(100, 23);
            txtPrecioTripa.TabIndex = 27;
            txtPrecioTripa.TextChanged += PrecioInsumo_TextChanged;
            // 
            // txtPrecioPicadura
            // 
            txtPrecioPicadura.Location = new Point(1094, 402);
            txtPrecioPicadura.Name = "txtPrecioPicadura";
            txtPrecioPicadura.Size = new Size(100, 23);
            txtPrecioPicadura.TabIndex = 28;
            txtPrecioPicadura.TextChanged += PrecioInsumo_TextChanged;
            // 
            // lblCostoProduccion
            // 
            lblCostoProduccion.AutoSize = true;
            lblCostoProduccion.Location = new Point(1094, 443);
            lblCostoProduccion.Name = "lblCostoProduccion";
            lblCostoProduccion.Size = new Size(67, 15);
            lblCostoProduccion.TabIndex = 29;
            lblCostoProduccion.Text = "Total Costo";
            // 
            // btnEliminarItem
            // 
            btnEliminarItem.Location = new Point(187, 185);
            btnEliminarItem.Margin = new Padding(2);
            btnEliminarItem.Name = "btnEliminarItem";
            btnEliminarItem.Size = new Size(156, 28);
            btnEliminarItem.TabIndex = 35;
            btnEliminarItem.Text = "Eliminar Item";
            btnEliminarItem.UseVisualStyleBackColor = true;
            // 
            // FrmPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1329, 677);
            Controls.Add(lblCostoProduccion);
            Controls.Add(txtPrecioPicadura);
            Controls.Add(txtPrecioTripa);
            Controls.Add(txtPrecioBanda);
            Controls.Add(txtPrecioCapa);
            Controls.Add(lblTotalPicadura);
            Controls.Add(lblTotalTripa);
            Controls.Add(lblTotalBanda);
            Controls.Add(lblTotalCapa);
            Controls.Add(dgvResumenInsumos);
            Controls.Add(dgvDetalleActual);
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
            ((System.ComponentModel.ISupportInitialize)dgvDetalleActual).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResumenInsumos).EndInit();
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
        private Label label11;
        private DataGridView dgvPedidos;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private NumericUpDown nUDCantidadpuros;
        private Button btnAgregarItem;
        private DataGridView dgvDetalleActual;
        private DataGridView dgvResumenInsumos;
        private Label lblTotalCapa;
        private Label lblTotalBanda;
        private Label lblTotalTripa;
        private Label lblTotalPicadura;
        private TextBox txtPrecioCapa;
        private TextBox txtPrecioBanda;
        private TextBox txtPrecioTripa;
        private TextBox txtPrecioPicadura;
        private Label lblCostoProduccion;
        private Button btnEliminarItem;
    }
}