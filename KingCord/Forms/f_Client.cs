using KingCord.Classes;
using KingCord.Forms;
using KingCord.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KingCord.Packet;

namespace KingCord
{
    public partial class f_Client : Form
    {
        private NetWrok NetWrok;
        private Voice voice = new Voice();
        private string UserName { get; set; }
        private List<User> LastUserList { get; set; } = new List<User>();

        public f_Client()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
            voice.DataAvilable += Voice_DataAvilable;
        }
        public f_Client(string UserName)
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
            voice.DataAvilable += Voice_DataAvilable;
            this.UserName = UserName;
        }
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                NetWrok = new NetWrok(TboxIpAddress.Text, TboxPort.Text, UserName);
                NetWrok.Connected += Network_Connected;
                NetWrok.Disconnected += Network_Disconnected;
                NetWrok.DataRecived += NetWrok_DataRecived;
                NetWrok.Connect();
                voice.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void Network_Connected(object sender, EventArgs e)
        {
            BtnConnect.Enabled = false;
            BtnDisconnect.Enabled = true;
            MessageBox.Show("Connected");
        }

        private void Network_Disconnected(object sender, EventArgs e)
        {
            ShareScreen.Tv_Shares.Clear();
            BtnConnect.Enabled = true;
            BtnDisconnect.Enabled = false;
            MessageBox.Show("Disconnected");
        }
        private void NetWrok_DataRecived(object sender, EventArgs e)
        {
            Packet p = (Packet)sender;
            switch (p.Type)
            {
                case PacketType.Voice:
                    voice.AddData((byte[])p.Data);
                    break;
                case PacketType.Message:
                    TboxMessage.Text += $"{p.UserName} : {p.Data} {Environment.NewLine}";
                    break;
                case PacketType.UserList:
                    LastUserList = (List<User>)p.Data;
                    break;
                case PacketType.File:
                    if (InvokeRequired)
                        Invoke(new Action(() =>
                        {
                        SelectPath:
                            FolderBrowserDialog fdg = new FolderBrowserDialog();
                            if (fdg.ShowDialog() == DialogResult.OK)
                            {
                                FileData Fdata = (FileData)p.Data;
                                if (!Fdata.Save(fdg.SelectedPath))
                                    goto SelectPath;
                            }
                        }));
                    else
                    {
                    SelectPath:
                        FolderBrowserDialog fdg = new FolderBrowserDialog();
                        if (fdg.ShowDialog() == DialogResult.OK)
                        {
                            FileData Fdata = (FileData)p.Data;
                            if (!Fdata.Save(fdg.SelectedPath))
                                goto SelectPath;
                        }
                    }
                    break;
                case PacketType.ScreenShare:
                    var existv = ShareScreen.Tv_Shares.FirstOrDefault(x => x.UserId == p.UserId);
                    if (existv == null)
                    {
                        var New = new u_tv(p.UserId, p.UserName);
                        New.SetPicBox((Bitmap)p.Data);
                        ShareScreen.Tv_Shares.Add(New);
                        var sizes = ShareScreen.AddNewTv(TbControlP2.Size.Width, TbControlP2.Height);
                        if (InvokeRequired)
                            Invoke(new Action(() =>
                            {
                                TbControlP2.Controls.Clear();
                            }));
                        else
                            TbControlP2.Controls.Clear();
                        foreach (var size in sizes)
                        {
                            size.u_Tv.Size = new Size((int)size.Width, (int)size.Height);
                            size.u_Tv.Location = new Point((int)size.StartWidth, (int)size.StartHeight);
                            if (InvokeRequired)
                                Invoke(new Action(() =>
                                {
                                    TbControlP2.Controls.Add(size.u_Tv);
                                }));
                            else
                                TbControlP2.Controls.Add(size.u_Tv);
                        }
                    }
                    else
                    {
                        existv.SetPicBox((Bitmap)p.Data);
                        var sizes = ShareScreen.AddNewTv(TbControlP2.Size.Width, TbControlP2.Height);
                        for(int i =0;i < sizes.Count; i++)
                        {
                            TbControlP2.Controls[i].Size = new Size((int)sizes[i].Width, (int)sizes[i].Height);
                            TbControlP2.Controls[i].Location = new Point((int)sizes[i].StartWidth, (int)sizes[i].StartHeight);
                        }
                    }
                    break;

            }
        }
        private void Voice_DataAvilable(object sender, EventArgs e)
        {
            try
            {
                if (PlayBack)
                    voice.AddData(((VoiceData)sender).Buffer);
                if (NetWrok == null)
                    return;
                Packet p = new Packet(PacketType.Voice, ((VoiceData)sender).Buffer);
                NetWrok.SendData(p);
            }
            catch
            {

            }
        }
        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            NetWrok.Disconnect();
        }

        private void BtnFile_Click(object sender, EventArgs e)
        {
            if (NetWrok == null)
                return;
            if (LastUserList.Count <= 0)
            {
                NetWrok.SendData(new Packet(PacketType.UserList, null));
                while (LastUserList.Count <= 0)
                {

                }
            }
            f_SelectUser frm = new f_SelectUser();
            frm.SetDataList(LastUserList);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                //seletect user
                FileDialog fdg = new OpenFileDialog();
                if (fdg.ShowDialog() == DialogResult.OK)
                {
                    FileData fdata = new FileData(fdg.FileName);
                    NetWrok.SendData(new Packet(PacketType.File, fdata), frm.SelectedUser.UserId);
                }
            }
        }
        private bool IsMicrophoneOpen { get; set; } = false;
        private void BtnMic_Click(object sender, EventArgs e)
        {
            IsMicrophoneOpen = !IsMicrophoneOpen;
            if (IsMicrophoneOpen)
            {
                voice.StartRec();
                BtnMic.BackColor = Color.Green;
            }
            else
            {
                voice.StopRec();
                BtnMic.BackColor = Color.Red;
            }
        }
        private bool IsDefen { get; set; } = false;
        private void BtnDef_Click(object sender, EventArgs e)
        {
            IsDefen = !IsDefen;
            if (IsDefen)
            {
                voice.Stop();
                BtnDef.BackColor = Color.Red;
            }
            else
            {
                voice.Play();
                BtnDef.BackColor = Color.Green;
            }
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            try
            {
                NetWrok.SendData(new Packet(PacketType.Message, TboxUserMessage.Text));
                TboxMessage.Text += $"You : {TboxUserMessage.Text} {Environment.NewLine}";
                TboxUserMessage.Text = "";
            }
            catch
            {
                TboxUserMessage.Text = "";
            }
        }

        private void TboxUserMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    NetWrok.SendData(new Packet(PacketType.Message, TboxUserMessage.Text));
                    TboxMessage.Text += $"You : {TboxUserMessage.Text} {Environment.NewLine}";
                    TboxUserMessage.Text = "";
                }
                catch
                {
                    TboxUserMessage.Text = "";
                }
            }
        }

        private bool PlayBack { get; set; } = false;
        private void BtnPlayBack_Click(object sender, EventArgs e)
        {
            if (PlayBack)
            {
                if (IsMicrophoneOpen)
                    BtnMic_Click(null, null);
                voice.Stop();
                PlayBack = false;
                BtnPlayBack.BackColor = Color.Red;
            }
            else
            {
                if (!IsMicrophoneOpen)
                    BtnMic_Click(null, null);
                voice.Play();
                PlayBack = true;
                BtnPlayBack.BackColor = Color.Green;
            }
        }
        private void TBarVolme_ValueChanged(object sender, EventArgs e)
        {
            voice.OutPutVolume(TBarVolume.Value);
        }

        private void TBarVoice_ValueChanged(object sender, EventArgs e)
        {
            voice.InputVolume(TBarVoice.Value);
        }

        private bool Share { get; set; } = false;
        private Thread ThreadSendScreen { get; set; }
        private void BtnShare_Click(object sender, EventArgs e)
        {
            if (!Share)
            {
                if (ThreadSendScreen == null || ThreadSendScreen.ThreadState == ThreadState.Aborted)
                    ThreadSendScreen = new Thread(SendScreen);
                else
                    ThreadSendScreen.Abort();
                Share = true;
                BtnShare.BackColor = Color.Green;
                ThreadSendScreen.Start();
            }
            else
            {
                if (ThreadSendScreen != null)
                    ThreadSendScreen.Abort();
                Share = false;
                BtnShare.BackColor = Color.Red;
            }
        }
        private void SendScreen()
        {
            while (Share)
            {
                try
                {
                    Bitmap img = ShareScreen.GetScreen();
                    NetWrok.SendData(new Packet(PacketType.ScreenShare, img));
                    Thread.Sleep(1000);
                }
                catch
                {
                    Share = false;
                }
            }
        }

        private void BtnWebCam_Click(object sender, EventArgs e)
        {

        }
    }
}
