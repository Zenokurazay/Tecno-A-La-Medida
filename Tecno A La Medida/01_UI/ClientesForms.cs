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

namespace Tecno_A_La_Medida._01_UI
{
    public partial class ClientesForms : Form
    {
        public ClientesForms()
        {
            InitializeComponent();
        CargarClientes();
        // Cuando se hace click en el formulario (zona vacía) limpiar los campos
        this.Click += new EventHandler(this.Form_Click);
        // Cuando se hace click en la zona vacía del DataGridView limpiar los campos
        this.dgvClientes.MouseClick += new MouseEventHandler(this.dgvClientes_MouseClick);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {


                // Validación básica
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es obligatorio");
                    return;
                }

                Cliente cliente = new Cliente()
                {
                    nombre = txtNombre.Text,
                    telefono = txtTelefono.Text,
                    correo = txtCorreo.Text,
                    direccion = txtDireccion.Text,
                    fecha_registro = DateTime.Now
                };

                ClienteRepository repo = new ClienteRepository();
                repo.Insertar(cliente);
                CargarClientes();

                MessageBox.Show("✅ Cliente guardado correctamente");

                LimpiarCampos();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }

        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
        }
        private void CargarClientes()
        {
            ClienteRepository repo = new ClienteRepository();
            dgvClientes.DataSource = repo.ObtenerTodos();
        }
      
        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private int clienteSeleccionadoId = 0;
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                var fila = dgvClientes.Rows[e.RowIndex];

                clienteSeleccionadoId = Convert.ToInt32(fila.Cells["id_cliente"].Value);

                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
                txtCorreo.Text = fila.Cells["correo"].Value.ToString();
                txtDireccion.Text = fila.Cells["direccion"].Value.ToString();
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoId == 0)
            {
                MessageBox.Show("Selecciona un cliente primero");
                return;
            }

            Cliente cliente = new Cliente()
            {
                id_cliente = clienteSeleccionadoId,
                nombre = txtNombre.Text,
                telefono = txtTelefono.Text,
                correo = txtCorreo.Text,
                direccion = txtDireccion.Text
            };

            ClienteRepository repo = new ClienteRepository();
            repo.Actualizar(cliente);

            MessageBox.Show("Cliente actualizado");

            CargarClientes();
            LimpiarCampos();
            clienteSeleccionadoId = 0;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoId == 0)
            {
                MessageBox.Show("Selecciona un cliente primero");
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar cliente?", "Confirmar", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                ClienteRepository repo = new ClienteRepository();
                repo.Eliminar(clienteSeleccionadoId);

                MessageBox.Show("Cliente eliminado");

                CargarClientes();
                LimpiarCampos();
                clienteSeleccionadoId = 0;
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            ClienteRepository repo = new ClienteRepository();

            dgvClientes.DataSource = repo.Buscar(txtBuscar.Text);

        }

        // Click en área vacía del formulario
        private void Form_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            clienteSeleccionadoId = 0;
            dgvClientes.ClearSelection();
        }

        // Click en área vacía del DataGridView
        private void dgvClientes_MouseClick(object sender, MouseEventArgs e)
        {
            var hit = dgvClientes.HitTest(e.X, e.Y);
            // Si no se hizo click sobre una fila/celda
            if (hit.Type == DataGridViewHitTestType.None || hit.RowIndex == -1)
            {
                LimpiarCampos();
                clienteSeleccionadoId = 0;
                dgvClientes.ClearSelection();
            }
        }
    }
}
