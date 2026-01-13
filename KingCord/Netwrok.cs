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
    public enum PacketType
    {
        None,
        RequstId,
        Meet,
        Message,
        Voice,
        File,
    }
    [Serializable]
    public class Packet
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public object Data { get; set; }
        public PacketType Type { get; set; }
        public Packet(PacketType type, object data)
        {
            Type = type;
            Data = data;
        }
        public Packet(byte[] RawData)
        {
            try
            {
                //RawData = PacketCripto.DeCript(RawData);
                BinaryFormatter bf = new BinaryFormatter();
                MemoryStream stream = new MemoryStream(RawData);
                Packet p = (Packet)bf.Deserialize(stream);
                UserId = p.UserId;
                UserName = p.UserName;
                Data = p.Data;
                Type = p.Type;
                try
                {
                    if (Type == PacketType.Message)
                    {
                        Data = Encoding.UTF8.GetString(PacketCripto.DeCript(Convert.FromBase64String((string)Data)));
                    }
                }
                catch
                {
                    Data = Data;
                }
            }
            catch (Exception ex)
            {
                Type = PacketType.None;
                //throw new InvalidDataException("پکت کامل نیست");
            }
        }
        public byte[] ToByte()
        {

            try
            {
                if (Type == PacketType.Message)
                {
                    Data = Convert.ToBase64String(PacketCripto.EnCript(Encoding.UTF8.GetBytes((string)Data)));
                }
                BinaryFormatter bf = new BinaryFormatter();
                MemoryStream stream = new MemoryStream();
                bf.Serialize(stream, this);
                return stream.ToArray();
            }
            catch
            {
                Console.WriteLine("ErrorNetwrok Packet");
                return new byte[1];
                //throw new InvalidDataException("خطا در ساخت پکت");
            }
        }
        public void LightMode()
        {
            UserName = string.Empty;
            UserId = string.Empty;
        }
    }
    public static class PacketCripto
    {
        private static SymmetricAlgorithm Algorithm { get; set; }
        public static void Init()
        {
            DES SymAlgo = DES.Create();
            SymAlgo.KeySize = 64;
            SymAlgo.BlockSize = 64;
            SymAlgo.Padding = PaddingMode.ISO10126;
            SymAlgo.Mode = CipherMode.CBC;

            Rfc2898DeriveBytes keygen = new Rfc2898DeriveBytes("$#!1KingOfStars9!#$", Encoding.UTF8.GetBytes("!$#90Stars10$!"));
            SymAlgo.Key = keygen.GetBytes(SymAlgo.KeySize / 8);
            SymAlgo.IV = keygen.GetBytes(SymAlgo.BlockSize / 8);
            Algorithm = SymAlgo;
        }
        public static byte[] EnCript(byte[] RawData)
        {
            try
            {
                ICryptoTransform cryptoTransform = Algorithm.CreateEncryptor();
                return cryptoTransform.TransformFinalBlock(RawData, 0, RawData.Length);
            }
            catch
            {
                return null;
            }
        }
        public static byte[] DeCript(byte[] CriptedData)
        {
            try
            {
                ICryptoTransform cryptoTransform = Algorithm.CreateDecryptor();
                return cryptoTransform.TransformFinalBlock(CriptedData, 0, CriptedData.Length);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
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
