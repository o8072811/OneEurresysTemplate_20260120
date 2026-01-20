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
    public partial class SettingForm : Form
    {
        public string Password { get; set; }

        public SettingForm()
        {
            InitializeComponent();
        }

        private void SettingForm_Load(object sender, EventArgs e)
        {
            txt_Password.Text = Password;
        }

        private void btn_Confirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Password.Text))
                MessageBox.Show("Password can not be empty");
            else
            {
                Password = txt_Password.Text;
                this.DialogResult = DialogResult.OK;
            }
               
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
