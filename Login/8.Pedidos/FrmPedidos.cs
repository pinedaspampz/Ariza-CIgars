using Ariza.MenuPrincipal;
using Clases.Clases;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ariza._8.Pedidos
{
    public partial class FrmPedidos : Form
    {
        private readonly ClasePedidos datos = new ClasePedidos();
        private readonly List<ItemDetallePedido> detalleActual = new List<ItemDetallePedido>();

        private int idPedidoSeleccionado = 0;
        private int idDetalleSeleccionado = 0;

        private decimal librasCapaActual = 0m;
        private decimal librasBandaActual = 0m;
        private decimal librasTripaActual = 0m;
        private decimal librasPicaduraActual = 0m;

        public FrmPedidos()
        {
            InitializeComponent();
            btnAgregarItem.Click -= btnAgregarItem_Click;
            btnAgregarItem.Click += btnAgregarItem_Click;

            btnEliminarItem.Click -= btnEliminarItem_Click;
            btnEliminarItem.Click += btnEliminarItem_Click;

            if (txtPrecioCapa != null)
            {
                txtPrecioCapa.TextChanged -= PrecioInsumo_TextChanged;
                txtPrecioCapa.TextChanged += PrecioInsumo_TextChanged;
            }
            if (txtPrecioBanda != null)
            {
                txtPrecioBanda.TextChanged -= PrecioInsumo_TextChanged;
                txtPrecioBanda.TextChanged += PrecioInsumo_TextChanged;
            }
            if (txtPrecioTripa != null)
            {
                txtPrecioTripa.TextChanged -= PrecioInsumo_TextChanged;
                txtPrecioTripa.TextChanged += PrecioInsumo_TextChanged;
            }
            if (txtPrecioPicadura != null)
            {
                txtPrecioPicadura.TextChanged -= PrecioInsumo_TextChanged;
                txtPrecioPicadura.TextChanged += PrecioInsumo_TextChanged;
            }
        }

        private void FrmPedidos_Load(object? sender, EventArgs e)
        {
            CargarCombos();
            CargarPedidos();
            LimpiarCampos();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnMenuPrincipal_Click(object? sender, EventArgs e)
        {
            FrmMenuPrincipal menu = new FrmMenuPrincipal();
            menu.Show();
            this.Hide();
        }

        private void CargarCombos()
        {
            DataTable dtClientes = datos.ListarClientesActivos();
            DataRow filaCliente = dtClientes.NewRow();
            filaCliente["idCliente"] = 0;
            filaCliente["nombreCompleto"] = "---Seleccione un Cliente---";
            dtClientes.Rows.InsertAt(filaCliente, 0);

            cmbCliente.DataSource = dtClientes;
            cmbCliente.DisplayMember = "nombreCompleto";
            cmbCliente.ValueMember = "idCliente";

            DataTable dtVitolas = datos.ListarVitolasActivas();
            DataRow filaVitola = dtVitolas.NewRow();
            filaVitola["idVitola"] = 0;
            filaVitola["vitola"] = "---Seleccione una Vitola---";
            dtVitolas.Rows.InsertAt(filaVitola, 0);

            cmbVitola.DataSource = dtVitolas;
            cmbVitola.DisplayMember = "vitola";
            cmbVitola.ValueMember = "idVitola";
        }

        private void CargarPedidos()
        {
            try
            {
                dgvPedidos.DataSource = datos.ListarPedidos();

                if (dgvPedidos.Columns["idDetallePedido"] != null) dgvPedidos.Columns["idDetallePedido"].Visible = false;
                if (dgvPedidos.Columns["idCliente"] != null) dgvPedidos.Columns["idCliente"].Visible = false;
                if (dgvPedidos.Columns["idVitola"] != null) dgvPedidos.Columns["idVitola"].Visible = false;

                dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPedidos.ReadOnly = true;
                dgvPedidos.AllowUserToAddRows = false;
                dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pedidos: " + ex.Message);
            }
        }

        private void RefrescarDetalleActual()
        {
            if (dgvDetalleActual == null) return;

            dgvDetalleActual.DataSource = null;
            dgvDetalleActual.DataSource = detalleActual
                .Select(x => new
                {
                    x.IdVitola,
                    Vitola = x.NombreVitola,
                    Cantidad = x.Cantidad
                })
                .ToList();

            if (dgvDetalleActual.Columns["IdVitola"] != null)
            {
                dgvDetalleActual.Columns["IdVitola"].Visible = false;
            }

            dgvDetalleActual.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleActual.ReadOnly = true;
            dgvDetalleActual.AllowUserToAddRows = false;
            dgvDetalleActual.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnAgregarItem_Click(object? sender, EventArgs e)
        {
            int idVitola = cmbVitola.SelectedValue != null &&
                           int.TryParse(cmbVitola.SelectedValue.ToString(), out int vId)
                ? vId
                : 0;

            int cantidad = Convert.ToInt32(nUDCantidadpuros.Value);

            if (idVitola <= 0)
            {
                MessageBox.Show("Selecciona una vitola válida.");
                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.");
                return;
            }

            if (idPedidoSeleccionado > 0)
            {
                idPedidoSeleccionado = 0;
                idDetalleSeleccionado = 0;
                dgvPedidos.ClearSelection();
                dgvPedidos.CurrentCell = null;

                if (dgvResumenInsumos != null)
                    dgvResumenInsumos.DataSource = null;

                LimpiarEtiquetasInsumos();
                btnRegistrar.Enabled = true;
            }

            ItemDetallePedido? existente = detalleActual.FirstOrDefault(x => x.IdVitola == idVitola);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                detalleActual.Add(new ItemDetallePedido
                {
                    IdVitola = idVitola,
                    NombreVitola = cmbVitola.Text,
                    Cantidad = cantidad
                });
            }

            RefrescarDetalleActual();

            if (cmbVitola.Items.Count > 0) cmbVitola.SelectedIndex = 0;
            nUDCantidadpuros.Value = 1;
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            int idCliente = cmbCliente.SelectedValue != null &&
                            int.TryParse(cmbCliente.SelectedValue.ToString(), out int cId)
                ? cId
                : 0;

            if (idCliente <= 0)
            {
                MessageBox.Show("Selecciona un cliente.");
                return;
            }

            if (detalleActual.Count == 0)
            {
                MessageBox.Show("Agrega al menos una vitola al pedido antes de guardar.");
                return;
            }

            try
            {
                int idUsuario = ClaseSesionUsuario.idUsuario;
                int idPedidoCreado = datos.RegistrarPedidoConDetalles(
                    idCliente,
                    idUsuario,
                    detalleActual);

                MessageBox.Show($"Pedido #{idPedidoCreado} registrado correctamente.");

                CargarPedidos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void dgvPedidos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPedidos.Rows[e.RowIndex];

                if (dgvPedidos.Columns.Contains("ID Pedido") &&
                    fila.Cells["ID Pedido"].Value != null &&
                    fila.Cells["ID Pedido"].Value != DBNull.Value)
                {
                    idPedidoSeleccionado = Convert.ToInt32(fila.Cells["ID Pedido"].Value);
                }
                else if (dgvPedidos.Columns.Contains("idPedido") &&
                         fila.Cells["idPedido"].Value != null &&
                         fila.Cells["idPedido"].Value != DBNull.Value)
                {
                    idPedidoSeleccionado = Convert.ToInt32(fila.Cells["idPedido"].Value);
                }

                if (dgvPedidos.Columns.Contains("idDetallePedido") &&
                    fila.Cells["idDetallePedido"].Value != null &&
                    fila.Cells["idDetallePedido"].Value != DBNull.Value)
                {
                    idDetalleSeleccionado = Convert.ToInt32(fila.Cells["idDetallePedido"].Value);
                }

                if (dgvPedidos.Columns.Contains("idCliente") &&
                    fila.Cells["idCliente"].Value != null &&
                    fila.Cells["idCliente"].Value != DBNull.Value)
                {
                    cmbCliente.SelectedValue = Convert.ToInt32(fila.Cells["idCliente"].Value);
                }

                if (dgvPedidos.Columns.Contains("idVitola") &&
                    fila.Cells["idVitola"].Value != null &&
                    fila.Cells["idVitola"].Value != DBNull.Value)
                {
                    cmbVitola.SelectedValue = Convert.ToInt32(fila.Cells["idVitola"].Value);
                }

                if (dgvPedidos.Columns.Contains("Cantidad") &&
                    fila.Cells["Cantidad"].Value != null &&
                    fila.Cells["Cantidad"].Value != DBNull.Value)
                {
                    nUDCantidadpuros.Value = Convert.ToDecimal(fila.Cells["Cantidad"].Value);
                }

                btnRegistrar.Enabled = false;

                if (idPedidoSeleccionado > 0)
                {
                    MostrarResumenInsumos(idPedidoSeleccionado);
                }
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            idPedidoSeleccionado = 0;
            idDetalleSeleccionado = 0;

            detalleActual.Clear();
            RefrescarDetalleActual();

            if (dgvPedidos != null)
            {
                dgvPedidos.ClearSelection();
                dgvPedidos.CurrentCell = null;
            }

            if (dgvResumenInsumos != null)
            {
                dgvResumenInsumos.DataSource = null;
            }

            LimpiarEtiquetasInsumos();

            if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = 0;
            if (cmbVitola.Items.Count > 0) cmbVitola.SelectedIndex = 0;
            nUDCantidadpuros.Value = 1;
            btnRegistrar.Enabled = true;
        }

        private void MostrarResumenInsumos(int idPedido)
        {
            try
            {
                DataTable dtDetalle = datos.ObtenerDetallePedido(idPedido);
                dgvResumenInsumos.DataSource = null;
                dgvResumenInsumos.DataSource = dtDetalle;

                if (dgvResumenInsumos.Columns["idDetallePedido"] != null)
                    dgvResumenInsumos.Columns["idDetallePedido"].Visible = false;

                if (dgvResumenInsumos.Columns["idVitola"] != null)
                    dgvResumenInsumos.Columns["idVitola"].Visible = false;

                dgvResumenInsumos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvResumenInsumos.ReadOnly = true;
                dgvResumenInsumos.AllowUserToAddRows = false;

                DataTable dtResumen = datos.ObtenerResumenInsumosPedido(idPedido);
                if (dtResumen.Rows.Count > 0)
                {
                    DataRow fila = dtResumen.Rows[0];
                    librasCapaActual = Convert.ToDecimal(fila["Capa (lb)"]);
                    librasBandaActual = Convert.ToDecimal(fila["Banda (lb)"]);
                    librasTripaActual = Convert.ToDecimal(fila["Tripa (lb)"]);
                    librasPicaduraActual = Convert.ToDecimal(fila["Picadura (lb)"]);

                    lblTotalCapa.Text = $"Capa: {librasCapaActual:N3} lb";
                    lblTotalBanda.Text = $"Banda: {librasBandaActual:N3} lb";
                    lblTotalTripa.Text = $"Tripa: {librasTripaActual:N3} lb";
                    lblTotalPicadura.Text = $"Picadura: {librasPicaduraActual:N3} lb";

                    RecalcularCostoProduccion();
                }
                else
                {
                    LimpiarEtiquetasInsumos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el detalle e insumos del pedido: " + ex.Message);
            }
        }

        private void LimpiarEtiquetasInsumos()
        {
            librasCapaActual = 0m;
            librasBandaActual = 0m;
            librasTripaActual = 0m;
            librasPicaduraActual = 0m;

            lblTotalCapa.Text = "Capa: 0.000 lb";
            lblTotalBanda.Text = "Banda: 0.000 lb";
            lblTotalTripa.Text = "Tripa: 0.000 lb";
            lblTotalPicadura.Text = "Picadura: 0.000 lb";

            if (txtPrecioCapa != null) txtPrecioCapa.Clear();
            if (txtPrecioBanda != null) txtPrecioBanda.Clear();
            if (txtPrecioTripa != null) txtPrecioTripa.Clear();
            if (txtPrecioPicadura != null) txtPrecioPicadura.Clear();

            if (lblCostoProduccion != null)
            {
                lblCostoProduccion.Text = "Costo estimado: 0.00";
            }
        }

        private decimal LeerPrecio(TextBox? txt)
        {
            if (txt == null || string.IsNullOrWhiteSpace(txt.Text))
                return 0m;

            string texto = txt.Text.Trim().Replace(',', '.');
            return decimal.TryParse(
                texto,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal valor) && valor >= 0m
                ? valor
                : 0m;
        }

        private void RecalcularCostoProduccion()
        {
            decimal precioCapa = LeerPrecio(txtPrecioCapa);
            decimal precioBanda = LeerPrecio(txtPrecioBanda);
            decimal precioTripa = LeerPrecio(txtPrecioTripa);
            decimal precioPicadura = LeerPrecio(txtPrecioPicadura);

            decimal costoTotal =
                (librasCapaActual * precioCapa) +
                (librasBandaActual * precioBanda) +
                (librasTripaActual * precioTripa) +
                (librasPicaduraActual * precioPicadura);

            if (lblCostoProduccion != null)
            {
                lblCostoProduccion.Text = $"Costo estimado: {costoTotal:N2}";
            }
        }

        private void PrecioInsumo_TextChanged(object? sender, EventArgs e)
        {
            RecalcularCostoProduccion();
        }

        private void btnEliminarItem_Click(object? sender, EventArgs e)
        {
            if (idPedidoSeleccionado > 0)
            {
                MessageBox.Show("Estás consultando un pedido ya registrado. Pulsa 'Limpiar Campos' para armar un pedido nuevo.");
                return;
            }

            if (dgvDetalleActual == null || dgvDetalleActual.CurrentRow == null || dgvDetalleActual.CurrentRow.Index < 0)
            {
                MessageBox.Show("Selecciona una vitola en el detalle actual para eliminar.");
                return;
            }

            object? valorId = dgvDetalleActual.CurrentRow.Cells["IdVitola"]?.Value;
            if (valorId == null || !int.TryParse(valorId.ToString(), out int idVitola))
            {
                MessageBox.Show("No se pudo identificar el ítem seleccionado.");
                return;
            }

            ItemDetallePedido? itemAEliminar = detalleActual.FirstOrDefault(x => x.IdVitola == idVitola);
            if (itemAEliminar == null)
            {
                MessageBox.Show("El ítem seleccionado ya no existe en el detalle.");
                return;
            }

            detalleActual.Remove(itemAEliminar);
            RefrescarDetalleActual();

            if (dgvDetalleActual.Rows.Count == 0)
            {
                dgvDetalleActual.CurrentCell = null;
            }
        }
    }
}