using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KingCord
{
    public partial class TextInput : Form
    {
        public string Value {  get; set; }
        public TextInput()
        {
            InitializeComponent();
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TboxValue.Text))
                MessageBox.Show("user Name Must filled");
            Value = TboxValue.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
