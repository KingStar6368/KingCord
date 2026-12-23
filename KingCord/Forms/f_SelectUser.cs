using KingCord.Classes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace KingCord.Forms
{
    public partial class f_SelectUser : Form
    {
        public User SelectedUser { get; set; }
        private List<User> Users = new List<User>();

        public f_SelectUser()
        {
            InitializeComponent();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyDarkTitleBar(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Theme.ApplyDarkScrollbars(LBoxUser);
        }

        public void SetDataList(List<User> users)
        {
            Users = (users ?? new List<User>())
                .Where(x => x != null)
                .OrderBy(x => x.UserName ?? string.Empty, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            SelectedUser = null;
            LBoxUser.BeginUpdate();
            try
            {
                LBoxUser.Items.Clear();
                LBoxUser.Items.AddRange(Users.Select(x => x.UserName ?? string.Empty).ToArray());
            }
            finally
            {
                LBoxUser.EndUpdate();
            }

            if (Users.Count > 0)
            {
                LBoxUser.SelectedIndex = 0;
                SelectedUser = Users[0];
            }
            BtnDone.Enabled = SelectedUser != null;
        }

        private void BtnDone_Click(object sender, EventArgs e)
        {
            if (SelectedUser == null)
                return;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void LBoxUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LBoxUser.SelectedIndex >= 0 && LBoxUser.SelectedIndex < Users.Count)
                SelectedUser = Users[LBoxUser.SelectedIndex];
            else
                SelectedUser = null;
            if (BtnDone != null)
                BtnDone.Enabled = SelectedUser != null;
        }

        private void LBoxUser_DoubleClick(object sender, EventArgs e)
        {
            if (SelectedUser != null)
                BtnDone_Click(sender, e);
        }

        private void LBoxUser_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle bounds = e.Bounds;
            Rectangle itemRect = new Rectangle(bounds.X + 2, bounds.Y + 2,
                Math.Max(1, bounds.Width - 4), Math.Max(1, bounds.Height - 4));
            using (GraphicsPath path = Theme.CreateRoundedRect(itemRect, 6))
            using (var bg = new SolidBrush(selected ? Theme.Accent : Theme.Surface))
                e.Graphics.FillPath(bg, path);

            int dotSize = 8;
            int dotX = itemRect.Left + 16;
            int dotY = itemRect.Top + (itemRect.Height - dotSize) / 2;
            using (var dot = new SolidBrush(selected ? Color.White : Theme.AccentHover))
                e.Graphics.FillEllipse(dot, dotX, dotY, dotSize, dotSize);

            string text = e.Index < Users.Count && Users[e.Index] != null
                ? (Users[e.Index].UserName ?? string.Empty)
                : string.Empty;
            Rectangle textRect = new Rectangle(itemRect.Left + 36, itemRect.Top,
                Math.Max(0, itemRect.Width - 46), itemRect.Height);
            TextRenderer.DrawText(e.Graphics, text, Theme.BaseFont, textRect,
                selected ? Color.White : Theme.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }
}
