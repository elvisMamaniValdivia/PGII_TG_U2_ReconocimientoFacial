using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Unidad2_Chura_Laos_Mamani_Mango_Laqui
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            string clave = txtContraseña.Text.Trim();

            if (codigo == "admin" && clave == "1234")
            {
                FrmAdministracion frm = new FrmAdministracion();
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
            
            else
            {
                MessageBox.Show("Código o contraseña incorrectos", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
