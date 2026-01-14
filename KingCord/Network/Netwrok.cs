using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using NAudio.Wave;
using System.Threading;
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
        public NetWrok(string Ip, string Port, string UserName, bool server = false)
        {
            if (!IPAddress.TryParse(Ip, out _) && !server)
                throw new InvalidDataException("آدرس درست نیست");
            if (!int.TryParse(Port, out _))
                throw new InvalidDataException("لطفا عدد وارد کنید");
            network = new SocketNetWork(Ip, int.Parse(Port));
            this.UserName = UserName;
            network.UserName = UserName;
            network.Connected += Network_Connected;
            network.Disconnected += Network_Disconnected;
            network.DataRecived += Network_DataRecived;
            network.ClientDisconnected += Network_ClientDisconnected;
        }

        #region NetworkFuntions
        public void Host()
        {
            network.Host();
        }
        public void ShutDown()
        {
            network.ShutDown();
        }
        public void Connect()
        {
            network.Connect();
        }
        public void Disconnect()
        {
            network.Disconnect();
        }
        public void SendData(Packet p)
        {
            p.UserName = UserName;
            if (p.Type == PacketType.Voice)
                p.LightMode();
            network.SendRawData(p.ToByte());
        }
        #endregion

        #region NetworkEvents
        private void Network_Connected(object sender, EventArgs e)
        {
            Connected?.Invoke(null, EventArgs.Empty);
        }
        private void Network_Disconnected(object sender, EventArgs e)
        {
            Disconnected?.Invoke(null, EventArgs.Empty);
        }
        private void Network_DataRecived(object sender, EventArgs e)
        {
            try
            {
                if (network.IsServer)
                    ServerHandlePacket((Client)sender);
                else
                    ClientHandlePacket(new Packet((byte[])sender));
            }
            catch
            {

            }
        }
        private void Network_ClientDisconnected(object sender, EventArgs e)
        {
            ClientDisconnect?.Invoke(sender, EventArgs.Empty);
        }
        private void ServerHandlePacket(Client client)
        {
            Packet p = new Packet(client._Buffer);
            if (p.Type == PacketType.RequstId)
            {
                for (int i = 0; i < network.Clients.Count; i++)
                    if (network.Clients[i] == client)
                        network.Clients[i].UserName = p.Data.ToString();
            }
            else if (p.Type == PacketType.Meet)
            {
                ClientConnected?.Invoke(p.Data, EventArgs.Empty);
                for (int i = 0; i < network.Clients.Count; i++)
                    if (network.Clients[i] == client)
                        network.Clients[i].UserName = p.Data.ToString();
                return;
            }
            network.SendRawData(client._Buffer, client);
            DataRecived.Invoke(p, EventArgs.Empty);
        }
        #endregion

        private void ClientHandlePacket(Packet p)
        {
            if (p.Type == PacketType.RequstId)
            {
                UserId = p.Data.ToString();
                return;
            }
            DataRecived?.Invoke(p, EventArgs.Empty);
        }
    }
}
