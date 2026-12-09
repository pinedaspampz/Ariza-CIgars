
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clases.Clases;
using Ariza.MenuPrincipal;

namespace Ariza.Vitolas
{
    public class FrmVitolas : Form
    {
        private readonly ClaseVitolas datos = new ClaseVitolas();

        private TextBox txtVitola = new TextBox();
        private TextBox txtBuscar = new TextBox();

        private NumericUpDown numCapa = CrearNumero();
        private NumericUpDown numBanda = CrearNumero();
        private NumericUpDown numTripa = CrearNumero();
        private NumericUpDown numPicadura = CrearNumero();

        private DataGridView dgvVitolas = new DataGridView();

        private Button btnGuardar = new Button();
        private Button btnActualizar = new Button();
        private Button btnDesactivar = new Button();
        private Button btnLimpiar = new Button();

        private int idSeleccionado = 0;
        private bool seleccionActiva = false;

        private bool PuedeEditar =>
            ClaseSesionUsuario.Rol == RolUsuario.Administrador ||
            ClaseSesionUsuario.Rol == RolUsuario.Gestor;

        private bool EsAdministrador =>
            ClaseSesionUsuario.Rol == RolUsuario.Administrador;

        public FrmVitolas()
        {
            Text = "ARIZA - Gestión de Vitolas";
            ClientSize = new Size(980, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 241);
            Font = new Font("Segoe UI", 10);
            AutoScroll = true;

            CrearInterfaz();

            Load += (s, e) =>
            {
                if (ClaseSesionUsuario.Rol != RolUsuario.Administrador &&
                    ClaseSesionUsuario.Rol != RolUsuario.Gestor &&
                    ClaseSesionUsuario.Rol != RolUsuario.Consultor)
                {
                    MessageBox.Show(
                        "No tienes permisos para acceder a Vitolas.");
                    Close();
                    return;
                }

                CargarVitolas();
            };
        }

        private static NumericUpDown CrearNumero()
        {
            return new NumericUpDown
            {
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 9999.99M,
                Increment = 0.01M,
                ThousandsSeparator = true
            };
        }

        private void CrearInterfaz()
        {
            Color beige = Color.FromArgb(234, 220, 185);

            // ENCABEZADO
            Panel encabezado = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = beige
            };

            PictureBox logo = new PictureBox
            {
                Image = Ariza.Properties.Resources.arizat,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(25, 8),
                Size = new Size(85, 94)
            };

            Label lblAriza = new Label
            {
                Text = "ARIZA",
                Font = new Font("Segoe UI", 34, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(280, 10),
                Size = new Size(400, 85)
            };

            Button btnMenu = new Button
            {
                Text = "Menú Principal",
                Location = new Point(800, 35),
                Size = new Size(155, 38)
            };

            btnMenu.Click += (s, e) =>
            {
                FrmMenuPrincipal menu = new FrmMenuPrincipal();
                menu.Show();
                Hide();
            };

            encabezado.Controls.Add(logo);
            encabezado.Controls.Add(lblAriza);
            encabezado.Controls.Add(btnMenu);
            Controls.Add(encabezado);

            Label titulo = new Label
            {
                Text = "GESTIÓN DE VITOLAS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 125),
                AutoSize = true
            };

            Controls.Add(titulo);

            // CAMPOS
            txtVitola.MaxLength = 30;

            AgregarCampo("Vitola:", txtVitola, 30, 175, 260);
            AgregarCampo("Capa:", numCapa, 350, 175, 230);
            AgregarCampo("Banda:", numBanda, 630, 175, 230);
            AgregarCampo("Tripa:", numTripa, 30, 245, 260);
            AgregarCampo("Picadura:", numPicadura, 350, 245, 230);

            Label ayuda = new Label
            {
                Text = "Selecciona una fila para actualizar o desactivar.",
                Location = new Point(630, 266),
                Size = new Size(290, 45),
                ForeColor = Color.DimGray
            };

            Controls.Add(ayuda);

            // BOTONES
            ConfigurarBoton(
                btnGuardar, "Guardar", 30, beige);

            ConfigurarBoton(
                btnActualizar, "Actualizar", 210, beige);

            ConfigurarBoton(
                btnDesactivar, "Desactivar", 390, beige);

            ConfigurarBoton(
                btnLimpiar, "Limpiar", 570, Color.Gainsboro);

            btnGuardar.Click += (s, e) => GuardarVitola();
            btnActualizar.Click += (s, e) => ActualizarVitola();
            btnDesactivar.Click += (s, e) => DesactivarVitola();
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            // BÚSQUEDA
            Label lblBuscar = new Label
            {
                Text = "Buscar vitola:",
                Location = new Point(30, 395),
                AutoSize = true
            };

            txtBuscar.Location = new Point(150, 392);
            txtBuscar.Size = new Size(360, 30);

            txtBuscar.TextChanged += (s, e) => CargarVitolas();

            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);

            // TABLA
            dgvVitolas.Location = new Point(30, 440);
            dgvVitolas.Size = new Size(920, 235);
            dgvVitolas.BackgroundColor = Color.White;
            dgvVitolas.ReadOnly = true;
            dgvVitolas.AllowUserToAddRows = false;
            dgvVitolas.AllowUserToDeleteRows = false;
            dgvVitolas.MultiSelect = false;
            dgvVitolas.RowHeadersVisible = false;
            dgvVitolas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVitolas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvVitolas.CellClick += DgvVitolas_CellClick;

            Controls.Add(dgvVitolas);

            ActualizarBotones();
        }

        private void AgregarCampo(
            string titulo, Control control,
            int x, int y, int ancho)
        {
            Label etiqueta = new Label
            {
                Text = titulo,
                Location = new Point(x, y),
                AutoSize = true
            };

            control.Location = new Point(x, y + 25);
            control.Size = new Size(ancho, 30);

            Controls.Add(etiqueta);
            Controls.Add(control);
        }

        private void ConfigurarBoton(
            Button boton, string texto, int x, Color color)
        {
            boton.Text = texto;
            boton.Location = new Point(x, 335);
            boton.Size = new Size(160, 40);
            boton.BackColor = color;
            boton.UseVisualStyleBackColor = false;

            Controls.Add(boton);
        }

        private void ActualizarBotones()
        {
            btnGuardar.Enabled = PuedeEditar;
            btnActualizar.Enabled =
                PuedeEditar && idSeleccionado > 0;

            btnDesactivar.Enabled =
                EsAdministrador &&
                idSeleccionado > 0 &&
                seleccionActiva;

            txtVitola.ReadOnly = !PuedeEditar;
            numCapa.Enabled = PuedeEditar;
            numBanda.Enabled = PuedeEditar;
            numTripa.Enabled = PuedeEditar;
            numPicadura.Enabled = PuedeEditar;
        }

        private void CargarVitolas()
        {
            try
            {
                dgvVitolas.DataSource =
                    datos.ObtenerVitolas(txtBuscar.Text.Trim());

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar vitolas: " + ex.Message);
            }
        }

        private void DgvVitolas_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvVitolas.Rows[e.RowIndex];

            if (fila.IsNewRow) return;

            idSeleccionado =
                Convert.ToInt32(fila.Cells["ID"].Value);

            txtVitola.Text =
                Convert.ToString(fila.Cells["Vitola"].Value);

            numCapa.Value = LeerDecimal(fila, "Capa");
            numBanda.Value = LeerDecimal(fila, "Banda");
            numTripa.Value = LeerDecimal(fila, "Tripa");
            numPicadura.Value = LeerDecimal(fila, "Picadura");

            seleccionActiva =
                Convert.ToString(fila.Cells["Estado"].Value)
                == "Activo";

            ActualizarBotones();
        }

        private decimal LeerDecimal(
            DataGridViewRow fila, string columna)
        {
            object valor = fila.Cells[columna].Value;

            if (valor == null || valor == DBNull.Value)
                return 0;

            return Convert.ToDecimal(valor);
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtVitola.Text))
            {
                MessageBox.Show("Debes escribir el nombre de la vitola.");
                txtVitola.Focus();
                return false;
            }

            if (txtVitola.Text.Trim().Length > 30)
            {
                MessageBox.Show(
                    "La vitola no puede superar 30 caracteres.");
                return false;
            }

            return true;
        }

        private void GuardarVitola()
        {
            if (!PuedeEditar)
            {
                MessageBox.Show("No tienes permisos para registrar.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                datos.RegistrarVitola(
                    txtVitola.Text.Trim(),
                    numCapa.Value,
                    numBanda.Value,
                    numTripa.Value,
                    numPicadura.Value);

                CargarVitolas();

                MessageBox.Show(
                    "Vitola registrada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar: " + ex.Message);
            }
        }

        private void ActualizarVitola()
        {
            if (!PuedeEditar)
            {
                MessageBox.Show("No tienes permisos para actualizar.");
                return;
            }

            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona una vitola de la tabla.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                datos.ActualizarVitola(
                    idSeleccionado,
                    txtVitola.Text.Trim(),
                    numCapa.Value,
                    numBanda.Value,
                    numTripa.Value,
                    numPicadura.Value);

                CargarVitolas();

                MessageBox.Show(
                    "Vitola actualizada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar: " + ex.Message);
            }
        }

        private void DesactivarVitola()
        {
            if (!EsAdministrador)
            {
                MessageBox.Show(
                    "Solo el administrador puede desactivar vitolas.");
                return;
            }

            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona una vitola.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Deseas desactivar esta vitola?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                datos.DesactivarVitola(idSeleccionado);
                CargarVitolas();

                MessageBox.Show(
                    "Vitola desactivada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al desactivar: " + ex.Message);
            }
        }

        private void InitializeComponent()
        {

        }

        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            seleccionActiva = false;

            txtVitola.Clear();
            numCapa.Value = 0;
            numBanda.Value = 0;
            numTripa.Value = 0;
            numPicadura.Value = 0;

            dgvVitolas.ClearSelection();
            dgvVitolas.CurrentCell = null;

            ActualizarBotones();
        }
    }
}
