using System;
using System.Formats.Tar;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace transferenciaclienteForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnChooseFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtFile.Text = openFileDialog.FileName;
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            string filePath = txtFile.Text;
            string serverIP = txtIP.Text;
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Puerto inválido.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Archivo no encontrado.");
                return;
            }

            btnSend.Enabled = false;
            Log($"Conectando con el servidor {serverIP}:{port}...");

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(serverIP, port);
                    Log("Conectado al servidor.");

                    using (NetworkStream stream = client.GetStream())
                    {
                        string fileName = Path.GetFileName(filePath);
                        byte[] nameBytes = Encoding.UTF8.GetBytes(fileName);
                        await stream.WriteAsync(nameBytes, 0, nameBytes.Length);
                        await Task.Delay(500); // pequeña pausa para separar nombre de contenido

                        using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                        {
                            byte[] buffer = new byte[1024];
                            int bytesRead;
                            while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
                            {
                                await stream.WriteAsync(buffer, 0, bytesRead);
                            }
                        }

                        Log($"Archivo enviado: {fileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Error: {ex.Message}");
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }

        private void Log(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke((MethodInvoker)(() => txtLog.AppendText($"{message}\r\n")));
            }
            else
            {
                txtLog.AppendText($"{message}\r\n");
            }
        }
    }
}
