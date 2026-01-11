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
namespace KingCord
{
    public enum PacketType
    {
        RequstId,
        Voice,
        Message,
        File,
    }
    [Serializable]
    public class Packet
    {
        public string UserId { get; set; } = string.Empty;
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
                Data = p.Data;
                Type = p.Type;
                if(Type == PacketType.Message)
                {
                    Data = Encoding.UTF8.GetString(PacketCripto.DeCript(Convert.FromBase64String((string)Data)));
                }
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("پکت کامل نیست");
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
                throw new InvalidDataException("خطا در ساخت پکت");
            }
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
    public class ReciveConfig
    {
        public byte[] Buffer { get; set; } = new byte[1024];
        public int Offset { get; set; } = 0;
    }

    public class ClinetNetwork
    {
        public string UserId { get; set; }
        public Network Network { get; set; }
        public event EventHandler RecivedData;
        public ClinetNetwork(string Ip, int Port)
        {
            Network = new Network(Ip, Port);
            Network.RecivedData += Network_RecivedData;
        }

        private void Network_RecivedData(object sender, EventArgs e)
        {
            try
            {
                Packet p = new Packet((byte[])sender);
                if (p.Type == PacketType.RequstId)
                {
                    UserId = (string)p.Data;
                    return;
                }
                RecivedData?.Invoke(p, EventArgs.Empty);
            }
            catch
            {

            }
        }

        public void Connect()
        {
            Network.Connect();
        }
        public void Disconnect()
        {
            Network.Disconnect();
        }
        public void SendData(Packet p)
        {
            p.UserId = UserId;
            Network.SendData(p.ToByte());
        }
    }
    public class Network
    {
        public bool IsConnected
        {
            get
            {
                if (_Socket != null)
                    return _Socket.Connected;
                return false;
            }
        }

        #region Events
        public event EventHandler Connected;
        public event EventHandler Disconnected;
        public event EventHandler RecivedData;
        #endregion

        private Socket _Socket { get; set; }
        private ReciveConfig _ReciveConfig { get; set; } = new ReciveConfig();
        private string IP { get; set; }
        private int Port { get; set; }
        public Network(string ip, int port)
        {
            _Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _Socket.ReceiveTimeout = int.MaxValue;
            _Socket.SendTimeout = int.MaxValue;
            IP = ip;
            Port = port;
        }
        public void Connect()
        {
            _Socket.BeginConnect(IP, Port, SocketConnect, null);
        }
        public void Disconnect()
        {
            Disconnected?.Invoke(this, EventArgs.Empty);
            _Socket.Close(1000);
        }
        private void SocketConnect(IAsyncResult ar)
        {
            _Socket.EndConnect(ar);
            Connected?.Invoke(this, EventArgs.Empty);
            _Socket.BeginReceive(_ReciveConfig.Buffer, 0, 4, SocketFlags.Peek, SocketRecive, null);
        }
        public void SendData(byte[] RawData)
        {
            try
            {
                byte[] DataSize = BitConverter.GetBytes(RawData.Length);
                _Socket.Send(DataSize);
                _Socket.Send(RawData);
            }
            catch
            {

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
                        _Socket.Receive(_ReciveConfig.Buffer, 0, 4, SocketFlags.None);
                        int DataSize = BitConverter.ToInt32(_ReciveConfig.Buffer, 0);
                        _ReciveConfig.Buffer = new byte[DataSize];
                        int Read = _Socket.Receive(_ReciveConfig.Buffer, 0, DataSize, SocketFlags.None);
                        while (Read < DataSize)
                        {
                            Read += _Socket.Receive(_ReciveConfig.Buffer, 0, DataSize - Read, SocketFlags.None);
                        }
                        RecivedData?.Invoke(_ReciveConfig.Buffer, EventArgs.Empty);
                    }
                }
                catch
                {

                }
                _Socket.BeginReceive(_ReciveConfig.Buffer, 0, 4, SocketFlags.Peek, SocketRecive, null);
            }
            catch
            {

            }
        }
    }

}
