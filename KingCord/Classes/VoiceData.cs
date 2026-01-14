using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KingCord.Classes
{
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
}
