using Proyecto_CafeDorado.Base_de_datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_CafeDorado.Formularios
{
    public partial class frmRecepciones : Form
    {
        public frmRecepciones()
        {
            InitializeComponent();
            guna2VScrollBar1.BindingContainer = guna2Panel1;
        }

        private void Actualizartabla()
        {
            DBHelper dBHelper = new DBHelper();
            dgvLotes.DataSource = dBHelper.MostrarDatos("SELECT \r\n        L.LoteID,\r\n        L.Codigo,\r\n        L.Fecha_Recepcion,\r\n        P.Codigo AS Productor,\r\n        C.Tipo_Cafe AS TipoCafe,\r\n        E.Codigo AS Empleado,\r\n        L.CantidadSacos,\r\n        L.KilosBrutos,\r\n        L.TaraSacos,\r\n        L.KilosNetos,\r\n        L.PorcentajeHumedad,\r\n        L.PorcentajeDefectos,\r\n        L.Calidad,\r\n        L.Estado\r\n    FROM LOTESCAFE L\r\n    INNER JOIN PRODUCTORES P ON L.ProductorID = P.ProductorID\r\n    INNER JOIN CAFE C ON L.TipoCafeID = C.TipoCafeID\r\n    INNER JOIN Empleados E ON L.EmpleadoID = E.EmpleadoID\r\n    ORDER BY L.LoteID DESC");
            if (dgvLotes.Columns.Contains("LoteID"))
                dgvLotes.Columns["LoteID"].Visible = false;
        }

        private void filtrartabla(SqlCommand filtrocomando)
        {
            DBHelper dBHelper = new DBHelper();
            dgvLotes.DataSource = dBHelper.MostrarDatosComando(filtrocomando);
            if (dgvLotes.Columns.Contains("LoteID"))
                dgvLotes.Columns["LoteID"].Visible = false;
        }

        private void frmRecepciones_Load(object sender, EventArgs e)
        {
            Actualizartabla();
            if (SesionActiva.Rol == "Administrador")
            {
                btnAñadir.Visible = true;
            }
            cbxKilos.Items.Insert(0, "Todos los kilos");
            cbxHumedad.Items.Insert(0, "Todos los niveles de humedad");
            cbxCalidad.Items.Insert(0, "Todas las calidades");
            cbxDefectos.Items.Insert(0, "Todos los niveles de defectos");
            txtCantidad.Items.Insert(0, "Todas las cantidades");
            cbxEstado.Items.Insert(0, "Todos los estados");
            cbxKilos.SelectedIndex = 0;
            cbxHumedad.SelectedIndex = 0;
            cbxCalidad.SelectedIndex = 0;
            cbxDefectos.SelectedIndex = 0;
            txtCantidad.SelectedIndex = 0;
            cbxEstado.SelectedIndex = 0;


            DBHelper db = new DBHelper();
            DataTable dtLotes = new DataTable();
            dtLotes = db.MostrarDatos("SELECT Codigo FROM LOTESCAFE ORDER BY Codigo");
            AutoCompleteStringCollection listaLotes = new AutoCompleteStringCollection();
            foreach (DataRow fila in dtLotes.Rows)
            {
                listaLotes.Add(fila[0].ToString());
            }
            DataTable dtProductores = new DataTable();
            dtProductores = db.MostrarDatos("SELECT Codigo FROM PRODUCTORES ORDER BY Codigo");
            AutoCompleteStringCollection listaProductores = new AutoCompleteStringCollection();
            foreach (DataRow fila in dtProductores.Rows)
            {
                listaProductores.Add(fila[0].ToString());
            }
            DataTable dtEmpleados = new DataTable();
            dtEmpleados = db.MostrarDatos("SELECT EmpleadoID, Codigo FROM EMPLEADOS ORDER BY Codigo");
            cbxIdEmpleado.DisplayMember = "Codigo";
            cbxIdEmpleado.ValueMember = "EmpleadoID";
            cbxIdEmpleado.DataSource = dtEmpleados;
            cbxIdEmpleado.SelectedIndex = -1;

            dtpFechaRecepcion.Checked = false;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string filtroquery = @"
            SELECT 
                L.LoteID,
                L.Codigo,
                L.Fecha_Recepcion,
                P.Codigo AS Productor,
                C.Tipo_Cafe AS TipoCafe,
                E.Codigo AS Empleado,
                L.CantidadSacos,
                L.KilosBrutos,
                L.TaraSacos,
                L.KilosNetos,
                L.PorcentajeHumedad,
                L.PorcentajeDefectos,
                L.Calidad,
                L.Estado
            FROM LOTESCAFE L
            INNER JOIN PRODUCTORES P ON L.ProductorID = P.ProductorID
            INNER JOIN CAFE C ON L.TipoCafeID = C.TipoCafeID
            INNER JOIN EMPLEADOS E ON L.EmpleadoID = E.EmpleadoID
            WHERE 1=1
            ORDER BY L.LoteID DESC";

            SqlCommand comando = new SqlCommand();

            // 1. Código de Lote
            if (!string.IsNullOrWhiteSpace(txtIdLote.Text))
            {
                filtroquery += " AND L.Codigo LIKE '%' + @codLote + '%'";
                comando.Parameters.AddWithValue("@codLote", txtIdLote.Text.Trim());
            }

            // 2. Código de Productor
            if (!string.IsNullOrWhiteSpace(txtIdProd.Text))
            {
                filtroquery += " AND P.Codigo LIKE '%' + @codProd + '%'";
                comando.Parameters.AddWithValue("@codProd", txtIdProd.Text.Trim());
            }

            // 3. Código de Empleado (ComboBox editable)
            if (cbxIdEmpleado.SelectedValue != null)
            {
                filtroquery += " AND L.EmpleadoID = @idEmp";
                comando.Parameters.AddWithValue("@idEmp", Convert.ToInt32(cbxIdEmpleado.SelectedValue));
            }
            else if (!string.IsNullOrWhiteSpace(cbxIdEmpleado.Text))
            {
                filtroquery += " AND E.Codigo LIKE '%' + @codEmp + '%'";
                comando.Parameters.AddWithValue("@codEmp", cbxIdEmpleado.Text.Trim());
            }

            // 4. Fecha de recepción (solo si el checkbox está marcado)
            if (dtpFechaRecepcion.Checked)
            {
                filtroquery += " AND CAST(L.Fecha_Recepcion AS DATE) = @fecha";
                comando.Parameters.AddWithValue("@fecha", dtpFechaRecepcion.Value.Date);
            }

            // 5. Cantidad de sacos
            switch (txtCantidad.SelectedIndex)
            {
                case 1: filtroquery += " AND L.CantidadSacos BETWEEN 1 AND 5"; break;
                case 2: filtroquery += " AND L.CantidadSacos BETWEEN 6 AND 15"; break;
                case 3: filtroquery += " AND L.CantidadSacos > 15"; break;
            }

            // 6. Kilos totales
            switch (cbxKilos.SelectedIndex)
            {
                case 1: filtroquery += " AND L.KilosNetos < 100"; break;
                case 2: filtroquery += " AND L.KilosNetos BETWEEN 100 AND 500"; break;
                case 3: filtroquery += " AND L.KilosNetos > 500"; break;
            }

            // 7. Porcentaje de Humedad
            switch (cbxHumedad.SelectedIndex)
            {
                case 1: filtroquery += " AND L.PorcentajeHumedad < 10"; break;
                case 2: filtroquery += " AND L.PorcentajeHumedad BETWEEN 10 AND 12"; break;
                case 3: filtroquery += " AND L.PorcentajeHumedad > 12 AND L.PorcentajeHumedad <= 14.5"; break;
                case 4: filtroquery += " AND L.PorcentajeHumedad > 14.5"; break;
            }

            // 8. Porcentaje de Defectos
            switch (cbxDefectos.SelectedIndex)
            {
                case 1: filtroquery += " AND L.PorcentajeDefectos = 0"; break;
                case 2: filtroquery += " AND L.PorcentajeDefectos > 0 AND L.PorcentajeDefectos <= 3"; break;
                case 3: filtroquery += " AND L.PorcentajeDefectos > 3 AND L.PorcentajeDefectos <= 7"; break;
                case 4: filtroquery += " AND L.PorcentajeDefectos > 7 AND L.PorcentajeDefectos <= 12"; break;
                case 5: filtroquery += " AND L.PorcentajeDefectos > 12"; break;
            }

            // 9. Calidad
            if (cbxCalidad.SelectedIndex > 0)
            {
                filtroquery += " AND L.Calidad = @calidad";
                comando.Parameters.AddWithValue("@calidad", cbxCalidad.SelectedItem.ToString());
            }

            // 10. Estado (Por liquidar / Liquidado)
            if (cbxEstado.SelectedIndex > 0)
            {
                filtroquery += " AND L.Estado = @estado";
                comando.Parameters.AddWithValue("@estado", cbxEstado.SelectedItem.ToString());
            }

            comando.CommandText = filtroquery;

            DBHelper db = new DBHelper();
            dgvLotes.DataSource = db.MostrarDatosComando(comando);

            if (dgvLotes.Columns.Contains("LoteID"))
                dgvLotes.Columns["LoteID"].Visible = false;
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            txtIdLote.Clear();
            txtIdProd.Clear();

            cbxIdEmpleado.SelectedIndex = -1;
            cbxIdEmpleado.Text = "";

            dtpFechaRecepcion.Checked = false;

            txtCantidad.SelectedIndex = 0;
            cbxKilos.SelectedIndex = 0;
            cbxHumedad.SelectedIndex = 0;
            cbxDefectos.SelectedIndex = 0;
            cbxCalidad.SelectedIndex = 0;
            cbxEstado.SelectedIndex = 0;

            btnFiltrar.PerformClick();
        }

        private void dgvLotes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLotes.SelectedRows.Count > 0)
            {
                btnAñadir.Text = "Editar Lote Recibido";
            }
            else
            {
                btnAñadir.Text = "Añadir Lote Recibido";
            }
        }

        private void dgvLotes_MouseDown(object sender, MouseEventArgs e)
        {
            var hit = dgvLotes.HitTest(e.X, e.Y);


            if (hit.Type == DataGridViewHitTestType.None)
            {
                dgvLotes.ClearSelection();
            }
        }

        private void guna2Panel1_Click(object sender, EventArgs e)
        {
            dgvLotes.ClearSelection();
        }

        private void frmRecepciones_Click(object sender, EventArgs e)
        {
            dgvLotes.ClearSelection();
        }

        private void dgvLotes_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvLotes.ClearSelection();
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            if (dgvLotes.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dgvLotes.SelectedRows[0];
                int id = Convert.ToInt32(fila.Cells["LoteID"].Value);
                string codigo = fila.Cells["Codigo"].Value.ToString();
                DateTime fecha = Convert.ToDateTime(fila.Cells["Fecha_Recepcion"].Value);
                string codProductor = fila.Cells["Productor"].Value.ToString();
                string tipoCafe = fila.Cells["TipoCafe"].Value.ToString();
                string codEmpleado = fila.Cells["Empleado"].Value.ToString();
                int sacos = Convert.ToInt32(fila.Cells["CantidadSacos"].Value);
                decimal kilosBrutos = Convert.ToDecimal(fila.Cells["KilosBrutos"].Value);
                decimal humedad = Convert.ToDecimal(fila.Cells["PorcentajeHumedad"].Value);
                decimal defectos = Convert.ToDecimal(fila.Cells["PorcentajeDefectos"].Value);
                string estado = fila.Cells["Estado"].Value.ToString();

                frmAñadirEditarLotes abrir = new frmAñadirEditarLotes(
                    id, codigo, fecha, codProductor, tipoCafe, codEmpleado,
                    sacos, kilosBrutos, humedad, defectos, estado
                );
                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    btnFiltrar.PerformClick();
                    dgvLotes.ClearSelection();
                }
            }
            else
            {
                frmAñadirEditarLotes abrir = new frmAñadirEditarLotes();

                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    Actualizartabla();
                    dgvLotes.ClearSelection();
                }
            }
        }
    }
}
