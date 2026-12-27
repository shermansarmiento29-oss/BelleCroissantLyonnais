using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Clases_Logicas;

namespace TuProyecto
{
    public partial class FormP : Form
    {
        private int idUsuarioLogueado;

        public FormP(int idUsuario)
        {
            InitializeComponent();
            this.idUsuarioLogueado = idUsuario;
        }

        private void FormP_Load(object sender, EventArgs e)
        {
            CargarDireccionPreferida();
        }

        private void CargarDireccionPreferida()
        {
            try
            {
                DireccionDAO direccionDao = new DireccionDAO();
                List<Direccion> listaDirecciones = direccionDao.ObtenerDireccionesPorUsuario(idUsuarioLogueado);

                if (listaDirecciones != null && listaDirecciones.Count > 0)
                {
                    Direccion preferida = listaDirecciones.Find(d => d.EsPreferida);

                    if (preferida != null)
                    {
                        // Muestra únicamente el texto de la dirección favorita
                        label.Text = preferida.DireccionTexto;
                    }
                    else
                    {
                        // Si no tiene ninguna marcada como preferida, muestra la primera por defecto
                        lblDireccion.Text = listaDirecciones[0].DireccionTexto;
                    }
                }
                else
                {
                    lblDireccion.Text = "Sin dirección registrada";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la dirección: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}