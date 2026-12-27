using Clases_Logicas;
using System;
using System.Windows.Forms;

namespace BelleCroissantLyonnaisApp
{
    public partial class FormRecuperarcontraseña : Form
    {
        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();
        private string correoEncontrado = "";

        public FormRecuperarcontraseña()
        {
            InitializeComponent();
        }



        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(correoEncontrado))
            {
                MessageBox.Show("Primero busque su correo y confirme la pregunta de seguridad.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox_Respuesta.Text) ||
                string.IsNullOrWhiteSpace(textBoxNuevaContraseña.Text))
            {
                MessageBox.Show("Complete la respuesta y la nueva contraseña.");
                return;
            }

            bool respuestaCorrecta = usuarioDAO.VerificarRespuestaSeguridad(correoEncontrado, textBox_Respuesta.Text.Trim());

            if (!respuestaCorrecta)
            {
                MessageBox.Show("La respuesta de seguridad es incorrecta.");
                return;
            }

            bool actualizada = usuarioDAO.ActualizarContrasena(correoEncontrado, textBoxNuevaContraseña.Text.Trim());

            if (actualizada)
            {
                MessageBox.Show("Contraseña actualizada correctamente. Ya puede iniciar sesión.");
                this.Close();
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar la contraseña. Intente de nuevo.");
            }
        }

        private void buttonbuscar_Click_1(object sender, EventArgs e)
        {
            string correo = textBox_Correo.Text.Trim();

            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Ingrese un correo electrónico.");
                return;
            }

            string pregunta = usuarioDAO.ObtenerPreguntaPorCorreo(correo);

            if (pregunta == null)
            {
                MessageBox.Show("No se encontró ninguna cuenta con ese correo.");
                comboBoxPregunta.Items.Clear();
                correoEncontrado = "";
                return;
            }

            comboBoxPregunta.Items.Clear();
            comboBoxPregunta.Items.Add(pregunta);
            comboBoxPregunta.SelectedIndex = 0;

            correoEncontrado = correo;

            MessageBox.Show("Pregunta encontrada. Responda y establezca su nueva contraseña.");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }
    }
}