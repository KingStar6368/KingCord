using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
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
                NetWrok = new NetWrok(TboxIpAddress.Text, TboxPort.Text,UserName);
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
                case PacketType.File:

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
    }
}
