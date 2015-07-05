using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace WebkologFileManipulator
{
    public partial class EditColumns : Form
    {
        Form1 frmMain;
        List<CheckListBoxItem> clbi;
        int colCount;

        public EditColumns() { InitializeComponent(); }

        private void firstStart()
        {
            buttonMoveUp.Enabled = false;
            buttonHide.Enabled = false;
            buttonShow.Enabled = false;
            buttonHide.Enabled = false;
            textBoxColWidth.Text = "";
            checkedListBoxColumns.Items.Clear();
            colCount = frmMain.listViewFiles.Columns.Count;
            int[] defWidths = { 450, 60, 90, 126, 126, 126 };
            clbi = new List<CheckListBoxItem>();
            for (int i = 0; i < colCount; i++)
            {
                clbi.Add(new CheckListBoxItem()
                {
                    Index = i,
                    DisplayIndex = frmMain.listViewFiles.Columns[i].DisplayIndex,
                    Width = frmMain.listViewFiles.Columns[i].Width,
                    DefaultWidth = defWidths[i],
                    Text = frmMain.listViewFiles.Columns[i].Text
                }
                );
            }
            var cl = from c in clbi orderby c.DisplayIndex select c;
            foreach (var item in cl)
            {
                if (item.Width == 0)
                    checkedListBoxColumns.Items.Add(item.Text);
                else
                    checkedListBoxColumns.Items.Add(item.Text, true);
            }
        }

        private void moveColButtonsEnable(int listIndex)
        {
            buttonMoveUp.Enabled = (listIndex == 0 ? false : true);
            buttonMoveDown.Enabled = (listIndex == (colCount - 1) ? false : true);
        }

        private void toggleCheck()
        {
            int selIndex = checkedListBoxColumns.SelectedIndex;
            bool isChecked = checkedListBoxColumns.GetItemChecked(selIndex);
            checkedListBoxColumns.SetItemChecked(selIndex, !isChecked);
            buttonShow.Enabled = (isChecked ? true : false);
            buttonHide.Enabled = (isChecked ? false : true);
        }

        private void LoadLanguage(bool IsInternalFile)
        {
            try
            {
                StreamReader sr;
                if (IsInternalFile) { sr = new StreamReader(new MemoryStream(Properties.Resources.English)); }
                else
                {
                    string lngFile = frmMain.LanguageFile;
                    string LngFilePath = Application.StartupPath + @"\Languages\" + lngFile + ".lng";
                    if (File.Exists(LngFilePath))
                        sr = new StreamReader(LngFilePath);
                    else
                        sr = new StreamReader(new MemoryStream(Properties.Resources.English));
                }
                Configuration conf = new Configuration(sr);
                sr.Close();
                this.Text = conf.GetValue("COL_COLUMNS");
                labelInfo.Text = conf.GetValue("COL_INFO");
                buttonMoveUp.Text = conf.GetValue("COL_BTN_MUP");
                buttonMoveDown.Text = conf.GetValue("COL_BTN_MDOWN");
                buttonShow.Text = conf.GetValue("COL_BTN_SHOW");
                buttonHide.Text = conf.GetValue("COL_BTN_HIDE");
                buttonReset.Text = conf.GetValue("COL_BTN_RESET");
                labelSelectedColWidth.Text = conf.GetValue("COL_LBL_WIDTH");
                labelPx.Text = conf.GetValue("COL_LBL_PX");
                buttonOk.Text = conf.GetValue("COL_BTN_OK");
                buttonCancel.Text = conf.GetValue("COL_BTN_CANCEL");
                firstStart();
            }
            catch { LoadLanguage(true); }
        }

        private void EditColumns_Load(object sender, EventArgs e)
        {
            frmMain = (Form1)Application.OpenForms["Form1"];
            LoadLanguage(false);
        }

        private void checkedListBoxColumns_Click(object sender, EventArgs e)
        {
            int listIndex = checkedListBoxColumns.SelectedIndex;
            bool isActive = checkedListBoxColumns.GetItemChecked(listIndex);
            if (clbi[listIndex].Width > 0)
                textBoxColWidth.Text = clbi[listIndex].Width.ToString();
            else
                textBoxColWidth.Text = clbi[listIndex].DefaultWidth.ToString();
            if (isActive)
            {
                buttonHide.Enabled = true;
                buttonShow.Enabled = false;
            }
            else
            {
                buttonHide.Enabled = false;
                buttonShow.Enabled = true;
            }
            moveColButtonsEnable(listIndex);
        }

        private void checkedListBoxColumns_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int selIndex = e.Index;
            bool isCheck = (e.NewValue == CheckState.Checked ? true : false);
            clbi[selIndex].Checked = isCheck;
            buttonShow.Enabled = (isCheck ? false : true);
            buttonHide.Enabled = (isCheck ? true : false);
            if (isCheck & textBoxColWidth.Text == "0")
            {
                textBoxColWidth.Text = "100";
                clbi[selIndex].Width = 100;
            }
            else
            {
                try { clbi[selIndex].Width = Convert.ToInt32(textBoxColWidth.Text); }
                catch { }
            }
        }

        private void textBoxColWidth_Leave(object sender, EventArgs e)
        {
            try
            {
                int listIndex = checkedListBoxColumns.SelectedIndex;
                int newWidth = Convert.ToInt32(textBoxColWidth.Text);
                if (newWidth > -1 & newWidth < 1300)
                    clbi[listIndex].Width = newWidth;
            }
            catch { }
        }

        private void buttonMoveDown_Click(object sender, EventArgs e)
        {
            int selIndex = checkedListBoxColumns.SelectedIndex;
            int downIndex = selIndex + 1;
            CheckListBoxItem tempClbi = clbi[downIndex];
            clbi[downIndex] = clbi[selIndex];
            clbi[selIndex] = tempClbi;
            clbi[downIndex].DisplayIndex += 1;
            clbi[selIndex].DisplayIndex -= 1;
            checkedListBoxColumns.Items[downIndex] = clbi[downIndex].Text;
            checkedListBoxColumns.Items[selIndex] = clbi[selIndex].Text;
            CheckState cs = checkedListBoxColumns.GetItemCheckState(downIndex);
            checkedListBoxColumns.SetItemCheckState(downIndex, checkedListBoxColumns.GetItemCheckState(selIndex));
            checkedListBoxColumns.SetItemCheckState(selIndex, cs);
            checkedListBoxColumns.SetSelected(downIndex, true);
            moveColButtonsEnable(downIndex);
        }

        private void buttonMoveUp_Click(object sender, EventArgs e)
        {
            int selIndex = checkedListBoxColumns.SelectedIndex;
            int upIndex = selIndex - 1;
            CheckListBoxItem tempClbi = clbi[upIndex];
            clbi[upIndex] = clbi[selIndex];
            clbi[selIndex] = tempClbi;
            clbi[upIndex].DisplayIndex += 1;
            clbi[selIndex].DisplayIndex -= 1;
            checkedListBoxColumns.Items[upIndex] = clbi[upIndex].Text;
            checkedListBoxColumns.Items[selIndex] = clbi[selIndex].Text;
            CheckState cs = checkedListBoxColumns.GetItemCheckState(upIndex);
            checkedListBoxColumns.SetItemCheckState(upIndex, checkedListBoxColumns.GetItemCheckState(selIndex));
            checkedListBoxColumns.SetItemCheckState(selIndex, cs);
            checkedListBoxColumns.SetSelected(upIndex, true);
            moveColButtonsEnable(upIndex);
        }

        private void buttonShow_Click(object sender, EventArgs e) { toggleCheck(); }

        private void buttonReset_Click(object sender, EventArgs e) { firstStart(); }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            var cl = from c in clbi orderby c.Index select c;
            int i = 0;
            foreach (var item in cl)
            {
                frmMain.listViewFiles.Columns[i].DisplayIndex = item.DisplayIndex;
                if (item.Checked)
                    frmMain.listViewFiles.Columns[i].Width = item.Width;
                else
                    frmMain.listViewFiles.Columns[i].Width = 0;
                i++;
            }
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e) { this.Close(); }

        private void buttonHide_Click(object sender, EventArgs e){toggleCheck();}
    }

    class CheckListBoxItem
    {
        public int Index { get; set; }
        public int DisplayIndex { get; set; }
        public int Width { get; set; }
        public int DefaultWidth { get; set; }
        public bool Checked { get; set; }
        public string Text { get; set; }
    }
}
