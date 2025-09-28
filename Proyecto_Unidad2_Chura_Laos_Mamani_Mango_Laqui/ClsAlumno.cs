using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Unidad2_Chura_Laos_Mamani_Mango_Laqui
{
    public class ClsAlumno
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Documento { get; set; }
        public byte[] Foto { get; set; } // Foto en bytes (para BD)
    }
}
