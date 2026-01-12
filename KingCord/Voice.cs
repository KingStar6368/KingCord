using NAudio.Wave;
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
    public class Voipe
    {

    }
    [Serializable]
    public class VoiceData
    {
        public byte[] Buffer = new byte[0];
        public int Offset = 0;
        public int ByteRecorded = 0;
        public VoiceData(byte[] buffer, int offset, int size)
        {
            Buffer = buffer;
            Offset = offset;
            ByteRecorded = size;
        }
    }
    public class Voice
    {
        public WaveInEvent Input { get; set; }
        public WaveOutEvent OutPut { get; set; }
        public bool OutPutIsStoped { get; set; } = false;

        public event EventHandler DataAvilable;
        private WaveFormat waveFormat { get; set; } = new WaveFormat(44100, 16, 2);
        private BufferedWaveProvider AudioProvider { get; set; }
        private static readonly float[] lowPassCoefficients = { 0.25f, 0.5f, 0.25f };
        public Voice()
        {
            AudioProvider = new BufferedWaveProvider(waveFormat);
            AudioProvider.DiscardOnBufferOverflow = true;
            Input = new WaveInEvent();
            Input.BufferMilliseconds = 500;
            Input.WaveFormat = waveFormat;
            OutPut = new WaveOutEvent();
            Input.DataAvailable += Input_DataAvailable;
        }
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

        public void Play()
        {
            try
            {
                OutPutIsStoped = false;
                OutPut.Init(AudioProvider);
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
                if (OutPutIsStoped)
                    return;
                AudioProvider.AddSamples(data, 0, data.Length);
            }
            catch
            {

            }
        }
        private void Input_DataAvailable(object sender, WaveInEventArgs e)
        {
            try
            {
                Thread.Sleep(500);
                ApplyIIRFilter(e.Buffer, lowPassCoefficients);
                DataAvilable?.Invoke(new VoiceData(e.Buffer, 0, e.BytesRecorded), EventArgs.Empty);
            }
            catch
            {

            }
        }

        static void ApplyIIRFilter(byte[] buffer, float[] coefficients)
        {
            for (int i = 2; i < buffer.Length; i += 2)
            {
                float sample = BitConverter.ToInt16(buffer, i) * micrphoneboost;
                float filteredSample = coefficients[0] * sample + coefficients[1] * coefficients[2];
                byte[] filteredBytes = BitConverter.GetBytes((short)filteredSample);
                buffer[i] = filteredBytes[0];
                buffer[i + 1] = filteredBytes[1];
            }
        }
        public void OutPutVolume(float volume)
        {
            OutPut.Volume = volume / 10;
        }
        private static float micrphoneboost { get; set; } = 10;
        public void InputVolume(float volume)
        {
            micrphoneboost = volume;
        }
    }
}
