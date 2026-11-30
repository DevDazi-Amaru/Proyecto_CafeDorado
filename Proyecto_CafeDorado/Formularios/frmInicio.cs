using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_CafeDorado.Formularios
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
            guna2VScrollBar4.BindingContainer = guna2Panel1;
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {
            DBHelper dBHelper = new DBHelper();
            dgvCalidades.DataSource = dBHelper.MostrarDatos("SELECT * FROM CALIDADES");

            DgvCafes.DataSource = dBHelper.MostrarDatos("SELECT * FROM CAFE");
        }

        public void CargarIndicadores()
        {
            string query = @"
        SELECT
            (SELECT ISNULL(SUM(KilosNetos), 0)
             FROM LOTESCAFE) AS KilosExis,

            (SELECT ISNULL(SUM(KilosNetos), 0)
             FROM LOTESCAFE
             WHERE CAST(Fecha_Recepcion AS DATE) = CAST(GETDATE() AS DATE)) AS KilosHoy,

            (SELECT COUNT(*)
             FROM LOTESCAFE
             WHERE CAST(Fecha_Recepcion AS DATE) = CAST(GETDATE() AS DATE)) AS LotesHoy,

            (SELECT COUNT(*)
             FROM PRODUCTORES
             WHERE Estado = 'Activo') AS ProdActivos,

            (SELECT COUNT(*)
             FROM LIQUIDACIONES
             WHERE CAST(FechaEmision AS DATE) = CAST(GETDATE() AS DATE)) AS LiqHoy,

            (SELECT COUNT(*)
             FROM LOTESCAFE
             WHERE Estado = 'Por liquidar') AS LiqPorCobrar";

            try
            {
                DataTable dt = new DataTable();
                DBHelper dBHelper = new DBHelper();
                dt = dBHelper.MostrarDatos(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow fila = dt.Rows[0];

                    kilosExis.Text = Convert.ToDecimal(fila["KilosExis"]).ToString("N2") + " kg";
                    kilosHoy.Text = Convert.ToDecimal(fila["KilosHoy"]).ToString("N2") + " kg";
                    lotesHoy.Text = Convert.ToInt32(fila["LotesHoy"]).ToString("N0");
                    ProdActivos.Text = Convert.ToInt32(fila["ProdActivos"]).ToString("N0");
                    LiqHoy.Text = Convert.ToInt32(fila["LiqHoy"]).ToString("N0");
                    liqPorCobrar.Text = Convert.ToInt32(fila["LiqPorCobrar"]).ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar indicadores: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
