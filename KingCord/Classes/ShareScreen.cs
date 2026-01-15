using KingCord.UserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KingCord.Classes
{
    [Serializable]
    public class ImageData
    {
        public Image Image { get; set; }
        public ImageData(Image image)
        {

        }
    }
    public class StreamSize
    {
        public int Index { get; set; }
        public u_tv u_Tv { get; set; }
        public double StartWidth { get; set; }
        public double StartHeight { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
    public static class ShareScreen
    {
        public static List<u_tv> Tv_Shares { get; set; } = new List<u_tv>();
        public static Bitmap GetScreen()
        {
            MemoryStream ms = new MemoryStream();
            Bitmap bitmap = new Bitmap(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
            Graphics gra = Graphics.FromImage(bitmap);
            gra.CopyFromScreen(0, 0, 0, 0, new Size(bitmap.Width, bitmap.Height));
            bitmap.Save(ms, ImageFormat.Jpeg);
            ms.Flush();
            ms.Close();
            return bitmap;
        }
        public static List<StreamSize> AddNewTv(double Width, double Height)
        {
            List<StreamSize> Sizes = new List<StreamSize>();
            double UserControl_Width = Width;
            double UserControl_Height = Height;
            int RowSize = 2;
            int rows = (int)Math.Round(((double)Tv_Shares.Count / RowSize),MidpointRounding.AwayFromZero);
            if (rows == 0)
                rows = 1;
            UserControl_Width = Width / 2;
            UserControl_Height = Height / rows;
            int cols = rows * 2;
            int spcaeleft = cols - Tv_Shares.Count;
            for (int row = 1, Index = 0; row <= rows; row++)
            {
                for (int col = 1; col <= RowSize; col++, Index++)
                {
                    if (Index+1 == Tv_Shares.Count && spcaeleft >= 1)
                        Sizes.Add(new StreamSize()
                        {
                            Index = Index,
                            Width = UserControl_Width * 2,
                            Height = UserControl_Height,
                            StartHeight = UserControl_Height*(row-1),
                            StartWidth = UserControl_Width* (col-1),
                            u_Tv = Tv_Shares[Index],
                        });
                    else if(Index + 1 <= Tv_Shares.Count)
                        Sizes.Add(new StreamSize()
                        {
                            Index = Index,
                            Width = UserControl_Width,
                            Height = UserControl_Height,
                            StartHeight = UserControl_Height * (row-1),
                            StartWidth = UserControl_Width * (col-1),
                            u_Tv = Tv_Shares[Index],
                        });
                }
            }
            return Sizes;
        }
    }
}
