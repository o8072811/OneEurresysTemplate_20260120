using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneEuresysTemplate
{
    public partial class FmAutoDeleteData : Form
    {
        public FmAutoDeleteData()
        {
            InitializeComponent();
        }

        private void FmAutoDeleteData_Load(object sender, EventArgs e)
        {
            cmbAutoDelImgOriDir.SelectedIndex = (Properties.Settings.Default.AutoDelImgOriDir) ? 1 : 0;
            cmbImgOriDeleteDirLevel.SelectedIndex = Properties.Settings.Default.ImgOriDeleteDirLevel;
            txtImgOriSaveDir.Text = Properties.Settings.Default.mSavingFolder;
            nudImgOriSavDiriLmt.Value = Convert.ToDecimal(Properties.Settings.Default.ImgOriSavDiriLmt);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.AutoDelImgOriDir = (cmbAutoDelImgOriDir.SelectedIndex==0) ? false : true;
            Properties.Settings.Default.ImgOriDeleteDirLevel = cmbImgOriDeleteDirLevel.SelectedIndex;
            Properties.Settings.Default.mSavingFolder = txtImgOriSaveDir.Text;
            Properties.Settings.Default.ImgOriSavDiriLmt = Convert.ToInt32(nudImgOriSavDiriLmt.Value);
            Properties.Settings.Default.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
