using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecno_A_La_Medida._01_UI;
using Tecno_A_La_Medida._03_Data;

namespace Tecno_A_La_Medida._01_UI
{
    public partial class HistorialCotizacionesForm : Form
    {
        public HistorialCotizacionesForm()
        {
            InitializeComponent();
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            CotizacionRepository repo = new CotizacionRepository();

            dgvHistorial.DataSource = repo.ObtenerTodas();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            HistorialCotizacionesForm form = new HistorialCotizacionesForm();
            form.ShowDialog();
        }

        private void dgvHistorial_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idCotizacion = Convert.ToInt32(dgvHistorial.Rows[e.RowIndex].Cells["id"].Value);

                DetalleCotizacion form = new DetalleCotizacion(idCotizacion);
                form.ShowDialog();
            }
        }
    }

}
