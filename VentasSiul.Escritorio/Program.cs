using System;
using System.Windows.Forms;
using VentasSiul.Escritorio.Forms;

namespace VentasSiul.Escritorio
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}