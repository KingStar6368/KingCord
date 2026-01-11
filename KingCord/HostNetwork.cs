using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KingCord
{
    public class ClientSocket
    {
        public string UserId { get; set; }
        public Socket socket { get; set; }
        public ReciveConfig _ReciveConfig { get; set; } = new ReciveConfig();
    }
    public class HostNetwork
    {
        public string UserId { get; set; }
        public Server server { get; set; }
        public event EventHandler DataRecived;
        public HostNetwork(int port)
        {
            server = new Server(port);
        }
        public void Start()
        {
            server.Start();
            server.DataRecived += Server_DataRecived;
        }

        public void Stop()
        {
            server.Stop();
        }
        public void SendData(Packet p)
        {
            server.SendRawData(p.ToByte());
        }
        private void Server_DataRecived(object sender, EventArgs e)
        {
            ClientSocket client = (ClientSocket)sender;
            Packet p = new Packet(client._ReciveConfig.Buffer);
            DataRecived?.Invoke(p, EventArgs.Empty);
            server.SendRawData(p.ToByte(), client);
        }
    }
    public class Server
    {
        public event EventHandler NewClient;
        public event EventHandler ClientDisconnect;
        public event EventHandler DataRecived;
        private Socket _Socket { get; set; }
        private int Port { get; set; }
        private List<ClientSocket> Clients = new List<ClientSocket>();
        public Server(int port)
        {
            _Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _Socket.SendTimeout = int.MaxValue;
            _Socket.ReceiveTimeout = int.MaxValue;
            Port = port;
        }

        public void Start()
        {
            new Thread(() =>
            {
                _Socket.Bind(new IPEndPoint(IPAddress.Any, Port));
                _Socket.Listen(10);
                _Socket.BeginAccept(SocketAccept, null);
            }).Start();
        }
        public void Stop()
        {
            Clients.Clear();
            _Socket.Close();
        }
        private void SocketAccept(IAsyncResult ar)
        {
            try
            {
                var socketclient = _Socket.EndAccept(ar);
                var Client = new ClientSocket();
                Client.socket = socketclient;
                Client.socket.ReceiveTimeout = int.MaxValue;
                Client.socket.SendTimeout = int.MaxValue;
                Client.UserId = Guid.NewGuid().ToString();
                Clients.Add(Client);
                SendRawDataP2P(new Packet(PacketType.RequstId, Client.UserId).ToByte(), Client.socket);
                Client.socket.BeginReceive(Client._ReciveConfig.Buffer, 0, 4, SocketFlags.Peek, ServerRecive, Client);
                _Socket.BeginAccept(SocketAccept, null);
            }
            catch
            {

            }
        }

        private void ServerRecive(IAsyncResult ar)
        {
            try
            {
                ClientSocket CSocket = (ClientSocket)ar.AsyncState;
                try
                {
                    int ReadSize = CSocket.socket.EndReceive(ar);
                    if (ReadSize >= 4)
                    {
                        CSocket.socket.Receive(CSocket._ReciveConfig.Buffer, 0, 4, SocketFlags.None);
                        int DataSize = BitConverter.ToInt32(CSocket._ReciveConfig.Buffer, 0);
                        CSocket._ReciveConfig.Buffer = new byte[DataSize];
                        int Read = CSocket.socket.Receive(CSocket._ReciveConfig.Buffer, 0, DataSize, SocketFlags.None);
                        while (Read < DataSize)
                        {
                            Read += CSocket.socket.Receive(CSocket._ReciveConfig.Buffer, 0, DataSize - ReadSize, SocketFlags.None);
                        }
                        DataRecived?.Invoke(CSocket, EventArgs.Empty);
                    }
                }
                catch
                {

                }
                CSocket.socket.BeginReceive(CSocket._ReciveConfig.Buffer, 0, 4, SocketFlags.Peek, ServerRecive, CSocket);
            }
            catch
            {

            }
        }
        public void SendRawData(byte[] RawData, ClientSocket Exept = null)
        {
            byte[] DataSize = BitConverter.GetBytes(RawData.Length);
            if (Clients.Count <= 0)
                return;
            for (int i = 0; i < Clients.Count; i++)/* (ClientSocket client in Clients)*/
            {
                if (Exept == Clients[i])
                    continue;
                try
                {
                    Clients[i].socket.Send(DataSize);
                    Clients[i].socket.Send(RawData);
                }
                catch
                {
                    if (!Clients[i].socket.Connected)
                        Clients.Remove(Clients[i]);
                }
            }
        }
        public void SendRawDataP2P(byte[] RawData, Socket socket)
        {
            byte[] DataSize = BitConverter.GetBytes(RawData.Length);
            socket.Send(DataSize);
            socket.Send(RawData);
        }
    }
}
