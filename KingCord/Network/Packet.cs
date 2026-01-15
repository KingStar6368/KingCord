using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace KingCord
{
    public enum PacketType
    {
        None,
        RequstId,
        Meet,
        UserList,
        Message,
        Voice,
        File,
        ScreenShare,
        WebCam,
    }
    [Serializable]
    public class Packet
    {
        public string TargetId { get; set; } = string.Empty;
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
                TargetId = p.TargetId;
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
}
