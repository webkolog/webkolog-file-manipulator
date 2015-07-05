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
    public partial class ConfirmationForm : Form
    {
        Form1 frmMain;

        public ConfirmationForm() { InitializeComponent(); }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (checkBoxDontShowAgain.Checked)
            {
                Form1 frmMain = (Application.OpenForms["Form1"] as Form1);
                frmMain.ApplyAppWin = false;
                frmMain.dontShowDialogToolStripMenuItem.Checked = true;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ConfirmationForm_Load(object sender, EventArgs e)
        {
            frmMain = (Application.OpenForms["Form1"] as Form1);
            LoadLanguage(false);
        }

        private void LoadLanguage(bool IsInternalFile)
        {
            try
            {
                StreamReader sr;
                if (IsInternalFile)
                {
                    sr = new StreamReader(new MemoryStream(Properties.Resources.English));
                }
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
                this.Text = conf.GetValue("APD_TIT_CONFIRM");
                labelMessage.Text = conf.GetValue("APD_LBL_MESSAGE");
                checkBoxDontShowAgain.Text = conf.GetValue("APD_CB_DONT_SHOW_AGAIN");
                buttonOK.Text = conf.GetValue("APD_BTN_OK");
                buttonCancel.Text = conf.GetValue("APD_BTN_CANCEL");
            }
            catch
            {
                LoadLanguage(true);
            }
        }

        private void checkBoxDontShowAgain_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
