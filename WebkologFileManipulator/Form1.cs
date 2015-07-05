using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections;
using System.Text.RegularExpressions;
using System.IO;
using System.Threading;
using System.Diagnostics;

namespace WebkologFileManipulator
{
    public partial class Form1 : Form
    {
        wfmManipulator manipulator;
        Configuration AfmConfig;
        internal bool ApplyAppWin;
        internal string LanguageFile;
        private int sortColumn = -1;
        internal string lng_warning, lng_error, lng_info, lng_running, lng_seedMustBeNum, lng_illegalChars, lng_columns, lng_stsFilesLoading, lngStsLblText, lng_stsFilesLoaded, lng_stsProcessing, lng_stsCompleted, lng_fileNotFound, lng_completeChangeFiles, lng_completeChangeFilesHeader, lng_lenTooLong, lng_NotSelDate, lng_NotSelAttr;
        const string comName = "Webkolog";

        public Form1()
        {
            InitializeComponent();
        }

        private Rectangle _headerRect;
        private static ColumnHeader[] GetOrderedHeaders(ListView lv)
        {
            ColumnHeader[] arr = new ColumnHeader[lv.Columns.Count];
            foreach (ColumnHeader header in lv.Columns) { arr[header.DisplayIndex] = header; }
            return arr;
        }
        private void regularListViewMenu_Opening(object sender, CancelEventArgs e)
        {
            EnumChildWindows(listViewFiles.Handle, new EnumWinCallBack(EnumWindowCallBack), IntPtr.Zero);
            if (_headerRect.Contains(Control.MousePosition))
            {
                e.Cancel = true;
                int xoffset = Control.MousePosition.X - _headerRect.Left;
                int sum = 0;
                foreach (ColumnHeader header in GetOrderedHeaders(listViewFiles))
                {
                    sum += header.Width;
                    if (sum > xoffset)
                    {
                        HandleRightClickOnHeader(header);
                        break;
                    }
                }
            }
            else { }
        }
        private void HandleRightClickOnHeader(ColumnHeader header)
        {
            headerMenu.Items[0].Text = lng_columns;
            headerMenu.Show(Control.MousePosition);
        }
        private bool EnumWindowCallBack(IntPtr hwnd, IntPtr lParam)
        {
            RECT rct;
            if (!GetWindowRect(hwnd, out rct))
            { _headerRect = Rectangle.Empty; }
            else
            { _headerRect = new Rectangle(rct.Left, rct.Top, rct.Right - rct.Left, rct.Bottom - rct.Top); }
            return false; // Stop the enum
        }
        private delegate bool EnumWinCallBack(IntPtr hwnd, IntPtr lParam);
        [DllImport("user32.Dll")]
        private static extern int EnumChildWindows(IntPtr hWndParent, EnumWinCallBack callBackFunc, IntPtr lParam);
        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public void showFilesInListView()
        {
            try
            {
                string[] extensions = comboBoxFilter.Text.Split(',');
                string[] files;
                if (comboBoxFilter.Text.Length > 0)
                    files = Directory.GetFiles(textBoxPath.Text, "*.*").Where(f => extensions.Contains(f.Split('.').Last().ToLower())).ToArray();
                else
                    files = Directory.GetFiles(textBoxPath.Text, "*.*");
                toolStripStatusLabelStatus.Text = lng_stsFilesLoading;
                int i = 0, fileCount = files.Length;
                toolStripProgressBar.Maximum = fileCount;
                toolStripProgressBar.Minimum = 0;
                listViewFiles.Items.Clear();
                manipulator.ClearFiles();
                foreach (string file in files)
                {
                    i++;
                    manipulator.AddFile(new wfmFile(file));
                    ListViewItem lvi = new ListViewItem();
                    wfmFile wfmFile = manipulator.Files.Last();
                    lvi.Text = wfmFile.GetFileName();
                    lvi.SubItems[0].Tag = lvi.Text;
                    lvi.SubItems.Add(wfmFile.Extension.Replace(".", "")).Tag = wfmFile.Extension;
                    lvi.SubItems.Add(ReadableByte(wfmFile.Size)).Tag = wfmFile.Size.ToString();
                    lvi.SubItems.Add(wfmFile.CreatedDate.ToString()).Tag = wfmFile.CreatedDate.ToString();
                    lvi.SubItems.Add(wfmFile.ModifiedDate.ToString()).Tag = wfmFile.ModifiedDate.ToString();
                    lvi.SubItems.Add(wfmFile.AccessedDate.ToString()).Tag = wfmFile.AccessedDate.ToString();
                    listViewFiles.Items.Add(lvi);
                    toolStripProgressBar.Value = i;
                }
                toolStripStatusLabelFiles.Text = lngStsLblText.Replace("%c", fileCount.ToString());
                toolStripStatusLabelStatus.Text = lng_stsFilesLoaded;
                int tc_index = tabControl.SelectedIndex;
                tabControl.SelectTab(0);
                tabControl.SelectTab(tc_index);
            }
            catch { }
        }

        private void extensionTextBoxStatus()
        {
            if (radioButtonAddExtension.Checked)
            {
                textBoxAddExtension.Enabled = true;
                textBoxReplaceExtension.Enabled = false;
            }
            else if (radioButtonReplaceExtension.Checked)
            {
                textBoxAddExtension.Enabled = false;
                textBoxReplaceExtension.Enabled = true;
            }
            else
            {
                textBoxAddExtension.Enabled = false;
                textBoxReplaceExtension.Enabled = false;
            }
        }

        private bool checkIllegalChars(params string[] texts)
        {
            bool isOK = true;
            foreach (string text in texts)
                if (Regex.Matches(text, "([\\\\<>|*?\"|/]+)").Count > 0)
                    isOK = false;
            if (!isOK)
                MessageBox.Show(lng_illegalChars.Replace("%i", "<>/\\*?\"|"), lng_error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return isOK;
        }

        private string ReadableByte(long len)
        {
            string[] sizes = { "Byte", "KB", "MB", "GB", "TB", "PB", "EB", "ZB" };
            int order = 0;
            while (len >= 1024 && order + 1 < sizes.Length)
            {
                order++;
                len = len / 1024;
            }
            return String.Format("{0:0.##} {1}", len, sizes[order]);
        }

        private void DefaultTabVals()
        {
            radioButtonInsertLeft.Checked = true;
            radioButtonIgnoreCase.Checked = true;
            radioButtonLowerCase.Checked = true;
            radioButtonTrim.Checked = true;
            radioButtonAddExtension.Checked = true;
            checkBoxNormal.Checked = true;
            textBoxInsertText.Text = "";
            textBoxFind.Text = "";
            textBoxReplace.Text = "";
            textBoxAddExtension.Text = "";
            textBoxReplaceExtension.Text = "";
            textBoxFileName.Text = "";
            checkBoxCreated.Checked = false;
            checkBoxModified.Checked = false;
            checkBoxAccessed.Checked = false;
        }

        private void LoadLanguageFiles()
        {
            try
            {
                string langFilePath = Application.StartupPath + @"\Languages\";
                string[] lngFiles = Directory.GetFiles(langFilePath, "*.lng");
                Image img = new Bitmap(1, 1);
                foreach (string lngFile in lngFiles)
                {
                    string lngName = Path.GetFileNameWithoutExtension(lngFile);
                    ToolStripMenuItem tsmi = new ToolStripMenuItem(lngName, img, englishToolStripMenuItem_Click);
                    tsmi.DisplayStyle = ToolStripItemDisplayStyle.Text;
                    languageToolStripMenuItem.DropDownItems.Add(tsmi);
                }
            }
            catch { }
        }

        private void SelectLanguage(string lngFile)
        {
            try
            {
                string LngFilePath = Application.StartupPath + @"\Languages\" + lngFile + ".lng";
                StreamReader sr;
                if (File.Exists(LngFilePath))
                {
                    sr = new StreamReader(LngFilePath);
                    LanguageFile = lngFile;
                }
                else
                {
                    sr = new StreamReader(new MemoryStream(Properties.Resources.English));
                    LanguageFile = "English";
                }
                foreach (ToolStripMenuItem item in languageToolStripMenuItem.DropDownItems)
                {
                    item.Checked = false;
                    if (item.Text == LanguageFile)
                        item.Checked = true;
                }
                Configuration conf = new Configuration(sr);
                sr.Close();
                fileToolStripMenuItem.Text = conf.GetValue("MNU_FILE");
                openToolStripMenuItem.Text = conf.GetValue("MNU_OPEN");
                exitToolStripMenuItem.Text = conf.GetValue("MNU_EXIT");
                toolsToolStripMenuItem.Text = conf.GetValue("MNU_TOOLS");
                dontShowDialogToolStripMenuItem.Text = conf.GetValue("MNU_COMDIA");
                columnsToolStripMenuItem.Text = conf.GetValue("MNU_COLUMNS");
                languageToolStripMenuItem.Text = conf.GetValue("MNU_LANG");
                helpToolStripMenuItem.Text = conf.GetValue("MNU_HELP");
                documentationToolStripMenuItem.Text = conf.GetValue("MNU_HELPDOC");
                SupportToolStripMenuItem.Text = conf.GetValue("MNU_SUPPORT");
                check4UpdtToolStripMenuItem.Text = conf.GetValue("MNU_UPDATE");
                aboutToolStripMenuItem.Text = conf.GetValue("MNU_ABOUT");
                tabControl.TabPages[0].Text = conf.GetValue("TAB_INSERT");
                tabControl.TabPages[1].Text = conf.GetValue("TAB_REPLACE");
                tabControl.TabPages[2].Text = conf.GetValue("TAB_CASE");
                tabControl.TabPages[3].Text = conf.GetValue("TAB_SPACE");
                tabControl.TabPages[4].Text = conf.GetValue("TAB_EXTENSION");
                tabControl.TabPages[5].Text = conf.GetValue("TAB_ENUMERATION");
                tabControl.TabPages[6].Text = conf.GetValue("TAB_DATE");
                tabControl.TabPages[7].Text = conf.GetValue("TAB_ATTRIBUTE");
                labelInsertText.Text = conf.GetValue("LBL_INSERT");
                radioButtonInsertLeft.Text = conf.GetValue("RB_INSL");
                radioButtonInsertRight.Text = conf.GetValue("RB_INSR");
                labelFind.Text = conf.GetValue("LBL_FIND");
                labelReplace.Text = conf.GetValue("LBL_REPLACE");
                radioButtonIgnoreCase.Text = conf.GetValue("RB_IGNORE_CASE");
                radioButtonActiveCase.Text = conf.GetValue("RB_ACTIVE_CASE");
                radioButtonUpperInitiial.Text = conf.GetValue("RB_INIT_UPPER");
                radioButtonUpperCase.Text = conf.GetValue("RB_UPPER_CASE");
                radioButtonLowerCase.Text = conf.GetValue("RB_LOWER_CASE");
                radioButtonLeftTrim.Text = conf.GetValue("RB_LTRIM");
                radioButtonRightTrim.Text = conf.GetValue("RB_RTRIM");
                radioButtonTrim.Text = conf.GetValue("RB_TRIM");
                radioButtonDeleteSpaces.Text = conf.GetValue("RB_DELSPACE");
                radioButtonAddExtension.Text = conf.GetValue("RB_ADDEXT");
                radioButtonReplaceExtension.Text = conf.GetValue("RB_REPEXT");
                radioButtonRemoveExtension.Text = conf.GetValue("RB_REMEXT");
                labelNumberOfDigits.Text = conf.GetValue("LBL_DIGIT");
                labelSeed.Text = conf.GetValue("LBL_SEED");
                labelFileName.Text = conf.GetValue("LBL_FILENAME");
                labelRenameStyle.Text = conf.GetValue("LBL_RENAMESTYLE");
                checkBoxCreated.Text = conf.GetValue("CB_CREATED");
                checkBoxModified.Text = conf.GetValue("CB_MODIFIED");
                checkBoxAccessed.Text = conf.GetValue("CB_ACCESSED");
                checkBoxReadOnly.Text = conf.GetValue("CB_READONLY");
                checkBoxHidden.Text = conf.GetValue("CB_HIDDEN");
                checkBoxArchive.Text = conf.GetValue("CB_ARCHIVE");
                checkBoxSystem.Text = conf.GetValue("CB_SYSTEM");
                checkBoxNormal.Text = conf.GetValue("CB_NORMAL");
                lablelPath.Text = conf.GetValue("LBL_PATH");
                labelFilter.Text = conf.GetValue("LBL_EXTENSION");
                buttonApply.Text = conf.GetValue("BTN_APPLY");
                comboBoxRenameStyle.Items.Clear();
                comboBoxRenameStyle.Items.Add(conf.GetValue("CBX_RENAME"));
                comboBoxRenameStyle.Items.Add(conf.GetValue("CBX_ADDNUM2L"));
                comboBoxRenameStyle.Items.Add(conf.GetValue("CBX_ADDNUM2R"));
                comboBoxRenameStyle.SelectedIndex = 0;
                listViewFiles.Columns[0].Text = conf.GetValue("LV_FILENAME");
                listViewFiles.Columns[1].Text = conf.GetValue("LV_EXTENSION");
                listViewFiles.Columns[2].Text = conf.GetValue("LV_SIZE");
                listViewFiles.Columns[3].Text = conf.GetValue("LV_CDATE");
                listViewFiles.Columns[4].Text = conf.GetValue("LV_MDATE");
                listViewFiles.Columns[5].Text = conf.GetValue("LV_ADATE");
                lng_warning = conf.GetValue("MSG_HEADER_WARNING");
                lng_error = conf.GetValue("MSG_HEADER_ERROR");
                lng_info = conf.GetValue("MSG_HEADER_INFO");
                lng_running = conf.GetValue("MSG_ALREADY_RUNNING");
                lng_seedMustBeNum = conf.GetValue("MSG_SEED_MUSTBE_ANUM");
                lng_illegalChars = conf.GetValue("MSG_ENTEREG_ILLEGAL_CHARS");
                lng_columns = conf.GetValue("MNU_COLUMNS");
                lngStsLblText = conf.GetValue("TSS_FILES");
                lng_stsFilesLoading = conf.GetValue("TSS_STATUS_FILES_LOADING");
                lng_stsFilesLoaded = conf.GetValue("TSS_STATUS_FILES_LOADED");
                lng_stsProcessing = conf.GetValue("TSS_STATUS_PROGRESSING");
                lng_stsCompleted = conf.GetValue("TSS_STATUS_COMPLETED");
                lng_fileNotFound = conf.GetValue("MSG_NOT_FOUND_FILE");
                lng_completeChangeFilesHeader = conf.GetValue("MSG_COMPLETED_HEADER");
                lng_completeChangeFiles = conf.GetValue("MSG_COMPLETED");
                lng_lenTooLong = conf.GetValue("MSG_LENGTH_LONG");
                lng_NotSelDate = conf.GetValue("MSG_NOT_SELECTED_DATE");
                lng_NotSelAttr = conf.GetValue("MSG_NOT_SELECTED_ATTR");
            }
            catch
            {
                MessageBox.Show(lngFile + " language file is damaged or not found!");
                SelectLanguage("English");
            }
        }

        private void LoadConfig(bool IsInternalFile)
        {
            try
            {
                string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), comName, this.Text);
                if (!Directory.Exists(appDataPath))
                    Directory.CreateDirectory(appDataPath);
                string settingFile = Path.Combine(appDataPath, "settings.ini");
                StreamReader sr;
                if (IsInternalFile)
                {
                    sr = new StreamReader(new MemoryStream(Properties.Resources.WfmSettings));
                    if (File.Exists(settingFile))
                        File.Delete(settingFile);
                    using (FileStream fs = File.Create(settingFile))
                    {
                        Byte[] info = Properties.Resources.WfmSettings;
                        fs.Write(info, 0, info.Length);
                    }
                }
                else
                {
                    if (File.Exists(settingFile))
                        sr = new StreamReader(settingFile);
                    else
                        sr = new StreamReader(new MemoryStream(Properties.Resources.WfmSettings));
                }
                AfmConfig = new Configuration(sr);
                sr.Close();
                if (AfmConfig.GetValue("WindowState") == "Maximized")
                    this.WindowState = FormWindowState.Maximized;
                else
                    this.WindowState = FormWindowState.Normal;
                LanguageFile = AfmConfig.GetValue("Language");
                ApplyAppWin = Convert.ToBoolean(AfmConfig.GetValue("ApplyAppWin"));
                string[] lvColumns = AfmConfig.GetValue("ColumnData").Split('|');
                int lvColCount = lvColumns.Length;
                double[] lvwCols = new double[lvColCount];
                for (int i = 0; i < lvColCount; i++)
                {
                    int[] lvCol = Array.ConvertAll(lvColumns[i].Split(','), int.Parse);
                    listViewFiles.Columns[i].DisplayIndex = lvCol[1];
                    listViewFiles.Columns[i].Width = lvCol[2];
                }
            }
            catch
            {
                LoadConfig(true);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Webkolog File Manipulator";
            listViewFiles.Columns.Clear();
            listViewFiles.Columns.Add("File Name");
            listViewFiles.Columns.Add("Extension");
            listViewFiles.Columns.Add("Size");
            listViewFiles.Columns.Add("Created Date");
            listViewFiles.Columns.Add("Modified Date");
            listViewFiles.Columns.Add("Accessed Date");
            LoadConfig(false);
            LoadLanguageFiles();
            SelectLanguage(LanguageFile);
            bool IsAppOpen = false;
            Mutex m = new Mutex(true, this.Text, out IsAppOpen);
            if (!IsAppOpen)
            {
                MessageBox.Show(lng_running.Replace("%s", this.Text), lng_warning, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
            }
            StartPosition = FormStartPosition.CenterScreen;
            manipulator = new wfmManipulator();
            listViewFiles.SmallImageList = ımageList1;
            listViewFiles.GridLines = true;
            listViewFiles.View = View.Details;
            listViewFiles.Dock = DockStyle.Fill;
            listViewFiles.MultiSelect = false;
            toolStripStatusLabelFiles.Text = lngStsLblText.Replace("%c", manipulator.Files.Count.ToString());
            DefaultTabVals();
            comboBoxNumberOfDigit.Items.Clear();
            for (int i = 1; i <= 14; i++)
                comboBoxNumberOfDigit.Items.Add(i);
            comboBoxSeed.Items.Clear();
            for (int i = 1; i < 9; i++)
                comboBoxSeed.Items.Add(i);
            dontShowDialogToolStripMenuItem.Checked = (!ApplyAppWin ? true : false);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            int colCount = listViewFiles.Columns.Count;
            string[] strRows = new string[colCount];
            int frmWidth = this.Width;
            for (int i = 0; i < colCount; i++)
                strRows[i] = listViewFiles.Columns[i].Index + "," + listViewFiles.Columns[i].DisplayIndex + "," + listViewFiles.Columns[i].Width;
            string strData = strRows.Aggregate((a, b) => string.Concat(a, "|", b));
            AfmConfig.SetValue("WindowState", this.WindowState.ToString());
            AfmConfig.SetValue("ColumnData", strData);
            AfmConfig.SetValue("ApplyAppWin", ApplyAppWin.ToString());
            AfmConfig.SetValue("Language", LanguageFile);
            string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), comName, this.Text);
            if (!Directory.Exists(appDataPath))
                Directory.CreateDirectory(appDataPath);
            string settingsFilePath = Path.Combine(appDataPath, "settings.ini");
            TextWriter tw = File.CreateText(settingsFilePath);
            AfmConfig.Save(tw);
            tw.Close();
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBoxPath.Text = folderBrowserDialog1.SelectedPath;
                showFilesInListView();
            }
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (manipulator.Files.Count == 0)
            {
                MessageBox.Show(lng_fileNotFound, lng_info, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (ApplyAppWin)
            {
                ConfirmationForm frmCon = new ConfirmationForm();
                frmCon.StartPosition = FormStartPosition.CenterScreen;
                frmCon.MaximizeBox = false;
                frmCon.MinimizeBox = false;
                frmCon.FormBorderStyle = FormBorderStyle.FixedSingle;
                frmCon.Icon = this.Icon;
                if (frmCon.ShowDialog(this) != DialogResult.OK)
                    return;
            }
            switch (tabControl.SelectedIndex)
            {
                case 0:
                    //Insert
                    if (checkIllegalChars(textBoxInsertText.Text))
                        manipulator.Insert(textBoxInsertText.Text, radioButtonInsertLeft.Checked);
                    break;
                case 1:
                    //Replace
                    if (checkIllegalChars(textBoxFind.Text, textBoxReplace.Text))
                        manipulator.Replace(textBoxFind.Text, textBoxReplace.Text, radioButtonActiveCase.Checked);
                    break;
                case 2:
                    //Case
                    if (radioButtonLowerCase.Checked)
                        manipulator.Case(CharStyle.LowerAll);
                    else if (radioButtonUpperCase.Checked)
                        manipulator.Case(CharStyle.UpperAll);
                    else
                        manipulator.Case(CharStyle.UpperInitial);
                    break;
                case 3:
                    //Space
                    if (radioButtonTrim.Checked)
                        manipulator.Space(TrimStyle.TrimAll);
                    else if (radioButtonRightTrim.Checked)
                        manipulator.Space(TrimStyle.TrimRight);
                    else if (radioButtonLeftTrim.Checked)
                        manipulator.Space(TrimStyle.TrimLeft);
                    else
                        manipulator.Space(TrimStyle.DeleteSpaces);
                    break;
                case 4:
                    //Extension
                    if (radioButtonAddExtension.Checked)
                    {
                        if (checkIllegalChars(textBoxAddExtension.Text))
                            manipulator.Extension(ExtensionStyle.AddExtension, textBoxAddExtension.Text);
                    }
                    else if (radioButtonReplaceExtension.Checked)
                    {
                        if (checkIllegalChars(textBoxReplaceExtension.Text))
                            manipulator.Extension(ExtensionStyle.ReplaceExtension, textBoxReplaceExtension.Text);
                    }
                    else
                    {
                        manipulator.Extension(ExtensionStyle.RemoveExtension);
                    }
                    break;
                case 5:
                    //Enumeration
                    try
                    {
                        if (checkIllegalChars(textBoxFileName.Text))
                        {
                            int seed = Convert.ToInt32(comboBoxSeed.Text);
                            manipulator.Enumeration(Convert.ToInt32(comboBoxNumberOfDigit.Text), seed, textBoxFileName.Text, comboBoxRenameStyle.SelectedIndex);
                        }
                    }
                    catch { MessageBox.Show(lng_seedMustBeNum); }
                    break;
                case 6:
                    //Date
                    manipulator.Date(checkBoxCreated.Checked, checkBoxModified.Checked, checkBoxAccessed.Checked, dateTimePickerCreated.Value, dateTimePickerModified.Value, dateTimePickerAccessed.Value);
                    break;
                case 7:
                    //Attributes
                    manipulator.Attribute(checkBoxReadOnly.Checked, checkBoxHidden.Checked, checkBoxArchive.Checked, checkBoxSystem.Checked, checkBoxNormal.Checked);
                    break;
            }
        }

        private void tabControl_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPageIndex == 5)
                comboBoxNumberOfDigit.Text = (manipulator.Files.Count).ToString().Length.ToString();
        }

        private void checkBoxCreated_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
                dateTimePickerCreated.Enabled = true;
            else
                dateTimePickerCreated.Enabled = false;
        }

        private void checkBoxModified_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
                dateTimePickerModified.Enabled = true;
            else
                dateTimePickerModified.Enabled = false;
        }

        private void checkBoxAccessed_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
                dateTimePickerAccessed.Enabled = true;
            else
                dateTimePickerAccessed.Enabled = false;
        }

        private void checkBoxNormal_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                checkBoxReadOnly.Enabled = false;
                checkBoxHidden.Enabled = false;
                checkBoxArchive.Enabled = false;
                checkBoxSystem.Enabled = false;
            }
            else
            {
                checkBoxReadOnly.Enabled = true;
                checkBoxHidden.Enabled = true;
                checkBoxArchive.Enabled = true;
                checkBoxSystem.Enabled = true;
            }
        }

        private void checkBoxArchive_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxSystem_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxHidden_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxReadOnly_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void listViewFiles_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (sortColumn != -1)
                listViewFiles.Columns[sortColumn].ImageIndex = 2;
            if (e.Column != sortColumn)
            {
                sortColumn = e.Column;
                listViewFiles.Sorting = SortOrder.Ascending;
                listViewFiles.Columns[e.Column].ImageIndex = 0;
            }
            else
            {
                if (listViewFiles.Sorting == SortOrder.Ascending)
                {
                    listViewFiles.Sorting = SortOrder.Descending;
                    listViewFiles.Columns[e.Column].ImageIndex = 1;
                }
                else
                {
                    listViewFiles.Sorting = SortOrder.Ascending;
                    listViewFiles.Columns[e.Column].ImageIndex = 0;
                }
            }
            listViewFiles.Sort();
            this.listViewFiles.ListViewItemSorter = new ListViewItemComparer(e.Column, listViewFiles.Sorting);
        }

        private void listViewFiles_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            e.Cancel = true;
            if (listViewFiles.Columns[e.ColumnIndex].Width == 0)
                e.NewWidth = 0;
        }

        private void columnsToolStripMenuItem_Click(object sender, EventArgs e) { toolStripMenuItemColumns.PerformClick(); }

        private void dontShowDialogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyAppWin = (ApplyAppWin ? false : true);
            if (!ApplyAppWin)
                dontShowDialogToolStripMenuItem.Checked = true;
            else
                dontShowDialogToolStripMenuItem.Checked = false;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 ab = new AboutBox1();
            ab.ShowDialog(this);
        }

        private void check4UpdtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://en.webkolog.net/p/webkolog-file-manipulator");
        }

        private void SupportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://en.webkolog.net/p/contact");
        }

        private void documentationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://en.webkolog.net/p/webkolog-file-manipulator");
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e) { showFilesInListView(); }
        private void comboBoxFilter_TextChanged(object sender, EventArgs e) { showFilesInListView(); }

        private void radioButtonAddExtension_Click(object sender, EventArgs e) { extensionTextBoxStatus(); }
        private void openToolStripMenuItem_Click(object sender, EventArgs e) { buttonBrowse.PerformClick(); }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }

        private void toolStripMenuItemColumns_Click(object sender, EventArgs e)
        {
            EditColumns frmColumns = new EditColumns();
            frmColumns.StartPosition = FormStartPosition.CenterScreen;
            frmColumns.MaximizeBox = false;
            frmColumns.MinimizeBox = false;
            frmColumns.FormBorderStyle = FormBorderStyle.FixedSingle;
            frmColumns.Icon = this.Icon;
            frmColumns.ShowDialog(this);
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e) { SelectLanguage((sender as ToolStripItem).Text); }

        private void comboBoxRenameStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRenameStyle.SelectedIndex == 0)
                textBoxFileName.Enabled = true;
            else
                textBoxFileName.Enabled = false;
        }

        private void radioButtonReplaceExtension_CheckedChanged(object sender, EventArgs e)
        {
            textBoxAddExtension.Enabled = false;
            textBoxReplaceExtension.Enabled = true;
        }

        private void radioButtonAddExtension_CheckedChanged(object sender, EventArgs e)
        {
            textBoxAddExtension.Enabled = true;
            textBoxReplaceExtension.Enabled = false;
        }
    }

    class ListViewItemComparer : IComparer
    {
        private int col;
        private SortOrder order;
        public ListViewItemComparer()
        {
            col = 0;
            order = SortOrder.Ascending;
        }
        public ListViewItemComparer(int column, SortOrder order)
        {
            col = column;
            this.order = order;
        }
        public int Compare(object x, object y)
        {
            int returnVal = -1;
            returnVal = String.Compare(((ListViewItem)x).SubItems[col].Tag.ToString(), ((ListViewItem)y).SubItems[col].Tag.ToString());
            if (order == SortOrder.Descending)
                returnVal *= -1;
            return returnVal;
        }
    }
}
