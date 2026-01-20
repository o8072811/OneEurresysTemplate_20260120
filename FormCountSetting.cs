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
   public partial class FormCountSetting : Form
   {
      public FormCountSetting()
      {
         InitializeComponent();

         ckbAlignErrorNoCounter.Checked = Properties.Settings.Default.AlignErrorNoCounter;
      }

      private void btnOK_Click(object sender, EventArgs e)
      {
         Properties.Settings.Default.AlignErrorNoCounter = ckbAlignErrorNoCounter.Checked;
         Properties.Settings.Default.Save();
         DialogResult = DialogResult.OK;
         Close();
      }
   }
}
