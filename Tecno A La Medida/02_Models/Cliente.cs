using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecno_A_La_Medida._02_Models
{
    public class Cliente
    {
        public int id_cliente { get; set; }

        public string nombre { get; set; }

        public string telefono { get; set; }

        public string correo { get; set; }

        public string direccion { get; set; }

        public DateTime fecha_registro { get; set; }
    }
}
