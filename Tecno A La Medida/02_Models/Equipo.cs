using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecno_A_La_Medida._02_Models
{
    internal class Equipo
    {
        public int id_equipo { get; set; }

        public int id_cliente { get; set; }

        public string tipo { get; set; }

        public string marca { get; set; }

        public string modelo { get; set; }

        public string numero_serie { get; set; }

        public string problema_reportado { get; set; }

        public DateTime? fecha_ingreso { get; set; }
    }
}
