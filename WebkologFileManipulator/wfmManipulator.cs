using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace WebkologFileManipulator
{
    enum CharStyle { UpperInitial, UpperAll, LowerAll }
    enum TrimStyle { TrimAll, TrimLeft, TrimRight, DeleteSpaces }
    enum ExtensionStyle { AddExtension, ReplaceExtension, RemoveExtension }

    class wfmManipulator
    {
         public List<wfmFile> Files = new List<wfmFile>();
        private const int maxFileNameLenLimit = 238;
        private Form1 frmMain;
        private int progressVal;

        public wfmManipulator() { frmMain = Application.OpenForms["Form1"] as Form1; }

        public void AddFile(wfmFile file) { Files.Add(file); }

        public void RemoveFile(wfmFile file) { Files.Remove(file); }

        public void ClearFiles() { Files.Clear(); }

        public int FindMaxFileNameLength()
        {
            int maxLen;
            try { maxLen = (from f in Files orderby f.GetFileName().Length descending select f.GetFileName().Length).First(); }
            catch { maxLen = 0; }
            return maxLen;
        }

        public int FindMaxFileExtensionLength()
        {
            int maxLen;
            try { maxLen = (from f in Files orderby f.Extension.Length descending select f.Extension.Length).First(); }
            catch { maxLen = 0; }
            return maxLen;
        }

        public string UppercaseFirst(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            return char.ToUpper(s[0]) + s.Substring(1);
        }

        private FileAttributes RemoveAttribute(FileAttributes attributes, FileAttributes attributesToRemove) { return attributes & ~attributesToRemove; }

        private void StartProgress(bool twofold)
        {
            frmMain.toolStripStatusLabelStatus.Text = frmMain.lng_stsProcessing;
            frmMain.Enabled = false;
            int maxProgressValue = Files.Count * (twofold ? 2 : 1);
            progressVal = 0;
            frmMain.toolStripProgressBar.Maximum = maxProgressValue;
            frmMain.toolStripProgressBar.Minimum = progressVal;
        }

        private void Progress()
        {
            progressVal++;
            frmMain.toolStripProgressBar.Value = progressVal;
        }

        private void EndProgress()
        {
            frmMain.toolStripStatusLabelStatus.Text = frmMain.lng_stsCompleted;
            frmMain.Enabled = true;
        }

        public void CreateTempNames()
        {
            int i = 1;
            foreach (var file in Files)
            {
                file.TempName = "afmTemp_" + i.ToString().PadLeft(11, '0');
                i++;
            }
        }

        public void RenameWithTemp()
        {
            foreach (var file in Files)
            {
                File.Move(file.GetFullName(), file.FilePath + file.TempName);
                Progress();
            }
        }

        public void ShowFilesInListView() { frmMain.showFilesInListView(); }

        private bool IsListAvailable()
        {
            bool isFilesExists = true;
            if (Files.Count == 0)
                isFilesExists = false;
            return isFilesExists;
        }

        private void ShowCompleteMessage() { MessageBox.Show(frmMain.lng_completeChangeFiles.Replace("%c", Files.Count.ToString()), frmMain.lng_completeChangeFilesHeader); }

        private void showMaxLengthMessage() { MessageBox.Show(frmMain.lng_lenTooLong); }

        public void Insert(string text, bool isToLeft)
        {
            if (!IsListAvailable())
                return;
            int maxFileNameLen = FindMaxFileNameLength();
            int textLen = text.Length;
            if ((maxFileNameLen + textLen) > maxFileNameLenLimit)
            {
                showMaxLengthMessage();
            }
            else
            {
                StartProgress(true);
                CreateTempNames();
                RenameWithTemp();
                int fileCount = Files.Count;
                if (isToLeft)
                {
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + text + file.GetFileName());
                        Progress();
                    }
                }
                else
                {
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + file.Name + text + file.Extension);
                        Progress();
                    }
                }
                ShowFilesInListView();
                EndProgress();
                ShowCompleteMessage();
            }
        }

        public void Replace(string txtFind, string txtReplace, bool CaseSensetive)
        {
            if (!IsListAvailable())
                return;
            if (txtFind.Length == 0)
                return;
            int maxFileNameLen = FindMaxFileNameLength();
            int txtFindLen = txtFind.Length;
            int txtReplaceLen = txtReplace.Length;
            if (((maxFileNameLen - txtFindLen) + txtReplaceLen) > maxFileNameLenLimit)
            {
                showMaxLengthMessage();
            }
            else
            {
                StartProgress(true);
                CreateTempNames();
                RenameWithTemp();
                if (CaseSensetive)
                {
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + file.Name.Replace(txtFind, txtReplace) + file.Extension);
                        Progress();
                    }
                }
                else
                {
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + Regex.Replace(file.Name, Regex.Escape(txtFind), txtReplace, RegexOptions.IgnoreCase) + file.Extension);
                        Progress();
                    }
                }
                ShowFilesInListView();
                EndProgress();
                ShowCompleteMessage();
            }
        }

        public void Case(CharStyle charStyle)
        {
            if (!IsListAvailable())
                return;
            StartProgress(false);
            switch (charStyle)
            {
                case CharStyle.UpperInitial:
                    {
                        foreach (var file in Files)
                        {
                            File.Move(file.GetFullName(), file.FilePath + UppercaseFirst(file.Name) + file.Extension);
                            Progress();
                        }
                        break;
                    }
                case CharStyle.UpperAll:
                    {
                        foreach (var file in Files)
                        {
                            File.Move(file.GetFullName(), file.FilePath + file.Name.ToUpper() + file.Extension);
                            Progress();
                        }
                        break;
                    }
                case CharStyle.LowerAll:
                    {
                        foreach (var file in Files)
                        {
                            File.Move(file.GetFullName(), file.FilePath + file.Name.ToLower() + file.Extension);
                            Progress();
                        }
                        break;
                    }
            }
            ShowFilesInListView();
            EndProgress();
            ShowCompleteMessage();
        }

        public void Space(TrimStyle trimStyle)
        {
            if (!IsListAvailable())
                return;
            StartProgress(true);
            CreateTempNames();
            RenameWithTemp();
            switch (trimStyle)
            {
                case TrimStyle.TrimAll:
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + file.Name.Trim() + file.Extension);
                        Progress();
                    }
                    break;
                case TrimStyle.TrimLeft:
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + file.Name.TrimStart() + file.Extension);
                        Progress();
                    }
                    break;
                case TrimStyle.TrimRight:
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + file.Name.TrimEnd() + file.Extension);
                        Progress();
                    }
                    break;
                case TrimStyle.DeleteSpaces:
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + file.Name.Replace(" ", "") + file.Extension);
                        Progress();
                    }
                    break;
            }
            ShowFilesInListView();
            EndProgress();
            ShowCompleteMessage();
        }

        public void Extension(ExtensionStyle extensionStyle, string text)
        {
            if (!IsListAvailable())
                return;
            int maxFileNameLen = FindMaxFileNameLength();
            int maxFileExtensionLen = FindMaxFileExtensionLength();
            int textLen = (text == null ? 0 : text.Length);
            if (((maxFileNameLen - maxFileExtensionLen) + textLen) > maxFileNameLenLimit & extensionStyle == ExtensionStyle.ReplaceExtension | (maxFileNameLen + textLen) > maxFileNameLenLimit & extensionStyle == ExtensionStyle.AddExtension)
            {
                showMaxLengthMessage();
            }
            else
            {
                StartProgress(true);
                CreateTempNames();
                RenameWithTemp();
                switch (extensionStyle)
                {
                    case ExtensionStyle.AddExtension:
                        foreach (var file in Files)
                        {
                            File.Move(file.FilePath + file.TempName, file.GetFullName() + "." + text);
                            Progress();
                        }
                        break;
                    case ExtensionStyle.ReplaceExtension:
                        foreach (var file in Files)
                        {
                            if (file.Extension != "")
                            {
                                string fileExtension = file.Extension.Substring(1);
                                fileExtension = "." + Regex.Replace(fileExtension, Regex.Escape(fileExtension), text, RegexOptions.IgnoreCase);
                                File.Move(file.FilePath + file.TempName, file.FilePath + file.Name + fileExtension);
                            }
                            Progress();
                        }
                        break;
                    case ExtensionStyle.RemoveExtension:
                        foreach (var file in Files)
                        {
                            File.Move(file.FilePath + file.TempName, file.FilePath + file.Name);
                            Progress();
                        }
                        break;
                }
                ShowFilesInListView();
                EndProgress();
                ShowCompleteMessage();
            }
        }

        public void Extension(ExtensionStyle extensionStyle) { Extension(extensionStyle, null); }

        public void Enumeration(int digits, int seed, string text, int renameStyle)
        {
            if (!IsListAvailable())
                return;
            int maxFileNameLen = FindMaxFileNameLength();
            int textLen = text.Length;
            int fileCountLen = Files.Count.ToString().Length;
            if (renameStyle == 0 & fileCountLen > digits & (maxFileNameLen + fileCountLen) > maxFileNameLenLimit | renameStyle == 0 & (maxFileNameLen + digits) > maxFileNameLenLimit)
            {
                showMaxLengthMessage();
            }
            else if (renameStyle > 0 & fileCountLen > digits & (textLen + fileCountLen) > maxFileNameLenLimit | renameStyle > 0 & (textLen + digits) > maxFileNameLenLimit)
            {
                showMaxLengthMessage();
            }
            else
            {
                StartProgress(true);
                CreateTempNames();
                RenameWithTemp();
                int i = seed;
                if (renameStyle == 0)
                {
                    foreach (var file in Files)
                    {
                        File.Move(file.FilePath + file.TempName, file.FilePath + text + i.ToString().PadLeft(digits, '0') + file.Extension);
                        Progress();
                        i++;
                    }

                }
                else
                {
                    if (renameStyle == 1)
                    {
                        foreach (var file in Files)
                        {
                            File.Move(file.FilePath + file.TempName, file.FilePath + i.ToString().PadLeft(digits, '0') + file.Name + file.Extension);
                            Progress();
                            i++;
                        }
                    }
                    else
                    {
                        foreach (var file in Files)
                        {
                            File.Move(file.FilePath + file.TempName, file.FilePath + file.Name + i.ToString().PadLeft(digits, '0') + file.Extension);
                            Progress();
                            i++;
                        }
                    }
                }
                ShowFilesInListView();
                EndProgress();
                ShowCompleteMessage();
            }
        }

        public void Date(bool allowCreated, bool allowModified, bool allowAccessed, DateTime createdDate, DateTime modifiedDate, DateTime accessedDate)
        {
            if (!IsListAvailable())
                return;
            if (!allowCreated & !allowModified & !allowAccessed)
            {
                MessageBox.Show(frmMain.lng_NotSelDate);
            }
            else
            {
                StartProgress(false);
                foreach (var file in Files)
                {
                    if (allowCreated)
                        File.SetCreationTime(file.GetFullName(), createdDate);
                    if (allowModified)
                        File.SetLastWriteTime(file.GetFullName(), modifiedDate);
                    if (allowAccessed)
                        File.SetLastAccessTime(file.GetFullName(), accessedDate);
                    Progress();
                }
                ShowFilesInListView();
                EndProgress();
                ShowCompleteMessage();
            }
        }

        public void Attribute(bool attrRO, bool attrHid, bool attrArv, bool attrSys, bool attrNor)
        {
            if (!IsListAvailable())
                return;
            if (!attrRO & !attrHid & !attrArv & !attrSys & !attrNor)
            {
                MessageBox.Show(frmMain.lng_NotSelAttr);
            }
            else
            {
                StartProgress(false);
                if (attrNor)
                {
                    foreach (var file in Files)
                    {
                        File.SetAttributes(file.GetFullName(), FileAttributes.Normal);
                        Progress();
                    }
                }
                else
                {
                    FileAttributes attrs = new FileAttributes();
                    if (attrSys)
                        attrs = (attrs.ToString() == "0" ? FileAttributes.System : attrs | FileAttributes.System);
                    if (attrRO)
                        attrs = (attrs.ToString() == "0" ? FileAttributes.ReadOnly : attrs | FileAttributes.ReadOnly);
                    if (attrHid)
                        attrs = (attrs.ToString() == "0" ? FileAttributes.Hidden : attrs | FileAttributes.Hidden);
                    if (attrArv)
                        attrs = (attrs.ToString() == "0" ? FileAttributes.Archive : attrs | FileAttributes.Archive);
                    foreach (var file in Files)
                    {
                        File.SetAttributes(file.GetFullName(), attrs);

                        Progress();
                    }
                }
                ShowFilesInListView();
                EndProgress();
                ShowCompleteMessage();
            }
        }
    }
}
