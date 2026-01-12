using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KingCord
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            PacketCripto.Init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (MessageBox.Show("آیا سرور هستید؟", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                Application.Run(new f_Host());
            else
                Application.Run(new f_Client());
        }
    }
}
