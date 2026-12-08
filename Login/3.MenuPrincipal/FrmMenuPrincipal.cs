
using Ariza.CalculoInsumos;
using Ariza.Clientes;
using Ariza.Login;
using Ariza.Usuarios;
using Ariza.Inventario;
using Ariza.Vitolas;
using Ariza._8.Pedidos;
using Clases.Clases;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ariza.MenuPrincipal
{
    public partial class FrmMenuPrincipal : Form
    {
        private readonly Button btnVitolas;

        public FrmMenuPrincipal()
        {
            InitializeComponent();

            // Crear botón de Vitolas
            btnVitolas = CrearBotonVitolas();

            // Aplicar permisos según el usuario
            AplicarPermisos();

            AgregarIconoMateriaPrima();

            // Configurar evento de Inventario
            btnInventario.Click -= btnInventario_Click;
            btnInventario.Click += btnInventario_Click;

            // Tooltip de Usuarios
            toolTip1.SetToolTip(
                btnUsuarios,
                "Abre la lista de usuarios"
            );

            // Tooltip de Vitolas
            toolTip1.SetToolTip(
                btnVitolas,
                "Abrir gestión de vitolas"
            );
        }

        // Imagen de Materia Prima
        private void AgregarIconoMateriaPrima()
        {
            PictureBox picMateriaPrima = new PictureBox
            {
                Name = "picMateriaPrima",
                BackColor = Color.Transparent,
                Image = Properties.Resources.materiaprima,
                Location = new Point(
                    pictureBox5.Left,
                    btnInventario.Top
                ),
                Size = pictureBox5.Size,
                SizeMode = PictureBoxSizeMode.Zoom,
                Anchor = btnInventario.Anchor,
                TabStop = false
            };

            Controls.Add(picMateriaPrima);
            picMateriaPrima.BringToFront();
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
        }

        // =========================================
        // PERMISOS DE USUARIOS
        // =========================================

        private void AplicarPermisos()
        {
            bool esAdministrador =
                ClaseSesionUsuario.Rol == RolUsuario.Administrador;

            bool esGestor =
                ClaseSesionUsuario.Rol == RolUsuario.Gestor;

            bool esConsultor =
                ClaseSesionUsuario.Rol == RolUsuario.Consultor;

            // Solo el administrador accede a Usuarios
            btnUsuarios.Visible = esAdministrador;

            // Clientes
            btnClientes.Visible =
                esAdministrador || esGestor || esConsultor;

            // Inventario (conservar comportamiento actual)
            btnInventario.Visible = true;

            // Vitolas
            btnVitolas.Visible =
                esAdministrador || esGestor || esConsultor;
        }

        // =========================================
        // CREAR BOTÓN DE VITOLAS
        // =========================================

        private Button CrearBotonVitolas()
        {
            Button boton = new Button
            {
                Name = "btnVitolas",
                Text = "Vitolas",

                // Mantener el estilo de Clientes
                Size = btnClientes.Size,
                Font = btnClientes.Font,
                BackColor = btnClientes.BackColor,
                ForeColor = btnClientes.ForeColor,
                FlatStyle = btnClientes.FlatStyle,
                UseVisualStyleBackColor =
                    btnClientes.UseVisualStyleBackColor
            };

            // Utilizar el contenedor de Clientes
            Control contenedor = btnClientes.Parent ?? this;

            int posicionX = btnClientes.Right + 15;
            int posicionY = btnClientes.Top;

            // Si no cabe a la derecha,
            // colocarlo debajo de Clientes.
            if (posicionX + boton.Width >
                contenedor.ClientSize.Width)
            {
                posicionX = btnClientes.Left;
                posicionY = btnClientes.Bottom + 15;
            }

            boton.Location = new Point(
                posicionX,
                posicionY
            );

            contenedor.Controls.Add(boton);

            // Evento para abrir Vitolas
            boton.Click += btnVitolas_Click;

            boton.BringToFront();

            return boton;
        }

        // =========================================
        // ABRIR MÓDULO DE VITOLAS
        // =========================================

        private void btnVitolas_Click(object sender, EventArgs e)
        {
            if (ClaseSesionUsuario.Rol != RolUsuario.Administrador &&
                ClaseSesionUsuario.Rol != RolUsuario.Gestor &&
                ClaseSesionUsuario.Rol != RolUsuario.Consultor)
            {
                MessageBox.Show(
                    "No tienes permisos para acceder a Vitolas.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            FrmVitolas frm = new FrmVitolas();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // CÁLCULO DE INSUMOS
        // =========================================

        private void btnCalculoInsumos_Click(
            object sender, EventArgs e)
        {
            using (var formulario = new FrmCalculoInsumos())
            {
                formulario.StartPosition =
                    FormStartPosition.CenterParent;

                formulario.ShowDialog(this);
            }
        }

        // =========================================
        // USUARIOS
        // =========================================

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (ClaseSesionUsuario.Rol != RolUsuario.Administrador)
            {
                MessageBox.Show(
                    "No tienes permisos para administrar usuarios.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            FrmUsuarios frm = new FrmUsuarios();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // CERRAR SESIÓN
        // =========================================

        private void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            ClaseSesionUsuario.Cerrarsesion();

            FrmLogin frm = new FrmLogin();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // CLIENTES
        // =========================================

        private void btnClientes_Click(object sender, EventArgs e)
        {
            if (ClaseSesionUsuario.Rol != RolUsuario.Administrador &&
                ClaseSesionUsuario.Rol != RolUsuario.Gestor &&
                ClaseSesionUsuario.Rol != RolUsuario.Consultor)
            {
                MessageBox.Show(
                    "No tienes permisos para acceder a Clientes.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            FrmClientes frm = new FrmClientes();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // INVENTARIO
        // =========================================

        private void btnInventario_Click(
            object? sender, EventArgs e)
        {
            FrmInventario frm = new FrmInventario();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // PEDIDOS
        // =========================================

        private void button1_Click(object sender, EventArgs e)
        {
            FrmPedidos frm = new FrmPedidos();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // BOTÓN EXISTENTE DE CÁLCULO DE INSUMOS
        // =========================================

        private void button1_Click_1(object sender, EventArgs e)
        {
            FrmCalculoInsumos frm = new FrmCalculoInsumos();
            frm.Show();
            this.Hide();
        }

        // =========================================
        // EVENTOS EXISTENTES DEL DISEÑADOR
        // =========================================

        private void panel2_Paint(
            object sender, PaintEventArgs e)
        {
        }

        private void pictureBox1_Click(
            object sender, EventArgs e)
        {
        }

        private void toolTip1_Popup(
            object sender, PopupEventArgs e)
        {
        }

        private void label1_Click(
            object sender, EventArgs e)
        {
        }
    }
}
