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
    public partial class FrmAdministracion : Form
    {
        public FrmAdministracion()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // pnlRegistrarDocente.Visible = true;
        }

        private void btnRegistrarAlumno_Click(object sender, EventArgs e)
        {
            // Crear y mostrar FrmAlumno
            FrmAlumno frmAlumno = new FrmAlumno();
            frmAlumno.Show(); // o ShowDialog() si quieres que bloquee FrmAdministracion

        }
    }
}
