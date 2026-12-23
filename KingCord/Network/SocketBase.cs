using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace KingCord
{
    public class Client
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public byte[] _Buffer { get; set; } = new byte[1024];
        public Socket _Socket { get; set; }
        public StreamWriter StreamWriter;
    }
    public class SocketNetWork
    {
        public event EventHandler Connected;
        public event EventHandler Disconnected;
        public event EventHandler DataRecived;
        public event EventHandler ClientConnected;
        public event EventHandler ClientDisconnected;

        public string UserName { get; set; }

        public List<Client> Clients { get; set; } = new List<Client>();
        public bool IsServer = false;

        private Socket _Socket;
        private byte[] _Buffer { get; set; } = new byte[1024];
        private string Ip { get; set; }
        private int Port { get; set; }
        public SocketNetWork(string ip, int port)
        {
            _Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            Ip = ip;
            Port = port;
            _Socket.SendTimeout = int.MaxValue;
            _Socket.ReceiveTimeout = int.MaxValue;
        }

        #region ServerSide
        public void Host()
        {
            IsServer = true;
            ClientDisconnected += SocketNetWork_ClientDisconnected;
            _Socket.Bind(new IPEndPoint(IPAddress.Any, Port));
            _Socket.Listen(10);
            _Socket.BeginAccept(new AsyncCallback(HostAccept), null);
        }
        public void ShutDown()
        {
            try
            {
                Clients.Clear();
                _Socket.Shutdown(SocketShutdown.Both);
                _Socket.Close();
            }
            catch
            {
                _Socket.Close();
            }
        }
        private void HostAccept(IAsyncResult ar)
        {
            var CSocket = _Socket.EndAccept(ar);
            var Client = new Client()
            {
                _Socket = CSocket,
                UserId = GenerateId(),
            };
            CSocket.ReceiveTimeout = int.MaxValue;
            CSocket.SendTimeout = int.MaxValue;
            Clients.Add(Client);
            CSocket.BeginReceive(Client._Buffer, 0, 4, SocketFlags.Peek, new AsyncCallback(ServerRecive), Client);
            SendRawDataP2P(new Packet(PacketType.RequstId, Client.UserId).ToByte(), CSocket);
            _Socket.BeginAccept(new AsyncCallback(HostAccept), null);
        }
        private string GenerateId()
        {
        NewID:
            string Id = Guid.NewGuid().ToString();
            for (int i = 0; i < Clients.Count; i++)
            {
                if (Clients[i].UserId == Id)
                    goto NewID;
            }
            return Id;
        }
        private void ServerRecive(IAsyncResult ar)
        {
            Client client = (Client)ar.AsyncState;
            try
            {
                int readSize = client._Socket.EndReceive(ar);
                if (readSize >= 4)
                {
                    try
                    {
                        client._Socket.Receive(client._Buffer, 4, SocketFlags.None);
                        int DataSize = BitConverter.ToInt32(client._Buffer, 0);
                        client._Buffer = new byte[DataSize];
                        int Read = client._Socket.Receive(client._Buffer, 0, DataSize, SocketFlags.None);
                        while (Read < DataSize)
                        {
                            Read += client._Socket.Receive(client._Buffer, Read, DataSize - Read, SocketFlags.None);
                        }
                        DataRecived?.Invoke(client, EventArgs.Empty);
                    }
                    catch
                    {

                    }
                }
                client._Buffer = new byte[1024];
                client._Socket.BeginReceive(client._Buffer, 0, 4, SocketFlags.Peek, new AsyncCallback(ServerRecive), client);
            }
            catch
            {
                ClientDisconnected?.Invoke(client, EventArgs.Empty);
            }
        }
        #endregion

        #region ClientSide
        public void Connect()
        {
            IsServer = false;
            _Socket.BeginConnect(Ip, Port, new AsyncCallback(SocketConnecting), null);
        }
        public void Disconnect()
        {
            try
            {
                _Socket.Shutdown(SocketShutdown.Both);
                _Socket.Close();
            }
            catch
            {
                _Socket.Close();
            }
        }
        private void SocketConnecting(IAsyncResult ar)
        {
            try
            {
                _Socket.EndConnect(ar);
                Connected?.Invoke(null, EventArgs.Empty);
                _Socket.BeginReceive(_Buffer, 0, 4, SocketFlags.Peek, new AsyncCallback(SocketRecive), null);
                SendRawData(new Packet(PacketType.Meet, UserName).ToByte());
            }
            catch
            {
                Disconnected?.Invoke(null, EventArgs.Empty);
            }
        }
        private void SocketRecive(IAsyncResult ar)
        {
            try
            {
                try
                {
                    int ReadSize = _Socket.EndReceive(ar);
                    if (ReadSize >= 4)
                    {
                        _Socket.Receive(_Buffer, 4, SocketFlags.None);
                        int DataSize = BitConverter.ToInt32(_Buffer, 0);
                        _Buffer = new byte[DataSize];
                        int Read = _Socket.Receive(_Buffer, 0, DataSize, SocketFlags.None);
                        while (Read < DataSize)
                        {
                            Read += _Socket.Receive(_Buffer, Read, DataSize - Read, SocketFlags.None);
                        }
                        DataRecived?.Invoke(_Buffer, EventArgs.Empty);
                    }
                }
                catch
                {

                }
                _Socket.BeginReceive(_Buffer, 0, 4, SocketFlags.Peek, new AsyncCallback(SocketRecive), null);
            }
            catch
            {
                Disconnected?.Invoke(null, null);
            }
        }
        #endregion

        public void SendRawDataP2P(byte[] RawData, Socket socket)
        {
            socket.Send(BitConverter.GetBytes(RawData.Length));
            socket.Send(RawData);
        }
        public void SendRawData(byte[] RawData, Client expet = null)
        {
            if (IsServer)
            {
                for (int i = 0; i < Clients.Count; i++)
                {
                    try
                    {
                        if (expet == Clients[i])
                            continue;
                        Clients[i]._Socket.Send(BitConverter.GetBytes(RawData.Length));
                        Clients[i]._Socket.Send(RawData);
                    }
                    catch
                    {
                        //        ClientDisconnected?.Invoke(Clients[i], EventArgs.Empty);
                    }
                }
            }
            else
            {
                _Socket.Send(BitConverter.GetBytes(RawData.Length));
                _Socket.Send(RawData);
            }
        }
        private void SocketNetWork_ClientDisconnected(object sender, EventArgs e)
        {
            try
            {
                Client disconnceted = (Client)sender;
                for (int i = 0; i < Clients.Count; i++)
                {
                    try
                    {
                        if (disconnceted == Clients[i] || Clients[i] == null)
                            Clients.Remove(Clients[i]);
                    }
                    catch
                    {

                    }
                }
            }
            catch
            {

            }
        }
    }
}
