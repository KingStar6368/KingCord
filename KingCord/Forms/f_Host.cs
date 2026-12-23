using KingCord.Classes;
using KingCord.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KingCord
{
    public partial class f_Host : Form
    {
        private NetWrok NetWrok;
        private Voice voice = new Voice();
        private readonly FileReceiveManager _fileReceiver = new FileReceiveManager();
        private CancellationTokenSource _shareCts;
        private volatile bool Share;
        private bool _closing;
        private bool _shareLoopRunning;

        public f_Host()
        {
            InitializeComponent();
            voice.DataAvilable += Voice_DataAvilable;
        }

        private void RunOnUi(Action action)
        {
            if (_closing || IsDisposed)
                return;
            try
            {
                if (IsHandleCreated && InvokeRequired)
                    BeginInvoke(action);
                else if (IsHandleCreated)
                    action();
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void AppendMessage(string line)
        {
            if (_closing || IsDisposed)
                return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(AppendMessage), line); } catch { }
                return;
            }
            if (TboxMessage.TextLength > 200000)
                TboxMessage.Clear();
            TboxMessage.AppendText(line + Environment.NewLine);
            TboxMessage.SelectionStart = TboxMessage.TextLength;
            TboxMessage.ScrollToCaret();
        }

        private void BtnHost_Click(object sender, EventArgs e)
        {
            try
            {
                NetWrok = new NetWrok(TboxIpAddress.Text, TboxPort.Text, "Server", true);
                NetWrok.Disconnected += Network_Disconnected;
                NetWrok.DataRecived += Network_RecivedData;
                NetWrok.ClientConnected += NetWrok_ClientConnected;
                NetWrok.ClientDisconnect += Network_ClientDisconnect;
                NetWrok.Host();
                voice.Play();

                BtnHost.Enabled = false;
                BtnDisconnect.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void NetWrok_ClientConnected(object sender, EventArgs e)
        {
            string user = sender as string;
            if (string.IsNullOrEmpty(user))
                return;
            string message = $"{user} Connected";
            AppendMessage($"{user} Connected");
            var nw = NetWrok;
            if (nw != null)
                nw.SendData(new Packet(PacketType.Message, message));
        }

        private void Network_ClientDisconnect(object sender, EventArgs e)
        {
            Client client = sender as Client;
            if (client == null)
                return;
            string message = $"{client.UserName} Disconnected ";
            AppendMessage($"{client.UserName} Disconnected");
            var nw = NetWrok;
            if (nw != null)
                nw.SendData(new Packet(PacketType.Message, message));
        }

        private void Network_Disconnected(object sender, EventArgs e)
        {
            RunOnUi(() => MessageBox.Show(this, "Disconnected"));
        }

        private void Network_RecivedData(object sender, EventArgs e)
        {
            Packet p = sender as Packet;
            if (p == null)
                return;

            switch (p.Type)
            {
                case PacketType.Voice:
                    {
                        byte[] data = p.Data as byte[];
                        if (data != null)
                            voice.AddData(data);
                        break;
                    }
                case PacketType.Message:
                    AppendMessage($"{p.UserName} : {p.Data}");
                    break;
                case PacketType.File:
                    {
                        FileStartData start = p.Data as FileStartData;
                        if (start != null)
                            _fileReceiver.HandleStart(start,
                                () => Task.FromResult(FileTransfer.GetDownloadFolder()));
                        break;
                    }
                case PacketType.FileChunk:
                    {
                        FileChunkData chunk = p.Data as FileChunkData;
                        if (chunk != null)
                            _fileReceiver.HandleChunk(chunk);
                        break;
                    }
                case PacketType.ScreenShare:
                    {
                        byte[] jpeg = p.Data as byte[];
                        if (jpeg != null)
                        {
                            string uid = p.UserId;
                            string uname = p.UserName;
                            RunOnUi(() => ShareScreen.UpdateShare(uid, uname, jpeg, TbControlP2));
                        }
                        break;
                    }
            }
        }

        private void Voice_DataAvilable(object sender, EventArgs e)
        {
            try
            {
                var vd = sender as VoiceData;
                if (vd == null)
                    return;
                if (PlayBack)
                    voice.AddData(vd.Buffer);
                var nw = NetWrok;
                if (nw != null)
                    nw.SendData(new Packet(PacketType.Voice, vd.Buffer));
            }
            catch
            {
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            StopSharing();
            try { NetWrok?.ShutDown(); } catch { }
            BtnHost.Enabled = true;
            BtnDisconnect.Enabled = false;
        }

        private async void BtnFile_Click(object sender, EventArgs e)
        {
            var nw = NetWrok;
            if (nw == null)
                return;

            List<User> users = nw.GetUserList(false);
            if (users.Count == 0)
            {
                MessageBox.Show(this, "No users connected");
                return;
            }

            using (var frm = new f_SelectUser())
            {
                frm.SetDataList(users);
                if (frm.ShowDialog(this) != DialogResult.OK || frm.SelectedUser == null)
                    return;

                using (var fdg = new OpenFileDialog())
                {
                    if (fdg.ShowDialog(this) != DialogResult.OK)
                        return;
                    try
                    {
                        await FileTransfer.SendFileAsync(fdg.FileName, frm.SelectedUser.UserId,
                            (packet, targetId) => nw.SendDataAsync(packet, targetId));
                    }
                    catch (Exception ex)
                    {
                        RunOnUi(() => MessageBox.Show(this, ex.Message));
                    }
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

        private void SendChatMessage()
        {
            string text = TboxUserMessage.Text;
            var nw = NetWrok;
            if (nw == null)
                return;
            try
            {
                nw.SendData(new Packet(PacketType.Message, text));
                AppendMessage($"You : {text}");
                TboxUserMessage.Text = "";
            }
            catch
            {
                TboxUserMessage.Text = "";
            }
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            SendChatMessage();
        }

        private void TboxUserMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendChatMessage();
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
            voice.InputVolume(TBarVoice.Value / 10f);
        }

        private void StopSharing()
        {
            Share = false;
            var cts = _shareCts;
            _shareCts = null;
            if (cts != null)
            {
                try { cts.Cancel(); } catch { }
            }
            if (BtnShare != null)
                BtnShare.BackColor = Color.Red;
        }

        private void BtnShare_Click(object sender, EventArgs e)
        {
            if (!Share && !_shareLoopRunning)
            {
                Share = true;
                _shareLoopRunning = true;
                _shareCts = new CancellationTokenSource();
                BtnShare.BackColor = Color.Green;
                var ct = _shareCts.Token;
                Task.Run(() => SendScreenLoopAsync(ct));
            }
            else
            {
                StopSharing();
            }
        }

        private async Task SendScreenLoopAsync(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested && Share)
                {
                    try
                    {
                        var nw = NetWrok;
                        if (nw == null)
                            break;
                        byte[] jpeg = ShareScreen.GetScreenJpeg(50);
                        nw.SendData(new Packet(PacketType.ScreenShare, jpeg));
                    }
                    catch
                    {
                        break;
                    }

                    try
                    {
                        await Task.Delay(500, ct).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }
            finally
            {
                _shareLoopRunning = false;
                Share = false;
                RunOnUi(() =>
                {
                    if (BtnShare != null)
                        BtnShare.BackColor = Color.Red;
                });
            }
        }

        private void BtnWebCam_Click(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _closing = true;
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { StopSharing(); } catch { }
            try { _fileReceiver.Dispose(); } catch { }
            try { voice.Dispose(); } catch { }
            try { NetWrok?.ShutDown(); } catch { }
            base.OnFormClosed(e);
        }
    }
}
