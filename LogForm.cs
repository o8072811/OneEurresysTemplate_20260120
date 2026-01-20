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
    public partial class LogForm : Form
    {
        public string PassWord { get; set; }


        public LogForm()
        {
            InitializeComponent();
            this.DialogResult = DialogResult.None;
        }

        private void btn_Confirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_PassWord.Text))
            {
                MessageBox.Show("Please enter the password");
                
            }    
            else
            {
                PassWord = txt_PassWord.Text;
                this.DialogResult = DialogResult.OK;
            }
                
        }
    }
}
