using Clases_Logicas;
using System;
using System.Windows.Forms;
using System.IO;

namespace BelleCroissantLyonnaisApp
{
    public partial class FormPerfil : Form
    {
        private readonly PedidoDAO pedidoDAO = new PedidoDAO();
        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();
        private readonly string correoUsuario;
        private readonly DireccionDAO direccionDAO = new DireccionDAO();
        private List<Direccion> direccionesActuales = new List<Direccion>();
        private int idUsuarioActual;
        private string rutaImagenSeleccionada = "";
        private Usuario usuarioActual;

        public FormPerfil(string correo)
        {
            InitializeComponent();
            correoUsuario = correo;
            CargarDatosUsuario();
            CargarDirecciones();
            CargarPedidos();
            this.usuarioActual = usuarioActual;
        }

        private void CargarDirecciones()
        {
            Usuario usuario = usuarioDAO.ObtenerUsuarioPorCorreo(correoUsuario);
            idUsuarioActual = usuario.IdUsuario;

            if (usuario == null)
            {
                MessageBox.Show($"No se encontró un usuario con el correo: '{correoUsuario}'. Verifique que coincida exactamente con el que está en la base de datos.");
                return;
            }

            idUsuarioActual = usuario.IdUsuario;

            direccionesActuales = direccionDAO.ObtenerDireccionesPorUsuario(idUsuarioActual);

            listBoxDirecciones.Items.Clear();
            foreach (var d in direccionesActuales)
            {
                string estrella = d.EsPreferida ? "⭐ " : "";
                listBoxDirecciones.Items.Add($"{estrella}{d.Etiqueta}: {d.DireccionTexto}, {d.Ciudad}");
            }
        }

        private void listBoxDirecciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBoxDirecciones.SelectedIndex;
            if (index == -1) return;

            Direccion seleccionada = direccionesActuales[index];
            txtDireccionTexto.Text = seleccionada.DireccionTexto;
            txtCodigoPostal.Text = seleccionada.CodigoPostal;
            txtCiudad.Text = seleccionada.Ciudad;
            txtPais.Text = seleccionada.Pais;
            txtEtiqueta.Text = seleccionada.Etiqueta;
            chkEsPreferida.Checked = seleccionada.EsPreferida;
        }


        private void CargarDatosUsuario()
        {
            Usuario usuario = usuarioDAO.ObtenerUsuarioPorCorreo(correoUsuario);

            usuarioActual = usuario;

            txtNombre.Text = usuarioActual.Nombre;
            txtApellido.Text = usuarioActual.Apellido;
            txtCorreo.Text = usuarioActual.Correo;
            txtTelefono.Text = usuarioActual.Telefono;
            chkSuscripcion.Checked = usuarioActual.Suscripcion;

            string rutaPredeterminada = Path.Combine(
                Application.StartupPath,
                "Imagen",
                "imagen usuario.jpg");

            if (!string.IsNullOrWhiteSpace(usuarioActual.Imagen) &&
                File.Exists(usuarioActual.Imagen))
            {
                pictureBoxPerfil.Image = Image.FromFile(usuarioActual.Imagen);
            }
            else if (File.Exists(rutaPredeterminada))
            {
                pictureBoxPerfil.Image = Image.FromFile(rutaPredeterminada);
            }

            pictureBoxPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CargarDatosUsuario(); // descarta cambios, recarga los datos originales


            this.Close();


            FormLogin formulario = new FormLogin();
            formulario.Show();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                lblMensaje.Text = "Nombre y apellido son obligatorios.";
                return;
            }
            if (!string.IsNullOrEmpty(rutaImagenSeleccionada))
            {
                usuarioActual.Imagen = rutaImagenSeleccionada;
            }


            int idMetodo = 0;
            var metodos = usuarioDAO.ObtenerMetodosEntrega();
            foreach (var m in metodos)
            {
                if (radioRecogida.Checked && m.NombreMetodo == "Recogida") idMetodo = m.IdMetodoEntrega;
                if (radioEntrega.Checked && m.NombreMetodo == "Entrega") idMetodo = m.IdMetodoEntrega;
            }

            Usuario usuarioActualizado = new Usuario
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Correo = correoUsuario,
                Telefono = txtTelefono.Text.Trim(),
                Imagen = string.IsNullOrEmpty(rutaImagenSeleccionada) ? usuarioActual.Imagen : rutaImagenSeleccionada,
                Suscripcion = chkSuscripcion.Checked,
                IdMetodoEntrega = idMetodo
            };

            bool actualizado = usuarioDAO.ActualizarPerfil(usuarioActualizado);

            if (actualizado)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Perfil actualizado correctamente.";
            }
            else
            {
                lblMensaje.Text = "No se pudo actualizar el perfil.";
            }
        }

        private void btnAgregarDireccion_Click(object sender, EventArgs e)
        {
           // MessageBox.Show("idUsuarioActual es: " + idUsuarioActual);

            if (string.IsNullOrWhiteSpace(txtDireccionTexto.Text) ||
                string.IsNullOrWhiteSpace(txtCodigoPostal.Text) ||
                string.IsNullOrWhiteSpace(txtCiudad.Text) ||
                string.IsNullOrWhiteSpace(txtPais.Text))
            {
                MessageBox.Show("Complete todos los campos de la dirección.");
                return;
            }

            Direccion nueva = new Direccion
            {
                DireccionTexto = txtDireccionTexto.Text.Trim(),
                CodigoPostal = txtCodigoPostal.Text.Trim(),
                Ciudad = txtCiudad.Text.Trim(),
                Pais = txtPais.Text.Trim(),
                Etiqueta = txtEtiqueta.Text.Trim(),
                EsPreferida = chkEsPreferida.Checked
            };

            bool agregada = direccionDAO.AgregarDireccion(idUsuarioActual, nueva);

            if (agregada)
            {
                MessageBox.Show("Dirección agregada.");
                LimpiarCamposDireccion();
                CargarDirecciones();
            }
            else
            {
                MessageBox.Show("No se pudo agregar la dirección.");
            }
        }




        private void LimpiarCamposDireccion()
        {
            txtDireccionTexto.Clear();
            txtCodigoPostal.Clear();
            txtCiudad.Clear();
            txtPais.Clear();
            txtEtiqueta.Clear();
            chkEsPreferida.Checked = false;
        }

        private void btnGuardarDireccion_Click_1(object sender, EventArgs e)
        {

            int index = listBoxDirecciones.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Seleccione una dirección de la lista para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDireccionTexto.Text) ||
                string.IsNullOrWhiteSpace(txtCodigoPostal.Text) ||
                string.IsNullOrWhiteSpace(txtCiudad.Text) ||
                string.IsNullOrWhiteSpace(txtPais.Text))
            {
                MessageBox.Show("Complete todos los campos de la dirección.");
                return;
            }

            Direccion seleccionada = direccionesActuales[index];
            seleccionada.DireccionTexto = txtDireccionTexto.Text.Trim();
            seleccionada.CodigoPostal = txtCodigoPostal.Text.Trim();
            seleccionada.Ciudad = txtCiudad.Text.Trim();
            seleccionada.Pais = txtPais.Text.Trim();

            bool actualizada = direccionDAO.ActualizarDireccion(seleccionada);

            // Si marcaron/desmarcaron "preferida", actualizarlo aparte
            if (chkEsPreferida.Checked && !seleccionada.EsPreferida)
            {
                direccionDAO.MarcarComoPreferida(idUsuarioActual, seleccionada.IdUsuarioDireccion);
            }

            if (actualizada)
            {
                MessageBox.Show("Dirección actualizada.");
                LimpiarCamposDireccion();
                CargarDirecciones();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar la dirección.");
            }
        }

        private void btnEliminarDireccion_Click_1(object sender, EventArgs e)
        {
            int index = listBoxDirecciones.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Seleccione una dirección de la lista para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea eliminar esta dirección?",
                "Confirmar eliminación");

            if (confirmacion == DialogResult.Yes) return;

            Direccion seleccionada = direccionesActuales[index];
            bool eliminada = direccionDAO.EliminarDireccion(seleccionada.IdUsuarioDireccion, seleccionada.IdDireccion);

            if (eliminada)
            {
                MessageBox.Show("Dirección eliminada.");
                LimpiarCamposDireccion();
                CargarDirecciones();

            }
            else
            {
                MessageBox.Show("No se pudo eliminar la dirección.");
            }
        }
        private void CargarPedidos()
        
        {
            var pedidos = pedidoDAO.ObtenerPedidosPorUsuario(idUsuarioActual);
            dataGridView1.DataSource = pedidos;

            // Renombra las columnas para que se vean en español, más claras
            if (dataGridView1.Columns["IdPedido"] != null)
                dataGridView1.Columns["IdPedido"].HeaderText = "ID Pedido";
            if (dataGridView1.Columns["FechaPedido"] != null)
            {
                dataGridView1.Columns["FechaPedido"].HeaderText = "Fecha";
                dataGridView1.Columns["FechaPedido"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dataGridView1.Columns["Total"] != null)
            {
                dataGridView1.Columns["Total"].HeaderText = "Total";
                dataGridView1.Columns["Total"].DefaultCellStyle.Format = "C";
            }
            if (dataGridView1.Columns["NombreEstado"] != null)
                dataGridView1.Columns["NombreEstado"].HeaderText = "Estado";
        }
        

        private void buttonImagen_Click(object sender, EventArgs e)
        {

            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                rutaImagenSeleccionada = abrir.FileName;
                pictureBoxPerfil.Image = Image.FromFile(rutaImagenSeleccionada);
                pictureBoxPerfil.SizeMode = PictureBoxSizeMode.StretchImage;

            }
        }

        private void pictureBoxPerfil_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                rutaImagenSeleccionada = abrir.FileName;
                pictureBoxPerfil.Image = Image.FromFile(rutaImagenSeleccionada);
                pictureBoxPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void FormPerfil_Load(object sender, EventArgs e)
        {
            if (usuarioActual.IdMetodoEntrega == 1)
            {
                radioRecogida.Checked = true;
            }
            else if (usuarioActual.IdMetodoEntrega == 2)
            {
                radioEntrega.Checked = true;
            }
            if (!string.IsNullOrEmpty(usuarioActual.Imagen) && File.Exists(usuarioActual.Imagen))
            {
                pictureBoxPerfil.Image = Image.FromFile(usuarioActual.Imagen);
            }
           // string ruta = Path.Combine(Application.StartupPath.Imagen)
        }
    }

}