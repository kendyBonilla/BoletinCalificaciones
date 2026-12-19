namespace BoletinCalificaciones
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
            lblEstudiante = new Label();
            txtEstudiante = new TextBox();
            lblTanda = new Label();
            rdbMatutina = new RadioButton();
            rdbVespertina = new RadioButton();
            lblAsignatura = new Label();
            cmbAsignatura = new ComboBox();
            txtP1 = new TextBox();
            txtP2 = new TextBox();
            txtP3 = new TextBox();
            txtP4 = new TextBox();
            chkAsistencia = new CheckBox();
            btnRegistrar = new Button();
            lstBoletin = new ListBox();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnResumen = new Button();
            lblPromedioGeneral = new Label();
            lblAprobadas = new Label();
            lblRecuperacion = new Label();
            lblReprobadas = new Label();
            lblSituacion = new Label();
            lblMatematicas = new Label();
            lblIngles = new Label();
            lblInformatica = new Label();
            SuspendLayout();
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(12, 29);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(78, 20);
            lblEstudiante.TabIndex = 0;
            lblEstudiante.Text = "Estudiante";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(111, 29);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(125, 27);
            txtEstudiante.TabIndex = 1;
            // 
            // lblTanda
            // 
            lblTanda.AutoSize = true;
            lblTanda.Location = new Point(24, 129);
            lblTanda.Name = "lblTanda";
            lblTanda.Size = new Size(47, 20);
            lblTanda.TabIndex = 2;
            lblTanda.Text = "tanda";
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Location = new Point(119, 129);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(117, 24);
            rdbMatutina.TabIndex = 3;
            rdbMatutina.TabStop = true;
            rdbMatutina.Text = "radioButton1";
            rdbMatutina.UseVisualStyleBackColor = true;
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Location = new Point(274, 129);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(117, 24);
            rdbVespertina.TabIndex = 4;
            rdbVespertina.TabStop = true;
            rdbVespertina.Text = "radioButton2";
            rdbVespertina.UseVisualStyleBackColor = true;
            // 
            // lblAsignatura
            // 
            lblAsignatura.AutoSize = true;
            lblAsignatura.Location = new Point(31, 208);
            lblAsignatura.Name = "lblAsignatura";
            lblAsignatura.Size = new Size(80, 20);
            lblAsignatura.TabIndex = 5;
            lblAsignatura.Text = "Asignatura";
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Location = new Point(154, 208);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(151, 28);
            cmbAsignatura.TabIndex = 6;
            // 
            // txtP1
            // 
            txtP1.Location = new Point(7, 252);
            txtP1.Name = "txtP1";
            txtP1.Size = new Size(125, 27);
            txtP1.TabIndex = 7;
            txtP1.TextChanged += textBox2_TextChanged;
            // 
            // txtP2
            // 
            txtP2.Location = new Point(148, 252);
            txtP2.Name = "txtP2";
            txtP2.Size = new Size(125, 27);
            txtP2.TabIndex = 8;
            // 
            // txtP3
            // 
            txtP3.Location = new Point(283, 252);
            txtP3.Name = "txtP3";
            txtP3.Size = new Size(125, 27);
            txtP3.TabIndex = 9;
            // 
            // txtP4
            // 
            txtP4.Location = new Point(438, 252);
            txtP4.Name = "txtP4";
            txtP4.Size = new Size(125, 27);
            txtP4.TabIndex = 10;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Location = new Point(31, 319);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(271, 24);
            chkAsistencia.TabIndex = 11;
            chkAsistencia.Text = "Cumple La Asistencia Minima (80 %)";
            chkAsistencia.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(314, 319);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // lstBoletin
            // 
            lstBoletin.FormattingEnabled = true;
            lstBoletin.Location = new Point(500, 29);
            lstBoletin.Name = "lstBoletin";
            lstBoletin.Size = new Size(278, 124);
            lstBoletin.TabIndex = 13;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(684, 395);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(314, 395);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(55, 395);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(94, 29);
            btnResumen.TabIndex = 16;
            btnResumen.Text = "Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Location = new Point(601, 172);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(74, 20);
            lblPromedioGeneral.TabIndex = 17;
            lblPromedioGeneral.Text = "Promedio";
            // 
            // lblAprobadas
            // 
            lblAprobadas.AutoSize = true;
            lblAprobadas.Location = new Point(603, 222);
            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Size = new Size(82, 20);
            lblAprobadas.TabIndex = 18;
            lblAprobadas.Text = "Aprobadas";
            // 
            // lblRecuperacion
            // 
            lblRecuperacion.AutoSize = true;
            lblRecuperacion.Location = new Point(601, 270);
            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Size = new Size(119, 20);
            lblRecuperacion.TabIndex = 19;
            lblRecuperacion.Text = "En Recuperacion";
            // 
            // lblReprobadas
            // 
            lblReprobadas.AutoSize = true;
            lblReprobadas.Location = new Point(603, 319);
            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Size = new Size(89, 20);
            lblReprobadas.TabIndex = 20;
            lblReprobadas.Text = "Reprobadas";
            // 
            // lblSituacion
            // 
            lblSituacion.AutoSize = true;
            lblSituacion.Location = new Point(603, 362);
            lblSituacion.Name = "lblSituacion";
            lblSituacion.Size = new Size(70, 20);
            lblSituacion.TabIndex = 22;
            lblSituacion.Text = "Situacion";
            // 
            // lblMatematicas
            // 
            lblMatematicas.AutoSize = true;
            lblMatematicas.Location = new Point(510, 59);
            lblMatematicas.Name = "lblMatematicas";
            lblMatematicas.Size = new Size(94, 20);
            lblMatematicas.TabIndex = 23;
            lblMatematicas.Text = "Matematicas";
            // 
            // lblIngles
            // 
            lblIngles.AutoSize = true;
            lblIngles.Location = new Point(510, 88);
            lblIngles.Name = "lblIngles";
            lblIngles.Size = new Size(48, 20);
            lblIngles.TabIndex = 24;
            lblIngles.Text = "Ingles";
            // 
            // lblInformatica
            // 
            lblInformatica.AutoSize = true;
            lblInformatica.Location = new Point(510, 119);
            lblInformatica.Name = "lblInformatica";
            lblInformatica.Size = new Size(50, 20);
            lblInformatica.TabIndex = 25;
            lblInformatica.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblInformatica);
            Controls.Add(lblIngles);
            Controls.Add(lblMatematicas);
            Controls.Add(lblSituacion);
            Controls.Add(lblReprobadas);
            Controls.Add(lblRecuperacion);
            Controls.Add(lblAprobadas);
            Controls.Add(lblPromedioGeneral);
            Controls.Add(btnResumen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);
            Controls.Add(lstBoletin);
            Controls.Add(btnRegistrar);
            Controls.Add(chkAsistencia);
            Controls.Add(txtP4);
            Controls.Add(txtP3);
            Controls.Add(txtP2);
            Controls.Add(txtP1);
            Controls.Add(cmbAsignatura);
            Controls.Add(lblAsignatura);
            Controls.Add(rdbVespertina);
            Controls.Add(rdbMatutina);
            Controls.Add(lblTanda);
            Controls.Add(txtEstudiante);
            Controls.Add(lblEstudiante);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstudiante;
        private TextBox txtEstudiante;
        private Label lblTanda;
        private RadioButton rdbMatutina;
        private RadioButton rdbVespertina;
        private Label lblAsignatura;
        private ComboBox cmbAsignatura;
        private TextBox txtP1;
        private TextBox txtP2;
        private TextBox txtP3;
        private TextBox txtP4;
        private CheckBox chkAsistencia;
        private Button btnRegistrar;
        private ListBox lstBoletin;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnResumen;
        private Label lblPromedioGeneral;
        private Label lblAprobadas;
        private Label lblRecuperacion;
        private Label lblReprobadas;
        private Label lblSituacion;
        private Label lblMatematicas;
        private Label lblIngles;
        private Label lblInformatica;
    }
}
