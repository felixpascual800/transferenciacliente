namespace transferenciaclienteForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnChooseFile;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.OpenFileDialog openFileDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtIP = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnChooseFile = new System.Windows.Forms.Button();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();

            // Label IP
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(12, 15);
            this.lblIP.Text = "Servidor IP:";

            // TextBox IP
            this.txtIP.Location = new System.Drawing.Point(90, 12);
            this.txtIP.Size = new System.Drawing.Size(120, 23);
            this.txtIP.Text = "127.0.0.1";

            // Label Puerto
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(220, 15);
            this.lblPort.Text = "Puerto:";

            // TextBox Puerto
            this.txtPort.Location = new System.Drawing.Point(270, 12);
            this.txtPort.Size = new System.Drawing.Size(60, 23);
            this.txtPort.Text = "5000";

            // Botón elegir archivo
            this.btnChooseFile.Location = new System.Drawing.Point(340, 10);
            this.btnChooseFile.Size = new System.Drawing.Size(120, 25);
            this.btnChooseFile.Text = "Seleccionar Archivo";
            this.btnChooseFile.Click += new System.EventHandler(this.BtnChooseFile_Click);

            // TextBox archivo
            this.txtFile.Location = new System.Drawing.Point(12, 45);
            this.txtFile.Size = new System.Drawing.Size(448, 23);
            this.txtFile.ReadOnly = true;

            // Botón enviar
            this.btnSend.Location = new System.Drawing.Point(470, 43);
            this.btnSend.Size = new System.Drawing.Size(120, 25);
            this.btnSend.Text = "Enviar Archivo";
            this.btnSend.Click += new System.EventHandler(this.BtnSend_Click);

            // TextBox log
            this.txtLog.Location = new System.Drawing.Point(12, 80);
            this.txtLog.Multiline = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(578, 325);

            // Form1
            this.ClientSize = new System.Drawing.Size(602, 420);
            this.Controls.Add(this.lblIP);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.btnChooseFile);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtLog);
            this.Text = "Cliente de Transferencia de Archivos";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
