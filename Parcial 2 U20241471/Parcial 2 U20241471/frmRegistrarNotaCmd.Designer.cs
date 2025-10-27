namespace Parcial_2_U20241471
{
    partial class frmRegistrarNotaCmd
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
            lblAsistencia = new Label();
            lblParcial = new Label();
            lblLaboratorio = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lblCodigo = new Label();
            lblNotaFinal = new Label();
            txtAsistencia = new TextBox();
            txtParcial = new TextBox();
            txtLaboratorio = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            txtNotaFinal = new TextBox();
            btnGuardarCambios = new Button();
            SuspendLayout();
            // 
            // lblAsistencia
            // 
            lblAsistencia.AutoSize = true;
            lblAsistencia.Location = new Point(30, 369);
            lblAsistencia.Name = "lblAsistencia";
            lblAsistencia.Size = new Size(124, 32);
            lblAsistencia.TabIndex = 12;
            lblAsistencia.Text = "Asistencia:";
            // 
            // lblParcial
            // 
            lblParcial.AutoSize = true;
            lblParcial.Location = new Point(30, 305);
            lblParcial.Name = "lblParcial";
            lblParcial.Size = new Size(86, 32);
            lblParcial.TabIndex = 11;
            lblParcial.Text = "Parcial:";
            // 
            // lblLaboratorio
            // 
            lblLaboratorio.AutoSize = true;
            lblLaboratorio.Location = new Point(30, 235);
            lblLaboratorio.Name = "lblLaboratorio";
            lblLaboratorio.Size = new Size(140, 32);
            lblLaboratorio.TabIndex = 10;
            lblLaboratorio.Text = "Laboratorio:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(30, 172);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(102, 32);
            lblApellido.TabIndex = 9;
            lblApellido.Text = "Apellido";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 105);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(107, 32);
            lblNombre.TabIndex = 8;
            lblNombre.Text = "Nombre:";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(30, 40);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(96, 32);
            lblCodigo.TabIndex = 7;
            lblCodigo.Text = "Codigo:";
            // 
            // lblNotaFinal
            // 
            lblNotaFinal.AutoSize = true;
            lblNotaFinal.Location = new Point(30, 432);
            lblNotaFinal.Name = "lblNotaFinal";
            lblNotaFinal.Size = new Size(124, 32);
            lblNotaFinal.TabIndex = 13;
            lblNotaFinal.Text = "Nota final:";
            // 
            // txtAsistencia
            // 
            txtAsistencia.Location = new Point(196, 369);
            txtAsistencia.Name = "txtAsistencia";
            txtAsistencia.Size = new Size(200, 39);
            txtAsistencia.TabIndex = 19;
            // 
            // txtParcial
            // 
            txtParcial.Location = new Point(196, 302);
            txtParcial.Name = "txtParcial";
            txtParcial.Size = new Size(200, 39);
            txtParcial.TabIndex = 18;
            // 
            // txtLaboratorio
            // 
            txtLaboratorio.Location = new Point(196, 235);
            txtLaboratorio.Name = "txtLaboratorio";
            txtLaboratorio.Size = new Size(200, 39);
            txtLaboratorio.TabIndex = 17;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(196, 172);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(200, 39);
            txtApellido.TabIndex = 16;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(196, 105);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 39);
            txtNombre.TabIndex = 15;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(196, 40);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(200, 39);
            txtCodigo.TabIndex = 14;
            // 
            // txtNotaFinal
            // 
            txtNotaFinal.Location = new Point(196, 432);
            txtNotaFinal.Name = "txtNotaFinal";
            txtNotaFinal.ReadOnly = true;
            txtNotaFinal.Size = new Size(200, 39);
            txtNotaFinal.TabIndex = 20;
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.Location = new Point(274, 531);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new Size(255, 46);
            btnGuardarCambios.TabIndex = 21;
            btnGuardarCambios.Text = "Guardar cambios";
            btnGuardarCambios.UseVisualStyleBackColor = true;
            btnGuardarCambios.Click += btnGuardarCambios_Click;
            // 
            // frmRegistrarNotaCmd
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(793, 616);
            Controls.Add(btnGuardarCambios);
            Controls.Add(txtNotaFinal);
            Controls.Add(txtAsistencia);
            Controls.Add(txtParcial);
            Controls.Add(txtLaboratorio);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(lblNotaFinal);
            Controls.Add(lblAsistencia);
            Controls.Add(lblParcial);
            Controls.Add(lblLaboratorio);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(lblCodigo);
            Name = "frmRegistrarNotaCmd";
            Text = "Editar estudiante";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblAsistencia;
        private Label lblParcial;
        private Label lblLaboratorio;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblCodigo;
        private Label lblNotaFinal;
        private TextBox txtAsistencia;
        private TextBox txtParcial;
        private TextBox txtLaboratorio;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private TextBox txtNotaFinal;
        private Button btnGuardarCambios;
    }
}