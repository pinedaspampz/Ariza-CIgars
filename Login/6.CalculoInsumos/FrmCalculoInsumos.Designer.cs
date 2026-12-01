using System.Drawing;
using System.Windows.Forms;

namespace Ariza.CalculoInsumos
{
    partial class FrmCalculoInsumos
    {
        private Panel pnlEncabezado = null!;
        private PictureBox picLogo = null!;
        private GroupBox grpProduccion = null!;
        private ComboBox cmbCliente = null!;
        private ComboBox cmbMarca = null!;
        private ComboBox cmbTipoPuro = null!;
        private ComboBox cmbVitola = null!;
        private ComboBox cmbPresentacion = null!;
        private NumericUpDown numCantidad = null!;
        private DataGridView dgvInsumos = null!;
        private Button btnCalcular = null!;
        private Button btnLimpiar = null!;
        private Button btnMenuPrincipal = null!;

        private void InitializeComponent()
        {
            SuspendLayout();

            // CONFIGURACIÓN DEL FORMULARIO

            Name = nameof(FrmCalculoInsumos);
            Text = "Ariza - Cálculo de Insumos";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(246, 244, 239);
            ClientSize = new Size(900, 650);
            MinimumSize = new Size(640, 580);

            // ENCABEZADO

            pnlEncabezado = new Panel
            {
                Name = nameof(pnlEncabezado),
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(232, 219, 186),
                Margin = Padding.Empty
            };

            var encabezado = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty
            };

            encabezado.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 190F));

            encabezado.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            encabezado.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 190F));

            encabezado.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // LOGO DE ARIZA

            picLogo = new PictureBox
            {
                Name = nameof(picLogo),
                Size = new Size(85, 85),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(20, 0, 0, 0)
            };

            // TÍTULO ARIZA

            var lblAriza = new Label
            {
                Name = "lblAriza",
                Text = "ARIZA",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // BOTÓN MENÚ PRINCIPAL

            btnMenuPrincipal = new Button
            {
                Name = nameof(btnMenuPrincipal),
                Text = "Menú Principal",
                Size = new Size(158, 36),
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0, 0, 17, 0),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Black,
                UseVisualStyleBackColor = true,
                Cursor = Cursors.Hand,
                TabIndex = 0
            };

            btnMenuPrincipal.Click += btnMenuPrincipal_Click;

            encabezado.Controls.Add(picLogo, 0, 0);
            encabezado.Controls.Add(lblAriza, 1, 0);
            encabezado.Controls.Add(btnMenuPrincipal, 2, 0);

            pnlEncabezado.Controls.Add(encabezado);

            // TÍTULO DEL MÓDULO

            var lblTituloModulo = new Label
            {
                Name = "lblTituloModulo",
                Text = "Cálculo de Insumos",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.Black,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(24, 5, 24, 0)
            };

            // DATOS DE PRODUCCIÓN

            grpProduccion = new GroupBox
            {
                Name = nameof(grpProduccion),
                Text = "",
                Dock = DockStyle.Fill,
                Margin = new Padding(16, 0, 16, 0),
                Padding = new Padding(5)
            };

            var campos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3
            };

            campos.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            campos.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            for (int fila = 0; fila < 3; fila++)
            {
                campos.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100F / 3F));
            }

            cmbCliente = CrearCombo(nameof(cmbCliente));
            cmbMarca = CrearCombo(nameof(cmbMarca));
            cmbTipoPuro = CrearCombo(nameof(cmbTipoPuro));
            cmbVitola = CrearCombo(nameof(cmbVitola));
            cmbPresentacion = CrearCombo(nameof(cmbPresentacion));

            numCantidad = new NumericUpDown
            {
                Name = nameof(numCantidad),
                Minimum = 1,
                Maximum = 1000000,
                Value = 1,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };

            campos.Controls.Add(
                CrearCampo("lblCliente", "Cliente", cmbCliente, 0),
                0, 0);

            campos.Controls.Add(
                CrearCampo("lblMarca", "Marca", cmbMarca, 1),
                1, 0);

            campos.Controls.Add(
                CrearCampo("lblTipoPuro", "Tipo de puro", cmbTipoPuro, 2),
                0, 1);

            campos.Controls.Add(
                CrearCampo("lblVitola", "Vitola", cmbVitola, 3),
                1, 1);

            campos.Controls.Add(
                CrearCampo("lblPresentacion", "Presentación", cmbPresentacion, 4),
                0, 2);

            campos.Controls.Add(
                CrearCampo("lblCantidad", "Cantidad de puros", numCantidad, 5),
                1, 2);

            grpProduccion.Controls.Add(campos);

            // BOTÓN CALCULAR

            btnCalcular = new Button
            {
                Name = nameof(btnCalcular),
                Text = "Calcular insumos",
                Size = new Size(190, 36),
                UseVisualStyleBackColor = true,
                Cursor = Cursors.Hand,
                TabIndex = 0
            };

            // BOTÓN LIMPIAR

            btnLimpiar = new Button
            {
                Name = nameof(btnLimpiar),
                Text = "Limpiar",
                Size = new Size(130, 36),
                UseVisualStyleBackColor = true,
                Cursor = Cursors.Hand,
                TabIndex = 1
            };

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(20, 7, 24, 0),
                TabIndex = 3
            };

            acciones.Controls.Add(btnCalcular);
            acciones.Controls.Add(btnLimpiar);

            // TABLA DE INSUMOS

            dgvInsumos = new DataGridView
            {
                Name = nameof(dgvInsumos),
                Dock = DockStyle.Fill,
                Margin = new Padding(24, 10, 24, 24),
                BackgroundColor = Color.FromArgb(160, 160, 160),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = true,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                EnableHeadersVisualStyles = false,
                TabIndex = 4
            };

            dgvInsumos.ColumnHeadersDefaultCellStyle.BackColor =
                Color.White;

            dgvInsumos.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.Black;

            dgvInsumos.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvInsumos.Columns.Add(
                "colInsumo", "Insumo");

            dgvInsumos.Columns.Add(
                "colCantidad", "Cantidad necesaria");

            dgvInsumos.Columns.Add(
                "colUnidad", "Unidad de medida");

            // DISTRIBUCIÓN GENERAL

            var contenido = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Margin = Padding.Empty
            };

            contenido.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            contenido.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            contenido.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55F));

            contenido.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 200F));

            contenido.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55F));

            contenido.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            contenido.Controls.Add(pnlEncabezado, 0, 0);
            contenido.Controls.Add(lblTituloModulo, 0, 1);
            contenido.Controls.Add(grpProduccion, 0, 2);
            contenido.Controls.Add(acciones, 0, 3);
            contenido.Controls.Add(dgvInsumos, 0, 4);

            Controls.Add(contenido);

            ResumeLayout(true);
        }

        private static ComboBox CrearCombo(string nombre)
        {
            return new ComboBox
            {
                Name = nombre,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
        }

        private static Panel CrearCampo(
            string nombreEtiqueta,
            string texto,
            Control entrada,
            int orden)
        {
            var campo = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 2, 12, 2),
                TabIndex = orden
            };

            var etiqueta = new Label
            {
                Name = nombreEtiqueta,
                Text = texto,
                Dock = DockStyle.Top,
                Height = 23,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9F)
            };

            entrada.AccessibleName = texto;
            entrada.Dock = DockStyle.Top;
            entrada.Font = new Font("Segoe UI", 9F);

            campo.Controls.Add(entrada);
            campo.Controls.Add(etiqueta);

            return campo;
        }
    }
}