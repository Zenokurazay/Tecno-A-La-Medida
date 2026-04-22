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

namespace Tecno_A_La_Medida._02_Models
{

    public partial class CotizacionesForm : Form
    {
        private int indiceSeleccionado = -1;
        private bool cargandoFormulario = true;
        private List<DetalleTemp> detalle = new List<DetalleTemp>();
        public CotizacionesForm()
        {
            InitializeComponent();
            CargarClientes();
            CargarServicios();
            cargandoFormulario = false;
        }
        private void CargarClientes()
        {
            ClienteRepository repo = new ClienteRepository();

            cmbClientes.DisplayMember = "nombre";
            cmbClientes.ValueMember = "id_cliente";
            cmbClientes.DataSource = repo.ObtenerTodos();
            cmbClientes.SelectedIndex = -1;
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoFormulario) return; //evita ejecución automática

            if (cmbClientes.SelectedValue is int idCliente)
            {
                //LIMPIAR COTIZACIÓN
                detalle.Clear();
                dgvDetalle.DataSource = null;
                lblTotal.Text = "Total: $0";

                EquipoRepository repo = new EquipoRepository();

                cmbEquipos.DisplayMember = "modelo";
                cmbEquipos.ValueMember = "id_equipo";
                cmbEquipos.DataSource = repo.ObtenerEquiposPorCliente(idCliente);
                cmbEquipos.SelectedIndex = -1;
            }
        }

        private void btnAgregarServicio_Click(object sender, EventArgs e)
        {
            if (cmbServicios.SelectedItem is Servicio servicio)
            {
                var existente = detalle.FirstOrDefault(d => d.id_servicio == servicio.id_servicios);

                if (existente != null)
                {
                    // ya existe = aumentar cantidad
                    existente.cantidad++;
                    existente.subtotal = existente.cantidad * existente.precio;
                }
                else
                {
                    //nuevo
                    detalle.Add(new DetalleTemp
                    {
                        id_servicio = servicio.id_servicios,
                        servicio = servicio.nombre_servicio,
                        cantidad = 1,
                        precio = servicio.precio_base,
                        subtotal = servicio.precio_base
                    });
                }

                dgvDetalle.DataSource = null;
                dgvDetalle.DataSource = detalle;

                CalcularTotal();
            }
        }
        private void CalcularTotal()
        {
            double total = detalle.Sum(d => d.subtotal);

            lblTotal.Text = "Total: $" + total;
        }
        private void CargarServicios()
        {
            
            ServiciosRepository repo = new ServiciosRepository();

            cmbServicios.DisplayMember = "nombre_servicio";
            cmbServicios.ValueMember = "id_servicios";
            cmbServicios.DataSource = repo.ObtenerTodos();
            cmbServicios.SelectedIndex = -1;
        }
        public class DetalleTemp
        {
            public int id_servicio { get; set; }
            public string servicio { get; set; }
            public int cantidad { get; set; }
            public double precio { get; set; }
            public double subtotal { get; set; }
        }

        private void btnEliminarServicio_Click(object sender, EventArgs e)
        {
            if (indiceSeleccionado >= 0)
            {
                detalle.RemoveAt(indiceSeleccionado);

                dgvDetalle.DataSource = null;
                dgvDetalle.DataSource = detalle;
                ConfigurarGrid();
                CalcularTotal();

                indiceSeleccionado = -1;
            }
            else
            {
                MessageBox.Show("Selecciona un servicio");
            }
        }

        private void dgvDetalle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                indiceSeleccionado = e.RowIndex;
            }
        }

        private void dgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var item = detalle[e.RowIndex];

                //recalcular subtotal
                item.subtotal = item.cantidad * item.precio;

                dgvDetalle.Refresh();

                CalcularTotal();
            }
        }

        private void ConfigurarGrid()
        {
            dgvDetalle.Columns["servicio"].ReadOnly = true;
            dgvDetalle.Columns["precio"].ReadOnly = true;
            dgvDetalle.Columns["subtotal"].ReadOnly = true;
            dgvDetalle.Columns["cantidad"].ReadOnly = false;
        }

        private void btnGuardarCotizacion_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cmbClientes.SelectedValue is int idCliente) ||
                    !(cmbEquipos.SelectedValue is int idEquipo))
                {
                    MessageBox.Show("Selecciona cliente y equipo");
                    return;
                }

                if (detalle.Count == 0)
                {
                    MessageBox.Show("Agrega al menos un servicio");
                    return;
                }

                double total = detalle.Sum(d => d.subtotal);

                CotizacionRepository repo = new CotizacionRepository();

                int idCotizacion = repo.InsertarCotizacion(idCliente, idEquipo, total);

                foreach (var item in detalle)
                {
                    repo.InsertarDetalle(
                        idCotizacion,
                        item.id_servicio,
                        item.cantidad,
                        item.precio
                    );
                }

                MessageBox.Show("Cotización guardada correctamente");

                //LIMPIAR TODOOOOOOO
                detalle.Clear();
                dgvDetalle.DataSource = null;
                lblTotal.Text = "Total: $0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
