using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KingCord.Packet;

namespace KingCord
{
    public partial class Host : Form
    {
        private HostNetwork server { get; set; }
        private Voice voice { get; set; } = new Voice();
        public Host()
        {
            InitializeComponent();
            voice.DataAvilable += Voice_DataAvilable;
        }

        private void BtnHost_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(TboxPort.Text, out _))
                    throw new Exception("لطفا عدد وارد کنید");
                server = new HostNetwork(int.Parse(TboxPort.Text));
                server.DataRecived += Network_RecivedData;
                BtnHost.Enabled = false;
                BtnDisconnect.Enabled = true;
                voice.Play();
                server.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Network_Disconnected(object sender, EventArgs e)
        {
            voice.Stop();
            BtnHost.Enabled = true;
            BtnDisconnect.Enabled = false;
            MessageBox.Show("اتصال قطع شد");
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
                server.SendData(p);
            }
            catch
            {

            }
        }
        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            if (InvokeRequired)
                Invoke(new Action(() =>
                {
                    voice.Stop();
                    BtnHost.Enabled = true;
                    BtnDisconnect.Enabled = false;
                    server.Stop();
                }));
            else
            {
                voice.Stop();
                BtnHost.Enabled = true;
                BtnDisconnect.Enabled = false;
                server.Stop();
            }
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
            server.SendData(p);
            TboxMessage.Text += $"You : {TboxUserMessage.Text} {Environment.NewLine}";
        }
    }
}
