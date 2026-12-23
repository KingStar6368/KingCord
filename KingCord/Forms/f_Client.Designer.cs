namespace KingCord
{
    partial class f_Client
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
            this.PanelTop = new System.Windows.Forms.Panel();
            this.PanelTopBorder = new System.Windows.Forms.Panel();
            this.PanelBrandMark = new System.Windows.Forms.Panel();
            this.LblBrand = new System.Windows.Forms.Label();
            this.LblBrandSub = new System.Windows.Forms.Label();
            this.lable = new System.Windows.Forms.Label();
            this.PanelIpWrap = new KingCord.RoundedPanel();
            this.TboxIpAddress = new System.Windows.Forms.TextBox();
            this.lable1 = new System.Windows.Forms.Label();
            this.PanelPortWrap = new KingCord.RoundedPanel();
            this.TboxPort = new System.Windows.Forms.TextBox();
            this.BtnConnect = new KingCord.RoundedButton();
            this.BtnDisconnect = new KingCord.RoundedButton();
            this.PanelBody = new System.Windows.Forms.Panel();
            this.PanelMain = new System.Windows.Forms.Panel();
            this.TbControlP1 = new KingCord.DarkTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.PanelChatWrap = new KingCord.RoundedPanel();
            this.TboxMessage = new System.Windows.Forms.RichTextBox();
            this.PanelChatInput = new System.Windows.Forms.Panel();
            this.PanelInputWrap = new KingCord.RoundedPanel();
            this.TboxUserMessage = new System.Windows.Forms.TextBox();
            this.PanelSendGap = new System.Windows.Forms.Panel();
            this.BtnSend = new KingCord.RoundedButton();
            this.TbControlP2 = new System.Windows.Forms.TabPage();
            this.LblStreamEmpty = new System.Windows.Forms.Label();
            this.PanelSidebar = new System.Windows.Forms.Panel();
            this.LblVoiceSection = new System.Windows.Forms.Label();
            this.BtnMic = new KingCord.RoundedButton();
            this.BtnDef = new KingCord.RoundedButton();
            this.BtnPlayBack = new KingCord.RoundedButton();
            this.LblMicVolume = new System.Windows.Forms.Label();
            this.TBarVoice = new KingCord.ModernSlider();
            this.LblPlaybackVolume = new System.Windows.Forms.Label();
            this.TBarVolume = new KingCord.ModernSlider();
            this.PanelSep1 = new System.Windows.Forms.Panel();
            this.LblStreamSection = new System.Windows.Forms.Label();
            this.BtnShare = new KingCord.RoundedButton();
            this.BtnWebCam = new KingCord.RoundedButton();
            this.PanelSep2 = new System.Windows.Forms.Panel();
            this.LblFilesSection = new System.Windows.Forms.Label();
            this.BtnFile = new KingCord.RoundedButton();
            this.LblSidebarFooter = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.PanelTop.SuspendLayout();
            this.PanelIpWrap.SuspendLayout();
            this.PanelPortWrap.SuspendLayout();
            this.PanelBody.SuspendLayout();
            this.PanelMain.SuspendLayout();
            this.TbControlP1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.PanelChatWrap.SuspendLayout();
            this.PanelChatInput.SuspendLayout();
            this.PanelInputWrap.SuspendLayout();
            this.TbControlP2.SuspendLayout();
            this.PanelSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelTop
            // 
            this.PanelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.PanelTop.Controls.Add(this.PanelTopBorder);
            this.PanelTop.Controls.Add(this.PanelBrandMark);
            this.PanelTop.Controls.Add(this.LblBrand);
            this.PanelTop.Controls.Add(this.LblBrandSub);
            this.PanelTop.Controls.Add(this.lable);
            this.PanelTop.Controls.Add(this.PanelIpWrap);
            this.PanelTop.Controls.Add(this.lable1);
            this.PanelTop.Controls.Add(this.PanelPortWrap);
            this.PanelTop.Controls.Add(this.BtnConnect);
            this.PanelTop.Controls.Add(this.BtnDisconnect);
            this.PanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.PanelTop.Location = new System.Drawing.Point(0, 0);
            this.PanelTop.Name = "PanelTop";
            this.PanelTop.Size = new System.Drawing.Size(1100, 70);
            this.PanelTop.TabIndex = 0;
            // 
            // PanelTopBorder
            // 
            this.PanelTopBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelTopBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PanelTopBorder.Location = new System.Drawing.Point(0, 69);
            this.PanelTopBorder.Name = "PanelTopBorder";
            this.PanelTopBorder.Size = new System.Drawing.Size(1100, 1);
            this.PanelTopBorder.TabIndex = 1;
            // 
            // PanelBrandMark
            // 
            this.PanelBrandMark.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(242)))));
            this.PanelBrandMark.Location = new System.Drawing.Point(22, 18);
            this.PanelBrandMark.Name = "PanelBrandMark";
            this.PanelBrandMark.Size = new System.Drawing.Size(4, 34);
            this.PanelBrandMark.TabIndex = 2;
            // 
            // LblBrand
            // 
            this.LblBrand.AutoSize = true;
            this.LblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.LblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.LblBrand.Location = new System.Drawing.Point(36, 11);
            this.LblBrand.Name = "LblBrand";
            this.LblBrand.Size = new System.Drawing.Size(92, 25);
            this.LblBrand.TabIndex = 3;
            this.LblBrand.Text = "KingCord";
            // 
            // LblBrandSub
            // 
            this.LblBrandSub.AutoSize = true;
            this.LblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblBrandSub.Location = new System.Drawing.Point(38, 40);
            this.LblBrandSub.Name = "LblBrandSub";
            this.LblBrandSub.Size = new System.Drawing.Size(159, 13);
            this.LblBrandSub.TabIndex = 4;
            this.LblBrandSub.Text = "Chat · Voice · Screen Share";
            // 
            // lable
            // 
            this.lable.AutoSize = true;
            this.lable.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.lable.Location = new System.Drawing.Point(302, 15);
            this.lable.Name = "lable";
            this.lable.Size = new System.Drawing.Size(55, 13);
            this.lable.TabIndex = 5;
            this.lable.Text = "Server IP";
            // 
            // PanelIpWrap
            // 
            this.PanelIpWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.PanelIpWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelIpWrap.BorderThickness = 1;
            this.PanelIpWrap.Controls.Add(this.TboxIpAddress);
            this.PanelIpWrap.CornerRadius = 6;
            this.PanelIpWrap.Location = new System.Drawing.Point(300, 33);
            this.PanelIpWrap.Name = "PanelIpWrap";
            this.PanelIpWrap.Size = new System.Drawing.Size(170, 30);
            this.PanelIpWrap.TabIndex = 6;
            // 
            // TboxIpAddress
            // 
            this.TboxIpAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TboxIpAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.TboxIpAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TboxIpAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TboxIpAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.TboxIpAddress.Location = new System.Drawing.Point(10, 6);
            this.TboxIpAddress.Name = "TboxIpAddress";
            this.TboxIpAddress.Size = new System.Drawing.Size(150, 17);
            this.TboxIpAddress.TabIndex = 0;
            this.TboxIpAddress.Text = "127.0.0.1";
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lable1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.lable1.Location = new System.Drawing.Point(488, 15);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(29, 13);
            this.lable1.TabIndex = 7;
            this.lable1.Text = "Port";
            // 
            // PanelPortWrap
            // 
            this.PanelPortWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.PanelPortWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelPortWrap.BorderThickness = 1;
            this.PanelPortWrap.Controls.Add(this.TboxPort);
            this.PanelPortWrap.CornerRadius = 6;
            this.PanelPortWrap.Location = new System.Drawing.Point(486, 33);
            this.PanelPortWrap.Name = "PanelPortWrap";
            this.PanelPortWrap.Size = new System.Drawing.Size(90, 30);
            this.PanelPortWrap.TabIndex = 8;
            // 
            // TboxPort
            // 
            this.TboxPort.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TboxPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.TboxPort.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TboxPort.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TboxPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.TboxPort.Location = new System.Drawing.Point(10, 6);
            this.TboxPort.Name = "TboxPort";
            this.TboxPort.Size = new System.Drawing.Size(70, 17);
            this.TboxPort.TabIndex = 0;
            // 
            // BtnConnect
            // 
            this.BtnConnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(242)))));
            this.BtnConnect.CornerRadius = 8;
            this.BtnConnect.ForeColor = System.Drawing.Color.White;
            this.BtnConnect.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(118)))), ((int)(((byte)(255)))));
            this.BtnConnect.Location = new System.Drawing.Point(840, 17);
            this.BtnConnect.Name = "BtnConnect";
            this.BtnConnect.Size = new System.Drawing.Size(110, 36);
            this.BtnConnect.TabIndex = 9;
            this.BtnConnect.Text = "Connect";
            this.BtnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // BtnDisconnect
            // 
            this.BtnDisconnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnDisconnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnDisconnect.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnDisconnect.BorderThickness = 1;
            this.BtnDisconnect.CornerRadius = 8;
            this.BtnDisconnect.Enabled = false;
            this.BtnDisconnect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnDisconnect.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.BtnDisconnect.Location = new System.Drawing.Point(960, 17);
            this.BtnDisconnect.Name = "BtnDisconnect";
            this.BtnDisconnect.Size = new System.Drawing.Size(120, 36);
            this.BtnDisconnect.TabIndex = 10;
            this.BtnDisconnect.Text = "Disconnect";
            this.BtnDisconnect.Click += new System.EventHandler(this.BtnDisconnect_Click);
            // 
            // PanelBody
            // 
            this.PanelBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.PanelBody.Controls.Add(this.PanelMain);
            this.PanelBody.Controls.Add(this.PanelSidebar);
            this.PanelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelBody.Location = new System.Drawing.Point(0, 70);
            this.PanelBody.Name = "PanelBody";
            this.PanelBody.Size = new System.Drawing.Size(1100, 650);
            this.PanelBody.TabIndex = 1;
            // 
            // PanelMain
            // 
            this.PanelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.PanelMain.Controls.Add(this.TbControlP1);
            this.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelMain.Location = new System.Drawing.Point(0, 0);
            this.PanelMain.Name = "PanelMain";
            this.PanelMain.Padding = new System.Windows.Forms.Padding(16, 14, 10, 16);
            this.PanelMain.Size = new System.Drawing.Size(820, 650);
            this.PanelMain.TabIndex = 0;
            // 
            // TbControlP1
            // 
            this.TbControlP1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.TbControlP1.Controls.Add(this.tabPage1);
            this.TbControlP1.Controls.Add(this.TbControlP2);
            this.TbControlP1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TbControlP1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.TbControlP1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbControlP1.ItemSize = new System.Drawing.Size(120, 38);
            this.TbControlP1.Location = new System.Drawing.Point(16, 14);
            this.TbControlP1.Name = "TbControlP1";
            this.TbControlP1.Padding = new System.Drawing.Point(16, 8);
            this.TbControlP1.SelectedIndex = 0;
            this.TbControlP1.Size = new System.Drawing.Size(794, 620);
            this.TbControlP1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.TbControlP1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.tabPage1.Controls.Add(this.PanelChatWrap);
            this.tabPage1.Controls.Add(this.PanelChatInput);
            this.tabPage1.Location = new System.Drawing.Point(4, 42);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(12);
            this.tabPage1.Size = new System.Drawing.Size(786, 574);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Chat";
            // 
            // PanelChatWrap
            // 
            this.PanelChatWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.PanelChatWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelChatWrap.BorderThickness = 1;
            this.PanelChatWrap.Controls.Add(this.TboxMessage);
            this.PanelChatWrap.CornerRadius = 10;
            this.PanelChatWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelChatWrap.Location = new System.Drawing.Point(12, 12);
            this.PanelChatWrap.Name = "PanelChatWrap";
            this.PanelChatWrap.Padding = new System.Windows.Forms.Padding(8);
            this.PanelChatWrap.Size = new System.Drawing.Size(762, 486);
            this.PanelChatWrap.TabIndex = 0;
            // 
            // TboxMessage
            // 
            this.TboxMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.TboxMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TboxMessage.DetectUrls = false;
            this.TboxMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TboxMessage.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.TboxMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.TboxMessage.Location = new System.Drawing.Point(8, 8);
            this.TboxMessage.Name = "TboxMessage";
            this.TboxMessage.ReadOnly = true;
            this.TboxMessage.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.TboxMessage.Size = new System.Drawing.Size(746, 470);
            this.TboxMessage.TabIndex = 0;
            this.TboxMessage.Text = "";
            // 
            // PanelChatInput
            // 
            this.PanelChatInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.PanelChatInput.Controls.Add(this.PanelInputWrap);
            this.PanelChatInput.Controls.Add(this.PanelSendGap);
            this.PanelChatInput.Controls.Add(this.BtnSend);
            this.PanelChatInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PanelChatInput.Location = new System.Drawing.Point(12, 498);
            this.PanelChatInput.Name = "PanelChatInput";
            this.PanelChatInput.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.PanelChatInput.Size = new System.Drawing.Size(762, 64);
            this.PanelChatInput.TabIndex = 1;
            // 
            // PanelInputWrap
            // 
            this.PanelInputWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.PanelInputWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelInputWrap.BorderThickness = 1;
            this.PanelInputWrap.Controls.Add(this.TboxUserMessage);
            this.PanelInputWrap.CornerRadius = 8;
            this.PanelInputWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelInputWrap.Location = new System.Drawing.Point(0, 10);
            this.PanelInputWrap.Name = "PanelInputWrap";
            this.PanelInputWrap.Padding = new System.Windows.Forms.Padding(12, 11, 12, 3);
            this.PanelInputWrap.Size = new System.Drawing.Size(648, 54);
            this.PanelInputWrap.TabIndex = 0;
            // 
            // TboxUserMessage
            // 
            this.TboxUserMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.TboxUserMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TboxUserMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TboxUserMessage.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.TboxUserMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.TboxUserMessage.Location = new System.Drawing.Point(12, 11);
            this.TboxUserMessage.Multiline = true;
            this.TboxUserMessage.Name = "TboxUserMessage";
            this.TboxUserMessage.Size = new System.Drawing.Size(624, 40);
            this.TboxUserMessage.TabIndex = 0;
            this.TboxUserMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TboxUserMessage_KeyDown);
            // 
            // PanelSendGap
            // 
            this.PanelSendGap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.PanelSendGap.Dock = System.Windows.Forms.DockStyle.Right;
            this.PanelSendGap.Location = new System.Drawing.Point(648, 10);
            this.PanelSendGap.Name = "PanelSendGap";
            this.PanelSendGap.Size = new System.Drawing.Size(10, 54);
            this.PanelSendGap.TabIndex = 1;
            // 
            // BtnSend
            // 
            this.BtnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(242)))));
            this.BtnSend.CornerRadius = 8;
            this.BtnSend.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnSend.ForeColor = System.Drawing.Color.White;
            this.BtnSend.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(118)))), ((int)(((byte)(255)))));
            this.BtnSend.Location = new System.Drawing.Point(658, 10);
            this.BtnSend.Name = "BtnSend";
            this.BtnSend.Size = new System.Drawing.Size(104, 54);
            this.BtnSend.TabIndex = 2;
            this.BtnSend.Text = "Send";
            this.BtnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // TbControlP2
            // 
            this.TbControlP2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.TbControlP2.Controls.Add(this.LblStreamEmpty);
            this.TbControlP2.Location = new System.Drawing.Point(4, 42);
            this.TbControlP2.Name = "TbControlP2";
            this.TbControlP2.Padding = new System.Windows.Forms.Padding(10);
            this.TbControlP2.Size = new System.Drawing.Size(786, 574);
            this.TbControlP2.TabIndex = 1;
            this.TbControlP2.Text = "Stream";
            // 
            // LblStreamEmpty
            // 
            this.LblStreamEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblStreamEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.LblStreamEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblStreamEmpty.Location = new System.Drawing.Point(10, 10);
            this.LblStreamEmpty.Name = "LblStreamEmpty";
            this.LblStreamEmpty.Size = new System.Drawing.Size(766, 554);
            this.LblStreamEmpty.TabIndex = 0;
            this.LblStreamEmpty.Text = "Screen shares will appear here";
            this.LblStreamEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PanelSidebar
            // 
            this.PanelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.PanelSidebar.Controls.Add(this.LblVoiceSection);
            this.PanelSidebar.Controls.Add(this.BtnMic);
            this.PanelSidebar.Controls.Add(this.BtnDef);
            this.PanelSidebar.Controls.Add(this.BtnPlayBack);
            this.PanelSidebar.Controls.Add(this.LblMicVolume);
            this.PanelSidebar.Controls.Add(this.TBarVoice);
            this.PanelSidebar.Controls.Add(this.LblPlaybackVolume);
            this.PanelSidebar.Controls.Add(this.TBarVolume);
            this.PanelSidebar.Controls.Add(this.PanelSep1);
            this.PanelSidebar.Controls.Add(this.LblStreamSection);
            this.PanelSidebar.Controls.Add(this.BtnShare);
            this.PanelSidebar.Controls.Add(this.BtnWebCam);
            this.PanelSidebar.Controls.Add(this.PanelSep2);
            this.PanelSidebar.Controls.Add(this.LblFilesSection);
            this.PanelSidebar.Controls.Add(this.BtnFile);
            this.PanelSidebar.Controls.Add(this.LblSidebarFooter);
            this.PanelSidebar.Controls.Add(this.label1);
            this.PanelSidebar.Controls.Add(this.label2);
            this.PanelSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.PanelSidebar.Location = new System.Drawing.Point(820, 0);
            this.PanelSidebar.Name = "PanelSidebar";
            this.PanelSidebar.Size = new System.Drawing.Size(280, 650);
            this.PanelSidebar.TabIndex = 1;
            // 
            // LblVoiceSection
            // 
            this.LblVoiceSection.AutoSize = true;
            this.LblVoiceSection.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.LblVoiceSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblVoiceSection.Location = new System.Drawing.Point(18, 18);
            this.LblVoiceSection.Name = "LblVoiceSection";
            this.LblVoiceSection.Size = new System.Drawing.Size(44, 13);
            this.LblVoiceSection.TabIndex = 0;
            this.LblVoiceSection.Text = "VOICE";
            // 
            // BtnMic
            // 
            this.BtnMic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnMic.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnMic.BorderThickness = 1;
            this.BtnMic.CornerRadius = 8;
            this.BtnMic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnMic.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.BtnMic.Location = new System.Drawing.Point(16, 42);
            this.BtnMic.Name = "BtnMic";
            this.BtnMic.Size = new System.Drawing.Size(248, 38);
            this.BtnMic.TabIndex = 1;
            this.BtnMic.Text = "Microphone";
            this.BtnMic.Click += new System.EventHandler(this.BtnMic_Click);
            // 
            // BtnDef
            // 
            this.BtnDef.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(165)))), ((int)(((byte)(90)))));
            this.BtnDef.CornerRadius = 8;
            this.BtnDef.ForeColor = System.Drawing.Color.White;
            this.BtnDef.Location = new System.Drawing.Point(16, 88);
            this.BtnDef.Name = "BtnDef";
            this.BtnDef.Size = new System.Drawing.Size(248, 38);
            this.BtnDef.TabIndex = 2;
            this.BtnDef.Text = "Deafen";
            this.BtnDef.Click += new System.EventHandler(this.BtnDef_Click);
            // 
            // BtnPlayBack
            // 
            this.BtnPlayBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnPlayBack.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnPlayBack.BorderThickness = 1;
            this.BtnPlayBack.CornerRadius = 8;
            this.BtnPlayBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnPlayBack.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.BtnPlayBack.Location = new System.Drawing.Point(16, 134);
            this.BtnPlayBack.Name = "BtnPlayBack";
            this.BtnPlayBack.Size = new System.Drawing.Size(248, 38);
            this.BtnPlayBack.TabIndex = 3;
            this.BtnPlayBack.Text = "Playback";
            this.BtnPlayBack.Click += new System.EventHandler(this.BtnPlayBack_Click);
            // 
            // LblMicVolume
            // 
            this.LblMicVolume.AutoSize = true;
            this.LblMicVolume.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblMicVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblMicVolume.Location = new System.Drawing.Point(18, 188);
            this.LblMicVolume.Name = "LblMicVolume";
            this.LblMicVolume.Size = new System.Drawing.Size(105, 13);
            this.LblMicVolume.TabIndex = 4;
            this.LblMicVolume.Text = "Microphone Volume";
            // 
            // TBarVoice
            // 
            this.TBarVoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.TBarVoice.Location = new System.Drawing.Point(12, 206);
            this.TBarVoice.Maximum = 20;
            this.TBarVoice.Minimum = 0;
            this.TBarVoice.Name = "TBarVoice";
            this.TBarVoice.Size = new System.Drawing.Size(256, 26);
            this.TBarVoice.TabIndex = 5;
            this.TBarVoice.Value = 10;
            this.TBarVoice.ValueChanged += new System.EventHandler(this.TBarVoice_ValueChanged);
            // 
            // LblPlaybackVolume
            // 
            this.LblPlaybackVolume.AutoSize = true;
            this.LblPlaybackVolume.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblPlaybackVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblPlaybackVolume.Location = new System.Drawing.Point(18, 248);
            this.LblPlaybackVolume.Name = "LblPlaybackVolume";
            this.LblPlaybackVolume.Size = new System.Drawing.Size(88, 13);
            this.LblPlaybackVolume.TabIndex = 6;
            this.LblPlaybackVolume.Text = "Playback Volume";
            // 
            // TBarVolume
            // 
            this.TBarVolume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(49)))));
            this.TBarVolume.Location = new System.Drawing.Point(12, 266);
            this.TBarVolume.Maximum = 10;
            this.TBarVolume.Minimum = 0;
            this.TBarVolume.Name = "TBarVolume";
            this.TBarVolume.Size = new System.Drawing.Size(256, 26);
            this.TBarVolume.TabIndex = 7;
            this.TBarVolume.Value = 10;
            this.TBarVolume.ValueChanged += new System.EventHandler(this.TBarVolme_ValueChanged);
            // 
            // PanelSep1
            // 
            this.PanelSep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelSep1.Location = new System.Drawing.Point(16, 312);
            this.PanelSep1.Name = "PanelSep1";
            this.PanelSep1.Size = new System.Drawing.Size(248, 1);
            this.PanelSep1.TabIndex = 8;
            // 
            // LblStreamSection
            // 
            this.LblStreamSection.AutoSize = true;
            this.LblStreamSection.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.LblStreamSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblStreamSection.Location = new System.Drawing.Point(18, 330);
            this.LblStreamSection.Name = "LblStreamSection";
            this.LblStreamSection.Size = new System.Drawing.Size(50, 13);
            this.LblStreamSection.TabIndex = 9;
            this.LblStreamSection.Text = "STREAM";
            // 
            // BtnShare
            // 
            this.BtnShare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnShare.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnShare.BorderThickness = 1;
            this.BtnShare.CornerRadius = 8;
            this.BtnShare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnShare.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.BtnShare.Location = new System.Drawing.Point(16, 354);
            this.BtnShare.Name = "BtnShare";
            this.BtnShare.Size = new System.Drawing.Size(248, 38);
            this.BtnShare.TabIndex = 10;
            this.BtnShare.Text = "Share Screen";
            this.BtnShare.Click += new System.EventHandler(this.BtnShare_Click);
            // 
            // BtnWebCam
            // 
            this.BtnWebCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnWebCam.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnWebCam.BorderThickness = 1;
            this.BtnWebCam.CornerRadius = 8;
            this.BtnWebCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnWebCam.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.BtnWebCam.Location = new System.Drawing.Point(16, 400);
            this.BtnWebCam.Name = "BtnWebCam";
            this.BtnWebCam.Size = new System.Drawing.Size(248, 38);
            this.BtnWebCam.TabIndex = 11;
            this.BtnWebCam.Text = "Webcam";
            this.BtnWebCam.Click += new System.EventHandler(this.BtnWebCam_Click);
            // 
            // PanelSep2
            // 
            this.PanelSep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.PanelSep2.Location = new System.Drawing.Point(16, 454);
            this.PanelSep2.Name = "PanelSep2";
            this.PanelSep2.Size = new System.Drawing.Size(248, 1);
            this.PanelSep2.TabIndex = 12;
            // 
            // LblFilesSection
            // 
            this.LblFilesSection.AutoSize = true;
            this.LblFilesSection.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.LblFilesSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.LblFilesSection.Location = new System.Drawing.Point(18, 472);
            this.LblFilesSection.Name = "LblFilesSection";
            this.LblFilesSection.Size = new System.Drawing.Size(36, 13);
            this.LblFilesSection.TabIndex = 13;
            this.LblFilesSection.Text = "FILES";
            // 
            // BtnFile
            // 
            this.BtnFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(51)))), ((int)(((byte)(56)))));
            this.BtnFile.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(71)))), ((int)(((byte)(78)))));
            this.BtnFile.BorderThickness = 1;
            this.BtnFile.CornerRadius = 8;
            this.BtnFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BtnFile.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.BtnFile.Location = new System.Drawing.Point(16, 496);
            this.BtnFile.Name = "BtnFile";
            this.BtnFile.Size = new System.Drawing.Size(248, 38);
            this.BtnFile.TabIndex = 14;
            this.BtnFile.Text = "Send File";
            this.BtnFile.Click += new System.EventHandler(this.BtnFile_Click);
            // 
            // LblSidebarFooter
            // 
            this.LblSidebarFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.LblSidebarFooter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblSidebarFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(125)))), ((int)(((byte)(135)))));
            this.LblSidebarFooter.Location = new System.Drawing.Point(16, 610);
            this.LblSidebarFooter.Name = "LblSidebarFooter";
            this.LblSidebarFooter.Size = new System.Drawing.Size(248, 20);
            this.LblSidebarFooter.TabIndex = 15;
            this.LblSidebarFooter.Text = "KingCord  ·  Local Session";
            this.LblSidebarFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1 (placeholder compatibility)
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 0);
            this.label1.TabIndex = 16;
            this.label1.Visible = false;
            // 
            // label2 (placeholder compatibility)
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 0);
            this.label2.TabIndex = 17;
            this.label2.Visible = false;
            // 
            // f_Client
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.PanelBody);
            this.Controls.Add(this.PanelTop);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.MinimumSize = new System.Drawing.Size(980, 640);
            this.Name = "f_Client";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KingCord — Client";
            this.PanelTop.ResumeLayout(false);
            this.PanelTop.PerformLayout();
            this.PanelIpWrap.ResumeLayout(false);
            this.PanelIpWrap.PerformLayout();
            this.PanelPortWrap.ResumeLayout(false);
            this.PanelPortWrap.PerformLayout();
            this.PanelBody.ResumeLayout(false);
            this.PanelMain.ResumeLayout(false);
            this.TbControlP1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.PanelChatWrap.ResumeLayout(false);
            this.PanelChatInput.ResumeLayout(false);
            this.PanelInputWrap.ResumeLayout(false);
            this.PanelInputWrap.PerformLayout();
            this.TbControlP2.ResumeLayout(false);
            this.PanelSidebar.ResumeLayout(false);
            this.PanelSidebar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel PanelTop;
        private System.Windows.Forms.Panel PanelTopBorder;
        private System.Windows.Forms.Panel PanelBrandMark;
        private System.Windows.Forms.Label LblBrand;
        private System.Windows.Forms.Label LblBrandSub;
        private System.Windows.Forms.Label lable;
        private KingCord.RoundedPanel PanelIpWrap;
        private System.Windows.Forms.TextBox TboxIpAddress;
        private System.Windows.Forms.Label lable1;
        private KingCord.RoundedPanel PanelPortWrap;
        private System.Windows.Forms.TextBox TboxPort;
        private KingCord.RoundedButton BtnConnect;
        private KingCord.RoundedButton BtnDisconnect;
        private System.Windows.Forms.Panel PanelBody;
        private System.Windows.Forms.Panel PanelMain;
        private KingCord.DarkTabControl TbControlP1;
        private System.Windows.Forms.TabPage tabPage1;
        private KingCord.RoundedPanel PanelChatWrap;
        private System.Windows.Forms.RichTextBox TboxMessage;
        private System.Windows.Forms.Panel PanelChatInput;
        private KingCord.RoundedPanel PanelInputWrap;
        private System.Windows.Forms.TextBox TboxUserMessage;
        private System.Windows.Forms.Panel PanelSendGap;
        private KingCord.RoundedButton BtnSend;
        private System.Windows.Forms.TabPage TbControlP2;
        private System.Windows.Forms.Label LblStreamEmpty;
        private System.Windows.Forms.Panel PanelSidebar;
        private System.Windows.Forms.Label LblVoiceSection;
        private KingCord.RoundedButton BtnMic;
        private KingCord.RoundedButton BtnDef;
        private KingCord.RoundedButton BtnPlayBack;
        private System.Windows.Forms.Label LblMicVolume;
        private KingCord.ModernSlider TBarVoice;
        private System.Windows.Forms.Label LblPlaybackVolume;
        private KingCord.ModernSlider TBarVolume;
        private System.Windows.Forms.Panel PanelSep1;
        private System.Windows.Forms.Label LblStreamSection;
        private KingCord.RoundedButton BtnShare;
        private KingCord.RoundedButton BtnWebCam;
        private System.Windows.Forms.Panel PanelSep2;
        private System.Windows.Forms.Label LblFilesSection;
        private KingCord.RoundedButton BtnFile;
        private System.Windows.Forms.Label LblSidebarFooter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
