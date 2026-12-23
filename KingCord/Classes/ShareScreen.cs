using KingCord.UserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KingCord.Classes
{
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

        private static readonly ImageCodecInfo JpegEncoder =
            ImageCodecInfo.GetImageEncoders().First(c => c.MimeType == "image/jpeg");

        public static byte[] GetScreenJpeg(int quality = 50)
        {
            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            using (var bmp = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format24bppRgb))
            {
                using (var g = Graphics.FromImage(bmp))
                    g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);

                using (var ms = new MemoryStream(64 * 1024))
                using (var ep = new EncoderParameters(1))
                {
                    ep.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);
                    bmp.Save(ms, JpegEncoder, ep);
                    return ms.ToArray();
                }
            }
        }

        private static Bitmap DecodeJpeg(byte[] data)
        {
            try
            {
                using (var ms = new MemoryStream(data, false))
                using (var tmp = Image.FromStream(ms))
                {
                    return new Bitmap(tmp);
                }
            }
            catch
            {
                return null;
            }
        }

        public static void UpdateShare(string userId, string userName, byte[] jpeg, TabPage container)
        {
            if (jpeg == null || container == null || container.IsDisposed)
                return;

            Bitmap bmp = DecodeJpeg(jpeg);
            if (bmp == null)
                return;

            var existing = Tv_Shares.FirstOrDefault(x => x.UserId == userId);
            if (existing == null)
            {
                var tv = new u_tv(userId, userName);
                tv.SetPicBox(bmp);
                Tv_Shares.Add(tv);
                RebuildLayout(container);
            }
            else
            {
                existing.SetPicBox(bmp);
            }
        }

        private static void RebuildLayout(TabPage container)
        {
            container.SuspendLayout();
            try
            {
                container.Controls.Clear();
                var sizes = AddNewTv(container.Size.Width, container.Size.Height);
                foreach (var size in sizes)
                {
                    if (size.u_Tv == null)
                        continue;
                    size.u_Tv.Size = new Size(Math.Max(1, (int)size.Width), Math.Max(1, (int)size.Height));
                    size.u_Tv.Location = new Point((int)size.StartWidth, (int)size.StartHeight);
                    container.Controls.Add(size.u_Tv);
                }
            }
            finally
            {
                container.ResumeLayout(true);
            }
        }

        public static List<StreamSize> AddNewTv(double Width, double Height)
        {
            List<StreamSize> Sizes = new List<StreamSize>();
            if (Tv_Shares.Count == 0 || Width <= 0 || Height <= 0)
                return Sizes;

            int RowSize = 2;
            int rows = (int)Math.Round(((double)Tv_Shares.Count / RowSize), MidpointRounding.AwayFromZero);
            if (rows == 0)
                rows = 1;

            double UserControl_Width = Width / 2;
            double UserControl_Height = Height / rows;
            int cols = rows * 2;
            int spcaeleft = cols - Tv_Shares.Count;

            for (int row = 1, Index = 0; row <= rows; row++)
            {
                for (int col = 1; col <= RowSize; col++, Index++)
                {
                    if (Index + 1 == Tv_Shares.Count && spcaeleft >= 1)
                    {
                        Sizes.Add(new StreamSize()
                        {
                            Index = Index,
                            Width = UserControl_Width * 2,
                            Height = UserControl_Height,
                            StartHeight = UserControl_Height * (row - 1),
                            StartWidth = UserControl_Width * (col - 1),
                            u_Tv = Tv_Shares[Index],
                        });
                    }
                    else if (Index + 1 <= Tv_Shares.Count)
                    {
                        Sizes.Add(new StreamSize()
                        {
                            Index = Index,
                            Width = UserControl_Width,
                            Height = UserControl_Height,
                            StartHeight = UserControl_Height * (row - 1),
                            StartWidth = UserControl_Width * (col - 1),
                            u_Tv = Tv_Shares[Index],
                        });
                    }
                }
            }
            return Sizes;
        }
    }
}
