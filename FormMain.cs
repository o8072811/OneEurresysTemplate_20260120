using System;
using System.Resources;
using System.Threading;
using System.Windows.Forms;
using log4net;
using IniParser;
using HalconDotNet;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Text;
using MCProtocolUdpLib;

/*
  此為支援一個 Euresys Grablink Full  擷取卡模板程式
  包含以下基本模組
  1. 多語言
  2. Log 
  3. Ini 
  4. Rockey License 
 */
namespace OneEuresysTemplate
{
    public delegate void ShowTextDelegate(Control control, string msg);
    public delegate void UpdateTextDelegate(ToolStripLabel toolStripLabel, string msg);

    public enum Authority
    {
        Operator,
        Engineer
    }

    public enum EqStatus
    {
        Auto,
        Detecting,
        Idle,
        Alarm,
    }

    public enum AOIResult
    {
        OK,
        NG,
        Idle,
    }


    public partial class FormMain : Form
    {
        // 多語言
        private string selectLanguage;
        private ResourceManager resourceManager;

        // Log 
        private ILog logger;

        // Ini
        private const string CONFIGPATH = "Config.ini";
        private FileIniDataParser iniParser;
        private IniParser.Model.IniData iniData;


        // Rockey key 
        private RockeyProcessor rockeyProcessor;
        private const string VERSION = "VST_ForTest";

        // Authority 
        private Authority authority;





        string _rcpFolder = "Recipe\\";
        // Euresys 
        private EuresysGrabber _euresysGrabber;



        // Display 
        private HWindow _hwin;
        public ClS_MCProtocolUdpLib _mcProtoUDP;


        private int _hd1IDX;


        bool _isRunning = false;

        List<string> _curROI = new List<string>();

        Recipe _rcp = new Recipe();
        HObject _imgSrc, _EmptyObj;
        HTuple bcrString, qrString;

        //new-top
        HObject _imgDoDisp; //視窗顯示縮放用
        //new-bottom

        string LoadFileName;


        ClS_AUToDelDirMod AUToDelDirMod;
        ClS_AutoDelDataPar AutoDelDataPar;
        ClS_FilesMod FilesMod;


        Process ProMonitor = new Process();

        Fm_PROStatic fPROStatic;


        const int D_PLC_STATUS_Addr = 2440;
        const int D_PLC_BIN_1_Addr = 2441;
        const int D_PLC_BIN_2_Addr = 2443;
        const int D_PLC_ID_Addr = 2442;

        public FormMain()
        {

            InitializeComponent();
            HOperatorSet.SetSystem("clip_region", "false");
            HOperatorSet.SetSystem("border_shape_models", "false");
            //HOperatorSet.SetSystem("neighborhood", 4);
            HOperatorSet.GenEmptyObj(out _EmptyObj);
            this.hswin.MouseWheel += this.hswin.HSmartWindowControl_MouseWheel;
            _hwin = hswin.HalconWindow;


            SetResult(AOIResult.Idle);
            SetStatus(EqStatus.Idle);
            _mcProtoUDP = new ClS_MCProtocolUdpLib();
            OBjlock = new Object();

            _rcp.Create();
            UpdateUI();

            fPROStatic = new Fm_PROStatic();

            try
            {

                InitLanguage();
                InitLogger();
                InitIniParser();

                // Rockey Key 
                if (iniData["Rockey"]["Enable"] == "true")
                    InitRockey();



                authority = Authority.Operator;


                // KAYA Init
                if (iniData["Euresys"]["Enable"] == "true")
                {
                    //2023.2.1-top
                    if (iniData["Monitor"]["Enable"] == "true")
                    {
                        AUTO_InitEuresys();
                    }
                    else
                    {
                        InitEuresys();
                    }
                    //2023.2.1-bot

                    toolStripBtn_Live.Enabled = true;
                    toolStripBtn_Stop.Enabled = true;
                    toolStripBtn_CamSetting.Enabled = true;
                    toolStripBtn_SoftTrig.Enabled = true;

          //_euresysGrabber.DoGoLow += _euresysGrabber_DoGoLow;
          //btnLoadImage.Visible = false;
          //btnLoadBatch.Visible = false;
        }
        else
                {
                    btnLoadImage.Visible = true;
                    btnLoadBatch.Visible = true;
                }


                //打開監控程式 - 2023.2.1-top
                if (iniData["Monitor"]["Enable"] == "true")
                {
                    string fileName = iniData["Monitor"]["Path"];
                    int ProNum = CheckProEXIST(fileName);
                    if (ProNum < 1)
                    {
                        ProMonitor.StartInfo.FileName = fileName + ".exe";
                        ProMonitor.Start();
                    }
                }
                //2023.2.1-bot

                //double[] right = Array.ConvertAll(Properties.Settings.Default.Right.Split(','), s => Convert.ToDouble(s));
                //HDrawingObject rightROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, right[0], right[1], right[2], right[3]);
                //_roiDict.Add("Right", rightROI);
                //double[] top = Array.ConvertAll(Properties.Settings.Default.Top.Split(','), s => Convert.ToDouble(s));
                //HDrawingObject topROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, top[0], top[1], top[2], top[3]);
                //_roiDict.Add("Top", topROI);
                //double[] left = Array.ConvertAll(Properties.Settings.Default.Left.Split(','), s => Convert.ToDouble(s));
                //HDrawingObject leftROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, left[0], left[1], left[2], left[3]);
                //_roiDict.Add("Left", leftROI);
                //double[] bottom = Array.ConvertAll(Properties.Settings.Default.Bottom.Split(','), s => Convert.ToDouble(s));
                //HDrawingObject bottomROI = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, bottom[0], bottom[1], bottom[2], bottom[3]);
                //_roiDict.Add("Bottom", bottomROI);

                chkChipEnable.Checked = true;
                chkBaliEnable.Checked = false;
                ckbIsInsideInspect.Checked = true;

                HOperatorSet.CreateBarCodeModel(new HTuple(), new HTuple(), out _bcrHandle);

                HOperatorSet.CreateDataCode2dModel("QR Code", new HTuple(), new HTuple(), out _qrHandle);

                Communicate();

                AUToDelDirMod = new ClS_AUToDelDirMod();
                AutoDelDataPar = new ClS_AutoDelDataPar();
                FilesMod = new ClS_FilesMod();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Environment.Exit(0);
            }



        }
        void PLC_SEND_INSP_RESULT(AOIResult result, HTuple _1D_BARCODE, HTuple _2D_BARCODE)
        {
            if (chkIsComm.Checked)
            {

                if (IS_LOG_WRITE)
                    LOG_Write("PLC_START");//Console.WriteLine("PLC_START");

                if (_1D_BARCODE.TupleStrlen() > 0)
                    bcrString = _1D_BARCODE;
                else
                    bcrString = "1D BARCODE NOT FOUND";

                if (_2D_BARCODE.TupleStrlen() > 0)
                    qrString = _2D_BARCODE;
                else
                    qrString = "1D BARCODE NOT FOUND";

                // 先寫ID: D2442
                WriteStr(D_PLC_ID_Addr, bcrString);
                // 再寫Result: D2441
                _mcProtoUDP.WriteWordD(D_PLC_BIN_1_Addr, (result == AOIResult.OK) ? 1 : 2);
                _mcProtoUDP.WriteWordD(D_PLC_BIN_2_Addr, (result == AOIResult.OK) ? 1 : 2);
                // 最後觸發Index變更: D2440
                _mcProtoUDP.WriteWordD(D_PLC_STATUS_Addr, (++_hd1IDX) % 100);

                if (IS_LOG_WRITE)
                    LOG_Write("PLC_END");//Console.WriteLine("PLC_END");

                Invoke((Action)(() => //BeginInvoke((Action)(() =>
                {
                    lblPLC_Status.BackColor = Color.Blue;
                }));
                
            }
        }
        bool COMPARE_BARCODE()
        {
            bool CompareIDRst = true;
            if (chkIsIDCompare.Checked)
            {
                LOG_Write("PANEL_ID_START");
                // barcode 和 qr 長度皆不為零
                if (bcrString.Length != 0 && qrString.Length != 0)
                {
                    // barcode 和 qr 匹配
                    if (qrString.S.Contains(bcrString.S))
                    {
                        CompareIDRst = true;
                        tsstxtIsMatch.Text = "Match";
                        tsstxtIsMatch.BackColor = Color.Green;
                    }
                    else
                    {
                        CompareIDRst = false;
                        tsstxtIsMatch.Text = "Not Match";
                        tsstxtIsMatch.BackColor = Color.Red;
                    }
                }
                else
                {
                    CompareIDRst = false;
                    tsstxtIsMatch.Text = "Not Match";
                    tsstxtIsMatch.BackColor = Color.Red;
                }

                LOG_Write("PANEL_ID_END");
            }
            else
            {
                CompareIDRst = true;
                tsstxtIsMatch.Text = "No Compare ID";
                tsstxtIsMatch.BackColor = Color.White;
            }
            return CompareIDRst;
        }
        int CheckProEXIST(string proName)
        {
            // 確認 程序 是否存在
            Process[] Pro = Process.GetProcessesByName(proName);
            return Pro.Length;
        }
        HTuple _bcrHandle;
        HTuple _qrHandle;

        private void _euresysGrabber_DoGoLow()
        {
            BeginInvoke((Action)(() =>
            {
                SetStatus(EqStatus.Detecting);
                SetResult(AOIResult.Idle);
            }));
        }

        private void _plc_SEND_NG_Signal()
        {
            if (chkIsComm.Checked)
            {
                // 先寫ID: D2442
                WriteStr(D_PLC_ID_Addr, string.Empty);
                // 再寫Result: D2441
                _mcProtoUDP.WriteWordD(D_PLC_BIN_1_Addr, 2); // 1=OK, 2=NG
                _mcProtoUDP.WriteWordD(D_PLC_BIN_2_Addr, 2); // 1=OK, 2=NG
                                                             // 最後觸發Index變更: D2440
                _mcProtoUDP.WriteWordD(D_PLC_STATUS_Addr, (++_hd1IDX) % 100);

                lblPLC_Status.BackColor = Color.Blue;
            }
        }
        void _Disp_GRABTime(int Time)
        {
            lblGRAB_Time.Text = Time.ToString();
        }
        void _LOG_GRAB_Step(string step)
        {
            LOG_Write(step);
        }
        private void InitLanguage()
        {
            selectLanguage = Properties.Settings.Default.selected_language;
            resourceManager = new ResourceManager("OneCamBasler.Language.en", System.Reflection.Assembly.GetExecutingAssembly());
        }

        private void InitLogger()
        {
            logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            logger.Info("Start Program");
        }

        private void InitIniParser()
        {
            iniParser = new FileIniDataParser();
            iniData = iniParser.ReadFile(CONFIGPATH);

        }

        private void InitRockey()
        {
            rockeyProcessor = new RockeyProcessor();
            rockeyProcessor.OpenRockeys();
            string programVersion = rockeyProcessor.ReadMemory(0);
            if (programVersion != VERSION)
                throw new Exception("Error : License is not correct");
        }

        //2023.2.1-top
        private void AUTO_InitEuresys()
        {
            _euresysGrabber = new EuresysGrabber();

            GrabberForm grabberForm = new GrabberForm(_euresysGrabber);
            grabberForm.Show();
            //if (grabberForm.ShowDialog() == DialogResult.OK)
            //{
            int deviceIndex = 0;
            //int deviceIndex = grabberForm.DriverIndex;
            toolStrip_Grabber.Text = grabberForm.DeviceName;
            //grabberForm.Dispose();
            _euresysGrabber.CameraFrameReadyForDisplay += MainForm_CameraFrameReadyForDisplay;
            //}
            //else
            //{
            //    throw new Exception("Error : Init Euresys Grabber Failed");
            //}

            grabberForm.Close();
            grabberForm.Dispose();
        }
        //2023.2.1-bot
        private void InitEuresys()
        {
            _euresysGrabber = new EuresysGrabber();


            GrabberForm grabberForm = new GrabberForm(_euresysGrabber);

            if (grabberForm.ShowDialog() == DialogResult.OK)
            {
                int deviceIndex = grabberForm.DriverIndex;
                toolStrip_Grabber.Text = grabberForm.DeviceName;
                grabberForm.Dispose();
                _euresysGrabber.CameraFrameReadyForDisplay += MainForm_CameraFrameReadyForDisplay;
            }
            else
            {
                throw new Exception("Error : Init Euresys Grabber Failed");
            }
        }

        void CounterUpdate(AOIResult result)
        {
            Invoke((Action)(() =>
          {
              if (result.Equals(AOIResult.OK))
              {
                  _rcp.ProStats.OKCount++;
                  _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
              }
              else
              {
                  _rcp.ProStats.NGCount++;
                  _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
              }

              lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();
              lblYield.Text = (((double)_rcp.ProStats.OKCount / (double)_rcp.ProStats.TotalCount) * 100.0).ToString("0.00") + "%";
          }));
        }
        private void ImageRecieved(HObject image)
        {
            if (_imgSrc != null)
            {
                if (_imgSrc.IsInitialized())
                    _imgSrc.Dispose();
            }

            _imgSrc = image;

            //_count++;
            Invoke((Action)(() =>
            {
                _rcp.ProStats.TotalCount++;
                _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
                lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();// _count.ToString();
                lblYield.Text = (((double)_rcp.ProStats.OKCount / (double)_rcp.ProStats.TotalCount) * 100.0).ToString("0.00") + "%";
            }));

            Run2();
            //Run();
        }

        private void MainForm_CameraFrameReadyForDisplay(object sender, EventArgs e)
        {
            BeginInvoke((Action)(() =>
            {
                SetStatus(EqStatus.Auto);
            }));



            try
            {

                HOperatorSet.CountObj(_euresysGrabber.SrcImage, out HTuple Number);
                ImageRecieved(_euresysGrabber.SrcImage);

            }
            // Line Scan 圖像資料毀損
            catch (HalconException hoEx)
            {

                Console.WriteLine("catch-ImageRecieved");

                if (chkIsComm.Checked)
                {
                    if (IS_LOG_WRITE)
                    {
                        LOG_Write("LINE SCAN Image Exception.");//Console.WriteLine("LINE SCAN Image Exception.");
                        LOG_Write(hoEx.Message);//Console.WriteLine(hoEx.Message);
                    }

                    if (IS_LOG_WRITE)
                        LOG_Write("PLC_START");//Console.WriteLine();

                    _plc_SEND_NG_Signal();

                    if (IS_LOG_WRITE)
                        LOG_Write("PLC_END");//Console.WriteLine("PLC_END");


                    return;
                }
            }
        }

        string[] _directions = new string[] { "Right", "Top", "Left", "Bottom" };

        HObject _imgTest;
        bool IS_LOG_WRITE = true;

        const int GC_MAX_NUM = 10;
        int GC_count = 0;

        public static object meas_file_obj = new object();
        public void WriteMeasData(string ID , int RESULT)
        {
            //if (!p.EngPar.ImgDrawSaveCtrl.SaveUse) return;

            lock (meas_file_obj)
            {

                FileStream fs = null;
                StreamWriter sw = null;

                try
                {
                    StringBuilder sbFileName = new StringBuilder();
                    sbFileName.Clear();

                    DateTime dt = DateTime.Now;

                    string Year = dt.Year.ToString("0000");
                    string Month = dt.Month.ToString("00");
                    string Day = dt.Day.ToString("00");
                    string Hour = dt.Hour.ToString("00");
                    string Min = dt.Minute.ToString("00");
                    string Sec = dt.Second.ToString("00");

                    // 資料夾
                    sbFileName.Append(Properties.Settings.Default.MeasFileSaveFolder.TrimEnd('\\'));
                    sbFileName.Append('\\');
                    sbFileName.Append(Year);
                    sbFileName.Append('\\');
                    sbFileName.Append(Month);
                    sbFileName.Append('\\');
                    sbFileName.Append(Day);

                    if (!Directory.Exists(sbFileName.ToString()))
                        Directory.CreateDirectory(sbFileName.ToString());

                    // 檔案
                    sbFileName.Append('\\');
                    sbFileName.Append(Year);
                    sbFileName.Append('_');
                    sbFileName.Append(Month);
                    sbFileName.Append('_');
                    sbFileName.Append(Day);
                    sbFileName.Append(".csv");


                    // 寫標題
                    if (!File.Exists(sbFileName.ToString()))
                    {
                        fs = new FileStream(sbFileName.ToString(), FileMode.OpenOrCreate);
                        sw = new StreamWriter(fs);

                        StringBuilder sbTitle = new StringBuilder();
                        sbTitle.Clear();

                        sbTitle.Append(DfDataName.ID);//("SERIAL NUMBER");
                        sbTitle.Append(",");
                        sbTitle.Append(DfDataName.DATE_TIME); //("DATE TIME");
                        sbTitle.Append(",");
                        sbTitle.Append(DfDataName.RESULT);//("RESULT");

                        sbTitle.Append("\r\n");

                        sw.Write(sbTitle.ToString());

                        sbTitle.Clear();
                        sbTitle = null;
                    }
                    else
                    {
                        fs = new FileStream(sbFileName.ToString(), System.IO.FileMode.Append);
                        sw = new StreamWriter(fs);
                    }

                    StringBuilder sbData = new StringBuilder();
                    sbData.Clear();

                    // 檢測結果
                    sbData.Append(ID);//ID 
                    sbData.Append(",");
                    sbData.Append(Year + "/" + Month + "/" + Day + " " + Hour + ":" + Min + ":" + Sec); //"DATE TIME"
                    sbData.Append(",");
                    sbData.Append(RESULT.Equals(1) ? "OK" : "NG");//"RESULT"

                    sbData.Append("\r\n");
                    sw.Write(sbData.ToString());

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    sw.Flush();
                    sw.Close();
                    fs.Close();
                }
            }
        }
        private void SetParamsDict(ref HTuple hv_ParamsDict)
        {
            // Local control variables 

            HTuple hv_SystemDict = new HTuple(), hv_ProductSpecDict = new HTuple();
            HTuple hv_JudgeDict = new HTuple(), hv_Is_Detect_Side_Dict = new HTuple();
            HTuple hv_WriteImgDict = new HTuple();
            // Initialize local and output iconic variables 
            //hv_ParamsDict = new HTuple();
            //* * 建立參數目
            //hv_ParamsDict.Dispose();
            //OperatorSet.CreateDict(out hv_ParamsDict);

            //* 設定 系統參數
            hv_SystemDict.Dispose();
            HOperatorSet.GetDictTuple(hv_ParamsDict, "SystemDict", out hv_SystemDict);
            //HOperatorSet.CreateDict(out hv_SystemDict);
            HOperatorSet.SetDictTuple(hv_SystemDict, "pixel_size", _rcp.General.PixelSize / 1000.0);
            HOperatorSet.SetDictTuple(hv_ParamsDict, "SystemDict", hv_SystemDict);
            //* 設定 產品規格
            hv_ProductSpecDict.Dispose();
            HOperatorSet.GetDictTuple(hv_ParamsDict, "ProductSpecDict", out hv_ProductSpecDict);
            //HOperatorSet.CreateDict(out hv_ProductSpecDict);
            HOperatorSet.SetDictTuple(hv_ProductSpecDict, "glass_width", 40.0);
            HOperatorSet.SetDictTuple(hv_ProductSpecDict, "cof_width", 480);
            HOperatorSet.SetDictTuple(hv_ProductSpecDict, "cof_height", 800);
            HOperatorSet.SetDictTuple(hv_ParamsDict, "ProductSpecDict", hv_ProductSpecDict);
            //* 設定 判定條件
            hv_JudgeDict.Dispose();
            HOperatorSet.GetDictTuple(hv_ParamsDict, "JudgeDict", out hv_JudgeDict);
            //HOperatorSet.CreateDict(out hv_JudgeDict);
            HOperatorSet.SetDictTuple(hv_JudgeDict, "chipping_mm_width", _rcp.Chipping2.Chipping_Width);
            HOperatorSet.SetDictTuple(hv_JudgeDict, "chipping_mm_height", _rcp.Chipping2.Chipping_Height);
            HOperatorSet.SetDictTuple(hv_JudgeDict, "is_barcode_compare", (chkIsIDCompare.Checked) ? 1 : 0);
            HOperatorSet.SetDictTuple(hv_ParamsDict, "JudgeDict", hv_JudgeDict);

            //* 設定要檢測的 PANEL 邊
            hv_Is_Detect_Side_Dict.Dispose();
            HOperatorSet.GetDictTuple(hv_ParamsDict, "Is_Detect_Side_Dict", out hv_Is_Detect_Side_Dict);
            //HOperatorSet.CreateDict(out hv_Is_Detect_Side_Dict);
            //AA
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_up", _rcp.Chipping2.IsDetect_AA_UP);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_bottom", _rcp.Chipping2.IsDetect_AA_BOTTOM);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_left", _rcp.Chipping2.IsDetect_AA_LEFT);
            //AA -左斜邊
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_up_left_hyp", _rcp.Chipping2.IsDetect_AA_UL_HYP);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_bottom_left_hyp", _rcp.Chipping2.IsDetect_AA_BL_HYP);
            //玻璃區 -上右
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_hor", _rcp.Chipping2.IsDetect_GLASS_UR_HOR);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_hyp", _rcp.Chipping2.IsDetect_GLASS_UR_HYP);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_ver", _rcp.Chipping2.IsDetect_GLASS_UR_VER);
            //玻璃區 -下右
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_hor", _rcp.Chipping2.IsDetect_GLASS_BR_HOR);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_hyp", _rcp.Chipping2.IsDetect_GLASS_BR_HYP);
            HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_ver", _rcp.Chipping2.IsDetect_GLASS_BR_VER);
            HOperatorSet.SetDictTuple(hv_ParamsDict, "Is_Detect_Side_Dict", hv_Is_Detect_Side_Dict);
            //*
            //* 設定存檔方式
            hv_WriteImgDict.Dispose();
            HOperatorSet.GetDictTuple(hv_ParamsDict, "WriteImgDict", out hv_WriteImgDict);
            //HOperatorSet.CreateDict(out hv_WriteImgDict);
            HOperatorSet.SetDictTuple(hv_WriteImgDict, "draw_image_format", Properties.Settings.Default.DrawCompressionFormat);
            HOperatorSet.SetDictTuple(hv_WriteImgDict, "draw_image_directory", Properties.Settings.Default.SavingFolder);

            int Is_Write_Ori = (Properties.Settings.Default.mIsSaveManuImg) ? 1 : 0;
            int Is_Write_NG_Ori = Is_Write_Ori;
            int Is_Write_OK_Ori = (Is_Write_Ori == 1 && Properties.Settings.Default.mSaveImgOK) ? 1 : 0;
            HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_is_ok_write", Is_Write_NG_Ori);
            HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_is_ng_write", Is_Write_OK_Ori);

            HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_format", Properties.Settings.Default.mOriCompressionFormat);
            HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_directory", Properties.Settings.Default.mSavingFolder);
            HOperatorSet.SetDictTuple(hv_ParamsDict, "WriteImgDict", hv_WriteImgDict);

            hv_SystemDict.Dispose();
            hv_ProductSpecDict.Dispose();
            hv_JudgeDict.Dispose();
            hv_Is_Detect_Side_Dict.Dispose();
            hv_WriteImgDict.Dispose();
        }

        /// <summary>
        /// 暗場光機 -程式
        /// </summary>
        private void Run2()
        {
            using (HDevThreadContext context = new HDevThreadContext())
            {
                if (_imgSrc == null) return;

                // +++ Threading variables 
                HDevThread devThread;


                // Local iconic variables 

                HObject ho_Image = null, ho_Image_Mirror = null;
                HObject ho_Image_RotRst = null, ho_ImageCroped = null, ho_ImageForDectect = null;
                HObject ho_PANEL_WHOLE_Xld = null, ho_PANEL_AA_Xld = null, ho_PANEL_COF_Xld = null;
                HObject ho_PANEL_PCB_Xld = null, ho_PANEL_WHOLE_REGION = null;
                HObject ho_PANEL_WHOLE_REGION_ROI = null, ho_PANEL_WHOLE_Xld_ROI = null;
                HObject ho_Image_ORTH = null, ho_PANEL_WHOLE_Xld_ROI_ORTH = null;
                HObject ho_PANEL_WHOLE_Xld_ORTH = null, ho_PANEL_AA_Xld_ORTH = null;
                HObject ho_PANEL_AA_FIT_XLD_ORTH = null, ho_PANEL_COF_REGION_ORTH = null;
                HObject ho_PANEL_PCB_REGION_ORTH = null, ho_ImageForDrawing = null;
                HObject ho_Image_DRAW = null, ho_ImageForWrite = null;

                // Local control variables 

                HTuple hv_ImageFiles = new HTuple(), hv_Index = new HTuple();
                HTuple hv_FileExists = new HTuple(), hv_BaseName = new HTuple();
                HTuple hv_Extension = new HTuple(), hv_Directory = new HTuple();
                HTuple hv_T1 = new HTuple(), hv_WindowHandle = new HTuple();
                HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
                HTuple hv_BARCODE_DETECT_INVERT_Dict = new HTuple(), hv_PANEL_JUDGE_CHIPPING_RESULT_Dict = new HTuple();
                HTuple hv__1D_BARCODE_String = new HTuple(), hv__2D_BARCODE_String = new HTuple();
                HTuple hv_ParamsDict = new HTuple(), hv_CLIP_R1_VALUE = new HTuple();
                HTuple hv_HomMat2D_Croped = new HTuple(), hv_BARCODE_RESULT_Dict = new HTuple();
                HTuple hv_COMPARE_RESULT = new HTuple(), hv_Hom_Mat2D_ORTH = new HTuple();
                HTuple hv_CUT_LENGTH = new HTuple(), hv_SPLIT_LINEs_Dict = new HTuple();
                HTuple hv_PANEL_INSP_LINEs_ALL_Dict = new HTuple(), hv_PANEL_AA_MTG_RST_EDGE4_Dict = new HTuple();
                HTuple hv_PANEL_Filter_Edge4_Dict = new HTuple(), hv_PANEL_Conn_Edge4_ALL_Dict = new HTuple();
                HTuple hv_PANEL_EXTEND_LINEs_ALL_Dcit = new HTuple(), hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit = new HTuple();
                HTuple hv_PANEL_CORNER_HYP_Lines = new HTuple(), hv_PANEL_GLASS_LINEs_ALL_Dcit = new HTuple();
                HTuple hv_PANEL_AA_VH_CHIPPING_Dict = new HTuple(), hv_PANEL_GLASS_CHIPPING_Dict = new HTuple();
                HTuple hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict = new HTuple();
                HTuple hv_PANEL_CHIPPING_FILER_Dict = new HTuple(), hv_PANEL_CHIPPING_SHAPE_TRANS_Dict = new HTuple();
                HTuple hv_HomMat2D_Trans = new HTuple(), hv_PANEL_LINEs_ALL_AFFINE_INVERT_Dict = new HTuple();
                HTuple hv_HomMat2D_Invert = new HTuple(), hv_RESULT = new HTuple();
                HTuple hv_Exception = new HTuple(), hv_IS_WRITE_PAINT_IMAGE = new HTuple();
                HTuple hv_is_barcode_exist = new HTuple(), hv_DETECT_RESULT_Dict_2 = new HTuple();
                HTuple hv_is_value_exist = new HTuple(), hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2 = new HTuple();
                HTuple hv_WriteImgDict = new HTuple(), hv_draw_image_directory = new HTuple();
                HTuple hv_draw_image_format = new HTuple(), hv_WRITE_PAINT_IMG_Thread = new HTuple();
                HTuple hv_ori_image_is_ok_write = new HTuple(), hv_ori_image_is_ng_write = new HTuple();
                HTuple hv_IS_WRITE_ORI_IMAGE = new HTuple(), hv_ori_image_directory = new HTuple();
                HTuple hv_ori_image_format = new HTuple(), hv_WRITE_ORI_IMG_Thread = new HTuple();
                HTuple hv_T2 = new HTuple(), hv_T = new HTuple();
                // Initialize local and output iconic variables 
                HOperatorSet.GenEmptyObj(out ho_Image);
                HOperatorSet.GenEmptyObj(out ho_Image_Mirror);
                HOperatorSet.GenEmptyObj(out ho_Image_RotRst);
                HOperatorSet.GenEmptyObj(out ho_ImageCroped);
                HOperatorSet.GenEmptyObj(out ho_ImageForDectect);
                HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_Xld);
                HOperatorSet.GenEmptyObj(out ho_PANEL_AA_Xld);
                HOperatorSet.GenEmptyObj(out ho_PANEL_COF_Xld);
                HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_Xld);
                HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_REGION);
                HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_REGION_ROI);
                HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_Xld_ROI);
                HOperatorSet.GenEmptyObj(out ho_Image_ORTH);
                HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_Xld_ROI_ORTH);
                HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_Xld_ORTH);
                HOperatorSet.GenEmptyObj(out ho_PANEL_AA_Xld_ORTH);
                HOperatorSet.GenEmptyObj(out ho_PANEL_AA_FIT_XLD_ORTH);
                HOperatorSet.GenEmptyObj(out ho_PANEL_COF_REGION_ORTH);
                HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_REGION_ORTH);
                HOperatorSet.GenEmptyObj(out ho_ImageForDrawing);
                HOperatorSet.GenEmptyObj(out ho_Image_DRAW);
                HOperatorSet.GenEmptyObj(out ho_ImageForWrite);

                Invoke((Action)(() => //BeginInvoke((Action)(() =>
                {
                    SetStatus(EqStatus.Detecting);
                    SetResult(AOIResult.Idle);
                    tsstxtID.Text = string.Empty;
                    tsstxtSN.Text = string.Empty;
                    lblPLC_Status.BackColor = Color.Black;
                    Update();
                }));

                DateTime dt = DateTime.Now;

                

                // 根據實際光學配置，將影像轉向

                if (_imgTest != null)
                {
                    if (_imgTest.IsInitialized())
                        _imgTest.Dispose();
                }

                ho_Image = _imgSrc.Clone();
                _imgTest = _imgSrc.Clone();


                // 針對檢測項目，反轉亮暗場的影像
                //HObject imgDoInsp = new HObject();
                AOIResult result = AOIResult.Idle;

                hswin.SetFullImagePart();

                try
                {
                    hv_T1.Dispose();
                    HOperatorSet.CountSeconds(out hv_T1);
                    //dev_update_off();
                    //* 設定 halcon 系統規則
                    HOperatorSet.SetSystem("graphic_stack_size", 0);
                    HOperatorSet.SetSystem("clip_region", "false");
                    HOperatorSet.SetSystem("neighborhood", 8);

                    //if (HDevWindowStack.IsOpen())
                    //{
                    //    hv_WindowHandle = HDevWindowStack.GetActive();
                    //}
                    hv_WindowHandle = hswin.HalconWindow;//HDevWindowStack.GetActive();
                    HDevWindowStack.Push(hv_WindowHandle);
                    HDevWindowStack.SetActive(hv_WindowHandle);
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
                    }
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);


                    //* 建立實體(避免 exception 寫檔時變數無實例)
                    hv_DETECT_RESULT_Dict_2.Dispose();
                    HOperatorSet.CreateDict(out hv_DETECT_RESULT_Dict_2);
                    hv_BARCODE_DETECT_INVERT_Dict.Dispose();
                    HOperatorSet.CreateDict(out hv_BARCODE_DETECT_INVERT_Dict);
                    hv_PANEL_JUDGE_CHIPPING_RESULT_Dict.Dispose();
                    HOperatorSet.CreateDict(out hv_PANEL_JUDGE_CHIPPING_RESULT_Dict);
                    hv__1D_BARCODE_String.Dispose();
                    hv__1D_BARCODE_String = new HTuple();
                    hv__2D_BARCODE_String.Dispose();
                    hv__2D_BARCODE_String = new HTuple();

                    //* 建立參數項目
                    hv_ParamsDict.Dispose();
                    ALGO.Instance.Create_Params_Dict(out hv_ParamsDict);
                    SetParamsDict(ref hv_ParamsDict);


                    //* 圖像鏡像
                    ho_Image_Mirror.Dispose();
                    HOperatorSet.MirrorImage(ho_Image, out ho_Image_Mirror, "row");
                    ho_Image_RotRst.Dispose();
                    HOperatorSet.CopyImage(ho_Image_Mirror, out ho_Image_RotRst);


                    if (HDevWindowStack.IsOpen())
                    {
                        hswin.SetFullImagePart();
                    }
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispObj(ho_Image_RotRst, HDevWindowStack.GetActive());
                    }

                    //* 裁切圖像
                    ho_ImageCroped.Dispose(); hv_CLIP_R1_VALUE.Dispose(); hv_HomMat2D_Croped.Dispose();
                    ALGO.Instance.CLIP_PANEL_IMAGE(ho_Image_RotRst, out ho_ImageCroped, 12, 50, out hv_CLIP_R1_VALUE,
                        out hv_HomMat2D_Croped);


                    //* 圖像強化
                    //IMAGE_EMPHASIZE_FOR_ALIGN (ImageCroped, ImageForAlign, ParamsDict)
                    ho_ImageForDectect.Dispose();
                    ALGO.Instance.IMAGE_EMPHASIZE_FOR_DETECT(ho_ImageCroped, out ho_ImageForDectect, hv_ParamsDict);


                    //* * 取得 整塊面板 圖像 的 物件
                    ho_PANEL_WHOLE_Xld.Dispose(); ho_PANEL_AA_Xld.Dispose(); ho_PANEL_COF_Xld.Dispose(); ho_PANEL_PCB_Xld.Dispose();
                    ALGO.Instance.PANEL_REGION_SEGMENT(ho_ImageForDectect, out ho_PANEL_WHOLE_Xld, out ho_PANEL_AA_Xld,
                        out ho_PANEL_COF_Xld, out ho_PANEL_PCB_Xld, hv_ParamsDict);
                    ho_PANEL_WHOLE_REGION.Dispose();
                    HOperatorSet.GenRegionContourXld(ho_PANEL_WHOLE_Xld, out ho_PANEL_WHOLE_REGION,
                        "filled");
                    ho_PANEL_WHOLE_REGION_ROI.Dispose();
                    HOperatorSet.DilationRectangle1(ho_PANEL_WHOLE_REGION, out ho_PANEL_WHOLE_REGION_ROI,
                        25, 25);
                    ho_PANEL_WHOLE_Xld_ROI.Dispose();
                    HOperatorSet.GenContourRegionXld(ho_PANEL_WHOLE_REGION_ROI, out ho_PANEL_WHOLE_Xld_ROI,
                        "border");

                    //* * 檢測 1D、2D 條碼
                    hv_BARCODE_RESULT_Dict.Dispose(); hv_COMPARE_RESULT.Dispose();
                    ALGO.Instance.DETECT_PANEL_BARCODE(ho_ImageCroped, ho_PANEL_AA_Xld, ho_PANEL_PCB_Xld,
                        hv_ParamsDict, out hv_BARCODE_RESULT_Dict, out hv_COMPARE_RESULT);
                    //1d barcode
                    hv__1D_BARCODE_String.Dispose();
                    HOperatorSet.GetDictTuple(hv_BARCODE_RESULT_Dict, "1d_barcode_string",
                        out hv__1D_BARCODE_String);
                    //2d barcode
                    hv__2D_BARCODE_String.Dispose();
                    HOperatorSet.GetDictTuple(hv_BARCODE_RESULT_Dict, "2d_barcode_string",
                        out hv__2D_BARCODE_String);


                    //* 導正
                    ho_Image_ORTH.Dispose(); ho_PANEL_WHOLE_Xld_ROI_ORTH.Dispose(); ho_PANEL_WHOLE_Xld_ORTH.Dispose(); ho_PANEL_AA_Xld_ORTH.Dispose(); ho_PANEL_AA_FIT_XLD_ORTH.Dispose(); ho_PANEL_COF_REGION_ORTH.Dispose(); ho_PANEL_PCB_REGION_ORTH.Dispose(); hv_Hom_Mat2D_ORTH.Dispose();
                    ALGO.Instance.PANEL_OBJECT_AFFINE_TO_ORTHOGONAL(ho_ImageForDectect, ho_PANEL_WHOLE_Xld_ROI,
                        ho_PANEL_WHOLE_Xld, ho_PANEL_AA_Xld, ho_PANEL_PCB_Xld, ho_PANEL_COF_Xld,
                        out ho_Image_ORTH, out ho_PANEL_WHOLE_Xld_ROI_ORTH, out ho_PANEL_WHOLE_Xld_ORTH,
                        out ho_PANEL_AA_Xld_ORTH, out ho_PANEL_AA_FIT_XLD_ORTH, out ho_PANEL_COF_REGION_ORTH,
                        out ho_PANEL_PCB_REGION_ORTH, out hv_Hom_Mat2D_ORTH);


                    //* * 裁切 AA區 的邊線
                    hv_CUT_LENGTH.Dispose();
                    hv_CUT_LENGTH = 300.0;
                    hv_SPLIT_LINEs_Dict.Dispose();
                    ALGO.Instance.CUT_REGION_METROLGY_INIT_LINEs(ho_Image_ORTH, ho_PANEL_AA_Xld_ORTH, hv_CUT_LENGTH,
                        out hv_SPLIT_LINEs_Dict);

                    //**** PANEL AA 區檢測
                    hv_PANEL_INSP_LINEs_ALL_Dict.Dispose();
                    HOperatorSet.CreateDict(out hv_PANEL_INSP_LINEs_ALL_Dict);
                    //* 擬合 PANEL AA區 的 3 側邊緣線（皆由外往內，因為 面內 會有膜重疊不吻合的干擾線）
                    hv_PANEL_AA_MTG_RST_EDGE4_Dict.Dispose();
                    ALGO.Instance.PANEL_AA_METROLGY_EDGE4_ALL(ho_Image_ORTH, hv_ParamsDict, hv_SPLIT_LINEs_Dict,
                        out hv_PANEL_AA_MTG_RST_EDGE4_Dict);

                    //* 濾除 離群直線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_PANEL_Filter_Edge4_Dict.Dispose();
                        ALGO.Instance.PANEL_AA_OUTLIER_EDGE4_FILTER(ho_Image_ORTH, hv_PANEL_AA_MTG_RST_EDGE4_Dict,
                            5, hv_CUT_LENGTH / 3.0, out hv_PANEL_Filter_Edge4_Dict);
                    }


                    //* 連結 直線
                    hv_PANEL_Conn_Edge4_ALL_Dict.Dispose();
                    ALGO.Instance.PANEL_AA_CONN_SPLIT_EDGE4(ho_Image_ORTH, hv_ParamsDict, hv_PANEL_Filter_Edge4_Dict,
                        out hv_PANEL_Conn_Edge4_ALL_Dict);

                    //* 延伸 直線 到 交叉點
                    hv_PANEL_EXTEND_LINEs_ALL_Dcit.Dispose();
                    ALGO.Instance.PANEL_AA_EXTEND_LINEs_To_VH(ho_Image_ORTH, hv_PANEL_Conn_Edge4_ALL_Dict,
                        out hv_PANEL_EXTEND_LINEs_ALL_Dcit);

                    //* 產生 EDGE4 (讓 缺口 多一檢測範圍，讓 region 加大，避免被 膠干擾 導致缺口 region 變小)
                    hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit.Dispose();
                    ALGO.Instance.PANEL_AA_GEN_INNER_INSP_RANGE(ho_Image_ORTH, 5, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                        out hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit);

                    //* 產生 面內檢 的 檢測範圍 -EDGE5
                    //PANEL_AA_GEN_INNER_INSP_RANGE (Image_ORTH, 1, PANEL_EXTEND_LINEs_ALL_Dcit, PANEL_LINEs_EXTEND_INNER_ALL_Dcit)

                    //* 產生 左側 -參考導角 斜邊
                    hv_PANEL_CORNER_HYP_Lines.Dispose();
                    ALGO.Instance.PANEL_AA_GEN_CORNER_Ref_HYP_LINE(ho_Image_ORTH, hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit,
                        out hv_PANEL_CORNER_HYP_Lines);

                    //*** PANEL 玻璃導角區檢測
                    //* 擬合 PANEL 玻璃區 的 邊緣線1
                    hv_PANEL_GLASS_LINEs_ALL_Dcit.Dispose();
                    ALGO.Instance.PANEL_GLASS_METROLGY_EDGE1_ALL(ho_Image_ORTH, ho_PANEL_COF_REGION_ORTH,
                        hv_ParamsDict, hv_PANEL_CORNER_HYP_Lines, 5, out hv_PANEL_GLASS_LINEs_ALL_Dcit);

                    hv_PANEL_INSP_LINEs_ALL_Dict.Dispose();
                    HOperatorSet.CopyDict(hv_PANEL_GLASS_LINEs_ALL_Dcit, new HTuple(), new HTuple(),
                        out hv_PANEL_INSP_LINEs_ALL_Dict);
                    //*** 檢測 PANEL AA區 缺口
                    hv_PANEL_AA_VH_CHIPPING_Dict.Dispose();
                    ALGO.Instance.PANEL_AA_VH_CHIPPING_DETECT(ho_Image_ORTH, hv_ParamsDict, hv_PANEL_INSP_LINEs_ALL_Dict,
                        out hv_PANEL_AA_VH_CHIPPING_Dict);

                    //*** 檢測 PANEL 右側玻璃導角 缺口
                    hv_PANEL_GLASS_CHIPPING_Dict.Dispose();
                    ALGO.Instance.PANEL_GLASS_CHIPPING_DETECT(ho_Image_ORTH, hv_ParamsDict, hv_PANEL_AA_VH_CHIPPING_Dict,
                        out hv_PANEL_GLASS_CHIPPING_Dict);

                    //*** 檢測 PANEL 左側導角-斜邊 缺口
                    hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict.Dispose();
                    ALGO.Instance.PANEL_AA_CORNER_HYP_DETECT(ho_Image_ORTH, hv_ParamsDict, hv_PANEL_GLASS_CHIPPING_Dict,
                        out hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict);

                    //*** 過濾 假缺口 和 不納入檢測的 PANEL邊
                    hv_PANEL_CHIPPING_FILER_Dict.Dispose();
                    ALGO.Instance.PANEL_CHIPPING_FILTER(ho_Image_ORTH, hv_ParamsDict, hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict,
                        out hv_PANEL_CHIPPING_FILER_Dict);

                    //*** 優化 缺口形狀
                    hv_PANEL_CHIPPING_SHAPE_TRANS_Dict.Dispose();
                    ALGO.Instance.PANEL_CHIPPING_SHAPE_TRANS(ho_Image_ORTH, hv_ParamsDict, hv_PANEL_CHIPPING_FILER_Dict,
                        out hv_PANEL_CHIPPING_SHAPE_TRANS_Dict);

                    //*** 仿射轉換回原角度
                    //加入 AA、COF、PCB 區域
                    HOperatorSet.SetDictObject(ho_PANEL_WHOLE_Xld_ROI_ORTH, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                        "panel_whole_xld_roi");
                    HOperatorSet.SetDictObject(ho_PANEL_WHOLE_Xld_ORTH, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                        "panel_whole_xld");
                    HOperatorSet.SetDictObject(ho_PANEL_AA_Xld_ORTH, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                        "panel_aa_xld");
                    HOperatorSet.SetDictObject(ho_PANEL_COF_REGION_ORTH, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                        "panel_cof_xld");
                    HOperatorSet.SetDictObject(ho_PANEL_PCB_REGION_ORTH, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                        "panel_pcb_xld");
                    hv_HomMat2D_Trans.Dispose();
                    HOperatorSet.HomMat2dCompose(hv_Hom_Mat2D_ORTH, hv_HomMat2D_Croped, out hv_HomMat2D_Trans);
                    hv_PANEL_LINEs_ALL_AFFINE_INVERT_Dict.Dispose(); hv_HomMat2D_Invert.Dispose();
                    ALGO.Instance.PANEL_OBJECT_AFFINE_INVERT(ho_ImageForDectect, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                        hv_HomMat2D_Trans, out hv_PANEL_LINEs_ALL_AFFINE_INVERT_Dict, out hv_HomMat2D_Invert);
                    hv_BARCODE_DETECT_INVERT_Dict.Dispose();
                    ALGO.Instance.BARCODE_OBJECT_AFFINE_INVERT(hv_BARCODE_RESULT_Dict, hv_HomMat2D_Croped,
                        out hv_BARCODE_DETECT_INVERT_Dict);

                    //*** 判斷檢測結果
                    hv_PANEL_JUDGE_CHIPPING_RESULT_Dict.Dispose(); hv_RESULT.Dispose();
                    ALGO.Instance.PANEL_JUDGE_CHIPPING_RESULT(ho_ImageForDectect, hv_ParamsDict, hv_PANEL_LINEs_ALL_AFFINE_INVERT_Dict,
                        out hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, out hv_RESULT);


                    //*** 傳送檢測結果 -PLC -top
                    result = (hv_RESULT.I.Equals(1) && hv_COMPARE_RESULT.I.Equals(1)) ? AOIResult.OK : AOIResult.NG;
                    PLC_SEND_INSP_RESULT(result, hv__1D_BARCODE_String, hv__2D_BARCODE_String);
                    //*** 傳送檢測結果 -PLC -bottom


                    //*** 顯示 檢測結果
                    ALGO.Instance.DISPLAY_CHIPPING_DETECT_RESULT(ho_Image_RotRst, 1, hv_WindowHandle, hv_ParamsDict,
                        hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, hv_BARCODE_DETECT_INVERT_Dict,
                        hv_RESULT);


                    //視窗顯示縮放用
                    HDevWindowStack.SetActive(hv_WindowHandle);
                    _imgDoDisp.Dispose();
                    HOperatorSet.CopyImage(ho_Image_RotRst, out _imgDoDisp);

                    // 顯示結果
                    BeginInvoke((Action)(() =>
                    {
                        SetStatus(EqStatus.Auto);

                        if (bcrString != null && bcrString.Length != 0)
                            tsstxtID.Text = bcrString.S.Trim();

                        if (qrString != null && qrString.Length != 0)
                            tsstxtSN.Text = qrString.S.Trim();

                    }));

                    // 檢測結果寫檔
                    if (hv__1D_BARCODE_String.Length == 0)
                        hv__1D_BARCODE_String = string.Empty;

                    WriteMeasData(hv__1D_BARCODE_String.S.Trim(), hv_RESULT.I);
                    // 產能統計
                    fPROStatic.NOW(ref lbl_Static_Date, ref dgv_Summery);
                    //fPROStatic.NearDays(Convert.ToInt32(nud_StaticDays.Value), ref tbc_StaticNear);

                }
                catch (Exception ex)
                {
                    //HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_RESULT.Dispose();
                    hv_RESULT = -1;

                    //*** 傳送檢測結果 -PLC -top
                    result = AOIResult.NG;
                    PLC_SEND_INSP_RESULT(AOIResult.NG, hv__1D_BARCODE_String, hv__2D_BARCODE_String);
                    //*** 傳送檢測結果 -PLC -bottom

                    hswin.HalconWindow.DispText("Error", "window", "top", "left", "red", new HTuple(), new HTuple());
                    
                }
                finally
                {
                    hv_T2.Dispose();
                    HOperatorSet.CountSeconds(out hv_T2);
                    hv_T.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_T = hv_T2 - hv_T1;
                    }

                    // 顯示結果
                    CounterUpdate(result);
                    Invoke((Action)(() => {
                        SetResult(result);
                        lblALGO_Time.Text = Convert.ToString((int)(hv_T.D * 1000));
                    }));


                    //*** 劃 檢測結果圖
                    //*** 注意：在 c# 中 dev_open_window 的 Mode 需改為 "buffer"
                    //輸出 客戶端 圖檔 (客戶端)
                    hv_IS_WRITE_PAINT_IMAGE.Dispose();
                    hv_IS_WRITE_PAINT_IMAGE = 1;
                    if ((int)(hv_IS_WRITE_PAINT_IMAGE) != 0)
                    {
                        //複製另一個圖供劃圖（因為在 新線程劃圖，原圖 可能己 dispose 掉）
                        ho_ImageForDrawing.Dispose();
                        HOperatorSet.CopyImage(ho_Image_RotRst, out ho_ImageForDrawing);

                        //barcode 是否存在

                        hv_is_barcode_exist.Dispose();
                        HOperatorSet.GetDictParam(hv_BARCODE_DETECT_INVERT_Dict, "key_exists",
                            "1d_barcode_string", out hv_is_barcode_exist);
                        if ((int)(new HTuple(hv_is_barcode_exist.TupleEqual(1))) != 0)
                        {
                            hv_DETECT_RESULT_Dict_2.Dispose();
                            HOperatorSet.CopyDict(hv_BARCODE_DETECT_INVERT_Dict, new HTuple(), new HTuple(),
                                out hv_DETECT_RESULT_Dict_2);
                            //再設定一次 barcode，避免在 BARCODE_DETECT_INVERT_Dict 之前己 exception
                            HOperatorSet.SetDictTuple(hv_DETECT_RESULT_Dict_2, "1d_barcode_string",
                                hv__1D_BARCODE_String);
                        }
                        else
                        {
                            //if (strlen(_1D_BARCODE_String)<=0)
                            //在讀 barcode 前己 exception
                            //create_dict (DETECT_RESULT_Dict_2)
                            //後續會自己代入 日期 當 條碼
                            HOperatorSet.SetDictTuple(hv_DETECT_RESULT_Dict_2, "1d_barcode_string",
                                hv__1D_BARCODE_String);
                            //endif
                        }


                        //量測值 是否存在
                        hv_is_value_exist.Dispose();
                        HOperatorSet.GetDictParam(hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, "key_exists",
                            "up_edge1", out hv_is_value_exist);
                        if ((int)(new HTuple(hv_is_value_exist.TupleEqual(1))) != 0)
                        {
                            hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2.Dispose();
                            HOperatorSet.CopyDict(hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, new HTuple(),
                                new HTuple(), out hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2);
                            hv__1D_BARCODE_String.Dispose();
                            HOperatorSet.GetDictTuple(hv_DETECT_RESULT_Dict_2, "1d_barcode_string",
                                out hv__1D_BARCODE_String);
                        }
                        else
                        {
                            //在之前己 exception
                            hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2.Dispose();
                            HOperatorSet.CreateDict(out hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2);
                        }

                        hv_WriteImgDict.Dispose();
                        HOperatorSet.GetDictTuple(hv_ParamsDict, "WriteImgDict", out hv_WriteImgDict);
                        hv_draw_image_directory.Dispose();
                        HOperatorSet.GetDictTuple(hv_WriteImgDict, "draw_image_directory", out hv_draw_image_directory);
                        hv_draw_image_format.Dispose();
                        HOperatorSet.GetDictTuple(hv_WriteImgDict, "draw_image_format", out hv_draw_image_format);

                        //-新線程 -top
                        devThread = new HDevThread(context,
                          (HDevThread.ProcCallback)delegate (HDevThread devThreadCB)
                          {
                              try
                              {
                    // Input parameters
                    HObject cbho_ImageForDrawing = devThreadCB.GetInputIconicParamObject(0);
                                  HTuple cbhv_Scale = devThreadCB.GetInputCtrlParamTuple(1);
                                  HTuple cbhv_Draw_Line_Width = devThreadCB.GetInputCtrlParamTuple(2);
                                  HTuple cbhv_Directory = devThreadCB.GetInputCtrlParamTuple(3);
                                  HTuple cbhv_Format = devThreadCB.GetInputCtrlParamTuple(4);
                                  HTuple cbhv_ParamsDict = devThreadCB.GetInputCtrlParamTuple(5);
                                  HTuple cbhv_PANEL_JUDGE_CHIPPING_RESULT_Dict = devThreadCB.GetInputCtrlParamTuple(6);
                                  HTuple cbhv_BARCODE_RESULT_Dict = devThreadCB.GetInputCtrlParamTuple(7);
                                  HTuple cbhv_RESULT = devThreadCB.GetInputCtrlParamTuple(8);

                    // Output parameters
                    HObject cbho_Image_DRAW;

                                  // Call WRITE_IMAGE_PAINT_RESULT
                                  ALGO.Instance.WRITE_IMAGE_PAINT_RESULT(cbho_ImageForDrawing, out cbho_Image_DRAW,
                                  cbhv_Scale, cbhv_Draw_Line_Width, cbhv_Directory, cbhv_Format,
                                  cbhv_ParamsDict, cbhv_PANEL_JUDGE_CHIPPING_RESULT_Dict,
                                  cbhv_BARCODE_RESULT_Dict, cbhv_RESULT);

                    // Store output parameters in thread object
                    devThreadCB.StoreOutputIconicParamObject(0, cbho_Image_DRAW);

                    // Reduce reference counter of thread object
                    devThreadCB.Exit();
                                  devThreadCB.Dispose();

                              }
                              catch (HalconException exc)
                              {
                    // No exceptions may be raised from stub in parallel case,
                    // so we need to store this information prior to cleanup
                    bool is_direct_call = devThreadCB.IsDirectCall();
                    // Attempt to clean up in error case, too
                    devThreadCB.Exit();
                                  devThreadCB.Dispose();
                    // Propagate exception if called directly
                    if (is_direct_call)
                                      throw exc;
                              }
                          }, 9, 1);
                        // Set thread procedure call arguments 
                        devThread.SetInputIconicParamObject(0, ho_ImageForDrawing);
                        devThread.SetInputCtrlParamTuple(1, 0.5);
                        devThread.SetInputCtrlParamTuple(2, 1);
                        devThread.SetInputCtrlParamTuple(3, hv_draw_image_directory);
                        devThread.SetInputCtrlParamTuple(4, hv_draw_image_format);
                        devThread.SetInputCtrlParamTuple(5, hv_ParamsDict);
                        devThread.SetInputCtrlParamTuple(6, hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2);
                        devThread.SetInputCtrlParamTuple(7, hv_DETECT_RESULT_Dict_2);
                        devThread.SetInputCtrlParamTuple(8, hv_RESULT);
                        devThread.BindOutputIconicParamObject(0, false, ho_Image_DRAW);

                        // Start proc line in thread
                        devThread.ParStart(out hv_WRITE_PAINT_IMG_Thread);

                        //-新線程 -bottom
                        //par_join (WRITE_PAINT_IMG_Thread)
                    }

                    //輸出 輝視 圖檔
                    hv_WriteImgDict.Dispose();
                    HOperatorSet.GetDictTuple(hv_ParamsDict, "WriteImgDict", out hv_WriteImgDict);
                    hv_ori_image_is_ok_write.Dispose();
                    HOperatorSet.GetDictTuple(hv_WriteImgDict, "ori_image_is_ok_write", out hv_ori_image_is_ok_write);
                    hv_ori_image_is_ng_write.Dispose();
                    HOperatorSet.GetDictTuple(hv_WriteImgDict, "ori_image_is_ng_write", out hv_ori_image_is_ng_write);
                    hv_IS_WRITE_ORI_IMAGE.Dispose();
                    hv_IS_WRITE_ORI_IMAGE = 1;
                    if ((int)(hv_ori_image_is_ok_write.TupleOr(hv_ori_image_is_ng_write)) != 0)
                    {
                        hv_IS_WRITE_ORI_IMAGE.Dispose();
                        hv_IS_WRITE_ORI_IMAGE = 1;
                    }
                    //IS_WRITE_ORI_OK_IMAGE := ori_image_is_ok_write
                    //IS_WRITE_ORI_NG_IMAGE := ori_image_is_ng_write
                    if ((int)(hv_IS_WRITE_ORI_IMAGE) != 0)
                    {
                        ho_ImageForWrite.Dispose();
                        HOperatorSet.CopyImage(ho_Image_RotRst, out ho_ImageForWrite);

                        hv_WriteImgDict.Dispose();
                        HOperatorSet.GetDictTuple(hv_ParamsDict, "WriteImgDict", out hv_WriteImgDict);
                        hv_ori_image_directory.Dispose();
                        HOperatorSet.GetDictTuple(hv_WriteImgDict, "ori_image_directory", out hv_ori_image_directory);
                        hv_ori_image_format.Dispose();
                        HOperatorSet.GetDictTuple(hv_WriteImgDict, "ori_image_format", out hv_ori_image_format);

                        //-新線程 -top
                        devThread = new HDevThread(context,
                          (HDevThread.ProcCallback)delegate (HDevThread devThreadCB)
                          {
                              try
                              {
                    // Input parameters
                    HObject cbho_Image = devThreadCB.GetInputIconicParamObject(0);
                                  HTuple cbhv_RESULT = devThreadCB.GetInputCtrlParamTuple(1);
                                  HTuple cbhv_Directory = devThreadCB.GetInputCtrlParamTuple(2);
                                  HTuple cbhv__1D_Barcode_String = devThreadCB.GetInputCtrlParamTuple(3);
                                  HTuple cbhv_Format = devThreadCB.GetInputCtrlParamTuple(4);
                                  HTuple cbhv_IsClearImage = devThreadCB.GetInputCtrlParamTuple(5);

                    // Call WRITE_IMAGE
                    ALGO.Instance.WRITE_IMAGE(cbho_Image, cbhv_RESULT, cbhv_Directory, cbhv__1D_Barcode_String,
                                  cbhv_Format, cbhv_IsClearImage);

                    // Reduce reference counter of thread object
                    devThreadCB.Exit();
                                  devThreadCB.Dispose();

                              }
                              catch (HalconException exc)
                              {
                    // No exceptions may be raised from stub in parallel case,
                    // so we need to store this information prior to cleanup
                    bool is_direct_call = devThreadCB.IsDirectCall();
                    // Attempt to clean up in error case, too
                    devThreadCB.Exit();
                                  devThreadCB.Dispose();
                    // Propagate exception if called directly
                    if (is_direct_call)
                                      throw exc;
                              }
                          }, 6, 0);
                        // Set thread procedure call arguments 
                        devThread.SetInputIconicParamObject(0, ho_ImageForWrite);
                        devThread.SetInputCtrlParamTuple(1, hv_RESULT);
                        devThread.SetInputCtrlParamTuple(2, hv_ori_image_directory);
                        devThread.SetInputCtrlParamTuple(3, hv__1D_BARCODE_String);
                        devThread.SetInputCtrlParamTuple(4, hv_ori_image_format);
                        devThread.SetInputCtrlParamTuple(5, 1);

                        // Start proc line in thread
                        devThread.ParStart(out hv_WRITE_ORI_IMG_Thread);

                        //-新線程 -bottom
                        //par_join (WRITE_ORI_IMG_Thread)
                    }



                    ho_Image.Dispose();
                    ho_Image_Mirror.Dispose();
                    ho_Image_RotRst.Dispose();
                    ho_ImageCroped.Dispose();
                    ho_ImageForDectect.Dispose();


                    hswin.SetFullImagePart();


                    //HDevThread.ParJoin(hv_WRITE_PAINT_IMG_Thread);
                    //HDevThread.ParJoin(hv_WRITE_ORI_IMG_Thread);



                    ho_Image.Dispose();
                    ho_Image_Mirror.Dispose();
                    ho_Image_RotRst.Dispose();
                    ho_ImageCroped.Dispose();
                    ho_ImageForDectect.Dispose();
                    ho_PANEL_WHOLE_Xld.Dispose();
                    ho_PANEL_AA_Xld.Dispose();
                    ho_PANEL_COF_Xld.Dispose();
                    ho_PANEL_PCB_Xld.Dispose();
                    ho_PANEL_WHOLE_REGION.Dispose();
                    ho_PANEL_WHOLE_REGION_ROI.Dispose();
                    ho_PANEL_WHOLE_Xld_ROI.Dispose();
                    ho_Image_ORTH.Dispose();
                    ho_PANEL_WHOLE_Xld_ROI_ORTH.Dispose();
                    ho_PANEL_WHOLE_Xld_ORTH.Dispose();
                    ho_PANEL_AA_Xld_ORTH.Dispose();
                    ho_PANEL_AA_FIT_XLD_ORTH.Dispose();
                    ho_PANEL_COF_REGION_ORTH.Dispose();
                    ho_PANEL_PCB_REGION_ORTH.Dispose();
                    ho_ImageForDrawing.Dispose();
                    ho_Image_DRAW.Dispose();
                    ho_ImageForWrite.Dispose();

                    hv_ImageFiles.Dispose();
                    hv_Index.Dispose();
                    hv_FileExists.Dispose();
                    hv_BaseName.Dispose();
                    hv_Extension.Dispose();
                    hv_Directory.Dispose();
                    hv_T1.Dispose();
                    hv_WindowHandle.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_BARCODE_DETECT_INVERT_Dict.Dispose();
                    hv_PANEL_JUDGE_CHIPPING_RESULT_Dict.Dispose();
                    hv__1D_BARCODE_String.Dispose();
                    hv__2D_BARCODE_String.Dispose();
                    hv_ParamsDict.Dispose();
                    hv_CLIP_R1_VALUE.Dispose();
                    hv_HomMat2D_Croped.Dispose();
                    hv_BARCODE_RESULT_Dict.Dispose();
                    hv_COMPARE_RESULT.Dispose();
                    hv_Hom_Mat2D_ORTH.Dispose();
                    hv_CUT_LENGTH.Dispose();
                    hv_SPLIT_LINEs_Dict.Dispose();
                    hv_PANEL_INSP_LINEs_ALL_Dict.Dispose();
                    hv_PANEL_AA_MTG_RST_EDGE4_Dict.Dispose();
                    hv_PANEL_Filter_Edge4_Dict.Dispose();
                    hv_PANEL_Conn_Edge4_ALL_Dict.Dispose();
                    hv_PANEL_EXTEND_LINEs_ALL_Dcit.Dispose();
                    hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit.Dispose();
                    hv_PANEL_CORNER_HYP_Lines.Dispose();
                    hv_PANEL_GLASS_LINEs_ALL_Dcit.Dispose();
                    hv_PANEL_AA_VH_CHIPPING_Dict.Dispose();
                    hv_PANEL_GLASS_CHIPPING_Dict.Dispose();
                    hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict.Dispose();
                    hv_PANEL_CHIPPING_FILER_Dict.Dispose();
                    hv_PANEL_CHIPPING_SHAPE_TRANS_Dict.Dispose();
                    hv_HomMat2D_Trans.Dispose();
                    hv_PANEL_LINEs_ALL_AFFINE_INVERT_Dict.Dispose();
                    hv_HomMat2D_Invert.Dispose();
                    hv_RESULT.Dispose();
                    hv_Exception.Dispose();
                    hv_IS_WRITE_PAINT_IMAGE.Dispose();
                    hv_is_barcode_exist.Dispose();
                    hv_DETECT_RESULT_Dict_2.Dispose();
                    hv_is_value_exist.Dispose();
                    hv_PANEL_JUDGE_CHIPPING_RESULT_Dict_2.Dispose();
                    hv_WriteImgDict.Dispose();
                    hv_draw_image_directory.Dispose();
                    hv_draw_image_format.Dispose();
                    hv_WRITE_PAINT_IMG_Thread.Dispose();
                    hv_ori_image_is_ok_write.Dispose();
                    hv_ori_image_is_ng_write.Dispose();
                    hv_IS_WRITE_ORI_IMAGE.Dispose();
                    hv_ori_image_directory.Dispose();
                    hv_ori_image_format.Dispose();
                    hv_WRITE_ORI_IMG_Thread.Dispose();
                    hv_T2.Dispose();
                    hv_T.Dispose();
                    //////////////////////////
                    //ho_Image.Dispose();
                    //ho_Image_Mirror.Dispose();
                    //ho_Image_RotRst.Dispose();
                    //ho_ImageCroped.Dispose();
                    //ho_ImageForDectect.Dispose();
                    //ho_PANEL_WHOLE_Xld.Dispose();
                    //ho_PANEL_AA_Xld.Dispose();
                    //ho_PANEL_COF_Xld.Dispose();
                    //ho_PANEL_PCB_Xld.Dispose();
                    //ho_PANEL_WHOLE_REGION.Dispose();
                    //ho_PANEL_WHOLE_REGION_ROI.Dispose();
                    //ho_PANEL_WHOLE_Xld_ROI.Dispose();
                    //ho_Image_ORTH.Dispose();
                    //ho_PANEL_WHOLE_Xld_ROI_ORTH.Dispose();
                    //ho_PANEL_WHOLE_Xld_ORTH.Dispose();
                    //ho_PANEL_AA_Xld_ORTH.Dispose();
                    //ho_PANEL_AA_FIT_XLD_ORTH.Dispose();
                    //ho_PANEL_COF_REGION_ORTH.Dispose();
                    //ho_PANEL_PCB_REGION_ORTH.Dispose();
                    //ho_ImageForDrawing.Dispose();
                    //ho_Image_DRAW.Dispose();
                    //ho_ImageForWrite.Dispose();

                    //hv_ImageFiles.Dispose();
                    //hv_Index.Dispose();
                    //hv_FileExists.Dispose();
                    //hv_BaseName.Dispose();
                    //hv_Extension.Dispose();
                    //hv_Directory.Dispose();
                    //hv_T1.Dispose();
                    //hv_WindowHandle.Dispose();
                    //hv_Width.Dispose();
                    //hv_Height.Dispose();
                    //hv_ParamsDict.Dispose();
                    //hv_CLIP_R1_VALUE.Dispose();
                    //hv_HomMat2D_Croped.Dispose();
                    //hv_BARCODE_RESULT_Dict.Dispose();
                    //hv_COMPARE_RESULT.Dispose();
                    //hv__1D_BARCODE_String.Dispose();
                    //hv__2D_BARCODE_String.Dispose();
                    //hv_Hom_Mat2D_ORTH.Dispose();
                    //hv_CUT_LENGTH.Dispose();
                    //hv_SPLIT_LINEs_Dict.Dispose();
                    //hv_PANEL_INSP_LINEs_ALL_Dict.Dispose();
                    //hv_PANEL_AA_MTG_RST_EDGE4_Dict.Dispose();
                    //hv_PANEL_Filter_Edge4_Dict.Dispose();
                    //hv_PANEL_Conn_Edge4_ALL_Dict.Dispose();
                    //hv_PANEL_EXTEND_LINEs_ALL_Dcit.Dispose();
                    //hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit.Dispose();
                    //hv_PANEL_CORNER_HYP_Lines.Dispose();
                    //hv_PANEL_GLASS_LINEs_ALL_Dcit.Dispose();
                    //hv_PANEL_AA_VH_CHIPPING_Dict.Dispose();
                    //hv_PANEL_GLASS_CHIPPING_Dict.Dispose();
                    //hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict.Dispose();
                    //hv_PANEL_CHIPPING_FILER_Dict.Dispose();
                    //hv_PANEL_CHIPPING_SHAPE_TRANS_Dict.Dispose();
                    //hv_HomMat2D_Trans.Dispose();
                    //hv_PANEL_LINEs_ALL_AFFINE_INVERT_Dict.Dispose();
                    //hv_HomMat2D_Invert.Dispose();
                    //hv_BARCODE_DETECT_INVERT_Dict.Dispose();
                    //hv_PANEL_JUDGE_CHIPPING_RESULT_Dict.Dispose();
                    //hv_RESULT.Dispose();
                    //hv_IS_WRITE_PAINT_IMAGE.Dispose();
                    //hv_DETECT_RESULT_Dict_2.Dispose();
                    //hv_WriteImgDict.Dispose();
                    //hv_draw_image_directory.Dispose();
                    //hv_draw_image_format.Dispose();
                    //hv_WRITE_PAINT_IMG_Thread.Dispose();
                    //hv_ori_image_is_ok_write.Dispose();
                    //hv_ori_image_is_ng_write.Dispose();
                    //hv_IS_WRITE_ORI_IMAGE.Dispose();
                    //hv_ori_image_directory.Dispose();
                    //hv_ori_image_format.Dispose();
                    //hv_WRITE_ORI_IMG_Thread.Dispose();
                    //hv_T2.Dispose();
                    //hv_T.Dispose();
                }

                //imgDoInsp.Dispose();


                if (GC_count++ > GC_MAX_NUM)
                {
                    GC_count = 0;
                    GC.Collect();
                }
            }
        }

        /// <summary>
        /// 亮場光機 -程式
        /// </summary>
        //private void Run()
        //{
        //    if (_imgSrc == null) return;

        //    HOperatorSet.CountSeconds(out HTuple T1);

        //    DateTime dt = DateTime.Now;

        //    lblPLC_Status.BackColor = Color.Black;

        //    // 根據實際光學配置，將影像轉向

        //    if (_imgTest != null)
        //    {
        //        if (_imgTest.IsInitialized())
        //            _imgTest.Dispose();
        //    }

        //    _imgTest = _imgSrc.Clone();

        //    // 針對檢測項目，反轉亮暗場的影像
        //    HObject imgDoInsp = new HObject();
        //    AOIResult result = AOIResult.Idle;

        //    try
        //    {

        //        if (IS_LOG_WRITE)
        //            LOG_Write("ALOG_START");

        //        int startTime = Environment.TickCount;


        //        if (chkFlipCol.Checked)
        //        {
        //            HOperatorSet.MirrorImage(_imgTest, out HObject imgTmp, "column");
        //            _imgTest.Dispose();
        //            _imgTest = imgTmp;
        //        }

        //        if (chkFlipRow.Checked)
        //        {
        //            HOperatorSet.MirrorImage(_imgTest, out HObject imgTmp, "row");
        //            _imgTest.Dispose();
        //            _imgTest = imgTmp;
        //        }

        //        if (chkImageInvert.Checked)
        //        {
        //            HOperatorSet.InvertImage(_imgTest, out imgDoInsp);
        //        }
        //        else
        //        {
        //            imgDoInsp = _imgTest.Clone();
        //        }

        //        HOperatorSet.GetImageSize(imgDoInsp, out HTuple hv_Width, out HTuple hv_Height);

        //        _hwin.ClearWindow();
        //        _hwin.DispObj(_imgTest);
        //        hswin.SetFullImagePart();


        //        double dist = ((double)nudDistance.Value / _rcp.General.PixelSize * 1000.0);
        //        double chipTHS = chkChipEnable.Checked ? ((double)nudAreaChipping.Value / _rcp.General.PixelSize * 1000.0) : 255;
        //        double baliTHS = chkBaliEnable.Checked ? ((double)nudAreaBali.Value / _rcp.General.PixelSize * 1000.0) : 255;
        //        double areaChipping = chkChipEnable.Checked ? ((double)nudAreaChipping.Value / _rcp.General.PixelSize * 1000.0) : 9e9;
        //        double heightChipping = chkChipEnable.Checked ? ((double)nudLengthChipping.Value / _rcp.General.PixelSize * 1000.0) : 9e9;
        //        double widthChipping = chkChipEnable.Checked ? ((double)nudLengthChipping.Value / _rcp.General.PixelSize * 1000.0) : 9e9;
        //        double areaBali = chkBaliEnable.Checked ? ((double)nudAreaBali.Value / _rcp.General.PixelSize * 1000.0) : 9e9;

        //        double FakeChippingHeight = chkFakeChippingPassUse.Checked ? ((double)nudFakeChippingHeight.Value / _rcp.General.PixelSize * 1000.0) : 9e9;

        //        // 找破片
        //        Algorithm.Instance.FindChipping(imgDoInsp, out HObject boundary, out HObject resultRegions, out HObject goldenPanel, out HObject ho_RegionInspect
        //                    , dist, chipTHS, baliTHS, 0, heightChipping, widthChipping, areaBali, out HTuple status);
        //        //Algorithm.Instance.FindChipping(imgDoInsp, out HObject boundary, out HObject resultRegions, out HObject goldenPanel, dist,
        //        //chipTHS, baliTHS, areaChipping, heightChipping, widthChipping, areaBali, out HTuple status);

        //        string OriCompressionFormat = Properties.Settings.Default.OriCompressionFormat;
        //        string DrawCompressionFormat = Properties.Settings.Default.DrawCompressionFormat;
        //        string mOriCompressionFormat = Properties.Settings.Default.mOriCompressionFormat;
        //        string mDrawCompressionFormat = Properties.Settings.Default.mDrawCompressionFormat;

        //        if (status != 0)
        //        {
        //            result = AOIResult.Idle;
        //            _rcp.ProStats.TotalCount = _rcp.ProStats.TotalCount - 1;
        //            CounterUpdate(result);
        //            BeginInvoke((Action)(() =>
        //            {
        //                SetResult(result);
        //            }));


        //            hswin.HalconWindow.DispText("定位失敗", "window", "top", "left", "red", new HTuple(), new HTuple());
        //            SaveImage(DateTime.Now.ToString("mmssfff"), "AlignError", _imgTest, "customer", dt, OriCompressionFormat, false);//SaveImage(DateTime.Now.ToString("mmssfff"), "AlignError", _imgSrc);
        //            SaveImage(DateTime.Now.ToString("mmssfff"), "AlignError", _imgTest, "VST", dt, mOriCompressionFormat, true);

        //            //_imgTest.Dispose();
        //            imgDoInsp.Dispose();

        //            if (chkIsComm.Checked)
        //            {
        //                // 先寫ID: D2442
        //                WriteStr(D_PLC_ID_Addr, string.Empty);
        //                // 再寫Result: D2441
        //                _mcProtoUDP.WriteWordD(D_PLC_BIN_1_Addr, 1); // 1=OK,2=NG
        //                _mcProtoUDP.WriteWordD(D_PLC_BIN_2_Addr, 1);
        //                // 最後觸發Index變更: D2440
        //                _mcProtoUDP.WriteWordD(D_PLC_STATUS_Addr, (++_hd1IDX) % 100);
        //            }

        //            return;

        //        }

        //        // 找SN
        //        Algorithm.Instance.FindIDSN(goldenPanel, _imgTest, out HObject regBCR, out HObject regQR, _bcrHandle, _qrHandle,
        //                          out bcrString, out qrString);

        //        bool CompareIDRst = true;
        //        Invoke((Action)(() =>//BeginInvoke((Action)(() =>
        //        {
        //            // BCR
        //            if (bcrString.Length != 0) tsstxtID.Text = bcrString;
        //            else tsstxtID.Clear();

        //            // QR code
        //            if (qrString.Length != 0)
        //            {
        //                tsstxtSN.Text = qrString;
        //            }
        //            else
        //            {
        //                tsstxtSN.Clear();
        //            }

        //            // Panel ID 比對
        //            if (chkIsIDCompare.Checked)
        //            {
        //                LOG_Write("PANEL_ID_START");
        //                // barcode 和 qr 長度皆不為零
        //                if (bcrString.Length != 0 && qrString.Length != 0)
        //                {
        //                    // barcode 和 qr 匹配
        //                    if (qrString.S.Contains(bcrString.S))
        //                    {
        //                        CompareIDRst = true;
        //                        tsstxtIsMatch.Text = "Match";
        //                        tsstxtIsMatch.BackColor = Color.Green;
        //                    }
        //                    else
        //                    {
        //                        CompareIDRst = false;
        //                        tsstxtIsMatch.Text = "Not Match";
        //                        tsstxtIsMatch.BackColor = Color.Red;
        //                    }
        //                }
        //                else
        //                {
        //                    CompareIDRst = false;
        //                    tsstxtIsMatch.Text = "Not Match";
        //                    tsstxtIsMatch.BackColor = Color.Red;
        //                }

        //                LOG_Write("PANEL_ID_END");
        //            }
        //            else
        //            {
        //                CompareIDRst = true;
        //                tsstxtIsMatch.Text = "No Compare ID";
        //                tsstxtIsMatch.BackColor = Color.White;
        //            }
        //        }));

        //        if (ckbIsInsideInspect.Checked)
        //        {
        //            //* 檢查 [面板AA區]上，是否有上一站的治具未取下
        //            //ho_ForeignObjectsRegion.Dispose(); hv_ForeignNumber.Dispose();
        //            Algorithm.Instance.FindForeignObjectsOnPanel(imgDoInsp, goldenPanel, ho_RegionInspect, regBCR,
        //                out HObject ho_ForeignObjectsRegion, out HTuple hv_ForeignNumber);

        //            if ((int)(new HTuple(hv_ForeignNumber.TupleGreaterEqual(1))) != 0)
        //            {
        //                {
        //                    HObject ExpTmpOutVar_0;
        //                    HOperatorSet.ConcatObj(resultRegions, ho_ForeignObjectsRegion, out ExpTmpOutVar_0
        //                        );
        //                    resultRegions.Dispose();
        //                    resultRegions = ExpTmpOutVar_0;
        //                }
        //            }
        //            ho_ForeignObjectsRegion.Dispose();
        //            hv_ForeignNumber.Dispose();
        //        }
        //        // 找導角
        //        int RectL = 200;
        //        Algorithm.Instance.GetCornerOfPanel(imgDoInsp, out HObject panelBound, out HTuple rows, out HTuple cols, out status);

        //        //HOperatorSet.GenEmptyObj(out HObject cornerAll);
        //        HOperatorSet.GenEmptyObj(out HObject corXld);
        //        HTuple CorArea = new HTuple(), CorRows = new HTuple(), CorCols = new HTuple();

        //        //檢測導角 chipping 用
        //        HTuple hv_StatusRD = new HTuple(), hv_StatusRT = new HTuple();
        //        HTuple hv_NgCorRows = new HTuple(), hv_NgCorCols = new HTuple();
        //        HObject ho_CornerRD, ho_CornerRT, ho_corRdS, ho_corRdV, ho_corRdH, ho_corRtS, ho_corRtV, ho_corRtH;

        //        HOperatorSet.GenEmptyObj(out ho_CornerRD);
        //        HOperatorSet.GenEmptyObj(out ho_CornerRT);
        //        HOperatorSet.GenEmptyObj(out ho_corRdS);
        //        HOperatorSet.GenEmptyObj(out ho_corRdV);
        //        HOperatorSet.GenEmptyObj(out ho_corRdH);
        //        HOperatorSet.GenEmptyObj(out ho_corRtS);
        //        HOperatorSet.GenEmptyObj(out ho_corRtV);
        //        HOperatorSet.GenEmptyObj(out ho_corRtH);

        //        for (int i = 0; i < 4; i++)
        //        {
        //            HOperatorSet.GenRectangle1(out HObject roi, rows[i] - RectL, cols[i] - RectL, rows[i] + RectL, cols[i] + RectL);
        //            Algorithm.Instance.DetectCorner(imgDoInsp, roi, out HObject contH, out HObject contV, out HObject contS,
        //                out HObject regCor, i, out HTuple rowC, out HTuple colC, out HTuple distHR, out HTuple distV,
        //                out HTuple distS, out HTuple area, out HTuple corStatus);

        //            //HOperatorSet.ConcatObj(cornerAll, regCor, out cornerAll);

        //            HOperatorSet.ConcatObj(corXld, contH, out corXld);
        //            HOperatorSet.ConcatObj(corXld, contV, out corXld);
        //            HOperatorSet.ConcatObj(corXld, contS, out corXld);

        //            // 搜尋 regCor 的座標
        //            //HOperatorSet.AreaCenter(regCor, out HTuple _regCorArea, out HTuple _regCorRow, out HTuple _regCorCol);
        //            CorArea = CorArea.TupleConcat(area);
        //            CorRows = CorRows.TupleConcat(rowC);
        //            CorCols = CorCols.TupleConcat(colC);

        //            double corAreaPxThr = (_rcp.Chipping.MaxCornerArea[i] / (Math.Pow(_rcp.General.PixelSize, 2) / 1e6));

        //            if (chkChipEnable.Checked)
        //            {
        //                if (area < 0 || corStatus != 0) // 定位失敗情形，建一個假點，方便後續展示定位失敗
        //                {
        //                    HOperatorSet.GenRegionPoints(out HObject regP, rows[i], cols[i]);
        //                    HOperatorSet.ConcatObj(resultRegions, regP, out resultRegions);
        //                }
        //                else if ((area.D > corAreaPxThr) && _rcp.Chipping.chkCornerChipEnable[i])//else if (area.D > ((double)nudCornerLTMax.Value / _rcp.General.PixelSize * 1000.0 ))
        //                {
        //                    hv_NgCorRows = hv_NgCorRows.TupleConcat(rowC);
        //                    hv_NgCorCols = hv_NgCorCols.TupleConcat(colC);
        //                    //HOperatorSet.ConcatObj(resultRegions, regCor, out resultRegions);
        //                }
        //            }

        //            // 檢測導角 chipping 用
        //            if (i.Equals(0))
        //            { //右上
        //                hv_StatusRT = corStatus;
        //                if (hv_StatusRT.I.Equals(0))
        //                {
        //                    HOperatorSet.CopyObj(regCor, out ho_CornerRT, 1, -1);
        //                    HOperatorSet.CopyObj(contS, out ho_corRtS, 1, -1);
        //                    HOperatorSet.CopyObj(contV, out ho_corRtV, 1, -1);
        //                    HOperatorSet.CopyObj(contH, out ho_corRtH, 1, -1);
        //                }
        //            }
        //            else if (i.Equals(3))
        //            { //右下
        //                hv_StatusRD = corStatus;
        //                if (hv_StatusRD.I.Equals(0))
        //                {
        //                    HOperatorSet.CopyObj(regCor, out ho_CornerRD, 1, -1);
        //                    HOperatorSet.CopyObj(contS, out ho_corRdS, 1, -1);
        //                    HOperatorSet.CopyObj(contV, out ho_corRdV, 1, -1);
        //                    HOperatorSet.CopyObj(contH, out ho_corRdH, 1, -1);
        //                }
        //            }
        //        }

        //        HOperatorSet.GenEmptyObj(out HObject ho_ImagePart);
        //        HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple(), hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
        //        HTuple hv_ROI_Row1 = new HTuple(), hv_ROI_Col1 = new HTuple(), hv_ROI_Row2 = new HTuple(), hv_ROI_Col2 = new HTuple();
        //        HTuple hv_ROI_Margin = new HTuple();
        //        HTuple hv_HomMat2DIdentity = new HTuple(), hv_HomMat2DTranslate = new HTuple(), hv_HomMat2DInvert = new HTuple();
        //        //hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();

        //        HOperatorSet.SmallestRectangle1(panelBound, out hv_Row1, out hv_Column1,
        //                    out hv_Row2, out hv_Column2);
        //        hv_ROI_Margin.Dispose();
        //        hv_ROI_Margin = 100;
        //        hv_ROI_Row1.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_ROI_Row1 = hv_Row1 - hv_ROI_Margin;
        //        }
        //        hv_ROI_Col1.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_ROI_Col1 = hv_Column1 - hv_ROI_Margin;
        //        }
        //        hv_ROI_Row2.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_ROI_Row2 = hv_Row2 + hv_ROI_Margin;
        //        }
        //        hv_ROI_Col2.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_ROI_Col2 = hv_Column2 + hv_ROI_Margin;
        //        }
        //        if ((int)(new HTuple(hv_ROI_Row1.TupleLess(0))) != 0)
        //        {
        //            hv_ROI_Row1.Dispose();
        //            hv_ROI_Row1 = 0;
        //        }
        //        if ((int)(new HTuple(hv_ROI_Col1.TupleLess(0))) != 0)
        //        {
        //            hv_ROI_Col1.Dispose();
        //            hv_ROI_Col1 = 0;
        //        }
        //        if ((int)(new HTuple(hv_ROI_Row2.TupleGreater(hv_Height - 1))) != 0)
        //        {
        //            hv_ROI_Row2.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_ROI_Row2 = hv_Height - 1;
        //            }
        //        }
        //        if ((int)(new HTuple(hv_ROI_Col2.TupleGreater(hv_Width - 1))) != 0)
        //        {
        //            hv_ROI_Col1.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_ROI_Col1 = hv_Width - 1;
        //            }
        //        }

        //        //ho_ROI.Dispose();
        //        //HOperatorSet.GenRectangle1(out ho_ROI, hv_ROI_Row1, hv_ROI_Col1, hv_ROI_Row2,
        //        //    hv_ROI_Col2);
        //        ho_ImagePart.Dispose();
        //        HOperatorSet.CropRectangle1(imgDoInsp, out ho_ImagePart, hv_ROI_Row1, hv_ROI_Col1,
        //            hv_ROI_Row2, hv_ROI_Col2);

        //        hv_HomMat2DIdentity.Dispose();
        //        HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_HomMat2DTranslate.Dispose();
        //            HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, -hv_ROI_Row1, -hv_ROI_Col1,
        //                out hv_HomMat2DTranslate);
        //        }
        //        hv_HomMat2DInvert.Dispose();
        //        HOperatorSet.HomMat2dInvert(hv_HomMat2DTranslate, out hv_HomMat2DInvert);

        //        if (chkCornerChipRBEnable.Checked)
        //        {
        //            if ((int)(new HTuple(hv_StatusRD.TupleEqual(0))) != 0)
        //            {
        //                HOperatorSet.AffineTransRegion(ho_CornerRD, out HObject ho_CornerRD_trans, hv_HomMat2DTranslate,
        //                    "nearest_neighbor");
        //                HOperatorSet.AffineTransContourXld(ho_corRdS, out HObject ho_corRdS_trans, hv_HomMat2DTranslate);
        //                HOperatorSet.AffineTransContourXld(ho_corRdV, out HObject ho_corRdV_trans, hv_HomMat2DTranslate);
        //                HOperatorSet.AffineTransContourXld(ho_corRdH, out HObject ho_corRdH_trans, hv_HomMat2DTranslate);

        //                Algorithm.Instance.FindCornerSideChipping(ho_ImagePart, ho_CornerRD_trans, ho_corRdS_trans,
        //                    ho_corRdV_trans, ho_corRdH_trans, out HObject ho_corChipRD_trans, "bottom",
        //                    170, 255, 4, widthChipping, heightChipping, FakeChippingHeight, out HTuple statusCorRD);
        //                //FindCornerSideChipping (Image, CornerRD, corRdS, corRdV, corRdH, corChipRD, 'bottom', 170, 255, 4, 4, 4, statusA)

        //                HOperatorSet.AffineTransRegion(ho_corChipRD_trans, out HObject ho_corChipRD, hv_HomMat2DInvert,
        //                    "nearest_neighbor");
        //                //if (statusA=0)
        //                {
        //                    HObject ExpTmpOutVar_0;
        //                    HOperatorSet.ConcatObj(resultRegions, ho_corChipRD, out ExpTmpOutVar_0);
        //                    resultRegions.Dispose();
        //                    resultRegions = ExpTmpOutVar_0;
        //                }
        //                //endif
        //                ho_CornerRD_trans.Dispose(); ho_corRdS_trans.Dispose(); ho_corRdV_trans.Dispose(); ho_corRdH_trans.Dispose(); ho_corChipRD.Dispose();

        //                //Algorithm.Instance.FindCornerSideChipping(imgDoInsp, ho_CornerRD, ho_corRdS, ho_corRdV, ho_corRdH, out HObject ho_corChipRD,
        //                //         "bottom", 170, 255, 4, 4, 4, out HTuple statusCorRD);
        //                //{

        //                //    {
        //                //        HObject ExpTmpOutVar_0;
        //                //        HOperatorSet.ConcatObj(resultRegions, ho_corChipRD, out ExpTmpOutVar_0);
        //                //        resultRegions.Dispose();
        //                //        resultRegions = ExpTmpOutVar_0;
        //                //    }
        //                //}
        //            }
        //        }

        //        if (chkCornerChipRBEnable.Checked)
        //        {
        //            if ((int)(new HTuple(hv_StatusRT.TupleEqual(0))) != 0)
        //            {
        //                HOperatorSet.AffineTransRegion(ho_CornerRT, out HObject ho_CornerRT_trans, hv_HomMat2DTranslate,
        //                    "nearest_neighbor");
        //                HOperatorSet.AffineTransContourXld(ho_corRtS, out HObject ho_corRtS_trans, hv_HomMat2DTranslate);
        //                HOperatorSet.AffineTransContourXld(ho_corRtV, out HObject ho_corRtV_trans, hv_HomMat2DTranslate);
        //                HOperatorSet.AffineTransContourXld(ho_corRtH, out HObject ho_corRtH_trans, hv_HomMat2DTranslate);

        //                Algorithm.Instance.FindCornerSideChipping(imgDoInsp, ho_CornerRT_trans, ho_corRtS_trans, ho_corRtV_trans, ho_corRtH_trans, out HObject ho_corChipRT_trans,
        //                      "top", 170, 255, 4, widthChipping, heightChipping, FakeChippingHeight, out HTuple statusCorRT);

        //                HOperatorSet.AffineTransRegion(ho_corChipRT_trans, out HObject ho_corChipRT, hv_HomMat2DInvert,
        //                    "nearest_neighbor");
        //                {

        //                    {
        //                        HObject ExpTmpOutVar_0;
        //                        HOperatorSet.ConcatObj(resultRegions, ho_corChipRT, out ExpTmpOutVar_0);
        //                        resultRegions.Dispose();
        //                        resultRegions = ExpTmpOutVar_0;
        //                    }
        //                }
        //                ho_CornerRT_trans.Dispose(); ho_corRtS_trans.Dispose(); ho_corRtV_trans.Dispose(); ho_corRtH_trans.Dispose(); ho_corChipRT.Dispose();
        //                //Algorithm.Instance.FindCornerSideChipping(imgDoInsp, ho_CornerRT, ho_corRtS, ho_corRtV, ho_corRtH, out HObject ho_corChipRT,
        //                //      "top", 170, 255, 4, 4, 4, out HTuple statusCorRT);
        //                //{

        //                //    {
        //                //        HObject ExpTmpOutVar_0;
        //                //        HOperatorSet.ConcatObj(resultRegions, ho_corChipRT, out ExpTmpOutVar_0);
        //                //        resultRegions.Dispose();
        //                //        resultRegions = ExpTmpOutVar_0;
        //                //    }
        //                //}
        //            }
        //        }

        //        ho_ImagePart.Dispose();
        //        hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
        //        hv_ROI_Row1.Dispose(); hv_ROI_Col1.Dispose(); hv_ROI_Row2.Dispose(); hv_ROI_Col2.Dispose();
        //        hv_ROI_Margin.Dispose();
        //        hv_HomMat2DIdentity.Dispose(); hv_HomMat2DTranslate.Dispose(); hv_HomMat2DInvert.Dispose();





        //        // 搜集破片 面積、長寬、座標
        //        HTuple RegArea = new HTuple(), RegRows = new HTuple(), RegCols = new HTuple()
        //        , RegWidth = new HTuple(), RegHeight = new HTuple();

        //        ////濾除掉 corner 檢測失敗點的 region 來取得面積座標值
        //        HOperatorSet.SelectShape(resultRegions, out HObject resultRegions2, "area", "and", 2, 9e9);
        //        HOperatorSet.AreaCenter(resultRegions2, out RegArea, out RegRows, out RegCols);

        //        //HOperatorSet.SmallestRectangle2(resultRegions2, out HTuple row, out HTuple column,
        //        //   out HTuple phi, out HTuple RegWidth, out HTuple RegHeight);
        //        HOperatorSet.SmallestRectangle1(resultRegions2, out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);
        //        HOperatorSet.TupleSub(column2, column1, out RegWidth);
        //        HOperatorSet.TupleSub(row2, row1, out RegHeight);
        //        HOperatorSet.TupleAbs(RegWidth, out RegWidth);
        //        HOperatorSet.TupleAbs(RegHeight, out RegHeight);




        //        _hwin.SetDraw("fill");
        //        _hwin.SetColor("green");
        //        _hwin.DispObj(boundary);
        //        _hwin.SetDraw("margin");
        //        _hwin.SetLineWidth(3);


        //        _hwin.SetColor("orange");
        //        _hwin.DispObj(corXld);
        //        //_hwin.DispObj(cornerAll);


        //        // 顯示導角面積值
        //        HOperatorSet.SetFont(_hwin, "Courier New-Bold-20");
        //        for (int i = 0; i < CorArea.Length; i++)
        //        {

        //            if (CorArea[i].D.Equals(-1)) continue;

        //            _hwin.DispText((CorArea[i].D * Math.Pow(_rcp.General.PixelSize, 2) / 1e6).ToString("0.00") + "mm²"
        //            , "image", CorRows.DArr[i] - 10, CorCols.DArr[i], "blue", new HTuple("box"), new HTuple("false"));

        //        }


        //        _hwin.SetColor("red");
        //        _hwin.DispObj(resultRegions);


        //        // 顯示 chipping 和 bali 面積值
        //        HOperatorSet.SetFont(_hwin, "Courier New-Bold-20");
        //        //HOperatorSet.SetFont(_hwin, hv_Font[0]+"-20");
        //        for (int i = 0; i < RegArea.Length; i++)
        //        {

        //            _hwin.DispText("W:" + (RegWidth[i].D * _rcp.General.PixelSize / 1e3).ToString("0.00") + "mm"
        //            + " x " + "H:" + (RegHeight[i].D * _rcp.General.PixelSize / 1e3).ToString("0.00") + "mm" + "\r\n"
        //            + "Area:" +
        //            (RegArea[i].D * Math.Pow(_rcp.General.PixelSize, 2) / 1e6).ToString("0.00") + "mm²", "image"
        //                           , RegRows[i].D - 10, RegCols[i].D + 10
        //                           , "red", new HTuple("box"), new HTuple("false"));

        //        }

        //        _hwin.DispObj(regBCR);
        //        _hwin.DispObj(regQR);

        //        // 劃 Chiipping 的 NG circle
        //        HOperatorSet.AreaCenter(resultRegions, out HTuple defectArea, out HTuple defectRow, out HTuple defectCol);
        //        if (defectArea.Length > 0)
        //        {
        //            //HOperatorSet.GenCrossContourXld(out HObject cross, defectRow, defectCol, 600, new HTuple(45).TupleRad());
        //            //_hwin.DispObj(cross);
        //            for (int i = 0; i < defectArea.Length; i++)
        //            {
        //                HOperatorSet.GenCircleContourXld(out HObject circleNg, defectRow[i], defectCol[i]
        //                , 300, 0, 6.28318, "positive", 1);
        //                _hwin.SetColor("red");
        //                _hwin.SetLineWidth(1);
        //                _hwin.DispObj(circleNg);
        //            }
        //        }

        //        // 劃 導角面積 的 NG circle
        //        for (int i = 0; i < hv_NgCorRows.Length; i++)
        //        {
        //            HOperatorSet.GenCircleContourXld(out HObject circleNg, hv_NgCorRows[i], hv_NgCorCols[i]
        //            , 300, 0, 6.28318, "positive", 1);
        //            _hwin.SetLineWidth(1);
        //            _hwin.SetLineWidth(1);
        //            _hwin.DispObj(circleNg);
        //        }


        //        // 若count obj為零則OK
        //        HOperatorSet.CountObj(resultRegions, out HTuple num);


        //        if (bcrString.Length == 0)
        //        {
        //            bcrString = DateTime.Now.ToString("HHmmss");
        //            result = AOIResult.NG;
        //        }
        //        else if (!CompareIDRst)
        //        {
        //            result = AOIResult.NG;
        //        }
        //        else
        //        {
        //            result = (num == 0 && hv_NgCorRows.Length == 0) ? AOIResult.OK : AOIResult.NG;
        //        }

        //        if (IS_LOG_WRITE)
        //            LOG_Write("ALOG_END");//Console.WriteLine("ALOG_END");

        //        HOperatorSet.CountSeconds(out HTuple T2);
        //        lblALGO_Time.Text = ((int)((T2.D - T1.D) * 1000)).ToString();


        //        // 沒有 NG
        //        if (num == 0 && hv_NgCorRows.Length == 0 && result == AOIResult.OK)
        //        {
        //            BeginInvoke((Action)(() =>
        //            {
        //                SetResult(result);
        //            }));

        //            SaveImage(bcrString, "OK", _imgTest, "customer", dt, OriCompressionFormat);

        //            if (Properties.Settings.Default.mSaveImgOK)
        //                SaveImage(bcrString, "OK", _imgTest, "VST", dt, mOriCompressionFormat);
        //        }
        //        else
        //        {
        //            BeginInvoke((Action)(() =>
        //            {
        //                SetResult(result);
        //            }));

        //            //Task.Run(() =>//BeginInvoke((Action)(() => //Task.Run(() =>
        //            //{
        //            if (IS_LOG_WRITE)
        //                LOG_Write("GenNGImage_START");//Console.WriteLine("GenNGImage_START");

        //            Algorithm.Instance.GenNGImage(_imgTest, boundary, resultRegions, corXld, out HObject imgDefect, Algorithm.drawImgScale, _rcp.General.PixelSize
        //                              , CorArea, CorRows, CorCols
        //                              , hv_NgCorRows, hv_NgCorCols
        //                              , RegArea, RegRows, RegCols
        //                              , RegWidth, RegHeight); //Algorithm.Instance.GenNGImage(_imgSrc, boundary, resultRegions, out HObject imgDefect);


        //            if (!CompareIDRst)
        //            {
        //                bcrString = DateTime.Now.ToString("yyyyMMdd_hhmmss");
        //            }

        //            SaveImage(bcrString, "NG", imgDefect, "customer", dt, DrawCompressionFormat, false);
        //            SaveImage(bcrString, "NG", imgDefect, "VST", dt, mDrawCompressionFormat, false);

        //            //SaveImage(bcrString, "NG_Ori", _imgTest, "customer", dt, OriCompressionFormat); //SaveImage(bcrString, "NG_Ori", _imgSrc);
        //            SaveImage(bcrString, "NG_Ori", _imgTest, "VST", dt, mOriCompressionFormat, true);

        //            if (IS_LOG_WRITE)
        //                LOG_Write("GenNGImage_END");//Console.WriteLine("GenNGImage_END");

        //            //});//}));

        //        }

        //        if (chkIsComm.Checked)
        //        {
        //            if (IS_LOG_WRITE)
        //                LOG_Write("PLC_START");//Console.WriteLine("PLC_START");

        //            // 先寫ID: D2442
        //            WriteStr(D_PLC_ID_Addr, bcrString);
        //            // 再寫Result: D2441
        //            _mcProtoUDP.WriteWordD(D_PLC_BIN_1_Addr, (result == AOIResult.OK) ? 1 : 2);
        //            _mcProtoUDP.WriteWordD(D_PLC_BIN_2_Addr, (result == AOIResult.OK) ? 1 : 2);
        //            // 最後觸發Index變更: D2440
        //            _mcProtoUDP.WriteWordD(D_PLC_STATUS_Addr, (++_hd1IDX) % 100);

        //            if (IS_LOG_WRITE)
        //                LOG_Write("PLC_END");//Console.WriteLine("PLC_END");

        //            lblPLC_Status.BackColor = Color.Blue;
        //        }

        //        CounterUpdate(result);


        //        Console.WriteLine(Environment.TickCount - startTime);

        //        HOperatorSet.CountSeconds(out HTuple T3);
        //        lblPROTime.Text = ((int)((T3.D - T1.D) * 1000)).ToString();

        //        T1.Dispose(); T2.Dispose(); T3.Dispose();
        //    }
        //    catch (Exception ex)
        //    {
        //        LOG_Write(ex.Message);

        //        result = AOIResult.NG;

        //        CounterUpdate(result);

        //        BeginInvoke((Action)(() =>
        //        {
        //            SetResult(result);
        //        }));

        //        hswin.HalconWindow.DispText("Error", "window", "top", "left", "red", new HTuple(), new HTuple());

        //        if (bcrString == null || bcrString.Length == 0)
        //            bcrString = string.Empty;

        //        if (chkIsComm.Checked)
        //        {
        //            LOG_Write("PLC_START_Exception");

        //            // 先寫ID: D2442
        //            WriteStr(D_PLC_ID_Addr, string.Empty);
        //            // 再寫Result: D2441
        //            _mcProtoUDP.WriteWordD(D_PLC_BIN_1_Addr, 1); // 1=OK, 2=NG
        //            _mcProtoUDP.WriteWordD(D_PLC_BIN_2_Addr, 1);
        //            // 最後觸發Index變更: D2440
        //            _mcProtoUDP.WriteWordD(D_PLC_STATUS_Addr, (++_hd1IDX) % 100);
        //            lblPLC_Status.BackColor = Color.Blue;

        //            LOG_Write("PLC_END_Exception");
        //        }

        //        try
        //        {
        //            SaveImage(bcrString.S + "_" + DateTime.Now.ToString("mmssfff"), "UNG", _imgTest, "customer", dt, Properties.Settings.Default.OriCompressionFormat);//UnknownError 
        //            SaveImage(bcrString.S + "_" + DateTime.Now.ToString("mmssfff"), "UNG", _imgTest, "VST", dt, Properties.Settings.Default.mDrawCompressionFormat);//UnknownError 
        //            LOG_Write("UNG Save Image Finished");
        //        }
        //        catch
        //        {
        //            LOG_Write("UNG Save Image Exception");
        //        }
        //    }
        //    imgDoInsp.Dispose();


        //    if (GC_count++ > GC_MAX_NUM)
        //    {
        //        GC_count = 0;
        //        GC.Collect();
        //    }
        //}


        object objLock = new object();
        public void SaveImage(string id, string type, HObject img, string user, DateTime dt, string compressionFormat = "bmp", bool isDispose = false)
        {
            //return;
            //Task.Run(() =>
            //{
            lock (objLock)
            {
                try
                {
                    if (IS_LOG_WRITE)
                        LOG_Write("SaveImage_START");//Console.WriteLine("SaveImage_START");

                    string savingFolder = string.Empty;
                    int saveMaxNum = 1000;

                    if (user.Equals("VST"))
                    {
                        if (Properties.Settings.Default.mIsSaveManuImg)
                        {
                            savingFolder = Properties.Settings.Default.mSavingFolder + "\\" + DateTime.Now.ToString("yyyyMMdd");
                            saveMaxNum = Properties.Settings.Default.mSaveImageNum;
                        }
                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        savingFolder = Properties.Settings.Default.SavingFolder + "\\" + DateTime.Now.ToString("yyyyMMdd");
                        saveMaxNum = Properties.Settings.Default.SaveImageNum;
                    }
                    //string savingFolder = Properties.Settings.Default.SavingFolder + "\\" + DateTime.Now.ToString("yyyyMMdd");

                    if (type.Equals("OK"))
                    {
                        savingFolder += "\\OK";
                    }
                    else if (type.Contains("UNG") && user.Equals("VST"))
                    {
                        savingFolder += "\\UNG";

                        if (iniData["Euresys"]["Enable"] == "false" && LoadFileName.Length > 0)
                        {
                            BeginInvoke((Action)(() =>
                    {
                        lsbExceptFiles.Items.Add(Path.GetFileName(LoadFileName));
                    }));
                        }
                    }
                    else if (type.Contains("AlignError"))//&& user.Equals("VST"))
                    {
                        savingFolder += "\\AlignError";
                        if (iniData["Euresys"]["Enable"] == "false" && LoadFileName.Length > 0)
                        {
                            BeginInvoke((Action)(() =>
                    {
                        lsbExceptFiles.Items.Add(Path.GetFileName(LoadFileName));
                    }));
                        }
                    }
                    else
                    {
                        savingFolder += "\\NG";
                    }


                    if (!Directory.Exists(savingFolder))
                        Directory.CreateDirectory(savingFolder);

                    // 確認是否超過筆數，超過就刪掉第一筆(最舊的資料)
                    //int saveMaxNum = Properties.Settings.Default.SaveImageNum;
                    string[] imgFiles = Directory.GetFiles(savingFolder);

                    int exceedNum = imgFiles.Length - saveMaxNum;
                    for (int i = 0; i <= exceedNum; i++)
                    {
                        File.Delete(imgFiles[i]);
                    }

                    //string compressionFormat = Properties.Settings.Default.CompressionFormat;
                    //DateTime now = DateTime.Now;
                    //string id = now.ToString("mmssfff");

                    string fileName = dt.ToString("yyyyMMdd_HHmmss_") + id + "_" + type;
                    //string fileName = now.ToString("yyyyMMdd_HHmmss_") + id + "_" + type;
                    //string fileName = now.ToString("yyyyMMdd_HHmm_") + id + "_" + type;
                    HOperatorSet.WriteImage(img, compressionFormat, 0, savingFolder + "\\" + fileName);


                    if (isDispose)
                    {
                        HOperatorSet.CountObj(img, out HTuple hv_count);

                        if (img.IsInitialized() || hv_count.I > 0)
                            img.Dispose();
                    }

                    if (IS_LOG_WRITE)
                        LOG_Write("SaveImage_END");//Console.WriteLine("SaveImage_END");
                }
                catch (HalconException hex)
                {
                    ;
                }
            }
            //});
        }


        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectLanguage = "en";
            ChangeLanguage(selectLanguage);

        }

        private void chineeseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectLanguage = "zh";
            ChangeLanguage(selectLanguage);
        }


        private void ChangeLanguage(string language)
        {
            if (string.IsNullOrEmpty(language))
                return;
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(language);
            switch (language)
            {
                case "en":
                    resourceManager = new ResourceManager("OneCamBasler.Language.en", System.Reflection.Assembly.GetExecutingAssembly());
                    break;
                case "zh":
                    resourceManager = new ResourceManager("OneCamBasler.Language.zh", System.Reflection.Assembly.GetExecutingAssembly());
                    break;
                default:
                    break;
            }
            this.Controls.Clear();
            InitializeComponent();
        }


        private void ChangeAuthority(Authority authority)
        {
            switch (authority)
            {
                case Authority.Operator:
                    toolStrip_AuthorityVal.Text = "Operator";
                    settingToolStripMenuItem.Enabled = false;
                    logInToolStripMenuItem.Enabled = true;

                    break;
                case Authority.Engineer:
                    toolStrip_AuthorityVal.Text = "Engineer";
                    settingToolStripMenuItem.Enabled = true;
                    logInToolStripMenuItem.Enabled = false;
                    break;
                default:
                    break;
            }
        }



        private void logInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string passWord = iniData["Authority"]["Password"];
            string checkPassword = iniData["Authority"]["Enable"];
            LogForm logForm = new LogForm();
            if (checkPassword == "true")
            {
                if (logForm.ShowDialog() != DialogResult.OK || logForm.PassWord != passWord)
                {
                    MessageBox.Show("Password is not correct,please check!");
                    return;
                }

            }
            logForm.Dispose();
            MessageBox.Show("Log in Sucessfully!");
            authority = Authority.Engineer;
            ChangeAuthority(authority);
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (authority == Authority.Engineer)
            {
                MessageBox.Show("Log out!");
                authority = Authority.Operator;
                ChangeAuthority(authority);
            }

        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SettingForm settingForm = new SettingForm())
            {
                settingForm.Password = iniData["Authority"]["Password"];
                if (settingForm.ShowDialog() == DialogResult.OK)
                {
                    iniData["Authority"]["Password"] = settingForm.Password;
                    iniParser.WriteFile(CONFIGPATH, iniData);

                }
            }
        }

        private void infomationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (InfoForm infoForm = new InfoForm())
            {
                infoForm.ShowDialog();

            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void toolStripBtn_Live_Click(object sender, EventArgs e)
        {

            _euresysGrabber.Live();

            toolStripBtn_Live.Enabled = false;
            toolStripBtn_Stop.Enabled = true;
            toolStripBtn_CamSetting.Enabled = false;
            toolStripBtn_SoftTrig.Enabled = true;

            SetStatus(EqStatus.Auto);

            //_rcp.ProStats.TotalCount = 0;//_count = 0;
            //lblCount.Text = _rcp.ProStats.TotalCount.ToString();// _count.ToString();

        }

        private void SetStatus(EqStatus status)
        {
            switch (status)
            {
                case EqStatus.Idle:
                    lblStatus.Text = "停止";
                    lblStatus.BackColor = Color.Yellow;
                    break;
                case EqStatus.Auto:
                    lblStatus.Text = "啟動";
                    lblStatus.BackColor = Color.Green;
                    break;
                case EqStatus.Detecting:
                    lblStatus.Text = "檢測中";
                    lblStatus.BackColor = Color.Blue;
                    break;
                case EqStatus.Alarm:
                    lblStatus.Text = "Alarm";
                    lblStatus.BackColor = Color.Red;
                    break;
            }
        }

        private void SetResult(AOIResult result)
        {
            switch (result)
            {
                case AOIResult.Idle:
                    lblResult.Text = "";
                    lblResult.BackColor = SystemColors.Control;
                    break;
                case AOIResult.OK:
                    lblResult.Text = "OK";
                    lblResult.BackColor = Color.Green;
                    break;
                case AOIResult.NG:
                    lblResult.Text = "NG";
                    lblResult.BackColor = Color.Red;
                    break;
            }
        }

        private void toolStripBtn_Stop_Click(object sender, EventArgs e)
        {

            _euresysGrabber.Stop();
            toolStripBtn_Live.Enabled = true;
            toolStripBtn_Stop.Enabled = true;
            toolStripBtn_CamSetting.Enabled = true;
            toolStripBtn_SoftTrig.Enabled = true;
            SetStatus(EqStatus.Idle);

        }

        private void hSmartWindowControl1_HMouseMove(object sender, HMouseEventArgs e)
        {
            try
            {
                if (_imgDoDisp == null)
                {
                    toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
                    toolStrip_PixelValue.Text = "-";
                    return;
                }
                //HDevWindowStack.SetActive(hswin.HalconWindow);
                //_imgSrc.Dispose();

                if (!_imgDoDisp.IsInitialized()) return;

                HOperatorSet.AreaCenter(_imgDoDisp, out HTuple hv_Area, out HTuple hv_Row, out HTuple hv_Col);
                if (hv_Area.D < 1) return;

                HOperatorSet.CountObj(_imgDoDisp, out HTuple hv_Number);
                if (hv_Number.I < 1) return;

                HOperatorSet.TestEqualObj(_imgDoDisp, _EmptyObj, out HTuple isEmpty);
                if (isEmpty.Equals(1))
                {
                    toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
                    toolStrip_PixelValue.Text = "-";
                    return;
                }

                HTuple row = new HTuple();
                HTuple col = new HTuple();
                HTuple grayval = new HTuple();

                col = Math.Round(e.X);
                row = Math.Round(e.Y);

                HOperatorSet.GetImageSize(_imgDoDisp, out HTuple width, out HTuple height);
                if ((col >= width || col <= 0) || (row >= height || row <= 0))
                {
                    toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
                    toolStrip_PixelValue.Text = "-";
                    return;
                }
                HOperatorSet.GetGrayval(_imgDoDisp, row, col, out grayval);
                toolStrip_PixelPosValue.Text = string.Format("({0},{1})", col, row);
                toolStrip_PixelValue.Text = grayval.ToString();

                row.Dispose();
                col.Dispose();
                grayval.Dispose();


                //if (_imgSrc == null)
                //{
                //    toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
                //    toolStrip_PixelValue.Text = "-";
                //    return;
                //}

                ////_imgSrc.Dispose();

                //if (!_imgSrc.IsInitialized()) return;

                //HOperatorSet.AreaCenter(_imgSrc, out HTuple hv_Area, out HTuple hv_Row, out HTuple hv_Col);
                //if (hv_Area.D < 1) return;

                //HOperatorSet.CountObj(_imgSrc, out HTuple hv_Number);
                //if (hv_Number.I < 1) return;

                //HOperatorSet.TestEqualObj(_imgSrc, _EmptyObj, out HTuple isEmpty);
                //if (isEmpty.Equals(1))
                //{
                //    toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
                //    toolStrip_PixelValue.Text = "-";
                //    return;
                //}

                //HTuple row = new HTuple();
                //HTuple col = new HTuple();
                //HTuple grayval = new HTuple();

                //col = Math.Round(e.X);
                //row = Math.Round(e.Y);

                //HOperatorSet.GetImageSize(_imgSrc, out HTuple width, out HTuple height);
                //if ((col >= width || col <= 0) || (row >= height || row <= 0))
                //{
                //    toolStrip_PixelPosValue.Text = string.Format("({0},{1})", "-", "-");
                //    toolStrip_PixelValue.Text = "-";
                //    return;
                //}
                //HOperatorSet.GetGrayval(_imgSrc, row, col, out grayval);
                //toolStrip_PixelPosValue.Text = string.Format("({0},{1})", col, row);
                //toolStrip_PixelValue.Text = grayval.ToString();

                //row.Dispose();
                //col.Dispose();
                //grayval.Dispose();
            }
            catch (HalconException hex)
            {

            }
        }

        private void toolStripBtn_CamSetting_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog of = new OpenFileDialog())
            {
                of.Filter = "Camera feature(*.mfs)|*.mfs";
                if (of.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 

                        MessageBox.Show("Load Camera Setting");
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }

                }
            }
        }

        private void toolStripBtn_SoftTrig_Click(object sender, EventArgs e)
        {
            try
            {
                _euresysGrabber.SoftTrig();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        HObject img;
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                LoadFileName = ofd.FileName;
                try
                {
                    HOperatorSet.ReadImage(out img, ofd.FileName);
                    ImageRecieved(img);
                }
                catch
                {
                    HOperatorSet.CountObj(img, out HTuple Number);
                }

                //timer1.Enabled = true;
            }
        }

        private void btnInspectOnce_Click(object sender, EventArgs e)
        {
            Run2();
            //Run();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        //private int _count = 0;
        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult msg = MessageBox.Show("確定要清除計數 ?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (msg == DialogResult.No) return;

            _rcp.ProStats.TotalCount = 0;
            _rcp.ProStats.OKCount = 0;
            _rcp.ProStats.NGCount = 0;
            //_count = 0;

            lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();//_count.ToString();
            lblYield.Text = ((double)_rcp.ProStats.OKCount / (double)_rcp.ProStats.TotalCount).ToString("0.00") + "%";

            _rcp.Save(_rcpFolder + cmbRecipe.Text.Trim() + ".json");
        }

        private void chkBaliEnable_CheckedChanged(object sender, EventArgs e)
        {
            nudAreaBali.Enabled = chkBaliEnable.Checked;
        }

        private void chkChipEnable_CheckedChanged(object sender, EventArgs e)
        {
            nudAreaChipping.Enabled = chkChipEnable.Checked;
            nudCornerLTMax.Enabled = chkChipEnable.Checked;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {


        }

        private void Communicate()
        {
            // 測localhost
            try
            {
                _mcProtoUDP.LocalIp = txtPCIP.Text;
                _mcProtoUDP.LocalPort = Convert.ToInt32(txtPort.Text);

                _mcProtoUDP.PlcIp = txtPLCIP.Text;
                _mcProtoUDP.PlcPort = Convert.ToInt32(txtPort.Text); ;

                _mcProtoUDP.PlcDataType = enumPlcDataType.Binary;

                _mcProtoUDP.Connect();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnConnect_Click(object sender, EventArgs e)
        {
            Communicate();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            if (!CheckCanComm(false)) return;

            int DeviceNumber = Convert.ToInt32(txtDevice.Text.Trim());
            if (chkString.Checked)
            {
                ReadStr(DeviceNumber, out string msg);
                txtData.Text = msg;
            }
            else
            {
                string Data = _mcProtoUDP.ReadWordD(DeviceNumber);
                txtData.Text = Data;
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            if (!CheckCanComm(true)) return;
            int DeviceNumber = Convert.ToInt32(txtDevice.Text.Trim());

            if (chkString.Checked)
            {
                WriteStr(DeviceNumber, txtData.Text);
            }
            else
            {
                int Data = Convert.ToInt32(txtData.Text.Trim());
                _mcProtoUDP.WriteWordD(DeviceNumber, Data);
            }
        }


        private void ReadStr(int deviceNum, out string str)
        {
            short[] dataArr = new short[8];
            for (int i = 0; i < dataArr.Length; i++)
            {
                dataArr[i] = Convert.ToInt16(_mcProtoUDP.ReadWordD(deviceNum + i));
            }
            str = Int16ToStr(dataArr);
        }

        public void WriteStr(int deviceNum, string str)
        {
            short[] dataArr = StrToInt16(str);
            for (int i = 0; i < dataArr.Length; i++)
            {
                _mcProtoUDP.WriteWordD(deviceNum + i, dataArr[i]);
            }
        }

        private bool CheckCanComm(bool isWrite)
        {
            if (txtDevice.Text == "") return false;
            if (!int.TryParse(txtDevice.Text, out int tmp))
            {
                MessageBox.Show("D值輸入錯誤");
                return false;
            }
            if (isWrite && !chkString.Checked && !int.TryParse(txtData.Text, out int zzzz))
            {
                MessageBox.Show("不可在一般模式送出字串");
                return false;
            }
            return true;
        }

        private string Int16ToStr(short[] data)
        {
            if (data == null)
            {
                return "";
            }
            int num = data.Length;
            string dst = "";
            //if (mPLCControlX64.GetDeviceData(deviceList, out dataList) < 0)
            //    ErrorEvent?.Invoke(eError.PLCReadParamError.ToString() + "(" + ((int)eError.PLCReadParamError).ToString() + ")");
            for (int i = 0; i < num; i++)
            {
                int D1 = data[i] % 256;
                int D2 = data[i] / 256;

                try
                {
                    if (D1 != 0)
                    {
                        dst = dst + Convert.ToChar(D1);
                    }
                    if (D2 != 0)
                    {
                        dst = dst + Convert.ToChar(D2);
                    }
                }
                catch (Exception ex)
                {

                }

            }

            return dst;
        }
        private short[] StrToInt16(string data)
        {
            int strNum = data.Length;
            short[] int16Out = new short[Convert.ToInt16(Math.Ceiling((double)strNum / 2))];
            char[] charArray = data.ToCharArray();
            for (int i = 0; i < strNum; i++)
            {
                if (i % 2 == 0)
                    int16Out[i / 2] += Convert.ToInt16(charArray[i]);
                else
                    int16Out[i / 2] += Convert.ToInt16(Convert.ToInt16(charArray[i]) * 256);


            }
            return int16Out;
        }

        Object OBjlock;
        string LOG_Dir = @"..\Log";
        public void LOG_Write(string log)
        {
            return;
            lock (OBjlock)
            {
                //if (!p.EngPar.ConstJudgeResult.Equals(enumConstJudgeBin.PASS)) return;

                FileStream fs = null;
                StreamWriter sw = null;

                try
                {
                    StringBuilder sbFileName = new StringBuilder();
                    sbFileName.Clear();

                    DateTime dt = DateTime.Now;

                    string Year = dt.Year.ToString("0000");
                    string Month = dt.Month.ToString("00");
                    string Day = dt.Day.ToString("00");
                    string Hour = dt.Hour.ToString("00");
                    string Min = dt.Minute.ToString("00");
                    string Sec = dt.Second.ToString("00");
                    string Millisecond = dt.Millisecond.ToString("00");

                    // 資料夾
                    sbFileName.Append(LOG_Dir);
                    sbFileName.Append('\\');
                    sbFileName.Append(Year);
                    sbFileName.Append('\\');
                    sbFileName.Append(Month);

                    if (!Directory.Exists(sbFileName.ToString()))
                        Directory.CreateDirectory(sbFileName.ToString());

                    // 檔案
                    sbFileName.Append('\\');
                    sbFileName.Append(Year);
                    sbFileName.Append('_');
                    sbFileName.Append(Month);
                    sbFileName.Append('_');
                    sbFileName.Append(Day);
                    sbFileName.Append(".csv");


                    // 寫標題
                    if (!File.Exists(sbFileName.ToString()))
                    {
                        fs = new FileStream(sbFileName.ToString(), FileMode.OpenOrCreate);
                        sw = new StreamWriter(fs);

                        StringBuilder sbTitle = new StringBuilder();
                        sbTitle.Clear();

                        sbTitle.Append("LOG");
                        sbTitle.Append(",");
                        sbTitle.Append("DATE TIME");

                        sbTitle.Append("\r\n");

                        sw.Write(sbTitle.ToString());

                        sbTitle.Clear();
                        sbTitle = null;
                    }
                    else
                    {
                        fs = new FileStream(sbFileName.ToString(), System.IO.FileMode.Append);
                        sw = new StreamWriter(fs);
                    }

                    StringBuilder sbData = new StringBuilder();
                    sbData.Clear();

                    // 檢測結果
                    sbData.Append(log); //"SERIAL NUMBER"
                    sbData.Append(",");
                    sbData.Append(Year + "/" + Month + "/" + Day + " " + Hour + ":" + Min + ":" + Sec + ":" + Millisecond); //"DATE TIME"

                    sbData.Append("\r\n");
                    sw.Write(sbData.ToString());

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    sw.Flush();
                    sw.Close();
                    fs.Close();
                }
            }
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            string camParam = Microsoft.VisualBasic.Interaction.InputBox("請輸入Recipe名稱: ", "");
            if (camParam == "") return;


            _rcp.IDCompare.Checked = chkIsIDCompare.Checked;
            _rcp.Chipping.Enable = chkChipEnable.Checked;
            _rcp.Chipping.DefectArea = (double)nudAreaChipping.Value;
            _rcp.Chipping.DefectLength = (double)nudLengthChipping.Value;
            _rcp.InsideInspect.Checked = ckbIsInsideInspect.Checked;

            _rcp.Chipping.chkCornerChipEnable[0] = chkCornerChipRTEnable.Checked;
            _rcp.Chipping.chkCornerChipEnable[1] = chkCornerChipLTEnable.Checked;
            _rcp.Chipping.chkCornerChipEnable[2] = chkCornerChipLBEnable.Checked;
            _rcp.Chipping.chkCornerChipEnable[3] = chkCornerChipRBEnable.Checked;

            _rcp.Chipping.MaxCornerArea[0] = (double)nudCornerRTMax.Value;
            _rcp.Chipping.MaxCornerArea[1] = (double)nudCornerLTMax.Value;
            _rcp.Chipping.MaxCornerArea[2] = (double)nudCornerLBMax.Value;
            _rcp.Chipping.MaxCornerArea[3] = (double)nudCornerRBMax.Value;

            _rcp.Chipping.FakeChippingCheckUse = chkFakeChippingPassUse.Checked;
            _rcp.Chipping.FakeHeight = (double)nudFakeChippingHeight.Value;


            _rcp.Bali.Enable = chkBaliEnable.Checked;
            _rcp.Bali.DefectArea = (double)nudAreaBali.Value;

            _rcp.General.IsLightBackground = chkImageInvert.Checked;
            _rcp.General.PixelSize = (double)nudPixelSize.Value;
            _rcp.General.EdgeInspRange = (double)nudDistance.Value;
            _rcp.General.IsFlipColumn = chkFlipCol.Checked;
            _rcp.General.IsFlipRow = chkFlipRow.Checked;
            _rcp.General.IsCommunicate = chkIsComm.Checked;

            //暗場 新參數-top
            _rcp.Chipping2.Chipping_Width = Convert.ToDouble(nud_Chipping_Width.Value);
            _rcp.Chipping2.Chipping_Height = Convert.ToDouble(nud_Chipping_Height.Value);

            _rcp.Chipping2.IsDetect_AA_UP = (ckb_IsDetect_AA_UP.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_AA_BOTTOM = (ckb_IsDetect_AA_BOTTOM.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_AA_LEFT = (ckb_IsDetect_AA_LEFT.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_AA_UL_HYP = (ckb_IsDetect_AA_UL_HYP.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_AA_BL_HYP = (ckb_IsDetect_AA_BL_HYP.Checked) ? 1 : 0;

            _rcp.Chipping2.IsDetect_GLASS_UR_HOR = (ckb_IsDetect_GLASS_UR_HOR.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_GLASS_UR_HYP = (ckb_IsDetect_GLASS_UR_HYP.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_GLASS_UR_VER = (ckb_IsDetect_GLASS_UR_VER.Checked) ? 1 : 0;

            _rcp.Chipping2.IsDetect_GLASS_BR_HOR = (ckb_IsDetect_GLASS_BR_HOR.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_GLASS_BR_HYP = (ckb_IsDetect_GLASS_BR_HYP.Checked) ? 1 : 0;
            _rcp.Chipping2.IsDetect_GLASS_BR_VER = (ckb_IsDetect_GLASS_BR_VER.Checked) ? 1 : 0;
            //暗場 新參數-bottom

            _rcp.Save(_rcpFolder + camParam + ".json");
            cmbRecipe.Text = camParam;


            //儲存最後使用的 Recipe Index
            if (cmbRecipe.SelectedIndex < 0) return;

            Properties.Settings.Default.RecipeIndexLast = cmbRecipe.SelectedIndex;
            Properties.Settings.Default.Save();
        }

        private void cmbRecipe_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(_rcpFolder)) Directory.CreateDirectory(_rcpFolder);
            string[] rcpList = Directory.GetFiles(_rcpFolder);
            cmbRecipe.Items.Clear();
            for (int i = 0; i < rcpList.Length; i++)
            {
                string rcpName = Path.GetFileNameWithoutExtension(rcpList[i]);
                cmbRecipe.Items.Add(rcpName);
            }
        }

        private void cmbRecipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            string rcpName = (string)cmbRecipe.SelectedItem;
            _rcp = Recipe.Load(_rcpFolder + rcpName + ".json");
            UpdateUI();

            //儲存最後使用的 Recipe Index
            if (cmbRecipe.SelectedIndex < 0) return;

            Properties.Settings.Default.RecipeIndexLast = cmbRecipe.SelectedIndex;
            Properties.Settings.Default.Save();
        }


        private void UpdateUI()
        {
            if (_rcp.ProStats.TotalCount > 0)
            {
                lblCount.Text = _rcp.ProStats.OKCount.ToString() + " / " + _rcp.ProStats.TotalCount.ToString();
                lblYield.Text = (((double)_rcp.ProStats.OKCount / (double)_rcp.ProStats.TotalCount) * 100.0).ToString("0.00") + "%";
            }
            chkIsIDCompare.Checked = _rcp.IDCompare.Checked;

            chkChipEnable.Checked = _rcp.Chipping.Enable;
            nudAreaChipping.Value = (decimal)_rcp.Chipping.DefectArea;
            nudLengthChipping.Value = (decimal)_rcp.Chipping.DefectLength;
            ckbIsInsideInspect.Checked = _rcp.InsideInspect.Checked;

            chkCornerChipRTEnable.Checked = _rcp.Chipping.chkCornerChipEnable[0];
            chkCornerChipLTEnable.Checked = _rcp.Chipping.chkCornerChipEnable[1];
            chkCornerChipLBEnable.Checked = _rcp.Chipping.chkCornerChipEnable[2];
            chkCornerChipRBEnable.Checked = _rcp.Chipping.chkCornerChipEnable[3];

            nudCornerRTMax.Value = (decimal)_rcp.Chipping.MaxCornerArea[0];
            nudCornerLTMax.Value = (decimal)_rcp.Chipping.MaxCornerArea[1];
            nudCornerLBMax.Value = (decimal)_rcp.Chipping.MaxCornerArea[2];
            nudCornerRBMax.Value = (decimal)_rcp.Chipping.MaxCornerArea[3];

            chkFakeChippingPassUse.Checked = _rcp.Chipping.FakeChippingCheckUse;
            nudFakeChippingHeight.Value = (decimal)_rcp.Chipping.FakeHeight;

            chkBaliEnable.Checked = _rcp.Bali.Enable;
            nudAreaBali.Value = (decimal)_rcp.Bali.DefectArea;

            chkImageInvert.Checked = _rcp.General.IsLightBackground;
            nudPixelSize.Value = (decimal)_rcp.General.PixelSize;
            nudDistance.Value = (decimal)_rcp.General.EdgeInspRange;
            chkFlipCol.Checked = _rcp.General.IsFlipColumn;
            chkFlipRow.Checked = _rcp.General.IsFlipRow;
            chkIsComm.Checked = _rcp.General.IsCommunicate;

            //暗場 新參數-top
            nud_Chipping_Width.Value = Convert.ToDecimal(_rcp.Chipping2.Chipping_Width);
            nud_Chipping_Height.Value = Convert.ToDecimal(_rcp.Chipping2.Chipping_Height);

            ckb_IsDetect_AA_UP.Checked = (_rcp.Chipping2.IsDetect_AA_UP == 1) ? true : false;
            ckb_IsDetect_AA_BOTTOM.Checked = (_rcp.Chipping2.IsDetect_AA_BOTTOM == 1) ? true : false;
            ckb_IsDetect_AA_LEFT.Checked = (_rcp.Chipping2.IsDetect_AA_LEFT == 1) ? true : false;
            ckb_IsDetect_AA_UL_HYP.Checked = (_rcp.Chipping2.IsDetect_AA_UL_HYP == 1) ? true : false;
            ckb_IsDetect_AA_BL_HYP.Checked = (_rcp.Chipping2.IsDetect_AA_BL_HYP == 1) ? true : false;

            ckb_IsDetect_GLASS_UR_HOR.Checked = (_rcp.Chipping2.IsDetect_GLASS_UR_HOR == 1) ? true : false;
            ckb_IsDetect_GLASS_UR_HYP.Checked = (_rcp.Chipping2.IsDetect_GLASS_UR_HYP == 1) ? true : false;
            ckb_IsDetect_GLASS_UR_VER.Checked = (_rcp.Chipping2.IsDetect_GLASS_UR_VER == 1) ? true : false;

            ckb_IsDetect_GLASS_BR_HOR.Checked = (_rcp.Chipping2.IsDetect_GLASS_BR_HOR == 1) ? true : false;
            ckb_IsDetect_GLASS_BR_HYP.Checked = (_rcp.Chipping2.IsDetect_GLASS_BR_HYP == 1) ? true : false;
            ckb_IsDetect_GLASS_BR_VER.Checked = (_rcp.Chipping2.IsDetect_GLASS_BR_VER == 1) ? true : false;
            //暗場 新參數-bottom
        }

        public bool AutoDelectDataDir(ClS_AUToDelDirMod autoDelMod, ClS_AutoDelDataPar autoDelPar)
        {
            //if (p.EngPar.AutoDelDataPar.Equals(C_Use.Pass)) return true;
            if (autoDelPar.Use.Equals(0)) return true;

            bool State = false;

            // 取得 圖檔 資料夾 己使用容量
            autoDelMod.CalcDirInfo(autoDelPar.DataDirRootDir.Equals(string.Empty) ? "..\\" : autoDelPar.DataDirRootDir.Trim());

            // 量測圖檔 資料夾 剩餘容量 己大於 限制的容量
            if (autoDelPar.Use && (autoDelMod.DirectorySize >= autoDelPar.DataDirSizeLmt))
            {
                // 自動刪除寫檔資料夾機制說明：
                // 1. 寫檔資料夾必需為 RootDir\年\月\日
                // 2. 代入資料夾路徑為 RootDir
                // 3. 取得 RootDir 下所有第N層的目錄路徑
                // 4. 將目錄依建立時間排序（舊=>新）
                // 5. 刪除最舊的一個目錄（單位:日）
                // 6. 重新再檢試容量，再繼續刪除最舊目錄
                //(new Thread(() =>
                //{
                    try
                    {
                        FilesMod.Delete_DirectoryByLevel(autoDelPar.DataDirRootDir, (int)autoDelPar.DeleteDirLevel);
                    }
                    catch { }

                //})).Start();

            }
            // 量測圖檔 資料夾 剩餘容量 小於 提醒的容量
            //else if (autoDelMod.DataDirMargPCt <= p.EngPar.AutoDelImgMeasDir.DataDirAlarmMarg)
            //{
            //    pgbDirStatus.ToolTipText = "圖檔資料夾空間只剩 " + autoDelMod.DataDirMargPCt.ToString("0.0") + " %";
            //}
            //// 量測圖檔 資料夾 剩餘容量仍足夠
            //else
            //{
            //    pgbDirStatus.ToolTipText = "圖檔資料夾空間還有 " + autoDelMod.DataDirMargPCt.ToString("0.0") + " %";
            //    State = true;
            //}
            //pgbDirStatus.Value = (autoDelMod.DataDirToLmtPCt > 100.0) ? 100 : (int)autoDelMod.DataDirToLmtPCt;

            return State;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (iniData["Euresys"]["Enable"] == "true")
            {
                _euresysGrabber.DoGoLow += _euresysGrabber_DoGoLow;

                //plc-new-top
                _euresysGrabber._PLC_SEND_Signal += _plc_SEND_NG_Signal;
                _euresysGrabber._Disp_GRABTime += _Disp_GRABTime;
                _euresysGrabber._LOG_GRAB_Step += _LOG_GRAB_Step;
                //pcl_new_bot
            }

            // 載入所有的 Recipe
            if (!Directory.Exists(_rcpFolder)) Directory.CreateDirectory(_rcpFolder);
            string[] rcpList = Directory.GetFiles(_rcpFolder);
            cmbRecipe.Items.Clear();
            for (int i = 0; i < rcpList.Length; i++)
            {
                string rcpName = Path.GetFileNameWithoutExtension(rcpList[i]);
                cmbRecipe.Items.Add(rcpName);
            }

            // 選擇上次使用的 Recipe
            int iRecipeIndexLast = 0;
            if (Properties.Settings.Default.RecipeIndexLast > (cmbRecipe.Items.Count - 1))
                iRecipeIndexLast = 0;
            else
                iRecipeIndexLast = Properties.Settings.Default.RecipeIndexLast;


            cmbRecipe.SelectedIndex = iRecipeIndexLast;

            //自動開始 Live -2023.2.1-top
            if (iniData["Euresys"]["Enable"] == "true"
             && iniData["Monitor"]["Enable"] == "true")
            {
                toolStripBtn_Live_Click(null, null);
            }
            //-2023.2.1-bot

            HOperatorSet.GenEmptyObj(out _imgDoDisp);
            tpRecipeSetting.Parent = null;

            // 產能統計
            fPROStatic.NOW(ref lbl_Static_Date, ref dgv_Summery);
            fPROStatic.NearDays(Convert.ToInt32(nud_StaticDays.Value), ref tbc_StaticNear);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Run2();
            //Run();
        }

        private void tsmiImageSaveSettingCustomer_Click(object sender, EventArgs e)
        {
            FormSystemSettings fss = new FormSystemSettings();
            fss.ShowDialog();
        }

        private void tsmiImageSaveSettingManu_Click(object sender, EventArgs e)
        {

        }

        string[] LoadBatchFileName;
        int loadCount, FileNum;
        private void btnLoadBatch_Click(object sender, EventArgs e)
        {
            //OpenFileDialog ofd = new OpenFileDialog();
            //ofd.Filter = "Bitmap|*.bmp";
            //if (ofd.ShowDialog() != DialogResult.OK) return;
            chkRunBatch.Checked = false;
            loadCount = 0;
            //LoadFolderPath = string.Empty;

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() != DialogResult.OK) return;

            LoadBatchFileName = Directory.GetFiles(fbd.SelectedPath, "*.bmp");
            FileNum = LoadBatchFileName.Length;

            lsbExceptFiles.Items.Clear();
        }

        private void chkRunBatch_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkRunBatch.Checked || LoadBatchFileName.Length.Equals(0))
                tmRunBatch.Enabled = false;
            else
                tmRunBatch.Enabled = true;

        }

        private void tsmiImageSaveForMakerSetting_Click(object sender, EventArgs e)
        {
            ImageSaveSettings iss = new ImageSaveSettings();
            iss.ShowDialog();
        }

        private void tsmiCountSetting_Click(object sender, EventArgs e)
        {
            FormCountSetting fcs = new FormCountSetting();
            fcs.ShowDialog();
        }

        private void tsmiImageSaveSetting_Click(object sender, EventArgs e)
        {

        }

        private void tsmiAutoDeleteDataSetting_Click(object sender, EventArgs e)
        {
            FmAutoDeleteData autoDeleteData = new FmAutoDeleteData();
            autoDeleteData.ShowDialog();
        }

        private void tmAutoDelete_Tick(object sender, EventArgs e)
        {
            tmAutoDelete.Enabled = false;
            AutoDelDataPar.Use = Properties.Settings.Default.AutoDelImgOriDir;
            AutoDelDataPar.DataDirRootDir = Properties.Settings.Default.mSavingFolder;
            AutoDelDataPar.DataDirSizeLmt = Properties.Settings.Default.ImgOriSavDiriLmt;
            AutoDelDataPar.DeleteDirLevel = Properties.Settings.Default.ImgOriDeleteDirLevel;

            (new Thread(() =>{
                try{
                    AutoDelectDataDir(AUToDelDirMod, AutoDelDataPar);
                }
                catch { }

            })).Start();

            
            tmAutoDelete.Enabled = true;
        }

        private void btnPLC_Send_NG_Signal_Click(object sender, EventArgs e)
        {
            _plc_SEND_NG_Signal();
        }

        private void btn_ProStaticSetup_Click(object sender, EventArgs e)
        {

        }

        private void btn_DetailStatic_Click(object sender, EventArgs e)
        {
            //Fm_PROStatic fPROStatic = new Fm_PROStatic();
            fPROStatic.ShowDialog();
        }

        private void btn_StaticNearDays_Click(object sender, EventArgs e)
        {
            fPROStatic.NearDays(Convert.ToInt32(nud_StaticDays.Value), ref tbc_StaticNear);
        }

        private void chkChipEnable_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        //HObject img;
        private void tmRunBatch_Tick(object sender, EventArgs e)
        {
            //tmRunBatch.Enabled = false;
            try
            {
                if (loadCount.Equals(FileNum))
                {
                    //loadCount = 0;
                    MessageBox.Show("檢測完成");
                    return;
                }

                LoadFileName = LoadBatchFileName[loadCount++];
                //lsbExceptFiles.Items.Add(LoadFileName);
                //HOperatorSet.GenEmptyObj(out HObject img);


                //try{
                HOperatorSet.ReadImage(out HObject img, LoadFileName);
                ImageRecieved(img);
                //}
                //catch(HalconException hoex){
                //    MessageBox.Show(hoex.Message);
                //}

                //img.Dispose();
                //tmRunBatch.Interval = 5000;
                tmRunBatch.Enabled = true;
            }
            catch (HOperatorException hex)
            {
                MessageBox.Show(hex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkIsComm_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
