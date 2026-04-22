using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using Tecno_A_La_Medida._03_Data;

namespace Tecno_A_La_Medida._01_UI
{
    public partial class DetalleCotizacion : Form
    {
        private int idCotizacion;
        public DetalleCotizacion(int id)
        {
            InitializeComponent();
            idCotizacion = id;
            CargarDetalle();
        }
        private void CargarDetalle()
        {
            CotizacionRepository repo = new CotizacionRepository();

            dgvDetalle.DataSource = repo.ObtenerDetalle(idCotizacion);
        }
        private void GenerarPDF()
        {
            CotizacionRepository repo = new CotizacionRepository();
            var cabecera = repo.ObtenerCabecera(idCotizacion);
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "PDF (*.pdf)|*.pdf";
            saveFile.FileName = "cotizacion_" + idCotizacion + ".pdf";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                string ruta = saveFile.FileName;

                PdfWriter writer = new PdfWriter(ruta);
                PdfDocument pdf = new PdfDocument(writer);
                Document doc = new Document(pdf);

                doc.Add(new Paragraph("COTIZACIÓN").SetFontSize(20));
                //doc.Add(new Paragraph("ID: " + idCotizacion));
                //doc.Add(new Paragraph("Fecha: " + DateTime.Now));
                doc.Add(new Paragraph("Cliente: " + cabecera.cliente));
                doc.Add(new Paragraph("Equipo: " + cabecera.equipo));
                doc.Add(new Paragraph("Fecha: " + cabecera.fecha));
                doc.Add(new Paragraph("\nServicios:\n"));

                foreach (DataGridViewRow row in dgvDetalle.Rows)
                {
                    if (row.Cells["servicio"].Value != null)
                    {
                        string linea =
                            row.Cells["servicio"].Value.ToString() + " - " +
                            row.Cells["cantidad"].Value.ToString() + " x $" +
                            row.Cells["precio"].Value.ToString();

                        doc.Add(new Paragraph(linea));
                    }
                }

                doc.Add(new Paragraph("\nTOTAL: $" + ObtenerTotal()));

                doc.Close();

                MessageBox.Show("PDF generado correctamente");
            }
        }
        private double ObtenerTotal()
        {
            double total = 0;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.Cells["subtotal"].Value != null)
                {
                    total += Convert.ToDouble(row.Cells["subtotal"].Value);
                }
            }

            return total;
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            GenerarPDF();
        }
    }
}
