namespace KingCord.UserControls
{
    partial class u_tv
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing)
            {
                try { DisposeImage(); } catch { }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.PicBoxStream = new System.Windows.Forms.PictureBox();
            this.LblUserName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PicBoxStream)).BeginInit();
            this.SuspendLayout();
            // 
            // PicBoxStream
            // 
            this.PicBoxStream.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.PicBoxStream.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PicBoxStream.Location = new System.Drawing.Point(1, 27);
            this.PicBoxStream.Name = "PicBoxStream";
            this.PicBoxStream.Size = new System.Drawing.Size(148, 122);
            this.PicBoxStream.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicBoxStream.TabIndex = 0;
            this.PicBoxStream.TabStop = false;
            // 
            // LblUserName
            // 
            this.LblUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.LblUserName.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.LblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.LblUserName.Location = new System.Drawing.Point(1, 1);
            this.LblUserName.Name = "LblUserName";
            this.LblUserName.Size = new System.Drawing.Size(148, 26);
            this.LblUserName.TabIndex = 1;
            this.LblUserName.Text = "User";
            this.LblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // u_tv
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.Controls.Add(this.PicBoxStream);
            this.Controls.Add(this.LblUserName);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.Name = "u_tv";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(150, 150);
            ((System.ComponentModel.ISupportInitialize)(this.PicBoxStream)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox PicBoxStream;
        private System.Windows.Forms.Label LblUserName;
    }
}
