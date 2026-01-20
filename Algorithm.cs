using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneEuresysTemplate
{
    public class Algorithm
    {
        static Algorithm _instance;
        public static Algorithm Instance
        {
            get { return _instance ?? (new Algorithm()); }
        }

        HTuple hv__hwinbuf = new HTuple();
        //static bool open_draw_winbuf_1st = true;
        public const double drawImgScale = 0.5;//0.125;

        // Procedures 
        // Local procedures 
        public void DetectCorner(HObject ho_Image, HObject ho_ROI, out HObject ho_ContH,
            out HObject ho_ContV, out HObject ho_ContS, out HObject ho_RegCorner, HTuple hv_CaseC,
            out HTuple hv_RowC, out HTuple hv_ColC, out HTuple hv_DistH, out HTuple hv_DistV,
            out HTuple hv_DistS, out HTuple hv_Area, out HTuple hv_Status)
        {




            // Local iconic variables 

            HObject ho_ImageReduced = null, ho_ImagePart = null;
            HObject ho_bgRegion = null, ho_RegionOpening = null, ho_bgCandidate = null;
            HObject ho_bgReg = null, ho_bgRegFillUp = null, ho_ImagePart2 = null;
            HObject ho_RegShadow = null, ho_ImagePart3 = null, ho_Region = null;
            HObject ho_RegionOpening1 = null, ho_ConnectedRegions1 = null;
            HObject ho_RegionFillUp1 = null, ho_SelectedRegions1 = null;
            HObject ho_DispBottomLine = null, ho_Rectangle = null, ho_ImageReduced1 = null;
            HObject ho_Region1 = null, ho_Regions = null, ho_SelectedRegions = null;
            HObject ho_RegionUnion = null, ho_RegionFillUp = null, ho_ConnectedRegions = null;
            HObject ho_RegionPanel = null, ho_ContoursOrtho = null, ho_ContourOrtho = null;
            HObject ho_RegionLines1 = null, ho_RegionLines2 = null, ho_ContoursSlide = null;
            HObject ho_ContourSlide = null, ho_ContAll = null, ho_RegAll = null;

            // Local control variables 

            HTuple hv_Row2 = new HTuple(), hv_Col = new HTuple();
            HTuple hv_RowO = new HTuple(), hv_ColO = new HTuple();
            HTuple hv_RowTmp = new HTuple(), hv_ColTmp = new HTuple();
            HTuple hv_LineH = new HTuple(), hv_LineV = new HTuple();
            HTuple hv_P1 = new HTuple(), hv_P2 = new HTuple(), hv_P3 = new HTuple();
            HTuple hv_P4 = new HTuple(), hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Index1 = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_MetroH = new HTuple();
            HTuple hv_MetroV = new HTuple(), hv_RowHV = new HTuple();
            HTuple hv_ColHV = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_SlideWidth = new HTuple(), hv_LineIR = new HTuple();
            HTuple hv_LineIC = new HTuple(), hv_RAngle = new HTuple();
            HTuple hv_HomMat2DIdentity = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_Qx = new HTuple(), hv_Qy = new HTuple(), hv_SlideHandle = new HTuple();
            HTuple hv_MetroS = new HTuple(), hv_RowHS = new HTuple();
            HTuple hv_ColHS = new HTuple(), hv_RowVS = new HTuple();
            HTuple hv_ColVS = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_PointOrder = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ContH);
            HOperatorSet.GenEmptyObj(out ho_ContV);
            HOperatorSet.GenEmptyObj(out ho_ContS);
            HOperatorSet.GenEmptyObj(out ho_RegCorner);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_bgRegion);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_bgCandidate);
            HOperatorSet.GenEmptyObj(out ho_bgReg);
            HOperatorSet.GenEmptyObj(out ho_bgRegFillUp);
            HOperatorSet.GenEmptyObj(out ho_ImagePart2);
            HOperatorSet.GenEmptyObj(out ho_RegShadow);
            HOperatorSet.GenEmptyObj(out ho_ImagePart3);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_DispBottomLine);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionPanel);
            HOperatorSet.GenEmptyObj(out ho_ContoursOrtho);
            HOperatorSet.GenEmptyObj(out ho_ContourOrtho);
            HOperatorSet.GenEmptyObj(out ho_RegionLines1);
            HOperatorSet.GenEmptyObj(out ho_RegionLines2);
            HOperatorSet.GenEmptyObj(out ho_ContoursSlide);
            HOperatorSet.GenEmptyObj(out ho_ContourSlide);
            HOperatorSet.GenEmptyObj(out ho_ContAll);
            HOperatorSet.GenEmptyObj(out ho_RegAll);
            hv_RowC = new HTuple();
            hv_ColC = new HTuple();
            hv_DistH = new HTuple();
            hv_DistV = new HTuple();
            hv_DistS = new HTuple();
            hv_Area = new HTuple();
            hv_Status = new HTuple();
            try
            {
                hv_Status.Dispose();
                hv_Status = -1;
                hv_DistH.Dispose();
                hv_DistH = -1;
                hv_DistV.Dispose();
                hv_DistV = -1;
                hv_DistS.Dispose();
                hv_DistS = -1;
                hv_Area.Dispose();
                hv_Area = -1;
                try
                {
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                    ho_ImagePart.Dispose();
                    HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart);

                    //* 濾除背景小雜點（避免擬合到雜點）
                    ho_bgRegion.Dispose();
                    HOperatorSet.Threshold(ho_ImagePart, out ho_bgRegion, 0, 15);
                    ho_RegionOpening.Dispose();
                    HOperatorSet.OpeningRectangle1(ho_bgRegion, out ho_RegionOpening, 3, 3);
                    ho_bgCandidate.Dispose();
                    HOperatorSet.Connection(ho_RegionOpening, out ho_bgCandidate);
                    ho_bgReg.Dispose();
                    HOperatorSet.SelectShapeStd(ho_bgCandidate, out ho_bgReg, "max_area", 70);
                    ho_bgRegFillUp.Dispose();
                    HOperatorSet.FillUp(ho_bgReg, out ho_bgRegFillUp);
                    ho_ImagePart2.Dispose();
                    HOperatorSet.PaintRegion(ho_bgRegFillUp, ho_ImagePart, out ho_ImagePart2,
                        0, "fill");



                    if ((int)((new HTuple(hv_CaseC.TupleEqual(1))).TupleOr(new HTuple(hv_CaseC.TupleEqual(
                        2)))) != 0)
                    {
                        //* 濾除左側導角陰影
                        ho_RegShadow.Dispose();
                        HOperatorSet.Threshold(ho_ImagePart2, out ho_RegShadow, 0, 90);
                        ho_ImagePart3.Dispose();
                        HOperatorSet.PaintRegion(ho_RegShadow, ho_ImagePart2, out ho_ImagePart3,
                            0, "fill");
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(3))) != 0)
                    {
                        //* 濾除右下側顯示區水平方向陰影
                        ho_Region.Dispose();
                        HOperatorSet.Threshold(ho_ImagePart2, out ho_Region, 190, 255);
                        ho_RegionOpening1.Dispose();
                        HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening1, 5, 5);
                        ho_ConnectedRegions1.Dispose();
                        HOperatorSet.Connection(ho_RegionOpening1, out ho_ConnectedRegions1);
                        ho_RegionFillUp1.Dispose();
                        HOperatorSet.FillUp(ho_ConnectedRegions1, out ho_RegionFillUp1);
                        ho_SelectedRegions1.Dispose();
                        HOperatorSet.SelectShapeStd(ho_RegionFillUp1, out ho_SelectedRegions1,
                            "max_area", 70);
                        ho_DispBottomLine.Dispose();
                        GenRegRectLineXld(ho_SelectedRegions1, out ho_DispBottomLine, "bottom",
                            "fitting");
                        hv_Row2.Dispose(); hv_Col.Dispose();
                        HOperatorSet.GetContourXld(ho_DispBottomLine, out hv_Row2, out hv_Col);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Rectangle.Dispose();
                            HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row2.TupleSelect(0), hv_Col.TupleSelect(
                                0), (hv_Row2.TupleSelect(0)) + 30, hv_Col.TupleSelect(1));
                        }
                        ho_ImageReduced1.Dispose();
                        HOperatorSet.ReduceDomain(ho_ImagePart2, ho_Rectangle, out ho_ImageReduced1
                            );
                        ho_Region1.Dispose();
                        HOperatorSet.Threshold(ho_ImageReduced1, out ho_Region1, 0, 90);
                        ho_ImagePart3.Dispose();
                        HOperatorSet.PaintRegion(ho_Region1, ho_ImagePart2, out ho_ImagePart3,
                            0, "fill");
                    }
                    else
                    {
                        //* 右側上方無陰影問題
                        ho_ImagePart3.Dispose();
                        HOperatorSet.CopyImage(ho_ImagePart2, out ho_ImagePart3);
                    }



                    //紀錄從crop造成的位移，讓HObject之後轉回全域座標
                    hv_RowO.Dispose(); hv_ColO.Dispose(); hv_RowTmp.Dispose(); hv_ColTmp.Dispose();
                    HOperatorSet.SmallestRectangle1(ho_ROI, out hv_RowO, out hv_ColO, out hv_RowTmp,
                        out hv_ColTmp);

                    //Find Measurement References
                    ho_Regions.Dispose();
                    HOperatorSet.AutoThreshold(ho_ImagePart3, out ho_Regions, 2);
                    ho_SelectedRegions.Dispose();
                    HOperatorSet.SelectGray(ho_Regions, ho_ImagePart3, out ho_SelectedRegions,
                        "mean", "and", 128, 255);
                    ho_RegionUnion.Dispose();
                    HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                    ho_RegionFillUp.Dispose();
                    HOperatorSet.FillUp(ho_RegionUnion, out ho_RegionFillUp);
                    //opening_rectangle1 (RegionFillUp, Rectangle, 10, 10)

                    ho_ConnectedRegions.Dispose();
                    HOperatorSet.Connection(ho_RegionFillUp, out ho_ConnectedRegions);
                    ho_RegionPanel.Dispose();
                    HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_RegionPanel, "max_area",
                        70);




                    hv_LineH.Dispose();
                    hv_LineH = new HTuple();
                    hv_LineV.Dispose();
                    hv_LineV = new HTuple();
                    hv_P1.Dispose(); hv_P2.Dispose(); hv_P3.Dispose(); hv_P4.Dispose();
                    RE1P(ho_RegionPanel, out hv_P1, out hv_P2, out hv_P3, out hv_P4);
                    if ((int)(new HTuple(hv_CaseC.TupleEqual(0))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P1, hv_P2);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P4, hv_P1);
                        }
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(1))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P1, hv_P2);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P2, hv_P3);
                        }
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(2))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P3, hv_P4);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P2, hv_P3);
                        }
                    }
                    else if ((int)(new HTuple(hv_CaseC.TupleEqual(3))) != 0)
                    {
                        hv_LineH.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineH = new HTuple();
                            hv_LineH = hv_LineH.TupleConcat(hv_P3, hv_P4);
                        }
                        hv_LineV.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_LineV = new HTuple();
                            hv_LineV = hv_LineV.TupleConcat(hv_P4, hv_P1);
                        }
                    }


                    //gen_cross_contour_xld (Cross1, P1[0], P1[1], 60, 0.785398)
                    //gen_cross_contour_xld (Cross2, P2[0], P2[1], 60, 0.785398)
                    //gen_cross_contour_xld (Cross3, P3[0], P3[1], 60, 0.785398)
                    //gen_cross_contour_xld (Cross4, P4[0], P4[1], 60, 0.785398)

                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_ImagePart3, out hv_Width, out hv_Height);
                    hv_MetrologyHandle.Dispose();
                    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);

                    //第一條，找水平
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Index.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineH.TupleSelect(
                            0), hv_LineH.TupleSelect(1), hv_LineH.TupleSelect(2), hv_LineH.TupleSelect(
                            3), 40, 5, 1, 40, ((new HTuple("min_score")).TupleConcat("measure_transition")).TupleConcat(
                            "measure_select"), ((new HTuple(0.1)).TupleConcat("negative")).TupleConcat(
                            "last"), out hv_Index);
                    }
                    //add_metrology_object_line_measure (MetrologyHandle, LineH[0], LineH[1], LineH[2], LineH[3], 40, 5, 1, 40, ['min_score','measure_transition','measure_select'], [0.1, 'negative', 'last'], Index)
                    //第二條，找垂直
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Index1.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_LineV.TupleSelect(
                            0), hv_LineV.TupleSelect(1), hv_LineV.TupleSelect(2), hv_LineV.TupleSelect(
                            3), 40, 5, 1, 30, ((new HTuple("min_score")).TupleConcat("measure_select")).TupleConcat(
                            "measure_transition"), ((new HTuple(0.4)).TupleConcat("last")).TupleConcat(
                            "negative"), out hv_Index1);
                    }

                    HOperatorSet.ApplyMetrologyModel(ho_ImagePart3, hv_MetrologyHandle);
                    ho_ContoursOrtho.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_ContoursOrtho, hv_MetrologyHandle,
                        "all", "all", out hv_Row, out hv_Column);
                    ho_ContourOrtho.Dispose();
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_ContourOrtho, hv_MetrologyHandle,
                        "all", "all", 1.5);
                    hv_MetroH.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, 0, "all", "result_type",
                        (((new HTuple("row_begin")).TupleConcat("column_begin")).TupleConcat(
                        "row_end")).TupleConcat("column_end"), out hv_MetroH);
                    hv_MetroV.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, 1, "all", "result_type",
                        (((new HTuple("row_begin")).TupleConcat("column_begin")).TupleConcat(
                        "row_end")).TupleConcat("column_end"), out hv_MetroV);

                    //HV交點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowHV.Dispose(); hv_ColHV.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_MetroH.TupleSelect(0), hv_MetroH.TupleSelect(
                            1), hv_MetroH.TupleSelect(2), hv_MetroH.TupleSelect(3), hv_MetroV.TupleSelect(
                            0), hv_MetroV.TupleSelect(1), hv_MetroV.TupleSelect(2), hv_MetroV.TupleSelect(
                            3), out hv_RowHV, out hv_ColHV, out hv_IsOverlapping);
                    }
                    //output到全域座標
                    hv_RowC.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowC = hv_RowHV + hv_RowO;
                    }
                    hv_ColC.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColC = hv_ColHV + hv_ColO;
                    }
                    //斜邊找兩線交點轉45度

                    hv_SlideWidth.Dispose();
                    hv_SlideWidth = 25;
                    hv_LineIR.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineIR = new HTuple();
                        hv_LineIR = hv_LineIR.TupleConcat(hv_RowHV, hv_RowHV);
                    }
                    hv_LineIC.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineIC = new HTuple();
                        hv_LineIC = hv_LineIC.TupleConcat(hv_ColHV - (hv_SlideWidth / 2));
                        hv_LineIC = hv_LineIC.TupleConcat(hv_ColHV + (hv_SlideWidth / 2));
                    }
                    hv_RAngle.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RAngle = (((hv_CaseC + 3) % 4) * 90) + 45;
                    }
                    hv_HomMat2DIdentity.Dispose();
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2DRotate.Dispose();
                        HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, hv_RAngle.TupleRad(), hv_RowHV,
                            hv_ColHV, out hv_HomMat2DRotate);
                    }
                    hv_Qx.Dispose(); hv_Qy.Dispose();
                    HOperatorSet.AffineTransPoint2d(hv_HomMat2DRotate, hv_LineIR, hv_LineIC,
                        out hv_Qx, out hv_Qy);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionLines1.Dispose();
                        HOperatorSet.GenRegionLine(out ho_RegionLines1, hv_LineIR.TupleSelect(0),
                            hv_LineIC.TupleSelect(0), hv_LineIR.TupleSelect(1), hv_LineIC.TupleSelect(
                            1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionLines2.Dispose();
                        HOperatorSet.GenRegionLine(out ho_RegionLines2, hv_Qx.TupleSelect(0), hv_Qy.TupleSelect(
                            0), hv_Qx.TupleSelect(1), hv_Qy.TupleSelect(1));
                    }

                    hv_SlideHandle.Dispose();
                    HOperatorSet.CreateMetrologyModel(out hv_SlideHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_SlideHandle, hv_Width, hv_Height);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Index.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_SlideHandle, hv_Qx.TupleSelect(
                            0), hv_Qy.TupleSelect(0), hv_Qx.TupleSelect(1), hv_Qy.TupleSelect(1),
                            20, 5, 1.5, 15, (((new HTuple("min_score")).TupleConcat("num_measures")).TupleConcat(
                            "measure_select")).TupleConcat("measure_transition"), (((new HTuple(0.1)).TupleConcat(
                            10)).TupleConcat("first")).TupleConcat("positive"), out hv_Index);
                    }
                    HOperatorSet.SetMetrologyObjectParam(hv_SlideHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.ApplyMetrologyModel(ho_ImagePart3, hv_SlideHandle);

                    ho_ContoursSlide.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_ContoursSlide, hv_SlideHandle,
                        "all", "all", out hv_Row, out hv_Column);
                    ho_ContourSlide.Dispose();
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_ContourSlide, hv_SlideHandle,
                        "all", "all", 1.5);
                    hv_MetroS.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_SlideHandle, 0, "all", "result_type",
                        (((new HTuple("row_begin")).TupleConcat("column_begin")).TupleConcat(
                        "row_end")).TupleConcat("column_end"), out hv_MetroS);


                    //HS交點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowHS.Dispose(); hv_ColHS.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_MetroH.TupleSelect(0), hv_MetroH.TupleSelect(
                            1), hv_MetroH.TupleSelect(2), hv_MetroH.TupleSelect(3), hv_MetroS.TupleSelect(
                            0), hv_MetroS.TupleSelect(1), hv_MetroS.TupleSelect(2), hv_MetroS.TupleSelect(
                            3), out hv_RowHS, out hv_ColHS, out hv_IsOverlapping);
                    }
                    //VS交點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowVS.Dispose(); hv_ColVS.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_MetroS.TupleSelect(0), hv_MetroS.TupleSelect(
                            1), hv_MetroS.TupleSelect(2), hv_MetroS.TupleSelect(3), hv_MetroV.TupleSelect(
                            0), hv_MetroV.TupleSelect(1), hv_MetroV.TupleSelect(2), hv_MetroV.TupleSelect(
                            3), out hv_RowVS, out hv_ColVS, out hv_IsOverlapping);
                    }

                    //產生展示線(+O的距離是為了畫上原圖；)

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContH.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContH, ((hv_RowHV + hv_RowO)).TupleConcat(
                            hv_RowHS + hv_RowO), ((hv_ColHV + hv_ColO)).TupleConcat(hv_ColHS + hv_ColO));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContV.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContV, ((hv_RowHV + hv_RowO)).TupleConcat(
                            hv_RowVS + hv_RowO), ((hv_ColHV + hv_ColO)).TupleConcat(hv_ColVS + hv_ColO));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContS.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContS, ((hv_RowVS + hv_RowO)).TupleConcat(
                            hv_RowHS + hv_RowO), ((hv_ColVS + hv_ColO)).TupleConcat(hv_ColHS + hv_ColO));
                    }
                    //計算距離
                    hv_DistH.Dispose();
                    HOperatorSet.DistancePp(hv_RowHV, hv_ColHV, hv_RowHS, hv_ColHS, out hv_DistH);
                    hv_DistV.Dispose();
                    HOperatorSet.DistancePp(hv_RowHV, hv_ColHV, hv_RowVS, hv_ColVS, out hv_DistV);
                    hv_DistS.Dispose();
                    HOperatorSet.DistancePp(hv_RowVS, hv_ColVS, hv_RowHS, hv_ColHS, out hv_DistS);
                    //計算面積
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ContAll.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_ContAll, ((((hv_RowHV.TupleConcat(
                            hv_RowHS))).TupleConcat(hv_RowVS))).TupleConcat(hv_RowHV), ((((hv_ColHV.TupleConcat(
                            hv_ColHS))).TupleConcat(hv_ColVS))).TupleConcat(hv_ColHV));
                    }
                    hv_Area.Dispose(); hv_Row1.Dispose(); hv_Column1.Dispose(); hv_PointOrder.Dispose();
                    HOperatorSet.AreaCenterXld(ho_ContAll, out hv_Area, out hv_Row1, out hv_Column1,
                        out hv_PointOrder);

                    ho_RegAll.Dispose();
                    HOperatorSet.GenRegionContourXld(ho_ContAll, out ho_RegAll, "filled");
                    ho_RegCorner.Dispose();
                    HOperatorSet.MoveRegion(ho_RegAll, out ho_RegCorner, hv_RowO, hv_ColO);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                    HOperatorSet.ClearMetrologyModel(hv_SlideHandle);
                    hv_Status.Dispose();
                    hv_Status = 0;
                    ho_ImageReduced.Dispose();
                    ho_ImagePart.Dispose();
                    ho_bgRegion.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_bgCandidate.Dispose();
                    ho_bgReg.Dispose();
                    ho_bgRegFillUp.Dispose();
                    ho_ImagePart2.Dispose();
                    ho_RegShadow.Dispose();
                    ho_ImagePart3.Dispose();
                    ho_Region.Dispose();
                    ho_RegionOpening1.Dispose();
                    ho_ConnectedRegions1.Dispose();
                    ho_RegionFillUp1.Dispose();
                    ho_SelectedRegions1.Dispose();
                    ho_DispBottomLine.Dispose();
                    ho_Rectangle.Dispose();
                    ho_ImageReduced1.Dispose();
                    ho_Region1.Dispose();
                    ho_Regions.Dispose();
                    ho_SelectedRegions.Dispose();
                    ho_RegionUnion.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_RegionPanel.Dispose();
                    ho_ContoursOrtho.Dispose();
                    ho_ContourOrtho.Dispose();
                    ho_RegionLines1.Dispose();
                    ho_RegionLines2.Dispose();
                    ho_ContoursSlide.Dispose();
                    ho_ContourSlide.Dispose();
                    ho_ContAll.Dispose();
                    ho_RegAll.Dispose();

                    hv_Row2.Dispose();
                    hv_Col.Dispose();
                    hv_RowO.Dispose();
                    hv_ColO.Dispose();
                    hv_RowTmp.Dispose();
                    hv_ColTmp.Dispose();
                    hv_LineH.Dispose();
                    hv_LineV.Dispose();
                    hv_P1.Dispose();
                    hv_P2.Dispose();
                    hv_P3.Dispose();
                    hv_P4.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_MetrologyHandle.Dispose();
                    hv_Index.Dispose();
                    hv_Index1.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_MetroH.Dispose();
                    hv_MetroV.Dispose();
                    hv_RowHV.Dispose();
                    hv_ColHV.Dispose();
                    hv_IsOverlapping.Dispose();
                    hv_SlideWidth.Dispose();
                    hv_LineIR.Dispose();
                    hv_LineIC.Dispose();
                    hv_RAngle.Dispose();
                    hv_HomMat2DIdentity.Dispose();
                    hv_HomMat2DRotate.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_SlideHandle.Dispose();
                    hv_MetroS.Dispose();
                    hv_RowHS.Dispose();
                    hv_ColHS.Dispose();
                    hv_RowVS.Dispose();
                    hv_ColVS.Dispose();
                    hv_Row1.Dispose();
                    hv_Column1.Dispose();
                    hv_PointOrder.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_Status.Dispose();
                    hv_Status = -1;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_bgRegion.Dispose();
                ho_RegionOpening.Dispose();
                ho_bgCandidate.Dispose();
                ho_bgReg.Dispose();
                ho_bgRegFillUp.Dispose();
                ho_ImagePart2.Dispose();
                ho_RegShadow.Dispose();
                ho_ImagePart3.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_RegionFillUp1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_DispBottomLine.Dispose();
                ho_Rectangle.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region1.Dispose();
                ho_Regions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionPanel.Dispose();
                ho_ContoursOrtho.Dispose();
                ho_ContourOrtho.Dispose();
                ho_RegionLines1.Dispose();
                ho_RegionLines2.Dispose();
                ho_ContoursSlide.Dispose();
                ho_ContourSlide.Dispose();
                ho_ContAll.Dispose();
                ho_RegAll.Dispose();

                hv_Row2.Dispose();
                hv_Col.Dispose();
                hv_RowO.Dispose();
                hv_ColO.Dispose();
                hv_RowTmp.Dispose();
                hv_ColTmp.Dispose();
                hv_LineH.Dispose();
                hv_LineV.Dispose();
                hv_P1.Dispose();
                hv_P2.Dispose();
                hv_P3.Dispose();
                hv_P4.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_Index1.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_MetroH.Dispose();
                hv_MetroV.Dispose();
                hv_RowHV.Dispose();
                hv_ColHV.Dispose();
                hv_IsOverlapping.Dispose();
                hv_SlideWidth.Dispose();
                hv_LineIR.Dispose();
                hv_LineIC.Dispose();
                hv_RAngle.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DRotate.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
                hv_SlideHandle.Dispose();
                hv_MetroS.Dispose();
                hv_RowHS.Dispose();
                hv_ColHS.Dispose();
                hv_RowVS.Dispose();
                hv_ColVS.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_PointOrder.Dispose();
                hv_Exception.Dispose();

                
            }
        }

        public void FindChipping(HObject ho_Image, out HObject ho_Boundary, out HObject ho_RegionsResult,
            out HObject ho_GoldenPanel, out HObject ho_RegionInspect, HTuple hv_DistToRefLine,
            HTuple hv_THSChipping, HTuple hv_THSBali, HTuple hv_AreaChipping, HTuple hv_HeightChipping,
            HTuple hv_WidthChipping, HTuple hv_AreaBali, out HTuple hv_Status)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImagePart, ho_RegIgnore1, ho_ImagePart2;
            HObject ho_RegIgnore2, ho_RegIgnore, ho_PanelBoundary, ho_Cross;
            HObject ho_RegionClosing, ho_Rectangle, ho_ROIRT, ho_ContH;
            HObject ho_ContV, ho_ContS, ho_CornerRT, ho_ROIRD, ho_CornerRD;
            HObject ho_errorRD = null, ho_RegionDifference, ho_RegionOpening;
            HObject ho_ChippingCandidate, ho_ChippingConnection, ho_ChippingResult;
            HObject ho_RegionDifference1, ho_RegionOpening1, ho_BaliCandidate;
            HObject ho_BaliConnection, ho_BaliResult, ho_GoldenBoundary;
            HObject ho_RegionLines;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Rows = new HTuple(), hv_Cols = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
            HTuple hv_RectL = new HTuple(), hv_RowRT = new HTuple();
            HTuple hv_ColRT = new HTuple(), hv_DistH = new HTuple();
            HTuple hv_DistV = new HTuple(), hv_DistS = new HTuple();
            HTuple hv_Area = new HTuple(), hv_StatusRT = new HTuple();
            HTuple hv_RowRD = new HTuple(), hv_ColRD = new HTuple();
            HTuple hv_StatusRD = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Boundary);
            HOperatorSet.GenEmptyObj(out ho_RegionsResult);
            HOperatorSet.GenEmptyObj(out ho_GoldenPanel);
            HOperatorSet.GenEmptyObj(out ho_RegionInspect);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_RegIgnore1);
            HOperatorSet.GenEmptyObj(out ho_ImagePart2);
            HOperatorSet.GenEmptyObj(out ho_RegIgnore2);
            HOperatorSet.GenEmptyObj(out ho_RegIgnore);
            HOperatorSet.GenEmptyObj(out ho_PanelBoundary);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ROIRT);
            HOperatorSet.GenEmptyObj(out ho_ContH);
            HOperatorSet.GenEmptyObj(out ho_ContV);
            HOperatorSet.GenEmptyObj(out ho_ContS);
            HOperatorSet.GenEmptyObj(out ho_CornerRT);
            HOperatorSet.GenEmptyObj(out ho_ROIRD);
            HOperatorSet.GenEmptyObj(out ho_CornerRD);
            HOperatorSet.GenEmptyObj(out ho_errorRD);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ChippingCandidate);
            HOperatorSet.GenEmptyObj(out ho_ChippingConnection);
            HOperatorSet.GenEmptyObj(out ho_ChippingResult);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference1);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_BaliCandidate);
            HOperatorSet.GenEmptyObj(out ho_BaliConnection);
            HOperatorSet.GenEmptyObj(out ho_BaliResult);
            HOperatorSet.GenEmptyObj(out ho_GoldenBoundary);
            HOperatorSet.GenEmptyObj(out ho_RegionLines);
            hv_Status = new HTuple();
            try
            {
                hv_Status.Dispose();
                hv_Status = 0;

                //找到panel的四個角點& golden panel
                //20220329 for條文狀背景
                //用亮threshold+convex動態製造golden panel, 藉以篩掉落在golden panel外的瑕疵(ex: 條文黑被當成chipping)



                ho_RegionsResult.Dispose();
                HOperatorSet.GenEmptyObj(out ho_RegionsResult);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                //找到失效區(目前是兩條線)，進行後續bypass
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ImagePart.Dispose();
                    HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart, 0, 0, 1000, hv_Width - 1);
                }
                ho_RegIgnore1.Dispose();
                GenIgnoreRegion(ho_ImagePart, out ho_RegIgnore1, hv_Height);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ImagePart2.Dispose();
                    HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart2, hv_Height - 1001, 0,
                        hv_Height - 1, hv_Width - 1);
                }
                ho_RegIgnore2.Dispose();
                GenIgnoreRegion(ho_ImagePart2, out ho_RegIgnore2, hv_Height);
                ho_RegIgnore.Dispose();
                HOperatorSet.Union2(ho_RegIgnore1, ho_RegIgnore2, out ho_RegIgnore);
                //* 取得 panel 的 Region 和 不含 PCB，純 panel 的 四角邊角座標
                //* (4個邊角定位不太準)(但只是做 ROI 用)
                ho_PanelBoundary.Dispose(); hv_Rows.Dispose(); hv_Cols.Dispose(); hv_Status.Dispose();
                GetCornerOfPanel(ho_Image, out ho_PanelBoundary, out hv_Rows, out hv_Cols,
                    out hv_Status);
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Rows, hv_Cols, 600, 0.785398);
                if ((int)(new HTuple(hv_Status.TupleNotEqual(0))) != 0)
                {
                    ho_ImagePart.Dispose();
                    ho_RegIgnore1.Dispose();
                    ho_ImagePart2.Dispose();
                    ho_RegIgnore2.Dispose();
                    ho_RegIgnore.Dispose();
                    ho_PanelBoundary.Dispose();
                    ho_Cross.Dispose();
                    ho_RegionClosing.Dispose();
                    ho_Rectangle.Dispose();
                    ho_ROIRT.Dispose();
                    ho_ContH.Dispose();
                    ho_ContV.Dispose();
                    ho_ContS.Dispose();
                    ho_CornerRT.Dispose();
                    ho_ROIRD.Dispose();
                    ho_CornerRD.Dispose();
                    ho_errorRD.Dispose();
                    ho_RegionDifference.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_ChippingCandidate.Dispose();
                    ho_ChippingConnection.Dispose();
                    ho_ChippingResult.Dispose();
                    ho_RegionDifference1.Dispose();
                    ho_RegionOpening1.Dispose();
                    ho_BaliCandidate.Dispose();
                    ho_BaliConnection.Dispose();
                    ho_BaliResult.Dispose();
                    ho_GoldenBoundary.Dispose();
                    ho_RegionLines.Dispose();

                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_Rows.Dispose();
                    hv_Cols.Dispose();
                    hv_Row1.Dispose();
                    hv_Col1.Dispose();
                    hv_Row2.Dispose();
                    hv_Col2.Dispose();
                    hv_RectL.Dispose();
                    hv_RowRT.Dispose();
                    hv_ColRT.Dispose();
                    hv_DistH.Dispose();
                    hv_DistV.Dispose();
                    hv_DistS.Dispose();
                    hv_Area.Dispose();
                    hv_StatusRT.Dispose();
                    hv_RowRD.Dispose();
                    hv_ColRD.Dispose();
                    hv_StatusRD.Dispose();

                    return;
                }

                //製造 Golden Sample
                //* 大closing填chipping
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_PanelBoundary, out ho_RegionClosing, 50,
                    50);
                //* 大opening消掉bali
                ho_GoldenPanel.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionClosing, out ho_GoldenPanel, 50, 50);

                //找左側角點


                hv_Row1.Dispose(); hv_Col1.Dispose(); hv_Row2.Dispose(); hv_Col2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_GoldenPanel, out hv_Row1, out hv_Col1, out hv_Row2,
                    out hv_Col2);
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row1, hv_Col1, hv_Row2, hv_Col2);


                //用COF邊找細頂點，找不到的話直接用rect1的結果
                hv_RectL.Dispose();
                hv_RectL = 200;
                //右上 （在右上邊角產生一 rec1 ROI)
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ROIRT.Dispose();
                    HOperatorSet.GenRectangle1(out ho_ROIRT, (hv_Rows.TupleSelect(0)) - hv_RectL,
                        (hv_Cols.TupleSelect(0)) - hv_RectL, (hv_Rows.TupleSelect(0)) + hv_RectL, (hv_Cols.TupleSelect(
                        0)) + hv_RectL);
                }
                //* 輸出邊角的 水平邊/垂直邊/斜邊/導角Region
                ho_ContH.Dispose(); ho_ContV.Dispose(); ho_ContS.Dispose(); ho_CornerRT.Dispose(); hv_RowRT.Dispose(); hv_ColRT.Dispose(); hv_DistH.Dispose(); hv_DistV.Dispose(); hv_DistS.Dispose(); hv_Area.Dispose(); hv_StatusRT.Dispose();
                DetectCorner(ho_Image, ho_ROIRT, out ho_ContH, out ho_ContV, out ho_ContS,
                    out ho_CornerRT, 0, out hv_RowRT, out hv_ColRT, out hv_DistH, out hv_DistV,
                    out hv_DistS, out hv_Area, out hv_StatusRT);
                //右下 （在右下邊角產生一 rec1 ROI）
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ROIRD.Dispose();
                    HOperatorSet.GenRectangle1(out ho_ROIRD, (hv_Rows.TupleSelect(3)) - hv_RectL,
                        (hv_Cols.TupleSelect(3)) - hv_RectL, (hv_Rows.TupleSelect(3)) + hv_RectL, (hv_Cols.TupleSelect(
                        3)) + hv_RectL);
                }
                ho_ContH.Dispose(); ho_ContV.Dispose(); ho_ContS.Dispose(); ho_CornerRD.Dispose(); hv_RowRD.Dispose(); hv_ColRD.Dispose(); hv_DistH.Dispose(); hv_DistV.Dispose(); hv_DistS.Dispose(); hv_Area.Dispose(); hv_StatusRD.Dispose();
                DetectCorner(ho_Image, ho_ROIRD, out ho_ContH, out ho_ContV, out ho_ContS,
                    out ho_CornerRD, 3, out hv_RowRD, out hv_ColRD, out hv_DistH, out hv_DistV,
                    out hv_DistS, out hv_Area, out hv_StatusRD);

                //Rows,Cols 是粗捉4個邊角的座標
                if ((int)(new HTuple(hv_StatusRT.TupleNotEqual(0))) != 0)
                {
                    hv_RowRT.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowRT = hv_Rows.TupleSelect(
                            0);
                    }
                    hv_ColRT.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColRT = hv_Cols.TupleSelect(
                            0);
                    }
                    //gen_region_points (errorRT, RowRT, ColRT)
                    //union2 (RegionsResult, errorRT, RegionsResult)
                    //gen_empty_region (Boundary)

                    //return ()
                }
                if ((int)(new HTuple(hv_StatusRD.TupleNotEqual(0))) != 0)
                {
                    hv_RowRD.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowRD = hv_Rows.TupleSelect(
                            3);
                    }
                    hv_ColRD.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColRD = hv_Cols.TupleSelect(
                            3);
                    }
                    ho_errorRD.Dispose();
                    HOperatorSet.GenRegionPoints(out ho_errorRD, hv_RowRD, hv_ColRD);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RegionsResult, ho_errorRD, out ExpTmpOutVar_0);
                        ho_RegionsResult.Dispose();
                        ho_RegionsResult = ExpTmpOutVar_0;
                    }
                    //gen_empty_region (Boundary)
                    //return ()
                }


                //* 取得右側角點連線的角度（法向量）
                //radAAA := atan(abs(ColRD-ColRT)/abs(RowRD-RowRT))
                //* 產生出可切割 PCB 板的直線，再來排除 PCB 區域
                //* Cols[1] 是 panel 左上角點 column 座標
                //* DistToRefLine 是像素距離
                //gen_region_hline (RegionLine, radAAA, Cols[1]+DistToRefLine)

                //全圖減掉Line Region，大面積的即為要檢區
                //difference (Image, RegionLine, RegionSplit)
                //connection (RegionSplit, ConnectedRegions)
                //select_shape_std (ConnectedRegions, RegionInspect, 'max_area', 70)

                //* 產生PCB板側的 檢測排除區域
                //difference (Image, RegionInspect, PcbRec1)
                //reduce_domain (Image, PcbRec1, PcbRec1Reduced)
                //threshold (PcbRec1Reduced, PcbNullRegion, 200, 255)
                //opening_rectangle1 (PcbNullRegion, RegionOpening2, 32, 32)
                //connection (RegionOpening2, ConnectedRegions1)
                //select_shape (RegionOpening2, SelectedRegions, 'area', 'and', 100000, 9e9)
                //union1 (SelectedRegions, RegionUnion)
                //shape_trans (RegionUnion, RegionTrans, 'rectangle2')
                //dilation_rectangle1 (RegionTrans, ExcludeRegion, 125, 11)

                //取得 chip 檢測區域
                //if (StatusRT=0 and StatusRD=0)
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RegionInspect.Dispose(); hv_Status.Dispose();
                    GenRegionInspect(ho_Image, out ho_RegionInspect, hv_RowRT.TupleConcat(hv_ColRT),
                        hv_RowRD.TupleConcat(hv_ColRD), 150, 150, 230, 255, 50, out hv_Status);
                }
                //endif


                //檢Chipping
                ho_RegionDifference.Dispose();
                HOperatorSet.Difference(ho_GoldenPanel, ho_PanelBoundary, out ho_RegionDifference
                    );
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningCircle(ho_RegionDifference, out ho_RegionOpening, 1);
                ho_ChippingCandidate.Dispose();
                HOperatorSet.Intersection(ho_RegionOpening, ho_RegionInspect, out ho_ChippingCandidate
                    );
                ho_ChippingConnection.Dispose();
                HOperatorSet.Connection(ho_ChippingCandidate, out ho_ChippingConnection);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ChippingResult.Dispose();
                    HOperatorSet.SelectShape(ho_ChippingConnection, out ho_ChippingResult, ((new HTuple("area")).TupleConcat(
                        "height")).TupleConcat("width"), "and", ((hv_AreaChipping.TupleConcat(hv_HeightChipping))).TupleConcat(
                        hv_WidthChipping), ((new HTuple(9e9)).TupleConcat(9e9)).TupleConcat(9e9));
                }
                //
                //count_obj (ChippingCandidate2, ChippingCandidateNumber)
                //gen_empty_obj (ChippingResult)
                //for I := 1 to ChippingCandidateNumber by 1
                //select_obj (ChippingCandidate2, ChippingSelected, I)
                //intersection (ChippingSelected, ExcludeRegion, RegionIntersection)
                //area_center (RegionIntersection, Area1, Row, Column)
                //if (Area1=0)
                //concat_obj (ChippingResult, ChippingSelected, ChippingResult)
                //endif
                //endfor

                //檢Bali
                ho_RegionDifference1.Dispose();
                HOperatorSet.Difference(ho_PanelBoundary, ho_GoldenPanel, out ho_RegionDifference1
                    );
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningCircle(ho_RegionDifference1, out ho_RegionOpening1, 1);
                ho_BaliCandidate.Dispose();
                HOperatorSet.Intersection(ho_RegionOpening1, ho_RegionInspect, out ho_BaliCandidate
                    );
                ho_BaliConnection.Dispose();
                HOperatorSet.Connection(ho_BaliCandidate, out ho_BaliConnection);
                ho_BaliResult.Dispose();
                HOperatorSet.SelectShape(ho_BaliConnection, out ho_BaliResult, "area", "and",
                    hv_AreaBali, 9e9);

                //count_obj (BaliCandidate2, BaliCandidateNumber)
                //gen_empty_obj (BaliResult)
                //for I := 1 to BaliCandidateNumber by 1
                //select_obj (BaliCandidate2, BaliSelected, I)
                //intersection (BaliSelected, ExcludeRegion, RegionIntersection)
                //area_center (RegionIntersection, Area1, Row, Column)
                //if (Area1=0)
                //concat_obj (BaliResult, BaliSelected, BaliResult)
                //endif
                //endfor

                //顯示Panel邊界
                ho_GoldenBoundary.Dispose();
                HOperatorSet.Boundary(ho_GoldenPanel, out ho_GoldenBoundary, "outer");
                ho_RegionLines.Dispose();
                HOperatorSet.Intersection(ho_GoldenBoundary, ho_RegionInspect, out ho_RegionLines
                    );
                ho_Boundary.Dispose();
                HOperatorSet.GenContourRegionXld(ho_RegionLines, out ho_Boundary, "center");

                ho_RegionsResult.Dispose();
                HOperatorSet.Union2(ho_ChippingResult, ho_BaliResult, out ho_RegionsResult);
                ho_ImagePart.Dispose();
                ho_RegIgnore1.Dispose();
                ho_ImagePart2.Dispose();
                ho_RegIgnore2.Dispose();
                ho_RegIgnore.Dispose();
                ho_PanelBoundary.Dispose();
                ho_Cross.Dispose();
                ho_RegionClosing.Dispose();
                ho_Rectangle.Dispose();
                ho_ROIRT.Dispose();
                ho_ContH.Dispose();
                ho_ContV.Dispose();
                ho_ContS.Dispose();
                ho_CornerRT.Dispose();
                ho_ROIRD.Dispose();
                ho_CornerRD.Dispose();
                ho_errorRD.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionOpening.Dispose();
                ho_ChippingCandidate.Dispose();
                ho_ChippingConnection.Dispose();
                ho_ChippingResult.Dispose();
                ho_RegionDifference1.Dispose();
                ho_RegionOpening1.Dispose();
                ho_BaliCandidate.Dispose();
                ho_BaliConnection.Dispose();
                ho_BaliResult.Dispose();
                ho_GoldenBoundary.Dispose();
                ho_RegionLines.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Rows.Dispose();
                hv_Cols.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();
                hv_RectL.Dispose();
                hv_RowRT.Dispose();
                hv_ColRT.Dispose();
                hv_DistH.Dispose();
                hv_DistV.Dispose();
                hv_DistS.Dispose();
                hv_Area.Dispose();
                hv_StatusRT.Dispose();
                hv_RowRD.Dispose();
                hv_ColRD.Dispose();
                hv_StatusRD.Dispose();

                return;

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImagePart.Dispose();
                ho_RegIgnore1.Dispose();
                ho_ImagePart2.Dispose();
                ho_RegIgnore2.Dispose();
                ho_RegIgnore.Dispose();
                ho_PanelBoundary.Dispose();
                ho_Cross.Dispose();
                ho_RegionClosing.Dispose();
                ho_Rectangle.Dispose();
                ho_ROIRT.Dispose();
                ho_ContH.Dispose();
                ho_ContV.Dispose();
                ho_ContS.Dispose();
                ho_CornerRT.Dispose();
                ho_ROIRD.Dispose();
                ho_CornerRD.Dispose();
                ho_errorRD.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionOpening.Dispose();
                ho_ChippingCandidate.Dispose();
                ho_ChippingConnection.Dispose();
                ho_ChippingResult.Dispose();
                ho_RegionDifference1.Dispose();
                ho_RegionOpening1.Dispose();
                ho_BaliCandidate.Dispose();
                ho_BaliConnection.Dispose();
                ho_BaliResult.Dispose();
                ho_GoldenBoundary.Dispose();
                ho_RegionLines.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Rows.Dispose();
                hv_Cols.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();
                hv_RectL.Dispose();
                hv_RowRT.Dispose();
                hv_ColRT.Dispose();
                hv_DistH.Dispose();
                hv_DistV.Dispose();
                hv_DistS.Dispose();
                hv_Area.Dispose();
                hv_StatusRT.Dispose();
                hv_RowRD.Dispose();
                hv_ColRD.Dispose();
                hv_StatusRD.Dispose();

                
            }
        }

        public void FindCofRegionByIndex(HObject ho_image, out HObject ho_regionCOF, HTuple hv_minThr,
            HTuple hv_maxThr, HTuple hv_side, HTuple hv_index)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Region, ho_RegionOpening, ho_CandidatePANEL;
            HObject ho_RegionPANEL, ho_RegionDifference, ho_RegionUnion;
            HObject ho_RegionOpening1, ho_RegionClosing, ho_ConnectedRegions3;
            HObject ho_RegionFillUp, ho_SelectedRegions3, ho_RegionOpening3 = null;
            HObject ho_SortedRegionsPCB, ho_SideRegionPCB = null, ho_RegionClosing1;
            HObject ho_RegionOpening2, ho_ConnectedRegions, ho_SelectedRegions4;
            HObject ho_SortedRegions;

            // Local control variables 

            HTuple hv_Number1 = new HTuple(), hv_Number2 = new HTuple();
            HTuple hv_Number = new HTuple();
            HTuple hv_index_COPY_INP_TMP = new HTuple(hv_index);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_regionCOF);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_CandidatePANEL);
            HOperatorSet.GenEmptyObj(out ho_RegionPANEL);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening3);
            HOperatorSet.GenEmptyObj(out ho_SortedRegionsPCB);
            HOperatorSet.GenEmptyObj(out ho_SideRegionPCB);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing1);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_SortedRegions);
            try
            {
                //* 取得 panel 模組 Region
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_image, out ho_Region, hv_minThr, hv_maxThr);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 1, 1300);
                ho_CandidatePANEL.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_CandidatePANEL);
                ho_RegionPANEL.Dispose();
                HOperatorSet.SelectShapeStd(ho_CandidatePANEL, out ho_RegionPANEL, "max_area",
                    70);

                //* 取得指定上/下 PCB 區域
                ho_RegionDifference.Dispose();
                HOperatorSet.Difference(ho_Region, ho_RegionPANEL, out ho_RegionDifference);
                //* * 消除邊緣細小連接處
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_RegionDifference, out ho_RegionUnion);
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionUnion, out ho_RegionOpening1, 15, 1);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening1, out ho_RegionClosing, 250,
                    50);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions3);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions3, out ho_RegionFillUp);
                ho_SelectedRegions3.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions3, out ho_SelectedRegions3, "area",
                    "and", 2e6, 9e9);

                //如果兩PCB仍連在一起
                hv_Number1.Dispose();
                HOperatorSet.CountObj(ho_SelectedRegions3, out hv_Number1);
                if ((int)(new HTuple(hv_Number1.TupleEqual(1))) != 0)
                {
                    ho_RegionOpening3.Dispose();
                    HOperatorSet.OpeningRectangle1(ho_SelectedRegions3, out ho_RegionOpening3,
                        35, 1);
                    ho_SelectedRegions3.Dispose();
                    HOperatorSet.Connection(ho_RegionOpening3, out ho_SelectedRegions3);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(ho_SelectedRegions3, out ExpTmpOutVar_0, "area",
                            "and", 2e6, 9e9);
                        ho_SelectedRegions3.Dispose();
                        ho_SelectedRegions3 = ExpTmpOutVar_0;
                    }
                }

                ho_SortedRegionsPCB.Dispose();
                HOperatorSet.SortRegion(ho_SelectedRegions3, out ho_SortedRegionsPCB, "upper_left",
                    "true", "row");

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    ho_SideRegionPCB.Dispose();
                    HOperatorSet.SelectObj(ho_SortedRegionsPCB, out ho_SideRegionPCB, 1);
                }
                else
                {
                    hv_Number2.Dispose();
                    HOperatorSet.CountObj(ho_SortedRegionsPCB, out hv_Number2);
                    if ((int)(new HTuple(hv_Number2.TupleEqual(1))) != 0)
                    {
                        ho_SideRegionPCB.Dispose();
                        HOperatorSet.SelectObj(ho_SortedRegionsPCB, out ho_SideRegionPCB, 1);
                    }
                    else
                    {
                        ho_SideRegionPCB.Dispose();
                        HOperatorSet.SelectObj(ho_SortedRegionsPCB, out ho_SideRegionPCB, 2);
                    }

                }

                //* * 將破損的 PCB 區塊補足
                //fill_up (SideRegionPCB, RegionFillUp2)
                ho_RegionClosing1.Dispose();
                HOperatorSet.ClosingRectangle1(ho_SideRegionPCB, out ho_RegionClosing1, 9,
                    150);
                //* * 取得 PCB 板區域
                ho_RegionOpening2.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionClosing1, out ho_RegionOpening2, 350,
                    1);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening2, out ho_ConnectedRegions);

                ho_SelectedRegions4.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions4, (new HTuple("width")).TupleConcat(
                    "height"), "and", (new HTuple(300)).TupleConcat(400), (new HTuple(900)).TupleConcat(
                    900));

                ho_SortedRegions.Dispose();
                HOperatorSet.SortRegion(ho_SelectedRegions4, out ho_SortedRegions, "upper_left",
                    "true", "row");

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SortedRegions, out hv_Number);
                if ((int)(new HTuple(hv_index_COPY_INP_TMP.TupleLess(1))) != 0)
                {
                    hv_index_COPY_INP_TMP.Dispose();
                    hv_index_COPY_INP_TMP = 1;
                }

                if ((int)(new HTuple(hv_index_COPY_INP_TMP.TupleGreater(hv_Number))) != 0)
                {
                    hv_index_COPY_INP_TMP.Dispose();
                    hv_index_COPY_INP_TMP = new HTuple(hv_Number);
                }

                ho_regionCOF.Dispose();
                HOperatorSet.SelectObj(ho_SortedRegions, out ho_regionCOF, hv_index_COPY_INP_TMP);
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_CandidatePANEL.Dispose();
                ho_RegionPANEL.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_SortedRegionsPCB.Dispose();
                ho_SideRegionPCB.Dispose();
                ho_RegionClosing1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_SortedRegions.Dispose();

                hv_index_COPY_INP_TMP.Dispose();
                hv_Number1.Dispose();
                hv_Number2.Dispose();
                hv_Number.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_CandidatePANEL.Dispose();
                ho_RegionPANEL.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_SortedRegionsPCB.Dispose();
                ho_SideRegionPCB.Dispose();
                ho_RegionClosing1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_SortedRegions.Dispose();

                hv_index_COPY_INP_TMP.Dispose();
                hv_Number1.Dispose();
                hv_Number2.Dispose();
                hv_Number.Dispose();

                
            }
        }

        public void FindCofRegionByIndex_COPY_1(HObject ho_image, out HObject ho_regionCOF,
            HTuple hv_minThr, HTuple hv_maxThr, HTuple hv_side, HTuple hv_index)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Region, ho_RegionOpening, ho_CandidatePANEL;
            HObject ho_RegionPANEL, ho_RegionDifference, ho_RegionUnion;
            HObject ho_RegionOpening1, ho_RegionClosing, ho_ConnectedRegions3;
            HObject ho_RegionFillUp, ho_SelectedRegions3, ho_RegionOpening3 = null;
            HObject ho_SortedRegionsPCB, ho_SideRegionPCB = null, ho_RegionClosing1;
            HObject ho_RegionOpening2, ho_ConnectedRegions, ho_SelectedRegions4;
            HObject ho_SortedRegions;

            // Local control variables 

            HTuple hv_Number1 = new HTuple(), hv_Number2 = new HTuple();
            HTuple hv_Number = new HTuple();
            HTuple hv_index_COPY_INP_TMP = new HTuple(hv_index);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_regionCOF);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_CandidatePANEL);
            HOperatorSet.GenEmptyObj(out ho_RegionPANEL);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening3);
            HOperatorSet.GenEmptyObj(out ho_SortedRegionsPCB);
            HOperatorSet.GenEmptyObj(out ho_SideRegionPCB);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing1);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_SortedRegions);
            try
            {
                //* 取得 panel 模組 Region
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_image, out ho_Region, hv_minThr, hv_maxThr);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 1, 1300);
                ho_CandidatePANEL.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_CandidatePANEL);
                ho_RegionPANEL.Dispose();
                HOperatorSet.SelectShapeStd(ho_CandidatePANEL, out ho_RegionPANEL, "max_area",
                    70);

                //* 取得指定上/下 PCB 區域
                ho_RegionDifference.Dispose();
                HOperatorSet.Difference(ho_Region, ho_RegionPANEL, out ho_RegionDifference);
                //* * 消除邊緣細小連接處
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_RegionDifference, out ho_RegionUnion);
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionUnion, out ho_RegionOpening1, 15, 1);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening1, out ho_RegionClosing, 250,
                    50);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions3);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions3, out ho_RegionFillUp);
                ho_SelectedRegions3.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions3, out ho_SelectedRegions3, "area",
                    "and", 2e6, 9e9);

                //如果兩PCB仍連在一起
                hv_Number1.Dispose();
                HOperatorSet.CountObj(ho_SelectedRegions3, out hv_Number1);
                if ((int)(new HTuple(hv_Number1.TupleEqual(1))) != 0)
                {
                    ho_RegionOpening3.Dispose();
                    HOperatorSet.OpeningRectangle1(ho_SelectedRegions3, out ho_RegionOpening3,
                        35, 1);
                    ho_SelectedRegions3.Dispose();
                    HOperatorSet.Connection(ho_RegionOpening3, out ho_SelectedRegions3);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.SelectShape(ho_SelectedRegions3, out ExpTmpOutVar_0, "area",
                            "and", 2e6, 9e9);
                        ho_SelectedRegions3.Dispose();
                        ho_SelectedRegions3 = ExpTmpOutVar_0;
                    }
                }

                ho_SortedRegionsPCB.Dispose();
                HOperatorSet.SortRegion(ho_SelectedRegions3, out ho_SortedRegionsPCB, "upper_left",
                    "true", "row");

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    ho_SideRegionPCB.Dispose();
                    HOperatorSet.SelectObj(ho_SortedRegionsPCB, out ho_SideRegionPCB, 1);
                }
                else
                {
                    hv_Number2.Dispose();
                    HOperatorSet.CountObj(ho_SortedRegionsPCB, out hv_Number2);
                    if ((int)(new HTuple(hv_Number2.TupleEqual(1))) != 0)
                    {
                        ho_SideRegionPCB.Dispose();
                        HOperatorSet.SelectObj(ho_SortedRegionsPCB, out ho_SideRegionPCB, 1);
                    }
                    else
                    {
                        ho_SideRegionPCB.Dispose();
                        HOperatorSet.SelectObj(ho_SortedRegionsPCB, out ho_SideRegionPCB, 2);
                    }

                }

                //* * 將破損的 PCB 區塊補足
                //fill_up (SideRegionPCB, RegionFillUp2)
                ho_RegionClosing1.Dispose();
                HOperatorSet.ClosingRectangle1(ho_SideRegionPCB, out ho_RegionClosing1, 9,
                    150);
                //* * 取得 PCB 板區域
                ho_RegionOpening2.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionClosing1, out ho_RegionOpening2, 350,
                    1);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening2, out ho_ConnectedRegions);

                ho_SelectedRegions4.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions4, (new HTuple("width")).TupleConcat(
                    "height"), "and", (new HTuple(300)).TupleConcat(400), (new HTuple(900)).TupleConcat(
                    900));

                ho_SortedRegions.Dispose();
                HOperatorSet.SortRegion(ho_SelectedRegions4, out ho_SortedRegions, "upper_left",
                    "true", "row");

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SortedRegions, out hv_Number);
                if ((int)(new HTuple(hv_index_COPY_INP_TMP.TupleLess(1))) != 0)
                {
                    hv_index_COPY_INP_TMP.Dispose();
                    hv_index_COPY_INP_TMP = 1;
                }

                if ((int)(new HTuple(hv_index_COPY_INP_TMP.TupleGreater(hv_Number))) != 0)
                {
                    hv_index_COPY_INP_TMP.Dispose();
                    hv_index_COPY_INP_TMP = new HTuple(hv_Number);
                }

                ho_regionCOF.Dispose();
                HOperatorSet.SelectObj(ho_SortedRegions, out ho_regionCOF, hv_index_COPY_INP_TMP);
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_CandidatePANEL.Dispose();
                ho_RegionPANEL.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_SortedRegionsPCB.Dispose();
                ho_SideRegionPCB.Dispose();
                ho_RegionClosing1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_SortedRegions.Dispose();

                hv_index_COPY_INP_TMP.Dispose();
                hv_Number1.Dispose();
                hv_Number2.Dispose();
                hv_Number.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_CandidatePANEL.Dispose();
                ho_RegionPANEL.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_SortedRegionsPCB.Dispose();
                ho_SideRegionPCB.Dispose();
                ho_RegionClosing1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_SortedRegions.Dispose();

                hv_index_COPY_INP_TMP.Dispose();
                hv_Number1.Dispose();
                hv_Number2.Dispose();
                hv_Number.Dispose();

                
            }
        }

        public void FindCornerSideChipping(HObject ho_image, HObject ho_cornerReg, HObject ho_cornerS,
            HObject ho_cornerV, HObject ho_cornerH, out HObject ho_corChipping, HTuple hv_side,
            HTuple hv_minThr, HTuple hv_maxThr, HTuple hv_measScale, HTuple hv_chipMinWidth,
            HTuple hv_chipMinHeight, HTuple hv_chipFakeHeight, out HTuple hv_status)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_EmptyObject = null, ho_chipCandidate = null;
            HObject ho_bgThr = null, ho_RegionOpening4 = null, ho_bgCandidate = null;
            HObject ho_bgReg = null, ho_bgRegFillUp = null, ho_cofReg = null;
            HObject ho_cofRegDilation = null, ho_cofSideLine = null, ho_corRegDilation = null;
            HObject ho_RegionTrans = null, ho_corSide = null, ho_ROI = null;
            HObject ho_ImageReduced = null, ho_Region = null, ho_RegionOpening = null;
            HObject ho_ConnectedRegions = null, ho_SelectedRegions = null;
            HObject ho_LineL1 = null, ho_refGlassLine2 = null, ho_ImageReduced5 = null;
            HObject ho_Region4 = null, ho_RegionOpening5 = null, ho_RegionClosing = null;
            HObject ho_LineL2 = null, ho_Cross = null, ho_measBaseLineV = null;
            HObject ho_measRange = null, ho_measBaseMlgLineV = null, ho_measBaseFitLineV = null;
            HObject ho_measBaseFitLineExV = null, ho_measBaseFitLineExOFM = null;
            HObject ho_measOfmLineV = null, ho_Line = null, ho_measLineV = null;
            HObject ho_RoiV = null, ho_ImageReduced1 = null, ho_Region1 = null;
            HObject ho_ConnectedRegions3 = null, ho_RegionFillUp = null;
            HObject ho_RegionOpening1 = null, ho_ConnectedRegions1 = null;
            HObject ho_SelectedRegions1 = null, ho_backgroundEdgesV = null;
            HObject ho_measLineSortedV = null, ho_ml = null, ho_CrossChipV = null;
            HObject ho_measDistLineV = null, ho_MeasRectangle2 = null, ho_measDistMlgLine = null;
            HObject ho_measDistMlgLineReg = null, ho_measBaseFitLineExReg = null;
            HObject ho_RegionUnion = null, ho_Rectangle = null, ho_RegionIntersection = null;
            HObject ho_chipV = null, ho_chipCandidateV = null, ho_crossRoiH = null;
            HObject ho_ImageReduced2 = null, ho_Region2 = null, ho_SelectedRegions4 = null;
            HObject ho_RegionComplement = null, ho_ImageMean = null, ho_RegionDynThresh = null;
            HObject ho_RegionOpening2 = null, ho_RegionClosing3 = null;
            HObject ho_crossAlignCandidate = null, ho_crossAlignCandidate2 = null;
            HObject ho_crossAlignCandidate3 = null, ho_crossAlignCandidateSorted = null;
            HObject ho_crossAlignReg = null, ho_Cross2 = null, ho_measBaseLineH = null;
            HObject ho_measBaseLineOfmH = null, ho_measLineOfmH = null;
            HObject ho_measLineH = null, ho_RoiH = null, ho_ImageReduced3 = null;
            HObject ho_ConnectedRegions5 = null, ho_RegionFillUp1 = null;
            HObject ho_RegionUnion3 = null, ho_RegionOpening3 = null, ho_ConnectedRegions2 = null;
            HObject ho_SelectedRegions2 = null, ho_backgroundEdgesH = null;
            HObject ho_measLineSortedH = null, ho_ml1stH = null, ho_CrossH = null;
            HObject ho_measDistLineH = null, ho_measDistLineRegH = null;
            HObject ho_measBaseLineRegH = null, ho_RegionUnion1 = null;
            HObject ho_Rectangle1 = null, ho_RegionIntersection1 = null;
            HObject ho_chipH = null, ho_chipCandidateH = null, ho_cornerOfmS = null;
            HObject ho_measLineOfmS = null, ho_measLineS = null, ho_cornerRegS = null;
            HObject ho_RoiS = null, ho_ImageReduced4 = null, ho_Region3 = null;
            HObject ho_ConnectedRegions4 = null, ho_SelectedRegions3 = null;
            HObject ho_backgroundEdgesS = null, ho_measLineSortedS = null;
            HObject ho_CrossS = null, ho_Rectangle2 = null, ho_chipS = null;
            HObject ho_chipCandidateS = null, ho_chipCandidateV2 = null;
            HObject ho_chipCandidateV3 = null, ho_chipCandidateH2 = null;
            HObject ho_chipCandidateH3 = null, ho_chipCandidateS2 = null;
            HObject ho_chipCandidateS3 = null, ho_ObjectSelected = null;
            HObject ho_chipCandidateDilation3 = null, ho_Cross1 = null;

            // Local copy input parameter variables 
            HObject ho_image_COPY_INP_TMP;
            ho_image_COPY_INP_TMP = new HObject(ho_image);



            // Local control variables 

            HTuple hv_T1 = new HTuple(), hv_Width = new HTuple();
            HTuple hv_Height = new HTuple(), hv_cofNo = new HTuple();
            HTuple hv_cofSide = new HTuple(), hv_cornerSide = new HTuple();
            HTuple hv_cofSideLineRow = new HTuple(), hv_cofSideLineCol = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_UsedThreshold = new HTuple(), hv_LineRowL1 = new HTuple();
            HTuple hv_LineColL1 = new HTuple(), hv_Indices = new HTuple();
            HTuple hv_UsedThreshold1 = new HTuple(), hv_LineRowL2 = new HTuple();
            HTuple hv_LineColL2 = new HTuple(), hv_LineBeginRowL = new HTuple();
            HTuple hv_LineBeginColL = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_corSideRow = new HTuple(), hv_corSideCol = new HTuple();
            HTuple hv_LineEndRowL = new HTuple(), hv_LineEndColL = new HTuple();
            HTuple hv_IsOverlapping1 = new HTuple(), hv_CorLinePhi = new HTuple();
            HTuple hv_CorLineDeg = new HTuple(), hv_MlgRefLinePhi = new HTuple();
            HTuple hv_MlgRefLineDeg = new HTuple(), hv_measBaseLineRowV = new HTuple();
            HTuple hv_measBaseLineColV = new HTuple(), hv_sidx = new HTuple();
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_RowP = new HTuple(), hv_ColP = new HTuple();
            HTuple hv_IsEmpty = new HTuple(), hv_RowBegin = new HTuple();
            HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
            HTuple hv_ColEnd = new HTuple(), hv_Nr1 = new HTuple();
            HTuple hv_Nc1 = new HTuple(), hv_Dist1 = new HTuple();
            HTuple hv_measBaseFitLineRowV = new HTuple(), hv_measBaseFitLineColV = new HTuple();
            HTuple hv_measBaseLineBeginRow = new HTuple(), hv_measBaseLineBeginCol = new HTuple();
            HTuple hv_measBaseLineEndRow = new HTuple(), hv_measBaseLineEndCol = new HTuple();
            HTuple hv_measBaseFitLineExRowV = new HTuple(), hv_measBaseFitLineExColV = new HTuple();
            HTuple hv_OriPhiV = new HTuple(), hv_OFMPhiV = new HTuple();
            HTuple hv_HomMat2D = new HTuple(), hv_MeasNum = new HTuple();
            HTuple hv_i = new HTuple(), hv_Row = new HTuple(), hv_HomMat2DInvert = new HTuple();
            HTuple hv_cofSideLineRow1 = new HTuple(), hv_cofSideLineCol1 = new HTuple();
            HTuple hv_cofSideLineRow2 = new HTuple(), hv_cofSideLineCol2 = new HTuple();
            HTuple hv_corSideRow1 = new HTuple(), hv_corSideCol1 = new HTuple();
            HTuple hv_corSideRow2 = new HTuple(), hv_corSideCol2 = new HTuple();
            HTuple hv_measBaseLineVRow1 = new HTuple(), hv_measBaseLineVCol1 = new HTuple();
            HTuple hv_measBaseLineVRow2 = new HTuple(), hv_measBaseLineVCol2 = new HTuple();
            HTuple hv_RoiR1 = new HTuple(), hv_RoiC1 = new HTuple();
            HTuple hv_RoiR2 = new HTuple(), hv_RoiC2 = new HTuple();
            HTuple hv_measLineNum = new HTuple(), hv_measBaseLineVRow = new HTuple();
            HTuple hv_measBaseLineVCol = new HTuple(), hv_measRowP1v = new HTuple();
            HTuple hv_measColP1v = new HTuple(), hv_measRowP2v = new HTuple();
            HTuple hv_measColP2v = new HTuple(), hv_DistP12v = new HTuple();
            HTuple hv_measLineRow = new HTuple(), hv_measLineCol = new HTuple();
            HTuple hv_RowP1 = new HTuple(), hv_ColP1 = new HTuple();
            HTuple hv_IsOverlapping3 = new HTuple(), hv_RowP2 = new HTuple();
            HTuple hv_ColP2 = new HTuple(), hv_IsOverlapping5 = new HTuple();
            HTuple hv_Distance = new HTuple(), hv_DistP12vIdx = new HTuple();
            HTuple hv_dist_sum = new HTuple(), hv_StdrDist = new HTuple();
            HTuple hv_dist = new HTuple(), hv_ChipV = new HTuple();
            HTuple hv_j = new HTuple(), hv_chipRowV = new HTuple();
            HTuple hv_chipColV = new HTuple(), hv_k = new HTuple();
            HTuple hv_ParalleDir = new HTuple(), hv_measDistLineRowV = new HTuple();
            HTuple hv_measDistLinColV = new HTuple(), hv_idx = new HTuple();
            HTuple hv_Column = new HTuple(), hv_measBaseLineLength = new HTuple();
            HTuple hv_measDistLineLength = new HTuple(), hv_measDistMlgLineRow = new HTuple();
            HTuple hv_measDistMlgLineCol = new HTuple(), hv_b_idx = new HTuple();
            HTuple hv_d_idx = new HTuple(), hv_basePhi = new HTuple();
            HTuple hv_distPhi = new HTuple(), hv_baseDeg = new HTuple();
            HTuple hv_distDeg = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_LineBeginRow = new HTuple(), hv_LineBeginCol = new HTuple();
            HTuple hv_IsOverlapping2 = new HTuple(), hv_LineEndRow = new HTuple();
            HTuple hv_LineEndCol = new HTuple(), hv_Row3 = new HTuple();
            HTuple hv_Phi1 = new HTuple(), hv_Length11 = new HTuple();
            HTuple hv_Length21 = new HTuple(), hv_Number1 = new HTuple();
            HTuple hv_Mean = new HTuple(), hv_Deviation = new HTuple();
            HTuple hv_grayMinMax = new HTuple(), hv_crossRowC = new HTuple();
            HTuple hv_crossColC = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_projRow = new HTuple();
            HTuple hv_projCol = new HTuple(), hv_OriPhiH = new HTuple();
            HTuple hv_measBaseLineOfmRowH = new HTuple(), hv_baseMeasLineOfmColH = new HTuple();
            HTuple hv_measNum = new HTuple(), hv_col = new HTuple();
            HTuple hv_measLineNumH = new HTuple(), hv_measBaseLineRowH = new HTuple();
            HTuple hv_measBaseLineColH = new HTuple(), hv_measRowP1h = new HTuple();
            HTuple hv_measColP1h = new HTuple(), hv_measRowP2h = new HTuple();
            HTuple hv_measColP2h = new HTuple(), hv_DistP12h = new HTuple();
            HTuple hv_corRowH = new HTuple(), hv_corColH = new HTuple();
            HTuple hv_ml1stRowH = new HTuple(), hv_ml1stRowCol = new HTuple();
            HTuple hv_stdRowH = new HTuple(), hv_stdColH = new HTuple();
            HTuple hv_IsOverlapping4 = new HTuple(), hv_ChipH = new HTuple();
            HTuple hv_chipRowH = new HTuple(), hv_chipColH = new HTuple();
            HTuple hv_ParallelDir = new HTuple(), hv_Row4 = new HTuple();
            HTuple hv_Column3 = new HTuple(), hv_Phi2 = new HTuple();
            HTuple hv_Length12 = new HTuple(), hv_Length22 = new HTuple();
            HTuple hv_corRowS = new HTuple(), hv_corColS = new HTuple();
            HTuple hv_oriPhiS = new HTuple(), hv_measBaseOfmRowS = new HTuple();
            HTuple hv_measBaseOfmColS = new HTuple(), hv_Row11 = new HTuple();
            HTuple hv_Column11 = new HTuple(), hv_Row21 = new HTuple();
            HTuple hv_Column21 = new HTuple(), hv_measLineNumS = new HTuple();
            HTuple hv_measRowP1s = new HTuple(), hv_measColP1s = new HTuple();
            HTuple hv_measRowP2s = new HTuple(), hv_measColP2s = new HTuple();
            HTuple hv_DistP12s = new HTuple(), hv_ChipS = new HTuple();
            HTuple hv_chipRowS = new HTuple(), hv_chipColS = new HTuple();
            HTuple hv_Row5 = new HTuple(), hv_Column4 = new HTuple();
            HTuple hv_Phi3 = new HTuple(), hv_Length13 = new HTuple();
            HTuple hv_Length23 = new HTuple(), hv_AreaV = new HTuple();
            HTuple hv_Row6 = new HTuple(), hv_Column5 = new HTuple();
            HTuple hv_IsInsideV = new HTuple(), hv_Number = new HTuple();
            HTuple hv_I = new HTuple(), hv_ItSCount = new HTuple();
            HTuple hv_Row12 = new HTuple(), hv_Column12 = new HTuple();
            HTuple hv_Row22 = new HTuple(), hv_Column22 = new HTuple();
            HTuple hv_itrNum = new HTuple(), hv_V = new HTuple(), hv_Height_Val = new HTuple();
            HTuple hv_AreaH = new HTuple(), hv_IsInsideH = new HTuple();
            HTuple hv_H = new HTuple(), hv_AreaS = new HTuple(), hv_IsInsideS = new HTuple();
            HTuple hv_S = new HTuple(), hv_T2 = new HTuple(), hv_T = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_corChipping);
            HOperatorSet.GenEmptyObj(out ho_EmptyObject);
            HOperatorSet.GenEmptyObj(out ho_chipCandidate);
            HOperatorSet.GenEmptyObj(out ho_bgThr);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening4);
            HOperatorSet.GenEmptyObj(out ho_bgCandidate);
            HOperatorSet.GenEmptyObj(out ho_bgReg);
            HOperatorSet.GenEmptyObj(out ho_bgRegFillUp);
            HOperatorSet.GenEmptyObj(out ho_cofReg);
            HOperatorSet.GenEmptyObj(out ho_cofRegDilation);
            HOperatorSet.GenEmptyObj(out ho_cofSideLine);
            HOperatorSet.GenEmptyObj(out ho_corRegDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans);
            HOperatorSet.GenEmptyObj(out ho_corSide);
            HOperatorSet.GenEmptyObj(out ho_ROI);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_LineL1);
            HOperatorSet.GenEmptyObj(out ho_refGlassLine2);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced5);
            HOperatorSet.GenEmptyObj(out ho_Region4);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening5);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_LineL2);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineV);
            HOperatorSet.GenEmptyObj(out ho_measRange);
            HOperatorSet.GenEmptyObj(out ho_measBaseMlgLineV);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineV);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineExV);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineExOFM);
            HOperatorSet.GenEmptyObj(out ho_measOfmLineV);
            HOperatorSet.GenEmptyObj(out ho_Line);
            HOperatorSet.GenEmptyObj(out ho_measLineV);
            HOperatorSet.GenEmptyObj(out ho_RoiV);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_backgroundEdgesV);
            HOperatorSet.GenEmptyObj(out ho_measLineSortedV);
            HOperatorSet.GenEmptyObj(out ho_ml);
            HOperatorSet.GenEmptyObj(out ho_CrossChipV);
            HOperatorSet.GenEmptyObj(out ho_measDistLineV);
            HOperatorSet.GenEmptyObj(out ho_MeasRectangle2);
            HOperatorSet.GenEmptyObj(out ho_measDistMlgLine);
            HOperatorSet.GenEmptyObj(out ho_measDistMlgLineReg);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineExReg);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            HOperatorSet.GenEmptyObj(out ho_chipV);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateV);
            HOperatorSet.GenEmptyObj(out ho_crossRoiH);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
            HOperatorSet.GenEmptyObj(out ho_Region2);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_RegionComplement);
            HOperatorSet.GenEmptyObj(out ho_ImageMean);
            HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening2);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing3);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidate);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidate2);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidate3);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidateSorted);
            HOperatorSet.GenEmptyObj(out ho_crossAlignReg);
            HOperatorSet.GenEmptyObj(out ho_Cross2);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineH);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineOfmH);
            HOperatorSet.GenEmptyObj(out ho_measLineOfmH);
            HOperatorSet.GenEmptyObj(out ho_measLineH);
            HOperatorSet.GenEmptyObj(out ho_RoiH);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced3);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions5);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion3);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening3);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_backgroundEdgesH);
            HOperatorSet.GenEmptyObj(out ho_measLineSortedH);
            HOperatorSet.GenEmptyObj(out ho_ml1stH);
            HOperatorSet.GenEmptyObj(out ho_CrossH);
            HOperatorSet.GenEmptyObj(out ho_measDistLineH);
            HOperatorSet.GenEmptyObj(out ho_measDistLineRegH);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineRegH);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection1);
            HOperatorSet.GenEmptyObj(out ho_chipH);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateH);
            HOperatorSet.GenEmptyObj(out ho_cornerOfmS);
            HOperatorSet.GenEmptyObj(out ho_measLineOfmS);
            HOperatorSet.GenEmptyObj(out ho_measLineS);
            HOperatorSet.GenEmptyObj(out ho_cornerRegS);
            HOperatorSet.GenEmptyObj(out ho_RoiS);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced4);
            HOperatorSet.GenEmptyObj(out ho_Region3);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_backgroundEdgesS);
            HOperatorSet.GenEmptyObj(out ho_measLineSortedS);
            HOperatorSet.GenEmptyObj(out ho_CrossS);
            HOperatorSet.GenEmptyObj(out ho_Rectangle2);
            HOperatorSet.GenEmptyObj(out ho_chipS);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateS);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateV2);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateV3);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateH2);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateH3);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateS2);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateS3);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateDilation3);
            HOperatorSet.GenEmptyObj(out ho_Cross1);
            hv_status = new HTuple();
            try
            {
                //try


                //dev_update_off ()
                hv_T1.Dispose();
                HOperatorSet.CountSeconds(out hv_T1);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_image_COPY_INP_TMP, out hv_Width, out hv_Height);
                ho_EmptyObject.Dispose();
                HOperatorSet.GenEmptyObj(out ho_EmptyObject);
                ho_chipCandidate.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidate);

                //* 濾除背景中的雜點
                ho_bgThr.Dispose();
                HOperatorSet.Threshold(ho_image_COPY_INP_TMP, out ho_bgThr, 0, 10);
                ho_RegionOpening4.Dispose();
                HOperatorSet.OpeningRectangle1(ho_bgThr, out ho_RegionOpening4, 3, 3);
                ho_bgCandidate.Dispose();
                HOperatorSet.Connection(ho_RegionOpening4, out ho_bgCandidate);
                ho_bgReg.Dispose();
                HOperatorSet.SelectShapeStd(ho_bgCandidate, out ho_bgReg, "max_area", 70);
                ho_bgRegFillUp.Dispose();
                HOperatorSet.FillUp(ho_bgReg, out ho_bgRegFillUp);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.PaintRegion(ho_bgRegFillUp, ho_image_COPY_INP_TMP, out ExpTmpOutVar_0,
                        0, "fill");
                    ho_image_COPY_INP_TMP.Dispose();
                    ho_image_COPY_INP_TMP = ExpTmpOutVar_0;
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    hv_cofNo.Dispose();
                    hv_cofNo = 1;
                    hv_cofSide.Dispose();
                    hv_cofSide = "top";
                    hv_cornerSide.Dispose();
                    hv_cornerSide = "bottom";
                }
                else
                {
                    hv_cofNo.Dispose();
                    hv_cofNo = 9e9;
                    hv_cofSide.Dispose();
                    hv_cofSide = "bottom";
                    hv_cornerSide.Dispose();
                    hv_cornerSide = "top";
                }

                //* 取得交接線的 cof端終止線
                ho_cofReg.Dispose();
                FindCofRegionByIndex(ho_image_COPY_INP_TMP, out ho_cofReg, 128, 255, hv_side,
                    hv_cofNo);
                ho_cofRegDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_cofReg, out ho_cofRegDilation, 35, 35);
                ho_cofSideLine.Dispose();
                GenRegRectLineXld(ho_cofRegDilation, out ho_cofSideLine, hv_cofSide, "fitting");
                hv_cofSideLineRow.Dispose(); hv_cofSideLineCol.Dispose();
                HOperatorSet.GetContourXld(ho_cofSideLine, out hv_cofSideLineRow, out hv_cofSideLineCol);


                //* 取得交接線的 導角點端終止線
                ho_corRegDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_cornerReg, out ho_corRegDilation, 3, 3);
                ho_RegionTrans.Dispose();
                HOperatorSet.ShapeTrans(ho_corRegDilation, out ho_RegionTrans, "rectangle2");
                ho_corSide.Dispose();
                GenRegRectLineXld(ho_RegionTrans, out ho_corSide, hv_cornerSide, "fitting");

                //導角側玻璃
                //* 取得 panel 和 玻璃 的部份交接線
                hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_cornerReg, out hv_Row1, out hv_Column1,
                    out hv_Row2, out hv_Column2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ROI.Dispose();
                    HOperatorSet.GenRectangle1(out ho_ROI, hv_Row2 - 35, hv_Column1 - 40, hv_Row2 + 10,
                        hv_Column2);
                }
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_ROI, out ho_ImageReduced
                    );
                ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced, out ho_Region, "max_separability",
                    "light", out hv_UsedThreshold);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 5, 5);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions,
                    "max_area", 70);

                //* 取得 Region 擬合矩形後的右側線
                ho_LineL1.Dispose();
                GenRegRectLineXld(ho_SelectedRegions, out ho_LineL1, "right", "fitting");
                hv_LineRowL1.Dispose(); hv_LineColL1.Dispose();
                HOperatorSet.GetContourXld(ho_LineL1, out hv_LineRowL1, out hv_LineColL1);

                //* 取得鄰近 cof 的 下/上側線 col 座標
                hv_Indices.Dispose();
                HOperatorSet.TupleSortIndex(hv_cofSideLineCol, out hv_Indices);

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_refGlassLine2.Dispose();
                        HOperatorSet.GenRectangle1(out ho_refGlassLine2, (hv_cofSideLineRow.TupleSelect(
                            hv_Indices.TupleSelect(0))) - 100, (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(
                            0))) - 50, (hv_cofSideLineRow.TupleSelect(hv_Indices.TupleSelect(0))) - 50,
                            (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(0))) + 30);
                    }
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_refGlassLine2.Dispose();
                        HOperatorSet.GenRectangle1(out ho_refGlassLine2, (hv_cofSideLineRow.TupleSelect(
                            hv_Indices.TupleSelect(0))) + 50, (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(
                            0))) - 50, (hv_cofSideLineRow.TupleSelect(hv_Indices.TupleSelect(0))) + 100,
                            (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(0))) + 30);
                    }
                }

                //* 取得靠近 cof 區的小線段
                ho_ImageReduced5.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_refGlassLine2, out ho_ImageReduced5
                    );
                ho_Region4.Dispose(); hv_UsedThreshold1.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced5, out ho_Region4, "max_separability",
                    "light", out hv_UsedThreshold1);
                //threshold (ImageReduced5, Region4, 200, 255)
                ho_RegionOpening5.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region4, out ho_RegionOpening5, 5, 5);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening5, out ho_RegionClosing, 5,
                    5);
                ho_LineL2.Dispose();
                GenRegRectLineXld(ho_RegionClosing, out ho_LineL2, "right", "fitting");
                hv_LineRowL2.Dispose(); hv_LineColL2.Dispose();
                HOperatorSet.GetContourXld(ho_LineL2, out hv_LineRowL2, out hv_LineColL2);

                //* 和 cof 的終止點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LineBeginRowL.Dispose(); hv_LineBeginColL.Dispose(); hv_IsOverlapping.Dispose();
                    HOperatorSet.IntersectionLines(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                        0), hv_LineRowL2.TupleSelect(1), hv_LineColL2.TupleSelect(1), hv_cofSideLineRow.TupleSelect(
                        0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(1),
                        hv_cofSideLineCol.TupleSelect(1), out hv_LineBeginRowL, out hv_LineBeginColL,
                        out hv_IsOverlapping);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_LineBeginRowL, hv_LineBeginColL,
                    6, 0.785398);
                //* 和 導角 的終止點
                hv_corSideRow.Dispose(); hv_corSideCol.Dispose();
                HOperatorSet.GetContourXld(ho_corSide, out hv_corSideRow, out hv_corSideCol);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LineEndRowL.Dispose(); hv_LineEndColL.Dispose(); hv_IsOverlapping1.Dispose();
                    HOperatorSet.IntersectionLines(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                        0), hv_LineRowL1.TupleSelect(1), hv_LineColL1.TupleSelect(1), hv_corSideRow.TupleSelect(
                        0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(1), hv_corSideCol.TupleSelect(
                        1), out hv_LineEndRowL, out hv_LineEndColL, out hv_IsOverlapping1);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_LineEndRowL, hv_LineEndColL,
                    6, 0.785398);

                //* 如果 量測基準線 V 傾斜太多（可能在 cof 端的圖形變異）
                //* 則用導角端的線來產生量測線 （但如果導角線本身就偏移太多，就不重設）
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_CorLinePhi.Dispose();
                    HOperatorSet.LineOrientation(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                        0), hv_LineRowL1.TupleSelect(1), hv_LineColL1.TupleSelect(1), out hv_CorLinePhi);
                }
                hv_CorLineDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_CorLineDeg = ((hv_CorLinePhi.TupleDeg()
                        )).TupleAbs();
                }
                hv_MlgRefLinePhi.Dispose();
                HOperatorSet.LineOrientation(hv_LineBeginRowL, hv_LineBeginColL, hv_LineEndRowL,
                    hv_LineEndColL, out hv_MlgRefLinePhi);
                hv_MlgRefLineDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MlgRefLineDeg = ((hv_MlgRefLinePhi.TupleDeg()
                        )).TupleAbs();
                }
                if ((int)((new HTuple(((((hv_MlgRefLineDeg - hv_CorLineDeg)).TupleAbs())).TupleGreater(
                    1.5))).TupleAnd(new HTuple(((((hv_CorLineDeg - 90)).TupleAbs())).TupleLess(
                    1.5)))) != 0)
                {
                    //導角端線 和 cof 的終止點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineBeginRowL.Dispose(); hv_LineBeginColL.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                            0), hv_LineRowL1.TupleSelect(1), hv_LineColL1.TupleSelect(1), hv_cofSideLineRow.TupleSelect(
                            0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(
                            1), hv_cofSideLineCol.TupleSelect(1), out hv_LineBeginRowL, out hv_LineBeginColL,
                            out hv_IsOverlapping);
                    }
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_LineBeginRowL, hv_LineBeginColL,
                        6, 0.785398);
                }

                //* 產生 量測基準線 V
                //gen_region_line (measBaseLineV, LineBeginRowL, LineBeginColL, LineEndRowL, LineEndColL)
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseLineV.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseLineV, hv_LineBeginRowL.TupleConcat(
                        hv_LineEndRowL), hv_LineBeginColL.TupleConcat(hv_LineEndColL));
                }


                //* 擬合 量測基準線 V
                hv_measBaseLineRowV.Dispose(); hv_measBaseLineColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseLineV, out hv_measBaseLineRowV, out hv_measBaseLineColV);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measBaseLineRowV, out hv_sidx);
                hv_MetrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Index.Dispose();
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_measBaseLineRowV.TupleSelect(
                        hv_sidx.TupleSelect(0)), hv_measBaseLineColV.TupleSelect(hv_sidx.TupleSelect(
                        0)), hv_measBaseLineRowV.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                        )) - 1)), hv_measBaseLineColV.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                        )) - 1)), 15, 5, 0.4, 5, ((new HTuple("min_score")).TupleConcat("measure_select")).TupleConcat(
                        "measure_transition"), ((new HTuple(0.3)).TupleConcat("last")).TupleConcat(
                        "positive"), out hv_Index);
                }

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                    1);
                HOperatorSet.ApplyMetrologyModel(ho_image_COPY_INP_TMP, hv_MetrologyHandle);
                ho_measRange.Dispose(); hv_RowP.Dispose(); hv_ColP.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_measRange, hv_MetrologyHandle,
                    "all", "all", out hv_RowP, out hv_ColP);
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP, hv_ColP, 6, 0.785398);
                ho_measBaseMlgLineV.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_measBaseMlgLineV, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                //* 如果擬合不到量測基準線V 則用原本的線替代
                hv_IsEmpty.Dispose();
                HOperatorSet.TestEqualObj(ho_measBaseMlgLineV, ho_EmptyObject, out hv_IsEmpty);
                if ((int)(hv_IsEmpty) != 0)
                {
                    ho_measBaseMlgLineV.Dispose();
                    HOperatorSet.CopyObj(ho_measBaseLineV, out ho_measBaseMlgLineV, 1, -1);
                }

                //* 把擬合的 基準線 V 延伸到啟始-終止點
                hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr1.Dispose(); hv_Nc1.Dispose(); hv_Dist1.Dispose();
                HOperatorSet.FitLineContourXld(ho_measBaseMlgLineV, "tukey", -1, 0, 5, 2,
                    out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr1,
                    out hv_Nc1, out hv_Dist1);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseFitLineV.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineV, hv_RowBegin.TupleConcat(
                        hv_RowEnd), hv_ColBegin.TupleConcat(hv_ColEnd));
                }
                hv_measBaseFitLineRowV.Dispose(); hv_measBaseFitLineColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineV, out hv_measBaseFitLineRowV,
                    out hv_measBaseFitLineColV);
                //* * 和 cof 的啟始點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measBaseLineBeginRow.Dispose(); hv_measBaseLineBeginCol.Dispose(); hv_IsOverlapping.Dispose();
                    HOperatorSet.IntersectionLines(hv_measBaseFitLineRowV.TupleSelect(0), hv_measBaseFitLineColV.TupleSelect(
                        0), hv_measBaseFitLineRowV.TupleSelect(1), hv_measBaseFitLineColV.TupleSelect(
                        1), hv_cofSideLineRow.TupleSelect(0), hv_cofSideLineCol.TupleSelect(0),
                        hv_cofSideLineRow.TupleSelect(1), hv_cofSideLineCol.TupleSelect(1), out hv_measBaseLineBeginRow,
                        out hv_measBaseLineBeginCol, out hv_IsOverlapping);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_measBaseLineBeginRow, hv_measBaseLineBeginCol,
                    6, 0.785398);
                //* * 和 corner 的終止點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measBaseLineEndRow.Dispose(); hv_measBaseLineEndCol.Dispose(); hv_IsOverlapping1.Dispose();
                    HOperatorSet.IntersectionLines(hv_measBaseFitLineRowV.TupleSelect(0), hv_measBaseFitLineColV.TupleSelect(
                        0), hv_measBaseFitLineRowV.TupleSelect(1), hv_measBaseFitLineColV.TupleSelect(
                        1), hv_corSideRow.TupleSelect(0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(
                        1), hv_corSideCol.TupleSelect(1), out hv_measBaseLineEndRow, out hv_measBaseLineEndCol,
                        out hv_IsOverlapping1);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_measBaseLineEndRow, hv_measBaseLineEndCol,
                    6, 0.785398);

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseFitLineExV.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineExV, hv_measBaseLineBeginRow.TupleConcat(
                        hv_measBaseLineEndRow), hv_measBaseLineBeginCol.TupleConcat(hv_measBaseLineEndCol));
                }


                //產生 量測線 V
                //* 導正 量測線 V
                hv_measBaseFitLineExRowV.Dispose(); hv_measBaseFitLineExColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseFitLineExRowV,
                    out hv_measBaseFitLineExColV);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measBaseFitLineExRowV, out hv_sidx);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_OriPhiV.Dispose();
                    HOperatorSet.LineOrientation(hv_measBaseFitLineExRowV.TupleSelect(hv_sidx.TupleSelect(
                        0)), hv_measBaseFitLineExColV.TupleSelect(hv_sidx.TupleSelect(0)), hv_measBaseFitLineExRowV.TupleSelect(
                        hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), hv_measBaseFitLineExColV.TupleSelect(
                        hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), out hv_OriPhiV);
                }

                if ((int)(new HTuple(hv_OriPhiV.TupleGreaterEqual(0))) != 0)
                {
                    hv_OFMPhiV.Dispose();
                    hv_OFMPhiV = 90;
                }
                else
                {
                    hv_OFMPhiV.Dispose();
                    hv_OFMPhiV = -90;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_measBaseFitLineExRowV.TupleSelect(0),
                        hv_measBaseFitLineExColV.TupleSelect(0), hv_OriPhiV, hv_measBaseFitLineExRowV.TupleSelect(
                        0), hv_measBaseFitLineExColV.TupleSelect(0), hv_OFMPhiV.TupleRad(), out hv_HomMat2D);
                }
                ho_measBaseFitLineExOFM.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measBaseFitLineExV, out ho_measBaseFitLineExOFM,
                    hv_HomMat2D);

                //* 產生 V 量測線
                hv_MeasNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MeasNum = ((((hv_measBaseFitLineExRowV.TupleSelect(
                        1)) - (hv_measBaseFitLineExRowV.TupleSelect(0)))).TupleAbs()) / hv_measScale;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_MeasNum = (((hv_MeasNum.TupleString(
                            ".0f"))).TupleNumber()) - 1;
                        hv_MeasNum.Dispose();
                        hv_MeasNum = ExpTmpLocalVar_MeasNum;
                    }
                }
                ho_measOfmLineV.Dispose();
                HOperatorSet.GenEmptyObj(out ho_measOfmLineV);
                HTuple end_val148 = hv_MeasNum;
                HTuple step_val148 = 1;
                for (hv_i = 2; hv_i.Continue(end_val148, step_val148); hv_i = hv_i.TupleAdd(step_val148))
                {
                    if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                    {
                        hv_Row.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row = (hv_measBaseFitLineExRowV.TupleSelect(
                                1)) + (hv_i * hv_measScale);
                        }
                    }
                    else
                    {
                        hv_Row.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row = (hv_measBaseFitLineExRowV.TupleSelect(
                                0)) + (hv_i * hv_measScale);
                        }
                    }

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Line.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_Line, hv_Row.TupleConcat(hv_Row),
                            (((hv_measBaseFitLineExColV.TupleSelect(0)) + 1)).TupleConcat((hv_measBaseFitLineExColV.TupleSelect(
                            0)) + 50));
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_measOfmLineV, ho_Line, out ExpTmpOutVar_0);
                        ho_measOfmLineV.Dispose();
                        ho_measOfmLineV = ExpTmpOutVar_0;
                    }
                }

                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                ho_measLineV.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measOfmLineV, out ho_measLineV, hv_HomMat2DInvert);

                //* 取得玻璃輪廓
                //* 產生 玻璃邊緣 contours
                hv_cofSideLineRow1.Dispose(); hv_cofSideLineCol1.Dispose(); hv_cofSideLineRow2.Dispose(); hv_cofSideLineCol2.Dispose();
                HOperatorSet.SmallestRectangle1Xld(ho_cofSideLine, out hv_cofSideLineRow1,
                    out hv_cofSideLineCol1, out hv_cofSideLineRow2, out hv_cofSideLineCol2);
                hv_corSideRow1.Dispose(); hv_corSideCol1.Dispose(); hv_corSideRow2.Dispose(); hv_corSideCol2.Dispose();
                HOperatorSet.SmallestRectangle1Xld(ho_corSide, out hv_corSideRow1, out hv_corSideCol1,
                    out hv_corSideRow2, out hv_corSideCol2);
                hv_measBaseLineVRow1.Dispose(); hv_measBaseLineVCol1.Dispose(); hv_measBaseLineVRow2.Dispose(); hv_measBaseLineVCol2.Dispose();
                HOperatorSet.SmallestRectangle1Xld(ho_measBaseFitLineExV, out hv_measBaseLineVRow1,
                    out hv_measBaseLineVCol1, out hv_measBaseLineVRow2, out hv_measBaseLineVCol2);
                hv_RoiR1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiR1 = ((hv_cofSideLineRow1.TupleConcat(
                        hv_corSideRow1))).TupleMin();
                }
                hv_RoiC1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiC1 = ((hv_measBaseLineVCol1.TupleConcat(
                        hv_corSideCol2))).TupleMin();
                }
                hv_RoiR2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiR2 = ((hv_cofSideLineRow1.TupleConcat(
                        hv_corSideRow1))).TupleMax();
                }
                hv_RoiC2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiC2 = ((hv_measBaseLineVCol1.TupleConcat(
                        hv_corSideCol2))).TupleMax();
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RoiV.Dispose();
                    HOperatorSet.GenRectangle1(out ho_RoiV, hv_RoiR1, hv_RoiC1 + 2, hv_RoiR2, hv_RoiC2 + 100);
                }
                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_RoiV, out ho_ImageReduced1
                    );

                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced1, out ho_Region1, 0, 15);
                //connection (Region1, ConnectedRegions3)
                //fill_up (ConnectedRegions3, RegionFillUp)
                //union1 (ConnectedRegions3, RegionUnion2)
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region1, out ho_RegionOpening1, 3, 3);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_RegionOpening1, out ho_ConnectedRegions1);
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions1, out ho_SelectedRegions1,
                    "max_area", 70);
                ho_backgroundEdgesV.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions1, out ho_backgroundEdgesV,
                    "border");

                //* 量測
                ho_measLineSortedV.Dispose();
                HOperatorSet.SortContoursXld(ho_measLineV, out ho_measLineSortedV, "upper_left",
                    "true", "row");
                hv_measLineNum.Dispose();
                HOperatorSet.CountObj(ho_measLineSortedV, out hv_measLineNum);
                hv_measBaseLineVRow.Dispose(); hv_measBaseLineVCol.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseLineVRow,
                    out hv_measBaseLineVCol);
                hv_measRowP1v.Dispose();
                hv_measRowP1v = new HTuple();
                hv_measColP1v.Dispose();
                hv_measColP1v = new HTuple();
                hv_measRowP2v.Dispose();
                hv_measRowP2v = new HTuple();
                hv_measColP2v.Dispose();
                hv_measColP2v = new HTuple();
                hv_DistP12v.Dispose();
                hv_DistP12v = new HTuple();
                HTuple end_val193 = hv_measLineNum - 1;
                HTuple step_val193 = 1;
                for (hv_i = 0; hv_i.Continue(end_val193, step_val193); hv_i = hv_i.TupleAdd(step_val193))
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ml.Dispose();
                        HOperatorSet.SelectObj(ho_measLineSortedV, out ho_ml, hv_i + 1);
                    }
                    hv_measLineRow.Dispose(); hv_measLineCol.Dispose();
                    HOperatorSet.GetContourXld(ho_ml, out hv_measLineRow, out hv_measLineCol);
                    //* 取得量測線 和 基礎線 的交點（計算距離用）
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowP1.Dispose(); hv_ColP1.Dispose(); hv_IsOverlapping3.Dispose();
                        HOperatorSet.IntersectionLines(hv_measBaseFitLineExRowV.TupleSelect(0),
                            hv_measBaseFitLineExColV.TupleSelect(0), hv_measBaseFitLineExRowV.TupleSelect(
                            1), hv_measBaseFitLineExColV.TupleSelect(1), hv_measLineRow.TupleSelect(
                            0), hv_measLineCol.TupleSelect(0), hv_measLineRow.TupleSelect(1), hv_measLineCol.TupleSelect(
                            1), out hv_RowP1, out hv_ColP1, out hv_IsOverlapping3);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP1, hv_ColP1, 6, (new HTuple(45)).TupleRad()
                            );
                    }
                    if ((int)(new HTuple(hv_IsOverlapping3.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP1v = hv_measRowP1v.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP1v.Dispose();
                                hv_measRowP1v = ExpTmpLocalVar_measRowP1v;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP1v = hv_measColP1v.TupleConcat(
                                    hv_ColP1);
                                hv_measColP1v.Dispose();
                                hv_measColP1v = ExpTmpLocalVar_measColP1v;
                            }
                        }
                    }

                    //* 取得量測線和背景輪廓的交點
                    hv_RowP2.Dispose(); hv_ColP2.Dispose(); hv_IsOverlapping5.Dispose();
                    HOperatorSet.IntersectionContoursXld(ho_ml, ho_backgroundEdgesV, "mutual",
                        out hv_RowP2, out hv_ColP2, out hv_IsOverlapping5);

                    if ((int)(new HTuple((new HTuple(hv_RowP2.TupleLength())).TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2v = hv_measRowP2v.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP2v.Dispose();
                                hv_measRowP2v = ExpTmpLocalVar_measRowP2v;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2v = hv_measColP2v.TupleConcat(
                                    hv_ColP1);
                                hv_measColP2v.Dispose();
                                hv_measColP2v = ExpTmpLocalVar_measColP2v;
                            }
                        }
                    }
                    else
                    {
                        //* 取得最外側的交點
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColP2, out hv_sidx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2v = hv_measRowP2v.TupleConcat(
                                    hv_RowP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measRowP2v.Dispose();
                                hv_measRowP2v = ExpTmpLocalVar_measRowP2v;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2v = hv_measColP2v.TupleConcat(
                                    hv_ColP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measColP2v.Dispose();
                                hv_measColP2v = ExpTmpLocalVar_measColP2v;
                            }
                        }
                    }


                    //* 量測 P1-P2 距離
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Distance.Dispose();
                        HOperatorSet.DistancePp(hv_measRowP1v.TupleSelect(hv_i), hv_measColP1v.TupleSelect(
                            hv_i), hv_measRowP2v.TupleSelect(hv_i), hv_measColP2v.TupleSelect(hv_i),
                            out hv_Distance);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DistP12v = hv_DistP12v.TupleConcat(
                                hv_Distance);
                            hv_DistP12v.Dispose();
                            hv_DistP12v = ExpTmpLocalVar_DistP12v;
                        }
                    }
                }

                //*XXX 計算玻璃標準寬度(取得最大寬度前5筆，做平均)
                hv_DistP12vIdx.Dispose();
                HOperatorSet.TupleSortIndex(hv_DistP12v, out hv_DistP12vIdx);
                hv_dist_sum.Dispose();
                hv_dist_sum = 0;
                hv_StdrDist.Dispose();
                hv_StdrDist = 0;
                for (hv_i = 0; (int)hv_i <= 4; hv_i = (int)hv_i + 1)
                {
                    hv_dist.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_dist = hv_DistP12v.TupleSelect(
                            hv_DistP12vIdx.TupleSelect(((new HTuple(hv_DistP12v.TupleLength())) - hv_i) - 1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_dist_sum = hv_dist_sum + (hv_DistP12v.TupleSelect(
                                hv_DistP12vIdx.TupleSelect(((new HTuple(hv_DistP12v.TupleLength())) - hv_i) - 1)));
                            hv_dist_sum.Dispose();
                            hv_dist_sum = ExpTmpLocalVar_dist_sum;
                        }
                    }
                }
                hv_StdrDist.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_StdrDist = hv_dist_sum / 5;
                }


                //* 找出小於標準寬度的 index
                hv_ChipV.Dispose();
                hv_ChipV = new HTuple();
                for (hv_j = 0; (int)hv_j <= (int)((new HTuple(hv_DistP12v.TupleLength())) - 1); hv_j = (int)hv_j + 1)
                {
                    if ((int)(new HTuple(((hv_DistP12v.TupleSelect(hv_j))).TupleLess(hv_StdrDist - 4.5))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ChipV = hv_ChipV.TupleConcat(
                                    hv_j);
                                hv_ChipV.Dispose();
                                hv_ChipV = ExpTmpLocalVar_ChipV;
                            }
                        }
                    }
                }
                //* 標示小於標準寬度的交接點 (暫時方便看)
                hv_chipRowV.Dispose();
                hv_chipRowV = new HTuple();
                hv_chipColV.Dispose();
                hv_chipColV = new HTuple();
                for (hv_k = 0; (int)hv_k <= (int)((new HTuple(hv_ChipV.TupleLength())) - 1); hv_k = (int)hv_k + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipRowV = hv_chipRowV.TupleConcat(
                                hv_measRowP2v.TupleSelect(hv_ChipV.TupleSelect(hv_k)));
                            hv_chipRowV.Dispose();
                            hv_chipRowV = ExpTmpLocalVar_chipRowV;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipColV = hv_chipColV.TupleConcat(
                                hv_measColP2v.TupleSelect(hv_ChipV.TupleSelect(hv_k)));
                            hv_chipColV.Dispose();
                            hv_chipColV = ExpTmpLocalVar_chipColV;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossChipV.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossChipV, hv_measRowP2v.TupleSelect(
                            hv_ChipV.TupleSelect(hv_k)), hv_measColP2v.TupleSelect(hv_ChipV.TupleSelect(
                            hv_k)), 6, (new HTuple(45)).TupleRad());
                    }
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    hv_ParalleDir.Dispose();
                    hv_ParalleDir = 1;
                }
                else
                {
                    hv_ParalleDir.Dispose();
                    hv_ParalleDir = -1;
                }


                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measDistLineV.Dispose();
                    HOperatorSet.GenParallelContourXld(ho_measBaseFitLineExV, out ho_measDistLineV,
                        "regression_normal", hv_ParalleDir * hv_StdrDist);
                }
                hv_measDistLineRowV.Dispose(); hv_measDistLinColV.Dispose();
                HOperatorSet.GetContourXld(ho_measDistLineV, out hv_measDistLineRowV, out hv_measDistLinColV);
                hv_idx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measDistLineRowV, out hv_idx);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_image_COPY_INP_TMP, out hv_Width, out hv_Height);

                //* 擬合出玻璃標準?度，目的是找出寬度，且不隨缺口變動。
                //* 當有直線邊，則邊緣強度高，所以 measure_threshold 設定高，並允許少數採樣點 1/3 即可構成1直線
                hv_MetrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                //add_metrology_object_line_measure (MetrologyHandle, measDistLineRowV[0], measDistLinColV[0], measDistLineRowV[1], measDistLinColV[1], 15, 10, 1, 25, ['measure_transition','measure_select'], ['positive','first'], Index)

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Index.Dispose();
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_measDistLineRowV.TupleSelect(
                        hv_idx.TupleSelect(0)), hv_measDistLinColV.TupleSelect(hv_idx.TupleSelect(
                        0)), hv_measDistLineRowV.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                        )) - 1)), hv_measDistLinColV.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                        )) - 1)), 30, 10, 0.8, 30, ((new HTuple("measure_transition")).TupleConcat(
                        "measure_select")).TupleConcat("min_score"), ((new HTuple("positive")).TupleConcat(
                        "first")).TupleConcat(0.2), out hv_Index);
                }

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                    1);
                HOperatorSet.ApplyMetrologyModel(ho_image_COPY_INP_TMP, hv_MetrologyHandle);
                ho_MeasRectangle2.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MeasRectangle2, hv_MetrologyHandle,
                    "all", "all", out hv_Row, out hv_Column);
                ho_measDistMlgLine.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_measDistMlgLine, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);


                //右側邊緣的強健性好，如果右側邊緣長度超過一半時，則拿來產生 panel 側的邊
                //* 如果距離量測線為空，則代入擬合前的線
                hv_IsEmpty.Dispose();
                HOperatorSet.TestEqualObj(ho_measDistMlgLine, ho_EmptyObject, out hv_IsEmpty);
                if ((int)(hv_IsEmpty) != 0)
                {
                    ho_measDistMlgLine.Dispose();
                    HOperatorSet.CopyObj(ho_measDistLineV, out ho_measDistMlgLine, 1, -1);
                }
                hv_measBaseLineLength.Dispose();
                HOperatorSet.LengthXld(ho_measBaseFitLineExV, out hv_measBaseLineLength);
                hv_measDistLineLength.Dispose();
                HOperatorSet.LengthXld(ho_measDistMlgLine, out hv_measDistLineLength);

                //* 判斷兩條線的傾斜度 （若不平行，通常是量測基準線歪斜，則用平行產生新的）
                hv_measDistMlgLineRow.Dispose(); hv_measDistMlgLineCol.Dispose();
                HOperatorSet.GetContourXld(ho_measDistMlgLine, out hv_measDistMlgLineRow,
                    out hv_measDistMlgLineCol);
                hv_measBaseFitLineExRowV.Dispose(); hv_measBaseFitLineExColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseFitLineExRowV,
                    out hv_measBaseFitLineExColV);


                hv_b_idx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measBaseFitLineExRowV, out hv_b_idx);
                hv_d_idx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measDistMlgLineRow, out hv_d_idx);

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_basePhi.Dispose();
                    HOperatorSet.LineOrientation(hv_measBaseFitLineExRowV.TupleSelect(hv_b_idx.TupleSelect(
                        0)), hv_measBaseFitLineExColV.TupleSelect(hv_b_idx.TupleSelect(0)), hv_measBaseFitLineExRowV.TupleSelect(
                        hv_b_idx.TupleSelect((new HTuple(hv_b_idx.TupleLength())) - 1)), hv_measBaseFitLineExColV.TupleSelect(
                        hv_b_idx.TupleSelect((new HTuple(hv_b_idx.TupleLength())) - 1)), out hv_basePhi);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_distPhi.Dispose();
                    HOperatorSet.LineOrientation(hv_measDistMlgLineRow.TupleSelect(hv_d_idx.TupleSelect(
                        0)), hv_measDistMlgLineCol.TupleSelect(hv_d_idx.TupleSelect(0)), hv_measDistMlgLineRow.TupleSelect(
                        hv_d_idx.TupleSelect((new HTuple(hv_d_idx.TupleLength())) - 1)), hv_measDistMlgLineCol.TupleSelect(
                        hv_d_idx.TupleSelect((new HTuple(hv_d_idx.TupleLength())) - 1)), out hv_distPhi);
                }

                hv_baseDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_baseDeg = hv_basePhi.TupleDeg()
                        ;
                }
                hv_distDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_distDeg = hv_distPhi.TupleDeg()
                        ;
                }
                if ((int)(new HTuple(((((hv_baseDeg - hv_distPhi)).TupleAbs())).TupleGreater(
                    0.03))) != 0)
                {
                    if ((int)(new HTuple(hv_measDistLineLength.TupleGreater(hv_measBaseLineLength / 2))) != 0)
                    {

                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_measBaseFitLineExV.Dispose();
                            HOperatorSet.GenParallelContourXld(ho_measDistMlgLine, out ho_measBaseFitLineExV,
                                "regression_normal", hv_StdrDist - 2);
                        }


                        hv_RowP.Dispose(); hv_ColP.Dispose();
                        HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_RowP, out hv_ColP);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Phi.Dispose();
                            HOperatorSet.LineOrientation(hv_RowP.TupleSelect(0), hv_ColP.TupleSelect(
                                0), hv_RowP.TupleSelect(1), hv_ColP.TupleSelect(1), out hv_Phi);
                        }
                        hv_idx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_RowP, out hv_idx);

                        //補足 panel 側線的長度
                        if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                        {

                            //gen_contour_polygon_xld (Contour, [RowP[idx[0]],RowP[idx[0]]], [ColP[idx[0]]-50,ColP[idx[0]]+50])
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineBeginRow.Dispose(); hv_LineBeginCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_corSideRow.TupleSelect(
                                    0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(1),
                                    hv_corSideCol.TupleSelect(1), out hv_LineBeginRow, out hv_LineBeginCol,
                                    out hv_IsOverlapping2);
                            }

                            //* 和 cof 端交接為啟始點
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineEndRow.Dispose(); hv_LineEndCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_cofSideLineRow.TupleSelect(
                                    0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(
                                    1), hv_cofSideLineCol.TupleSelect(1), out hv_LineEndRow, out hv_LineEndCol,
                                    out hv_IsOverlapping2);
                            }



                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_measBaseFitLineExV.Dispose();
                                HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineExV, hv_LineBeginRow.TupleConcat(
                                    hv_LineEndRow), hv_LineBeginCol.TupleConcat(hv_LineEndCol));
                            }

                        }
                        else
                        {
                            //gen_contour_polygon_xld (Contour, [RowP[idx[1]],RowP[idx[1]]], [ColP[idx[1]]-50,ColP[idx[1]]+50])

                            //get_contour_xld (measBaseFitLineExV, Row8, Col)
                            //* 和 cof 端交接為啟始點
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineBeginRow.Dispose(); hv_LineBeginCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_cofSideLineRow.TupleSelect(
                                    0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(
                                    1), hv_cofSideLineCol.TupleSelect(1), out hv_LineBeginRow, out hv_LineBeginCol,
                                    out hv_IsOverlapping2);
                            }

                            //gen_contour_polygon_xld (Contour, [RowP[idx[0]],RowP[idx[0]]], [ColP[idx[0]]-50,ColP[idx[0]]+50])
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineEndRow.Dispose(); hv_LineEndCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_corSideRow.TupleSelect(
                                    0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(1),
                                    hv_corSideCol.TupleSelect(1), out hv_LineEndRow, out hv_LineEndCol,
                                    out hv_IsOverlapping2);
                            }

                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_measBaseFitLineExV.Dispose();
                                HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineExV, hv_LineBeginRow.TupleConcat(
                                    hv_LineEndRow), hv_LineBeginCol.TupleConcat(hv_LineEndCol));
                            }
                        }
                    }
                }

                ho_measDistMlgLineReg.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measDistMlgLine, out ho_measDistMlgLineReg,
                    "filled");
                ho_measBaseFitLineExReg.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measBaseFitLineExV, out ho_measBaseFitLineExReg,
                    "filled");
                ho_RegionUnion.Dispose();
                HOperatorSet.Union2(ho_measBaseFitLineExReg, ho_measDistMlgLineReg, out ho_RegionUnion
                    );
                hv_Row3.Dispose(); hv_Column.Dispose(); hv_Phi1.Dispose(); hv_Length11.Dispose(); hv_Length21.Dispose();
                HOperatorSet.SmallestRectangle2(ho_RegionUnion, out hv_Row3, out hv_Column,
                    out hv_Phi1, out hv_Length11, out hv_Length21);
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Row3, hv_Column, hv_Phi1,
                    hv_Length11, hv_Length21);

                ho_RegionIntersection.Dispose();
                HOperatorSet.Intersection(ho_Rectangle, ho_SelectedRegions1, out ho_RegionIntersection
                    );
                ho_chipV.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionIntersection, out ho_chipV, 3, 1);
                ho_chipCandidateV.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidateV);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_chipCandidateV, ho_chipV, out ExpTmpOutVar_0);
                    ho_chipCandidateV.Dispose();
                    ho_chipCandidateV = ExpTmpOutVar_0;
                }


                //*****
                //量測 H 側邊線
                //*****
                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_crossRoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_crossRoiH, hv_Row2 - 10, hv_Column1 - 25,
                            hv_Row2 + 40, hv_Column2);
                    }
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_crossRoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_crossRoiH, hv_Row2 - 50, hv_Column1 - 25,
                            hv_Row2 + 10, hv_Column2 + 25);
                    }
                }

                //* 找十字標靶
                ho_ImageReduced2.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_crossRoiH, out ho_ImageReduced2
                    );
                //* * 過濾掉 顯示區（避免顯示區雜點干擾）
                ho_Region2.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced2, out ho_Region2, 190, 255);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_Region2, out ho_ConnectedRegions3);
                hv_Number1.Dispose();
                HOperatorSet.CountObj(ho_ConnectedRegions3, out hv_Number1);
                if ((int)(new HTuple(hv_Number1.TupleGreater(1))) != 0)
                {
                    ho_SelectedRegions4.Dispose();
                    HOperatorSet.SelectShapeStd(ho_ConnectedRegions3, out ho_SelectedRegions4,
                        "max_area", 70);
                    ho_RegionFillUp.Dispose();
                    HOperatorSet.FillUp(ho_SelectedRegions4, out ho_RegionFillUp);
                    //paint_region (RegionFillUp, ImageReduced2, ImageReduced2, 255, 'fill')
                    ho_RegionComplement.Dispose();
                    HOperatorSet.Complement(ho_RegionFillUp, out ho_RegionComplement);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ReduceDomain(ho_ImageReduced2, ho_RegionComplement, out ExpTmpOutVar_0
                            );
                        ho_ImageReduced2.Dispose();
                        ho_ImageReduced2 = ExpTmpOutVar_0;
                    }
                }

                ho_ImageMean.Dispose();
                HOperatorSet.MeanImage(ho_ImageReduced2, out ho_ImageMean, 9, 9);
                ho_RegionDynThresh.Dispose();
                HOperatorSet.DynThreshold(ho_ImageReduced2, ho_ImageMean, out ho_RegionDynThresh,
                    10, "light");

                //threshold (ImageReduced2, Region2, 170, 255)
                ho_RegionOpening2.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionDynThresh, out ho_RegionOpening2,
                    3, 3);
                ho_RegionClosing3.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening2, out ho_RegionClosing3,
                    3, 3);
                ho_crossAlignCandidate.Dispose();
                HOperatorSet.Connection(ho_RegionClosing3, out ho_crossAlignCandidate);
                ho_crossAlignCandidate2.Dispose();
                HOperatorSet.SelectShape(ho_crossAlignCandidate, out ho_crossAlignCandidate2,
                    (((new HTuple("width")).TupleConcat("height")).TupleConcat("area")).TupleConcat(
                    "ratio"), "and", (((new HTuple(5)).TupleConcat(5)).TupleConcat(40)).TupleConcat(
                    0.55), (((new HTuple(15)).TupleConcat(22)).TupleConcat(100)).TupleConcat(
                    2.3));



                //* 選出強度最大灰階
                hv_Mean.Dispose(); hv_Deviation.Dispose();
                HOperatorSet.Intensity(ho_crossAlignCandidate2, ho_image_COPY_INP_TMP, out hv_Mean,
                    out hv_Deviation);
                hv_grayMinMax.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_grayMinMax = hv_Mean.TupleMax()
                        ;
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_crossAlignCandidate3.Dispose();
                    HOperatorSet.SelectGray(ho_crossAlignCandidate2, ho_image_COPY_INP_TMP, out ho_crossAlignCandidate3,
                        "mean", "and", hv_grayMinMax - 1, hv_grayMinMax + 1);
                }
                ho_crossAlignCandidateSorted.Dispose();
                HOperatorSet.SortRegion(ho_crossAlignCandidate3, out ho_crossAlignCandidateSorted,
                    "lower_right", "false", "column");
                ho_crossAlignReg.Dispose();
                HOperatorSet.SelectObj(ho_crossAlignCandidateSorted, out ho_crossAlignReg,
                    1);

                hv_crossRowC.Dispose(); hv_crossColC.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                HOperatorSet.SmallestRectangle2(ho_crossAlignReg, out hv_crossRowC, out hv_crossColC,
                    out hv_Phi, out hv_Length1, out hv_Length2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross2.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross2, hv_crossRowC, hv_crossColC,
                        6, (new HTuple(45)).TupleRad());
                }

                //* 產生 H 量測基準線（由十字中心點投影到交接線，構成和交接線正交的 H 量測線）
                hv_measBaseFitLineExRowV.Dispose(); hv_measBaseFitLineExColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseFitLineExRowV,
                    out hv_measBaseFitLineExColV);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_projRow.Dispose(); hv_projCol.Dispose();
                    HOperatorSet.ProjectionPl(hv_crossRowC, hv_crossColC, hv_measBaseFitLineExRowV.TupleSelect(
                        0), hv_measBaseFitLineExColV.TupleSelect(0), hv_measBaseFitLineExRowV.TupleSelect(
                        1), hv_measBaseFitLineExColV.TupleSelect(1), out hv_projRow, out hv_projCol);
                }
                //gen_cross_contour_xld (Cross2, projRow, projCol, 6, rad(45))
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseLineH.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseLineH, hv_projRow.TupleConcat(
                        hv_crossRowC), hv_projCol.TupleConcat(hv_crossColC));
                }

                //* 產生量測線
                hv_OriPhiH.Dispose();
                HOperatorSet.LineOrientation(hv_crossRowC, hv_crossColC, hv_projRow, hv_projCol,
                    out hv_OriPhiH);
                hv_HomMat2D.Dispose();
                HOperatorSet.VectorAngleToRigid(hv_projRow, hv_projCol, hv_OriPhiH, hv_projRow,
                    hv_projCol, 0, out hv_HomMat2D);
                ho_measBaseLineOfmH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measBaseLineH, out ho_measBaseLineOfmH,
                    hv_HomMat2D);

                //* 產生 H 量測線
                hv_measBaseLineOfmRowH.Dispose(); hv_baseMeasLineOfmColH.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseLineOfmH, out hv_measBaseLineOfmRowH,
                    out hv_baseMeasLineOfmColH);
                hv_measNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measNum = ((((hv_baseMeasLineOfmColH.TupleSelect(
                        1)) - (hv_baseMeasLineOfmColH.TupleSelect(0)))).TupleAbs()) / hv_measScale;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_measNum = ((hv_measNum.TupleString(
                            ".0f"))).TupleNumber();
                        hv_measNum.Dispose();
                        hv_measNum = ExpTmpLocalVar_measNum;
                    }
                }
                ho_measLineOfmH.Dispose();
                HOperatorSet.GenEmptyObj(out ho_measLineOfmH);
                HTuple end_val410 = hv_measNum;
                HTuple step_val410 = 1;
                for (hv_i = 0; hv_i.Continue(end_val410, step_val410); hv_i = hv_i.TupleAdd(step_val410))
                {
                    if ((int)(new HTuple(hv_i.TupleEqual(0))) != 0)
                    {
                        hv_col.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_col = ((hv_baseMeasLineOfmColH.TupleSelect(
                                0)) + (hv_i * hv_measScale)) + 1;
                        }
                    }
                    else if ((int)(new HTuple(hv_i.TupleEqual(hv_measNum))) != 0)
                    {
                        hv_col.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_col = ((hv_baseMeasLineOfmColH.TupleSelect(
                                0)) + (hv_i * hv_measScale)) - 2;
                        }
                    }
                    else
                    {
                        hv_col.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_col = (hv_baseMeasLineOfmColH.TupleSelect(
                                0)) + (hv_i * hv_measScale);
                        }
                    }

                    if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseLineOfmRowH.TupleSelect(
                                0)) + 1)).TupleConcat((hv_measBaseLineOfmRowH.TupleSelect(0)) - 40),
                                hv_col.TupleConcat(hv_col));
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseLineOfmRowH.TupleSelect(
                                0)) + 1)).TupleConcat((hv_measBaseLineOfmRowH.TupleSelect(0)) + 40),
                                hv_col.TupleConcat(hv_col));
                        }
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_measLineOfmH, ho_Line, out ExpTmpOutVar_0);
                        ho_measLineOfmH.Dispose();
                        ho_measLineOfmH = ExpTmpOutVar_0;
                    }
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                ho_measLineH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measLineOfmH, out ho_measLineH, hv_HomMat2DInvert);

                //* 取得玻璃輪廓
                //* 產生 玻璃邊緣 contours
                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_RoiH, hv_crossRowC - 60, hv_projCol, hv_crossRowC,
                            hv_crossColC);
                    }
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_RoiH, hv_crossRowC, hv_projCol, hv_crossRowC + 60,
                            hv_crossColC);
                    }
                }

                ho_ImageReduced3.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_RoiH, out ho_ImageReduced3
                    );
                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced3, out ho_Region1, 0, 25);
                ho_ConnectedRegions5.Dispose();
                HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions5);
                ho_RegionFillUp1.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions5, out ho_RegionFillUp1);
                ho_RegionUnion3.Dispose();
                HOperatorSet.Union1(ho_RegionFillUp1, out ho_RegionUnion3);
                ho_RegionOpening3.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionUnion3, out ho_RegionOpening3, 3,
                    3);
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_RegionOpening3, out ho_ConnectedRegions2);
                ho_SelectedRegions2.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions2, out ho_SelectedRegions2,
                    "max_area", 70);
                ho_backgroundEdgesH.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions2, out ho_backgroundEdgesH,
                    "border");

                //* 量測
                ho_measLineSortedH.Dispose();
                HOperatorSet.SortContoursXld(ho_measLineH, out ho_measLineSortedH, "upper_left",
                    "true", "column");
                hv_measLineNumH.Dispose();
                HOperatorSet.CountObj(ho_measLineSortedH, out hv_measLineNumH);
                hv_measBaseLineRowH.Dispose(); hv_measBaseLineColH.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseLineH, out hv_measBaseLineRowH, out hv_measBaseLineColH);

                hv_measRowP1h.Dispose();
                hv_measRowP1h = new HTuple();
                hv_measColP1h.Dispose();
                hv_measColP1h = new HTuple();
                hv_measRowP2h.Dispose();
                hv_measRowP2h = new HTuple();
                hv_measColP2h.Dispose();
                hv_measColP2h = new HTuple();
                hv_DistP12h.Dispose();
                hv_DistP12h = new HTuple();
                HTuple end_val458 = hv_measLineNumH - 1;
                HTuple step_val458 = 1;
                for (hv_i = 0; hv_i.Continue(end_val458, step_val458); hv_i = hv_i.TupleAdd(step_val458))
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ml.Dispose();
                        HOperatorSet.SelectObj(ho_measLineSortedH, out ho_ml, hv_i + 1);
                    }
                    hv_measLineRow.Dispose(); hv_measLineCol.Dispose();
                    HOperatorSet.GetContourXld(ho_ml, out hv_measLineRow, out hv_measLineCol);

                    //* 量測線和基準線的交叉點（量測用）
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowP1.Dispose(); hv_ColP1.Dispose(); hv_IsOverlapping3.Dispose();
                        HOperatorSet.IntersectionLines(hv_measBaseLineRowH.TupleSelect(0), hv_measBaseLineColH.TupleSelect(
                            0), hv_measBaseLineRowH.TupleSelect(1), hv_measBaseLineColH.TupleSelect(
                            1), hv_measLineRow.TupleSelect(0), hv_measLineCol.TupleSelect(0), hv_measLineRow.TupleSelect(
                            1), hv_measLineCol.TupleSelect(1), out hv_RowP1, out hv_ColP1, out hv_IsOverlapping3);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP1, hv_ColP1, 6, (new HTuple(45)).TupleRad()
                            );
                    }
                    if ((int)(new HTuple(hv_IsOverlapping3.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP1h = hv_measRowP1h.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP1h.Dispose();
                                hv_measRowP1h = ExpTmpLocalVar_measRowP1h;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP1h = hv_measColP1h.TupleConcat(
                                    hv_ColP1);
                                hv_measColP1h.Dispose();
                                hv_measColP1h = ExpTmpLocalVar_measColP1h;
                            }
                        }
                    }

                    //* 量測線和背景輪廓的交叉
                    hv_RowP2.Dispose(); hv_ColP2.Dispose(); hv_IsOverlapping5.Dispose();
                    HOperatorSet.IntersectionContoursXld(ho_ml, ho_backgroundEdgesH, "mutual",
                        out hv_RowP2, out hv_ColP2, out hv_IsOverlapping5);
                    //if (IsOverlapping5=0)
                    //measRowP2h := [measRowP2h,RowP2]
                    //measColP2h := [measColP2h,ColP2]
                    //else
                    //measRowP2h := [measRowP2h,RowP1]
                    //measColP2h := [measColP2h,ColP1]
                    //endif

                    if ((int)(new HTuple((new HTuple(hv_RowP2.TupleLength())).TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2h = hv_measRowP2h.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP2h.Dispose();
                                hv_measRowP2h = ExpTmpLocalVar_measRowP2h;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2h = hv_measColP2h.TupleConcat(
                                    hv_ColP1);
                                hv_measColP2h.Dispose();
                                hv_measColP2h = ExpTmpLocalVar_measColP2h;
                            }
                        }
                    }
                    else
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColP2, out hv_sidx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2h = hv_measRowP2h.TupleConcat(
                                    hv_RowP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measRowP2h.Dispose();
                                hv_measRowP2h = ExpTmpLocalVar_measRowP2h;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2h = hv_measColP2h.TupleConcat(
                                    hv_ColP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measColP2h.Dispose();
                                hv_measColP2h = ExpTmpLocalVar_measColP2h;
                            }
                        }
                        //*     elseif(IsOverlapping5=0)
                        //measRowP2h := [measRowP2h,RowP2]
                        //measColP2h := [measColP2h,ColP2]
                        //*     elseif(IsOverlapping5=1) // 沒有相交點表示玻璃己破到沒邊緣
                        //tuple_sort_index (ColP2, Indices1)
                        //measRowP2h := [measRowP2h,RowP2[Indices1[|Indices1|-1]]]
                        //measColP2h := [measColP2h,ColP2[Indices1[|Indices1|-1]]]
                    }

                    //* 量測 P1-P2 距離
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Distance.Dispose();
                        HOperatorSet.DistancePp(hv_measRowP1h.TupleSelect(hv_i), hv_measColP1h.TupleSelect(
                            hv_i), hv_measRowP2h.TupleSelect(hv_i), hv_measColP2h.TupleSelect(hv_i),
                            out hv_Distance);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DistP12h = hv_DistP12h.TupleConcat(
                                hv_Distance);
                            hv_DistP12h.Dispose();
                            hv_DistP12h = ExpTmpLocalVar_DistP12h;
                        }
                    }
                }


                //* * XXXX 計算玻璃標準 H 寬度(以最長的邊當標準寬度，照理說靠近交接處破的機率小)
                //StdrDist := max(DistP12h)

                //* 改用導角 H 線高度當標準寬度（避免 H 處的陰影干擾）
                hv_corRowH.Dispose(); hv_corColH.Dispose();
                HOperatorSet.GetContourXld(ho_cornerH, out hv_corRowH, out hv_corColH);
                ho_ml1stH.Dispose();
                HOperatorSet.SelectObj(ho_measLineSortedH, out ho_ml1stH, 1);
                hv_ml1stRowH.Dispose(); hv_ml1stRowCol.Dispose();
                HOperatorSet.GetContourXld(ho_ml1stH, out hv_ml1stRowH, out hv_ml1stRowCol);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_stdRowH.Dispose(); hv_stdColH.Dispose(); hv_IsOverlapping4.Dispose();
                    HOperatorSet.IntersectionLines(hv_corRowH.TupleSelect(0), hv_corColH.TupleSelect(
                        0), hv_corRowH.TupleSelect(1), hv_corColH.TupleSelect(1), hv_ml1stRowH.TupleSelect(
                        0), hv_ml1stRowCol.TupleSelect(0), hv_ml1stRowH.TupleSelect(1), hv_ml1stRowCol.TupleSelect(
                        1), out hv_stdRowH, out hv_stdColH, out hv_IsOverlapping4);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_StdrDist.Dispose();
                    HOperatorSet.DistancePp(hv_measRowP1h.TupleSelect(0), hv_measColP1h.TupleSelect(
                        0), hv_stdRowH, hv_stdColH, out hv_StdrDist);
                }


                //* 找出小於標準寬度的 index
                hv_ChipH.Dispose();
                hv_ChipH = new HTuple();
                for (hv_j = 0; (int)hv_j <= (int)((new HTuple(hv_DistP12h.TupleLength())) - 1); hv_j = (int)hv_j + 1)
                {
                    if ((int)(new HTuple(((hv_DistP12h.TupleSelect(hv_j))).TupleLess(hv_StdrDist - 5))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ChipH = hv_ChipH.TupleConcat(
                                    hv_j);
                                hv_ChipH.Dispose();
                                hv_ChipH = ExpTmpLocalVar_ChipH;
                            }
                        }
                    }
                }
                //* 標示小於標準寬度的交接點 (暫時方便看)
                hv_chipRowH.Dispose();
                hv_chipRowH = new HTuple();
                hv_chipColH.Dispose();
                hv_chipColH = new HTuple();
                for (hv_k = 0; (int)hv_k <= (int)((new HTuple(hv_ChipH.TupleLength())) - 1); hv_k = (int)hv_k + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipRowH = hv_chipRowH.TupleConcat(
                                hv_measRowP2h.TupleSelect(hv_ChipH.TupleSelect(hv_k)));
                            hv_chipRowH.Dispose();
                            hv_chipRowH = ExpTmpLocalVar_chipRowH;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipColH = hv_chipColH.TupleConcat(
                                hv_measColP2h.TupleSelect(hv_ChipH.TupleSelect(hv_k)));
                            hv_chipColH.Dispose();
                            hv_chipColH = ExpTmpLocalVar_chipColH;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossH.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossH, hv_measRowP2h.TupleSelect(
                            hv_ChipH.TupleSelect(hv_k)), hv_measColP2h.TupleSelect(hv_ChipH.TupleSelect(
                            hv_k)), 6, (new HTuple(45)).TupleRad());
                    }
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    hv_ParallelDir.Dispose();
                    hv_ParallelDir = -1;
                }
                else
                {
                    hv_ParallelDir.Dispose();
                    hv_ParallelDir = 1;
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measDistLineH.Dispose();
                    HOperatorSet.GenParallelContourXld(ho_measBaseLineH, out ho_measDistLineH,
                        "regression_normal", (hv_ParallelDir * hv_StdrDist) - 1);
                }
                ho_measDistLineRegH.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measDistLineH, out ho_measDistLineRegH,
                    "filled");
                ho_measBaseLineRegH.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measBaseLineH, out ho_measBaseLineRegH,
                    "filled");
                ho_RegionUnion1.Dispose();
                HOperatorSet.Union2(ho_measBaseLineRegH, ho_measDistLineRegH, out ho_RegionUnion1
                    );
                hv_Row4.Dispose(); hv_Column3.Dispose(); hv_Phi2.Dispose(); hv_Length12.Dispose(); hv_Length22.Dispose();
                HOperatorSet.SmallestRectangle2(ho_RegionUnion1, out hv_Row4, out hv_Column3,
                    out hv_Phi2, out hv_Length12, out hv_Length22);
                ho_Rectangle1.Dispose();
                HOperatorSet.GenRectangle2(out ho_Rectangle1, hv_Row4, hv_Column3, hv_Phi2,
                    hv_Length12, hv_Length22);

                ho_RegionIntersection1.Dispose();
                HOperatorSet.Intersection(ho_Rectangle1, ho_SelectedRegions2, out ho_RegionIntersection1
                    );
                ho_chipH.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionIntersection1, out ho_chipH, 1, 3);
                ho_chipCandidateH.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidateH);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_chipCandidateH, ho_chipH, out ExpTmpOutVar_0);
                    ho_chipCandidateH.Dispose();
                    ho_chipCandidateH = ExpTmpOutVar_0;
                }



                //*****
                //檢測導角斜邊 chip
                //*****
                //* 以斜邊做為量測基準線
                //* 產生量測線 S
                hv_corRowS.Dispose(); hv_corColS.Dispose();
                HOperatorSet.GetContourXld(ho_cornerS, out hv_corRowS, out hv_corColS);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_oriPhiS.Dispose();
                    HOperatorSet.LineOrientation(hv_corRowS.TupleSelect(0), hv_corColS.TupleSelect(
                        0), hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(1), out hv_oriPhiS);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(
                        1), hv_oriPhiS, hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(1),
                        0, out hv_HomMat2D);
                }
                ho_cornerOfmS.Dispose();
                HOperatorSet.AffineTransContourXld(ho_cornerS, out ho_cornerOfmS, hv_HomMat2D);

                hv_measBaseOfmRowS.Dispose(); hv_measBaseOfmColS.Dispose();
                HOperatorSet.GetContourXld(ho_cornerOfmS, out hv_measBaseOfmRowS, out hv_measBaseOfmColS);
                hv_measNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measNum = ((((hv_measBaseOfmColS.TupleSelect(
                        1)) - (hv_measBaseOfmColS.TupleSelect(0)))).TupleAbs()) / hv_measScale;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_measNum = ((hv_measNum.TupleString(
                            ".0f"))).TupleNumber();
                        hv_measNum.Dispose();
                        hv_measNum = ExpTmpLocalVar_measNum;
                    }
                }
                ho_measLineOfmS.Dispose();
                HOperatorSet.GenEmptyObj(out ho_measLineOfmS);
                HTuple end_val563 = hv_measNum - 1;
                HTuple step_val563 = 1;
                for (hv_i = 0; hv_i.Continue(end_val563, step_val563); hv_i = hv_i.TupleAdd(step_val563))
                {
                    hv_col.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_col = (hv_measBaseOfmColS.TupleSelect(
                            1)) + (hv_i * hv_measScale);
                    }
                    if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseOfmRowS.TupleSelect(
                                1)) - 1)).TupleConcat((hv_measBaseOfmRowS.TupleSelect(1)) + 40), hv_col.TupleConcat(
                                hv_col));
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseOfmRowS.TupleSelect(
                                1)) - 1)).TupleConcat((hv_measBaseOfmRowS.TupleSelect(1)) - 40), hv_col.TupleConcat(
                                hv_col));
                        }
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_measLineOfmS, ho_Line, out ExpTmpOutVar_0);
                        ho_measLineOfmS.Dispose();
                        ho_measLineOfmS = ExpTmpOutVar_0;
                    }
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                ho_measLineS.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measLineOfmS, out ho_measLineS, hv_HomMat2DInvert);

                //* 產生 S 玻璃邊緣 contours
                ho_cornerRegS.Dispose();
                HOperatorSet.GenRegionContourXld(ho_cornerS, out ho_cornerRegS, "filled");
                hv_Row11.Dispose(); hv_Column11.Dispose(); hv_Row21.Dispose(); hv_Column21.Dispose();
                HOperatorSet.SmallestRectangle1(ho_cornerRegS, out hv_Row11, out hv_Column11,
                    out hv_Row21, out hv_Column21);
                ho_RoiS.Dispose();
                HOperatorSet.GenRectangle1(out ho_RoiS, hv_Row11, hv_Column11, hv_Row21,
                    hv_Column21);
                ho_ImageReduced4.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_RoiS, out ho_ImageReduced4
                    );
                ho_Region3.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced4, out ho_Region3, 0, 10);
                ho_ConnectedRegions4.Dispose();
                HOperatorSet.Connection(ho_Region3, out ho_ConnectedRegions4);
                ho_SelectedRegions3.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions4, out ho_SelectedRegions3,
                    "max_area", 70);
                ho_backgroundEdgesS.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions3, out ho_backgroundEdgesS,
                    "border");

                //* 量測
                ho_measLineSortedS.Dispose();
                HOperatorSet.SortContoursXld(ho_measLineS, out ho_measLineSortedS, "upper_left",
                    "true", "column");
                hv_measLineNumS.Dispose();
                HOperatorSet.CountObj(ho_measLineSortedS, out hv_measLineNumS);
                hv_corRowS.Dispose(); hv_corColS.Dispose();
                HOperatorSet.GetContourXld(ho_cornerS, out hv_corRowS, out hv_corColS);
                hv_measRowP1s.Dispose();
                hv_measRowP1s = new HTuple();
                hv_measColP1s.Dispose();
                hv_measColP1s = new HTuple();
                hv_measRowP2s.Dispose();
                hv_measRowP2s = new HTuple();
                hv_measColP2s.Dispose();
                hv_measColP2s = new HTuple();
                hv_DistP12s.Dispose();
                hv_DistP12s = new HTuple();
                HTuple end_val595 = hv_measLineNumS - 1;
                HTuple step_val595 = 1;
                for (hv_i = 0; hv_i.Continue(end_val595, step_val595); hv_i = hv_i.TupleAdd(step_val595))
                {

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ml.Dispose();
                        HOperatorSet.SelectObj(ho_measLineSortedS, out ho_ml, hv_i + 1);
                    }
                    hv_measLineRow.Dispose(); hv_measLineCol.Dispose();
                    HOperatorSet.GetContourXld(ho_ml, out hv_measLineRow, out hv_measLineCol);

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowP1.Dispose(); hv_ColP1.Dispose(); hv_IsOverlapping3.Dispose();
                        HOperatorSet.IntersectionLines(hv_corRowS.TupleSelect(0), hv_corColS.TupleSelect(
                            0), hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(1), hv_measLineRow.TupleSelect(
                            0), hv_measLineCol.TupleSelect(0), hv_measLineRow.TupleSelect(1), hv_measLineCol.TupleSelect(
                            1), out hv_RowP1, out hv_ColP1, out hv_IsOverlapping3);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP1, hv_ColP1, 6, (new HTuple(45)).TupleRad()
                            );
                    }

                    if ((int)(new HTuple(hv_IsOverlapping3.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP1s = hv_measRowP1s.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP1s.Dispose();
                                hv_measRowP1s = ExpTmpLocalVar_measRowP1s;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP1s = hv_measColP1s.TupleConcat(
                                    hv_ColP1);
                                hv_measColP1s.Dispose();
                                hv_measColP1s = ExpTmpLocalVar_measColP1s;
                            }
                        }
                    }

                    hv_RowP2.Dispose(); hv_ColP2.Dispose(); hv_IsOverlapping5.Dispose();
                    HOperatorSet.IntersectionContoursXld(ho_ml, ho_backgroundEdgesS, "mutual",
                        out hv_RowP2, out hv_ColP2, out hv_IsOverlapping5);
                    //if (IsOverlapping5=0 and |RowP2|>0)
                    //measRowP2s := [measRowP2s,RowP2]
                    //measColP2s := [measColP2s,ColP2]
                    //else
                    //measRowP2s := [measRowP2s,RowP1]
                    //measColP2s := [measColP2s,ColP1]
                    //endif

                    if ((int)(new HTuple((new HTuple(hv_RowP2.TupleLength())).TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2s = hv_measRowP2s.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP2s.Dispose();
                                hv_measRowP2s = ExpTmpLocalVar_measRowP2s;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2s = hv_measColP2s.TupleConcat(
                                    hv_ColP1);
                                hv_measColP2s.Dispose();
                                hv_measColP2s = ExpTmpLocalVar_measColP2s;
                            }
                        }
                    }
                    else
                    {
                        hv_idx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColP2, out hv_idx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2s = hv_measRowP2s.TupleConcat(
                                    hv_RowP2.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                                    )) - 1)));
                                hv_measRowP2s.Dispose();
                                hv_measRowP2s = ExpTmpLocalVar_measRowP2s;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2s = hv_measColP2s.TupleConcat(
                                    hv_ColP2.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                                    )) - 1)));
                                hv_measColP2s.Dispose();
                                hv_measColP2s = ExpTmpLocalVar_measColP2s;
                            }
                        }
                        //*     elseif(IsOverlapping5=0)
                        //measRowP2s := [measRowP2s,RowP2]
                        //measColP2s := [measColP2s,ColP2]
                        //*     elseif(IsOverlapping5=1) // 沒有相交點表示玻璃己破到沒邊緣
                        //tuple_sort_index (ColP2, Indices1)
                        //measRowP2s := [measRowP2s,RowP2[Indices1[|Indices1|-1]]]
                        //measColP2s := [measColP2s,ColP2[Indices1[|Indices1|-1]]]
                    }

                    //* 量測 P1-P2 距離
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Distance.Dispose();
                        HOperatorSet.DistancePp(hv_measRowP1s.TupleSelect(hv_i), hv_measColP1s.TupleSelect(
                            hv_i), hv_measRowP2s.TupleSelect(hv_i), hv_measColP2s.TupleSelect(hv_i),
                            out hv_Distance);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DistP12s = hv_DistP12s.TupleConcat(
                                hv_Distance);
                            hv_DistP12s.Dispose();
                            hv_DistP12s = ExpTmpLocalVar_DistP12s;
                        }
                    }
                }

                //* 玻璃標準 S 寬度(導角斜邊若無破碎，和 cornerS 距離理想是 0)
                hv_StdrDist.Dispose();
                hv_StdrDist = 0;

                //* 找出大於標準寬度的 index
                hv_ChipS.Dispose();
                hv_ChipS = new HTuple();
                for (hv_j = 0; (int)hv_j <= (int)((new HTuple(hv_DistP12s.TupleLength())) - 1); hv_j = (int)hv_j + 1)
                {
                    if ((int)(new HTuple(((hv_DistP12s.TupleSelect(hv_j))).TupleGreater(hv_StdrDist + 2))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ChipS = hv_ChipS.TupleConcat(
                                    hv_j);
                                hv_ChipS.Dispose();
                                hv_ChipS = ExpTmpLocalVar_ChipS;
                            }
                        }
                    }
                }
                //* 標示小於標準寬度的交接點 (暫時方便看)
                hv_chipRowS.Dispose();
                hv_chipRowS = new HTuple();
                hv_chipColS.Dispose();
                hv_chipColS = new HTuple();
                for (hv_k = 0; (int)hv_k <= (int)((new HTuple(hv_ChipS.TupleLength())) - 1); hv_k = (int)hv_k + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipRowS = hv_chipRowS.TupleConcat(
                                hv_measRowP2s.TupleSelect(hv_ChipS.TupleSelect(hv_k)));
                            hv_chipRowS.Dispose();
                            hv_chipRowS = ExpTmpLocalVar_chipRowS;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipColS = hv_chipColS.TupleConcat(
                                hv_measColP2s.TupleSelect(hv_ChipS.TupleSelect(hv_k)));
                            hv_chipColS.Dispose();
                            hv_chipColS = ExpTmpLocalVar_chipColS;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossS.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossS, hv_measRowP2s.TupleSelect(
                            hv_ChipS.TupleSelect(hv_k)), hv_measColP2s.TupleSelect(hv_ChipS.TupleSelect(
                            hv_k)), 6, (new HTuple(45)).TupleRad());
                    }
                }

                hv_Row5.Dispose(); hv_Column4.Dispose(); hv_Phi3.Dispose(); hv_Length13.Dispose(); hv_Length23.Dispose();
                HOperatorSet.SmallestRectangle2(ho_cornerReg, out hv_Row5, out hv_Column4,
                    out hv_Phi3, out hv_Length13, out hv_Length23);
                ho_Rectangle2.Dispose();
                HOperatorSet.GenRectangle2(out ho_Rectangle2, hv_Row5, hv_Column4, hv_Phi3,
                    hv_Length13, hv_Length23);
                ho_chipS.Dispose();
                HOperatorSet.Difference(ho_SelectedRegions3, ho_corRegDilation, out ho_chipS
                    );
                ho_chipCandidateS.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidateS);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_chipCandidateS, ho_chipS, out ExpTmpOutVar_0);
                    ho_chipCandidateS.Dispose();
                    ho_chipCandidateS = ExpTmpOutVar_0;
                }


                ho_chipCandidateV2.Dispose();
                HOperatorSet.Connection(ho_chipCandidateV, out ho_chipCandidateV2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_chipCandidateV3.Dispose();
                    HOperatorSet.SelectShape(ho_chipCandidateV2, out ho_chipCandidateV3, (new HTuple("width")).TupleConcat(
                        "height"), "and", hv_chipMinWidth.TupleConcat(hv_chipMinHeight), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }

                ho_chipCandidateH2.Dispose();
                HOperatorSet.Connection(ho_chipCandidateH, out ho_chipCandidateH2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_chipCandidateH3.Dispose();
                    HOperatorSet.SelectShape(ho_chipCandidateH2, out ho_chipCandidateH3, (new HTuple("width")).TupleConcat(
                        "height"), "and", hv_chipMinWidth.TupleConcat(hv_chipMinHeight), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }

                ho_chipCandidateS2.Dispose();
                HOperatorSet.Connection(ho_chipCandidateS, out ho_chipCandidateS2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_chipCandidateS3.Dispose();
                    HOperatorSet.SelectShape(ho_chipCandidateS2, out ho_chipCandidateS3, (new HTuple("width")).TupleConcat(
                        "height"), "and", hv_chipMinWidth.TupleConcat(hv_chipMinHeight), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }


                ho_corChipping.Dispose();
                HOperatorSet.GenEmptyObj(out ho_corChipping);
                hv_AreaV.Dispose(); hv_Row6.Dispose(); hv_Column5.Dispose();
                HOperatorSet.AreaCenter(ho_chipCandidateV3, out hv_AreaV, out hv_Row6, out hv_Column5);
                if ((int)(new HTuple((new HTuple(hv_AreaV.TupleLength())).TupleGreater(0))) != 0)
                {
                    hv_IsInsideV.Dispose();
                    hv_IsInsideV = 0;

                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho_chipCandidateV3, out hv_Number);
                    HTuple end_val680 = hv_Number;
                    HTuple step_val680 = 1;
                    for (hv_I = 1; hv_I.Continue(end_val680, step_val680); hv_I = hv_I.TupleAdd(step_val680))
                    {
                        ho_ObjectSelected.Dispose();
                        HOperatorSet.SelectObj(ho_chipCandidateV3, out ho_ObjectSelected, hv_I);
                        hv_ItSCount.Dispose();
                        hv_ItSCount = 0;

                        hv_Row12.Dispose(); hv_Column12.Dispose(); hv_Row22.Dispose(); hv_Column22.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_ObjectSelected, out hv_Row12, out hv_Column12,
                            out hv_Row22, out hv_Column22);
                        hv_Height.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Height = ((hv_Row22 - hv_Row12)).TupleAbs()
                                ;
                        }
                        hv_itrNum.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_itrNum = hv_Height / 4;
                        }

                        ho_chipCandidateDilation3.Dispose();
                        HOperatorSet.DilationRectangle1(ho_ObjectSelected, out ho_chipCandidateDilation3,
                            5, 5);
                        for (hv_V = 0; (int)hv_V <= (int)((new HTuple(hv_chipRowV.TupleLength())) - 1); hv_V = (int)hv_V + 1)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_Cross1.Dispose();
                                HOperatorSet.GenCrossContourXld(out ho_Cross1, hv_chipRowV.TupleSelect(
                                    hv_V), hv_chipColV.TupleSelect(hv_V), 6, (new HTuple(45)).TupleRad()
                                    );
                            }
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_IsInsideV.Dispose();
                                HOperatorSet.TestRegionPoint(ho_chipCandidateDilation3, hv_chipRowV.TupleSelect(
                                    hv_V), hv_chipColV.TupleSelect(hv_V), out hv_IsInsideV);
                            }

                            if ((int)(hv_IsInsideV) != 0)
                            {
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    {
                                        HTuple
                                          ExpTmpLocalVar_ItSCount = hv_ItSCount + 1;
                                        hv_ItSCount.Dispose();
                                        hv_ItSCount = ExpTmpLocalVar_ItSCount;
                                    }
                                }
                            }
                            if ((int)(new HTuple(hv_ItSCount.TupleGreater(hv_itrNum / 3))) != 0)
                            {
                                //排除假缺口
                                hv_Height_Val.Dispose();
                                HOperatorSet.RegionFeatures(ho_ObjectSelected, "height", out hv_Height_Val);
                                if ((int)(new HTuple(((hv_Height_Val.TupleSelect(0))).TupleLess(hv_chipFakeHeight))) != 0)
                                {
                                    {
                                        HObject ExpTmpOutVar_0;
                                        HOperatorSet.ConcatObj(ho_corChipping, ho_ObjectSelected, out ExpTmpOutVar_0
                                            );
                                        ho_corChipping.Dispose();
                                        ho_corChipping = ExpTmpOutVar_0;
                                    }
                                }
                                break;
                            }
                        }

                    }
                }

                hv_AreaH.Dispose(); hv_Row6.Dispose(); hv_Column5.Dispose();
                HOperatorSet.AreaCenter(ho_chipCandidateH3, out hv_AreaH, out hv_Row6, out hv_Column5);
                if ((int)(new HTuple((new HTuple(hv_AreaH.TupleLength())).TupleGreater(0))) != 0)
                {
                    hv_IsInsideH.Dispose();
                    hv_IsInsideH = 0;
                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho_chipCandidateH3, out hv_Number);
                    HTuple end_val713 = hv_Number;
                    HTuple step_val713 = 1;
                    for (hv_I = 1; hv_I.Continue(end_val713, step_val713); hv_I = hv_I.TupleAdd(step_val713))
                    {
                        ho_ObjectSelected.Dispose();
                        HOperatorSet.SelectObj(ho_chipCandidateH3, out ho_ObjectSelected, hv_I);
                        ho_chipCandidateDilation3.Dispose();
                        HOperatorSet.DilationRectangle1(ho_ObjectSelected, out ho_chipCandidateDilation3,
                            5, 5);
                        for (hv_H = 0; (int)hv_H <= (int)((new HTuple(hv_chipRowH.TupleLength())) - 1); hv_H = (int)hv_H + 1)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_IsInsideH.Dispose();
                                HOperatorSet.TestRegionPoint(ho_chipCandidateDilation3, hv_chipRowH.TupleSelect(
                                    hv_H), hv_chipColH.TupleSelect(hv_H), out hv_IsInsideH);
                            }
                            if ((int)(hv_IsInsideH) != 0)
                            {
                                //排除假缺口
                                hv_Height_Val.Dispose();
                                HOperatorSet.RegionFeatures(ho_ObjectSelected, "height", out hv_Height_Val);
                                if ((int)(new HTuple(((hv_Height_Val.TupleSelect(0))).TupleLess(hv_chipFakeHeight))) != 0)
                                {
                                    {
                                        HObject ExpTmpOutVar_0;
                                        HOperatorSet.ConcatObj(ho_corChipping, ho_ObjectSelected, out ExpTmpOutVar_0
                                            );
                                        ho_corChipping.Dispose();
                                        ho_corChipping = ExpTmpOutVar_0;
                                    }
                                }
                                break;
                            }
                        }
                    }
                }

                hv_AreaS.Dispose(); hv_Row6.Dispose(); hv_Column5.Dispose();
                HOperatorSet.AreaCenter(ho_chipCandidateS3, out hv_AreaS, out hv_Row6, out hv_Column5);
                if ((int)(new HTuple((new HTuple(hv_AreaS.TupleLength())).TupleGreater(0))) != 0)
                {
                    hv_IsInsideS.Dispose();
                    hv_IsInsideS = 0;
                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho_chipCandidateS3, out hv_Number);
                    HTuple end_val734 = hv_Number;
                    HTuple step_val734 = 1;
                    for (hv_I = 1; hv_I.Continue(end_val734, step_val734); hv_I = hv_I.TupleAdd(step_val734))
                    {
                        ho_ObjectSelected.Dispose();
                        HOperatorSet.SelectObj(ho_chipCandidateS3, out ho_ObjectSelected, hv_I);
                        ho_chipCandidateDilation3.Dispose();
                        HOperatorSet.DilationRectangle1(ho_ObjectSelected, out ho_chipCandidateDilation3,
                            5, 5);
                        for (hv_S = 0; (int)hv_S <= (int)((new HTuple(hv_chipRowS.TupleLength())) - 1); hv_S = (int)hv_S + 1)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_IsInsideS.Dispose();
                                HOperatorSet.TestRegionPoint(ho_chipCandidateDilation3, hv_chipRowS.TupleSelect(
                                    hv_S), hv_chipColS.TupleSelect(hv_S), out hv_IsInsideS);
                            }
                            if ((int)(hv_IsInsideS) != 0)
                            {
                                //排除假缺口
                                hv_Height_Val.Dispose();
                                HOperatorSet.RegionFeatures(ho_ObjectSelected, "height", out hv_Height_Val);
                                if ((int)(new HTuple(((hv_Height_Val.TupleSelect(0))).TupleLess(hv_chipFakeHeight))) != 0)
                                {
                                    {
                                        HObject ExpTmpOutVar_0;
                                        HOperatorSet.ConcatObj(ho_corChipping, ho_ObjectSelected, out ExpTmpOutVar_0
                                            );
                                        ho_corChipping.Dispose();
                                        ho_corChipping = ExpTmpOutVar_0;
                                    }
                                }
                                break;
                            }
                        }
                    }
                }







                //corChipping
                //dev_update_on ()
                hv_T2.Dispose();
                HOperatorSet.CountSeconds(out hv_T2);
                hv_T.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_T = (hv_T2 - hv_T1) * 1000;
                }
                hv_status.Dispose();
                hv_status = 0;
                //catch (Exception)
                //status := -1
                //endtry
                ho_image_COPY_INP_TMP.Dispose();
                ho_EmptyObject.Dispose();
                ho_chipCandidate.Dispose();
                ho_bgThr.Dispose();
                ho_RegionOpening4.Dispose();
                ho_bgCandidate.Dispose();
                ho_bgReg.Dispose();
                ho_bgRegFillUp.Dispose();
                ho_cofReg.Dispose();
                ho_cofRegDilation.Dispose();
                ho_cofSideLine.Dispose();
                ho_corRegDilation.Dispose();
                ho_RegionTrans.Dispose();
                ho_corSide.Dispose();
                ho_ROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_LineL1.Dispose();
                ho_refGlassLine2.Dispose();
                ho_ImageReduced5.Dispose();
                ho_Region4.Dispose();
                ho_RegionOpening5.Dispose();
                ho_RegionClosing.Dispose();
                ho_LineL2.Dispose();
                ho_Cross.Dispose();
                ho_measBaseLineV.Dispose();
                ho_measRange.Dispose();
                ho_measBaseMlgLineV.Dispose();
                ho_measBaseFitLineV.Dispose();
                ho_measBaseFitLineExV.Dispose();
                ho_measBaseFitLineExOFM.Dispose();
                ho_measOfmLineV.Dispose();
                ho_Line.Dispose();
                ho_measLineV.Dispose();
                ho_RoiV.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_backgroundEdgesV.Dispose();
                ho_measLineSortedV.Dispose();
                ho_ml.Dispose();
                ho_CrossChipV.Dispose();
                ho_measDistLineV.Dispose();
                ho_MeasRectangle2.Dispose();
                ho_measDistMlgLine.Dispose();
                ho_measDistMlgLineReg.Dispose();
                ho_measBaseFitLineExReg.Dispose();
                ho_RegionUnion.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionIntersection.Dispose();
                ho_chipV.Dispose();
                ho_chipCandidateV.Dispose();
                ho_crossRoiH.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region2.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_RegionComplement.Dispose();
                ho_ImageMean.Dispose();
                ho_RegionDynThresh.Dispose();
                ho_RegionOpening2.Dispose();
                ho_RegionClosing3.Dispose();
                ho_crossAlignCandidate.Dispose();
                ho_crossAlignCandidate2.Dispose();
                ho_crossAlignCandidate3.Dispose();
                ho_crossAlignCandidateSorted.Dispose();
                ho_crossAlignReg.Dispose();
                ho_Cross2.Dispose();
                ho_measBaseLineH.Dispose();
                ho_measBaseLineOfmH.Dispose();
                ho_measLineOfmH.Dispose();
                ho_measLineH.Dispose();
                ho_RoiH.Dispose();
                ho_ImageReduced3.Dispose();
                ho_ConnectedRegions5.Dispose();
                ho_RegionFillUp1.Dispose();
                ho_RegionUnion3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_backgroundEdgesH.Dispose();
                ho_measLineSortedH.Dispose();
                ho_ml1stH.Dispose();
                ho_CrossH.Dispose();
                ho_measDistLineH.Dispose();
                ho_measDistLineRegH.Dispose();
                ho_measBaseLineRegH.Dispose();
                ho_RegionUnion1.Dispose();
                ho_Rectangle1.Dispose();
                ho_RegionIntersection1.Dispose();
                ho_chipH.Dispose();
                ho_chipCandidateH.Dispose();
                ho_cornerOfmS.Dispose();
                ho_measLineOfmS.Dispose();
                ho_measLineS.Dispose();
                ho_cornerRegS.Dispose();
                ho_RoiS.Dispose();
                ho_ImageReduced4.Dispose();
                ho_Region3.Dispose();
                ho_ConnectedRegions4.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_backgroundEdgesS.Dispose();
                ho_measLineSortedS.Dispose();
                ho_CrossS.Dispose();
                ho_Rectangle2.Dispose();
                ho_chipS.Dispose();
                ho_chipCandidateS.Dispose();
                ho_chipCandidateV2.Dispose();
                ho_chipCandidateV3.Dispose();
                ho_chipCandidateH2.Dispose();
                ho_chipCandidateH3.Dispose();
                ho_chipCandidateS2.Dispose();
                ho_chipCandidateS3.Dispose();
                ho_ObjectSelected.Dispose();
                ho_chipCandidateDilation3.Dispose();
                ho_Cross1.Dispose();

                hv_T1.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cofNo.Dispose();
                hv_cofSide.Dispose();
                hv_cornerSide.Dispose();
                hv_cofSideLineRow.Dispose();
                hv_cofSideLineCol.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_UsedThreshold.Dispose();
                hv_LineRowL1.Dispose();
                hv_LineColL1.Dispose();
                hv_Indices.Dispose();
                hv_UsedThreshold1.Dispose();
                hv_LineRowL2.Dispose();
                hv_LineColL2.Dispose();
                hv_LineBeginRowL.Dispose();
                hv_LineBeginColL.Dispose();
                hv_IsOverlapping.Dispose();
                hv_corSideRow.Dispose();
                hv_corSideCol.Dispose();
                hv_LineEndRowL.Dispose();
                hv_LineEndColL.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_CorLinePhi.Dispose();
                hv_CorLineDeg.Dispose();
                hv_MlgRefLinePhi.Dispose();
                hv_MlgRefLineDeg.Dispose();
                hv_measBaseLineRowV.Dispose();
                hv_measBaseLineColV.Dispose();
                hv_sidx.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_RowP.Dispose();
                hv_ColP.Dispose();
                hv_IsEmpty.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();
                hv_measBaseFitLineRowV.Dispose();
                hv_measBaseFitLineColV.Dispose();
                hv_measBaseLineBeginRow.Dispose();
                hv_measBaseLineBeginCol.Dispose();
                hv_measBaseLineEndRow.Dispose();
                hv_measBaseLineEndCol.Dispose();
                hv_measBaseFitLineExRowV.Dispose();
                hv_measBaseFitLineExColV.Dispose();
                hv_OriPhiV.Dispose();
                hv_OFMPhiV.Dispose();
                hv_HomMat2D.Dispose();
                hv_MeasNum.Dispose();
                hv_i.Dispose();
                hv_Row.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_cofSideLineRow1.Dispose();
                hv_cofSideLineCol1.Dispose();
                hv_cofSideLineRow2.Dispose();
                hv_cofSideLineCol2.Dispose();
                hv_corSideRow1.Dispose();
                hv_corSideCol1.Dispose();
                hv_corSideRow2.Dispose();
                hv_corSideCol2.Dispose();
                hv_measBaseLineVRow1.Dispose();
                hv_measBaseLineVCol1.Dispose();
                hv_measBaseLineVRow2.Dispose();
                hv_measBaseLineVCol2.Dispose();
                hv_RoiR1.Dispose();
                hv_RoiC1.Dispose();
                hv_RoiR2.Dispose();
                hv_RoiC2.Dispose();
                hv_measLineNum.Dispose();
                hv_measBaseLineVRow.Dispose();
                hv_measBaseLineVCol.Dispose();
                hv_measRowP1v.Dispose();
                hv_measColP1v.Dispose();
                hv_measRowP2v.Dispose();
                hv_measColP2v.Dispose();
                hv_DistP12v.Dispose();
                hv_measLineRow.Dispose();
                hv_measLineCol.Dispose();
                hv_RowP1.Dispose();
                hv_ColP1.Dispose();
                hv_IsOverlapping3.Dispose();
                hv_RowP2.Dispose();
                hv_ColP2.Dispose();
                hv_IsOverlapping5.Dispose();
                hv_Distance.Dispose();
                hv_DistP12vIdx.Dispose();
                hv_dist_sum.Dispose();
                hv_StdrDist.Dispose();
                hv_dist.Dispose();
                hv_ChipV.Dispose();
                hv_j.Dispose();
                hv_chipRowV.Dispose();
                hv_chipColV.Dispose();
                hv_k.Dispose();
                hv_ParalleDir.Dispose();
                hv_measDistLineRowV.Dispose();
                hv_measDistLinColV.Dispose();
                hv_idx.Dispose();
                hv_Column.Dispose();
                hv_measBaseLineLength.Dispose();
                hv_measDistLineLength.Dispose();
                hv_measDistMlgLineRow.Dispose();
                hv_measDistMlgLineCol.Dispose();
                hv_b_idx.Dispose();
                hv_d_idx.Dispose();
                hv_basePhi.Dispose();
                hv_distPhi.Dispose();
                hv_baseDeg.Dispose();
                hv_distDeg.Dispose();
                hv_Phi.Dispose();
                hv_LineBeginRow.Dispose();
                hv_LineBeginCol.Dispose();
                hv_IsOverlapping2.Dispose();
                hv_LineEndRow.Dispose();
                hv_LineEndCol.Dispose();
                hv_Row3.Dispose();
                hv_Phi1.Dispose();
                hv_Length11.Dispose();
                hv_Length21.Dispose();
                hv_Number1.Dispose();
                hv_Mean.Dispose();
                hv_Deviation.Dispose();
                hv_grayMinMax.Dispose();
                hv_crossRowC.Dispose();
                hv_crossColC.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_projRow.Dispose();
                hv_projCol.Dispose();
                hv_OriPhiH.Dispose();
                hv_measBaseLineOfmRowH.Dispose();
                hv_baseMeasLineOfmColH.Dispose();
                hv_measNum.Dispose();
                hv_col.Dispose();
                hv_measLineNumH.Dispose();
                hv_measBaseLineRowH.Dispose();
                hv_measBaseLineColH.Dispose();
                hv_measRowP1h.Dispose();
                hv_measColP1h.Dispose();
                hv_measRowP2h.Dispose();
                hv_measColP2h.Dispose();
                hv_DistP12h.Dispose();
                hv_corRowH.Dispose();
                hv_corColH.Dispose();
                hv_ml1stRowH.Dispose();
                hv_ml1stRowCol.Dispose();
                hv_stdRowH.Dispose();
                hv_stdColH.Dispose();
                hv_IsOverlapping4.Dispose();
                hv_ChipH.Dispose();
                hv_chipRowH.Dispose();
                hv_chipColH.Dispose();
                hv_ParallelDir.Dispose();
                hv_Row4.Dispose();
                hv_Column3.Dispose();
                hv_Phi2.Dispose();
                hv_Length12.Dispose();
                hv_Length22.Dispose();
                hv_corRowS.Dispose();
                hv_corColS.Dispose();
                hv_oriPhiS.Dispose();
                hv_measBaseOfmRowS.Dispose();
                hv_measBaseOfmColS.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();
                hv_Column21.Dispose();
                hv_measLineNumS.Dispose();
                hv_measRowP1s.Dispose();
                hv_measColP1s.Dispose();
                hv_measRowP2s.Dispose();
                hv_measColP2s.Dispose();
                hv_DistP12s.Dispose();
                hv_ChipS.Dispose();
                hv_chipRowS.Dispose();
                hv_chipColS.Dispose();
                hv_Row5.Dispose();
                hv_Column4.Dispose();
                hv_Phi3.Dispose();
                hv_Length13.Dispose();
                hv_Length23.Dispose();
                hv_AreaV.Dispose();
                hv_Row6.Dispose();
                hv_Column5.Dispose();
                hv_IsInsideV.Dispose();
                hv_Number.Dispose();
                hv_I.Dispose();
                hv_ItSCount.Dispose();
                hv_Row12.Dispose();
                hv_Column12.Dispose();
                hv_Row22.Dispose();
                hv_Column22.Dispose();
                hv_itrNum.Dispose();
                hv_V.Dispose();
                hv_Height_Val.Dispose();
                hv_AreaH.Dispose();
                hv_IsInsideH.Dispose();
                hv_H.Dispose();
                hv_AreaS.Dispose();
                hv_IsInsideS.Dispose();
                hv_S.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_image_COPY_INP_TMP.Dispose();
                ho_EmptyObject.Dispose();
                ho_chipCandidate.Dispose();
                ho_bgThr.Dispose();
                ho_RegionOpening4.Dispose();
                ho_bgCandidate.Dispose();
                ho_bgReg.Dispose();
                ho_bgRegFillUp.Dispose();
                ho_cofReg.Dispose();
                ho_cofRegDilation.Dispose();
                ho_cofSideLine.Dispose();
                ho_corRegDilation.Dispose();
                ho_RegionTrans.Dispose();
                ho_corSide.Dispose();
                ho_ROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_LineL1.Dispose();
                ho_refGlassLine2.Dispose();
                ho_ImageReduced5.Dispose();
                ho_Region4.Dispose();
                ho_RegionOpening5.Dispose();
                ho_RegionClosing.Dispose();
                ho_LineL2.Dispose();
                ho_Cross.Dispose();
                ho_measBaseLineV.Dispose();
                ho_measRange.Dispose();
                ho_measBaseMlgLineV.Dispose();
                ho_measBaseFitLineV.Dispose();
                ho_measBaseFitLineExV.Dispose();
                ho_measBaseFitLineExOFM.Dispose();
                ho_measOfmLineV.Dispose();
                ho_Line.Dispose();
                ho_measLineV.Dispose();
                ho_RoiV.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_backgroundEdgesV.Dispose();
                ho_measLineSortedV.Dispose();
                ho_ml.Dispose();
                ho_CrossChipV.Dispose();
                ho_measDistLineV.Dispose();
                ho_MeasRectangle2.Dispose();
                ho_measDistMlgLine.Dispose();
                ho_measDistMlgLineReg.Dispose();
                ho_measBaseFitLineExReg.Dispose();
                ho_RegionUnion.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionIntersection.Dispose();
                ho_chipV.Dispose();
                ho_chipCandidateV.Dispose();
                ho_crossRoiH.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region2.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_RegionComplement.Dispose();
                ho_ImageMean.Dispose();
                ho_RegionDynThresh.Dispose();
                ho_RegionOpening2.Dispose();
                ho_RegionClosing3.Dispose();
                ho_crossAlignCandidate.Dispose();
                ho_crossAlignCandidate2.Dispose();
                ho_crossAlignCandidate3.Dispose();
                ho_crossAlignCandidateSorted.Dispose();
                ho_crossAlignReg.Dispose();
                ho_Cross2.Dispose();
                ho_measBaseLineH.Dispose();
                ho_measBaseLineOfmH.Dispose();
                ho_measLineOfmH.Dispose();
                ho_measLineH.Dispose();
                ho_RoiH.Dispose();
                ho_ImageReduced3.Dispose();
                ho_ConnectedRegions5.Dispose();
                ho_RegionFillUp1.Dispose();
                ho_RegionUnion3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_backgroundEdgesH.Dispose();
                ho_measLineSortedH.Dispose();
                ho_ml1stH.Dispose();
                ho_CrossH.Dispose();
                ho_measDistLineH.Dispose();
                ho_measDistLineRegH.Dispose();
                ho_measBaseLineRegH.Dispose();
                ho_RegionUnion1.Dispose();
                ho_Rectangle1.Dispose();
                ho_RegionIntersection1.Dispose();
                ho_chipH.Dispose();
                ho_chipCandidateH.Dispose();
                ho_cornerOfmS.Dispose();
                ho_measLineOfmS.Dispose();
                ho_measLineS.Dispose();
                ho_cornerRegS.Dispose();
                ho_RoiS.Dispose();
                ho_ImageReduced4.Dispose();
                ho_Region3.Dispose();
                ho_ConnectedRegions4.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_backgroundEdgesS.Dispose();
                ho_measLineSortedS.Dispose();
                ho_CrossS.Dispose();
                ho_Rectangle2.Dispose();
                ho_chipS.Dispose();
                ho_chipCandidateS.Dispose();
                ho_chipCandidateV2.Dispose();
                ho_chipCandidateV3.Dispose();
                ho_chipCandidateH2.Dispose();
                ho_chipCandidateH3.Dispose();
                ho_chipCandidateS2.Dispose();
                ho_chipCandidateS3.Dispose();
                ho_ObjectSelected.Dispose();
                ho_chipCandidateDilation3.Dispose();
                ho_Cross1.Dispose();

                hv_T1.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cofNo.Dispose();
                hv_cofSide.Dispose();
                hv_cornerSide.Dispose();
                hv_cofSideLineRow.Dispose();
                hv_cofSideLineCol.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_UsedThreshold.Dispose();
                hv_LineRowL1.Dispose();
                hv_LineColL1.Dispose();
                hv_Indices.Dispose();
                hv_UsedThreshold1.Dispose();
                hv_LineRowL2.Dispose();
                hv_LineColL2.Dispose();
                hv_LineBeginRowL.Dispose();
                hv_LineBeginColL.Dispose();
                hv_IsOverlapping.Dispose();
                hv_corSideRow.Dispose();
                hv_corSideCol.Dispose();
                hv_LineEndRowL.Dispose();
                hv_LineEndColL.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_CorLinePhi.Dispose();
                hv_CorLineDeg.Dispose();
                hv_MlgRefLinePhi.Dispose();
                hv_MlgRefLineDeg.Dispose();
                hv_measBaseLineRowV.Dispose();
                hv_measBaseLineColV.Dispose();
                hv_sidx.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_RowP.Dispose();
                hv_ColP.Dispose();
                hv_IsEmpty.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();
                hv_measBaseFitLineRowV.Dispose();
                hv_measBaseFitLineColV.Dispose();
                hv_measBaseLineBeginRow.Dispose();
                hv_measBaseLineBeginCol.Dispose();
                hv_measBaseLineEndRow.Dispose();
                hv_measBaseLineEndCol.Dispose();
                hv_measBaseFitLineExRowV.Dispose();
                hv_measBaseFitLineExColV.Dispose();
                hv_OriPhiV.Dispose();
                hv_OFMPhiV.Dispose();
                hv_HomMat2D.Dispose();
                hv_MeasNum.Dispose();
                hv_i.Dispose();
                hv_Row.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_cofSideLineRow1.Dispose();
                hv_cofSideLineCol1.Dispose();
                hv_cofSideLineRow2.Dispose();
                hv_cofSideLineCol2.Dispose();
                hv_corSideRow1.Dispose();
                hv_corSideCol1.Dispose();
                hv_corSideRow2.Dispose();
                hv_corSideCol2.Dispose();
                hv_measBaseLineVRow1.Dispose();
                hv_measBaseLineVCol1.Dispose();
                hv_measBaseLineVRow2.Dispose();
                hv_measBaseLineVCol2.Dispose();
                hv_RoiR1.Dispose();
                hv_RoiC1.Dispose();
                hv_RoiR2.Dispose();
                hv_RoiC2.Dispose();
                hv_measLineNum.Dispose();
                hv_measBaseLineVRow.Dispose();
                hv_measBaseLineVCol.Dispose();
                hv_measRowP1v.Dispose();
                hv_measColP1v.Dispose();
                hv_measRowP2v.Dispose();
                hv_measColP2v.Dispose();
                hv_DistP12v.Dispose();
                hv_measLineRow.Dispose();
                hv_measLineCol.Dispose();
                hv_RowP1.Dispose();
                hv_ColP1.Dispose();
                hv_IsOverlapping3.Dispose();
                hv_RowP2.Dispose();
                hv_ColP2.Dispose();
                hv_IsOverlapping5.Dispose();
                hv_Distance.Dispose();
                hv_DistP12vIdx.Dispose();
                hv_dist_sum.Dispose();
                hv_StdrDist.Dispose();
                hv_dist.Dispose();
                hv_ChipV.Dispose();
                hv_j.Dispose();
                hv_chipRowV.Dispose();
                hv_chipColV.Dispose();
                hv_k.Dispose();
                hv_ParalleDir.Dispose();
                hv_measDistLineRowV.Dispose();
                hv_measDistLinColV.Dispose();
                hv_idx.Dispose();
                hv_Column.Dispose();
                hv_measBaseLineLength.Dispose();
                hv_measDistLineLength.Dispose();
                hv_measDistMlgLineRow.Dispose();
                hv_measDistMlgLineCol.Dispose();
                hv_b_idx.Dispose();
                hv_d_idx.Dispose();
                hv_basePhi.Dispose();
                hv_distPhi.Dispose();
                hv_baseDeg.Dispose();
                hv_distDeg.Dispose();
                hv_Phi.Dispose();
                hv_LineBeginRow.Dispose();
                hv_LineBeginCol.Dispose();
                hv_IsOverlapping2.Dispose();
                hv_LineEndRow.Dispose();
                hv_LineEndCol.Dispose();
                hv_Row3.Dispose();
                hv_Phi1.Dispose();
                hv_Length11.Dispose();
                hv_Length21.Dispose();
                hv_Number1.Dispose();
                hv_Mean.Dispose();
                hv_Deviation.Dispose();
                hv_grayMinMax.Dispose();
                hv_crossRowC.Dispose();
                hv_crossColC.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_projRow.Dispose();
                hv_projCol.Dispose();
                hv_OriPhiH.Dispose();
                hv_measBaseLineOfmRowH.Dispose();
                hv_baseMeasLineOfmColH.Dispose();
                hv_measNum.Dispose();
                hv_col.Dispose();
                hv_measLineNumH.Dispose();
                hv_measBaseLineRowH.Dispose();
                hv_measBaseLineColH.Dispose();
                hv_measRowP1h.Dispose();
                hv_measColP1h.Dispose();
                hv_measRowP2h.Dispose();
                hv_measColP2h.Dispose();
                hv_DistP12h.Dispose();
                hv_corRowH.Dispose();
                hv_corColH.Dispose();
                hv_ml1stRowH.Dispose();
                hv_ml1stRowCol.Dispose();
                hv_stdRowH.Dispose();
                hv_stdColH.Dispose();
                hv_IsOverlapping4.Dispose();
                hv_ChipH.Dispose();
                hv_chipRowH.Dispose();
                hv_chipColH.Dispose();
                hv_ParallelDir.Dispose();
                hv_Row4.Dispose();
                hv_Column3.Dispose();
                hv_Phi2.Dispose();
                hv_Length12.Dispose();
                hv_Length22.Dispose();
                hv_corRowS.Dispose();
                hv_corColS.Dispose();
                hv_oriPhiS.Dispose();
                hv_measBaseOfmRowS.Dispose();
                hv_measBaseOfmColS.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();
                hv_Column21.Dispose();
                hv_measLineNumS.Dispose();
                hv_measRowP1s.Dispose();
                hv_measColP1s.Dispose();
                hv_measRowP2s.Dispose();
                hv_measColP2s.Dispose();
                hv_DistP12s.Dispose();
                hv_ChipS.Dispose();
                hv_chipRowS.Dispose();
                hv_chipColS.Dispose();
                hv_Row5.Dispose();
                hv_Column4.Dispose();
                hv_Phi3.Dispose();
                hv_Length13.Dispose();
                hv_Length23.Dispose();
                hv_AreaV.Dispose();
                hv_Row6.Dispose();
                hv_Column5.Dispose();
                hv_IsInsideV.Dispose();
                hv_Number.Dispose();
                hv_I.Dispose();
                hv_ItSCount.Dispose();
                hv_Row12.Dispose();
                hv_Column12.Dispose();
                hv_Row22.Dispose();
                hv_Column22.Dispose();
                hv_itrNum.Dispose();
                hv_V.Dispose();
                hv_Height_Val.Dispose();
                hv_AreaH.Dispose();
                hv_IsInsideH.Dispose();
                hv_H.Dispose();
                hv_AreaS.Dispose();
                hv_IsInsideS.Dispose();
                hv_S.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();

                
            }
        }

        public void FindCornerSideChipping_COPY_1(HObject ho_image, HObject ho_cornerReg,
            HObject ho_cornerS, HObject ho_cornerV, HObject ho_cornerH, out HObject ho_corChipping,
            HTuple hv_side, HTuple hv_minThr, HTuple hv_maxThr, HTuple hv_measScale, HTuple hv_chipMinWidth,
            HTuple hv_chipMinHeight, out HTuple hv_status)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_EmptyObject = null, ho_chipCandidate = null;
            HObject ho_bgThr = null, ho_RegionOpening4 = null, ho_bgCandidate = null;
            HObject ho_bgReg = null, ho_bgRegFillUp = null, ho_cofReg = null;
            HObject ho_cofRegDilation = null, ho_cofSideLine = null, ho_corRegDilation = null;
            HObject ho_RegionTrans = null, ho_corSide = null, ho_ROI = null;
            HObject ho_ImageReduced = null, ho_Region = null, ho_RegionOpening = null;
            HObject ho_ConnectedRegions = null, ho_SelectedRegions = null;
            HObject ho_LineL1 = null, ho_refGlassLine2 = null, ho_ImageReduced5 = null;
            HObject ho_Region4 = null, ho_RegionOpening5 = null, ho_RegionClosing = null;
            HObject ho_LineL2 = null, ho_Cross = null, ho_measBaseLineV = null;
            HObject ho_measRange = null, ho_measBaseMlgLineV = null, ho_measBaseFitLineV = null;
            HObject ho_measBaseFitLineExV = null, ho_measBaseFitLineExOFM = null;
            HObject ho_measOfmLineV = null, ho_Line = null, ho_measLineV = null;
            HObject ho_RoiV = null, ho_ImageReduced1 = null, ho_Region1 = null;
            HObject ho_ConnectedRegions3 = null, ho_RegionFillUp = null;
            HObject ho_RegionOpening1 = null, ho_ConnectedRegions1 = null;
            HObject ho_SelectedRegions1 = null, ho_backgroundEdgesV = null;
            HObject ho_measLineSortedV = null, ho_ml = null, ho_CrossChipV = null;
            HObject ho_measDistLineV = null, ho_MeasRectangle2 = null, ho_measDistMlgLine = null;
            HObject ho_measDistMlgLineReg = null, ho_measBaseFitLineExReg = null;
            HObject ho_RegionUnion = null, ho_Rectangle = null, ho_RegionIntersection = null;
            HObject ho_chipV = null, ho_chipCandidateV = null, ho_crossRoiH = null;
            HObject ho_ImageReduced2 = null, ho_Region2 = null, ho_SelectedRegions4 = null;
            HObject ho_RegionComplement = null, ho_ImageMean = null, ho_RegionDynThresh = null;
            HObject ho_RegionOpening2 = null, ho_RegionClosing3 = null;
            HObject ho_crossAlignCandidate = null, ho_crossAlignCandidate2 = null;
            HObject ho_crossAlignCandidate3 = null, ho_crossAlignCandidateSorted = null;
            HObject ho_crossAlignReg = null, ho_Cross2 = null, ho_measBaseLineH = null;
            HObject ho_measBaseLineOfmH = null, ho_measLineOfmH = null;
            HObject ho_measLineH = null, ho_RoiH = null, ho_ImageReduced3 = null;
            HObject ho_ConnectedRegions5 = null, ho_RegionFillUp1 = null;
            HObject ho_RegionUnion3 = null, ho_RegionOpening3 = null, ho_ConnectedRegions2 = null;
            HObject ho_SelectedRegions2 = null, ho_backgroundEdgesH = null;
            HObject ho_measLineSortedH = null, ho_ml1stH = null, ho_CrossH = null;
            HObject ho_measDistLineH = null, ho_measDistLineRegH = null;
            HObject ho_measBaseLineRegH = null, ho_RegionUnion1 = null;
            HObject ho_Rectangle1 = null, ho_RegionIntersection1 = null;
            HObject ho_chipH = null, ho_chipCandidateH = null, ho_cornerOfmS = null;
            HObject ho_measLineOfmS = null, ho_measLineS = null, ho_cornerRegS = null;
            HObject ho_RoiS = null, ho_ImageReduced4 = null, ho_Region3 = null;
            HObject ho_ConnectedRegions4 = null, ho_SelectedRegions3 = null;
            HObject ho_backgroundEdgesS = null, ho_measLineSortedS = null;
            HObject ho_CrossS = null, ho_Rectangle2 = null, ho_chipS = null;
            HObject ho_chipCandidateS = null, ho_chipCandidateV2 = null;
            HObject ho_chipCandidateV3 = null, ho_chipCandidateH2 = null;
            HObject ho_chipCandidateH3 = null, ho_chipCandidateS2 = null;
            HObject ho_chipCandidateS3 = null, ho_ObjectSelected = null;
            HObject ho_chipCandidateDilation3 = null, ho_Cross1 = null;

            // Local copy input parameter variables 
            HObject ho_image_COPY_INP_TMP;
            ho_image_COPY_INP_TMP = new HObject(ho_image);



            // Local control variables 

            HTuple hv_T1 = new HTuple(), hv_Width = new HTuple();
            HTuple hv_Height = new HTuple(), hv_cofNo = new HTuple();
            HTuple hv_cofSide = new HTuple(), hv_cornerSide = new HTuple();
            HTuple hv_cofSideLineRow = new HTuple(), hv_cofSideLineCol = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_UsedThreshold = new HTuple(), hv_LineRowL1 = new HTuple();
            HTuple hv_LineColL1 = new HTuple(), hv_Indices = new HTuple();
            HTuple hv_UsedThreshold1 = new HTuple(), hv_LineRowL2 = new HTuple();
            HTuple hv_LineColL2 = new HTuple(), hv_LineBeginRowL = new HTuple();
            HTuple hv_LineBeginColL = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_corSideRow = new HTuple(), hv_corSideCol = new HTuple();
            HTuple hv_LineEndRowL = new HTuple(), hv_LineEndColL = new HTuple();
            HTuple hv_IsOverlapping1 = new HTuple(), hv_CorLinePhi = new HTuple();
            HTuple hv_CorLineDeg = new HTuple(), hv_MlgRefLinePhi = new HTuple();
            HTuple hv_MlgRefLineDeg = new HTuple(), hv_measBaseLineRowV = new HTuple();
            HTuple hv_measBaseLineColV = new HTuple(), hv_sidx = new HTuple();
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_RowP = new HTuple(), hv_ColP = new HTuple();
            HTuple hv_IsEmpty = new HTuple(), hv_RowBegin = new HTuple();
            HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
            HTuple hv_ColEnd = new HTuple(), hv_Nr1 = new HTuple();
            HTuple hv_Nc1 = new HTuple(), hv_Dist1 = new HTuple();
            HTuple hv_measBaseFitLineRowV = new HTuple(), hv_measBaseFitLineColV = new HTuple();
            HTuple hv_measBaseLineBeginRow = new HTuple(), hv_measBaseLineBeginCol = new HTuple();
            HTuple hv_measBaseLineEndRow = new HTuple(), hv_measBaseLineEndCol = new HTuple();
            HTuple hv_measBaseFitLineExRowV = new HTuple(), hv_measBaseFitLineExColV = new HTuple();
            HTuple hv_OriPhiV = new HTuple(), hv_OFMPhiV = new HTuple();
            HTuple hv_HomMat2D = new HTuple(), hv_MeasNum = new HTuple();
            HTuple hv_i = new HTuple(), hv_Row = new HTuple(), hv_HomMat2DInvert = new HTuple();
            HTuple hv_cofSideLineRow1 = new HTuple(), hv_cofSideLineCol1 = new HTuple();
            HTuple hv_cofSideLineRow2 = new HTuple(), hv_cofSideLineCol2 = new HTuple();
            HTuple hv_corSideRow1 = new HTuple(), hv_corSideCol1 = new HTuple();
            HTuple hv_corSideRow2 = new HTuple(), hv_corSideCol2 = new HTuple();
            HTuple hv_measBaseLineVRow1 = new HTuple(), hv_measBaseLineVCol1 = new HTuple();
            HTuple hv_measBaseLineVRow2 = new HTuple(), hv_measBaseLineVCol2 = new HTuple();
            HTuple hv_RoiR1 = new HTuple(), hv_RoiC1 = new HTuple();
            HTuple hv_RoiR2 = new HTuple(), hv_RoiC2 = new HTuple();
            HTuple hv_measLineNum = new HTuple(), hv_measBaseLineVRow = new HTuple();
            HTuple hv_measBaseLineVCol = new HTuple(), hv_measRowP1v = new HTuple();
            HTuple hv_measColP1v = new HTuple(), hv_measRowP2v = new HTuple();
            HTuple hv_measColP2v = new HTuple(), hv_DistP12v = new HTuple();
            HTuple hv_measLineRow = new HTuple(), hv_measLineCol = new HTuple();
            HTuple hv_RowP1 = new HTuple(), hv_ColP1 = new HTuple();
            HTuple hv_IsOverlapping3 = new HTuple(), hv_RowP2 = new HTuple();
            HTuple hv_ColP2 = new HTuple(), hv_IsOverlapping5 = new HTuple();
            HTuple hv_Distance = new HTuple(), hv_DistP12vIdx = new HTuple();
            HTuple hv_dist_sum = new HTuple(), hv_StdrDist = new HTuple();
            HTuple hv_dist = new HTuple(), hv_ChipV = new HTuple();
            HTuple hv_j = new HTuple(), hv_chipRowV = new HTuple();
            HTuple hv_chipColV = new HTuple(), hv_k = new HTuple();
            HTuple hv_ParalleDir = new HTuple(), hv_measDistLineRowV = new HTuple();
            HTuple hv_measDistLinColV = new HTuple(), hv_idx = new HTuple();
            HTuple hv_Column = new HTuple(), hv_measBaseLineLength = new HTuple();
            HTuple hv_measDistLineLength = new HTuple(), hv_measDistMlgLineRow = new HTuple();
            HTuple hv_measDistMlgLineCol = new HTuple(), hv_b_idx = new HTuple();
            HTuple hv_d_idx = new HTuple(), hv_basePhi = new HTuple();
            HTuple hv_distPhi = new HTuple(), hv_baseDeg = new HTuple();
            HTuple hv_distDeg = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_LineBeginRow = new HTuple(), hv_LineBeginCol = new HTuple();
            HTuple hv_IsOverlapping2 = new HTuple(), hv_LineEndRow = new HTuple();
            HTuple hv_LineEndCol = new HTuple(), hv_Row3 = new HTuple();
            HTuple hv_Phi1 = new HTuple(), hv_Length11 = new HTuple();
            HTuple hv_Length21 = new HTuple(), hv_Number1 = new HTuple();
            HTuple hv_Mean = new HTuple(), hv_Deviation = new HTuple();
            HTuple hv_grayMinMax = new HTuple(), hv_crossRowC = new HTuple();
            HTuple hv_crossColC = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_projRow = new HTuple();
            HTuple hv_projCol = new HTuple(), hv_OriPhiH = new HTuple();
            HTuple hv_measBaseLineOfmRowH = new HTuple(), hv_baseMeasLineOfmColH = new HTuple();
            HTuple hv_measNum = new HTuple(), hv_col = new HTuple();
            HTuple hv_measLineNumH = new HTuple(), hv_measBaseLineRowH = new HTuple();
            HTuple hv_measBaseLineColH = new HTuple(), hv_measRowP1h = new HTuple();
            HTuple hv_measColP1h = new HTuple(), hv_measRowP2h = new HTuple();
            HTuple hv_measColP2h = new HTuple(), hv_DistP12h = new HTuple();
            HTuple hv_corRowH = new HTuple(), hv_corColH = new HTuple();
            HTuple hv_ml1stRowH = new HTuple(), hv_ml1stRowCol = new HTuple();
            HTuple hv_stdRowH = new HTuple(), hv_stdColH = new HTuple();
            HTuple hv_IsOverlapping4 = new HTuple(), hv_ChipH = new HTuple();
            HTuple hv_chipRowH = new HTuple(), hv_chipColH = new HTuple();
            HTuple hv_ParallelDir = new HTuple(), hv_Row4 = new HTuple();
            HTuple hv_Column3 = new HTuple(), hv_Phi2 = new HTuple();
            HTuple hv_Length12 = new HTuple(), hv_Length22 = new HTuple();
            HTuple hv_corRowS = new HTuple(), hv_corColS = new HTuple();
            HTuple hv_oriPhiS = new HTuple(), hv_measBaseOfmRowS = new HTuple();
            HTuple hv_measBaseOfmColS = new HTuple(), hv_Row11 = new HTuple();
            HTuple hv_Column11 = new HTuple(), hv_Row21 = new HTuple();
            HTuple hv_Column21 = new HTuple(), hv_measLineNumS = new HTuple();
            HTuple hv_measRowP1s = new HTuple(), hv_measColP1s = new HTuple();
            HTuple hv_measRowP2s = new HTuple(), hv_measColP2s = new HTuple();
            HTuple hv_DistP12s = new HTuple(), hv_ChipS = new HTuple();
            HTuple hv_chipRowS = new HTuple(), hv_chipColS = new HTuple();
            HTuple hv_Row5 = new HTuple(), hv_Column4 = new HTuple();
            HTuple hv_Phi3 = new HTuple(), hv_Length13 = new HTuple();
            HTuple hv_Length23 = new HTuple(), hv_AreaV = new HTuple();
            HTuple hv_Row6 = new HTuple(), hv_Column5 = new HTuple();
            HTuple hv_IsInsideV = new HTuple(), hv_Number = new HTuple();
            HTuple hv_I = new HTuple(), hv_ItSCount = new HTuple();
            HTuple hv_Row12 = new HTuple(), hv_Column12 = new HTuple();
            HTuple hv_Row22 = new HTuple(), hv_Column22 = new HTuple();
            HTuple hv_itrNum = new HTuple(), hv_V = new HTuple(), hv_AreaH = new HTuple();
            HTuple hv_IsInsideH = new HTuple(), hv_H = new HTuple();
            HTuple hv_AreaS = new HTuple(), hv_IsInsideS = new HTuple();
            HTuple hv_S = new HTuple(), hv_T2 = new HTuple(), hv_T = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_corChipping);
            HOperatorSet.GenEmptyObj(out ho_EmptyObject);
            HOperatorSet.GenEmptyObj(out ho_chipCandidate);
            HOperatorSet.GenEmptyObj(out ho_bgThr);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening4);
            HOperatorSet.GenEmptyObj(out ho_bgCandidate);
            HOperatorSet.GenEmptyObj(out ho_bgReg);
            HOperatorSet.GenEmptyObj(out ho_bgRegFillUp);
            HOperatorSet.GenEmptyObj(out ho_cofReg);
            HOperatorSet.GenEmptyObj(out ho_cofRegDilation);
            HOperatorSet.GenEmptyObj(out ho_cofSideLine);
            HOperatorSet.GenEmptyObj(out ho_corRegDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans);
            HOperatorSet.GenEmptyObj(out ho_corSide);
            HOperatorSet.GenEmptyObj(out ho_ROI);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_LineL1);
            HOperatorSet.GenEmptyObj(out ho_refGlassLine2);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced5);
            HOperatorSet.GenEmptyObj(out ho_Region4);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening5);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_LineL2);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineV);
            HOperatorSet.GenEmptyObj(out ho_measRange);
            HOperatorSet.GenEmptyObj(out ho_measBaseMlgLineV);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineV);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineExV);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineExOFM);
            HOperatorSet.GenEmptyObj(out ho_measOfmLineV);
            HOperatorSet.GenEmptyObj(out ho_Line);
            HOperatorSet.GenEmptyObj(out ho_measLineV);
            HOperatorSet.GenEmptyObj(out ho_RoiV);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_backgroundEdgesV);
            HOperatorSet.GenEmptyObj(out ho_measLineSortedV);
            HOperatorSet.GenEmptyObj(out ho_ml);
            HOperatorSet.GenEmptyObj(out ho_CrossChipV);
            HOperatorSet.GenEmptyObj(out ho_measDistLineV);
            HOperatorSet.GenEmptyObj(out ho_MeasRectangle2);
            HOperatorSet.GenEmptyObj(out ho_measDistMlgLine);
            HOperatorSet.GenEmptyObj(out ho_measDistMlgLineReg);
            HOperatorSet.GenEmptyObj(out ho_measBaseFitLineExReg);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            HOperatorSet.GenEmptyObj(out ho_chipV);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateV);
            HOperatorSet.GenEmptyObj(out ho_crossRoiH);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
            HOperatorSet.GenEmptyObj(out ho_Region2);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_RegionComplement);
            HOperatorSet.GenEmptyObj(out ho_ImageMean);
            HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening2);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing3);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidate);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidate2);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidate3);
            HOperatorSet.GenEmptyObj(out ho_crossAlignCandidateSorted);
            HOperatorSet.GenEmptyObj(out ho_crossAlignReg);
            HOperatorSet.GenEmptyObj(out ho_Cross2);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineH);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineOfmH);
            HOperatorSet.GenEmptyObj(out ho_measLineOfmH);
            HOperatorSet.GenEmptyObj(out ho_measLineH);
            HOperatorSet.GenEmptyObj(out ho_RoiH);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced3);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions5);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion3);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening3);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_backgroundEdgesH);
            HOperatorSet.GenEmptyObj(out ho_measLineSortedH);
            HOperatorSet.GenEmptyObj(out ho_ml1stH);
            HOperatorSet.GenEmptyObj(out ho_CrossH);
            HOperatorSet.GenEmptyObj(out ho_measDistLineH);
            HOperatorSet.GenEmptyObj(out ho_measDistLineRegH);
            HOperatorSet.GenEmptyObj(out ho_measBaseLineRegH);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection1);
            HOperatorSet.GenEmptyObj(out ho_chipH);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateH);
            HOperatorSet.GenEmptyObj(out ho_cornerOfmS);
            HOperatorSet.GenEmptyObj(out ho_measLineOfmS);
            HOperatorSet.GenEmptyObj(out ho_measLineS);
            HOperatorSet.GenEmptyObj(out ho_cornerRegS);
            HOperatorSet.GenEmptyObj(out ho_RoiS);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced4);
            HOperatorSet.GenEmptyObj(out ho_Region3);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_backgroundEdgesS);
            HOperatorSet.GenEmptyObj(out ho_measLineSortedS);
            HOperatorSet.GenEmptyObj(out ho_CrossS);
            HOperatorSet.GenEmptyObj(out ho_Rectangle2);
            HOperatorSet.GenEmptyObj(out ho_chipS);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateS);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateV2);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateV3);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateH2);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateH3);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateS2);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateS3);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
            HOperatorSet.GenEmptyObj(out ho_chipCandidateDilation3);
            HOperatorSet.GenEmptyObj(out ho_Cross1);
            hv_status = new HTuple();
            try
            {
                //try


                //dev_update_off ()
                hv_T1.Dispose();
                HOperatorSet.CountSeconds(out hv_T1);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_image_COPY_INP_TMP, out hv_Width, out hv_Height);
                ho_EmptyObject.Dispose();
                HOperatorSet.GenEmptyObj(out ho_EmptyObject);
                ho_chipCandidate.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidate);

                //* 濾除背景中的雜點
                ho_bgThr.Dispose();
                HOperatorSet.Threshold(ho_image_COPY_INP_TMP, out ho_bgThr, 0, 10);
                ho_RegionOpening4.Dispose();
                HOperatorSet.OpeningRectangle1(ho_bgThr, out ho_RegionOpening4, 3, 3);
                ho_bgCandidate.Dispose();
                HOperatorSet.Connection(ho_RegionOpening4, out ho_bgCandidate);
                ho_bgReg.Dispose();
                HOperatorSet.SelectShapeStd(ho_bgCandidate, out ho_bgReg, "max_area", 70);
                ho_bgRegFillUp.Dispose();
                HOperatorSet.FillUp(ho_bgReg, out ho_bgRegFillUp);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.PaintRegion(ho_bgRegFillUp, ho_image_COPY_INP_TMP, out ExpTmpOutVar_0,
                        0, "fill");
                    ho_image_COPY_INP_TMP.Dispose();
                    ho_image_COPY_INP_TMP = ExpTmpOutVar_0;
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    hv_cofNo.Dispose();
                    hv_cofNo = 1;
                    hv_cofSide.Dispose();
                    hv_cofSide = "top";
                    hv_cornerSide.Dispose();
                    hv_cornerSide = "bottom";
                }
                else
                {
                    hv_cofNo.Dispose();
                    hv_cofNo = 9e9;
                    hv_cofSide.Dispose();
                    hv_cofSide = "bottom";
                    hv_cornerSide.Dispose();
                    hv_cornerSide = "top";
                }

                //* 取得交接線的 cof端終止線
                ho_cofReg.Dispose();
                FindCofRegionByIndex_COPY_1(ho_image_COPY_INP_TMP, out ho_cofReg, 128, 255,
                    hv_side, hv_cofNo);
                ho_cofRegDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_cofReg, out ho_cofRegDilation, 35, 35);
                ho_cofSideLine.Dispose();
                GenRegRectLineXld(ho_cofRegDilation, out ho_cofSideLine, hv_cofSide, "fitting");
                hv_cofSideLineRow.Dispose(); hv_cofSideLineCol.Dispose();
                HOperatorSet.GetContourXld(ho_cofSideLine, out hv_cofSideLineRow, out hv_cofSideLineCol);


                //* 取得交接線的 導角點端終止線
                ho_corRegDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_cornerReg, out ho_corRegDilation, 3, 3);
                ho_RegionTrans.Dispose();
                HOperatorSet.ShapeTrans(ho_corRegDilation, out ho_RegionTrans, "rectangle2");
                ho_corSide.Dispose();
                GenRegRectLineXld(ho_RegionTrans, out ho_corSide, hv_cornerSide, "fitting");

                //導角側玻璃
                //* 取得 panel 和 玻璃 的部份交接線
                hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_cornerReg, out hv_Row1, out hv_Column1,
                    out hv_Row2, out hv_Column2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ROI.Dispose();
                    HOperatorSet.GenRectangle1(out ho_ROI, hv_Row2 - 35, hv_Column1 - 40, hv_Row2 + 10,
                        hv_Column2);
                }
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_ROI, out ho_ImageReduced
                    );
                ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced, out ho_Region, "max_separability",
                    "light", out hv_UsedThreshold);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 5, 5);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions,
                    "max_area", 70);

                //* 取得 Region 擬合矩形後的右側線
                ho_LineL1.Dispose();
                GenRegRectLineXld(ho_SelectedRegions, out ho_LineL1, "right", "fitting");
                hv_LineRowL1.Dispose(); hv_LineColL1.Dispose();
                HOperatorSet.GetContourXld(ho_LineL1, out hv_LineRowL1, out hv_LineColL1);

                //* 取得鄰近 cof 的 下/上側線 col 座標
                hv_Indices.Dispose();
                HOperatorSet.TupleSortIndex(hv_cofSideLineCol, out hv_Indices);

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_refGlassLine2.Dispose();
                        HOperatorSet.GenRectangle1(out ho_refGlassLine2, (hv_cofSideLineRow.TupleSelect(
                            hv_Indices.TupleSelect(0))) - 100, (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(
                            0))) - 50, (hv_cofSideLineRow.TupleSelect(hv_Indices.TupleSelect(0))) - 50,
                            (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(0))) + 30);
                    }
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_refGlassLine2.Dispose();
                        HOperatorSet.GenRectangle1(out ho_refGlassLine2, (hv_cofSideLineRow.TupleSelect(
                            hv_Indices.TupleSelect(0))) + 50, (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(
                            0))) - 50, (hv_cofSideLineRow.TupleSelect(hv_Indices.TupleSelect(0))) + 100,
                            (hv_cofSideLineCol.TupleSelect(hv_Indices.TupleSelect(0))) + 30);
                    }
                }

                //* 取得靠近 cof 區的小線段
                ho_ImageReduced5.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_refGlassLine2, out ho_ImageReduced5
                    );
                ho_Region4.Dispose(); hv_UsedThreshold1.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced5, out ho_Region4, "max_separability",
                    "light", out hv_UsedThreshold1);
                //threshold (ImageReduced5, Region4, 200, 255)
                ho_RegionOpening5.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region4, out ho_RegionOpening5, 5, 5);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening5, out ho_RegionClosing, 5,
                    5);
                ho_LineL2.Dispose();
                GenRegRectLineXld(ho_RegionClosing, out ho_LineL2, "right", "fitting");
                hv_LineRowL2.Dispose(); hv_LineColL2.Dispose();
                HOperatorSet.GetContourXld(ho_LineL2, out hv_LineRowL2, out hv_LineColL2);

                //* 和 cof 的終止點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LineBeginRowL.Dispose(); hv_LineBeginColL.Dispose(); hv_IsOverlapping.Dispose();
                    HOperatorSet.IntersectionLines(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                        0), hv_LineRowL2.TupleSelect(1), hv_LineColL2.TupleSelect(1), hv_cofSideLineRow.TupleSelect(
                        0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(1),
                        hv_cofSideLineCol.TupleSelect(1), out hv_LineBeginRowL, out hv_LineBeginColL,
                        out hv_IsOverlapping);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_LineBeginRowL, hv_LineBeginColL,
                    6, 0.785398);
                //* 和 導角 的終止點
                hv_corSideRow.Dispose(); hv_corSideCol.Dispose();
                HOperatorSet.GetContourXld(ho_corSide, out hv_corSideRow, out hv_corSideCol);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LineEndRowL.Dispose(); hv_LineEndColL.Dispose(); hv_IsOverlapping1.Dispose();
                    HOperatorSet.IntersectionLines(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                        0), hv_LineRowL1.TupleSelect(1), hv_LineColL1.TupleSelect(1), hv_corSideRow.TupleSelect(
                        0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(1), hv_corSideCol.TupleSelect(
                        1), out hv_LineEndRowL, out hv_LineEndColL, out hv_IsOverlapping1);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_LineEndRowL, hv_LineEndColL,
                    6, 0.785398);

                //* 如果 量測基準線 V 傾斜太多（可能在 cof 端的圖形變異）
                //* 則用導角端的線來產生量測線 （但如果導角線本身就偏移太多，就不重設）
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_CorLinePhi.Dispose();
                    HOperatorSet.LineOrientation(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                        0), hv_LineRowL1.TupleSelect(1), hv_LineColL1.TupleSelect(1), out hv_CorLinePhi);
                }
                hv_CorLineDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_CorLineDeg = ((hv_CorLinePhi.TupleDeg()
                        )).TupleAbs();
                }
                hv_MlgRefLinePhi.Dispose();
                HOperatorSet.LineOrientation(hv_LineBeginRowL, hv_LineBeginColL, hv_LineEndRowL,
                    hv_LineEndColL, out hv_MlgRefLinePhi);
                hv_MlgRefLineDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MlgRefLineDeg = ((hv_MlgRefLinePhi.TupleDeg()
                        )).TupleAbs();
                }
                if ((int)((new HTuple(((((hv_MlgRefLineDeg - hv_CorLineDeg)).TupleAbs())).TupleGreater(
                    1.5))).TupleAnd(new HTuple(((((hv_CorLineDeg - 90)).TupleAbs())).TupleLess(
                    1.5)))) != 0)
                {
                    //導角端線 和 cof 的終止點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LineBeginRowL.Dispose(); hv_LineBeginColL.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_LineRowL1.TupleSelect(0), hv_LineColL1.TupleSelect(
                            0), hv_LineRowL1.TupleSelect(1), hv_LineColL1.TupleSelect(1), hv_cofSideLineRow.TupleSelect(
                            0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(
                            1), hv_cofSideLineCol.TupleSelect(1), out hv_LineBeginRowL, out hv_LineBeginColL,
                            out hv_IsOverlapping);
                    }
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_LineBeginRowL, hv_LineBeginColL,
                        6, 0.785398);
                }

                //* 產生 量測基準線 V
                //gen_region_line (measBaseLineV, LineBeginRowL, LineBeginColL, LineEndRowL, LineEndColL)
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseLineV.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseLineV, hv_LineBeginRowL.TupleConcat(
                        hv_LineEndRowL), hv_LineBeginColL.TupleConcat(hv_LineEndColL));
                }


                //* 擬合 量測基準線 V
                hv_measBaseLineRowV.Dispose(); hv_measBaseLineColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseLineV, out hv_measBaseLineRowV, out hv_measBaseLineColV);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measBaseLineRowV, out hv_sidx);
                hv_MetrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Index.Dispose();
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_measBaseLineRowV.TupleSelect(
                        hv_sidx.TupleSelect(0)), hv_measBaseLineColV.TupleSelect(hv_sidx.TupleSelect(
                        0)), hv_measBaseLineRowV.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                        )) - 1)), hv_measBaseLineColV.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                        )) - 1)), 15, 5, 0.4, 5, ((new HTuple("min_score")).TupleConcat("measure_select")).TupleConcat(
                        "measure_transition"), ((new HTuple(0.3)).TupleConcat("last")).TupleConcat(
                        "positive"), out hv_Index);
                }

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                    1);
                HOperatorSet.ApplyMetrologyModel(ho_image_COPY_INP_TMP, hv_MetrologyHandle);
                ho_measRange.Dispose(); hv_RowP.Dispose(); hv_ColP.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_measRange, hv_MetrologyHandle,
                    "all", "all", out hv_RowP, out hv_ColP);
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP, hv_ColP, 6, 0.785398);
                ho_measBaseMlgLineV.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_measBaseMlgLineV, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                //* 如果擬合不到量測基準線V 則用原本的線替代
                hv_IsEmpty.Dispose();
                HOperatorSet.TestEqualObj(ho_measBaseMlgLineV, ho_EmptyObject, out hv_IsEmpty);
                if ((int)(hv_IsEmpty) != 0)
                {
                    ho_measBaseMlgLineV.Dispose();
                    HOperatorSet.CopyObj(ho_measBaseLineV, out ho_measBaseMlgLineV, 1, -1);
                }

                //* 把擬合的 基準線 V 延伸到啟始-終止點
                hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr1.Dispose(); hv_Nc1.Dispose(); hv_Dist1.Dispose();
                HOperatorSet.FitLineContourXld(ho_measBaseMlgLineV, "tukey", -1, 0, 5, 2,
                    out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr1,
                    out hv_Nc1, out hv_Dist1);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseFitLineV.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineV, hv_RowBegin.TupleConcat(
                        hv_RowEnd), hv_ColBegin.TupleConcat(hv_ColEnd));
                }
                hv_measBaseFitLineRowV.Dispose(); hv_measBaseFitLineColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineV, out hv_measBaseFitLineRowV,
                    out hv_measBaseFitLineColV);
                //* * 和 cof 的啟始點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measBaseLineBeginRow.Dispose(); hv_measBaseLineBeginCol.Dispose(); hv_IsOverlapping.Dispose();
                    HOperatorSet.IntersectionLines(hv_measBaseFitLineRowV.TupleSelect(0), hv_measBaseFitLineColV.TupleSelect(
                        0), hv_measBaseFitLineRowV.TupleSelect(1), hv_measBaseFitLineColV.TupleSelect(
                        1), hv_cofSideLineRow.TupleSelect(0), hv_cofSideLineCol.TupleSelect(0),
                        hv_cofSideLineRow.TupleSelect(1), hv_cofSideLineCol.TupleSelect(1), out hv_measBaseLineBeginRow,
                        out hv_measBaseLineBeginCol, out hv_IsOverlapping);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_measBaseLineBeginRow, hv_measBaseLineBeginCol,
                    6, 0.785398);
                //* * 和 corner 的終止點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measBaseLineEndRow.Dispose(); hv_measBaseLineEndCol.Dispose(); hv_IsOverlapping1.Dispose();
                    HOperatorSet.IntersectionLines(hv_measBaseFitLineRowV.TupleSelect(0), hv_measBaseFitLineColV.TupleSelect(
                        0), hv_measBaseFitLineRowV.TupleSelect(1), hv_measBaseFitLineColV.TupleSelect(
                        1), hv_corSideRow.TupleSelect(0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(
                        1), hv_corSideCol.TupleSelect(1), out hv_measBaseLineEndRow, out hv_measBaseLineEndCol,
                        out hv_IsOverlapping1);
                }
                ho_Cross.Dispose();
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_measBaseLineEndRow, hv_measBaseLineEndCol,
                    6, 0.785398);

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseFitLineExV.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineExV, hv_measBaseLineBeginRow.TupleConcat(
                        hv_measBaseLineEndRow), hv_measBaseLineBeginCol.TupleConcat(hv_measBaseLineEndCol));
                }


                //產生 量測線 V
                //* 導正 量測線 V
                hv_measBaseFitLineExRowV.Dispose(); hv_measBaseFitLineExColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseFitLineExRowV,
                    out hv_measBaseFitLineExColV);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measBaseFitLineExRowV, out hv_sidx);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_OriPhiV.Dispose();
                    HOperatorSet.LineOrientation(hv_measBaseFitLineExRowV.TupleSelect(hv_sidx.TupleSelect(
                        0)), hv_measBaseFitLineExColV.TupleSelect(hv_sidx.TupleSelect(0)), hv_measBaseFitLineExRowV.TupleSelect(
                        hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), hv_measBaseFitLineExColV.TupleSelect(
                        hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), out hv_OriPhiV);
                }

                if ((int)(new HTuple(hv_OriPhiV.TupleGreaterEqual(0))) != 0)
                {
                    hv_OFMPhiV.Dispose();
                    hv_OFMPhiV = 90;
                }
                else
                {
                    hv_OFMPhiV.Dispose();
                    hv_OFMPhiV = -90;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_measBaseFitLineExRowV.TupleSelect(0),
                        hv_measBaseFitLineExColV.TupleSelect(0), hv_OriPhiV, hv_measBaseFitLineExRowV.TupleSelect(
                        0), hv_measBaseFitLineExColV.TupleSelect(0), hv_OFMPhiV.TupleRad(), out hv_HomMat2D);
                }
                ho_measBaseFitLineExOFM.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measBaseFitLineExV, out ho_measBaseFitLineExOFM,
                    hv_HomMat2D);

                //* 產生 V 量測線
                hv_MeasNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MeasNum = ((((hv_measBaseFitLineExRowV.TupleSelect(
                        1)) - (hv_measBaseFitLineExRowV.TupleSelect(0)))).TupleAbs()) / hv_measScale;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_MeasNum = (((hv_MeasNum.TupleString(
                            ".0f"))).TupleNumber()) - 1;
                        hv_MeasNum.Dispose();
                        hv_MeasNum = ExpTmpLocalVar_MeasNum;
                    }
                }
                ho_measOfmLineV.Dispose();
                HOperatorSet.GenEmptyObj(out ho_measOfmLineV);
                HTuple end_val148 = hv_MeasNum;
                HTuple step_val148 = 1;
                for (hv_i = 2; hv_i.Continue(end_val148, step_val148); hv_i = hv_i.TupleAdd(step_val148))
                {
                    if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                    {
                        hv_Row.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row = (hv_measBaseFitLineExRowV.TupleSelect(
                                1)) + (hv_i * hv_measScale);
                        }
                    }
                    else
                    {
                        hv_Row.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row = (hv_measBaseFitLineExRowV.TupleSelect(
                                0)) + (hv_i * hv_measScale);
                        }
                    }

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Line.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_Line, hv_Row.TupleConcat(hv_Row),
                            (((hv_measBaseFitLineExColV.TupleSelect(0)) + 1)).TupleConcat((hv_measBaseFitLineExColV.TupleSelect(
                            0)) + 50));
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_measOfmLineV, ho_Line, out ExpTmpOutVar_0);
                        ho_measOfmLineV.Dispose();
                        ho_measOfmLineV = ExpTmpOutVar_0;
                    }
                }

                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                ho_measLineV.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measOfmLineV, out ho_measLineV, hv_HomMat2DInvert);

                //* 取得玻璃輪廓
                //* 產生 玻璃邊緣 contours
                hv_cofSideLineRow1.Dispose(); hv_cofSideLineCol1.Dispose(); hv_cofSideLineRow2.Dispose(); hv_cofSideLineCol2.Dispose();
                HOperatorSet.SmallestRectangle1Xld(ho_cofSideLine, out hv_cofSideLineRow1,
                    out hv_cofSideLineCol1, out hv_cofSideLineRow2, out hv_cofSideLineCol2);
                hv_corSideRow1.Dispose(); hv_corSideCol1.Dispose(); hv_corSideRow2.Dispose(); hv_corSideCol2.Dispose();
                HOperatorSet.SmallestRectangle1Xld(ho_corSide, out hv_corSideRow1, out hv_corSideCol1,
                    out hv_corSideRow2, out hv_corSideCol2);
                hv_measBaseLineVRow1.Dispose(); hv_measBaseLineVCol1.Dispose(); hv_measBaseLineVRow2.Dispose(); hv_measBaseLineVCol2.Dispose();
                HOperatorSet.SmallestRectangle1Xld(ho_measBaseFitLineExV, out hv_measBaseLineVRow1,
                    out hv_measBaseLineVCol1, out hv_measBaseLineVRow2, out hv_measBaseLineVCol2);
                hv_RoiR1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiR1 = ((hv_cofSideLineRow1.TupleConcat(
                        hv_corSideRow1))).TupleMin();
                }
                hv_RoiC1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiC1 = ((hv_measBaseLineVCol1.TupleConcat(
                        hv_corSideCol2))).TupleMin();
                }
                hv_RoiR2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiR2 = ((hv_cofSideLineRow1.TupleConcat(
                        hv_corSideRow1))).TupleMax();
                }
                hv_RoiC2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RoiC2 = ((hv_measBaseLineVCol1.TupleConcat(
                        hv_corSideCol2))).TupleMax();
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RoiV.Dispose();
                    HOperatorSet.GenRectangle1(out ho_RoiV, hv_RoiR1, hv_RoiC1 + 2, hv_RoiR2, hv_RoiC2 + 100);
                }
                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_RoiV, out ho_ImageReduced1
                    );

                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced1, out ho_Region1, 0, 15);
                //connection (Region1, ConnectedRegions3)
                //fill_up (ConnectedRegions3, RegionFillUp)
                //union1 (ConnectedRegions3, RegionUnion2)
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region1, out ho_RegionOpening1, 3, 3);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_RegionOpening1, out ho_ConnectedRegions1);
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions1, out ho_SelectedRegions1,
                    "max_area", 70);
                ho_backgroundEdgesV.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions1, out ho_backgroundEdgesV,
                    "border");

                //* 量測
                ho_measLineSortedV.Dispose();
                HOperatorSet.SortContoursXld(ho_measLineV, out ho_measLineSortedV, "upper_left",
                    "true", "row");
                hv_measLineNum.Dispose();
                HOperatorSet.CountObj(ho_measLineSortedV, out hv_measLineNum);
                hv_measBaseLineVRow.Dispose(); hv_measBaseLineVCol.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseLineVRow,
                    out hv_measBaseLineVCol);
                hv_measRowP1v.Dispose();
                hv_measRowP1v = new HTuple();
                hv_measColP1v.Dispose();
                hv_measColP1v = new HTuple();
                hv_measRowP2v.Dispose();
                hv_measRowP2v = new HTuple();
                hv_measColP2v.Dispose();
                hv_measColP2v = new HTuple();
                hv_DistP12v.Dispose();
                hv_DistP12v = new HTuple();
                HTuple end_val193 = hv_measLineNum - 1;
                HTuple step_val193 = 1;
                for (hv_i = 0; hv_i.Continue(end_val193, step_val193); hv_i = hv_i.TupleAdd(step_val193))
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ml.Dispose();
                        HOperatorSet.SelectObj(ho_measLineSortedV, out ho_ml, hv_i + 1);
                    }
                    hv_measLineRow.Dispose(); hv_measLineCol.Dispose();
                    HOperatorSet.GetContourXld(ho_ml, out hv_measLineRow, out hv_measLineCol);
                    //* 取得量測線 和 基礎線 的交點（計算距離用）
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowP1.Dispose(); hv_ColP1.Dispose(); hv_IsOverlapping3.Dispose();
                        HOperatorSet.IntersectionLines(hv_measBaseFitLineExRowV.TupleSelect(0),
                            hv_measBaseFitLineExColV.TupleSelect(0), hv_measBaseFitLineExRowV.TupleSelect(
                            1), hv_measBaseFitLineExColV.TupleSelect(1), hv_measLineRow.TupleSelect(
                            0), hv_measLineCol.TupleSelect(0), hv_measLineRow.TupleSelect(1), hv_measLineCol.TupleSelect(
                            1), out hv_RowP1, out hv_ColP1, out hv_IsOverlapping3);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP1, hv_ColP1, 6, (new HTuple(45)).TupleRad()
                            );
                    }
                    if ((int)(new HTuple(hv_IsOverlapping3.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP1v = hv_measRowP1v.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP1v.Dispose();
                                hv_measRowP1v = ExpTmpLocalVar_measRowP1v;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP1v = hv_measColP1v.TupleConcat(
                                    hv_ColP1);
                                hv_measColP1v.Dispose();
                                hv_measColP1v = ExpTmpLocalVar_measColP1v;
                            }
                        }
                    }

                    //* 取得量測線和背景輪廓的交點
                    hv_RowP2.Dispose(); hv_ColP2.Dispose(); hv_IsOverlapping5.Dispose();
                    HOperatorSet.IntersectionContoursXld(ho_ml, ho_backgroundEdgesV, "mutual",
                        out hv_RowP2, out hv_ColP2, out hv_IsOverlapping5);

                    if ((int)(new HTuple((new HTuple(hv_RowP2.TupleLength())).TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2v = hv_measRowP2v.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP2v.Dispose();
                                hv_measRowP2v = ExpTmpLocalVar_measRowP2v;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2v = hv_measColP2v.TupleConcat(
                                    hv_ColP1);
                                hv_measColP2v.Dispose();
                                hv_measColP2v = ExpTmpLocalVar_measColP2v;
                            }
                        }
                    }
                    else
                    {
                        //* 取得最外側的交點
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColP2, out hv_sidx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2v = hv_measRowP2v.TupleConcat(
                                    hv_RowP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measRowP2v.Dispose();
                                hv_measRowP2v = ExpTmpLocalVar_measRowP2v;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2v = hv_measColP2v.TupleConcat(
                                    hv_ColP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measColP2v.Dispose();
                                hv_measColP2v = ExpTmpLocalVar_measColP2v;
                            }
                        }
                    }


                    //* 量測 P1-P2 距離
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Distance.Dispose();
                        HOperatorSet.DistancePp(hv_measRowP1v.TupleSelect(hv_i), hv_measColP1v.TupleSelect(
                            hv_i), hv_measRowP2v.TupleSelect(hv_i), hv_measColP2v.TupleSelect(hv_i),
                            out hv_Distance);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DistP12v = hv_DistP12v.TupleConcat(
                                hv_Distance);
                            hv_DistP12v.Dispose();
                            hv_DistP12v = ExpTmpLocalVar_DistP12v;
                        }
                    }
                }

                //*XXX 計算玻璃標準寬度(取得最大寬度前5筆，做平均)
                hv_DistP12vIdx.Dispose();
                HOperatorSet.TupleSortIndex(hv_DistP12v, out hv_DistP12vIdx);
                hv_dist_sum.Dispose();
                hv_dist_sum = 0;
                hv_StdrDist.Dispose();
                hv_StdrDist = 0;
                for (hv_i = 0; (int)hv_i <= 4; hv_i = (int)hv_i + 1)
                {
                    hv_dist.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_dist = hv_DistP12v.TupleSelect(
                            hv_DistP12vIdx.TupleSelect(((new HTuple(hv_DistP12v.TupleLength())) - hv_i) - 1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_dist_sum = hv_dist_sum + (hv_DistP12v.TupleSelect(
                                hv_DistP12vIdx.TupleSelect(((new HTuple(hv_DistP12v.TupleLength())) - hv_i) - 1)));
                            hv_dist_sum.Dispose();
                            hv_dist_sum = ExpTmpLocalVar_dist_sum;
                        }
                    }
                }
                hv_StdrDist.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_StdrDist = hv_dist_sum / 5;
                }


                //* 找出小於標準寬度的 index
                hv_ChipV.Dispose();
                hv_ChipV = new HTuple();
                for (hv_j = 0; (int)hv_j <= (int)((new HTuple(hv_DistP12v.TupleLength())) - 1); hv_j = (int)hv_j + 1)
                {
                    if ((int)(new HTuple(((hv_DistP12v.TupleSelect(hv_j))).TupleLess(hv_StdrDist - 4.5))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ChipV = hv_ChipV.TupleConcat(
                                    hv_j);
                                hv_ChipV.Dispose();
                                hv_ChipV = ExpTmpLocalVar_ChipV;
                            }
                        }
                    }
                }
                //* 標示小於標準寬度的交接點 (暫時方便看)
                hv_chipRowV.Dispose();
                hv_chipRowV = new HTuple();
                hv_chipColV.Dispose();
                hv_chipColV = new HTuple();
                for (hv_k = 0; (int)hv_k <= (int)((new HTuple(hv_ChipV.TupleLength())) - 1); hv_k = (int)hv_k + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipRowV = hv_chipRowV.TupleConcat(
                                hv_measRowP2v.TupleSelect(hv_ChipV.TupleSelect(hv_k)));
                            hv_chipRowV.Dispose();
                            hv_chipRowV = ExpTmpLocalVar_chipRowV;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipColV = hv_chipColV.TupleConcat(
                                hv_measColP2v.TupleSelect(hv_ChipV.TupleSelect(hv_k)));
                            hv_chipColV.Dispose();
                            hv_chipColV = ExpTmpLocalVar_chipColV;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossChipV.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossChipV, hv_measRowP2v.TupleSelect(
                            hv_ChipV.TupleSelect(hv_k)), hv_measColP2v.TupleSelect(hv_ChipV.TupleSelect(
                            hv_k)), 6, (new HTuple(45)).TupleRad());
                    }
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    hv_ParalleDir.Dispose();
                    hv_ParalleDir = 1;
                }
                else
                {
                    hv_ParalleDir.Dispose();
                    hv_ParalleDir = -1;
                }


                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measDistLineV.Dispose();
                    HOperatorSet.GenParallelContourXld(ho_measBaseFitLineExV, out ho_measDistLineV,
                        "regression_normal", hv_ParalleDir * hv_StdrDist);
                }
                hv_measDistLineRowV.Dispose(); hv_measDistLinColV.Dispose();
                HOperatorSet.GetContourXld(ho_measDistLineV, out hv_measDistLineRowV, out hv_measDistLinColV);
                hv_idx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measDistLineRowV, out hv_idx);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_image_COPY_INP_TMP, out hv_Width, out hv_Height);

                //* 擬合出玻璃標準?度，目的是找出寬度，且不隨缺口變動。
                //* 當有直線邊，則邊緣強度高，所以 measure_threshold 設定高，並允許少數採樣點 1/3 即可構成1直線
                hv_MetrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                //add_metrology_object_line_measure (MetrologyHandle, measDistLineRowV[0], measDistLinColV[0], measDistLineRowV[1], measDistLinColV[1], 15, 10, 1, 25, ['measure_transition','measure_select'], ['positive','first'], Index)

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Index.Dispose();
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_measDistLineRowV.TupleSelect(
                        hv_idx.TupleSelect(0)), hv_measDistLinColV.TupleSelect(hv_idx.TupleSelect(
                        0)), hv_measDistLineRowV.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                        )) - 1)), hv_measDistLinColV.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                        )) - 1)), 30, 10, 0.8, 30, ((new HTuple("measure_transition")).TupleConcat(
                        "measure_select")).TupleConcat("min_score"), ((new HTuple("positive")).TupleConcat(
                        "first")).TupleConcat(0.2), out hv_Index);
                }

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                    1);
                HOperatorSet.ApplyMetrologyModel(ho_image_COPY_INP_TMP, hv_MetrologyHandle);
                ho_MeasRectangle2.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MeasRectangle2, hv_MetrologyHandle,
                    "all", "all", out hv_Row, out hv_Column);
                ho_measDistMlgLine.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_measDistMlgLine, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);


                //右側邊緣的強健性好，如果右側邊緣長度超過一半時，則拿來產生 panel 側的邊
                //* 如果距離量測線為空，則代入擬合前的線
                hv_IsEmpty.Dispose();
                HOperatorSet.TestEqualObj(ho_measDistMlgLine, ho_EmptyObject, out hv_IsEmpty);
                if ((int)(hv_IsEmpty) != 0)
                {
                    ho_measDistMlgLine.Dispose();
                    HOperatorSet.CopyObj(ho_measDistLineV, out ho_measDistMlgLine, 1, -1);
                }
                hv_measBaseLineLength.Dispose();
                HOperatorSet.LengthXld(ho_measBaseFitLineExV, out hv_measBaseLineLength);
                hv_measDistLineLength.Dispose();
                HOperatorSet.LengthXld(ho_measDistMlgLine, out hv_measDistLineLength);

                //* 判斷兩條線的傾斜度 （若不平行，通常是量測基準線歪斜，則用平行產生新的）
                hv_measDistMlgLineRow.Dispose(); hv_measDistMlgLineCol.Dispose();
                HOperatorSet.GetContourXld(ho_measDistMlgLine, out hv_measDistMlgLineRow,
                    out hv_measDistMlgLineCol);
                hv_measBaseFitLineExRowV.Dispose(); hv_measBaseFitLineExColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseFitLineExRowV,
                    out hv_measBaseFitLineExColV);


                hv_b_idx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measBaseFitLineExRowV, out hv_b_idx);
                hv_d_idx.Dispose();
                HOperatorSet.TupleSortIndex(hv_measDistMlgLineRow, out hv_d_idx);

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_basePhi.Dispose();
                    HOperatorSet.LineOrientation(hv_measBaseFitLineExRowV.TupleSelect(hv_b_idx.TupleSelect(
                        0)), hv_measBaseFitLineExColV.TupleSelect(hv_b_idx.TupleSelect(0)), hv_measBaseFitLineExRowV.TupleSelect(
                        hv_b_idx.TupleSelect((new HTuple(hv_b_idx.TupleLength())) - 1)), hv_measBaseFitLineExColV.TupleSelect(
                        hv_b_idx.TupleSelect((new HTuple(hv_b_idx.TupleLength())) - 1)), out hv_basePhi);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_distPhi.Dispose();
                    HOperatorSet.LineOrientation(hv_measDistMlgLineRow.TupleSelect(hv_d_idx.TupleSelect(
                        0)), hv_measDistMlgLineCol.TupleSelect(hv_d_idx.TupleSelect(0)), hv_measDistMlgLineRow.TupleSelect(
                        hv_d_idx.TupleSelect((new HTuple(hv_d_idx.TupleLength())) - 1)), hv_measDistMlgLineCol.TupleSelect(
                        hv_d_idx.TupleSelect((new HTuple(hv_d_idx.TupleLength())) - 1)), out hv_distPhi);
                }

                hv_baseDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_baseDeg = hv_basePhi.TupleDeg()
                        ;
                }
                hv_distDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_distDeg = hv_distPhi.TupleDeg()
                        ;
                }
                if ((int)(new HTuple(((((hv_baseDeg - hv_distPhi)).TupleAbs())).TupleGreater(
                    0.03))) != 0)
                {
                    if ((int)(new HTuple(hv_measDistLineLength.TupleGreater(hv_measBaseLineLength / 2))) != 0)
                    {

                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_measBaseFitLineExV.Dispose();
                            HOperatorSet.GenParallelContourXld(ho_measDistMlgLine, out ho_measBaseFitLineExV,
                                "regression_normal", hv_StdrDist - 2);
                        }


                        hv_RowP.Dispose(); hv_ColP.Dispose();
                        HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_RowP, out hv_ColP);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Phi.Dispose();
                            HOperatorSet.LineOrientation(hv_RowP.TupleSelect(0), hv_ColP.TupleSelect(
                                0), hv_RowP.TupleSelect(1), hv_ColP.TupleSelect(1), out hv_Phi);
                        }
                        hv_idx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_RowP, out hv_idx);

                        //補足 panel 側線的長度
                        if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                        {

                            //gen_contour_polygon_xld (Contour, [RowP[idx[0]],RowP[idx[0]]], [ColP[idx[0]]-50,ColP[idx[0]]+50])
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineBeginRow.Dispose(); hv_LineBeginCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_corSideRow.TupleSelect(
                                    0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(1),
                                    hv_corSideCol.TupleSelect(1), out hv_LineBeginRow, out hv_LineBeginCol,
                                    out hv_IsOverlapping2);
                            }

                            //* 和 cof 端交接為啟始點
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineEndRow.Dispose(); hv_LineEndCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_cofSideLineRow.TupleSelect(
                                    0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(
                                    1), hv_cofSideLineCol.TupleSelect(1), out hv_LineEndRow, out hv_LineEndCol,
                                    out hv_IsOverlapping2);
                            }



                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_measBaseFitLineExV.Dispose();
                                HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineExV, hv_LineBeginRow.TupleConcat(
                                    hv_LineEndRow), hv_LineBeginCol.TupleConcat(hv_LineEndCol));
                            }

                        }
                        else
                        {
                            //gen_contour_polygon_xld (Contour, [RowP[idx[1]],RowP[idx[1]]], [ColP[idx[1]]-50,ColP[idx[1]]+50])

                            //get_contour_xld (measBaseFitLineExV, Row8, Col)
                            //* 和 cof 端交接為啟始點
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineBeginRow.Dispose(); hv_LineBeginCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_cofSideLineRow.TupleSelect(
                                    0), hv_cofSideLineCol.TupleSelect(0), hv_cofSideLineRow.TupleSelect(
                                    1), hv_cofSideLineCol.TupleSelect(1), out hv_LineBeginRow, out hv_LineBeginCol,
                                    out hv_IsOverlapping2);
                            }

                            //gen_contour_polygon_xld (Contour, [RowP[idx[0]],RowP[idx[0]]], [ColP[idx[0]]-50,ColP[idx[0]]+50])
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_LineEndRow.Dispose(); hv_LineEndCol.Dispose(); hv_IsOverlapping2.Dispose();
                                HOperatorSet.IntersectionLines(hv_RowP.TupleSelect(hv_idx.TupleSelect(
                                    0)), hv_ColP.TupleSelect(hv_idx.TupleSelect(0)), hv_RowP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_ColP.TupleSelect(
                                    hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength())) - 1)), hv_corSideRow.TupleSelect(
                                    0), hv_corSideCol.TupleSelect(0), hv_corSideRow.TupleSelect(1),
                                    hv_corSideCol.TupleSelect(1), out hv_LineEndRow, out hv_LineEndCol,
                                    out hv_IsOverlapping2);
                            }

                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_measBaseFitLineExV.Dispose();
                                HOperatorSet.GenContourPolygonXld(out ho_measBaseFitLineExV, hv_LineBeginRow.TupleConcat(
                                    hv_LineEndRow), hv_LineBeginCol.TupleConcat(hv_LineEndCol));
                            }
                        }
                    }
                }

                ho_measDistMlgLineReg.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measDistMlgLine, out ho_measDistMlgLineReg,
                    "filled");
                ho_measBaseFitLineExReg.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measBaseFitLineExV, out ho_measBaseFitLineExReg,
                    "filled");
                ho_RegionUnion.Dispose();
                HOperatorSet.Union2(ho_measBaseFitLineExReg, ho_measDistMlgLineReg, out ho_RegionUnion
                    );
                hv_Row3.Dispose(); hv_Column.Dispose(); hv_Phi1.Dispose(); hv_Length11.Dispose(); hv_Length21.Dispose();
                HOperatorSet.SmallestRectangle2(ho_RegionUnion, out hv_Row3, out hv_Column,
                    out hv_Phi1, out hv_Length11, out hv_Length21);
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Row3, hv_Column, hv_Phi1,
                    hv_Length11, hv_Length21);

                ho_RegionIntersection.Dispose();
                HOperatorSet.Intersection(ho_Rectangle, ho_SelectedRegions1, out ho_RegionIntersection
                    );
                ho_chipV.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionIntersection, out ho_chipV, 3, 1);
                ho_chipCandidateV.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidateV);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_chipCandidateV, ho_chipV, out ExpTmpOutVar_0);
                    ho_chipCandidateV.Dispose();
                    ho_chipCandidateV = ExpTmpOutVar_0;
                }


                //*****
                //量測 H 側邊線
                //*****
                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_crossRoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_crossRoiH, hv_Row2 - 10, hv_Column1 - 25,
                            hv_Row2 + 40, hv_Column2);
                    }
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_crossRoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_crossRoiH, hv_Row2 - 50, hv_Column1 - 25,
                            hv_Row2 + 10, hv_Column2 + 25);
                    }
                }

                //* 找十字標靶
                ho_ImageReduced2.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_crossRoiH, out ho_ImageReduced2
                    );
                //* * 過濾掉 顯示區（避免顯示區雜點干擾）
                ho_Region2.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced2, out ho_Region2, 190, 255);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_Region2, out ho_ConnectedRegions3);
                hv_Number1.Dispose();
                HOperatorSet.CountObj(ho_ConnectedRegions3, out hv_Number1);
                if ((int)(new HTuple(hv_Number1.TupleGreater(1))) != 0)
                {
                    ho_SelectedRegions4.Dispose();
                    HOperatorSet.SelectShapeStd(ho_ConnectedRegions3, out ho_SelectedRegions4,
                        "max_area", 70);
                    ho_RegionFillUp.Dispose();
                    HOperatorSet.FillUp(ho_SelectedRegions4, out ho_RegionFillUp);
                    //paint_region (RegionFillUp, ImageReduced2, ImageReduced2, 255, 'fill')
                    ho_RegionComplement.Dispose();
                    HOperatorSet.Complement(ho_RegionFillUp, out ho_RegionComplement);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ReduceDomain(ho_ImageReduced2, ho_RegionComplement, out ExpTmpOutVar_0
                            );
                        ho_ImageReduced2.Dispose();
                        ho_ImageReduced2 = ExpTmpOutVar_0;
                    }
                }

                ho_ImageMean.Dispose();
                HOperatorSet.MeanImage(ho_ImageReduced2, out ho_ImageMean, 9, 9);
                ho_RegionDynThresh.Dispose();
                HOperatorSet.DynThreshold(ho_ImageReduced2, ho_ImageMean, out ho_RegionDynThresh,
                    10, "light");

                //threshold (ImageReduced2, Region2, 170, 255)
                ho_RegionOpening2.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionDynThresh, out ho_RegionOpening2,
                    3, 3);
                ho_RegionClosing3.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionOpening2, out ho_RegionClosing3,
                    3, 3);
                ho_crossAlignCandidate.Dispose();
                HOperatorSet.Connection(ho_RegionClosing3, out ho_crossAlignCandidate);
                ho_crossAlignCandidate2.Dispose();
                HOperatorSet.SelectShape(ho_crossAlignCandidate, out ho_crossAlignCandidate2,
                    (((new HTuple("width")).TupleConcat("height")).TupleConcat("area")).TupleConcat(
                    "ratio"), "and", (((new HTuple(5)).TupleConcat(5)).TupleConcat(40)).TupleConcat(
                    0.55), (((new HTuple(15)).TupleConcat(22)).TupleConcat(100)).TupleConcat(
                    2.3));



                //* 選出強度最大灰階
                hv_Mean.Dispose(); hv_Deviation.Dispose();
                HOperatorSet.Intensity(ho_crossAlignCandidate2, ho_image_COPY_INP_TMP, out hv_Mean,
                    out hv_Deviation);
                hv_grayMinMax.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_grayMinMax = hv_Mean.TupleMax()
                        ;
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_crossAlignCandidate3.Dispose();
                    HOperatorSet.SelectGray(ho_crossAlignCandidate2, ho_image_COPY_INP_TMP, out ho_crossAlignCandidate3,
                        "mean", "and", hv_grayMinMax - 1, hv_grayMinMax + 1);
                }
                ho_crossAlignCandidateSorted.Dispose();
                HOperatorSet.SortRegion(ho_crossAlignCandidate3, out ho_crossAlignCandidateSorted,
                    "lower_right", "false", "column");
                ho_crossAlignReg.Dispose();
                HOperatorSet.SelectObj(ho_crossAlignCandidateSorted, out ho_crossAlignReg,
                    1);

                hv_crossRowC.Dispose(); hv_crossColC.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                HOperatorSet.SmallestRectangle2(ho_crossAlignReg, out hv_crossRowC, out hv_crossColC,
                    out hv_Phi, out hv_Length1, out hv_Length2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross2.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross2, hv_crossRowC, hv_crossColC,
                        6, (new HTuple(45)).TupleRad());
                }

                //* 產生 H 量測基準線（由十字中心點投影到交接線，構成和交接線正交的 H 量測線）
                hv_measBaseFitLineExRowV.Dispose(); hv_measBaseFitLineExColV.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseFitLineExV, out hv_measBaseFitLineExRowV,
                    out hv_measBaseFitLineExColV);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_projRow.Dispose(); hv_projCol.Dispose();
                    HOperatorSet.ProjectionPl(hv_crossRowC, hv_crossColC, hv_measBaseFitLineExRowV.TupleSelect(
                        0), hv_measBaseFitLineExColV.TupleSelect(0), hv_measBaseFitLineExRowV.TupleSelect(
                        1), hv_measBaseFitLineExColV.TupleSelect(1), out hv_projRow, out hv_projCol);
                }
                //gen_cross_contour_xld (Cross2, projRow, projCol, 6, rad(45))
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measBaseLineH.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_measBaseLineH, hv_projRow.TupleConcat(
                        hv_crossRowC), hv_projCol.TupleConcat(hv_crossColC));
                }

                //* 產生量測線
                hv_OriPhiH.Dispose();
                HOperatorSet.LineOrientation(hv_crossRowC, hv_crossColC, hv_projRow, hv_projCol,
                    out hv_OriPhiH);
                hv_HomMat2D.Dispose();
                HOperatorSet.VectorAngleToRigid(hv_projRow, hv_projCol, hv_OriPhiH, hv_projRow,
                    hv_projCol, 0, out hv_HomMat2D);
                ho_measBaseLineOfmH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measBaseLineH, out ho_measBaseLineOfmH,
                    hv_HomMat2D);

                //* 產生 H 量測線
                hv_measBaseLineOfmRowH.Dispose(); hv_baseMeasLineOfmColH.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseLineOfmH, out hv_measBaseLineOfmRowH,
                    out hv_baseMeasLineOfmColH);
                hv_measNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measNum = ((((hv_baseMeasLineOfmColH.TupleSelect(
                        1)) - (hv_baseMeasLineOfmColH.TupleSelect(0)))).TupleAbs()) / hv_measScale;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_measNum = ((hv_measNum.TupleString(
                            ".0f"))).TupleNumber();
                        hv_measNum.Dispose();
                        hv_measNum = ExpTmpLocalVar_measNum;
                    }
                }
                ho_measLineOfmH.Dispose();
                HOperatorSet.GenEmptyObj(out ho_measLineOfmH);
                HTuple end_val410 = hv_measNum;
                HTuple step_val410 = 1;
                for (hv_i = 0; hv_i.Continue(end_val410, step_val410); hv_i = hv_i.TupleAdd(step_val410))
                {
                    if ((int)(new HTuple(hv_i.TupleEqual(0))) != 0)
                    {
                        hv_col.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_col = ((hv_baseMeasLineOfmColH.TupleSelect(
                                0)) + (hv_i * hv_measScale)) + 1;
                        }
                    }
                    else if ((int)(new HTuple(hv_i.TupleEqual(hv_measNum))) != 0)
                    {
                        hv_col.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_col = ((hv_baseMeasLineOfmColH.TupleSelect(
                                0)) + (hv_i * hv_measScale)) - 2;
                        }
                    }
                    else
                    {
                        hv_col.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_col = (hv_baseMeasLineOfmColH.TupleSelect(
                                0)) + (hv_i * hv_measScale);
                        }
                    }

                    if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseLineOfmRowH.TupleSelect(
                                0)) + 1)).TupleConcat((hv_measBaseLineOfmRowH.TupleSelect(0)) - 40),
                                hv_col.TupleConcat(hv_col));
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseLineOfmRowH.TupleSelect(
                                0)) + 1)).TupleConcat((hv_measBaseLineOfmRowH.TupleSelect(0)) + 40),
                                hv_col.TupleConcat(hv_col));
                        }
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_measLineOfmH, ho_Line, out ExpTmpOutVar_0);
                        ho_measLineOfmH.Dispose();
                        ho_measLineOfmH = ExpTmpOutVar_0;
                    }
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                ho_measLineH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measLineOfmH, out ho_measLineH, hv_HomMat2DInvert);

                //* 取得玻璃輪廓
                //* 產生 玻璃邊緣 contours
                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_RoiH, hv_crossRowC - 60, hv_projCol, hv_crossRowC,
                            hv_crossColC);
                    }
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RoiH.Dispose();
                        HOperatorSet.GenRectangle1(out ho_RoiH, hv_crossRowC, hv_projCol, hv_crossRowC + 60,
                            hv_crossColC);
                    }
                }

                ho_ImageReduced3.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_RoiH, out ho_ImageReduced3
                    );
                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced3, out ho_Region1, 0, 25);
                ho_ConnectedRegions5.Dispose();
                HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions5);
                ho_RegionFillUp1.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions5, out ho_RegionFillUp1);
                ho_RegionUnion3.Dispose();
                HOperatorSet.Union1(ho_RegionFillUp1, out ho_RegionUnion3);
                ho_RegionOpening3.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionUnion3, out ho_RegionOpening3, 3,
                    3);
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_RegionOpening3, out ho_ConnectedRegions2);
                ho_SelectedRegions2.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions2, out ho_SelectedRegions2,
                    "max_area", 70);
                ho_backgroundEdgesH.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions2, out ho_backgroundEdgesH,
                    "border");

                //* 量測
                ho_measLineSortedH.Dispose();
                HOperatorSet.SortContoursXld(ho_measLineH, out ho_measLineSortedH, "upper_left",
                    "true", "column");
                hv_measLineNumH.Dispose();
                HOperatorSet.CountObj(ho_measLineSortedH, out hv_measLineNumH);
                hv_measBaseLineRowH.Dispose(); hv_measBaseLineColH.Dispose();
                HOperatorSet.GetContourXld(ho_measBaseLineH, out hv_measBaseLineRowH, out hv_measBaseLineColH);

                hv_measRowP1h.Dispose();
                hv_measRowP1h = new HTuple();
                hv_measColP1h.Dispose();
                hv_measColP1h = new HTuple();
                hv_measRowP2h.Dispose();
                hv_measRowP2h = new HTuple();
                hv_measColP2h.Dispose();
                hv_measColP2h = new HTuple();
                hv_DistP12h.Dispose();
                hv_DistP12h = new HTuple();
                HTuple end_val458 = hv_measLineNumH - 1;
                HTuple step_val458 = 1;
                for (hv_i = 0; hv_i.Continue(end_val458, step_val458); hv_i = hv_i.TupleAdd(step_val458))
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ml.Dispose();
                        HOperatorSet.SelectObj(ho_measLineSortedH, out ho_ml, hv_i + 1);
                    }
                    hv_measLineRow.Dispose(); hv_measLineCol.Dispose();
                    HOperatorSet.GetContourXld(ho_ml, out hv_measLineRow, out hv_measLineCol);

                    //* 量測線和基準線的交叉點（量測用）
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowP1.Dispose(); hv_ColP1.Dispose(); hv_IsOverlapping3.Dispose();
                        HOperatorSet.IntersectionLines(hv_measBaseLineRowH.TupleSelect(0), hv_measBaseLineColH.TupleSelect(
                            0), hv_measBaseLineRowH.TupleSelect(1), hv_measBaseLineColH.TupleSelect(
                            1), hv_measLineRow.TupleSelect(0), hv_measLineCol.TupleSelect(0), hv_measLineRow.TupleSelect(
                            1), hv_measLineCol.TupleSelect(1), out hv_RowP1, out hv_ColP1, out hv_IsOverlapping3);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP1, hv_ColP1, 6, (new HTuple(45)).TupleRad()
                            );
                    }
                    if ((int)(new HTuple(hv_IsOverlapping3.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP1h = hv_measRowP1h.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP1h.Dispose();
                                hv_measRowP1h = ExpTmpLocalVar_measRowP1h;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP1h = hv_measColP1h.TupleConcat(
                                    hv_ColP1);
                                hv_measColP1h.Dispose();
                                hv_measColP1h = ExpTmpLocalVar_measColP1h;
                            }
                        }
                    }

                    //* 量測線和背景輪廓的交叉
                    hv_RowP2.Dispose(); hv_ColP2.Dispose(); hv_IsOverlapping5.Dispose();
                    HOperatorSet.IntersectionContoursXld(ho_ml, ho_backgroundEdgesH, "mutual",
                        out hv_RowP2, out hv_ColP2, out hv_IsOverlapping5);
                    //if (IsOverlapping5=0)
                    //measRowP2h := [measRowP2h,RowP2]
                    //measColP2h := [measColP2h,ColP2]
                    //else
                    //measRowP2h := [measRowP2h,RowP1]
                    //measColP2h := [measColP2h,ColP1]
                    //endif

                    if ((int)(new HTuple((new HTuple(hv_RowP2.TupleLength())).TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2h = hv_measRowP2h.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP2h.Dispose();
                                hv_measRowP2h = ExpTmpLocalVar_measRowP2h;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2h = hv_measColP2h.TupleConcat(
                                    hv_ColP1);
                                hv_measColP2h.Dispose();
                                hv_measColP2h = ExpTmpLocalVar_measColP2h;
                            }
                        }
                    }
                    else
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColP2, out hv_sidx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2h = hv_measRowP2h.TupleConcat(
                                    hv_RowP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measRowP2h.Dispose();
                                hv_measRowP2h = ExpTmpLocalVar_measRowP2h;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2h = hv_measColP2h.TupleConcat(
                                    hv_ColP2.TupleSelect(hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength()
                                    )) - 1)));
                                hv_measColP2h.Dispose();
                                hv_measColP2h = ExpTmpLocalVar_measColP2h;
                            }
                        }
                        //*             elseif (IsOverlapping5=0)
                        //measRowP2h := [measRowP2h,RowP2]
                        //measColP2h := [measColP2h,ColP2]
                        //*             elseif (IsOverlapping5=1)
                        //tuple_sort_index (ColP2, Indices1)
                        //measRowP2h := [measRowP2h,RowP2[Indices1[|Indices1|-1]]]
                        //measColP2h := [measColP2h,ColP2[Indices1[|Indices1|-1]]]
                    }

                    //* 量測 P1-P2 距離
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Distance.Dispose();
                        HOperatorSet.DistancePp(hv_measRowP1h.TupleSelect(hv_i), hv_measColP1h.TupleSelect(
                            hv_i), hv_measRowP2h.TupleSelect(hv_i), hv_measColP2h.TupleSelect(hv_i),
                            out hv_Distance);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DistP12h = hv_DistP12h.TupleConcat(
                                hv_Distance);
                            hv_DistP12h.Dispose();
                            hv_DistP12h = ExpTmpLocalVar_DistP12h;
                        }
                    }
                }


                //* * XXXX 計算玻璃標準 H 寬度(以最長的邊當標準寬度，照理說靠近交接處破的機率小)
                //StdrDist := max(DistP12h)

                //* 改用導角 H 線高度當標準寬度（避免 H 處的陰影干擾）
                hv_corRowH.Dispose(); hv_corColH.Dispose();
                HOperatorSet.GetContourXld(ho_cornerH, out hv_corRowH, out hv_corColH);
                ho_ml1stH.Dispose();
                HOperatorSet.SelectObj(ho_measLineSortedH, out ho_ml1stH, 1);
                hv_ml1stRowH.Dispose(); hv_ml1stRowCol.Dispose();
                HOperatorSet.GetContourXld(ho_ml1stH, out hv_ml1stRowH, out hv_ml1stRowCol);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_stdRowH.Dispose(); hv_stdColH.Dispose(); hv_IsOverlapping4.Dispose();
                    HOperatorSet.IntersectionLines(hv_corRowH.TupleSelect(0), hv_corColH.TupleSelect(
                        0), hv_corRowH.TupleSelect(1), hv_corColH.TupleSelect(1), hv_ml1stRowH.TupleSelect(
                        0), hv_ml1stRowCol.TupleSelect(0), hv_ml1stRowH.TupleSelect(1), hv_ml1stRowCol.TupleSelect(
                        1), out hv_stdRowH, out hv_stdColH, out hv_IsOverlapping4);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_StdrDist.Dispose();
                    HOperatorSet.DistancePp(hv_measRowP1h.TupleSelect(0), hv_measColP1h.TupleSelect(
                        0), hv_stdRowH, hv_stdColH, out hv_StdrDist);
                }


                //* 找出小於標準寬度的 index
                hv_ChipH.Dispose();
                hv_ChipH = new HTuple();
                for (hv_j = 0; (int)hv_j <= (int)((new HTuple(hv_DistP12h.TupleLength())) - 1); hv_j = (int)hv_j + 1)
                {
                    if ((int)(new HTuple(((hv_DistP12h.TupleSelect(hv_j))).TupleLess(hv_StdrDist - 5))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ChipH = hv_ChipH.TupleConcat(
                                    hv_j);
                                hv_ChipH.Dispose();
                                hv_ChipH = ExpTmpLocalVar_ChipH;
                            }
                        }
                    }
                }
                //* 標示小於標準寬度的交接點 (暫時方便看)
                hv_chipRowH.Dispose();
                hv_chipRowH = new HTuple();
                hv_chipColH.Dispose();
                hv_chipColH = new HTuple();
                for (hv_k = 0; (int)hv_k <= (int)((new HTuple(hv_ChipH.TupleLength())) - 1); hv_k = (int)hv_k + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipRowH = hv_chipRowH.TupleConcat(
                                hv_measRowP2h.TupleSelect(hv_ChipH.TupleSelect(hv_k)));
                            hv_chipRowH.Dispose();
                            hv_chipRowH = ExpTmpLocalVar_chipRowH;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipColH = hv_chipColH.TupleConcat(
                                hv_measColP2h.TupleSelect(hv_ChipH.TupleSelect(hv_k)));
                            hv_chipColH.Dispose();
                            hv_chipColH = ExpTmpLocalVar_chipColH;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossH.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossH, hv_measRowP2h.TupleSelect(
                            hv_ChipH.TupleSelect(hv_k)), hv_measColP2h.TupleSelect(hv_ChipH.TupleSelect(
                            hv_k)), 6, (new HTuple(45)).TupleRad());
                    }
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    hv_ParallelDir.Dispose();
                    hv_ParallelDir = -1;
                }
                else
                {
                    hv_ParallelDir.Dispose();
                    hv_ParallelDir = 1;
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_measDistLineH.Dispose();
                    HOperatorSet.GenParallelContourXld(ho_measBaseLineH, out ho_measDistLineH,
                        "regression_normal", (hv_ParallelDir * hv_StdrDist) - 1);
                }
                ho_measDistLineRegH.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measDistLineH, out ho_measDistLineRegH,
                    "filled");
                ho_measBaseLineRegH.Dispose();
                HOperatorSet.GenRegionContourXld(ho_measBaseLineH, out ho_measBaseLineRegH,
                    "filled");
                ho_RegionUnion1.Dispose();
                HOperatorSet.Union2(ho_measBaseLineRegH, ho_measDistLineRegH, out ho_RegionUnion1
                    );
                hv_Row4.Dispose(); hv_Column3.Dispose(); hv_Phi2.Dispose(); hv_Length12.Dispose(); hv_Length22.Dispose();
                HOperatorSet.SmallestRectangle2(ho_RegionUnion1, out hv_Row4, out hv_Column3,
                    out hv_Phi2, out hv_Length12, out hv_Length22);
                ho_Rectangle1.Dispose();
                HOperatorSet.GenRectangle2(out ho_Rectangle1, hv_Row4, hv_Column3, hv_Phi2,
                    hv_Length12, hv_Length22);

                ho_RegionIntersection1.Dispose();
                HOperatorSet.Intersection(ho_Rectangle1, ho_SelectedRegions2, out ho_RegionIntersection1
                    );
                ho_chipH.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionIntersection1, out ho_chipH, 1, 3);
                ho_chipCandidateH.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidateH);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_chipCandidateH, ho_chipH, out ExpTmpOutVar_0);
                    ho_chipCandidateH.Dispose();
                    ho_chipCandidateH = ExpTmpOutVar_0;
                }



                //*****
                //檢測導角斜邊 chip
                //*****
                //* 以斜邊做為量測基準線
                //* 產生量測線 S
                hv_corRowS.Dispose(); hv_corColS.Dispose();
                HOperatorSet.GetContourXld(ho_cornerS, out hv_corRowS, out hv_corColS);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_oriPhiS.Dispose();
                    HOperatorSet.LineOrientation(hv_corRowS.TupleSelect(0), hv_corColS.TupleSelect(
                        0), hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(1), out hv_oriPhiS);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(
                        1), hv_oriPhiS, hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(1),
                        0, out hv_HomMat2D);
                }
                ho_cornerOfmS.Dispose();
                HOperatorSet.AffineTransContourXld(ho_cornerS, out ho_cornerOfmS, hv_HomMat2D);

                hv_measBaseOfmRowS.Dispose(); hv_measBaseOfmColS.Dispose();
                HOperatorSet.GetContourXld(ho_cornerOfmS, out hv_measBaseOfmRowS, out hv_measBaseOfmColS);
                hv_measNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_measNum = ((((hv_measBaseOfmColS.TupleSelect(
                        1)) - (hv_measBaseOfmColS.TupleSelect(0)))).TupleAbs()) / hv_measScale;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_measNum = ((hv_measNum.TupleString(
                            ".0f"))).TupleNumber();
                        hv_measNum.Dispose();
                        hv_measNum = ExpTmpLocalVar_measNum;
                    }
                }
                ho_measLineOfmS.Dispose();
                HOperatorSet.GenEmptyObj(out ho_measLineOfmS);
                HTuple end_val563 = hv_measNum - 1;
                HTuple step_val563 = 1;
                for (hv_i = 0; hv_i.Continue(end_val563, step_val563); hv_i = hv_i.TupleAdd(step_val563))
                {
                    hv_col.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_col = (hv_measBaseOfmColS.TupleSelect(
                            1)) + (hv_i * hv_measScale);
                    }
                    if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseOfmRowS.TupleSelect(
                                1)) - 1)).TupleConcat((hv_measBaseOfmRowS.TupleSelect(1)) + 40), hv_col.TupleConcat(
                                hv_col));
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Line.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_Line, (((hv_measBaseOfmRowS.TupleSelect(
                                1)) - 1)).TupleConcat((hv_measBaseOfmRowS.TupleSelect(1)) - 40), hv_col.TupleConcat(
                                hv_col));
                        }
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_measLineOfmS, ho_Line, out ExpTmpOutVar_0);
                        ho_measLineOfmS.Dispose();
                        ho_measLineOfmS = ExpTmpOutVar_0;
                    }
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                ho_measLineS.Dispose();
                HOperatorSet.AffineTransContourXld(ho_measLineOfmS, out ho_measLineS, hv_HomMat2DInvert);

                //* 產生 S 玻璃邊緣 contours
                ho_cornerRegS.Dispose();
                HOperatorSet.GenRegionContourXld(ho_cornerS, out ho_cornerRegS, "filled");
                hv_Row11.Dispose(); hv_Column11.Dispose(); hv_Row21.Dispose(); hv_Column21.Dispose();
                HOperatorSet.SmallestRectangle1(ho_cornerRegS, out hv_Row11, out hv_Column11,
                    out hv_Row21, out hv_Column21);
                ho_RoiS.Dispose();
                HOperatorSet.GenRectangle1(out ho_RoiS, hv_Row11, hv_Column11, hv_Row21,
                    hv_Column21);
                ho_ImageReduced4.Dispose();
                HOperatorSet.ReduceDomain(ho_image_COPY_INP_TMP, ho_RoiS, out ho_ImageReduced4
                    );
                ho_Region3.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced4, out ho_Region3, 0, 10);
                ho_ConnectedRegions4.Dispose();
                HOperatorSet.Connection(ho_Region3, out ho_ConnectedRegions4);
                ho_SelectedRegions3.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions4, out ho_SelectedRegions3,
                    "max_area", 70);
                ho_backgroundEdgesS.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions3, out ho_backgroundEdgesS,
                    "border");

                //* 量測
                ho_measLineSortedS.Dispose();
                HOperatorSet.SortContoursXld(ho_measLineS, out ho_measLineSortedS, "upper_left",
                    "true", "column");
                hv_measLineNumS.Dispose();
                HOperatorSet.CountObj(ho_measLineSortedS, out hv_measLineNumS);
                hv_corRowS.Dispose(); hv_corColS.Dispose();
                HOperatorSet.GetContourXld(ho_cornerS, out hv_corRowS, out hv_corColS);
                hv_measRowP1s.Dispose();
                hv_measRowP1s = new HTuple();
                hv_measColP1s.Dispose();
                hv_measColP1s = new HTuple();
                hv_measRowP2s.Dispose();
                hv_measRowP2s = new HTuple();
                hv_measColP2s.Dispose();
                hv_measColP2s = new HTuple();
                hv_DistP12s.Dispose();
                hv_DistP12s = new HTuple();
                HTuple end_val595 = hv_measLineNumS - 1;
                HTuple step_val595 = 1;
                for (hv_i = 0; hv_i.Continue(end_val595, step_val595); hv_i = hv_i.TupleAdd(step_val595))
                {

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ml.Dispose();
                        HOperatorSet.SelectObj(ho_measLineSortedS, out ho_ml, hv_i + 1);
                    }
                    hv_measLineRow.Dispose(); hv_measLineCol.Dispose();
                    HOperatorSet.GetContourXld(ho_ml, out hv_measLineRow, out hv_measLineCol);

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowP1.Dispose(); hv_ColP1.Dispose(); hv_IsOverlapping3.Dispose();
                        HOperatorSet.IntersectionLines(hv_corRowS.TupleSelect(0), hv_corColS.TupleSelect(
                            0), hv_corRowS.TupleSelect(1), hv_corColS.TupleSelect(1), hv_measLineRow.TupleSelect(
                            0), hv_measLineCol.TupleSelect(0), hv_measLineRow.TupleSelect(1), hv_measLineCol.TupleSelect(
                            1), out hv_RowP1, out hv_ColP1, out hv_IsOverlapping3);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowP1, hv_ColP1, 6, (new HTuple(45)).TupleRad()
                            );
                    }

                    if ((int)(new HTuple(hv_IsOverlapping3.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP1s = hv_measRowP1s.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP1s.Dispose();
                                hv_measRowP1s = ExpTmpLocalVar_measRowP1s;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP1s = hv_measColP1s.TupleConcat(
                                    hv_ColP1);
                                hv_measColP1s.Dispose();
                                hv_measColP1s = ExpTmpLocalVar_measColP1s;
                            }
                        }
                    }

                    hv_RowP2.Dispose(); hv_ColP2.Dispose(); hv_IsOverlapping5.Dispose();
                    HOperatorSet.IntersectionContoursXld(ho_ml, ho_backgroundEdgesS, "mutual",
                        out hv_RowP2, out hv_ColP2, out hv_IsOverlapping5);
                    //if (IsOverlapping5=0 and |RowP2|>0)
                    //measRowP2s := [measRowP2s,RowP2]
                    //measColP2s := [measColP2s,ColP2]
                    //else
                    //measRowP2s := [measRowP2s,RowP1]
                    //measColP2s := [measColP2s,ColP1]
                    //endif

                    if ((int)(new HTuple((new HTuple(hv_RowP2.TupleLength())).TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2s = hv_measRowP2s.TupleConcat(
                                    hv_RowP1);
                                hv_measRowP2s.Dispose();
                                hv_measRowP2s = ExpTmpLocalVar_measRowP2s;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2s = hv_measColP2s.TupleConcat(
                                    hv_ColP1);
                                hv_measColP2s.Dispose();
                                hv_measColP2s = ExpTmpLocalVar_measColP2s;
                            }
                        }
                    }
                    else
                    {
                        hv_idx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColP2, out hv_idx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measRowP2s = hv_measRowP2s.TupleConcat(
                                    hv_RowP2.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                                    )) - 1)));
                                hv_measRowP2s.Dispose();
                                hv_measRowP2s = ExpTmpLocalVar_measRowP2s;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_measColP2s = hv_measColP2s.TupleConcat(
                                    hv_ColP2.TupleSelect(hv_idx.TupleSelect((new HTuple(hv_idx.TupleLength()
                                    )) - 1)));
                                hv_measColP2s.Dispose();
                                hv_measColP2s = ExpTmpLocalVar_measColP2s;
                            }
                        }
                        //*             elseif (IsOverlapping5=0)
                        //measRowP2s := [measRowP2s,RowP2]
                        //measColP2s := [measColP2s,ColP2]
                        //*             elseif (IsOverlapping5=1)
                        //tuple_sort_index (ColP2, Indices1)
                        //measRowP2s := [measRowP2s,RowP2[Indices1[|Indices1|-1]]]
                        //measColP2s := [measColP2s,ColP2[Indices1[|Indices1|-1]]]
                    }

                    //* 量測 P1-P2 距離
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Distance.Dispose();
                        HOperatorSet.DistancePp(hv_measRowP1s.TupleSelect(hv_i), hv_measColP1s.TupleSelect(
                            hv_i), hv_measRowP2s.TupleSelect(hv_i), hv_measColP2s.TupleSelect(hv_i),
                            out hv_Distance);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DistP12s = hv_DistP12s.TupleConcat(
                                hv_Distance);
                            hv_DistP12s.Dispose();
                            hv_DistP12s = ExpTmpLocalVar_DistP12s;
                        }
                    }
                }

                //* 玻璃標準 S 寬度(導角斜邊若無破碎，和 cornerS 距離理想是 0)
                hv_StdrDist.Dispose();
                hv_StdrDist = 0;

                //* 找出大於標準寬度的 index
                hv_ChipS.Dispose();
                hv_ChipS = new HTuple();
                for (hv_j = 0; (int)hv_j <= (int)((new HTuple(hv_DistP12s.TupleLength())) - 1); hv_j = (int)hv_j + 1)
                {
                    if ((int)(new HTuple(((hv_DistP12s.TupleSelect(hv_j))).TupleGreater(hv_StdrDist + 2))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ChipS = hv_ChipS.TupleConcat(
                                    hv_j);
                                hv_ChipS.Dispose();
                                hv_ChipS = ExpTmpLocalVar_ChipS;
                            }
                        }
                    }
                }
                //* 標示小於標準寬度的交接點 (暫時方便看)
                hv_chipRowS.Dispose();
                hv_chipRowS = new HTuple();
                hv_chipColS.Dispose();
                hv_chipColS = new HTuple();
                for (hv_k = 0; (int)hv_k <= (int)((new HTuple(hv_ChipS.TupleLength())) - 1); hv_k = (int)hv_k + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipRowS = hv_chipRowS.TupleConcat(
                                hv_measRowP2s.TupleSelect(hv_ChipS.TupleSelect(hv_k)));
                            hv_chipRowS.Dispose();
                            hv_chipRowS = ExpTmpLocalVar_chipRowS;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_chipColS = hv_chipColS.TupleConcat(
                                hv_measColP2s.TupleSelect(hv_ChipS.TupleSelect(hv_k)));
                            hv_chipColS.Dispose();
                            hv_chipColS = ExpTmpLocalVar_chipColS;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossS.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossS, hv_measRowP2s.TupleSelect(
                            hv_ChipS.TupleSelect(hv_k)), hv_measColP2s.TupleSelect(hv_ChipS.TupleSelect(
                            hv_k)), 6, (new HTuple(45)).TupleRad());
                    }
                }

                hv_Row5.Dispose(); hv_Column4.Dispose(); hv_Phi3.Dispose(); hv_Length13.Dispose(); hv_Length23.Dispose();
                HOperatorSet.SmallestRectangle2(ho_cornerReg, out hv_Row5, out hv_Column4,
                    out hv_Phi3, out hv_Length13, out hv_Length23);
                ho_Rectangle2.Dispose();
                HOperatorSet.GenRectangle2(out ho_Rectangle2, hv_Row5, hv_Column4, hv_Phi3,
                    hv_Length13, hv_Length23);
                ho_chipS.Dispose();
                HOperatorSet.Difference(ho_SelectedRegions3, ho_corRegDilation, out ho_chipS
                    );
                ho_chipCandidateS.Dispose();
                HOperatorSet.GenEmptyObj(out ho_chipCandidateS);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_chipCandidateS, ho_chipS, out ExpTmpOutVar_0);
                    ho_chipCandidateS.Dispose();
                    ho_chipCandidateS = ExpTmpOutVar_0;
                }


                ho_chipCandidateV2.Dispose();
                HOperatorSet.Connection(ho_chipCandidateV, out ho_chipCandidateV2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_chipCandidateV3.Dispose();
                    HOperatorSet.SelectShape(ho_chipCandidateV2, out ho_chipCandidateV3, (new HTuple("width")).TupleConcat(
                        "height"), "and", hv_chipMinWidth.TupleConcat(hv_chipMinHeight), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }

                ho_chipCandidateH2.Dispose();
                HOperatorSet.Connection(ho_chipCandidateH, out ho_chipCandidateH2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_chipCandidateH3.Dispose();
                    HOperatorSet.SelectShape(ho_chipCandidateH2, out ho_chipCandidateH3, (new HTuple("width")).TupleConcat(
                        "height"), "and", hv_chipMinWidth.TupleConcat(hv_chipMinHeight), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }

                ho_chipCandidateS2.Dispose();
                HOperatorSet.Connection(ho_chipCandidateS, out ho_chipCandidateS2);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_chipCandidateS3.Dispose();
                    HOperatorSet.SelectShape(ho_chipCandidateS2, out ho_chipCandidateS3, (new HTuple("width")).TupleConcat(
                        "height"), "and", hv_chipMinWidth.TupleConcat(hv_chipMinHeight), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }


                ho_corChipping.Dispose();
                HOperatorSet.GenEmptyObj(out ho_corChipping);
                hv_AreaV.Dispose(); hv_Row6.Dispose(); hv_Column5.Dispose();
                HOperatorSet.AreaCenter(ho_chipCandidateV3, out hv_AreaV, out hv_Row6, out hv_Column5);
                if ((int)(new HTuple((new HTuple(hv_AreaV.TupleLength())).TupleGreater(0))) != 0)
                {
                    hv_IsInsideV.Dispose();
                    hv_IsInsideV = 0;

                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho_chipCandidateV3, out hv_Number);
                    HTuple end_val680 = hv_Number;
                    HTuple step_val680 = 1;
                    for (hv_I = 1; hv_I.Continue(end_val680, step_val680); hv_I = hv_I.TupleAdd(step_val680))
                    {
                        ho_ObjectSelected.Dispose();
                        HOperatorSet.SelectObj(ho_chipCandidateV3, out ho_ObjectSelected, hv_I);
                        hv_ItSCount.Dispose();
                        hv_ItSCount = 0;

                        hv_Row12.Dispose(); hv_Column12.Dispose(); hv_Row22.Dispose(); hv_Column22.Dispose();
                        HOperatorSet.SmallestRectangle1(ho_ObjectSelected, out hv_Row12, out hv_Column12,
                            out hv_Row22, out hv_Column22);
                        hv_Height.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Height = ((hv_Row22 - hv_Row12)).TupleAbs()
                                ;
                        }
                        hv_itrNum.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_itrNum = hv_Height / 4;
                        }

                        ho_chipCandidateDilation3.Dispose();
                        HOperatorSet.DilationRectangle1(ho_ObjectSelected, out ho_chipCandidateDilation3,
                            5, 5);
                        for (hv_V = 0; (int)hv_V <= (int)((new HTuple(hv_chipRowV.TupleLength())) - 1); hv_V = (int)hv_V + 1)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_Cross1.Dispose();
                                HOperatorSet.GenCrossContourXld(out ho_Cross1, hv_chipRowV.TupleSelect(
                                    hv_V), hv_chipColV.TupleSelect(hv_V), 6, (new HTuple(45)).TupleRad()
                                    );
                            }
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_IsInsideV.Dispose();
                                HOperatorSet.TestRegionPoint(ho_chipCandidateDilation3, hv_chipRowV.TupleSelect(
                                    hv_V), hv_chipColV.TupleSelect(hv_V), out hv_IsInsideV);
                            }

                            if ((int)(hv_IsInsideV) != 0)
                            {
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    {
                                        HTuple
                                          ExpTmpLocalVar_ItSCount = hv_ItSCount + 1;
                                        hv_ItSCount.Dispose();
                                        hv_ItSCount = ExpTmpLocalVar_ItSCount;
                                    }
                                }
                            }
                            if ((int)(new HTuple(hv_ItSCount.TupleGreater(hv_itrNum / 3))) != 0)
                            {
                                {
                                    HObject ExpTmpOutVar_0;
                                    HOperatorSet.ConcatObj(ho_corChipping, ho_ObjectSelected, out ExpTmpOutVar_0
                                        );
                                    ho_corChipping.Dispose();
                                    ho_corChipping = ExpTmpOutVar_0;
                                }
                                break;
                            }
                        }

                    }
                }

                hv_AreaH.Dispose(); hv_Row6.Dispose(); hv_Column5.Dispose();
                HOperatorSet.AreaCenter(ho_chipCandidateH3, out hv_AreaH, out hv_Row6, out hv_Column5);
                if ((int)(new HTuple((new HTuple(hv_AreaH.TupleLength())).TupleGreater(0))) != 0)
                {
                    hv_IsInsideH.Dispose();
                    hv_IsInsideH = 0;
                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho_chipCandidateH3, out hv_Number);
                    HTuple end_val709 = hv_Number;
                    HTuple step_val709 = 1;
                    for (hv_I = 1; hv_I.Continue(end_val709, step_val709); hv_I = hv_I.TupleAdd(step_val709))
                    {
                        ho_ObjectSelected.Dispose();
                        HOperatorSet.SelectObj(ho_chipCandidateH3, out ho_ObjectSelected, hv_I);
                        ho_chipCandidateDilation3.Dispose();
                        HOperatorSet.DilationRectangle1(ho_ObjectSelected, out ho_chipCandidateDilation3,
                            5, 5);
                        for (hv_H = 0; (int)hv_H <= (int)((new HTuple(hv_chipRowH.TupleLength())) - 1); hv_H = (int)hv_H + 1)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_IsInsideH.Dispose();
                                HOperatorSet.TestRegionPoint(ho_chipCandidateDilation3, hv_chipRowH.TupleSelect(
                                    hv_H), hv_chipColH.TupleSelect(hv_H), out hv_IsInsideH);
                            }
                            if ((int)(hv_IsInsideH) != 0)
                            {
                                {
                                    HObject ExpTmpOutVar_0;
                                    HOperatorSet.ConcatObj(ho_corChipping, ho_ObjectSelected, out ExpTmpOutVar_0
                                        );
                                    ho_corChipping.Dispose();
                                    ho_corChipping = ExpTmpOutVar_0;
                                }
                                break;
                            }
                        }
                    }
                }

                hv_AreaS.Dispose(); hv_Row6.Dispose(); hv_Column5.Dispose();
                HOperatorSet.AreaCenter(ho_chipCandidateS3, out hv_AreaS, out hv_Row6, out hv_Column5);
                if ((int)(new HTuple((new HTuple(hv_AreaS.TupleLength())).TupleGreater(0))) != 0)
                {
                    hv_IsInsideS.Dispose();
                    hv_IsInsideS = 0;
                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho_chipCandidateS3, out hv_Number);
                    HTuple end_val726 = hv_Number;
                    HTuple step_val726 = 1;
                    for (hv_I = 1; hv_I.Continue(end_val726, step_val726); hv_I = hv_I.TupleAdd(step_val726))
                    {
                        ho_ObjectSelected.Dispose();
                        HOperatorSet.SelectObj(ho_chipCandidateS3, out ho_ObjectSelected, hv_I);
                        ho_chipCandidateDilation3.Dispose();
                        HOperatorSet.DilationRectangle1(ho_ObjectSelected, out ho_chipCandidateDilation3,
                            5, 5);
                        for (hv_S = 0; (int)hv_S <= (int)((new HTuple(hv_chipRowS.TupleLength())) - 1); hv_S = (int)hv_S + 1)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_IsInsideS.Dispose();
                                HOperatorSet.TestRegionPoint(ho_chipCandidateDilation3, hv_chipRowS.TupleSelect(
                                    hv_S), hv_chipColS.TupleSelect(hv_S), out hv_IsInsideS);
                            }
                            if ((int)(hv_IsInsideS) != 0)
                            {
                                {
                                    HObject ExpTmpOutVar_0;
                                    HOperatorSet.ConcatObj(ho_corChipping, ho_ObjectSelected, out ExpTmpOutVar_0
                                        );
                                    ho_corChipping.Dispose();
                                    ho_corChipping = ExpTmpOutVar_0;
                                }
                                break;
                            }
                        }
                    }
                }







                //corChipping
                //dev_update_on ()
                hv_T2.Dispose();
                HOperatorSet.CountSeconds(out hv_T2);
                hv_T.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_T = (hv_T2 - hv_T1) * 1000;
                }
                hv_status.Dispose();
                hv_status = 0;
                //catch (Exception)
                //status := -1
                //endtry
                ho_image_COPY_INP_TMP.Dispose();
                ho_EmptyObject.Dispose();
                ho_chipCandidate.Dispose();
                ho_bgThr.Dispose();
                ho_RegionOpening4.Dispose();
                ho_bgCandidate.Dispose();
                ho_bgReg.Dispose();
                ho_bgRegFillUp.Dispose();
                ho_cofReg.Dispose();
                ho_cofRegDilation.Dispose();
                ho_cofSideLine.Dispose();
                ho_corRegDilation.Dispose();
                ho_RegionTrans.Dispose();
                ho_corSide.Dispose();
                ho_ROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_LineL1.Dispose();
                ho_refGlassLine2.Dispose();
                ho_ImageReduced5.Dispose();
                ho_Region4.Dispose();
                ho_RegionOpening5.Dispose();
                ho_RegionClosing.Dispose();
                ho_LineL2.Dispose();
                ho_Cross.Dispose();
                ho_measBaseLineV.Dispose();
                ho_measRange.Dispose();
                ho_measBaseMlgLineV.Dispose();
                ho_measBaseFitLineV.Dispose();
                ho_measBaseFitLineExV.Dispose();
                ho_measBaseFitLineExOFM.Dispose();
                ho_measOfmLineV.Dispose();
                ho_Line.Dispose();
                ho_measLineV.Dispose();
                ho_RoiV.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_backgroundEdgesV.Dispose();
                ho_measLineSortedV.Dispose();
                ho_ml.Dispose();
                ho_CrossChipV.Dispose();
                ho_measDistLineV.Dispose();
                ho_MeasRectangle2.Dispose();
                ho_measDistMlgLine.Dispose();
                ho_measDistMlgLineReg.Dispose();
                ho_measBaseFitLineExReg.Dispose();
                ho_RegionUnion.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionIntersection.Dispose();
                ho_chipV.Dispose();
                ho_chipCandidateV.Dispose();
                ho_crossRoiH.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region2.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_RegionComplement.Dispose();
                ho_ImageMean.Dispose();
                ho_RegionDynThresh.Dispose();
                ho_RegionOpening2.Dispose();
                ho_RegionClosing3.Dispose();
                ho_crossAlignCandidate.Dispose();
                ho_crossAlignCandidate2.Dispose();
                ho_crossAlignCandidate3.Dispose();
                ho_crossAlignCandidateSorted.Dispose();
                ho_crossAlignReg.Dispose();
                ho_Cross2.Dispose();
                ho_measBaseLineH.Dispose();
                ho_measBaseLineOfmH.Dispose();
                ho_measLineOfmH.Dispose();
                ho_measLineH.Dispose();
                ho_RoiH.Dispose();
                ho_ImageReduced3.Dispose();
                ho_ConnectedRegions5.Dispose();
                ho_RegionFillUp1.Dispose();
                ho_RegionUnion3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_backgroundEdgesH.Dispose();
                ho_measLineSortedH.Dispose();
                ho_ml1stH.Dispose();
                ho_CrossH.Dispose();
                ho_measDistLineH.Dispose();
                ho_measDistLineRegH.Dispose();
                ho_measBaseLineRegH.Dispose();
                ho_RegionUnion1.Dispose();
                ho_Rectangle1.Dispose();
                ho_RegionIntersection1.Dispose();
                ho_chipH.Dispose();
                ho_chipCandidateH.Dispose();
                ho_cornerOfmS.Dispose();
                ho_measLineOfmS.Dispose();
                ho_measLineS.Dispose();
                ho_cornerRegS.Dispose();
                ho_RoiS.Dispose();
                ho_ImageReduced4.Dispose();
                ho_Region3.Dispose();
                ho_ConnectedRegions4.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_backgroundEdgesS.Dispose();
                ho_measLineSortedS.Dispose();
                ho_CrossS.Dispose();
                ho_Rectangle2.Dispose();
                ho_chipS.Dispose();
                ho_chipCandidateS.Dispose();
                ho_chipCandidateV2.Dispose();
                ho_chipCandidateV3.Dispose();
                ho_chipCandidateH2.Dispose();
                ho_chipCandidateH3.Dispose();
                ho_chipCandidateS2.Dispose();
                ho_chipCandidateS3.Dispose();
                ho_ObjectSelected.Dispose();
                ho_chipCandidateDilation3.Dispose();
                ho_Cross1.Dispose();

                hv_T1.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cofNo.Dispose();
                hv_cofSide.Dispose();
                hv_cornerSide.Dispose();
                hv_cofSideLineRow.Dispose();
                hv_cofSideLineCol.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_UsedThreshold.Dispose();
                hv_LineRowL1.Dispose();
                hv_LineColL1.Dispose();
                hv_Indices.Dispose();
                hv_UsedThreshold1.Dispose();
                hv_LineRowL2.Dispose();
                hv_LineColL2.Dispose();
                hv_LineBeginRowL.Dispose();
                hv_LineBeginColL.Dispose();
                hv_IsOverlapping.Dispose();
                hv_corSideRow.Dispose();
                hv_corSideCol.Dispose();
                hv_LineEndRowL.Dispose();
                hv_LineEndColL.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_CorLinePhi.Dispose();
                hv_CorLineDeg.Dispose();
                hv_MlgRefLinePhi.Dispose();
                hv_MlgRefLineDeg.Dispose();
                hv_measBaseLineRowV.Dispose();
                hv_measBaseLineColV.Dispose();
                hv_sidx.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_RowP.Dispose();
                hv_ColP.Dispose();
                hv_IsEmpty.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();
                hv_measBaseFitLineRowV.Dispose();
                hv_measBaseFitLineColV.Dispose();
                hv_measBaseLineBeginRow.Dispose();
                hv_measBaseLineBeginCol.Dispose();
                hv_measBaseLineEndRow.Dispose();
                hv_measBaseLineEndCol.Dispose();
                hv_measBaseFitLineExRowV.Dispose();
                hv_measBaseFitLineExColV.Dispose();
                hv_OriPhiV.Dispose();
                hv_OFMPhiV.Dispose();
                hv_HomMat2D.Dispose();
                hv_MeasNum.Dispose();
                hv_i.Dispose();
                hv_Row.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_cofSideLineRow1.Dispose();
                hv_cofSideLineCol1.Dispose();
                hv_cofSideLineRow2.Dispose();
                hv_cofSideLineCol2.Dispose();
                hv_corSideRow1.Dispose();
                hv_corSideCol1.Dispose();
                hv_corSideRow2.Dispose();
                hv_corSideCol2.Dispose();
                hv_measBaseLineVRow1.Dispose();
                hv_measBaseLineVCol1.Dispose();
                hv_measBaseLineVRow2.Dispose();
                hv_measBaseLineVCol2.Dispose();
                hv_RoiR1.Dispose();
                hv_RoiC1.Dispose();
                hv_RoiR2.Dispose();
                hv_RoiC2.Dispose();
                hv_measLineNum.Dispose();
                hv_measBaseLineVRow.Dispose();
                hv_measBaseLineVCol.Dispose();
                hv_measRowP1v.Dispose();
                hv_measColP1v.Dispose();
                hv_measRowP2v.Dispose();
                hv_measColP2v.Dispose();
                hv_DistP12v.Dispose();
                hv_measLineRow.Dispose();
                hv_measLineCol.Dispose();
                hv_RowP1.Dispose();
                hv_ColP1.Dispose();
                hv_IsOverlapping3.Dispose();
                hv_RowP2.Dispose();
                hv_ColP2.Dispose();
                hv_IsOverlapping5.Dispose();
                hv_Distance.Dispose();
                hv_DistP12vIdx.Dispose();
                hv_dist_sum.Dispose();
                hv_StdrDist.Dispose();
                hv_dist.Dispose();
                hv_ChipV.Dispose();
                hv_j.Dispose();
                hv_chipRowV.Dispose();
                hv_chipColV.Dispose();
                hv_k.Dispose();
                hv_ParalleDir.Dispose();
                hv_measDistLineRowV.Dispose();
                hv_measDistLinColV.Dispose();
                hv_idx.Dispose();
                hv_Column.Dispose();
                hv_measBaseLineLength.Dispose();
                hv_measDistLineLength.Dispose();
                hv_measDistMlgLineRow.Dispose();
                hv_measDistMlgLineCol.Dispose();
                hv_b_idx.Dispose();
                hv_d_idx.Dispose();
                hv_basePhi.Dispose();
                hv_distPhi.Dispose();
                hv_baseDeg.Dispose();
                hv_distDeg.Dispose();
                hv_Phi.Dispose();
                hv_LineBeginRow.Dispose();
                hv_LineBeginCol.Dispose();
                hv_IsOverlapping2.Dispose();
                hv_LineEndRow.Dispose();
                hv_LineEndCol.Dispose();
                hv_Row3.Dispose();
                hv_Phi1.Dispose();
                hv_Length11.Dispose();
                hv_Length21.Dispose();
                hv_Number1.Dispose();
                hv_Mean.Dispose();
                hv_Deviation.Dispose();
                hv_grayMinMax.Dispose();
                hv_crossRowC.Dispose();
                hv_crossColC.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_projRow.Dispose();
                hv_projCol.Dispose();
                hv_OriPhiH.Dispose();
                hv_measBaseLineOfmRowH.Dispose();
                hv_baseMeasLineOfmColH.Dispose();
                hv_measNum.Dispose();
                hv_col.Dispose();
                hv_measLineNumH.Dispose();
                hv_measBaseLineRowH.Dispose();
                hv_measBaseLineColH.Dispose();
                hv_measRowP1h.Dispose();
                hv_measColP1h.Dispose();
                hv_measRowP2h.Dispose();
                hv_measColP2h.Dispose();
                hv_DistP12h.Dispose();
                hv_corRowH.Dispose();
                hv_corColH.Dispose();
                hv_ml1stRowH.Dispose();
                hv_ml1stRowCol.Dispose();
                hv_stdRowH.Dispose();
                hv_stdColH.Dispose();
                hv_IsOverlapping4.Dispose();
                hv_ChipH.Dispose();
                hv_chipRowH.Dispose();
                hv_chipColH.Dispose();
                hv_ParallelDir.Dispose();
                hv_Row4.Dispose();
                hv_Column3.Dispose();
                hv_Phi2.Dispose();
                hv_Length12.Dispose();
                hv_Length22.Dispose();
                hv_corRowS.Dispose();
                hv_corColS.Dispose();
                hv_oriPhiS.Dispose();
                hv_measBaseOfmRowS.Dispose();
                hv_measBaseOfmColS.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();
                hv_Column21.Dispose();
                hv_measLineNumS.Dispose();
                hv_measRowP1s.Dispose();
                hv_measColP1s.Dispose();
                hv_measRowP2s.Dispose();
                hv_measColP2s.Dispose();
                hv_DistP12s.Dispose();
                hv_ChipS.Dispose();
                hv_chipRowS.Dispose();
                hv_chipColS.Dispose();
                hv_Row5.Dispose();
                hv_Column4.Dispose();
                hv_Phi3.Dispose();
                hv_Length13.Dispose();
                hv_Length23.Dispose();
                hv_AreaV.Dispose();
                hv_Row6.Dispose();
                hv_Column5.Dispose();
                hv_IsInsideV.Dispose();
                hv_Number.Dispose();
                hv_I.Dispose();
                hv_ItSCount.Dispose();
                hv_Row12.Dispose();
                hv_Column12.Dispose();
                hv_Row22.Dispose();
                hv_Column22.Dispose();
                hv_itrNum.Dispose();
                hv_V.Dispose();
                hv_AreaH.Dispose();
                hv_IsInsideH.Dispose();
                hv_H.Dispose();
                hv_AreaS.Dispose();
                hv_IsInsideS.Dispose();
                hv_S.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_image_COPY_INP_TMP.Dispose();
                ho_EmptyObject.Dispose();
                ho_chipCandidate.Dispose();
                ho_bgThr.Dispose();
                ho_RegionOpening4.Dispose();
                ho_bgCandidate.Dispose();
                ho_bgReg.Dispose();
                ho_bgRegFillUp.Dispose();
                ho_cofReg.Dispose();
                ho_cofRegDilation.Dispose();
                ho_cofSideLine.Dispose();
                ho_corRegDilation.Dispose();
                ho_RegionTrans.Dispose();
                ho_corSide.Dispose();
                ho_ROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_LineL1.Dispose();
                ho_refGlassLine2.Dispose();
                ho_ImageReduced5.Dispose();
                ho_Region4.Dispose();
                ho_RegionOpening5.Dispose();
                ho_RegionClosing.Dispose();
                ho_LineL2.Dispose();
                ho_Cross.Dispose();
                ho_measBaseLineV.Dispose();
                ho_measRange.Dispose();
                ho_measBaseMlgLineV.Dispose();
                ho_measBaseFitLineV.Dispose();
                ho_measBaseFitLineExV.Dispose();
                ho_measBaseFitLineExOFM.Dispose();
                ho_measOfmLineV.Dispose();
                ho_Line.Dispose();
                ho_measLineV.Dispose();
                ho_RoiV.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_backgroundEdgesV.Dispose();
                ho_measLineSortedV.Dispose();
                ho_ml.Dispose();
                ho_CrossChipV.Dispose();
                ho_measDistLineV.Dispose();
                ho_MeasRectangle2.Dispose();
                ho_measDistMlgLine.Dispose();
                ho_measDistMlgLineReg.Dispose();
                ho_measBaseFitLineExReg.Dispose();
                ho_RegionUnion.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionIntersection.Dispose();
                ho_chipV.Dispose();
                ho_chipCandidateV.Dispose();
                ho_crossRoiH.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region2.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_RegionComplement.Dispose();
                ho_ImageMean.Dispose();
                ho_RegionDynThresh.Dispose();
                ho_RegionOpening2.Dispose();
                ho_RegionClosing3.Dispose();
                ho_crossAlignCandidate.Dispose();
                ho_crossAlignCandidate2.Dispose();
                ho_crossAlignCandidate3.Dispose();
                ho_crossAlignCandidateSorted.Dispose();
                ho_crossAlignReg.Dispose();
                ho_Cross2.Dispose();
                ho_measBaseLineH.Dispose();
                ho_measBaseLineOfmH.Dispose();
                ho_measLineOfmH.Dispose();
                ho_measLineH.Dispose();
                ho_RoiH.Dispose();
                ho_ImageReduced3.Dispose();
                ho_ConnectedRegions5.Dispose();
                ho_RegionFillUp1.Dispose();
                ho_RegionUnion3.Dispose();
                ho_RegionOpening3.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_backgroundEdgesH.Dispose();
                ho_measLineSortedH.Dispose();
                ho_ml1stH.Dispose();
                ho_CrossH.Dispose();
                ho_measDistLineH.Dispose();
                ho_measDistLineRegH.Dispose();
                ho_measBaseLineRegH.Dispose();
                ho_RegionUnion1.Dispose();
                ho_Rectangle1.Dispose();
                ho_RegionIntersection1.Dispose();
                ho_chipH.Dispose();
                ho_chipCandidateH.Dispose();
                ho_cornerOfmS.Dispose();
                ho_measLineOfmS.Dispose();
                ho_measLineS.Dispose();
                ho_cornerRegS.Dispose();
                ho_RoiS.Dispose();
                ho_ImageReduced4.Dispose();
                ho_Region3.Dispose();
                ho_ConnectedRegions4.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_backgroundEdgesS.Dispose();
                ho_measLineSortedS.Dispose();
                ho_CrossS.Dispose();
                ho_Rectangle2.Dispose();
                ho_chipS.Dispose();
                ho_chipCandidateS.Dispose();
                ho_chipCandidateV2.Dispose();
                ho_chipCandidateV3.Dispose();
                ho_chipCandidateH2.Dispose();
                ho_chipCandidateH3.Dispose();
                ho_chipCandidateS2.Dispose();
                ho_chipCandidateS3.Dispose();
                ho_ObjectSelected.Dispose();
                ho_chipCandidateDilation3.Dispose();
                ho_Cross1.Dispose();

                hv_T1.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cofNo.Dispose();
                hv_cofSide.Dispose();
                hv_cornerSide.Dispose();
                hv_cofSideLineRow.Dispose();
                hv_cofSideLineCol.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_UsedThreshold.Dispose();
                hv_LineRowL1.Dispose();
                hv_LineColL1.Dispose();
                hv_Indices.Dispose();
                hv_UsedThreshold1.Dispose();
                hv_LineRowL2.Dispose();
                hv_LineColL2.Dispose();
                hv_LineBeginRowL.Dispose();
                hv_LineBeginColL.Dispose();
                hv_IsOverlapping.Dispose();
                hv_corSideRow.Dispose();
                hv_corSideCol.Dispose();
                hv_LineEndRowL.Dispose();
                hv_LineEndColL.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_CorLinePhi.Dispose();
                hv_CorLineDeg.Dispose();
                hv_MlgRefLinePhi.Dispose();
                hv_MlgRefLineDeg.Dispose();
                hv_measBaseLineRowV.Dispose();
                hv_measBaseLineColV.Dispose();
                hv_sidx.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_RowP.Dispose();
                hv_ColP.Dispose();
                hv_IsEmpty.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();
                hv_measBaseFitLineRowV.Dispose();
                hv_measBaseFitLineColV.Dispose();
                hv_measBaseLineBeginRow.Dispose();
                hv_measBaseLineBeginCol.Dispose();
                hv_measBaseLineEndRow.Dispose();
                hv_measBaseLineEndCol.Dispose();
                hv_measBaseFitLineExRowV.Dispose();
                hv_measBaseFitLineExColV.Dispose();
                hv_OriPhiV.Dispose();
                hv_OFMPhiV.Dispose();
                hv_HomMat2D.Dispose();
                hv_MeasNum.Dispose();
                hv_i.Dispose();
                hv_Row.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_cofSideLineRow1.Dispose();
                hv_cofSideLineCol1.Dispose();
                hv_cofSideLineRow2.Dispose();
                hv_cofSideLineCol2.Dispose();
                hv_corSideRow1.Dispose();
                hv_corSideCol1.Dispose();
                hv_corSideRow2.Dispose();
                hv_corSideCol2.Dispose();
                hv_measBaseLineVRow1.Dispose();
                hv_measBaseLineVCol1.Dispose();
                hv_measBaseLineVRow2.Dispose();
                hv_measBaseLineVCol2.Dispose();
                hv_RoiR1.Dispose();
                hv_RoiC1.Dispose();
                hv_RoiR2.Dispose();
                hv_RoiC2.Dispose();
                hv_measLineNum.Dispose();
                hv_measBaseLineVRow.Dispose();
                hv_measBaseLineVCol.Dispose();
                hv_measRowP1v.Dispose();
                hv_measColP1v.Dispose();
                hv_measRowP2v.Dispose();
                hv_measColP2v.Dispose();
                hv_DistP12v.Dispose();
                hv_measLineRow.Dispose();
                hv_measLineCol.Dispose();
                hv_RowP1.Dispose();
                hv_ColP1.Dispose();
                hv_IsOverlapping3.Dispose();
                hv_RowP2.Dispose();
                hv_ColP2.Dispose();
                hv_IsOverlapping5.Dispose();
                hv_Distance.Dispose();
                hv_DistP12vIdx.Dispose();
                hv_dist_sum.Dispose();
                hv_StdrDist.Dispose();
                hv_dist.Dispose();
                hv_ChipV.Dispose();
                hv_j.Dispose();
                hv_chipRowV.Dispose();
                hv_chipColV.Dispose();
                hv_k.Dispose();
                hv_ParalleDir.Dispose();
                hv_measDistLineRowV.Dispose();
                hv_measDistLinColV.Dispose();
                hv_idx.Dispose();
                hv_Column.Dispose();
                hv_measBaseLineLength.Dispose();
                hv_measDistLineLength.Dispose();
                hv_measDistMlgLineRow.Dispose();
                hv_measDistMlgLineCol.Dispose();
                hv_b_idx.Dispose();
                hv_d_idx.Dispose();
                hv_basePhi.Dispose();
                hv_distPhi.Dispose();
                hv_baseDeg.Dispose();
                hv_distDeg.Dispose();
                hv_Phi.Dispose();
                hv_LineBeginRow.Dispose();
                hv_LineBeginCol.Dispose();
                hv_IsOverlapping2.Dispose();
                hv_LineEndRow.Dispose();
                hv_LineEndCol.Dispose();
                hv_Row3.Dispose();
                hv_Phi1.Dispose();
                hv_Length11.Dispose();
                hv_Length21.Dispose();
                hv_Number1.Dispose();
                hv_Mean.Dispose();
                hv_Deviation.Dispose();
                hv_grayMinMax.Dispose();
                hv_crossRowC.Dispose();
                hv_crossColC.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_projRow.Dispose();
                hv_projCol.Dispose();
                hv_OriPhiH.Dispose();
                hv_measBaseLineOfmRowH.Dispose();
                hv_baseMeasLineOfmColH.Dispose();
                hv_measNum.Dispose();
                hv_col.Dispose();
                hv_measLineNumH.Dispose();
                hv_measBaseLineRowH.Dispose();
                hv_measBaseLineColH.Dispose();
                hv_measRowP1h.Dispose();
                hv_measColP1h.Dispose();
                hv_measRowP2h.Dispose();
                hv_measColP2h.Dispose();
                hv_DistP12h.Dispose();
                hv_corRowH.Dispose();
                hv_corColH.Dispose();
                hv_ml1stRowH.Dispose();
                hv_ml1stRowCol.Dispose();
                hv_stdRowH.Dispose();
                hv_stdColH.Dispose();
                hv_IsOverlapping4.Dispose();
                hv_ChipH.Dispose();
                hv_chipRowH.Dispose();
                hv_chipColH.Dispose();
                hv_ParallelDir.Dispose();
                hv_Row4.Dispose();
                hv_Column3.Dispose();
                hv_Phi2.Dispose();
                hv_Length12.Dispose();
                hv_Length22.Dispose();
                hv_corRowS.Dispose();
                hv_corColS.Dispose();
                hv_oriPhiS.Dispose();
                hv_measBaseOfmRowS.Dispose();
                hv_measBaseOfmColS.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();
                hv_Column21.Dispose();
                hv_measLineNumS.Dispose();
                hv_measRowP1s.Dispose();
                hv_measColP1s.Dispose();
                hv_measRowP2s.Dispose();
                hv_measColP2s.Dispose();
                hv_DistP12s.Dispose();
                hv_ChipS.Dispose();
                hv_chipRowS.Dispose();
                hv_chipColS.Dispose();
                hv_Row5.Dispose();
                hv_Column4.Dispose();
                hv_Phi3.Dispose();
                hv_Length13.Dispose();
                hv_Length23.Dispose();
                hv_AreaV.Dispose();
                hv_Row6.Dispose();
                hv_Column5.Dispose();
                hv_IsInsideV.Dispose();
                hv_Number.Dispose();
                hv_I.Dispose();
                hv_ItSCount.Dispose();
                hv_Row12.Dispose();
                hv_Column12.Dispose();
                hv_Row22.Dispose();
                hv_Column22.Dispose();
                hv_itrNum.Dispose();
                hv_V.Dispose();
                hv_AreaH.Dispose();
                hv_IsInsideH.Dispose();
                hv_H.Dispose();
                hv_AreaS.Dispose();
                hv_IsInsideS.Dispose();
                hv_S.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();

                
            }
        }

        public void FindForeignObjectsOnPanel(HObject ho_Image, HObject ho_GoldenPanel,
            HObject ho_RegionInspRegion, HObject ho_ExclusionRegion, out HObject ho_ForeignObjectsRegion,
            out HTuple hv_ForeignNumber)
        {



            // Local iconic variables 

            HObject ho_ImageReduced, ho_RegionDilation;
            HObject ho_RegionDifference, ho_ImageReduced2, ho_Region;
            HObject ho_RegionErosion, ho_ImageReduced3, ho_Region1;
            HObject ho_RegionOpening, ho_RegionClosing, ho_ConnectedRegions;
            HObject ho_RegionFillUp, ho_ForeignObjects_Candidate, ho_ImageReduced1;
            HObject ho_Region2, ho_ConnectedRegions1, ho_SelectedRegions;
            HObject ho_SelectedRegions1;

            // Local control variables 

            HTuple hv_CandidateNumber = new HTuple(), hv_Is_1D_BARCODE_PATTERN = new HTuple();
            HTuple hv_Number = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ForeignObjectsRegion);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionErosion);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced3);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_ForeignObjects_Candidate);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_Region2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            hv_ForeignNumber = new HTuple();
            try
            {
                ho_ForeignObjectsRegion.Dispose();
                HOperatorSet.GenEmptyRegion(out ho_ForeignObjectsRegion);


                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_GoldenPanel, out ho_ImageReduced);

                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_ExclusionRegion, out ho_RegionDilation,
                    301, 301);
                ho_RegionDifference.Dispose();
                HOperatorSet.Difference(ho_RegionInspRegion, ho_RegionDilation, out ho_RegionDifference
                    );

                ho_ImageReduced2.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageReduced, ho_RegionDifference, out ho_ImageReduced2
                    );


                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced2, out ho_Region, 0, 255);
                ho_RegionErosion.Dispose();
                HOperatorSet.ErosionRectangle1(ho_Region, out ho_RegionErosion, 65, 65);
                ho_ImageReduced3.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_RegionErosion, out ho_ImageReduced3);

                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced3, out ho_Region1, 0, 225);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region1, out ho_RegionOpening, 7, 7);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingCircle(ho_RegionOpening, out ho_RegionClosing, 11.5);

                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions, out ho_RegionFillUp);

                ho_ForeignObjects_Candidate.Dispose();
                HOperatorSet.SelectShape(ho_RegionFillUp, out ho_ForeignObjects_Candidate,
                    "area", "and", 5e4, 9e9);
                hv_CandidateNumber.Dispose();
                HOperatorSet.CountObj(ho_ForeignObjects_Candidate, out hv_CandidateNumber);
                if ((int)(new HTuple(hv_CandidateNumber.TupleEqual(0))) != 0)
                {
                    hv_ForeignNumber.Dispose();
                    hv_ForeignNumber = 0;
                    ho_ImageReduced.Dispose();
                    ho_RegionDilation.Dispose();
                    ho_RegionDifference.Dispose();
                    ho_ImageReduced2.Dispose();
                    ho_Region.Dispose();
                    ho_RegionErosion.Dispose();
                    ho_ImageReduced3.Dispose();
                    ho_Region1.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_RegionClosing.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_ForeignObjects_Candidate.Dispose();
                    ho_ImageReduced1.Dispose();
                    ho_Region2.Dispose();
                    ho_ConnectedRegions1.Dispose();
                    ho_SelectedRegions.Dispose();
                    ho_SelectedRegions1.Dispose();

                    hv_CandidateNumber.Dispose();
                    hv_Is_1D_BARCODE_PATTERN.Dispose();
                    hv_Number.Dispose();

                    return;
                }

                //* 判斷 region 是否為沒辨識出的 barcode
                hv_Is_1D_BARCODE_PATTERN.Dispose();
                hv_Is_1D_BARCODE_PATTERN = 0;
                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageReduced3, ho_ForeignObjects_Candidate, out ho_ImageReduced1
                    );

                //有存在 同一長度的 bar 且 平行 有一定數量 的 bar
                ho_Region2.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced1, out ho_Region2, 95, 255);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_Region2, out ho_ConnectedRegions1);

                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions, (new HTuple("area")).TupleConcat(
                    "rectangularity"), "and", (new HTuple(100)).TupleConcat(0.75), (new HTuple(9e9)).TupleConcat(
                    1.0));
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectGray(ho_SelectedRegions, ho_ImageReduced1, out ho_SelectedRegions1,
                    "mean", "and", 190, 255);
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SelectedRegions1, out hv_Number);
                if ((int)(new HTuple(hv_Number.TupleGreater(35))) != 0)
                {
                    hv_Is_1D_BARCODE_PATTERN.Dispose();
                    hv_Is_1D_BARCODE_PATTERN = 1;
                }
                //*
                hv_ForeignNumber.Dispose();
                hv_ForeignNumber = 0;
                if ((int)(new HTuple(hv_Is_1D_BARCODE_PATTERN.TupleEqual(0))) != 0)
                {
                    hv_CandidateNumber.Dispose();
                    HOperatorSet.CountObj(ho_ForeignObjects_Candidate, out hv_CandidateNumber);
                    ho_ForeignObjectsRegion.Dispose();
                    HOperatorSet.CopyObj(ho_ForeignObjects_Candidate, out ho_ForeignObjectsRegion,
                        1, hv_CandidateNumber);
                    hv_ForeignNumber.Dispose();
                    HOperatorSet.CountObj(ho_ForeignObjectsRegion, out hv_ForeignNumber);
                }



                ho_ImageReduced.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionDifference.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region.Dispose();
                ho_RegionErosion.Dispose();
                ho_ImageReduced3.Dispose();
                ho_Region1.Dispose();
                ho_RegionOpening.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ForeignObjects_Candidate.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region2.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions.Dispose();
                ho_SelectedRegions1.Dispose();

                hv_CandidateNumber.Dispose();
                hv_Is_1D_BARCODE_PATTERN.Dispose();
                hv_Number.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionDifference.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region.Dispose();
                ho_RegionErosion.Dispose();
                ho_ImageReduced3.Dispose();
                ho_Region1.Dispose();
                ho_RegionOpening.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_ForeignObjects_Candidate.Dispose();
                ho_ImageReduced1.Dispose();
                ho_Region2.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions.Dispose();
                ho_SelectedRegions1.Dispose();

                hv_CandidateNumber.Dispose();
                hv_Is_1D_BARCODE_PATTERN.Dispose();
                hv_Number.Dispose();

                
            }
        }

        public void FindIDSN(HObject ho_GoldenPanel, HObject ho_ImageSource, out HObject ho_SymbolBarcode,
            out HObject ho_SymbolQR, HTuple hv_BarCodeHandle, HTuple hv_DataCodeHandleQR,
            out HTuple hv_BarcodeStrings, out HTuple hv_QRStrings)
        {




            // Local iconic variables 

            HObject ho_Rectangle, ho_ImageReduced, ho_ImagePart;
            HObject ho_Region, ho_RegionOpening, ho_ConnectedRegions;
            HObject ho_RegionFillUp, ho_SelectedRegions, ho_SelectedRegions2;
            HObject ho_RegionUnion, ho_ImagePart2, ho_SymbolBarcodeOrigin;
            HObject ho_ImageMean = null, ho_SymbolXLDsQR, ho_SymbolQROrigin;

            // Local control variables 

            HTuple hv_T1 = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Col1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Col2 = new HTuple(), hv_PanelWidth = new HTuple();
            HTuple hv_PanelHeight = new HTuple(), hv_RowOffset = new HTuple();
            HTuple hv_ColOffset = new HTuple(), hv_ResultHandles = new HTuple();
            HTuple hv_T2 = new HTuple(), hv_T = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_SymbolBarcode);
            HOperatorSet.GenEmptyObj(out ho_SymbolQR);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_ImagePart2);
            HOperatorSet.GenEmptyObj(out ho_SymbolBarcodeOrigin);
            HOperatorSet.GenEmptyObj(out ho_ImageMean);
            HOperatorSet.GenEmptyObj(out ho_SymbolXLDsQR);
            HOperatorSet.GenEmptyObj(out ho_SymbolQROrigin);
            hv_BarcodeStrings = new HTuple();
            hv_QRStrings = new HTuple();
            try
            {
                //找barcode
                hv_T1.Dispose();
                HOperatorSet.CountSeconds(out hv_T1);
                hv_Row1.Dispose(); hv_Col1.Dispose(); hv_Row2.Dispose(); hv_Col2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_GoldenPanel, out hv_Row1, out hv_Col1, out hv_Row2,
                    out hv_Col2);
                hv_PanelWidth.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_PanelWidth = hv_Col2 - hv_Col1;
                }
                hv_PanelHeight.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_PanelHeight = hv_Row2 - hv_Row1;
                }
                hv_RowOffset.Dispose();
                hv_RowOffset = new HTuple(hv_Row1);
                //ColOffset := Col1+PanelWidth/3*2
                hv_ColOffset.Dispose();
                hv_ColOffset = new HTuple(hv_Col1);


                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Rectangle.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle, hv_RowOffset, hv_ColOffset, (hv_RowOffset + hv_PanelHeight) - 1,
                        (hv_Col1 + hv_PanelWidth) - 1);
                }

                //gen_rectangle1 (Rectangle, RowOffset, ColOffset, RowOffset+PanelHeight/4-1, Col1+PanelWidth-1)

                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageSource, ho_Rectangle, out ho_ImageReduced
                    );
                ho_ImagePart.Dispose();
                HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart);

                //找出可能的標籤區域
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_ImagePart, out ho_Region, 200, 255);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 3, 3);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions, out ho_RegionFillUp);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_RegionFillUp, out ho_SelectedRegions, (new HTuple("area")).TupleConcat(
                    "rectangularity"), "and", (new HTuple(30000)).TupleConcat(0.75), (new HTuple(290000)).TupleConcat(
                    1.0));
                //select_shape (RegionFillUp, SelectedRegions, ['area','rectangularity'], 'and', [95000,0.75], [290000,1.0])
                ho_SelectedRegions2.Dispose();
                HOperatorSet.SelectGray(ho_SelectedRegions, ho_ImagePart, out ho_SelectedRegions2,
                    "mean", "and", 50, 210);


                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions2, out ho_RegionUnion);
                ho_ImagePart2.Dispose();
                HOperatorSet.ReduceDomain(ho_ImagePart, ho_RegionUnion, out ho_ImagePart2);


                ho_SymbolBarcodeOrigin.Dispose(); hv_BarcodeStrings.Dispose();
                HOperatorSet.FindBarCode(ho_ImagePart2, out ho_SymbolBarcodeOrigin, hv_BarCodeHandle,
                    "Code 39", out hv_BarcodeStrings);

                //* 如果沒有辨識出 barcode，可能是印刷品質不佳 =>做個 均勻化處理，再辨識一次
                if ((int)(new HTuple((new HTuple(hv_BarcodeStrings.TupleLength())).TupleEqual(
                    0))) != 0)
                {
                    ho_ImageMean.Dispose();
                    HOperatorSet.MeanImage(ho_ImagePart2, out ho_ImageMean, 3, 3);
                    ho_SymbolBarcodeOrigin.Dispose(); hv_BarcodeStrings.Dispose();
                    HOperatorSet.FindBarCode(ho_ImageMean, out ho_SymbolBarcodeOrigin, hv_BarCodeHandle,
                        "Code 39", out hv_BarcodeStrings);
                }


                ho_SymbolBarcode.Dispose();
                HOperatorSet.MoveRegion(ho_SymbolBarcodeOrigin, out ho_SymbolBarcode, hv_RowOffset,
                    hv_ColOffset);

                ho_SymbolXLDsQR.Dispose(); hv_ResultHandles.Dispose(); hv_QRStrings.Dispose();
                HOperatorSet.FindDataCode2d(ho_ImagePart2, out ho_SymbolXLDsQR, hv_DataCodeHandleQR,
                    new HTuple(), new HTuple(), out hv_ResultHandles, out hv_QRStrings);
                ho_SymbolQROrigin.Dispose();
                HOperatorSet.GenRegionContourXld(ho_SymbolXLDsQR, out ho_SymbolQROrigin, "filled");
                ho_SymbolQR.Dispose();
                HOperatorSet.MoveRegion(ho_SymbolQROrigin, out ho_SymbolQR, hv_RowOffset, hv_ColOffset);
                hv_T2.Dispose();
                HOperatorSet.CountSeconds(out hv_T2);
                hv_T.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_T = hv_T2 - hv_T1;
                }
                ho_Rectangle.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_RegionUnion.Dispose();
                ho_ImagePart2.Dispose();
                ho_SymbolBarcodeOrigin.Dispose();
                ho_ImageMean.Dispose();
                ho_SymbolXLDsQR.Dispose();
                ho_SymbolQROrigin.Dispose();

                hv_T1.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();
                hv_PanelWidth.Dispose();
                hv_PanelHeight.Dispose();
                hv_RowOffset.Dispose();
                hv_ColOffset.Dispose();
                hv_ResultHandles.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_RegionUnion.Dispose();
                ho_ImagePart2.Dispose();
                ho_SymbolBarcodeOrigin.Dispose();
                ho_ImageMean.Dispose();
                ho_SymbolXLDsQR.Dispose();
                ho_SymbolQROrigin.Dispose();

                hv_T1.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();
                hv_PanelWidth.Dispose();
                hv_PanelHeight.Dispose();
                hv_RowOffset.Dispose();
                hv_ColOffset.Dispose();
                hv_ResultHandles.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();

                
            }
        }

        public void GenIgnoreRegion(HObject ho_ImagePart, out HObject ho_RegIgnore, HTuple hv_Height)
        {




            // Local iconic variables 

            HObject ho_Region, ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_Rectangle;

            // Local control variables 

            HTuple hv_Area = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_ignoreW = new HTuple();
            HTuple hv_ignore0 = new HTuple(), hv_ignoreH = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_RegIgnore);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            try
            {
                ho_Region.Dispose();
                HOperatorSet.VarThreshold(ho_ImagePart, out ho_Region, 1500, 15, 0.2, 80, "light");
                //threshold (ImagePart, Region, 150, 255)
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                //篩屏蔽區
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "height",
                    "and", 900, 99999);
                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenter(ho_SelectedRegions, out hv_Area, out hv_Row, out hv_Column);
                hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_SelectedRegions, out hv_Row1, out hv_Column1,
                    out hv_Row2, out hv_Column2);

                //建立屏蔽區
                hv_ignoreW.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ignoreW = (hv_Column2 - hv_Column1) * 2;
                }
                hv_ignore0.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ignore0 = HTuple.TupleGenConst(
                        new HTuple(hv_ignoreW.TupleLength()), 0);
                }
                hv_ignoreH.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ignoreH = HTuple.TupleGenConst(
                        new HTuple(hv_ignoreW.TupleLength()), hv_Height);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Rectangle.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle, hv_ignore0, hv_Column - (hv_ignoreW / 2),
                        hv_ignoreH - 1, hv_Column + (hv_ignoreW / 2));
                }
                ho_RegIgnore.Dispose();
                HOperatorSet.Union1(ho_Rectangle, out ho_RegIgnore);
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Rectangle.Dispose();

                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_ignoreW.Dispose();
                hv_ignore0.Dispose();
                hv_ignoreH.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Rectangle.Dispose();

                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_ignoreW.Dispose();
                hv_ignore0.Dispose();
                hv_ignoreH.Dispose();

                
            }
        }

        public void GenNGImage(HObject ho_ImageSource, HObject ho_Lines, HObject ho_ResultRegions,
            HObject ho_CornerXldAll, out HObject ho_ImageDefect, HTuple hv_scale, HTuple hv_pixelSize,
            HTuple hv_CorArea, HTuple hv_CorRows, HTuple hv_CorCols, HTuple hv_corNgRows,
            HTuple hv_corNgCols, HTuple hv_RegArea, HTuple hv_RegRows, HTuple hv_RegCols,
            HTuple hv_chipWidth, HTuple hv_chipHeight)
        {




            // Local iconic variables 

            HObject ho_Regions, ho_RegionBorder = null, ho_ImageLineR;
            HObject ho_ImageLineG, ho_ImageLineB, ho_ImageDefectR, ho_ImageDefectG;
            HObject ho_ImageDefectB, ho_ImageDefectRG;

            // Local control variables 

            HTuple hv_Number = new HTuple(), hv_crossArea = new HTuple();
            HTuple hv_crossRow = new HTuple(), hv_crossCol = new HTuple();
            HTuple hv_I = new HTuple(), hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv__hwinbuf = new HTuple(), hv_unitTran = new HTuple();
            HTuple hv_J = new HTuple(), hv_M = new HTuple(), hv_K = new HTuple();
            HTuple hv_L = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageDefect);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_RegionBorder);
            HOperatorSet.GenEmptyObj(out ho_ImageLineR);
            HOperatorSet.GenEmptyObj(out ho_ImageLineG);
            HOperatorSet.GenEmptyObj(out ho_ImageLineB);
            HOperatorSet.GenEmptyObj(out ho_ImageDefectR);
            HOperatorSet.GenEmptyObj(out ho_ImageDefectG);
            HOperatorSet.GenEmptyObj(out ho_ImageDefectB);
            HOperatorSet.GenEmptyObj(out ho_ImageDefectRG);
            try
            {
                ho_Regions.Dispose();
                HOperatorSet.GenRegionContourXld(ho_Lines, out ho_Regions, "filled");
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_ResultRegions, out hv_Number);
                hv_crossArea.Dispose();
                hv_crossArea = new HTuple();
                hv_crossRow.Dispose();
                hv_crossRow = new HTuple();
                hv_crossCol.Dispose();
                hv_crossCol = new HTuple();
                if ((int)(new HTuple(hv_Number.TupleEqual(0))) != 0)
                {
                    ho_RegionBorder.Dispose();
                    HOperatorSet.GenEmptyRegion(out ho_RegionBorder);
                }
                else
                {
                    ho_RegionBorder.Dispose();
                    HOperatorSet.Boundary(ho_ResultRegions, out ho_RegionBorder, "inner");
                    hv_crossArea.Dispose(); hv_crossRow.Dispose(); hv_crossCol.Dispose();
                    HOperatorSet.AreaCenter(ho_ResultRegions, out hv_crossArea, out hv_crossRow,
                        out hv_crossCol);
                }

                ho_ImageLineR.Dispose();
                HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineR, 0,
                    "fill");
                ho_ImageLineG.Dispose();
                HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineG, 255,
                    "fill");
                ho_ImageLineB.Dispose();
                HOperatorSet.PaintRegion(ho_Regions, ho_ImageSource, out ho_ImageLineB, 0,
                    "fill");

                ho_ImageDefectR.Dispose();
                HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineR, out ho_ImageDefectR,
                    255, "fill");
                ho_ImageDefectG.Dispose();
                HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineG, out ho_ImageDefectG,
                    0, "fill");
                ho_ImageDefectB.Dispose();
                HOperatorSet.PaintRegion(ho_RegionBorder, ho_ImageLineB, out ho_ImageDefectB,
                    0, "fill");

                //gen_empty_region (ConcatDefectCross)
                //if (Number>0)

                //gen_cross_contour_xld (DefectCross, CrossRow, CrossColumn, 600, rad(45))
                //count_obj (DefectCross, CrossNumber)
                //for I := 1 to CrossNumber by 1
                //select_obj (DefectCross, CrossSelected, I)
                //get_contour_xld (CrossSelected, CrossRow, CrossCol)
                //gen_region_polygon (CrossRegion, CrossRow, CrossCol)
                //dilation_rectangle1 (CrossRegion, CrossDilation, 2, 2)
                //concat_obj (ConcatDefectCross, CrossDilation, ConcatDefectCross)
                //endfor


                //endif
                //union1 (ConcatDefectCross, ConcatDefectCrossUnion)
                //paint_region (ConcatDefectCrossUnion, ImageDefectR, ImageDefectCrossR, 255, 'fill')
                //paint_region (ConcatDefectCrossUnion, ImageDefectG, ImageDefectCrossG, 0, 'fill')
                //paint_region (ConcatDefectCrossUnion, ImageDefectB, ImageDefectCrossB, 0, 'fill')


                //append_channel (ImageDefectCrossR, ImageDefectCrossG, ImageDefectCrossRG)
                //append_channel (ImageDefectCrossRG, ImageDefectCrossB, ImageDefect)

                ho_ImageDefectRG.Dispose();
                HOperatorSet.AppendChannel(ho_ImageDefectR, ho_ImageDefectG, out ho_ImageDefectRG
                    );
                ho_ImageDefect.Dispose();
                HOperatorSet.AppendChannel(ho_ImageDefectRG, ho_ImageDefectB, out ho_ImageDefect
                    );

                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_ImageDefect, out hv_Width, out hv_Height);
                //注意：在 c# 中 dev_open_window 的 Mode 需改為 "buffer"
                HOperatorSet.SetWindowAttr("background_color", "black");
                HOperatorSet.OpenWindow(0, 0, hv_Width * hv_scale, hv_Height * hv_scale, 0, "buffer", "", out hv__hwinbuf);
                //HOperatorSet.OpenWindow(0, 0, hv_Width * hv_scale, hv_Height * hv_scale, 0, "visible", "", out hv__hwinbuf);
                HDevWindowStack.Push(hv__hwinbuf);
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_ImageDefect, HDevWindowStack.GetActive());
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "orange");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 1);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_CornerXldAll, HDevWindowStack.GetActive());
                }


                //寫訊息
                HOperatorSet.SetFont(hv__hwinbuf, "Courier New-Bold-20");
  
                if ((int)(new HTuple(hv_pixelSize.TupleEqual(-1))) != 0)
                {
                    hv_unitTran.Dispose();
                    hv_unitTran = 1;
                }
                else
                {
                    hv_unitTran.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_unitTran = hv_pixelSize;
                    }
                }

                //* corner Area
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
                }
                for (hv_I = 0; (int)hv_I <= (int)((new HTuple(hv_CorArea.TupleLength())) - 1); hv_I = (int)hv_I + 1)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            HOperatorSet.DispText(HDevWindowStack.GetActive(), ((((hv_CorArea.TupleSelect(
                                hv_I)) * hv_unitTran / 1e3)).TupleString(".2f")) + "mm2", "image", hv_CorRows.TupleSelect(
                                hv_I), (hv_CorCols.TupleSelect(hv_I)) + 10, "blue", "box", 0);
                        }
                    }
                }

                //* chip & bali Area
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
                }
                for (hv_J = 0; (int)hv_J <= (int)((new HTuple(hv_RegArea.TupleLength())) - 1); hv_J = (int)hv_J + 1)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            HOperatorSet.DispText(HDevWindowStack.GetActive(), ("Area:" + ((((hv_RegArea.TupleSelect(
                                hv_J)) * Math.Pow(hv_unitTran, 2) / 1e6)).TupleString(".2f"))) + "mm2", "image", hv_RegRows.TupleSelect(
                                hv_J), hv_RegCols.TupleSelect(hv_J), "red", "box", 0);
                        }
                    }
                }

                //* chip width, height
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
                }
                for (hv_M = 0; (int)hv_M <= (int)((new HTuple(hv_chipWidth.TupleLength())) - 1); hv_M = (int)hv_M + 1)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            HOperatorSet.DispText(HDevWindowStack.GetActive(), ((((("W:" + ((((hv_chipWidth.TupleSelect(
                                hv_M)) * hv_unitTran / 1e3)).TupleString(".2f"))) + "mm") + " x ") + "H:") + ((((hv_chipHeight.TupleSelect(
                                hv_M)) * hv_unitTran / 1e3)).TupleString(".2f"))) + "mm", "image", (hv_RegRows.TupleSelect(
                                hv_M)) - 32, (hv_RegCols.TupleSelect(hv_M)) + 10, "red", "box", 0);
                        }
                    }
                }

                //* 劃 chipping 的 NG circle
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetDraw(HDevWindowStack.GetActive(), "margin");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 5);
                }
                for (hv_K = 0; (int)hv_K <= (int)((new HTuple(hv_crossRow.TupleLength())) - 1); hv_K = (int)hv_K + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.DispCircle(hv__hwinbuf, hv_crossRow.TupleSelect(hv_K), hv_crossCol.TupleSelect(
                            hv_K), 300);
                    }
                }

                //* 劃 corner 的 NG circle
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetDraw(HDevWindowStack.GetActive(), "margin");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 5);
                }
                for (hv_L = 0; (int)hv_L <= (int)((new HTuple(hv_corNgRows.TupleLength())) - 1); hv_L = (int)hv_L + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.DispCircle(hv__hwinbuf, hv_corNgRows.TupleSelect(hv_L), hv_corNgCols.TupleSelect(
                            hv_L), 300);
                    }
                }

                ho_ImageDefect.Dispose();
                HOperatorSet.DumpWindowImage(out ho_ImageDefect, hv__hwinbuf);
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.CloseWindow(HDevWindowStack.Pop());
                }
                ho_Regions.Dispose();
                ho_RegionBorder.Dispose();
                ho_ImageLineR.Dispose();
                ho_ImageLineG.Dispose();
                ho_ImageLineB.Dispose();
                ho_ImageDefectR.Dispose();
                ho_ImageDefectG.Dispose();
                ho_ImageDefectB.Dispose();
                ho_ImageDefectRG.Dispose();

                hv_Number.Dispose();
                hv_crossArea.Dispose();
                hv_crossRow.Dispose();
                hv_crossCol.Dispose();
                hv_I.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv__hwinbuf.Dispose();
                hv_unitTran.Dispose();
                hv_J.Dispose();
                hv_M.Dispose();
                hv_K.Dispose();
                hv_L.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Regions.Dispose();
                ho_RegionBorder.Dispose();
                ho_ImageLineR.Dispose();
                ho_ImageLineG.Dispose();
                ho_ImageLineB.Dispose();
                ho_ImageDefectR.Dispose();
                ho_ImageDefectG.Dispose();
                ho_ImageDefectB.Dispose();
                ho_ImageDefectRG.Dispose();

                hv_Number.Dispose();
                hv_crossArea.Dispose();
                hv_crossRow.Dispose();
                hv_crossCol.Dispose();
                hv_I.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv__hwinbuf.Dispose();
                hv_unitTran.Dispose();
                hv_J.Dispose();
                hv_M.Dispose();
                hv_K.Dispose();
                hv_L.Dispose();

                
            }
        }

        public void GenRegionInspect(HObject ho_image, out HObject ho_regionInspect, HTuple hv_corRTP,
            HTuple hv_corRDP, HTuple hv_roiL1, HTuple hv_roiL2, HTuple hv_minThr, HTuple hv_maxThr,
            HTuple hv_interDist, out HTuple hv_Status)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_RTSlashLine = null, ho_RDSlashLine = null;
            HObject ho_RTHorLine = null, ho_RDHorLine = null, ho_IntRTDVer = null;
            HObject ho_OutRTDVer = null, ho_tempCont = null, ho_UnionContours = null;
            HObject ho_Excluderegion = null;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_cofRTIntRow = new HTuple(), hv_cofRTIntCol = new HTuple();
            HTuple hv_cofRDIntRow = new HTuple(), hv_cofRDIntCol = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_regionInspect);
            HOperatorSet.GenEmptyObj(out ho_RTSlashLine);
            HOperatorSet.GenEmptyObj(out ho_RDSlashLine);
            HOperatorSet.GenEmptyObj(out ho_RTHorLine);
            HOperatorSet.GenEmptyObj(out ho_RDHorLine);
            HOperatorSet.GenEmptyObj(out ho_IntRTDVer);
            HOperatorSet.GenEmptyObj(out ho_OutRTDVer);
            HOperatorSet.GenEmptyObj(out ho_tempCont);
            HOperatorSet.GenEmptyObj(out ho_UnionContours);
            HOperatorSet.GenEmptyObj(out ho_Excluderegion);
            hv_Status = new HTuple();
            try
            {
                try
                {
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_image, out hv_Width, out hv_Height);

                    hv_cofRTIntRow.Dispose(); hv_cofRTIntCol.Dispose();
                    GetPanelCofIntPoint(ho_image, hv_corRTP, hv_roiL1, hv_roiL2, hv_minThr, hv_maxThr,
                        "top", out hv_cofRTIntRow, out hv_cofRTIntCol);
                    hv_cofRDIntRow.Dispose(); hv_cofRDIntCol.Dispose();
                    GetPanelCofIntPoint(ho_image, hv_corRDP, hv_roiL1, hv_roiL2, hv_minThr, hv_maxThr,
                        "bottom", out hv_cofRDIntRow, out hv_cofRDIntCol);

                    //* 內縮斜切線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RTSlashLine.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_RTSlashLine, ((hv_cofRTIntRow - hv_interDist)).TupleConcat(
                            hv_cofRTIntRow + hv_interDist), ((hv_cofRTIntCol + hv_interDist)).TupleConcat(
                            hv_cofRTIntCol - hv_interDist));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RDSlashLine.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_RDSlashLine, ((hv_cofRDIntRow + hv_interDist)).TupleConcat(
                            hv_cofRDIntRow - hv_interDist), ((hv_cofRDIntCol + hv_interDist)).TupleConcat(
                            hv_cofRDIntCol - hv_interDist));
                    }

                    //* 水平延伸線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RTHorLine.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_RTHorLine, ((hv_cofRTIntRow - hv_interDist)).TupleConcat(
                            hv_cofRTIntRow - hv_interDist), ((hv_cofRTIntCol + hv_interDist)).TupleConcat(
                            hv_Width - 1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RDHorLine.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_RDHorLine, ((hv_cofRDIntRow + hv_interDist)).TupleConcat(
                            hv_cofRDIntRow + hv_interDist), ((hv_cofRDIntCol + hv_interDist)).TupleConcat(
                            hv_Width - 1));
                    }


                    //* RT & RD 內縮連接線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_IntRTDVer.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_IntRTDVer, ((hv_cofRTIntRow + hv_interDist)).TupleConcat(
                            hv_cofRDIntRow - hv_interDist), ((hv_cofRTIntCol - hv_interDist)).TupleConcat(
                            hv_cofRDIntCol - hv_interDist));
                    }
                    //* RT & RD 外部連接線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_OutRTDVer.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_OutRTDVer, ((hv_cofRTIntRow - hv_interDist)).TupleConcat(
                            hv_cofRDIntRow + hv_interDist), ((hv_Width - 1)).TupleConcat(hv_Width - 1));
                    }


                    ho_tempCont.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_tempCont);
                    ho_tempCont.Dispose();
                    HOperatorSet.ConcatObj(ho_RTSlashLine, ho_RDSlashLine, out ho_tempCont);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_tempCont, ho_RTHorLine, out ExpTmpOutVar_0);
                        ho_tempCont.Dispose();
                        ho_tempCont = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_tempCont, ho_RDHorLine, out ExpTmpOutVar_0);
                        ho_tempCont.Dispose();
                        ho_tempCont = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_tempCont, ho_IntRTDVer, out ExpTmpOutVar_0);
                        ho_tempCont.Dispose();
                        ho_tempCont = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_tempCont, ho_OutRTDVer, out ExpTmpOutVar_0);
                        ho_tempCont.Dispose();
                        ho_tempCont = ExpTmpOutVar_0;
                    }
                    ho_UnionContours.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_tempCont, out ho_UnionContours,
                        10, 1, "attr_keep");
                    ho_Excluderegion.Dispose();
                    HOperatorSet.GenRegionContourXld(ho_UnionContours, out ho_Excluderegion,
                        "filled");

                    ho_regionInspect.Dispose();
                    HOperatorSet.Difference(ho_image, ho_Excluderegion, out ho_regionInspect);
                    hv_Status.Dispose();
                    hv_Status = 0;
                    ho_RTSlashLine.Dispose();
                    ho_RDSlashLine.Dispose();
                    ho_RTHorLine.Dispose();
                    ho_RDHorLine.Dispose();
                    ho_IntRTDVer.Dispose();
                    ho_OutRTDVer.Dispose();
                    ho_tempCont.Dispose();
                    ho_UnionContours.Dispose();
                    ho_Excluderegion.Dispose();

                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_cofRTIntRow.Dispose();
                    hv_cofRTIntCol.Dispose();
                    hv_cofRDIntRow.Dispose();
                    hv_cofRDIntCol.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_Status.Dispose();
                    hv_Status = -1;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_RTSlashLine.Dispose();
                ho_RDSlashLine.Dispose();
                ho_RTHorLine.Dispose();
                ho_RDHorLine.Dispose();
                ho_IntRTDVer.Dispose();
                ho_OutRTDVer.Dispose();
                ho_tempCont.Dispose();
                ho_UnionContours.Dispose();
                ho_Excluderegion.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_cofRTIntRow.Dispose();
                hv_cofRTIntCol.Dispose();
                hv_cofRDIntRow.Dispose();
                hv_cofRDIntCol.Dispose();
                hv_Exception.Dispose();

                
            }
        }

        public void GenRegRectLineXld(HObject ho_region, out HObject ho_lineSide, HTuple hv_side,
            HTuple hv_method)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_Contours, ho_Rectangle, ho_RectPolygon, ho_Polygon_0;
            HObject ho_Polygon_1, ho_Polygon_2, ho_Polygon_3, ho_SortedContours = null;

            // Local control variables 

            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_PointOrder = new HTuple();
            HTuple hv_Row3 = new HTuple(), hv_Col3 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_lineSide);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_RectPolygon);
            HOperatorSet.GenEmptyObj(out ho_Polygon_0);
            HOperatorSet.GenEmptyObj(out ho_Polygon_1);
            HOperatorSet.GenEmptyObj(out ho_Polygon_2);
            HOperatorSet.GenEmptyObj(out ho_Polygon_3);
            HOperatorSet.GenEmptyObj(out ho_SortedContours);
            try
            {
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_region, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions, "max_area",
                    70);
                ho_Contours.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SelectedRegions, out ho_Contours, "border");
                if ((int)(new HTuple(hv_method.TupleEqual("fitting"))) != 0)
                {
                    hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose(); hv_PointOrder.Dispose();
                    HOperatorSet.FitRectangle2ContourXld(ho_Contours, "regression", -1, 0, 0,
                        3, 2, out hv_Row, out hv_Column, out hv_Phi, out hv_Length1, out hv_Length2,
                        out hv_PointOrder);
                }
                else
                {
                    hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                    HOperatorSet.SmallestRectangle2Xld(ho_Contours, out hv_Row, out hv_Column,
                        out hv_Phi, out hv_Length1, out hv_Length2);
                }

                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle2ContourXld(out ho_Rectangle, hv_Row, hv_Column, hv_Phi,
                    hv_Length1, hv_Length2);
                hv_Row3.Dispose(); hv_Col3.Dispose();
                HOperatorSet.GetContourXld(ho_Rectangle, out hv_Row3, out hv_Col3);

                ho_RectPolygon.Dispose();
                HOperatorSet.GenEmptyObj(out ho_RectPolygon);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Polygon_0.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Polygon_0, hv_Row3.TupleSelectRange(
                        0, 1), hv_Col3.TupleSelectRange(0, 1));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Polygon_1.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Polygon_1, hv_Row3.TupleSelectRange(
                        1, 2), hv_Col3.TupleSelectRange(1, 2));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Polygon_2.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Polygon_2, hv_Row3.TupleSelectRange(
                        2, 3), hv_Col3.TupleSelectRange(2, 3));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Polygon_3.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Polygon_3, hv_Row3.TupleSelectRange(
                        3, 4), hv_Col3.TupleSelectRange(3, 4));
                }

                ho_RectPolygon.Dispose();
                HOperatorSet.ConcatObj(ho_Polygon_0, ho_Polygon_1, out ho_RectPolygon);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_RectPolygon, ho_Polygon_2, out ExpTmpOutVar_0);
                    ho_RectPolygon.Dispose();
                    ho_RectPolygon = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_RectPolygon, ho_Polygon_3, out ExpTmpOutVar_0);
                    ho_RectPolygon.Dispose();
                    ho_RectPolygon = ExpTmpOutVar_0;
                }

                if ((int)(new HTuple(hv_side.TupleEqual("top"))) != 0)
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_RectPolygon, out ho_SortedContours, "lower_left",
                        "true", "row");
                    ho_lineSide.Dispose();
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_lineSide, 1);
                }
                else if ((int)(new HTuple(hv_side.TupleEqual("right"))) != 0)
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_RectPolygon, out ho_SortedContours, "upper_left",
                        "false", "column");
                    ho_lineSide.Dispose();
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_lineSide, 1);
                }
                else if ((int)(new HTuple(hv_side.TupleEqual("bottom"))) != 0)
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_RectPolygon, out ho_SortedContours, "upper_left",
                        "false", "row");
                    ho_lineSide.Dispose();
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_lineSide, 1);
                }
                else
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_RectPolygon, out ho_SortedContours, "upper_right",
                        "true", "column");
                    ho_lineSide.Dispose();
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_lineSide, 1);
                }
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Contours.Dispose();
                ho_Rectangle.Dispose();
                ho_RectPolygon.Dispose();
                ho_Polygon_0.Dispose();
                ho_Polygon_1.Dispose();
                ho_Polygon_2.Dispose();
                ho_Polygon_3.Dispose();
                ho_SortedContours.Dispose();

                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_PointOrder.Dispose();
                hv_Row3.Dispose();
                hv_Col3.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_Contours.Dispose();
                ho_Rectangle.Dispose();
                ho_RectPolygon.Dispose();
                ho_Polygon_0.Dispose();
                ho_Polygon_1.Dispose();
                ho_Polygon_2.Dispose();
                ho_Polygon_3.Dispose();
                ho_SortedContours.Dispose();

                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_PointOrder.Dispose();
                hv_Row3.Dispose();
                hv_Col3.Dispose();

                
            }
        }

        public void GetCornerOfPanel(HObject ho_Image, out HObject ho_PanelBoundary, out HTuple hv_Row,
            out HTuple hv_Col, out HTuple hv_Status)
        {



            // Local iconic variables 

            HObject ho_Region, ho_RegionFillUp, ho_RegionOpening;
            HObject ho_ConnectedRegions, ho_RegionOpening1, ho_RegionSensor;
            HObject ho_rec1, ho_Cross;

            // Local control variables 

            HTuple hv_AbsoluteHisto = new HTuple(), hv_RelativeHisto = new HTuple();
            HTuple hv_MinThresh = new HTuple(), hv_MaxThresh = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_Length1 = new HTuple(), hv_Length2 = new HTuple();
            HTuple hv_P1 = new HTuple(), hv_P2 = new HTuple(), hv_P3 = new HTuple();
            HTuple hv_P4 = new HTuple(), hv_Row11 = new HTuple(), hv_Column11 = new HTuple();
            HTuple hv_Row21 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_PanelBoundary);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_RegionSensor);
            HOperatorSet.GenEmptyObj(out ho_rec1);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            hv_Row = new HTuple();
            hv_Col = new HTuple();
            hv_Status = new HTuple();
            try
            {
                hv_Status.Dispose();
                hv_Status = 0;
                hv_AbsoluteHisto.Dispose(); hv_RelativeHisto.Dispose();
                HOperatorSet.GrayHisto(ho_Image, ho_Image, out hv_AbsoluteHisto, out hv_RelativeHisto);
                hv_MinThresh.Dispose(); hv_MaxThresh.Dispose();
                HOperatorSet.HistoToThresh(hv_AbsoluteHisto, 30, out hv_MinThresh, out hv_MaxThresh);
                if ((int)(new HTuple((new HTuple(hv_MinThresh.TupleLength())).TupleLess(2))) != 0)
                {
                    hv_Status.Dispose();
                    hv_Status = -1;
                    ho_Region.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_RegionOpening1.Dispose();
                    ho_RegionSensor.Dispose();
                    ho_rec1.Dispose();
                    ho_Cross.Dispose();

                    hv_AbsoluteHisto.Dispose();
                    hv_RelativeHisto.Dispose();
                    hv_MinThresh.Dispose();
                    hv_MaxThresh.Dispose();
                    hv_Row1.Dispose();
                    hv_Column2.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_P1.Dispose();
                    hv_P2.Dispose();
                    hv_P3.Dispose();
                    hv_P4.Dispose();
                    hv_Row11.Dispose();
                    hv_Column11.Dispose();
                    hv_Row21.Dispose();

                    return;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Region.Dispose();
                    HOperatorSet.Threshold(ho_Image, out ho_Region, hv_MaxThresh.TupleSelect((new HTuple(hv_MaxThresh.TupleLength()
                        )) - 2), hv_MaxThresh.TupleSelect((new HTuple(hv_MaxThresh.TupleLength())) - 1));
                }

                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
                //把面積<洞的補起來

                //fill_up_shape (Region, RegionTmp, 'convexity', 0, 0.98)
                //fill_up_shape (RegionTmp, RegionFillUp, 'area', 0, 100000)

                //消除上下兩條線
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening, 200,
                    1);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_PanelBoundary.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_PanelBoundary, "max_area",
                    70);
                //找到Panel長邊的長，做opening濾掉cof邊
                //smallest_rectangle1 (RegionMax, Row1, Column1, Row2, Column2)
                //opening_rectangle1 (RegionMax, PanelBoundary, 1, (Row2-Row1)*0.9)
                //shape_trans (RegionMax, PanelBoundary, 'convex')

                //找到Panel長邊的長，做opening濾掉cof邊剩Sensor區
                hv_Row1.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                HOperatorSet.SmallestRectangle2(ho_PanelBoundary, out hv_Row1, out hv_Column,
                    out hv_Phi, out hv_Length1, out hv_Length2);


                //濾掉 COF 薄膜取得 Panel 矩形
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening1, 200, 1);
                ho_RegionSensor.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionOpening1, out ho_RegionSensor, 1, 1300);
                //opening_rectangle1 (PanelBoundary, RegionSensor, 1, Length1*2*0.95)
                //Fit Sensor區成四邊形，找到四個角點
                hv_P1.Dispose(); hv_P2.Dispose(); hv_P3.Dispose(); hv_P4.Dispose();
                RE1P(ho_RegionSensor, out hv_P1, out hv_P2, out hv_P3, out hv_P4);

                //smallest_rectangle2 (RegionSensor, Row2, Column1, Phi1, Length11, Length21)
                //gen_rectangle2 (rec2, Row2, Column1, Phi1, Length11, Length21)

                hv_Row11.Dispose(); hv_Column11.Dispose(); hv_Row21.Dispose(); hv_Column2.Dispose();
                HOperatorSet.SmallestRectangle1(ho_RegionSensor, out hv_Row11, out hv_Column11,
                    out hv_Row21, out hv_Column2);
                ho_rec1.Dispose();
                HOperatorSet.GenRectangle1(out ho_rec1, hv_Row11, hv_Column11, hv_Row21, hv_Column2);


                //* RE2P (RegionSensor, P1, P2, P3, P4)
                hv_Row.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Row = new HTuple();
                    hv_Row = hv_Row.TupleConcat(hv_P1.TupleSelect(
                        0));
                    hv_Row = hv_Row.TupleConcat(hv_P2.TupleSelect(0));
                    hv_Row = hv_Row.TupleConcat(hv_P3.TupleSelect(
                        0));
                    hv_Row = hv_Row.TupleConcat(hv_P4.TupleSelect(0));
                }
                hv_Col.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Col = new HTuple();
                    hv_Col = hv_Col.TupleConcat(hv_P1.TupleSelect(
                        1));
                    hv_Col = hv_Col.TupleConcat(hv_P2.TupleSelect(1));
                    hv_Col = hv_Col.TupleConcat(hv_P3.TupleSelect(
                        1));
                    hv_Col = hv_Col.TupleConcat(hv_P4.TupleSelect(1));
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Row, hv_Col, 40, (new HTuple(45)).TupleRad()
                        );
                }
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionSensor.Dispose();
                ho_rec1.Dispose();
                ho_Cross.Dispose();

                hv_AbsoluteHisto.Dispose();
                hv_RelativeHisto.Dispose();
                hv_MinThresh.Dispose();
                hv_MaxThresh.Dispose();
                hv_Row1.Dispose();
                hv_Column2.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_P1.Dispose();
                hv_P2.Dispose();
                hv_P3.Dispose();
                hv_P4.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionSensor.Dispose();
                ho_rec1.Dispose();
                ho_Cross.Dispose();

                hv_AbsoluteHisto.Dispose();
                hv_RelativeHisto.Dispose();
                hv_MinThresh.Dispose();
                hv_MaxThresh.Dispose();
                hv_Row1.Dispose();
                hv_Column2.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_P1.Dispose();
                hv_P2.Dispose();
                hv_P3.Dispose();
                hv_P4.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row21.Dispose();

                
            }
        }

        public void GetPanelCofIntPoint(HObject ho_image, HTuple hv_corP, HTuple hv_roiL1,
            HTuple hv_roiL2, HTuple hv_minThr, HTuple hv_maxThr, HTuple hv_cofPos, out HTuple hv_cofIntRow,
            out HTuple hv_cofIntCol)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_cofROI, ho_ImageReduced, ho_Region;
            HObject ho_RegionOpening, ho_ConnectedRegions, ho_SelectedRegions;
            HObject ho_RegionUnion, ho_RegionTrans, ho_Contours, ho_Rectangle;
            HObject ho_candidateLines, ho_polygon1, ho_polygon2, ho_polygon3;
            HObject ho_polygon4, ho_candidateLinesSorted, ho_cofPanelIntLine;
            HObject ho_cofPanelIntLine2 = null, ho_Contour;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_PointOrder = new HTuple();
            HTuple hv_Row3 = new HTuple(), hv_Col3 = new HTuple();
            HTuple hv_Row4 = new HTuple(), hv_Col4 = new HTuple();
            HTuple hv_Indices1 = new HTuple(), hv_Row5 = new HTuple();
            HTuple hv_Col5 = new HTuple(), hv_MetrologyHandle = new HTuple();
            HTuple hv_Index = new HTuple(), hv_LineParm = new HTuple();
            HTuple hv_LineRows = new HTuple(), hv_LineCols = new HTuple();
            HTuple hv_Indices = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_cofROI);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_candidateLines);
            HOperatorSet.GenEmptyObj(out ho_polygon1);
            HOperatorSet.GenEmptyObj(out ho_polygon2);
            HOperatorSet.GenEmptyObj(out ho_polygon3);
            HOperatorSet.GenEmptyObj(out ho_polygon4);
            HOperatorSet.GenEmptyObj(out ho_candidateLinesSorted);
            HOperatorSet.GenEmptyObj(out ho_cofPanelIntLine);
            HOperatorSet.GenEmptyObj(out ho_cofPanelIntLine2);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            hv_cofIntRow = new HTuple();
            hv_cofIntCol = new HTuple();
            try
            {
                //找出 COF 和 Panel 的交接點
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_image, out hv_Width, out hv_Height);
                //* 計算 ROI
                //smallest_rectangle1 (cornerRegion, Row1, Column1, Row2, Column2)
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_cofROI.Dispose();
                    HOperatorSet.GenRectangle1(out ho_cofROI, (hv_corP.TupleSelect(0)) - hv_roiL1,
                        (hv_corP.TupleSelect(1)) - hv_roiL2, (hv_corP.TupleSelect(0)) + hv_roiL1, (hv_corP.TupleSelect(
                        1)) + hv_roiL2);
                }
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_image, ho_cofROI, out ho_ImageReduced);
                //* 切割出 panel 的 Region
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, hv_minThr, hv_maxThr);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 7, 7);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                //select_shape_std (ConnectedRegions, panelRegion, 'max_area', 70)
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area",
                    "and", 500, 9e9);
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                //* 以 panel region 的右邊線做為 COF 的交接線
                ho_RegionTrans.Dispose();
                HOperatorSet.ShapeTrans(ho_RegionUnion, out ho_RegionTrans, "rectangle2");
                ho_Contours.Dispose();
                HOperatorSet.GenContourRegionXld(ho_RegionTrans, out ho_Contours, "border");
                hv_Row2.Dispose(); hv_Column2.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose(); hv_PointOrder.Dispose();
                HOperatorSet.FitRectangle2ContourXld(ho_Contours, "regression", -1, 0, 0, 3,
                    2, out hv_Row2, out hv_Column2, out hv_Phi, out hv_Length1, out hv_Length2,
                    out hv_PointOrder);
                ho_Rectangle.Dispose();
                HOperatorSet.GenRectangle2ContourXld(out ho_Rectangle, hv_Row2, hv_Column2,
                    hv_Phi, hv_Length1, hv_Length2);
                hv_Row3.Dispose(); hv_Col3.Dispose();
                HOperatorSet.GetContourXld(ho_Rectangle, out hv_Row3, out hv_Col3);

                //* * 選出右側邊線
                ho_candidateLines.Dispose();
                HOperatorSet.GenEmptyObj(out ho_candidateLines);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_polygon1.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_polygon1, hv_Row3.TupleSelectRange(
                        0, 1), hv_Col3.TupleSelectRange(0, 1));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_polygon2.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_polygon2, hv_Row3.TupleSelectRange(
                        1, 2), hv_Col3.TupleSelectRange(1, 2));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_polygon3.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_polygon3, hv_Row3.TupleSelectRange(
                        2, 3), hv_Col3.TupleSelectRange(2, 3));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_polygon4.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_polygon4, hv_Row3.TupleSelectRange(
                        3, 4), hv_Col3.TupleSelectRange(3, 4));
                }

                ho_candidateLines.Dispose();
                HOperatorSet.ConcatObj(ho_polygon1, ho_polygon2, out ho_candidateLines);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_candidateLines, ho_polygon3, out ExpTmpOutVar_0);
                    ho_candidateLines.Dispose();
                    ho_candidateLines = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_candidateLines, ho_polygon4, out ExpTmpOutVar_0);
                    ho_candidateLines.Dispose();
                    ho_candidateLines = ExpTmpOutVar_0;
                }
                ho_candidateLinesSorted.Dispose();
                HOperatorSet.SortContoursXld(ho_candidateLines, out ho_candidateLinesSorted,
                    "upper_left", "false", "column");
                ho_cofPanelIntLine.Dispose();
                HOperatorSet.SelectObj(ho_candidateLinesSorted, out ho_cofPanelIntLine, 1);

                //* 精準定位右側邊線
                hv_Row4.Dispose(); hv_Col4.Dispose();
                HOperatorSet.GetContourXld(ho_cofPanelIntLine, out hv_Row4, out hv_Col4);
                //* 將側邊線 crop 變短（因為後段的強健性不足）
                if ((int)(new HTuple(hv_cofPos.TupleEqual("top"))) != 0)
                {
                    hv_Indices1.Dispose();
                    HOperatorSet.TupleSortIndex(hv_Row4, out hv_Indices1);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_cofPanelIntLine2.Dispose();
                        HOperatorSet.CropContoursXld(ho_candidateLinesSorted, out ho_cofPanelIntLine2,
                            (hv_Row4.TupleSelect(hv_Indices1.TupleSelect(0))) + 1, (hv_Col4.TupleSelect(
                            hv_Indices1.TupleSelect(0))) - 10, (hv_Row4.TupleSelect(hv_Indices1.TupleSelect(
                            0))) + 35, (hv_Col4.TupleSelect(hv_Indices1.TupleSelect(0))) + 10, "false");
                    }
                }
                else
                {
                    hv_Indices1.Dispose();
                    HOperatorSet.TupleSortIndex(hv_Row4, out hv_Indices1);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_cofPanelIntLine2.Dispose();
                        HOperatorSet.CropContoursXld(ho_candidateLinesSorted, out ho_cofPanelIntLine2,
                            (hv_Row4.TupleSelect(hv_Indices1.TupleSelect(1))) - 1, (hv_Col4.TupleSelect(
                            hv_Indices1.TupleSelect(1))) - 10, (hv_Row4.TupleSelect(hv_Indices1.TupleSelect(
                            1))) - 35, (hv_Col4.TupleSelect(hv_Indices1.TupleSelect(1))) + 10, "false");
                    }
                }
                hv_Row5.Dispose(); hv_Col5.Dispose();
                HOperatorSet.GetContourXld(ho_cofPanelIntLine2, out hv_Row5, out hv_Col5);

                hv_MetrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Index.Dispose();
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_Row5.TupleSelect(
                        0), hv_Col5.TupleSelect(0), hv_Row5.TupleSelect(1), hv_Col5.TupleSelect(
                        1), 20, 5, 1, 30, new HTuple(), new HTuple(), out hv_Index);
                }
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                    1);
                HOperatorSet.ApplyMetrologyModel(ho_image, hv_MetrologyHandle);
                hv_LineParm.Dispose();
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all",
                    "result_type", (((new HTuple("row_begin")).TupleConcat("row_end")).TupleConcat(
                    "column_begin")).TupleConcat("column_end"), out hv_LineParm);
                ho_Contour.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contour, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                hv_LineRows.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LineRows = new HTuple();
                    hv_LineRows = hv_LineRows.TupleConcat(hv_Row5.TupleSelect(
                        0));
                    hv_LineRows = hv_LineRows.TupleConcat(hv_Row5.TupleSelect(1));
                }
                hv_LineCols.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LineCols = new HTuple();
                    hv_LineCols = hv_LineCols.TupleConcat(hv_LineParm.TupleSelect(
                        2));
                    hv_LineCols = hv_LineCols.TupleConcat(hv_LineParm.TupleSelect(
                        3));
                }

                hv_Indices.Dispose();
                HOperatorSet.TupleSortIndex(hv_LineRows, out hv_Indices);
                if ((int)(new HTuple(hv_cofPos.TupleEqual("top"))) != 0)
                {
                    hv_cofIntRow.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_cofIntRow = hv_LineRows.TupleSelect(
                            hv_Indices.TupleSelect(0));
                    }
                    hv_cofIntCol.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_cofIntCol = hv_LineCols.TupleSelect(
                            hv_Indices.TupleSelect(0));
                    }
                }
                else
                {
                    hv_cofIntRow.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_cofIntRow = hv_LineRows.TupleSelect(
                            hv_Indices.TupleSelect((new HTuple(hv_Indices.TupleLength())) - 1));
                    }
                    hv_cofIntCol.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_cofIntCol = hv_LineCols.TupleSelect(
                            hv_Indices.TupleSelect((new HTuple(hv_Indices.TupleLength())) - 1));
                    }
                }

                ho_cofROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionTrans.Dispose();
                ho_Contours.Dispose();
                ho_Rectangle.Dispose();
                ho_candidateLines.Dispose();
                ho_polygon1.Dispose();
                ho_polygon2.Dispose();
                ho_polygon3.Dispose();
                ho_polygon4.Dispose();
                ho_candidateLinesSorted.Dispose();
                ho_cofPanelIntLine.Dispose();
                ho_cofPanelIntLine2.Dispose();
                ho_Contour.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_PointOrder.Dispose();
                hv_Row3.Dispose();
                hv_Col3.Dispose();
                hv_Row4.Dispose();
                hv_Col4.Dispose();
                hv_Indices1.Dispose();
                hv_Row5.Dispose();
                hv_Col5.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_LineParm.Dispose();
                hv_LineRows.Dispose();
                hv_LineCols.Dispose();
                hv_Indices.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_cofROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionTrans.Dispose();
                ho_Contours.Dispose();
                ho_Rectangle.Dispose();
                ho_candidateLines.Dispose();
                ho_polygon1.Dispose();
                ho_polygon2.Dispose();
                ho_polygon3.Dispose();
                ho_polygon4.Dispose();
                ho_candidateLinesSorted.Dispose();
                ho_cofPanelIntLine.Dispose();
                ho_cofPanelIntLine2.Dispose();
                ho_Contour.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_PointOrder.Dispose();
                hv_Row3.Dispose();
                hv_Col3.Dispose();
                hv_Row4.Dispose();
                hv_Col4.Dispose();
                hv_Indices1.Dispose();
                hv_Row5.Dispose();
                hv_Col5.Dispose();
                hv_MetrologyHandle.Dispose();
                hv_Index.Dispose();
                hv_LineParm.Dispose();
                hv_LineRows.Dispose();
                hv_LineCols.Dispose();
                hv_Indices.Dispose();

                
            }
        }

        public void RE1P(HObject ho_Rectangle, out HTuple hv_P1, out HTuple hv_P2, out HTuple hv_P3,
            out HTuple hv_P4)
        {



            // Local iconic variables 

            HObject ho_SideR, ho_SideL;

            // Local control variables 

            HTuple hv_Row = new HTuple(), hv_Col = new HTuple();
            HTuple hv_Indices = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_SideR);
            HOperatorSet.GenEmptyObj(out ho_SideL);
            hv_P1 = new HTuple();
            hv_P2 = new HTuple();
            hv_P3 = new HTuple();
            hv_P4 = new HTuple();
            try
            {
                ho_SideR.Dispose();
                GenRegRectLineXld(ho_Rectangle, out ho_SideR, "right", "smallest_rec2");
                hv_Row.Dispose(); hv_Col.Dispose();
                HOperatorSet.GetContourXld(ho_SideR, out hv_Row, out hv_Col);
                hv_Indices.Dispose();
                HOperatorSet.TupleSortIndex(hv_Row, out hv_Indices);
                hv_P1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P1 = new HTuple();
                    hv_P1 = hv_P1.TupleConcat(hv_Row.TupleSelect(
                        hv_Indices.TupleSelect(0)));
                    hv_P1 = hv_P1.TupleConcat(hv_Col.TupleSelect(
                        hv_Indices.TupleSelect(0)));
                }
                hv_P4.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P4 = new HTuple();
                    hv_P4 = hv_P4.TupleConcat(hv_Row.TupleSelect(
                        hv_Indices.TupleSelect((new HTuple(hv_Indices.TupleLength())) - 1)));
                    hv_P4 = hv_P4.TupleConcat(hv_Col.TupleSelect(
                        hv_Indices.TupleSelect((new HTuple(hv_Indices.TupleLength())) - 1)));
                }

                ho_SideL.Dispose();
                GenRegRectLineXld(ho_Rectangle, out ho_SideL, "left", "smallest_rec2");
                hv_Row.Dispose(); hv_Col.Dispose();
                HOperatorSet.GetContourXld(ho_SideL, out hv_Row, out hv_Col);
                hv_Indices.Dispose();
                HOperatorSet.TupleSortIndex(hv_Row, out hv_Indices);
                hv_P2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P2 = new HTuple();
                    hv_P2 = hv_P2.TupleConcat(hv_Row.TupleSelect(
                        hv_Indices.TupleSelect(0)));
                    hv_P2 = hv_P2.TupleConcat(hv_Col.TupleSelect(
                        hv_Indices.TupleSelect(0)));
                }
                hv_P3.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_P3 = new HTuple();
                    hv_P3 = hv_P3.TupleConcat(hv_Row.TupleSelect(
                        hv_Indices.TupleSelect((new HTuple(hv_Indices.TupleLength())) - 1)));
                    hv_P3 = hv_P3.TupleConcat(hv_Col.TupleSelect(
                        hv_Indices.TupleSelect((new HTuple(hv_Indices.TupleLength())) - 1)));
                }


                //smallest_rectangle1 (Rectangle, Row1, Column1, Row2, Column2)
                //gen_rectangle1 (Rectangle1, Row1, Column1, Row2, Column2)
                //area_center (Rectangle, Area, Row, Column)
                //P1 := [Row1,Column2]
                //P2 := [Row1,Column1]
                //P3 := [Row2,Column1]
                //P4 := [Row2,Column2]

                ho_SideR.Dispose();
                ho_SideL.Dispose();

                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_Indices.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_SideR.Dispose();
                ho_SideL.Dispose();

                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_Indices.Dispose();

                
            }
        }

    }
}
