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
    public partial class FormSystemSettings : Form
    {
        public FormSystemSettings()
        {
            InitializeComponent();

            txtSavingFolder.Text = Properties.Settings.Default.SavingFolder;
            cmbOriCompressionFormat.SelectedItem = Properties.Settings.Default.OriCompressionFormat;
            cmbDrawCompressionFormat.SelectedItem = Properties.Settings.Default.DrawCompressionFormat;
            nudImageNum.Value = Properties.Settings.Default.SaveImageNum;

            txt_MeasFileSaveFolder.Text = Properties.Settings.Default.MeasFileSaveFolder;
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.SelectedPath = txtSavingFolder.Text;
            if (fbd.ShowDialog()== DialogResult.OK)
            {
                txtSavingFolder.Text = fbd.SelectedPath;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.SavingFolder = txtSavingFolder.Text;
            Properties.Settings.Default.OriCompressionFormat = (string)cmbOriCompressionFormat.SelectedItem;
            Properties.Settings.Default.DrawCompressionFormat = (string) cmbDrawCompressionFormat.SelectedItem;
            Properties.Settings.Default.SaveImageNum = (int)nudImageNum.Value;

            Properties.Settings.Default.MeasFileSaveFolder = txt_MeasFileSaveFolder.Text.Trim();

            Properties.Settings.Default.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

      private void cmbOriCompressionFormat_SelectedIndexChanged(object sender, EventArgs e)
      {

      }

      private void cmbDrawCompressionFormat_SelectedIndexChanged(object sender, EventArgs e)
      {

      }

      private void nudImageNum_ValueChanged(object sender, EventArgs e)
      {

      }

        private void btnSelectMeasFileFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.SelectedPath = txt_MeasFileSaveFolder.Text;
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txt_MeasFileSaveFolder.Text = fbd.SelectedPath;
            }
        }

        private void FormSystemSettings_Load(object sender, EventArgs e)
        {

        }
    }
}
