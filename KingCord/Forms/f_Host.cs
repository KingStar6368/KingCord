using KingCord.Classes;
using KingCord.Forms;
using KingCord.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KingCord.Packet;

namespace KingCord
{
    public partial class f_Host : Form
    {
        private NetWrok NetWrok;
        private Voice voice { get; set; } = new Voice();
        public f_Host()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
            voice.DataAvilable += Voice_DataAvilable;
        }

        private void BtnHost_Click(object sender, EventArgs e)
        {
            try
            {
                NetWrok = new NetWrok(TboxIpAddress.Text, TboxPort.Text,"Server",true);
                NetWrok.Connected += Network_Disconnected;
                NetWrok.Disconnected += Network_Disconnected;
                NetWrok.DataRecived += Network_RecivedData;
                NetWrok.ClientConnected += NetWrok_ClientConnected;
                NetWrok.ClientDisconnect += Network_ClientDisconnect;
                NetWrok.Host();
                voice.Play();

                BtnHost.Enabled = false;
                BtnDisconnect.Enabled = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void NetWrok_ClientConnected(object sender, EventArgs e)
        {
            string User = (string)sender;
            string message = $"{User} Connected";
            TboxMessage.Text += $"{User} Connected {Environment.NewLine}";
            NetWrok.SendData(new Packet(PacketType.Message, message));
        }

        private void Network_ClientDisconnect(object sender, EventArgs e)
        {
            Client client = (Client)sender;
            if (client != null)
            {
                string message = $"{client.UserName} Disconnected ";
                TboxMessage.Text += $"{client.UserName} Disconnected {Environment.NewLine}";
                NetWrok.SendData(new Packet(PacketType.Message, message));
            }
        }

        private void Network_Disconnected(object sender, EventArgs e)
        {
            MessageBox.Show("Disconnected");
        }

        private void Network_RecivedData(object sender, EventArgs e)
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
                case PacketType.File:
                    FileData fdata = (FileData)p.Data;
                    fdata.ServerSave();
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
                        for (int i = 0; i < sizes.Count; i++)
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
            NetWrok.ShutDown();
            BtnHost.Enabled = true;
            BtnDisconnect.Enabled = false;
        }

        private void BtnFile_Click(object sender, EventArgs e)
        {
            if (NetWrok == null)
                return;
            if (NetWrok.network.Clients.Count <= 0)
            {
                NetWrok.SendData(new Packet(PacketType.UserList, null));
                while (NetWrok.network.Clients.Count <= 0)
                {

                }
            }
            f_SelectUser frm = new f_SelectUser();
            frm.SetDataList(User.GenerateUserListByClientList(NetWrok.network.Clients));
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
        private void TBarVolume_ValueChanged(object sender, EventArgs e)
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
