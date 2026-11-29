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
            txtCedula.Text = cedula;
            txtNombre.Text = nombrecompleto;
            txtFinca.Text = nombrefinca;
            txtUbicacion.Text = ubicacion;
            txtAltitud.Text = altitud;
            txtCorreo.Text = correo;
            txtTelefono.Text = telefono;
            txtCategoria.SelectedItem = categoria;
            
        }

        private void btnAñadirEditar_Click(object sender, EventArgs e)
        {
            if (productorid == 0)
            {
                string cedula = txtCedula.Text;
                string nombre = txtNombre.Text;
                string telefono = txtTelefono.Text;
                string correo = txtCorreo.Text;
                string finca = txtFinca.Text;
                string ubicacion = txtUbicacion.Text;
                string altitud = txtAltitud.Text;
                string categoria = txtCategoria.SelectedItem.ToString();

                string query = "INSERT INTO PRODUCTORES VALUES(@cedula, @nombre, @finca, @ubicacion, @altitud, @correo, @telefono, @categoria, 'Activo');";
                var parametros = new Dictionary<string, object>
                {
                    { "@cedula", txtCedula.Text.Trim() },
                    { "@nombre", txtNombre.Text.Trim() },
                    { "@finca", txtFinca.Text.Trim() },
                    { "@ubicacion", txtUbicacion.Text.Trim() },
                    { "@altitud", txtAltitud.Text.Trim() },
                    { "@correo", txtCorreo.Text.Trim() },
                    { "@telefono", txtTelefono.Text.Trim() },
                    { "@categoria", txtCategoria.SelectedItem.ToString() }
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
                    { "@id", this.productorid }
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

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
