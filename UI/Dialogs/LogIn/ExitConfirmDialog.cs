using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs.LogIn
{
    public partial class ExitConfirmDialog : Form
    {
        public ExitConfirmDialog()
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }
    }
}
