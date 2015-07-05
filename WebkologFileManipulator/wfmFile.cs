using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace WebkologFileManipulator
{
    class wfmFile
    {
        public string Name { get; set; }
        public string Extension { get; set; }
        public string FilePath { get; set; }
        public long Size { get; set; }
        public string TempName { get; set; }
        public FileAttributes Attributes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public DateTime AccessedDate { get; set; }

        public wfmFile() { }

        public wfmFile(string filePath)
        {
            Name = Path.GetFileNameWithoutExtension(filePath);
            Extension = Path.GetExtension(filePath);
            FilePath = Path.GetDirectoryName(filePath) + @"\";
            Attributes = File.GetAttributes(filePath);
            CreatedDate = File.GetCreationTime(filePath);
            ModifiedDate = File.GetLastWriteTime(filePath);
            AccessedDate = File.GetLastAccessTime(filePath);
            Size = (new FileInfo(filePath)).Length;
        }

        public string GetFullName() { return FilePath + Name + Extension; }

        public string GetFullNameWithoutExtension() { return FilePath + Name; }

        public string GetFileName() { return Name + Extension; }
    }
}
