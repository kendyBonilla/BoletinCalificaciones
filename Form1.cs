using System.Globalization;

namespace BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        
        

        

        
        
        
    
       
        
        
            private const double NOTA_APROBACION = 70.0;
            private const double NOTA_RECUPERACION = 60.0;
            private const int CANTIDAD_PERIODOS = 4;

            
            private const double NOTA_MINIMA = 0.0;
            private const double NOTA_MAXIMA = 100.0;
            private const int ASISTENCIA_MINIMA = 80;

            
            private int cantidadAsignaturas = 0;
            private double sumaPromedios = 0.0;
            private int aprobadas = 0;
            private int enRecuperacion = 0;
            private int reprobadas = 0;

            
            
                
            

          
            private void Form1_Load(object sender, EventArgs e)
            {
                CargarAsignaturas();
                ReiniciarFormulario();
            }

           
            private void btnRegistrar_Click(object sender, EventArgs e)
            {
                if (!ValidarDatosEstudianteYAsignatura())
                {
                    return;
                }

                if (!LeerYValidarCalificaciones(out double p1, out double p2, out double p3, out double p4))
                {
                    return;
                }

                double promedio = (p1 + p2 + p3 + p4) / CANTIDAD_PERIODOS;
                bool cumpleAsistencia = chkAsistencia.Checked;
                string situacionAsignatura = DeterminarSituacionAsignatura(promedio, cumpleAsistencia);

                
                cantidadAsignaturas++;
                sumaPromedios += promedio;

                if (!cumpleAsistencia)
                {
                    reprobadas++;
                }
                else if (promedio >= NOTA_APROBACION)
                {
                    aprobadas++;
                }
                else if (promedio >= NOTA_RECUPERACION)
                {
                    enRecuperacion++;
                }
                else
                {
                    reprobadas++;
                }

                string asignatura = cmbAsignatura.SelectedItem.ToString();
                string lineaBoletin = $"{asignatura} · {promedio:0.00} · {situacionAsignatura}";
                lstBoletin.Items.Add(lineaBoletin);

                
                LimpiarCamposAsignatura();
            }

            
            private void btnResumen_Click(object sender, EventArgs e)
            {
                if (cantidadAsignaturas == 0)
                {
                    MessageBox.Show(
                        "Debe registrar al menos una asignatura antes de mostrar el resumen.",
                        "Sin registros",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                double promedioGeneral = sumaPromedios / cantidadAsignaturas;
                string situacionGeneral = DeterminarSituacionGeneral();

                lblPromedioGeneral.Text = promedioGeneral.ToString("0.00");
                lblAprobadas.Text = aprobadas.ToString();
                lblRecuperacion.Text = enRecuperacion.ToString();
                lblReprobadas.Text = reprobadas.ToString();
                lblSituacion.Text = situacionGeneral;
            }

            
            private void btnLimpiar_Click(object sender, EventArgs e)
            {
                ReiniciarFormulario();
            }

            
            private void btnSalir_Click(object sender, EventArgs e)
            {
                Close();
            }

            

            private void CargarAsignaturas()
            {
                cmbAsignatura.Items.Clear();
                cmbAsignatura.Items.Add("Seleccione una asignatura");
                cmbAsignatura.Items.Add("Matemática");
                cmbAsignatura.Items.Add("Lengua Española");
                cmbAsignatura.Items.Add("Ciencias Naturales");
                cmbAsignatura.Items.Add("Inglés");
                cmbAsignatura.Items.Add("Informática");
            }

            private bool ValidarDatosEstudianteYAsignatura()
            {
                if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
                {
                    MessageBox.Show(
                        "Ingrese el nombre del estudiante.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtEstudiante.Focus();
                    return false;
                }

                if (!rdbMatutina.Checked && !rdbVespertina.Checked)
                {
                    MessageBox.Show(
                        "Seleccione una tanda (Matutina o Vespertina).",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return false;
                }

                if (cmbAsignatura.SelectedIndex <= 0)
                {
                    MessageBox.Show(
                        "Seleccione una asignatura válida.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    cmbAsignatura.Focus();
                    return false;
                }

                return true;
            }

            private bool LeerYValidarCalificaciones(out double p1, out double p2, out double p3, out double p4)
            {
                p1 = p2 = p3 = p4 = 0;

                TextBox[] cajas = { txtP1, txtP2, txtP3, txtP4 };
                double[] valores = new double[CANTIDAD_PERIODOS];

                for (int i = 0; i < CANTIDAD_PERIODOS; i++)
                {
                    string texto = cajas[i].Text.Trim().Replace(',', '.');
                    bool esNumero = double.TryParse(
                        texto,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double nota
                    );

                    if (!esNumero || nota < NOTA_MINIMA || nota > NOTA_MAXIMA)
                    {
                        MessageBox.Show(
                            $"La calificación P{i + 1} debe ser un número entre {NOTA_MINIMA} y {NOTA_MAXIMA}.",
                            "Calificación inválida",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        cajas[i].Focus();
                        return false;
                    }

                    valores[i] = nota;
                }

                p1 = valores[0];
                p2 = valores[1];
                p3 = valores[2];
                p4 = valores[3];
                return true;
            }

            private string DeterminarSituacionAsignatura(double promedio, bool cumpleAsistencia)
            {
                if (!cumpleAsistencia)
                {
                    return "Reprobada por asistencia";
                }

                if (promedio >= NOTA_APROBACION)
                {
                    return "Aprobada";
                }

                if (promedio >= NOTA_RECUPERACION)
                {
                    return "En recuperación";
                }

                return "Reprobada";
            }

            private string DeterminarSituacionGeneral()
            {
                if (reprobadas > 0)
                {
                    return "Tiene asignaturas reprobadas";
                }

                if (enRecuperacion > 0)
                {
                    return "Tiene asignaturas en recuperación";
                }

                return "Aprobó todas las asignaturas";
            }

            private void LimpiarCamposAsignatura()
            {
                cmbAsignatura.SelectedIndex = 0;
                txtP1.Clear();
                txtP2.Clear();
                txtP3.Clear();
                txtP4.Clear();
                chkAsistencia.Checked = false;
                cmbAsignatura.Focus();
            }

            private void ReiniciarFormulario()
            {
                txtEstudiante.Clear();
                rdbMatutina.Checked = false;
                rdbVespertina.Checked = false;

                LimpiarCamposAsignatura();
                lstBoletin.Items.Clear();

                cantidadAsignaturas = 0;
                sumaPromedios = 0.0;
                aprobadas = 0;
                enRecuperacion = 0;
                reprobadas = 0;

                lblPromedioGeneral.Text = "0.00";
                lblAprobadas.Text = "0";
                lblRecuperacion.Text = "0";
                lblReprobadas.Text = "0";
                lblSituacion.Text = "-";
            }
        }
    }

    

