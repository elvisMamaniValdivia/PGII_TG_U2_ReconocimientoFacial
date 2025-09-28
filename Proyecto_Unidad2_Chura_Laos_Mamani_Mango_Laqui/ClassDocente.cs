using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Unidad2_Chura_Laos_Mamani_Mango_Laqui
{
    internal class ClassDocente
    {
        // Datos del docente
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Documento { get; set; }

        // Usuario y contraseña
        public string Usuario { get; set; }
        public string Contrasena { get; set; } // en producción usar hash

        public ClassDocente() { }

        // Método para validar login
        public bool ValidarLogin(string usuario, string contrasena)
        {
            return this.Usuario == usuario && this.Contrasena == contrasena;
        }
    }
}
