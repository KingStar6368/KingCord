using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace KingCord
{
    public class Client
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public Socket _Socket { get; set; }
        internal NetworkStream Stream;

        private readonly ConcurrentQueue<byte[]> _sendQueue = new ConcurrentQueue<byte[]>();
        private readonly SemaphoreSlim _sendSignal = new SemaphoreSlim(0);
        private readonly SemaphoreSlim _sendSlots = new SemaphoreSlim(256, 256);
        private readonly CancellationTokenSource _closeCts = new CancellationTokenSource();
        private int _closed;

        public bool IsClosed
        {
            get { return Volatile.Read(ref _closed) != 0; }
        }

        internal void StartSender()
        {
            Task.Run(SendLoopAsync);
        }

        private async Task SendLoopAsync()
        {
            try
            {
                while (true)
                {
                    await _sendSignal.WaitAsync(_closeCts.Token).ConfigureAwait(false);
                    byte[] frame;
                    if (!_sendQueue.TryDequeue(out frame))
                        continue;

                    try
                    {
                        if (Stream != null)
                        {
                            using (var cts = CancellationTokenSource.CreateLinkedTokenSource(_closeCts.Token))
                            {
                                cts.CancelAfter(TimeSpan.FromSeconds(10));
                                await Stream.WriteAsync(frame, 0, frame.Length, cts.Token).ConfigureAwait(false);
                            }
                        }
                    }
                    finally
                    {
                        try { _sendSlots.Release(); } catch (SemaphoreFullException) { }
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
            }
            finally
            {
                Close();
            }
        }

        public async Task EnqueueAsync(byte[] frame)
        {
            if (frame == null || IsClosed)
                return;
            try
            {
                await _sendSlots.WaitAsync(_closeCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (ObjectDisposedException)
            {
                return;
            }

            if (IsClosed)
            {
                try { _sendSlots.Release(); } catch (SemaphoreFullException) { }
                return;
            }

            _sendQueue.Enqueue(frame);
            try { _sendSignal.Release(); } catch (ObjectDisposedException) { }
        }

        public bool TryEnqueue(byte[] frame)
        {
            if (frame == null || IsClosed)
                return false;

            bool acquired;
            try
            {
                acquired = _sendSlots.Wait(0);
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
            if (!acquired)
                return false;

            if (IsClosed)
            {
                try { _sendSlots.Release(); } catch (SemaphoreFullException) { }
                return false;
            }

            _sendQueue.Enqueue(frame);
            try { _sendSignal.Release(); } catch (ObjectDisposedException) { }
            return true;
        }

        public void Close()
        {
            if (Interlocked.Exchange(ref _closed, 1) != 0)
                return;

            try { _closeCts.Cancel(); } catch { }
            try { if (Stream != null) Stream.Close(); } catch { }
            try { if (_Socket != null) _Socket.Close(); } catch { }

            byte[] ignored;
            while (_sendQueue.TryDequeue(out ignored))
            {
                try { _sendSlots.Release(); } catch (SemaphoreFullException) { }
            }
        }
    }

    public class SocketNetWork
    {
        private const int MaxPacketSize = 16 * 1024 * 1024;

        public event Action Connected;
        public event Action Disconnected;
        public event Func<Client, byte[], Task> PacketReceived;
        public event Action<Client> ClientDisconnected;

        public string UserName { get; set; }
        public ConcurrentDictionary<string, Client> Clients { get; private set; } =
            new ConcurrentDictionary<string, Client>();
        public bool IsServer { get; private set; }

        private readonly Socket _Socket;
        private readonly string Ip;
        private readonly int Port;
        private Client _localClient;
        private int _shutdown;
        private int _disconnectedNotified;

        public SocketNetWork(string ip, int port)
        {
            Ip = ip;
            Port = port;
            _Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _Socket.NoDelay = true;
        }

        #region Server
        public void Host()
        {
            IsServer = true;
            Interlocked.Exchange(ref _shutdown, 0);
            _Socket.Bind(new IPEndPoint(IPAddress.Any, Port));
            _Socket.Listen(10);
            _ = AcceptLoopAsync();
        }

        public void ShutDown()
        {
            Interlocked.Exchange(ref _shutdown, 1);
            try { _Socket.Close(); } catch { }

            foreach (var kv in Clients)
            {
                Client removed;
                Clients.TryRemove(kv.Key, out removed);
                try { kv.Value.Close(); } catch { }
            }
            Clients.Clear();
        }

        private async Task AcceptLoopAsync()
        {
            while (Volatile.Read(ref _shutdown) == 0)
            {
                Socket socket;
                try
                {
                    socket = await _Socket.AcceptAsync().ConfigureAwait(false);
                }
                catch
                {
                    break;
                }

                try
                {
                    socket.NoDelay = true;
                    var client = new Client
                    {
                        UserId = GenerateId(),
                        _Socket = socket,
                        Stream = new NetworkStream(socket, ownsSocket: false)
                    };

                    if (!Clients.TryAdd(client.UserId, client))
                    {
                        client.Close();
                        continue;
                    }

                    client.StartSender();
                    byte[] idPacket = new Packet(PacketType.RequstId, client.UserId).ToByte();
                    if (idPacket != null)
                        await client.EnqueueAsync(Frame(idPacket)).ConfigureAwait(false);

                    _ = ReceiveLoopAsync(client);
                }
                catch
                {
                    try { socket.Close(); } catch { }
                }
            }
        }

        private string GenerateId()
        {
            while (true)
            {
                string id = Guid.NewGuid().ToString();
                if (!Clients.ContainsKey(id))
                    return id;
            }
        }

        private void OnClientDisconnected(Client client)
        {
            if (client == null)
                return;
            Client removed;
            Clients.TryRemove(client.UserId, out removed);
            client.Close();
            if (Volatile.Read(ref _shutdown) == 0)
            {
                try { ClientDisconnected?.Invoke(client); } catch { }
            }
        }
        #endregion

        #region Client
        public void Connect()
        {
            IsServer = false;
            Interlocked.Exchange(ref _shutdown, 0);
            Interlocked.Exchange(ref _disconnectedNotified, 0);
            _ = ConnectAsync();
        }

        private async Task ConnectAsync()
        {
            try
            {
                await _Socket.ConnectAsync(Ip, Port).ConfigureAwait(false);
                _Socket.NoDelay = true;

                var client = new Client
                {
                    _Socket = _Socket,
                    Stream = new NetworkStream(_Socket, ownsSocket: false)
                };
                _localClient = client;
                client.StartSender();
                _ = ReceiveLoopAsync(client);

                try { Connected?.Invoke(); } catch { }

                byte[] meet = new Packet(PacketType.Meet, UserName).ToByte();
                if (meet != null)
                    await client.EnqueueAsync(Frame(meet)).ConfigureAwait(false);
            }
            catch
            {
                NotifyClientDisconnected();
            }
        }

        public void Disconnect()
        {
            var client = _localClient;
            if (client != null)
                client.Close();
            else
            {
                try { _Socket.Close(); } catch { }
                NotifyClientDisconnected();
            }
        }

        private void NotifyClientDisconnected()
        {
            if (Interlocked.Exchange(ref _disconnectedNotified, 1) != 0)
                return;
            if (_localClient != null)
                _localClient.Close();
            try { Disconnected?.Invoke(); } catch { }
        }
        #endregion

        #region Receive
        private async Task ReceiveLoopAsync(Client client)
        {
            byte[] header = new byte[4];
            try
            {
                while (Volatile.Read(ref _shutdown) == 0 && !client.IsClosed)
                {
                    if (!await ReadExactAsync(client.Stream, header, 0, 4).ConfigureAwait(false))
                        break;

                    int len = header[0] | (header[1] << 8) | (header[2] << 16) | (header[3] << 24);
                    if (len <= 0 || len > MaxPacketSize)
                        break;

                    byte[] body = new byte[len];
                    if (!await ReadExactAsync(client.Stream, body, 0, len).ConfigureAwait(false))
                        break;

                    var handler = PacketReceived;
                    if (handler != null)
                    {
                        try
                        {
                            await handler(IsServer ? client : null, body).ConfigureAwait(false);
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch
            {
            }
            finally
            {
                if (IsServer)
                    OnClientDisconnected(client);
                else
                    NotifyClientDisconnected();
            }
        }

        private static async Task<bool> ReadExactAsync(Stream stream, byte[] buffer, int offset, int count)
        {
            int read = 0;
            while (read < count)
            {
                int n = await stream.ReadAsync(buffer, offset + read, count - read).ConfigureAwait(false);
                if (n <= 0)
                    return false;
                read += n;
            }
            return true;
        }
        #endregion

        #region Send
        private static byte[] Frame(byte[] payload)
        {
            if (payload == null)
                payload = new byte[0];
            int len = payload.Length;
            byte[] frame = new byte[4 + len];
            frame[0] = (byte)len;
            frame[1] = (byte)(len >> 8);
            frame[2] = (byte)(len >> 16);
            frame[3] = (byte)(len >> 24);
            Buffer.BlockCopy(payload, 0, frame, 4, len);
            return frame;
        }

        public Client GetClient(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return null;
            Client client;
            Clients.TryGetValue(userId, out client);
            return client;
        }

        public void SendToClient(Client client, byte[] payload)
        {
            if (client == null || payload == null)
                return;
            client.TryEnqueue(Frame(payload));
        }

        public Task SendToClientAsync(Client client, byte[] payload)
        {
            if (client == null || payload == null)
                return Task.CompletedTask;
            return client.EnqueueAsync(Frame(payload));
        }

        public void SendRawData(byte[] payload, Client except = null)
        {
            if (payload == null)
                return;
            byte[] frame = Frame(payload);
            if (IsServer)
            {
                foreach (var client in Clients.Values)
                {
                    if (client != except)
                        client.TryEnqueue(frame);
                }
            }
            else
            {
                var client = _localClient;
                if (client != null)
                    client.TryEnqueue(frame);
            }
        }

        public async Task SendRawDataAsync(byte[] payload, Client except = null)
        {
            if (payload == null)
                return;
            byte[] frame = Frame(payload);
            if (IsServer)
            {
                var tasks = new List<Task>();
                foreach (var client in Clients.Values)
                {
                    if (client != except)
                        tasks.Add(client.EnqueueAsync(frame));
                }
                if (tasks.Count > 0)
                    await Task.WhenAll(tasks).ConfigureAwait(false);
            }
            else
            {
                var client = _localClient;
                if (client != null)
                    await client.EnqueueAsync(frame).ConfigureAwait(false);
            }
        }
        #endregion
    }
}
