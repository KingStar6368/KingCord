using System;
using System.Drawing;
using System.Windows.Forms;

namespace KingCord.UserControls
{
    public partial class u_tv : UserControl
    {
        public string UserId { get; set; }
        public string UserName { get; set; }

        public u_tv(string UserId, string UserName)
        {
            InitializeComponent();
            this.UserId = UserId;
            this.UserName = string.IsNullOrEmpty(UserName) ? "User" : UserName;
            LblUserName.Text = this.UserName;
        }

        public void SetSize(int Width, int Height)
        {
            this.Size = new Size(Width, Height);
        }

        public void SetPicBox(Bitmap image)
        {
            var old = PicBoxStream.Image;
            PicBoxStream.Image = image;
            if (old != null && !ReferenceEquals(old, image))
                old.Dispose();
        }

        public void DisposeImage()
        {
            var old = PicBoxStream.Image;
            PicBoxStream.Image = null;
            if (old != null)
                old.Dispose();
        }
    }
}
