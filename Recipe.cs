using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneEuresysTemplate
{
    [Serializable]
    public class ProStats
    {
      public int TotalCount, OKCount, NGCount;
    }
    public class IDCompare
    {
      public bool Checked = true;
    }
    public class InsideInspect
    {
        public bool Checked = true;
    }
    public class Chipping
    {
        public bool Enable = false;
        public double DefectArea = 40;
        public double DefectLength = 0.25;
        public bool[] chkCornerChipEnable;
        public double[] MaxCornerArea;

        // 假缺口排除
        public bool FakeChippingCheckUse;
        public double FakeHeight;
        public Chipping()
        {
            MaxCornerArea = new double[4] { 10.0, 10.0, 10.0, 10.0 };
            chkCornerChipEnable = new bool[4] { true, false, false, true };
            FakeHeight = 15.0;
        }
   }

    //暗場 新參數-top
     public class Chipping2
    {
        public double Chipping_Width;
        public double Chipping_Height;

        public int IsDetect_AA_UP;
        public int IsDetect_AA_BOTTOM;
        public int IsDetect_AA_LEFT;
        public int IsDetect_AA_UL_HYP;
        public int IsDetect_AA_BL_HYP;

        public int IsDetect_GLASS_UR_HOR;
        public int IsDetect_GLASS_UR_HYP;
        public int IsDetect_GLASS_UR_VER;

        public int IsDetect_GLASS_BR_HOR;
        public int IsDetect_GLASS_BR_HYP;
        public int IsDetect_GLASS_BR_VER;

        public Chipping2()
        {
            Chipping_Width = 0.55;
            Chipping_Height = 0.55;

            IsDetect_AA_UP = 1;
            IsDetect_AA_BOTTOM = 1;
            IsDetect_AA_LEFT = 1;
            IsDetect_AA_UL_HYP = 1;
            IsDetect_AA_BL_HYP = 1;

            IsDetect_GLASS_UR_HOR = 1;
            IsDetect_GLASS_UR_HYP = 1;
            IsDetect_GLASS_UR_VER = 1;

            IsDetect_GLASS_BR_HOR = 1;
            IsDetect_GLASS_BR_HYP = 1;
            IsDetect_GLASS_BR_VER = 1;
        }
    }
     
    //暗場 新參數-bottom

    [Serializable]
    public class Bali
    {
        public bool Enable { get; set; } = false;
        public double DefectArea { get; set; } = 40;
    }

    [Serializable]
    public class General
    {
        public bool IsLightBackground { get; set; } = true;
        public double PixelSize { get; set; } = 1.0;
        public double EdgeInspRange { get; set; } = 10700;
        public bool IsFlipColumn { get; set; } = true;
        public bool IsFlipRow { get; set; } = true;
        public bool IsCommunicate { get; set; } = false;
    }
    [Serializable]
    public class Recipe
    {
        public ProStats ProStats { get; private set; } = new ProStats();
        public IDCompare IDCompare { get; private set; } = new IDCompare();
        public InsideInspect InsideInspect { get; private set; } = new InsideInspect(); 
        public Chipping Chipping { get; private set; } = new Chipping();
        public Bali Bali { get; private set; } = new Bali();
        public General General { get; private set; } = new General();

        // - 暗場 新參數 -top
        public Chipping2 Chipping2 { get; private set; } = new Chipping2();
        // - 暗場 新參數 -bottom

        public void Create()
        {
            ProStats = new ProStats();
            IDCompare = new IDCompare();
            Chipping = new Chipping();
            Bali = new Bali();
            General = new General();

            // - 暗場 新參數 -top
            Chipping2 = new Chipping2();
        // - 暗場 新參數 -bottom
        }

        public static Recipe Load(string fileName)
        {
            Recipe rcp = Utilities.JsonDeserialize<Recipe>(fileName);
            return rcp;
        }

        public void Save(string fileName)
        {
            Utilities.JsonSerialize(fileName, this);
        }
    }
}