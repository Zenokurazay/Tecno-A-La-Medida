//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Data.SQLite;

namespace Tecno_A_La_Medida._03_Data
{
    internal class DatabaseInitializer
    {
        public static void Inicializar()
        {
            using (var conexion = ConexionSQLite.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"

                CREATE TABLE IF NOT EXISTS Cliente (
                    id_cliente INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre TEXT NOT NULL,
                    telefono TEXT,
                    correo TEXT,
                    direccion TEXT,
                    fecha_registro DATETIME
                );

                CREATE TABLE IF NOT EXISTS Equipos (
                    id_equipo INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_cliente INTEGER,
                    tipo TEXT,
                    marca TEXT,
                    modelo TEXT,
                    numero_serie TEXT,
                    problema_reportado TEXT,
                    fecha_ingreso DATETIME,
                    FOREIGN KEY(id_cliente) REFERENCES Cliente(id_cliente)
                );

                CREATE TABLE IF NOT EXISTS Servicios (
                    id_servicios INTEGER PRIMARY KEY AUTOINCREMENT,
                    nombre_servicio TEXT,
                    descripcion TEXT,
                    precio_base REAL,
                    fecha_actualizacion DATETIME,
                    activo INTEGER DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Cotizacion (
                    id_cotizacion INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_cliente INTEGER,
                    id_equipo INTEGER,
                    fecha DATETIME,
                    sub_total REAL,
                    total REAL,
                    estado TEXT,
                    FOREIGN KEY(id_cliente) REFERENCES Cliente(id_cliente),
                    FOREIGN KEY(id_equipo) REFERENCES Equipos(id_equipo)
                );

                CREATE TABLE IF NOT EXISTS Detalle_Cotizacion (
                    id_detalle INTEGER PRIMARY KEY AUTOINCREMENT,
                    id_cotizacion INTEGER,
                    id_servicio INTEGER,
                    cantidad INTEGER,
                    precio_unitario REAL,
                    FOREIGN KEY(id_cotizacion) REFERENCES Cotizacion(id_cotizacion),
                    FOREIGN KEY(id_servicio) REFERENCES Servicios(id_servicios)
                );
                ";

                using (var comando = new SQLiteCommand(sql, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
