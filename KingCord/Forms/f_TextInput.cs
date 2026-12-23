using System;
using System.Windows.Forms;

namespace KingCord
{
    public partial class f_TextInput : Form
    {
        public string Value { get; set; }

        public f_TextInput()
        {
            InitializeComponent();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyDarkTitleBar(this);
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string name = (TboxValue.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show(this, "Please enter a display name.", "KingCord",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TboxValue.Focus();
                return;
            }
            Value = name;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
