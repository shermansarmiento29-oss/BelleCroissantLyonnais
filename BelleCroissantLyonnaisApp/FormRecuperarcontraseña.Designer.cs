namespace BelleCroissantLyonnaisApp
{
    partial class FormRecuperarcontraseña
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecuperarcontraseña));
            textBox_Correo = new TextBox();
            label1 = new Label();
            buttonbuscar = new Button();
            label2 = new Label();
            comboBoxPregunta = new ComboBox();
            label3 = new Label();
            textBox_Respuesta = new TextBox();
            label4 = new Label();
            textBoxNuevaContraseña = new TextBox();
            buttonGuardar = new Button();
            buttoncancelar = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            pictureBox4 = new PictureBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // textBox_Correo
            // 
            textBox_Correo.Location = new Point(64, 124);
            textBox_Correo.Name = "textBox_Correo";
            textBox_Correo.Size = new Size(342, 27);
            textBox_Correo.TabIndex = 0;
            textBox_Correo.Text = "Ingresa tu correo electronico";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 98);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 1;
            label1.Text = "correo";
            // 
            // buttonbuscar
            // 
            buttonbuscar.Location = new Point(186, 171);
            buttonbuscar.Name = "buttonbuscar";
            buttonbuscar.Size = new Size(94, 29);
            buttonbuscar.TabIndex = 2;
            buttonbuscar.Text = "buscar";
            buttonbuscar.UseVisualStyleBackColor = true;
            buttonbuscar.Click += buttonbuscar_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 216);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 3;
            label2.Text = "Pregunta";
            // 
            // comboBoxPregunta
            // 
            comboBoxPregunta.FormattingEnabled = true;
            comboBoxPregunta.Location = new Point(64, 239);
            comboBoxPregunta.Name = "comboBoxPregunta";
            comboBoxPregunta.Size = new Size(339, 28);
            comboBoxPregunta.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 304);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 6;
            label3.Text = "Respuesta";
            // 
            // textBox_Respuesta
            // 
            textBox_Respuesta.Location = new Point(66, 329);
            textBox_Respuesta.Name = "textBox_Respuesta";
            textBox_Respuesta.Size = new Size(337, 27);
            textBox_Respuesta.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(67, 396);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 8;
            label4.Text = "Nueva Contraseña";
            // 
            // textBoxNuevaContraseña
            // 
            textBoxNuevaContraseña.Location = new Point(64, 422);
            textBoxNuevaContraseña.Name = "textBoxNuevaContraseña";
            textBoxNuevaContraseña.Size = new Size(339, 27);
            textBoxNuevaContraseña.TabIndex = 7;
            // 
            // buttonGuardar
            // 
            buttonGuardar.Location = new Point(235, 494);
            buttonGuardar.Name = "buttonGuardar";
            buttonGuardar.Size = new Size(136, 29);
            buttonGuardar.TabIndex = 9;
            buttonGuardar.Text = "Guardar";
            buttonGuardar.UseVisualStyleBackColor = true;
            buttonGuardar.Click += buttonGuardar_Click;
            // 
            // buttoncancelar
            // 
            buttoncancelar.BackColor = Color.DarkOrange;
            buttoncancelar.BackgroundImageLayout = ImageLayout.None;
            buttoncancelar.Location = new Point(70, 494);
            buttoncancelar.Name = "buttoncancelar";
            buttoncancelar.Size = new Size(136, 29);
            buttoncancelar.TabIndex = 10;
            buttoncancelar.Text = "Cancelar";
            buttoncancelar.UseVisualStyleBackColor = false;
            buttoncancelar.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-42, -50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(825, 708);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Linen;
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(buttonGuardar);
            panel1.Controls.Add(textBoxNuevaContraseña);
            panel1.Controls.Add(buttoncancelar);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox_Correo);
            panel1.Controls.Add(buttonbuscar);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox_Respuesta);
            panel1.Controls.Add(comboBoxPregunta);
            panel1.Location = new Point(245, 25);
            panel1.Name = "panel1";
            panel1.Size = new Size(437, 583);
            panel1.TabIndex = 12;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.ImeMode = ImeMode.NoControl;
            pictureBox4.Location = new Point(28, 36);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(54, 31);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 14;
            pictureBox4.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(88, 36);
            label5.Name = "label5";
            label5.Size = new Size(318, 31);
            label5.TabIndex = 13;
            label5.Text = "RECUPERAR CONTRASEÑA";
            // 
            // FormRecuperarcontraseña
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 636);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "FormRecuperarcontraseña";
            Text = "FormOlvidocontraseña";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox_Correo;
        private Label label1;
        private Button buttonbuscar;
        private Label label2;
        private ComboBox comboBoxPregunta;
        private Label label3;
        private TextBox textBox_Respuesta;
        private Label label4;
        private TextBox textBoxNuevaContraseña;
        private Button buttonGuardar;
        private Button buttoncancelar;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label5;
        private PictureBox pictureBox4;
    }
}