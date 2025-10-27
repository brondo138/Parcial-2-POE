/*
Autor: Alex Francisco Lovos Argueta (U20241471)
Materia: Programación Orientada a Eventos
Facilitadora: Ing. Roxana de Contreras
Parcial II – Sistema de Registro de Notas
Autoevaluación: 10/10
Motivo: Cumplo con todos los requisitos solicitados:
- Uso de base de datos y CRUD completo con RepoDB.
- Implementación del patrón Repositorio genérico (punto extra).
- Validaciones correctas, cálculo automático de nota final y refresco dinámico.
- Estructura ordenada del proyecto con formularios funcionales.
Fecha: 26/10/2025
*/


using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Parcial_2_U20241471.Clases;
using Parcial_2_U20241471.Repositorios;

namespace Parcial_2_U20241471
{
    public partial class frmResgitrarNota : Form
    {
        private Repositorio<Estudiante> _repo = new Repositorio<Estudiante>();
        private List<Estudiante> listaEstudiantes = new List<Estudiante>();
        public frmResgitrarNota()
        {
            InitializeComponent();
        }

        private void frmResgitrarNota_Load(object sender, EventArgs e)
        {
            CargarDatos();
            LimpiarCampos();
        }

        private void CargarDatos()
        {
            listaEstudiantes = _repo.ObtenerTodo() as List<Estudiante>;
            dgvRegistro.DataSource = listaEstudiantes;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtLaboratorio.Clear();
            txtParcial.Clear();
            txtAsistencia.Clear();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
        string.IsNullOrWhiteSpace(txtNombre.Text) ||
        string.IsNullOrWhiteSpace(txtApellido.Text) ||
        string.IsNullOrWhiteSpace(txtLaboratorio.Text) ||
        string.IsNullOrWhiteSpace(txtParcial.Text) ||
        string.IsNullOrWhiteSpace(txtAsistencia.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

            string codigo = txtCodigo.Text.ToUpper();
            string nombre = txtNombre.Text.ToUpper();
            string apellido = txtApellido.Text.ToUpper();

            Estudiante est = new Estudiante()
            {
                Codigo = codigo,
                Nombre = nombre,
                Apellido = apellido,
                Laboratorio = lab,
                Parcial = par,
                Asistencia = asis,
                NotaFinal = notaFinal
            };

            _repo.Insertar(est);
            CargarDatos();
            LimpiarCampos();

            MessageBox.Show("Estudiante agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SoloLetras(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void SoloNumerosDecimales(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.' && txt.Text.Contains('.')) ||
                (e.KeyChar == ',' && txt.Text.Contains(',')))
            {
                e.Handled = true;
            }
        }

        private void dgvRegistro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Estudiante seleccionado = (Estudiante)dgvRegistro.Rows[e.RowIndex].DataBoundItem;
                frmRegistrarNotaCmd frm = new frmRegistrarNotaCmd(seleccionado);
                frm.ShowDialog();
                CargarDatos();
            }
        }
    }
}
