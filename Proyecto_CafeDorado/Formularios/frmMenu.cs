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
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Está seguro de que desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            if (SesionActiva.Rol == "Administrador")
            {
                btnAdmin.Visible = true;
            }
            else
            {
                btnAdmin.Visible = false;
            }

            AbrirFormularioEnPanel(new frmInicio());
        }
        
        private void AbrirFormularioEnPanel(Form formHijo)
        {
            if (this.panelPrincipal.Controls.Count > 0)
                this.panelPrincipal.Controls.RemoveAt(0);
            Form fh = formHijo as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.panelPrincipal.Controls.Add(fh);
            this.panelPrincipal.Tag = fh;
            fh.Show();
        }

        private void btnProductores_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new frmProductores());
        }

        private void btnRecep_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new frmRecepciones());
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            btnProductores.Checked = false;
            btnRecep.Checked = false;
            btnPagos.Checked = false;
            btnUtilidades.Checked = false;
            btnAcercaDe.Checked = false;
            btnAdmin.Checked = false;

            AbrirFormularioEnPanel(new frmInicio());
        }
    }
}
