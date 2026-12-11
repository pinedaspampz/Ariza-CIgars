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
        private int idPedidoSeleccionado = 0;
        private int idDetalleSeleccionado = 0;

        public FrmPedidos()
        {
            InitializeComponent();
        }

        private void FrmPedidos_Load(object? sender, EventArgs e)
        {
            CargarCombos();
            CargarPedidos();
            LimpiarCampos();
        }

        private void btnMenuPrincipal_Click(object? sender, EventArgs e)
        {
            FrmMenuPrincipal menu = new FrmMenuPrincipal();
            menu.Show();
            this.Hide();
        }

        private void dgvPedidos_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPedidos.Rows[e.RowIndex];

                idPedidoSeleccionado = Convert.ToInt32(fila.Cells["ID Pedido"].Value);
                idDetalleSeleccionado = Convert.ToInt32(fila.Cells["idDetallePedido"].Value);

                cmbCliente.SelectedValue = Convert.ToInt32(fila.Cells["idCliente"].Value);
                cmbVitola.SelectedValue = Convert.ToInt32(fila.Cells["idVitola"].Value);
                nUDCantidadpuros.Value = Convert.ToDecimal(fila.Cells["Cantidad"].Value);

                btnRegistrar.Enabled = false;
                btnActualizar.Enabled = true;
            }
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

            
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new string[] { "Pendiente", "En Proceso", "Completado", "Cancelado" });
            cmbEstado.SelectedIndex = 0;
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

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbVitola.SelectedValue == null || nUDCantidadpuros.Value <= 0)
            {
                MessageBox.Show("Selecciona un cliente, una vitola y una cantidad mayor a 0.");
                return;
            }

            try
            {
                int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                int idVitola = Convert.ToInt32(cmbVitola.SelectedValue);
                int cantidad = Convert.ToInt32(nUDCantidadpuros.Value);
                int idUsuario = ClaseSesionUsuario.idUsuario;

                datos.RegistrarPedido(idCliente, idUsuario, idVitola, cantidad);
                MessageBox.Show("Pedido registrado correctamente.");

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

                idPedidoSeleccionado = Convert.ToInt32(fila.Cells["ID Pedido"].Value);
                idDetalleSeleccionado = Convert.ToInt32(fila.Cells["idDetallePedido"].Value);

                cmbCliente.SelectedValue = Convert.ToInt32(fila.Cells["idCliente"].Value);
                cmbVitola.SelectedValue = Convert.ToInt32(fila.Cells["idVitola"].Value);
                nUDCantidadpuros.Value = Convert.ToDecimal(fila.Cells["Cantidad"].Value);

                btnRegistrar.Enabled = false;
                btnActualizar.Enabled = true;
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (idPedidoSeleccionado == 0) return;

            try
            {
                int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                int idVitola = Convert.ToInt32(cmbVitola.SelectedValue);
                int cantidad = Convert.ToInt32(nUDCantidadpuros.Value);

                datos.ActualizarPedido(idPedidoSeleccionado, idDetalleSeleccionado, idCliente, idVitola, cantidad);
                MessageBox.Show("Pedido actualizado correctamente.");

                CargarPedidos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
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
            if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = 0;
            if (cmbVitola.Items.Count > 0) cmbVitola.SelectedIndex = 0;
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
            nUDCantidadpuros.Value = 0;

            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = false;
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}