namespace KingCord.UserControls
{
    partial class u_tv
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PicBoxStream = new System.Windows.Forms.PictureBox();
            this.LblUserName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PicBoxStream)).BeginInit();
            this.SuspendLayout();
            // 
            // PicBoxStream
            // 
            this.PicBoxStream.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PicBoxStream.Location = new System.Drawing.Point(0, 0);
            this.PicBoxStream.Name = "PicBoxStream";
            this.PicBoxStream.Size = new System.Drawing.Size(150, 150);
            this.PicBoxStream.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PicBoxStream.TabIndex = 0;
            this.PicBoxStream.TabStop = false;
            // 
            // LblUserName
            // 
            this.LblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LblUserName.AutoSize = true;
            this.LblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUserName.Location = new System.Drawing.Point(50, 0);
            this.LblUserName.Name = "LblUserName";
            this.LblUserName.Size = new System.Drawing.Size(43, 20);
            this.LblUserName.TabIndex = 1;
            this.LblUserName.Text = "User";
            // 
            // u_tv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.LblUserName);
            this.Controls.Add(this.PicBoxStream);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "u_tv";
            ((System.ComponentModel.ISupportInitialize)(this.PicBoxStream)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicBoxStream;
        private System.Windows.Forms.Label LblUserName;
    }
}
