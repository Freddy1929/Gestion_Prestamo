using Gestion_Proyecto.Domain;

namespace Gestion_Proyecto
{
    public partial class MainForm : Form
    {
        private LibraryService _service;
        private bool _isLoggedIn;
        private DecisionResult _lastDecision;

        public MainForm()
        {
            InitializeComponent();
            _service = new LibraryService();
            SetInitialState();
        }

        private void SetInitialState()
        {
            _isLoggedIn = false;
            _lastDecision = DecisionResult.Pending;

            grpOperacion.Enabled = false;
            btnRegisterTransaction.Enabled = false;
            btnGenerateReceipt.Enabled = false;
            btnCancelRollback.Enabled = false;

            lblDecision.Text = "Decisión: (pendiente de validar)";
            txtLog.Clear();
            Log("Sistema iniciado. Inicia sesión para continuar.");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUsername.Text.Trim();
            var pass = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Ingrese Username y Password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isLoggedIn = _service.Login(user, pass);
            if (_isLoggedIn)
            {
                grpOperacion.Enabled = true;
                Log($"Login exitoso para usuario: {user}");
            }
            else
            {
                MessageBox.Show("Credenciales inválidas.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            if (!_isLoggedIn)
            {
                MessageBox.Show("Debe iniciar sesión.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var title = txtBookTitle.Text.Trim();
            var studentId = txtStudentId.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(studentId))
            {
                MessageBox.Show("Ingrese Book Title y Student ID.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var decision = _service.ValidateAvailabilityAndEligibility(title, studentId);
                _lastDecision = decision;

                switch (decision)
                {
                    case DecisionResult.Success:
                        lblDecision.Text = "Decisión: Sí (Disponible y Elegible)";
                        btnRegisterTransaction.Enabled = true;
                        Log("Validaciones OK: disponible y elegible.");
                        break;

                    case DecisionResult.NoStock:
                        lblDecision.Text = "Decisión: Stock = 0";
                        btnRegisterTransaction.Enabled = false;
                        Log("Material no disponible. Notificar y ofrecer reserva.");
                        MessageBox.Show("Stock = 0. Notificar indisponibilidad y ofrecer reserva.", "Negocio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;

                    case DecisionResult.NotEligible:
                        lblDecision.Text = "Decisión: Estudiante No Elegible";
                        btnRegisterTransaction.Enabled = false;
                        Log("Estudiante no elegible. Notificar motivo específico.");
                        MessageBox.Show("Estudiante no elegible. Notificar motivo específico del rechazo.", "Negocio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
            catch (SystemFailureException ex)
            {
                Log($"ERROR de sistema: {ex.Message}");
                TriggerRollbackUI();
            }
        }

        private void btnRegisterTransaction_Click(object sender, EventArgs e)
        {
            if (_lastDecision != DecisionResult.Success)
            {
                MessageBox.Show("Primero valide disponibilidad y elegibilidad.", "Flujo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var title = txtBookTitle.Text.Trim();
                var studentId = txtStudentId.Text.Trim();

                var trxId = _service.RegisterTransactionAndUpdateInventory(title, studentId);
                Log($"Transacción registrada. ID: {trxId}");
                btnGenerateReceipt.Enabled = true;
            }
            catch (SystemFailureException ex)
            {
                Log($"ERROR de sistema durante registro: {ex.Message}");
                TriggerRollbackUI();
            }
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                var title = txtBookTitle.Text.Trim();
                var studentId = txtStudentId.Text.Trim();

                var receipt = _service.GenerateDigitalReceipt(title, studentId);
                Log("Comprobante generado:");
                Log(receipt);
                MessageBox.Show(receipt, "Comprobante Digital", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnGenerateReceipt.Enabled = false;
                Log("Fin: Préstamo Exitoso.");
            }
            catch (SystemFailureException ex)
            {
                Log($"ERROR de sistema al generar comprobante: {ex.Message}");
                TriggerRollbackUI();
            }
        }

        private void btnCancelRollback_Click(object sender, EventArgs e)
        {
            try
            {
                _service.Rollback();
                Log("Rollback aplicado. Se canceló la transacción parcial.");
                MessageBox.Show("Falla del Sistema. Operación revertida y se muestra mensaje genérico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnGenerateReceipt.Enabled = false;
                btnRegisterTransaction.Enabled = false;
                lblDecision.Text = "Decisión: (pendiente de validar)";
            }
            catch (Exception ex)
            {
                Log($"Error inesperado en rollback: {ex.Message}");
            }
        }

        private void TriggerRollbackUI()
        {
            btnCancelRollback.Enabled = true;
            MessageBox.Show("Falla de BD/Sistema. Se habilita rollback.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Log(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }
    }
}
