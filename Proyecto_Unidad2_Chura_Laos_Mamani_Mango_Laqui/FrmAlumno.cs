using System;
using System.IO;                    // para MemoryStream
using System.Drawing;               // para Image y Bitmap
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using Proyecto_Unidad2_Chura_Laos_Mamani_Mango_Laqui;

namespace Proyecto_Unidad2_Chura_Laos_Mamani_Mango_Laqui
{
    public partial class FrmAlumno : Form
    {
        // Variables para la cámara
        private FilterInfoCollection dispositivos;   // lista de cámaras disponibles
        private VideoCaptureDevice fuenteVideo;      // la cámara seleccionada

        public FrmAlumno()
        {
            InitializeComponent();
            pnlRegistrarAlumno.Visible = true;
            pnlRegistrarAlumno.BringToFront();
        }

        private void FrmAlumno_Load(object sender, EventArgs e)
        {
            try
            {
                // obtiene la lista de cámaras disponibles
                dispositivos = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                if (dispositivos.Count > 0)
                {
                    // inicia automáticamente la primera cámara
                    IniciarCamara(0);
                }
                else
                {
                    MessageBox.Show("No se encontraron cámaras conectadas");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar cámaras: " + ex.Message);
            }
        }

        private void IniciarCamara(int index)
        {
            try
            {
                if (dispositivos == null || dispositivos.Count == 0) return;

                // Detener si ya había una cámara corriendo
                if (fuenteVideo != null && fuenteVideo.IsRunning)
                {
                    fuenteVideo.SignalToStop();
                    fuenteVideo.WaitForStop();
                }

                fuenteVideo = new VideoCaptureDevice(dispositivos[index].MonikerString);
                fuenteVideo.NewFrame += (s, e) =>
                {
                    // liberar imagen anterior para evitar memory leaks
                    if (pbFoto.Image != null)
                        pbFoto.Image.Dispose();

                    pbFoto.Image = (Bitmap)e.Frame.Clone();
                };
                fuenteVideo.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar la cámara: " + ex.Message);
            }
        }

        private byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;

            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtDocumento.Text) ||
                pbFoto.Image == null)
            {
                MessageBox.Show("Debe completar todos los campos y tomar una foto");
                return;
            }

            // Crear el objeto alumno
            ClsAlumno alumno = new ClsAlumno
            {
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Apellidos = txtApellidos.Text,
                Documento = txtDocumento.Text,
                Foto = ImageToByteArray(pbFoto.Image)
            };

            // Aquí puedes guardar alumno en BD
            MessageBox.Show($"Alumno {alumno.Nombre} creado correctamente");
        }

        private void FrmAlumno_FormClosing(object sender, FormClosingEventArgs e)
        {
            // liberar la cámara al cerrar
            if (fuenteVideo != null && fuenteVideo.IsRunning)
            {
                fuenteVideo.SignalToStop();
                fuenteVideo.WaitForStop();
            }
        }
    }
}

