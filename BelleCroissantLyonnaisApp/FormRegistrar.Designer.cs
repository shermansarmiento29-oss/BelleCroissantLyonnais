namespace BelleCroissantLyonnaisApp
{
    partial class FormRegistrar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistrar));
            label1 = new Label();
            textBox1nombre = new TextBox();
            label2 = new Label();
            textBoxcontraseña = new TextBox();
            textBoxApekkido = new TextBox();
            textBoxCorreo = new TextBox();
            textBoxRespuestaseguridad = new TextBox();
            textBoxconfirmarpaswor = new TextBox();
            comboBox1 = new ComboBox();
            checkBoxSub = new CheckBox();
            buttonRegistrar = new Button();
            buttonCancelar = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label8 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 64, 0);
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(65, 65);
            label1.Name = "label1";
            label1.Size = new Size(115, 20);
            label1.TabIndex = 0;
            label1.Text = "Primer nombre";
            // 
            // textBox1nombre
            // 
            textBox1nombre.Location = new Point(72, 88);
            textBox1nombre.Name = "textBox1nombre";
            textBox1nombre.Size = new Size(271, 27);
            textBox1nombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(128, 64, 0);
            label2.Location = new Point(72, 128);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Apellido";
            label2.Click += label2_Click;
            // 
            // textBoxcontraseña
            // 
            textBoxcontraseña.Location = new Point(72, 285);
            textBoxcontraseña.Name = "textBoxcontraseña";
            textBoxcontraseña.Size = new Size(271, 27);
            textBoxcontraseña.TabIndex = 8;
            // 
            // textBoxApekkido
            // 
            textBoxApekkido.Location = new Point(72, 151);
            textBoxApekkido.Name = "textBoxApekkido";
            textBoxApekkido.Size = new Size(271, 27);
            textBoxApekkido.TabIndex = 9;
            // 
            // textBoxCorreo
            // 
            textBoxCorreo.Location = new Point(72, 218);
            textBoxCorreo.Name = "textBoxCorreo";
            textBoxCorreo.Size = new Size(271, 27);
            textBoxCorreo.TabIndex = 10;
            // 
            // textBoxRespuestaseguridad
            // 
            textBoxRespuestaseguridad.Location = new Point(72, 473);
            textBoxRespuestaseguridad.Name = "textBoxRespuestaseguridad";
            textBoxRespuestaseguridad.Size = new Size(271, 27);
            textBoxRespuestaseguridad.TabIndex = 11;
            // 
            // textBoxconfirmarpaswor
            // 
            textBoxconfirmarpaswor.Location = new Point(72, 348);
            textBoxconfirmarpaswor.Name = "textBoxconfirmarpaswor";
            textBoxconfirmarpaswor.Size = new Size(271, 27);
            textBoxconfirmarpaswor.TabIndex = 12;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(72, 407);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(271, 28);
            comboBox1.TabIndex = 13;
            // 
            // checkBoxSub
            // 
            checkBoxSub.AutoSize = true;
            checkBoxSub.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBoxSub.ForeColor = Color.FromArgb(128, 64, 0);
            checkBoxSub.Location = new Point(138, 520);
            checkBoxSub.Name = "checkBoxSub";
            checkBoxSub.Size = new Size(143, 27);
            checkBoxSub.TabIndex = 14;
            checkBoxSub.Text = "sub as la lista ";
            checkBoxSub.UseVisualStyleBackColor = true;
            // 
            // buttonRegistrar
            // 
            buttonRegistrar.BackColor = Color.FromArgb(255, 128, 0);
            buttonRegistrar.FlatStyle = FlatStyle.Popup;
            buttonRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegistrar.ForeColor = SystemColors.HighlightText;
            buttonRegistrar.Location = new Point(341, 575);
            buttonRegistrar.Name = "buttonRegistrar";
            buttonRegistrar.Size = new Size(115, 35);
            buttonRegistrar.TabIndex = 15;
            buttonRegistrar.Text = "👣 Registrar ";
            buttonRegistrar.UseVisualStyleBackColor = false;
            buttonRegistrar.Click += buttonRegistrar_Click;
            // 
            // buttonCancelar
            // 
            buttonCancelar.Location = new Point(504, 575);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(115, 35);
            buttonCancelar.TabIndex = 16;
            buttonCancelar.Text = "Cancelar";
            buttonCancelar.UseVisualStyleBackColor = true;
            buttonCancelar.Click += buttonCancelar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-22, -54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(894, 712);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaShell;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(textBoxRespuestaseguridad);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(textBoxconfirmarpaswor);
            panel1.Controls.Add(checkBoxSub);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBoxcontraseña);
            panel1.Controls.Add(textBoxCorreo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBoxApekkido);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox1nombre);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(276, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(414, 619);
            panel1.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(128, 64, 0);
            label8.Location = new Point(72, 195);
            label8.Name = "label8";
            label8.Size = new Size(56, 20);
            label8.TabIndex = 4;
            label8.Text = "Correo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(128, 64, 0);
            label3.Location = new Point(72, 262);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 5;
            label3.Text = "Contraseña";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(128, 64, 0);
            label4.Location = new Point(72, 323);
            label4.Name = "label4";
            label4.Size = new Size(165, 22);
            label4.TabIndex = 6;
            label4.Text = "Confirmar Contraseña";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(128, 64, 0);
            label5.Location = new Point(72, 384);
            label5.Name = "label5";
            label5.Size = new Size(145, 20);
            label5.TabIndex = 7;
            label5.Text = "Pregutas Seguridad";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(128, 64, 0);
            label6.Location = new Point(75, 448);
            label6.Name = "label6";
            label6.Size = new Size(162, 20);
            label6.TabIndex = 8;
            label6.Text = "Respuestas Seguridad";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.SeaShell;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.SaddleBrown;
            label7.Location = new Point(138, 22);
            label7.Name = "label7";
            label7.Size = new Size(145, 28);
            label7.TabIndex = 15;
            label7.Text = "Crear Cuaneta";
            // 
            // FormRegistrar
            // 
            MaximizeBox = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(702, 643);
            Controls.Add(buttonCancelar);
            Controls.Add(buttonRegistrar);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "FormRegistrar";
            Text = "FormRegistrar";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox textBox1nombre;
        private Label label2;
        private TextBox textBoxcontraseña;
        private TextBox textBoxApekkido;
        private TextBox textBoxCorreo;
        private TextBox textBoxRespuestaseguridad;
        private TextBox textBoxconfirmarpaswor;
        private ComboBox comboBox1;
        private CheckBox checkBoxSub;
        private Button buttonRegistrar;
        private Button buttonCancelar;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label7;
    }
}