using Proyecto_CafeDorado.Base_de_datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_CafeDorado.Formularios
{
    public partial class frmProductores : Form
    {
        public frmProductores()
        {
            InitializeComponent();
            guna2VScrollBar1.BindingContainer = guna2Panel1;
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private void Actualizartabla()
        {
            DBHelper dBHelper = new DBHelper();
            dgvProductores.DataSource = dBHelper.MostrarDatos("SELECT * FROM PRODUCTORES");
            if (dgvProductores.Columns.Contains("ProductorID"))
                dgvProductores.Columns["ProductorID"].Visible = false;
        }
        
        private void filtrartabla(SqlCommand filtrocomando)
        {
            DBHelper dBHelper = new DBHelper();
            dgvProductores.DataSource = dBHelper.MostrarDatosComando(filtrocomando);
            if (dgvProductores.Columns.Contains("ProductorID"))
                dgvProductores.Columns["ProductorID"].Visible = false;
        }

        private void frmProductores_Load(object sender, EventArgs e)
        {
            Actualizartabla();
            if (SesionActiva.Rol == "Administrador")
            {
                btnAñadir.Visible = true;
            }
            txtAltitud.Items.Insert(0, "Todas las altitudes");
            txtCategoria.Items.Insert(0, "Todas las categorías");
            txtEstado.Items.Insert(0, "Activo/Inactivo");
            txtAltitud.SelectedIndex = 0;
            txtCategoria.SelectedIndex = 0;
            txtEstado.SelectedIndex = 0;
            dgvProductores.ClearSelection();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string filtroquery = "SELECT * FROM PRODUCTORES WHERE 1=1";

            SqlCommand comando = new SqlCommand(filtroquery);

            if (!string.IsNullOrEmpty(txtFiltroTexto.Text))
            {
                filtroquery += " AND (Nombre_completo LIKE '%' + @filtrotexto + '%' OR Cedula LIKE '%' + @filtrotexto + '%' OR Correo LIKE '%' + @filtrotexto + '%' OR Nombre_Finca LIKE '%' + @filtrotexto + '%' OR Ubicacion LIKE '%' + @filtrotexto + '%')";
                comando.Parameters.AddWithValue("@filtrotexto", txtFiltroTexto.Text);
            }

            if (!string.IsNullOrEmpty(txtFiltroNumero.Text))
            {
                filtroquery += " AND TELEFONO LIKE '%' + @filtronumero + '%'";
                comando.Parameters.AddWithValue("@filtronumero", txtFiltroNumero.Text);
            }

            if (txtAltitud.SelectedIndex > 0)
            {
                string colAltitud = "TRY_CAST(LTRIM(RTRIM(REPLACE(LOWER(Altitud), 'mts', ''))) AS INT)";

                switch (txtAltitud.SelectedIndex)
                {

                    case 1:

                        filtroquery += $" AND {colAltitud} < 800";
                        break;
                    case 2:
                        filtroquery += $" AND {colAltitud} BETWEEN 800 AND 1200";
                        break;
                    case 3:
                        filtroquery += $" AND {colAltitud} BETWEEN 1201 AND 1500";
                        break;
                    case 4:
                        filtroquery += $" AND {colAltitud} > 1500";
                        break;
                    }
                
            }

            if (txtCategoria.SelectedIndex > 0)
            {
                filtroquery += " AND Categoria = @filtrocategoria";
                comando.Parameters.AddWithValue("@filtrocategoria", txtCategoria.SelectedItem.ToString());
            }

            if (txtEstado.SelectedIndex > 0)
            {
                filtroquery += " AND Estado = @filtroestado";
                comando.Parameters.AddWithValue("@filtroestado", txtEstado.SelectedItem.ToString());
            }

            comando.CommandText = filtroquery;

            filtrartabla(comando);

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void txtCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvProductores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductores.SelectedRows.Count > 0)
            {
                btnAñadir.Text = "Editar Productor";
            }
            else
            {
                btnAñadir.Text = "Añadir Productor";
            }
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            if (dgvProductores.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dgvProductores.SelectedRows[0];

                int id = Convert.ToInt32(fila.Cells["ProductorID"].Value);
                string cedula = fila.Cells["Cedula"].Value.ToString();
                string nombrecompleto = fila.Cells["Nombre_Completo"].Value.ToString();
                string nombrefinca = fila.Cells["Nombre_finca"].Value.ToString();
                string ubicacion = fila.Cells["Ubicacion"].Value.ToString();
                string altitud = fila.Cells["Altitud"].Value.ToString();
                string correo = fila.Cells["Correo"].Value.ToString();
                string telefono = fila.Cells["Telefono"].Value.ToString();
                string categoria = fila.Cells["Categoria"].Value.ToString();
                string estado = fila.Cells["Estado"].Value.ToString();

                frmAñadirEditarProd abrir = new frmAñadirEditarProd(id, cedula, nombrecompleto, nombrefinca, ubicacion, altitud, correo, telefono, categoria, estado);
                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    btnFiltrar.PerformClick();
                    dgvProductores.ClearSelection();
                }
            }
            else
            {
                frmAñadirEditarProd abrir = new frmAñadirEditarProd();
                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    Actualizartabla();
                    dgvProductores.ClearSelection();
                }
            }

            dgvProductores.ClearSelection();
        }

        private void dgvProductores_MouseDown(object sender, MouseEventArgs e)
        {
            var hit = dgvProductores.HitTest(e.X, e.Y);

            
            if (hit.Type == DataGridViewHitTestType.None)
            {
                dgvProductores.ClearSelection();
            }
        }

        private void guna2Panel1_Click(object sender, EventArgs e)
        {
            dgvProductores.ClearSelection();
        }

        private void frmProductores_Click(object sender, EventArgs e)
        {
            dgvProductores.ClearSelection();
        }

        private void dgvProductores_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvProductores.ClearSelection();
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            txtFiltroTexto.Clear();
            txtFiltroNumero.Clear();
            txtAltitud.SelectedIndex = 0;
            txtCategoria.SelectedIndex = 0;
            txtEstado.SelectedIndex = 0;
            Actualizartabla();
        }
    }
}
