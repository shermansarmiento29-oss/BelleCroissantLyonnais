namespace BelleCroissantLyonnaisApp
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.LinkLabel lnkOlvidoContrasena;
        private System.Windows.Forms.Button buttonLogin;
        private System.Windows.Forms.Button buttonCrear_cuenta;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            lblError = new Label();
            lnkOlvidoContrasena = new LinkLabel();
            buttonLogin = new Button();
            buttonCrear_cuenta = new Button();
            panel1 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblCorreo
            // 
            resources.ApplyResources(lblCorreo, "lblCorreo");
            lblCorreo.Name = "lblCorreo";
            // 
            // txtCorreo
            // 
            txtCorreo.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(txtCorreo, "txtCorreo");
            txtCorreo.Name = "txtCorreo";
            // 
            // lblContrasena
            // 
            resources.ApplyResources(lblContrasena, "lblContrasena");
            lblContrasena.Name = "lblContrasena";
            // 
            // txtContrasena
            // 
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(txtContrasena, "txtContrasena");
            txtContrasena.Name = "txtContrasena";
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            lblError.ForeColor = Color.Red;
            resources.ApplyResources(lblError, "lblError");
            lblError.Name = "lblError";
            // 
            // lnkOlvidoContrasena
            // 
            resources.ApplyResources(lnkOlvidoContrasena, "lnkOlvidoContrasena");
            lnkOlvidoContrasena.Name = "lnkOlvidoContrasena";
            lnkOlvidoContrasena.TabStop = true;
            lnkOlvidoContrasena.LinkClicked += lnkOlvidoContrasena_LinkClicked;
            // 
            // buttonLogin
            // 
            buttonLogin.BackColor = Color.FromArgb(255, 128, 0);
            buttonLogin.ForeColor = SystemColors.ButtonHighlight;
            resources.ApplyResources(buttonLogin, "buttonLogin");
            buttonLogin.Name = "buttonLogin";
            buttonLogin.UseVisualStyleBackColor = false;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // buttonCrear_cuenta
            // 
            resources.ApplyResources(buttonCrear_cuenta, "buttonCrear_cuenta");
            buttonCrear_cuenta.Name = "buttonCrear_cuenta";
            buttonCrear_cuenta.UseVisualStyleBackColor = true;
            buttonCrear_cuenta.Click += buttonCrear_cuenta_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(lnkOlvidoContrasena);
            panel1.Controls.Add(buttonCrear_cuenta);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(buttonLogin);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(txtCorreo);
            panel1.Controls.Add(txtContrasena);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(lblContrasena);
            panel1.Controls.Add(lblCorreo);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // pictureBox4
            // 
            resources.ApplyResources(pictureBox4, "pictureBox4");
            pictureBox4.Name = "pictureBox4";
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            resources.ApplyResources(pictureBox3, "pictureBox3");
            pictureBox3.Name = "pictureBox3";
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            resources.ApplyResources(pictureBox2, "pictureBox2");
            pictureBox2.Name = "pictureBox2";
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            resources.ApplyResources(pictureBox1, "pictureBox1");
            pictureBox1.Name = "pictureBox1";
            pictureBox1.TabStop = false;
            // 
            // FormLogin
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
    }
}