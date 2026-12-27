using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Clases_Logicas
{
    public class UsuarioDAO : Conexion
    {

        public string CalcularHash(string textoPlano)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(textoPlano));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public bool Login(string correo, string contrasena)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE correo=@Correo AND contraseña=@Contrasena";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Correo", correo);
                comando.Parameters.AddWithValue("@Contrasena", CalcularHash(contrasena));
                int cantidad = (int)comando.ExecuteScalar();
                return cantidad > 0;
            }
        }

      
        public bool ExisteCorreo(string correo)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE correo=@Correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Correo", correo);
                int cantidad = (int)comando.ExecuteScalar();
                return cantidad > 0;
            }
        }

        public bool InsertarUser(Usuario user)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"INSERT INTO Usuarios (nombre, apellido, correo, [contraseña], suscripcion)
                            VALUES (@nombre, @apellido, @correo, @contrasena, @suscripcion)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@nombre", user.Nombre);
                comando.Parameters.AddWithValue("@apellido", user.Apellido);
                comando.Parameters.AddWithValue("@correo", user.Correo);
                comando.Parameters.AddWithValue("@contrasena", CalcularHash(user.Contraseña));
                comando.Parameters.AddWithValue("@suscripcion", user.Suscripcion);
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        public bool EmailExiste(string email)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE correo = @Email";
                SqlCommand cmd = new SqlCommand(consulta, conexion);
                cmd.Parameters.AddWithValue("@Email", email);
                int cantidad = (int)cmd.ExecuteScalar();
                return cantidad > 0;
            }
        }

        public bool InsertarPreguntaSeguridad(string correo, int idPregunta, string respuesta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"INSERT INTO UsuarioPregunta (IdUsuario, IdPregunta, Respuesta)
                            SELECT idUsuario, @IdPregunta, @Respuesta
                            FROM Usuarios WHERE correo = @Correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@IdPregunta", idPregunta);
                comando.Parameters.AddWithValue("@Respuesta", CalcularHash(respuesta));
                comando.Parameters.AddWithValue("@Correo", correo);
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        public List<PreguntaSeguridad> ObtenerPreguntasCatalogo()
        {
            List<PreguntaSeguridad> lista = new List<PreguntaSeguridad>();

            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "SELECT IdPregunta, Pregunta FROM PreguntasSeguridad";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader reader = comando.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new PreguntaSeguridad
                    {
                        IdPregunta = (int)reader["IdPregunta"],
                        Pregunta = reader["Pregunta"].ToString()
                    });
                }

                return lista;
            }
        }
        public Usuario ObtenerUsuarioPorCorreo(string correo)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "SELECT * FROM Usuarios WHERE correo=@Correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Correo", correo);
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                   // MessageBox.Show("idUsuario en la BD es: " + reader["idUsuario"].ToString());
                    return new Usuario
                    {
                        IdUsuario = (int)reader["idUsuario"],
                        Nombre = reader["nombre"].ToString(),
                        Apellido = reader["apellido"].ToString(),
                        Correo = reader["correo"].ToString(),
                        Telefono = reader["telefono"] == DBNull.Value ? "" : reader["telefono"].ToString(),
                        Imagen = reader["imagen"] == DBNull.Value ? "" : reader["imagen"].ToString(),
                        Suscripcion = (bool)reader["suscripcion"],
                        IdMetodoEntrega = reader["IdMetodoEntrega"] == DBNull.Value ? 0 : (int)reader["IdMetodoEntrega"]
                    };
                }
                return null;
            }
        }

        public bool ActualizarPerfil(Usuario user)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"UPDATE Usuarios SET
                            nombre=@nombre, apellido=@apellido, telefono=@telefono,
                            imagen=@imagen, suscripcion=@suscripcion, IdMetodoEntrega=@IdMetodoEntrega
                            WHERE correo=@correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@nombre", user.Nombre);
                comando.Parameters.AddWithValue("@apellido", user.Apellido);
                comando.Parameters.AddWithValue("@telefono", string.IsNullOrEmpty(user.Telefono) ? (object)DBNull.Value : user.Telefono);
                comando.Parameters.AddWithValue("@imagen", string.IsNullOrEmpty(user.Imagen) ? (object)DBNull.Value : user.Imagen);
                comando.Parameters.AddWithValue("@suscripcion", user.Suscripcion);
                comando.Parameters.AddWithValue("@IdMetodoEntrega", user.IdMetodoEntrega == 0 ? (object)DBNull.Value : user.IdMetodoEntrega);
                comando.Parameters.AddWithValue("@correo", user.Correo);
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        public List<MetodoEntrega> ObtenerMetodosEntrega()
        {
            List<MetodoEntrega> lista = new List<MetodoEntrega>();
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "SELECT idMetodoEntrega, nombreMetodo FROM MetodoEntrega";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader reader = comando.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new MetodoEntrega
                    {
                        IdMetodoEntrega = (int)reader["idMetodoEntrega"],
                        NombreMetodo = reader["nombreMetodo"].ToString()
                    });
                }
                return lista;
            }
        }

        public string ObtenerPreguntaPorCorreo(string correo)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"SELECT ps.Pregunta
                            FROM Usuarios u
                            JOIN UsuarioPregunta up ON u.idUsuario = up.IdUsuario
                            JOIN PreguntasSeguridad ps ON up.IdPregunta = ps.IdPregunta
                            WHERE u.correo = @Correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Correo", correo);
                object resultado = comando.ExecuteScalar();
                return resultado == null ? null : resultado.ToString();
            }
        }

        public bool VerificarRespuestaSeguridad(string correo, string respuesta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"SELECT up.Respuesta
                            FROM Usuarios u
                            JOIN UsuarioPregunta up ON u.idUsuario = up.IdUsuario
                            WHERE u.correo = @Correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Correo", correo);
                object resultado = comando.ExecuteScalar();
                if (resultado == null) return false;
                return resultado.ToString() == CalcularHash(respuesta);
            }
        }

        public bool ActualizarContrasena(string correo, string nuevaContrasena)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                string consulta = "UPDATE Usuarios SET [contraseña]=@hash WHERE correo=@Correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@hash", CalcularHash(nuevaContrasena));
                comando.Parameters.AddWithValue("@Correo", correo);
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }
       
    }
}