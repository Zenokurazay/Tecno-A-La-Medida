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
    public partial class EquiposForm : Form
    {
        public EquiposForm()
        {
            InitializeComponent();
            CargarClientes();
            CargarEquipos();
        }
        private void CargarClientes()
        {
            ClienteRepository repo = new ClienteRepository();

            // Establecer primero DisplayMember y ValueMember antes de asignar el DataSource
            cmbClientes.DisplayMember = "nombre";
            cmbClientes.ValueMember = "id_cliente";
            cmbClientes.DataSource = repo.ObtenerTodos();
        }

        private void button1_Click(object sender, EventArgs e) //Al darle click al boton de registrar equipo, se crea un nuevo objeto Equipo con los datos ingresados en el formulario, se inserta en la base de datos usando el repositorio y se actualiza la tabla de equipos.s
        {
            try
            {
                // Proteger conversión del SelectedValue (puede venir como int, long o string durante el binding)
                object sel = cmbClientes.SelectedValue;
                int idCliente;
                if (sel is int)
                    idCliente = (int)sel;
                else if (sel is long)
                    idCliente = Convert.ToInt32((long)sel);
                else if (sel != null && int.TryParse(sel.ToString(), out idCliente))
                {
                    // idCliente ya asignado por TryParse
                }
                else
                    throw new InvalidCastException("No se pudo obtener el id del cliente seleccionado.");

                Equipo equipo = new Equipo()
                {
                    id_cliente = idCliente,
                    tipo = txtTipo.Text,
                    marca = txtMarca.Text,
                    modelo = txtModelo.Text,
                    numero_serie = txtSerie.Text,
                    problema_reportado = txtProblema.Text,
                    fecha_ingreso = DateTime.Now
                };

                EquipoRepository repo = new EquipoRepository();
                repo.Insertar(equipo);

                CargarEquipos(); // actualiza tabla

                MessageBox.Show("Equipo registrado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarEquipos()
        {
            EquipoRepository repo = new EquipoRepository();
            dgvEquipos.DataSource = repo.ObtenerTodos();
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            object sel = cmbClientes.SelectedValue;
            int idCliente;
            if (sel is int)
            {
                idCliente = (int)sel;
            }
            else if (sel is long)
            {
                idCliente = Convert.ToInt32((long)sel);
            }
            else if (sel != null && int.TryParse(sel.ToString(), out idCliente))
            {
                // idCliente asignado por TryParse
            }
            else
            {
                return;
            }

            EquipoRepository repo = new EquipoRepository();
            dgvEquipos.DataSource = repo.ObtenerPorCliente(idCliente);
        }
        private int equipoSeleccionadoId = 0;

        private void dgvEquipos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvEquipos.Rows[e.RowIndex];

                equipoSeleccionadoId = Convert.ToInt32(fila.Cells["id_equipo"].Value);

                txtTipo.Text = fila.Cells["tipo"].Value.ToString();
                txtMarca.Text = fila.Cells["marca"].Value.ToString();
                txtModelo.Text = fila.Cells["modelo"].Value.ToString();
                txtSerie.Text = fila.Cells["numero_serie"].Value.ToString();
                txtProblema.Text = fila.Cells["problema_reportado"].Value.ToString();
            }
        }

        private void btnEditarEquipo_Click(object sender, EventArgs e)
        {
            if (equipoSeleccionadoId == 0)
            {
                MessageBox.Show("Selecciona un equipo");
                return;
            }

            Equipo equipo = new Equipo()
            {
                id_equipo = equipoSeleccionadoId,
                id_cliente = Convert.ToInt32(cmbClientes.SelectedValue),
                tipo = txtTipo.Text,
                marca = txtMarca.Text,
                modelo = txtModelo.Text,
                numero_serie = txtSerie.Text,
                problema_reportado = txtProblema.Text
            };

            EquipoRepository repo = new EquipoRepository();
            repo.Actualizar(equipo);

            MessageBox.Show("Equipo actualizado");

            CargarEquipos();
            LimpiarCampos();
            equipoSeleccionadoId = 0;
        }

        private void btnEliminarEquipo_Click(object sender, EventArgs e)
        {
            if (equipoSeleccionadoId == 0)
            {
                MessageBox.Show("Selecciona un equipo");
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar equipo?", "Confirmar", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                EquipoRepository repo = new EquipoRepository();
                repo.Eliminar(equipoSeleccionadoId);

                MessageBox.Show("Equipo eliminado");

                CargarEquipos();
                LimpiarCampos();
                equipoSeleccionadoId = 0;
            }
        }
        private void LimpiarCampos()
        {
            txtTipo.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtSerie.Clear();
            txtProblema.Clear();

            cmbClientes.SelectedIndex = -1; // opcional (desselecciona)
        }
    }
}
