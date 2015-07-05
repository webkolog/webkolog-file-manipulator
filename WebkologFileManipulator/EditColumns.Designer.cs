namespace WebkologFileManipulator
{
    partial class EditColumns
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOk = new System.Windows.Forms.Button();
            this.textBoxColWidth = new System.Windows.Forms.TextBox();
            this.labelPx = new System.Windows.Forms.Label();
            this.labelSelectedColWidth = new System.Windows.Forms.Label();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonHide = new System.Windows.Forms.Button();
            this.buttonShow = new System.Windows.Forms.Button();
            this.buttonMoveDown = new System.Windows.Forms.Button();
            this.buttonMoveUp = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.checkedListBoxColumns = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(258, 267);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 35;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonOk
            // 
            this.buttonOk.Location = new System.Drawing.Point(177, 267);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(75, 23);
            this.buttonOk.TabIndex = 34;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
            // 
            // textBoxColWidth
            // 
            this.textBoxColWidth.Location = new System.Drawing.Point(207, 228);
            this.textBoxColWidth.MaxLength = 4;
            this.textBoxColWidth.Name = "textBoxColWidth";
            this.textBoxColWidth.Size = new System.Drawing.Size(41, 20);
            this.textBoxColWidth.TabIndex = 33;
            this.textBoxColWidth.Leave += new System.EventHandler(this.textBoxColWidth_Leave);
            // 
            // labelPx
            // 
            this.labelPx.AutoSize = true;
            this.labelPx.Location = new System.Drawing.Point(255, 230);
            this.labelPx.Name = "labelPx";
            this.labelPx.Size = new System.Drawing.Size(53, 13);
            this.labelPx.TabIndex = 32;
            this.labelPx.Text = "pixel wide";
            this.labelPx.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelSelectedColWidth
            // 
            this.labelSelectedColWidth.Location = new System.Drawing.Point(9, 225);
            this.labelSelectedColWidth.Name = "labelSelectedColWidth";
            this.labelSelectedColWidth.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.labelSelectedColWidth.Size = new System.Drawing.Size(192, 23);
            this.labelSelectedColWidth.TabIndex = 31;
            this.labelSelectedColWidth.Text = "The selected column should be";
            this.labelSelectedColWidth.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(229, 188);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(132, 23);
            this.buttonReset.TabIndex = 30;
            this.buttonReset.Text = "Reset";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // buttonHide
            // 
            this.buttonHide.Enabled = false;
            this.buttonHide.Location = new System.Drawing.Point(229, 159);
            this.buttonHide.Name = "buttonHide";
            this.buttonHide.Size = new System.Drawing.Size(132, 23);
            this.buttonHide.TabIndex = 29;
            this.buttonHide.Text = "Hide";
            this.buttonHide.UseVisualStyleBackColor = true;
            this.buttonHide.Click += new System.EventHandler(this.buttonHide_Click);
            // 
            // buttonShow
            // 
            this.buttonShow.Enabled = false;
            this.buttonShow.Location = new System.Drawing.Point(229, 130);
            this.buttonShow.Name = "buttonShow";
            this.buttonShow.Size = new System.Drawing.Size(132, 23);
            this.buttonShow.TabIndex = 28;
            this.buttonShow.Text = "Show";
            this.buttonShow.UseVisualStyleBackColor = true;
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);
            // 
            // buttonMoveDown
            // 
            this.buttonMoveDown.Enabled = false;
            this.buttonMoveDown.Location = new System.Drawing.Point(229, 101);
            this.buttonMoveDown.Name = "buttonMoveDown";
            this.buttonMoveDown.Size = new System.Drawing.Size(132, 23);
            this.buttonMoveDown.TabIndex = 27;
            this.buttonMoveDown.Text = "Move Down";
            this.buttonMoveDown.UseVisualStyleBackColor = true;
            this.buttonMoveDown.Click += new System.EventHandler(this.buttonMoveDown_Click);
            // 
            // buttonMoveUp
            // 
            this.buttonMoveUp.Enabled = false;
            this.buttonMoveUp.Location = new System.Drawing.Point(229, 72);
            this.buttonMoveUp.Name = "buttonMoveUp";
            this.buttonMoveUp.Size = new System.Drawing.Size(132, 23);
            this.buttonMoveUp.TabIndex = 26;
            this.buttonMoveUp.Text = "Move Up";
            this.buttonMoveUp.UseVisualStyleBackColor = true;
            this.buttonMoveUp.Click += new System.EventHandler(this.buttonMoveUp_Click);
            // 
            // labelInfo
            // 
            this.labelInfo.Location = new System.Drawing.Point(11, 8);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(322, 58);
            this.labelInfo.TabIndex = 25;
            this.labelInfo.Text = "Check the columns that you would like visible in this list. Use the Move Up and M" +
                "ove Down buttons to recorder the columns however you like.\r\n";
            this.labelInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkedListBoxColumns
            // 
            this.checkedListBoxColumns.FormattingEnabled = true;
            this.checkedListBoxColumns.Location = new System.Drawing.Point(10, 72);
            this.checkedListBoxColumns.Name = "checkedListBoxColumns";
            this.checkedListBoxColumns.Size = new System.Drawing.Size(213, 139);
            this.checkedListBoxColumns.TabIndex = 24;
            this.checkedListBoxColumns.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBoxColumns_ItemCheck);
            this.checkedListBoxColumns.Click += new System.EventHandler(this.checkedListBoxColumns_Click);
            // 
            // EditColumns
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 298);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.textBoxColWidth);
            this.Controls.Add(this.labelPx);
            this.Controls.Add(this.labelSelectedColWidth);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.buttonHide);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.buttonMoveDown);
            this.Controls.Add(this.buttonMoveUp);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.checkedListBoxColumns);
            this.Name = "EditColumns";
            this.Text = "Columns";
            this.Load += new System.EventHandler(this.EditColumns_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.TextBox textBoxColWidth;
        private System.Windows.Forms.Label labelPx;
        private System.Windows.Forms.Label labelSelectedColWidth;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonHide;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.Button buttonMoveDown;
        private System.Windows.Forms.Button buttonMoveUp;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.CheckedListBox checkedListBoxColumns;
    }
}