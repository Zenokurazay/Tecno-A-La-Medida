using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecno_A_La_Medida._02_Models;

namespace Tecno_A_La_Medida._03_Data
{
    internal class ServiciosRepository
    {
        public List<Servicio> ObtenerTodos()
        {
            List<Servicio> lista = new List<Servicio>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT * FROM Servicios WHERE activo = 1";

                using (var comando = new SQLiteCommand(sql, conexion))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Servicio()
                        {
                            id_servicios = Convert.ToInt32(reader["id_servicios"]),
                            nombre_servicio = reader["nombre_servicio"].ToString(),
                            precio_base = Convert.ToDouble(reader["precio_base"])
                        });
                    }
                }
            }

            return lista;
        }
        public void Insertar(Servicio s)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string query = @"INSERT INTO Servicios 
                            (nombre_servicio, precio_base, fecha_actualizacion, activo)
                            VALUES (@nombre, @precio, @fecha, 1)";

                using (var cmd = new SQLiteCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", s.nombre_servicio);
                    cmd.Parameters.AddWithValue("@precio", s.precio_base);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Actualizar(Servicio s)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string query = @"UPDATE Servicios 
                             SET nombre_servicio = @nombre,
                                 precio_base = @precio,
                                 fecha_actualizacion = @fecha
                             WHERE id_servicios = @id";

                using (var cmd = new SQLiteCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", s.nombre_servicio);
                    cmd.Parameters.AddWithValue("@precio", s.precio_base);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                    cmd.Parameters.AddWithValue("@id", s.id_servicios);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Eliminar(int id)
        {
            using (var conn = ConexionSQLite.ObtenerConexion())
            {
                conn.Open();

                string query = "UPDATE Servicios SET activo = 0 WHERE id_servicios = @id";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
