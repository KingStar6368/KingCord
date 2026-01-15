namespace KingCord.Forms
{
    partial class f_SelectUser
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
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LBoxUser = new System.Windows.Forms.ListBox();
            this.BtnDone = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LBoxUser
            // 
            this.LBoxUser.FormattingEnabled = true;
            this.LBoxUser.Location = new System.Drawing.Point(13, 13);
            this.LBoxUser.Name = "LBoxUser";
            this.LBoxUser.Size = new System.Drawing.Size(265, 264);
            this.LBoxUser.TabIndex = 0;
            this.LBoxUser.SelectedIndexChanged += new System.EventHandler(this.LBoxUser_SelectedIndexChanged);
            // 
            // BtnDone
            // 
            this.BtnDone.Location = new System.Drawing.Point(284, 13);
            this.BtnDone.Name = "BtnDone";
            this.BtnDone.Size = new System.Drawing.Size(75, 23);
            this.BtnDone.TabIndex = 1;
            this.BtnDone.Text = "Done";
            this.BtnDone.UseVisualStyleBackColor = true;
            this.BtnDone.Click += new System.EventHandler(this.BtnDone_Click);
            // 
            // f_SelectUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(369, 291);
            this.Controls.Add(this.BtnDone);
            this.Controls.Add(this.LBoxUser);
            this.Name = "f_SelectUser";
            this.Text = "f_SelectUser";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox LBoxUser;
        private System.Windows.Forms.Button BtnDone;
    }
}