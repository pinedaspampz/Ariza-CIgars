using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Clases.Clases
{
    public class ItemDetallePedido
    {
        public int IdVitola { get; set; }
        public string NombreVitola { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class ClasePedidos
    {
        private readonly ClaseConexion conexion = new ClaseConexion();

        public DataTable ListarClientesActivos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT idCliente, nombreCompleto
                  FROM Clientes
                  WHERE estado = 1
                  ORDER BY nombreCompleto", con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarVitolasActivas()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT idVitola, vitola
                  FROM Vitolas
                  WHERE estado = 1
                  ORDER BY vitola", con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarPedidos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT
                    p.idPedido AS [ID Pedido],
                    p.fechaPedido AS [Fecha],
                    p.idCliente,
                    c.nombreCompleto AS [Cliente],
                    u.nombreUsuario AS [Usuario],
                    COUNT(dp.idDetallePedido) AS [Total Ítems],
                    SUM(dp.cantidad) AS [Total Unidades]
                  FROM Pedidos p
                  INNER JOIN Clientes c ON p.idCliente = c.idCliente
                  INNER JOIN Usuarios u ON p.idUsuario = u.idUsuario
                  LEFT JOIN Detalle_Pedido dp ON p.idPedido = dp.idPedido
                  GROUP BY p.idPedido, p.fechaPedido, p.idCliente, c.nombreCompleto, u.nombreUsuario
                  ORDER BY p.idPedido DESC", con))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ObtenerDetallePedido(int idPedido)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT
                    dp.idDetallePedido,
                    dp.idVitola,
                    v.vitola AS [Vitola],
                    dp.cantidad AS [Cantidad]
                  FROM Detalle_Pedido dp
                  INNER JOIN Vitolas v ON dp.idVitola = v.idVitola
                  WHERE dp.idPedido = @idPedido", con))
            {
                cmd.Parameters.Add("@idPedido", SqlDbType.Int).Value = idPedido;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int RegistrarPedidoConDetalles(
            int idCliente,
            int idUsuario,
            List<ItemDetallePedido> detalles)
        {
            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos una vitola al pedido.");

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        string sqlPedido = @"
                            INSERT INTO Pedidos (idCliente, idUsuario, fechaPedido)
                            VALUES (@idCliente, @idUsuario, GETDATE());
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int nuevoIdPedido;
                        using (SqlCommand cmdPedido = new SqlCommand(sqlPedido, con, tx))
                        {
                            cmdPedido.Parameters.Add("@idCliente", SqlDbType.Int).Value = idCliente;
                            cmdPedido.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
                            nuevoIdPedido = Convert.ToInt32(cmdPedido.ExecuteScalar());
                        }

                        string sqlDetalle = @"
                            INSERT INTO Detalle_Pedido (idPedido, idVitola, cantidad)
                            VALUES (@idPedido, @idVitola, @cantidad);";

                        foreach (var item in detalles)
                        {
                            using (SqlCommand cmdDetalle = new SqlCommand(sqlDetalle, con, tx))
                            {
                                cmdDetalle.Parameters.Add("@idPedido", SqlDbType.Int).Value = nuevoIdPedido;
                                cmdDetalle.Parameters.Add("@idVitola", SqlDbType.Int).Value = item.IdVitola;
                                cmdDetalle.Parameters.Add("@cantidad", SqlDbType.Int).Value = item.Cantidad;
                                cmdDetalle.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return nuevoIdPedido;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        public DataTable ObtenerResumenInsumosPedido(int idPedido)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT
            CAST(ISNULL(SUM(dp.cantidad * (v.capa / 1000.0)), 0) AS DECIMAL(18, 4)) AS [Capa (lb)],
            CAST(ISNULL(SUM(dp.cantidad * (v.banda / 1000.0)), 0) AS DECIMAL(18, 4)) AS [Banda (lb)],
            CAST(ISNULL(SUM(dp.cantidad * (v.tripa / 1000.0)), 0) AS DECIMAL(18, 4)) AS [Tripa (lb)],
            CAST(ISNULL(SUM(dp.cantidad * (v.picadura / 1000.0)), 0) AS DECIMAL(18, 4)) AS [Picadura (lb)]
          FROM Detalle_Pedido dp
          INNER JOIN Vitolas v ON dp.idVitola = v.idVitola
          WHERE dp.idPedido = @idPedido", con))
            {
                cmd.Parameters.Add("@idPedido", SqlDbType.Int).Value = idPedido;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
  
    }
}