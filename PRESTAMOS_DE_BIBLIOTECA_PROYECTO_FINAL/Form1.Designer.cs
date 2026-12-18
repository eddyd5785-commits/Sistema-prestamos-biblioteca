namespace PRESTAMOS_DE_BIBLIOTECA_PROYECTO_FINAL
{
    partial class FrmPrestamos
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
            lblEstudiante = new Label();
            txtEstudiante = new TextBox();
            lblTitulo = new Label();
            lblCodigo = new Label();
            lblFecha = new Label();
            lblDias = new Label();
            txtTitulo = new TextBox();
            txtCodigo = new TextBox();
            txtDias = new TextBox();
            btnDevolver = new Button();
            btnPrestar = new Button();
            btnSalir = new Button();
            lblFechaLimite = new Label();
            txtFechaLimite = new TextBox();
            lblDevuelto = new Label();
            lblRetraso = new Label();
            txtRetraso = new TextBox();
            lblMora = new Label();
            txtMora = new TextBox();
            dtpPrestamo = new DateTimePicker();
            dtpDevolucion = new DateTimePicker();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblEstudiante.Location = new Point(23, 28);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(99, 23);
            lblEstudiante.TabIndex = 0;
            lblEstudiante.Text = "Estudiante:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(128, 28);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(235, 27);
            txtEstudiante.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblTitulo.Location = new Point(23, 74);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(62, 23);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Titulo:";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblCodigo.Location = new Point(450, 24);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(73, 23);
            lblCodigo.TabIndex = 3;
            lblCodigo.Text = "Codigo:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblFecha.Location = new Point(453, 74);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(60, 23);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblDias.Location = new Point(453, 120);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(49, 23);
            lblDias.TabIndex = 5;
            lblDias.Text = "Dias:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(128, 74);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(235, 27);
            txtTitulo.TabIndex = 6;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(529, 24);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(201, 27);
            txtCodigo.TabIndex = 7;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(529, 116);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(201, 27);
            txtDias.TabIndex = 9;
            // 
            // btnDevolver
            // 
            btnDevolver.BackColor = SystemColors.Highlight;
            btnDevolver.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDevolver.Location = new Point(158, 282);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(125, 50);
            btnDevolver.TabIndex = 10;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = false;
//            btnDevolver.Click += btnDevolver_Click_1;
            // 
            // btnPrestar
            // 
            btnPrestar.BackColor = SystemColors.HotTrack;
            btnPrestar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnPrestar.Location = new Point(23, 282);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(129, 50);
            btnPrestar.TabIndex = 11;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = false;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSalir.Location = new Point(610, 282);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 45);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblFechaLimite.Location = new Point(23, 144);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new Size(112, 23);
            lblFechaLimite.TabIndex = 13;
            lblFechaLimite.Text = "Fecha limite:";
            // 
            // txtFechaLimite
            // 
            txtFechaLimite.Location = new Point(141, 140);
            txtFechaLimite.Name = "txtFechaLimite";
            txtFechaLimite.ReadOnly = true;
            txtFechaLimite.Size = new Size(222, 27);
            txtFechaLimite.TabIndex = 14;
            // 
            // lblDevuelto
            // 
            lblDevuelto.AutoSize = true;
            lblDevuelto.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblDevuelto.Location = new Point(23, 193);
            lblDevuelto.Name = "lblDevuelto";
            lblDevuelto.Size = new Size(106, 23);
            lblDevuelto.TabIndex = 15;
            lblDevuelto.Text = "Devuelto el:";
            // 
            // lblRetraso
            // 
            lblRetraso.AutoSize = true;
            lblRetraso.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblRetraso.Location = new Point(450, 178);
            lblRetraso.Name = "lblRetraso";
            lblRetraso.Size = new Size(75, 23);
            lblRetraso.TabIndex = 17;
            lblRetraso.Text = "Retraso:";
            // 
            // txtRetraso
            // 
            txtRetraso.Location = new Point(529, 174);
            txtRetraso.Name = "txtRetraso";
            txtRetraso.ReadOnly = true;
            txtRetraso.Size = new Size(201, 27);
            txtRetraso.TabIndex = 18;
            // 
            // lblMora
            // 
            lblMora.AutoSize = true;
            lblMora.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblMora.Location = new Point(453, 222);
            lblMora.Name = "lblMora";
            lblMora.Size = new Size(57, 23);
            lblMora.TabIndex = 19;
            lblMora.Text = "Mora:";
            // 
            // txtMora
            // 
            txtMora.Location = new Point(529, 222);
            txtMora.Name = "txtMora";
            txtMora.ReadOnly = true;
            txtMora.Size = new Size(201, 27);
            txtMora.TabIndex = 20;
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.Format = DateTimePickerFormat.Short;
            dtpPrestamo.Location = new Point(529, 74);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new Size(201, 27);
            dtpPrestamo.TabIndex = 21;
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Format = DateTimePickerFormat.Short;
            dtpDevolucion.Location = new Point(141, 193);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(222, 27);
            dtpDevolucion.TabIndex = 22;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmPrestamos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(827, 388);
            Controls.Add(dtpDevolucion);
            Controls.Add(dtpPrestamo);
            Controls.Add(txtMora);
            Controls.Add(lblMora);
            Controls.Add(txtRetraso);
            Controls.Add(lblRetraso);
            Controls.Add(lblDevuelto);
            Controls.Add(txtFechaLimite);
            Controls.Add(lblFechaLimite);
            Controls.Add(btnSalir);
            Controls.Add(btnPrestar);
            Controls.Add(btnDevolver);
            Controls.Add(txtDias);
            Controls.Add(txtCodigo);
            Controls.Add(txtTitulo);
            Controls.Add(lblDias);
            Controls.Add(lblFecha);
            Controls.Add(lblCodigo);
            Controls.Add(lblTitulo);
            Controls.Add(txtEstudiante);
            Controls.Add(lblEstudiante);
            Name = "FrmPrestamos";
            Text = "PRESTAMOS DE BIBLIOTECA";
            Load += FrmPrestamos_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstudiante;
        private TextBox txtEstudiante;
        private Label lblTitulo;
        private Label lblCodigo;
        private Label lblFecha;
        private Label lblDias;
        private TextBox txtTitulo;
        private TextBox txtCodigo;
        private TextBox txtDias;
        private Button btnDevolver;
        private Button btnPrestar;
        private Button btnSalir;
        private Label lblFechaLimite;
        private TextBox txtFechaLimite;
        private Label lblDevuelto;
        private TextBox txtDevuelto;
        private Label lblRetraso;
        private TextBox txtRetraso;
        private Label lblMora;
        private TextBox txtMora;
        private DateTimePicker dtpPrestamo;
        private DateTimePicker dtpDevolucion;
        private ErrorProvider errorProvider1;
    }
}
