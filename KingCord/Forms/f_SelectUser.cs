using KingCord.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KingCord.Forms
{
    public partial class f_SelectUser : Form
    {
        public User SelectedUser { get; set;  }
        private List<User> Users = new List<User>();
        public f_SelectUser()
        {
            InitializeComponent();
        }
        public void SetDataList(List<User> users)
        {
            Users = users.OrderBy(x=>x.UserName).ToList();
            LBoxUser.Items.AddRange(users.Select(x=>x.UserName).OrderBy(x=>x).ToArray());
        }

        private void BtnDone_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void LBoxUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedUser = Users[LBoxUser.SelectedIndex];
        }
    }
}
