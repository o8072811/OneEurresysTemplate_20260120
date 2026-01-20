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
   public partial class ImageSaveSettings : Form
   {
      public ImageSaveSettings()
      {
         InitializeComponent();

         ckbIsSaveManuImg.Checked = Properties.Settings.Default.mIsSaveManuImg;
         txtSavingFolder.Text = Properties.Settings.Default.mSavingFolder;
         cmbOriCompressionFormat.SelectedItem = Properties.Settings.Default.mOriCompressionFormat;
         cmbDrawCompressionFormat.SelectedItem = Properties.Settings.Default.mDrawCompressionFormat;
         chkSaveImgOK.Checked = Properties.Settings.Default.mSaveImgOK;
         nudImageNum.Value = Properties.Settings.Default.mSaveImageNum;
      }

      private void btnSelectFolder_Click(object sender, EventArgs e)
      {
         FolderBrowserDialog fbd = new FolderBrowserDialog();
         fbd.SelectedPath = txtSavingFolder.Text;
         if (fbd.ShowDialog() == DialogResult.OK)
         {
            txtSavingFolder.Text = fbd.SelectedPath;
         }
      }

      private void btnOK_Click(object sender, EventArgs e)
      {
         Properties.Settings.Default.mIsSaveManuImg = ckbIsSaveManuImg.Checked;
         Properties.Settings.Default.mSavingFolder = txtSavingFolder.Text;
         Properties.Settings.Default.mOriCompressionFormat = (string) cmbOriCompressionFormat.SelectedItem;
         Properties.Settings.Default.mDrawCompressionFormat = (string) cmbDrawCompressionFormat.SelectedItem;
         Properties.Settings.Default.mSaveImgOK = chkSaveImgOK.Checked;
         Properties.Settings.Default.mSaveImageNum = (int) nudImageNum.Value;
         Properties.Settings.Default.Save();
         DialogResult = DialogResult.OK;
         Close();
      }

      private void ImageSaveSettings_Load(object sender, EventArgs e)
      {

      }
   }
}
