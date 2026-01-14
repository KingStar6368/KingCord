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
            f_TextInput UserForm = new f_TextInput();
            if (MessageBox.Show("آیا سرور هستید؟", "", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                if (UserForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new f_Client(UserForm.Value));
                }
            }
            else
                Application.Run(new f_Host());
        }
    }
}
