namespace Parcial_2_U20241471
{
    partial class frmResgitrarNota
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
            splitContainer1 = new SplitContainer();
            btnAgregar = new Button();
            txtAsistencia = new TextBox();
            txtParcial = new TextBox();
            txtLaboratorio = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            lblAsistencia = new Label();
            lblParcial = new Label();
            lblLaboratorio = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lblCodigo = new Label();
            dgvRegistro = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegistro).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnAgregar);
            splitContainer1.Panel1.Controls.Add(txtAsistencia);
            splitContainer1.Panel1.Controls.Add(txtParcial);
            splitContainer1.Panel1.Controls.Add(txtLaboratorio);
            splitContainer1.Panel1.Controls.Add(txtApellido);
            splitContainer1.Panel1.Controls.Add(txtNombre);
            splitContainer1.Panel1.Controls.Add(txtCodigo);
            splitContainer1.Panel1.Controls.Add(lblAsistencia);
            splitContainer1.Panel1.Controls.Add(lblParcial);
            splitContainer1.Panel1.Controls.Add(lblLaboratorio);
            splitContainer1.Panel1.Controls.Add(lblApellido);
            splitContainer1.Panel1.Controls.Add(lblNombre);
            splitContainer1.Panel1.Controls.Add(lblCodigo);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvRegistro);
            splitContainer1.Size = new Size(1146, 991);
            splitContainer1.SplitterDistance = 495;
            splitContainer1.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(358, 433);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(150, 46);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtAsistencia
            // 
            txtAsistencia.Location = new Point(216, 367);
            txtAsistencia.Name = "txtAsistencia";
            txtAsistencia.Size = new Size(200, 39);
            txtAsistencia.TabIndex = 11;
            txtAsistencia.KeyPress += SoloNumerosDecimales;
            // 
            // txtParcial
            // 
            txtParcial.Location = new Point(216, 300);
            txtParcial.Name = "txtParcial";
            txtParcial.Size = new Size(200, 39);
            txtParcial.TabIndex = 10;
            txtParcial.KeyPress += SoloNumerosDecimales;
            // 
            // txtLaboratorio
            // 
            txtLaboratorio.Location = new Point(216, 233);
            txtLaboratorio.Name = "txtLaboratorio";
            txtLaboratorio.Size = new Size(200, 39);
            txtLaboratorio.TabIndex = 9;
            txtLaboratorio.KeyPress += SoloNumerosDecimales;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(216, 167);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(200, 39);
            txtApellido.TabIndex = 8;
            txtApellido.KeyPress += SoloLetras;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(216, 96);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 39);
            txtNombre.TabIndex = 7;
            txtNombre.KeyPress += SoloLetras;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(216, 38);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(200, 39);
            txtCodigo.TabIndex = 6;
            // 
            // lblAsistencia
            // 
            lblAsistencia.AutoSize = true;
            lblAsistencia.Location = new Point(39, 367);
            lblAsistencia.Name = "lblAsistencia";
            lblAsistencia.Size = new Size(124, 32);
            lblAsistencia.TabIndex = 5;
            lblAsistencia.Text = "Asistencia:";
            // 
            // lblParcial
            // 
            lblParcial.AutoSize = true;
            lblParcial.Location = new Point(39, 303);
            lblParcial.Name = "lblParcial";
            lblParcial.Size = new Size(86, 32);
            lblParcial.TabIndex = 4;
            lblParcial.Text = "Parcial:";
            // 
            // lblLaboratorio
            // 
            lblLaboratorio.AutoSize = true;
            lblLaboratorio.Location = new Point(39, 233);
            lblLaboratorio.Name = "lblLaboratorio";
            lblLaboratorio.Size = new Size(140, 32);
            lblLaboratorio.TabIndex = 3;
            lblLaboratorio.Text = "Laboratorio:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(39, 170);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(102, 32);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(39, 103);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(107, 32);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(39, 38);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(96, 32);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo:";
            // 
            // dgvRegistro
            // 
            dgvRegistro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistro.Dock = DockStyle.Fill;
            dgvRegistro.Location = new Point(0, 0);
            dgvRegistro.Name = "dgvRegistro";
            dgvRegistro.RowHeadersWidth = 82;
            dgvRegistro.Size = new Size(1146, 492);
            dgvRegistro.TabIndex = 0;
            dgvRegistro.CellContentClick += dgvRegistro_CellContentClick;
            // 
            // frmResgitrarNota
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1146, 991);
            Controls.Add(splitContainer1);
            Name = "frmResgitrarNota";
            Text = "Sistema de registro de notas";
            Load += frmResgitrarNota_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRegistro).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Label lblAsistencia;
        private Label lblParcial;
        private Label lblLaboratorio;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblCodigo;
        private TextBox txtAsistencia;
        private TextBox txtParcial;
        private TextBox txtLaboratorio;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private DataGridView dgvRegistro;
        private Button btnAgregar;
    }
}
