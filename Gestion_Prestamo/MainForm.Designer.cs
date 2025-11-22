namespace Gestion_Proyecto
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpLogin = new System.Windows.Forms.GroupBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();

            this.grpOperacion = new System.Windows.Forms.GroupBox();
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.lblStudentId = new System.Windows.Forms.Label();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.btnCheckAvailability = new System.Windows.Forms.Button();
            this.lblDecision = new System.Windows.Forms.Label();
            this.btnRegisterTransaction = new System.Windows.Forms.Button();
            this.btnGenerateReceipt = new System.Windows.Forms.Button();
            this.btnCancelRollback = new System.Windows.Forms.Button();

            this.txtLog = new System.Windows.Forms.TextBox();

            this.grpLogin.SuspendLayout();
            this.grpOperacion.SuspendLayout();
            this.SuspendLayout();

            // grpLogin
            this.grpLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.grpLogin.Controls.Add(this.lblUsername);
            this.grpLogin.Controls.Add(this.txtUsername);
            this.grpLogin.Controls.Add(this.lblPassword);
            this.grpLogin.Controls.Add(this.txtPassword);
            this.grpLogin.Controls.Add(this.btnLogin);
            this.grpLogin.Location = new System.Drawing.Point(12, 12);
            this.grpLogin.Name = "grpLogin";
            this.grpLogin.Size = new System.Drawing.Size(360, 160);
            this.grpLogin.TabIndex = 0;
            this.grpLogin.TabStop = false;
            this.grpLogin.Text = "Library Book Borrowing System - User Login";

            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(16, 32);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(63, 15);
            this.lblUsername.Text = "Username:";

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(16, 50);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(220, 23);

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(16, 80);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(60, 15);
            this.lblPassword.Text = "Password:";

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(16, 98);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(220, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(250, 96);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(90, 27);
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // grpOperacion
            this.grpOperacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.grpOperacion.Controls.Add(this.lblBookTitle);
            this.grpOperacion.Controls.Add(this.txtBookTitle);
            this.grpOperacion.Controls.Add(this.lblStudentId);
            this.grpOperacion.Controls.Add(this.txtStudentId);
            this.grpOperacion.Controls.Add(this.btnCheckAvailability);
            this.grpOperacion.Controls.Add(this.lblDecision);
            this.grpOperacion.Controls.Add(this.btnRegisterTransaction);
            this.grpOperacion.Controls.Add(this.btnGenerateReceipt);
            this.grpOperacion.Controls.Add(this.btnCancelRollback);
            this.grpOperacion.Location = new System.Drawing.Point(12, 188);
            this.grpOperacion.Name = "grpOperacion";
            this.grpOperacion.Size = new System.Drawing.Size(760, 210);
            this.grpOperacion.TabIndex = 1;
            this.grpOperacion.TabStop = false;
            this.grpOperacion.Text = "Operación de Préstamo";

            // lblBookTitle
            this.lblBookTitle.AutoSize = true;
            this.lblBookTitle.Location = new System.Drawing.Point(16, 30);
            this.lblBookTitle.Name = "lblBookTitle";
            this.lblBookTitle.Size = new System.Drawing.Size(68, 15);
            this.lblBookTitle.Text = "Book Title:";

            // txtBookTitle
            this.txtBookTitle.Location = new System.Drawing.Point(16, 48);
            this.txtBookTitle.Name = "txtBookTitle";
            this.txtBookTitle.Size = new System.Drawing.Size(250, 23);

            // lblStudentId
            this.lblStudentId.AutoSize = true;
            this.lblStudentId.Location = new System.Drawing.Point(16, 85);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.Size = new System.Drawing.Size(70, 15);
            this.lblStudentId.Text = "Student ID:";

            // txtStudentId
            this.txtStudentId.Location = new System.Drawing.Point(16, 103);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.Size = new System.Drawing.Size(250, 23);

            // btnCheckAvailability
            this.btnCheckAvailability.Location = new System.Drawing.Point(290, 48);
            this.btnCheckAvailability.Name = "btnCheckAvailability";
            this.btnCheckAvailability.Size = new System.Drawing.Size(210, 27);
            this.btnCheckAvailability.Text = "¿Disponible y Elegible?";
            this.btnCheckAvailability.UseVisualStyleBackColor = true;
            this.btnCheckAvailability.Click += new System.EventHandler(this.btnCheckAvailability_Click);

            // lblDecision
            this.lblDecision.AutoSize = true;
            this.lblDecision.Location = new System.Drawing.Point(290, 85);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new System.Drawing.Size(170, 15);
            this.lblDecision.Text = "Decision: (pendiente de validar)";

            // btnRegisterTransaction
            this.btnRegisterTransaction.Location = new System.Drawing.Point(520, 48);
            this.btnRegisterTransaction.Name = "btnRegisterTransaction";
            this.btnRegisterTransaction.Size = new System.Drawing.Size(220, 27);
            this.btnRegisterTransaction.Text = "2. Registrar y Actualizar Inventario";
            this.btnRegisterTransaction.UseVisualStyleBackColor = true;
            this.btnRegisterTransaction.Click += new System.EventHandler(this.btnRegisterTransaction_Click);

            // btnGenerateReceipt
            this.btnGenerateReceipt.Location = new System.Drawing.Point(520, 85);
            this.btnGenerateReceipt.Name = "btnGenerateReceipt";
            this.btnGenerateReceipt.Size = new System.Drawing.Size(220, 27);
            this.btnGenerateReceipt.Text = "3. Generar Comprobante Digital";
            this.btnGenerateReceipt.UseVisualStyleBackColor = true;
            this.btnGenerateReceipt.Click += new System.EventHandler(this.btnGenerateReceipt_Click);

            // btnCancelRollback
            this.btnCancelRollback.Location = new System.Drawing.Point(520, 122);
            this.btnCancelRollback.Name = "btnCancelRollback";
            this.btnCancelRollback.Size = new System.Drawing.Size(220, 27);
            this.btnCancelRollback.Text = "6. Rollback + 7. Error Genérico";
            this.btnCancelRollback.UseVisualStyleBackColor = true;
            this.btnCancelRollback.Click += new System.EventHandler(this.btnCancelRollback_Click);

            // txtLog
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLog.Location = new System.Drawing.Point(12, 414);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(760, 160);
            this.txtLog.TabIndex = 2;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.ClientSize = new System.Drawing.Size(784, 591);
            this.Controls.Add(this.grpLogin);
            this.Controls.Add(this.grpOperacion);
            this.Controls.Add(this.txtLog);
            this.Name = "MainForm";
            this.Text = "Gestión de Préstamo de Libros - Prototipo WinForms";
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            this.grpOperacion.ResumeLayout(false);
            this.grpOperacion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;

        private System.Windows.Forms.GroupBox grpOperacion;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Button btnCheckAvailability;
        private System.Windows.Forms.Label lblDecision;
        private System.Windows.Forms.Button btnRegisterTransaction;
        private System.Windows.Forms.Button btnGenerateReceipt;
        private System.Windows.Forms.Button btnCancelRollback;

        private System.Windows.Forms.TextBox txtLog;
    }
}
