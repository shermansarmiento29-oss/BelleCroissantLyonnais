using Clases_Logicas;

namespace BelleCroissantLyonnaisApp
{
    public partial class FormLogin : Form
    {
        public UsuarioDAO userDa = new UsuarioDAO();
        public FormLogin()
        {
            InitializeComponent();
           

        }
        

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

          
            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                lblError.Text = "Debe ingresar correo y contraseña.";
                return;
            }

            
            bool existe = userDa.Login(txtCorreo.Text.Trim(), txtContrasena.Text);

            if (!existe)
            {
                lblError.Text = "Contraseña o correo electrónico incorrectos.";
                return;
            }

            MessageBox.Show("Inicio de sesión exitoso.");


            Formp formp = new Formp();
            formp.Show();

            FormPerfil formPerfil = new FormPerfil(txtCorreo.Text.Trim());
            formPerfil.Show();

            this.Hide();
        }

        private void buttonCrear_cuenta_Click(object sender, EventArgs e)
        {

            FormRegistrar formulario = new FormRegistrar();
            formulario.Show();

            this.Hide();
        }



        private void lnkOlvidoContrasena_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormRecuperarcontraseña formRecuperar = new FormRecuperarcontraseña();
            formRecuperar.Show();
            this.Hide();
        }

        
    }
}
