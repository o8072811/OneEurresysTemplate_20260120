using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneEuresysTemplate
{
    public enum enumShift { NONE = 0, DAY, NIGHT }
    public class DfDataName
    {
        public static string ID = "ID";
        public static string DATE_TIME = "DATE_TIME";
        public static string RESULT = "RESULT";
    }

    public class DfSubStaticTitle
    {
        public const string Item = "統計";
        public const string TIME = "時間";
        public const string Date = "日期";
        public const string TOTAL = "總數量";
        public const string OK = "OK";
        public const string NG = "NG";
        public const string YIELD = "良率%";
        public const string SHIFT = "班別";
    }
    public class DfShift
    {
        public const string Day = "早班";
        public const string Night = "晚班";
    }
    /// <summary>
    /// 總產能/日產能/早晚班產能
    /// </summary>
    public class ClS_PROInfoNum
    {
        public int Total, OK, NG;
        public double Yield;
        public ClS_PROInfoNum()
        {
            Total = 0;
            OK = 0;
            NG = 0;
            Yield = 0.0;
        }
    }
    /// <summary>
    /// 每 時間 間隔 的 產能
    /// </summary>
    public class ClS_PROInfoRawNum
    {
        public DateTime t1, t2;
        public ClS_PROInfoNum Raw;
        public ClS_PROInfoRawNum()
        {
            Raw = new ClS_PROInfoNum();
        }
    }
}
