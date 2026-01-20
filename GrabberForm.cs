using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneEuresysTemplate
{
    public partial class GrabberForm : Form
    {

        private EuresysGrabber _euresysGrabber;
        private int _driverIndex = -1;
        private string _deviceName;
        private List<string> _deviceNames;


        public int DriverIndex { get { return _driverIndex; } }

        public string DeviceName { get { return _deviceName; } }

        public GrabberForm(EuresysGrabber euresysGrabber)
        {
            InitializeComponent();
            this.DialogResult = DialogResult.None;
            _euresysGrabber = euresysGrabber;
        }


        //2023.2.1-top
        private void GrabberForm_Load(object sender, EventArgs e)
        {
            bool status = _euresysGrabber.ScanGrabber(out _deviceNames);

            for (int i = 0; i < _deviceNames.Count; i++)
            {
                combo_GrabberList.Items.Add(_deviceNames[i]);
            }

            if (_deviceNames.Count > 0)
            {
                combo_GrabberList.SelectedIndex = 0;
            }
            lbl_Camfile.Text = "allPIXAWave15KPT.cam";


            btn_OK_Click(null, null);

        }
        //2023.2.1-bot

        //private void GrabberForm_Load(object sender, EventArgs e)
        //{
        //    bool status = _euresysGrabber.ScanGrabber(out _deviceNames);

        //    for (int i = 0; i < _deviceNames.Count; i++)
        //    {
        //        combo_GrabberList.Items.Add(_deviceNames[i]);
        //    }

        //    if (_deviceNames.Count > 0)
        //    {
        //        combo_GrabberList.SelectedIndex = 0;
        //    }
        //    lbl_Camfile.Text = "allPIXAWave15KPT.cam";

        //    2023.2.1 - top
        //    btn_OK_Click(null, null);
        //    2023.2.1 - bot
        //}

        private void btn_OK_Click(object sender, EventArgs e)
        {
            if (combo_GrabberList.Items.Count == 0)
                return;

            if (lbl_Camfile.Text == string.Empty)
            {
                MessageBox.Show("Please Select a Cam File");
                return;
            }

            _driverIndex = combo_GrabberList.SelectedIndex;
            _deviceName = _deviceNames[combo_GrabberList.SelectedIndex];
            bool status = _euresysGrabber.OpenGrabber(_driverIndex, lbl_Camfile.Text);
            if (status)
            {
                this.DialogResult = DialogResult.OK;
            }

            this.Close();
        }

        private void btn_SelectCamfile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog of = new OpenFileDialog())
            {
                if (of.ShowDialog() == DialogResult.OK)
                {
                    lbl_Camfile.Text = of.FileName;
                }
            }
        }
    }
}
