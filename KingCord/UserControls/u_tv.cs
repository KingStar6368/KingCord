using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KingCord.UserControls
{
    public partial class u_tv : UserControl
    {
        public string UserId { get; set; }
        public string UserName { get; set; }

        public u_tv(string UserId,string UserName)
        {
            InitializeComponent();
            this.UserId = UserId;
            this.UserName = UserName;
            LblUserName.Text = UserName;
            CheckForIllegalCrossThreadCalls = false;
        }
        public void SetSize(int Width,int Height)
        {
            this.Size = new Size(Width, Height);
        }
        public void SetPicBox(Bitmap image)
        {
            PicBoxStream.Image = image;
        }
    }
}
