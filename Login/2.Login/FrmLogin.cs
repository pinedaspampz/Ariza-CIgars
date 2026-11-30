#nullable disable

namespace Ariza.Login;

partial class FrmLogin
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
        pnlencabezado = new Panel();
        lbltitulo = new Label();
        lblusuario = new Label();
        txtusuario = new TextBox();
        lblclave = new Label();
        txtclave = new TextBox();
        btningresar = new Button();
        pnlencabezado.SuspendLayout();
        SuspendLayout();
        //
        // pnlencabezado
        //
        pnlencabezado.BackColor = Color.FromArgb(7, 30, 61);
        pnlencabezado.Controls.Add(lbltitulo);
        pnlencabezado.Dock = DockStyle.Top;
        pnlencabezado.Location = new Point(0, 0);
        pnlencabezado.Name = "pnlencabezado";
        pnlencabezado.Size = new Size(640, 110);
        pnlencabezado.TabIndex = 5;
        //
        // lbltitulo
        //
        lbltitulo.Dock = DockStyle.Fill;
        lbltitulo.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
        lbltitulo.ForeColor = Color.FromArgb(232, 168, 58);
        lbltitulo.Location = new Point(0, 0);
        lbltitulo.Name = "lbltitulo";
        lbltitulo.Size = new Size(640, 110);
        lbltitulo.TabIndex = 0;
        lbltitulo.Text = "ARIZA";
        lbltitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblusuario
        //
        lblusuario.AutoSize = false;
        lblusuario.Font = new Font("Segoe UI", 10F);
        lblusuario.ForeColor = Color.FromArgb(55, 65, 81);
        lblusuario.Location = new Point(170, 138);
        lblusuario.Name = "lblusuario";
        lblusuario.Size = new Size(300, 23);
        lblusuario.TabIndex = 0;
        lblusuario.Text = "Usuario";
        lblusuario.TextAlign = ContentAlignment.BottomLeft;
        //
        // txtusuario
        //
        txtusuario.BackColor = Color.White;
        txtusuario.BorderStyle = BorderStyle.FixedSingle;
        txtusuario.Font = new Font("Segoe UI", 11F);
        txtusuario.Location = new Point(170, 164);
        txtusuario.Name = "txtusuario";
        txtusuario.Size = new Size(300, 27);
        txtusuario.TabIndex = 1;
        //
        // lblclave
        //
        lblclave.AutoSize = false;
        lblclave.Font = new Font("Segoe UI", 10F);
        lblclave.ForeColor = Color.FromArgb(55, 65, 81);
        lblclave.Location = new Point(170, 206);
        lblclave.Name = "lblclave";
        lblclave.Size = new Size(300, 23);
        lblclave.TabIndex = 2;
        lblclave.Text = "Contraseña";
        lblclave.TextAlign = ContentAlignment.BottomLeft;
        //
        // txtclave
        //
        txtclave.BackColor = Color.White;
        txtclave.BorderStyle = BorderStyle.FixedSingle;
        txtclave.Font = new Font("Segoe UI", 11F);
        txtclave.Location = new Point(170, 232);
        txtclave.Name = "txtclave";
        txtclave.Size = new Size(300, 27);
        txtclave.TabIndex = 3;
        txtclave.UseSystemPasswordChar = true;
        //
        // btningresar
        //
        btningresar.BackColor = Color.FromArgb(232, 168, 58);
        btningresar.Cursor = Cursors.Hand;
        btningresar.FlatAppearance.BorderSize = 0;
        btningresar.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 148, 40);
        btningresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 190, 90);
        btningresar.FlatStyle = FlatStyle.Flat;
        btningresar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btningresar.ForeColor = Color.FromArgb(7, 30, 61);
        btningresar.Location = new Point(170, 292);
        btningresar.Name = "btningresar";
        btningresar.Size = new Size(300, 42);
        btningresar.TabIndex = 4;
        btningresar.Text = "Ingresar";
        btningresar.UseVisualStyleBackColor = false;
        btningresar.Click += btningresar_Click;
        //
        // FrmLogin
        //
        AcceptButton = btningresar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 246, 248);
        ClientSize = new Size(640, 370);
        Controls.Add(btningresar);
        Controls.Add(txtclave);
        Controls.Add(lblclave);
        Controls.Add(txtusuario);
        Controls.Add(lblusuario);
        Controls.Add(pnlencabezado);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ariza - Login";
        pnlencabezado.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlencabezado;
    private Label lbltitulo;
    private Label lblusuario;
    private TextBox txtusuario;
    private Label lblclave;
    private TextBox txtclave;
    private Button btningresar;
}