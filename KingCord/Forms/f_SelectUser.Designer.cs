namespace KingCord.Forms
{
    partial class f_SelectUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.PanelListWrap = new KingCord.RoundedPanel();
            this.LBoxUser = new System.Windows.Forms.ListBox();
            this.BtnDone = new KingCord.RoundedButton();
            this.BtnCancel = new KingCord.RoundedButton();
            this.PanelListWrap.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Choose a recipient";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.lblSubtitle.Location = new System.Drawing.Point(26, 50);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(193, 13);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Select a user to send the file to.";
            // 
            // PanelListWrap
            // 
            this.PanelListWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.PanelListWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelListWrap.BorderThickness = 1;
            this.PanelListWrap.Controls.Add(this.LBoxUser);
            this.PanelListWrap.CornerRadius = 10;
            this.PanelListWrap.Location = new System.Drawing.Point(22, 78);
            this.PanelListWrap.Name = "PanelListWrap";
            this.PanelListWrap.Padding = new System.Windows.Forms.Padding(6);
            this.PanelListWrap.Size = new System.Drawing.Size(386, 338);
            this.PanelListWrap.TabIndex = 2;
            // 
            // LBoxUser
            // 
            this.LBoxUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.LBoxUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LBoxUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LBoxUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.LBoxUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.LBoxUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.LBoxUser.FormattingEnabled = true;
            this.LBoxUser.IntegralHeight = false;
            this.LBoxUser.ItemHeight = 40;
            this.LBoxUser.Location = new System.Drawing.Point(6, 6);
            this.LBoxUser.Name = "LBoxUser";
            this.LBoxUser.Size = new System.Drawing.Size(374, 326);
            this.LBoxUser.TabIndex = 0;
            this.LBoxUser.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.LBoxUser_DrawItem);
            this.LBoxUser.SelectedIndexChanged += new System.EventHandler(this.LBoxUser_SelectedIndexChanged);
            this.LBoxUser.DoubleClick += new System.EventHandler(this.LBoxUser_DoubleClick);
            // 
            // BtnDone
            // 
            this.BtnDone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(242)))));
            this.BtnDone.CornerRadius = 8;
            this.BtnDone.ForeColor = System.Drawing.Color.White;
            this.BtnDone.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(118)))), ((int)(((byte)(255)))));
            this.BtnDone.Location = new System.Drawing.Point(276, 434);
            this.BtnDone.Name = "BtnDone";
            this.BtnDone.Size = new System.Drawing.Size(132, 38);
            this.BtnDone.TabIndex = 3;
            this.BtnDone.Text = "Send File";
            this.BtnDone.Click += new System.EventHandler(this.BtnDone_Click);
            // 
            // BtnCancel
            // 
            this.BtnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnCancel.BorderThickness = 1;
            this.BtnCancel.CornerRadius = 8;
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnCancel.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.BtnCancel.Location = new System.Drawing.Point(170, 434);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(96, 38);
            this.BtnCancel.TabIndex = 4;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // f_SelectUser
            // 
            this.AcceptButton = this.BtnDone;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(430, 492);
            this.Controls.Add(this.BtnCancel);
            this.Controls.Add(this.BtnDone);
            this.Controls.Add(this.PanelListWrap);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "f_SelectUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "KingCord — Select User";
            this.PanelListWrap.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private KingCord.RoundedPanel PanelListWrap;
        private System.Windows.Forms.ListBox LBoxUser;
        private KingCord.RoundedButton BtnDone;
        private KingCord.RoundedButton BtnCancel;
    }
}
