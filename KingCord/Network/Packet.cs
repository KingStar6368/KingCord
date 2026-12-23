using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using KingCord.Classes;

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
        FileChunk,
    }

    public class PacketHeader
    {
        public PacketType Type { get; set; }
        public string TargetId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public int PayloadLength { get; set; }
    }

    public class Packet
    {
        private static readonly byte[] Empty = new byte[0];

        public string TargetId { get; set; } = string.Empty;
        public string UserId { get; set; }
        public string UserName { get; set; }
        public object Data { get; set; }
        public PacketType Type { get; set; }

        public Packet()
        {
        }

        public Packet(PacketType type, object data)
        {
            Type = type;
            Data = data;
        }

        public Packet(byte[] rawData)
        {
            CopyFrom(Packet.FromBytes(rawData));
        }

        private void CopyFrom(Packet p)
        {
            if (p == null)
            {
                Type = PacketType.None;
                return;
            }
            TargetId = p.TargetId;
            UserId = p.UserId;
            UserName = p.UserName;
            Data = p.Data;
            Type = p.Type;
        }

        public byte[] ToByte()
        {
            try
            {
                byte[] payload = SerializePayload();
                using (var ms = new MemoryStream(payload.Length + 128))
                using (var bw = new BinaryWriter(ms, Encoding.UTF8, false))
                {
                    bw.Write((byte)Type);
                    bw.Write(TargetId ?? string.Empty);
                    bw.Write(UserId ?? string.Empty);
                    bw.Write(UserName ?? string.Empty);
                    bw.Write(payload.Length);
                    bw.Write(payload);
                    bw.Flush();
                    return ms.ToArray();
                }
            }
            catch
            {
                return null;
            }
        }

        private byte[] SerializePayload()
        {
            if (Data == null)
                return Empty;

            if (Type == PacketType.Message)
            {
                var text = Data as string;
                if (text == null)
                    return Empty;
                byte[] raw = Encoding.UTF8.GetBytes(text);
                return PacketCripto.InitDone() ? (PacketCripto.EnCript(raw) ?? raw) : raw;
            }

            if (Type == PacketType.Voice || Type == PacketType.ScreenShare)
                return Data as byte[] ?? Empty;

            if (Type == PacketType.File)
                return SerializeFileStart(Data as FileStartData);

            if (Type == PacketType.FileChunk)
                return SerializeFileChunk(Data as FileChunkData);

            if (Type == PacketType.UserList)
                return SerializeUsers(Data as List<User>);

            if (Data is byte[])
                return (byte[])Data;

            if (Data is string)
                return Encoding.UTF8.GetBytes((string)Data);

            return Empty;
        }

        private static byte[] SerializeUsers(List<User> users)
        {
            if (users == null)
                return Empty;
            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms, Encoding.UTF8, false))
            {
                bw.Write(users.Count);
                for (int i = 0; i < users.Count; i++)
                {
                    var u = users[i];
                    bw.Write(u != null ? (u.UserId ?? string.Empty) : string.Empty);
                    bw.Write(u != null ? (u.UserName ?? string.Empty) : string.Empty);
                }
                bw.Flush();
                return ms.ToArray();
            }
        }

        private static byte[] SerializeFileStart(FileStartData f)
        {
            if (f == null)
                return Empty;
            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms, Encoding.UTF8, false))
            {
                bw.Write(f.FileId ?? string.Empty);
                bw.Write(f.FileName ?? string.Empty);
                bw.Write(f.TotalSize);
                bw.Flush();
                return ms.ToArray();
            }
        }

        private static byte[] SerializeFileChunk(FileChunkData f)
        {
            if (f == null)
                return Empty;
            byte[] data = f.Data ?? Empty;
            using (var ms = new MemoryStream(data.Length + 64))
            using (var bw = new BinaryWriter(ms, Encoding.UTF8, false))
            {
                bw.Write(f.FileId ?? string.Empty);
                bw.Write(f.ChunkIndex);
                bw.Write(f.IsLast);
                bw.Write(data.Length);
                bw.Write(data);
                bw.Flush();
                return ms.ToArray();
            }
        }

        public static bool TryReadHeader(byte[] raw, out PacketHeader header)
        {
            header = null;
            if (raw == null || raw.Length < 5)
                return false;
            try
            {
                using (var ms = new MemoryStream(raw, false))
                using (var br = new BinaryReader(ms, Encoding.UTF8))
                {
                    var h = new PacketHeader();
                    h.Type = (PacketType)br.ReadByte();
                    h.TargetId = br.ReadString();
                    h.UserId = br.ReadString();
                    h.UserName = br.ReadString();
                    h.PayloadLength = br.ReadInt32();
                    if (h.PayloadLength < 0)
                        return false;
                    header = h;
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static Packet FromBytes(byte[] raw)
        {
            if (raw == null)
                return null;
            try
            {
                using (var ms = new MemoryStream(raw, false))
                using (var br = new BinaryReader(ms, Encoding.UTF8))
                {
                    var p = new Packet();
                    p.Type = (PacketType)br.ReadByte();
                    p.TargetId = br.ReadString();
                    p.UserId = br.ReadString();
                    p.UserName = br.ReadString();
                    int len = br.ReadInt32();
                    if (len < 0)
                        return null;
                    byte[] payload = len > 0 ? br.ReadBytes(len) : Empty;
                    if (payload.Length != len)
                        return null;
                    p.Data = DeserializePayload(p.Type, payload);
                    return p;
                }
            }
            catch
            {
                return null;
            }
        }

        private static object DeserializePayload(PacketType type, byte[] payload)
        {
            if (type == PacketType.Message)
            {
                byte[] data = payload;
                if (PacketCripto.InitDone())
                {
                    byte[] dec = PacketCripto.DeCript(payload);
                    if (dec != null)
                        data = dec;
                }
                return Encoding.UTF8.GetString(data);
            }

            if (type == PacketType.Voice || type == PacketType.ScreenShare)
                return payload;

            if (type == PacketType.UserList)
            {
                if (payload.Length == 0)
                    return null;
                using (var ms = new MemoryStream(payload, false))
                using (var br = new BinaryReader(ms, Encoding.UTF8))
                {
                    int count = br.ReadInt32();
                    if (count < 0 || count > 100000)
                        return null;
                    var users = new List<User>(count);
                    for (int i = 0; i < count; i++)
                    {
                        users.Add(new User
                        {
                            UserId = br.ReadString(),
                            UserName = br.ReadString()
                        });
                    }
                    return users;
                }
            }

            if (type == PacketType.File)
            {
                if (payload.Length == 0)
                    return null;
                using (var ms = new MemoryStream(payload, false))
                using (var br = new BinaryReader(ms, Encoding.UTF8))
                {
                    return new FileStartData
                    {
                        FileId = br.ReadString(),
                        FileName = br.ReadString(),
                        TotalSize = br.ReadInt64()
                    };
                }
            }

            if (type == PacketType.FileChunk)
            {
                if (payload.Length == 0)
                    return null;
                using (var ms = new MemoryStream(payload, false))
                using (var br = new BinaryReader(ms, Encoding.UTF8))
                {
                    var chunk = new FileChunkData();
                    chunk.FileId = br.ReadString();
                    chunk.ChunkIndex = br.ReadInt32();
                    chunk.IsLast = br.ReadBoolean();
                    int dataLen = br.ReadInt32();
                    if (dataLen < 0)
                        return null;
                    chunk.Data = dataLen > 0 ? br.ReadBytes(dataLen) : Empty;
                    return chunk;
                }
            }

            if (payload.Length == 0)
                return null;
            return Encoding.UTF8.GetString(payload);
        }

        public void LightMode()
        {
            UserName = string.Empty;
            UserId = string.Empty;
        }
    }

    public static class PacketCripto
    {
        private static byte[] _key;
        private static byte[] _iv;
        private static readonly object InitLock = new object();

        public static void Init()
        {
            lock (InitLock)
            {
                if (_key != null)
                    return;
                using (var keygen = new Rfc2898DeriveBytes(
                    "$#!1KingOfStars9!#$",
                    Encoding.UTF8.GetBytes("!$#90Stars10$!"),
                    100000))
                {
                    _key = keygen.GetBytes(16);
                    _iv = keygen.GetBytes(16);
                }
            }
        }

        public static bool InitDone()
        {
            return _key != null;
        }

        public static byte[] EnCript(byte[] RawData)
        {
            try
            {
                if (RawData == null) return null;
                if (_key == null) Init();
                using (var aes = Aes.Create())
                {
                    aes.Key = _key;
                    aes.IV = _iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    using (var enc = aes.CreateEncryptor())
                        return enc.TransformFinalBlock(RawData, 0, RawData.Length);
                }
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
                if (CriptedData == null) return null;
                if (_key == null) Init();
                using (var aes = Aes.Create())
                {
                    aes.Key = _key;
                    aes.IV = _iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    using (var dec = aes.CreateDecryptor())
                        return dec.TransformFinalBlock(CriptedData, 0, CriptedData.Length);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
