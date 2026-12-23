namespace KingCord
{
    partial class f_TextInput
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.PanelInputWrap = new KingCord.RoundedPanel();
            this.TboxValue = new System.Windows.Forms.TextBox();
            this.BtnSubmit = new KingCord.RoundedButton();
            this.PanelInputWrap.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.label1.Location = new System.Drawing.Point(24, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Join the conversation";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.lblHint.Location = new System.Drawing.Point(26, 50);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(255, 13);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Pick a display name. Others will see it in chat.";
            // 
            // PanelInputWrap
            // 
            this.PanelInputWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.PanelInputWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelInputWrap.BorderThickness = 1;
            this.PanelInputWrap.Controls.Add(this.TboxValue);
            this.PanelInputWrap.CornerRadius = 8;
            this.PanelInputWrap.Location = new System.Drawing.Point(22, 78);
            this.PanelInputWrap.Name = "PanelInputWrap";
            this.PanelInputWrap.Padding = new System.Windows.Forms.Padding(12, 9, 12, 9);
            this.PanelInputWrap.Size = new System.Drawing.Size(336, 38);
            this.PanelInputWrap.TabIndex = 2;
            // 
            // TboxValue
            // 
            this.TboxValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.TboxValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TboxValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TboxValue.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.TboxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.TboxValue.Location = new System.Drawing.Point(12, 9);
            this.TboxValue.Name = "TboxValue";
            this.TboxValue.Size = new System.Drawing.Size(312, 19);
            this.TboxValue.TabIndex = 0;
            // 
            // BtnSubmit
            // 
            this.BtnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(242)))));
            this.BtnSubmit.CornerRadius = 8;
            this.BtnSubmit.ForeColor = System.Drawing.Color.White;
            this.BtnSubmit.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(118)))), ((int)(((byte)(255)))));
            this.BtnSubmit.Location = new System.Drawing.Point(238, 132);
            this.BtnSubmit.Name = "BtnSubmit";
            this.BtnSubmit.Size = new System.Drawing.Size(120, 38);
            this.BtnSubmit.TabIndex = 3;
            this.BtnSubmit.Text = "Continue";
            this.BtnSubmit.Click += new System.EventHandler(this.BtnSubmit_Click);
            // 
            // f_TextInput
            // 
            this.AcceptButton = this.BtnSubmit;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(380, 190);
            this.Controls.Add(this.BtnSubmit);
            this.Controls.Add(this.PanelInputWrap);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "f_TextInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KingCord — Display Name";
            this.PanelInputWrap.ResumeLayout(false);
            this.PanelInputWrap.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblHint;
        private KingCord.RoundedPanel PanelInputWrap;
        private System.Windows.Forms.TextBox TboxValue;
        private KingCord.RoundedButton BtnSubmit;
    }
}
