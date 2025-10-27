using Parcial_2_U20241471.Clases;
using Parcial_2_U20241471.Repositorios;
using System;
using System.Windows.Forms;

namespace Parcial_2_U20241471
{
    public partial class frmRegistrarNotaCmd : Form
    {
        private Estudiante estudianteActual;

        public frmRegistrarNotaCmd(Estudiante estudiante)
        {
            InitializeComponent();
            estudianteActual = estudiante;
        }

        private void frmRegistrarNotaCmd_Load(object sender, EventArgs e)
        {
            if (estudianteActual != null)
            {
                txtCodigo.Text = estudianteActual.Codigo;
                txtNombre.Text = estudianteActual.Nombre;
                txtApellido.Text = estudianteActual.Apellido;
                txtLaboratorio.Text = estudianteActual.Laboratorio.ToString();
                txtParcial.Text = estudianteActual.Parcial.ToString();
                txtAsistencia.Text = estudianteActual.Asistencia.ToString();
                txtNotaFinal.Text = estudianteActual.NotaFinal.ToString();
            }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtLaboratorio.Text, out decimal lab) ||
                    !decimal.TryParse(txtParcial.Text, out decimal par) ||
                    !decimal.TryParse(txtAsistencia.Text, out decimal asis))
                {
                    MessageBox.Show("Las notas deben ser valores numéricos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (lab < 0 || lab > 10 || par < 0 || par > 10 || asis < 0 || asis > 10)
                {
                    MessageBox.Show("Las notas deben estar entre 0 y 10.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal notaFinal = (lab * 0.5m) + (par * 0.4m) + (asis * 0.1m);

                estudianteActual.Laboratorio = lab;
                estudianteActual.Parcial = par;
                estudianteActual.Asistencia = asis;
                estudianteActual.NotaFinal = notaFinal;

                var repo = new Repositorio<Estudiante>();
                repo.Actualizar(estudianteActual);


                MessageBox.Show("✅ Cambios guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al guardar cambios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
