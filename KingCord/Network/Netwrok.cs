using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using KingCord.Classes;

namespace KingCord
{
    public class NetWrok
    {
        public SocketNetWork network;

        public event EventHandler Connected;
        public event EventHandler Disconnected;
        public event EventHandler DataRecived;
        public event EventHandler ClientConnected;
        public event EventHandler ClientDisconnect;

        private string UserName { get; set; }
        private string UserId { get; set; }
        private readonly BlockingCollection<Packet> _incoming = new BlockingCollection<Packet>();

        public NetWrok(string Ip, string Port, string UserName, bool server = false)
        {
            if (!IPAddress.TryParse(Ip, out _) && !server)
                throw new InvalidDataException("آدرس درست نیست");

            int portNum;
            if (!int.TryParse(Port, out portNum) || portNum < 1 || portNum > 65535)
                throw new InvalidDataException("لطفا عدد وارد کنید");

            network = new SocketNetWork(Ip, portNum);
            this.UserName = UserName;
            network.UserName = UserName;

            network.Connected += Network_Connected;
            network.Disconnected += Network_Disconnected;
            network.PacketReceived += Network_PacketReceived;
            network.ClientDisconnected += Network_ClientDisconnected;

            Task.Run(ProcessIncomingLoop);
        }

        #region NetworkFuntions
        public void Host()
        {
            network.Host();
        }

        public void ShutDown()
        {
            try { network.ShutDown(); } catch { }
            try { _incoming.CompleteAdding(); } catch { }
        }

        public void Connect()
        {
            network.Connect();
        }

        public void Disconnect()
        {
            try { network.Disconnect(); } catch { }
        }

        public List<User> GetUserList(bool includeServer = true)
        {
            List<User> users = network.Clients.Values.Select(c => new User
            {
                UserId = c.UserId,
                UserName = c.UserName
            }).ToList();

            if (includeServer)
                users.Add(new User { UserId = "Server", UserName = "Server" });
            return users;
        }

        public Client GetClient(string userId)
        {
            return network.GetClient(userId);
        }

        public void SendData(Packet p, string TargetId = "")
        {
            if (p == null)
                return;
            if (!string.IsNullOrEmpty(TargetId))
                p.TargetId = TargetId;
            p.UserId = UserId;
            p.UserName = UserName;
            if (p.Type == PacketType.Voice)
                p.LightMode();

            byte[] bytes = p.ToByte();
            if (bytes == null)
                return;

            if (network.IsServer && !string.IsNullOrEmpty(p.TargetId) && p.TargetId != "Server")
            {
                network.SendToClient(network.GetClient(p.TargetId), bytes);
            }
            else if (network.IsServer && p.TargetId == "Server")
            {
                Packet local = Packet.FromBytes(bytes);
                if (local != null && !_incoming.IsAddingCompleted)
                {
                    try { _incoming.Add(local); } catch (InvalidOperationException) { }
                }
            }
            else
            {
                network.SendRawData(bytes);
            }
        }

        public async Task SendDataAsync(Packet p, string TargetId = "")
        {
            if (p == null)
                return;
            if (!string.IsNullOrEmpty(TargetId))
                p.TargetId = TargetId;
            p.UserId = UserId;
            p.UserName = UserName;
            if (p.Type == PacketType.Voice)
                p.LightMode();

            byte[] bytes = p.ToByte();
            if (bytes == null)
                return;

            if (network.IsServer && !string.IsNullOrEmpty(p.TargetId) && p.TargetId != "Server")
            {
                await network.SendToClientAsync(network.GetClient(p.TargetId), bytes).ConfigureAwait(false);
            }
            else if (network.IsServer && p.TargetId == "Server")
            {
                Packet local = Packet.FromBytes(bytes);
                if (local != null && !_incoming.IsAddingCompleted)
                {
                    try { _incoming.Add(local); } catch (InvalidOperationException) { }
                }
            }
            else
            {
                await network.SendRawDataAsync(bytes).ConfigureAwait(false);
            }
        }
        #endregion

        #region NetworkEvents
        private void Network_Connected()
        {
            Connected?.Invoke(null, EventArgs.Empty);
        }

        private void Network_Disconnected()
        {
            try { _incoming.CompleteAdding(); } catch { }
            Disconnected?.Invoke(null, EventArgs.Empty);
        }

        private async Task Network_PacketReceived(Client client, byte[] raw)
        {
            if (network.IsServer)
                await ServerHandlePacket(client, raw).ConfigureAwait(false);
            else
                ClientHandlePacket(raw);
        }

        private void Network_ClientDisconnected(Client client)
        {
            ClientDisconnect?.Invoke(client, EventArgs.Empty);
        }

        private void ProcessIncomingLoop()
        {
            try
            {
                foreach (var p in _incoming.GetConsumingEnumerable())
                {
                    try { DataRecived?.Invoke(p, EventArgs.Empty); } catch { }
                }
            }
            catch
            {
            }
        }

        private async Task ServerHandlePacket(Client client, byte[] raw)
        {
            PacketHeader header;
            if (!Packet.TryReadHeader(raw, out header))
                return;

            if (header.Type == PacketType.Meet)
            {
                Packet meet = Packet.FromBytes(raw);
                string userName = meet != null ? (meet.Data as string ?? meet.UserName) : header.UserName;
                if (client != null)
                    client.UserName = userName;
                try { ClientConnected?.Invoke(userName, EventArgs.Empty); } catch { }
                return;
            }

            if (header.Type == PacketType.RequstId)
            {
                Packet p = Packet.FromBytes(raw);
                if (client != null && p != null && p.Data != null)
                    client.UserName = p.Data.ToString();
                return;
            }

            if (header.Type == PacketType.UserList)
            {
                var users = GetUserList(true);
                byte[] bytes = new Packet(PacketType.UserList, users).ToByte();
                if (bytes != null)
                    await network.SendToClientAsync(client, bytes).ConfigureAwait(false);
                return;
            }

            string target = header.TargetId;
            if (!string.IsNullOrEmpty(target) && target != "Server")
            {
                Client targetClient = network.GetClient(target);
                if (targetClient != null)
                {
                    if (header.Type == PacketType.Voice || header.Type == PacketType.ScreenShare)
                        network.SendToClient(targetClient, raw);
                    else
                        await network.SendToClientAsync(targetClient, raw).ConfigureAwait(false);
                }
                return;
            }

            if (string.IsNullOrEmpty(target))
            {
                if (header.Type == PacketType.Voice || header.Type == PacketType.ScreenShare)
                    network.SendRawData(raw, client);
                else
                    await network.SendRawDataAsync(raw, client).ConfigureAwait(false);
            }

            Packet packet = Packet.FromBytes(raw);
            if (packet != null && !_incoming.IsAddingCompleted)
            {
                try { _incoming.Add(packet); } catch (InvalidOperationException) { }
            }
        }

        private void ClientHandlePacket(byte[] raw)
        {
            Packet p = Packet.FromBytes(raw);
            if (p == null)
                return;

            if (p.Type == PacketType.RequstId)
            {
                UserId = p.Data != null ? p.Data.ToString() : string.Empty;
                return;
            }

            if (!_incoming.IsAddingCompleted)
            {
                try { _incoming.Add(p); } catch (InvalidOperationException) { }
            }
        }
        #endregion
    }
}
