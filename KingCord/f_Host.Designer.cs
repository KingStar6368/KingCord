namespace KingCord
{
    partial class f_Host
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
            this.BtnDef = new System.Windows.Forms.Button();
            this.BtnMic = new System.Windows.Forms.Button();
            this.BtnFile = new System.Windows.Forms.Button();
            this.BtnSend = new System.Windows.Forms.Button();
            this.TboxUserMessage = new System.Windows.Forms.TextBox();
            this.TboxMessage = new System.Windows.Forms.RichTextBox();
            this.BtnDisconnect = new System.Windows.Forms.Button();
            this.BtnHost = new System.Windows.Forms.Button();
            this.lable1 = new System.Windows.Forms.Label();
            this.lable = new System.Windows.Forms.Label();
            this.TboxPort = new System.Windows.Forms.TextBox();
            this.TboxIpAddress = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnPlayBack = new System.Windows.Forms.Button();
            this.TBarVoice = new System.Windows.Forms.TrackBar();
            this.TBarVolume = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.TBarVoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TBarVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnDef
            // 
            this.BtnDef.BackColor = System.Drawing.Color.Lime;
            this.BtnDef.Location = new System.Drawing.Point(395, 120);
            this.BtnDef.Name = "BtnDef";
            this.BtnDef.Size = new System.Drawing.Size(75, 23);
            this.BtnDef.TabIndex = 18;
            this.BtnDef.Text = "Defean";
            this.BtnDef.UseVisualStyleBackColor = false;
            this.BtnDef.Click += new System.EventHandler(this.BtnDef_Click);
            // 
            // BtnMic
            // 
            this.BtnMic.BackColor = System.Drawing.Color.Red;
            this.BtnMic.Location = new System.Drawing.Point(395, 91);
            this.BtnMic.Name = "BtnMic";
            this.BtnMic.Size = new System.Drawing.Size(75, 23);
            this.BtnMic.TabIndex = 19;
            this.BtnMic.Text = "Microphone";
            this.BtnMic.UseVisualStyleBackColor = false;
            this.BtnMic.Click += new System.EventHandler(this.BtnMic_Click);
            // 
            // BtnFile
            // 
            this.BtnFile.Location = new System.Drawing.Point(395, 61);
            this.BtnFile.Name = "BtnFile";
            this.BtnFile.Size = new System.Drawing.Size(75, 23);
            this.BtnFile.TabIndex = 17;
            this.BtnFile.Text = "SendFile";
            this.BtnFile.UseVisualStyleBackColor = true;
            this.BtnFile.Click += new System.EventHandler(this.BtnFile_Click);
            // 
            // BtnSend
            // 
            this.BtnSend.Location = new System.Drawing.Point(392, 423);
            this.BtnSend.Name = "BtnSend";
            this.BtnSend.Size = new System.Drawing.Size(75, 23);
            this.BtnSend.TabIndex = 16;
            this.BtnSend.Text = "Send";
            this.BtnSend.UseVisualStyleBackColor = true;
            this.BtnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // TboxUserMessage
            // 
            this.TboxUserMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TboxUserMessage.ForeColor = System.Drawing.Color.White;
            this.TboxUserMessage.Location = new System.Drawing.Point(12, 423);
            this.TboxUserMessage.Name = "TboxUserMessage";
            this.TboxUserMessage.Size = new System.Drawing.Size(374, 20);
            this.TboxUserMessage.TabIndex = 15;
            this.TboxUserMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TboxUserMessage_KeyDown);
            // 
            // TboxMessage
            // 
            this.TboxMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TboxMessage.ForeColor = System.Drawing.Color.White;
            this.TboxMessage.Location = new System.Drawing.Point(12, 34);
            this.TboxMessage.Name = "TboxMessage";
            this.TboxMessage.Size = new System.Drawing.Size(374, 382);
            this.TboxMessage.TabIndex = 14;
            this.TboxMessage.Text = "";
            // 
            // BtnDisconnect
            // 
            this.BtnDisconnect.Enabled = false;
            this.BtnDisconnect.Location = new System.Drawing.Point(395, 31);
            this.BtnDisconnect.Name = "BtnDisconnect";
            this.BtnDisconnect.Size = new System.Drawing.Size(75, 23);
            this.BtnDisconnect.TabIndex = 12;
            this.BtnDisconnect.Text = "Disconnect";
            this.BtnDisconnect.UseVisualStyleBackColor = true;
            this.BtnDisconnect.Click += new System.EventHandler(this.BtnDisconnect_Click);
            // 
            // BtnHost
            // 
            this.BtnHost.Location = new System.Drawing.Point(395, 2);
            this.BtnHost.Name = "BtnHost";
            this.BtnHost.Size = new System.Drawing.Size(75, 23);
            this.BtnHost.TabIndex = 13;
            this.BtnHost.Text = "Host";
            this.BtnHost.UseVisualStyleBackColor = true;
            this.BtnHost.Click += new System.EventHandler(this.BtnHost_Click);
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.BackColor = System.Drawing.Color.Transparent;
            this.lable1.ForeColor = System.Drawing.Color.White;
            this.lable1.Location = new System.Drawing.Point(220, 8);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(30, 13);
            this.lable1.TabIndex = 10;
            this.lable1.Text = "پورت";
            // 
            // lable
            // 
            this.lable.AutoSize = true;
            this.lable.BackColor = System.Drawing.Color.Transparent;
            this.lable.ForeColor = System.Drawing.Color.White;
            this.lable.Location = new System.Drawing.Point(9, 8);
            this.lable.Name = "lable";
            this.lable.Size = new System.Drawing.Size(30, 13);
            this.lable.TabIndex = 11;
            this.lable.Text = "آدرس";
            // 
            // TboxPort
            // 
            this.TboxPort.Location = new System.Drawing.Point(256, 5);
            this.TboxPort.Name = "TboxPort";
            this.TboxPort.Size = new System.Drawing.Size(130, 20);
            this.TboxPort.TabIndex = 8;
            // 
            // TboxIpAddress
            // 
            this.TboxIpAddress.Location = new System.Drawing.Point(50, 5);
            this.TboxIpAddress.Name = "TboxIpAddress";
            this.TboxIpAddress.ReadOnly = true;
            this.TboxIpAddress.Size = new System.Drawing.Size(148, 20);
            this.TboxIpAddress.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(413, 227);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 23;
            this.label2.Text = "Voice";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(413, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 24;
            this.label1.Text = "Volume";
            // 
            // BtnPlayBack
            // 
            this.BtnPlayBack.BackColor = System.Drawing.Color.Red;
            this.BtnPlayBack.Location = new System.Drawing.Point(395, 149);
            this.BtnPlayBack.Name = "BtnPlayBack";
            this.BtnPlayBack.Size = new System.Drawing.Size(75, 23);
            this.BtnPlayBack.TabIndex = 22;
            this.BtnPlayBack.Text = "PlayBack";
            this.BtnPlayBack.UseVisualStyleBackColor = false;
            this.BtnPlayBack.Click += new System.EventHandler(this.BtnPlayBack_Click);
            // 
            // TBarVoice
            // 
            this.TBarVoice.Location = new System.Drawing.Point(395, 243);
            this.TBarVoice.Maximum = 20;
            this.TBarVoice.Name = "TBarVoice";
            this.TBarVoice.Size = new System.Drawing.Size(78, 45);
            this.TBarVoice.TabIndex = 20;
            this.TBarVoice.Value = 10;
            this.TBarVoice.ValueChanged += new System.EventHandler(this.TBarVoice_ValueChanged);
            // 
            // TBarVolume
            // 
            this.TBarVolume.Location = new System.Drawing.Point(392, 195);
            this.TBarVolume.Name = "TBarVolume";
            this.TBarVolume.Size = new System.Drawing.Size(78, 45);
            this.TBarVolume.TabIndex = 21;
            this.TBarVolume.Value = 10;
            this.TBarVolume.ValueChanged += new System.EventHandler(this.TBarVolume_ValueChanged);
            // 
            // f_Host
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(484, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnPlayBack);
            this.Controls.Add(this.TBarVoice);
            this.Controls.Add(this.TBarVolume);
            this.Controls.Add(this.BtnDef);
            this.Controls.Add(this.BtnMic);
            this.Controls.Add(this.BtnFile);
            this.Controls.Add(this.BtnSend);
            this.Controls.Add(this.TboxUserMessage);
            this.Controls.Add(this.TboxMessage);
            this.Controls.Add(this.BtnDisconnect);
            this.Controls.Add(this.BtnHost);
            this.Controls.Add(this.lable1);
            this.Controls.Add(this.lable);
            this.Controls.Add(this.TboxPort);
            this.Controls.Add(this.TboxIpAddress);
            this.Name = "f_Host";
            this.Text = "Host";
            ((System.ComponentModel.ISupportInitialize)(this.TBarVoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TBarVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnDef;
        private System.Windows.Forms.Button BtnMic;
        private System.Windows.Forms.Button BtnFile;
        private System.Windows.Forms.Button BtnSend;
        private System.Windows.Forms.TextBox TboxUserMessage;
        private System.Windows.Forms.RichTextBox TboxMessage;
        private System.Windows.Forms.Button BtnDisconnect;
        private System.Windows.Forms.Button BtnHost;
        private System.Windows.Forms.Label lable1;
        private System.Windows.Forms.Label lable;
        private System.Windows.Forms.TextBox TboxPort;
        private System.Windows.Forms.TextBox TboxIpAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnPlayBack;
        private System.Windows.Forms.TrackBar TBarVoice;
        private System.Windows.Forms.TrackBar TBarVolume;
    }
}