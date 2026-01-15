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
            this.TBarVolume = new System.Windows.Forms.TrackBar();
            this.TBarVoice = new System.Windows.Forms.TrackBar();
            this.BtnPlayBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TbControlP1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.TbControlP2 = new System.Windows.Forms.TabPage();
            this.BtnShare = new System.Windows.Forms.Button();
            this.BtnWebCam = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.TBarVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TBarVoice)).BeginInit();
            this.TbControlP1.SuspendLayout();
            this.tabPage1.SuspendLayout();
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
            this.BtnConnect.Anchor = System.Windows.Forms.AnchorStyles.Right;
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
            this.BtnDisconnect.Anchor = System.Windows.Forms.AnchorStyles.Right;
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
            this.TboxMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TboxMessage.ForeColor = System.Drawing.Color.White;
            this.TboxMessage.Location = new System.Drawing.Point(3, 3);
            this.TboxMessage.Name = "TboxMessage";
            this.TboxMessage.Size = new System.Drawing.Size(363, 353);
            this.TboxMessage.TabIndex = 3;
            this.TboxMessage.Text = "";
            // 
            // TboxUserMessage
            // 
            this.TboxUserMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.BtnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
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
            this.BtnFile.Anchor = System.Windows.Forms.AnchorStyles.Right;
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
            this.BtnMic.Anchor = System.Windows.Forms.AnchorStyles.Right;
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
            this.BtnDef.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BtnDef.BackColor = System.Drawing.Color.Lime;
            this.BtnDef.Location = new System.Drawing.Point(398, 127);
            this.BtnDef.Name = "BtnDef";
            this.BtnDef.Size = new System.Drawing.Size(75, 23);
            this.BtnDef.TabIndex = 7;
            this.BtnDef.Text = "Defean";
            this.BtnDef.UseVisualStyleBackColor = false;
            this.BtnDef.Click += new System.EventHandler(this.BtnDef_Click);
            // 
            // TBarVolume
            // 
            this.TBarVolume.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.TBarVolume.Location = new System.Drawing.Point(398, 263);
            this.TBarVolume.Name = "TBarVolume";
            this.TBarVolume.Size = new System.Drawing.Size(78, 45);
            this.TBarVolume.TabIndex = 8;
            this.TBarVolume.Value = 10;
            this.TBarVolume.ValueChanged += new System.EventHandler(this.TBarVolme_ValueChanged);
            // 
            // TBarVoice
            // 
            this.TBarVoice.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.TBarVoice.Location = new System.Drawing.Point(398, 323);
            this.TBarVoice.Maximum = 20;
            this.TBarVoice.Name = "TBarVoice";
            this.TBarVoice.Size = new System.Drawing.Size(78, 45);
            this.TBarVoice.TabIndex = 8;
            this.TBarVoice.Value = 10;
            this.TBarVoice.ValueChanged += new System.EventHandler(this.TBarVoice_ValueChanged);
            // 
            // BtnPlayBack
            // 
            this.BtnPlayBack.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BtnPlayBack.BackColor = System.Drawing.Color.Red;
            this.BtnPlayBack.Location = new System.Drawing.Point(398, 156);
            this.BtnPlayBack.Name = "BtnPlayBack";
            this.BtnPlayBack.Size = new System.Drawing.Size(75, 23);
            this.BtnPlayBack.TabIndex = 9;
            this.BtnPlayBack.Text = "PlayBack";
            this.BtnPlayBack.UseVisualStyleBackColor = false;
            this.BtnPlayBack.Click += new System.EventHandler(this.BtnPlayBack_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(419, 243);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Volume";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(419, 307);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Voice";
            // 
            // TbControlP1
            // 
            this.TbControlP1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TbControlP1.Controls.Add(this.tabPage1);
            this.TbControlP1.Controls.Add(this.TbControlP2);
            this.TbControlP1.Location = new System.Drawing.Point(12, 38);
            this.TbControlP1.Name = "TbControlP1";
            this.TbControlP1.SelectedIndex = 0;
            this.TbControlP1.Size = new System.Drawing.Size(377, 385);
            this.TbControlP1.TabIndex = 11;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.TboxMessage);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(369, 359);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Chat";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // TbControlP2
            // 
            this.TbControlP2.Location = new System.Drawing.Point(4, 22);
            this.TbControlP2.Name = "TbControlP2";
            this.TbControlP2.Padding = new System.Windows.Forms.Padding(3);
            this.TbControlP2.Size = new System.Drawing.Size(369, 359);
            this.TbControlP2.TabIndex = 1;
            this.TbControlP2.Text = "Stream";
            this.TbControlP2.UseVisualStyleBackColor = true;
            // 
            // BtnShare
            // 
            this.BtnShare.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BtnShare.BackColor = System.Drawing.Color.Red;
            this.BtnShare.Location = new System.Drawing.Point(398, 185);
            this.BtnShare.Name = "BtnShare";
            this.BtnShare.Size = new System.Drawing.Size(75, 23);
            this.BtnShare.TabIndex = 6;
            this.BtnShare.Text = "Share";
            this.BtnShare.UseVisualStyleBackColor = false;
            this.BtnShare.Click += new System.EventHandler(this.BtnShare_Click);
            // 
            // BtnWebCam
            // 
            this.BtnWebCam.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BtnWebCam.BackColor = System.Drawing.Color.Red;
            this.BtnWebCam.Location = new System.Drawing.Point(398, 214);
            this.BtnWebCam.Name = "BtnWebCam";
            this.BtnWebCam.Size = new System.Drawing.Size(75, 23);
            this.BtnWebCam.TabIndex = 6;
            this.BtnWebCam.Text = "WebCam";
            this.BtnWebCam.UseVisualStyleBackColor = false;
            this.BtnWebCam.Click += new System.EventHandler(this.BtnWebCam_Click);
            // 
            // f_Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(481, 463);
            this.Controls.Add(this.TbControlP1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnPlayBack);
            this.Controls.Add(this.TBarVoice);
            this.Controls.Add(this.TBarVolume);
            this.Controls.Add(this.BtnDef);
            this.Controls.Add(this.BtnMic);
            this.Controls.Add(this.BtnWebCam);
            this.Controls.Add(this.BtnShare);
            this.Controls.Add(this.BtnFile);
            this.Controls.Add(this.BtnSend);
            this.Controls.Add(this.TboxUserMessage);
            this.Controls.Add(this.BtnDisconnect);
            this.Controls.Add(this.BtnConnect);
            this.Controls.Add(this.lable1);
            this.Controls.Add(this.lable);
            this.Controls.Add(this.TboxPort);
            this.Controls.Add(this.TboxIpAddress);
            this.Name = "f_Client";
            this.Text = "کاربر";
            ((System.ComponentModel.ISupportInitialize)(this.TBarVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TBarVoice)).EndInit();
            this.TbControlP1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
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
        private System.Windows.Forms.TrackBar TBarVolume;
        private System.Windows.Forms.TrackBar TBarVoice;
        private System.Windows.Forms.Button BtnPlayBack;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl TbControlP1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage TbControlP2;
        private System.Windows.Forms.Button BtnShare;
        private System.Windows.Forms.Button BtnWebCam;
    }
}

