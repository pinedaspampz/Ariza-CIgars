using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Clases.Clases
{
    public class ClasePedidos
    {
        private readonly ClaseConexion conexion = new ClaseConexion();

        public DataTable ListarPedidos()
        {
            DataTable tabla = new DataTable();
            string query = @"
                select 
                    p.idPedido as [ID Pedido],
                    dp.idDetallePedido,
                    p.idCliente,
                    c.nombreCompleto as [Cliente],
                    dp.idVitola,
                    v.vitola as [Vitola],
                    dp.cantidad as [Cantidad],
                    p.fechaPedido as [Fecha],
                    u.nombreUsuario as [Registrado Por]
                from Pedidos p
                inner join Clientes c on p.idCliente = c.idCliente
                inner join Usuarios u on p.idUsuario = u.idUsuario
                inner join Detalle_Pedido dp on p.idPedido = dp.idPedido
                inner join Vitolas v on dp.idVitola = v.idVitola
                order by p.idPedido desc";

            using (SqlConnection conn = conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ListarClientesActivos()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter("select idCliente, nombreCompleto from Clientes where estado = 1", conn))
            {
                da.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ListarVitolasActivas()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter("select idVitola, vitola from Vitolas where estado = 1", conn))
            {
                da.Fill(tabla);
            }
            return tabla;
        }

        public void RegistrarPedido(int idCliente, int idUsuario, int idVitola, int cantidad)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string queryPedido = @"
                        insert into Pedidos (idCliente, idUsuario) 
                        values (@idCliente, @idUsuario);
                        select scope_identity();";

                    SqlCommand cmdPedido = new SqlCommand(queryPedido, conn, trans);
                    cmdPedido.Parameters.Add("@idCliente", SqlDbType.Int).Value = idCliente;
                    cmdPedido.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;

                    int idPedidoGenerado = Convert.ToInt32(cmdPedido.ExecuteScalar());

                    string queryDetalle = @"
                        insert into Detalle_Pedido (idPedido, idVitola, cantidad) 
                        values (@idPedido, @idVitola, @cantidad)";

                    SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conn, trans);
                    cmdDetalle.Parameters.Add("@idPedido", SqlDbType.Int).Value = idPedidoGenerado;
                    cmdDetalle.Parameters.Add("@idVitola", SqlDbType.Int).Value = idVitola;
                    cmdDetalle.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
                    cmdDetalle.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public void ActualizarPedido(int idPedido, int idDetallePedido, int idCliente, int idVitola, int cantidad)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string queryPedido = "update Pedidos set idCliente = @idCliente where idPedido = @idPedido";
                    SqlCommand cmdPedido = new SqlCommand(queryPedido, conn, trans);
                    cmdPedido.Parameters.Add("@idCliente", SqlDbType.Int).Value = idCliente;
                    cmdPedido.Parameters.Add("@idPedido", SqlDbType.Int).Value = idPedido;
                    cmdPedido.ExecuteNonQuery();

                    string queryDetalle = "update Detalle_Pedido set idVitola = @idVitola, cantidad = @cantidad where idDetallePedido = @idDetallePedido";
                    SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conn, trans);
                    cmdDetalle.Parameters.Add("@idVitola", SqlDbType.Int).Value = idVitola;
                    cmdDetalle.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
                    cmdDetalle.Parameters.Add("@idDetallePedido", SqlDbType.Int).Value = idDetallePedido;
                    cmdDetalle.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
    }
}