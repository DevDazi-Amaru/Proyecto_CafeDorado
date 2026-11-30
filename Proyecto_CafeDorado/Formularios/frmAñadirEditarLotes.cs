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

            if (estadoActual == "Liquidado")
            {
                dtpFechaRecepcion.Enabled = false;
                txtCodigoProductor.Enabled = false;
                cboTipoCafe.Enabled = false;
                cboEmpleado.Enabled = false;
                txtCantidadSacos.Enabled = false;
                txtKilosBrutos.Enabled = false;
                txtHumedad.Enabled = false;
                txtDefectos.Enabled = false;

                btnañadir.Visible = false;
                btnCambiarEstado.Visible = false;
            }
            else if (estadoActual == "Por liquidar")
            {
                btnCambiarEstado.Text = "Anular Lote";
                btnCambiarEstado.FillColor = Color.FromArgb(158, 42, 43); 
            }
            else 
            {
                btnCambiarEstado.Text = "Reactivar Lote";
                btnCambiarEstado.FillColor = Color.FromArgb(46, 125, 50);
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

        private void btnañadir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoProductor.Text) ||
                cboTipoCafe.SelectedValue == null ||
                cboEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Completa el productor, el tipo de café y el empleado receptor.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidadSacos.Text.Trim(), out int sacos) || sacos <= 0)
            {
                MessageBox.Show("Ingresa una cantidad de sacos válida (número entero mayor a 0).", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtKilosBrutos.Text.Trim(), out decimal kilosBrutos) || kilosBrutos <= 0)
            {
                MessageBox.Show("Ingresa un peso en kilos brutos válido mayor a 0.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (kilosNetosCalculados <= 0)
            {
                MessageBox.Show("Los kilos brutos deben ser mayores a la tara de los sacos.", "Peso inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHumedad.Text.Trim(), out decimal humedad) || humedad < 0 || humedad > 100 ||
                !decimal.TryParse(txtDefectos.Text.Trim(), out decimal defectos) || defectos < 0 || defectos > 100 ||
                calidadCalculada == "Pendiente")
            {
                MessageBox.Show("Ingresa porcentajes válidos de humedad y defectos (entre 0 y 100).", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DBHelper db = new DBHelper();

                SqlCommand cmdProd = new SqlCommand("SELECT ProductorID, Estado FROM PRODUCTORES WHERE Codigo = @codigo");
                cmdProd.Parameters.AddWithValue("@codigo", txtCodigoProductor.Text.Trim());
                DataTable dtProd = db.MostrarDatosComando(cmdProd);

                if (dtProd.Rows.Count == 0)
                {
                    MessageBox.Show("El código de productor no existe en la base de datos.", "Productor no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!esEdicion && dtProd.Rows[0]["Estado"].ToString() != "Activo")
                {
                    MessageBox.Show("Ese productor se encuentra inactivo y no puede registrar nuevos lotes.", "Productor inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int productorID = Convert.ToInt32(dtProd.Rows[0]["ProductorID"]);

                Dictionary<string, object> parametros = new Dictionary<string, object>
                {
                    { "@fecha", dtpFechaRecepcion.Value.Date },
                    { "@prodID", productorID },
                    { "@cafeID", Convert.ToInt32(cboTipoCafe.SelectedValue) },
                    { "@empID", Convert.ToInt32(cboEmpleado.SelectedValue) },
                    { "@sacos", sacos },
                    { "@brutos", kilosBrutos },
                    { "@tara", taraCalculada },
                    { "@netos", kilosNetosCalculados },
                    { "@humedad", humedad },
                    { "@defectos", defectos },
                    { "@calidad", calidadCalculada }
                };

                string query;
                if (!esEdicion)
                {
                    query = @"INSERT INTO LOTESCAFE 
                      (Fecha_Recepcion, ProductorID, TipoCafeID, EmpleadoID, CantidadSacos, KilosBruto, TaraSacos, KilosNetos, PorcentHumedad, PorcentDefectos, Calidad, Estado)
                      VALUES 
                      (@fecha, @prodID, @cafeID, @empID, @sacos, @brutos, @tara, @netos, @humedad, @defectos, @calidad, 'Por liquidar')";
                }
                else
                {
                    query = @"UPDATE LOTESCAFE SET 
                      Fecha_Recepcion = @fecha,
                      ProductorID = @prodID,
                      TipoCafeID = @cafeID,
                      EmpleadoID = @empID,
                      CantidadSacos = @sacos,
                      KilosBruto = @brutos,
                      TaraSacos = @tara,
                      KilosNetos = @netos,
                      PorcentHumedad = @humedad,
                      PorcentDefectos = @defectos,
                      Calidad = @calidad
                      //Categoria = @categoria
                      WHERE LoteID = @id";

                    parametros.Add("@id", loteID);
                }

                db.EjecutarComandoSeguro(query, parametros);

                MessageBox.Show(esEdicion ? "Lote actualizado correctamente." : "Lote registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el lote: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            string nuevoEstado = (estadoActual == "Por liquidar") ? "Anulado" : "Por liquidar";

            DialogResult confirmacion = MessageBox.Show(
                $"¿Seguro que deseas cambiar el estado del lote a '{nuevoEstado}'?",
                "Confirmar cambio de estado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    DBHelper db = new DBHelper();
                    string query = "UPDATE LOTESCAFE SET Estado = @estado WHERE LoteID = @id";

                    Dictionary<string, object> parametros = new Dictionary<string, object>
            {
                { "@estado", nuevoEstado },
                { "@id", loteID }
            };

                    db.EjecutarComandoSeguro(query, parametros);

                    MessageBox.Show($"El lote ahora está '{nuevoEstado}'.", "Estado actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cambiar el estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
