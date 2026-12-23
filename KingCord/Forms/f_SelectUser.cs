using KingCord.Classes;
using System;
using System.Collections.Generic;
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

        public void SetDataList(List<User> users)
        {
            Users = (users ?? new List<User>())
                .OrderBy(x => x != null ? x.UserName : string.Empty)
                .ToList();
            LBoxUser.Items.Clear();
            LBoxUser.Items.AddRange(Users.Select(x => x != null ? x.UserName : string.Empty).ToArray());
        }

        private void BtnDone_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void LBoxUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LBoxUser.SelectedIndex >= 0 && LBoxUser.SelectedIndex < Users.Count)
                SelectedUser = Users[LBoxUser.SelectedIndex];
        }
    }
}
