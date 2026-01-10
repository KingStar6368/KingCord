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
    public partial class Client : Form
    {
        private ClinetNetwork network;
        private Voice voice = new Voice();
        public Client()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IPAddress.TryParse(TboxIpAddress.Text, out _))
                    throw new Exception("لطفا ip را درست وارد کنید");
                if (!int.TryParse(TboxPort.Text, out _))
                    throw new Exception("پورت را عدد وارد کنید");
                network = new ClinetNetwork(TboxIpAddress.Text, int.Parse(TboxPort.Text));
                network.Connect();
                network.Network.Connected += Network_Connected;
                network.Network.Disconnected += Network_Disconnected;
                network.RecivedData += Network_RecivedData;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Network_Connected(object sender, EventArgs e)
        {
            if (InvokeRequired)
                Invoke(new Action(() =>
                {
                    voice.Play();
                    voice.DataAvilable += Voice_DataAvilable;
                    BtnDisconnect.Enabled = true;
                    BtnConnect.Enabled = false;
                    MessageBox.Show("متصل شدید");
                }));
            else
            {
                voice.Play();
                voice.DataAvilable += Voice_DataAvilable;
                BtnDisconnect.Enabled = true;
                BtnConnect.Enabled = false;
                MessageBox.Show("متصل شدید");
            }
        }

        private void Network_Disconnected(object sender, EventArgs e)
        {
            if (InvokeRequired)
                Invoke(new Action(() =>
                {

                    voice.Stop();
                    BtnConnect.Enabled = true;
                    BtnDisconnect.Enabled = false;
                    MessageBox.Show("اتصال قطع شد");
                }));
            else
            {
                voice.Stop();
                BtnConnect.Enabled = true;
                BtnDisconnect.Enabled = false;
                MessageBox.Show("اتصال قطع شد");
            }
        }

        private void Network_RecivedData(object sender, EventArgs e)
        {
            Packet p = (Packet)sender;
            switch (p.Type)
            {
                case PacketType.Voice:
                    voice.AddData(((VoiceData)p.Data).Buffer);
                    break;
                case PacketType.Message:
                    if (InvokeRequired)
                        Invoke(new Action(() =>
                        {
                            TboxMessage.Text += $"{p.UserId} : {(string)p.Data} {Environment.NewLine}";
                        }));
                    else
                        TboxMessage.Text += $"{p.UserId} : {(string)p.Data} {Environment.NewLine}";
                    break;
                case PacketType.File:
                    //todo download file
                    break;
            }
        }
        private void Voice_DataAvilable(object sender, EventArgs e)
        {
            try
            {
                Packet p = new Packet(PacketType.Voice, (VoiceData)sender);
                network.SendData(p);
            }
            catch
            {

            }
        }
        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            network.Disconnect();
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
            Packet p = new Packet(PacketType.Message, TboxUserMessage.Text);
            network.SendData(p);
            TboxMessage.Text += $"You : {TboxUserMessage.Text} {Environment.NewLine}";
        }
    }
}
