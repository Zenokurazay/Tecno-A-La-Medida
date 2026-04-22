using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecno_A_La_Medida._03_Data
{
    public class ConexionSQLite
    {
        public static SQLiteConnection ObtenerConexion()
        {
            // Base de datos se creará en la carpeta del programa
            string rutaDB = "soluciones.db";

            string cadenaConexion = $"Data Source={rutaDB};Version=3;";

            return new SQLiteConnection(cadenaConexion);
        }
    }
}
