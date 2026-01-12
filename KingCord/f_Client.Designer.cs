namespace KingCord
{
    partial class f_Client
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
            this.TboxIpAddress = new System.Windows.Forms.TextBox();
            this.TboxPort = new System.Windows.Forms.TextBox();
            this.lable = new System.Windows.Forms.Label();
            this.lable1 = new System.Windows.Forms.Label();
            this.BtnConnect = new System.Windows.Forms.Button();
            this.BtnDisconnect = new System.Windows.Forms.Button();
            this.TboxMessage = new System.Windows.Forms.RichTextBox();
            this.TboxUserMessage = new System.Windows.Forms.TextBox();
            this.BtnSend = new System.Windows.Forms.Button();
            this.BtnFile = new System.Windows.Forms.Button();
            this.BtnMic = new System.Windows.Forms.Button();
            this.BtnDef = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TboxIpAddress
            // 
            this.TboxIpAddress.Location = new System.Drawing.Point(53, 12);
            this.TboxIpAddress.Name = "TboxIpAddress";
            this.TboxIpAddress.Size = new System.Drawing.Size(148, 20);
            this.TboxIpAddress.TabIndex = 0;
            this.TboxIpAddress.Text = "127.0.0.1";
            // 
            // TboxPort
            // 
            this.TboxPort.Location = new System.Drawing.Point(259, 12);
            this.TboxPort.Name = "TboxPort";
            this.TboxPort.Size = new System.Drawing.Size(130, 20);
            this.TboxPort.TabIndex = 0;
            // 
            // lable
            // 
            this.lable.AutoSize = true;
            this.lable.BackColor = System.Drawing.Color.Transparent;
            this.lable.ForeColor = System.Drawing.Color.White;
            this.lable.Location = new System.Drawing.Point(12, 15);
            this.lable.Name = "lable";
            this.lable.Size = new System.Drawing.Size(30, 13);
            this.lable.TabIndex = 1;
            this.lable.Text = "آدرس";
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.BackColor = System.Drawing.Color.Transparent;
            this.lable1.ForeColor = System.Drawing.Color.White;
            this.lable1.Location = new System.Drawing.Point(223, 15);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(30, 13);
            this.lable1.TabIndex = 1;
            this.lable1.Text = "پورت";
            // 
            // BtnConnect
            // 
            this.BtnConnect.Location = new System.Drawing.Point(398, 9);
            this.BtnConnect.Name = "BtnConnect";
            this.BtnConnect.Size = new System.Drawing.Size(75, 23);
            this.BtnConnect.TabIndex = 2;
            this.BtnConnect.Text = "Connect";
            this.BtnConnect.UseVisualStyleBackColor = true;
            this.BtnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // BtnDisconnect
            // 
            this.BtnDisconnect.Enabled = false;
            this.BtnDisconnect.Location = new System.Drawing.Point(398, 38);
            this.BtnDisconnect.Name = "BtnDisconnect";
            this.BtnDisconnect.Size = new System.Drawing.Size(75, 23);
            this.BtnDisconnect.TabIndex = 2;
            this.BtnDisconnect.Text = "Disconnect";
            this.BtnDisconnect.UseVisualStyleBackColor = true;
            this.BtnDisconnect.Click += new System.EventHandler(this.BtnDisconnect_Click);
            // 
            // TboxMessage
            // 
            this.TboxMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TboxMessage.ForeColor = System.Drawing.Color.White;
            this.TboxMessage.Location = new System.Drawing.Point(15, 41);
            this.TboxMessage.Name = "TboxMessage";
            this.TboxMessage.Size = new System.Drawing.Size(374, 382);
            this.TboxMessage.TabIndex = 3;
            this.TboxMessage.Text = "";
            // 
            // TboxUserMessage
            // 
            this.TboxUserMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TboxUserMessage.ForeColor = System.Drawing.Color.White;
            this.TboxUserMessage.Location = new System.Drawing.Point(15, 430);
            this.TboxUserMessage.Name = "TboxUserMessage";
            this.TboxUserMessage.Size = new System.Drawing.Size(374, 20);
            this.TboxUserMessage.TabIndex = 4;
            this.TboxUserMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TboxUserMessage_KeyDown);
            // 
            // BtnSend
            // 
            this.BtnSend.Location = new System.Drawing.Point(395, 430);
            this.BtnSend.Name = "BtnSend";
            this.BtnSend.Size = new System.Drawing.Size(75, 23);
            this.BtnSend.TabIndex = 5;
            this.BtnSend.Text = "Send";
            this.BtnSend.UseVisualStyleBackColor = true;
            this.BtnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // BtnFile
            // 
            this.BtnFile.Location = new System.Drawing.Point(398, 68);
            this.BtnFile.Name = "BtnFile";
            this.BtnFile.Size = new System.Drawing.Size(75, 23);
            this.BtnFile.TabIndex = 6;
            this.BtnFile.Text = "SendFile";
            this.BtnFile.UseVisualStyleBackColor = true;
            this.BtnFile.Click += new System.EventHandler(this.BtnFile_Click);
            // 
            // BtnMic
            // 
            this.BtnMic.BackColor = System.Drawing.Color.Red;
            this.BtnMic.Location = new System.Drawing.Point(398, 98);
            this.BtnMic.Name = "BtnMic";
            this.BtnMic.Size = new System.Drawing.Size(75, 23);
            this.BtnMic.TabIndex = 7;
            this.BtnMic.Text = "Microphone";
            this.BtnMic.UseVisualStyleBackColor = false;
            this.BtnMic.Click += new System.EventHandler(this.BtnMic_Click);
            // 
            // BtnDef
            // 
            this.BtnDef.BackColor = System.Drawing.Color.Lime;
            this.BtnDef.Location = new System.Drawing.Point(398, 127);
            this.BtnDef.Name = "BtnDef";
            this.BtnDef.Size = new System.Drawing.Size(75, 23);
            this.BtnDef.TabIndex = 7;
            this.BtnDef.Text = "Defean";
            this.BtnDef.UseVisualStyleBackColor = false;
            this.BtnDef.Click += new System.EventHandler(this.BtnDef_Click);
            // 
            // Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(485, 463);
            this.Controls.Add(this.BtnDef);
            this.Controls.Add(this.BtnMic);
            this.Controls.Add(this.BtnFile);
            this.Controls.Add(this.BtnSend);
            this.Controls.Add(this.TboxUserMessage);
            this.Controls.Add(this.TboxMessage);
            this.Controls.Add(this.BtnDisconnect);
            this.Controls.Add(this.BtnConnect);
            this.Controls.Add(this.lable1);
            this.Controls.Add(this.lable);
            this.Controls.Add(this.TboxPort);
            this.Controls.Add(this.TboxIpAddress);
            this.Name = "Client";
            this.Text = "کاربر";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TboxIpAddress;
        private System.Windows.Forms.TextBox TboxPort;
        private System.Windows.Forms.Label lable;
        private System.Windows.Forms.Label lable1;
        private System.Windows.Forms.Button BtnConnect;
        private System.Windows.Forms.Button BtnDisconnect;
        private System.Windows.Forms.RichTextBox TboxMessage;
        private System.Windows.Forms.TextBox TboxUserMessage;
        private System.Windows.Forms.Button BtnSend;
        private System.Windows.Forms.Button BtnFile;
        private System.Windows.Forms.Button BtnMic;
        private System.Windows.Forms.Button BtnDef;
    }
}

