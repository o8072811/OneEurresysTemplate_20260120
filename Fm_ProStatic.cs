using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace OneEuresysTemplate
{
    public partial class Fm_PROStatic : Form
    {
        //ClS_PUBlic p;
        DataTable DtBPar;
        DataTable fDtb;
        public Fm_PROStatic()
        {
            InitializeComponent();

            //p = clS_PUBlic;
            //DtBPar = new DataTable("DtBPar");
            //DtBPar.Columns.Add(new DataColumn("ClS_PROStaticPar", typeof(ClS_PROStaticPar)));
        }

        private void Fm_PROStatic_Load(object sender, EventArgs e)
        {
            // 預設
            DP_StartTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DP_EndTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

            LOad();
        }
        //載入參數
        public bool LOad()
        {
            nud_ShiftDayBegin_Hour.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftDayBegin_Hour);
            nud_ShiftDayBegin_Min.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftDayBegin_Min);
            nud_ShiftDayEnd_Hour.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftDayEnd_Hour);
            nud_ShiftDayEnd_Min.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftDayEnd_Min);

            nud_ShiftNightBegin_Hour.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftNightBegin_Hour);
            nud_ShiftNightBegin_Min.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftNightBegin_Min);
            nud_ShiftNightEnd_Hour.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftNightEnd_Hour);
            nud_ShiftNightEnd_Min.Value = Convert.ToDecimal(Properties.Settings.Default.ShiftNightEnd_Min);

            return true;
        }
        public void Write()
        {
            Properties.Settings.Default.ShiftDayBegin_Hour = Convert.ToInt32(nud_ShiftDayBegin_Hour.Value);
            Properties.Settings.Default.ShiftDayBegin_Min = Convert.ToInt32(nud_ShiftDayBegin_Min.Value);
            Properties.Settings.Default.ShiftDayEnd_Hour = Convert.ToInt32(nud_ShiftDayEnd_Hour.Value);
            Properties.Settings.Default.ShiftDayEnd_Min = Convert.ToInt32(nud_ShiftDayEnd_Min.Value);

            Properties.Settings.Default.ShiftNightBegin_Hour = Convert.ToInt32(nud_ShiftNightBegin_Hour.Value);
            Properties.Settings.Default.ShiftNightBegin_Min = Convert.ToInt32(nud_ShiftNightBegin_Min.Value);
            Properties.Settings.Default.ShiftNightEnd_Hour = Convert.ToInt32(nud_ShiftNightEnd_Hour.Value);
            Properties.Settings.Default.ShiftNightEnd_Min = Convert.ToInt32(nud_ShiftNightEnd_Min.Value);

            Properties.Settings.Default.Save();
            //DialogResult = DialogResult.OK;

            
            //DtBPar.Rows.Clear();
            //DataRow DROw = DtBPar.NewRow();
            //DROw[p.PROStaticPar.GetType().Name] = p.PROStaticPar;
            //DtBPar.Rows.Add(DROw);

            //String FileNameDir = Path.GetDirectoryName(fileName);
            //if (!Directory.Exists(FileNameDir))
            //    Directory.CreateDirectory(FileNameDir);

            //DtBPar.WriteXml(fileName);
        }
        public void ParLOadCtrlsVaLUE()
        {
            //p.PROStaticPar.ShiftDayBegin_Hour = Convert.ToInt32(nud_ShiftDayBegin_Hour.Value);
            //p.PROStaticPar.ShiftDayBegin_Min = Convert.ToInt32(nud_ShiftDayBegin_Min.Value);
            //p.PROStaticPar.ShiftDayEnd_Hour = Convert.ToInt32(nud_ShiftDayEnd_Hour.Value);
            //p.PROStaticPar.ShiftDayEnd_Min = Convert.ToInt32(nud_ShiftDayEnd_Min.Value);
            //p.PROStaticPar.ShiftNightBegin_Hour = Convert.ToInt32(nud_ShiftNightBegin_Hour.Value);
            //p.PROStaticPar.ShiftNightBegin_Min = Convert.ToInt32(nud_ShiftNightBegin_Min.Value);
            //p.PROStaticPar.ShiftNightEnd_Hour = Convert.ToInt32(nud_ShiftNightEnd_Hour.Value);
            //p.PROStaticPar.ShiftNightEnd_Min = Convert.ToInt32(nud_ShiftNightEnd_Min.Value);
            
            ParameterUpdate();
        }
        public void CtrlsLOadParVaLUE()
        {
            //nud_ShiftDayBegin_Hour.Value = Convert.ToDecimal(p.PROStaticPar.ShiftDayBegin_Hour);
            //nud_ShiftDayBegin_Min.Value = Convert.ToDecimal(p.PROStaticPar.ShiftDayBegin_Min);
            //nud_ShiftDayEnd_Hour.Value = Convert.ToDecimal(p.PROStaticPar.ShiftDayEnd_Hour);
            //nud_ShiftDayEnd_Min.Value = Convert.ToDecimal(p.PROStaticPar.ShiftDayEnd_Min);
            //nud_ShiftNightBegin_Hour.Value = Convert.ToDecimal(p.PROStaticPar.ShiftNightBegin_Hour);
            //nud_ShiftNightBegin_Min.Value = Convert.ToDecimal(p.PROStaticPar.ShiftNightBegin_Min);
            //nud_ShiftNightEnd_Hour.Value = Convert.ToDecimal(p.PROStaticPar.ShiftNightEnd_Hour);
            //nud_ShiftNightEnd_Min.Value = Convert.ToDecimal(p.PROStaticPar.ShiftNightEnd_Min);

            ParameterUpdate();
        }

        public void ParameterUpdate()
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }
        private delegate void _Set_RPODUCT_STATIC_DateTime(Label lbl, DateTime dt);

        public void Set_RPODUCT_STATIC_DateTime(Label lbl, DateTime dt)
        {
            if (lbl.InvokeRequired)
            {
        _Set_RPODUCT_STATIC_DateTime Dlg = new _Set_RPODUCT_STATIC_DateTime(Set_RPODUCT_STATIC_DateTime);
        lbl.Invoke(Dlg, lbl, dt);
            }
            else
            {
                // 代入日期區間
                lbl.Text = dt.Year.ToString() + "年" + dt.Month.ToString() + "月" + dt.Day.ToString() + "日";
            }
        }
        private delegate void _Set_RPODUCT_STATIC_String(Label lbl, string str);

        public void Set_RPODUCT_STATIC_String(Label lbl, string str)
        {
            if (lbl.InvokeRequired)
            {
                _Set_RPODUCT_STATIC_String Dlg = new _Set_RPODUCT_STATIC_String(Set_RPODUCT_STATIC_String);
        lbl.Invoke(Dlg, lbl, str);
            }
            else
            {
                // 代入日期區間
                lbl.Text = str;
            }
        }
        private delegate void _Set_RPODUCT_STATIC_Dgv_DataSource(DataTable dataTable, DataGridView dgv);

        public void Set_RPODUCT_STATIC_Dgv_DataSource(DataTable dataTable, DataGridView dgv)
        {
            if (dgv.InvokeRequired)
            {
                _Set_RPODUCT_STATIC_Dgv_DataSource Dlg = new _Set_RPODUCT_STATIC_Dgv_DataSource(Set_RPODUCT_STATIC_Dgv_DataSource);
        dgv.Invoke(Dlg, dataTable, dgv);
            }
            else
            {
                // 代入日期區間
                //lbl_ProDateNow.Text = dt.Year.ToString() + "年" + dt.Month.ToString() + "月" + dt.Day.ToString() + "日";

                // 代入資料
                dgv.Columns.Clear();
                dgv.AutoResizeColumns();
                dgv.AutoResizeRows();
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgv.DataSource = dataTable;
            }
        }
        private void PRO_SortTimeInv(List<DataTable> Lt_fDtb_Days, DateTime dtBegin, DateTime dtEnd, double timeInv, ref List<DataTable> Lt_fDtbINv)
        {
            // 再將 每日 的資料，按 早/晚班 來分類
            //Lt_fDtbINv = new List<DataTable>();
            //Lt_fDtbINv.Clear();
            int iDay = 0;
            foreach (DataTable DayData in Lt_fDtb_Days) // 遍歷每日的生產結果
            {
                // 取得當天日期
                DataRow dRow = DayData.Rows[0];
                DateTime _Date = (DateTime)dRow[DfDataName.DATE_TIME];

                // 依 早班 指定時間範圍，規劃 "每時" 產能資料
                Lt_fDtbINv.Add(new DataTable(_Date.ToString("yyyyMMdd")));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.TIME, typeof(string));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.TOTAL, typeof(int));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.YIELD, typeof(double));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.OK, typeof(int));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.NG, typeof(int));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.SHIFT, typeof(string));

                // 在 DataRow 中規劃出所有 早班 的 時間區間
                for (DateTime t = dtBegin; t < dtEnd; t = t.AddHours(timeInv))
                {

                    // 早班 -時間區段
                    DataRow dRowByHourInv = Lt_fDtbINv[iDay].NewRow();
                    DateTime NextInv = t.AddHours(timeInv);
                    // 當天日期 + 時間區段
                    DateTime t1 = new DateTime(_Date.Year, _Date.Month, _Date.Day, t.Hour, t.Minute, t.Second);
                    DateTime t2 = new DateTime(_Date.Year, _Date.Month, _Date.Day, NextInv.Hour, NextInv.Minute, NextInv.Second);
                    // 時間區段
                    dRowByHourInv[DfSubStaticTitle.TIME] = t.Hour.ToString("00") + ":" + t.Minute.ToString("00")
                        + "~" + NextInv.Hour.ToString("00") + ":" + NextInv.Minute.ToString("00");

                    // 取得 t1~t2 時的產能
                    string filter_t12 = DfDataName.DATE_TIME + " >=" + @"'" + t1 + @"'" + " and " + DfDataName.DATE_TIME + "<=" + @"'" + t2 + @"'";//"DateTime>=" + @"'" + DP_StartTime.Value + @"'" + " and DateTime<=" + @"'" + DP_EndTime.Value + @"'";
                    Lt_fDtb_Days[iDay].DefaultView.RowFilter = filter_t12;

                    // 計數 t1~t2 的數量
                    int iTOTAL = 0, iOK = 0, iNG = 0;
                    foreach (DataRowView drv in Lt_fDtb_Days[iDay].DefaultView)
                    {
                        string RESULT = (string)drv.Row["RESULT"];

                        if (RESULT.Equals("OK"))
                            iOK++;
                        else
                            iNG++;
                    }

                    double dYIELD = 0.0;
                    iTOTAL = iOK + iNG;
                    if (iTOTAL != 0)
                        dYIELD = ((double)iOK / (double)iTOTAL) * 100.0;

                    dRowByHourInv["TOTAL_NUM"] = iTOTAL;
                    dRowByHourInv["YIELD %"] = dYIELD;
                    dRowByHourInv["OK_NUM"] = iOK;
                    dRowByHourInv["NG_NUM"] = iNG;
                    dRowByHourInv["SHIFT"] = enumShift.DAY;

                    Lt_fDtbINv[iDay].Rows.Add(dRowByHourInv);
                }
                iDay++;
            }
        }

        /// <summary>
        /// 從 指定的日期範圍，取得所有寫檔的路徑
        /// </summary>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <param name="BaseDir"></param>
        /// <param name="LtPath"></param>
        /// <returns></returns>
        public bool GetResultDirectorFromDays(DateTime StartDate, DateTime EndDate, string BaseDir, out List<string> LtPath)
        {
            // 統計 的 日期範圍
            DateTime fdStartTime = StartDate;// DP_StartTime.Value;
            DateTime fdEndTime = EndDate;// DP_EndTime.Value;

            // 取得指定日期的資料夾路徑
            DateTime aDdDate = new DateTime(fdStartTime.Year, fdStartTime.Month, fdStartTime.Day);
            
            LtPath = new List<string>();
            LtPath.Clear();
            //List<string> ltFdDate = new List<string>();
            //ltFdDate.Clear();

            // 以 啟始 年/月/日，每次加 1 天，直到 終止 年/月/日
            while (true)
            {
                LtPath.Add(BaseDir + "\\" + aDdDate.Year + "\\" + aDdDate.Month.ToString("00")
                     + "\\" + aDdDate.Day.ToString("00"));
                //LtPath.Add(p.EngPar.ImgDrawSaveCtrl.SaveDir + "\\" + aDdDate.Year + "\\" + aDdDate.Month.ToString("00")
                //     + "\\" + aDdDate.Day.ToString("00"));

                // 以每次增加 1天，直到 終止年月日
                aDdDate = aDdDate.AddDays(1);//.AddMonths(1);
                if (aDdDate > fdEndTime) break;
            }
            return true;
        }
        /// <summary>
        /// 取得 指定時間範圍內的結果檔案中的指定資料(依時間排序)
        /// </summary>
        /// <param name="fdStartTime"></param>
        /// <param name="fdEndTime"></param>
        /// <param name="baseDir"></param>
        /// <param name="fDtb"></param>
        /// <returns></returns>
        public bool GetResutStaticDataDataTable(DateTime fdStartTime, DateTime fdEndTime, string baseDir, out List<DataTable> Lt_fDtb_Days)
        {
            // 建立 資料 columns 欄位
            // 從 RESULT 的 數量 和 結果 來取得 產能 和 良率
            DataTable fDtb = new DataTable();
            fDtb.Columns.Add(DfDataName.ID, typeof(string));
            fDtb.Columns.Add(DfDataName.DATE_TIME, typeof(DateTime));
            fDtb.Columns.Add(DfDataName.RESULT, typeof(string));
            //fDtb.Columns.Add(DfDataName.MYLAR_RESULT, typeof(string));
            //fDtb.Columns.Add(DfDataName.SCREW_RESULT, typeof(string));
            fDtb.Columns.Add("SHIFT", typeof(int));

            // 統計 的 日期範圍
            //DateTime fdStartTime = DP_StartTime.Value;
            //DateTime fdEndTime = DP_EndTime.Value;

            GetResultDirectorFromDays(fdStartTime, fdEndTime, baseDir
                , out List<string> ltFdDate);
            
            // 取得所有檔案內指定的資料
            foreach (string d in ltFdDate)
            {
                if (!Directory.Exists(d)) continue;

                foreach (string f in Directory.GetFiles(d))
                {
                    StreamReader streamReader = new StreamReader(f, Encoding.UTF8);
                    string _strline = string.Empty;
                    int _count = 0;
                    while ((_strline = streamReader.ReadLine()) != null)
                    {
                        if (_count > 0) // 略過 標題列
                        {
                            string[] StrSplit = _strline.Split(',');
                            DataRow dROW1 = fDtb.NewRow();
                            dROW1[DfDataName.ID] = StrSplit[0];
                            dROW1[DfDataName.DATE_TIME] = Convert.ToDateTime(StrSplit[1]);
                            dROW1[DfDataName.RESULT] = StrSplit[2];
                            //dROW1[DfDataName.MYLAR_RESULT] = StrSplit[3];
                            //dROW1[DfDataName.SCREW_RESULT] = StrSplit[4];
                            fDtb.Rows.Add(dROW1);
                        }
                        _count++;
                    }
                    streamReader.Close();
                }
            }

            // 時間排序
            fDtb.DefaultView.Sort = DfDataName.DATE_TIME + " Asc";
            DataTable fDtb_DateSort = fDtb.DefaultView.ToTable();

            // 編歷 所有資料 並依 日期 集結一個集合
            bool isDayNew = false;
            int iDay = -1;
            DateTime DtOld = new DateTime(2000, 1, 1);
            Lt_fDtb_Days = new List<DataTable>();
            //List<DataTable> Lt_fDtb_Days = new List<DataTable>();
            Lt_fDtb_Days.Clear();
            foreach (DataRow dROW2 in fDtb_DateSort.Rows)
            {
                DateTime Dt = (DateTime)dROW2[DfDataName.DATE_TIME];
                isDayNew = !DateTime.Equals(Dt.Date, DtOld.Date);//isDayNew = (Dt.Day != DtOld.Day) ? true : false;

                if (isDayNew)
                { // dROW 是 新的一天 
                  // List 中 每個 DataTable 是 日 的資料
                    iDay++;
                    Lt_fDtb_Days.Add(new DataTable(Dt.ToString("yyyyMMdd")));
                    Lt_fDtb_Days[iDay].Columns.Add(DfDataName.ID, typeof(string));
                    Lt_fDtb_Days[iDay].Columns.Add(DfDataName.DATE_TIME, typeof(DateTime));
                    Lt_fDtb_Days[iDay].Columns.Add(DfDataName.RESULT, typeof(string));
                    //Lt_fDtb_Days[iDay].Columns.Add(DfDataName.MYLAR_RESULT, typeof(string));
                    //Lt_fDtb_Days[iDay].Columns.Add(DfDataName.SCREW_RESULT, typeof(string));
                    Lt_fDtb_Days[iDay].Columns.Add(DfSubStaticTitle.SHIFT, typeof(string));
                }

                // 將 同一天 的資料 複製到 List 的 array 中
                DataRow DayROW = Lt_fDtb_Days[iDay].NewRow();
                DayROW.ItemArray = dROW2.ItemArray.Clone() as object[];

                Lt_fDtb_Days[iDay].Rows.Add(DayROW);

                DtOld = Dt;
            }
            return true;
        }
        /// <summary>
        /// 班次分類
        /// </summary>
        /// <param name="_DaysBegin"></param>
        /// <param name="_DaysEnd"></param>
        /// <param name="_NightBegin"></param>
        /// <param name="_NightEnd"></param>
        /// <param name="Lt_fDtb_Days"></param>
        /// <param name="Lt_fDtbINv"></param>
        /// <returns></returns>
        public bool SortShift(DateTime _DaysBegin, DateTime _DaysEnd, DateTime _NightBegin, DateTime _NightEnd, List<DataTable>Lt_fDtb_Days, out List<DataTable> Lt_fDtbINv)
        {
            // 再將 每日 的資料，按 早/晚班 來分類
            Lt_fDtbINv = new List<DataTable>();
            //List<DataTable> Lt_fDtbINv = new List<DataTable>();
            Lt_fDtbINv.Clear();

            //Lt_fDtbINv.Clear();
            int iDay = 0;
            foreach (DataTable DayData in Lt_fDtb_Days) // 遍歷每日的生產結果
            {
                // 取得當天日期
                DataRow dRow = DayData.Rows[0];
                DateTime _Date = (DateTime)dRow[DfDataName.DATE_TIME];

                // 依 早班 指定時間範圍，規劃 "每時" 產能資料
                Lt_fDtbINv.Add(new DataTable(_Date.ToString("yyyy/MM/dd")));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.TIME, typeof(string));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.TOTAL, typeof(int));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.YIELD, typeof(double));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.OK, typeof(int));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.NG, typeof(int));
                Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.SHIFT, typeof(string));

                // 在 DataRow 中規劃出所有 早班 的 時間區間
                int TimeINv = 1;
                // 早/晚班
                for (int ddd = (int)enumShift.DAY; ddd <= (int)enumShift.NIGHT; ddd++)
                {

                    DateTime dtBegin, dtEnd;
                    if (ddd == (int)enumShift.DAY)
                    {
                        dtBegin = new DateTime(_DaysBegin.Year, _DaysBegin.Month, _DaysBegin.Day, _DaysBegin.Hour, _DaysBegin.Minute, _DaysBegin.Second);
                        dtEnd = new DateTime(_DaysEnd.Year, _DaysEnd.Month, _DaysEnd.Day, _DaysEnd.Hour, _DaysEnd.Minute, _DaysEnd.Second);
                    }
                    else
                    {
                        dtBegin = new DateTime(_NightBegin.Year, _NightBegin.Month, _NightBegin.Day, _NightBegin.Hour, _NightBegin.Minute, _NightBegin.Second);
                        dtEnd = new DateTime(_NightEnd.Year, _NightEnd.Month, _NightEnd.Day, _NightEnd.Hour, _NightEnd.Minute, _NightEnd.Second);

                        //跨日
                        if (dtEnd < dtBegin)
                            dtEnd = dtEnd.AddDays(1);
                    }

                    for (DateTime t = dtBegin; t < dtEnd; t = t.AddHours(TimeINv))
                    {
                        DataRow dRowByHourInv = Lt_fDtbINv[iDay].NewRow();
                        DateTime NextInv = t.AddHours(TimeINv).AddMilliseconds(-1);//減1豪秒 23:00~23:59:59:59 (避免 23:00 + 1hr，在 datetime 會變成 上午12:00)
                        
                        // 當天日期 + 時間區段
                        DateTime t1 = new DateTime(_Date.Year, _Date.Month, _Date.Day, t.Hour, t.Minute, t.Second);
                        DateTime t2 = new DateTime(_Date.Year, _Date.Month, _Date.Day, NextInv.Hour, NextInv.Minute, NextInv.Second);
                        // 時間區段
                        dRowByHourInv[DfSubStaticTitle.TIME] = t.Hour.ToString("00") + ":" + t.Minute.ToString("00")
                            + "~" + NextInv.Hour.ToString("00") + ":" + NextInv.Minute.ToString("00");

                        // 取得 t1~t2 時的產能
                        // (如果 19:00 檢測，則算入 19:00~20:00 時間區段)
                        string filter_t12 = DfDataName.DATE_TIME + " >=" + @"'" + t1 + @"'" + " and " + DfDataName.DATE_TIME + "<" + @"'" + t2 + @"'";//"DateTime>=" + @"'" + DP_StartTime.Value + @"'" + " and DateTime<=" + @"'" + DP_EndTime.Value + @"'";
                        Lt_fDtb_Days[iDay].DefaultView.RowFilter = filter_t12;

                        // 計數 t1~t2 的數量
                        int iTOTAL = 0, iOK = 0, iNG = 0;
                        foreach (DataRowView drv in Lt_fDtb_Days[iDay].DefaultView)
                        {
                            string RESULT = (string)drv.Row["RESULT"];

                            if (RESULT.Equals("OK"))
                                iOK++;
                            else
                                iNG++;
                        }

                        double dYIELD = 0.0;
                        iTOTAL = iOK + iNG;
                        if (iTOTAL != 0)
                            dYIELD = Math.Round(((double)iOK / (double)iTOTAL) * 100.0, 2);

                        dRowByHourInv[DfSubStaticTitle.TOTAL] = iTOTAL;
                        dRowByHourInv[DfSubStaticTitle.YIELD] = dYIELD;
                        dRowByHourInv[DfSubStaticTitle.OK] = iOK;
                        dRowByHourInv[DfSubStaticTitle.NG] = iNG;
                        dRowByHourInv[DfSubStaticTitle.SHIFT] = (ddd == (int)enumShift.DAY) ? DfShift.Day : DfShift.Night;//enumShift.DAY;

                        Lt_fDtbINv[iDay].Rows.Add(dRowByHourInv);
                    }
                }

                iDay++;
            }
            return true;
        }
        public bool Static(DateTime[] DateRange, DateTime[] DaysRange, DateTime[] NightRange, out List<DataTable> Lt_fDtbINv)
        {
            lock (FormMain.meas_file_obj)
            {
                //try
                //{
                // 早班 時間區段

                DateTime _DaysBegin = DaysRange[0];//new DateTime(2000, 1, 1, _ShiftDayBegin_Hour, _ShiftDayBegin_Min, 0);
                DateTime _DaysEnd = DaysRange[1];//new DateTime(2000, 1, 1, _ShiftDayEnd_Hour, _ShiftDayEnd_Min, 0);

                // 晚班 時間區段

                DateTime _NightBegin = NightRange[0];//new DateTime(2000, 1, 1, _ShiftNightBegin_Hour, _ShiftNightBegin_Min, 0);
                DateTime _NightEnd = NightRange[1];//new DateTime(2000, 1, 1, _ShiftNightEnd_Hour, _ShiftNightEnd_Min, 0);


                // 統計 的 日期範圍
                DateTime fdStartTime = DateRange[0];//DP_StartTime.Value;
                DateTime fdEndTime = DateRange[1];// DP_EndTime.Value;


                // 取得 指定時間範圍內的結果檔案中的指定資料(依時間排序)
                GetResutStaticDataDataTable(fdStartTime, fdEndTime, Properties.Settings.Default.MeasFileSaveFolder, out List<DataTable> Lt_fDtb_Days);

                // 班次分類
                SortShift(_DaysBegin, _DaysEnd, _NightBegin, _NightEnd, Lt_fDtb_Days, out Lt_fDtbINv);



                return true;
            }
        }
        // 統計當天的產能（先頂著用）
        public void NOW(ref Label lbl_date, ref DataGridView dgv_Summery)
        {
            // 早班 時間區段
            int _ShiftDayBegin_Hour = Properties.Settings.Default.ShiftDayBegin_Hour;//p.PROStaticPar.ShiftDayBegin_Hour;
            int _ShiftDayBegin_Min = Properties.Settings.Default.ShiftDayBegin_Min;// p.PROStaticPar.ShiftDayBegin_Min;
            int _ShiftDayEnd_Hour = Properties.Settings.Default.ShiftDayEnd_Hour;//p.PROStaticPar.ShiftDayEnd_Hour;
            int _ShiftDayEnd_Min = Properties.Settings.Default.ShiftDayBegin_Min;// p.PROStaticPar.ShiftDayEnd_Min;

            DateTime _DaysBegin = new DateTime(2000, 1, 1, _ShiftDayBegin_Hour, _ShiftDayBegin_Min, 0);
            DateTime _DaysEnd = new DateTime(2000, 1, 1, _ShiftDayEnd_Hour, _ShiftDayEnd_Min, 0);

            // 晚班 時間區段
            int _ShiftNightBegin_Hour = Properties.Settings.Default.ShiftNightBegin_Hour;//p.PROStaticPar.ShiftNightBegin_Hour;
            int _ShiftNightBegin_Min = Properties.Settings.Default.ShiftNightBegin_Min;//p.PROStaticPar.ShiftNightBegin_Min;
            int _ShiftNightEnd_Hour = Properties.Settings.Default.ShiftNightEnd_Hour;//p.PROStaticPar.ShiftNightEnd_Hour;
            int _ShiftNightEnd_Min = Properties.Settings.Default.ShiftNightEnd_Min;//p.PROStaticPar.ShiftNightEnd_Min;

            DateTime _NightBegin = new DateTime(2000, 1, 1, _ShiftNightBegin_Hour, _ShiftNightBegin_Min, 0);
            DateTime _NightEnd = new DateTime(2000, 1, 1, _ShiftNightEnd_Hour, _ShiftNightEnd_Min, 0);

            //
            DateTime[] DateRange = new DateTime[2] { DateTime.Now, DateTime.Now };
            DateTime[] DaysRange = new DateTime[2] { _DaysBegin, _DaysEnd };
            DateTime[] NightRange = new DateTime[2] { _NightBegin, _NightEnd };

            Static(DateRange, DaysRange, NightRange, out List<DataTable> Lt_fDtbINv);

            // 統計 指定時間 -全部/早/晚產能
            DataTable dtSummary = new DataTable("dtSummary");
            dtSummary.Columns.Add(DfSubStaticTitle.Item, typeof(string));
            dtSummary.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int)); //dtTotal.Columns.Add("總數量", typeof(int));
            dtSummary.Columns.Add(DfSubStaticTitle.OK, typeof(int));
            dtSummary.Columns.Add(DfSubStaticTitle.NG, typeof(int));
            dtSummary.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));

            ClS_PROInfoNum P_ALL = new ClS_PROInfoNum();
            ClS_PROInfoNum P_DAY = new ClS_PROInfoNum();
            ClS_PROInfoNum P_NIGHT = new ClS_PROInfoNum();

            foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
            {
                fDtbInv.DefaultView.RowFilter = string.Empty;

                // 所有天數的 生產加總
                P_ALL.Total += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_ALL.OK += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_ALL.NG += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                // 所有天數的 日班加總
                string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                fDtbInv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                P_DAY.Total += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_DAY.OK += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_DAY.NG += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                fDtbInv.DefaultView.RowFilter = string.Empty;
                // 所有天數 的 晚班加總
                ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                fDtbInv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbNightInv = fDtbInv.DefaultView.ToTable();
                P_NIGHT.Total += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_NIGHT.OK += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_NIGHT.NG += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
            }

            DataRow dROW_Static_ALL = dtSummary.NewRow();
            dROW_Static_ALL[DfSubStaticTitle.Item] = "全日";
            dROW_Static_ALL[DfSubStaticTitle.TOTAL] = P_ALL.Total;
            dROW_Static_ALL[DfSubStaticTitle.OK] = P_ALL.OK;
            dROW_Static_ALL[DfSubStaticTitle.NG] = P_ALL.NG;
            dROW_Static_ALL[DfSubStaticTitle.YIELD] = (P_ALL.Total!=0)?Math.Round(((double)P_ALL.OK / (double)P_ALL.Total) * 100.0, 2):0;
            dtSummary.Rows.Add(dROW_Static_ALL);

            DataRow dROW_Static_DAY = dtSummary.NewRow();
            dROW_Static_DAY[DfSubStaticTitle.Item] = "早班";
            dROW_Static_DAY[DfSubStaticTitle.TOTAL] = P_DAY.Total;
            dROW_Static_DAY[DfSubStaticTitle.OK] = P_DAY.OK;
            dROW_Static_DAY[DfSubStaticTitle.NG] = P_DAY.NG;
            dROW_Static_DAY[DfSubStaticTitle.YIELD] = (P_DAY.Total!=0)?Math.Round(((double)P_DAY.OK / (double)P_DAY.Total) * 100.0, 2):0;
            dtSummary.Rows.Add(dROW_Static_DAY);

            DataRow dROW_Static_NIGHT = dtSummary.NewRow();
            dROW_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
            dROW_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_NIGHT.Total;
            dROW_Static_NIGHT[DfSubStaticTitle.OK] = P_NIGHT.OK;
            dROW_Static_NIGHT[DfSubStaticTitle.NG] = P_NIGHT.NG;
            dROW_Static_NIGHT[DfSubStaticTitle.YIELD] = (P_NIGHT.Total!=0)?Math.Round(((double)P_NIGHT.OK / (double)P_NIGHT.Total) * 100.0, 2):0;
            dtSummary.Rows.Add(dROW_Static_NIGHT);


            // 代入日期區間
            Set_RPODUCT_STATIC_DateTime(lbl_date, DateRange[0]);
            //lbl_date.Text = DateRange[0].Year.ToString() + "年" + DateRange[0].Month.ToString() + "月" + DateRange[0].Day.ToString() + "日";

            // 代入資料
            Set_RPODUCT_STATIC_Dgv_DataSource(dtSummary, dgv_Summery);
            //dgv_Summery.Columns.Clear();
            //dgv_Summery.AutoResizeColumns();
            //dgv_Summery.AutoResizeRows();
            //dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgv_Summery.DataSource = dtSummary;
            //dgv_Summery.Refresh();

        }
        public void NearDays(int PrvDaysNum, ref TabControl tbc_SubStatic)
        {
            DateTime fdStartTime = DateTime.Now.AddDays(-PrvDaysNum);
            DateTime fdEndTime = DateTime.Now.AddDays(-1);

            // 早班 時間區段
            int _ShiftDayBegin_Hour = Properties.Settings.Default.ShiftDayBegin_Hour;//p.PROStaticPar.ShiftDayBegin_Hour;
            int _ShiftDayBegin_Min = Properties.Settings.Default.ShiftDayBegin_Min;// p.PROStaticPar.ShiftDayBegin_Min;
            int _ShiftDayEnd_Hour = Properties.Settings.Default.ShiftDayEnd_Hour;//p.PROStaticPar.ShiftDayEnd_Hour;
            int _ShiftDayEnd_Min = Properties.Settings.Default.ShiftDayBegin_Min;// p.PROStaticPar.ShiftDayEnd_Min;

            DateTime _DaysBegin = new DateTime(2000, 1, 1, _ShiftDayBegin_Hour, _ShiftDayBegin_Min, 0);
            DateTime _DaysEnd = new DateTime(2000, 1, 1, _ShiftDayEnd_Hour, _ShiftDayEnd_Min, 0);

            // 晚班 時間區段
            int _ShiftNightBegin_Hour = Properties.Settings.Default.ShiftNightBegin_Hour;//p.PROStaticPar.ShiftNightBegin_Hour;
            int _ShiftNightBegin_Min = Properties.Settings.Default.ShiftNightBegin_Min;//p.PROStaticPar.ShiftNightBegin_Min;
            int _ShiftNightEnd_Hour = Properties.Settings.Default.ShiftNightEnd_Hour;//p.PROStaticPar.ShiftNightEnd_Hour;
            int _ShiftNightEnd_Min = Properties.Settings.Default.ShiftNightEnd_Min;//p.PROStaticPar.ShiftNightEnd_Min;

            DateTime _NightBegin = new DateTime(2000, 1, 1, _ShiftNightBegin_Hour, _ShiftNightBegin_Min, 0);
            DateTime _NightEnd = new DateTime(2000, 1, 1, _ShiftNightEnd_Hour, _ShiftNightEnd_Min, 0);

            //
            DateTime[] DateRange = new DateTime[2] { fdStartTime, fdEndTime };
            DateTime[] DaysRange = new DateTime[2] { _DaysBegin, _DaysEnd };
            DateTime[] NightRange = new DateTime[2] { _NightBegin, _NightEnd };

            Static(DateRange, DaysRange, NightRange, out List<DataTable> Lt_fDtbINv);


            // 統計 指定時間 -全部/早/晚產能
            DataTable dtSummary = new DataTable("dtSummary");
            dtSummary.Columns.Add(DfSubStaticTitle.Item, typeof(string));
            dtSummary.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int)); //dtTotal.Columns.Add("總數量", typeof(int));
            dtSummary.Columns.Add(DfSubStaticTitle.OK, typeof(int));
            dtSummary.Columns.Add(DfSubStaticTitle.NG, typeof(int));
            dtSummary.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));

            ClS_PROInfoNum P_ALL = new ClS_PROInfoNum();
            ClS_PROInfoNum P_DAY = new ClS_PROInfoNum();
            ClS_PROInfoNum P_NIGHT = new ClS_PROInfoNum();

            foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
            {
                fDtbInv.DefaultView.RowFilter = string.Empty;

                // 所有天數的 生產加總
                P_ALL.Total += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_ALL.OK += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_ALL.NG += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                // 所有天數的 日班加總
                string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                fDtbInv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                P_DAY.Total += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_DAY.OK += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_DAY.NG += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                fDtbInv.DefaultView.RowFilter = string.Empty;
                // 所有天數 的 晚班加總
                ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                fDtbInv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbNightInv = fDtbInv.DefaultView.ToTable();
                P_NIGHT.Total += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_NIGHT.OK += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_NIGHT.NG += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
            }

            DataRow dROW_Static_ALL = dtSummary.NewRow();
            dROW_Static_ALL[DfSubStaticTitle.Item] = "全日";
            dROW_Static_ALL[DfSubStaticTitle.TOTAL] = P_ALL.Total;
            dROW_Static_ALL[DfSubStaticTitle.OK] = P_ALL.OK;
            dROW_Static_ALL[DfSubStaticTitle.NG] = P_ALL.NG;
            dROW_Static_ALL[DfSubStaticTitle.YIELD] = Math.Round(((double)P_ALL.OK / (double)P_ALL.Total) * 100.0, 2);
            dtSummary.Rows.Add(dROW_Static_ALL);

            DataRow dROW_Static_DAY = dtSummary.NewRow();
            dROW_Static_DAY[DfSubStaticTitle.Item] = "早班";
            dROW_Static_DAY[DfSubStaticTitle.TOTAL] = P_DAY.Total;
            dROW_Static_DAY[DfSubStaticTitle.OK] = P_DAY.OK;
            dROW_Static_DAY[DfSubStaticTitle.NG] = P_DAY.NG;
            dROW_Static_DAY[DfSubStaticTitle.YIELD] = Math.Round(((double)P_DAY.OK / (double)P_DAY.Total) * 100.0, 2);
            dtSummary.Rows.Add(dROW_Static_DAY);

            DataRow dROW_Static_NIGHT = dtSummary.NewRow();
            dROW_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
            dROW_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_NIGHT.Total;
            dROW_Static_NIGHT[DfSubStaticTitle.OK] = P_NIGHT.OK;
            dROW_Static_NIGHT[DfSubStaticTitle.NG] = P_NIGHT.NG;
            dROW_Static_NIGHT[DfSubStaticTitle.YIELD] = Math.Round(((double)P_NIGHT.OK / (double)P_NIGHT.Total) * 100.0, 2);
            dtSummary.Rows.Add(dROW_Static_NIGHT);

            // 統計 每日的產能 (早|晚)
            DataTable dtbSummaryInv = new DataTable("dtbSummaryInv");
            dtbSummaryInv.Columns.Add(DfSubStaticTitle.Date, typeof(DateTime));
            dtbSummaryInv.Columns.Add(DfSubStaticTitle.TOTAL, typeof(string));
            dtbSummaryInv.Columns.Add(DfSubStaticTitle.OK, typeof(string));
            dtbSummaryInv.Columns.Add(DfSubStaticTitle.NG, typeof(string));
            dtbSummaryInv.Columns.Add(DfSubStaticTitle.YIELD, typeof(string));

            foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
            {
                DataRow DRowByDay = dtbSummaryInv.NewRow();
                // 日期
                DRowByDay[DfSubStaticTitle.Date] = Convert.ToDateTime(fDtbInv.TableName);
                // 當日 -早班數據
                string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                fDtbInv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                int Days_TOTAL = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                int Days_OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                int Days_NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                double Days_YIELD = (Days_TOTAL != 0) ? Math.Round(((double)Days_OK / (double)Days_TOTAL) * 100.0, 2) : 0.0;

                // 當日 -晚班數據
                ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                fDtbInv.DefaultView.RowFilter = ShiftFilter;
                fDtbDayInv = fDtbInv.DefaultView.ToTable();
                int Night_TOTAL = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                int Night_OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                int Night_NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                double Night_YIELD = (Night_TOTAL != 0) ? Math.Round(((double)Night_OK / (double)Night_TOTAL) * 100.0, 2) : 0.0;

                // 全日良率
                double _YIELD = Math.Round(((double)(Days_OK + Night_OK) / (double)(Days_TOTAL + Night_TOTAL)) * 100.0, 2);

                // 代入
                DRowByDay[DfSubStaticTitle.TOTAL] = (Days_TOTAL + Night_TOTAL).ToString() + " { " + "早:" + Days_TOTAL.ToString() + " | " + "晚:" + Night_TOTAL.ToString() + " } ";// 總數量
                DRowByDay[DfSubStaticTitle.OK] = (Days_OK + Night_OK).ToString() + " { " + "早:" + Days_OK.ToString() + " | " + "晚:" + Night_OK.ToString() + " } ";// OK數量
                DRowByDay[DfSubStaticTitle.NG] = (Days_NG + Night_NG).ToString() + " { " + "早:" + Days_NG.ToString() + " | " + "晚:" + Night_NG.ToString() + " } ";// NG數量
                DRowByDay[DfSubStaticTitle.YIELD] = _YIELD.ToString() + " { " + "早:" + Days_YIELD.ToString() + " | " + "晚:" + Night_YIELD.ToString() + " } ";// 良率

                dtbSummaryInv.Rows.Add(DRowByDay);
            }


            //// 顯示 統計結果
            tbc_SubStatic.Controls.Clear(); 
             // 加入 總統計 tabPage
             TabPage tp_Static_ALL = new TabPage();
            tp_Static_ALL.Text = "統計";
            tbc_SubStatic.Controls.Add(tp_Static_ALL);
            Fm_SUbProStatic fStatic_ALL;
            fStatic_ALL = new Fm_SUbProStatic()
            {
                TopLevel = false,
                Parent = tp_Static_ALL,
                Left = 0,
                Top = 0,
                Dock = DockStyle.Fill,
            };

            // 代入日期區間
            Set_RPODUCT_STATIC_String(fStatic_ALL.lbl_Range_Year, fdStartTime.Year.ToString() + "年");
            Set_RPODUCT_STATIC_String(fStatic_ALL.lbl_Range_Date, fdStartTime.Month.ToString() + "月" + fdStartTime.Day.ToString() + "日" + "\r\n至\r\n" + fdEndTime.Month.ToString() + "月" + fdEndTime.Day.ToString() + "日");
            //fStatic_ALL.lbl_Range_Year.Text = fdStartTime.Year.ToString() + "年";
            //fStatic_ALL.lbl_Range_Date.Text = fdStartTime.Month.ToString() + "月" + fdStartTime.Day.ToString() + "日" + "\r\n至\r\n" + fdEndTime.Month.ToString() + "月" + fdEndTime.Day.ToString() + "日";

            // 代入資料
            Set_RPODUCT_STATIC_Dgv_DataSource(dtSummary, fStatic_ALL.dgv_Summery);
            //fStatic_ALL.dgv_Summery.Columns.Clear();
            //fStatic_ALL.dgv_Summery.AutoResizeColumns();
            //fStatic_ALL.dgv_Summery.AutoResizeRows();
            //fStatic_ALL.dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //fStatic_ALL.dgv_Summery.DataSource = dtSummary;
            //fStatic_ALL.Show();
            //fStatic_ALL.Refresh();

            // 代入細項資料
            Set_RPODUCT_STATIC_Dgv_DataSource(dtbSummaryInv, fStatic_ALL.dgv_StaticInv);
            //fStatic_ALL.dgv_StaticInv.Columns.Clear();
            //fStatic_ALL.dgv_StaticInv.AutoResizeColumns();
            //fStatic_ALL.dgv_StaticInv.AutoResizeRows();
            //fStatic_ALL.dgv_StaticInv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //fStatic_ALL.dgv_StaticInv.DataSource = dtbSummaryInv;
            fStatic_ALL.Show();
            //fStatic_ALL.Refresh();
            //**********************
            // 統計 指定時間 -全部/早/晚產能

            ClS_PROInfoNum P_Sub_ALL = new ClS_PROInfoNum();
            ClS_PROInfoNum P_Sub_DAY = new ClS_PROInfoNum();
            ClS_PROInfoNum P_Sub_NIGHT = new ClS_PROInfoNum();
            //

            // 加入 每日統計 tabPage
            TabPage[] tp_StaticByDays = new TabPage[Lt_fDtbINv.Count];
            Fm_SUbProStatic[] fStaticByDays = new Fm_SUbProStatic[Lt_fDtbINv.Count];
            int iDay = 0;
            foreach (DataTable fDtbINv in Lt_fDtbINv)
            {
                // 取得 日期
                DateTime dt = Convert.ToDateTime(fDtbINv.TableName);

                tp_StaticByDays[iDay] = new TabPage();
                tp_StaticByDays[iDay].Text = dt.Month.ToString() + "/" + dt.Day.ToString();
                tbc_SubStatic.Controls.Add(tp_StaticByDays[iDay]);
                fStaticByDays[iDay] = new Fm_SUbProStatic()
                {
                    TopLevel = false,
                    Parent = tp_StaticByDays[iDay],
                    Left = 0,
                    Top = 0,
                    Dock = DockStyle.Fill,
                };

                // 代入日期
                fStaticByDays[iDay].lbl_Range_Year.Text = dt.Year.ToString() + "年";
                fStaticByDays[iDay].lbl_Range_Date.Text = dt.Month.ToString() + "月" + dt.Day.ToString() + "日";


                // 代入 Raw 資料
                fDtbINv.DefaultView.RowFilter = string.Empty;
                fStaticByDays[iDay].dgv_StaticInv.Columns.Clear();
                DataTable fDtbInv_View = fDtbINv.DefaultView.ToTable();
                fStaticByDays[iDay].dgv_StaticInv.AutoResizeColumns();
                fStaticByDays[iDay].dgv_StaticInv.AutoResizeRows();
                fStaticByDays[iDay].dgv_StaticInv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                fStaticByDays[iDay].dgv_StaticInv.DataSource = fDtbInv_View;


                //
                DataTable dtSummaryInv = new DataTable("dtSummaryInv");
                dtSummaryInv.Columns.Add(DfSubStaticTitle.Item, typeof(string));
                dtSummaryInv.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int));
                dtSummaryInv.Columns.Add(DfSubStaticTitle.OK, typeof(int));
                dtSummaryInv.Columns.Add(DfSubStaticTitle.NG, typeof(int));
                dtSummaryInv.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));


                // 當日的 生產加總
                P_Sub_ALL.Total = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_Sub_ALL.OK = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_Sub_ALL.NG = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                // 當日的 日班加總
                string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                fDtbINv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbDayInv = fDtbINv.DefaultView.ToTable();
                P_Sub_DAY.Total = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_Sub_DAY.OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_Sub_DAY.NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                fDtbINv.DefaultView.RowFilter = string.Empty;
                // 當日的 晚班加總
                ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                fDtbINv.DefaultView.RowFilter = ShiftFilter;
                DataTable fDtbNightInv = fDtbINv.DefaultView.ToTable();
                P_Sub_NIGHT.Total = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                P_Sub_NIGHT.OK = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                P_Sub_NIGHT.NG = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                //
                DataRow dROW_Sub_Static_ALL = dtSummaryInv.NewRow();
                dROW_Sub_Static_ALL[DfSubStaticTitle.Item] = "全天";
                dROW_Sub_Static_ALL[DfSubStaticTitle.TOTAL] = P_Sub_ALL.Total;
                dROW_Sub_Static_ALL[DfSubStaticTitle.OK] = P_Sub_ALL.OK;
                dROW_Sub_Static_ALL[DfSubStaticTitle.NG] = P_Sub_ALL.NG;
                dROW_Sub_Static_ALL[DfSubStaticTitle.YIELD] = (P_Sub_ALL.Total != 0) ? Math.Round(((double)P_Sub_ALL.OK / (double)P_Sub_ALL.Total) * 100.0, 2) : 0;
                dtSummaryInv.Rows.Add(dROW_Sub_Static_ALL);

                DataRow dROW_Sub_Static_DAY = dtSummaryInv.NewRow();
                dROW_Sub_Static_DAY[DfSubStaticTitle.Item] = "早班";
                dROW_Sub_Static_DAY[DfSubStaticTitle.TOTAL] = P_Sub_DAY.Total;
                dROW_Sub_Static_DAY[DfSubStaticTitle.OK] = P_Sub_DAY.OK;
                dROW_Sub_Static_DAY[DfSubStaticTitle.NG] = P_Sub_DAY.NG;
                dROW_Sub_Static_DAY[DfSubStaticTitle.YIELD] = (P_Sub_DAY.Total != 0) ? Math.Round(((double)P_Sub_DAY.OK / (double)P_Sub_DAY.Total) * 100.0, 2) : 0;
                dtSummaryInv.Rows.Add(dROW_Sub_Static_DAY);

                DataRow dROW_Sub_Static_NIGHT = dtSummaryInv.NewRow();
                dROW_Sub_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
                dROW_Sub_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_Sub_NIGHT.Total;
                dROW_Sub_Static_NIGHT[DfSubStaticTitle.OK] = P_Sub_NIGHT.OK;
                dROW_Sub_Static_NIGHT[DfSubStaticTitle.NG] = P_Sub_NIGHT.NG;
                dROW_Sub_Static_NIGHT[DfSubStaticTitle.YIELD] = (P_Sub_NIGHT.Total != 0) ? Math.Round(((double)P_Sub_NIGHT.OK / (double)P_Sub_NIGHT.Total) * 100.0, 2) : 0;
                dtSummaryInv.Rows.Add(dROW_Sub_Static_NIGHT);

                // 代入 時間間隔 產能資料
                Set_RPODUCT_STATIC_Dgv_DataSource(dtSummaryInv, fStaticByDays[iDay].dgv_Summery);
        //Invoke((Action)(() => 
        //{
        //    fStaticByDays[iDay].dgv_Summery.Columns.Clear();
        //    fStaticByDays[iDay].dgv_Summery.AutoResizeColumns();
        //    fStaticByDays[iDay].dgv_Summery.AutoResizeRows();
        //    fStaticByDays[iDay].dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        //    fStaticByDays[iDay].dgv_Summery.DataSource = dtSummaryInv;
            fStaticByDays[iDay].Show();
        //}));


        iDay++;
            }
        }
        private void btn_Find_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                //p.fPROStatic.ParLOadCtrlsVaLUE();
                Write();

                DateTime fdStartTime = DP_StartTime.Value;
                DateTime fdEndTime = DP_EndTime.Value;

                // 早班 時間區段
                int _ShiftDayBegin_Hour = Properties.Settings.Default.ShiftDayBegin_Hour;//p.PROStaticPar.ShiftDayBegin_Hour;
                int _ShiftDayBegin_Min = Properties.Settings.Default.ShiftDayBegin_Min;// p.PROStaticPar.ShiftDayBegin_Min;
                int _ShiftDayEnd_Hour = Properties.Settings.Default.ShiftDayEnd_Hour;//p.PROStaticPar.ShiftDayEnd_Hour;
                int _ShiftDayEnd_Min = Properties.Settings.Default.ShiftDayBegin_Min;// p.PROStaticPar.ShiftDayEnd_Min;

                DateTime _DaysBegin = new DateTime(2000, 1, 1, _ShiftDayBegin_Hour, _ShiftDayBegin_Min, 0);
                DateTime _DaysEnd = new DateTime(2000, 1, 1, _ShiftDayEnd_Hour, _ShiftDayEnd_Min, 0);

                // 晚班 時間區段
                int _ShiftNightBegin_Hour = Properties.Settings.Default.ShiftNightBegin_Hour;//p.PROStaticPar.ShiftNightBegin_Hour;
                int _ShiftNightBegin_Min = Properties.Settings.Default.ShiftNightBegin_Min;//p.PROStaticPar.ShiftNightBegin_Min;
                int _ShiftNightEnd_Hour = Properties.Settings.Default.ShiftNightEnd_Hour;//p.PROStaticPar.ShiftNightEnd_Hour;
                int _ShiftNightEnd_Min = Properties.Settings.Default.ShiftNightEnd_Min;//p.PROStaticPar.ShiftNightEnd_Min;

                DateTime _NightBegin = new DateTime(2000, 1, 1, _ShiftNightBegin_Hour, _ShiftNightBegin_Min, 0);
                DateTime _NightEnd = new DateTime(2000, 1, 1, _ShiftNightEnd_Hour, _ShiftNightEnd_Min, 0);

                //
                DateTime[] DateRange = new DateTime[2] { fdStartTime, fdEndTime };
                DateTime[] DaysRange = new DateTime[2] { _DaysBegin, _DaysEnd };
                DateTime[] NightRange = new DateTime[2] { _NightBegin, _NightEnd };

                Static(DateRange, DaysRange, NightRange, out List<DataTable> Lt_fDtbINv);


                // 統計 指定時間 -全部/早/晚產能
                DataTable dtSummary = new DataTable("dtSummary");
                dtSummary.Columns.Add(DfSubStaticTitle.Item, typeof(string));
                dtSummary.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int)); //dtTotal.Columns.Add("總數量", typeof(int));
                dtSummary.Columns.Add(DfSubStaticTitle.OK, typeof(int));
                dtSummary.Columns.Add(DfSubStaticTitle.NG, typeof(int));
                dtSummary.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));

                ClS_PROInfoNum P_ALL = new ClS_PROInfoNum();
                ClS_PROInfoNum P_DAY = new ClS_PROInfoNum();
                ClS_PROInfoNum P_NIGHT = new ClS_PROInfoNum();

                foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
                {
                    fDtbInv.DefaultView.RowFilter = string.Empty;

                    // 所有天數的 生產加總
                    P_ALL.Total += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_ALL.OK += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_ALL.NG += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    // 所有天數的 日班加總
                    string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                    P_DAY.Total += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_DAY.OK += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_DAY.NG += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    fDtbInv.DefaultView.RowFilter = string.Empty;
                    // 所有天數 的 晚班加總
                    ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbNightInv = fDtbInv.DefaultView.ToTable();
                    P_NIGHT.Total += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_NIGHT.OK += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_NIGHT.NG += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                }

                DataRow dROW_Static_ALL = dtSummary.NewRow();
                dROW_Static_ALL[DfSubStaticTitle.Item] = "全日";
                dROW_Static_ALL[DfSubStaticTitle.TOTAL] = P_ALL.Total;
                dROW_Static_ALL[DfSubStaticTitle.OK] = P_ALL.OK;
                dROW_Static_ALL[DfSubStaticTitle.NG] = P_ALL.NG;
                dROW_Static_ALL[DfSubStaticTitle.YIELD] = Math.Round(((double)P_ALL.OK / (double)P_ALL.Total) * 100.0, 2);
                dtSummary.Rows.Add(dROW_Static_ALL);

                DataRow dROW_Static_DAY = dtSummary.NewRow();
                dROW_Static_DAY[DfSubStaticTitle.Item] = "早班";
                dROW_Static_DAY[DfSubStaticTitle.TOTAL] = P_DAY.Total;
                dROW_Static_DAY[DfSubStaticTitle.OK] = P_DAY.OK;
                dROW_Static_DAY[DfSubStaticTitle.NG] = P_DAY.NG;
                dROW_Static_DAY[DfSubStaticTitle.YIELD] = Math.Round(((double)P_DAY.OK / (double)P_DAY.Total) * 100.0, 2);
                dtSummary.Rows.Add(dROW_Static_DAY);

                DataRow dROW_Static_NIGHT = dtSummary.NewRow();
                dROW_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
                dROW_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_NIGHT.Total;
                dROW_Static_NIGHT[DfSubStaticTitle.OK] = P_NIGHT.OK;
                dROW_Static_NIGHT[DfSubStaticTitle.NG] = P_NIGHT.NG;
                dROW_Static_NIGHT[DfSubStaticTitle.YIELD] = Math.Round(((double)P_NIGHT.OK / (double)P_NIGHT.Total) * 100.0, 2);
                dtSummary.Rows.Add(dROW_Static_NIGHT);

                // 統計 每日的產能 (早|晚)
                DataTable dtbSummaryInv = new DataTable("dtbSummaryInv");
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.Date, typeof(DateTime));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.TOTAL, typeof(string));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.OK, typeof(string));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.NG, typeof(string));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.YIELD, typeof(string));

                foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
                {
                    DataRow DRowByDay = dtbSummaryInv.NewRow();
                    // 日期
                    DRowByDay[DfSubStaticTitle.Date] = Convert.ToDateTime(fDtbInv.TableName);
                    // 當日 -早班數據
                    string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                    int Days_TOTAL = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    int Days_OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    int Days_NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                    double Days_YIELD = (Days_TOTAL != 0) ? Math.Round(((double)Days_OK / (double)Days_TOTAL) * 100.0, 2) : 0.0;

                    // 當日 -晚班數據
                    ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    fDtbDayInv = fDtbInv.DefaultView.ToTable();
                    int Night_TOTAL = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    int Night_OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    int Night_NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                    double Night_YIELD = (Night_TOTAL != 0) ? Math.Round(((double)Night_OK / (double)Night_TOTAL) * 100.0, 2) : 0.0;

                    // 全日良率
                    double _YIELD = Math.Round(((double)(Days_OK + Night_OK) / (double)(Days_TOTAL + Night_TOTAL)) * 100.0, 2);

                    // 代入
                    DRowByDay[DfSubStaticTitle.TOTAL] = (Days_TOTAL + Night_TOTAL).ToString() + " { " + "早:" + Days_TOTAL.ToString() + " | " + "晚:" + Night_TOTAL.ToString() + " } ";// 總數量
                    DRowByDay[DfSubStaticTitle.OK] = (Days_OK + Night_OK).ToString() + " { " + "早:" + Days_OK.ToString() + " | " + "晚:" + Night_OK.ToString() + " } ";// OK數量
                    DRowByDay[DfSubStaticTitle.NG] = (Days_NG + Night_NG).ToString() + " { " + "早:" + Days_NG.ToString() + " | " + "晚:" + Night_NG.ToString() + " } ";// NG數量
                    DRowByDay[DfSubStaticTitle.YIELD] = _YIELD.ToString() + " { " + "早:" + Days_YIELD.ToString() + " | " + "晚:" + Night_YIELD.ToString() + " } ";// 良率

                    dtbSummaryInv.Rows.Add(DRowByDay);
                }


                //// 顯示 統計結果
                tbc_Static.Controls.Clear();
                // 加入 總統計 tabPage
                TabPage tp_Static_ALL = new TabPage();
                tp_Static_ALL.Text = "統計";
                tbc_Static.Controls.Add(tp_Static_ALL);
                Fm_SUbProStatic fStatic_ALL;
                fStatic_ALL = new Fm_SUbProStatic()
                {
                    TopLevel = false,
                    Parent = tp_Static_ALL,
                    Left = 0,
                    Top = 0,
                    Dock = DockStyle.Fill,
                };

                // 代入日期區間
                fStatic_ALL.lbl_Range_Year.Text = fdStartTime.Year.ToString() + "年";
                fStatic_ALL.lbl_Range_Date.Text = fdStartTime.Month.ToString() + "月" + fdStartTime.Day.ToString() + "日" + " ~ " + fdEndTime.Month.ToString() + "月" + fdEndTime.Day.ToString() + "日";

                // 代入資料
                fStatic_ALL.dgv_Summery.Columns.Clear();
                fStatic_ALL.dgv_Summery.AutoResizeColumns();
                fStatic_ALL.dgv_Summery.AutoResizeRows();
                fStatic_ALL.dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                fStatic_ALL.dgv_Summery.DataSource = dtSummary;
                fStatic_ALL.Show();

                // 代入細項資料
                fStatic_ALL.dgv_StaticInv.Columns.Clear();
                fStatic_ALL.dgv_StaticInv.AutoResizeColumns();
                fStatic_ALL.dgv_StaticInv.AutoResizeRows();
                fStatic_ALL.dgv_StaticInv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                fStatic_ALL.dgv_StaticInv.DataSource = dtbSummaryInv;
                fStatic_ALL.Show();

                //**********************
                // 統計 指定時間 -全部/早/晚產能

                ClS_PROInfoNum P_Sub_ALL = new ClS_PROInfoNum();
                ClS_PROInfoNum P_Sub_DAY = new ClS_PROInfoNum();
                ClS_PROInfoNum P_Sub_NIGHT = new ClS_PROInfoNum();
                //

                // 加入 每日統計 tabPage
                TabPage[] tp_StaticByDays = new TabPage[Lt_fDtbINv.Count];
                Fm_SUbProStatic[] fStaticByDays = new Fm_SUbProStatic[Lt_fDtbINv.Count];
                int iDay = 0;
                foreach (DataTable fDtbINv in Lt_fDtbINv)
                {
                    // 取得 日期
                    DateTime dt = Convert.ToDateTime(fDtbINv.TableName);

                    tp_StaticByDays[iDay] = new TabPage();
                    tp_StaticByDays[iDay].Text = dt.Month.ToString() + "/" + dt.Day.ToString();
                    tbc_Static.Controls.Add(tp_StaticByDays[iDay]);
                    fStaticByDays[iDay] = new Fm_SUbProStatic()
                    {
                        TopLevel = false,
                        Parent = tp_StaticByDays[iDay],
                        Left = 0,
                        Top = 0,
                        Dock = DockStyle.Fill,
                    };

                    // 代入日期
                    fStaticByDays[iDay].lbl_Range_Year.Text = dt.Year.ToString() + "年";
                    fStaticByDays[iDay].lbl_Range_Date.Text = dt.Month.ToString() + "月" + dt.Day.ToString() + "日";


                    // 代入 Raw 資料
                    fDtbINv.DefaultView.RowFilter = string.Empty;
                    fStaticByDays[iDay].dgv_StaticInv.Columns.Clear();
                    DataTable fDtbInv_View = fDtbINv.DefaultView.ToTable();
                    fStaticByDays[iDay].dgv_StaticInv.AutoResizeColumns();
                    fStaticByDays[iDay].dgv_StaticInv.AutoResizeRows();
                    fStaticByDays[iDay].dgv_StaticInv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    fStaticByDays[iDay].dgv_StaticInv.DataSource = fDtbInv_View;


                    //
                    DataTable dtSummaryInv = new DataTable("dtSummaryInv");
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.Item, typeof(string));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.OK, typeof(int));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.NG, typeof(int));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));


                    // 當日的 生產加總
                    P_Sub_ALL.Total = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_Sub_ALL.OK = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_Sub_ALL.NG = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    // 當日的 日班加總
                    string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                    fDtbINv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbDayInv = fDtbINv.DefaultView.ToTable();
                    P_Sub_DAY.Total = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_Sub_DAY.OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_Sub_DAY.NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    fDtbINv.DefaultView.RowFilter = string.Empty;
                    // 當日的 晚班加總
                    ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                    fDtbINv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbNightInv = fDtbINv.DefaultView.ToTable();
                    P_Sub_NIGHT.Total = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_Sub_NIGHT.OK = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_Sub_NIGHT.NG = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    //
                    DataRow dROW_Sub_Static_ALL = dtSummaryInv.NewRow();
                    dROW_Sub_Static_ALL[DfSubStaticTitle.Item] = "全天";
                    dROW_Sub_Static_ALL[DfSubStaticTitle.TOTAL] = P_Sub_ALL.Total;
                    dROW_Sub_Static_ALL[DfSubStaticTitle.OK] = P_Sub_ALL.OK;
                    dROW_Sub_Static_ALL[DfSubStaticTitle.NG] = P_Sub_ALL.NG;
                    dROW_Sub_Static_ALL[DfSubStaticTitle.YIELD] = (P_Sub_ALL.Total != 0) ? Math.Round(((double)P_Sub_ALL.OK / (double)P_Sub_ALL.Total) * 100.0, 2) : 0;
                    dtSummaryInv.Rows.Add(dROW_Sub_Static_ALL);

                    DataRow dROW_Sub_Static_DAY = dtSummaryInv.NewRow();
                    dROW_Sub_Static_DAY[DfSubStaticTitle.Item] = "早班";
                    dROW_Sub_Static_DAY[DfSubStaticTitle.TOTAL] = P_Sub_DAY.Total;
                    dROW_Sub_Static_DAY[DfSubStaticTitle.OK] = P_Sub_DAY.OK;
                    dROW_Sub_Static_DAY[DfSubStaticTitle.NG] = P_Sub_DAY.NG;
                    dROW_Sub_Static_DAY[DfSubStaticTitle.YIELD] = (P_Sub_DAY.Total != 0) ? Math.Round(((double)P_Sub_DAY.OK / (double)P_Sub_DAY.Total) * 100.0, 2) : 0;
                    dtSummaryInv.Rows.Add(dROW_Sub_Static_DAY);

                    DataRow dROW_Sub_Static_NIGHT = dtSummaryInv.NewRow();
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_Sub_NIGHT.Total;
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.OK] = P_Sub_NIGHT.OK;
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.NG] = P_Sub_NIGHT.NG;
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.YIELD] = (P_Sub_NIGHT.Total != 0) ? Math.Round(((double)P_Sub_NIGHT.OK / (double)P_Sub_NIGHT.Total) * 100.0, 2) : 0;
                    dtSummaryInv.Rows.Add(dROW_Sub_Static_NIGHT);

                    // 代入 時間間隔 產能資料
                    fStaticByDays[iDay].dgv_Summery.Columns.Clear();
                    fStaticByDays[iDay].dgv_Summery.AutoResizeColumns();
                    fStaticByDays[iDay].dgv_Summery.AutoResizeRows();
                    fStaticByDays[iDay].dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    fStaticByDays[iDay].dgv_Summery.DataSource = dtSummaryInv;
                    fStaticByDays[iDay].Show();

                    iDay++;
                }
            }
            catch(Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
                return;
            }
            this.Cursor = Cursors.Default;
        }
        private void btn_Find2_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                //p.fPROStatic.ParLOadCtrlsVaLUE();
                //p.fPROStatic.Write(DfPath.GEtParFileNameProStatic());

                // 早班 時間區段
                int _ShiftDayBegin_Hour = Convert.ToInt32(nud_ShiftDayBegin_Hour.Value);
                int _ShiftDayBegin_Min = Convert.ToInt32(nud_ShiftDayBegin_Min.Value);
                int _ShiftDayEnd_Hour = Convert.ToInt32(nud_ShiftDayEnd_Hour.Value);
                int _ShiftDayEnd_Min = Convert.ToInt32(nud_ShiftDayEnd_Min.Value);

                DateTime _DaysBegin = new DateTime(2000, 1, 1, _ShiftDayBegin_Hour, _ShiftDayBegin_Min, 0);
                DateTime _DaysEnd = new DateTime(2000, 1, 1, _ShiftDayEnd_Hour, _ShiftDayEnd_Min, 0);

                // 晚班 時間區段
                int _ShiftNightBegin_Hour = Convert.ToInt32(nud_ShiftNightBegin_Hour.Value);
                int _ShiftNightBegin_Min = Convert.ToInt32(nud_ShiftNightBegin_Min.Value);
                int _ShiftNightEnd_Hour = Convert.ToInt32(nud_ShiftNightEnd_Hour.Value);
                int _ShiftNightEnd_Min = Convert.ToInt32(nud_ShiftNightEnd_Min.Value);

                DateTime _NightBegin = new DateTime(2000, 1, 1, _ShiftNightBegin_Hour, _ShiftNightBegin_Min, 0);
                DateTime _NightEnd = new DateTime(2000, 1, 1, _ShiftNightEnd_Hour, _ShiftNightEnd_Min, 0);


                // 建立 資料 columns 欄位
                // 從 RESULT 的 數量 和 結果 來取得 產能 和 良率
                fDtb = new DataTable();
                fDtb.Columns.Add(DfDataName.ID, typeof(string));
                fDtb.Columns.Add(DfDataName.DATE_TIME, typeof(DateTime));
                fDtb.Columns.Add(DfDataName.RESULT, typeof(string));
                //fDtb.Columns.Add(DfDataName.MYLAR_RESULT, typeof(string));
                //fDtb.Columns.Add(DfDataName.SCREW_RESULT, typeof(string));
                fDtb.Columns.Add("SHIFT", typeof(int));


                DateTime fdStartTime = DP_StartTime.Value;
                DateTime fdEndTime = DP_EndTime.Value;

                // 取得指定日期的資料夾路徑
                DateTime aDdDate = new DateTime(fdStartTime.Year, fdStartTime.Month, 1);
                List<string> ltFdDate = new List<string>();
                ltFdDate.Clear();

                // 以 啟始 年/月/日，每次加 1 個月，直到 終止 年/月/日
                while (true)
                {
                    ltFdDate.Add(Properties.Settings.Default.MeasFileSaveFolder + "\\" + aDdDate.Year + "\\" + aDdDate.Month.ToString("00")
                         + "\\" + aDdDate.Day.ToString("00"));

                    // 以每次增加 1天，直到 終止年月日
                    aDdDate = aDdDate.AddDays(1);//.AddMonths(1);
                    if (aDdDate > fdEndTime) break;
                }

                foreach (string d in ltFdDate)
                {
                    if (!Directory.Exists(d)) continue;

                    foreach (string f in Directory.GetFiles(d))
                    {
                        StreamReader streamReader = new StreamReader(f, Encoding.UTF8);
                        string _strline = string.Empty;
                        int _count = 0;
                        while ((_strline = streamReader.ReadLine()) != null)
                        {
                            if (_count > 0) // 略過 標題列
                            {
                                string[] StrSplit = _strline.Split(',');
                                DataRow dROW1 = fDtb.NewRow();
                                dROW1[DfDataName.ID] = StrSplit[0];
                                dROW1[DfDataName.DATE_TIME] = Convert.ToDateTime(StrSplit[1]);
                                dROW1[DfDataName.RESULT] = StrSplit[2];
                                //dROW1[DfDataName.MYLAR_RESULT] = StrSplit[3];
                                //dROW1[DfDataName.SCREW_RESULT] = StrSplit[4];
                                fDtb.Rows.Add(dROW1);
                            }
                            _count++;
                        }
                        streamReader.Close();
                    }
                }

                // 時間排序
                fDtb.DefaultView.Sort = DfDataName.DATE_TIME + " Asc";
                DataTable fDtb_DateSort = fDtb.DefaultView.ToTable();

                // 編歷 所有資料 並依 日期 集結一個集合
                bool isDayNew = false;
                int iDay = -1;
                DateTime DtOld = new DateTime(2000, 1, 1);
                List<DataTable> Lt_fDtb_Days = new List<DataTable>();
                Lt_fDtb_Days.Clear();
                foreach (DataRow dROW2 in fDtb_DateSort.Rows)
                {
                    DateTime Dt = (DateTime)dROW2[DfDataName.DATE_TIME];
                    isDayNew = !DateTime.Equals(Dt.Date, DtOld.Date);//isDayNew = (Dt.Day != DtOld.Day) ? true : false;

                    if (isDayNew)
                    { // dROW 是 新的一天 
                      // List 中 每個 DataTable 是 日 的資料
                        iDay++;
                        Lt_fDtb_Days.Add(new DataTable(Dt.ToString("yyyyMMdd")));
                        Lt_fDtb_Days[iDay].Columns.Add(DfDataName.ID, typeof(string));
                        Lt_fDtb_Days[iDay].Columns.Add(DfDataName.DATE_TIME, typeof(DateTime));
                        Lt_fDtb_Days[iDay].Columns.Add(DfDataName.RESULT, typeof(string));
                        //Lt_fDtb_Days[iDay].Columns.Add(DfDataName.MYLAR_RESULT, typeof(string));
                        //Lt_fDtb_Days[iDay].Columns.Add(DfDataName.SCREW_RESULT, typeof(string));
                        Lt_fDtb_Days[iDay].Columns.Add(DfSubStaticTitle.SHIFT, typeof(string));
                    }

                    // 將 同一天 的資料 複製到 List 的 array 中
                    DataRow DayROW = Lt_fDtb_Days[iDay].NewRow();
                    DayROW.ItemArray = dROW2.ItemArray.Clone() as object[];

                    Lt_fDtb_Days[iDay].Rows.Add(DayROW);

                    DtOld = Dt;
                }

                // 再將 每日 的資料，按 早/晚班 來分類
                List<DataTable> Lt_fDtbINv = new List<DataTable>();
                Lt_fDtbINv.Clear();

                //Lt_fDtbINv.Clear();
                iDay = 0;
                foreach (DataTable DayData in Lt_fDtb_Days) // 遍歷每日的生產結果
                {
                    // 取得當天日期
                    DataRow dRow = DayData.Rows[0];
                    DateTime _Date = (DateTime)dRow[DfDataName.DATE_TIME];

                    // 依 早班 指定時間範圍，規劃 "每時" 產能資料
                    Lt_fDtbINv.Add(new DataTable(_Date.ToString("yyyy/MM/dd")));
                    Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.TIME, typeof(string));
                    Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.TOTAL, typeof(int));
                    Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.YIELD, typeof(double));
                    Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.OK, typeof(int));
                    Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.NG, typeof(int));
                    Lt_fDtbINv[iDay].Columns.Add(DfSubStaticTitle.SHIFT, typeof(string));

                    // 在 DataRow 中規劃出所有 早班 的 時間區間
                    int TimeINv = 1;
                    // 早/晚班
                    for (int ddd = (int)enumShift.DAY; ddd <= (int)enumShift.NIGHT; ddd++)
                    {

                        DateTime dtBegin, dtEnd;
                        if (ddd == (int)enumShift.DAY)
                        {
                            dtBegin = new DateTime(_DaysBegin.Year, _DaysBegin.Month, _DaysBegin.Day, _DaysBegin.Hour, _DaysBegin.Minute, _DaysBegin.Second);
                            dtEnd = new DateTime(_DaysEnd.Year, _DaysEnd.Month, _DaysEnd.Day, _DaysEnd.Hour, _DaysEnd.Minute, _DaysEnd.Second);
                        }
                        else
                        {
                            dtBegin = new DateTime(_NightBegin.Year, _NightBegin.Month, _NightBegin.Day, _NightBegin.Hour, _NightBegin.Minute, _NightBegin.Second);
                            dtEnd = new DateTime(_NightEnd.Year, _NightEnd.Month, _NightEnd.Day, _NightEnd.Hour, _NightEnd.Minute, _NightEnd.Second);

                            //跨日
                            if (dtEnd < dtBegin)
                                dtEnd = dtEnd.AddDays(1);
                        }

                        for (DateTime t = dtBegin; t < dtEnd; t = t.AddHours(TimeINv))
                        {
                            DataRow dRowByHourInv = Lt_fDtbINv[iDay].NewRow();
                            DateTime NextInv = t.AddHours(TimeINv);
                            // 當天日期 + 時間區段
                            DateTime t1 = new DateTime(_Date.Year, _Date.Month, _Date.Day, t.Hour, t.Minute, t.Second);
                            DateTime t2 = new DateTime(_Date.Year, _Date.Month, _Date.Day, NextInv.Hour, NextInv.Minute, NextInv.Second);
                            // 時間區段
                            dRowByHourInv[DfSubStaticTitle.TIME] = t.Hour.ToString("00") + ":" + t.Minute.ToString("00")
                                + "~" + NextInv.Hour.ToString("00") + ":" + NextInv.Minute.ToString("00");

                            // 取得 t1~t2 時的產能
                            // (如果 19:00 檢測，則算入 19:00~20:00 時間區段)
                            string filter_t12 = DfDataName.DATE_TIME + " >=" + @"'" + t1 + @"'" + " and " + DfDataName.DATE_TIME + "<" + @"'" + t2 + @"'";//"DateTime>=" + @"'" + DP_StartTime.Value + @"'" + " and DateTime<=" + @"'" + DP_EndTime.Value + @"'";
                            Lt_fDtb_Days[iDay].DefaultView.RowFilter = filter_t12;

                            // 計數 t1~t2 的數量
                            int iTOTAL = 0, iOK = 0, iNG = 0;
                            foreach (DataRowView drv in Lt_fDtb_Days[iDay].DefaultView)
                            {
                                string RESULT = (string)drv.Row["RESULT"];

                                if (RESULT.Equals("OK"))
                                    iOK++;
                                else
                                    iNG++;
                            }

                            double dYIELD = 0.0;
                            iTOTAL = iOK + iNG;
                            if (iTOTAL != 0)
                                dYIELD = Math.Round(((double)iOK / (double)iTOTAL) * 100.0, 2);

                            dRowByHourInv[DfSubStaticTitle.TOTAL] = iTOTAL;
                            dRowByHourInv[DfSubStaticTitle.YIELD] = dYIELD;
                            dRowByHourInv[DfSubStaticTitle.OK] = iOK;
                            dRowByHourInv[DfSubStaticTitle.NG] = iNG;
                            dRowByHourInv[DfSubStaticTitle.SHIFT] = (ddd == (int)enumShift.DAY) ? DfShift.Day : DfShift.Night;//enumShift.DAY;

                            Lt_fDtbINv[iDay].Rows.Add(dRowByHourInv);
                        }
                    }

                    iDay++;
                }

                // 統計 指定時間 -全部/早/晚產能
                DataTable dtSummary = new DataTable("dtSummary");
                dtSummary.Columns.Add(DfSubStaticTitle.Item, typeof(string));
                dtSummary.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int)); //dtTotal.Columns.Add("總數量", typeof(int));
                dtSummary.Columns.Add(DfSubStaticTitle.OK, typeof(int));
                dtSummary.Columns.Add(DfSubStaticTitle.NG, typeof(int));
                dtSummary.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));

                ClS_PROInfoNum P_ALL = new ClS_PROInfoNum();
                ClS_PROInfoNum P_DAY = new ClS_PROInfoNum();
                ClS_PROInfoNum P_NIGHT = new ClS_PROInfoNum();

                foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
                {
                    fDtbInv.DefaultView.RowFilter = string.Empty;

                    // 所有天數的 生產加總
                    P_ALL.Total += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_ALL.OK += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_ALL.NG += Convert.ToInt32(fDtbInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    // 所有天數的 日班加總
                    string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                    P_DAY.Total += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_DAY.OK += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_DAY.NG += Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    fDtbInv.DefaultView.RowFilter = string.Empty;
                    // 所有天數 的 晚班加總
                    ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbNightInv = fDtbInv.DefaultView.ToTable();
                    P_NIGHT.Total += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_NIGHT.OK += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_NIGHT.NG += Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                }

                DataRow dROW_Static_ALL = dtSummary.NewRow();
                dROW_Static_ALL[DfSubStaticTitle.Item] = "全日";
                dROW_Static_ALL[DfSubStaticTitle.TOTAL] = P_ALL.Total;
                dROW_Static_ALL[DfSubStaticTitle.OK] = P_ALL.OK;
                dROW_Static_ALL[DfSubStaticTitle.NG] = P_ALL.NG;
                dROW_Static_ALL[DfSubStaticTitle.YIELD] = Math.Round(((double)P_ALL.OK / (double)P_ALL.Total) * 100.0, 2);
                dtSummary.Rows.Add(dROW_Static_ALL);

                DataRow dROW_Static_DAY = dtSummary.NewRow();
                dROW_Static_DAY[DfSubStaticTitle.Item] = "早班";
                dROW_Static_DAY[DfSubStaticTitle.TOTAL] = P_DAY.Total;
                dROW_Static_DAY[DfSubStaticTitle.OK] = P_DAY.OK;
                dROW_Static_DAY[DfSubStaticTitle.NG] = P_DAY.NG;
                dROW_Static_DAY[DfSubStaticTitle.YIELD] = Math.Round(((double)P_DAY.OK / (double)P_DAY.Total) * 100.0, 2);
                dtSummary.Rows.Add(dROW_Static_DAY);

                DataRow dROW_Static_NIGHT = dtSummary.NewRow();
                dROW_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
                dROW_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_NIGHT.Total;
                dROW_Static_NIGHT[DfSubStaticTitle.OK] = P_NIGHT.OK;
                dROW_Static_NIGHT[DfSubStaticTitle.NG] = P_NIGHT.NG;
                dROW_Static_NIGHT[DfSubStaticTitle.YIELD] = Math.Round(((double)P_NIGHT.OK / (double)P_NIGHT.Total) * 100.0, 2);
                dtSummary.Rows.Add(dROW_Static_NIGHT);

                // 統計 每日的產能 (早|晚)
                DataTable dtbSummaryInv = new DataTable("dtbSummaryInv");
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.Date, typeof(DateTime));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.TOTAL, typeof(string));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.OK, typeof(string));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.NG, typeof(string));
                dtbSummaryInv.Columns.Add(DfSubStaticTitle.YIELD, typeof(string));

                foreach (DataTable fDtbInv in Lt_fDtbINv) // 遍歷每日的生產計數           
                {
                    DataRow DRowByDay = dtbSummaryInv.NewRow();
                    // 日期
                    DRowByDay[DfSubStaticTitle.Date] = Convert.ToDateTime(fDtbInv.TableName);
                    // 當日 -早班數據
                    string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbDayInv = fDtbInv.DefaultView.ToTable();
                    int Days_TOTAL = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    int Days_OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    int Days_NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                    double Days_YIELD = (Days_TOTAL != 0) ? Math.Round(((double)Days_OK / (double)Days_TOTAL) * 100.0, 2) : 0.0;

                    // 當日 -晚班數據
                    ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                    fDtbInv.DefaultView.RowFilter = ShiftFilter;
                    fDtbDayInv = fDtbInv.DefaultView.ToTable();
                    int Night_TOTAL = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    int Night_OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    int Night_NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));
                    double Night_YIELD = (Night_TOTAL != 0) ? Math.Round(((double)Night_OK / (double)Night_TOTAL) * 100.0, 2) : 0.0;

                    // 全日良率
                    double _YIELD = Math.Round(((double)(Days_OK + Night_OK) / (double)(Days_TOTAL + Night_TOTAL)) * 100.0, 2);

                    // 代入
                    DRowByDay[DfSubStaticTitle.TOTAL] = (Days_TOTAL + Night_TOTAL).ToString() + " { " + "早:" + Days_TOTAL.ToString() + " | " + "晚:" + Night_TOTAL.ToString() + " } ";// 總數量
                    DRowByDay[DfSubStaticTitle.OK] = (Days_OK + Night_OK).ToString() + " { " + "早:" + Days_OK.ToString() + " | " + "晚:" + Night_OK.ToString() + " } ";// OK數量
                    DRowByDay[DfSubStaticTitle.NG] = (Days_NG + Night_NG).ToString() + " { " + "早:" + Days_NG.ToString() + " | " + "晚:" + Night_NG.ToString() + " } ";// NG數量
                    DRowByDay[DfSubStaticTitle.YIELD] = _YIELD.ToString() + " { " + "早:" + Days_YIELD.ToString() + " | " + "晚:" + Night_YIELD.ToString() + " } ";// 良率

                    dtbSummaryInv.Rows.Add(DRowByDay);
                }


                //// 顯示 統計結果
                tbc_Static.Controls.Clear();
                // 加入 總統計 tabPage
                TabPage tp_Static_ALL = new TabPage();
                tp_Static_ALL.Text = "統計";
                tbc_Static.Controls.Add(tp_Static_ALL);
                Fm_SUbProStatic fStatic_ALL;
                fStatic_ALL = new Fm_SUbProStatic()
                {
                    TopLevel = false,
                    Parent = tp_Static_ALL,
                    Left = 0,
                    Top = 0,
                    Dock = DockStyle.Fill,
                };

                // 代入日期區間
                fStatic_ALL.lbl_Range_Year.Text = fdStartTime.Year.ToString() + "年";
                fStatic_ALL.lbl_Range_Date.Text = fdStartTime.Month.ToString() + "月" + fdStartTime.Day.ToString() + "日" + " ~ " + fdEndTime.Month.ToString() + "月" + fdEndTime.Day.ToString() + "日";

                // 代入資料
                fStatic_ALL.dgv_Summery.Columns.Clear();
                fStatic_ALL.dgv_Summery.AutoResizeColumns();
                fStatic_ALL.dgv_Summery.AutoResizeRows();
                fStatic_ALL.dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                fStatic_ALL.dgv_Summery.DataSource = dtSummary;
                fStatic_ALL.Show();

                // 代入細項資料
                fStatic_ALL.dgv_StaticInv.Columns.Clear();
                fStatic_ALL.dgv_StaticInv.AutoResizeColumns();
                fStatic_ALL.dgv_StaticInv.AutoResizeRows();
                fStatic_ALL.dgv_StaticInv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                fStatic_ALL.dgv_StaticInv.DataSource = dtbSummaryInv;
                fStatic_ALL.Show();

                //**********************
                // 統計 指定時間 -全部/早/晚產能

                ClS_PROInfoNum P_Sub_ALL = new ClS_PROInfoNum();
                ClS_PROInfoNum P_Sub_DAY = new ClS_PROInfoNum();
                ClS_PROInfoNum P_Sub_NIGHT = new ClS_PROInfoNum();
                //

                // 加入 每日統計 tabPage
                TabPage[] tp_StaticByDays = new TabPage[Lt_fDtbINv.Count];
                Fm_SUbProStatic[] fStaticByDays = new Fm_SUbProStatic[Lt_fDtbINv.Count];
                iDay = 0;
                foreach (DataTable fDtbINv in Lt_fDtbINv)
                {
                    // 取得 日期
                    DateTime dt = Convert.ToDateTime(fDtbINv.TableName);

                    tp_StaticByDays[iDay] = new TabPage();
                    tp_StaticByDays[iDay].Text = dt.Month.ToString() + "/" + dt.Day.ToString();
                    tbc_Static.Controls.Add(tp_StaticByDays[iDay]);
                    fStaticByDays[iDay] = new Fm_SUbProStatic()
                    {
                        TopLevel = false,
                        Parent = tp_StaticByDays[iDay],
                        Left = 0,
                        Top = 0,
                        Dock = DockStyle.Fill,
                    };

                    // 代入日期
                    fStaticByDays[iDay].lbl_Range_Year.Text = dt.Year.ToString() + "年";
                    fStaticByDays[iDay].lbl_Range_Date.Text = dt.Month.ToString() + "月" + dt.Day.ToString() + "日";


                    // 代入 Raw 資料
                    fDtbINv.DefaultView.RowFilter = string.Empty;
                    fStaticByDays[iDay].dgv_StaticInv.Columns.Clear();
                    DataTable fDtbInv_View = fDtbINv.DefaultView.ToTable();
                    fStaticByDays[iDay].dgv_StaticInv.AutoResizeColumns();
                    fStaticByDays[iDay].dgv_StaticInv.AutoResizeRows();
                    fStaticByDays[iDay].dgv_StaticInv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    fStaticByDays[iDay].dgv_StaticInv.DataSource = fDtbInv_View;


                    //
                    DataTable dtSummaryInv = new DataTable("dtSummaryInv");
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.Item, typeof(string));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.TOTAL, typeof(int));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.OK, typeof(int));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.NG, typeof(int));
                    dtSummaryInv.Columns.Add(DfSubStaticTitle.YIELD, typeof(double));


                    // 當日的 生產加總
                    P_Sub_ALL.Total = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_Sub_ALL.OK = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_Sub_ALL.NG = Convert.ToInt32(fDtbINv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    // 當日的 日班加總
                    string ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Day + @"'";
                    fDtbINv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbDayInv = fDtbINv.DefaultView.ToTable();
                    P_Sub_DAY.Total = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_Sub_DAY.OK = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_Sub_DAY.NG = Convert.ToInt32(fDtbDayInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    fDtbINv.DefaultView.RowFilter = string.Empty;
                    // 當日的 晚班加總
                    ShiftFilter = DfSubStaticTitle.SHIFT + @" = '" + DfShift.Night + @"'";
                    fDtbINv.DefaultView.RowFilter = ShiftFilter;
                    DataTable fDtbNightInv = fDtbINv.DefaultView.ToTable();
                    P_Sub_NIGHT.Total = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.TOTAL + "]" + ")", string.Empty));
                    P_Sub_NIGHT.OK = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.OK + "]" + ")", string.Empty));
                    P_Sub_NIGHT.NG = Convert.ToInt32(fDtbNightInv.Compute("Sum(" + "[" + DfSubStaticTitle.NG + "]" + ")", string.Empty));

                    //
                    DataRow dROW_Sub_Static_ALL = dtSummaryInv.NewRow();
                    dROW_Sub_Static_ALL[DfSubStaticTitle.Item] = "全天";
                    dROW_Sub_Static_ALL[DfSubStaticTitle.TOTAL] = P_Sub_ALL.Total;
                    dROW_Sub_Static_ALL[DfSubStaticTitle.OK] = P_Sub_ALL.OK;
                    dROW_Sub_Static_ALL[DfSubStaticTitle.NG] = P_Sub_ALL.NG;
                    dROW_Sub_Static_ALL[DfSubStaticTitle.YIELD] = (P_Sub_ALL.Total != 0) ? Math.Round(((double)P_Sub_ALL.OK / (double)P_Sub_ALL.Total) * 100.0, 2) : 0;
                    dtSummaryInv.Rows.Add(dROW_Sub_Static_ALL);

                    DataRow dROW_Sub_Static_DAY = dtSummaryInv.NewRow();
                    dROW_Sub_Static_DAY[DfSubStaticTitle.Item] = "早班";
                    dROW_Sub_Static_DAY[DfSubStaticTitle.TOTAL] = P_Sub_DAY.Total;
                    dROW_Sub_Static_DAY[DfSubStaticTitle.OK] = P_Sub_DAY.OK;
                    dROW_Sub_Static_DAY[DfSubStaticTitle.NG] = P_Sub_DAY.NG;
                    dROW_Sub_Static_DAY[DfSubStaticTitle.YIELD] = (P_Sub_DAY.Total != 0) ? Math.Round(((double)P_Sub_DAY.OK / (double)P_Sub_DAY.Total) * 100.0, 2) : 0;
                    dtSummaryInv.Rows.Add(dROW_Sub_Static_DAY);

                    DataRow dROW_Sub_Static_NIGHT = dtSummaryInv.NewRow();
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.Item] = "晚班";
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.TOTAL] = P_Sub_NIGHT.Total;
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.OK] = P_Sub_NIGHT.OK;
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.NG] = P_Sub_NIGHT.NG;
                    dROW_Sub_Static_NIGHT[DfSubStaticTitle.YIELD] = (P_Sub_NIGHT.Total != 0) ? Math.Round(((double)P_Sub_NIGHT.OK / (double)P_Sub_NIGHT.Total) * 100.0, 2) : 0;
                    dtSummaryInv.Rows.Add(dROW_Sub_Static_NIGHT);

                    // 代入 時間間隔 產能資料
                    fStaticByDays[iDay].dgv_Summery.Columns.Clear();
                    fStaticByDays[iDay].dgv_Summery.AutoResizeColumns();
                    fStaticByDays[iDay].dgv_Summery.AutoResizeRows();
                    fStaticByDays[iDay].dgv_Summery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    fStaticByDays[iDay].dgv_Summery.DataSource = dtSummaryInv;
                    fStaticByDays[iDay].Show();

                    iDay++;
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
                return;
            }
            this.Cursor = Cursors.Default;
        }

        private void btn_Find_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                // 預設
                DP_StartTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DP_EndTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

                LOad();
            }
        }
    }
}
