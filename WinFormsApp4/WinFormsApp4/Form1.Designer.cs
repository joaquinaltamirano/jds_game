namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_Participar = new Button();
            label_relatoPrincipal = new Label();
            label_relatoSecundario = new Label();
            tiempo_relatoPrincipal = new Label();
            tiempo_relatoSecundario = new Label();
            pantallaPrincipal = new Panel();
            jugar_again = new Button();
            pictureBox1 = new PictureBox();
            tiempo = new Label();
            marcador = new Panel();
            guion = new Label();
            equipoVisitante_resultado = new Label();
            equipoLocal_resultado = new Label();
            equipoVisitante_nombre = new Label();
            equipoLocal_nombre = new Label();
            label1 = new Label();
            panel1 = new Panel();
            btn_jugarPartido = new Button();
            QTE_TIRO = new Panel();
            btn_fallarMarcar = new Button();
            btn_Marcar = new Button();
            QTE_REGATE = new Panel();
            btn_fallarRegate = new Button();
            btn_Regatear = new Button();
            timerPartido = new System.Windows.Forms.Timer(components);
            timerEventos = new System.Windows.Forms.Timer(components);
            pantallaPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            marcador.SuspendLayout();
            panel1.SuspendLayout();
            QTE_TIRO.SuspendLayout();
            QTE_REGATE.SuspendLayout();
            SuspendLayout();
            // 
            // btn_Participar
            // 
            btn_Participar.BackColor = Color.Gray;
            btn_Participar.Enabled = false;
            btn_Participar.FlatStyle = FlatStyle.Flat;
            btn_Participar.Location = new Point(28, 299);
            btn_Participar.Name = "btn_Participar";
            btn_Participar.Size = new Size(217, 29);
            btn_Participar.TabIndex = 0;
            btn_Participar.Text = "Esperando jugada...";
            btn_Participar.UseVisualStyleBackColor = false;
            btn_Participar.Click += btn_Participar_Click;
            // 
            // label_relatoPrincipal
            // 
            label_relatoPrincipal.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_relatoPrincipal.Location = new Point(45, 196);
            label_relatoPrincipal.MaximumSize = new Size(200, 0);
            label_relatoPrincipal.Name = "label_relatoPrincipal";
            label_relatoPrincipal.Size = new Size(200, 53);
            label_relatoPrincipal.TabIndex = 1;
            label_relatoPrincipal.Text = "RELATO PRINCIPAL";
            // 
            // label_relatoSecundario
            // 
            label_relatoSecundario.AutoSize = true;
            label_relatoSecundario.Location = new Point(48, 173);
            label_relatoSecundario.Name = "label_relatoSecundario";
            label_relatoSecundario.Size = new Size(102, 15);
            label_relatoSecundario.TabIndex = 2;
            label_relatoSecundario.Text = "Relato Secundario";
            // 
            // tiempo_relatoPrincipal
            // 
            tiempo_relatoPrincipal.AutoSize = true;
            tiempo_relatoPrincipal.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tiempo_relatoPrincipal.Location = new Point(8, 190);
            tiempo_relatoPrincipal.Name = "tiempo_relatoPrincipal";
            tiempo_relatoPrincipal.Size = new Size(39, 25);
            tiempo_relatoPrincipal.TabIndex = 3;
            tiempo_relatoPrincipal.Text = "00'";
            // 
            // tiempo_relatoSecundario
            // 
            tiempo_relatoSecundario.AutoSize = true;
            tiempo_relatoSecundario.Location = new Point(14, 173);
            tiempo_relatoSecundario.Name = "tiempo_relatoSecundario";
            tiempo_relatoSecundario.Size = new Size(22, 15);
            tiempo_relatoSecundario.TabIndex = 4;
            tiempo_relatoSecundario.Text = "00'";
            // 
            // pantallaPrincipal
            // 
            pantallaPrincipal.BorderStyle = BorderStyle.Fixed3D;
            pantallaPrincipal.Controls.Add(jugar_again);
            pantallaPrincipal.Controls.Add(btn_Participar);
            pantallaPrincipal.Controls.Add(pictureBox1);
            pantallaPrincipal.Controls.Add(tiempo);
            pantallaPrincipal.Controls.Add(marcador);
            pantallaPrincipal.Controls.Add(label_relatoPrincipal);
            pantallaPrincipal.Controls.Add(tiempo_relatoSecundario);
            pantallaPrincipal.Controls.Add(tiempo_relatoPrincipal);
            pantallaPrincipal.Controls.Add(label_relatoSecundario);
            pantallaPrincipal.Location = new Point(66, 12);
            pantallaPrincipal.Name = "pantallaPrincipal";
            pantallaPrincipal.Size = new Size(274, 399);
            pantallaPrincipal.TabIndex = 5;
            pantallaPrincipal.Visible = false;
            // 
            // jugar_again
            // 
            jugar_again.BackColor = Color.Gray;
            jugar_again.Enabled = false;
            jugar_again.FlatStyle = FlatStyle.Flat;
            jugar_again.Location = new Point(28, 334);
            jugar_again.Name = "jugar_again";
            jugar_again.Size = new Size(217, 29);
            jugar_again.TabIndex = 8;
            jugar_again.Text = "Volver a Jugar";
            jugar_again.UseVisualStyleBackColor = false;
            jugar_again.Click += jugar_again_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(4, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(24, 29);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // tiempo
            // 
            tiempo.AutoSize = true;
            tiempo.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tiempo.Location = new Point(28, 17);
            tiempo.Name = "tiempo";
            tiempo.Size = new Size(50, 32);
            tiempo.TabIndex = 6;
            tiempo.Text = "00'";
            // 
            // marcador
            // 
            marcador.BorderStyle = BorderStyle.FixedSingle;
            marcador.Controls.Add(guion);
            marcador.Controls.Add(equipoVisitante_resultado);
            marcador.Controls.Add(equipoLocal_resultado);
            marcador.Controls.Add(equipoVisitante_nombre);
            marcador.Controls.Add(equipoLocal_nombre);
            marcador.Location = new Point(118, 14);
            marcador.Name = "marcador";
            marcador.Size = new Size(144, 37);
            marcador.TabIndex = 5;
            // 
            // guion
            // 
            guion.AutoSize = true;
            guion.Font = new Font("Brick Records", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guion.Location = new Point(64, 9);
            guion.Name = "guion";
            guion.Size = new Size(17, 19);
            guion.TabIndex = 4;
            guion.Text = "-";
            // 
            // equipoVisitante_resultado
            // 
            equipoVisitante_resultado.AutoSize = true;
            equipoVisitante_resultado.Font = new Font("Brick Records", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            equipoVisitante_resultado.Location = new Point(82, 11);
            equipoVisitante_resultado.Name = "equipoVisitante_resultado";
            equipoVisitante_resultado.Size = new Size(20, 19);
            equipoVisitante_resultado.TabIndex = 3;
            equipoVisitante_resultado.Text = "0";
            // 
            // equipoLocal_resultado
            // 
            equipoLocal_resultado.AutoSize = true;
            equipoLocal_resultado.Font = new Font("Brick Records", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            equipoLocal_resultado.Location = new Point(46, 11);
            equipoLocal_resultado.Name = "equipoLocal_resultado";
            equipoLocal_resultado.Size = new Size(20, 19);
            equipoLocal_resultado.TabIndex = 2;
            equipoLocal_resultado.Text = "0";
            // 
            // equipoVisitante_nombre
            // 
            equipoVisitante_nombre.AutoSize = true;
            equipoVisitante_nombre.Font = new Font("Brick Records", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            equipoVisitante_nombre.Location = new Point(103, 11);
            equipoVisitante_nombre.Name = "equipoVisitante_nombre";
            equipoVisitante_nombre.Size = new Size(39, 19);
            equipoVisitante_nombre.TabIndex = 1;
            equipoVisitante_nombre.Text = "VIS";
            // 
            // equipoLocal_nombre
            // 
            equipoLocal_nombre.AutoSize = true;
            equipoLocal_nombre.Font = new Font("Brick Records", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            equipoLocal_nombre.Location = new Point(1, 11);
            equipoLocal_nombre.Name = "equipoLocal_nombre";
            equipoLocal_nombre.Size = new Size(44, 19);
            equipoLocal_nombre.TabIndex = 0;
            equipoLocal_nombre.Text = "LOC";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(-1, -2);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 8;
            label1.Text = "label1";
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_jugarPartido);
            panel1.Location = new Point(66, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 431);
            panel1.TabIndex = 7;
            // 
            // btn_jugarPartido
            // 
            btn_jugarPartido.Location = new Point(53, 197);
            btn_jugarPartido.Name = "btn_jugarPartido";
            btn_jugarPartido.Size = new Size(177, 29);
            btn_jugarPartido.TabIndex = 7;
            btn_jugarPartido.Text = "JUGAR PARTIDO";
            btn_jugarPartido.UseVisualStyleBackColor = true;
            btn_jugarPartido.Click += btn_jugarPartido_Click;
            // 
            // QTE_TIRO
            // 
            QTE_TIRO.BorderStyle = BorderStyle.Fixed3D;
            QTE_TIRO.Controls.Add(btn_fallarMarcar);
            QTE_TIRO.Controls.Add(btn_Marcar);
            QTE_TIRO.Location = new Point(381, 114);
            QTE_TIRO.Name = "QTE_TIRO";
            QTE_TIRO.Size = new Size(277, 82);
            QTE_TIRO.TabIndex = 9;
            QTE_TIRO.Visible = false;
            // 
            // btn_fallarMarcar
            // 
            btn_fallarMarcar.Location = new Point(151, 25);
            btn_fallarMarcar.Name = "btn_fallarMarcar";
            btn_fallarMarcar.Size = new Size(79, 29);
            btn_fallarMarcar.TabIndex = 10;
            btn_fallarMarcar.Text = "FALLAR";
            btn_fallarMarcar.UseVisualStyleBackColor = true;
            btn_fallarMarcar.Click += btn_fallarMarcar_Click;
            // 
            // btn_Marcar
            // 
            btn_Marcar.Location = new Point(27, 25);
            btn_Marcar.Name = "btn_Marcar";
            btn_Marcar.Size = new Size(79, 29);
            btn_Marcar.TabIndex = 9;
            btn_Marcar.Text = "MARCAR";
            btn_Marcar.UseVisualStyleBackColor = true;
            btn_Marcar.Click += btn_Marcar_Click;
            // 
            // QTE_REGATE
            // 
            QTE_REGATE.BorderStyle = BorderStyle.Fixed3D;
            QTE_REGATE.Controls.Add(btn_fallarRegate);
            QTE_REGATE.Controls.Add(btn_Regatear);
            QTE_REGATE.Location = new Point(381, 29);
            QTE_REGATE.Name = "QTE_REGATE";
            QTE_REGATE.Size = new Size(274, 79);
            QTE_REGATE.TabIndex = 8;
            QTE_REGATE.Visible = false;
            // 
            // btn_fallarRegate
            // 
            btn_fallarRegate.Location = new Point(146, 21);
            btn_fallarRegate.Name = "btn_fallarRegate";
            btn_fallarRegate.Size = new Size(79, 29);
            btn_fallarRegate.TabIndex = 10;
            btn_fallarRegate.Text = "FALLAR";
            btn_fallarRegate.UseVisualStyleBackColor = true;
            btn_fallarRegate.Click += btn_fallarRegate_Click;
            // 
            // btn_Regatear
            // 
            btn_Regatear.Location = new Point(24, 21);
            btn_Regatear.Name = "btn_Regatear";
            btn_Regatear.Size = new Size(79, 29);
            btn_Regatear.TabIndex = 9;
            btn_Regatear.Text = "REGATEAR";
            btn_Regatear.UseVisualStyleBackColor = true;
            btn_Regatear.Click += btn_Regatear_Click;
            // 
            // timerPartido
            // 
            timerPartido.Interval = 500;
            timerPartido.Tick += timerPartido_Tick;
            // 
            // timerEventos
            // 
            timerEventos.Interval = 2600;
            timerEventos.Tick += timerEventos_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(709, 450);
            Controls.Add(label1);
            Controls.Add(QTE_TIRO);
            Controls.Add(panel1);
            Controls.Add(QTE_REGATE);
            Controls.Add(pantallaPrincipal);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            pantallaPrincipal.ResumeLayout(false);
            pantallaPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            marcador.ResumeLayout(false);
            marcador.PerformLayout();
            panel1.ResumeLayout(false);
            QTE_TIRO.ResumeLayout(false);
            QTE_REGATE.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Participar;
        private Label label_relatoPrincipal;
        private Label label_relatoSecundario;
        private Label tiempo_relatoPrincipal;
        private Label tiempo_relatoSecundario;
        private Panel pantallaPrincipal;
        private Panel marcador;
        private Label tiempo;
        private Panel panel1;
        private Button btn_jugarPartido;
        public System.Windows.Forms.Timer timerPartido;
        private System.Windows.Forms.Timer timerEventos;
        private Panel QTE_REGATE;
        private Panel QTE_TIRO;
        private Button btn_fallarMarcar;
        private Button btn_Marcar;
        private Button btn_fallarRegate;
        private Button btn_Regatear;
        private Label label1;
        private Label equipoLocal_nombre;
        private PictureBox pictureBox1;
        private Label guion;
        private Label equipoVisitante_resultado;
        private Label equipoLocal_resultado;
        private Label equipoVisitante_nombre;
        private Button jugar_again;
    }
}
