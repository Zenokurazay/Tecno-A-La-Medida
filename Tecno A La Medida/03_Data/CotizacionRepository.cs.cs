using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecno_A_La_Medida._03_Data
{
    internal class CotizacionRepository
    {
        public int InsertarCotizacion(int idCliente, int idEquipo, double total)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
                INSERT INTO Cotizacion (id_cliente, id_equipo, fecha, total, estado)
                VALUES (@cliente, @equipo, @fecha, @total, 'Pendiente');

                SELECT last_insert_rowid();";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@cliente", idCliente);
                    comando.Parameters.AddWithValue("@equipo", idEquipo);
                    comando.Parameters.AddWithValue("@fecha", DateTime.Now);
                    comando.Parameters.AddWithValue("@total", total);

                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        public void InsertarDetalle(int idCotizacion, int idServicio, int cantidad, double precio)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        INSERT INTO Detalle_Cotizacion
        (id_cotizacion, id_servicio, cantidad, precio_unitario)
        VALUES (@cot, @serv, @cant, @precio)";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@cot", idCotizacion);
                    comando.Parameters.AddWithValue("@serv", idServicio);
                    comando.Parameters.AddWithValue("@cant", cantidad);
                    comando.Parameters.AddWithValue("@precio", precio);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<dynamic> ObtenerTodas()
        {
            List<dynamic> lista = new List<dynamic>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        SELECT c.id_cotizacion,
               cl.nombre AS cliente,
               e.modelo AS equipo,
               c.fecha,
               c.total,
               c.estado
        FROM Cotizacion c
        INNER JOIN Cliente cl ON c.id_cliente = cl.id_cliente
        INNER JOIN Equipos e ON c.id_equipo = e.id_equipo";

                using (var comando = new SQLiteCommand(sql, conexion))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new
                        {
                            id = reader["id_cotizacion"],
                            cliente = reader["cliente"],
                            equipo = reader["equipo"],
                            fecha = reader["fecha"],
                            total = reader["total"],
                            estado = reader["estado"]
                        });
                    }
                }
            }

            return lista;
        }
        public List<dynamic> ObtenerDetalle(int idCotizacion)
        {
            List<dynamic> lista = new List<dynamic>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        SELECT s.nombre_servicio,
               d.cantidad,
               d.precio_unitario,
               (d.cantidad * d.precio_unitario) AS subtotal
        FROM Detalle_Cotizacion d
        INNER JOIN Servicios s ON d.id_servicio = s.id_servicios
        WHERE d.id_cotizacion = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idCotizacion);

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new
                            {
                                servicio = reader["nombre_servicio"],
                                cantidad = reader["cantidad"],
                                precio = reader["precio_unitario"],
                                subtotal = reader["subtotal"]
                            });
                        }
                    }
                }
            }

            return lista;
        }
        public dynamic ObtenerCabecera(int idCotizacion)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        SELECT cl.nombre AS cliente,
               e.marca || ' ' || e.modelo AS equipo,
               c.fecha,
               c.total
        FROM Cotizacion c
        INNER JOIN Cliente cl ON c.id_cliente = cl.id_cliente
        INNER JOIN Equipos e ON c.id_equipo = e.id_equipo
        WHERE c.id_cotizacion = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idCotizacion);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new
                            {
                                cliente = reader["cliente"].ToString(),
                                equipo = reader["equipo"].ToString(),
                                fecha = reader["fecha"].ToString(),
                                total = reader["total"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

    }
}
