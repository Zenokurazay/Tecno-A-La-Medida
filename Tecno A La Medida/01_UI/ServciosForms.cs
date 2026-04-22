using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecno_A_La_Medida._02_Models;
using Tecno_A_La_Medida._03_Data;

namespace Tecno_A_La_Medida._01_UI
{
    public partial class ServciosForms : Form
    {
        ServiciosRepository repo = new ServiciosRepository();
        int idSeleccionado = 0;
        public ServciosForms()
        {

            InitializeComponent();
            CargarServicios();
        }

        private void CargarServicios()
        {
            dgvServicios.DataSource = repo.ObtenerTodos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServicio.Text) || string.IsNullOrWhiteSpace(txtCosto.Text))
            {
                MessageBox.Show("Completa los campos");
                return;
            }

            double precio;
            if (!double.TryParse(txtCosto.Text, out precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }

            Servicio s = new Servicio
            {
                nombre_servicio = txtServicio.Text,
                precio_base = precio
            };

            repo.Insertar(s);
            MessageBox.Show("✅ Servicio guardado correctamente");

            CargarServicios();
            LimpiarCampos();
        }

        private void dgv_Servicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvServicios.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells["id_servicios"].Value);
                txtServicio.Text = fila.Cells["nombre_servicio"].Value.ToString();
                txtCosto.Text = fila.Cells["precio_base"].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServicio.Text) || string.IsNullOrWhiteSpace(txtCosto.Text))
            {
                MessageBox.Show("Completa los campos");
                return;
            }

            double precio;
            if (!double.TryParse(txtCosto.Text, out precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }
            Servicio s = new Servicio
            {
                id_servicios = idSeleccionado,
                nombre_servicio = txtServicio.Text,
                precio_base = precio
            };

            repo.Actualizar(s);
            MessageBox.Show("✅ Servicio editado correctamente");

            CargarServicios();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
          "¿Seguro que deseas eliminar este servicio?",
          "Confirmar",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Question);

          if (r == DialogResult.No)
          return;

            repo.Eliminar(idSeleccionado);
            MessageBox.Show("✅ Servicio eliminado correctamente");
            CargarServicios();
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtServicio.Clear();
            txtCosto.Clear();
            idSeleccionado = 0;
        }

    }
}
