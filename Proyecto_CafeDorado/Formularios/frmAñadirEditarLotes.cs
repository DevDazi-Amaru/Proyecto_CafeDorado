using Proyecto_CafeDorado.Base_de_datos;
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
    public partial class frmAñadirEditarLotes : Form
    {
        private int loteID = 0;
        private bool esEdicion = false;
        private string estadoActual = "Por liquidar";
        private string tipoCafeEditar = "";
        private string empleadoEditar = "";
        public frmAñadirEditarLotes()
        {
            InitializeComponent();
            esEdicion = false;
            lblCodigoLote.Text = "AUTO";
            btnañadir.Text = "Añadir";
            btnCambiarEstado.Visible = false;
        }
        public frmAñadirEditarLotes(
        int id, string codigo, DateTime fecha, string codProductor,
        string tipoCafe, string codEmpleado, int sacos,
        decimal kilosBrutos, decimal humedad, decimal defectos, string estado)
        {
            InitializeComponent();

            this.esEdicion = true;
            this.loteID = id;
            this.estadoActual = estado;
            this.tipoCafeEditar = tipoCafe;
            this.empleadoEditar = codEmpleado;

            lblCodigoLote.Text = codigo;
            dtpFechaRecepcion.Value = fecha;
            txtCodigoProductor.Text = codProductor;

            txtCantidadSacos.Text = sacos.ToString();
            txtKilosBrutos.Text = kilosBrutos.ToString();
            txtHumedad.Text = humedad.ToString();
            txtDefectos.Text = defectos.ToString();

            btnañadir.Text = "Guardar";
            btnCambiarEstado.Visible = true;

            if (estadoActual == "Por liquidar")
            {
                btnCambiarEstado.Text = "Marcar Liquidado";
                btnCambiarEstado.FillColor = Color.FromArgb(46, 125, 50);
            }
            else
            {
                btnCambiarEstado.Text = "Volver a Por liquidar";
                btnCambiarEstado.FillColor = Color.FromArgb(158, 42, 43); 
            }
        }

        private void frmAñadirEditarLotes_Load(object sender, EventArgs e)
        {
            DBHelper db = new DBHelper();

            DataTable dtProd = db.MostrarDatos("SELECT Codigo FROM PRODUCTORES WHERE Estado = 'Activo' ORDER BY Codigo");
            AutoCompleteStringCollection listaProd = new AutoCompleteStringCollection();
            foreach (DataRow fila in dtProd.Rows)
            {
                listaProd.Add(fila[0].ToString());
            }
            txtCodigoProductor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtCodigoProductor.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCodigoProductor.AutoCompleteCustomSource = listaProd;

            DataTable dtCafe = db.MostrarDatos("SELECT TipoCafeID, Tipo_Cafe FROM CAFE ORDER BY Tipo_Cafe");
            cboTipoCafe.DisplayMember = "Tipo_Cafe";
            cboTipoCafe.ValueMember = "TipoCafeID";
            cboTipoCafe.DataSource = dtCafe;
            cboTipoCafe.SelectedIndex = -1;

            DataTable dtEmp = db.MostrarDatos("SELECT EmpleadoID, Codigo FROM Empleados ORDER BY Codigo");
            cboEmpleado.DisplayMember = "Codigo";
            cboEmpleado.ValueMember = "EmpleadoID";
            cboEmpleado.DataSource = dtEmp;
            cboEmpleado.SelectedIndex = -1;

            if (esEdicion)
            {
                
                cboTipoCafe.SelectedIndex = cboTipoCafe.FindStringExact(tipoCafeEditar);
                cboEmpleado.SelectedIndex = cboEmpleado.FindStringExact(empleadoEditar);
            }
            else
            {
                cboTipoCafe.SelectedIndex = -1;
                cboEmpleado.SelectedIndex = cboEmpleado.FindStringExact(SesionActiva.Codigo);
            }
        }

        private decimal taraCalculada = 0m;
        private decimal kilosNetosCalculados = 0m;
        private string calidadCalculada = "Pendiente";

        private void CamposPasaje_TextChanged(object sender, EventArgs e)
        {
            bool sacosOk = int.TryParse(txtCantidadSacos.Text.Trim(), out int sacos) && sacos > 0;
            bool brutosOk = decimal.TryParse(txtKilosBrutos.Text.Trim(), out decimal brutos) && brutos > 0;

            if (sacosOk)
            {
                taraCalculada = sacos * 0.5m;
                lblTaraSacos.Text = $"{taraCalculada:0.00} kg";
            }
            else
            {
                taraCalculada = 0m;
                lblTaraSacos.Text = "0.00 kg";
            }

            if (sacosOk && brutosOk)
            {
                kilosNetosCalculados = brutos - taraCalculada;
                lblKilosNetos.Text = $"{kilosNetosCalculados:0.00} kg";
                lblKilosNetos.ForeColor = (kilosNetosCalculados > 0) ? Color.White : Color.Salmon;
            }
            else
            {
                kilosNetosCalculados = 0m;
                lblKilosNetos.Text = "0.00 kg";
                lblKilosNetos.ForeColor = Color.White;
            }

            bool humOk = decimal.TryParse(txtHumedad.Text.Trim(), out decimal humedad) && humedad >= 0 && humedad <= 100;
            bool defOk = decimal.TryParse(txtDefectos.Text.Trim(), out decimal defectos) && defectos >= 0 && defectos <= 100;

            if (humOk && defOk)
            {
                Color colorBadge;

                if (humedad >= 10m && humedad <= 12m && defectos <= 3m)
                {
                    calidadCalculada = "Oro";
                    colorBadge = Color.FromArgb(184, 134, 11); 
                }
                else if (humedad >= 10m && humedad <= 13m && defectos <= 7m)
                {
                    calidadCalculada = "Primera";
                    colorBadge = Color.FromArgb(46, 125, 50); 
                }
                else if (humedad <= 14.5m && defectos <= 12m)
                {
                    calidadCalculada = "Segunda";
                    colorBadge = Color.FromArgb(198, 124, 23); 
                }
                else
                {
                    calidadCalculada = "Tercera";
                    colorBadge = Color.FromArgb(158, 42, 43); 
                }

                lblCalidad.Text = calidadCalculada.ToUpper();
                pnlBadgeCalidad.FillColor = colorBadge;
                lblCalidad.BackColor = colorBadge; 
            }
            else
            {
                calidadCalculada = "Pendiente";
                lblCalidad.Text = "PENDIENTE";
                pnlBadgeCalidad.FillColor = Color.FromArgb(46, 29, 26);
                lblCalidad.BackColor = Color.FromArgb(46, 29, 26);
            }
        }
    }
}
