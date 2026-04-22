using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using Tecno_A_La_Medida._02_Models;

namespace Tecno_A_La_Medida._03_Data
{
    public class ClienteRepository
    {
        public void Insertar(Cliente cliente)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
                    INSERT INTO Cliente
                    (nombre, telefono, correo, direccion, fecha_registro)
                    VALUES
                    (@nombre, @telefono, @correo, @direccion, @fecha_registro)
                ";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", cliente.nombre);
                    comando.Parameters.AddWithValue("@telefono", cliente.telefono);
                    comando.Parameters.AddWithValue("@correo", cliente.correo);
                    comando.Parameters.AddWithValue("@direccion", cliente.direccion);
                    comando.Parameters.AddWithValue("@fecha_registro", cliente.fecha_registro);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> lista = new List<Cliente>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT * FROM Cliente";

                using (var comando = new SQLiteCommand(sql, conexion))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Cliente cliente = new Cliente()
                        {
                            id_cliente = Convert.ToInt32(reader["id_cliente"]),
                            nombre = reader["nombre"].ToString(),
                            telefono = reader["telefono"].ToString(),
                            correo = reader["correo"].ToString(),
                            direccion = reader["direccion"].ToString(),
                            fecha_registro = Convert.ToDateTime(reader["fecha_registro"])
                        };

                        lista.Add(cliente);
                    }
                }
            }

            return lista;
        }
        public void Actualizar(Cliente cliente)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        UPDATE Cliente SET
        nombre = @nombre,
        telefono = @telefono,
        correo = @correo,
        direccion = @direccion
        WHERE id_cliente = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", cliente.nombre);
                    comando.Parameters.AddWithValue("@telefono", cliente.telefono);
                    comando.Parameters.AddWithValue("@correo", cliente.correo);
                    comando.Parameters.AddWithValue("@direccion", cliente.direccion);
                    comando.Parameters.AddWithValue("@id", cliente.id_cliente);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = "DELETE FROM Cliente WHERE id_cliente = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public List<Cliente> Buscar(string texto)
        {
            List<Cliente> lista = new List<Cliente>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        SELECT * FROM Cliente
        WHERE nombre LIKE @texto
        OR telefono LIKE @texto";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@texto", "%" + texto + "%");

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Cliente cliente = new Cliente()
                            {
                                id_cliente = Convert.ToInt32(reader["id_cliente"]),
                                nombre = reader["nombre"].ToString(),
                                telefono = reader["telefono"].ToString(),
                                correo = reader["correo"].ToString(),
                                direccion = reader["direccion"].ToString(),
                                fecha_registro = Convert.ToDateTime(reader["fecha_registro"])
                            };

                            lista.Add(cliente);
                        }
                    }
                }
            }
            return lista;
        }
        public List<Cliente> ObtenerTodosSimple()
        {
            return ObtenerTodos();
        }
    }
}
