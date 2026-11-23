using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_CafeDorado.Formularios
{
    public partial class frmAñadirEditarProd : Form
    {
        private int productorid = 0;

        public frmAñadirEditarProd()
        {
            InitializeComponent();
        }

        public frmAñadirEditarProd(int id, string cedula, string nombrecompleto, string nombrefinca, string ubicacion, string altitud, string correo, string telefono, string categoria)
        {
            InitializeComponent();
            this.productorid = id;
            txtCedula = cedula;
            txtNombre = nombrecompleto;
            txtFinca = nombrefinca;
            txtUbicacion = ubicacion;
            txtAltitud = altitud;
            txtCorreo = correo;
            txtTelefono = telefono;
            txtCategoria.SelectedItem = categoria;
            
        }

        private void btnAñadirEditar_Click(object sender, EventArgs e)
        {
            if (productorid == 0)
            {
                string cedula = txtCedula;
                string nombre = txtNombre;
                string telefono = txtTelefono;
                string correo = txtCorreo;
                string finca = txtFinca;
                string ubicacion = txtUbicacion;
                string altitud = txtAltitud;
                string categoria = txtCategoria.SelectedItem();

                string query = "INSERT INTO PRODUCTORES VALUES(@cedula, @nombre, @finca, @ubicacion, @altitud, @correo, @telefono, @categoria);"
                var parametros = new Dictionary<string, object>
                {
                    { "@cedula", txtCedula.Text.Trim() },
                    { "@nombre", txtNombre.Text.Trim() },
                    { "@finca", txtFinca.Text.Trim() },
                    { "@ubicacion", txtUbicacion.Text.Trim() },
                    { "@altitud", Convert.ToInt32(txtAltitud.Text.Trim()) },
                    { "@categoria", cboCategoria.SelectedItem.ToString() }
                };
                DBHelper dbHelper = new DBHelper();
                bool exito = dbHelper.EjecutarComandoSeguro(query, parametros);

                if (exito)
                {
                    MessageBox.Show("Productor guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            else
            {
                string query = @"UPDATE Productores 
                 SET Cedula = @cedula, 
                     Nombre_Completo = @nombre, 
                     Nombre_Finca = @finca, 
                     Ubicacion = @ubicacion, 
                     Altitud = @altitud, 
                     Correo = @correo,
                     Telefono = @telefono
                     Categoria = @categoria
                 WHERE ProductorID = @id";

                var parametros = new Dictionary<string, object>
                {
                    { "@cedula", txtCedula.Text.Trim() },
                    { "@nombre", txtNombre.Text.Trim() },
                    { "@finca", txtFinca.Text.Trim() },
                    { "@ubicacion", txtUbicacion.Text.Trim() },
                    { "@altitud", txtAltitud.Text.Trim()},
                    { "@correo", txtCorreo.Text.Trim() },
                    { "@telefono", txtTelefono.Text.Trim() },
                    { "@categoria", txtCategoria.SelectedItem.ToString() },
                    { "@id", this.idProductor }
                };

                DBHelper dbHelper = new DBHelper();
                bool exito = dbHelper.EjecutarComandoSeguro(query, parametros);

                if (exito)
                {
                    MessageBox.Show("Productor actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }
    }
}
