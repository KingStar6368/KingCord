using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KingCord.Classes
{
    [Serializable]
    public class FileData
    {
        public string UserId { get; set;  }
        public string FullFileName { get; set; }
        public byte[] FileByte { get; set; }
        public FileData(string FilePath)
        {
            if (!File.Exists(FilePath))
                return;
            FileInfo Finfo = new FileInfo(FilePath);
            FullFileName = Finfo.Name;
            FileByte = File.ReadAllBytes(FilePath);
        }
        public bool Save(string FolderPath)
        {
            if (!Directory.Exists(FolderPath))
                return false;
            int index = 0;
            string orgialFileName = FullFileName;
        RetryCheckFile:
            string FilePath = Path.Combine(FolderPath, FullFileName);
            if (File.Exists(FilePath))//If File Exists change Name
            {
                index++;
                FullFileName = $"({index}){orgialFileName}";
                goto RetryCheckFile;
            }
            File.WriteAllBytes(FilePath, FileByte);
            return true;
        }
        public bool ServerSave()
        {
            string FolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DownloadedFile");
            if(!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);
            int index = 0;
            string orgialFileName = FullFileName;
        RetryCheckFile:
            string FullPath = Path.Combine(FolderPath, FullFileName);
            if (File.Exists(FullPath))//If File Exists change Name
            {
                index++;
                FullFileName = $"({index}){orgialFileName}";
                goto RetryCheckFile;
            }
            File.WriteAllBytes(FullPath, FileByte);
            return true;
        }
    }
}
