
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Clases.Clases
{
    public class ClaseVitolas
    {
        private readonly ClaseConexion conexion = new ClaseConexion();

        public DataTable ObtenerVitolas(string buscar = "")
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string sql = @"
                    SELECT
                        idVitola AS [ID],
                        vitola AS [Vitola],
                        capa AS [Capa],
                        banda AS [Banda],
                        tripa AS [Tripa],
                        picadura AS [Picadura],
                        CASE WHEN estado = 1
                            THEN 'Activo'
                            ELSE 'Inactivo'
                        END AS [Estado]
                    FROM Vitolas
                    WHERE vitola LIKE @buscar
                    ORDER BY idVitola DESC";

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(sql, con))
                {
                    adaptador.SelectCommand.Parameters.Add(
                        "@buscar", SqlDbType.VarChar, 100
                    ).Value = "%" + buscar + "%";

                    adaptador.Fill(tabla);
                }
            }

            return tabla;
        }

        private void AgregarParametros(
            SqlCommand cmd,
            string vitola,
            decimal capa,
            decimal banda,
            decimal tripa,
            decimal picadura)
        {
            cmd.Parameters.Add("@vitola", SqlDbType.VarChar, 30)
                .Value = vitola;

            AgregarDecimal(cmd, "@capa", capa);
            AgregarDecimal(cmd, "@banda", banda);
            AgregarDecimal(cmd, "@tripa", tripa);
            AgregarDecimal(cmd, "@picadura", picadura);
        }

        private void AgregarDecimal(
            SqlCommand cmd, string nombre, decimal valor)
        {
            SqlParameter parametro =
                cmd.Parameters.Add(nombre, SqlDbType.Decimal);

            parametro.Precision = 6;
            parametro.Scale = 2;
            parametro.Value = valor;
        }

        public void RegistrarVitola(
            string vitola,
            decimal capa,
            decimal banda,
            decimal tripa,
            decimal picadura)
        {
            string sql = @"
                INSERT INTO Vitolas
                    (vitola, capa, banda, tripa, picadura, estado)
                VALUES
                    (@vitola, @capa, @banda, @tripa, @picadura, 1)";

            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AgregarParametros(
                    cmd, vitola, capa, banda, tripa, picadura);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarVitola(
            int idVitola,
            string vitola,
            decimal capa,
            decimal banda,
            decimal tripa,
            decimal picadura)
        {
            string sql = @"
                UPDATE Vitolas
                SET vitola = @vitola,
                    capa = @capa,
                    banda = @banda,
                    tripa = @tripa,
                    picadura = @picadura
                WHERE idVitola = @id";

            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AgregarParametros(
                    cmd, vitola, capa, banda, tripa, picadura);

                cmd.Parameters.Add("@id", SqlDbType.Int)
                    .Value = idVitola;

                con.Open();

                if (cmd.ExecuteNonQuery() == 0)
                    throw new Exception(
                        "No se encontró la vitola seleccionada.");
            }
        }

        public void DesactivarVitola(int idVitola)
        {
            string sql = @"
                UPDATE Vitolas
                SET estado = 0
                WHERE idVitola = @id AND estado = 1";

            using (SqlConnection con = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int)
                    .Value = idVitola;

                con.Open();

                if (cmd.ExecuteNonQuery() == 0)
                    throw new Exception(
                        "La vitola no existe o ya está inactiva.");
            }
        }
    }
}
