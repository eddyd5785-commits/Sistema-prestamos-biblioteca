using System.Linq;

namespace PRESTAMOS_DE_BIBLIOTECA_PROYECTO_FINAL
{
    public partial class FrmPrestamos : Form
    {
        decimal moraAcumulada = 0;

        bool prestamoRegistrado = false;

        DateTime fechaLimite;

        public FrmPrestamos()
        {
            InitializeComponent();

            btnPrestar.Click += btnPrestar_Click;
            btnDevolver.Click += btnDevolver_Click;
            btnSalir.Click += btnSalir_Click;

            btnDevolver.Enabled = false;
        }

        //BOTÓN PRESTAR
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (prestamoRegistrado)
            {
                MessageBox.Show("Ya existe un préstamo pendiente.");
                return;
            }

            if (!ValidarPrestamo())
            {
                MessageBox.Show("Verifique los datos ingresados.");
                return;
            }

            // Obtener los días
            int dias = int.Parse(txtDias.Text);

            // Calcular fecha límite
            fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);

            // Mostrar fecha límite
            txtFechaLimite.Text = fechaLimite.ToString("dd/MM/yyyy");

            // Limpiar resultados anteriores
            txtRetraso.Clear();
            txtMora.Clear();

            // Registrar préstamo
            prestamoRegistrado = true;

            // Bloquear campos
            txtEstudiante.Enabled = false;
            txtCodigo.Enabled = false;
            txtTitulo.Enabled = false;
            txtDias.Enabled = false;
            dtpPrestamo.Enabled = false;

            btnPrestar.Enabled = false;
            btnDevolver.Enabled = true;

            MessageBox.Show(
                "Préstamo registrado correctamente.\nFecha límite: " +
                fechaLimite.ToString("dd/MM/yyyy"));
        }

        private void FrmPrestamos_Load(object sender, EventArgs e)
        {
          
        }
        //  BOTÓN DEVOLVER
        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (!prestamoRegistrado)
            {
                MessageBox.Show("No hay un préstamo pendiente.");
                return;
            }

            // Validar fecha de devolución
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion,
                    "La fecha no puede ser anterior al préstamo.");

                MessageBox.Show("Fecha de devolución inválida.");
                return;
            }

            errorProvider1.Clear();

            // Confirmar devolución
            DialogResult respuesta = MessageBox.Show(
                "¿Desea confirmar la devolución del libro?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            // Calcular días de retraso
            int diasRetraso =
                (dtpDevolucion.Value.Date - fechaLimite.Date).Days;

            if (diasRetraso < 0)
            {
                diasRetraso = 0;
            }

            // Calcular mora
            decimal mora = diasRetraso * 25;

            // Acumular mora
            moraAcumulada += mora;

            // Mostrar resultados
            txtRetraso.Text = diasRetraso.ToString();

            txtMora.Text = "RD$ " + mora.ToString("N2");

            // Mostrar información
            MessageBox.Show(
                "Días de retraso: " + diasRetraso +
                "\nMora: RD$ " + mora.ToString("N2") +
                "\nMora acumulada: RD$ " + moraAcumulada.ToString("N2"),
                "Resultado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Desbloquear campos
            txtEstudiante.Enabled = true;
            txtCodigo.Enabled = true;
            txtTitulo.Enabled = true;
            txtDias.Enabled = true;
            dtpPrestamo.Enabled = true;

            // Finalizar préstamo
            prestamoRegistrado = false;

            btnPrestar.Enabled = true;
            btnDevolver.Enabled = false;
        }

        //  BOTÓN SALIR
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
            "¿Está seguro de que desea salir?",
            "Salir",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private bool ValidarPrestamo()
        {
            bool valido = true;

            errorProvider1.Clear();

            // AQUI VALIDAMOS LOS CAMPOS DE ESTUDIANTE
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text) ||
                !txtEstudiante.Text.Trim().All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errorProvider1.SetError(txtEstudiante,
                    "Ingrese un nombre válido.");

                valido = false;
            }

            // AQUI VALIDAMOS EL CODIGO
            if (txtCodigo.Text.Trim().Length != 4 ||
                !txtCodigo.Text.Trim().All(char.IsDigit))
            {
                errorProvider1.SetError(txtCodigo,
                    "El código debe tener exactamente 4 dígitos.");

                valido = false;
            }

            // AQUI VALIDAMOS EL TITULO
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider1.SetError(txtTitulo,
                    "El título no puede estar vacío.");

                valido = false;
            }

            // AQUI VALIDAMOS LOS DÍAS
            int dias;

            if (!int.TryParse(txtDias.Text, out dias) ||
                dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias,
                    "Ingrese un número entre 1 y 15.");

                valido = false;
            }

            return valido;
        }

       
    }
}
