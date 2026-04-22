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
using Tecno_A_La_Medida._02_Models;
using Tecno_A_La_Medida._03_Data;

namespace Tecno_A_La_Medida
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ProbarConexion();
            DatabaseInitializer.Inicializar();
            //ProbarInsertarCliente();

        }

        private void ProbarConexion()
        {
            try
            {
                using (var conexion = ConexionSQLite.ObtenerConexion())
                {
                    conexion.Open();
                    MessageBox.Show("✅ Conexión exitosa con SQLite");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error de conexión: " + ex.Message);
            }
        }
       /* private void ProbarInsertarCliente()
        {
            Cliente cliente = new Cliente()
            {
                nombre = "Chepelin Tavares",
                telefono = "4621234567",
                correo = "chepe@email.com",
                direccion = "Irapuato",
                fecha_registro = DateTime.Now
            };

            ClienteRepository repo = new ClienteRepository();
            repo.Insertar(cliente);

            MessageBox.Show("Cliente guardado correctamente");
        }*/




        private void btnClientes_Click(object sender, EventArgs e)
        {
            ClientesForms form = new ClientesForms();
            form.Show();
        }

        private void btnEquipos_Click(object sender, EventArgs e)
        {
            EquiposForm form = new EquiposForm();
            form.ShowDialog();
        
        }

        private void btn_Cotizacion_Click(object sender, EventArgs e)
        {
            CotizacionesForm form = new CotizacionesForm();
            form.ShowDialog();

        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            HistorialCotizacionesForm form = new HistorialCotizacionesForm();
            form.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ServciosForms from = new ServciosForms();
            from.Show();
        }
    }
}
