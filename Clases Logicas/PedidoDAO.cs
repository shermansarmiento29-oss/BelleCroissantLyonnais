using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Clases_Logicas
{
    public class PedidoDAO : Conexion
    {
        public List<Pedido> ObtenerPedidosPorUsuario(int idUsuario)
        {
            List<Pedido> lista = new List<Pedido>();

            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"SELECT p.IdPedido, p.FechaPedido, p.Total, e.NombreEstado
                                    FROM Pedidos p
                                    JOIN EstadosPedido e ON p.IdEstado = e.IdEstado
                                    WHERE p.IdUsuario = @IdUsuario
                                    ORDER BY p.FechaPedido DESC";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@IdUsuario", idUsuario);
                SqlDataReader reader = comando.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Pedido
                    {
                        IdPedido = (int)reader["IdPedido"],
                        FechaPedido = (System.DateTime)reader["FechaPedido"],
                        Total = (decimal)reader["Total"],
                        NombreEstado = reader["NombreEstado"].ToString()
                    });
                }
                return lista;
            }
        }
    }
}