using System;
using System.Windows.Forms;
using transferenciaclienteForms;

namespace transferenciaclienteForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // Inicia la app cliente
        }
    }
}
