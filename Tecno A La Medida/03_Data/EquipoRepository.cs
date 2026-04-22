using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecno_A_La_Medida._02_Models; 

namespace Tecno_A_La_Medida._03_Data
{
    internal class EquipoRepository
    {
        public void Insertar(Equipo equipo)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
                INSERT INTO Equipos
                (id_cliente, tipo, marca, modelo, numero_serie, problema_reportado, fecha_ingreso)
                VALUES
                (@id_cliente, @tipo, @marca, @modelo, @numero_serie, @problema, @fecha)";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id_cliente", equipo.id_cliente);
                    comando.Parameters.AddWithValue("@tipo", equipo.tipo);
                    comando.Parameters.AddWithValue("@marca", equipo.marca);
                    comando.Parameters.AddWithValue("@modelo", equipo.modelo);
                    comando.Parameters.AddWithValue("@numero_serie", equipo.numero_serie);
                    comando.Parameters.AddWithValue("@problema", equipo.problema_reportado);
                    comando.Parameters.AddWithValue("@fecha", equipo.fecha_ingreso);

                    comando.ExecuteNonQuery();
                }
            }
        }
        public List<dynamic> ObtenerTodos()
        {
            List<dynamic> lista = new List<dynamic>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        SELECT e.id_equipo, c.nombre as cliente, e.tipo, e.marca, e.modelo,
               e.numero_serie, e.problema_reportado, e.fecha_ingreso
        FROM Equipos e
        INNER JOIN Cliente c ON e.id_cliente = c.id_cliente";

                using (var comando = new SQLiteCommand(sql, conexion))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new
                        {
                            id_equipo = reader["id_equipo"],
                            cliente = reader["cliente"],
                            tipo = reader["tipo"],
                            marca = reader["marca"],
                            modelo = reader["modelo"],
                            numero_serie = reader["numero_serie"],
                            problema_reportado = reader["problema_reportado"],
                            fecha_ingreso = reader["fecha_ingreso"]
                        });
                    }
                }
            }

            return lista;
        }
        public List<dynamic> ObtenerPorCliente(int idCliente)
        {
            List<dynamic> lista = new List<dynamic>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        SELECT e.id_equipo, c.nombre as cliente, e.tipo, e.marca, e.modelo,
               e.numero_serie, e.problema_reportado, e.fecha_ingreso
        FROM Equipos e
        INNER JOIN Cliente c ON e.id_cliente = c.id_cliente
        WHERE e.id_cliente = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idCliente);

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new
                            {
                                id_equipo = reader["id_equipo"],
                                cliente = reader["cliente"],
                                tipo = reader["tipo"],
                                marca = reader["marca"],
                                modelo = reader["modelo"],
                                numero_serie = reader["numero_serie"],
                                problema_reportado = reader["problema_reportado"],
                                fecha_ingreso = reader["fecha_ingreso"]
                            });
                        }
                    }
                }
            }

            return lista;
        }
        public void Actualizar(Equipo equipo)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
        UPDATE Equipos SET
        id_cliente = @id_cliente,
        tipo = @tipo,
        marca = @marca,
        modelo = @modelo,
        numero_serie = @serie,
        problema_reportado = @problema
        WHERE id_equipo = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id_cliente", equipo.id_cliente);
                    comando.Parameters.AddWithValue("@tipo", equipo.tipo);
                    comando.Parameters.AddWithValue("@marca", equipo.marca);
                    comando.Parameters.AddWithValue("@modelo", equipo.modelo);
                    comando.Parameters.AddWithValue("@serie", equipo.numero_serie);
                    comando.Parameters.AddWithValue("@problema", equipo.problema_reportado);
                    comando.Parameters.AddWithValue("@id", equipo.id_equipo);

                    comando.ExecuteNonQuery();
                }
            }
        }
        public void Eliminar(int id)
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = "DELETE FROM Equipos WHERE id_equipo = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public List<Equipo> ObtenerEquiposPorCliente(int idCliente)
        {
            List<Equipo> lista = new List<Equipo>();

            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT * FROM Equipos WHERE id_cliente = @id";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idCliente);

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Equipo()
                            {
                                id_equipo = Convert.ToInt32(reader["id_equipo"]),
                                id_cliente = Convert.ToInt32(reader["id_cliente"]),
                                tipo = reader["tipo"].ToString(),
                                modelo = reader["modelo"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}
