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
using System.Globalization;
using System.Text.RegularExpressions;

namespace Proyecto_CafeDorado.Formularios
{
    public partial class frmAñadirEditarProd : Form
    {
        private int productorid = 0;
        private string estadoActual = "Activo";

        public frmAñadirEditarProd()
        {
            InitializeComponent();
            btnAñadirEditar.Text = "Añadir";
            guna2Button1.Visible = false;
        }

        public frmAñadirEditarProd(int id, string cedula, string nombrecompleto, string nombrefinca, string ubicacion, string altitud, string correo, string telefono, string categoria, string estado)
        {
            InitializeComponent();
            this.productorid = id;
            this.estadoActual = estado;
            txtCedula.Text = cedula;
            txtNombre.Text = nombrecompleto;
            txtFinca.Text = nombrefinca;
            txtUbicacion.Text = ubicacion;
            txtAltitud.Text = altitud;
            txtCorreo.Text = correo;
            txtTelefono.Text = telefono;
            txtCategoria.SelectedItem = categoria;
            btnAñadirEditar.Text = "Editar";
            guna2Button1.Visible = true;

            if (estadoActual == "Activo")
            {
                guna2Button1.Text = "Desactivar";
                guna2Button1.FillColor = Color.FromArgb(158, 42, 43); 
            }
            else
            {
                guna2Button1.Text = "Reactivar";
                guna2Button1.FillColor = Color.FromArgb(46, 125, 50); 
            }
        }

        private bool ValidarCampos()
        {
            // CÉDULA: xxx-ddmmaa-xxxxA (mayor de 18 años y fecha válida)
            string cedula = txtCedula.Text.Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(cedula))
            {
                MessageBox.Show("La cédula no puede estar vacía.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }

            // [A-Z] cubre las 26 letras del alfabeto inglés (excluye la Ñ automáticamente)
            if (!Regex.IsMatch(cedula, @"^\d{3}-\d{6}-\d{4}[A-Z]$"))
            {
                MessageBox.Show("Formato de cédula inválido. Ejemplo: 001-150595-0001A", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }

            // Validar fecha de nacimiento (posiciones 4 a 9: ddmmaa) y mayoría de edad
            string fechaStr = cedula.Substring(4, 6);
            int dia = int.Parse(fechaStr.Substring(0, 2));
            int mes = int.Parse(fechaStr.Substring(2, 2));
            int anioCorto = int.Parse(fechaStr.Substring(4, 2));

            int anioActualCorto = DateTime.Today.Year % 100;
            int anioCompleto = (anioCorto <= anioActualCorto) ? (2000 + anioCorto) : (1900 + anioCorto);

            if (!DateTime.TryParseExact($"{dia:D2}/{mes:D2}/{anioCompleto}", "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaNacimiento))
            {
                MessageBox.Show("La fecha de nacimiento en la cédula no es una fecha real.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }

            if (fechaNacimiento.AddYears(18) > DateTime.Today)
            {
                MessageBox.Show("El productor debe ser mayor de 18 años según su cédula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }

            // NOMBRE COMPLETO
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre completo no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // TELÉFONO: +505 xxxx xxxx
            string telefono = txtTelefono.Text.Trim();
            if (!Regex.IsMatch(telefono, @"^\+505 \d{4} \d{4}$"))
            {
                MessageBox.Show("El teléfono debe tener el formato: +505 xxxx xxxx", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            // CORREO: no vacío y que termine en @gmail.com
            string correo = txtCorreo.Text.Trim();
            if (!Regex.IsMatch(correo, @"^[^@\s]+@gmail\.com$", RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Ingrese un correo válido que termine en @gmail.com.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return false;
            }

            // NOMBRE DE LA FINCA
            if (string.IsNullOrWhiteSpace(txtFinca.Text))
            {
                MessageBox.Show("El nombre de la finca no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFinca.Focus();
                return false;
            }

            // UBICACIÓN: texto + ", Departamento" válido de Nicaragua
            string ubicacion = txtUbicacion.Text.Trim();
            string[] departamentosNicaragua = {
            "Boaco", "Carazo", "Chinandega", "Chontales", "Estelí",
            "Granada", "Jinotega", "León", "Madriz", "Managua",
            "Masaya", "Matagalpa", "Nueva Segovia", "Río San Juan", "Rivas",
            "RACCN", "RACCS"
            };

            int ultimaComa = ubicacion.LastIndexOf(',');
            if (string.IsNullOrWhiteSpace(ubicacion) || ultimaComa <= 0 || !ubicacion.Substring(ultimaComa).StartsWith(", "))
            {
                MessageBox.Show("La ubicación debe terminar con ', Departamento' (ejemplo: El Tuma, Matagalpa).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUbicacion.Focus();
                return false;
            }

            string lugar = ubicacion.Substring(0, ultimaComa).Trim();
            string depto = ubicacion.Substring(ultimaComa + 1).Trim();

            // Ignora mayúsculas/minúsculas y tildes (acepta "Leon" o "León")
            var cultura = CultureInfo.GetCultureInfo("es-NI");
            bool deptoValido = departamentosNicaragua.Any(d =>
                string.Compare(d, depto, cultura, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0);

            if (string.IsNullOrWhiteSpace(lugar) || !deptoValido)
            {
                MessageBox.Show("El departamento al final de la ubicación no es un departamento válido de Nicaragua.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUbicacion.Focus();
                return false;
            }

            // ALTITUD: "xxxx mts", mayor a 0 y máximo 2107 mts (Cerro Mogotón)
            string altitud = txtAltitud.Text.Trim();
            Match matchAltitud = Regex.Match(altitud, @"^(\d+)\s+mts$", RegexOptions.IgnoreCase);

            if (!matchAltitud.Success || !int.TryParse(matchAltitud.Groups[1].Value, out int metros) || metros <= 0 || metros > 2107)
            {
                MessageBox.Show("La altitud debe ir en formato '1200 mts' y estar entre 1 y 2107 mts.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAltitud.Focus();
                return false;
            }

            // CATEGORÍA 
            if (txtCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoria.Focus();
                return false;
            }

            return true;
        }

        private void btnAñadirEditar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return; 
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
                    this.DialogResult = DialogResult.OK;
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
                    this.DialogResult = DialogResult.OK; 
                    this.Close();
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string nuevoEstado = (estadoActual == "Activo") ? "Inactivo" : "Activo";
            string accion = (nuevoEstado == "Inactivo") ? "desactivar" : "reactivar";

            DialogResult confirmacion = MessageBox.Show(
                $"¿Seguro que deseas {accion} a este productor?",
                "Confirmar cambio de estado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes) return;

            string query = "UPDATE Productores SET Estado = @estado WHERE ProductorID = @id";

            var parametros = new Dictionary<string, object>
    {
        { "@estado", nuevoEstado },
        { "@id", this.productorid }
    };

            DBHelper dbHelper = new DBHelper();
            bool exito = dbHelper.EjecutarComandoSeguro(query, parametros);

            if (exito)
            {
                MessageBox.Show($"Productor marcado como {nuevoEstado} correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Dispara el refresco respetando tu filtro actual
                this.Close();
            }
        }
    }
}
