using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace KingCord.Classes
{
    public class FileStartData
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        public long TotalSize { get; set; }
    }

    public class FileChunkData
    {
        public string FileId { get; set; }
        public int ChunkIndex { get; set; }
        public bool IsLast { get; set; }
        public byte[] Data { get; set; }
    }

    public static class FileTransfer
    {
        public const int ChunkSize = 64 * 1024;

        public static async Task SendFileAsync(string path, string targetId,
            Func<Packet, string, Task> sendAsync)
        {
            FileInfo info = new FileInfo(path);
            string fileId = Guid.NewGuid().ToString("N");

            await sendAsync(new Packet(PacketType.File, new FileStartData
            {
                FileId = fileId,
                FileName = info.Name,
                TotalSize = info.Length
            }), targetId).ConfigureAwait(false);

            int index = 0;
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.Read, ChunkSize, useAsync: true))
            {
                byte[] buffer = new byte[ChunkSize];
                while (true)
                {
                    int read = await fs.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                    if (read <= 0)
                        break;

                    byte[] chunk = new byte[read];
                    Buffer.BlockCopy(buffer, 0, chunk, 0, read);
                    bool isLast = fs.Position >= fs.Length;

                    await sendAsync(new Packet(PacketType.FileChunk, new FileChunkData
                    {
                        FileId = fileId,
                        ChunkIndex = index++,
                        IsLast = isLast,
                        Data = chunk
                    }), targetId).ConfigureAwait(false);
                }
            }

            if (index == 0)
            {
                await sendAsync(new Packet(PacketType.FileChunk, new FileChunkData
                {
                    FileId = fileId,
                    ChunkIndex = 0,
                    IsLast = true,
                    Data = new byte[0]
                }), targetId).ConfigureAwait(false);
            }
        }

        public static string GetDownloadFolder()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DownloadedFile");
            Directory.CreateDirectory(folder);
            return folder;
        }

        public static string GetUniquePath(string folder, string fileName)
        {
            string safeName = Path.GetFileName(fileName);
            if (string.IsNullOrEmpty(safeName))
                safeName = "file";

            string baseName = Path.GetFileNameWithoutExtension(safeName);
            string ext = Path.GetExtension(safeName);
            string path = Path.Combine(folder, safeName);
            int index = 1;
            while (File.Exists(path))
            {
                path = Path.Combine(folder, string.Format("({0}){1}{2}", index++, baseName, ext));
            }
            return path;
        }
    }

    public class IncomingFileSession
    {
        private readonly BlockingCollection<FileChunkData> _chunks =
            new BlockingCollection<FileChunkData>();
        private readonly Task _worker;

        public IncomingFileSession(FileStartData info, Func<Task<string>> chooseFolder)
        {
            _worker = Task.Run(async () =>
            {
                string folder = null;
                try
                {
                    if (chooseFolder != null)
                        folder = await chooseFolder().ConfigureAwait(false);
                }
                catch
                {
                }

                if (string.IsNullOrEmpty(folder))
                {
                    try
                    {
                        foreach (var ignored in _chunks.GetConsumingEnumerable())
                        {
                        }
                    }
                    catch
                    {
                    }
                    return;
                }

                try
                {
                    Directory.CreateDirectory(folder);
                    string path = FileTransfer.GetUniquePath(folder,
                        info != null ? info.FileName : "file");
                    using (var fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write,
                        FileShare.None, FileTransfer.ChunkSize, false))
                    {
                        foreach (var chunk in _chunks.GetConsumingEnumerable())
                        {
                            if (chunk.Data != null && chunk.Data.Length > 0)
                                fs.Write(chunk.Data, 0, chunk.Data.Length);
                            if (chunk.IsLast)
                                break;
                        }
                    }
                }
                catch
                {
                    try
                    {
                        foreach (var ignored in _chunks.GetConsumingEnumerable())
                        {
                        }
                    }
                    catch
                    {
                    }
                }
            });
        }

        public void AddChunk(FileChunkData chunk)
        {
            if (chunk == null)
                return;
            try
            {
                if (!_chunks.IsAddingCompleted)
                    _chunks.Add(chunk);
                if (chunk.IsLast)
                    _chunks.CompleteAdding();
            }
            catch (InvalidOperationException)
            {
            }
        }

        public void Abort()
        {
            try
            {
                _chunks.CompleteAdding();
            }
            catch
            {
            }
        }
    }

    public class FileReceiveManager : IDisposable
    {
        private readonly Dictionary<string, IncomingFileSession> _sessions =
            new Dictionary<string, IncomingFileSession>();
        private readonly object _gate = new object();

        public void HandleStart(FileStartData info, Func<Task<string>> chooseFolder)
        {
            if (info == null || string.IsNullOrEmpty(info.FileId))
                return;

            var session = new IncomingFileSession(info, chooseFolder);
            lock (_gate)
            {
                IncomingFileSession old;
                if (_sessions.TryGetValue(info.FileId, out old))
                    old.Abort();
                _sessions[info.FileId] = session;
            }
        }

        public void HandleChunk(FileChunkData chunk)
        {
            if (chunk == null || string.IsNullOrEmpty(chunk.FileId))
                return;

            IncomingFileSession session;
            lock (_gate)
            {
                _sessions.TryGetValue(chunk.FileId, out session);
                if (session != null && chunk.IsLast)
                    _sessions.Remove(chunk.FileId);
            }

            if (session != null)
                session.AddChunk(chunk);
        }

        public void Dispose()
        {
            lock (_gate)
            {
                foreach (var session in _sessions.Values)
                    session.Abort();
                _sessions.Clear();
            }
        }
    }
}
