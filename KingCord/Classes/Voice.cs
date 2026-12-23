using KingCord.Classes;
using NAudio.Wave;
using System;

namespace KingCord
{
    public class Voice : IDisposable
    {
        public WaveInEvent Input { get; set; }
        public WaveOutEvent OutPut { get; set; }
        public bool OutPutIsStoped { get; set; } = false;

        public event EventHandler DataAvilable;

        private readonly WaveFormat waveFormat = new WaveFormat(16000, 16, 1);
        private readonly BufferedWaveProvider AudioProvider;
        private volatile float _micBoost = 1f;
        private float _lastSample;

        public Voice()
        {
            AudioProvider = new BufferedWaveProvider(waveFormat)
            {
                DiscardOnBufferOverflow = true,
                BufferDuration = TimeSpan.FromMilliseconds(300)
            };

            Input = new WaveInEvent
            {
                WaveFormat = waveFormat,
                BufferMilliseconds = 40,
                NumberOfBuffers = 3
            };
            Input.DataAvailable += Input_DataAvailable;

            OutPut = new WaveOutEvent
            {
                DesiredLatency = 100,
                NumberOfBuffers = 2
            };
            OutPut.Init(AudioProvider);
        }

        #region Input
        public void StartRec()
        {
            try
            {
                Input.StartRecording();
            }
            catch
            {
            }
        }

        public void StopRec()
        {
            try
            {
                Input.StopRecording();
            }
            catch
            {
            }
        }

        public void InputVolume(float volume)
        {
            if (volume < 0f) volume = 0f;
            if (volume > 2f) volume = 2f;
            _micBoost = volume;
        }

        private void Input_DataAvailable(object sender, WaveInEventArgs e)
        {
            try
            {
                if (e.BytesRecorded <= 0)
                    return;

                int bytes = e.BytesRecorded - (e.BytesRecorded % 2);
                if (bytes <= 0)
                    return;

                byte[] data = new byte[bytes];
                Buffer.BlockCopy(e.Buffer, 0, data, 0, bytes);

                float gain = _micBoost;
                for (int i = 0; i + 1 < bytes; i += 2)
                {
                    short s = (short)(data[i] | (data[i + 1] << 8));
                    _lastSample += 0.25f * (s - _lastSample);
                    int v = (int)(_lastSample * gain);
                    if (v > short.MaxValue) v = short.MaxValue;
                    else if (v < short.MinValue) v = short.MinValue;
                    data[i] = (byte)v;
                    data[i + 1] = (byte)(v >> 8);
                }

                DataAvilable?.Invoke(new VoiceData(data, 0, bytes), EventArgs.Empty);
            }
            catch
            {
            }
        }
        #endregion

        #region OutPut
        public void Play()
        {
            try
            {
                OutPutIsStoped = false;
                OutPut.Play();
            }
            catch
            {
            }
        }

        public void Stop()
        {
            try
            {
                OutPutIsStoped = true;
                AudioProvider.ClearBuffer();
                OutPut.Stop();
            }
            catch
            {
            }
        }

        public void AddData(byte[] data)
        {
            try
            {
                if (OutPutIsStoped || data == null || data.Length == 0)
                    return;
                AudioProvider.AddSamples(data, 0, data.Length);
            }
            catch
            {
            }
        }

        public void OutPutVolume(float volume)
        {
            try
            {
                OutPut.Volume = volume / 10f;
            }
            catch
            {
            }
        }
        #endregion

        public void Dispose()
        {
            try { Input.StopRecording(); } catch { }
            try { Input.Dispose(); } catch { }
            try { OutPut.Stop(); } catch { }
            try { OutPut.Dispose(); } catch { }
        }
    }
}
