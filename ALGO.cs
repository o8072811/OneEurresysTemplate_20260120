using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
namespace OneEuresysTemplate
{
    public class ALGO
    {
        static ALGO _instance;
        public static ALGO Instance
        {
            get { return _instance ?? (new ALGO()); }
        }

        // Procedures 
        // Chapter: Develop
        // Short Description: Switch dev_update_pc, dev_update_var and dev_update_window to 'off'. 
        public void dev_update_off()
        {

            // Initialize local and output iconic variables 
            //This procedure sets different update settings to 'off'.
            //This is useful to get the best performance and reduce overhead.
            //
            // dev_update_pc(...); only in hdevelop
            // dev_update_var(...); only in hdevelop
            // dev_update_window(...); only in hdevelop


            return;
        }

        // Chapter: File / Misc
        // Short Description: Parse a filename into directory, base filename, and extension 
        public void parse_filename(HTuple hv_FileName, out HTuple hv_BaseName, out HTuple hv_Extension,
            out HTuple hv_Directory)
        {



            // Local control variables 

            HTuple hv_DirectoryTmp = new HTuple(), hv_Substring = new HTuple();
            // Initialize local and output iconic variables 
            hv_BaseName = new HTuple();
            hv_Extension = new HTuple();
            hv_Directory = new HTuple();
            try
            {
                //This procedure gets a filename (with full path) as input
                //and returns the directory path, the base filename and the extension
                //in three different strings.
                //
                //In the output path the path separators will be replaced
                //by '/' in all cases.
                //
                //The procedure shows the possibilities of regular expressions in HALCON.
                //
                //Input parameters:
                //FileName: The input filename
                //
                //Output parameters:
                //BaseName: The filename without directory description and file extension
                //Extension: The file extension
                //Directory: The directory path
                //
                //Example:
                //basename('C:/images/part_01.png',...) returns
                //BaseName = 'part_01'
                //Extension = 'png'
                //Directory = 'C:\\images\\' (on Windows systems)
                //
                //Explanation of the regular expressions:
                //
                //'([^\\\\/]*?)(?:\\.[^.]*)?$':
                //To start at the end, the '$' matches the end of the string,
                //so it is best to read the expression from right to left.
                //The part in brackets (?:\\.[^.}*) denotes a non-capturing group.
                //That means, that this part is matched, but not captured
                //in contrast to the first bracketed group ([^\\\\/], see below.)
                //\\.[^.]* matches a dot '.' followed by as many non-dots as possible.
                //So (?:\\.[^.]*)? matches the file extension, if any.
                //The '?' at the end assures, that even if no extension exists,
                //a correct match is returned.
                //The first part in brackets ([^\\\\/]*?) is a capture group,
                //which means, that if a match is found, only the part in
                //brackets is returned as a result.
                //Because both HDevelop strings and regular expressions need a '\\'
                //to describe a backslash, inside regular expressions within HDevelop
                //a backslash has to be written as '\\\\'.
                //[^\\\\/] matches any character but a slash or backslash ('\\' in HDevelop)
                //[^\\\\/]*? matches a string od 0..n characters (except '/' or '\\')
                //where the '?' after the '*' switches the greediness off,
                //that means, that the shortest possible match is returned.
                //This option is necessary to cut off the extension
                //but only if (?:\\.[^.]*)? is able to match one.
                //To summarize, the regular expression matches that part of
                //the input string, that follows after the last '/' or '\\' and
                //cuts off the extension (if any) after the last '.'.
                //
                //'\\.([^.]*)$':
                //This matches everything after the last '.' of the input string.
                //Because ([^.]) is a capturing group,
                //only the part after the dot is returned.
                //
                //'.*[\\\\/]':
                //This matches the longest substring with a '/' or a '\\' at the end.
                //
                hv_DirectoryTmp.Dispose();
                HOperatorSet.TupleRegexpMatch(hv_FileName, ".*[\\\\/]", out hv_DirectoryTmp);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Substring.Dispose();
                    HOperatorSet.TupleSubstr(hv_FileName, hv_DirectoryTmp.TupleStrlen(), (hv_FileName.TupleStrlen()
                        ) - 1, out hv_Substring);
                }
                hv_BaseName.Dispose();
                HOperatorSet.TupleRegexpMatch(hv_Substring, "([^\\\\/]*?)(?:\\.[^.]*)?$", out hv_BaseName);
                hv_Extension.Dispose();
                HOperatorSet.TupleRegexpMatch(hv_Substring, "\\.([^.]*)$", out hv_Extension);
                //
                //
                //Finally all found backslashes ('\\') are converted
                //to a slash to get consistent paths
                hv_Directory.Dispose();
                HOperatorSet.TupleRegexpReplace(hv_DirectoryTmp, (new HTuple("\\\\")).TupleConcat(
                    "replace_all"), "/", out hv_Directory);

                hv_DirectoryTmp.Dispose();
                hv_Substring.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_DirectoryTmp.Dispose();
                hv_Substring.Dispose();

                
            }
        }

        // Local procedures 
        public void ALGO_REAL_CHIPPING_REGION_1(HObject ho_Image, HObject ho_CHIPPING_Region,
            out HObject ho_REAL_CHIPPING_REGION, HTuple hv_EdgeDir, HTuple hv_Params_Dict,
            HTuple hv_PANEL_LINEs_ALL_Dict)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_EDGES_123_ROI, ho__EDGE_ROI = null;
            HObject ho_EDGE_12_ROI, ho_EDGE_23_ROI, ho_EDGE_34_ROI;
            HObject ho_EDGE_ROI_TEMP_ALL, ho_EDGE_ROI_ALL, ho_EDGES_123;
            HObject ho__EDGE = null, ho_EDGE1, ho_EDGE2, ho_EDGE3, ho_DIR_CHIPPING;
            HObject ho_DIR_CHIPPING_Conn, ho_DIR_CHIPPING_CONVEX, ho_OBJ = null;
            HObject ho_OBJ_Convex = null, ho_DIR_CHIPPING_CONVEX_Union;
            HObject ho_RegionClosing1 = null, ho_ImageReduced = null, ho_Region = null;
            HObject ho_RegionFillUp = null, ho_RegionOpening1 = null, ho_ConnectedRegions1;
            HObject ho_CHIPPING_REGION_1, ho_OBJ_C1 = null, ho_EDGE_23_OBJ = null;
            HObject ho_CHIPPING_C1 = null, ho_CHIPPING_REGION_2, ho_ConnectedRegions2;
            HObject ho_RegionDilation = null, ho_RegionUnion, ho_ImageReduced2;
            HObject ho_Region1, ho_RegionOpening2, ho_ConnectedRegions3;
            HObject ho_CHIPPING_REGION_3;

            // Local control variables 

            HTuple hv_Index = new HTuple(), hv__edge_key = new HTuple();
            HTuple hv_RowE12 = new HTuple(), hv_ColumnE12 = new HTuple();
            HTuple hv_RadiusE12 = new HTuple(), hv_EDGE_12_thickness = new HTuple();
            HTuple hv_Number = new HTuple(), hv_RowE2 = new HTuple();
            HTuple hv_ColE2 = new HTuple(), hv_RowE3 = new HTuple();
            HTuple hv_ColE3 = new HTuple(), hv_EDGE_23_thickness = new HTuple();
            HTuple hv__Chipping_Condition1 = new HTuple(), hv_IS_CHIPPING = new HTuple();
            HTuple hv_Contrast = new HTuple(), hv_C1_Area = new HTuple();
            HTuple hv_C1_Row = new HTuple(), hv_C1_Column = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_REAL_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_EDGES_123_ROI);
            HOperatorSet.GenEmptyObj(out ho__EDGE_ROI);
            HOperatorSet.GenEmptyObj(out ho_EDGE_12_ROI);
            HOperatorSet.GenEmptyObj(out ho_EDGE_23_ROI);
            HOperatorSet.GenEmptyObj(out ho_EDGE_34_ROI);
            HOperatorSet.GenEmptyObj(out ho_EDGE_ROI_TEMP_ALL);
            HOperatorSet.GenEmptyObj(out ho_EDGE_ROI_ALL);
            HOperatorSet.GenEmptyObj(out ho_EDGES_123);
            HOperatorSet.GenEmptyObj(out ho__EDGE);
            HOperatorSet.GenEmptyObj(out ho_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_DIR_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_DIR_CHIPPING_Conn);
            HOperatorSet.GenEmptyObj(out ho_DIR_CHIPPING_CONVEX);
            HOperatorSet.GenEmptyObj(out ho_OBJ);
            HOperatorSet.GenEmptyObj(out ho_OBJ_Convex);
            HOperatorSet.GenEmptyObj(out ho_DIR_CHIPPING_CONVEX_Union);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION_1);
            HOperatorSet.GenEmptyObj(out ho_OBJ_C1);
            HOperatorSet.GenEmptyObj(out ho_EDGE_23_OBJ);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C1);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION_2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening2);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION_3);
            try
            {
                ho_EDGES_123_ROI.Dispose();
                HOperatorSet.GenEmptyObj(out ho_EDGES_123_ROI);
                //gen_empty_obj (EDGES_12345_ROI)

                //* for Index := 1 to 4 by 1
                for (hv_Index = 1; (int)hv_Index <= 3; hv_Index = (int)hv_Index + 1)
                {
                    hv__edge_key.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv__edge_key = (((((hv_EdgeDir + "_") + "edge") + hv_Index) + (hv_Index + 1)) + "_") + "roi";
                    }
                    ho__EDGE_ROI.Dispose();
                    HOperatorSet.GetDictObject(out ho__EDGE_ROI, hv_Params_Dict, hv__edge_key);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_EDGES_123_ROI, ho__EDGE_ROI, out ExpTmpOutVar_0
                            );
                        ho_EDGES_123_ROI.Dispose();
                        ho_EDGES_123_ROI = ExpTmpOutVar_0;
                    }
                    //concat_obj (EDGES_12345_ROI, _EDGE_ROI, EDGES_12345_ROI)
                }

                //建立 PANEL 指定 優化邊緣 的 ROI
                ho_EDGE_12_ROI.Dispose();
                HOperatorSet.SelectObj(ho_EDGES_123_ROI, out ho_EDGE_12_ROI, 1);
                ho_EDGE_23_ROI.Dispose();
                HOperatorSet.SelectObj(ho_EDGES_123_ROI, out ho_EDGE_23_ROI, 2);
                ho_EDGE_34_ROI.Dispose();
                HOperatorSet.SelectObj(ho_EDGES_123_ROI, out ho_EDGE_34_ROI, 3);
                //select_obj (EDGES_123_ROI, EDGE_45_ROI, 4)

                ho_EDGE_ROI_TEMP_ALL.Dispose();
                HOperatorSet.ConcatObj(ho_EDGE_12_ROI, ho_EDGE_23_ROI, out ho_EDGE_ROI_TEMP_ALL
                    );
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_EDGE_ROI_TEMP_ALL, ho_EDGE_34_ROI, out ExpTmpOutVar_0
                        );
                    ho_EDGE_ROI_TEMP_ALL.Dispose();
                    ho_EDGE_ROI_TEMP_ALL = ExpTmpOutVar_0;
                }
                //concat_obj (UP_EDGE_1234_ROI, EDGE_45_ROI, EDGE_ROI_TEMP_ALL)
                ho_EDGE_ROI_ALL.Dispose();
                HOperatorSet.Union1(ho_EDGE_ROI_TEMP_ALL, out ho_EDGE_ROI_ALL);

                //取得邊緣線(看來在計算 roi 寬度還是取中位數做開運算比較不過渡濾除)
                ho_EDGES_123.Dispose();
                HOperatorSet.GenEmptyObj(out ho_EDGES_123);
                //gen_empty_obj (EDGES_12345)
                for (hv_Index = 1; (int)hv_Index <= 3; hv_Index = (int)hv_Index + 1)
                {
                    hv__edge_key.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv__edge_key = ((hv_EdgeDir + "_") + "edge") + hv_Index;
                    }
                    ho__EDGE.Dispose();
                    HOperatorSet.GetDictObject(out ho__EDGE, hv_PANEL_LINEs_ALL_Dict, hv__edge_key);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_EDGES_123, ho__EDGE, out ExpTmpOutVar_0);
                        ho_EDGES_123.Dispose();
                        ho_EDGES_123 = ExpTmpOutVar_0;
                    }
                }
                ho_EDGE1.Dispose();
                HOperatorSet.SelectObj(ho_EDGES_123, out ho_EDGE1, 1);
                ho_EDGE2.Dispose();
                HOperatorSet.SelectObj(ho_EDGES_123, out ho_EDGE2, 2);
                ho_EDGE3.Dispose();
                HOperatorSet.SelectObj(ho_EDGES_123, out ho_EDGE3, 3);
                //select_obj (EDGES_123, EDGE4, 4)
                //select_obj (EDGES_123, EDGE5, 5)

                //取得 指定方向 的 缺口 region
                ho_DIR_CHIPPING.Dispose();
                HOperatorSet.Intersection(ho_CHIPPING_Region, ho_EDGE_ROI_ALL, out ho_DIR_CHIPPING
                    );
                //計算亮邊緣的厚度（以 edge12參考）
                hv_RowE12.Dispose(); hv_ColumnE12.Dispose(); hv_RadiusE12.Dispose();
                HOperatorSet.InnerCircle(ho_EDGE_12_ROI, out hv_RowE12, out hv_ColumnE12, out hv_RadiusE12);
                hv_EDGE_12_thickness.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EDGE_12_thickness = hv_RadiusE12 * 2.0;
                }
                //閉合 缺口 在 指定方向 的 region 連結 (避免和亮邊緣雜訊連結)
                ho_DIR_CHIPPING_Conn.Dispose();
                HOperatorSet.Connection(ho_DIR_CHIPPING, out ho_DIR_CHIPPING_Conn);
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_DIR_CHIPPING_Conn, out hv_Number);
                ho_DIR_CHIPPING_CONVEX.Dispose();
                HOperatorSet.GenEmptyObj(out ho_DIR_CHIPPING_CONVEX);
                HTuple end_val45 = hv_Number;
                HTuple step_val45 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val45, step_val45); hv_Index = hv_Index.TupleAdd(step_val45))
                {
                    ho_OBJ.Dispose();
                    HOperatorSet.SelectObj(ho_DIR_CHIPPING_Conn, out ho_OBJ, hv_Index);
                    ho_OBJ_Convex.Dispose();
                    HOperatorSet.ShapeTrans(ho_OBJ, out ho_OBJ_Convex, "convex");
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_DIR_CHIPPING_CONVEX, ho_OBJ_Convex, out ExpTmpOutVar_0
                            );
                        ho_DIR_CHIPPING_CONVEX.Dispose();
                        ho_DIR_CHIPPING_CONVEX = ExpTmpOutVar_0;
                    }
                }
                ho_DIR_CHIPPING_CONVEX_Union.Dispose();
                HOperatorSet.Union1(ho_DIR_CHIPPING_CONVEX, out ho_DIR_CHIPPING_CONVEX_Union
                    );

                if ((int)((new HTuple(hv_EdgeDir.TupleEqual("up"))).TupleOr(new HTuple(hv_EdgeDir.TupleEqual(
                    "bottom")))) != 0)
                {
                    //（假設缺口的寬度<75）(有的 缺口 會被 分離成在 亮邊的 上下小區塊，用 亮邊 的厚度連結看看，不夠再加)
                    ho_RegionClosing1.Dispose();
                    HOperatorSet.ClosingRectangle1(ho_DIR_CHIPPING_CONVEX_Union, out ho_RegionClosing1,
                        75, hv_EDGE_12_thickness);
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_RegionClosing1, out ho_ImageReduced
                        );
                    ho_Region.Dispose();
                    HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, 170, 255);
                    //開運算 -斷開 缺口 和 亮邊區域連結
                    ho_RegionFillUp.Dispose();
                    HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionOpening1.Dispose();
                        HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening1, 1,
                            hv_EDGE_12_thickness * 0.65);
                    }
                }
                else
                {
                    ho_RegionClosing1.Dispose();
                    HOperatorSet.ClosingRectangle1(ho_DIR_CHIPPING_CONVEX_Union, out ho_RegionClosing1,
                        hv_EDGE_12_thickness, 75);
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_RegionClosing1, out ho_ImageReduced
                        );
                    ho_Region.Dispose();
                    HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, 170, 255);

                    ho_RegionFillUp.Dispose();
                    HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionOpening1.Dispose();
                        HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening1, hv_EDGE_12_thickness * 0.65,
                            1);
                    }
                }


                //條件 -在 暗色區塊 有足夠厚度 的 亮邊
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_RegionOpening1, out ho_ConnectedRegions1);
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_ConnectedRegions1, out hv_Number);
                ho_CHIPPING_REGION_1.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION_1);

                //暗色區塊 的 厚度
                hv_RowE2.Dispose(); hv_ColE2.Dispose();
                HOperatorSet.GetContourXld(ho_EDGE2, out hv_RowE2, out hv_ColE2);
                hv_RowE3.Dispose(); hv_ColE3.Dispose();
                HOperatorSet.GetContourXld(ho_EDGE3, out hv_RowE3, out hv_ColE3);
                if ((int)((new HTuple(hv_EdgeDir.TupleEqual("up"))).TupleOr(new HTuple(hv_EdgeDir.TupleEqual(
                    "bottom")))) != 0)
                {
                    hv_EDGE_23_thickness.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EDGE_23_thickness = (((hv_RowE3.TupleMedian()
                            ) - (hv_RowE2.TupleMedian()))).TupleAbs();
                    }
                }
                else
                {
                    hv_EDGE_23_thickness.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EDGE_23_thickness = (((hv_ColE3.TupleMedian()
                            ) - (hv_ColE2.TupleMedian()))).TupleAbs();
                    }
                }
                //inner_circle (EDGE_23_ROI, RowE23, ColumnE23, RadiusE23)
                //EDGE_23_thickness := RadiusE23*2.0
                hv__Chipping_Condition1.Dispose();
                hv__Chipping_Condition1 = 2;

                //條件 -在 edge4 露出的 缺口厚度
                //get_contour_xld (EDGE4, RowE4, ColE4)
                //get_contour_xld (EDGE5, RowE5, ColE5)
                //if (EdgeDir = 'up' or EdgeDir = 'bottom')
                //EDGE_45_thickness := abs(median(RowE5)-median(RowE4))
                //else
                //EDGE_45_thickness := abs(median(ColE5)-median(ColE4))
                //endif
                //_Chipping_Condition2 := EDGE_45_thickness*0.4


                HTuple end_val98 = hv_Number;
                HTuple step_val98 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val98, step_val98); hv_Index = hv_Index.TupleAdd(step_val98))
                {

                    ho_OBJ.Dispose();
                    HOperatorSet.SelectObj(ho_ConnectedRegions1, out ho_OBJ, hv_Index);

                    //缺口 在 edge12 有高的對比度
                    hv_IS_CHIPPING.Dispose(); hv_Contrast.Dispose();
                    DETECT_CHIPPING_FROM_EDGE_CONTRAST(ho_Image, ho_OBJ, ho_EDGE_12_ROI, hv_EdgeDir,
                        2, 65, out hv_IS_CHIPPING, out hv_Contrast);
                    if ((int)(new HTuple(hv_IS_CHIPPING.TupleEqual("true"))) != 0)
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_CHIPPING_REGION_1, ho_OBJ, out ExpTmpOutVar_0
                                );
                            ho_CHIPPING_REGION_1.Dispose();
                            ho_CHIPPING_REGION_1 = ExpTmpOutVar_0;
                        }
                        continue;
                    }
                    //缺口 在 edge34 有高的對比度
                    //DETECT_CHIPPING_FROM_EDGE_CONTRAST (Image, OBJ, EDGE_34_ROI, EdgeDir, 2, 65, IS_CHIPPING, Contrast)
                    //if (IS_CHIPPING = 'true')
                    //concat_obj (CHIPPING_REGION_1, OBJ, CHIPPING_REGION_1)
                    //continue
                    //endif


                    //扣掉 edge12//、edge34 亮區
                    ho_OBJ_C1.Dispose();
                    HOperatorSet.Difference(ho_OBJ, ho_EDGE_12_ROI, out ho_OBJ_C1);
                    //difference (OBJ, EDGE_12_ROI, EDGE_12_ROI_OBJ)
                    //difference (EDGE_12_ROI_OBJ, EDGE_34_ROI, OBJ_C1)

                    //在 edge23 的 暗區中 有一定的 厚度 和 寬度 >3px
                    ho_EDGE_23_OBJ.Dispose();
                    HOperatorSet.Intersection(ho_OBJ_C1, ho_EDGE_23_ROI, out ho_EDGE_23_OBJ);
                    if ((int)((new HTuple(hv_EdgeDir.TupleEqual("up"))).TupleOr(new HTuple(hv_EdgeDir.TupleEqual(
                        "bottom")))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_CHIPPING_C1.Dispose();
                            HOperatorSet.SelectShape(ho_EDGE_23_OBJ, out ho_CHIPPING_C1, (new HTuple("width")).TupleConcat(
                                "height"), "and", (new HTuple(2)).TupleConcat(hv__Chipping_Condition1),
                                (new HTuple(9e9)).TupleConcat(9e9));
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_CHIPPING_C1.Dispose();
                            HOperatorSet.SelectShape(ho_EDGE_23_OBJ, out ho_CHIPPING_C1, (new HTuple("height")).TupleConcat(
                                "width"), "and", hv__Chipping_Condition1.TupleConcat(2), (new HTuple(9e9)).TupleConcat(
                                9e9));
                        }
                    }

                    hv_C1_Area.Dispose(); hv_C1_Row.Dispose(); hv_C1_Column.Dispose();
                    HOperatorSet.AreaCenter(ho_CHIPPING_C1, out hv_C1_Area, out hv_C1_Row, out hv_C1_Column);
                    if ((int)(new HTuple(hv_C1_Area.TupleGreater(0))) != 0)
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_CHIPPING_REGION_1, ho_OBJ, out ExpTmpOutVar_0
                                );
                            ho_CHIPPING_REGION_1.Dispose();
                            ho_CHIPPING_REGION_1 = ExpTmpOutVar_0;
                        }
                        continue;
                    }

                    //在 edge45 的 暗區中 有一定的厚度
                    //intersection (OBJ_C1, EDGE_45_ROI, EDGE_45_OBJ)
                    //if (EdgeDir = 'up' or EdgeDir = 'bottom')
                    //select_shape (EDGE_45_OBJ, CHIPPING_C2, ['width','height'], 'and', [3,_Chipping_Condition2], [9e9,9e9])
                    //else
                    //select_shape (EDGE_45_OBJ, CHIPPING_C2, ['height','width'], 'and', [_Chipping_Condition2,3], [9e9,9e9])
                    //endif
                    //area_center (CHIPPING_C2, C2_Area, C2_Row, C2_Column)
                    //if (C2_Area>0)
                    //concat_obj (CHIPPING_REGION_1, OBJ, CHIPPING_REGION_1)
                    //continue
                    //endif
                }

                //* 優化 缺口 的 region (之前有做開運算，會損失細節)
                ho_CHIPPING_REGION_2.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION_2);
                //1.重新擷取 region 的 範圍
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_CHIPPING_REGION_1, out ho_ConnectedRegions2);
                if ((int)((new HTuple(hv_EdgeDir.TupleEqual("up"))).TupleOr(new HTuple(hv_EdgeDir.TupleEqual(
                    "bottom")))) != 0)
                {
                    ho_RegionDilation.Dispose();
                    HOperatorSet.DilationRectangle1(ho_ConnectedRegions2, out ho_RegionDilation,
                        15, 1);
                }
                else
                {
                    ho_RegionDilation.Dispose();
                    HOperatorSet.DilationRectangle1(ho_ConnectedRegions2, out ho_RegionDilation,
                        1, 15);
                }

                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_RegionDilation, out ho_RegionUnion);
                ho_ImageReduced2.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_RegionUnion, out ho_ImageReduced2);
                ho_Region1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced2, out ho_Region1, 170, 255);
                ho_RegionOpening2.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region1, out ho_RegionOpening2, 3, 3);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_RegionOpening2, out ho_ConnectedRegions3);

                //* 再做第二次的 超出 亮邊緣 厚度的 region 檢查（因為在上?驟，若面內有髒污or刮痕使和亮邊連結）
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_ConnectedRegions3, out hv_Number);
                ho_CHIPPING_REGION_3.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION_3);
                HTuple end_val168 = hv_Number;
                HTuple step_val168 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val168, step_val168); hv_Index = hv_Index.TupleAdd(step_val168))
                {

                    ho_OBJ.Dispose();
                    HOperatorSet.SelectObj(ho_ConnectedRegions3, out ho_OBJ, hv_Index);

                    //扣掉 edge12//、edge34 亮區
                    ho_OBJ_C1.Dispose();
                    HOperatorSet.Difference(ho_OBJ, ho_EDGE_12_ROI, out ho_OBJ_C1);
                    //difference (OBJ, EDGE_12_ROI, EDGE_12_ROI_OBJ)
                    //difference (EDGE_12_ROI_OBJ, EDGE_34_ROI, OBJ_C1)

                    //在 edge23 的 暗區中 有一定的 厚度 和 寬度 >3px
                    ho_EDGE_23_OBJ.Dispose();
                    HOperatorSet.Intersection(ho_OBJ_C1, ho_EDGE_23_ROI, out ho_EDGE_23_OBJ);
                    if ((int)((new HTuple(hv_EdgeDir.TupleEqual("up"))).TupleOr(new HTuple(hv_EdgeDir.TupleEqual(
                        "bottom")))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_CHIPPING_C1.Dispose();
                            HOperatorSet.SelectShape(ho_EDGE_23_OBJ, out ho_CHIPPING_C1, (new HTuple("width")).TupleConcat(
                                "height"), "and", (new HTuple(2)).TupleConcat(hv__Chipping_Condition1),
                                (new HTuple(9e9)).TupleConcat(9e9));
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_CHIPPING_C1.Dispose();
                            HOperatorSet.SelectShape(ho_EDGE_23_OBJ, out ho_CHIPPING_C1, (new HTuple("height")).TupleConcat(
                                "width"), "and", hv__Chipping_Condition1.TupleConcat(2), (new HTuple(9e9)).TupleConcat(
                                9e9));
                        }
                    }

                    hv_C1_Area.Dispose(); hv_C1_Row.Dispose(); hv_C1_Column.Dispose();
                    HOperatorSet.AreaCenter(ho_CHIPPING_C1, out hv_C1_Area, out hv_C1_Row, out hv_C1_Column);
                    if ((int)(new HTuple(hv_C1_Area.TupleGreater(0))) != 0)
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_CHIPPING_REGION_3, ho_OBJ, out ExpTmpOutVar_0
                                );
                            ho_CHIPPING_REGION_3.Dispose();
                            ho_CHIPPING_REGION_3 = ExpTmpOutVar_0;
                        }
                        continue;
                    }

                    //在 edge45 的 暗區中 有一定的厚度
                    //intersection (OBJ_C1, EDGE_45_ROI, EDGE_45_OBJ)
                    //if (EdgeDir = 'up' or EdgeDir = 'bottom')
                    //select_shape (EDGE_45_OBJ, CHIPPING_C2, ['width','height'], 'and', [3,_Chipping_Condition2], [9e9,9e9])
                    //else
                    //select_shape (EDGE_45_OBJ, CHIPPING_C2, ['height','width'], 'and', [_Chipping_Condition2,3], [9e9,9e9])
                    //endif
                    //area_center (CHIPPING_C2, C2_Area, C2_Row, C2_Column)
                    //if (C2_Area>0)
                    //concat_obj (CHIPPING_REGION_3, OBJ, CHIPPING_REGION_3)
                    //continue
                    //endif
                }

                ho_REAL_CHIPPING_REGION.Dispose();
                HOperatorSet.CopyObj(ho_CHIPPING_REGION_3, out ho_REAL_CHIPPING_REGION, 1,
                    -1);

                ho_EDGES_123_ROI.Dispose();
                ho__EDGE_ROI.Dispose();
                ho_EDGE_12_ROI.Dispose();
                ho_EDGE_23_ROI.Dispose();
                ho_EDGE_34_ROI.Dispose();
                ho_EDGE_ROI_TEMP_ALL.Dispose();
                ho_EDGE_ROI_ALL.Dispose();
                ho_EDGES_123.Dispose();
                ho__EDGE.Dispose();
                ho_EDGE1.Dispose();
                ho_EDGE2.Dispose();
                ho_EDGE3.Dispose();
                ho_DIR_CHIPPING.Dispose();
                ho_DIR_CHIPPING_Conn.Dispose();
                ho_DIR_CHIPPING_CONVEX.Dispose();
                ho_OBJ.Dispose();
                ho_OBJ_Convex.Dispose();
                ho_DIR_CHIPPING_CONVEX_Union.Dispose();
                ho_RegionClosing1.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_CHIPPING_REGION_1.Dispose();
                ho_OBJ_C1.Dispose();
                ho_EDGE_23_OBJ.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho_CHIPPING_REGION_2.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionUnion.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_CHIPPING_REGION_3.Dispose();

                hv_Index.Dispose();
                hv__edge_key.Dispose();
                hv_RowE12.Dispose();
                hv_ColumnE12.Dispose();
                hv_RadiusE12.Dispose();
                hv_EDGE_12_thickness.Dispose();
                hv_Number.Dispose();
                hv_RowE2.Dispose();
                hv_ColE2.Dispose();
                hv_RowE3.Dispose();
                hv_ColE3.Dispose();
                hv_EDGE_23_thickness.Dispose();
                hv__Chipping_Condition1.Dispose();
                hv_IS_CHIPPING.Dispose();
                hv_Contrast.Dispose();
                hv_C1_Area.Dispose();
                hv_C1_Row.Dispose();
                hv_C1_Column.Dispose();

                return;

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_EDGES_123_ROI.Dispose();
                ho__EDGE_ROI.Dispose();
                ho_EDGE_12_ROI.Dispose();
                ho_EDGE_23_ROI.Dispose();
                ho_EDGE_34_ROI.Dispose();
                ho_EDGE_ROI_TEMP_ALL.Dispose();
                ho_EDGE_ROI_ALL.Dispose();
                ho_EDGES_123.Dispose();
                ho__EDGE.Dispose();
                ho_EDGE1.Dispose();
                ho_EDGE2.Dispose();
                ho_EDGE3.Dispose();
                ho_DIR_CHIPPING.Dispose();
                ho_DIR_CHIPPING_Conn.Dispose();
                ho_DIR_CHIPPING_CONVEX.Dispose();
                ho_OBJ.Dispose();
                ho_OBJ_Convex.Dispose();
                ho_DIR_CHIPPING_CONVEX_Union.Dispose();
                ho_RegionClosing1.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_CHIPPING_REGION_1.Dispose();
                ho_OBJ_C1.Dispose();
                ho_EDGE_23_OBJ.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho_CHIPPING_REGION_2.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionUnion.Dispose();
                ho_ImageReduced2.Dispose();
                ho_Region1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_CHIPPING_REGION_3.Dispose();

                hv_Index.Dispose();
                hv__edge_key.Dispose();
                hv_RowE12.Dispose();
                hv_ColumnE12.Dispose();
                hv_RadiusE12.Dispose();
                hv_EDGE_12_thickness.Dispose();
                hv_Number.Dispose();
                hv_RowE2.Dispose();
                hv_ColE2.Dispose();
                hv_RowE3.Dispose();
                hv_ColE3.Dispose();
                hv_EDGE_23_thickness.Dispose();
                hv__Chipping_Condition1.Dispose();
                hv_IS_CHIPPING.Dispose();
                hv_Contrast.Dispose();
                hv_C1_Area.Dispose();
                hv_C1_Row.Dispose();
                hv_C1_Column.Dispose();

                
            }
        }

        public void ALGO_REAL_CHIPPING_REGION_2(HObject ho_Image, HObject ho_CHIPPING_REGION,
            HObject ho_EDGE_12_ROI, out HObject ho_REAL_CHIPPING_REGION, HTuple hv_Dir,
            HTuple hv_ParamsDict)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_EDGE_12_ROI_Dilation, ho_CHIPPING_OBJ = null;
            HObject ho_CHIPPING_OBJ_Dilation = null, ho_RegionIntersection = null;

            // Local control variables 

            HTuple hv_Number = new HTuple(), hv_Index = new HTuple();
            HTuple hv_area_val = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_REAL_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_EDGE_12_ROI_Dilation);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_OBJ);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_OBJ_Dilation);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            try
            {
                //** 需和 edge12 相連才算 缺口（避免貼膜上膠的誤判）
                ho_REAL_CHIPPING_REGION.Dispose();
                HOperatorSet.GenEmptyObj(out ho_REAL_CHIPPING_REGION);
                //膨脹 edge12 ROI (避免 ROI 演算的損失)
                ho_EDGE_12_ROI_Dilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_EDGE_12_ROI, out ho_EDGE_12_ROI_Dilation,
                    3, 3);

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_CHIPPING_REGION, out hv_Number);
                HTuple end_val6 = hv_Number;
                HTuple step_val6 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val6, step_val6); hv_Index = hv_Index.TupleAdd(step_val6))
                {
                    ho_CHIPPING_OBJ.Dispose();
                    HOperatorSet.SelectObj(ho_CHIPPING_REGION, out ho_CHIPPING_OBJ, hv_Index);
                    //膨脹 缺口 (避免 缺口 演算的損失)
                    ho_CHIPPING_OBJ_Dilation.Dispose();
                    HOperatorSet.DilationRectangle1(ho_CHIPPING_OBJ, out ho_CHIPPING_OBJ_Dilation,
                        3, 3);
                    //判斷 是否相連
                    ho_RegionIntersection.Dispose();
                    HOperatorSet.Intersection(ho_CHIPPING_OBJ_Dilation, ho_EDGE_12_ROI_Dilation,
                        out ho_RegionIntersection);

                    //如果 膨脹後仍末相連 => 判斷假缺口
                    hv_area_val.Dispose();
                    HOperatorSet.RegionFeatures(ho_RegionIntersection, "area", out hv_area_val);
                    if ((int)(new HTuple(hv_area_val.TupleLessEqual(0))) != 0)
                    {
                        continue;
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_REAL_CHIPPING_REGION, ho_CHIPPING_OBJ, out ExpTmpOutVar_0
                            );
                        ho_REAL_CHIPPING_REGION.Dispose();
                        ho_REAL_CHIPPING_REGION = ExpTmpOutVar_0;
                    }
                    //如果 有相連，則在 二值化 取亮區後，真實的缺口 只會有一塊亮區（不會被暗區分離成2塊）
                    //reduce_domain (Image, RegionIntersection, ImageReduced)
                    //threshold (ImageReduced, Region, 170, 255)
                }



                ho_EDGE_12_ROI_Dilation.Dispose();
                ho_CHIPPING_OBJ.Dispose();
                ho_CHIPPING_OBJ_Dilation.Dispose();
                ho_RegionIntersection.Dispose();

                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_area_val.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_EDGE_12_ROI_Dilation.Dispose();
                ho_CHIPPING_OBJ.Dispose();
                ho_CHIPPING_OBJ_Dilation.Dispose();
                ho_RegionIntersection.Dispose();

                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_area_val.Dispose();

                
            }
        }

        public void BARCODE_OBJECT_AFFINE_INVERT(HTuple hv_BARCODE_DETECT_Dict, HTuple hv_HomMat2D,
            out HTuple hv_BARCODE_DETECT_INVERT_Dict)
        {



            // Local iconic variables 

            HObject ho__1D_Symbo_XLD, ho__1D_Symbo_XLD_Affine;
            HObject ho__2D_Symbo_XLD, ho__2D_Symbo_XLD_Affine;

            // Local control variables 

            HTuple hv_HomMat2DInvert = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho__1D_Symbo_XLD);
            HOperatorSet.GenEmptyObj(out ho__1D_Symbo_XLD_Affine);
            HOperatorSet.GenEmptyObj(out ho__2D_Symbo_XLD);
            HOperatorSet.GenEmptyObj(out ho__2D_Symbo_XLD_Affine);
            hv_BARCODE_DETECT_INVERT_Dict = new HTuple();
            try
            {
                //* 輸出結果
                hv_BARCODE_DETECT_INVERT_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_BARCODE_DETECT_INVERT_Dict);
                hv_BARCODE_DETECT_INVERT_Dict.Dispose();
                HOperatorSet.CopyDict(hv_BARCODE_DETECT_Dict, new HTuple(), new HTuple(), out hv_BARCODE_DETECT_INVERT_Dict);

                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                //1d
                ho__1D_Symbo_XLD.Dispose();
                HOperatorSet.GetDictObject(out ho__1D_Symbo_XLD, hv_BARCODE_DETECT_Dict, "1d_barcode_symbo_xld");
                ho__1D_Symbo_XLD_Affine.Dispose();
                HOperatorSet.AffineTransContourXld(ho__1D_Symbo_XLD, out ho__1D_Symbo_XLD_Affine,
                    hv_HomMat2DInvert);
                //2d
                ho__2D_Symbo_XLD.Dispose();
                HOperatorSet.GetDictObject(out ho__2D_Symbo_XLD, hv_BARCODE_DETECT_Dict, "2d_barcode_symbo_xld");
                ho__2D_Symbo_XLD_Affine.Dispose();
                HOperatorSet.AffineTransContourXld(ho__2D_Symbo_XLD, out ho__2D_Symbo_XLD_Affine,
                    hv_HomMat2DInvert);

                HOperatorSet.SetDictObject(ho__1D_Symbo_XLD_Affine, hv_BARCODE_DETECT_INVERT_Dict,
                    "1d_barcode_symbo_xld");
                HOperatorSet.SetDictObject(ho__2D_Symbo_XLD_Affine, hv_BARCODE_DETECT_INVERT_Dict,
                    "2d_barcode_symbo_xld");

                ho__1D_Symbo_XLD.Dispose();
                ho__1D_Symbo_XLD_Affine.Dispose();
                ho__2D_Symbo_XLD.Dispose();
                ho__2D_Symbo_XLD_Affine.Dispose();

                hv_HomMat2DInvert.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__1D_Symbo_XLD.Dispose();
                ho__1D_Symbo_XLD_Affine.Dispose();
                ho__2D_Symbo_XLD.Dispose();
                ho__2D_Symbo_XLD_Affine.Dispose();

                hv_HomMat2DInvert.Dispose();

                
            }
        }

        public void CLIP_PANEL_IMAGE(HObject ho_Image, out HObject ho_ImageCroped, HTuple hv_MinThr,
            HTuple hv_ExtendSize, out HTuple hv_CLIP_R1_VALUE, out HTuple hv_HomMat2D_Croped)
        {




            // Local iconic variables 

            HObject ho_Region, ho_RegionClosing, ho_ConnectedRegions;
            HObject ho_SelectedRegions, ho_RegionUnion;

            // Local control variables 

            HTuple hv_CLIP_EXTEND = new HTuple(), hv_R1_Val = new HTuple();
            HTuple hv_HomMat2DIdentity = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageCroped);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            hv_CLIP_R1_VALUE = new HTuple();
            hv_HomMat2D_Croped = new HTuple();
            try
            {
                hv_CLIP_EXTEND.Dispose();
                hv_CLIP_EXTEND = 50;
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_Image, out ho_Region, hv_MinThr, 255);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_Region, out ho_RegionClosing, 21, 21);
                //如果太多 region，connection 會很耗時（原方式會耗 1.5sec）
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions);
                //connection (Region, ConnectedRegions)
                //以 邊線 長度選出 PNAEL　邊緣
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "contlength",
                    "and", 2e4, 9e9);
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                hv_R1_Val.Dispose();
                HOperatorSet.RegionFeatures(ho_RegionUnion, (((new HTuple("row1")).TupleConcat(
                    "column1")).TupleConcat("row2")).TupleConcat("column2"), out hv_R1_Val);

                hv_CLIP_R1_VALUE.Dispose();
                hv_CLIP_R1_VALUE = new HTuple();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_CLIP_R1_VALUE = hv_CLIP_R1_VALUE.TupleConcat(
                            (hv_R1_Val.TupleSelect(0)) - hv_ExtendSize);
                        hv_CLIP_R1_VALUE.Dispose();
                        hv_CLIP_R1_VALUE = ExpTmpLocalVar_CLIP_R1_VALUE;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_CLIP_R1_VALUE = hv_CLIP_R1_VALUE.TupleConcat(
                            (hv_R1_Val.TupleSelect(1)) - hv_ExtendSize);
                        hv_CLIP_R1_VALUE.Dispose();
                        hv_CLIP_R1_VALUE = ExpTmpLocalVar_CLIP_R1_VALUE;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_CLIP_R1_VALUE = hv_CLIP_R1_VALUE.TupleConcat(
                            (hv_R1_Val.TupleSelect(2)) + hv_ExtendSize);
                        hv_CLIP_R1_VALUE.Dispose();
                        hv_CLIP_R1_VALUE = ExpTmpLocalVar_CLIP_R1_VALUE;
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_CLIP_R1_VALUE = hv_CLIP_R1_VALUE.TupleConcat(
                            (hv_R1_Val.TupleSelect(3)) + hv_ExtendSize);
                        hv_CLIP_R1_VALUE.Dispose();
                        hv_CLIP_R1_VALUE = ExpTmpLocalVar_CLIP_R1_VALUE;
                    }
                }

                //gen_rectangle1 (R1, CLIP_R1_VALUE[0], CLIP_R1_VALUE[1], CLIP_R1_VALUE[2], CLIP_R1_VALUE[3])
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ImageCroped.Dispose();
                    HOperatorSet.CropRectangle1(ho_Image, out ho_ImageCroped, hv_CLIP_R1_VALUE.TupleSelect(
                        0), hv_CLIP_R1_VALUE.TupleSelect(1), hv_CLIP_R1_VALUE.TupleSelect(2), hv_CLIP_R1_VALUE.TupleSelect(
                        3));
                }

                hv_HomMat2DIdentity.Dispose();
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D_Croped.Dispose();
                    HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, -(hv_CLIP_R1_VALUE.TupleSelect(
                        0)), -(hv_CLIP_R1_VALUE.TupleSelect(1)), out hv_HomMat2D_Croped);
                }

                ho_Region.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();

                hv_CLIP_EXTEND.Dispose();
                hv_R1_Val.Dispose();
                hv_HomMat2DIdentity.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionUnion.Dispose();

                hv_CLIP_EXTEND.Dispose();
                hv_R1_Val.Dispose();
                hv_HomMat2DIdentity.Dispose();

                
            }
        }

        public void CONN_SPLIT_POLYGON(HObject ho_Image, HObject ho_Split_Polygen, out HObject ho_Conn_Polygon,
            HTuple hv_Sort_Dir)
        {




            // Local iconic variables 

            HObject ho_Split_Polygen_Sorted = null, ho__Polygon = null;

            // Local control variables 

            HTuple hv_Number = new HTuple(), hv_ROWsP = new HTuple();
            HTuple hv_COLsP = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Col = new HTuple(), hv_sidx = new HTuple();
            HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
            HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Conn_Polygon);
            HOperatorSet.GenEmptyObj(out ho_Split_Polygen_Sorted);
            HOperatorSet.GenEmptyObj(out ho__Polygon);
            try
            {
                if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("left_to_right"))) != 0)
                {
                    ho_Split_Polygen_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_Split_Polygen, out ho_Split_Polygen_Sorted,
                        "character", "true", "column");
                }
                else if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("right_to_left"))) != 0)
                {
                    ho_Split_Polygen_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_Split_Polygen, out ho_Split_Polygen_Sorted,
                        "character", "false", "column");
                }
                else if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("up_to_down"))) != 0)
                {
                    ho_Split_Polygen_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_Split_Polygen, out ho_Split_Polygen_Sorted,
                        "character", "true", "row");
                }
                else
                {
                    ho_Split_Polygen_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_Split_Polygen, out ho_Split_Polygen_Sorted,
                        "character", "false", "row");
                }

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_Split_Polygen_Sorted, out hv_Number);
                hv_ROWsP.Dispose();
                hv_ROWsP = new HTuple();
                hv_COLsP.Dispose();
                hv_COLsP = new HTuple();
                HTuple end_val13 = hv_Number;
                HTuple step_val13 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val13, step_val13); hv_Index = hv_Index.TupleAdd(step_val13))
                {
                    ho__Polygon.Dispose();
                    HOperatorSet.SelectObj(ho_Split_Polygen_Sorted, out ho__Polygon, hv_Index);
                    hv_Row.Dispose(); hv_Col.Dispose();
                    HOperatorSet.GetContourXld(ho__Polygon, out hv_Row, out hv_Col);

                    if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("left_to_right"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_Col, out hv_sidx);
                        hv_Row1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row1 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_Col1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col1 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_Col2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col2 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                    }
                    else if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("right_to_left"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_Col, out hv_sidx);
                        hv_Row1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row1 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_Col1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col1 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_Col2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col2 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                    }
                    else if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("up_to_down"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_Row, out hv_sidx);
                        hv_Row1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row1 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_Col1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col1 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_Col2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col2 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                    }
                    else if ((int)(new HTuple(hv_Sort_Dir.TupleEqual("down_to_up"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_Row, out hv_sidx);
                        hv_Row1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row1 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_Col1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col1 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = hv_Row.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_Col2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Col2 = hv_Col.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                    }

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROWsP = hv_ROWsP.TupleConcat(
                                hv_Row1.TupleConcat(hv_Row2));
                            hv_ROWsP.Dispose();
                            hv_ROWsP = ExpTmpLocalVar_ROWsP;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_COLsP = hv_COLsP.TupleConcat(
                                hv_Col1.TupleConcat(hv_Col2));
                            hv_COLsP.Dispose();
                            hv_COLsP = ExpTmpLocalVar_COLsP;
                        }
                    }

                }

                ho_Conn_Polygon.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Conn_Polygon, hv_ROWsP, hv_COLsP);

                ho_Split_Polygen_Sorted.Dispose();
                ho__Polygon.Dispose();

                hv_Number.Dispose();
                hv_ROWsP.Dispose();
                hv_COLsP.Dispose();
                hv_Index.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_sidx.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Split_Polygen_Sorted.Dispose();
                ho__Polygon.Dispose();

                hv_Number.Dispose();
                hv_ROWsP.Dispose();
                hv_COLsP.Dispose();
                hv_Index.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_sidx.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_Col2.Dispose();

                
            }
        }

        public void Create_Params_Dict(out HTuple hv_ParamsDict)
        {


            // Local control variables 

            HTuple hv_SystemDict = new HTuple(), hv_ProductSpecDict = new HTuple();
            HTuple hv_JudgeDict = new HTuple(), hv_Is_Detect_Side_Dict = new HTuple();
            HTuple hv_AlgoParams = new HTuple(), hv_WriteImgDict = new HTuple();
            // Initialize local and output iconic variables 
            hv_ParamsDict = new HTuple();
            try
            {
                //* * 建立參數目
                hv_ParamsDict.Dispose();
                HOperatorSet.CreateDict(out hv_ParamsDict);

                //* 設定 系統參數
                hv_SystemDict.Dispose();
                HOperatorSet.CreateDict(out hv_SystemDict);
                HOperatorSet.SetDictTuple(hv_SystemDict, "pixel_size", 0.06);
                HOperatorSet.SetDictTuple(hv_ParamsDict, "SystemDict", hv_SystemDict);
                //* 設定 產品規格
                hv_ProductSpecDict.Dispose();
                HOperatorSet.CreateDict(out hv_ProductSpecDict);
                HOperatorSet.SetDictTuple(hv_ProductSpecDict, "glass_width", 40.0);
                HOperatorSet.SetDictTuple(hv_ProductSpecDict, "cof_width", 480);
                HOperatorSet.SetDictTuple(hv_ProductSpecDict, "cof_height", 800);
                HOperatorSet.SetDictTuple(hv_ParamsDict, "ProductSpecDict", hv_ProductSpecDict);
                //* 設定 判定條件
                hv_JudgeDict.Dispose();
                HOperatorSet.CreateDict(out hv_JudgeDict);
                HOperatorSet.SetDictTuple(hv_JudgeDict, "chipping_mm_width", 0.3);
                HOperatorSet.SetDictTuple(hv_JudgeDict, "chipping_mm_height", 0.3);
                HOperatorSet.SetDictTuple(hv_JudgeDict, "is_barcode_compare", 0);
                HOperatorSet.SetDictTuple(hv_ParamsDict, "JudgeDict", hv_JudgeDict);


                //* 設定要檢測的 PANEL 邊
                hv_Is_Detect_Side_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_Is_Detect_Side_Dict);
                //AA
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_up", 1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_bottom", 1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_left", 1);
                //AA -左斜邊
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_up_left_hyp", 1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "aa_bottom_left_hyp", 1);
                //玻璃區 -上右
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_hor", 1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_hyp", 1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_ver", 1);
                //玻璃區 -下右
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_hor",
                    1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_hyp",
                    1);
                HOperatorSet.SetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_ver",
                    1);
                HOperatorSet.SetDictTuple(hv_ParamsDict, "Is_Detect_Side_Dict", hv_Is_Detect_Side_Dict);
                //*

                //* 設定 演算法 參數
                hv_AlgoParams.Dispose();
                HOperatorSet.CreateDict(out hv_AlgoParams);
                //如果左側 edge3 不見，要距離 edge2 多少 px 虛擬 edge3
                HOperatorSet.SetDictTuple(hv_AlgoParams, "up_virture_edge3_dist", 5);
                HOperatorSet.SetDictTuple(hv_AlgoParams, "bottom_virture_edge3_dist", 5);
                HOperatorSet.SetDictTuple(hv_AlgoParams, "left_virture_edge3_dist", 5);
                HOperatorSet.SetDictTuple(hv_ParamsDict, "AlgoParams", hv_AlgoParams);

                //* 設定存檔方式
                hv_WriteImgDict.Dispose();
                HOperatorSet.CreateDict(out hv_WriteImgDict);
                HOperatorSet.SetDictTuple(hv_WriteImgDict, "draw_image_format", "png");
                HOperatorSet.SetDictTuple(hv_WriteImgDict, "draw_image_directory", "D:\\INN_MOD1_LineScan_Image_Hdevelop_Test\\INN");

                HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_is_ok_write", 0);
                HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_is_ng_write", 0);
                HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_format", "bmp");
                HOperatorSet.SetDictTuple(hv_WriteImgDict, "ori_image_directory", "D:\\INN_MOD1_LineScan_Image_Hdevelop_Test\\VST");
                HOperatorSet.SetDictTuple(hv_ParamsDict, "WriteImgDict", hv_WriteImgDict);

                hv_SystemDict.Dispose();
                hv_ProductSpecDict.Dispose();
                hv_JudgeDict.Dispose();
                hv_Is_Detect_Side_Dict.Dispose();
                hv_AlgoParams.Dispose();
                hv_WriteImgDict.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_SystemDict.Dispose();
                hv_ProductSpecDict.Dispose();
                hv_JudgeDict.Dispose();
                hv_Is_Detect_Side_Dict.Dispose();
                hv_AlgoParams.Dispose();
                hv_WriteImgDict.Dispose();

                
            }
        }

        public void CUT_REGION_METROLGY_INIT_LINEs(HObject ho_Image_ORTH, HObject ho_PANEL_AA_XLD_ORTH,
            HTuple hv_CUT_LENGTH, out HTuple hv_SPLIT_LINEs_Dict)
        {




            // Local iconic variables 

            HObject ho_RegionBorder, ho_RegionOpening;
            HObject ho_RegionDilation, ho_LINEs_HOR, ho_LINEs_HOR_Connected;
            HObject ho_LINEs_VER, ho_LINEs_VER_Connected, ho_SelectedRegions;
            HObject ho_TOP_REGION_LINE, ho_BT_REGION_LINE, ho_LEFT_REGION_LINE;
            HObject ho_RIGHT_REGION_LINE, ho_TOP_POLYGON_LINE_Split;
            HObject ho_BT_POLYGON_LINE_Split, ho_LEFT_POLYGON_LINE_Split;
            HObject ho_RIGHT_POLYGON_LINE_Split;

            // Local control variables 

            HTuple hv_imgWidth = new HTuple(), hv_imgHeight = new HTuple();
            HTuple hv_imgAREA = new HTuple(), hv_imgROW = new HTuple();
            HTuple hv_imgCOL = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_RegionBorder);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_LINEs_HOR);
            HOperatorSet.GenEmptyObj(out ho_LINEs_HOR_Connected);
            HOperatorSet.GenEmptyObj(out ho_LINEs_VER);
            HOperatorSet.GenEmptyObj(out ho_LINEs_VER_Connected);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_TOP_REGION_LINE);
            HOperatorSet.GenEmptyObj(out ho_BT_REGION_LINE);
            HOperatorSet.GenEmptyObj(out ho_LEFT_REGION_LINE);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_REGION_LINE);
            HOperatorSet.GenEmptyObj(out ho_TOP_POLYGON_LINE_Split);
            HOperatorSet.GenEmptyObj(out ho_BT_POLYGON_LINE_Split);
            HOperatorSet.GenEmptyObj(out ho_LEFT_POLYGON_LINE_Split);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_POLYGON_LINE_Split);
            hv_SPLIT_LINEs_Dict = new HTuple();
            try
            {
                hv_imgWidth.Dispose(); hv_imgHeight.Dispose();
                HOperatorSet.GetImageSize(ho_Image_ORTH, out hv_imgWidth, out hv_imgHeight);
                hv_imgAREA.Dispose(); hv_imgROW.Dispose(); hv_imgCOL.Dispose();
                HOperatorSet.AreaCenter(ho_Image_ORTH, out hv_imgAREA, out hv_imgROW, out hv_imgCOL);


                //* 取得分方向的 region line
                //己經 導正，可用開運算斷開
                ho_RegionBorder.Dispose();
                HOperatorSet.GenRegionContourXld(ho_PANEL_AA_XLD_ORTH, out ho_RegionBorder,
                    "margin");
                //boundary (PANEL_AA_XLD_ORTH, RegionBorder, 'inner')
                //斷開 & 連結
                //水平 region
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionBorder, out ho_RegionOpening, 5, 1);
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_RegionOpening, out ho_RegionDilation, 17,
                    17);
                ho_LINEs_HOR.Dispose();
                HOperatorSet.Skeleton(ho_RegionDilation, out ho_LINEs_HOR);
                ho_LINEs_HOR_Connected.Dispose();
                HOperatorSet.Connection(ho_LINEs_HOR, out ho_LINEs_HOR_Connected);
                //垂直 region
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionBorder, out ho_RegionOpening, 1, 5);
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_RegionOpening, out ho_RegionDilation, 17,
                    17);
                ho_LINEs_VER.Dispose();
                HOperatorSet.Skeleton(ho_RegionDilation, out ho_LINEs_VER);
                ho_LINEs_VER_Connected.Dispose();
                HOperatorSet.Connection(ho_LINEs_VER, out ho_LINEs_VER_Connected);


                //* 搜集方向線
                //上側線
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_LINEs_HOR_Connected, out ho_SelectedRegions, "row",
                    "and", 0, hv_imgROW);
                ho_TOP_REGION_LINE.Dispose();
                HOperatorSet.SelectShapeStd(ho_SelectedRegions, out ho_TOP_REGION_LINE, "max_area",
                    70);

                //下側線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_SelectedRegions.Dispose();
                    HOperatorSet.SelectShape(ho_LINEs_HOR_Connected, out ho_SelectedRegions, "row",
                        "and", hv_imgROW, hv_imgHeight - 1);
                }
                ho_BT_REGION_LINE.Dispose();
                HOperatorSet.SelectShapeStd(ho_SelectedRegions, out ho_BT_REGION_LINE, "max_area",
                    70);

                //左側線
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_LINEs_VER_Connected, out ho_SelectedRegions, "column",
                    "and", 0, hv_imgCOL);
                ho_LEFT_REGION_LINE.Dispose();
                HOperatorSet.SelectShapeStd(ho_SelectedRegions, out ho_LEFT_REGION_LINE, "max_area",
                    70);

                //右側線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_SelectedRegions.Dispose();
                    HOperatorSet.SelectShape(ho_LINEs_VER_Connected, out ho_SelectedRegions, "column",
                        "and", hv_imgCOL, hv_imgWidth - 1);
                }
                ho_RIGHT_REGION_LINE.Dispose();
                HOperatorSet.SelectShapeStd(ho_SelectedRegions, out ho_RIGHT_REGION_LINE, "max_area",
                    70);



                //分割線段
                //SegmentLength := 300.0
                ho_TOP_POLYGON_LINE_Split.Dispose();
                SEGMENT_LINE_TO_POLYGON_BY_LENGTH(ho_TOP_REGION_LINE, out ho_TOP_POLYGON_LINE_Split,
                    "horizontal ", hv_CUT_LENGTH);
                ho_BT_POLYGON_LINE_Split.Dispose();
                SEGMENT_LINE_TO_POLYGON_BY_LENGTH(ho_BT_REGION_LINE, out ho_BT_POLYGON_LINE_Split,
                    "horizontal ", hv_CUT_LENGTH);
                ho_LEFT_POLYGON_LINE_Split.Dispose();
                SEGMENT_LINE_TO_POLYGON_BY_LENGTH(ho_LEFT_REGION_LINE, out ho_LEFT_POLYGON_LINE_Split,
                    "vertical ", hv_CUT_LENGTH);
                ho_RIGHT_POLYGON_LINE_Split.Dispose();
                SEGMENT_LINE_TO_POLYGON_BY_LENGTH(ho_RIGHT_REGION_LINE, out ho_RIGHT_POLYGON_LINE_Split,
                    "vertical ", hv_CUT_LENGTH);


                hv_SPLIT_LINEs_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_SPLIT_LINEs_Dict);
                HOperatorSet.SetDictObject(ho_TOP_POLYGON_LINE_Split, hv_SPLIT_LINEs_Dict,
                    "up");
                HOperatorSet.SetDictObject(ho_BT_POLYGON_LINE_Split, hv_SPLIT_LINEs_Dict, "bottom");
                HOperatorSet.SetDictObject(ho_LEFT_POLYGON_LINE_Split, hv_SPLIT_LINEs_Dict,
                    "left");
                HOperatorSet.SetDictObject(ho_RIGHT_POLYGON_LINE_Split, hv_SPLIT_LINEs_Dict,
                    "right");


                ho_RegionBorder.Dispose();
                ho_RegionOpening.Dispose();
                ho_RegionDilation.Dispose();
                ho_LINEs_HOR.Dispose();
                ho_LINEs_HOR_Connected.Dispose();
                ho_LINEs_VER.Dispose();
                ho_LINEs_VER_Connected.Dispose();
                ho_SelectedRegions.Dispose();
                ho_TOP_REGION_LINE.Dispose();
                ho_BT_REGION_LINE.Dispose();
                ho_LEFT_REGION_LINE.Dispose();
                ho_RIGHT_REGION_LINE.Dispose();
                ho_TOP_POLYGON_LINE_Split.Dispose();
                ho_BT_POLYGON_LINE_Split.Dispose();
                ho_LEFT_POLYGON_LINE_Split.Dispose();
                ho_RIGHT_POLYGON_LINE_Split.Dispose();

                hv_imgWidth.Dispose();
                hv_imgHeight.Dispose();
                hv_imgAREA.Dispose();
                hv_imgROW.Dispose();
                hv_imgCOL.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_RegionBorder.Dispose();
                ho_RegionOpening.Dispose();
                ho_RegionDilation.Dispose();
                ho_LINEs_HOR.Dispose();
                ho_LINEs_HOR_Connected.Dispose();
                ho_LINEs_VER.Dispose();
                ho_LINEs_VER_Connected.Dispose();
                ho_SelectedRegions.Dispose();
                ho_TOP_REGION_LINE.Dispose();
                ho_BT_REGION_LINE.Dispose();
                ho_LEFT_REGION_LINE.Dispose();
                ho_RIGHT_REGION_LINE.Dispose();
                ho_TOP_POLYGON_LINE_Split.Dispose();
                ho_BT_POLYGON_LINE_Split.Dispose();
                ho_LEFT_POLYGON_LINE_Split.Dispose();
                ho_RIGHT_POLYGON_LINE_Split.Dispose();

                hv_imgWidth.Dispose();
                hv_imgHeight.Dispose();
                hv_imgAREA.Dispose();
                hv_imgROW.Dispose();
                hv_imgCOL.Dispose();

                
            }
        }

        public void CUT_XLD_METROLGY_INIT_LINEs(HObject ho_Image, HObject ho_PANEL_AA_XLD,
            HTuple hv_CutLength, out HTuple hv_SPLIT_LINEs_Dict)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_iLINEs, ho_Polygen_L, ho_iLINEs2;
            HObject ho_UP_Line, ho_BOT_Line, ho_LEFT_Line, ho_RIGHT_Line;
            HObject ho_UP_Lines_Split, ho_BT_Lines_Split, ho_LEFT_Lines_Split;
            HObject ho_RIGHT_Lines_Split;

            // Local control variables 

            HTuple hv_ROWsL = new HTuple(), hv_COLsL = new HTuple();
            HTuple hv_ROWsP = new HTuple(), hv_COLsP = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Row7 = new HTuple();
            HTuple hv_Column3 = new HTuple(), hv_MinRow = new HTuple();
            HTuple hv_MaxRow = new HTuple(), hv_MinCol = new HTuple();
            HTuple hv_MaxCol = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_iLINEs);
            HOperatorSet.GenEmptyObj(out ho_Polygen_L);
            HOperatorSet.GenEmptyObj(out ho_iLINEs2);
            HOperatorSet.GenEmptyObj(out ho_UP_Line);
            HOperatorSet.GenEmptyObj(out ho_BOT_Line);
            HOperatorSet.GenEmptyObj(out ho_LEFT_Line);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_Line);
            HOperatorSet.GenEmptyObj(out ho_UP_Lines_Split);
            HOperatorSet.GenEmptyObj(out ho_BT_Lines_Split);
            HOperatorSet.GenEmptyObj(out ho_LEFT_Lines_Split);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_Lines_Split);
            hv_SPLIT_LINEs_Dict = new HTuple();
            try
            {
                //初始線1
                ho_iLINEs.Dispose();
                HOperatorSet.GenEmptyObj(out ho_iLINEs);

                hv_ROWsL.Dispose(); hv_COLsL.Dispose();
                HOperatorSet.GetContourXld(ho_PANEL_AA_XLD, out hv_ROWsL, out hv_COLsL);

                hv_ROWsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROWsP = hv_ROWsL.TupleSelectRange(
                        0, 1);
                }
                hv_COLsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_COLsP = hv_COLsL.TupleSelectRange(
                        0, 1);
                }
                ho_Polygen_L.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Polygen_L, hv_ROWsP, hv_COLsP);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs, ho_Polygen_L, out ExpTmpOutVar_0);
                    ho_iLINEs.Dispose();
                    ho_iLINEs = ExpTmpOutVar_0;
                }

                hv_ROWsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROWsP = hv_ROWsL.TupleSelectRange(
                        1, 2);
                }
                hv_COLsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_COLsP = hv_COLsL.TupleSelectRange(
                        1, 2);
                }
                ho_Polygen_L.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Polygen_L, hv_ROWsP, hv_COLsP);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs, ho_Polygen_L, out ExpTmpOutVar_0);
                    ho_iLINEs.Dispose();
                    ho_iLINEs = ExpTmpOutVar_0;
                }

                hv_ROWsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROWsP = hv_ROWsL.TupleSelectRange(
                        2, 3);
                }
                hv_COLsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_COLsP = hv_COLsL.TupleSelectRange(
                        2, 3);
                }
                ho_Polygen_L.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Polygen_L, hv_ROWsP, hv_COLsP);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs, ho_Polygen_L, out ExpTmpOutVar_0);
                    ho_iLINEs.Dispose();
                    ho_iLINEs = ExpTmpOutVar_0;
                }

                hv_ROWsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROWsP = hv_ROWsL.TupleSelectRange(
                        3, 4);
                }
                hv_COLsP.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_COLsP = hv_COLsL.TupleSelectRange(
                        3, 4);
                }
                ho_Polygen_L.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Polygen_L, hv_ROWsP, hv_COLsP);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs, ho_Polygen_L, out ExpTmpOutVar_0);
                    ho_iLINEs.Dispose();
                    ho_iLINEs = ExpTmpOutVar_0;
                }


                //AA區 擬合初始線排序
                ho_iLINEs2.Dispose();
                HOperatorSet.GenEmptyObj(out ho_iLINEs2);
                hv_Area.Dispose(); hv_Row7.Dispose(); hv_Column3.Dispose();
                HOperatorSet.AreaCenterPointsXld(ho_iLINEs, out hv_Area, out hv_Row7, out hv_Column3);
                //上
                hv_MinRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MinRow = hv_Row7.TupleMin()
                        ;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_UP_Line.Dispose();
                    HOperatorSet.SelectShapeXld(ho_iLINEs, out ho_UP_Line, "row_points", "and",
                        hv_MinRow - 0.1, hv_MinRow + 0.1);
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs2, ho_UP_Line, out ExpTmpOutVar_0);
                    ho_iLINEs2.Dispose();
                    ho_iLINEs2 = ExpTmpOutVar_0;
                }
                //下
                hv_MaxRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MaxRow = hv_Row7.TupleMax()
                        ;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_BOT_Line.Dispose();
                    HOperatorSet.SelectShapeXld(ho_iLINEs, out ho_BOT_Line, "row_points", "and",
                        hv_MaxRow - 0.1, hv_MaxRow + 0.1);
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs2, ho_BOT_Line, out ExpTmpOutVar_0);
                    ho_iLINEs2.Dispose();
                    ho_iLINEs2 = ExpTmpOutVar_0;
                }
                //左
                hv_MinCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MinCol = hv_Column3.TupleMin()
                        ;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_LEFT_Line.Dispose();
                    HOperatorSet.SelectShapeXld(ho_iLINEs, out ho_LEFT_Line, "column_points", "and",
                        hv_MinCol - 0.1, hv_MinCol + 0.1);
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs2, ho_LEFT_Line, out ExpTmpOutVar_0);
                    ho_iLINEs2.Dispose();
                    ho_iLINEs2 = ExpTmpOutVar_0;
                }
                //右
                hv_MaxCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MaxCol = hv_Column3.TupleMax()
                        ;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RIGHT_Line.Dispose();
                    HOperatorSet.SelectShapeXld(ho_iLINEs, out ho_RIGHT_Line, "column_points",
                        "and", hv_MaxCol - 0.1, hv_MaxCol + 0.1);
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_iLINEs2, ho_RIGHT_Line, out ExpTmpOutVar_0);
                    ho_iLINEs2.Dispose();
                    ho_iLINEs2 = ExpTmpOutVar_0;
                }


                //分割線段
                //SegmentLength := 300.0
                ho_UP_Lines_Split.Dispose();
                SEGMENT_LINE_BY_LENGTH(ho_UP_Line, out ho_UP_Lines_Split, hv_CutLength);
                ho_BT_Lines_Split.Dispose();
                SEGMENT_LINE_BY_LENGTH(ho_BOT_Line, out ho_BT_Lines_Split, hv_CutLength);
                ho_LEFT_Lines_Split.Dispose();
                SEGMENT_LINE_BY_LENGTH(ho_LEFT_Line, out ho_LEFT_Lines_Split, hv_CutLength);
                ho_RIGHT_Lines_Split.Dispose();
                SEGMENT_LINE_BY_LENGTH(ho_RIGHT_Line, out ho_RIGHT_Lines_Split, hv_CutLength);

                hv_SPLIT_LINEs_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_SPLIT_LINEs_Dict);
                HOperatorSet.SetDictObject(ho_UP_Lines_Split, hv_SPLIT_LINEs_Dict, "up");
                HOperatorSet.SetDictObject(ho_BT_Lines_Split, hv_SPLIT_LINEs_Dict, "bottom");
                HOperatorSet.SetDictObject(ho_LEFT_Lines_Split, hv_SPLIT_LINEs_Dict, "left");
                HOperatorSet.SetDictObject(ho_RIGHT_Lines_Split, hv_SPLIT_LINEs_Dict, "right");


                ho_iLINEs.Dispose();
                ho_Polygen_L.Dispose();
                ho_iLINEs2.Dispose();
                ho_UP_Line.Dispose();
                ho_BOT_Line.Dispose();
                ho_LEFT_Line.Dispose();
                ho_RIGHT_Line.Dispose();
                ho_UP_Lines_Split.Dispose();
                ho_BT_Lines_Split.Dispose();
                ho_LEFT_Lines_Split.Dispose();
                ho_RIGHT_Lines_Split.Dispose();

                hv_ROWsL.Dispose();
                hv_COLsL.Dispose();
                hv_ROWsP.Dispose();
                hv_COLsP.Dispose();
                hv_Area.Dispose();
                hv_Row7.Dispose();
                hv_Column3.Dispose();
                hv_MinRow.Dispose();
                hv_MaxRow.Dispose();
                hv_MinCol.Dispose();
                hv_MaxCol.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_iLINEs.Dispose();
                ho_Polygen_L.Dispose();
                ho_iLINEs2.Dispose();
                ho_UP_Line.Dispose();
                ho_BOT_Line.Dispose();
                ho_LEFT_Line.Dispose();
                ho_RIGHT_Line.Dispose();
                ho_UP_Lines_Split.Dispose();
                ho_BT_Lines_Split.Dispose();
                ho_LEFT_Lines_Split.Dispose();
                ho_RIGHT_Lines_Split.Dispose();

                hv_ROWsL.Dispose();
                hv_COLsL.Dispose();
                hv_ROWsP.Dispose();
                hv_COLsP.Dispose();
                hv_Area.Dispose();
                hv_Row7.Dispose();
                hv_Column3.Dispose();
                hv_MinRow.Dispose();
                hv_MaxRow.Dispose();
                hv_MinCol.Dispose();
                hv_MaxCol.Dispose();

                
            }
        }

        public void DETECT_CHIPPING_FROM_EDGE_CONTRAST(HObject ho_Image, HObject ho_CHIPPING,
            HObject ho_EDGE_ROI, HTuple hv_EdgeDir, HTuple hv_CalcRangeRate, HTuple hv_ContrastThr,
            out HTuple hv_IS_CHIPPING, out HTuple hv_Contrast)
        {




            // Local iconic variables 

            HObject ho_EDGE_ROI_OBJ, ho_EDGE_ROI_Clipped = null;
            HObject ho_EDGE_ROI_BGR = null;

            // Local control variables 

            HTuple hv_RowROI = new HTuple(), hv_ColumnROI = new HTuple();
            HTuple hv_RadiusROI = new HTuple(), hv__Value = new HTuple();
            HTuple hv_OBJ_width = new HTuple(), hv_OBJ_row = new HTuple();
            HTuple hv_OBJ_col = new HTuple(), hv__OBJ_Mean = new HTuple();
            HTuple hv__OBJ_Deviation = new HTuple(), hv__BGR_Mean = new HTuple();
            HTuple hv__BGR_Deviation = new HTuple(), hv_OBJ_height = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_EDGE_ROI_OBJ);
            HOperatorSet.GenEmptyObj(out ho_EDGE_ROI_Clipped);
            HOperatorSet.GenEmptyObj(out ho_EDGE_ROI_BGR);
            hv_IS_CHIPPING = new HTuple();
            hv_Contrast = new HTuple();
            try
            {
                hv_IS_CHIPPING.Dispose();
                hv_IS_CHIPPING = "false";

                hv_RowROI.Dispose(); hv_ColumnROI.Dispose(); hv_RadiusROI.Dispose();
                HOperatorSet.InnerCircle(ho_EDGE_ROI, out hv_RowROI, out hv_ColumnROI, out hv_RadiusROI);
                ho_EDGE_ROI_OBJ.Dispose();
                HOperatorSet.Intersection(ho_EDGE_ROI, ho_CHIPPING, out ho_EDGE_ROI_OBJ);

                //如果在 edge ROI 中佔的 長寬太小，則不判斷
                hv__Value.Dispose();
                HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, (new HTuple("width")).TupleConcat(
                    "height"), out hv__Value);
                if ((int)((new HTuple(((hv__Value.TupleSelect(0))).TupleLess(3))).TupleOr(new HTuple(((hv__Value.TupleSelect(
                    1))).TupleLess(3)))) != 0)
                {
                    ho_EDGE_ROI_OBJ.Dispose();
                    ho_EDGE_ROI_Clipped.Dispose();
                    ho_EDGE_ROI_BGR.Dispose();

                    hv_RowROI.Dispose();
                    hv_ColumnROI.Dispose();
                    hv_RadiusROI.Dispose();
                    hv__Value.Dispose();
                    hv_OBJ_width.Dispose();
                    hv_OBJ_row.Dispose();
                    hv_OBJ_col.Dispose();
                    hv__OBJ_Mean.Dispose();
                    hv__OBJ_Deviation.Dispose();
                    hv__BGR_Mean.Dispose();
                    hv__BGR_Deviation.Dispose();
                    hv_OBJ_height.Dispose();

                    return;
                }

                if ((int)((new HTuple(hv_EdgeDir.TupleEqual("up"))).TupleOr(new HTuple(hv_EdgeDir.TupleEqual(
                    "bottom")))) != 0)
                {
                    hv_OBJ_width.Dispose();
                    HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, "width", out hv_OBJ_width);
                    hv_OBJ_row.Dispose();
                    HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, "row", out hv_OBJ_row);
                    hv_OBJ_col.Dispose();
                    HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, "column", out hv_OBJ_col);
                    //(不能太大，避免範圍內有其它缺口，使對比提高)
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_EDGE_ROI_Clipped.Dispose();
                        HOperatorSet.ClipRegion(ho_EDGE_ROI, out ho_EDGE_ROI_Clipped, hv_OBJ_row - hv_RadiusROI,
                            hv_OBJ_col - (hv_OBJ_width * hv_CalcRangeRate), hv_OBJ_row + hv_RadiusROI,
                            hv_OBJ_col + (hv_OBJ_width * hv_CalcRangeRate));
                    }

                    //和 edge 背景比較 平均灰階
                    ho_EDGE_ROI_BGR.Dispose();
                    HOperatorSet.Difference(ho_EDGE_ROI_Clipped, ho_EDGE_ROI_OBJ, out ho_EDGE_ROI_BGR
                        );
                    hv__OBJ_Mean.Dispose(); hv__OBJ_Deviation.Dispose();
                    HOperatorSet.Intensity(ho_EDGE_ROI_OBJ, ho_Image, out hv__OBJ_Mean, out hv__OBJ_Deviation);
                    hv__BGR_Mean.Dispose(); hv__BGR_Deviation.Dispose();
                    HOperatorSet.Intensity(ho_EDGE_ROI_BGR, ho_Image, out hv__BGR_Mean, out hv__BGR_Deviation);

                    hv_Contrast.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Contrast = hv__OBJ_Mean - hv__BGR_Mean;
                    }



                    //reduce_domain (Image, EDGE_ROI_Clipped, ImageReduced)
                    //binary_threshold (ImageReduced, LIGHT_Region, 'max_separability', 'light', UsedThreshold)
                    //difference (EDGE_ROI_Clipped, LIGHT_Region, DARK_Region)

                    //intensity (LIGHT_Region, Image, Mean1, Deviation1)
                    //intensity (DARK_Region, Image, Mean1, Deviation1)

                    //intensity (EDGE_ROI_Clipped, Image, Mean, Deviation)
                    //if (Deviation > ContrastThr)
                    //IS_CHIPPING := 'true'
                    //endif

                    //cooc_feature_image (EDGE_ROI_Clipped, Image, 6, 0, Energy, Correlation, Homogeneity, Contrast)
                    //if (Contrast > ContrastThr)
                    //IS_CHIPPING := 'true'
                    //endif
                }
                else
                {
                    hv_OBJ_height.Dispose();
                    HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, "height", out hv_OBJ_height);
                    hv_OBJ_row.Dispose();
                    HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, "row", out hv_OBJ_row);
                    hv_OBJ_col.Dispose();
                    HOperatorSet.RegionFeatures(ho_EDGE_ROI_OBJ, "column", out hv_OBJ_col);
                    //(不能太大，避免範圍內有其它缺口，使對比提高)
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_EDGE_ROI_Clipped.Dispose();
                        HOperatorSet.ClipRegion(ho_EDGE_ROI, out ho_EDGE_ROI_Clipped, hv_OBJ_row - (hv_OBJ_height * hv_CalcRangeRate),
                            hv_OBJ_col - hv_RadiusROI, hv_OBJ_row + (hv_OBJ_height * hv_CalcRangeRate),
                            hv_OBJ_col + hv_RadiusROI);
                    }

                    //和 edge 背景比較 平均灰階
                    ho_EDGE_ROI_BGR.Dispose();
                    HOperatorSet.Difference(ho_EDGE_ROI_Clipped, ho_EDGE_ROI_OBJ, out ho_EDGE_ROI_BGR
                        );
                    hv__OBJ_Mean.Dispose(); hv__OBJ_Deviation.Dispose();
                    HOperatorSet.Intensity(ho_EDGE_ROI_OBJ, ho_Image, out hv__OBJ_Mean, out hv__OBJ_Deviation);
                    hv__BGR_Mean.Dispose(); hv__BGR_Deviation.Dispose();
                    HOperatorSet.Intensity(ho_EDGE_ROI_BGR, ho_Image, out hv__BGR_Mean, out hv__BGR_Deviation);

                    hv_Contrast.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Contrast = hv__OBJ_Mean - hv__BGR_Mean;
                    }

                    //intensity (EDGE_ROI_Clipped, Image, Mean, Deviation)
                    //if (Deviation > ContrastThr)
                    //IS_CHIPPING := 'true'
                    //endif

                    //cooc_feature_image (EDGE_ROI_Clipped, Image, 6, 0, Energy, Correlation, Homogeneity, Contrast)
                    //if (Contrast > ContrastThr)
                    //IS_CHIPPING := 'true'
                    //endif

                }

                if ((int)(new HTuple(hv_Contrast.TupleLessEqual(0))) != 0)
                {
                    hv_IS_CHIPPING.Dispose();
                    hv_IS_CHIPPING = "false";
                    ho_EDGE_ROI_OBJ.Dispose();
                    ho_EDGE_ROI_Clipped.Dispose();
                    ho_EDGE_ROI_BGR.Dispose();

                    hv_RowROI.Dispose();
                    hv_ColumnROI.Dispose();
                    hv_RadiusROI.Dispose();
                    hv__Value.Dispose();
                    hv_OBJ_width.Dispose();
                    hv_OBJ_row.Dispose();
                    hv_OBJ_col.Dispose();
                    hv__OBJ_Mean.Dispose();
                    hv__OBJ_Deviation.Dispose();
                    hv__BGR_Mean.Dispose();
                    hv__BGR_Deviation.Dispose();
                    hv_OBJ_height.Dispose();

                    return;
                }

                if ((int)(new HTuple(hv_Contrast.TupleGreater(hv_ContrastThr))) != 0)
                {
                    hv_IS_CHIPPING.Dispose();
                    hv_IS_CHIPPING = "true";
                }

                ho_EDGE_ROI_OBJ.Dispose();
                ho_EDGE_ROI_Clipped.Dispose();
                ho_EDGE_ROI_BGR.Dispose();

                hv_RowROI.Dispose();
                hv_ColumnROI.Dispose();
                hv_RadiusROI.Dispose();
                hv__Value.Dispose();
                hv_OBJ_width.Dispose();
                hv_OBJ_row.Dispose();
                hv_OBJ_col.Dispose();
                hv__OBJ_Mean.Dispose();
                hv__OBJ_Deviation.Dispose();
                hv__BGR_Mean.Dispose();
                hv__BGR_Deviation.Dispose();
                hv_OBJ_height.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_EDGE_ROI_OBJ.Dispose();
                ho_EDGE_ROI_Clipped.Dispose();
                ho_EDGE_ROI_BGR.Dispose();

                hv_RowROI.Dispose();
                hv_ColumnROI.Dispose();
                hv_RadiusROI.Dispose();
                hv__Value.Dispose();
                hv_OBJ_width.Dispose();
                hv_OBJ_row.Dispose();
                hv_OBJ_col.Dispose();
                hv__OBJ_Mean.Dispose();
                hv__OBJ_Deviation.Dispose();
                hv__BGR_Mean.Dispose();
                hv__BGR_Deviation.Dispose();
                hv_OBJ_height.Dispose();

                
            }
        }

        public void DETECT_CHIPPING_REGION(HObject ho_Image, HObject ho_EDGE_Line1, HObject ho_EDGE_Line2,
            out HObject ho_CHIPPING_REGION, out HObject ho_ROI, HTuple hv_DetectDir)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho__CONN_L1 = null, ho__CONN_L2 = null;
            HObject ho_ROi_Temp_Xld = null, ho_ROi_Union_Xld = null, ho_ROi_Crop_Xld = null;
            HObject ho_ROi_Xld = null, ho_ImageReduced, ho_EdgeAmplitude = null;
            HObject ho_Sobel_Region_L, ho_Sobel_Region_R, ho_Sobel_Region;
            HObject ho_RegionClosing, ho_ConnectedRegions, ho_CHIPPING_C1;
            HObject ho__CONN_L1_REGION, ho__CONN_L2_REGION, ho__CONN_L1_REGION_Dilation;
            HObject ho__CONN_L2_REGION_Dilation, ho__CONN_UNION, ho_CHIPPING_C2 = null;
            HObject ho_RegionIntersection = null;

            // Local control variables 

            HTuple hv_ROWsL1 = new HTuple(), hv_COLsL1 = new HTuple();
            HTuple hv_ROWsL2 = new HTuple(), hv_COLsL2 = new HTuple();
            HTuple hv_r1sidx = new HTuple(), hv_r2sidx = new HTuple();
            HTuple hv_BeginRowE1 = new HTuple(), hv_BeginColE1 = new HTuple();
            HTuple hv_EndRowE1 = new HTuple(), hv_EndColE1 = new HTuple();
            HTuple hv_BeginRowE2 = new HTuple(), hv_BeginColE2 = new HTuple();
            HTuple hv_EndRowE2 = new HTuple(), hv_EndColE2 = new HTuple();
            HTuple hv_ROWsCropT = new HTuple(), hv_ROWsCropB = new HTuple();
            HTuple hv_c1sidx = new HTuple(), hv_c2sidx = new HTuple();
            HTuple hv_COLsCropL = new HTuple(), hv_COLsCropR = new HTuple();
            HTuple hv_Number = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Value = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_ROI);
            HOperatorSet.GenEmptyObj(out ho__CONN_L1);
            HOperatorSet.GenEmptyObj(out ho__CONN_L2);
            HOperatorSet.GenEmptyObj(out ho_ROi_Temp_Xld);
            HOperatorSet.GenEmptyObj(out ho_ROi_Union_Xld);
            HOperatorSet.GenEmptyObj(out ho_ROi_Crop_Xld);
            HOperatorSet.GenEmptyObj(out ho_ROi_Xld);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_EdgeAmplitude);
            HOperatorSet.GenEmptyObj(out ho_Sobel_Region_L);
            HOperatorSet.GenEmptyObj(out ho_Sobel_Region_R);
            HOperatorSet.GenEmptyObj(out ho_Sobel_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C1);
            HOperatorSet.GenEmptyObj(out ho__CONN_L1_REGION);
            HOperatorSet.GenEmptyObj(out ho__CONN_L2_REGION);
            HOperatorSet.GenEmptyObj(out ho__CONN_L1_REGION_Dilation);
            HOperatorSet.GenEmptyObj(out ho__CONN_L2_REGION_Dilation);
            HOperatorSet.GenEmptyObj(out ho__CONN_UNION);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C2);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            try
            {
                //* AA 區
                //edge12

                hv_ROWsL1.Dispose(); hv_COLsL1.Dispose();
                HOperatorSet.GetContourXld(ho_EDGE_Line1, out hv_ROWsL1, out hv_COLsL1);
                hv_ROWsL2.Dispose(); hv_COLsL2.Dispose();
                HOperatorSet.GetContourXld(ho_EDGE_Line2, out hv_ROWsL2, out hv_COLsL2);

                if ((int)(new HTuple(hv_DetectDir.TupleEqual("vertical"))) != 0)
                {
                    hv_r1sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_ROWsL1, out hv_r1sidx);
                    hv_r2sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_ROWsL2, out hv_r2sidx);

                    //產生 直線 封閉 邊緣線，構成 ROI
                    //邊線1
                    hv_BeginRowE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowE1 = hv_ROWsL1.TupleSelect(
                            hv_r1sidx.TupleSelect(0));
                    }
                    hv_BeginColE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColE1 = hv_COLsL1.TupleSelect(
                            hv_r1sidx.TupleSelect(0));
                    }
                    hv_EndRowE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowE1 = hv_ROWsL1.TupleSelect(
                            hv_r1sidx.TupleSelect((new HTuple(hv_r1sidx.TupleLength())) - 1));
                    }
                    hv_EndColE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColE1 = hv_COLsL1.TupleSelect(
                            hv_r1sidx.TupleSelect((new HTuple(hv_r1sidx.TupleLength())) - 1));
                    }
                    //邊線2
                    hv_BeginRowE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowE2 = hv_ROWsL2.TupleSelect(
                            hv_r2sidx.TupleSelect(0));
                    }
                    hv_BeginColE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColE2 = hv_COLsL2.TupleSelect(
                            hv_r2sidx.TupleSelect(0));
                    }
                    hv_EndRowE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowE2 = hv_ROWsL2.TupleSelect(
                            hv_r2sidx.TupleSelect((new HTuple(hv_r2sidx.TupleLength())) - 1));
                    }
                    hv_EndColE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColE2 = hv_COLsL2.TupleSelect(
                            hv_r2sidx.TupleSelect((new HTuple(hv_r2sidx.TupleLength())) - 1));
                    }
                    //計算短邊 Column 座標
                    hv_ROWsCropT.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ROWsCropT = hv_BeginRowE1.TupleMax2(
                            hv_BeginRowE2);
                    }
                    hv_ROWsCropB.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ROWsCropB = hv_EndRowE1.TupleMin2(
                            hv_EndRowE2);
                    }

                    //產生封閉輪廓
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__CONN_L1.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho__CONN_L1, hv_ROWsCropT.TupleConcat(
                            hv_ROWsCropT), hv_BeginColE1.TupleConcat(hv_BeginColE2));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__CONN_L2.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho__CONN_L2, hv_ROWsCropB.TupleConcat(
                            hv_ROWsCropB), hv_EndColE1.TupleConcat(hv_EndColE2));
                    }
                    ho_ROi_Temp_Xld.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_ROi_Temp_Xld);
                    ho_ROi_Temp_Xld.Dispose();
                    HOperatorSet.ConcatObj(ho_EDGE_Line1, ho_EDGE_Line2, out ho_ROi_Temp_Xld);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_ROi_Temp_Xld, ho__CONN_L1, out ExpTmpOutVar_0);
                        ho_ROi_Temp_Xld.Dispose();
                        ho_ROi_Temp_Xld = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_ROi_Temp_Xld, ho__CONN_L2, out ExpTmpOutVar_0);
                        ho_ROi_Temp_Xld.Dispose();
                        ho_ROi_Temp_Xld = ExpTmpOutVar_0;
                    }
                    ho_ROi_Union_Xld.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_ROi_Temp_Xld, out ho_ROi_Union_Xld,
                        10, 10, "attr_keep");
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ROi_Crop_Xld.Dispose();
                        HOperatorSet.CropContoursXld(ho_ROi_Union_Xld, out ho_ROi_Crop_Xld, hv_ROWsCropT,
                            hv_BeginColE1 - 100, hv_ROWsCropB, hv_EndColE2 + 100, "true");
                    }
                    ho_ROi_Xld.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_ROi_Crop_Xld, out ho_ROi_Xld, 10,
                        10, "attr_keep");
                }
                else
                {
                    hv_c1sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_COLsL1, out hv_c1sidx);
                    hv_c2sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_COLsL2, out hv_c2sidx);

                    //產生 直線 封閉 邊緣線，構成 ROI
                    //邊線1
                    hv_BeginRowE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowE1 = hv_ROWsL1.TupleSelect(
                            hv_c1sidx.TupleSelect(0));
                    }
                    hv_BeginColE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColE1 = hv_COLsL1.TupleSelect(
                            hv_c1sidx.TupleSelect(0));
                    }
                    hv_EndRowE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowE1 = hv_ROWsL1.TupleSelect(
                            hv_c1sidx.TupleSelect((new HTuple(hv_c1sidx.TupleLength())) - 1));
                    }
                    hv_EndColE1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColE1 = hv_COLsL1.TupleSelect(
                            hv_c1sidx.TupleSelect((new HTuple(hv_c1sidx.TupleLength())) - 1));
                    }
                    //邊線2
                    hv_BeginRowE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowE2 = hv_ROWsL2.TupleSelect(
                            hv_c2sidx.TupleSelect(0));
                    }
                    hv_BeginColE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColE2 = hv_COLsL2.TupleSelect(
                            hv_c2sidx.TupleSelect(0));
                    }
                    hv_EndRowE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowE2 = hv_ROWsL2.TupleSelect(
                            hv_c2sidx.TupleSelect((new HTuple(hv_c2sidx.TupleLength())) - 1));
                    }
                    hv_EndColE2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColE2 = hv_COLsL2.TupleSelect(
                            hv_c2sidx.TupleSelect((new HTuple(hv_c2sidx.TupleLength())) - 1));
                    }
                    //計算短邊 Column 座標
                    hv_COLsCropL.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_COLsCropL = hv_BeginColE1.TupleMax2(
                            hv_BeginColE2);
                    }
                    hv_COLsCropR.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_COLsCropR = hv_EndColE1.TupleMin2(
                            hv_EndColE2);
                    }

                    //產生封閉輪廓
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__CONN_L1.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho__CONN_L1, hv_BeginRowE1.TupleConcat(
                            hv_BeginRowE2), hv_BeginColE1.TupleConcat(hv_BeginColE2));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__CONN_L2.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho__CONN_L2, hv_EndRowE1.TupleConcat(
                            hv_EndRowE2), hv_EndColE1.TupleConcat(hv_EndColE2));
                    }
                    ho_ROi_Temp_Xld.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_ROi_Temp_Xld);
                    ho_ROi_Temp_Xld.Dispose();
                    HOperatorSet.ConcatObj(ho_EDGE_Line1, ho_EDGE_Line2, out ho_ROi_Temp_Xld);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_ROi_Temp_Xld, ho__CONN_L1, out ExpTmpOutVar_0);
                        ho_ROi_Temp_Xld.Dispose();
                        ho_ROi_Temp_Xld = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_ROi_Temp_Xld, ho__CONN_L2, out ExpTmpOutVar_0);
                        ho_ROi_Temp_Xld.Dispose();
                        ho_ROi_Temp_Xld = ExpTmpOutVar_0;
                    }
                    ho_ROi_Union_Xld.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_ROi_Temp_Xld, out ho_ROi_Union_Xld,
                        10, 10, "attr_keep");
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ROi_Crop_Xld.Dispose();
                        HOperatorSet.CropContoursXld(ho_ROi_Union_Xld, out ho_ROi_Crop_Xld, hv_BeginRowE1 - 100,
                            hv_COLsCropL, hv_BeginRowE2 + 100, hv_COLsCropR, "true");
                    }
                    ho_ROi_Xld.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_ROi_Crop_Xld, out ho_ROi_Xld, 10,
                        10, "attr_keep");
                }

                ho_ROI.Dispose();
                HOperatorSet.GenRegionContourXld(ho_ROi_Xld, out ho_ROI, "filled");
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);

                if ((int)(new HTuple(hv_DetectDir.TupleEqual("vertical"))) != 0)
                {
                    ho_EdgeAmplitude.Dispose();
                    HOperatorSet.SobelAmp(ho_ImageReduced, out ho_EdgeAmplitude, "y", 5);
                    //sobel_amp (ImageReduced, EdgeAmplitude, 'y_binomial', 7)
                }
                else
                {
                    ho_EdgeAmplitude.Dispose();
                    HOperatorSet.SobelAmp(ho_ImageReduced, out ho_EdgeAmplitude, "x", 5);
                    //sobel_amp (ImageReduced, EdgeAmplitude, 'sum_abs', 5)
                }

                ho_Sobel_Region_L.Dispose();
                HOperatorSet.Threshold(ho_EdgeAmplitude, out ho_Sobel_Region_L, 35, 255);
                ho_Sobel_Region_R.Dispose();
                HOperatorSet.Threshold(ho_EdgeAmplitude, out ho_Sobel_Region_R, -255, -35);

                ho_Sobel_Region.Dispose();
                HOperatorSet.Union2(ho_Sobel_Region_L, ho_Sobel_Region_R, out ho_Sobel_Region
                    );
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_Sobel_Region, out ho_RegionClosing, 7, 7);

                //* 濾除
                //1.高度 和 寬度 只有 1 的 chipping
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions);
                ho_CHIPPING_C1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_CHIPPING_C1, (new HTuple("width")).TupleConcat(
                    "height"), "and", (new HTuple(2)).TupleConcat(2), (new HTuple(9e9)).TupleConcat(
                    9e9));
                //union1 (SelectedRegions, RegionUnion)
                //copy_obj (RegionUnion, CHIPPING_TEMP1_REGION, 1, -1)

                //2.缺口 不和 邊緣線 的 連接線 重疊 (因為在 邊緣 容易 "抵到" 另一側的 邊緣亮線，易誤捉缺口 )
                ho__CONN_L1_REGION.Dispose();
                HOperatorSet.GenRegionContourXld(ho__CONN_L1, out ho__CONN_L1_REGION, "filled");
                ho__CONN_L2_REGION.Dispose();
                HOperatorSet.GenRegionContourXld(ho__CONN_L2, out ho__CONN_L2_REGION, "filled");
                ho__CONN_L1_REGION_Dilation.Dispose();
                HOperatorSet.DilationRectangle1(ho__CONN_L1_REGION, out ho__CONN_L1_REGION_Dilation,
                    5, 5);
                ho__CONN_L2_REGION_Dilation.Dispose();
                HOperatorSet.DilationRectangle1(ho__CONN_L2_REGION, out ho__CONN_L2_REGION_Dilation,
                    5, 5);
                ho__CONN_UNION.Dispose();
                HOperatorSet.Union2(ho__CONN_L1_REGION_Dilation, ho__CONN_L2_REGION_Dilation,
                    out ho__CONN_UNION);

                ho_CHIPPING_REGION.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_REGION);
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_CHIPPING_C1, out hv_Number);
                HTuple end_val99 = hv_Number;
                HTuple step_val99 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val99, step_val99); hv_Index = hv_Index.TupleAdd(step_val99))
                {
                    ho_CHIPPING_C2.Dispose();
                    HOperatorSet.SelectObj(ho_CHIPPING_C1, out ho_CHIPPING_C2, hv_Index);
                    ho_RegionIntersection.Dispose();
                    HOperatorSet.Intersection(ho__CONN_UNION, ho_CHIPPING_C2, out ho_RegionIntersection
                        );
                    hv_Value.Dispose();
                    HOperatorSet.RegionFeatures(ho_RegionIntersection, "area", out hv_Value);

                    if ((int)(new HTuple(((hv_Value.TupleSelect(0))).TupleGreater(0))) != 0)
                    {
                        continue;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_CHIPPING_REGION, ho_CHIPPING_C2, out ExpTmpOutVar_0
                            );
                        ho_CHIPPING_REGION.Dispose();
                        ho_CHIPPING_REGION = ExpTmpOutVar_0;
                    }
                }

                ho__CONN_L1.Dispose();
                ho__CONN_L2.Dispose();
                ho_ROi_Temp_Xld.Dispose();
                ho_ROi_Union_Xld.Dispose();
                ho_ROi_Crop_Xld.Dispose();
                ho_ROi_Xld.Dispose();
                ho_ImageReduced.Dispose();
                ho_EdgeAmplitude.Dispose();
                ho_Sobel_Region_L.Dispose();
                ho_Sobel_Region_R.Dispose();
                ho_Sobel_Region.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho__CONN_L1_REGION.Dispose();
                ho__CONN_L2_REGION.Dispose();
                ho__CONN_L1_REGION_Dilation.Dispose();
                ho__CONN_L2_REGION_Dilation.Dispose();
                ho__CONN_UNION.Dispose();
                ho_CHIPPING_C2.Dispose();
                ho_RegionIntersection.Dispose();

                hv_ROWsL1.Dispose();
                hv_COLsL1.Dispose();
                hv_ROWsL2.Dispose();
                hv_COLsL2.Dispose();
                hv_r1sidx.Dispose();
                hv_r2sidx.Dispose();
                hv_BeginRowE1.Dispose();
                hv_BeginColE1.Dispose();
                hv_EndRowE1.Dispose();
                hv_EndColE1.Dispose();
                hv_BeginRowE2.Dispose();
                hv_BeginColE2.Dispose();
                hv_EndRowE2.Dispose();
                hv_EndColE2.Dispose();
                hv_ROWsCropT.Dispose();
                hv_ROWsCropB.Dispose();
                hv_c1sidx.Dispose();
                hv_c2sidx.Dispose();
                hv_COLsCropL.Dispose();
                hv_COLsCropR.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Value.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__CONN_L1.Dispose();
                ho__CONN_L2.Dispose();
                ho_ROi_Temp_Xld.Dispose();
                ho_ROi_Union_Xld.Dispose();
                ho_ROi_Crop_Xld.Dispose();
                ho_ROi_Xld.Dispose();
                ho_ImageReduced.Dispose();
                ho_EdgeAmplitude.Dispose();
                ho_Sobel_Region_L.Dispose();
                ho_Sobel_Region_R.Dispose();
                ho_Sobel_Region.Dispose();
                ho_RegionClosing.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho__CONN_L1_REGION.Dispose();
                ho__CONN_L2_REGION.Dispose();
                ho__CONN_L1_REGION_Dilation.Dispose();
                ho__CONN_L2_REGION_Dilation.Dispose();
                ho__CONN_UNION.Dispose();
                ho_CHIPPING_C2.Dispose();
                ho_RegionIntersection.Dispose();

                hv_ROWsL1.Dispose();
                hv_COLsL1.Dispose();
                hv_ROWsL2.Dispose();
                hv_COLsL2.Dispose();
                hv_r1sidx.Dispose();
                hv_r2sidx.Dispose();
                hv_BeginRowE1.Dispose();
                hv_BeginColE1.Dispose();
                hv_EndRowE1.Dispose();
                hv_EndColE1.Dispose();
                hv_BeginRowE2.Dispose();
                hv_BeginColE2.Dispose();
                hv_EndRowE2.Dispose();
                hv_EndColE2.Dispose();
                hv_ROWsCropT.Dispose();
                hv_ROWsCropB.Dispose();
                hv_c1sidx.Dispose();
                hv_c2sidx.Dispose();
                hv_COLsCropL.Dispose();
                hv_COLsCropR.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Value.Dispose();

                
            }
        }

        public void DETECT_PANEL_BARCODE(HObject ho_Image, HObject ho_PANEL_AA_Xld, HObject ho_PANEL_PCB_Xld,
            HTuple hv_ParamsDict, out HTuple hv_BARCODE_RESULT_Dict, out HTuple hv_COMPARE_RESULT)
        {




            // Local iconic variables 

            HObject ho_PANEL_AA_REGION, ho__1D_Symbo_XLD;
            HObject ho_PANEL_PCB_REGION, ho_PANEL_PCB_REGION_Union;
            HObject ho__2D_Symbo_XLD;

            // Local control variables 

            HTuple hv_JudgeDict = new HTuple(), hv_is_barcode_compare = new HTuple();
            HTuple hv__1D_BARCODE_String = new HTuple(), hv__2D_BARCODE_String = new HTuple();
            HTuple hv_MSecond = new HTuple(), hv_Second = new HTuple();
            HTuple hv_Minute = new HTuple(), hv_Hour = new HTuple();
            HTuple hv_Day = new HTuple(), hv_YDay = new HTuple(), hv_Month = new HTuple();
            HTuple hv_Year = new HTuple(), hv_IS_1D_BARCODE_RESULT = new HTuple();
            HTuple hv_IS_2D_BARCODE_RESULT = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_REGION);
            HOperatorSet.GenEmptyObj(out ho__1D_Symbo_XLD);
            HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_REGION);
            HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_REGION_Union);
            HOperatorSet.GenEmptyObj(out ho__2D_Symbo_XLD);
            hv_BARCODE_RESULT_Dict = new HTuple();
            hv_COMPARE_RESULT = new HTuple();
            try
            {

                hv_JudgeDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "JudgeDict", out hv_JudgeDict);
                hv_is_barcode_compare.Dispose();
                HOperatorSet.GetDictTuple(hv_JudgeDict, "is_barcode_compare", out hv_is_barcode_compare);


                //* 讀取 1D 條碼
                ho_PANEL_AA_REGION.Dispose();
                HOperatorSet.GenRegionContourXld(ho_PANEL_AA_Xld, out ho_PANEL_AA_REGION, "filled");
                ho__1D_Symbo_XLD.Dispose(); hv__1D_BARCODE_String.Dispose();
                FIND_1D_BARCODE(ho_Image, ho_PANEL_AA_REGION, out ho__1D_Symbo_XLD, out hv__1D_BARCODE_String);

                //* 讀取 2D 條碼
                ho_PANEL_PCB_REGION.Dispose();
                HOperatorSet.GenRegionContourXld(ho_PANEL_PCB_Xld, out ho_PANEL_PCB_REGION,
                    "filled");
                ho_PANEL_PCB_REGION_Union.Dispose();
                HOperatorSet.Union1(ho_PANEL_PCB_REGION, out ho_PANEL_PCB_REGION_Union);
                ho__2D_Symbo_XLD.Dispose(); hv__2D_BARCODE_String.Dispose();
                FIND_2D_BARCODE(ho_Image, ho_PANEL_PCB_REGION_Union, out ho__2D_Symbo_XLD,
                    out hv__2D_BARCODE_String);

                //* 記錄是否讀取成功（如果失敗，則代入時間）
                hv_MSecond.Dispose(); hv_Second.Dispose(); hv_Minute.Dispose(); hv_Hour.Dispose(); hv_Day.Dispose(); hv_YDay.Dispose(); hv_Month.Dispose(); hv_Year.Dispose();
                HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute, out hv_Hour,
                    out hv_Day, out hv_YDay, out hv_Month, out hv_Year);

                hv_IS_1D_BARCODE_RESULT.Dispose();
                hv_IS_1D_BARCODE_RESULT = 1;
                if ((int)(new HTuple((new HTuple(hv__1D_BARCODE_String.TupleLength())).TupleLessEqual(
                    0))) != 0)
                {
                    hv_IS_1D_BARCODE_RESULT.Dispose();
                    hv_IS_1D_BARCODE_RESULT = 0;
                    hv__1D_BARCODE_String.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv__1D_BARCODE_String = ((((((hv_Year.TupleString(
                            ".4")) + (hv_Month.TupleString(".2"))) + (hv_Day.TupleString(".2"))) + "_") + (hv_Hour.TupleString(
                            ".2"))) + (hv_Minute.TupleString(".2"))) + (hv_Second.TupleString(".2"));
                    }
                }

                hv_IS_2D_BARCODE_RESULT.Dispose();
                hv_IS_2D_BARCODE_RESULT = 1;
                if ((int)(new HTuple((new HTuple(hv__2D_BARCODE_String.TupleLength())).TupleLessEqual(
                    0))) != 0)
                {
                    hv_IS_2D_BARCODE_RESULT.Dispose();
                    hv_IS_2D_BARCODE_RESULT = 0;
                    //避免 NULL
                    hv__2D_BARCODE_String.Dispose();
                    hv__2D_BARCODE_String = "";
                }

                //* 輸出結果
                hv_BARCODE_RESULT_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_BARCODE_RESULT_Dict);
                //1d
                HOperatorSet.SetDictTuple(hv_BARCODE_RESULT_Dict, "1d_barcode_result", hv_IS_1D_BARCODE_RESULT);
                HOperatorSet.SetDictTuple(hv_BARCODE_RESULT_Dict, "1d_barcode_string", hv__1D_BARCODE_String);
                HOperatorSet.SetDictObject(ho__1D_Symbo_XLD, hv_BARCODE_RESULT_Dict, "1d_barcode_symbo_xld");
                //2d
                HOperatorSet.SetDictTuple(hv_BARCODE_RESULT_Dict, "2d_barcode_result", hv_IS_2D_BARCODE_RESULT);
                HOperatorSet.SetDictTuple(hv_BARCODE_RESULT_Dict, "2d_barcode_string", hv__2D_BARCODE_String);
                HOperatorSet.SetDictObject(ho__2D_Symbo_XLD, hv_BARCODE_RESULT_Dict, "2d_barcode_symbo_xld");


                //* 比較 1D 和 2D 條碼 對應
                hv_COMPARE_RESULT.Dispose();
                hv_COMPARE_RESULT = 0;
                if ((int)((new HTuple(hv_is_barcode_compare.TupleEqual(0))).TupleOr((new HTuple((new HTuple(hv_IS_1D_BARCODE_RESULT.TupleEqual(
                    1))).TupleAnd(new HTuple(hv_IS_2D_BARCODE_RESULT.TupleEqual(1))))).TupleAnd(
                    new HTuple(((hv__2D_BARCODE_String.TupleStrstr(hv__1D_BARCODE_String))).TupleGreaterEqual(
                    0))))) != 0)
                {
                    hv_COMPARE_RESULT.Dispose();
                    hv_COMPARE_RESULT = 1;
                }


                ho_PANEL_AA_REGION.Dispose();
                ho__1D_Symbo_XLD.Dispose();
                ho_PANEL_PCB_REGION.Dispose();
                ho_PANEL_PCB_REGION_Union.Dispose();
                ho__2D_Symbo_XLD.Dispose();

                hv_JudgeDict.Dispose();
                hv_is_barcode_compare.Dispose();
                hv__1D_BARCODE_String.Dispose();
                hv__2D_BARCODE_String.Dispose();
                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_IS_1D_BARCODE_RESULT.Dispose();
                hv_IS_2D_BARCODE_RESULT.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_PANEL_AA_REGION.Dispose();
                ho__1D_Symbo_XLD.Dispose();
                ho_PANEL_PCB_REGION.Dispose();
                ho_PANEL_PCB_REGION_Union.Dispose();
                ho__2D_Symbo_XLD.Dispose();

                hv_JudgeDict.Dispose();
                hv_is_barcode_compare.Dispose();
                hv__1D_BARCODE_String.Dispose();
                hv__2D_BARCODE_String.Dispose();
                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_IS_1D_BARCODE_RESULT.Dispose();
                hv_IS_2D_BARCODE_RESULT.Dispose();

                
            }
        }

        public void DISPLAY_CHIPPING_DETECT_RESULT(HObject ho_Image, HTuple hv_Draw_Line_Width,
            HTuple hv_WindowHandle, HTuple hv_ParamsDict, HTuple hv_PANEL_LINEs_ALL_Dict,
            HTuple hv_BARCODE_RESULT_Dict, HTuple hv_RESULT)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho__1D_Symbo_XLD, ho__2D_Symbo_XLD;
            HObject ho_PANEL_SIDE_OK, ho_PANEL_SIDE_NG, ho_CHIPPING_DISP_OBJ;
            HObject ho_CHIPPING_MARKER_DISP_OBJ, ho_COF_DISP_OBJ, ho_PCB_DISP_OBJ;
            HObject ho_COF_REGION = null, ho_PCB_REGION = null, ho__SIDE_OBJECT = null;
            HObject ho__SIDE_CHIPPING = null, ho_CHIPPING_OBJ = null, ho_NG_Marker = null;

            // Local control variables 

            HTuple hv_SystemDict = new HTuple(), hv_pixel_size = new HTuple();
            HTuple hv__PIXEL_SIZE = new HTuple(), hv_Width = new HTuple();
            HTuple hv_Height = new HTuple(), hv_Font = new HTuple();
            HTuple hv_GenParamValue = new HTuple(), hv_Length = new HTuple();
            HTuple hv__1D_BARCODE_String = new HTuple(), hv__2D_BARCODE_String = new HTuple();
            HTuple hv_Index = new HTuple(), hv_ParamsName = new HTuple();
            HTuple hv_side_name_pos = new HTuple(), hv_Substring = new HTuple();
            HTuple hv_resultName = new HTuple(), hv__side_result = new HTuple();
            HTuple hv_edgeName = new HTuple(), hv_Number = new HTuple();
            HTuple hv_Index1 = new HTuple(), hv_Ratio = new HTuple();
            HTuple hv_Area = new HTuple(), hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_PointOrder = new HTuple(), hv_OBJ_pixel_Height = new HTuple();
            HTuple hv_OBJ_pixel_Width = new HTuple(), hv_CHIPPING_OBJ_Ratio = new HTuple();
            HTuple hv_OBJ_mm_Width = new HTuple(), hv_OBJ_mm_Height = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho__1D_Symbo_XLD);
            HOperatorSet.GenEmptyObj(out ho__2D_Symbo_XLD);
            HOperatorSet.GenEmptyObj(out ho_PANEL_SIDE_OK);
            HOperatorSet.GenEmptyObj(out ho_PANEL_SIDE_NG);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_DISP_OBJ);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_MARKER_DISP_OBJ);
            HOperatorSet.GenEmptyObj(out ho_COF_DISP_OBJ);
            HOperatorSet.GenEmptyObj(out ho_PCB_DISP_OBJ);
            HOperatorSet.GenEmptyObj(out ho_COF_REGION);
            HOperatorSet.GenEmptyObj(out ho_PCB_REGION);
            HOperatorSet.GenEmptyObj(out ho__SIDE_OBJECT);
            HOperatorSet.GenEmptyObj(out ho__SIDE_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_OBJ);
            HOperatorSet.GenEmptyObj(out ho_NG_Marker);
            try
            {
                hv_SystemDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "SystemDict", out hv_SystemDict);
                hv_pixel_size.Dispose();
                HOperatorSet.GetDictTuple(hv_SystemDict, "pixel_size", out hv_pixel_size);

                hv__PIXEL_SIZE.Dispose();
                hv__PIXEL_SIZE = new HTuple(hv_pixel_size);

                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                hv_Font.Dispose();
                HOperatorSet.QueryFont(hv_WindowHandle, out hv_Font);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetFont(hv_WindowHandle, (hv_Font.TupleSelect(0)) + "-16");
                }
                //set_font (WindowHandle, Font[0] + '-Bold-16')
                HDevWindowStack.SetActive(hv_WindowHandle);
                if (HDevWindowStack.IsOpen())
                {
                    //dev_clear_window ()
                }
                if (HDevWindowStack.IsOpen())
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.SetPart(HDevWindowStack.GetActive(), 0, 0, hv_Height - 1, hv_Width - 1);
                    }
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_Image, HDevWindowStack.GetActive());
                }

                hv_GenParamValue.Dispose();
                HOperatorSet.GetDictParam(hv_PANEL_LINEs_ALL_Dict, "keys", new HTuple(), out hv_GenParamValue);
                hv_Length.Dispose();
                HOperatorSet.TupleLength(hv_GenParamValue, out hv_Length);

                //取得 edge1
                //gen_empty_obj (EDGE1)
                //水平線 -上
                //get_dict_object (UP_EDGE1, PANEL_LINEs_ALL_Dict, 'up_edge1')
                //水平線 -下
                //get_dict_object (BT_EDGE1, PANEL_LINEs_ALL_Dict, 'bottom_edge1')
                //垂直線 -左
                //get_dict_object (LEFT_EDGE1, PANEL_LINEs_ALL_Dict, 'left_edge1')
                //垂直線 -右
                //get_dict_object (RIGHT_EDGE3, PANEL_LINEs_ALL_Dict, 'right_edge3')
                //concat_obj (UP_EDGE1, BT_EDGE1, EDGE1)
                //concat_obj (EDGE1, LEFT_EDGE1, EDGE1)
                //concat_obj (EDGE1, RIGHT_EDGE3, EDGE1)

                //取得 條碼
                hv__1D_BARCODE_String.Dispose();
                HOperatorSet.GetDictTuple(hv_BARCODE_RESULT_Dict, "1d_barcode_string", out hv__1D_BARCODE_String);
                hv__2D_BARCODE_String.Dispose();
                HOperatorSet.GetDictTuple(hv_BARCODE_RESULT_Dict, "2d_barcode_string", out hv__2D_BARCODE_String);
                ho__1D_Symbo_XLD.Dispose();
                HOperatorSet.GetDictObject(out ho__1D_Symbo_XLD, hv_BARCODE_RESULT_Dict, "1d_barcode_symbo_xld");
                ho__2D_Symbo_XLD.Dispose();
                HOperatorSet.GetDictObject(out ho__2D_Symbo_XLD, hv_BARCODE_RESULT_Dict, "2d_barcode_symbo_xld");

                //搜集檢出元件
                ho_PANEL_SIDE_OK.Dispose();
                HOperatorSet.GenEmptyObj(out ho_PANEL_SIDE_OK);
                ho_PANEL_SIDE_NG.Dispose();
                HOperatorSet.GenEmptyObj(out ho_PANEL_SIDE_NG);
                ho_CHIPPING_DISP_OBJ.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_DISP_OBJ);
                ho_CHIPPING_MARKER_DISP_OBJ.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_MARKER_DISP_OBJ);
                ho_COF_DISP_OBJ.Dispose();
                HOperatorSet.GenEmptyObj(out ho_COF_DISP_OBJ);
                ho_PCB_DISP_OBJ.Dispose();
                HOperatorSet.GenEmptyObj(out ho_PCB_DISP_OBJ);

                HTuple end_val46 = hv_Length - 1;
                HTuple step_val46 = 1;
                for (hv_Index = 0; hv_Index.Continue(end_val46, step_val46); hv_Index = hv_Index.TupleAdd(step_val46))
                {

                    //cof 區域
                    if ((int)(new HTuple(((((hv_GenParamValue.TupleSelect(hv_Index))).TupleStrstr(
                        "panel_cof_xld"))).TupleGreaterEqual(0))) != 0)
                    {

                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_COF_REGION.Dispose();
                            HOperatorSet.GetDictObject(out ho_COF_REGION, hv_PANEL_LINEs_ALL_Dict,
                                hv_GenParamValue.TupleSelect(hv_Index));
                        }
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_COF_DISP_OBJ, ho_COF_REGION, out ExpTmpOutVar_0
                                );
                            ho_COF_DISP_OBJ.Dispose();
                            ho_COF_DISP_OBJ = ExpTmpOutVar_0;
                        }

                        continue;
                    }
                    else if ((int)(new HTuple(((((hv_GenParamValue.TupleSelect(hv_Index))).TupleStrstr(
                        "panel_pcb_xld"))).TupleGreaterEqual(0))) != 0)
                    {
                        //pcb 區域
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_PCB_REGION.Dispose();
                            HOperatorSet.GetDictObject(out ho_PCB_REGION, hv_PANEL_LINEs_ALL_Dict,
                                hv_GenParamValue.TupleSelect(hv_Index));
                        }
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_PCB_DISP_OBJ, ho_PCB_REGION, out ExpTmpOutVar_0
                                );
                            ho_PCB_DISP_OBJ.Dispose();
                            ho_PCB_DISP_OBJ = ExpTmpOutVar_0;
                        }
                    }


                    //如果不是 _NG 命名
                    hv_ParamsName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ParamsName = hv_GenParamValue.TupleSelect(
                            hv_Index);
                    }
                    if ((int)(new HTuple(((hv_ParamsName.TupleStrstr("_NG"))).TupleLess(0))) != 0)
                    {
                        continue;
                    }

                    //取得 對應的 檢測結果
                    hv_side_name_pos.Dispose();
                    HOperatorSet.TupleStrstr(hv_ParamsName, "_NG", out hv_side_name_pos);
                    hv_Substring.Dispose();
                    HOperatorSet.TupleSubstr(hv_ParamsName, 0, hv_side_name_pos, out hv_Substring);
                    hv_resultName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_resultName = hv_Substring + "result";
                    }
                    hv__side_result.Dispose();
                    HOperatorSet.GetDictTuple(hv_PANEL_LINEs_ALL_Dict, hv_resultName, out hv__side_result);
                    //取得 對應的 邊
                    hv_side_name_pos.Dispose();
                    HOperatorSet.TupleStrstr(hv_ParamsName, "_xld", out hv_side_name_pos);
                    hv_Substring.Dispose();
                    HOperatorSet.TupleSubstr(hv_ParamsName, 0, hv_side_name_pos, out hv_Substring);
                    hv_edgeName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_edgeName = hv_Substring + "edge1";
                    }
                    ho__SIDE_OBJECT.Dispose();
                    HOperatorSet.GetDictObject(out ho__SIDE_OBJECT, hv_PANEL_LINEs_ALL_Dict,
                        hv_edgeName);
                    //分類
                    if ((int)(new HTuple(hv__side_result.TupleEqual(1))) != 0)
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_PANEL_SIDE_OK, ho__SIDE_OBJECT, out ExpTmpOutVar_0
                                );
                            ho_PANEL_SIDE_OK.Dispose();
                            ho_PANEL_SIDE_OK = ExpTmpOutVar_0;
                        }
                    }
                    else
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_PANEL_SIDE_NG, ho__SIDE_OBJECT, out ExpTmpOutVar_0
                                );
                            ho_PANEL_SIDE_NG.Dispose();
                            ho_PANEL_SIDE_NG = ExpTmpOutVar_0;
                        }
                    }


                    //缺口
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__SIDE_CHIPPING.Dispose();
                        HOperatorSet.GetDictObject(out ho__SIDE_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                            hv_GenParamValue.TupleSelect(hv_Index));
                    }
                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho__SIDE_CHIPPING, out hv_Number);
                    HTuple end_val89 = hv_Number;
                    HTuple step_val89 = 1;
                    for (hv_Index1 = 1; hv_Index1.Continue(end_val89, step_val89); hv_Index1 = hv_Index1.TupleAdd(step_val89))
                    {

                        ho_CHIPPING_OBJ.Dispose();
                        HOperatorSet.SelectObj(ho__SIDE_CHIPPING, out ho_CHIPPING_OBJ, hv_Index1);
                        hv_Height.Dispose(); hv_Width.Dispose(); hv_Ratio.Dispose();
                        HOperatorSet.HeightWidthRatioXld(ho_CHIPPING_OBJ, out hv_Height, out hv_Width,
                            out hv_Ratio);
                        hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose(); hv_PointOrder.Dispose();
                        HOperatorSet.AreaCenterXld(ho_CHIPPING_OBJ, out hv_Area, out hv_Row, out hv_Column,
                            out hv_PointOrder);
                        hv_OBJ_pixel_Height.Dispose(); hv_OBJ_pixel_Width.Dispose(); hv_CHIPPING_OBJ_Ratio.Dispose();
                        HOperatorSet.HeightWidthRatioXld(ho_CHIPPING_OBJ, out hv_OBJ_pixel_Height,
                            out hv_OBJ_pixel_Width, out hv_CHIPPING_OBJ_Ratio);

                        //缺口 輪廓
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_CHIPPING_DISP_OBJ, ho_CHIPPING_OBJ, out ExpTmpOutVar_0
                                );
                            ho_CHIPPING_DISP_OBJ.Dispose();
                            ho_CHIPPING_DISP_OBJ = ExpTmpOutVar_0;
                        }

                        //缺口 標記
                        ho_NG_Marker.Dispose();
                        HOperatorSet.GenCircleContourXld(out ho_NG_Marker, hv_Row, hv_Column, 100,
                            0, 6.28318, "positive", 1);
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_CHIPPING_MARKER_DISP_OBJ, ho_NG_Marker, out ExpTmpOutVar_0
                                );
                            ho_CHIPPING_MARKER_DISP_OBJ.Dispose();
                            ho_CHIPPING_MARKER_DISP_OBJ = ExpTmpOutVar_0;
                        }
                        //寫 長寬值
                        hv_OBJ_mm_Width.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_OBJ_mm_Width = hv_OBJ_pixel_Width * hv__PIXEL_SIZE;
                        }
                        hv_OBJ_mm_Height.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_OBJ_mm_Height = hv_OBJ_pixel_Height * hv__PIXEL_SIZE;
                        }

                        if (HDevWindowStack.IsOpen())
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                HOperatorSet.DispText(HDevWindowStack.GetActive(), ("W: " + (hv_OBJ_mm_Width.TupleString(
                                    ".2f"))) + " mm", "image", hv_Row - 80, hv_Column, "gold", "box", "false");
                            }
                        }
                        if (HDevWindowStack.IsOpen())
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                HOperatorSet.DispText(HDevWindowStack.GetActive(), ("H: " + (hv_OBJ_mm_Height.TupleString(
                                    ".2f"))) + " mm", "image", hv_Row - 50, hv_Column, "gold", "box", "false");
                            }
                        }
                    }

                }

                //顯示 ok- edge1
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#00ff7fc0");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_PANEL_SIDE_OK, HDevWindowStack.GetActive());
                }

                //顯示 ng- edge1
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#ff0000c0");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_PANEL_SIDE_NG, HDevWindowStack.GetActive());
                }

                //顯示 缺口
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                HOperatorSet.SetLineStyle(hv_WindowHandle, (new HTuple(10)).TupleConcat(10));
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#ff00ff80");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_CHIPPING_DISP_OBJ, HDevWindowStack.GetActive());
                }
                //顯示 缺口標記
                HOperatorSet.SetLineStyle(hv_WindowHandle, new HTuple());
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_CHIPPING_MARKER_DISP_OBJ, HDevWindowStack.GetActive()
                        );
                }
                //顯示 cof 區域
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#6495ed80");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_COF_DISP_OBJ, HDevWindowStack.GetActive());
                }
                //顯示 pcb 區域
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#daa520c0");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_PCB_DISP_OBJ, HDevWindowStack.GetActive());
                }


                //顯示 1D barcode
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#00ff7fc0");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho__1D_Symbo_XLD, HDevWindowStack.GetActive());
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetFont(hv_WindowHandle, (hv_Font.TupleSelect(0)) + "-16");
                }

                if ((int)(new HTuple(((hv__1D_BARCODE_String.TupleStrlen())).TupleLessEqual(
                    0))) != 0)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispText(HDevWindowStack.GetActive(), "NO 1D BARCODE FOUND",
                            "window", 5, 5, "red", "box", "false");
                    }
                }
                else
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispText(HDevWindowStack.GetActive(), hv__1D_BARCODE_String,
                            "window", 5, 5, "white", "box", "false");
                    }
                }


                //顯示 2D barcode
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), hv_Draw_Line_Width);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "#00ff7fc0");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho__2D_Symbo_XLD, HDevWindowStack.GetActive());
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetFont(hv_WindowHandle, (hv_Font.TupleSelect(0)) + "-16");
                }
                if ((int)(new HTuple(((hv__2D_BARCODE_String.TupleStrlen())).TupleLessEqual(
                    0))) != 0)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispText(HDevWindowStack.GetActive(), "NO 2D BARCODE FOUND",
                            "window", 35, 5, "red", "box", "false");
                    }
                }
                else
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispText(HDevWindowStack.GetActive(), hv__2D_BARCODE_String,
                            "window", 35, 5, "white", "box", "false");
                    }
                }

                ho__1D_Symbo_XLD.Dispose();
                ho__2D_Symbo_XLD.Dispose();
                ho_PANEL_SIDE_OK.Dispose();
                ho_PANEL_SIDE_NG.Dispose();
                ho_CHIPPING_DISP_OBJ.Dispose();
                ho_CHIPPING_MARKER_DISP_OBJ.Dispose();
                ho_COF_DISP_OBJ.Dispose();
                ho_PCB_DISP_OBJ.Dispose();
                ho_COF_REGION.Dispose();
                ho_PCB_REGION.Dispose();
                ho__SIDE_OBJECT.Dispose();
                ho__SIDE_CHIPPING.Dispose();
                ho_CHIPPING_OBJ.Dispose();
                ho_NG_Marker.Dispose();

                hv_SystemDict.Dispose();
                hv_pixel_size.Dispose();
                hv__PIXEL_SIZE.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Font.Dispose();
                hv_GenParamValue.Dispose();
                hv_Length.Dispose();
                hv__1D_BARCODE_String.Dispose();
                hv__2D_BARCODE_String.Dispose();
                hv_Index.Dispose();
                hv_ParamsName.Dispose();
                hv_side_name_pos.Dispose();
                hv_Substring.Dispose();
                hv_resultName.Dispose();
                hv__side_result.Dispose();
                hv_edgeName.Dispose();
                hv_Number.Dispose();
                hv_Index1.Dispose();
                hv_Ratio.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_PointOrder.Dispose();
                hv_OBJ_pixel_Height.Dispose();
                hv_OBJ_pixel_Width.Dispose();
                hv_CHIPPING_OBJ_Ratio.Dispose();
                hv_OBJ_mm_Width.Dispose();
                hv_OBJ_mm_Height.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__1D_Symbo_XLD.Dispose();
                ho__2D_Symbo_XLD.Dispose();
                ho_PANEL_SIDE_OK.Dispose();
                ho_PANEL_SIDE_NG.Dispose();
                ho_CHIPPING_DISP_OBJ.Dispose();
                ho_CHIPPING_MARKER_DISP_OBJ.Dispose();
                ho_COF_DISP_OBJ.Dispose();
                ho_PCB_DISP_OBJ.Dispose();
                ho_COF_REGION.Dispose();
                ho_PCB_REGION.Dispose();
                ho__SIDE_OBJECT.Dispose();
                ho__SIDE_CHIPPING.Dispose();
                ho_CHIPPING_OBJ.Dispose();
                ho_NG_Marker.Dispose();

                hv_SystemDict.Dispose();
                hv_pixel_size.Dispose();
                hv__PIXEL_SIZE.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Font.Dispose();
                hv_GenParamValue.Dispose();
                hv_Length.Dispose();
                hv__1D_BARCODE_String.Dispose();
                hv__2D_BARCODE_String.Dispose();
                hv_Index.Dispose();
                hv_ParamsName.Dispose();
                hv_side_name_pos.Dispose();
                hv_Substring.Dispose();
                hv_resultName.Dispose();
                hv__side_result.Dispose();
                hv_edgeName.Dispose();
                hv_Number.Dispose();
                hv_Index1.Dispose();
                hv_Ratio.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_PointOrder.Dispose();
                hv_OBJ_pixel_Height.Dispose();
                hv_OBJ_pixel_Width.Dispose();
                hv_CHIPPING_OBJ_Ratio.Dispose();
                hv_OBJ_mm_Width.Dispose();
                hv_OBJ_mm_Height.Dispose();

                
            }
        }

        public void DRAWING_NG_IMAGE_DETECT_RESULT(HObject ho_Image, out HObject ho_ImageDraw,
            HTuple hv_Scale, HTuple hv_Draw_Line_Width, HTuple hv_ParamsDict, HTuple hv_PANEL_LINEs_ALL_Dict,
            HTuple hv_BARCODE_RESULT_Dict, HTuple hv_RESULT)
        {




            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv__hwinbuf = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageDraw);
            try
            {

                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                HOperatorSet.SetWindowAttr("background_color", "black");
                HOperatorSet.OpenWindow(0, 0, hv_Width * hv_Scale, hv_Height * hv_Scale, 0, "visible", "", out hv__hwinbuf);
                HDevWindowStack.Push(hv__hwinbuf);
                DISPLAY_CHIPPING_DETECT_RESULT(ho_Image, hv_Draw_Line_Width, hv__hwinbuf, hv_ParamsDict,
                    hv_PANEL_LINEs_ALL_Dict, hv_BARCODE_RESULT_Dict, hv_RESULT);
                ho_ImageDraw.Dispose();
                HOperatorSet.DumpWindowImage(out ho_ImageDraw, hv__hwinbuf);
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.CloseWindow(HDevWindowStack.Pop());
                }


                hv_Width.Dispose();
                hv_Height.Dispose();
                hv__hwinbuf.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv__hwinbuf.Dispose();

                
            }
        }

        public void FIND_1D_BARCODE(HObject ho_Image, HObject ho_ROI, out HObject ho_Symbo_Xld,
            out HTuple hv_DecoodedDataString)
        {



            // Local iconic variables 

            HObject ho_ImageReduced, ho_Region, ho_RegionOpening;
            HObject ho_ConnectedRegions, ho_RegionFillUp, ho_RegionTrans1;
            HObject ho_SelectedRegions, ho_RegionDilation, ho_RegionTrans;
            HObject ho_ImagePart, ho_SymboRegion, ho_ImageMean = null;
            HObject ho_Symbo_TEMP_Xld;

            // Local control variables 

            HTuple hv_Number = new HTuple(), hv_CROP_POS = new HTuple();
            HTuple hv_BarCodeHandle = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Symbo_Xld);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_SymboRegion);
            HOperatorSet.GenEmptyObj(out ho_ImageMean);
            HOperatorSet.GenEmptyObj(out ho_Symbo_TEMP_Xld);
            hv_DecoodedDataString = new HTuple();
            try
            {
                hv_DecoodedDataString.Dispose();
                hv_DecoodedDataString = new HTuple();
                ho_Symbo_Xld.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Symbo_Xld);

                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, 128, 255);
                //用 binary 在大圖像太耗時(此例用到 0.15秒)
                //binary_threshold (ImageReduced, Region, 'max_separability', 'light', UsedThreshold)
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 7, 7);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions, out ho_RegionFillUp);
                ho_RegionTrans1.Dispose();
                HOperatorSet.ShapeTrans(ho_RegionFillUp, out ho_RegionTrans1, "rectangle2");
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_RegionTrans1, out ho_SelectedRegions, (new HTuple("area")).TupleConcat(
                    "rectangularity"), "and", (new HTuple(1.5e5)).TupleConcat(0.85), (new HTuple(7e5)).TupleConcat(
                    1.0));

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SelectedRegions, out hv_Number);
                if ((int)(new HTuple(hv_Number.TupleLessEqual(0))) != 0)
                {
                    ho_ImageReduced.Dispose();
                    ho_Region.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_RegionTrans1.Dispose();
                    ho_SelectedRegions.Dispose();
                    ho_RegionDilation.Dispose();
                    ho_RegionTrans.Dispose();
                    ho_ImagePart.Dispose();
                    ho_SymboRegion.Dispose();
                    ho_ImageMean.Dispose();
                    ho_Symbo_TEMP_Xld.Dispose();

                    hv_Number.Dispose();
                    hv_CROP_POS.Dispose();
                    hv_BarCodeHandle.Dispose();
                    hv_HomMat2DIdentity.Dispose();
                    hv_HomMat2DTranslate.Dispose();

                    return;
                }

                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_SelectedRegions, out ho_RegionDilation,
                    15, 15);
                ho_RegionTrans.Dispose();
                HOperatorSet.ShapeTrans(ho_RegionDilation, out ho_RegionTrans, "rectangle1");
                hv_CROP_POS.Dispose();
                HOperatorSet.RegionFeatures(ho_RegionTrans, (((new HTuple("row1")).TupleConcat(
                    "column1")).TupleConcat("row2")).TupleConcat("column2"), out hv_CROP_POS);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_ImagePart.Dispose();
                    HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart, hv_CROP_POS.TupleSelect(
                        0), hv_CROP_POS.TupleSelect(1), hv_CROP_POS.TupleSelect(2), hv_CROP_POS.TupleSelect(
                        3));
                }


                hv_BarCodeHandle.Dispose();
                HOperatorSet.CreateBarCodeModel(new HTuple(), new HTuple(), out hv_BarCodeHandle);
                ho_SymboRegion.Dispose(); hv_DecoodedDataString.Dispose();
                HOperatorSet.FindBarCode(ho_ImagePart, out ho_SymboRegion, hv_BarCodeHandle,
                    "Code 39", out hv_DecoodedDataString);

                //* 如果沒有辨識出 barcode，可能是印刷品質不佳 =>做個 均勻化處理，再辨識一次
                if ((int)(new HTuple((new HTuple(hv_DecoodedDataString.TupleLength())).TupleEqual(
                    0))) != 0)
                {
                    ho_ImageMean.Dispose();
                    HOperatorSet.MeanImage(ho_ImagePart, out ho_ImageMean, 3, 3);
                    ho_Symbo_Xld.Dispose(); hv_DecoodedDataString.Dispose();
                    HOperatorSet.FindBarCode(ho_ImageMean, out ho_Symbo_Xld, hv_BarCodeHandle,
                        "Code 39", out hv_DecoodedDataString);
                }

                ho_Symbo_TEMP_Xld.Dispose();
                HOperatorSet.GenContourRegionXld(ho_SymboRegion, out ho_Symbo_TEMP_Xld, "border");

                hv_HomMat2DIdentity.Dispose();
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2DTranslate.Dispose();
                    HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, hv_CROP_POS.TupleSelect(
                        0), hv_CROP_POS.TupleSelect(1), out hv_HomMat2DTranslate);
                }
                ho_Symbo_Xld.Dispose();
                HOperatorSet.AffineTransContourXld(ho_Symbo_TEMP_Xld, out ho_Symbo_Xld, hv_HomMat2DTranslate);

                HOperatorSet.ClearBarCodeModel(hv_BarCodeHandle);

                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionTrans1.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionTrans.Dispose();
                ho_ImagePart.Dispose();
                ho_SymboRegion.Dispose();
                ho_ImageMean.Dispose();
                ho_Symbo_TEMP_Xld.Dispose();

                hv_Number.Dispose();
                hv_CROP_POS.Dispose();
                hv_BarCodeHandle.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionTrans1.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionDilation.Dispose();
                ho_RegionTrans.Dispose();
                ho_ImagePart.Dispose();
                ho_SymboRegion.Dispose();
                ho_ImageMean.Dispose();
                ho_Symbo_TEMP_Xld.Dispose();

                hv_Number.Dispose();
                hv_CROP_POS.Dispose();
                hv_BarCodeHandle.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();

                
            }
        }

        public void FIND_2D_BARCODE(HObject ho_Image, HObject ho_ROI, out HObject ho_Symbo_Xld,
            out HTuple hv_DecodedDataStrings)
        {



            // Local iconic variables 

            HObject ho_ImageReduced, ho_Region, ho_RegionOpening;
            HObject ho_ConnectedRegions, ho_RegionFillUp, ho_SelectedRegions;
            HObject ho_RegionDilation, ho_QR_ROIs, ho_QR_ROIs_Sorted;
            HObject ho_QR_ROI = null, ho_ImagePart = null, ho_Symbo_TEMP_XLD = null;

            // Local control variables 

            HTuple hv_UsedThreshold = new HTuple(), hv_Number = new HTuple();
            HTuple hv_DataCodeHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_CROP_POS = new HTuple(), hv_ResultHandles = new HTuple();
            HTuple hv_HomMat2DIdentity = new HTuple(), hv_HomMat2DTranslate = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Symbo_Xld);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_QR_ROIs);
            HOperatorSet.GenEmptyObj(out ho_QR_ROIs_Sorted);
            HOperatorSet.GenEmptyObj(out ho_QR_ROI);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_Symbo_TEMP_XLD);
            hv_DecodedDataStrings = new HTuple();
            try
            {
                hv_DecodedDataStrings.Dispose();
                hv_DecodedDataStrings = new HTuple();
                ho_Symbo_Xld.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Symbo_Xld);

                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                ho_Region.Dispose(); hv_UsedThreshold.Dispose();
                HOperatorSet.BinaryThreshold(ho_ImageReduced, out ho_Region, "max_separability",
                    "light", out hv_UsedThreshold);
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening, 7, 7);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_ConnectedRegions, out ho_RegionFillUp);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_RegionFillUp, out ho_SelectedRegions, (new HTuple("area")).TupleConcat(
                    "rectangularity"), "and", (new HTuple(1.5e4)).TupleConcat(0.75), (new HTuple(14e4)).TupleConcat(
                    1.0));

                //如果都沒有 白色標籤紙
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SelectedRegions, out hv_Number);
                if ((int)(new HTuple(hv_Number.TupleLessEqual(0))) != 0)
                {
                    ho_ImageReduced.Dispose();
                    ho_Region.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_SelectedRegions.Dispose();
                    ho_RegionDilation.Dispose();
                    ho_QR_ROIs.Dispose();
                    ho_QR_ROIs_Sorted.Dispose();
                    ho_QR_ROI.Dispose();
                    ho_ImagePart.Dispose();
                    ho_Symbo_TEMP_XLD.Dispose();

                    hv_UsedThreshold.Dispose();
                    hv_Number.Dispose();
                    hv_DataCodeHandle.Dispose();
                    hv_Index.Dispose();
                    hv_CROP_POS.Dispose();
                    hv_ResultHandles.Dispose();
                    hv_HomMat2DIdentity.Dispose();
                    hv_HomMat2DTranslate.Dispose();

                    return;
                }

                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_SelectedRegions, out ho_RegionDilation,
                    15, 15);
                ho_QR_ROIs.Dispose();
                HOperatorSet.ShapeTrans(ho_RegionDilation, out ho_QR_ROIs, "rectangle1");

                //* 可能有多個 白色標籤紙
                //1.以有包含 1D條碼 的為主
                //2.以 最上面 的條碼當代表

                ho_QR_ROIs_Sorted.Dispose();
                HOperatorSet.SortRegion(ho_QR_ROIs, out ho_QR_ROIs_Sorted, "character", "true",
                    "row");
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_QR_ROIs, out hv_Number);
                hv_DataCodeHandle.Dispose();
                HOperatorSet.CreateDataCode2dModel("QR Code", new HTuple(), new HTuple(), out hv_DataCodeHandle);
                HTuple end_val26 = hv_Number;
                HTuple step_val26 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val26, step_val26); hv_Index = hv_Index.TupleAdd(step_val26))
                {

                    ho_QR_ROI.Dispose();
                    HOperatorSet.SelectObj(ho_QR_ROIs_Sorted, out ho_QR_ROI, hv_Index);
                    hv_CROP_POS.Dispose();
                    HOperatorSet.RegionFeatures(ho_QR_ROI, (((new HTuple("row1")).TupleConcat(
                        "column1")).TupleConcat("row2")).TupleConcat("column2"), out hv_CROP_POS);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ImagePart.Dispose();
                        HOperatorSet.CropRectangle1(ho_Image, out ho_ImagePart, hv_CROP_POS.TupleSelect(
                            0), hv_CROP_POS.TupleSelect(1), hv_CROP_POS.TupleSelect(2), hv_CROP_POS.TupleSelect(
                            3));
                    }

                    ho_Symbo_TEMP_XLD.Dispose(); hv_ResultHandles.Dispose(); hv_DecodedDataStrings.Dispose();
                    HOperatorSet.FindDataCode2d(ho_ImagePart, out ho_Symbo_TEMP_XLD, hv_DataCodeHandle,
                        new HTuple(), new HTuple(), out hv_ResultHandles, out hv_DecodedDataStrings);

                    //找不到條碼
                    if ((int)(new HTuple((new HTuple(hv_DecodedDataStrings.TupleLength())).TupleLessEqual(
                        0))) != 0)
                    {
                        continue;
                    }

                    hv_HomMat2DIdentity.Dispose();
                    HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2DTranslate.Dispose();
                        HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, hv_CROP_POS.TupleSelect(
                            0), hv_CROP_POS.TupleSelect(1), out hv_HomMat2DTranslate);
                    }
                    ho_Symbo_Xld.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_Symbo_TEMP_XLD, out ho_Symbo_Xld, hv_HomMat2DTranslate);

                    break;
                }

                HOperatorSet.ClearDataCode2dModel(hv_DataCodeHandle);


                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionDilation.Dispose();
                ho_QR_ROIs.Dispose();
                ho_QR_ROIs_Sorted.Dispose();
                ho_QR_ROI.Dispose();
                ho_ImagePart.Dispose();
                ho_Symbo_TEMP_XLD.Dispose();

                hv_UsedThreshold.Dispose();
                hv_Number.Dispose();
                hv_DataCodeHandle.Dispose();
                hv_Index.Dispose();
                hv_CROP_POS.Dispose();
                hv_ResultHandles.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_RegionFillUp.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionDilation.Dispose();
                ho_QR_ROIs.Dispose();
                ho_QR_ROIs_Sorted.Dispose();
                ho_QR_ROI.Dispose();
                ho_ImagePart.Dispose();
                ho_Symbo_TEMP_XLD.Dispose();

                hv_UsedThreshold.Dispose();
                hv_Number.Dispose();
                hv_DataCodeHandle.Dispose();
                hv_Index.Dispose();
                hv_CROP_POS.Dispose();
                hv_ResultHandles.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();

                
            }
        }

        public void GEN_HYP_LINE(HObject ho_Image, HObject ho_VER_EDGE1, HObject ho_VER_EDGE2,
            HObject ho_VER_EDGE3, HObject ho_HOR_EDGE1, HObject ho_HOR_EDGE2, HObject ho_HOR_EDGE3,
            out HObject ho_HYP_EDGE_LINE, HTuple hv_CornerDir, HTuple hv_Ref_Extend_Length,
            HTuple hv_HYP_ROI_L2)
        {




            // Local iconic variables 

            HObject ho_iVerExtendLine = null, ho_Cross, ho_iHorLineExtend = null;
            HObject ho_HYP_INIT_LINE, ho_HYP_ROI, ho_Image_Corner_Reduced;
            HObject ho_Image_Corner_Part, ho_Image_Corner_OFM, ho_HYP_INIT_LINE_OFM;
            HObject ho_Region, ho_ConnectedRegions, ho_Hyp_Region_OFM;
            HObject ho__HYP_LINE_ALIGN_OFM;

            // Local control variables 

            HTuple hv_RowV2 = new HTuple(), hv_ColV2 = new HTuple();
            HTuple hv_RowV3 = new HTuple(), hv_ColV3 = new HTuple();
            HTuple hv_v2sidx = new HTuple(), hv_v3sidx = new HTuple();
            HTuple hv_RowV23 = new HTuple(), hv_ColV23 = new HTuple();
            HTuple hv_RowV = new HTuple(), hv_ColV = new HTuple();
            HTuple hv_RowBeginH = new HTuple(), hv_ColBeginH = new HTuple();
            HTuple hv_RowEndH = new HTuple(), hv_ColEndH = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            HTuple hv_RowHypBegin = new HTuple(), hv_ColHypBegin = new HTuple();
            HTuple hv_IsOverlapping1 = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_RowH2 = new HTuple(), hv_ColH2 = new HTuple();
            HTuple hv_RowH3 = new HTuple(), hv_ColH3 = new HTuple();
            HTuple hv_h2sidx = new HTuple(), hv_h3sidx = new HTuple();
            HTuple hv_RowH23 = new HTuple(), hv_ColH23 = new HTuple();
            HTuple hv_RowHypEnd = new HTuple(), hv_ColHypEnd = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Length = new HTuple();
            HTuple hv_AreaHyp = new HTuple(), hv_RowHyp = new HTuple();
            HTuple hv_ColHyp = new HTuple(), hv_AreaROI = new HTuple();
            HTuple hv_RowROI = new HTuple(), hv_ColROI = new HTuple();
            HTuple hv_HomMat2D = new HTuple(), hv_HomMat2D_HYP_OFM = new HTuple();
            HTuple hv__Row1HypOFM = new HTuple(), hv_HomMat2D_HYP_ALIG = new HTuple();
            HTuple hv_HomMat2D_HYP_Invert = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_HYP_EDGE_LINE);
            HOperatorSet.GenEmptyObj(out ho_iVerExtendLine);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_iHorLineExtend);
            HOperatorSet.GenEmptyObj(out ho_HYP_INIT_LINE);
            HOperatorSet.GenEmptyObj(out ho_HYP_ROI);
            HOperatorSet.GenEmptyObj(out ho_Image_Corner_Reduced);
            HOperatorSet.GenEmptyObj(out ho_Image_Corner_Part);
            HOperatorSet.GenEmptyObj(out ho_Image_Corner_OFM);
            HOperatorSet.GenEmptyObj(out ho_HYP_INIT_LINE_OFM);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_Hyp_Region_OFM);
            HOperatorSet.GenEmptyObj(out ho__HYP_LINE_ALIGN_OFM);
            try
            {
                //* * 以 edge2 和 edge3 的 中心，來定義 導角斜邊 的 啟點和終點

                hv_RowV2.Dispose(); hv_ColV2.Dispose();
                HOperatorSet.GetContourXld(ho_VER_EDGE2, out hv_RowV2, out hv_ColV2);
                hv_RowV3.Dispose(); hv_ColV3.Dispose();
                HOperatorSet.GetContourXld(ho_VER_EDGE3, out hv_RowV3, out hv_ColV3);
                hv_v2sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_RowV2, out hv_v2sidx);
                hv_v3sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_RowV3, out hv_v3sidx);

                //產生和 參考水平線 交叉的 垂直線
                if ((int)(new HTuple(hv_CornerDir.TupleEqual("up_left"))) != 0)
                {
                    hv_RowV23.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowV23 = hv_RowV2.TupleSelect(
                            hv_v2sidx.TupleSelect(0));
                    }
                    hv_ColV23.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColV23 = (hv_ColV2.TupleSelect(
                            hv_v2sidx.TupleSelect(0))) + (((hv_ColV3.TupleSelect(hv_v3sidx.TupleSelect(
                            0))) - (hv_ColV2.TupleSelect(hv_v2sidx.TupleSelect(0)))) / 2.0);
                    }
                }
                else if ((int)(new HTuple(hv_CornerDir.TupleEqual("bottom_left"))) != 0)
                {
                    hv_RowV23.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowV23 = hv_RowV2.TupleSelect(
                            hv_v2sidx.TupleSelect((new HTuple(hv_v2sidx.TupleLength())) - 1));
                    }
                    hv_ColV23.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColV23 = (hv_ColV2.TupleSelect(
                            hv_v2sidx.TupleSelect((new HTuple(hv_v2sidx.TupleLength())) - 1))) + (((hv_ColV3.TupleSelect(
                            hv_v3sidx.TupleSelect((new HTuple(hv_v3sidx.TupleLength())) - 1))) - (hv_ColV2.TupleSelect(
                            hv_v2sidx.TupleSelect((new HTuple(hv_v2sidx.TupleLength())) - 1)))) / 2.0);
                    }
                }

                if ((int)(new HTuple(hv_CornerDir.TupleEqual("up_left"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_iVerExtendLine.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_iVerExtendLine, ((hv_RowV23 - hv_Ref_Extend_Length)).TupleConcat(
                            hv_RowV23), hv_ColV23.TupleConcat(hv_ColV23));
                    }
                }
                else if ((int)(new HTuple(hv_CornerDir.TupleEqual("bottom_left"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_iVerExtendLine.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_iVerExtendLine, ((hv_RowV23 + hv_Ref_Extend_Length)).TupleConcat(
                            hv_RowV23), hv_ColV23.TupleConcat(hv_ColV23));
                    }
                }

                //因為 左側扭曲，有時 edge2 xld 會無法 和 水平 xkd 相交，故用 座標計算相交處
                hv_RowV.Dispose(); hv_ColV.Dispose();
                HOperatorSet.GetContourXld(ho_iVerExtendLine, out hv_RowV, out hv_ColV);
                hv_RowBeginH.Dispose(); hv_ColBeginH.Dispose(); hv_RowEndH.Dispose(); hv_ColEndH.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                HOperatorSet.FitLineContourXld(ho_HOR_EDGE1, "tukey", -1, 0, 5, 2, out hv_RowBeginH,
                    out hv_ColBeginH, out hv_RowEndH, out hv_ColEndH, out hv_Nr, out hv_Nc,
                    out hv_Dist);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RowHypBegin.Dispose(); hv_ColHypBegin.Dispose(); hv_IsOverlapping1.Dispose();
                    HOperatorSet.IntersectionLines(hv_RowV.TupleSelect(0), hv_ColV.TupleSelect(
                        0), hv_RowV.TupleSelect(1), hv_ColV.TupleSelect(1), hv_RowBeginH, hv_ColBeginH,
                        hv_RowEndH, hv_ColEndH, out hv_RowHypBegin, out hv_ColHypBegin, out hv_IsOverlapping1);
                }
                //intersection_contours_xld (iVerExtendLine, HOR_EDGE1, 'mutual', RowHypBegin, ColHypBegin, IsOverlapping)
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowHypBegin.TupleSelect(0),
                        hv_ColHypBegin.TupleSelect(0), 6, (new HTuple(45)).TupleRad());
                }

                //產生和 參考垂直線 交叉的 水平線
                //以 edge2 和 edge3 的中心 做為 交叉水平線
                hv_RowH2.Dispose(); hv_ColH2.Dispose();
                HOperatorSet.GetContourXld(ho_HOR_EDGE2, out hv_RowH2, out hv_ColH2);
                hv_RowH3.Dispose(); hv_ColH3.Dispose();
                HOperatorSet.GetContourXld(ho_HOR_EDGE3, out hv_RowH3, out hv_ColH3);
                hv_h2sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_ColH2, out hv_h2sidx);
                hv_h3sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_ColH3, out hv_h3sidx);

                hv_RowH23.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RowH23 = (hv_RowH2.TupleSelect(
                        hv_h2sidx.TupleSelect(0))) + (((hv_RowH3.TupleSelect(hv_h3sidx.TupleSelect(
                        0))) - (hv_RowH2.TupleSelect(hv_h2sidx.TupleSelect(0)))) / 2.0);
                }
                hv_ColH23.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ColH23 = hv_ColH2.TupleSelect(
                        hv_h2sidx.TupleSelect(0));
                }

                if ((int)(new HTuple(hv_CornerDir.TupleEqual("up_left"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_iHorLineExtend.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_iHorLineExtend, hv_RowH23.TupleConcat(
                            hv_RowH23), ((hv_ColH23 - hv_Ref_Extend_Length)).TupleConcat(hv_ColH23 + 15));
                    }
                }
                else if ((int)(new HTuple(hv_CornerDir.TupleEqual("bottom_left"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_iHorLineExtend.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_iHorLineExtend, hv_RowH23.TupleConcat(
                            hv_RowH23), ((hv_ColH23 - hv_Ref_Extend_Length)).TupleConcat(hv_ColH23 + 15));
                    }
                }
                hv_RowHypEnd.Dispose(); hv_ColHypEnd.Dispose(); hv_IsOverlapping.Dispose();
                HOperatorSet.IntersectionContoursXld(ho_iHorLineExtend, ho_VER_EDGE1, "mutual",
                    out hv_RowHypEnd, out hv_ColHypEnd, out hv_IsOverlapping);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowHypEnd.TupleSelect(0),
                        hv_ColHypEnd.TupleSelect(0), 6, (new HTuple(45)).TupleRad());
                }

                //產生初始斜邊線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_HYP_INIT_LINE.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_HYP_INIT_LINE, ((hv_RowHypBegin.TupleSelect(
                        0))).TupleConcat(hv_RowHypEnd.TupleSelect(0)), ((hv_ColHypBegin.TupleSelect(
                        0))).TupleConcat(hv_ColHypEnd.TupleSelect(0)));
                }


                //* 導正後移至最上邊的點，即為 標準斜邊
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Phi.Dispose();
                    HOperatorSet.LineOrientation(hv_RowHypBegin.TupleSelect(0), hv_ColHypBegin.TupleSelect(
                        0), hv_RowHypEnd.TupleSelect(0), hv_ColHypEnd.TupleSelect(0), out hv_Phi);
                }
                hv_Length.Dispose();
                HOperatorSet.LengthXld(ho_HYP_INIT_LINE, out hv_Length);
                hv_AreaHyp.Dispose(); hv_RowHyp.Dispose(); hv_ColHyp.Dispose();
                HOperatorSet.AreaCenterPointsXld(ho_HYP_INIT_LINE, out hv_AreaHyp, out hv_RowHyp,
                    out hv_ColHyp);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_HYP_ROI.Dispose();
                    HOperatorSet.GenRectangle2(out ho_HYP_ROI, hv_RowHyp, hv_ColHyp, hv_Phi, (hv_Length / 2) + 2,
                        hv_HYP_ROI_L2);
                }

                //導正 -圖像
                ho_Image_Corner_Reduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_HYP_ROI, out ho_Image_Corner_Reduced
                    );
                ho_Image_Corner_Part.Dispose();
                HOperatorSet.CropDomain(ho_Image_Corner_Reduced, out ho_Image_Corner_Part);
                hv_AreaROI.Dispose(); hv_RowROI.Dispose(); hv_ColROI.Dispose();
                HOperatorSet.AreaCenter(ho_Image_Corner_Part, out hv_AreaROI, out hv_RowROI,
                    out hv_ColROI);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_RowROI, hv_ColROI, hv_Phi, hv_RowROI, hv_ColROI,
                        (new HTuple(0)).TupleRad(), out hv_HomMat2D);
                }
                ho_Image_Corner_OFM.Dispose();
                HOperatorSet.AffineTransImage(ho_Image_Corner_Part, out ho_Image_Corner_OFM,
                    hv_HomMat2D, "constant", "false");
                //導正 -斜邊線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D_HYP_OFM.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_RowHyp, hv_ColHyp, hv_Phi, hv_RowROI, hv_ColROI,
                        (new HTuple(0)).TupleRad(), out hv_HomMat2D_HYP_OFM);
                }
                ho_HYP_INIT_LINE_OFM.Dispose();
                HOperatorSet.AffineTransContourXld(ho_HYP_INIT_LINE, out ho_HYP_INIT_LINE_OFM,
                    hv_HomMat2D_HYP_OFM);
                //將導正 斜邊線 對齊導正 斜邊圖像上
                //取得斜邊 region
                //auto_threshold (Image_Corner_OFM, Regions, 4.5)
                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_Image_Corner_OFM, out ho_Region, 70, 255);
                //binary_threshold (Image_Corner_OFM, Region, 'max_separability', 'light', UsedThreshold)
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                ho_Hyp_Region_OFM.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_Hyp_Region_OFM, "max_area",
                    70);
                //intensity (Regions, Image_Corner_OFM, Mean, Deviation)
                //MaxMean := max(Mean)
                //select_gray (Regions, Image_Corner_OFM, Hyp_Region_OFM, 'mean', 'and', MaxMean-0.1, 255)
                if ((int)(new HTuple(hv_CornerDir.TupleEqual("up_left"))) != 0)
                {
                    //取得斜邊 region 最上緣
                    hv__Row1HypOFM.Dispose();
                    HOperatorSet.RegionFeatures(ho_Hyp_Region_OFM, "row1", out hv__Row1HypOFM);
                }
                else if ((int)(new HTuple(hv_CornerDir.TupleEqual("bottom_left"))) != 0)
                {
                    //取得斜邊 region 最下緣
                    hv__Row1HypOFM.Dispose();
                    HOperatorSet.RegionFeatures(ho_Hyp_Region_OFM, "row2", out hv__Row1HypOFM);
                }

                //將 斜邊線 對齊 region 最上緣
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D_HYP_ALIG.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_RowROI, hv_ColROI, (new HTuple(0)).TupleRad()
                        , hv__Row1HypOFM, hv_ColROI, (new HTuple(0)).TupleRad(), out hv_HomMat2D_HYP_ALIG);
                }
                ho__HYP_LINE_ALIGN_OFM.Dispose();
                HOperatorSet.AffineTransContourXld(ho_HYP_INIT_LINE_OFM, out ho__HYP_LINE_ALIGN_OFM,
                    hv_HomMat2D_HYP_ALIG);

                //* 還原 斜邊 和 Region 測試
                hv_HomMat2D_HYP_Invert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D_HYP_OFM, out hv_HomMat2D_HYP_Invert);
                ho_HYP_EDGE_LINE.Dispose();
                HOperatorSet.AffineTransContourXld(ho__HYP_LINE_ALIGN_OFM, out ho_HYP_EDGE_LINE,
                    hv_HomMat2D_HYP_Invert);

                ho_iVerExtendLine.Dispose();
                ho_Cross.Dispose();
                ho_iHorLineExtend.Dispose();
                ho_HYP_INIT_LINE.Dispose();
                ho_HYP_ROI.Dispose();
                ho_Image_Corner_Reduced.Dispose();
                ho_Image_Corner_Part.Dispose();
                ho_Image_Corner_OFM.Dispose();
                ho_HYP_INIT_LINE_OFM.Dispose();
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_Hyp_Region_OFM.Dispose();
                ho__HYP_LINE_ALIGN_OFM.Dispose();

                hv_RowV2.Dispose();
                hv_ColV2.Dispose();
                hv_RowV3.Dispose();
                hv_ColV3.Dispose();
                hv_v2sidx.Dispose();
                hv_v3sidx.Dispose();
                hv_RowV23.Dispose();
                hv_ColV23.Dispose();
                hv_RowV.Dispose();
                hv_ColV.Dispose();
                hv_RowBeginH.Dispose();
                hv_ColBeginH.Dispose();
                hv_RowEndH.Dispose();
                hv_ColEndH.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_RowHypBegin.Dispose();
                hv_ColHypBegin.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_IsOverlapping.Dispose();
                hv_RowH2.Dispose();
                hv_ColH2.Dispose();
                hv_RowH3.Dispose();
                hv_ColH3.Dispose();
                hv_h2sidx.Dispose();
                hv_h3sidx.Dispose();
                hv_RowH23.Dispose();
                hv_ColH23.Dispose();
                hv_RowHypEnd.Dispose();
                hv_ColHypEnd.Dispose();
                hv_Phi.Dispose();
                hv_Length.Dispose();
                hv_AreaHyp.Dispose();
                hv_RowHyp.Dispose();
                hv_ColHyp.Dispose();
                hv_AreaROI.Dispose();
                hv_RowROI.Dispose();
                hv_ColROI.Dispose();
                hv_HomMat2D.Dispose();
                hv_HomMat2D_HYP_OFM.Dispose();
                hv__Row1HypOFM.Dispose();
                hv_HomMat2D_HYP_ALIG.Dispose();
                hv_HomMat2D_HYP_Invert.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_iVerExtendLine.Dispose();
                ho_Cross.Dispose();
                ho_iHorLineExtend.Dispose();
                ho_HYP_INIT_LINE.Dispose();
                ho_HYP_ROI.Dispose();
                ho_Image_Corner_Reduced.Dispose();
                ho_Image_Corner_Part.Dispose();
                ho_Image_Corner_OFM.Dispose();
                ho_HYP_INIT_LINE_OFM.Dispose();
                ho_Region.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_Hyp_Region_OFM.Dispose();
                ho__HYP_LINE_ALIGN_OFM.Dispose();

                hv_RowV2.Dispose();
                hv_ColV2.Dispose();
                hv_RowV3.Dispose();
                hv_ColV3.Dispose();
                hv_v2sidx.Dispose();
                hv_v3sidx.Dispose();
                hv_RowV23.Dispose();
                hv_ColV23.Dispose();
                hv_RowV.Dispose();
                hv_ColV.Dispose();
                hv_RowBeginH.Dispose();
                hv_ColBeginH.Dispose();
                hv_RowEndH.Dispose();
                hv_ColEndH.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_RowHypBegin.Dispose();
                hv_ColHypBegin.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_IsOverlapping.Dispose();
                hv_RowH2.Dispose();
                hv_ColH2.Dispose();
                hv_RowH3.Dispose();
                hv_ColH3.Dispose();
                hv_h2sidx.Dispose();
                hv_h3sidx.Dispose();
                hv_RowH23.Dispose();
                hv_ColH23.Dispose();
                hv_RowHypEnd.Dispose();
                hv_ColHypEnd.Dispose();
                hv_Phi.Dispose();
                hv_Length.Dispose();
                hv_AreaHyp.Dispose();
                hv_RowHyp.Dispose();
                hv_ColHyp.Dispose();
                hv_AreaROI.Dispose();
                hv_RowROI.Dispose();
                hv_ColROI.Dispose();
                hv_HomMat2D.Dispose();
                hv_HomMat2D_HYP_OFM.Dispose();
                hv__Row1HypOFM.Dispose();
                hv_HomMat2D_HYP_ALIG.Dispose();
                hv_HomMat2D_HYP_Invert.Dispose();

                
            }
        }

        public void GEN_PAINT_BACKGROUND_IMAGE_BY_CASE(HObject ho_Image, HObject ho_Ref_Polygon,
            out HObject ho_ImagePaint, HTuple hv_Dir, HTuple hv_Ref_Num1, HTuple hv_Ref_Num2,
            HTuple hv_BgMinThr, HTuple hv_BgMaxThr, HTuple hv_FillGray)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_SortedContours = null, ho_Ref_LINE_1;
            HObject ho_Ref_LINE_2, ho_MTG_ROI_Xld, ho_clip_end_Xld;
            HObject ho_other_s1_Xld = null, ho_other_s2_Xld = null, ho_other_s3_Xld = null;
            HObject ho_UnionContours = null, ho_MTG_ROI = null, ho_RegionDifference = null;
            HObject ho_RegionDilation = null, ho_ImagePaint1, ho_Region;
            HObject ho_RegionFillUp;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Number = new HTuple(), hv_ROWs1 = new HTuple();
            HTuple hv_COLs1 = new HTuple(), hv_ROWs2 = new HTuple();
            HTuple hv_COLs2 = new HTuple(), hv_iRow1 = new HTuple();
            HTuple hv_iColumn1 = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_iRow2 = new HTuple(), hv_iColumn2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImagePaint);
            HOperatorSet.GenEmptyObj(out ho_SortedContours);
            HOperatorSet.GenEmptyObj(out ho_Ref_LINE_1);
            HOperatorSet.GenEmptyObj(out ho_Ref_LINE_2);
            HOperatorSet.GenEmptyObj(out ho_MTG_ROI_Xld);
            HOperatorSet.GenEmptyObj(out ho_clip_end_Xld);
            HOperatorSet.GenEmptyObj(out ho_other_s1_Xld);
            HOperatorSet.GenEmptyObj(out ho_other_s2_Xld);
            HOperatorSet.GenEmptyObj(out ho_other_s3_Xld);
            HOperatorSet.GenEmptyObj(out ho_UnionContours);
            HOperatorSet.GenEmptyObj(out ho_MTG_ROI);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_ImagePaint1);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                //面內 有時會有 膜貼偏 干擾，故 edge3-4 用 last 擬合(需扣掉 edge2)
                if ((int)((new HTuple(hv_Dir.TupleEqual("left"))).TupleOr(new HTuple(hv_Dir.TupleEqual(
                    "right")))) != 0)
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_Ref_Polygon, out ho_SortedContours, "character",
                        "true", "row");
                }
                else
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_Ref_Polygon, out ho_SortedContours, "character",
                        "true", "column");
                }
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SortedContours, out hv_Number);



                //選擇 最左（第3條） 和 最右 的 點，連成一線 當 擬合終點
                ho_Ref_LINE_1.Dispose();
                HOperatorSet.SelectObj(ho_SortedContours, out ho_Ref_LINE_1, hv_Ref_Num1);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Ref_LINE_2.Dispose();
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_Ref_LINE_2, hv_Number - hv_Ref_Num2);
                }

                hv_ROWs1.Dispose(); hv_COLs1.Dispose();
                HOperatorSet.GetContourXld(ho_Ref_LINE_1, out hv_ROWs1, out hv_COLs1);
                hv_ROWs2.Dispose(); hv_COLs2.Dispose();
                HOperatorSet.GetContourXld(ho_Ref_LINE_2, out hv_ROWs2, out hv_COLs2);


                if ((int)((new HTuple(hv_Dir.TupleEqual("left"))).TupleOr(new HTuple(hv_Dir.TupleEqual(
                    "right")))) != 0)
                {
                    //上邊界交接點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_iRow1.Dispose(); hv_iColumn1.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_ROWs1.TupleSelect(0), hv_COLs1.TupleSelect(
                            0), hv_ROWs1.TupleSelect(1), hv_COLs1.TupleSelect(1), 0, 0, 0, hv_Width - 1,
                            out hv_iRow1, out hv_iColumn1, out hv_IsOverlapping);
                    }
                    //下邊界交接點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_iRow2.Dispose(); hv_iColumn2.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_ROWs2.TupleSelect(0), hv_COLs2.TupleSelect(
                            0), hv_ROWs2.TupleSelect(1), hv_COLs2.TupleSelect(1), hv_Height - 1, 0,
                            hv_Height - 1, hv_Width - 1, out hv_iRow2, out hv_iColumn2, out hv_IsOverlapping);
                    }
                }
                else
                {
                    //左邊界交接點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_iRow1.Dispose(); hv_iColumn1.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_ROWs1.TupleSelect(0), hv_COLs1.TupleSelect(
                            0), hv_ROWs1.TupleSelect(1), hv_COLs1.TupleSelect(1), 0, 0, hv_Height - 1,
                            0, out hv_iRow1, out hv_iColumn1, out hv_IsOverlapping);
                    }
                    //右邊界交接點
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_iRow2.Dispose(); hv_iColumn2.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_ROWs2.TupleSelect(0), hv_COLs2.TupleSelect(
                            0), hv_ROWs2.TupleSelect(1), hv_COLs2.TupleSelect(1), 0, hv_Width - 1,
                            hv_Height - 1, hv_Width - 1, out hv_iRow2, out hv_iColumn2, out hv_IsOverlapping);
                    }
                }

                //* 將 邊界以外的 圖 填黑
                ho_MTG_ROI_Xld.Dispose();
                HOperatorSet.GenEmptyObj(out ho_MTG_ROI_Xld);
                //產生 邊界線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_clip_end_Xld.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_clip_end_Xld, ((((hv_iRow1.TupleConcat(
                        hv_ROWs1))).TupleConcat(hv_ROWs2))).TupleConcat(hv_iRow2), ((((hv_iColumn1.TupleConcat(
                        hv_COLs1))).TupleConcat(hv_COLs2))).TupleConcat(hv_iColumn2));
                }
                //產生 邊界線外的區域
                if ((int)(new HTuple(hv_Dir.TupleEqual("left"))) != 0)
                {
                }
                else if ((int)(new HTuple(hv_Dir.TupleEqual("right"))) != 0)
                {
                }
                else if ((int)(new HTuple(hv_Dir.TupleEqual("up"))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_other_s1_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_other_s1_Xld, hv_iRow1.TupleConcat(
                            hv_Height - 1), hv_iColumn1.TupleConcat(hv_iColumn1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_other_s2_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_other_s2_Xld, ((hv_Height - 1)).TupleConcat(
                            hv_Height - 1), hv_iColumn1.TupleConcat(hv_Width - 1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_other_s3_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_other_s3_Xld, hv_iRow2.TupleConcat(
                            hv_Height - 1), hv_iColumn2.TupleConcat(hv_Width - 1));
                    }
                    ho_MTG_ROI_Xld.Dispose();
                    HOperatorSet.ConcatObj(ho_clip_end_Xld, ho_other_s1_Xld, out ho_MTG_ROI_Xld
                        );
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_MTG_ROI_Xld, ho_other_s2_Xld, out ExpTmpOutVar_0
                            );
                        ho_MTG_ROI_Xld.Dispose();
                        ho_MTG_ROI_Xld = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_MTG_ROI_Xld, ho_other_s3_Xld, out ExpTmpOutVar_0
                            );
                        ho_MTG_ROI_Xld.Dispose();
                        ho_MTG_ROI_Xld = ExpTmpOutVar_0;
                    }
                    ho_UnionContours.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_MTG_ROI_Xld, out ho_UnionContours,
                        10, 10, "attr_keep");
                    ho_MTG_ROI.Dispose();
                    HOperatorSet.GenRegionContourXld(ho_UnionContours, out ho_MTG_ROI, "filled");
                    ho_RegionDifference.Dispose();
                    HOperatorSet.Difference(ho_Image, ho_MTG_ROI, out ho_RegionDifference);
                    ho_RegionDilation.Dispose();
                    HOperatorSet.DilationRectangle1(ho_RegionDifference, out ho_RegionDilation,
                        1, 9);
                }
                else
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_other_s1_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_other_s1_Xld, hv_iRow1.TupleConcat(
                            hv_Height - 1), hv_iColumn1.TupleConcat(hv_iColumn1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_other_s2_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_other_s2_Xld, ((hv_Height - 1)).TupleConcat(
                            hv_Height - 1), hv_iColumn1.TupleConcat(hv_Width - 1));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_other_s3_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_other_s3_Xld, hv_iRow2.TupleConcat(
                            hv_Height - 1), hv_iColumn2.TupleConcat(hv_Width - 1));
                    }
                    ho_MTG_ROI_Xld.Dispose();
                    HOperatorSet.ConcatObj(ho_clip_end_Xld, ho_other_s1_Xld, out ho_MTG_ROI_Xld
                        );
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_MTG_ROI_Xld, ho_other_s2_Xld, out ExpTmpOutVar_0
                            );
                        ho_MTG_ROI_Xld.Dispose();
                        ho_MTG_ROI_Xld = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_MTG_ROI_Xld, ho_other_s3_Xld, out ExpTmpOutVar_0
                            );
                        ho_MTG_ROI_Xld.Dispose();
                        ho_MTG_ROI_Xld = ExpTmpOutVar_0;
                    }
                    ho_UnionContours.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(ho_MTG_ROI_Xld, out ho_UnionContours,
                        10, 10, "attr_keep");
                    ho_MTG_ROI.Dispose();
                    HOperatorSet.GenRegionContourXld(ho_UnionContours, out ho_MTG_ROI, "filled");
                    //difference (Image, MTG_ROI, RegionDifference)
                    ho_RegionDilation.Dispose();
                    HOperatorSet.DilationRectangle1(ho_MTG_ROI, out ho_RegionDilation, 1, 9);
                    //copy_obj (MTG_ROI, RegionDilation, 1, -1)
                }

                ho_ImagePaint1.Dispose();
                HOperatorSet.PaintRegion(ho_RegionDilation, ho_Image, out ho_ImagePaint1, hv_FillGray,
                    "fill");

                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_ImagePaint1, out ho_Region, hv_BgMinThr, hv_BgMaxThr);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUpShape(ho_Region, out ho_RegionFillUp, "area", 1, 1e3);
                ho_ImagePaint.Dispose();
                HOperatorSet.PaintRegion(ho_RegionFillUp, ho_ImagePaint1, out ho_ImagePaint,
                    hv_FillGray, "fill");


                ho_SortedContours.Dispose();
                ho_Ref_LINE_1.Dispose();
                ho_Ref_LINE_2.Dispose();
                ho_MTG_ROI_Xld.Dispose();
                ho_clip_end_Xld.Dispose();
                ho_other_s1_Xld.Dispose();
                ho_other_s2_Xld.Dispose();
                ho_other_s3_Xld.Dispose();
                ho_UnionContours.Dispose();
                ho_MTG_ROI.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionDilation.Dispose();
                ho_ImagePaint1.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Number.Dispose();
                hv_ROWs1.Dispose();
                hv_COLs1.Dispose();
                hv_ROWs2.Dispose();
                hv_COLs2.Dispose();
                hv_iRow1.Dispose();
                hv_iColumn1.Dispose();
                hv_IsOverlapping.Dispose();
                hv_iRow2.Dispose();
                hv_iColumn2.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_SortedContours.Dispose();
                ho_Ref_LINE_1.Dispose();
                ho_Ref_LINE_2.Dispose();
                ho_MTG_ROI_Xld.Dispose();
                ho_clip_end_Xld.Dispose();
                ho_other_s1_Xld.Dispose();
                ho_other_s2_Xld.Dispose();
                ho_other_s3_Xld.Dispose();
                ho_UnionContours.Dispose();
                ho_MTG_ROI.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionDilation.Dispose();
                ho_ImagePaint1.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Number.Dispose();
                hv_ROWs1.Dispose();
                hv_COLs1.Dispose();
                hv_ROWs2.Dispose();
                hv_COLs2.Dispose();
                hv_iRow1.Dispose();
                hv_iColumn1.Dispose();
                hv_IsOverlapping.Dispose();
                hv_iRow2.Dispose();
                hv_iColumn2.Dispose();

                
            }
        }

        public void GEN_PAINT_BACKGROUND_IMAGE_BY_CASE2(HObject ho_Image, HObject ho_Ref_Polygon,
            out HObject ho_ImagePaint, HTuple hv_Dir, HTuple hv_Offset, HTuple hv_PaintGray)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_SortedContours = null, ho_PAINT_ROI_ALL;
            HObject ho__edge = null, ho_Region = null, ho_PAINT_ROI = null;
            HObject ho_ImageReduced = null, ho_Region1 = null, ho_ConnectedRegions = null;
            HObject ho_SelectedRegions = null, ho_PAINT_ROI_2 = null, ho_PAINT_ROI_Union;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Number = new HTuple(), hv_Index = new HTuple();
            HTuple hv_RowE = new HTuple(), hv_ColE = new HTuple();
            HTuple hv_sidx = new HTuple(), hv_PAINT_R1 = new HTuple();
            HTuple hv_PAINT_C1 = new HTuple(), hv_PAINT_R2 = new HTuple();
            HTuple hv_PAINT_C2 = new HTuple(), hv_PAINT_R3 = new HTuple();
            HTuple hv_PAINT_C3 = new HTuple(), hv_PAINT_R4 = new HTuple();
            HTuple hv_PAINT_C4 = new HTuple(), hv_PAINT_R5 = new HTuple();
            HTuple hv_PAINT_C5 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImagePaint);
            HOperatorSet.GenEmptyObj(out ho_SortedContours);
            HOperatorSet.GenEmptyObj(out ho_PAINT_ROI_ALL);
            HOperatorSet.GenEmptyObj(out ho__edge);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_PAINT_ROI);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_Region1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_PAINT_ROI_2);
            HOperatorSet.GenEmptyObj(out ho_PAINT_ROI_Union);
            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                //面內 有時會有 膜貼偏 干擾，故 edge3-4 用 last 擬合(需扣掉 edge2)
                if ((int)((new HTuple(hv_Dir.TupleEqual("left"))).TupleOr(new HTuple(hv_Dir.TupleEqual(
                    "right")))) != 0)
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_Ref_Polygon, out ho_SortedContours, "character",
                        "true", "row");
                }
                else
                {
                    ho_SortedContours.Dispose();
                    HOperatorSet.SortContoursXld(ho_Ref_Polygon, out ho_SortedContours, "character",
                        "true", "column");
                }
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_SortedContours, out hv_Number);

                //依 edg2 產生 填充 ROI

                ho_PAINT_ROI_ALL.Dispose();
                HOperatorSet.GenEmptyObj(out ho_PAINT_ROI_ALL);
                HTuple end_val13 = hv_Number;
                HTuple step_val13 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val13, step_val13); hv_Index = hv_Index.TupleAdd(step_val13))
                {
                    ho__edge.Dispose();
                    HOperatorSet.SelectObj(ho_SortedContours, out ho__edge, hv_Index);
                    hv_RowE.Dispose(); hv_ColE.Dispose();
                    HOperatorSet.GetContourXld(ho__edge, out hv_RowE, out hv_ColE);

                    if ((int)(new HTuple(hv_Dir.TupleEqual("up"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColE, out hv_sidx);
                        hv_PAINT_R1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R1 = (hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect(0))) + hv_Offset;
                        }
                        hv_PAINT_C1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C1 = hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_PAINT_R2.Dispose();
                        hv_PAINT_R2 = 0;
                        hv_PAINT_C2.Dispose();
                        hv_PAINT_C2 = new HTuple(hv_PAINT_C1);
                        hv_PAINT_R3.Dispose();
                        hv_PAINT_R3 = new HTuple(hv_PAINT_R2);
                        hv_PAINT_C3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C3 = hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_PAINT_R4.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R4 = (hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1))) + hv_Offset;
                        }
                        hv_PAINT_C4.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C4 = hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_PAINT_R5.Dispose();
                        hv_PAINT_R5 = new HTuple(hv_PAINT_R1);
                        hv_PAINT_C5.Dispose();
                        hv_PAINT_C5 = new HTuple(hv_PAINT_C1);
                    }
                    else if ((int)(new HTuple(hv_Dir.TupleEqual("down"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColE, out hv_sidx);
                        hv_PAINT_R1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R1 = (hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect(0))) - hv_Offset;
                        }
                        hv_PAINT_C1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C1 = hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_PAINT_R2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R2 = hv_Height - 1;
                        }
                        hv_PAINT_C2.Dispose();
                        hv_PAINT_C2 = new HTuple(hv_PAINT_C1);
                        hv_PAINT_R3.Dispose();
                        hv_PAINT_R3 = new HTuple(hv_PAINT_R2);
                        hv_PAINT_C3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C3 = hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_PAINT_R4.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R4 = (hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1))) - hv_Offset;
                        }
                        hv_PAINT_C4.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C4 = hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_PAINT_R5.Dispose();
                        hv_PAINT_R5 = new HTuple(hv_PAINT_R1);
                        hv_PAINT_C5.Dispose();
                        hv_PAINT_C5 = new HTuple(hv_PAINT_C1);
                    }
                    else if ((int)(new HTuple(hv_Dir.TupleEqual("left"))) != 0)
                    {
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_RowE, out hv_sidx);
                        hv_PAINT_R1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R1 = hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect(0));
                        }
                        hv_PAINT_C1.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C1 = (hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect(0))) + hv_Offset;
                        }
                        hv_PAINT_R2.Dispose();
                        hv_PAINT_R2 = new HTuple(hv_PAINT_R1);
                        hv_PAINT_C2.Dispose();
                        hv_PAINT_C2 = 0;
                        hv_PAINT_R3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R3 = hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_PAINT_C3.Dispose();
                        hv_PAINT_C3 = 0;
                        hv_PAINT_R4.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_R4 = hv_RowE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                        }
                        hv_PAINT_C4.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_PAINT_C4 = (hv_ColE.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1))) - hv_Offset;
                        }
                        hv_PAINT_R5.Dispose();
                        hv_PAINT_R5 = new HTuple(hv_PAINT_R1);
                        hv_PAINT_C5.Dispose();
                        hv_PAINT_C5 = new HTuple(hv_PAINT_C1);
                    }

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Region.Dispose();
                        HOperatorSet.GenRegionPolygon(out ho_Region, ((((((hv_PAINT_R1.TupleConcat(
                            hv_PAINT_R2))).TupleConcat(hv_PAINT_R3))).TupleConcat(hv_PAINT_R4))).TupleConcat(
                            hv_PAINT_R5), ((((((hv_PAINT_C1.TupleConcat(hv_PAINT_C2))).TupleConcat(
                            hv_PAINT_C3))).TupleConcat(hv_PAINT_C4))).TupleConcat(hv_PAINT_C5));
                    }
                    ho_PAINT_ROI.Dispose();
                    HOperatorSet.FillUp(ho_Region, out ho_PAINT_ROI);

                    //有的 膜貼偏 時，膜會很靠近 邊緣，[膜的亮邊] 和 [邊緣亮邊] 會很近，只露出一點 [暗區]
                    //會讓 edge3 擬合失敗
                    //1. 填白 的 ROI 要避掉 [暗區]
                    //2. 若沒有露出 [暗區]，則用 其它 的 edge3 來延伸
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_PAINT_ROI, out ho_ImageReduced);
                    ho_Region1.Dispose();
                    HOperatorSet.Threshold(ho_ImageReduced, out ho_Region1, 0, 75);
                    ho_ConnectedRegions.Dispose();
                    HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions);
                    ho_SelectedRegions.Dispose();
                    HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions,
                        "max_area", 70);
                    //膨脹一點蓋住 edge1
                    ho_PAINT_ROI_2.Dispose();
                    HOperatorSet.DilationRectangle1(ho_SelectedRegions, out ho_PAINT_ROI_2, 7,
                        7);

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_PAINT_ROI_ALL, ho_PAINT_ROI_2, out ExpTmpOutVar_0
                            );
                        ho_PAINT_ROI_ALL.Dispose();
                        ho_PAINT_ROI_ALL = ExpTmpOutVar_0;
                    }

                }

                ho_PAINT_ROI_Union.Dispose();
                HOperatorSet.Union1(ho_PAINT_ROI_ALL, out ho_PAINT_ROI_Union);
                ho_ImagePaint.Dispose();
                HOperatorSet.PaintRegion(ho_PAINT_ROI_Union, ho_Image, out ho_ImagePaint, hv_PaintGray,
                    "fill");

                ho_SortedContours.Dispose();
                ho_PAINT_ROI_ALL.Dispose();
                ho__edge.Dispose();
                ho_Region.Dispose();
                ho_PAINT_ROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_PAINT_ROI_2.Dispose();
                ho_PAINT_ROI_Union.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_RowE.Dispose();
                hv_ColE.Dispose();
                hv_sidx.Dispose();
                hv_PAINT_R1.Dispose();
                hv_PAINT_C1.Dispose();
                hv_PAINT_R2.Dispose();
                hv_PAINT_C2.Dispose();
                hv_PAINT_R3.Dispose();
                hv_PAINT_C3.Dispose();
                hv_PAINT_R4.Dispose();
                hv_PAINT_C4.Dispose();
                hv_PAINT_R5.Dispose();
                hv_PAINT_C5.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_SortedContours.Dispose();
                ho_PAINT_ROI_ALL.Dispose();
                ho__edge.Dispose();
                ho_Region.Dispose();
                ho_PAINT_ROI.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region1.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_PAINT_ROI_2.Dispose();
                ho_PAINT_ROI_Union.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_RowE.Dispose();
                hv_ColE.Dispose();
                hv_sidx.Dispose();
                hv_PAINT_R1.Dispose();
                hv_PAINT_C1.Dispose();
                hv_PAINT_R2.Dispose();
                hv_PAINT_C2.Dispose();
                hv_PAINT_R3.Dispose();
                hv_PAINT_C3.Dispose();
                hv_PAINT_R4.Dispose();
                hv_PAINT_C4.Dispose();
                hv_PAINT_R5.Dispose();
                hv_PAINT_C5.Dispose();

                
            }
        }

        public void GLASS_CHIPPING_DETECT(HObject ho_Image, out HObject ho_GLASS_CHIPPING_REGION,
            out HObject ho_GLASS_EDGE1_ALIGN, HTuple hv_ParamsDict, HTuple hv_EdgeDir, HTuple hv_PANEL_LINEs_ALL_Dict)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_GLASS_EDGE1 = null, ho_ROI, ho_ROI_Border;
            HObject ho_ImageReduced, ho_ImagePart, ho_ImagePart_OFM;
            HObject ho_GLASS_EDGE1_OFM, ho_Image_ROI, ho_BKG_SAMP_1_ROI;
            HObject ho_ImageReduced1, ho_BKG_SAMP_2_ROI, ho_Region;
            HObject ho_RegionOpening1, ho_RegionBorder, ho_RegionClipped = null;
            HObject ho_GLASS_TOP_EDGE, ho_GLASS_EDGE1_REGION_OFM, ho_GLASS_EDGE1_REGION_MOVE_OFM;
            HObject ho_EDGE1_POLYGON, ho_CHIPPING_POLYGON, ho_L_Close_Polygon;
            HObject ho_R_Close_Polygon, ho_TEMP, ho_GLASS_CHIPPING_CLOSED_POLYGON;
            HObject ho_RegionFillUp, ho_RegionClipped1, ho_RegionOpening;
            HObject ho_ConnectedRegions, ho_CHIPPING_C1, ho_CHIPPING_C3;
            HObject ho_CHIPPING_C2, ho_CHIPPING_C4 = null, ho_GLASS_EDGE1_POLYGEN_MOVE_OFM;
            HObject ho_GLASS_EDGE1_FIT_MOVE_OFM;

            // Local control variables 

            HTuple hv_SystemDict = new HTuple(), hv_pixel_size = new HTuple();
            HTuple hv_JudgeDict = new HTuple(), hv_chipping_mm_width = new HTuple();
            HTuple hv_chipping_mm_height = new HTuple(), hv_KeyName = new HTuple();
            HTuple hv_is_mtg_exist = new HTuple(), hv_is_edge_exist = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_chipping_mm_max = new HTuple();
            HTuple hv_chipping_pixel_max = new HTuple(), hv_IS_MIRROW_ROW = new HTuple();
            HTuple hv_bottom_Position = new HTuple(), hv_ver_Position = new HTuple();
            HTuple hv_ProductSpecDict = new HTuple(), hv_glass_width = new HTuple();
            HTuple hv_GLASS_Width = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Length = new HTuple(), hv_ROI_L1 = new HTuple();
            HTuple hv_ROWs = new HTuple(), hv_COLs = new HTuple();
            HTuple hv_ROI_Phi = new HTuple(), hv_ROWsROI = new HTuple();
            HTuple hv_COLsROI = new HTuple(), hv_HomMat2D_TEMP = new HTuple();
            HTuple hv_ROWsNew = new HTuple(), hv_COLsNew = new HTuple();
            HTuple hv_RowMin = new HTuple(), hv_ColMin = new HTuple();
            HTuple hv_Part_Width = new HTuple(), hv_Part_Height = new HTuple();
            HTuple hv_AreaPart = new HTuple(), hv_RowPart = new HTuple();
            HTuple hv_ColumnPart = new HTuple(), hv_RowOFS = new HTuple();
            HTuple hv_ColOFS = new HTuple(), hv_ang = new HTuple();
            HTuple hv_angdd = new HTuple(), hv_HomMat2D = new HTuple();
            HTuple hv_HomMat2D1_Reflect = new HTuple(), hv_OFM_Width = new HTuple();
            HTuple hv_OFM_Height = new HTuple(), hv_HomMat2D_Edge_OFM = new HTuple();
            HTuple hv_HomMat2D_Edge_Reflect_OFM = new HTuple(), hv_samping_row = new HTuple();
            HTuple hv_TL_POS = new HTuple(), hv_SIZE = new HTuple();
            HTuple hv_BKG_GRAY_Min = new HTuple(), hv_BKG_GRAY_Max = new HTuple();
            HTuple hv_BKG_GRAY_Range = new HTuple(), hv_GLASS_GRAY_ADD = new HTuple();
            HTuple hv_Rows = new HTuple(), hv_Columns = new HTuple();
            HTuple hv__VALs_ = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Rows1 = new HTuple(), hv_Columns1 = new HTuple();
            HTuple hv_sidx = new HTuple(), hv_ROWsT = new HTuple();
            HTuple hv_COLsT = new HTuple(), hv_ROWT_Sorted = new HTuple();
            HTuple hv_ROWsL = new HTuple(), hv_COLsL = new HTuple();
            HTuple hv_MoveRowDist = new HTuple(), hv_RowsL = new HTuple();
            HTuple hv_ColL = new HTuple(), hv__COLs_ = new HTuple();
            HTuple hv_EDGE_Col12 = new HTuple(), hv_HomMat2D_Edge_Reflect_Invert = new HTuple();
            HTuple hv_RowBegin = new HTuple(), hv_ColBegin = new HTuple();
            HTuple hv_RowEnd = new HTuple(), hv_ColEnd = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_GLASS_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_ROI);
            HOperatorSet.GenEmptyObj(out ho_ROI_Border);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImagePart);
            HOperatorSet.GenEmptyObj(out ho_ImagePart_OFM);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_OFM);
            HOperatorSet.GenEmptyObj(out ho_Image_ROI);
            HOperatorSet.GenEmptyObj(out ho_BKG_SAMP_1_ROI);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            HOperatorSet.GenEmptyObj(out ho_BKG_SAMP_2_ROI);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_RegionBorder);
            HOperatorSet.GenEmptyObj(out ho_RegionClipped);
            HOperatorSet.GenEmptyObj(out ho_GLASS_TOP_EDGE);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_REGION_OFM);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_REGION_MOVE_OFM);
            HOperatorSet.GenEmptyObj(out ho_EDGE1_POLYGON);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_POLYGON);
            HOperatorSet.GenEmptyObj(out ho_L_Close_Polygon);
            HOperatorSet.GenEmptyObj(out ho_R_Close_Polygon);
            HOperatorSet.GenEmptyObj(out ho_TEMP);
            HOperatorSet.GenEmptyObj(out ho_GLASS_CHIPPING_CLOSED_POLYGON);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_RegionClipped1);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C1);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C3);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C2);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C4);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_POLYGEN_MOVE_OFM);
            HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_FIT_MOVE_OFM);
            try
            {
                ho_GLASS_CHIPPING_REGION.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_CHIPPING_REGION);
                ho_GLASS_EDGE1_ALIGN.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_ALIGN);

                //取得 系統參數
                hv_SystemDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "SystemDict", out hv_SystemDict);
                hv_pixel_size.Dispose();
                HOperatorSet.GetDictTuple(hv_SystemDict, "pixel_size", out hv_pixel_size);

                //取得 judge 參數
                hv_JudgeDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "JudgeDict", out hv_JudgeDict);
                hv_chipping_mm_width.Dispose();
                HOperatorSet.GetDictTuple(hv_JudgeDict, "chipping_mm_width", out hv_chipping_mm_width);
                hv_chipping_mm_height.Dispose();
                HOperatorSet.GetDictTuple(hv_JudgeDict, "chipping_mm_height", out hv_chipping_mm_height);


                //取得 玻璃邊緣 擬合線 是否存在
                hv_KeyName.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_KeyName = (("is_glass_" + hv_EdgeDir) + "_edge1") + "_exist_tuple";
                }
                hv_is_mtg_exist.Dispose();
                HOperatorSet.GetDictTuple(hv_PANEL_LINEs_ALL_Dict, hv_KeyName, out hv_is_mtg_exist);
                if ((int)(new HTuple(hv_is_mtg_exist.TupleEqual(0))) != 0)
                {
                    //如果 玻璃邊緣 擬合失敗，則用 初始線 產生矩形 作為 缺口
                    hv_KeyName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_KeyName = hv_EdgeDir + "_edge1";
                    }
                    hv_is_edge_exist.Dispose();
                    HOperatorSet.GetDictParam(hv_PANEL_LINEs_ALL_Dict, "key_exists", hv_KeyName,
                        out hv_is_edge_exist);
                    if ((int)(new HTuple(hv_is_edge_exist.TupleEqual(1))) != 0)
                    {
                        ho_GLASS_EDGE1.Dispose();
                        HOperatorSet.GetDictObject(out ho_GLASS_EDGE1, hv_PANEL_LINEs_ALL_Dict,
                            hv_KeyName);
                        hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose();
                        HOperatorSet.SmallestRectangle2Xld(ho_GLASS_EDGE1, out hv_Row, out hv_Column,
                            out hv_Phi, out hv_Length1, out hv_Length2);

                        hv_chipping_mm_max.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_chipping_mm_max = hv_chipping_mm_width.TupleMax2(
                                hv_chipping_mm_height);
                        }
                        hv_chipping_pixel_max.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_chipping_pixel_max = hv_chipping_mm_max / hv_pixel_size;
                        }
                        //長寬至少大於 缺口閾值
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_GLASS_CHIPPING_REGION.Dispose();
                            HOperatorSet.GenRectangle2(out ho_GLASS_CHIPPING_REGION, hv_Row, hv_Column,
                                hv_Phi, hv_Length1 + hv_chipping_pixel_max, hv_Length2 + hv_chipping_pixel_max);
                        }
                    }
                    ho_GLASS_EDGE1.Dispose();
                    ho_ROI.Dispose();
                    ho_ROI_Border.Dispose();
                    ho_ImageReduced.Dispose();
                    ho_ImagePart.Dispose();
                    ho_ImagePart_OFM.Dispose();
                    ho_GLASS_EDGE1_OFM.Dispose();
                    ho_Image_ROI.Dispose();
                    ho_BKG_SAMP_1_ROI.Dispose();
                    ho_ImageReduced1.Dispose();
                    ho_BKG_SAMP_2_ROI.Dispose();
                    ho_Region.Dispose();
                    ho_RegionOpening1.Dispose();
                    ho_RegionBorder.Dispose();
                    ho_RegionClipped.Dispose();
                    ho_GLASS_TOP_EDGE.Dispose();
                    ho_GLASS_EDGE1_REGION_OFM.Dispose();
                    ho_GLASS_EDGE1_REGION_MOVE_OFM.Dispose();
                    ho_EDGE1_POLYGON.Dispose();
                    ho_CHIPPING_POLYGON.Dispose();
                    ho_L_Close_Polygon.Dispose();
                    ho_R_Close_Polygon.Dispose();
                    ho_TEMP.Dispose();
                    ho_GLASS_CHIPPING_CLOSED_POLYGON.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_RegionClipped1.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_CHIPPING_C1.Dispose();
                    ho_CHIPPING_C3.Dispose();
                    ho_CHIPPING_C2.Dispose();
                    ho_CHIPPING_C4.Dispose();
                    ho_GLASS_EDGE1_POLYGEN_MOVE_OFM.Dispose();
                    ho_GLASS_EDGE1_FIT_MOVE_OFM.Dispose();

                    hv_SystemDict.Dispose();
                    hv_pixel_size.Dispose();
                    hv_JudgeDict.Dispose();
                    hv_chipping_mm_width.Dispose();
                    hv_chipping_mm_height.Dispose();
                    hv_KeyName.Dispose();
                    hv_is_mtg_exist.Dispose();
                    hv_is_edge_exist.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_chipping_mm_max.Dispose();
                    hv_chipping_pixel_max.Dispose();
                    hv_IS_MIRROW_ROW.Dispose();
                    hv_bottom_Position.Dispose();
                    hv_ver_Position.Dispose();
                    hv_ProductSpecDict.Dispose();
                    hv_glass_width.Dispose();
                    hv_GLASS_Width.Dispose();
                    hv_Area.Dispose();
                    hv_Length.Dispose();
                    hv_ROI_L1.Dispose();
                    hv_ROWs.Dispose();
                    hv_COLs.Dispose();
                    hv_ROI_Phi.Dispose();
                    hv_ROWsROI.Dispose();
                    hv_COLsROI.Dispose();
                    hv_HomMat2D_TEMP.Dispose();
                    hv_ROWsNew.Dispose();
                    hv_COLsNew.Dispose();
                    hv_RowMin.Dispose();
                    hv_ColMin.Dispose();
                    hv_Part_Width.Dispose();
                    hv_Part_Height.Dispose();
                    hv_AreaPart.Dispose();
                    hv_RowPart.Dispose();
                    hv_ColumnPart.Dispose();
                    hv_RowOFS.Dispose();
                    hv_ColOFS.Dispose();
                    hv_ang.Dispose();
                    hv_angdd.Dispose();
                    hv_HomMat2D.Dispose();
                    hv_HomMat2D1_Reflect.Dispose();
                    hv_OFM_Width.Dispose();
                    hv_OFM_Height.Dispose();
                    hv_HomMat2D_Edge_OFM.Dispose();
                    hv_HomMat2D_Edge_Reflect_OFM.Dispose();
                    hv_samping_row.Dispose();
                    hv_TL_POS.Dispose();
                    hv_SIZE.Dispose();
                    hv_BKG_GRAY_Min.Dispose();
                    hv_BKG_GRAY_Max.Dispose();
                    hv_BKG_GRAY_Range.Dispose();
                    hv_GLASS_GRAY_ADD.Dispose();
                    hv_Rows.Dispose();
                    hv_Columns.Dispose();
                    hv__VALs_.Dispose();
                    hv_Index.Dispose();
                    hv_Rows1.Dispose();
                    hv_Columns1.Dispose();
                    hv_sidx.Dispose();
                    hv_ROWsT.Dispose();
                    hv_COLsT.Dispose();
                    hv_ROWT_Sorted.Dispose();
                    hv_ROWsL.Dispose();
                    hv_COLsL.Dispose();
                    hv_MoveRowDist.Dispose();
                    hv_RowsL.Dispose();
                    hv_ColL.Dispose();
                    hv__COLs_.Dispose();
                    hv_EDGE_Col12.Dispose();
                    hv_HomMat2D_Edge_Reflect_Invert.Dispose();
                    hv_RowBegin.Dispose();
                    hv_ColBegin.Dispose();
                    hv_RowEnd.Dispose();
                    hv_ColEnd.Dispose();
                    hv_Nr.Dispose();
                    hv_Nc.Dispose();
                    hv_Dist.Dispose();

                    return;
                }
                //取得 玻璃邊緣 參考線 edge1
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_GLASS_EDGE1.Dispose();
                    HOperatorSet.GetDictObject(out ho_GLASS_EDGE1, hv_PANEL_LINEs_ALL_Dict, hv_EdgeDir + "_edge1");
                }

                //是否 row 鏡像
                hv_IS_MIRROW_ROW.Dispose();
                hv_IS_MIRROW_ROW = 0;
                hv_bottom_Position.Dispose();
                HOperatorSet.TupleStrstr(hv_EdgeDir, "bottom", out hv_bottom_Position);
                hv_ver_Position.Dispose();
                HOperatorSet.TupleStrstr(hv_EdgeDir, "ver", out hv_ver_Position);

                if ((int)((new HTuple(hv_bottom_Position.TupleGreaterEqual(0))).TupleAnd(new HTuple(hv_ver_Position.TupleLess(
                    0)))) != 0)
                {
                    hv_IS_MIRROW_ROW.Dispose();
                    hv_IS_MIRROW_ROW = 1;
                }



                //水平線 -上
                //get_dict_object (UP_RIGHT_HOR_EDGE1, PANEL_LINEs_ALL_Dict, 'up_right_hor_edge1')
                //get_dict_object (UP_RIGHT_HYP_EDGE1, PANEL_LINEs_ALL_Dict, 'up_right_hyp_edge1')
                //get_dict_object (UP_RIGHT_EDGE1, PANEL_LINEs_ALL_Dict, 'up_right_ver_edge1')

                //* 產生 ROI
                hv_ProductSpecDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "ProductSpecDict", out hv_ProductSpecDict);
                hv_glass_width.Dispose();
                HOperatorSet.GetDictTuple(hv_ProductSpecDict, "glass_width", out hv_glass_width);
                hv_GLASS_Width.Dispose();
                hv_GLASS_Width = new HTuple(hv_glass_width);

                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenterPointsXld(ho_GLASS_EDGE1, out hv_Area, out hv_Row, out hv_Column);
                hv_Length.Dispose();
                HOperatorSet.LengthXld(ho_GLASS_EDGE1, out hv_Length);
                hv_ROI_L1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROI_L1 = hv_Length / 2;
                }
                hv_ROWs.Dispose(); hv_COLs.Dispose();
                HOperatorSet.GetContourXld(ho_GLASS_EDGE1, out hv_ROWs, out hv_COLs);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROI_Phi.Dispose();
                    HOperatorSet.LineOrientation(hv_ROWs.TupleSelect(0), hv_COLs.TupleSelect(0),
                        hv_ROWs.TupleSelect(1), hv_COLs.TupleSelect(1), out hv_ROI_Phi);
                }
                ho_ROI.Dispose();
                HOperatorSet.GenRectangle2(out ho_ROI, hv_Row, hv_Column, hv_ROI_Phi, hv_ROI_L1,
                    hv_GLASS_Width);

                //計算中心旋轉後 ROI是否低於 0 座標，要 offset 的值
                ho_ROI_Border.Dispose();
                HOperatorSet.Boundary(ho_ROI, out ho_ROI_Border, "outer");
                hv_ROWsROI.Dispose(); hv_COLsROI.Dispose();
                HOperatorSet.GetRegionPoints(ho_ROI_Border, out hv_ROWsROI, out hv_COLsROI);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D_TEMP.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_Row, hv_Column, hv_ROI_Phi, hv_Row, hv_Column,
                        (new HTuple(0)).TupleRad(), out hv_HomMat2D_TEMP);
                }
                hv_ROWsNew.Dispose(); hv_COLsNew.Dispose();
                HOperatorSet.AffineTransPixel(hv_HomMat2D_TEMP, hv_ROWsROI, hv_COLsROI, out hv_ROWsNew,
                    out hv_COLsNew);
                hv_RowMin.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RowMin = hv_ROWsNew.TupleMin()
                        ;
                }
                hv_ColMin.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ColMin = hv_COLsNew.TupleMin()
                        ;
                }
                //* 導正圖像
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                ho_ImagePart.Dispose();
                HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImagePart);
                hv_Part_Width.Dispose(); hv_Part_Height.Dispose();
                HOperatorSet.GetImageSize(ho_ImagePart, out hv_Part_Width, out hv_Part_Height);
                hv_AreaPart.Dispose(); hv_RowPart.Dispose(); hv_ColumnPart.Dispose();
                HOperatorSet.AreaCenter(ho_ImagePart, out hv_AreaPart, out hv_RowPart, out hv_ColumnPart);

                //計算中心旋轉後 ROI是否低於 0 座標，要 offset 的值
                ho_ROI_Border.Dispose();
                HOperatorSet.Boundary(ho_ImagePart, out ho_ROI_Border, "outer");
                hv_ROWsROI.Dispose(); hv_COLsROI.Dispose();
                HOperatorSet.GetRegionPoints(ho_ROI_Border, out hv_ROWsROI, out hv_COLsROI);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D_TEMP.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_RowPart, hv_ColumnPart, hv_ROI_Phi, hv_RowPart,
                        hv_ColumnPart, (new HTuple(0)).TupleRad(), out hv_HomMat2D_TEMP);
                }
                hv_ROWsNew.Dispose(); hv_COLsNew.Dispose();
                HOperatorSet.AffineTransPixel(hv_HomMat2D_TEMP, hv_ROWsROI, hv_COLsROI, out hv_ROWsNew,
                    out hv_COLsNew);
                hv_RowMin.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RowMin = hv_ROWsNew.TupleMin()
                        ;
                }
                hv_ColMin.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ColMin = hv_COLsNew.TupleMin()
                        ;
                }
                hv_RowOFS.Dispose();
                hv_RowOFS = 0;
                hv_ColOFS.Dispose();
                hv_ColOFS = 0;
                if ((int)(new HTuple(hv_RowMin.TupleLessEqual(0))) != 0)
                {
                    hv_RowOFS.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowOFS = (hv_RowMin.TupleAbs()
                            ) + 1;
                    }
                }
                if ((int)(new HTuple(hv_ColMin.TupleLessEqual(0))) != 0)
                {
                    hv_ColOFS.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColOFS = (hv_ColMin.TupleAbs()
                            ) + 1;
                    }
                }


                //皆用 逆時針 旋轉
                hv_ang.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ang = hv_ROI_Phi.TupleDeg()
                        ;
                }
                if ((int)(new HTuple(hv_ROI_Phi.TupleGreater((new HTuple(80)).TupleRad()))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROI_Phi = hv_ROI_Phi - ((new HTuple(180)).TupleRad()
                                );
                            hv_ROI_Phi.Dispose();
                            hv_ROI_Phi = ExpTmpLocalVar_ROI_Phi;
                        }
                    }
                }
                hv_angdd.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_angdd = ((((new HTuple(0)).TupleRad()
                        ) - hv_ROI_Phi)).TupleDeg();
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_RowPart, hv_ColumnPart, hv_ROI_Phi, hv_RowPart + hv_RowOFS,
                        hv_ColumnPart + hv_ColOFS, (new HTuple(0)).TupleRad(), out hv_HomMat2D);
                }
                if ((int)(hv_IS_MIRROW_ROW) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2D1_Reflect.Dispose();
                        HOperatorSet.HomMat2dReflect(hv_HomMat2D, hv_RowPart, 0, hv_RowPart, hv_Part_Width - 1,
                            out hv_HomMat2D1_Reflect);
                    }
                }
                else
                {
                    //找不到 copy 的指令
                    hv_HomMat2D1_Reflect.Dispose();
                    HOperatorSet.HomMat2dTranslate(hv_HomMat2D, 0, 0, out hv_HomMat2D1_Reflect);
                }
                ho_ImagePart_OFM.Dispose();
                HOperatorSet.AffineTransImage(ho_ImagePart, out ho_ImagePart_OFM, hv_HomMat2D1_Reflect,
                    "constant", "true");
                hv_OFM_Width.Dispose(); hv_OFM_Height.Dispose();
                HOperatorSet.GetImageSize(ho_ImagePart_OFM, out hv_OFM_Width, out hv_OFM_Height);
                //* 導正邊緣參考線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D_Edge_OFM.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_Row, hv_Column, hv_ROI_Phi, hv_RowPart + hv_RowOFS,
                        hv_ColumnPart + hv_ColOFS, (new HTuple(0)).TupleRad(), out hv_HomMat2D_Edge_OFM);
                }
                if ((int)(hv_IS_MIRROW_ROW) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2D_Edge_Reflect_OFM.Dispose();
                        HOperatorSet.HomMat2dReflect(hv_HomMat2D_Edge_OFM, hv_RowPart, 0, hv_RowPart,
                            hv_Part_Width - 1, out hv_HomMat2D_Edge_Reflect_OFM);
                    }
                }
                else
                {
                    //找不到 copy 的指令
                    hv_HomMat2D_Edge_Reflect_OFM.Dispose();
                    HOperatorSet.HomMat2dTranslate(hv_HomMat2D_Edge_OFM, 0, 0, out hv_HomMat2D_Edge_Reflect_OFM);
                }
                ho_GLASS_EDGE1_OFM.Dispose();
                HOperatorSet.AffineTransContourXld(ho_GLASS_EDGE1, out ho_GLASS_EDGE1_OFM,
                    hv_HomMat2D_Edge_Reflect_OFM);



                //* 檢測 缺口
                //取得 最上面的 region
                //直接用二值化（因為有時導角背景會被 紋理化 後 灰階變強）
                //1.玻璃 有時太透，玻璃和背景的 灰階相近
                //  計算背景的灰階
                //旋轉後的圖不是正方的
                ho_Image_ROI.Dispose();
                HOperatorSet.Threshold(ho_ImagePart_OFM, out ho_Image_ROI, 1, 255);
                //取 row=5 位置 當背景灰階參考
                hv_samping_row.Dispose();
                hv_samping_row = 3;
                hv_TL_POS.Dispose();
                HOperatorSet.RegionFeatures(ho_Image_ROI, (new HTuple("row1")).TupleConcat(
                    "column1"), out hv_TL_POS);
                hv_SIZE.Dispose();
                HOperatorSet.RegionFeatures(ho_Image_ROI, (new HTuple("height")).TupleConcat(
                    "width"), out hv_SIZE);

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_BKG_SAMP_1_ROI.Dispose();
                    HOperatorSet.ClipRegion(ho_Image_ROI, out ho_BKG_SAMP_1_ROI, (hv_TL_POS.TupleSelect(
                        0)) + hv_samping_row, hv_TL_POS.TupleSelect(1), ((hv_TL_POS.TupleSelect(0)) + hv_samping_row) + 2,
                        (hv_TL_POS.TupleSelect(1)) + (hv_SIZE.TupleSelect(1)));
                }
                //濾掉極大和極小灰階
                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(ho_ImagePart_OFM, ho_BKG_SAMP_1_ROI, out ho_ImageReduced1
                    );
                ho_BKG_SAMP_2_ROI.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced1, out ho_BKG_SAMP_2_ROI, 5, 250);
                hv_BKG_GRAY_Min.Dispose(); hv_BKG_GRAY_Max.Dispose(); hv_BKG_GRAY_Range.Dispose();
                HOperatorSet.MinMaxGray(ho_BKG_SAMP_2_ROI, ho_ImagePart_OFM, 0, out hv_BKG_GRAY_Min,
                    out hv_BKG_GRAY_Max, out hv_BKG_GRAY_Range);

                hv_GLASS_GRAY_ADD.Dispose();
                hv_GLASS_GRAY_ADD = 5;
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Region.Dispose();
                    HOperatorSet.Threshold(ho_ImagePart_OFM, out ho_Region, hv_BKG_GRAY_Max + hv_GLASS_GRAY_ADD,
                        255);
                }
                //因為降低閾值，有時會補捉到一點背景 region（做大的開運算移除）
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RegionOpening1.Dispose();
                    HOperatorSet.OpeningRectangle1(ho_Region, out ho_RegionOpening1, (hv_SIZE.TupleSelect(
                        1)) / 2.5, 1);
                }
                //opening_rectangle1 (Region, RegionOpening1, SIZE[1]/2, 1)

                //binary_threshold (ImagePart_OFM, Region1, 'max_separability', 'light', UsedThreshold)

                ho_RegionBorder.Dispose();
                HOperatorSet.Boundary(ho_RegionOpening1, out ho_RegionBorder, "inner");

                //遍歷每個 column，取得最小的 row
                hv_Rows.Dispose();
                hv_Rows = new HTuple();
                hv_Columns.Dispose();
                hv_Columns = new HTuple();
                hv__VALs_.Dispose();
                HOperatorSet.RegionFeatures(ho_RegionBorder, (((new HTuple("row1")).TupleConcat(
                    "column1")).TupleConcat("row2")).TupleConcat("column2"), out hv__VALs_);
                HTuple end_val151 = hv_OFM_Width - 1;
                HTuple step_val151 = 1;
                for (hv_Index = 0; hv_Index.Continue(end_val151, step_val151); hv_Index = hv_Index.TupleAdd(step_val151))
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionClipped.Dispose();
                        HOperatorSet.ClipRegion(ho_RegionBorder, out ho_RegionClipped, 0, hv_Index,
                            hv_OFM_Height - 1, hv_Index + 1);
                    }
                    hv_Rows1.Dispose(); hv_Columns1.Dispose();
                    HOperatorSet.GetRegionPoints(ho_RegionClipped, out hv_Rows1, out hv_Columns1);

                    if ((int)(new HTuple((new HTuple(hv_Rows1.TupleLength())).TupleEqual(0))) != 0)
                    {
                        continue;
                    }

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_Rows = hv_Rows.TupleConcat(
                                hv_Rows1.TupleMin());
                            hv_Rows.Dispose();
                            hv_Rows = ExpTmpLocalVar_Rows;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_Columns = hv_Columns.TupleConcat(
                                hv_Index);
                            hv_Columns.Dispose();
                            hv_Columns = ExpTmpLocalVar_Columns;
                        }
                    }
                }

                //* 有時後 斜邊 會轉錯（因為左側 edge 問題）
                //做弊，就不檢斜邊
                if ((int)(new HTuple((new HTuple(hv_Columns.TupleLength())).TupleEqual(0))) != 0)
                {
                    ho_GLASS_CHIPPING_REGION.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_GLASS_CHIPPING_REGION);
                    ho_GLASS_EDGE1_ALIGN.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_GLASS_EDGE1_ALIGN);
                    ho_GLASS_EDGE1.Dispose();
                    ho_ROI.Dispose();
                    ho_ROI_Border.Dispose();
                    ho_ImageReduced.Dispose();
                    ho_ImagePart.Dispose();
                    ho_ImagePart_OFM.Dispose();
                    ho_GLASS_EDGE1_OFM.Dispose();
                    ho_Image_ROI.Dispose();
                    ho_BKG_SAMP_1_ROI.Dispose();
                    ho_ImageReduced1.Dispose();
                    ho_BKG_SAMP_2_ROI.Dispose();
                    ho_Region.Dispose();
                    ho_RegionOpening1.Dispose();
                    ho_RegionBorder.Dispose();
                    ho_RegionClipped.Dispose();
                    ho_GLASS_TOP_EDGE.Dispose();
                    ho_GLASS_EDGE1_REGION_OFM.Dispose();
                    ho_GLASS_EDGE1_REGION_MOVE_OFM.Dispose();
                    ho_EDGE1_POLYGON.Dispose();
                    ho_CHIPPING_POLYGON.Dispose();
                    ho_L_Close_Polygon.Dispose();
                    ho_R_Close_Polygon.Dispose();
                    ho_TEMP.Dispose();
                    ho_GLASS_CHIPPING_CLOSED_POLYGON.Dispose();
                    ho_RegionFillUp.Dispose();
                    ho_RegionClipped1.Dispose();
                    ho_RegionOpening.Dispose();
                    ho_ConnectedRegions.Dispose();
                    ho_CHIPPING_C1.Dispose();
                    ho_CHIPPING_C3.Dispose();
                    ho_CHIPPING_C2.Dispose();
                    ho_CHIPPING_C4.Dispose();
                    ho_GLASS_EDGE1_POLYGEN_MOVE_OFM.Dispose();
                    ho_GLASS_EDGE1_FIT_MOVE_OFM.Dispose();

                    hv_SystemDict.Dispose();
                    hv_pixel_size.Dispose();
                    hv_JudgeDict.Dispose();
                    hv_chipping_mm_width.Dispose();
                    hv_chipping_mm_height.Dispose();
                    hv_KeyName.Dispose();
                    hv_is_mtg_exist.Dispose();
                    hv_is_edge_exist.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_chipping_mm_max.Dispose();
                    hv_chipping_pixel_max.Dispose();
                    hv_IS_MIRROW_ROW.Dispose();
                    hv_bottom_Position.Dispose();
                    hv_ver_Position.Dispose();
                    hv_ProductSpecDict.Dispose();
                    hv_glass_width.Dispose();
                    hv_GLASS_Width.Dispose();
                    hv_Area.Dispose();
                    hv_Length.Dispose();
                    hv_ROI_L1.Dispose();
                    hv_ROWs.Dispose();
                    hv_COLs.Dispose();
                    hv_ROI_Phi.Dispose();
                    hv_ROWsROI.Dispose();
                    hv_COLsROI.Dispose();
                    hv_HomMat2D_TEMP.Dispose();
                    hv_ROWsNew.Dispose();
                    hv_COLsNew.Dispose();
                    hv_RowMin.Dispose();
                    hv_ColMin.Dispose();
                    hv_Part_Width.Dispose();
                    hv_Part_Height.Dispose();
                    hv_AreaPart.Dispose();
                    hv_RowPart.Dispose();
                    hv_ColumnPart.Dispose();
                    hv_RowOFS.Dispose();
                    hv_ColOFS.Dispose();
                    hv_ang.Dispose();
                    hv_angdd.Dispose();
                    hv_HomMat2D.Dispose();
                    hv_HomMat2D1_Reflect.Dispose();
                    hv_OFM_Width.Dispose();
                    hv_OFM_Height.Dispose();
                    hv_HomMat2D_Edge_OFM.Dispose();
                    hv_HomMat2D_Edge_Reflect_OFM.Dispose();
                    hv_samping_row.Dispose();
                    hv_TL_POS.Dispose();
                    hv_SIZE.Dispose();
                    hv_BKG_GRAY_Min.Dispose();
                    hv_BKG_GRAY_Max.Dispose();
                    hv_BKG_GRAY_Range.Dispose();
                    hv_GLASS_GRAY_ADD.Dispose();
                    hv_Rows.Dispose();
                    hv_Columns.Dispose();
                    hv__VALs_.Dispose();
                    hv_Index.Dispose();
                    hv_Rows1.Dispose();
                    hv_Columns1.Dispose();
                    hv_sidx.Dispose();
                    hv_ROWsT.Dispose();
                    hv_COLsT.Dispose();
                    hv_ROWT_Sorted.Dispose();
                    hv_ROWsL.Dispose();
                    hv_COLsL.Dispose();
                    hv_MoveRowDist.Dispose();
                    hv_RowsL.Dispose();
                    hv_ColL.Dispose();
                    hv__COLs_.Dispose();
                    hv_EDGE_Col12.Dispose();
                    hv_HomMat2D_Edge_Reflect_Invert.Dispose();
                    hv_RowBegin.Dispose();
                    hv_ColBegin.Dispose();
                    hv_RowEnd.Dispose();
                    hv_ColEnd.Dispose();
                    hv_Nr.Dispose();
                    hv_Nc.Dispose();
                    hv_Dist.Dispose();

                    return;
                }

                //重構為 polygon region (若邊緣 region 有斷點時可連結起來)
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_Columns, out hv_sidx);
                hv_ROWsT.Dispose();
                hv_ROWsT = new HTuple();
                hv_COLsT.Dispose();
                hv_COLsT = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROWsT = hv_ROWsT.TupleConcat(
                                hv_Rows.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_ROWsT.Dispose();
                            hv_ROWsT = ExpTmpLocalVar_ROWsT;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_COLsT = hv_COLsT.TupleConcat(
                                hv_Columns.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_COLsT.Dispose();
                            hv_COLsT = ExpTmpLocalVar_COLsT;
                        }
                    }
                }
                ho_GLASS_TOP_EDGE.Dispose();
                HOperatorSet.GenRegionPolygon(out ho_GLASS_TOP_EDGE, hv_ROWsT, hv_COLsT);

                //1.將 標準線 轉 region，移至 玻璃邊緣最上面 region (因為擬合會有落差)
                //2.並且和 玻璃邊緣 region 做 polygon 封閉連結 並 填滿，即為 chipping region
                hv_ROWT_Sorted.Dispose();
                HOperatorSet.TupleSort(hv_ROWsT, out hv_ROWT_Sorted);


                //標準線 region 移至 玻璃邊緣 region 最上緣
                ho_GLASS_EDGE1_REGION_OFM.Dispose();
                HOperatorSet.GenRegionContourXld(ho_GLASS_EDGE1_OFM, out ho_GLASS_EDGE1_REGION_OFM,
                    "filled");
                hv_ROWsL.Dispose(); hv_COLsL.Dispose();
                HOperatorSet.GetRegionPoints(ho_GLASS_EDGE1_REGION_OFM, out hv_ROWsL, out hv_COLsL);

                hv_MoveRowDist.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_MoveRowDist = (hv_ROWT_Sorted.TupleSelect(
                        0)) - (hv_ROWsL.TupleMean());
                }
                ho_GLASS_EDGE1_REGION_MOVE_OFM.Dispose();
                HOperatorSet.MoveRegion(ho_GLASS_EDGE1_REGION_OFM, out ho_GLASS_EDGE1_REGION_MOVE_OFM,
                    hv_MoveRowDist, 0);
                //重構 標準線 region
                hv_RowsL.Dispose(); hv_ColL.Dispose();
                HOperatorSet.GetRegionPoints(ho_GLASS_EDGE1_REGION_MOVE_OFM, out hv_RowsL,
                    out hv_ColL);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_ColL, out hv_sidx);
                hv_ROWsL.Dispose();
                hv_ROWsL = new HTuple();
                hv_COLsL.Dispose();
                hv_COLsL = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROWsL = hv_ROWsL.TupleConcat(
                                hv_RowsL.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_ROWsL.Dispose();
                            hv_ROWsL = ExpTmpLocalVar_ROWsL;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_COLsL = hv_COLsL.TupleConcat(
                                hv_ColL.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_COLsL.Dispose();
                            hv_COLsL = ExpTmpLocalVar_COLsL;
                        }
                    }
                }

                //取得 標準線 和 玻璃上緣 region 的封閉 region
                ho_EDGE1_POLYGON.Dispose();
                HOperatorSet.GenRegionPolygon(out ho_EDGE1_POLYGON, hv_ROWsL, hv_COLsL);
                ho_CHIPPING_POLYGON.Dispose();
                HOperatorSet.GenRegionPolygon(out ho_CHIPPING_POLYGON, hv_ROWsT, hv_COLsT);
                //gen_region_polygon (GLASS_CHIPPING_POLYGON, [ROWsL,ROWsT], [COLsL,COLsT])
                //將 標準線 和 玻璃上緣 的 最左右點 連結
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_COLsT, out hv_sidx);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_L_Close_Polygon.Dispose();
                    HOperatorSet.GenRegionPolygon(out ho_L_Close_Polygon, ((hv_ROWsL.TupleSelect(
                        0))).TupleConcat(hv_ROWsT.TupleSelect(hv_sidx.TupleSelect(0))), ((hv_COLsL.TupleSelect(
                        0))).TupleConcat(hv_COLsT.TupleSelect(hv_sidx.TupleSelect(0))));
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_R_Close_Polygon.Dispose();
                    HOperatorSet.GenRegionPolygon(out ho_R_Close_Polygon, ((hv_ROWsL.TupleSelect(
                        (new HTuple(hv_ROWsL.TupleLength())) - 1))).TupleConcat(hv_ROWsT.TupleSelect(
                        hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1))), ((hv_COLsL.TupleSelect(
                        (new HTuple(hv_COLsL.TupleLength())) - 1))).TupleConcat(hv_COLsT.TupleSelect(
                        hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1))));
                }

                ho_TEMP.Dispose();
                HOperatorSet.ConcatObj(ho_EDGE1_POLYGON, ho_CHIPPING_POLYGON, out ho_TEMP);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_TEMP, ho_L_Close_Polygon, out ExpTmpOutVar_0);
                    ho_TEMP.Dispose();
                    ho_TEMP = ExpTmpOutVar_0;
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_TEMP, ho_R_Close_Polygon, out ExpTmpOutVar_0);
                    ho_TEMP.Dispose();
                    ho_TEMP = ExpTmpOutVar_0;
                }
                ho_GLASS_CHIPPING_CLOSED_POLYGON.Dispose();
                HOperatorSet.Union1(ho_TEMP, out ho_GLASS_CHIPPING_CLOSED_POLYGON);

                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_GLASS_CHIPPING_CLOSED_POLYGON, out ho_RegionFillUp);

                //裁切 標準線 左右範圍外的 region （clip 問題造成 要再查）
                hv__COLs_.Dispose();
                HOperatorSet.RegionFeatures(ho_EDGE1_POLYGON, (new HTuple("column1")).TupleConcat(
                    "column2"), out hv__COLs_);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RegionClipped1.Dispose();
                    HOperatorSet.ClipRegion(ho_RegionFillUp, out ho_RegionClipped1, 0, hv__COLs_.TupleSelect(
                        0), hv_OFM_Height - 1, hv__COLs_.TupleSelect(1));
                }

                //斷開 標準線
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionClipped1, out ho_RegionOpening, 1,
                    3);
                //分離 缺口
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);

                //過濾雜訊
                ho_CHIPPING_C1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_CHIPPING_C1, (new HTuple("width")).TupleConcat(
                    "height"), "and", (new HTuple(2)).TupleConcat(2), (new HTuple(9e9)).TupleConcat(
                    9e9));

                //如果 寬度夠大 且 夠長 直接算 chipping
                hv_Length.Dispose();
                HOperatorSet.LengthXld(ho_GLASS_EDGE1_OFM, out hv_Length);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_CHIPPING_C3.Dispose();
                    HOperatorSet.SelectShape(ho_CHIPPING_C1, out ho_CHIPPING_C3, (new HTuple("width")).TupleConcat(
                        "height"), "and", ((hv_Length / 3)).TupleConcat(4), hv_Length.TupleConcat(
                        9e9));
                }


                //刪除掉 左右兩側的 小region (因為在 導角處容易產生 ^ 形狀的玻璃圖像 region)
                hv_EDGE_Col12.Dispose();
                HOperatorSet.RegionFeatures(ho_GLASS_EDGE1_REGION_OFM, (new HTuple("column1")).TupleConcat(
                    "column2"), out hv_EDGE_Col12);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_CHIPPING_C2.Dispose();
                    HOperatorSet.SelectShape(ho_CHIPPING_C1, out ho_CHIPPING_C2, (new HTuple("column1")).TupleConcat(
                        "column2"), "and", (((hv_EDGE_Col12.TupleSelect(0)) + 1)).TupleConcat((hv_EDGE_Col12.TupleSelect(
                        0)) + 1), (((hv_EDGE_Col12.TupleSelect(1)) - 1)).TupleConcat((hv_EDGE_Col12.TupleSelect(
                        1)) - 1));
                }

                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_CHIPPING_C3, ho_CHIPPING_C2, out ExpTmpOutVar_0);
                    ho_CHIPPING_C3.Dispose();
                    ho_CHIPPING_C3 = ExpTmpOutVar_0;
                }


                if ((int)(hv_EdgeDir.TupleStrstr("hyp")) != 0)
                {
                    //斜邊 的 缺口 容易誤捉（因為圖形難轉正，只好限定 缺口高度來減少誤殺）(預計 斜邊會有大的缺口)
                    ho_CHIPPING_C4.Dispose();
                    HOperatorSet.SelectShape(ho_CHIPPING_C3, out ho_CHIPPING_C4, "height", "and",
                        8, 9e9);
                }
                else
                {
                    ho_CHIPPING_C4.Dispose();
                    HOperatorSet.CopyObj(ho_CHIPPING_C3, out ho_CHIPPING_C4, 1, -1);
                }


                //* 轉換到 旋轉前 角度
                hv_HomMat2D_Edge_Reflect_Invert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D_Edge_Reflect_OFM, out hv_HomMat2D_Edge_Reflect_Invert);
                //chipping region
                ho_GLASS_CHIPPING_REGION.Dispose();
                HOperatorSet.AffineTransRegion(ho_CHIPPING_C4, out ho_GLASS_CHIPPING_REGION,
                    hv_HomMat2D_Edge_Reflect_Invert, "nearest_neighbor");
                //校正後 的 標準邊緣 edge1 線
                ho_GLASS_EDGE1_POLYGEN_MOVE_OFM.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_GLASS_EDGE1_POLYGEN_MOVE_OFM, hv_ROWsL,
                    hv_COLsL);
                hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                HOperatorSet.FitLineContourXld(ho_GLASS_EDGE1_POLYGEN_MOVE_OFM, "tukey", -1,
                    0, 5, 2, out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd,
                    out hv_Nr, out hv_Nc, out hv_Dist);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_GLASS_EDGE1_FIT_MOVE_OFM.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_GLASS_EDGE1_FIT_MOVE_OFM, hv_RowBegin.TupleConcat(
                        hv_RowEnd), hv_ColBegin.TupleConcat(hv_ColEnd));
                }
                ho_GLASS_EDGE1_ALIGN.Dispose();
                HOperatorSet.AffineTransContourXld(ho_GLASS_EDGE1_FIT_MOVE_OFM, out ho_GLASS_EDGE1_ALIGN,
                    hv_HomMat2D_Edge_Reflect_Invert);

                ho_GLASS_EDGE1.Dispose();
                ho_ROI.Dispose();
                ho_ROI_Border.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_ImagePart_OFM.Dispose();
                ho_GLASS_EDGE1_OFM.Dispose();
                ho_Image_ROI.Dispose();
                ho_BKG_SAMP_1_ROI.Dispose();
                ho_ImageReduced1.Dispose();
                ho_BKG_SAMP_2_ROI.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionBorder.Dispose();
                ho_RegionClipped.Dispose();
                ho_GLASS_TOP_EDGE.Dispose();
                ho_GLASS_EDGE1_REGION_OFM.Dispose();
                ho_GLASS_EDGE1_REGION_MOVE_OFM.Dispose();
                ho_EDGE1_POLYGON.Dispose();
                ho_CHIPPING_POLYGON.Dispose();
                ho_L_Close_Polygon.Dispose();
                ho_R_Close_Polygon.Dispose();
                ho_TEMP.Dispose();
                ho_GLASS_CHIPPING_CLOSED_POLYGON.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionClipped1.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho_CHIPPING_C3.Dispose();
                ho_CHIPPING_C2.Dispose();
                ho_CHIPPING_C4.Dispose();
                ho_GLASS_EDGE1_POLYGEN_MOVE_OFM.Dispose();
                ho_GLASS_EDGE1_FIT_MOVE_OFM.Dispose();

                hv_SystemDict.Dispose();
                hv_pixel_size.Dispose();
                hv_JudgeDict.Dispose();
                hv_chipping_mm_width.Dispose();
                hv_chipping_mm_height.Dispose();
                hv_KeyName.Dispose();
                hv_is_mtg_exist.Dispose();
                hv_is_edge_exist.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_chipping_mm_max.Dispose();
                hv_chipping_pixel_max.Dispose();
                hv_IS_MIRROW_ROW.Dispose();
                hv_bottom_Position.Dispose();
                hv_ver_Position.Dispose();
                hv_ProductSpecDict.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_Area.Dispose();
                hv_Length.Dispose();
                hv_ROI_L1.Dispose();
                hv_ROWs.Dispose();
                hv_COLs.Dispose();
                hv_ROI_Phi.Dispose();
                hv_ROWsROI.Dispose();
                hv_COLsROI.Dispose();
                hv_HomMat2D_TEMP.Dispose();
                hv_ROWsNew.Dispose();
                hv_COLsNew.Dispose();
                hv_RowMin.Dispose();
                hv_ColMin.Dispose();
                hv_Part_Width.Dispose();
                hv_Part_Height.Dispose();
                hv_AreaPart.Dispose();
                hv_RowPart.Dispose();
                hv_ColumnPart.Dispose();
                hv_RowOFS.Dispose();
                hv_ColOFS.Dispose();
                hv_ang.Dispose();
                hv_angdd.Dispose();
                hv_HomMat2D.Dispose();
                hv_HomMat2D1_Reflect.Dispose();
                hv_OFM_Width.Dispose();
                hv_OFM_Height.Dispose();
                hv_HomMat2D_Edge_OFM.Dispose();
                hv_HomMat2D_Edge_Reflect_OFM.Dispose();
                hv_samping_row.Dispose();
                hv_TL_POS.Dispose();
                hv_SIZE.Dispose();
                hv_BKG_GRAY_Min.Dispose();
                hv_BKG_GRAY_Max.Dispose();
                hv_BKG_GRAY_Range.Dispose();
                hv_GLASS_GRAY_ADD.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv__VALs_.Dispose();
                hv_Index.Dispose();
                hv_Rows1.Dispose();
                hv_Columns1.Dispose();
                hv_sidx.Dispose();
                hv_ROWsT.Dispose();
                hv_COLsT.Dispose();
                hv_ROWT_Sorted.Dispose();
                hv_ROWsL.Dispose();
                hv_COLsL.Dispose();
                hv_MoveRowDist.Dispose();
                hv_RowsL.Dispose();
                hv_ColL.Dispose();
                hv__COLs_.Dispose();
                hv_EDGE_Col12.Dispose();
                hv_HomMat2D_Edge_Reflect_Invert.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_GLASS_EDGE1.Dispose();
                ho_ROI.Dispose();
                ho_ROI_Border.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImagePart.Dispose();
                ho_ImagePart_OFM.Dispose();
                ho_GLASS_EDGE1_OFM.Dispose();
                ho_Image_ROI.Dispose();
                ho_BKG_SAMP_1_ROI.Dispose();
                ho_ImageReduced1.Dispose();
                ho_BKG_SAMP_2_ROI.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionBorder.Dispose();
                ho_RegionClipped.Dispose();
                ho_GLASS_TOP_EDGE.Dispose();
                ho_GLASS_EDGE1_REGION_OFM.Dispose();
                ho_GLASS_EDGE1_REGION_MOVE_OFM.Dispose();
                ho_EDGE1_POLYGON.Dispose();
                ho_CHIPPING_POLYGON.Dispose();
                ho_L_Close_Polygon.Dispose();
                ho_R_Close_Polygon.Dispose();
                ho_TEMP.Dispose();
                ho_GLASS_CHIPPING_CLOSED_POLYGON.Dispose();
                ho_RegionFillUp.Dispose();
                ho_RegionClipped1.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho_CHIPPING_C3.Dispose();
                ho_CHIPPING_C2.Dispose();
                ho_CHIPPING_C4.Dispose();
                ho_GLASS_EDGE1_POLYGEN_MOVE_OFM.Dispose();
                ho_GLASS_EDGE1_FIT_MOVE_OFM.Dispose();

                hv_SystemDict.Dispose();
                hv_pixel_size.Dispose();
                hv_JudgeDict.Dispose();
                hv_chipping_mm_width.Dispose();
                hv_chipping_mm_height.Dispose();
                hv_KeyName.Dispose();
                hv_is_mtg_exist.Dispose();
                hv_is_edge_exist.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_chipping_mm_max.Dispose();
                hv_chipping_pixel_max.Dispose();
                hv_IS_MIRROW_ROW.Dispose();
                hv_bottom_Position.Dispose();
                hv_ver_Position.Dispose();
                hv_ProductSpecDict.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_Area.Dispose();
                hv_Length.Dispose();
                hv_ROI_L1.Dispose();
                hv_ROWs.Dispose();
                hv_COLs.Dispose();
                hv_ROI_Phi.Dispose();
                hv_ROWsROI.Dispose();
                hv_COLsROI.Dispose();
                hv_HomMat2D_TEMP.Dispose();
                hv_ROWsNew.Dispose();
                hv_COLsNew.Dispose();
                hv_RowMin.Dispose();
                hv_ColMin.Dispose();
                hv_Part_Width.Dispose();
                hv_Part_Height.Dispose();
                hv_AreaPart.Dispose();
                hv_RowPart.Dispose();
                hv_ColumnPart.Dispose();
                hv_RowOFS.Dispose();
                hv_ColOFS.Dispose();
                hv_ang.Dispose();
                hv_angdd.Dispose();
                hv_HomMat2D.Dispose();
                hv_HomMat2D1_Reflect.Dispose();
                hv_OFM_Width.Dispose();
                hv_OFM_Height.Dispose();
                hv_HomMat2D_Edge_OFM.Dispose();
                hv_HomMat2D_Edge_Reflect_OFM.Dispose();
                hv_samping_row.Dispose();
                hv_TL_POS.Dispose();
                hv_SIZE.Dispose();
                hv_BKG_GRAY_Min.Dispose();
                hv_BKG_GRAY_Max.Dispose();
                hv_BKG_GRAY_Range.Dispose();
                hv_GLASS_GRAY_ADD.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv__VALs_.Dispose();
                hv_Index.Dispose();
                hv_Rows1.Dispose();
                hv_Columns1.Dispose();
                hv_sidx.Dispose();
                hv_ROWsT.Dispose();
                hv_COLsT.Dispose();
                hv_ROWT_Sorted.Dispose();
                hv_ROWsL.Dispose();
                hv_COLsL.Dispose();
                hv_MoveRowDist.Dispose();
                hv_RowsL.Dispose();
                hv_ColL.Dispose();
                hv__COLs_.Dispose();
                hv_EDGE_Col12.Dispose();
                hv_HomMat2D_Edge_Reflect_Invert.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();

                
            }
        }

        public void IMAGE_EMPHASIZE_FOR_ALIGN(HObject ho_Image, out HObject ho_Image_FOR_ALIGN,
            HTuple hv_Params_Dict)
        {




            // Local iconic variables 

            HObject ho_Image_Illuminate, ho_Image_Emphasize;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image_FOR_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_Image_Illuminate);
            HOperatorSet.GenEmptyObj(out ho_Image_Emphasize);
            try
            {
                //均衡亮均不均
                ho_Image_Illuminate.Dispose();
                HOperatorSet.Illuminate(ho_Image, out ho_Image_Illuminate, 150, 150, 0.8);
                //強化邊緣
                ho_Image_Emphasize.Dispose();
                HOperatorSet.Emphasize(ho_Image_Illuminate, out ho_Image_Emphasize, 5, 5, 3);
                ho_Image_FOR_ALIGN.Dispose();
                HOperatorSet.GrayClosingRect(ho_Image_Emphasize, out ho_Image_FOR_ALIGN, 15,
                    15);

                ho_Image_Illuminate.Dispose();
                ho_Image_Emphasize.Dispose();


                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Image_Illuminate.Dispose();
                ho_Image_Emphasize.Dispose();


                
            }
        }

        public void IMAGE_EMPHASIZE_FOR_DETECT(HObject ho_Image, out HObject ho_ImageResult,
            HTuple hv_Params_Dict)
        {



            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageResult);
            ho_ImageResult.Dispose();
            HOperatorSet.TextureLaws(ho_Image, out ho_ImageResult, "ll", 5, 5);

            //texture_laws (Image, ImageResult2, 'le', 0, 5)
            //gray_opening_rect (ImageResult2, ImageOpening, 11, 1)

            //emphasize (ImageResult, ImageEmphasize, 7, 7, 5)
            //gray_opening_rect (ImageEmphasize, ImageOpening1, 55, 1)




            return;
        }

        public void LINE_EXTEND_POLYGEN(HObject ho_PolygenBase, out HObject ho_PolygenExtend,
            HTuple hv_LineOriDir, HTuple hv_ExtendDir, HTuple hv_iRowEx, HTuple hv_iColEx,
            out HTuple hv_ROWsExtend, out HTuple hv_COLsExtend)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_ROWsBase = new HTuple(), hv_COLsBase = new HTuple();
            HTuple hv_sidx = new HTuple(), hv_ROWsBase2 = new HTuple();
            HTuple hv_COLsBase2 = new HTuple(), hv_Index = new HTuple();
            HTuple hv_ExLessBase = new HTuple(), hv_fidx = new HTuple();
            HTuple hv_COLsBase3 = new HTuple(), hv_ROWsBase3 = new HTuple();
            HTuple hv__COLsExtend = new HTuple(), hv__ROWsExtend = new HTuple();
            HTuple hv_ExGreaterBase = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_PolygenExtend);
            hv_ROWsExtend = new HTuple();
            hv_COLsExtend = new HTuple();
            try
            {

                hv_ROWsBase.Dispose(); hv_COLsBase.Dispose();
                HOperatorSet.GetContourXld(ho_PolygenBase, out hv_ROWsBase, out hv_COLsBase);

                //要延伸的方向
                //(做排序 方便大小比較)
                if ((int)((new HTuple(hv_ExtendDir.TupleEqual("left"))).TupleOr(new HTuple(hv_ExtendDir.TupleEqual(
                    "right")))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_COLsBase, out hv_sidx);
                }
                else
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_ROWsBase, out hv_sidx);
                }

                //重構 Base
                hv_ROWsBase2.Dispose();
                hv_ROWsBase2 = new HTuple();
                hv_COLsBase2.Dispose();
                hv_COLsBase2 = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROWsBase2 = hv_ROWsBase2.TupleConcat(
                                hv_ROWsBase.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_ROWsBase2.Dispose();
                            hv_ROWsBase2 = ExpTmpLocalVar_ROWsBase2;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_COLsBase2 = hv_COLsBase2.TupleConcat(
                                hv_COLsBase.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_COLsBase2.Dispose();
                            hv_COLsBase2 = ExpTmpLocalVar_COLsBase2;
                        }
                    }
                }

                //往左延伸
                if ((int)(new HTuple(hv_ExtendDir.TupleEqual("left"))) != 0)
                {
                    //延伸點 COL 是否比 COLsBase 數組小
                    hv_ExLessBase.Dispose();
                    HOperatorSet.TupleLessElem(hv_iColEx, hv_COLsBase2, out hv_ExLessBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindFirst(hv_ExLessBase, 1, out hv_fidx);

                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_COLsBase2.TupleLength())) - 1);
                        }
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_ROWsBase2.TupleLength())) - 1);
                        }

                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_iColEx, hv_COLsBase3);
                        }
                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_iRowEx, hv_ROWsBase3);
                        }
                    }

                }
                else if ((int)(new HTuple(hv_ExtendDir.TupleEqual("right"))) != 0)
                {
                    //往右延伸
                    hv_ExGreaterBase.Dispose();
                    HOperatorSet.TupleGreaterElem(hv_iColEx, hv_COLsBase2, out hv_ExGreaterBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindLast(hv_ExGreaterBase, 1, out hv_fidx);
                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }

                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_ROWsBase3, hv_iRowEx);
                        }
                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_COLsBase3, hv_iColEx);
                        }
                    }
                }
                else if ((int)(new HTuple(hv_ExtendDir.TupleEqual("up"))) != 0)
                {
                    //延伸點 iROWEx 是否比 ROWsBase 數組小
                    hv_ExLessBase.Dispose();
                    HOperatorSet.TupleLessElem(hv_iRowEx, hv_ROWsBase2, out hv_ExLessBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindFirst(hv_ExLessBase, 1, out hv_fidx);
                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_ROWsBase2.TupleLength())) - 1);
                        }
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_COLsBase2.TupleLength())) - 1);
                        }

                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_iRowEx, hv_ROWsBase3);
                        }
                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_iColEx, hv_COLsBase3);
                        }
                    }
                }
                else if ((int)(new HTuple(hv_ExtendDir.TupleEqual("down"))) != 0)
                {
                    //往下延伸
                    //延伸點 iROWEx 是否比 ROWsBase 數組大
                    hv_ExGreaterBase.Dispose();
                    HOperatorSet.TupleGreaterElem(hv_iRowEx, hv_ROWsBase2, out hv_ExGreaterBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindLast(hv_ExGreaterBase, 1, out hv_fidx);
                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }

                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_ROWsBase3, hv_iRowEx);
                        }
                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_COLsBase3, hv_iColEx);
                        }
                    }
                }

                if ((int)(new HTuple(hv_fidx.TupleEqual(-1))) != 0)
                {
                    hv_ROWsExtend.Dispose();
                    hv_ROWsExtend = new HTuple(hv_ROWsBase);
                    hv_COLsExtend.Dispose();
                    hv_COLsExtend = new HTuple(hv_COLsBase);

                    hv_ROWsBase.Dispose();
                    hv_COLsBase.Dispose();
                    hv_sidx.Dispose();
                    hv_ROWsBase2.Dispose();
                    hv_COLsBase2.Dispose();
                    hv_Index.Dispose();
                    hv_ExLessBase.Dispose();
                    hv_fidx.Dispose();
                    hv_COLsBase3.Dispose();
                    hv_ROWsBase3.Dispose();
                    hv__COLsExtend.Dispose();
                    hv__ROWsExtend.Dispose();
                    hv_ExGreaterBase.Dispose();

                    return;
                }

                //* 恢復原本的 點順序
                hv_ROWsExtend.Dispose();
                hv_ROWsExtend = new HTuple();
                hv_COLsExtend.Dispose();
                hv_COLsExtend = new HTuple();
                if ((int)(new HTuple(hv_LineOriDir.TupleEqual("left_to_right"))) != 0)
                {
                    //重構 Base
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__COLsExtend, out hv_sidx);
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }
                else if ((int)(new HTuple(hv_LineOriDir.TupleEqual("right_to_left"))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__COLsExtend, out hv_sidx);
                    for (hv_Index = (new HTuple(hv_sidx.TupleLength())) - 1; (int)hv_Index >= 0; hv_Index = (int)hv_Index + -1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }
                else if ((int)(new HTuple(hv_LineOriDir.TupleEqual("up_to_down"))) != 0)
                {
                    //重構 Base
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__ROWsExtend, out hv_sidx);
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }
                else if ((int)(new HTuple(hv_LineOriDir.TupleEqual("down_to_up"))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__ROWsExtend, out hv_sidx);
                    for (hv_Index = (new HTuple(hv_sidx.TupleLength())) - 1; (int)hv_Index >= 0; hv_Index = (int)hv_Index + -1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }

                ho_PolygenExtend.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_PolygenExtend, hv_ROWsExtend, hv_COLsExtend);


                hv_ROWsBase.Dispose();
                hv_COLsBase.Dispose();
                hv_sidx.Dispose();
                hv_ROWsBase2.Dispose();
                hv_COLsBase2.Dispose();
                hv_Index.Dispose();
                hv_ExLessBase.Dispose();
                hv_fidx.Dispose();
                hv_COLsBase3.Dispose();
                hv_ROWsBase3.Dispose();
                hv__COLsExtend.Dispose();
                hv__ROWsExtend.Dispose();
                hv_ExGreaterBase.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_ROWsBase.Dispose();
                hv_COLsBase.Dispose();
                hv_sidx.Dispose();
                hv_ROWsBase2.Dispose();
                hv_COLsBase2.Dispose();
                hv_Index.Dispose();
                hv_ExLessBase.Dispose();
                hv_fidx.Dispose();
                hv_COLsBase3.Dispose();
                hv_ROWsBase3.Dispose();
                hv__COLsExtend.Dispose();
                hv__ROWsExtend.Dispose();
                hv_ExGreaterBase.Dispose();

                
            }
        }

        public void LINE_EXTEND_POLYGEN_COPY_1(HObject ho_PolygenBase, out HObject ho_PolygenExtend,
            HTuple hv_LineOriDir, HTuple hv_ExtendDir, HTuple hv_iRowEx, HTuple hv_iColEx,
            out HTuple hv_ROWsExtend, out HTuple hv_COLsExtend)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_ROWsBase = new HTuple(), hv_COLsBase = new HTuple();
            HTuple hv_sidx = new HTuple(), hv_ROWsBase2 = new HTuple();
            HTuple hv_COLsBase2 = new HTuple(), hv_Index = new HTuple();
            HTuple hv_ExLessBase = new HTuple(), hv_fidx = new HTuple();
            HTuple hv_COLsBase3 = new HTuple(), hv_ROWsBase3 = new HTuple();
            HTuple hv__COLsExtend = new HTuple(), hv__ROWsExtend = new HTuple();
            HTuple hv_ExGreaterBase = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_PolygenExtend);
            hv_ROWsExtend = new HTuple();
            hv_COLsExtend = new HTuple();
            try
            {

                hv_ROWsBase.Dispose(); hv_COLsBase.Dispose();
                HOperatorSet.GetContourXld(ho_PolygenBase, out hv_ROWsBase, out hv_COLsBase);

                //要延伸的方向
                //(做排序 方便大小比較)
                if ((int)((new HTuple(hv_ExtendDir.TupleEqual("left"))).TupleOr(new HTuple(hv_ExtendDir.TupleEqual(
                    "right")))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_COLsBase, out hv_sidx);
                }
                else
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_ROWsBase, out hv_sidx);
                }

                //重構 Base
                hv_ROWsBase2.Dispose();
                hv_ROWsBase2 = new HTuple();
                hv_COLsBase2.Dispose();
                hv_COLsBase2 = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROWsBase2 = hv_ROWsBase2.TupleConcat(
                                hv_ROWsBase.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_ROWsBase2.Dispose();
                            hv_ROWsBase2 = ExpTmpLocalVar_ROWsBase2;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_COLsBase2 = hv_COLsBase2.TupleConcat(
                                hv_COLsBase.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_COLsBase2.Dispose();
                            hv_COLsBase2 = ExpTmpLocalVar_COLsBase2;
                        }
                    }
                }

                //往左延伸
                if ((int)(new HTuple(hv_ExtendDir.TupleEqual("left"))) != 0)
                {
                    //延伸點 COL 是否比 COLsBase 數組小
                    hv_ExLessBase.Dispose();
                    HOperatorSet.TupleLessElem(hv_iColEx, hv_COLsBase2, out hv_ExLessBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindFirst(hv_ExLessBase, 1, out hv_fidx);

                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_COLsBase2.TupleLength())) - 1);
                        }
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_ROWsBase2.TupleLength())) - 1);
                        }

                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_iColEx, hv_COLsBase3);
                        }
                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_iRowEx, hv_ROWsBase3);
                        }
                    }

                }
                else if ((int)(new HTuple(hv_ExtendDir.TupleEqual("right"))) != 0)
                {
                    //往右延伸
                    hv_ExGreaterBase.Dispose();
                    HOperatorSet.TupleGreaterElem(hv_iColEx, hv_COLsBase2, out hv_ExGreaterBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindFirst(hv_ExGreaterBase, 1, out hv_fidx);
                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }

                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_ROWsBase3, hv_iRowEx);
                        }
                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_COLsBase3, hv_iColEx);
                        }
                    }
                }
                else if ((int)(new HTuple(hv_ExtendDir.TupleEqual("up"))) != 0)
                {
                    //延伸點 iROWEx 是否比 ROWsBase 數組小
                    hv_ExLessBase.Dispose();
                    HOperatorSet.TupleLessElem(hv_iRowEx, hv_ROWsBase2, out hv_ExLessBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindFirst(hv_ExLessBase, 1, out hv_fidx);
                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_ROWsBase2.TupleLength())) - 1);
                        }
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                hv_fidx, (new HTuple(hv_COLsBase2.TupleLength())) - 1);
                        }

                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_iRowEx, hv_ROWsBase3);
                        }
                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_iColEx, hv_COLsBase3);
                        }
                    }
                }
                else if ((int)(new HTuple(hv_ExtendDir.TupleEqual("down"))) != 0)
                {
                    //往下延伸
                    //延伸點 iROWEx 是否比 ROWsBase 數組大
                    hv_ExGreaterBase.Dispose();
                    HOperatorSet.TupleGreaterElem(hv_iRowEx, hv_ROWsBase2, out hv_ExGreaterBase);
                    hv_fidx.Dispose();
                    HOperatorSet.TupleFindFirst(hv_ExGreaterBase, 1, out hv_fidx);
                    if ((int)(new HTuple(hv_fidx.TupleNotEqual(-1))) != 0)
                    {
                        //剔除 0~fidx 元素
                        hv_ROWsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ROWsBase3 = hv_ROWsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }
                        hv_COLsBase3.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_COLsBase3 = hv_COLsBase2.TupleSelectRange(
                                0, hv_fidx);
                        }

                        hv__ROWsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__ROWsExtend = new HTuple();
                            hv__ROWsExtend = hv__ROWsExtend.TupleConcat(hv_ROWsBase3, hv_iRowEx);
                        }
                        hv__COLsExtend.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv__COLsExtend = new HTuple();
                            hv__COLsExtend = hv__COLsExtend.TupleConcat(hv_COLsBase3, hv_iColEx);
                        }
                    }
                }

                if ((int)(new HTuple(hv_fidx.TupleEqual(-1))) != 0)
                {
                    hv_ROWsExtend.Dispose();
                    hv_ROWsExtend = new HTuple(hv_ROWsBase);
                    hv_COLsExtend.Dispose();
                    hv_COLsExtend = new HTuple(hv_COLsBase);

                    hv_ROWsBase.Dispose();
                    hv_COLsBase.Dispose();
                    hv_sidx.Dispose();
                    hv_ROWsBase2.Dispose();
                    hv_COLsBase2.Dispose();
                    hv_Index.Dispose();
                    hv_ExLessBase.Dispose();
                    hv_fidx.Dispose();
                    hv_COLsBase3.Dispose();
                    hv_ROWsBase3.Dispose();
                    hv__COLsExtend.Dispose();
                    hv__ROWsExtend.Dispose();
                    hv_ExGreaterBase.Dispose();

                    return;
                }

                //* 恢復原本的 點順序
                hv_ROWsExtend.Dispose();
                hv_ROWsExtend = new HTuple();
                hv_COLsExtend.Dispose();
                hv_COLsExtend = new HTuple();
                if ((int)(new HTuple(hv_LineOriDir.TupleEqual("left_to_right"))) != 0)
                {
                    //重構 Base
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__COLsExtend, out hv_sidx);
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }
                else if ((int)(new HTuple(hv_LineOriDir.TupleEqual("right_to_left"))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__COLsExtend, out hv_sidx);
                    for (hv_Index = (new HTuple(hv_sidx.TupleLength())) - 1; (int)hv_Index >= 0; hv_Index = (int)hv_Index + -1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }
                else if ((int)(new HTuple(hv_LineOriDir.TupleEqual("up_to_down"))) != 0)
                {
                    //重構 Base
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__ROWsExtend, out hv_sidx);
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }
                else if ((int)(new HTuple(hv_LineOriDir.TupleEqual("down_to_up"))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv__ROWsExtend, out hv_sidx);
                    for (hv_Index = (new HTuple(hv_sidx.TupleLength())) - 1; (int)hv_Index >= 0; hv_Index = (int)hv_Index + -1)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_ROWsExtend = hv_ROWsExtend.TupleConcat(
                                    hv__ROWsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_ROWsExtend.Dispose();
                                hv_ROWsExtend = ExpTmpLocalVar_ROWsExtend;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_COLsExtend = hv_COLsExtend.TupleConcat(
                                    hv__COLsExtend.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                                hv_COLsExtend.Dispose();
                                hv_COLsExtend = ExpTmpLocalVar_COLsExtend;
                            }
                        }
                    }
                }

                ho_PolygenExtend.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_PolygenExtend, hv_ROWsExtend, hv_COLsExtend);


                hv_ROWsBase.Dispose();
                hv_COLsBase.Dispose();
                hv_sidx.Dispose();
                hv_ROWsBase2.Dispose();
                hv_COLsBase2.Dispose();
                hv_Index.Dispose();
                hv_ExLessBase.Dispose();
                hv_fidx.Dispose();
                hv_COLsBase3.Dispose();
                hv_ROWsBase3.Dispose();
                hv__COLsExtend.Dispose();
                hv__ROWsExtend.Dispose();
                hv_ExGreaterBase.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_ROWsBase.Dispose();
                hv_COLsBase.Dispose();
                hv_sidx.Dispose();
                hv_ROWsBase2.Dispose();
                hv_COLsBase2.Dispose();
                hv_Index.Dispose();
                hv_ExLessBase.Dispose();
                hv_fidx.Dispose();
                hv_COLsBase3.Dispose();
                hv_ROWsBase3.Dispose();
                hv__COLsExtend.Dispose();
                hv__ROWsExtend.Dispose();
                hv_ExGreaterBase.Dispose();

                
            }
        }

        public void LINEs_VH_INTERSECTION(HObject ho_HOR_LIne, HObject ho_VER_Line, HTuple hv_iHOR_Side,
            HTuple hv_iVER_Side, out HTuple hv_iROW, out HTuple hv_iCOL)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_RowH = new HTuple(), hv_ColH = new HTuple();
            HTuple hv_sidx = new HTuple(), hv_BeginRowH = new HTuple();
            HTuple hv_BeginColH = new HTuple(), hv_EndRowH = new HTuple();
            HTuple hv_EndColH = new HTuple(), hv_RowV = new HTuple();
            HTuple hv_ColV = new HTuple(), hv_BeginRowV = new HTuple();
            HTuple hv_BeginColV = new HTuple(), hv_EndRowV = new HTuple();
            HTuple hv_EndColV = new HTuple(), hv_IsOverlapping = new HTuple();
            // Initialize local and output iconic variables 
            hv_iROW = new HTuple();
            hv_iCOL = new HTuple();
            try
            {

                hv_RowH.Dispose(); hv_ColH.Dispose();
                HOperatorSet.GetContourXld(ho_HOR_LIne, out hv_RowH, out hv_ColH);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_ColH, out hv_sidx);

                if ((int)(new HTuple(hv_iHOR_Side.TupleEqual("left"))) != 0)
                {
                    hv_BeginRowH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowH = hv_RowH.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_BeginColH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColH = hv_ColH.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_EndRowH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowH = hv_RowH.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                    hv_EndColH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColH = hv_ColH.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                }
                else
                {
                    hv_BeginRowH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowH = hv_RowH.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                    hv_BeginColH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColH = hv_ColH.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                    hv_EndRowH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowH = hv_RowH.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_EndColH.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColH = hv_ColH.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                }

                hv_RowV.Dispose(); hv_ColV.Dispose();
                HOperatorSet.GetContourXld(ho_VER_Line, out hv_RowV, out hv_ColV);
                hv_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_RowV, out hv_sidx);
                if ((int)(new HTuple(hv_iVER_Side.TupleEqual("up"))) != 0)
                {
                    hv_BeginRowV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowV = hv_RowV.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_BeginColV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColV = hv_ColV.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_EndRowV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowV = hv_RowV.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                    hv_EndColV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColV = hv_ColV.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                }
                else
                {
                    hv_BeginRowV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRowV = hv_RowV.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                    hv_BeginColV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginColV = hv_ColV.TupleSelect(
                            hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1));
                    }
                    hv_EndRowV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndRowV = hv_RowV.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_EndColV.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_EndColV = hv_ColV.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                }


                hv_iROW.Dispose(); hv_iCOL.Dispose(); hv_IsOverlapping.Dispose();
                HOperatorSet.IntersectionLines(hv_BeginRowH, hv_BeginColH, hv_EndRowH, hv_EndColH,
                    hv_BeginRowV, hv_BeginColV, hv_EndRowV, hv_EndColV, out hv_iROW, out hv_iCOL,
                    out hv_IsOverlapping);


                hv_RowH.Dispose();
                hv_ColH.Dispose();
                hv_sidx.Dispose();
                hv_BeginRowH.Dispose();
                hv_BeginColH.Dispose();
                hv_EndRowH.Dispose();
                hv_EndColH.Dispose();
                hv_RowV.Dispose();
                hv_ColV.Dispose();
                hv_BeginRowV.Dispose();
                hv_BeginColV.Dispose();
                hv_EndRowV.Dispose();
                hv_EndColV.Dispose();
                hv_IsOverlapping.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_RowH.Dispose();
                hv_ColH.Dispose();
                hv_sidx.Dispose();
                hv_BeginRowH.Dispose();
                hv_BeginColH.Dispose();
                hv_EndRowH.Dispose();
                hv_EndColH.Dispose();
                hv_RowV.Dispose();
                hv_ColV.Dispose();
                hv_BeginRowV.Dispose();
                hv_BeginColV.Dispose();
                hv_EndRowV.Dispose();
                hv_EndColV.Dispose();
                hv_IsOverlapping.Dispose();

                
            }
        }

        public void OUTLIER_EDGE4_FILTER(HObject ho_Image, HObject ho_Multi_Edges_Polygen_Split,
            out HObject ho_Multi_Edges_Polygen_Filter, HTuple hv_ConnDir, HTuple hv_FilterDistThr,
            HTuple hv_FilterLengthThr)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Multi_Polygen_Conn, ho_PPP, ho__Polygon = null;

            // Local control variables 

            HTuple hv_RowBegin = new HTuple(), hv_ColBegin = new HTuple();
            HTuple hv_RowEnd = new HTuple(), hv_ColEnd = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            HTuple hv_Number = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Length = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Col = new HTuple(), hv_RowProj1 = new HTuple();
            HTuple hv_ColProj1 = new HTuple(), hv_RowProj2 = new HTuple();
            HTuple hv_ColProj2 = new HTuple(), hv_Dist1 = new HTuple();
            HTuple hv_Dist2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Multi_Edges_Polygen_Filter);
            HOperatorSet.GenEmptyObj(out ho_Multi_Polygen_Conn);
            HOperatorSet.GenEmptyObj(out ho_PPP);
            HOperatorSet.GenEmptyObj(out ho__Polygon);
            try
            {

                ho_Multi_Polygen_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_Multi_Edges_Polygen_Split, out ho_Multi_Polygen_Conn,
                    hv_ConnDir);
                hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                HOperatorSet.FitLineContourXld(ho_Multi_Polygen_Conn, "tukey", -1, 0, 5, 2,
                    out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr,
                    out hv_Nc, out hv_Dist);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_PPP.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_PPP, hv_RowBegin.TupleConcat(hv_RowEnd),
                        hv_ColBegin.TupleConcat(hv_ColEnd));
                }

                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_Multi_Edges_Polygen_Split, out hv_Number);
                ho_Multi_Edges_Polygen_Filter.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Multi_Edges_Polygen_Filter);
                HTuple end_val7 = hv_Number;
                HTuple step_val7 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val7, step_val7); hv_Index = hv_Index.TupleAdd(step_val7))
                {

                    ho__Polygon.Dispose();
                    HOperatorSet.SelectObj(ho_Multi_Edges_Polygen_Split, out ho__Polygon, hv_Index);

                    hv_Length.Dispose();
                    HOperatorSet.LengthXld(ho__Polygon, out hv_Length);
                    if ((int)(new HTuple(hv_Length.TupleLess(hv_FilterLengthThr))) != 0)
                    {
                        continue;
                    }

                    hv_Row.Dispose(); hv_Col.Dispose();
                    HOperatorSet.GetContourXld(ho__Polygon, out hv_Row, out hv_Col);
                    //for Index1 := 0 to |Row|-1 by 1
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowProj1.Dispose(); hv_ColProj1.Dispose();
                        HOperatorSet.ProjectionPl(hv_Row.TupleSelect(0), hv_Col.TupleSelect(0),
                            hv_RowBegin, hv_ColBegin, hv_RowEnd, hv_ColEnd, out hv_RowProj1, out hv_ColProj1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowProj2.Dispose(); hv_ColProj2.Dispose();
                        HOperatorSet.ProjectionPl(hv_Row.TupleSelect(1), hv_Col.TupleSelect(1),
                            hv_RowBegin, hv_ColBegin, hv_RowEnd, hv_ColEnd, out hv_RowProj2, out hv_ColProj2);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Dist1.Dispose();
                        HOperatorSet.DistancePp(hv_Row.TupleSelect(0), hv_Col.TupleSelect(0), hv_RowProj1,
                            hv_ColProj1, out hv_Dist1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Dist2.Dispose();
                        HOperatorSet.DistancePp(hv_Row.TupleSelect(1), hv_Col.TupleSelect(1), hv_RowProj2,
                            hv_ColProj2, out hv_Dist2);
                    }
                    if ((int)((new HTuple(hv_Dist1.TupleGreater(hv_FilterDistThr))).TupleOr(
                        new HTuple(hv_Dist2.TupleGreater(hv_FilterDistThr)))) != 0)
                    {
                        continue;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Multi_Edges_Polygen_Filter, ho__Polygon, out ExpTmpOutVar_0
                            );
                        ho_Multi_Edges_Polygen_Filter.Dispose();
                        ho_Multi_Edges_Polygen_Filter = ExpTmpOutVar_0;
                    }
                    //endfor
                }

                ho_Multi_Polygen_Conn.Dispose();
                ho_PPP.Dispose();
                ho__Polygon.Dispose();

                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Length.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_RowProj1.Dispose();
                hv_ColProj1.Dispose();
                hv_RowProj2.Dispose();
                hv_ColProj2.Dispose();
                hv_Dist1.Dispose();
                hv_Dist2.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Multi_Polygen_Conn.Dispose();
                ho_PPP.Dispose();
                ho__Polygon.Dispose();

                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Length.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_RowProj1.Dispose();
                hv_ColProj1.Dispose();
                hv_RowProj2.Dispose();
                hv_ColProj2.Dispose();
                hv_Dist1.Dispose();
                hv_Dist2.Dispose();

                
            }
        }

        public void PANEL_AA_CONN_SPLIT_EDGE4(HObject ho_Image, HTuple hv_ParamsDict,
            HTuple hv_PANEL_Split_Edge4_ALL_Dcit, out HTuple hv_PANEL_Conn_Edge4_ALL_Dict)
        {




            // Local iconic variables 

            HObject ho_UP_EDGE1, ho_UP_EDGE2, ho_UP_EDGE3;
            HObject ho_BT_EDGE1, ho_BT_EDGE2, ho_BT_EDGE3, ho_LEFT_EDGE1;
            HObject ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_RIGHT_EDGE3, ho_RIGHT_EDGE4;
            HObject ho_UP_EDGE1_Conn, ho_UP_EDGE2_Conn, ho_UP_EDGE3_Conn;
            HObject ho_BT_EDGE1_Conn, ho_BT_EDGE2_Conn, ho_BT_EDGE3_Conn;
            HObject ho_LEFT_EDGE1_Conn, ho_LEFT_EDGE2_Conn, ho_LEFT_EDGE3_Conn;
            HObject ho_RIGHT_EDGE3_Conn, ho_RIGHT_EDGE4_Conn;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1_Conn);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2_Conn);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3_Conn);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1_Conn);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2_Conn);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3_Conn);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1_Conn);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2_Conn);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3_Conn);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3_Conn);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4_Conn);
            hv_PANEL_Conn_Edge4_ALL_Dict = new HTuple();
            try
            {
                //水平線 -上
                ho_UP_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "up_edge1");
                ho_UP_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE2, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "up_edge2");
                ho_UP_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE3, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "up_edge3");
                //get_dict_object (UP_EDGE4, PANEL_Split_Edge4_ALL_Dcit, 'up_edge4')

                //水平線 -下
                ho_BT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "bottom_edge1");
                ho_BT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE2, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "bottom_edge2");
                ho_BT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE3, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "bottom_edge3");
                //get_dict_object (BT_EDGE4, PANEL_Split_Edge4_ALL_Dcit, 'bottom_edge4')
                //垂直線 -左
                ho_LEFT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE1, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "left_edge1");
                ho_LEFT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE2, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "left_edge2");
                ho_LEFT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE3, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "left_edge3");
                //get_dict_object (LEFT_EDGE4, PANEL_Split_Edge4_ALL_Dcit, 'left_edge4')
                //垂直線 -右
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "right_edge3");
                ho_RIGHT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE4, hv_PANEL_Split_Edge4_ALL_Dcit,
                    "right_edge4");



                //* 連結線段
                //up
                ho_UP_EDGE1_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_UP_EDGE1, out ho_UP_EDGE1_Conn, "left_to_right");
                ho_UP_EDGE2_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_UP_EDGE2, out ho_UP_EDGE2_Conn, "left_to_right");
                ho_UP_EDGE3_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_UP_EDGE3, out ho_UP_EDGE3_Conn, "left_to_right");
                //CONN_SPLIT_POLYGON (Image, UP_EDGE4, UP_EDGE4_Conn, 'left_to_right')
                //bottom
                ho_BT_EDGE1_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_BT_EDGE1, out ho_BT_EDGE1_Conn, "left_to_right");
                ho_BT_EDGE2_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_BT_EDGE2, out ho_BT_EDGE2_Conn, "left_to_right");
                ho_BT_EDGE3_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_BT_EDGE3, out ho_BT_EDGE3_Conn, "left_to_right");
                //CONN_SPLIT_POLYGON (Image, BT_EDGE4, BT_EDGE4_Conn, 'left_to_right')
                //left
                ho_LEFT_EDGE1_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_LEFT_EDGE1, out ho_LEFT_EDGE1_Conn, "up_to_down");
                ho_LEFT_EDGE2_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_LEFT_EDGE2, out ho_LEFT_EDGE2_Conn, "up_to_down");
                ho_LEFT_EDGE3_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_LEFT_EDGE3, out ho_LEFT_EDGE3_Conn, "up_to_down");
                //CONN_SPLIT_POLYGON (Image, LEFT_EDGE4, LEFT_EDGE4_Conn, 'up_to_down')
                //right
                ho_RIGHT_EDGE3_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_RIGHT_EDGE3, out ho_RIGHT_EDGE3_Conn, "up_to_down");
                ho_RIGHT_EDGE4_Conn.Dispose();
                CONN_SPLIT_POLYGON(ho_Image, ho_RIGHT_EDGE4, out ho_RIGHT_EDGE4_Conn, "up_to_down");

                //* 代入
                hv_PANEL_Conn_Edge4_ALL_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_Conn_Edge4_ALL_Dict);
                //up
                HOperatorSet.SetDictObject(ho_UP_EDGE1_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "up_edge1");
                HOperatorSet.SetDictObject(ho_UP_EDGE2_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "up_edge2");
                HOperatorSet.SetDictObject(ho_UP_EDGE3_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "up_edge3");
                //set_dict_object (UP_EDGE4_Conn, PANEL_Conn_Edge4_ALL_Dict, 'up_edge4')
                //bottom
                HOperatorSet.SetDictObject(ho_BT_EDGE1_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "bottom_edge1");
                HOperatorSet.SetDictObject(ho_BT_EDGE2_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "bottom_edge2");
                HOperatorSet.SetDictObject(ho_BT_EDGE3_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "bottom_edge3");
                //set_dict_object (BT_EDGE4_Conn, PANEL_Conn_Edge4_ALL_Dict, 'bottom_edge4')
                //left
                HOperatorSet.SetDictObject(ho_LEFT_EDGE1_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "left_edge1");
                HOperatorSet.SetDictObject(ho_LEFT_EDGE2_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "left_edge2");
                HOperatorSet.SetDictObject(ho_LEFT_EDGE3_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "left_edge3");
                //set_dict_object (LEFT_EDGE4_Conn, PANEL_Conn_Edge4_ALL_Dict, 'left_edge4')
                //right
                HOperatorSet.SetDictObject(ho_RIGHT_EDGE3_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "right_edge3");
                HOperatorSet.SetDictObject(ho_RIGHT_EDGE4_Conn, hv_PANEL_Conn_Edge4_ALL_Dict,
                    "right_edge4");

                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE1_Conn.Dispose();
                ho_UP_EDGE2_Conn.Dispose();
                ho_UP_EDGE3_Conn.Dispose();
                ho_BT_EDGE1_Conn.Dispose();
                ho_BT_EDGE2_Conn.Dispose();
                ho_BT_EDGE3_Conn.Dispose();
                ho_LEFT_EDGE1_Conn.Dispose();
                ho_LEFT_EDGE2_Conn.Dispose();
                ho_LEFT_EDGE3_Conn.Dispose();
                ho_RIGHT_EDGE3_Conn.Dispose();
                ho_RIGHT_EDGE4_Conn.Dispose();


                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE1_Conn.Dispose();
                ho_UP_EDGE2_Conn.Dispose();
                ho_UP_EDGE3_Conn.Dispose();
                ho_BT_EDGE1_Conn.Dispose();
                ho_BT_EDGE2_Conn.Dispose();
                ho_BT_EDGE3_Conn.Dispose();
                ho_LEFT_EDGE1_Conn.Dispose();
                ho_LEFT_EDGE2_Conn.Dispose();
                ho_LEFT_EDGE3_Conn.Dispose();
                ho_RIGHT_EDGE3_Conn.Dispose();
                ho_RIGHT_EDGE4_Conn.Dispose();


                
            }
        }

        public void PANEL_AA_CORNER_HYP_DETECT(HObject ho_Image, HTuple hv_ParamsDict,
            HTuple hv_PANEL_LINEs_ALL_Dict, out HTuple hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict)
        {




            // Local iconic variables 

            HObject ho_GLASS_UL_HYP_CHIPPING_REGION, ho_STANDAR_UL_HYP_LINE_ALIGN;
            HObject ho_GLASS_BL_HYP_CHIPPING_REGION, ho_STANDAR_BL_HYP_LINE_ALIGN;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_GLASS_UL_HYP_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_UL_HYP_LINE_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BL_HYP_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_BL_HYP_LINE_ALIGN);
            hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict = new HTuple();
            try
            {
                hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict);
                hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dict, new HTuple(), new HTuple(),
                    out hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict);

                //* 左側導角
                //左上斜邊
                ho_GLASS_UL_HYP_CHIPPING_REGION.Dispose(); ho_STANDAR_UL_HYP_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_UL_HYP_CHIPPING_REGION, out ho_STANDAR_UL_HYP_LINE_ALIGN,
                    hv_ParamsDict, "up_left_hyp", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_UL_HYP_CHIPPING_REGION, hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict,
                    "up_left_hyp_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_UL_HYP_LINE_ALIGN, hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict,
                    "up_left_hyp_edge1");
                //左下斜邊
                ho_GLASS_BL_HYP_CHIPPING_REGION.Dispose(); ho_STANDAR_BL_HYP_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_BL_HYP_CHIPPING_REGION, out ho_STANDAR_BL_HYP_LINE_ALIGN,
                    hv_ParamsDict, "bottom_left_hyp", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_BL_HYP_CHIPPING_REGION, hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict,
                    "bottom_left_hyp_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_BL_HYP_LINE_ALIGN, hv_PANEL_AA_CORNER_HYP_CHIPPING_Dict,
                    "bottom_left_hyp_edge1");

                ho_GLASS_UL_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_UL_HYP_LINE_ALIGN.Dispose();
                ho_GLASS_BL_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_BL_HYP_LINE_ALIGN.Dispose();


                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_GLASS_UL_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_UL_HYP_LINE_ALIGN.Dispose();
                ho_GLASS_BL_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_BL_HYP_LINE_ALIGN.Dispose();


                
            }
        }

        public void PANEL_AA_EXTEND_LINEs_To_VH(HObject ho_Image, HTuple hv_PANEL_LINEs_ALL_Dcit,
            out HTuple hv_PANEL_EXTEND_LINEs_ALL_Dcit)
        {




            // Local iconic variables 

            HObject ho_UP_EDGE1, ho_UP_EDGE2, ho_UP_EDGE3;
            HObject ho_BT_EDGE1, ho_BT_EDGE2, ho_BT_EDGE3, ho_LEFT_EDGE1;
            HObject ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_RIGHT_EDGE3, ho_RIGHT_EDGE4;
            HObject ho_UP_EDGE1_Extend_L, ho_UP_EDGE1_Extend_LR, ho_BT_EDGE1_Extend_L;
            HObject ho_BL_EDGE1_Extend_LR, ho_LEFT_EDGE1_Extend_U, ho_LEFT_EDGE1_Extend_UB;
            HObject ho_UP_EDGE2_Extend_L, ho_UP_EDGE2_Extend_LR, ho_BT_EDGE2_Extend_L;
            HObject ho_BL_EDGE2_Extend_LR, ho_LEFT_EDGE2_Extend_U, ho_LEFT_EDGE2_Extend_UB;
            HObject ho_UP_EDGE3_Extend_L, ho_UP_EDGE3_Extend_LR, ho_BT_EDGE3_Extend_L;
            HObject ho_BL_EDGE3_Extend_LR, ho_LEFT_EDGE3_Extend_U, ho_LEFT_EDGE3_Extend_UB;
            HObject ho_RIGHT_EDGE3_Extend_U, ho_RIGHT_EDGE3_Extend_UB;

            // Local control variables 

            HTuple hv_iROW_UL = new HTuple(), hv_iCOL_UL = new HTuple();
            HTuple hv_iROW_UR = new HTuple(), hv_iCOL_UR = new HTuple();
            HTuple hv_ROWsExtend = new HTuple(), hv_COLsExtend = new HTuple();
            HTuple hv_iROW_BL = new HTuple(), hv_iCOL_BL = new HTuple();
            HTuple hv_iROW_BR = new HTuple(), hv_iCOL_BR = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1_Extend_L);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1_Extend_LR);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1_Extend_L);
            HOperatorSet.GenEmptyObj(out ho_BL_EDGE1_Extend_LR);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1_Extend_U);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1_Extend_UB);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2_Extend_L);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2_Extend_LR);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2_Extend_L);
            HOperatorSet.GenEmptyObj(out ho_BL_EDGE2_Extend_LR);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2_Extend_U);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2_Extend_UB);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3_Extend_L);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3_Extend_LR);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3_Extend_L);
            HOperatorSet.GenEmptyObj(out ho_BL_EDGE3_Extend_LR);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3_Extend_U);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3_Extend_UB);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3_Extend_U);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3_Extend_UB);
            hv_PANEL_EXTEND_LINEs_ALL_Dcit = new HTuple();
            try
            {
                //水平線 -上
                ho_UP_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "up_edge1");
                ho_UP_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "up_edge2");
                ho_UP_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "up_edge3");
                //get_dict_object (UP_EDGE4, PANEL_LINEs_ALL_Dcit, 'up_edge4')
                //水平線 -下
                ho_BT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge1");
                ho_BT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge2");
                ho_BT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge3");
                //get_dict_object (BT_EDGE4, PANEL_LINEs_ALL_Dcit, 'bottom_edge4')
                //垂直線 -左
                ho_LEFT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "left_edge1");
                ho_LEFT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "left_edge2");
                ho_LEFT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "left_edge3");
                //get_dict_object (LEFT_EDGE4, PANEL_LINEs_ALL_Dcit, 'left_edge4')
                //垂直線 -右
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "right_edge3");
                ho_RIGHT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE4, hv_PANEL_LINEs_ALL_Dcit, "right_edge4");


                hv_PANEL_EXTEND_LINEs_ALL_Dcit.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_EXTEND_LINEs_ALL_Dcit);
                //* * edge1 延伸
                //上
                //上-左線-交接點
                hv_iROW_UL.Dispose(); hv_iCOL_UL.Dispose();
                LINEs_VH_INTERSECTION(ho_UP_EDGE1, ho_LEFT_EDGE1, "left", "up", out hv_iROW_UL,
                    out hv_iCOL_UL);
                //上-右線-交接點
                hv_iROW_UR.Dispose(); hv_iCOL_UR.Dispose();
                LINEs_VH_INTERSECTION(ho_UP_EDGE1, ho_RIGHT_EDGE3, "right", "up", out hv_iROW_UR,
                    out hv_iCOL_UR);
                //上-左右方向延伸
                ho_UP_EDGE1_Extend_L.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_UP_EDGE1, out ho_UP_EDGE1_Extend_L, "left_to_right",
                    "left", hv_iROW_UL, hv_iCOL_UL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_UP_EDGE1_Extend_LR.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_UP_EDGE1_Extend_L, out ho_UP_EDGE1_Extend_LR, "left_to_right",
                    "right", hv_iROW_UR, hv_iCOL_UR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_UP_EDGE1_Extend_LR, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "up_edge1");

                //下
                //下-左線-交接點
                hv_iROW_BL.Dispose(); hv_iCOL_BL.Dispose();
                LINEs_VH_INTERSECTION(ho_BT_EDGE1, ho_LEFT_EDGE1, "left", "down", out hv_iROW_BL,
                    out hv_iCOL_BL);
                //下-右線-交接點
                hv_iROW_BR.Dispose(); hv_iCOL_BR.Dispose();
                LINEs_VH_INTERSECTION(ho_BT_EDGE1, ho_RIGHT_EDGE3, "right", "down", out hv_iROW_BR,
                    out hv_iCOL_BR);
                //下-左右方向延伸
                ho_BT_EDGE1_Extend_L.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_BT_EDGE1, out ho_BT_EDGE1_Extend_L, "left_to_right",
                    "left", hv_iROW_BL, hv_iCOL_BL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_BL_EDGE1_Extend_LR.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_BT_EDGE1_Extend_L, out ho_BL_EDGE1_Extend_LR, "left_to_right",
                    "right", hv_iROW_BR, hv_iCOL_BR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_BL_EDGE1_Extend_LR, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "bottom_edge1");

                //左
                //左-上下方向延伸
                ho_LEFT_EDGE1_Extend_U.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_LEFT_EDGE1, out ho_LEFT_EDGE1_Extend_U, "up_to_down",
                    "up", hv_iROW_UL, hv_iCOL_UL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_LEFT_EDGE1_Extend_UB.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_LEFT_EDGE1_Extend_U, out ho_LEFT_EDGE1_Extend_UB, "up_to_down",
                    "down", hv_iROW_BL, hv_iCOL_BL, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_LEFT_EDGE1_Extend_UB, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "left_edge1");


                //* * edge2 延伸
                //上
                //上-左線-交接點
                hv_iROW_UL.Dispose(); hv_iCOL_UL.Dispose();
                LINEs_VH_INTERSECTION(ho_UP_EDGE2, ho_LEFT_EDGE2, "left", "up", out hv_iROW_UL,
                    out hv_iCOL_UL);
                //上-右線-交接點
                hv_iROW_UR.Dispose(); hv_iCOL_UR.Dispose();
                LINEs_VH_INTERSECTION(ho_UP_EDGE2, ho_RIGHT_EDGE3, "right", "up", out hv_iROW_UR,
                    out hv_iCOL_UR);
                //上-左右方向延伸
                ho_UP_EDGE2_Extend_L.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_UP_EDGE2, out ho_UP_EDGE2_Extend_L, "left_to_right",
                    "left", hv_iROW_UL, hv_iCOL_UL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_UP_EDGE2_Extend_LR.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_UP_EDGE2_Extend_L, out ho_UP_EDGE2_Extend_LR, "left_to_right",
                    "right", hv_iROW_UR, hv_iCOL_UR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_UP_EDGE2_Extend_LR, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "up_edge2");

                //下
                //下-左線-交接點
                hv_iROW_BL.Dispose(); hv_iCOL_BL.Dispose();
                LINEs_VH_INTERSECTION(ho_BT_EDGE2, ho_LEFT_EDGE2, "left", "down", out hv_iROW_BL,
                    out hv_iCOL_BL);
                //下-右線-交接點
                hv_iROW_BR.Dispose(); hv_iCOL_BR.Dispose();
                LINEs_VH_INTERSECTION(ho_BT_EDGE2, ho_RIGHT_EDGE3, "right", "down", out hv_iROW_BR,
                    out hv_iCOL_BR);
                //下-左右方向延伸
                ho_BT_EDGE2_Extend_L.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_BT_EDGE2, out ho_BT_EDGE2_Extend_L, "left_to_right",
                    "left", hv_iROW_BL, hv_iCOL_BL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_BL_EDGE2_Extend_LR.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_BT_EDGE2_Extend_L, out ho_BL_EDGE2_Extend_LR, "left_to_right",
                    "right", hv_iROW_BR, hv_iCOL_BR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_BL_EDGE2_Extend_LR, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "bottom_edge2");

                //左
                //左-上下方向延伸
                ho_LEFT_EDGE2_Extend_U.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_LEFT_EDGE2, out ho_LEFT_EDGE2_Extend_U, "up_to_down",
                    "up", hv_iROW_UL, hv_iCOL_UL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_LEFT_EDGE2_Extend_UB.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_LEFT_EDGE2_Extend_U, out ho_LEFT_EDGE2_Extend_UB, "up_to_down",
                    "down", hv_iROW_BL, hv_iCOL_BL, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_LEFT_EDGE2_Extend_UB, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "left_edge2");

                //* * edge3 延伸
                //上
                //上-左線-交接點
                hv_iROW_UL.Dispose(); hv_iCOL_UL.Dispose();
                LINEs_VH_INTERSECTION(ho_UP_EDGE3, ho_LEFT_EDGE3, "left", "up", out hv_iROW_UL,
                    out hv_iCOL_UL);
                //上-右線-交接點
                hv_iROW_UR.Dispose(); hv_iCOL_UR.Dispose();
                LINEs_VH_INTERSECTION(ho_UP_EDGE3, ho_RIGHT_EDGE3, "right", "up", out hv_iROW_UR,
                    out hv_iCOL_UR);
                //上-左右方向延伸
                ho_UP_EDGE3_Extend_L.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_UP_EDGE3, out ho_UP_EDGE3_Extend_L, "left_to_right",
                    "left", hv_iROW_UL, hv_iCOL_UL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_UP_EDGE3_Extend_LR.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_UP_EDGE3_Extend_L, out ho_UP_EDGE3_Extend_LR, "left_to_right",
                    "right", hv_iROW_UR, hv_iCOL_UR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_UP_EDGE3_Extend_LR, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "up_edge3");

                //下
                //下-左線-交接點
                hv_iROW_BL.Dispose(); hv_iCOL_BL.Dispose();
                LINEs_VH_INTERSECTION(ho_BT_EDGE3, ho_LEFT_EDGE3, "left", "down", out hv_iROW_BL,
                    out hv_iCOL_BL);
                //下-右線-交接點
                hv_iROW_BR.Dispose(); hv_iCOL_BR.Dispose();
                LINEs_VH_INTERSECTION(ho_BT_EDGE3, ho_RIGHT_EDGE3, "right", "down", out hv_iROW_BR,
                    out hv_iCOL_BR);
                //下-左右方向延伸
                ho_BT_EDGE3_Extend_L.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_BT_EDGE3, out ho_BT_EDGE3_Extend_L, "left_to_right",
                    "left", hv_iROW_BL, hv_iCOL_BL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_BL_EDGE3_Extend_LR.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_BT_EDGE3_Extend_L, out ho_BL_EDGE3_Extend_LR, "left_to_right",
                    "right", hv_iROW_BR, hv_iCOL_BR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_BL_EDGE3_Extend_LR, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "bottom_edge3");

                //左
                //左-上下方向延伸
                ho_LEFT_EDGE3_Extend_U.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_LEFT_EDGE3, out ho_LEFT_EDGE3_Extend_U, "up_to_down",
                    "up", hv_iROW_UL, hv_iCOL_UL, out hv_ROWsExtend, out hv_COLsExtend);
                ho_LEFT_EDGE3_Extend_UB.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_LEFT_EDGE3_Extend_U, out ho_LEFT_EDGE3_Extend_UB, "up_to_down",
                    "down", hv_iROW_BL, hv_iCOL_BL, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_LEFT_EDGE3_Extend_UB, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "left_edge3");

                //右
                //右-上下方向延伸
                ho_RIGHT_EDGE3_Extend_U.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_RIGHT_EDGE3, out ho_RIGHT_EDGE3_Extend_U, "up_to_down",
                    "up", hv_iROW_UR, hv_iCOL_UR, out hv_ROWsExtend, out hv_COLsExtend);
                ho_RIGHT_EDGE3_Extend_UB.Dispose(); hv_ROWsExtend.Dispose(); hv_COLsExtend.Dispose();
                LINE_EXTEND_POLYGEN(ho_RIGHT_EDGE3_Extend_U, out ho_RIGHT_EDGE3_Extend_UB,
                    "up_to_down", "down", hv_iROW_BR, hv_iCOL_BR, out hv_ROWsExtend, out hv_COLsExtend);
                HOperatorSet.SetDictObject(ho_RIGHT_EDGE3_Extend_UB, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "right_edge3");

                //* * edge4 延伸
                //上
                //上-左線-交接點
                //LINEs_VH_INTERSECTION (UP_EDGE4, LEFT_EDGE4, 'left', 'up', iROW_UL, iCOL_UL)
                //上-右線-交接點
                //LINEs_VH_INTERSECTION (UP_EDGE4, RIGHT_EDGE4, 'right', 'up', iROW_UR, iCOL_UR)
                //上-左右方向延伸
                //LINE_EXTEND_POLYGEN (UP_EDGE4, UP_EDGE4_Extend_L, 'left_to_right', 'left', iROW_UL, iCOL_UL, ROWsExtend, COLsExtend)
                //LINE_EXTEND_POLYGEN (UP_EDGE4_Extend_L, UP_EDGE4_Extend_LR, 'left_to_right', 'right', iROW_UR, iCOL_UR, ROWsExtend, COLsExtend)
                //set_dict_object (UP_EDGE4_Extend_LR, PANEL_EXTEND_LINEs_ALL_Dcit, 'up_edge4')

                //下
                //下-左線-交接點
                //LINEs_VH_INTERSECTION (BT_EDGE4, LEFT_EDGE4, 'left', 'down', iROW_BL, iCOL_BL)
                //下-右線-交接點
                //LINEs_VH_INTERSECTION (BT_EDGE4, RIGHT_EDGE4, 'right', 'down', iROW_BR, iCOL_BR)
                //下-左右方向延伸
                //LINE_EXTEND_POLYGEN (BT_EDGE4, BT_EDGE4_Extend_L, 'left_to_right', 'left', iROW_BL, iCOL_BL, ROWsExtend, COLsExtend)
                //LINE_EXTEND_POLYGEN (BT_EDGE4_Extend_L, BL_EDGE4_Extend_LR, 'left_to_right', 'right', iROW_BR, iCOL_BR, ROWsExtend, COLsExtend)
                //set_dict_object (BL_EDGE4_Extend_LR, PANEL_EXTEND_LINEs_ALL_Dcit, 'bottom_edge4')

                //左
                //左-上下方向延伸
                //LINE_EXTEND_POLYGEN (LEFT_EDGE4, LEFT_EDGE4_Extend_U, 'up_to_down', 'up', iROW_UL, iCOL_UL, ROWsExtend, COLsExtend)
                //LINE_EXTEND_POLYGEN (LEFT_EDGE4_Extend_U, LEFT_EDGE4_Extend_UB, 'up_to_down', 'down', iROW_BL, iCOL_BL, ROWsExtend, COLsExtend)
                //set_dict_object (LEFT_EDGE4_Extend_UB, PANEL_EXTEND_LINEs_ALL_Dcit, 'left_edge4')

                //右
                //右-上下方向延伸
                //LINE_EXTEND_POLYGEN (RIGHT_EDGE4, RIGHT_EDGE4_Extend_U, 'up_to_down', 'up', iROW_UR, iCOL_UR, ROWsExtend, COLsExtend)
                //LINE_EXTEND_POLYGEN (RIGHT_EDGE4_Extend_U, RIGHT_EDGE4_Extend_UB, 'up_to_down', 'down', iROW_BR, iCOL_BR, ROWsExtend, COLsExtend)
                //set_dict_object (RIGHT_EDGE4_Extend_UB, PANEL_EXTEND_LINEs_ALL_Dcit, 'right_edge4')
                HOperatorSet.SetDictObject(ho_RIGHT_EDGE4, hv_PANEL_EXTEND_LINEs_ALL_Dcit,
                    "right_edge4");
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE1_Extend_L.Dispose();
                ho_UP_EDGE1_Extend_LR.Dispose();
                ho_BT_EDGE1_Extend_L.Dispose();
                ho_BL_EDGE1_Extend_LR.Dispose();
                ho_LEFT_EDGE1_Extend_U.Dispose();
                ho_LEFT_EDGE1_Extend_UB.Dispose();
                ho_UP_EDGE2_Extend_L.Dispose();
                ho_UP_EDGE2_Extend_LR.Dispose();
                ho_BT_EDGE2_Extend_L.Dispose();
                ho_BL_EDGE2_Extend_LR.Dispose();
                ho_LEFT_EDGE2_Extend_U.Dispose();
                ho_LEFT_EDGE2_Extend_UB.Dispose();
                ho_UP_EDGE3_Extend_L.Dispose();
                ho_UP_EDGE3_Extend_LR.Dispose();
                ho_BT_EDGE3_Extend_L.Dispose();
                ho_BL_EDGE3_Extend_LR.Dispose();
                ho_LEFT_EDGE3_Extend_U.Dispose();
                ho_LEFT_EDGE3_Extend_UB.Dispose();
                ho_RIGHT_EDGE3_Extend_U.Dispose();
                ho_RIGHT_EDGE3_Extend_UB.Dispose();

                hv_iROW_UL.Dispose();
                hv_iCOL_UL.Dispose();
                hv_iROW_UR.Dispose();
                hv_iCOL_UR.Dispose();
                hv_ROWsExtend.Dispose();
                hv_COLsExtend.Dispose();
                hv_iROW_BL.Dispose();
                hv_iCOL_BL.Dispose();
                hv_iROW_BR.Dispose();
                hv_iCOL_BR.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE1_Extend_L.Dispose();
                ho_UP_EDGE1_Extend_LR.Dispose();
                ho_BT_EDGE1_Extend_L.Dispose();
                ho_BL_EDGE1_Extend_LR.Dispose();
                ho_LEFT_EDGE1_Extend_U.Dispose();
                ho_LEFT_EDGE1_Extend_UB.Dispose();
                ho_UP_EDGE2_Extend_L.Dispose();
                ho_UP_EDGE2_Extend_LR.Dispose();
                ho_BT_EDGE2_Extend_L.Dispose();
                ho_BL_EDGE2_Extend_LR.Dispose();
                ho_LEFT_EDGE2_Extend_U.Dispose();
                ho_LEFT_EDGE2_Extend_UB.Dispose();
                ho_UP_EDGE3_Extend_L.Dispose();
                ho_UP_EDGE3_Extend_LR.Dispose();
                ho_BT_EDGE3_Extend_L.Dispose();
                ho_BL_EDGE3_Extend_LR.Dispose();
                ho_LEFT_EDGE3_Extend_U.Dispose();
                ho_LEFT_EDGE3_Extend_UB.Dispose();
                ho_RIGHT_EDGE3_Extend_U.Dispose();
                ho_RIGHT_EDGE3_Extend_UB.Dispose();

                hv_iROW_UL.Dispose();
                hv_iCOL_UL.Dispose();
                hv_iROW_UR.Dispose();
                hv_iCOL_UR.Dispose();
                hv_ROWsExtend.Dispose();
                hv_COLsExtend.Dispose();
                hv_iROW_BL.Dispose();
                hv_iCOL_BL.Dispose();
                hv_iROW_BR.Dispose();
                hv_iCOL_BR.Dispose();

                
            }
        }

        public void PANEL_AA_GEN_CORNER_Ref_HYP_LINE(HObject ho_Image, HTuple hv_PANEL_LINEs_ALL_Dcit,
            out HTuple hv_PANEL_CORNER_HYP_Lines)
        {




            // Local iconic variables 

            HObject ho_UP_EDGE1, ho_UP_EDGE2, ho_UP_EDGE3;
            HObject ho_BT_EDGE1, ho_BT_EDGE2, ho_BT_EDGE3, ho_LEFT_EDGE1;
            HObject ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_RIGHT_EDGE3, ho_RIGHT_EDGE4;
            HObject ho_UL_HYP_EDGE_LINE, ho_BL_HYP_EDGE_LINE;

            // Local control variables 

            HTuple hv_is_glass_up_left_hyp_edge1_exist_tuple = new HTuple();
            HTuple hv_is_glass_bottom_left_hyp_edge1_exist_tuple = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_UL_HYP_EDGE_LINE);
            HOperatorSet.GenEmptyObj(out ho_BL_HYP_EDGE_LINE);
            hv_PANEL_CORNER_HYP_Lines = new HTuple();
            try
            {
                //水平線 -上
                ho_UP_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "up_edge1");
                ho_UP_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "up_edge2");
                ho_UP_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "up_edge3");
                //get_dict_object (UP_EDGE4, PANEL_LINEs_ALL_Dcit, 'up_edge4')
                //水平線 -下
                ho_BT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge1");
                ho_BT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge2");
                ho_BT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge3");
                //get_dict_object (BT_EDGE4, PANEL_LINEs_ALL_Dcit, 'bottom_edge4')
                //垂直線 -左
                ho_LEFT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "left_edge1");
                ho_LEFT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "left_edge2");
                ho_LEFT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "left_edge3");
                //get_dict_object (LEFT_EDGE4, PANEL_LINEs_ALL_Dcit, 'left_edge4')
                //垂直線 -右
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "right_edge3");
                ho_RIGHT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE4, hv_PANEL_LINEs_ALL_Dcit, "right_edge4");

                //* * 以 edge2 和 edge3 的 中心，來定義 導角斜邊 的 啟點和終點
                //左上角 斜邊
                ho_UL_HYP_EDGE_LINE.Dispose();
                GEN_HYP_LINE(ho_Image, ho_LEFT_EDGE1, ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_UP_EDGE1,
                    ho_UP_EDGE2, ho_UP_EDGE3, out ho_UL_HYP_EDGE_LINE, "up_left", 200, 10);
                //左下角 斜邊
                ho_BL_HYP_EDGE_LINE.Dispose();
                GEN_HYP_LINE(ho_Image, ho_LEFT_EDGE1, ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_BT_EDGE1,
                    ho_BT_EDGE2, ho_BT_EDGE3, out ho_BL_HYP_EDGE_LINE, "bottom_left", 200,
                    10);



                hv_PANEL_CORNER_HYP_Lines.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_CORNER_HYP_Lines);
                hv_PANEL_CORNER_HYP_Lines.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dcit, new HTuple(), new HTuple(),
                    out hv_PANEL_CORNER_HYP_Lines);

                HOperatorSet.SetDictObject(ho_UL_HYP_EDGE_LINE, hv_PANEL_CORNER_HYP_Lines,
                    "up_left_hyp_edge1");
                HOperatorSet.SetDictObject(ho_BL_HYP_EDGE_LINE, hv_PANEL_CORNER_HYP_Lines,
                    "bottom_left_hyp_edge1");


                hv_is_glass_up_left_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_up_left_hyp_edge1_exist_tuple = 1;
                hv_is_glass_bottom_left_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_left_hyp_edge1_exist_tuple = 1;
                HOperatorSet.SetDictTuple(hv_PANEL_CORNER_HYP_Lines, "is_glass_up_left_hyp_edge1_exist_tuple",
                    hv_is_glass_up_left_hyp_edge1_exist_tuple);
                HOperatorSet.SetDictTuple(hv_PANEL_CORNER_HYP_Lines, "is_glass_bottom_left_hyp_edge1_exist_tuple",
                    hv_is_glass_bottom_left_hyp_edge1_exist_tuple);

                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UL_HYP_EDGE_LINE.Dispose();
                ho_BL_HYP_EDGE_LINE.Dispose();

                hv_is_glass_up_left_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_left_hyp_edge1_exist_tuple.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UL_HYP_EDGE_LINE.Dispose();
                ho_BL_HYP_EDGE_LINE.Dispose();

                hv_is_glass_up_left_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_left_hyp_edge1_exist_tuple.Dispose();

                
            }
        }

        public void PANEL_AA_GEN_INNER_INSP_RANGE(HObject ho_Image, HTuple hv_Extend_Inner_Range,
            HTuple hv_PANEL_LINEs_ALL_Dcit, out HTuple hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit)
        {




            // Local iconic variables 

            HObject ho_UP_EDGE1, ho_UP_EDGE2, ho_UP_EDGE3;
            HObject ho_BT_EDGE1, ho_BT_EDGE2, ho_BT_EDGE3, ho_LEFT_EDGE1;
            HObject ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_RIGHT_EDGE3, ho_RIGHT_EDGE4;
            HObject ho_UP_EDGE4, ho_BT_EDGE4, ho_LEFT_EDGE4;

            // Local control variables 

            HTuple hv_UP_E3_ROWs = new HTuple(), hv_UP_E3_COLs = new HTuple();
            HTuple hv_UP_E4_ROWs = new HTuple(), hv_UP_E4_COLs = new HTuple();
            HTuple hv_BT_E3_ROWs = new HTuple(), hv_BT_E3_COLs = new HTuple();
            HTuple hv_BT_E4_ROWs = new HTuple(), hv_BT_E4_COLs = new HTuple();
            HTuple hv_LEFT_E3_ROWs = new HTuple(), hv_LEFT_E3_COLs = new HTuple();
            HTuple hv_LEFT_E4_ROWs = new HTuple(), hv_LEFT_E4_COLs = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE4);
            hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit = new HTuple();
            try
            {
                //水平線 -上
                ho_UP_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "up_edge1");
                ho_UP_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "up_edge2");
                ho_UP_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "up_edge3");

                //水平線 -下
                ho_BT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge1");
                ho_BT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge2");
                ho_BT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge3");

                //垂直線 -左
                ho_LEFT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "left_edge1");
                ho_LEFT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE2, hv_PANEL_LINEs_ALL_Dcit, "left_edge2");
                ho_LEFT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "left_edge3");

                //垂直線 -右
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "right_edge3");
                ho_RIGHT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE4, hv_PANEL_LINEs_ALL_Dcit, "right_edge4");


                hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit);
                hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dcit, new HTuple(), new HTuple(),
                    out hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit);

                //* 以 edge3 來延伸 面內檢 範圍
                //UP
                hv_UP_E3_ROWs.Dispose(); hv_UP_E3_COLs.Dispose();
                HOperatorSet.GetContourXld(ho_UP_EDGE3, out hv_UP_E3_ROWs, out hv_UP_E3_COLs);
                hv_UP_E4_ROWs.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_UP_E4_ROWs = hv_UP_E3_ROWs + hv_Extend_Inner_Range;
                }
                hv_UP_E4_COLs.Dispose();
                hv_UP_E4_COLs = new HTuple(hv_UP_E3_COLs);
                ho_UP_EDGE4.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_UP_EDGE4, hv_UP_E4_ROWs, hv_UP_E4_COLs);
                HOperatorSet.SetDictObject(ho_UP_EDGE4, hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit,
                    "up_edge4");

                //BT
                hv_BT_E3_ROWs.Dispose(); hv_BT_E3_COLs.Dispose();
                HOperatorSet.GetContourXld(ho_BT_EDGE3, out hv_BT_E3_ROWs, out hv_BT_E3_COLs);
                hv_BT_E4_ROWs.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BT_E4_ROWs = hv_BT_E3_ROWs - hv_Extend_Inner_Range;
                }
                hv_BT_E4_COLs.Dispose();
                hv_BT_E4_COLs = new HTuple(hv_BT_E3_COLs);
                ho_BT_EDGE4.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_BT_EDGE4, hv_BT_E4_ROWs, hv_BT_E4_COLs);
                HOperatorSet.SetDictObject(ho_BT_EDGE4, hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit,
                    "bottom_edge4");

                //LEFT
                hv_LEFT_E3_ROWs.Dispose(); hv_LEFT_E3_COLs.Dispose();
                HOperatorSet.GetContourXld(ho_LEFT_EDGE3, out hv_LEFT_E3_ROWs, out hv_LEFT_E3_COLs);
                hv_LEFT_E4_ROWs.Dispose();
                hv_LEFT_E4_ROWs = new HTuple(hv_LEFT_E3_ROWs);
                hv_LEFT_E4_COLs.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_LEFT_E4_COLs = hv_LEFT_E3_COLs + hv_Extend_Inner_Range;
                }
                ho_LEFT_EDGE4.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_LEFT_EDGE4, hv_LEFT_E4_ROWs, hv_LEFT_E4_COLs);
                HOperatorSet.SetDictObject(ho_LEFT_EDGE4, hv_PANEL_LINEs_EXTEND_INNER_ALL_Dcit,
                    "left_edge4");

                //RIGHT
                //get_contour_xld (RIGHT_EDGE4, RIGHT_E4_ROWs, RIGHT_E4_COLs)
                //RIGHT_E5_ROWs := RIGHT_E4_ROWs
                //RIGHT_E5_COLs := RIGHT_E4_COLs-Extend_Inner_Range
                //gen_contour_polygon_xld (RIGHT_EDGE5, RIGHT_E5_ROWs, RIGHT_E5_COLs)
                //set_dict_object (RIGHT_EDGE5, PANEL_LINEs_EXTEND_INNER_ALL_Dcit, 'right_edge5')

                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE4.Dispose();
                ho_BT_EDGE4.Dispose();
                ho_LEFT_EDGE4.Dispose();

                hv_UP_E3_ROWs.Dispose();
                hv_UP_E3_COLs.Dispose();
                hv_UP_E4_ROWs.Dispose();
                hv_UP_E4_COLs.Dispose();
                hv_BT_E3_ROWs.Dispose();
                hv_BT_E3_COLs.Dispose();
                hv_BT_E4_ROWs.Dispose();
                hv_BT_E4_COLs.Dispose();
                hv_LEFT_E3_ROWs.Dispose();
                hv_LEFT_E3_COLs.Dispose();
                hv_LEFT_E4_ROWs.Dispose();
                hv_LEFT_E4_COLs.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE4.Dispose();
                ho_BT_EDGE4.Dispose();
                ho_LEFT_EDGE4.Dispose();

                hv_UP_E3_ROWs.Dispose();
                hv_UP_E3_COLs.Dispose();
                hv_UP_E4_ROWs.Dispose();
                hv_UP_E4_COLs.Dispose();
                hv_BT_E3_ROWs.Dispose();
                hv_BT_E3_COLs.Dispose();
                hv_BT_E4_ROWs.Dispose();
                hv_BT_E4_COLs.Dispose();
                hv_LEFT_E3_ROWs.Dispose();
                hv_LEFT_E3_COLs.Dispose();
                hv_LEFT_E4_ROWs.Dispose();
                hv_LEFT_E4_COLs.Dispose();

                
            }
        }

        public void PANEL_AA_METROLGY_EDGE4_ALL(HObject ho_Image, HTuple hv_ParamsDict,
            HTuple hv_MtgIniLines_Split_Polygen_Dict, out HTuple hv_MtgRst_Edge4_Polygen_Dict)
        {




            // Local iconic variables 

            HObject ho_UP_Polygon_Split, ho_BOT_Polygon_Split;
            HObject ho_LEFT_Polygon_Split, ho_RIGHT_Polygon_Split, ho_UP_edge1_MTG_RST_Xld;
            HObject ho_UP_edge2_MTG_RST_Xld, ho_ImageforUpEdge34, ho_UP_edge3_MTG_RST_Xld;
            HObject ho_BOT_edge1_MTG_RST_Xld, ho_BOT_edge2_MTG_RST_Xld;
            HObject ho_BOT_edge3_MTG_RST_Xld, ho_LEFT_edge1_MTG_RST_Xld;
            HObject ho_LEFT_edge2_MTG_RST_Xld, ho_LEFT_edge3_MTG_RST_Xld;
            HObject ho_LEFT_edge3_SUPPLY_RST_Xld, ho_RIGHT_edge3_MTG_RST_Xld;
            HObject ho_RIGHT_edge4_MTG_RST_Xld;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_EDGE_13_DIST = new HTuple(), hv_ProductSpecDict = new HTuple();
            HTuple hv_glass_width = new HTuple(), hv_GLASS_Width = new HTuple();
            HTuple hv_AlgoParams = new HTuple(), hv_up_virture_edge3_dist = new HTuple();
            HTuple hv_bottom_virture_edge3_dist = new HTuple(), hv_left_virture_edge3_dis = new HTuple();
            HTuple hv_ref_meas_thr = new HTuple(), hv_edge1_MtgOBjParamDcit = new HTuple();
            HTuple hv_edge1_MtgParamDcit = new HTuple(), hv_edge2_MtgOBjParamDcit = new HTuple();
            HTuple hv_edge2_MtgParamDcit = new HTuple(), hv_edge3_MtgOBjParamDcit = new HTuple();
            HTuple hv_edge3_MtgParamDcit = new HTuple(), hv_edge4_MtgOBjParamDcit = new HTuple();
            HTuple hv_edge4_MtgParamDcit = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_Polygon_Split);
            HOperatorSet.GenEmptyObj(out ho_BOT_Polygon_Split);
            HOperatorSet.GenEmptyObj(out ho_LEFT_Polygon_Split);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_Polygon_Split);
            HOperatorSet.GenEmptyObj(out ho_UP_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_UP_edge2_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_ImageforUpEdge34);
            HOperatorSet.GenEmptyObj(out ho_UP_edge3_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_BOT_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_BOT_edge2_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_BOT_edge3_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_LEFT_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_LEFT_edge2_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_LEFT_edge3_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_LEFT_edge3_SUPPLY_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_edge3_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_edge4_MTG_RST_Xld);
            hv_MtgRst_Edge4_Polygen_Dict = new HTuple();
            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                //* 設定一些產品規格參數（後續再開放）
                hv_EDGE_13_DIST.Dispose();
                hv_EDGE_13_DIST = 12;

                hv_ProductSpecDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "ProductSpecDict", out hv_ProductSpecDict);
                hv_glass_width.Dispose();
                HOperatorSet.GetDictTuple(hv_ProductSpecDict, "glass_width", out hv_glass_width);
                hv_GLASS_Width.Dispose();
                hv_GLASS_Width = new HTuple(hv_glass_width);

                //如果左側 edge3 不見，要距離 edge2 多少 px 虛擬 edge3
                hv_AlgoParams.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "AlgoParams", out hv_AlgoParams);
                hv_up_virture_edge3_dist.Dispose();
                HOperatorSet.GetDictTuple(hv_AlgoParams, "up_virture_edge3_dist", out hv_up_virture_edge3_dist);
                hv_bottom_virture_edge3_dist.Dispose();
                HOperatorSet.GetDictTuple(hv_AlgoParams, "bottom_virture_edge3_dist", out hv_bottom_virture_edge3_dist);
                hv_left_virture_edge3_dis.Dispose();
                HOperatorSet.GetDictTuple(hv_AlgoParams, "left_virture_edge3_dist", out hv_left_virture_edge3_dis);



                hv_MtgRst_Edge4_Polygen_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_MtgRst_Edge4_Polygen_Dict);

                ho_UP_Polygon_Split.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_Polygon_Split, hv_MtgIniLines_Split_Polygen_Dict,
                    "up");
                ho_BOT_Polygon_Split.Dispose();
                HOperatorSet.GetDictObject(out ho_BOT_Polygon_Split, hv_MtgIniLines_Split_Polygen_Dict,
                    "bottom");
                ho_LEFT_Polygon_Split.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_Polygon_Split, hv_MtgIniLines_Split_Polygen_Dict,
                    "left");
                ho_RIGHT_Polygon_Split.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_Polygon_Split, hv_MtgIniLines_Split_Polygen_Dict,
                    "right");

                //* * 擬合 PANEL
                hv_ref_meas_thr.Dispose();
                hv_ref_meas_thr = 5;
                //上側線
                //-edge1
                //擬合方向
                hv_edge1_MtgOBjParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge1_MtgOBjParamDcit);
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1", "true");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "line_dir", "horizontal");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "mtg_dir", "up_to_down");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "column_offset", 0);
                //擬合參數
                hv_edge1_MtgParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge1_MtgParamDcit);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureLength1", 15);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureLength2", 5);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "min_score", 0.45);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "measure_transition", "positive");
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "measure_distance", 7);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "distance_threshold", 3.5);

                ho_UP_edge1_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_UP_Polygon_Split, out ho_UP_edge1_MTG_RST_Xld,
                    hv_edge1_MtgOBjParamDcit, hv_edge1_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_UP_edge1_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "up_edge1");

                //-edge2
                hv_edge2_MtgOBjParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge2_MtgOBjParamDcit);
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "IS_MTG_EDGE2", "true");
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "line_dir", "horizontal");
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "mtg_dir", "up_to_down");
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "column_offset", 0);
                hv_edge2_MtgParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge2_MtgParamDcit);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureLength1", 25);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureLength2", 5);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "min_score", 0.45);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "measure_transition", "negative");
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "measure_distance", 7);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "distance_threshold", 3.5);

                ho_UP_edge2_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_UP_Polygon_Split, out ho_UP_edge2_MTG_RST_Xld,
                    hv_edge2_MtgOBjParamDcit, hv_edge2_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_UP_edge2_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "up_edge2");


                //-edge3
                hv_edge3_MtgOBjParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge3_MtgOBjParamDcit);
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "IS_MTG_EDGE3", "true");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "line_dir", "horizontal");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "mtg_dir", "up_to_down");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "column_offset", 0);
                hv_edge3_MtgParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge3_MtgParamDcit);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureLength1", 35);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureLength2", 5);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "min_score", 0.45);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_transition", "positive");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_distance", 7);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "distance_threshold", 3.5);

                //將 edge2 以外的 圖形填白
                ho_ImageforUpEdge34.Dispose();
                GEN_PAINT_BACKGROUND_IMAGE_BY_CASE2(ho_Image, ho_UP_edge2_MTG_RST_Xld, out ho_ImageforUpEdge34,
                    "up", 3, 255);
                ho_UP_edge3_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_ImageforUpEdge34, ho_UP_Polygon_Split, out ho_UP_edge3_MTG_RST_Xld,
                    hv_edge3_MtgOBjParamDcit, hv_edge3_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_UP_edge3_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "up_edge3");
                //-edge4
                hv_edge4_MtgOBjParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge4_MtgOBjParamDcit);
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "IS_MTG_EDGE4", "true");
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "line_dir", "horizontal");
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "mtg_dir", "down_to_up");
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "column_offset", 0);
                hv_edge4_MtgParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_edge4_MtgParamDcit);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureLength1", 35);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureLength2", 5);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "min_score", 0.45);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "measure_transition", "positive");
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "measure_select", "last");

                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "measure_distance", 7);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "distance_threshold", 3.5);

                //PANEL_METROLGY_MULTI_LINES (ImageforUpEdge34, UP_Polygon_Split, UP_edge4_MTG_RST_Xld, edge4_MtgOBjParamDcit, edge4_MtgParamDcit)
                //set_dict_object (UP_edge4_MTG_RST_Xld, MtgRst_Edge4_Polygen_Dict, 'up_edge4')
                //下側
                //-edge1
                //擬合方向
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1", "true");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "line_dir", "horizontal");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "mtg_dir", "down_to_up");

                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureLength1", 15);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "distance_threshold", 3.5);

                ho_BOT_edge1_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_BOT_Polygon_Split, out ho_BOT_edge1_MTG_RST_Xld,
                    hv_edge1_MtgOBjParamDcit, hv_edge1_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_BOT_edge1_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "bottom_edge1");
                //-edge2
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "IS_MTG_EDGE2", "true");
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "mtg_dir", "down_to_up");

                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureLength1", 25);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "distance_threshold", 3.5);

                ho_BOT_edge2_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_BOT_Polygon_Split, out ho_BOT_edge2_MTG_RST_Xld,
                    hv_edge2_MtgOBjParamDcit, hv_edge2_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_BOT_edge2_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "bottom_edge2");
                //-edge3
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "IS_MTG_EDGE3", "true");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "line_dir", "horizontal");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "mtg_dir", "down_to_up");

                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureLength1", 35);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureThreshold", 8);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_transition", "positive");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "distance_threshold", 3.5);
                //將 edge2 以外的 圖形填白
                ho_ImageforUpEdge34.Dispose();
                GEN_PAINT_BACKGROUND_IMAGE_BY_CASE2(ho_Image, ho_BOT_edge2_MTG_RST_Xld, out ho_ImageforUpEdge34,
                    "down", 3, 255);

                ho_BOT_edge3_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_ImageforUpEdge34, ho_BOT_Polygon_Split, out ho_BOT_edge3_MTG_RST_Xld,
                    hv_edge3_MtgOBjParamDcit, hv_edge3_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_BOT_edge3_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "bottom_edge3");
                //-edge4
                //set_dict_tuple (edge4_MtgOBjParamDcit, 'IS_MTG_EDGE4', 'true')
                //set_dict_tuple (edge4_MtgOBjParamDcit, 'mtg_dir', 'up_to_down')

                //set_dict_tuple (edge4_MtgParamDcit, 'MeasureLength1', 35)
                //set_dict_tuple (edge4_MtgParamDcit, 'MeasureThreshold', ref_meas_thr)
                //set_dict_tuple (edge4_MtgParamDcit, 'measure_select', 'first')
                //PANEL_METROLGY_MULTI_LINES (Image, BOT_Polygon_Split, BOT_edge4_MTG_RST_Xld, edge4_MtgOBjParamDcit, edge4_MtgParamDcit)
                //set_dict_object (BOT_edge4_MTG_RST_Xld, MtgRst_Edge4_Polygen_Dict, 'bottom_edge4')

                //左側線
                //-edge1
                //擬合方向
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1", "true");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_edge1_MtgOBjParamDcit, "mtg_dir", "left_to_right");

                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureLength1", 15);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge1_MtgParamDcit, "distance_threshold", 3.5);

                ho_LEFT_edge1_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_LEFT_Polygon_Split, out ho_LEFT_edge1_MTG_RST_Xld,
                    hv_edge1_MtgOBjParamDcit, hv_edge1_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_LEFT_edge1_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "left_edge1");
                //-edge2
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "IS_MTG_EDGE2", "true");
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_edge2_MtgOBjParamDcit, "mtg_dir", "left_to_right");

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureLength1", hv_EDGE_13_DIST + 2);
                }
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge2_MtgParamDcit, "distance_threshold", 3.5);

                ho_LEFT_edge2_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_LEFT_Polygon_Split, out ho_LEFT_edge2_MTG_RST_Xld,
                    hv_edge2_MtgOBjParamDcit, hv_edge2_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_LEFT_edge2_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "left_edge2");
                //-edge3
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "IS_MTG_EDGE3", "true");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "mtg_dir", "left_to_right");

                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureLength1", 35);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_transition", "positive");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "distance_threshold", 3.5);
                //將 edge2 以外的 圖形填黑
                ho_ImageforUpEdge34.Dispose();
                GEN_PAINT_BACKGROUND_IMAGE_BY_CASE2(ho_Image, ho_LEFT_edge2_MTG_RST_Xld, out ho_ImageforUpEdge34,
                    "left", 3, 255);

                ho_LEFT_edge3_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_ImageforUpEdge34, ho_LEFT_Polygon_Split, out ho_LEFT_edge3_MTG_RST_Xld,
                    hv_edge3_MtgOBjParamDcit, hv_edge3_MtgParamDcit);

                ho_LEFT_edge3_SUPPLY_RST_Xld.Dispose();
                SUPPLY_EDGE_LINEs(ho_Image, ho_LEFT_edge2_MTG_RST_Xld, ho_LEFT_edge3_MTG_RST_Xld,
                    out ho_LEFT_edge3_SUPPLY_RST_Xld, "vertical", hv_left_virture_edge3_dis);

                HOperatorSet.SetDictObject(ho_LEFT_edge3_SUPPLY_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "left_edge3");
                //-edge4
                //垂直方向 的 edge4 強度夠，meas_thr  可以設高些（降低面內干擾）(5-NG這張就很)
                //set_dict_tuple (edge4_MtgOBjParamDcit, 'IS_MTG_EDGE4', 'true')
                //set_dict_tuple (edge4_MtgOBjParamDcit, 'line_dir', 'vertical')
                //set_dict_tuple (edge4_MtgOBjParamDcit, 'mtg_dir', 'right_to_left')

                //set_dict_tuple (edge4_MtgParamDcit, 'MeasureLength1', 35)
                //set_dict_tuple (edge4_MtgParamDcit, 'MeasureThreshold', ref_meas_thr)
                //set_dict_tuple (edge4_MtgParamDcit, 'measure_select', 'first')
                //PANEL_METROLGY_MULTI_LINES (Image, LEFT_Polygon_Split, LEFT_edge4_MTG_RST_Xld, edge4_MtgOBjParamDcit, edge4_MtgParamDcit)
                //set_dict_object (LEFT_edge4_MTG_RST_Xld, MtgRst_Edge4_Polygen_Dict, 'left_edge4')

                //右側線
                //-edge3
                //擬合方向
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "IS_MTG_EDGE3", "true");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "mtg_dir", "left_to_right");
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetDictTuple(hv_edge3_MtgOBjParamDcit, "column_offset", -hv_GLASS_Width);
                }

                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureLength1", 20);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureSigma", 2.5);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_transition", "negative");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge3_MtgParamDcit, "distance_threshold", 3.5);
                ho_RIGHT_edge3_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_RIGHT_Polygon_Split, out ho_RIGHT_edge3_MTG_RST_Xld,
                    hv_edge3_MtgOBjParamDcit, hv_edge3_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_RIGHT_edge3_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "right_edge3");
                //-edge4
                //垂直方向 的 edge4 強度夠，meas_thr  可以設高些（降低面內干擾）
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "IS_MTG_EDGE4", "true");
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "mtg_dir", "left_to_right");
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetDictTuple(hv_edge4_MtgOBjParamDcit, "column_offset", -hv_GLASS_Width);
                }

                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureLength1", 20);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "MeasureThreshold", hv_ref_meas_thr);
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "measure_transition", "positive");
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_edge4_MtgParamDcit, "distance_threshold", 3.5);
                ho_RIGHT_edge4_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_RIGHT_Polygon_Split, out ho_RIGHT_edge4_MTG_RST_Xld,
                    hv_edge4_MtgOBjParamDcit, hv_edge4_MtgParamDcit);
                HOperatorSet.SetDictObject(ho_RIGHT_edge4_MTG_RST_Xld, hv_MtgRst_Edge4_Polygen_Dict,
                    "right_edge4");


                ho_UP_Polygon_Split.Dispose();
                ho_BOT_Polygon_Split.Dispose();
                ho_LEFT_Polygon_Split.Dispose();
                ho_RIGHT_Polygon_Split.Dispose();
                ho_UP_edge1_MTG_RST_Xld.Dispose();
                ho_UP_edge2_MTG_RST_Xld.Dispose();
                ho_ImageforUpEdge34.Dispose();
                ho_UP_edge3_MTG_RST_Xld.Dispose();
                ho_BOT_edge1_MTG_RST_Xld.Dispose();
                ho_BOT_edge2_MTG_RST_Xld.Dispose();
                ho_BOT_edge3_MTG_RST_Xld.Dispose();
                ho_LEFT_edge1_MTG_RST_Xld.Dispose();
                ho_LEFT_edge2_MTG_RST_Xld.Dispose();
                ho_LEFT_edge3_MTG_RST_Xld.Dispose();
                ho_LEFT_edge3_SUPPLY_RST_Xld.Dispose();
                ho_RIGHT_edge3_MTG_RST_Xld.Dispose();
                ho_RIGHT_edge4_MTG_RST_Xld.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_EDGE_13_DIST.Dispose();
                hv_ProductSpecDict.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_AlgoParams.Dispose();
                hv_up_virture_edge3_dist.Dispose();
                hv_bottom_virture_edge3_dist.Dispose();
                hv_left_virture_edge3_dis.Dispose();
                hv_ref_meas_thr.Dispose();
                hv_edge1_MtgOBjParamDcit.Dispose();
                hv_edge1_MtgParamDcit.Dispose();
                hv_edge2_MtgOBjParamDcit.Dispose();
                hv_edge2_MtgParamDcit.Dispose();
                hv_edge3_MtgOBjParamDcit.Dispose();
                hv_edge3_MtgParamDcit.Dispose();
                hv_edge4_MtgOBjParamDcit.Dispose();
                hv_edge4_MtgParamDcit.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_Polygon_Split.Dispose();
                ho_BOT_Polygon_Split.Dispose();
                ho_LEFT_Polygon_Split.Dispose();
                ho_RIGHT_Polygon_Split.Dispose();
                ho_UP_edge1_MTG_RST_Xld.Dispose();
                ho_UP_edge2_MTG_RST_Xld.Dispose();
                ho_ImageforUpEdge34.Dispose();
                ho_UP_edge3_MTG_RST_Xld.Dispose();
                ho_BOT_edge1_MTG_RST_Xld.Dispose();
                ho_BOT_edge2_MTG_RST_Xld.Dispose();
                ho_BOT_edge3_MTG_RST_Xld.Dispose();
                ho_LEFT_edge1_MTG_RST_Xld.Dispose();
                ho_LEFT_edge2_MTG_RST_Xld.Dispose();
                ho_LEFT_edge3_MTG_RST_Xld.Dispose();
                ho_LEFT_edge3_SUPPLY_RST_Xld.Dispose();
                ho_RIGHT_edge3_MTG_RST_Xld.Dispose();
                ho_RIGHT_edge4_MTG_RST_Xld.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_EDGE_13_DIST.Dispose();
                hv_ProductSpecDict.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_AlgoParams.Dispose();
                hv_up_virture_edge3_dist.Dispose();
                hv_bottom_virture_edge3_dist.Dispose();
                hv_left_virture_edge3_dis.Dispose();
                hv_ref_meas_thr.Dispose();
                hv_edge1_MtgOBjParamDcit.Dispose();
                hv_edge1_MtgParamDcit.Dispose();
                hv_edge2_MtgOBjParamDcit.Dispose();
                hv_edge2_MtgParamDcit.Dispose();
                hv_edge3_MtgOBjParamDcit.Dispose();
                hv_edge3_MtgParamDcit.Dispose();
                hv_edge4_MtgOBjParamDcit.Dispose();
                hv_edge4_MtgParamDcit.Dispose();

                
            }
        }

        public void PANEL_AA_OUTLIER_EDGE4_FILTER(HObject ho_Image, HTuple hv_MTG_Edge4_ALL_Dcit,
            HTuple hv_FilterDistThr, HTuple hv_FilterLengthThr, out HTuple hv_FILTER_Edge4_ALL_Dcit)
        {




            // Local iconic variables 

            HObject ho_UP_EDGE1, ho_UP_EDGE2, ho_UP_EDGE3;
            HObject ho_BT_EDGE1, ho_BT_EDGE2, ho_BT_EDGE3, ho_LEFT_EDGE1;
            HObject ho_LEFT_EDGE2, ho_LEFT_EDGE3, ho_RIGHT_EDGE3, ho_RIGHT_EDGE4;
            HObject ho_UP_EDGE1_Filter_Result, ho_UP_EDGE2_Filter_Result;
            HObject ho_UP_EDGE3_Filter_Result, ho_BT_EDGE1_Filter_Result;
            HObject ho_BT_EDGE2_Filter_Result, ho_BT_EDGE3_Filter_Result;
            HObject ho_LEFT_EDGE1_Filter, ho_LEFT_EDGE1_Filter_Result;
            HObject ho_LEFT_EDGE2_Filter_Result, ho_LEFT_EDGE3_Filter;
            HObject ho_LEFT_EDGE3_Filter_Result, ho_RIGHT_EDGE3_Filter_Result;
            HObject ho_RIGHT_EDGE4_Filter_Result;

            // Local control variables 

            HTuple hv_Filter_Dist_Thr = new HTuple(), hv_AreaUE1 = new HTuple();
            HTuple hv_RowsUE1 = new HTuple(), hv_ColsUE1 = new HTuple();
            HTuple hv_AreaUE2 = new HTuple(), hv_RowsUE2 = new HTuple();
            HTuple hv_ColsUE2 = new HTuple(), hv_AreaUE3 = new HTuple();
            HTuple hv_RowsUE3 = new HTuple(), hv_ColsUE3 = new HTuple();
            HTuple hv_edge12_Width = new HTuple(), hv_edge23_Width = new HTuple();
            HTuple hv_edge13_Width = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1_Filter);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3_Filter);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3_Filter_Result);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4_Filter_Result);
            hv_FILTER_Edge4_ALL_Dcit = new HTuple();
            try
            {
                //水平線 -上
                ho_UP_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_MTG_Edge4_ALL_Dcit, "up_edge1");
                ho_UP_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE2, hv_MTG_Edge4_ALL_Dcit, "up_edge2");
                ho_UP_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE3, hv_MTG_Edge4_ALL_Dcit, "up_edge3");
                //get_dict_object (UP_EDGE4, MTG_Edge4_ALL_Dcit, 'up_edge4')

                //水平線 -下
                ho_BT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_MTG_Edge4_ALL_Dcit, "bottom_edge1");
                ho_BT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE2, hv_MTG_Edge4_ALL_Dcit, "bottom_edge2");
                ho_BT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE3, hv_MTG_Edge4_ALL_Dcit, "bottom_edge3");
                //get_dict_object (BT_EDGE4, MTG_Edge4_ALL_Dcit, 'bottom_edge4')
                //垂直線 -左
                ho_LEFT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE1, hv_MTG_Edge4_ALL_Dcit, "left_edge1");
                ho_LEFT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE2, hv_MTG_Edge4_ALL_Dcit, "left_edge2");
                ho_LEFT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE3, hv_MTG_Edge4_ALL_Dcit, "left_edge3");
                //get_dict_object (LEFT_EDGE4, MTG_Edge4_ALL_Dcit, 'left_edge4')
                //垂直線 -右
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_MTG_Edge4_ALL_Dcit, "right_edge3");
                ho_RIGHT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE4, hv_MTG_Edge4_ALL_Dcit, "right_edge4");


                //* * 濾除 離群線
                hv_Filter_Dist_Thr.Dispose();
                hv_Filter_Dist_Thr = new HTuple(hv_FilterDistThr);
                ho_UP_EDGE1_Filter_Result.Dispose();
                OUTLIER_EDGE4_FILTER(ho_Image, ho_UP_EDGE1, out ho_UP_EDGE1_Filter_Result,
                    "left_to_right", hv_FilterDistThr, hv_FilterLengthThr);
                ho_UP_EDGE2_Filter_Result.Dispose();
                OUTLIER_EDGE4_FILTER(ho_Image, ho_UP_EDGE2, out ho_UP_EDGE2_Filter_Result,
                    "left_to_right", hv_FilterDistThr, hv_FilterLengthThr);
                ho_UP_EDGE3_Filter_Result.Dispose();
                OUTLIER_EDGE4_FILTER(ho_Image, ho_UP_EDGE3, out ho_UP_EDGE3_Filter_Result,
                    "left_to_right", hv_FilterDistThr, hv_FilterLengthThr);
                //OUTLIER_EDGE4_FILTER (Image, UP_EDGE4, UP_EDGE4_Filter, 'left_to_right', FilterDistThr, FilterLengthThr)

                ho_BT_EDGE1_Filter_Result.Dispose();
                OUTLIER_EDGE4_FILTER(ho_Image, ho_BT_EDGE1, out ho_BT_EDGE1_Filter_Result,
                    "left_to_right", hv_FilterDistThr, hv_FilterLengthThr);
                ho_BT_EDGE2_Filter_Result.Dispose();
                OUTLIER_EDGE4_FILTER(ho_Image, ho_BT_EDGE2, out ho_BT_EDGE2_Filter_Result,
                    "left_to_right", hv_FilterDistThr, hv_FilterLengthThr);
                ho_BT_EDGE3_Filter_Result.Dispose();
                OUTLIER_EDGE4_FILTER(ho_Image, ho_BT_EDGE3, out ho_BT_EDGE3_Filter_Result,
                    "left_to_right", hv_FilterDistThr, hv_FilterLengthThr);
                //OUTLIER_EDGE4_FILTER (Image, BT_EDGE4, BT_EDGE4_Filter, 'left_to_right', FilterDistThr, FilterLengthThr)

                //* 左側圖像 有 扭曲問題
                //1.參考別處強健性高的邊緣距離
                //2.edge1 的強健性好，拿 orientation 來參考

                //取得 上線 的 每個邊緣 Row 距離
                hv_AreaUE1.Dispose(); hv_RowsUE1.Dispose(); hv_ColsUE1.Dispose();
                HOperatorSet.AreaCenterPointsXld(ho_UP_EDGE1, out hv_AreaUE1, out hv_RowsUE1,
                    out hv_ColsUE1);
                hv_AreaUE2.Dispose(); hv_RowsUE2.Dispose(); hv_ColsUE2.Dispose();
                HOperatorSet.AreaCenterPointsXld(ho_UP_EDGE2, out hv_AreaUE2, out hv_RowsUE2,
                    out hv_ColsUE2);
                hv_AreaUE3.Dispose(); hv_RowsUE3.Dispose(); hv_ColsUE3.Dispose();
                HOperatorSet.AreaCenterPointsXld(ho_UP_EDGE3, out hv_AreaUE3, out hv_RowsUE3,
                    out hv_ColsUE3);
                //area_center_points_xld (UP_EDGE4, AreaUE4, RowsUE4, ColsUE4)
                hv_edge12_Width.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_edge12_Width = (((hv_RowsUE2.TupleMedian()
                        ) - (hv_RowsUE1.TupleMedian()))).TupleAbs();
                }
                hv_edge23_Width.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_edge23_Width = (((hv_RowsUE3.TupleMedian()
                        ) - (hv_RowsUE2.TupleMedian()))).TupleAbs();
                }
                //edge12_Width := median(abs(RowsUE2-RowsUE1))
                //edge23_Width := median(abs(RowsUE3-RowsUE2))
                //edge43_Width := median(abs(RowsUE4-RowsUE3))
                hv_edge13_Width.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_edge13_Width = (((hv_RowsUE3.TupleMedian()
                        ) - (hv_RowsUE1.TupleMedian()))).TupleAbs();
                }
                //edge14_Width := median(abs(RowsUE4-RowsUE1))

                //edge1 強健性好，應該不用過濾（並且 左側 會有圖像扭曲問題，過濾會誤殺）
                //** PANEL 變異大，很容易過殺（目前都先開放）(實際上會有膜貼偏的問題，干脆放寬了...)
                //1. 在 PANEL 左上側，有時會有 edge1 也過暗 的問題，會讓 edge1 的擬合線變斜(擬合到其它edge)
                //   故 左側的 edge1 也不能只接用，需以 角度濾除(跟正交角度相比)
                //2. 過透造成 的 第二問題，是直接擬合到 第3個邊緣，且角度是正確的...
                ho_LEFT_EDGE1_Filter.Dispose();
                HOperatorSet.SelectShapeXld(ho_LEFT_EDGE1, out ho_LEFT_EDGE1_Filter, "contlength",
                    "and", hv_FilterLengthThr, 9e9);
                ho_LEFT_EDGE1_Filter_Result.Dispose();
                REF_EDGE4_FILTER(ho_Image, ho_LEFT_EDGE1, ho_LEFT_EDGE1, out ho_LEFT_EDGE1_Filter_Result,
                    "vertical", hv_edge12_Width, hv_FilterLengthThr, 9e9, 0.0);
                ho_LEFT_EDGE2_Filter_Result.Dispose();
                REF_EDGE4_FILTER(ho_Image, ho_LEFT_EDGE2, ho_LEFT_EDGE1_Filter, out ho_LEFT_EDGE2_Filter_Result,
                    "vertical", hv_edge12_Width, hv_FilterLengthThr, 7.5, 1.5);
                ho_LEFT_EDGE3_Filter.Dispose();
                REF_EDGE4_FILTER(ho_Image, ho_LEFT_EDGE3, ho_LEFT_EDGE1_Filter, out ho_LEFT_EDGE3_Filter,
                    "vertical", hv_edge13_Width, hv_FilterLengthThr, 11.5, 1.5);

                //LEFT EDGE3 參考 左側的 EDGE2 不存在做濾除
                //1.當 左上側邊緣過透時，EDGE2 容易擬合到 EDGE4，導致後面的 EDGE3 會擬合到 EDGE4 的外側，造成 EDGE3 擬合偏折，讓後續誤判缺口
                //2.當 EDGE2 擬合錯誤到 EDGE4時，因為偏折大，所以在 FILTER 會被濾除，而 EDGE3 偏折小不易被濾除。
                //3.此時 EDGE3 參考 EDGE2 是否不存在，同時濾除 EDGE3(因為 EDGE2 擬合錯誤，表示 EDGE3 也一定錯誤)
                ho_LEFT_EDGE3_Filter_Result.Dispose();
                REF_EXIST_EDGE_FILTER(ho_Image, ho_LEFT_EDGE3_Filter, ho_LEFT_EDGE2_Filter_Result,
                    out ho_LEFT_EDGE3_Filter_Result, "vertical");

                //REF_EDGE4_FILTER (Image, LEFT_EDGE4, LEFT_EDGE1_Filter, LEFT_EDGE4_Filter, 'vertical', edge14_Width, FilterLengthThr, 7.5, 1.5)
                //OUTLIER_EDGE4_FILTER (Image, LEFT_EDGE1, LEFT_EDGE1_Filter, 'up_to_down', LEFT_FilterDistThr, FilterLengthThr)
                //OUTLIER_EDGE4_FILTER (Image, LEFT_EDGE2, LEFT_EDGE2_Filter, 'up_to_down', LEFT_FilterDistThr, FilterLengthThr)
                //OUTLIER_EDGE4_FILTER (Image, LEFT_EDGE3, LEFT_EDGE3_Filter, 'up_to_down', LEFT_FilterDistThr, FilterLengthThr)
                //OUTLIER_EDGE4_FILTER (Image, LEFT_EDGE4, LEFT_EDGE4_Filter, 'up_to_down', LEFT_FilterDistThr, FilterLengthThr)

                //* 右側圖像
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RIGHT_EDGE3_Filter_Result.Dispose();
                    OUTLIER_EDGE4_FILTER(ho_Image, ho_RIGHT_EDGE3, out ho_RIGHT_EDGE3_Filter_Result,
                        "up_to_down", hv_FilterDistThr + 5, hv_FilterLengthThr);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_RIGHT_EDGE4_Filter_Result.Dispose();
                    OUTLIER_EDGE4_FILTER(ho_Image, ho_RIGHT_EDGE4, out ho_RIGHT_EDGE4_Filter_Result,
                        "up_to_down", hv_FilterDistThr + 5, hv_FilterLengthThr);
                }
                //*

                hv_FILTER_Edge4_ALL_Dcit.Dispose();
                HOperatorSet.CreateDict(out hv_FILTER_Edge4_ALL_Dcit);
                HOperatorSet.SetDictObject(ho_UP_EDGE1_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "up_edge1");
                HOperatorSet.SetDictObject(ho_UP_EDGE2_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "up_edge2");
                HOperatorSet.SetDictObject(ho_UP_EDGE3_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "up_edge3");
                //set_dict_object (UP_EDGE4_Filter, FILTER_Edge4_ALL_Dcit, 'up_edge4')

                //bottom
                HOperatorSet.SetDictObject(ho_BT_EDGE1_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "bottom_edge1");
                HOperatorSet.SetDictObject(ho_BT_EDGE2_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "bottom_edge2");
                HOperatorSet.SetDictObject(ho_BT_EDGE3_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "bottom_edge3");
                //set_dict_object (BT_EDGE4_Filter, FILTER_Edge4_ALL_Dcit, 'bottom_edge4')


                HOperatorSet.SetDictObject(ho_LEFT_EDGE1_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "left_edge1");
                HOperatorSet.SetDictObject(ho_LEFT_EDGE2_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "left_edge2");
                HOperatorSet.SetDictObject(ho_LEFT_EDGE3_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "left_edge3");
                //set_dict_object (LEFT_EDGE4_Filter, FILTER_Edge4_ALL_Dcit, 'left_edge4')

                //right
                //select_shape_xld (RIGHT_EDGE3, RIGHT_EDGE3_Filter, _CONDITION, 'or', _MIN_V_VAL, _MAX_V_VAL)
                //select_shape_xld (RIGHT_EDGE4, RIGHT_EDGE4_Filter, _CONDITION, 'or', _MIN_V_VAL, _MAX_V_VAL)

                HOperatorSet.SetDictObject(ho_RIGHT_EDGE3_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "right_edge3");
                HOperatorSet.SetDictObject(ho_RIGHT_EDGE4_Filter_Result, hv_FILTER_Edge4_ALL_Dcit,
                    "right_edge4");


                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE1_Filter_Result.Dispose();
                ho_UP_EDGE2_Filter_Result.Dispose();
                ho_UP_EDGE3_Filter_Result.Dispose();
                ho_BT_EDGE1_Filter_Result.Dispose();
                ho_BT_EDGE2_Filter_Result.Dispose();
                ho_BT_EDGE3_Filter_Result.Dispose();
                ho_LEFT_EDGE1_Filter.Dispose();
                ho_LEFT_EDGE1_Filter_Result.Dispose();
                ho_LEFT_EDGE2_Filter_Result.Dispose();
                ho_LEFT_EDGE3_Filter.Dispose();
                ho_LEFT_EDGE3_Filter_Result.Dispose();
                ho_RIGHT_EDGE3_Filter_Result.Dispose();
                ho_RIGHT_EDGE4_Filter_Result.Dispose();

                hv_Filter_Dist_Thr.Dispose();
                hv_AreaUE1.Dispose();
                hv_RowsUE1.Dispose();
                hv_ColsUE1.Dispose();
                hv_AreaUE2.Dispose();
                hv_RowsUE2.Dispose();
                hv_ColsUE2.Dispose();
                hv_AreaUE3.Dispose();
                hv_RowsUE3.Dispose();
                hv_ColsUE3.Dispose();
                hv_edge12_Width.Dispose();
                hv_edge23_Width.Dispose();
                hv_edge13_Width.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE1_Filter_Result.Dispose();
                ho_UP_EDGE2_Filter_Result.Dispose();
                ho_UP_EDGE3_Filter_Result.Dispose();
                ho_BT_EDGE1_Filter_Result.Dispose();
                ho_BT_EDGE2_Filter_Result.Dispose();
                ho_BT_EDGE3_Filter_Result.Dispose();
                ho_LEFT_EDGE1_Filter.Dispose();
                ho_LEFT_EDGE1_Filter_Result.Dispose();
                ho_LEFT_EDGE2_Filter_Result.Dispose();
                ho_LEFT_EDGE3_Filter.Dispose();
                ho_LEFT_EDGE3_Filter_Result.Dispose();
                ho_RIGHT_EDGE3_Filter_Result.Dispose();
                ho_RIGHT_EDGE4_Filter_Result.Dispose();

                hv_Filter_Dist_Thr.Dispose();
                hv_AreaUE1.Dispose();
                hv_RowsUE1.Dispose();
                hv_ColsUE1.Dispose();
                hv_AreaUE2.Dispose();
                hv_RowsUE2.Dispose();
                hv_ColsUE2.Dispose();
                hv_AreaUE3.Dispose();
                hv_RowsUE3.Dispose();
                hv_ColsUE3.Dispose();
                hv_edge12_Width.Dispose();
                hv_edge23_Width.Dispose();
                hv_edge13_Width.Dispose();

                
            }
        }

        public void PANEL_AA_VH_CHIPPING_DETECT(HObject ho_Image, HTuple hv_Params_Dict,
            HTuple hv_PANEL_LINEs_ALL_Dict, out HTuple hv_PANEL_AA_VH_CHIPPING_Dict)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_UP_EDGE1, ho_UP_EDGE2, ho_UP_EDGE3;
            HObject ho_UP_EDGE4, ho_BT_EDGE1, ho_BT_EDGE2, ho_BT_EDGE3;
            HObject ho_BT_EDGE4, ho_LEFT_EDGE1, ho_LEFT_EDGE2, ho_LEFT_EDGE3;
            HObject ho_LEFT_EDGE4, ho_RIGHT_EDGE3, ho_RIGHT_EDGE4, ho_UP_EDGE_12_Chipping;
            HObject ho_UP_EDGE12_ROI, ho_UP_EDGE_23_Chipping, ho_UP_EDGE23_ROI;
            HObject ho_UP_EDGE_34_Chipping, ho_UP_EDGE34_ROI, ho_UP_Temp_Chipping;
            HObject ho_UP_Chipping, ho_BT_EDGE_12_Chipping, ho_BT_EDGE12_ROI;
            HObject ho_BT_EDGE_23_Chipping, ho_BT_EDGE23_ROI, ho_BT_EDGE_34_Chipping;
            HObject ho_BT_EDGE34_ROI, ho_BT_Temp_Chipping, ho_BT_Chipping;
            HObject ho_LEFT_EDGE_12_Chipping, ho_LEFT_EDGE12_ROI, ho_LEFT_EDGE_23_Chipping;
            HObject ho_LEFT_EDGE23_ROI, ho_LEFT_EDGE_34_Chipping, ho_LEFT_EDGE34_ROI;
            HObject ho_LEFT_Temp_Chipping, ho_LEFT_Chipping, ho_CHIPPING_Concat_ALL;
            HObject ho_CHIPPING_Union_ALL, ho_ImageReduced, ho_CHIPPING_C1;
            HObject ho_ConnectedRegions, ho_CHIPPING_C2, ho_CHIPPING_C2_Union;
            HObject ho_UP_REAL_CHIPPING_REGION_C1, ho_BT_REAL_CHIPPING_REGION_C1;
            HObject ho_LEFT_REAL_CHIPPING_REGION_C1, ho_UP_REAL_CHIPPING_REGION_C2;
            HObject ho_BT_REAL_CHIPPING_REGION_C2, ho_LEFT_REAL_CHIPPING_REGION_C2;
            HTuple hv_Params_Dict_COPY_INP_TMP = new HTuple(hv_Params_Dict);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE4);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE_12_Chipping);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE12_ROI);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE_23_Chipping);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE23_ROI);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE_34_Chipping);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE34_ROI);
            HOperatorSet.GenEmptyObj(out ho_UP_Temp_Chipping);
            HOperatorSet.GenEmptyObj(out ho_UP_Chipping);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE_12_Chipping);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE12_ROI);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE_23_Chipping);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE23_ROI);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE_34_Chipping);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE34_ROI);
            HOperatorSet.GenEmptyObj(out ho_BT_Temp_Chipping);
            HOperatorSet.GenEmptyObj(out ho_BT_Chipping);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE_12_Chipping);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE12_ROI);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE_23_Chipping);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE23_ROI);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE_34_Chipping);
            HOperatorSet.GenEmptyObj(out ho_LEFT_EDGE34_ROI);
            HOperatorSet.GenEmptyObj(out ho_LEFT_Temp_Chipping);
            HOperatorSet.GenEmptyObj(out ho_LEFT_Chipping);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_Concat_ALL);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_Union_ALL);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C2);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_C2_Union);
            HOperatorSet.GenEmptyObj(out ho_UP_REAL_CHIPPING_REGION_C1);
            HOperatorSet.GenEmptyObj(out ho_BT_REAL_CHIPPING_REGION_C1);
            HOperatorSet.GenEmptyObj(out ho_LEFT_REAL_CHIPPING_REGION_C1);
            HOperatorSet.GenEmptyObj(out ho_UP_REAL_CHIPPING_REGION_C2);
            HOperatorSet.GenEmptyObj(out ho_BT_REAL_CHIPPING_REGION_C2);
            HOperatorSet.GenEmptyObj(out ho_LEFT_REAL_CHIPPING_REGION_C2);
            hv_PANEL_AA_VH_CHIPPING_Dict = new HTuple();
            try
            {
                //水平線 -上
                ho_UP_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_LINEs_ALL_Dict, "up_edge1");
                ho_UP_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE2, hv_PANEL_LINEs_ALL_Dict, "up_edge2");
                ho_UP_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE3, hv_PANEL_LINEs_ALL_Dict, "up_edge3");
                ho_UP_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_EDGE4, hv_PANEL_LINEs_ALL_Dict, "up_edge4");
                //get_dict_object (UP_EDGE5, PANEL_LINEs_ALL_Dict, 'up_edge5')
                //水平線 -下
                ho_BT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_LINEs_ALL_Dict, "bottom_edge1");
                ho_BT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE2, hv_PANEL_LINEs_ALL_Dict, "bottom_edge2");
                ho_BT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE3, hv_PANEL_LINEs_ALL_Dict, "bottom_edge3");
                ho_BT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_EDGE4, hv_PANEL_LINEs_ALL_Dict, "bottom_edge4");
                //get_dict_object (BT_EDGE5, PANEL_LINEs_ALL_Dict, 'bottom_edge5')
                //垂直線 -左
                ho_LEFT_EDGE1.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE1, hv_PANEL_LINEs_ALL_Dict, "left_edge1");
                ho_LEFT_EDGE2.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE2, hv_PANEL_LINEs_ALL_Dict, "left_edge2");
                ho_LEFT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE3, hv_PANEL_LINEs_ALL_Dict, "left_edge3");
                ho_LEFT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_EDGE4, hv_PANEL_LINEs_ALL_Dict, "left_edge4");
                //get_dict_object (LEFT_EDGE5, PANEL_LINEs_ALL_Dict, 'left_edge5')
                //垂直線 -右
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_PANEL_LINEs_ALL_Dict, "right_edge3");
                ho_RIGHT_EDGE4.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE4, hv_PANEL_LINEs_ALL_Dict, "right_edge4");
                //get_dict_object (RIGHT_EDGE5, PANEL_LINEs_ALL_Dict, 'right_edge5')

                hv_PANEL_AA_VH_CHIPPING_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_AA_VH_CHIPPING_Dict);
                hv_PANEL_AA_VH_CHIPPING_Dict.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dict, new HTuple(), new HTuple(),
                    out hv_PANEL_AA_VH_CHIPPING_Dict);

                //** 檢測缺口
                //EDGE45_ROI := 45
                //UP -edge12
                ho_UP_EDGE_12_Chipping.Dispose(); ho_UP_EDGE12_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_UP_EDGE1, ho_UP_EDGE2, out ho_UP_EDGE_12_Chipping,
                    out ho_UP_EDGE12_ROI, "horizontal");
                //UP -edge23
                ho_UP_EDGE_23_Chipping.Dispose(); ho_UP_EDGE23_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_UP_EDGE2, ho_UP_EDGE3, out ho_UP_EDGE_23_Chipping,
                    out ho_UP_EDGE23_ROI, "horizontal");
                //UP -edge34
                ho_UP_EDGE_34_Chipping.Dispose(); ho_UP_EDGE34_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_UP_EDGE3, ho_UP_EDGE4, out ho_UP_EDGE_34_Chipping,
                    out ho_UP_EDGE34_ROI, "horizontal");
                //UP -edge45
                //DETECT_CHIPPING_REGION (Image, UP_EDGE4, UP_EDGE5, UP_EDGE_45_Chipping, UP_EDGE45_ROI, 'horizontal')

                ho_UP_Temp_Chipping.Dispose();
                HOperatorSet.GenEmptyObj(out ho_UP_Temp_Chipping);
                ho_UP_Temp_Chipping.Dispose();
                HOperatorSet.ConcatObj(ho_UP_EDGE_12_Chipping, ho_UP_EDGE_23_Chipping, out ho_UP_Temp_Chipping
                    );
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_UP_Temp_Chipping, ho_UP_EDGE_34_Chipping, out ExpTmpOutVar_0
                        );
                    ho_UP_Temp_Chipping.Dispose();
                    ho_UP_Temp_Chipping = ExpTmpOutVar_0;
                }
                //concat_obj (UP_Temp_Chipping, UP_EDGE_45_Chipping, UP_Temp_Chipping)
                ho_UP_Chipping.Dispose();
                HOperatorSet.Union1(ho_UP_Temp_Chipping, out ho_UP_Chipping);

                //BT -edge12
                ho_BT_EDGE_12_Chipping.Dispose(); ho_BT_EDGE12_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_BT_EDGE1, ho_BT_EDGE2, out ho_BT_EDGE_12_Chipping,
                    out ho_BT_EDGE12_ROI, "horizontal");
                //BT -edge23
                ho_BT_EDGE_23_Chipping.Dispose(); ho_BT_EDGE23_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_BT_EDGE2, ho_BT_EDGE3, out ho_BT_EDGE_23_Chipping,
                    out ho_BT_EDGE23_ROI, "horizontal");
                //BT -edge34
                ho_BT_EDGE_34_Chipping.Dispose(); ho_BT_EDGE34_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_BT_EDGE3, ho_BT_EDGE4, out ho_BT_EDGE_34_Chipping,
                    out ho_BT_EDGE34_ROI, "horizontal");
                //BT -edge45
                //DETECT_CHIPPING_REGION (Image, BT_EDGE4, BT_EDGE5, BT_EDGE_45_Chipping, BT_EDGE45_ROI, 'horizontal')

                ho_BT_Temp_Chipping.Dispose();
                HOperatorSet.GenEmptyObj(out ho_BT_Temp_Chipping);
                ho_BT_Temp_Chipping.Dispose();
                HOperatorSet.ConcatObj(ho_BT_EDGE_12_Chipping, ho_BT_EDGE_23_Chipping, out ho_BT_Temp_Chipping
                    );
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_BT_Temp_Chipping, ho_BT_EDGE_34_Chipping, out ExpTmpOutVar_0
                        );
                    ho_BT_Temp_Chipping.Dispose();
                    ho_BT_Temp_Chipping = ExpTmpOutVar_0;
                }
                //concat_obj (BT_Temp_Chipping, BT_EDGE_45_Chipping, BT_Temp_Chipping)
                ho_BT_Chipping.Dispose();
                HOperatorSet.Union1(ho_BT_Temp_Chipping, out ho_BT_Chipping);

                //LEFT -edge12
                ho_LEFT_EDGE_12_Chipping.Dispose(); ho_LEFT_EDGE12_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_LEFT_EDGE1, ho_LEFT_EDGE2, out ho_LEFT_EDGE_12_Chipping,
                    out ho_LEFT_EDGE12_ROI, "vertical");
                //LEFT -edge23
                ho_LEFT_EDGE_23_Chipping.Dispose(); ho_LEFT_EDGE23_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_LEFT_EDGE2, ho_LEFT_EDGE3, out ho_LEFT_EDGE_23_Chipping,
                    out ho_LEFT_EDGE23_ROI, "vertical");
                //LEFT -edge34
                ho_LEFT_EDGE_34_Chipping.Dispose(); ho_LEFT_EDGE34_ROI.Dispose();
                DETECT_CHIPPING_REGION(ho_Image, ho_LEFT_EDGE3, ho_LEFT_EDGE4, out ho_LEFT_EDGE_34_Chipping,
                    out ho_LEFT_EDGE34_ROI, "vertical");
                //LEFT -edge45
                //DETECT_CHIPPING_REGION (Image, LEFT_EDGE4, LEFT_EDGE5, LEFT_EDGE_45_Chipping, LEFT_EDGE45_ROI, 'vertical')

                ho_LEFT_Temp_Chipping.Dispose();
                HOperatorSet.GenEmptyObj(out ho_LEFT_Temp_Chipping);
                ho_LEFT_Temp_Chipping.Dispose();
                HOperatorSet.ConcatObj(ho_LEFT_EDGE_12_Chipping, ho_LEFT_EDGE_23_Chipping,
                    out ho_LEFT_Temp_Chipping);
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_LEFT_Temp_Chipping, ho_LEFT_EDGE_34_Chipping, out ExpTmpOutVar_0
                        );
                    ho_LEFT_Temp_Chipping.Dispose();
                    ho_LEFT_Temp_Chipping = ExpTmpOutVar_0;
                }
                //concat_obj (LEFT_Temp_Chipping, LEFT_EDGE_45_Chipping, LEFT_Temp_Chipping)
                ho_LEFT_Chipping.Dispose();
                HOperatorSet.Union1(ho_LEFT_Temp_Chipping, out ho_LEFT_Chipping);


                //* 將 roi 代入 參數 dict 中
                hv_Params_Dict_COPY_INP_TMP.Dispose();
                HOperatorSet.CreateDict(out hv_Params_Dict_COPY_INP_TMP);
                //上
                HOperatorSet.SetDictObject(ho_UP_EDGE12_ROI, hv_Params_Dict_COPY_INP_TMP, "up_edge12_roi");
                HOperatorSet.SetDictObject(ho_UP_EDGE23_ROI, hv_Params_Dict_COPY_INP_TMP, "up_edge23_roi");
                HOperatorSet.SetDictObject(ho_UP_EDGE34_ROI, hv_Params_Dict_COPY_INP_TMP, "up_edge34_roi");
                //set_dict_object (UP_EDGE45_ROI, Params_Dict, 'up_edge45_roi')
                //下
                HOperatorSet.SetDictObject(ho_BT_EDGE12_ROI, hv_Params_Dict_COPY_INP_TMP, "bottom_edge12_roi");
                HOperatorSet.SetDictObject(ho_BT_EDGE23_ROI, hv_Params_Dict_COPY_INP_TMP, "bottom_edge23_roi");
                HOperatorSet.SetDictObject(ho_BT_EDGE34_ROI, hv_Params_Dict_COPY_INP_TMP, "bottom_edge34_roi");
                //set_dict_object (BT_EDGE45_ROI, Params_Dict, 'bottom_edge45_roi')
                //左
                HOperatorSet.SetDictObject(ho_LEFT_EDGE12_ROI, hv_Params_Dict_COPY_INP_TMP,
                    "left_edge12_roi");
                HOperatorSet.SetDictObject(ho_LEFT_EDGE23_ROI, hv_Params_Dict_COPY_INP_TMP,
                    "left_edge23_roi");
                HOperatorSet.SetDictObject(ho_LEFT_EDGE34_ROI, hv_Params_Dict_COPY_INP_TMP,
                    "left_edge34_roi");
                //set_dict_object (LEFT_EDGE45_ROI, Params_Dict, 'left_edge45_roi')


                //* 濾除 假缺口
                ho_CHIPPING_Concat_ALL.Dispose();
                HOperatorSet.GenEmptyObj(out ho_CHIPPING_Concat_ALL);
                ho_CHIPPING_Concat_ALL.Dispose();
                HOperatorSet.ConcatObj(ho_UP_Chipping, ho_BT_Chipping, out ho_CHIPPING_Concat_ALL
                    );
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_CHIPPING_Concat_ALL, ho_LEFT_Chipping, out ExpTmpOutVar_0
                        );
                    ho_CHIPPING_Concat_ALL.Dispose();
                    ho_CHIPPING_Concat_ALL = ExpTmpOutVar_0;
                }
                ho_CHIPPING_Union_ALL.Dispose();
                HOperatorSet.Union1(ho_CHIPPING_Concat_ALL, out ho_CHIPPING_Union_ALL);

                //1.濾除掉 補捉到的 chipping 邊緣暗影
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_CHIPPING_Union_ALL, out ho_ImageReduced
                    );
                ho_CHIPPING_C1.Dispose();
                HOperatorSet.Threshold(ho_ImageReduced, out ho_CHIPPING_C1, 170, 255);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_CHIPPING_C1, out ho_ConnectedRegions);
                //2.濾除掉 -小面積的雜訊
                ho_CHIPPING_C2.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_CHIPPING_C2, "area", "and",
                    2, 9e9);

                //3.閉合 缺口 的邊緣 region
                // -讓雜訊也會連結 =>用二值化濾掉 低灰階 的 非缺口灰階（此時缺口己閉合 region）(但邊緣上會有過渡連結的雜訊)
                ho_CHIPPING_C2_Union.Dispose();
                HOperatorSet.Union1(ho_CHIPPING_C2, out ho_CHIPPING_C2_Union);

                //* 分開方向 來 優化缺口
                //UP
                ho_UP_REAL_CHIPPING_REGION_C1.Dispose();
                ALGO_REAL_CHIPPING_REGION_1(ho_Image, ho_CHIPPING_C2_Union, out ho_UP_REAL_CHIPPING_REGION_C1,
                    "up", hv_Params_Dict_COPY_INP_TMP, hv_PANEL_LINEs_ALL_Dict);
                //BOTTOM
                ho_BT_REAL_CHIPPING_REGION_C1.Dispose();
                ALGO_REAL_CHIPPING_REGION_1(ho_Image, ho_CHIPPING_C2_Union, out ho_BT_REAL_CHIPPING_REGION_C1,
                    "bottom", hv_Params_Dict_COPY_INP_TMP, hv_PANEL_LINEs_ALL_Dict);
                //LEFT
                ho_LEFT_REAL_CHIPPING_REGION_C1.Dispose();
                ALGO_REAL_CHIPPING_REGION_1(ho_Image, ho_CHIPPING_C2_Union, out ho_LEFT_REAL_CHIPPING_REGION_C1,
                    "left", hv_Params_Dict_COPY_INP_TMP, hv_PANEL_LINEs_ALL_Dict);

                //* 缺口 必需和 edge1 連結
                ho_UP_REAL_CHIPPING_REGION_C2.Dispose();
                ALGO_REAL_CHIPPING_REGION_2(ho_Image, ho_UP_REAL_CHIPPING_REGION_C1, ho_UP_EDGE12_ROI,
                    out ho_UP_REAL_CHIPPING_REGION_C2, "up", hv_Params_Dict_COPY_INP_TMP);
                ho_BT_REAL_CHIPPING_REGION_C2.Dispose();
                ALGO_REAL_CHIPPING_REGION_2(ho_Image, ho_BT_REAL_CHIPPING_REGION_C1, ho_BT_EDGE12_ROI,
                    out ho_BT_REAL_CHIPPING_REGION_C2, "bottom", hv_Params_Dict_COPY_INP_TMP);
                ho_LEFT_REAL_CHIPPING_REGION_C2.Dispose();
                ALGO_REAL_CHIPPING_REGION_2(ho_Image, ho_LEFT_REAL_CHIPPING_REGION_C1, ho_LEFT_EDGE12_ROI,
                    out ho_LEFT_REAL_CHIPPING_REGION_C2, "left", hv_Params_Dict_COPY_INP_TMP);

                HOperatorSet.SetDictObject(ho_UP_REAL_CHIPPING_REGION_C2, hv_PANEL_AA_VH_CHIPPING_Dict,
                    "up_chipping");
                HOperatorSet.SetDictObject(ho_BT_REAL_CHIPPING_REGION_C2, hv_PANEL_AA_VH_CHIPPING_Dict,
                    "bottom_chipping");
                HOperatorSet.SetDictObject(ho_LEFT_REAL_CHIPPING_REGION_C2, hv_PANEL_AA_VH_CHIPPING_Dict,
                    "left_chipping");

                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_UP_EDGE4.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_BT_EDGE4.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_LEFT_EDGE4.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE_12_Chipping.Dispose();
                ho_UP_EDGE12_ROI.Dispose();
                ho_UP_EDGE_23_Chipping.Dispose();
                ho_UP_EDGE23_ROI.Dispose();
                ho_UP_EDGE_34_Chipping.Dispose();
                ho_UP_EDGE34_ROI.Dispose();
                ho_UP_Temp_Chipping.Dispose();
                ho_UP_Chipping.Dispose();
                ho_BT_EDGE_12_Chipping.Dispose();
                ho_BT_EDGE12_ROI.Dispose();
                ho_BT_EDGE_23_Chipping.Dispose();
                ho_BT_EDGE23_ROI.Dispose();
                ho_BT_EDGE_34_Chipping.Dispose();
                ho_BT_EDGE34_ROI.Dispose();
                ho_BT_Temp_Chipping.Dispose();
                ho_BT_Chipping.Dispose();
                ho_LEFT_EDGE_12_Chipping.Dispose();
                ho_LEFT_EDGE12_ROI.Dispose();
                ho_LEFT_EDGE_23_Chipping.Dispose();
                ho_LEFT_EDGE23_ROI.Dispose();
                ho_LEFT_EDGE_34_Chipping.Dispose();
                ho_LEFT_EDGE34_ROI.Dispose();
                ho_LEFT_Temp_Chipping.Dispose();
                ho_LEFT_Chipping.Dispose();
                ho_CHIPPING_Concat_ALL.Dispose();
                ho_CHIPPING_Union_ALL.Dispose();
                ho_ImageReduced.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_CHIPPING_C2.Dispose();
                ho_CHIPPING_C2_Union.Dispose();
                ho_UP_REAL_CHIPPING_REGION_C1.Dispose();
                ho_BT_REAL_CHIPPING_REGION_C1.Dispose();
                ho_LEFT_REAL_CHIPPING_REGION_C1.Dispose();
                ho_UP_REAL_CHIPPING_REGION_C2.Dispose();
                ho_BT_REAL_CHIPPING_REGION_C2.Dispose();
                ho_LEFT_REAL_CHIPPING_REGION_C2.Dispose();

                hv_Params_Dict_COPY_INP_TMP.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_EDGE1.Dispose();
                ho_UP_EDGE2.Dispose();
                ho_UP_EDGE3.Dispose();
                ho_UP_EDGE4.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_BT_EDGE2.Dispose();
                ho_BT_EDGE3.Dispose();
                ho_BT_EDGE4.Dispose();
                ho_LEFT_EDGE1.Dispose();
                ho_LEFT_EDGE2.Dispose();
                ho_LEFT_EDGE3.Dispose();
                ho_LEFT_EDGE4.Dispose();
                ho_RIGHT_EDGE3.Dispose();
                ho_RIGHT_EDGE4.Dispose();
                ho_UP_EDGE_12_Chipping.Dispose();
                ho_UP_EDGE12_ROI.Dispose();
                ho_UP_EDGE_23_Chipping.Dispose();
                ho_UP_EDGE23_ROI.Dispose();
                ho_UP_EDGE_34_Chipping.Dispose();
                ho_UP_EDGE34_ROI.Dispose();
                ho_UP_Temp_Chipping.Dispose();
                ho_UP_Chipping.Dispose();
                ho_BT_EDGE_12_Chipping.Dispose();
                ho_BT_EDGE12_ROI.Dispose();
                ho_BT_EDGE_23_Chipping.Dispose();
                ho_BT_EDGE23_ROI.Dispose();
                ho_BT_EDGE_34_Chipping.Dispose();
                ho_BT_EDGE34_ROI.Dispose();
                ho_BT_Temp_Chipping.Dispose();
                ho_BT_Chipping.Dispose();
                ho_LEFT_EDGE_12_Chipping.Dispose();
                ho_LEFT_EDGE12_ROI.Dispose();
                ho_LEFT_EDGE_23_Chipping.Dispose();
                ho_LEFT_EDGE23_ROI.Dispose();
                ho_LEFT_EDGE_34_Chipping.Dispose();
                ho_LEFT_EDGE34_ROI.Dispose();
                ho_LEFT_Temp_Chipping.Dispose();
                ho_LEFT_Chipping.Dispose();
                ho_CHIPPING_Concat_ALL.Dispose();
                ho_CHIPPING_Union_ALL.Dispose();
                ho_ImageReduced.Dispose();
                ho_CHIPPING_C1.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_CHIPPING_C2.Dispose();
                ho_CHIPPING_C2_Union.Dispose();
                ho_UP_REAL_CHIPPING_REGION_C1.Dispose();
                ho_BT_REAL_CHIPPING_REGION_C1.Dispose();
                ho_LEFT_REAL_CHIPPING_REGION_C1.Dispose();
                ho_UP_REAL_CHIPPING_REGION_C2.Dispose();
                ho_BT_REAL_CHIPPING_REGION_C2.Dispose();
                ho_LEFT_REAL_CHIPPING_REGION_C2.Dispose();

                hv_Params_Dict_COPY_INP_TMP.Dispose();

                
            }
        }

        public void PANEL_CHIPPING_FILTER(HObject ho_Image, HTuple hv_Params_Dict, HTuple hv_PANEL_LINEs_ALL_Dict,
            out HTuple hv_PANEL_CHIPPING_FILER_Dict)
        {




            // Local iconic variables 

            HObject ho_UP_CHIPPING, ho_BT_CHIPPING, ho_LEFT_CHIPPING;
            HObject ho_GLASS_UR_HOR_CHIPPING, ho_GLASS_UR_HYP_CHIPPING;
            HObject ho_GLASS_UR_VER_CHIPPING, ho_GLASS_BR_HOR_CHIPPING;
            HObject ho_GLASS_BR_HYP_CHIPPING, ho_GLASS_BR_VER_CHIPPING;
            HObject ho_UL_HYP_CHIPPING, ho_BL_HYP_CHIPPING, ho_UP_CHIPPING_FILTER;
            HObject ho_BT_CHIPPING_FILTER, ho_LEFT_CHIPPING_FILTER;
            HObject ho_UL_HYP_CHIPPING_FILTER, ho_BL_HYP_CHIPPING_FILTER;
            HObject ho_GLASS_UR_HOR_CHIPPING_FILTER, ho_GLASS_UR_HYP_CHIPPING_FILTER;
            HObject ho_GLASS_UR_VER_CHIPPING_FILTER, ho_GLASS_BR_HOR_CHIPPING_FILTER;
            HObject ho_GLASS_BR_HYP_CHIPPING_FILTER, ho_GLASS_BR_VER_CHIPPING_FILTER;

            // Local control variables 

            HTuple hv_Is_Detect_Side_Dict = new HTuple();
            HTuple hv_IS_AA_UP_DETECT = new HTuple(), hv_IS_AA_BOTTOM_DETECT = new HTuple();
            HTuple hv_IS_AA_LEFT_DETECT = new HTuple(), hv_IS_AA_UL_HYP_DETECT = new HTuple();
            HTuple hv_IS_AA_BL_HYP_DETECT = new HTuple(), hv_IS_GLASS_UR_HOR_DETECT = new HTuple();
            HTuple hv_IS_GLASS_UR_HYP_DETECT = new HTuple(), hv_IS_GLASS_UR_VER_DETECT = new HTuple();
            HTuple hv_IS_GLASS_BR_HOR_DETECT = new HTuple(), hv_IS_GLASS_BR_HYP_DETECT = new HTuple();
            HTuple hv_IS_GLASS_BR_VER_DETECT = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_BT_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_LEFT_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_UL_HYP_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_BL_HYP_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_UP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_BT_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_LEFT_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_UL_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_BL_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING_FILTER);
            hv_PANEL_CHIPPING_FILER_Dict = new HTuple();
            try
            {
                hv_PANEL_CHIPPING_FILER_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_CHIPPING_FILER_Dict);
                hv_PANEL_CHIPPING_FILER_Dict.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dict, new HTuple(), new HTuple(),
                    out hv_PANEL_CHIPPING_FILER_Dict);

                //* 取得 是否納入檢測 邊 的設定參數
                hv_Is_Detect_Side_Dict.Dispose();
                HOperatorSet.GetDictTuple(hv_Params_Dict, "Is_Detect_Side_Dict", out hv_Is_Detect_Side_Dict);

                ho_UP_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_CHIPPING, hv_PANEL_LINEs_ALL_Dict, "up_chipping");
                ho_BT_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_CHIPPING, hv_PANEL_LINEs_ALL_Dict, "bottom_chipping");
                ho_LEFT_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_CHIPPING, hv_PANEL_LINEs_ALL_Dict, "left_chipping");

                //
                ho_GLASS_UR_HOR_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_UR_HOR_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "up_right_hor_chipping");
                ho_GLASS_UR_HYP_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_UR_HYP_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "up_right_hyp_chipping");
                ho_GLASS_UR_VER_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_UR_VER_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "up_right_ver_chipping");

                ho_GLASS_BR_HOR_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_BR_HOR_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_right_hor_chipping");
                ho_GLASS_BR_HYP_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_BR_HYP_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_right_hyp_chipping");
                ho_GLASS_BR_VER_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_BR_VER_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_right_ver_chipping");

                ho_UL_HYP_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_UL_HYP_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "up_left_hyp_chipping");
                ho_BL_HYP_CHIPPING.Dispose();
                HOperatorSet.GetDictObject(out ho_BL_HYP_CHIPPING, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_left_hyp_chipping");

                //aa-up
                hv_IS_AA_UP_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "aa_up", out hv_IS_AA_UP_DETECT);
                ho_UP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_UP_CHIPPING_FILTER);
                if ((int)(hv_IS_AA_UP_DETECT) != 0)
                {
                    ho_UP_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_UP_CHIPPING, out ho_UP_CHIPPING_FILTER, (new HTuple("width")).TupleConcat(
                        "height"), "and", (new HTuple(4)).TupleConcat(4), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }
                HOperatorSet.SetDictObject(ho_UP_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "up_filter_chipping");

                //aa-bottom
                hv_IS_AA_BOTTOM_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "aa_bottom", out hv_IS_AA_BOTTOM_DETECT);
                ho_BT_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_BT_CHIPPING_FILTER);
                if ((int)(hv_IS_AA_BOTTOM_DETECT) != 0)
                {
                    ho_BT_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_BT_CHIPPING, out ho_BT_CHIPPING_FILTER, (new HTuple("width")).TupleConcat(
                        "height"), "and", (new HTuple(4)).TupleConcat(4), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }
                HOperatorSet.SetDictObject(ho_BT_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "bottom_filter_chipping");

                //aa-left
                hv_IS_AA_LEFT_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "aa_left", out hv_IS_AA_LEFT_DETECT);
                ho_LEFT_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_LEFT_CHIPPING_FILTER);
                if ((int)(hv_IS_AA_LEFT_DETECT) != 0)
                {
                    ho_LEFT_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_LEFT_CHIPPING, out ho_LEFT_CHIPPING_FILTER, (new HTuple("width")).TupleConcat(
                        "height"), "and", (new HTuple(4)).TupleConcat(4), (new HTuple(9e9)).TupleConcat(
                        9e9));
                }
                HOperatorSet.SetDictObject(ho_LEFT_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "left_filter_chipping");

                //aa-'up_left_hyp_chipping'
                hv_IS_AA_UL_HYP_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "aa_up_left_hyp", out hv_IS_AA_UL_HYP_DETECT);
                ho_UL_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_UL_HYP_CHIPPING_FILTER);
                if ((int)(hv_IS_AA_UL_HYP_DETECT) != 0)
                {
                    ho_UL_HYP_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_UL_HYP_CHIPPING, out ho_UL_HYP_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_UL_HYP_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "up_left_hyp_filter_chipping");

                //aa-'bottom_left_hyp_chipping'
                hv_IS_AA_BL_HYP_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "aa_bottom_left_hyp", out hv_IS_AA_BL_HYP_DETECT);
                ho_BL_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_BL_HYP_CHIPPING_FILTER);
                if ((int)(hv_IS_AA_BL_HYP_DETECT) != 0)
                {
                    ho_BL_HYP_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_BL_HYP_CHIPPING, out ho_BL_HYP_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_BL_HYP_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "bottom_left_hyp_filter_chipping");


                //glass -up-right-hor
                hv_IS_GLASS_UR_HOR_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_hor", out hv_IS_GLASS_UR_HOR_DETECT);
                ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING_FILTER);
                if ((int)(hv_IS_GLASS_UR_HOR_DETECT) != 0)
                {
                    ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_GLASS_UR_HOR_CHIPPING, out ho_GLASS_UR_HOR_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_GLASS_UR_HOR_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "up_right_hor_filter_chipping");

                //glass -up-right-hyp
                hv_IS_GLASS_UR_HYP_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_hyp", out hv_IS_GLASS_UR_HYP_DETECT);
                ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING_FILTER);
                if ((int)(hv_IS_GLASS_UR_HYP_DETECT) != 0)
                {
                    ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_GLASS_UR_HYP_CHIPPING, out ho_GLASS_UR_HYP_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_GLASS_UR_HYP_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "up_right_hyp_filter_chipping");

                //glass -up-right-ver
                hv_IS_GLASS_UR_VER_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "glass_up_right_ver", out hv_IS_GLASS_UR_VER_DETECT);
                ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING_FILTER);
                if ((int)(hv_IS_GLASS_UR_VER_DETECT) != 0)
                {
                    ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_GLASS_UR_VER_CHIPPING, out ho_GLASS_UR_VER_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_GLASS_UR_VER_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "up_right_ver_filter_chipping");

                //glass -bottom-right-hor
                hv_IS_GLASS_BR_HOR_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_hor",
                    out hv_IS_GLASS_BR_HOR_DETECT);
                ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING_FILTER);
                if ((int)(hv_IS_GLASS_BR_HOR_DETECT) != 0)
                {
                    ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_GLASS_BR_HOR_CHIPPING, out ho_GLASS_BR_HOR_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_GLASS_BR_HOR_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "bottom_right_hor_filter_chipping");

                //glass -bottom-right-hyp
                hv_IS_GLASS_BR_HYP_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_hyp",
                    out hv_IS_GLASS_BR_HYP_DETECT);
                ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING_FILTER);
                if ((int)(hv_IS_GLASS_BR_HYP_DETECT) != 0)
                {
                    ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_GLASS_BR_HYP_CHIPPING, out ho_GLASS_BR_HYP_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_GLASS_BR_HYP_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "bottom_right_hyp_filter_chipping");

                //glass -bottom-right-ver
                hv_IS_GLASS_BR_VER_DETECT.Dispose();
                HOperatorSet.GetDictTuple(hv_Is_Detect_Side_Dict, "glass_bottom_right_ver",
                    out hv_IS_GLASS_BR_VER_DETECT);
                ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();
                HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING_FILTER);
                if ((int)(hv_IS_GLASS_BR_VER_DETECT) != 0)
                {
                    ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();
                    HOperatorSet.SelectShape(ho_GLASS_BR_VER_CHIPPING, out ho_GLASS_BR_VER_CHIPPING_FILTER,
                        (new HTuple("width")).TupleConcat("height"), "and", (new HTuple(4)).TupleConcat(
                        4), (new HTuple(9e9)).TupleConcat(9e9));
                }
                HOperatorSet.SetDictObject(ho_GLASS_BR_VER_CHIPPING_FILTER, hv_PANEL_CHIPPING_FILER_Dict,
                    "bottom_right_ver_filter_chipping");



                ho_UP_CHIPPING.Dispose();
                ho_BT_CHIPPING.Dispose();
                ho_LEFT_CHIPPING.Dispose();
                ho_GLASS_UR_HOR_CHIPPING.Dispose();
                ho_GLASS_UR_HYP_CHIPPING.Dispose();
                ho_GLASS_UR_VER_CHIPPING.Dispose();
                ho_GLASS_BR_HOR_CHIPPING.Dispose();
                ho_GLASS_BR_HYP_CHIPPING.Dispose();
                ho_GLASS_BR_VER_CHIPPING.Dispose();
                ho_UL_HYP_CHIPPING.Dispose();
                ho_BL_HYP_CHIPPING.Dispose();
                ho_UP_CHIPPING_FILTER.Dispose();
                ho_BT_CHIPPING_FILTER.Dispose();
                ho_LEFT_CHIPPING_FILTER.Dispose();
                ho_UL_HYP_CHIPPING_FILTER.Dispose();
                ho_BL_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();

                hv_Is_Detect_Side_Dict.Dispose();
                hv_IS_AA_UP_DETECT.Dispose();
                hv_IS_AA_BOTTOM_DETECT.Dispose();
                hv_IS_AA_LEFT_DETECT.Dispose();
                hv_IS_AA_UL_HYP_DETECT.Dispose();
                hv_IS_AA_BL_HYP_DETECT.Dispose();
                hv_IS_GLASS_UR_HOR_DETECT.Dispose();
                hv_IS_GLASS_UR_HYP_DETECT.Dispose();
                hv_IS_GLASS_UR_VER_DETECT.Dispose();
                hv_IS_GLASS_BR_HOR_DETECT.Dispose();
                hv_IS_GLASS_BR_HYP_DETECT.Dispose();
                hv_IS_GLASS_BR_VER_DETECT.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_CHIPPING.Dispose();
                ho_BT_CHIPPING.Dispose();
                ho_LEFT_CHIPPING.Dispose();
                ho_GLASS_UR_HOR_CHIPPING.Dispose();
                ho_GLASS_UR_HYP_CHIPPING.Dispose();
                ho_GLASS_UR_VER_CHIPPING.Dispose();
                ho_GLASS_BR_HOR_CHIPPING.Dispose();
                ho_GLASS_BR_HYP_CHIPPING.Dispose();
                ho_GLASS_BR_VER_CHIPPING.Dispose();
                ho_UL_HYP_CHIPPING.Dispose();
                ho_BL_HYP_CHIPPING.Dispose();
                ho_UP_CHIPPING_FILTER.Dispose();
                ho_BT_CHIPPING_FILTER.Dispose();
                ho_LEFT_CHIPPING_FILTER.Dispose();
                ho_UL_HYP_CHIPPING_FILTER.Dispose();
                ho_BL_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();

                hv_Is_Detect_Side_Dict.Dispose();
                hv_IS_AA_UP_DETECT.Dispose();
                hv_IS_AA_BOTTOM_DETECT.Dispose();
                hv_IS_AA_LEFT_DETECT.Dispose();
                hv_IS_AA_UL_HYP_DETECT.Dispose();
                hv_IS_AA_BL_HYP_DETECT.Dispose();
                hv_IS_GLASS_UR_HOR_DETECT.Dispose();
                hv_IS_GLASS_UR_HYP_DETECT.Dispose();
                hv_IS_GLASS_UR_VER_DETECT.Dispose();
                hv_IS_GLASS_BR_HOR_DETECT.Dispose();
                hv_IS_GLASS_BR_HYP_DETECT.Dispose();
                hv_IS_GLASS_BR_VER_DETECT.Dispose();

                
            }
        }

        public void PANEL_CHIPPING_SHAPE_TRANS(HObject ho_Image, HTuple hv_ParamsDict,
            HTuple hv_PANEL_LINEs_ALL_Dict, out HTuple hv_PANEL_CHIPPING_SHAPE_TRANS_Dict)
        {




            // Local iconic variables 

            HObject ho_UP_CHIPPING_FILTER, ho_BT_CHIPPING_FILTER;
            HObject ho_LEFT_CHIPPING_FILTER, ho_GLASS_UR_HOR_CHIPPING_FILTER;
            HObject ho_GLASS_UR_HYP_CHIPPING_FILTER, ho_GLASS_UR_VER_CHIPPING_FILTER;
            HObject ho_GLASS_BR_HOR_CHIPPING_FILTER, ho_GLASS_BR_HYP_CHIPPING_FILTER;
            HObject ho_GLASS_BR_VER_CHIPPING_FILTER, ho_UL_HYP_CHIPPING_FILTER;
            HObject ho_BL_HYP_CHIPPING_FILTER, ho_UP_CHIPPING_Cont;
            HObject ho_UP_CHIPPING_Smooth, ho_BT_CHIPPING_Cont, ho_BT_CHIPPING_Smooth;
            HObject ho_LEFT_CHIPPING_Cont, ho_LEFT_CHIPPING_Smooth;
            HObject ho_GLASS_UR_HOR_CHIPPING_Cont, ho_GLASS_UR_HOR_CHIPPING_Smooth;
            HObject ho_GLASS_UR_HYP_CHIPPING_Cont, ho_GLASS_UR_HYP_CHIPPING_Smooth;
            HObject ho_GLASS_UR_VER_CHIPPING_Cont, ho_GLASS_UR_VER_CHIPPING_Smooth;
            HObject ho_GLASS_BR_HOR_CHIPPING_Cont, ho_GLASS_BR_HOR_CHIPPING_Smooth;
            HObject ho_GLASS_BR_HYP_CHIPPING_Cont, ho_GLASS_BR_HYP_CHIPPING_Smooth;
            HObject ho_GLASS_BR_VER_CHIPPING_Cont, ho_GLASS_BR_VER_CHIPPING_Smooth;
            HObject ho_UL_HYP_CHIPPING_Cont, ho_UL_HYP_CHIPPING_Smooth;
            HObject ho_BL_HYP_CHIPPING_Cont, ho_BL_HYP_CHIPPING_Smooth;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_UP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_BT_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_LEFT_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_UL_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_BL_HYP_CHIPPING_FILTER);
            HOperatorSet.GenEmptyObj(out ho_UP_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_UP_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_BT_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_BT_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_LEFT_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_LEFT_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_UL_HYP_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_UL_HYP_CHIPPING_Smooth);
            HOperatorSet.GenEmptyObj(out ho_BL_HYP_CHIPPING_Cont);
            HOperatorSet.GenEmptyObj(out ho_BL_HYP_CHIPPING_Smooth);
            hv_PANEL_CHIPPING_SHAPE_TRANS_Dict = new HTuple();
            try
            {
                hv_PANEL_CHIPPING_SHAPE_TRANS_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_CHIPPING_SHAPE_TRANS_Dict);
                hv_PANEL_CHIPPING_SHAPE_TRANS_Dict.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dict, new HTuple(), new HTuple(),
                    out hv_PANEL_CHIPPING_SHAPE_TRANS_Dict);

                ho_UP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_UP_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "up_filter_chipping");
                ho_BT_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_BT_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_filter_chipping");
                ho_LEFT_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_LEFT_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "left_filter_chipping");

                //
                ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_UR_HOR_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "up_right_hor_filter_chipping");
                ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_UR_HYP_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "up_right_hyp_filter_chipping");
                ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_UR_VER_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "up_right_ver_filter_chipping");

                ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_BR_HOR_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_right_hor_filter_chipping");
                ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_BR_HYP_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_right_hyp_filter_chipping");
                ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_GLASS_BR_VER_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_right_ver_filter_chipping");

                ho_UL_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_UL_HYP_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "up_left_hyp_filter_chipping");
                ho_BL_HYP_CHIPPING_FILTER.Dispose();
                HOperatorSet.GetDictObject(out ho_BL_HYP_CHIPPING_FILTER, hv_PANEL_LINEs_ALL_Dict,
                    "bottom_left_hyp_filter_chipping");

                //up
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_chipping')
                ho_UP_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_UP_CHIPPING_FILTER, out ho_UP_CHIPPING_Cont,
                    "border");
                ho_UP_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_UP_CHIPPING_Cont, out ho_UP_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_UP_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "up_xld_chipping");
                //bottom
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_chipping')
                ho_BT_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_BT_CHIPPING_FILTER, out ho_BT_CHIPPING_Cont,
                    "border");
                ho_BT_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_BT_CHIPPING_Cont, out ho_BT_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_BT_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "bottom_xld_chipping");
                //left
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_chipping')
                ho_LEFT_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_LEFT_CHIPPING_FILTER, out ho_LEFT_CHIPPING_Cont,
                    "border");
                ho_LEFT_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_LEFT_CHIPPING_Cont, out ho_LEFT_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_LEFT_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "left_xld_chipping");

                //left
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_chipping')
                ho_LEFT_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_LEFT_CHIPPING_FILTER, out ho_LEFT_CHIPPING_Cont,
                    "border");
                ho_LEFT_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_LEFT_CHIPPING_Cont, out ho_LEFT_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_LEFT_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "left_xld_chipping");

                //glass -up-right-hor
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_right_hor_chipping')
                ho_GLASS_UR_HOR_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_GLASS_UR_HOR_CHIPPING_FILTER, out ho_GLASS_UR_HOR_CHIPPING_Cont,
                    "border");
                ho_GLASS_UR_HOR_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_GLASS_UR_HOR_CHIPPING_Cont, out ho_GLASS_UR_HOR_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_GLASS_UR_HOR_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "up_right_hor_xld_chipping");
                //glass -up-right-hyp
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_right_hyp_chipping')
                ho_GLASS_UR_HYP_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_GLASS_UR_HYP_CHIPPING_FILTER, out ho_GLASS_UR_HYP_CHIPPING_Cont,
                    "border");
                ho_GLASS_UR_HYP_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_GLASS_UR_HYP_CHIPPING_Cont, out ho_GLASS_UR_HYP_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_GLASS_UR_HYP_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "up_right_hyp_xld_chipping");
                //glass -up-right-ver
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_right_ver_chipping')
                ho_GLASS_UR_VER_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_GLASS_UR_VER_CHIPPING_FILTER, out ho_GLASS_UR_VER_CHIPPING_Cont,
                    "border");
                ho_GLASS_UR_VER_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_GLASS_UR_VER_CHIPPING_Cont, out ho_GLASS_UR_VER_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_GLASS_UR_VER_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "up_right_ver_xld_chipping");

                //glass -bottom-right-hor
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'bottom_right_hor_chipping')
                ho_GLASS_BR_HOR_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_GLASS_BR_HOR_CHIPPING_FILTER, out ho_GLASS_BR_HOR_CHIPPING_Cont,
                    "border");
                ho_GLASS_BR_HOR_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_GLASS_BR_HOR_CHIPPING_Cont, out ho_GLASS_BR_HOR_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_GLASS_BR_HOR_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "bottom_right_hor_xld_chipping");
                //glass -bottom-right-hyp
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'bottom_right_hyp_chipping')
                ho_GLASS_BR_HYP_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_GLASS_BR_HYP_CHIPPING_FILTER, out ho_GLASS_BR_HYP_CHIPPING_Cont,
                    "border");
                ho_GLASS_BR_HYP_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_GLASS_BR_HYP_CHIPPING_Cont, out ho_GLASS_BR_HYP_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_GLASS_BR_HYP_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "bottom_right_hyp_xld_chipping");
                //glass -bottom-right-ver
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'bottom_right_ver_chipping')
                ho_GLASS_BR_VER_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_GLASS_BR_VER_CHIPPING_FILTER, out ho_GLASS_BR_VER_CHIPPING_Cont,
                    "border");
                ho_GLASS_BR_VER_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_GLASS_BR_VER_CHIPPING_Cont, out ho_GLASS_BR_VER_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_GLASS_BR_VER_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "bottom_right_ver_xld_chipping");

                //'up_left_hyp_chipping'
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'up_left_hyp_chipping')
                ho_UL_HYP_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_UL_HYP_CHIPPING_FILTER, out ho_UL_HYP_CHIPPING_Cont,
                    "border");
                ho_UL_HYP_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_UL_HYP_CHIPPING_Cont, out ho_UL_HYP_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_UL_HYP_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "up_left_hyp_xld_chipping");
                //'bottom_left_hyp_chipping'
                //remove_dict_key (PANEL_REAL_CHIPPING_FILTER, 'bottom_left_hyp_chipping')
                ho_BL_HYP_CHIPPING_Cont.Dispose();
                HOperatorSet.GenContourRegionXld(ho_BL_HYP_CHIPPING_FILTER, out ho_BL_HYP_CHIPPING_Cont,
                    "border");
                ho_BL_HYP_CHIPPING_Smooth.Dispose();
                HOperatorSet.SmoothContoursXld(ho_BL_HYP_CHIPPING_Cont, out ho_BL_HYP_CHIPPING_Smooth,
                    3);
                HOperatorSet.SetDictObject(ho_BL_HYP_CHIPPING_Smooth, hv_PANEL_CHIPPING_SHAPE_TRANS_Dict,
                    "bottom_left_hyp_xld_chipping");

                ho_UP_CHIPPING_FILTER.Dispose();
                ho_BT_CHIPPING_FILTER.Dispose();
                ho_LEFT_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();
                ho_UL_HYP_CHIPPING_FILTER.Dispose();
                ho_BL_HYP_CHIPPING_FILTER.Dispose();
                ho_UP_CHIPPING_Cont.Dispose();
                ho_UP_CHIPPING_Smooth.Dispose();
                ho_BT_CHIPPING_Cont.Dispose();
                ho_BT_CHIPPING_Smooth.Dispose();
                ho_LEFT_CHIPPING_Cont.Dispose();
                ho_LEFT_CHIPPING_Smooth.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_Cont.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_Smooth.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_Cont.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_Smooth.Dispose();
                ho_GLASS_UR_VER_CHIPPING_Cont.Dispose();
                ho_GLASS_UR_VER_CHIPPING_Smooth.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_Cont.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_Smooth.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_Cont.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_Smooth.Dispose();
                ho_GLASS_BR_VER_CHIPPING_Cont.Dispose();
                ho_GLASS_BR_VER_CHIPPING_Smooth.Dispose();
                ho_UL_HYP_CHIPPING_Cont.Dispose();
                ho_UL_HYP_CHIPPING_Smooth.Dispose();
                ho_BL_HYP_CHIPPING_Cont.Dispose();
                ho_BL_HYP_CHIPPING_Smooth.Dispose();


                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_UP_CHIPPING_FILTER.Dispose();
                ho_BT_CHIPPING_FILTER.Dispose();
                ho_LEFT_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_UR_VER_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_FILTER.Dispose();
                ho_GLASS_BR_VER_CHIPPING_FILTER.Dispose();
                ho_UL_HYP_CHIPPING_FILTER.Dispose();
                ho_BL_HYP_CHIPPING_FILTER.Dispose();
                ho_UP_CHIPPING_Cont.Dispose();
                ho_UP_CHIPPING_Smooth.Dispose();
                ho_BT_CHIPPING_Cont.Dispose();
                ho_BT_CHIPPING_Smooth.Dispose();
                ho_LEFT_CHIPPING_Cont.Dispose();
                ho_LEFT_CHIPPING_Smooth.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_Cont.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_Smooth.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_Cont.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_Smooth.Dispose();
                ho_GLASS_UR_VER_CHIPPING_Cont.Dispose();
                ho_GLASS_UR_VER_CHIPPING_Smooth.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_Cont.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_Smooth.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_Cont.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_Smooth.Dispose();
                ho_GLASS_BR_VER_CHIPPING_Cont.Dispose();
                ho_GLASS_BR_VER_CHIPPING_Smooth.Dispose();
                ho_UL_HYP_CHIPPING_Cont.Dispose();
                ho_UL_HYP_CHIPPING_Smooth.Dispose();
                ho_BL_HYP_CHIPPING_Cont.Dispose();
                ho_BL_HYP_CHIPPING_Smooth.Dispose();


                
            }
        }

        public void PANEL_GLASS_CHIPPING_DETECT(HObject ho_Image, HTuple hv_ParamsDict,
            HTuple hv_PANEL_LINEs_ALL_Dict, out HTuple hv_PANEL_GLASS_CHIPPING_Dict)
        {




            // Local iconic variables 

            HObject ho_GLASS_UR_VER_CHIPPING_REGION, ho_STANDAR_UR_VER_LINE_ALIGN;
            HObject ho_GLASS_UR_HYP_CHIPPING_REGION, ho_STANDAR_UR_HYP_LINE_ALIGN;
            HObject ho_GLASS_UR_HOR_CHIPPING_REGION, ho_STANDAR_UR_HOR_LINE_ALIGN;
            HObject ho_GLASS_BR_VER_CHIPPING_REGION, ho_STANDAR_BR_VER_LINE_ALIGN;
            HObject ho_GLASS_BR_HYP_CHIPPING_REGION, ho_STANDAR_BR_HYP_LINE_ALIGN;
            HObject ho_GLASS_BR_HOR_CHIPPING_REGION, ho_STANDAR_BR_HOR_LINE_ALIGN;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_UR_VER_LINE_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_UR_HYP_LINE_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_UR_HOR_LINE_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_BR_VER_LINE_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_BR_HYP_LINE_ALIGN);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_CHIPPING_REGION);
            HOperatorSet.GenEmptyObj(out ho_STANDAR_BR_HOR_LINE_ALIGN);
            hv_PANEL_GLASS_CHIPPING_Dict = new HTuple();
            try
            {
                hv_PANEL_GLASS_CHIPPING_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_GLASS_CHIPPING_Dict);
                hv_PANEL_GLASS_CHIPPING_Dict.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dict, new HTuple(), new HTuple(),
                    out hv_PANEL_GLASS_CHIPPING_Dict);

                //* 右上玻璃
                //垂直
                ho_GLASS_UR_VER_CHIPPING_REGION.Dispose(); ho_STANDAR_UR_VER_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_UR_VER_CHIPPING_REGION, out ho_STANDAR_UR_VER_LINE_ALIGN,
                    hv_ParamsDict, "up_right_ver", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_UR_VER_CHIPPING_REGION, hv_PANEL_GLASS_CHIPPING_Dict,
                    "up_right_ver_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_UR_VER_LINE_ALIGN, hv_PANEL_GLASS_CHIPPING_Dict,
                    "up_right_ver_edge1");
                //斜邊
                ho_GLASS_UR_HYP_CHIPPING_REGION.Dispose(); ho_STANDAR_UR_HYP_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_UR_HYP_CHIPPING_REGION, out ho_STANDAR_UR_HYP_LINE_ALIGN,
                    hv_ParamsDict, "up_right_hyp", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_UR_HYP_CHIPPING_REGION, hv_PANEL_GLASS_CHIPPING_Dict,
                    "up_right_hyp_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_UR_HYP_LINE_ALIGN, hv_PANEL_GLASS_CHIPPING_Dict,
                    "up_right_hyp_edge1");

                //水平
                ho_GLASS_UR_HOR_CHIPPING_REGION.Dispose(); ho_STANDAR_UR_HOR_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_UR_HOR_CHIPPING_REGION, out ho_STANDAR_UR_HOR_LINE_ALIGN,
                    hv_ParamsDict, "up_right_hor", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_UR_HOR_CHIPPING_REGION, hv_PANEL_GLASS_CHIPPING_Dict,
                    "up_right_hor_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_UR_HOR_LINE_ALIGN, hv_PANEL_GLASS_CHIPPING_Dict,
                    "up_right_hor_edge1");

                //* 右下玻璃
                //垂直
                ho_GLASS_BR_VER_CHIPPING_REGION.Dispose(); ho_STANDAR_BR_VER_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_BR_VER_CHIPPING_REGION, out ho_STANDAR_BR_VER_LINE_ALIGN,
                    hv_ParamsDict, "bottom_right_ver", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_BR_VER_CHIPPING_REGION, hv_PANEL_GLASS_CHIPPING_Dict,
                    "bottom_right_ver_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_BR_VER_LINE_ALIGN, hv_PANEL_GLASS_CHIPPING_Dict,
                    "bottom_right_ver_edge1");
                //斜邊
                ho_GLASS_BR_HYP_CHIPPING_REGION.Dispose(); ho_STANDAR_BR_HYP_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_BR_HYP_CHIPPING_REGION, out ho_STANDAR_BR_HYP_LINE_ALIGN,
                    hv_ParamsDict, "bottom_right_hyp", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_BR_HYP_CHIPPING_REGION, hv_PANEL_GLASS_CHIPPING_Dict,
                    "bottom_right_hyp_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_BR_HYP_LINE_ALIGN, hv_PANEL_GLASS_CHIPPING_Dict,
                    "bottom_right_hyp_edge1");

                //水平
                ho_GLASS_BR_HOR_CHIPPING_REGION.Dispose(); ho_STANDAR_BR_HOR_LINE_ALIGN.Dispose();
                GLASS_CHIPPING_DETECT(ho_Image, out ho_GLASS_BR_HOR_CHIPPING_REGION, out ho_STANDAR_BR_HOR_LINE_ALIGN,
                    hv_ParamsDict, "bottom_right_hor", hv_PANEL_LINEs_ALL_Dict);
                HOperatorSet.SetDictObject(ho_GLASS_BR_HOR_CHIPPING_REGION, hv_PANEL_GLASS_CHIPPING_Dict,
                    "bottom_right_hor_chipping");
                HOperatorSet.SetDictObject(ho_STANDAR_BR_HOR_LINE_ALIGN, hv_PANEL_GLASS_CHIPPING_Dict,
                    "bottom_right_hor_edge1");


                ho_GLASS_UR_VER_CHIPPING_REGION.Dispose();
                ho_STANDAR_UR_VER_LINE_ALIGN.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_UR_HYP_LINE_ALIGN.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_REGION.Dispose();
                ho_STANDAR_UR_HOR_LINE_ALIGN.Dispose();
                ho_GLASS_BR_VER_CHIPPING_REGION.Dispose();
                ho_STANDAR_BR_VER_LINE_ALIGN.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_BR_HYP_LINE_ALIGN.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_REGION.Dispose();
                ho_STANDAR_BR_HOR_LINE_ALIGN.Dispose();


                return;


            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_GLASS_UR_VER_CHIPPING_REGION.Dispose();
                ho_STANDAR_UR_VER_LINE_ALIGN.Dispose();
                ho_GLASS_UR_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_UR_HYP_LINE_ALIGN.Dispose();
                ho_GLASS_UR_HOR_CHIPPING_REGION.Dispose();
                ho_STANDAR_UR_HOR_LINE_ALIGN.Dispose();
                ho_GLASS_BR_VER_CHIPPING_REGION.Dispose();
                ho_STANDAR_BR_VER_LINE_ALIGN.Dispose();
                ho_GLASS_BR_HYP_CHIPPING_REGION.Dispose();
                ho_STANDAR_BR_HYP_LINE_ALIGN.Dispose();
                ho_GLASS_BR_HOR_CHIPPING_REGION.Dispose();
                ho_STANDAR_BR_HOR_LINE_ALIGN.Dispose();


                
            }
        }

        public void PANEL_GLASS_METROLGY_EDGE1_ALL(HObject ho_Image, HObject ho_PANEL_COF_XLD,
            HTuple hv_ParamsDict, HTuple hv_PANEL_LINEs_ALL_Dcit, HTuple hv_HYPInDist, out HTuple hv_PANEL_GLASS_LINEs_ALL_Dcit)
        {




            // Local iconic variables 

            HObject ho_RIGHT_EDGE3, ho_PANEL_COF_REGION;
            HObject ho_COF_first_REGION, ho_Cross, ho_UR_VER_edge1_MTG_INIT_LINE;
            HObject ho_GLASS_UR_VER_edge1_MTG_RST_Xld, ho_COF_last_REGION;
            HObject ho_BR_VER_edge1_MTG_INIT_LINE, ho_GLASS_BR_VER_edge1_MTG_RST_Xld;
            HObject ho_UP_EDGE1 = null, ho_GLASS_UR_HOR_edge1_MTG_RST_Xld = null;
            HObject ho_BT_EDGE1 = null, ho_GLASS_BR_HOR_edge1_MTG_RST_Xld = null;
            HObject ho_UR_HYP_INI_Xld = null, ho_UR_HYP_INI_LINE = null;
            HObject ho_GLASS_UR_HYP_edge1_MTG_RST_Xld = null, ho_UR_Ver_HYP_Edge1 = null;
            HObject ho_BR_HYP_INI_Xld = null, ho_BR_HYP_INI_LINE = null;
            HObject ho_GLASS_BR_HYP_edge1_MTG_RST_Xld = null, ho_BR_Ver_HYP_Edge1 = null;

            // Local control variables 

            HTuple hv_ProductSpecDict = new HTuple(), hv_glass_width = new HTuple();
            HTuple hv_GLASS_Width = new HTuple(), hv_re3_Row = new HTuple();
            HTuple hv_re3_Col = new HTuple(), hv_re3_sidx = new HTuple();
            HTuple hv_BeginRowUR = new HTuple(), hv_BeginColUR = new HTuple();
            HTuple hv__COF1UL_val = new HTuple(), hv_EndRowUR = new HTuple();
            HTuple hv_EndColUR = new HTuple(), hv_IsOverlapping = new HTuple();
            HTuple hv_UR_VER_edge1_MtgOBjParamDcit = new HTuple();
            HTuple hv_UR_VER_edge1_MtgParamDcit = new HTuple(), hv_is_glass_up_right_ver_edge1_exist_tuple = new HTuple();
            HTuple hv_MTG_Number = new HTuple(), hv_is_glass_up_right_hyp_edge1_exist_tuple = new HTuple();
            HTuple hv_is_glass_up_right_hor_edge1_exist_tuple = new HTuple();
            HTuple hv_sidx = new HTuple(), hv_COF_Num = new HTuple();
            HTuple hv__COF1BR_val = new HTuple(), hv_BeginRowBR = new HTuple();
            HTuple hv_BeginColBR = new HTuple(), hv_EndRowBR = new HTuple();
            HTuple hv_EndColBR = new HTuple(), hv_BR_VER_edge1_MtgOBjParamDcit = new HTuple();
            HTuple hv_BR_VER_edge1_MtgParamDcit = new HTuple(), hv_is_glass_bottom_right_ver_edge1_exist_tuple = new HTuple();
            HTuple hv_is_glass_bottom_right_hyp_edge1_exist_tuple = new HTuple();
            HTuple hv_is_glass_bottom_right_hor_edge1_exist_tuple = new HTuple();
            HTuple hv_UP_RowBeginH = new HTuple(), hv_UP_ColBeginH = new HTuple();
            HTuple hv_UP_RowEndH = new HTuple(), hv_UP_ColEndH = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            HTuple hv_UR_RowV = new HTuple(), hv_UR_ColV = new HTuple();
            HTuple hv_UR_HYP_INI_Len = new HTuple(), hv_Nr2 = new HTuple();
            HTuple hv_Nc2 = new HTuple(), hv_Dist2 = new HTuple();
            HTuple hv_iRow = new HTuple(), hv_iColumn = new HTuple();
            HTuple hv_HomMat2D = new HTuple(), hv_UR_HYP_edge1_MtgOBjParamDcit = new HTuple();
            HTuple hv_UR_HYP_edge1_MtgParamDcit = new HTuple(), hv_UR_RowHYP = new HTuple();
            HTuple hv_UR_ColHYP = new HTuple(), hv_UR_iRowEnd = new HTuple();
            HTuple hv_UR_iColumnEnd = new HTuple(), hv_UR_HOR_Len = new HTuple();
            HTuple hv_UR_iRowBegin = new HTuple(), hv_UR_iColBegin = new HTuple();
            HTuple hv_BR_HYP_INI_Len = new HTuple(), hv_BR_RowV = new HTuple();
            HTuple hv_BR_ColV = new HTuple(), hv_BT_RowBeginH = new HTuple();
            HTuple hv_BT_ColBeginH = new HTuple(), hv_BT_RowEndH = new HTuple();
            HTuple hv_BT_ColEndH = new HTuple(), hv_IsOverlapping1 = new HTuple();
            HTuple hv_BR_HYP_edge1_MtgOBjParamDcit = new HTuple();
            HTuple hv_BR_HYP_edge1_MtgParamDcit = new HTuple(), hv_BR_RowHYP = new HTuple();
            HTuple hv_BR_ColHYP = new HTuple(), hv_BR_iRowBegin = new HTuple();
            HTuple hv_BR_iColumnBegin = new HTuple(), hv_BR_RowBeginH = new HTuple();
            HTuple hv_BR_ColBeginH = new HTuple(), hv_BR_RowEndH = new HTuple();
            HTuple hv_BR_ColEndH = new HTuple(), hv_BR_HOR_Len = new HTuple();
            HTuple hv_BR_iRowEnd = new HTuple(), hv_BR_iColEnd = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_RIGHT_EDGE3);
            HOperatorSet.GenEmptyObj(out ho_PANEL_COF_REGION);
            HOperatorSet.GenEmptyObj(out ho_COF_first_REGION);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_UR_VER_edge1_MTG_INIT_LINE);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_VER_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_COF_last_REGION);
            HOperatorSet.GenEmptyObj(out ho_BR_VER_edge1_MTG_INIT_LINE);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_VER_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_UP_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HOR_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_BT_EDGE1);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HOR_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_UR_HYP_INI_Xld);
            HOperatorSet.GenEmptyObj(out ho_UR_HYP_INI_LINE);
            HOperatorSet.GenEmptyObj(out ho_GLASS_UR_HYP_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_UR_Ver_HYP_Edge1);
            HOperatorSet.GenEmptyObj(out ho_BR_HYP_INI_Xld);
            HOperatorSet.GenEmptyObj(out ho_BR_HYP_INI_LINE);
            HOperatorSet.GenEmptyObj(out ho_GLASS_BR_HYP_edge1_MTG_RST_Xld);
            HOperatorSet.GenEmptyObj(out ho_BR_Ver_HYP_Edge1);
            hv_PANEL_GLASS_LINEs_ALL_Dcit = new HTuple();
            try
            {
                hv_PANEL_GLASS_LINEs_ALL_Dcit.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_GLASS_LINEs_ALL_Dcit);
                hv_PANEL_GLASS_LINEs_ALL_Dcit.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dcit, new HTuple(), new HTuple(),
                    out hv_PANEL_GLASS_LINEs_ALL_Dcit);

                hv_ProductSpecDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "ProductSpecDict", out hv_ProductSpecDict);
                hv_glass_width.Dispose();
                HOperatorSet.GetDictTuple(hv_ProductSpecDict, "glass_width", out hv_glass_width);

                hv_GLASS_Width.Dispose();
                hv_GLASS_Width = new HTuple(hv_glass_width);

                //* 取得擬合初始線
                //PANEL edge3 線
                ho_RIGHT_EDGE3.Dispose();
                HOperatorSet.GetDictObject(out ho_RIGHT_EDGE3, hv_PANEL_LINEs_ALL_Dcit, "right_edge3");
                hv_re3_Row.Dispose(); hv_re3_Col.Dispose();
                HOperatorSet.GetContourXld(ho_RIGHT_EDGE3, out hv_re3_Row, out hv_re3_Col);
                hv_re3_sidx.Dispose();
                HOperatorSet.TupleSortIndex(hv_re3_Row, out hv_re3_sidx);
                hv_BeginRowUR.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginRowUR = hv_re3_Row.TupleSelect(
                        hv_re3_sidx.TupleSelect(0));
                }
                hv_BeginColUR.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginColUR = hv_re3_Col.TupleSelect(
                        hv_re3_sidx.TupleSelect(0));
                }

                //** 右上導角垂直線
                //選擇 第一個 cof region
                ho_PANEL_COF_REGION.Dispose();
                HOperatorSet.GenRegionContourXld(ho_PANEL_COF_XLD, out ho_PANEL_COF_REGION,
                    "filled");
                ho_COF_first_REGION.Dispose();
                HOperatorSet.SelectObj(ho_PANEL_COF_REGION, out ho_COF_first_REGION, 1);
                hv__COF1UL_val.Dispose();
                HOperatorSet.RegionFeatures(ho_COF_first_REGION, (new HTuple("row1")).TupleConcat(
                    "column1"), out hv__COF1UL_val);
                //初始線的終止點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndRowUR.Dispose(); hv_EndColUR.Dispose(); hv_IsOverlapping.Dispose();
                    HOperatorSet.IntersectionLineContourXld(ho_RIGHT_EDGE3, hv__COF1UL_val.TupleSelect(
                        0), (hv__COF1UL_val.TupleSelect(1)) - (hv_GLASS_Width + 50), hv__COF1UL_val.TupleSelect(
                        0), hv__COF1UL_val.TupleSelect(1), out hv_EndRowUR, out hv_EndColUR, out hv_IsOverlapping);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_EndRowUR, hv_EndColUR, 6,
                        (new HTuple(45)).TupleRad());
                }

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_UR_VER_edge1_MTG_INIT_LINE.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_UR_VER_edge1_MTG_INIT_LINE, hv_BeginRowUR.TupleConcat(
                        hv_EndRowUR), ((hv_BeginColUR + hv_GLASS_Width)).TupleConcat(hv_EndColUR + hv_GLASS_Width));
                }

                //擬合方向
                //1.玻璃垂直線 有 過透 的 問題，meas_thr 不能設太高
                hv_UR_VER_edge1_MtgOBjParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_UR_VER_edge1_MtgOBjParamDcit);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1",
                    "true");
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgOBjParamDcit, "mtg_dir", "right_to_left");
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgOBjParamDcit, "column_offset",
                    0);

                hv_UR_VER_edge1_MtgParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_UR_VER_edge1_MtgParamDcit);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "MeasureLength1", 35);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "MeasureLength2", 5);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "MeasureThreshold",
                    5);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "min_score", 0.45);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "measure_transition",
                    "positive");
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "measure_distance",
                    7);
                HOperatorSet.SetDictTuple(hv_UR_VER_edge1_MtgParamDcit, "distance_threshold",
                    3.5);

                ho_GLASS_UR_VER_edge1_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_UR_VER_edge1_MTG_INIT_LINE, out ho_GLASS_UR_VER_edge1_MTG_RST_Xld,
                    hv_UR_VER_edge1_MtgOBjParamDcit, hv_UR_VER_edge1_MtgParamDcit);
                hv_is_glass_up_right_ver_edge1_exist_tuple.Dispose();
                hv_is_glass_up_right_ver_edge1_exist_tuple = 1;
                hv_MTG_Number.Dispose();
                HOperatorSet.CountObj(ho_GLASS_UR_VER_edge1_MTG_RST_Xld, out hv_MTG_Number);
                if ((int)(new HTuple(hv_MTG_Number.TupleEqual(0))) != 0)
                {
                    hv_is_glass_up_right_ver_edge1_exist_tuple.Dispose();
                    hv_is_glass_up_right_ver_edge1_exist_tuple = 0;
                    hv_is_glass_up_right_hyp_edge1_exist_tuple.Dispose();
                    hv_is_glass_up_right_hyp_edge1_exist_tuple = 0;
                    hv_is_glass_up_right_hor_edge1_exist_tuple.Dispose();
                    hv_is_glass_up_right_hor_edge1_exist_tuple = 0;
                    //1. 找不到 垂直邊 以 初始線代替
                    //2. 沒有找到 垂直線 則是極大的缺口，則也不需擬合 斜邊 和 水平邊
                    //3. 在 檢查缺口 的函數，再把 垂直線 轉成 矩形 當缺口
                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_ver_edge1_exist_tuple",
                        hv_is_glass_up_right_ver_edge1_exist_tuple);
                    HOperatorSet.SetDictObject(ho_UR_VER_edge1_MTG_INIT_LINE, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                        "up_right_ver_edge1");

                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_hyp_edge1_exist_tuple",
                        hv_is_glass_up_right_hyp_edge1_exist_tuple);
                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_hor_edge1_exist_tuple",
                        hv_is_glass_up_right_hor_edge1_exist_tuple);
                }
                else
                {
                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_ver_edge1_exist_tuple",
                        hv_is_glass_up_right_ver_edge1_exist_tuple);
                    HOperatorSet.SetDictObject(ho_GLASS_UR_VER_edge1_MTG_RST_Xld, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                        "up_right_ver_edge1");
                }

                //往上延伸
                //[BeginRowUR,EndRowUR], [BeginColUR+GlassWidth,EndColUR+GlassWidth]
                //get_contour_xld (GLASS_UR_VER_edge1_MTG_RST_Xld, Row, Col)
                //tuple_sort_index (Row, sidx)
                //gen_contour_polygon_xld (EXTEND_Ref, [BeginRowUR,BeginRowUR], [Col[sidx[0]]-20,Col[sidx[0]]+20])
                //intersection_lines (Row[0], Col[0], Row[1], Col[1], BeginRowUR, Col[sidx[0]]-20, BeginRowUR, Col[sidx[0]]+20, iROW, iCOL, IsOverlapping)

                //LINE_EXTEND_POLYGEN (GLASS_UR_VER_edge1_MTG_RST_Xld, GLASS_UR_VER_edge1_MTG_RST_EXTEND_Xld, 'up_to_down', 'up', iROW, iCOL, ROWsExtend, COLsExtend)
                //set_dict_object (GLASS_UR_VER_edge1_MTG_RST_EXTEND_Xld, PANEL_GLASS_LINEs_ALL_Dcit, 'up_right_ver_edge1')

                //** 右下導角垂直線
                //選擇 最後的 cof region
                hv_COF_Num.Dispose();
                HOperatorSet.CountObj(ho_PANEL_COF_REGION, out hv_COF_Num);
                ho_COF_last_REGION.Dispose();
                HOperatorSet.SelectObj(ho_PANEL_COF_REGION, out ho_COF_last_REGION, hv_COF_Num);
                hv__COF1BR_val.Dispose();
                HOperatorSet.RegionFeatures(ho_COF_last_REGION, (new HTuple("row2")).TupleConcat(
                    "column2"), out hv__COF1BR_val);
                //初始線的啟點
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginRowBR.Dispose(); hv_BeginColBR.Dispose(); hv_IsOverlapping.Dispose();
                    HOperatorSet.IntersectionLineContourXld(ho_RIGHT_EDGE3, hv__COF1BR_val.TupleSelect(
                        0), (hv__COF1BR_val.TupleSelect(1)) - (hv_GLASS_Width + 50), hv__COF1BR_val.TupleSelect(
                        0), hv__COF1BR_val.TupleSelect(1), out hv_BeginRowBR, out hv_BeginColBR,
                        out hv_IsOverlapping);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_BeginRowBR, hv_BeginColBR,
                        6, (new HTuple(45)).TupleRad());
                }

                hv_EndRowBR.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndRowBR = hv_re3_Row.TupleSelect(
                        (new HTuple(hv_re3_Row.TupleLength())) - 1);
                }
                hv_EndColBR.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndColBR = hv_re3_Col.TupleSelect(
                        (new HTuple(hv_re3_Col.TupleLength())) - 1);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_BR_VER_edge1_MTG_INIT_LINE.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_BR_VER_edge1_MTG_INIT_LINE, hv_BeginRowBR.TupleConcat(
                        hv_EndRowBR), ((hv_BeginColBR + hv_GLASS_Width)).TupleConcat(hv_EndColBR + hv_GLASS_Width));
                }

                //擬合方向
                //1.玻璃垂直線 有 過透 的 問題，meas_thr 不能設太高
                hv_BR_VER_edge1_MtgOBjParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_BR_VER_edge1_MtgOBjParamDcit);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1",
                    "true");
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgOBjParamDcit, "line_dir", "vertical");
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgOBjParamDcit, "mtg_dir", "right_to_left");
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgOBjParamDcit, "column_offset",
                    0);

                hv_BR_VER_edge1_MtgParamDcit.Dispose();
                HOperatorSet.CreateDict(out hv_BR_VER_edge1_MtgParamDcit);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "MeasureLength1", 35);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "MeasureLength2", 5);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "MeasureSigma", 0.45);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "MeasureThreshold",
                    5);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "min_score", 0.45);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "measure_transition",
                    "positive");
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "measure_select", "first");
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "measure_distance",
                    7);
                HOperatorSet.SetDictTuple(hv_BR_VER_edge1_MtgParamDcit, "distance_threshold",
                    3.5);

                ho_GLASS_BR_VER_edge1_MTG_RST_Xld.Dispose();
                PANEL_METROLGY_MULTI_LINES(ho_Image, ho_BR_VER_edge1_MTG_INIT_LINE, out ho_GLASS_BR_VER_edge1_MTG_RST_Xld,
                    hv_BR_VER_edge1_MtgOBjParamDcit, hv_BR_VER_edge1_MtgParamDcit);

                hv_is_glass_bottom_right_ver_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_right_ver_edge1_exist_tuple = 1;
                hv_MTG_Number.Dispose();
                HOperatorSet.CountObj(ho_GLASS_BR_VER_edge1_MTG_RST_Xld, out hv_MTG_Number);
                if ((int)(new HTuple(hv_MTG_Number.TupleEqual(0))) != 0)
                {
                    hv_is_glass_bottom_right_ver_edge1_exist_tuple.Dispose();
                    hv_is_glass_bottom_right_ver_edge1_exist_tuple = 0;
                    hv_is_glass_bottom_right_hyp_edge1_exist_tuple.Dispose();
                    hv_is_glass_bottom_right_hyp_edge1_exist_tuple = 0;
                    hv_is_glass_bottom_right_hor_edge1_exist_tuple.Dispose();
                    hv_is_glass_bottom_right_hor_edge1_exist_tuple = 0;
                    //1. 找不到 垂直邊 以 初始線代替
                    //2. 沒有找到 垂直線 則是極大的缺口，則也不需擬合 斜邊 和 水平邊
                    //3. 在 檢查缺口 的函數，再把 垂直線 轉成 矩形 當缺口
                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_ver_edge1_exist_tuple",
                        hv_is_glass_bottom_right_ver_edge1_exist_tuple);
                    HOperatorSet.SetDictObject(ho_BR_VER_edge1_MTG_INIT_LINE, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                        "bottom_right_ver_edge1");

                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_hyp_edge1_exist_tuple",
                        hv_is_glass_bottom_right_hyp_edge1_exist_tuple);
                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_hor_edge1_exist_tuple",
                        hv_is_glass_bottom_right_hor_edge1_exist_tuple);
                }
                else
                {
                    HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_ver_edge1_exist_tuple",
                        hv_is_glass_bottom_right_ver_edge1_exist_tuple);
                    HOperatorSet.SetDictObject(ho_GLASS_BR_VER_edge1_MTG_RST_Xld, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                        "bottom_right_ver_edge1");
                }

                //往下延伸
                //[BeginRowUR,EndRowUR], [BeginColUR+GlassWidth,EndColUR+GlassWidth]
                //get_contour_xld (GLASS_BR_VER_edge1_MTG_RST_Xld, Row, Col)
                //tuple_sort_index (Row, sidx)
                //gen_contour_polygon_xld (EXTEND_Ref, [EndRowBR,EndRowBR], [Col[sidx[0]]-20,Col[sidx[0]]+20])
                //intersection_lines (Row[0], Col[0], Row[1], Col[1], BeginRowUR, Col[sidx[0]]-20, BeginRowUR, Col[sidx[0]]+20, iROW, iCOL, IsOverlapping)

                //LINE_EXTEND_POLYGEN (GLASS_UR_VER_edge1_MTG_RST_Xld, GLASS_UR_VER_edge1_MTG_RST_EXTEND_Xld, 'up_to_down', 'up', iROW, iCOL, ROWsExtend, COLsExtend)
                //set_dict_object (GLASS_UR_VER_edge1_MTG_RST_EXTEND_Xld, PANEL_GLASS_LINEs_ALL_Dcit, 'up_right_ver_edge1')

                //**擬合 右上角 水平線
                //(該導角水平線沒有強健性，若有缺口，可能擬合不到)
                //上 edge1 擬合線座標
                //get_dict_object (UP_EDGE1, PANEL_LINEs_ALL_Dcit, 'up_edge1')
                //fit_line_contour_xld (UP_EDGE1, 'tukey', -1, 0, 5, 2, UP_RowBeginH, UP_ColBeginH, UP_RowEndH, UP_ColEndH, Nr, Nc, Dist)
                //get_contour_xld (GLASS_UR_VER_edge1_MTG_RST_Xld, UR_RowV, UR_ColV)
                //intersection_lines (UP_RowBeginH, UP_ColBeginH, UP_RowEndH, UP_ColEndH, UR_RowV[0], UR_ColV[0], UR_RowV[1], UR_ColV[1], HYP_UR_iRow, HYP_UR_iCol, IsOverlapping)


                //get_dict_object (UP_EDGE1, PANEL_LINEs_ALL_Dcit, 'up_edge1')
                //get_contour_xld (UP_EDGE1, ue1_Row, ue1_Col)
                //tuple_sort_index (ue1_Col, ue1sidx)
                //BeginRowUR := ue1_Row[ue1sidx[|ue1sidx|-1]]
                //BeginColUR := re3_Col[re3_sidx[0]]
                //拿玻璃右側當 擬合線 的 終止點
                //get_contour_xld (GLASS_BR_VER_edge1_MTG_RST_Xld, RowUR, ColUR)
                //tuple_sort_index (RowUR, ursidx)
                //EndRowUR := BeginRowUR
                //EndColUR := ColUR[ursidx[0]]-15
                //gen_contour_polygon_xld (UR_HOR_edge1_MTG_INIT_LINE, [BeginRowUR,EndRowUR], [BeginColUR+6,EndColUR])

                //擬合方向
                //create_dict (UR_HOR_edge1_MtgOBjParamDcit)
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'IS_MTG_EDGE1', 'true')
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'line_dir', 'horizontal')
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'mtg_dir', 'up_to_down')
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'column_offset', 0)

                //create_dict (UR_HOR_edge1_MtgParamDcit)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureLength1', 5)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureLength2', 3)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureSigma', 0.45)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureThreshold', 15)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'min_score', 0.45)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'measure_transition', 'positive')
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'measure_select', 'first')
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'measure_distance', 3)

                //PANEL_METROLGY_MULTI_LINES (Image, UR_HOR_edge1_MTG_INIT_LINE, GLASS_UR_HOR_edge1_MTG_RST_Xld, UR_HOR_edge1_MtgOBjParamDcit, UR_HOR_edge1_MtgParamDcit)
                //set_dict_object (GLASS_UR_HOR_edge1_MTG_RST_Xld, PANEL_GLASS_LINEs_ALL_Dcit, 'up_right_hor_edge1')


                //**擬合 右下角 水平線
                //(該導角水平線沒有強健性，若有缺口，可能擬合不到)
                //get_dict_object (BT_EDGE1, PANEL_LINEs_ALL_Dcit, 'bottom_edge1')
                //get_contour_xld (BT_EDGE1, be1_Row, be1_Col)
                //tuple_sort_index (be1_Col, be1sidx)
                //BeginRowBR := be1_Row[be1sidx[|be1sidx|-1]]
                //BeginColBR := re3_Col[re3_sidx[0]]
                //拿玻璃右側當 擬合線 的 終止點
                //get_contour_xld (GLASS_BR_VER_edge1_MTG_RST_Xld, RowBR, ColBR)
                //tuple_sort_index (RowUR, ursidx)
                //EndRowBR := BeginRowBR
                //EndColBR := ColBR[ursidx[|ursidx|-1]]-8
                //gen_contour_polygon_xld (BR_HOR_edge1_MTG_INIT_LINE, [BeginRowBR,EndRowBR], [BeginColBR+6,EndColBR])

                //擬合方向
                //create_dict (BR_HOR_edge1_MtgOBjParamDcit)
                //set_dict_tuple (BR_HOR_edge1_MtgOBjParamDcit, 'IS_MTG_EDGE1', 'true')
                //set_dict_tuple (BR_HOR_edge1_MtgOBjParamDcit, 'line_dir', 'horizontal')
                //set_dict_tuple (BR_HOR_edge1_MtgOBjParamDcit, 'mtg_dir', 'down_to_up')
                //set_dict_tuple (BR_HOR_edge1_MtgOBjParamDcit, 'column_offset', 0)

                //create_dict (BR_HOR_edge1_MtgParamDcit)
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'MeasureLength1', 5)
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'MeasureLength2', 3)
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'MeasureSigma', 0.45)
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'MeasureThreshold', 15)
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'min_score', 0.45)
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'measure_transition', 'positive')
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'measure_select', 'first')
                //set_dict_tuple (BR_HOR_edge1_MtgParamDcit, 'measure_distance', 3)

                //PANEL_METROLGY_MULTI_LINES (Image, BR_HOR_edge1_MTG_INIT_LINE, GLASS_BR_HOR_edge1_MTG_RST_Xld, BR_HOR_edge1_MtgOBjParamDcit, BR_HOR_edge1_MtgParamDcit)
                //set_dict_object (GLASS_BR_HOR_edge1_MTG_RST_Xld, PANEL_GLASS_LINEs_ALL_Dcit, 'bottom_right_hor_edge1')


                //** 擬合 右上導角 斜邊
                //預設斜邊半長度
                if ((int)(new HTuple(hv_is_glass_up_right_ver_edge1_exist_tuple.TupleEqual(
                    1))) != 0)
                {
                    hv_UR_HYP_INI_Len.Dispose();
                    hv_UR_HYP_INI_Len = 11;
                    hv_UR_RowV.Dispose(); hv_UR_ColV.Dispose();
                    HOperatorSet.GetContourXld(ho_GLASS_UR_VER_edge1_MTG_RST_Xld, out hv_UR_RowV,
                        out hv_UR_ColV);
                    ho_UP_EDGE1.Dispose();
                    HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "up_edge1");
                    hv_UP_RowBeginH.Dispose(); hv_UP_ColBeginH.Dispose(); hv_UP_RowEndH.Dispose(); hv_UP_ColEndH.Dispose(); hv_Nr2.Dispose(); hv_Nc2.Dispose(); hv_Dist2.Dispose();
                    HOperatorSet.FitLineContourXld(ho_UP_EDGE1, "tukey", -1, 0, 5, 2, out hv_UP_RowBeginH,
                        out hv_UP_ColBeginH, out hv_UP_RowEndH, out hv_UP_ColEndH, out hv_Nr2,
                        out hv_Nc2, out hv_Dist2);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_iRow.Dispose(); hv_iColumn.Dispose(); hv_IsOverlapping.Dispose();
                        HOperatorSet.IntersectionLines(hv_UR_RowV.TupleSelect(0), hv_UR_ColV.TupleSelect(
                            0), hv_UR_RowV.TupleSelect(1), hv_UR_ColV.TupleSelect(1), hv_UP_RowBeginH,
                            hv_UP_ColBeginH, hv_UP_RowEndH, hv_UP_ColEndH, out hv_iRow, out hv_iColumn,
                            out hv_IsOverlapping);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_UR_HYP_INI_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_UR_HYP_INI_Xld, hv_iRow.TupleConcat(
                            hv_iRow), ((hv_iColumn - hv_UR_HYP_INI_Len)).TupleConcat(hv_iColumn + hv_UR_HYP_INI_Len));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2D.Dispose();
                        HOperatorSet.VectorAngleToRigid(hv_iRow, hv_iColumn, (new HTuple(0)).TupleRad()
                            , hv_iRow, hv_iColumn, (new HTuple(-45)).TupleRad(), out hv_HomMat2D);
                    }
                    ho_UR_HYP_INI_LINE.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_UR_HYP_INI_Xld, out ho_UR_HYP_INI_LINE,
                        hv_HomMat2D);
                    //右上斜邊
                    hv_UR_HYP_edge1_MtgOBjParamDcit.Dispose();
                    HOperatorSet.CreateDict(out hv_UR_HYP_edge1_MtgOBjParamDcit);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1",
                        "true");
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgOBjParamDcit, "line_dir", "horizontal");
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgOBjParamDcit, "mtg_dir", "up_to_down");
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgOBjParamDcit, "column_offset",
                        0);

                    hv_UR_HYP_edge1_MtgParamDcit.Dispose();
                    HOperatorSet.CreateDict(out hv_UR_HYP_edge1_MtgParamDcit);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "MeasureLength1",
                        25);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "MeasureLength2",
                        3);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "MeasureSigma", 0.45);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "MeasureThreshold",
                        10);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "min_score", 0.45);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "measure_transition",
                        "positive");
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "measure_select",
                        "first");
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "measure_distance",
                        3);
                    HOperatorSet.SetDictTuple(hv_UR_HYP_edge1_MtgParamDcit, "distance_threshold",
                        3.5);

                    ho_GLASS_UR_HYP_edge1_MTG_RST_Xld.Dispose();
                    PANEL_METROLGY_MULTI_LINES(ho_Image, ho_UR_HYP_INI_LINE, out ho_GLASS_UR_HYP_edge1_MTG_RST_Xld,
                        hv_UR_HYP_edge1_MtgOBjParamDcit, hv_UR_HYP_edge1_MtgParamDcit);
                    hv_is_glass_up_right_hyp_edge1_exist_tuple.Dispose();
                    hv_is_glass_up_right_hyp_edge1_exist_tuple = 1;
                    hv_MTG_Number.Dispose();
                    HOperatorSet.CountObj(ho_GLASS_UR_HYP_edge1_MTG_RST_Xld, out hv_MTG_Number);
                    if ((int)(new HTuple(hv_MTG_Number.TupleEqual(0))) != 0)
                    {
                        //沒有找到 斜邊
                        hv_is_glass_up_right_hyp_edge1_exist_tuple.Dispose();
                        hv_is_glass_up_right_hyp_edge1_exist_tuple = 0;
                        hv_is_glass_up_right_hor_edge1_exist_tuple.Dispose();
                        hv_is_glass_up_right_hor_edge1_exist_tuple = 0;

                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_hyp_edge1_exist_tuple",
                            hv_is_glass_up_right_hyp_edge1_exist_tuple);
                        HOperatorSet.SetDictObject(ho_UR_HYP_INI_LINE, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                            "up_right_hyp_edge1");

                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_hor_edge1_exist_tuple",
                            hv_is_glass_up_right_hor_edge1_exist_tuple);
                    }
                    else
                    {
                        hv_is_glass_up_right_hyp_edge1_exist_tuple.Dispose();
                        hv_is_glass_up_right_hyp_edge1_exist_tuple = 1;
                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_hyp_edge1_exist_tuple",
                            hv_is_glass_up_right_hyp_edge1_exist_tuple);
                    }

                    //和 UR 垂直線交叉，重構 斜邊
                    if ((int)(new HTuple(hv_is_glass_up_right_hyp_edge1_exist_tuple.TupleEqual(
                        1))) != 0)
                    {
                        hv_UR_RowHYP.Dispose(); hv_UR_ColHYP.Dispose();
                        HOperatorSet.GetContourXld(ho_GLASS_UR_HYP_edge1_MTG_RST_Xld, out hv_UR_RowHYP,
                            out hv_UR_ColHYP);
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_UR_RowHYP, out hv_sidx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_UR_iRowEnd.Dispose(); hv_UR_iColumnEnd.Dispose(); hv_IsOverlapping.Dispose();
                            HOperatorSet.IntersectionLines(hv_UR_RowHYP.TupleSelect(hv_sidx.TupleSelect(
                                0)), hv_UR_ColHYP.TupleSelect(hv_sidx.TupleSelect(0)), hv_UR_RowHYP.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), hv_UR_ColHYP.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), hv_UR_RowV.TupleSelect(
                                0), hv_UR_ColV.TupleSelect(0), hv_UR_RowV.TupleSelect(1), hv_UR_ColV.TupleSelect(
                                1), out hv_UR_iRowEnd, out hv_UR_iColumnEnd, out hv_IsOverlapping);
                        }

                        //**擬合 右上角 水平線 (該水平方向有毛邊，且大於平邊的一半)
                        //1. 以 AA 的 水平線 和 斜邊交叉 當 終點
                        //2. 產生 和 AA 一樣角度 的 線
                        //3. 長度 用設定的 (主要缺口會發生在 終點)

                        ho_UP_EDGE1.Dispose();
                        HOperatorSet.GetDictObject(out ho_UP_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "up_edge1");
                        hv_UP_RowBeginH.Dispose(); hv_UP_ColBeginH.Dispose(); hv_UP_RowEndH.Dispose(); hv_UP_ColEndH.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                        HOperatorSet.FitLineContourXld(ho_UP_EDGE1, "tukey", -1, 0, 5, 2, out hv_UP_RowBeginH,
                            out hv_UP_ColBeginH, out hv_UP_RowEndH, out hv_UP_ColEndH, out hv_Nr,
                            out hv_Nc, out hv_Dist);

                        //aa 水平 和 斜邊的交點
                        hv_UR_HOR_Len.Dispose();
                        hv_UR_HOR_Len = 11;
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_UR_iRowBegin.Dispose(); hv_UR_iColBegin.Dispose(); hv_IsOverlapping.Dispose();
                            HOperatorSet.IntersectionLines(hv_UP_RowBeginH, hv_UP_ColBeginH, hv_UP_RowEndH,
                                hv_UP_ColEndH, hv_UR_RowHYP.TupleSelect(hv_sidx.TupleSelect(0)), hv_UR_ColHYP.TupleSelect(
                                hv_sidx.TupleSelect(0)), hv_UR_RowHYP.TupleSelect(hv_sidx.TupleSelect(
                                (new HTuple(hv_sidx.TupleLength())) - 1)), hv_UR_ColHYP.TupleSelect(hv_sidx.TupleSelect(
                                (new HTuple(hv_sidx.TupleLength())) - 1)), out hv_UR_iRowBegin, out hv_UR_iColBegin,
                                out hv_IsOverlapping);
                        }
                        //重構 斜邊 的 起點
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_UR_Ver_HYP_Edge1.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_UR_Ver_HYP_Edge1, hv_UR_iRowBegin.TupleConcat(
                                hv_UR_iRowEnd), hv_UR_iColBegin.TupleConcat(hv_UR_iColumnEnd));
                        }
                        HOperatorSet.SetDictObject(ho_UR_Ver_HYP_Edge1, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                            "up_right_hyp_edge1");

                        //用固定長度產生 水平邊
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_GLASS_UR_HOR_edge1_MTG_RST_Xld.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_GLASS_UR_HOR_edge1_MTG_RST_Xld,
                                hv_UR_iRowBegin.TupleConcat(hv_UR_iRowBegin), hv_UR_iColBegin.TupleConcat(
                                hv_UR_iColBegin - hv_UR_HOR_Len));
                        }
                        HOperatorSet.SetDictObject(ho_GLASS_UR_HOR_edge1_MTG_RST_Xld, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                            "up_right_hor_edge1");

                        hv_is_glass_up_right_hor_edge1_exist_tuple.Dispose();
                        hv_is_glass_up_right_hor_edge1_exist_tuple = 1;
                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_up_right_hor_edge1_exist_tuple",
                            hv_is_glass_up_right_hor_edge1_exist_tuple);
                    }
                }
                //*******************************************************
                //get_dict_object (UP_EDGE1, PANEL_LINEs_ALL_Dcit, 'up_edge1')
                //get_contour_xld (UP_EDGE1, ue1_Row, ue1_Col)
                //tuple_sort_index (ue1_Col, ue1sidx)
                //BeginRowUR := ue1_Row[ue1sidx[|ue1sidx|-1]]
                //BeginColUR := re3_Col[re3_sidx[0]]
                //拿玻璃右側當 擬合線 的 終止點
                //get_contour_xld (GLASS_BR_VER_edge1_MTG_RST_Xld, RowUR, ColUR)
                //tuple_sort_index (RowUR, ursidx)
                //EndRowUR := BeginRowUR
                //EndColUR := ColUR[ursidx[0]]-15
                //gen_contour_polygon_xld (UR_HOR_edge1_MTG_INIT_LINE, [BeginRowUR,EndRowUR], [BeginColUR+6,EndColUR])

                //擬合方向
                //create_dict (UR_HOR_edge1_MtgOBjParamDcit)
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'IS_MTG_EDGE1', 'true')
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'line_dir', 'horizontal')
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'mtg_dir', 'up_to_down')
                //set_dict_tuple (UR_HOR_edge1_MtgOBjParamDcit, 'column_offset', 0)

                //create_dict (UR_HOR_edge1_MtgParamDcit)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureLength1', 5)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureLength2', 3)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureSigma', 0.45)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'MeasureThreshold', 15)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'min_score', 0.45)
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'measure_transition', 'positive')
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'measure_select', 'first')
                //set_dict_tuple (UR_HOR_edge1_MtgParamDcit, 'measure_distance', 3)

                //PANEL_METROLGY_MULTI_LINES (Image, UR_HOR_edge1_MTG_INIT_LINE, GLASS_UR_HOR_edge1_MTG_RST_Xld, UR_HOR_edge1_MtgOBjParamDcit, UR_HOR_edge1_MtgParamDcit)
                //set_dict_object (GLASS_UR_HOR_edge1_MTG_RST_Xld, PANEL_GLASS_LINEs_ALL_Dcit, 'up_right_hor_edge1')

                //*****************************************************************
                //** 以玻璃的 水平 和 垂直邊終點 構成 斜邊
                //get_contour_xld (GLASS_UR_VER_edge1_MTG_RST_Xld, UR_RowV, UR_ColV)
                //get_contour_xld (GLASS_UR_HOR_edge1_MTG_RST_Xld, UR_RowH, UR_ColH)
                //tuple_sort_index (UR_RowV, urv_sidx)
                //tuple_sort_index (UR_ColH, urh_sidx)

                //hypUR_BeginRow := UR_RowH[urh_sidx[|urh_sidx|-1]]
                //hypUR_BeginCol := UR_ColH[urh_sidx[|urh_sidx|-1]]
                //hypUR_EndRow := UR_RowV[urv_sidx[0]]
                //hypUR_EndCol := UR_ColV[urv_sidx[0]]

                //gen_contour_polygon_xld (UR_Ver_HYP_Edge1, [hypUR_BeginRow,hypUR_EndRow], [hypUR_BeginCol,hypUR_EndCol])
                //set_dict_object (UR_Ver_HYP_Edge1, PANEL_GLASS_LINEs_ALL_Dcit, 'up_right_hyp_edge1')

                //右下斜邊
                //預設斜邊半長度
                if ((int)(new HTuple(hv_is_glass_bottom_right_ver_edge1_exist_tuple.TupleEqual(
                    1))) != 0)
                {
                    hv_BR_HYP_INI_Len.Dispose();
                    hv_BR_HYP_INI_Len = 11;
                    hv_BR_RowV.Dispose(); hv_BR_ColV.Dispose();
                    HOperatorSet.GetContourXld(ho_GLASS_BR_VER_edge1_MTG_RST_Xld, out hv_BR_RowV,
                        out hv_BR_ColV);
                    ho_BT_EDGE1.Dispose();
                    HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge1");
                    hv_BT_RowBeginH.Dispose(); hv_BT_ColBeginH.Dispose(); hv_BT_RowEndH.Dispose(); hv_BT_ColEndH.Dispose(); hv_Nr2.Dispose(); hv_Nc2.Dispose(); hv_Dist2.Dispose();
                    HOperatorSet.FitLineContourXld(ho_BT_EDGE1, "tukey", -1, 0, 5, 2, out hv_BT_RowBeginH,
                        out hv_BT_ColBeginH, out hv_BT_RowEndH, out hv_BT_ColEndH, out hv_Nr2,
                        out hv_Nc2, out hv_Dist2);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_iRow.Dispose(); hv_iColumn.Dispose(); hv_IsOverlapping1.Dispose();
                        HOperatorSet.IntersectionLines(hv_BR_RowV.TupleSelect(0), hv_BR_ColV.TupleSelect(
                            0), hv_BR_RowV.TupleSelect(1), hv_BR_ColV.TupleSelect(1), hv_BT_RowBeginH,
                            hv_BT_ColBeginH, hv_BT_RowEndH, hv_BT_ColEndH, out hv_iRow, out hv_iColumn,
                            out hv_IsOverlapping1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_BR_HYP_INI_Xld.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_BR_HYP_INI_Xld, hv_iRow.TupleConcat(
                            hv_iRow), ((hv_iColumn - hv_BR_HYP_INI_Len)).TupleConcat(hv_iColumn + hv_BR_HYP_INI_Len));
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_HomMat2D.Dispose();
                        HOperatorSet.VectorAngleToRigid(hv_iRow, hv_iColumn, (new HTuple(0)).TupleRad()
                            , hv_iRow, hv_iColumn, (new HTuple(45)).TupleRad(), out hv_HomMat2D);
                    }
                    ho_BR_HYP_INI_LINE.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_BR_HYP_INI_Xld, out ho_BR_HYP_INI_LINE,
                        hv_HomMat2D);

                    //擬合方向
                    hv_BR_HYP_edge1_MtgOBjParamDcit.Dispose();
                    HOperatorSet.CreateDict(out hv_BR_HYP_edge1_MtgOBjParamDcit);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgOBjParamDcit, "IS_MTG_EDGE1",
                        "true");
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgOBjParamDcit, "line_dir", "horizontal");
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgOBjParamDcit, "mtg_dir", "down_to_up");
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgOBjParamDcit, "column_offset",
                        0);

                    hv_BR_HYP_edge1_MtgParamDcit.Dispose();
                    HOperatorSet.CreateDict(out hv_BR_HYP_edge1_MtgParamDcit);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "MeasureLength1",
                        25);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "MeasureLength2",
                        3);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "MeasureSigma", 0.45);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "MeasureThreshold",
                        25);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "min_score", 0.35);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "measure_transition",
                        "positive");
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "measure_select",
                        "first");
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "measure_distance",
                        3);
                    HOperatorSet.SetDictTuple(hv_BR_HYP_edge1_MtgParamDcit, "distance_threshold",
                        2.0);

                    ho_GLASS_BR_HYP_edge1_MTG_RST_Xld.Dispose();
                    PANEL_METROLGY_MULTI_LINES(ho_Image, ho_BR_HYP_INI_LINE, out ho_GLASS_BR_HYP_edge1_MTG_RST_Xld,
                        hv_BR_HYP_edge1_MtgOBjParamDcit, hv_BR_HYP_edge1_MtgParamDcit);
                    hv_is_glass_bottom_right_hyp_edge1_exist_tuple.Dispose();
                    hv_is_glass_bottom_right_hyp_edge1_exist_tuple = 1;
                    hv_MTG_Number.Dispose();
                    HOperatorSet.CountObj(ho_GLASS_BR_HYP_edge1_MTG_RST_Xld, out hv_MTG_Number);
                    if ((int)(new HTuple(hv_MTG_Number.TupleEqual(0))) != 0)
                    {
                        hv_is_glass_bottom_right_hyp_edge1_exist_tuple.Dispose();
                        hv_is_glass_bottom_right_hyp_edge1_exist_tuple = 0;
                        hv_is_glass_bottom_right_hor_edge1_exist_tuple.Dispose();
                        hv_is_glass_bottom_right_hor_edge1_exist_tuple = 0;

                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_hyp_edge1_exist_tuple",
                            hv_is_glass_bottom_right_hyp_edge1_exist_tuple);
                        HOperatorSet.SetDictObject(ho_BR_HYP_INI_LINE, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                            "bottom_right_hyp_edge1");

                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_hor_edge1_exist_tuple",
                            hv_is_glass_bottom_right_hor_edge1_exist_tuple);
                    }
                    else
                    {
                        hv_is_glass_bottom_right_hyp_edge1_exist_tuple.Dispose();
                        hv_is_glass_bottom_right_hyp_edge1_exist_tuple = 1;
                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_hyp_edge1_exist_tuple",
                            hv_is_glass_bottom_right_hyp_edge1_exist_tuple);
                    }

                    if ((int)(new HTuple(hv_is_glass_bottom_right_hyp_edge1_exist_tuple.TupleEqual(
                        1))) != 0)
                    {
                        //和 BR 垂直線交叉，重構 斜邊
                        hv_BR_RowHYP.Dispose(); hv_BR_ColHYP.Dispose();
                        HOperatorSet.GetContourXld(ho_GLASS_BR_HYP_edge1_MTG_RST_Xld, out hv_BR_RowHYP,
                            out hv_BR_ColHYP);
                        hv_sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_BR_RowHYP, out hv_sidx);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_BR_iRowBegin.Dispose(); hv_BR_iColumnBegin.Dispose(); hv_IsOverlapping.Dispose();
                            HOperatorSet.IntersectionLines(hv_BR_RowHYP.TupleSelect(hv_sidx.TupleSelect(
                                0)), hv_BR_ColHYP.TupleSelect(hv_sidx.TupleSelect(0)), hv_BR_RowHYP.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), hv_BR_ColHYP.TupleSelect(
                                hv_sidx.TupleSelect((new HTuple(hv_sidx.TupleLength())) - 1)), hv_BR_RowV.TupleSelect(
                                0), hv_BR_ColV.TupleSelect(0), hv_BR_RowV.TupleSelect(1), hv_BR_ColV.TupleSelect(
                                1), out hv_BR_iRowBegin, out hv_BR_iColumnBegin, out hv_IsOverlapping);
                        }
                        //gen_contour_polygon_xld (BR_Ver_HYP_Edge1, [iRow,BR_RowHYP[sidx[|sidx|-1]]], [iColumn,BR_ColHYP[sidx[|sidx|-1]]])
                        //set_dict_object (BR_Ver_HYP_Edge1, PANEL_GLASS_LINEs_ALL_Dcit, 'bottom_right_hyp_edge1')


                        //**擬合 右上角 水平線 (該水平方向有毛邊，且大於平邊的一半)
                        //1. 以 AA 的 水平線 和 斜邊交叉 當 終點
                        //2. 產生 和 AA 一樣角度 的 線
                        //3. 長度 用設定的 (主要缺口會發生在 終點)

                        ho_BT_EDGE1.Dispose();
                        HOperatorSet.GetDictObject(out ho_BT_EDGE1, hv_PANEL_LINEs_ALL_Dcit, "bottom_edge1");
                        hv_BR_RowBeginH.Dispose(); hv_BR_ColBeginH.Dispose(); hv_BR_RowEndH.Dispose(); hv_BR_ColEndH.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                        HOperatorSet.FitLineContourXld(ho_BT_EDGE1, "tukey", -1, 0, 5, 2, out hv_BR_RowBeginH,
                            out hv_BR_ColBeginH, out hv_BR_RowEndH, out hv_BR_ColEndH, out hv_Nr,
                            out hv_Nc, out hv_Dist);
                        //get_contour_xld (GLASS_UR_VER_edge1_MTG_RST_Xld, UR_RowV, UR_ColV)

                        //aa 水平 和 斜邊的交點
                        hv_BR_HOR_Len.Dispose();
                        hv_BR_HOR_Len = 11;
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_BR_iRowEnd.Dispose(); hv_BR_iColEnd.Dispose(); hv_IsOverlapping.Dispose();
                            HOperatorSet.IntersectionLines(hv_BR_RowBeginH, hv_BR_ColBeginH, hv_BR_RowEndH,
                                hv_BR_ColEndH, hv_BR_RowHYP.TupleSelect(hv_sidx.TupleSelect(0)), hv_BR_ColHYP.TupleSelect(
                                hv_sidx.TupleSelect(0)), hv_BR_RowHYP.TupleSelect(hv_sidx.TupleSelect(
                                (new HTuple(hv_sidx.TupleLength())) - 1)), hv_BR_ColHYP.TupleSelect(hv_sidx.TupleSelect(
                                (new HTuple(hv_sidx.TupleLength())) - 1)), out hv_BR_iRowEnd, out hv_BR_iColEnd,
                                out hv_IsOverlapping);
                        }
                        //重構 斜邊 的 起點
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_BR_Ver_HYP_Edge1.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_BR_Ver_HYP_Edge1, hv_BR_iRowBegin.TupleConcat(
                                hv_BR_RowEndH), hv_BR_iColumnBegin.TupleConcat(hv_BR_iColEnd));
                        }
                        HOperatorSet.SetDictObject(ho_BR_Ver_HYP_Edge1, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                            "bottom_right_hyp_edge1");

                        //用固定長度產生 水平邊
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_GLASS_BR_HOR_edge1_MTG_RST_Xld.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho_GLASS_BR_HOR_edge1_MTG_RST_Xld,
                                hv_BR_RowEndH.TupleConcat(hv_BR_RowEndH), hv_BR_iColEnd.TupleConcat(
                                hv_BR_iColEnd - hv_BR_HOR_Len));
                        }
                        HOperatorSet.SetDictObject(ho_GLASS_BR_HOR_edge1_MTG_RST_Xld, hv_PANEL_GLASS_LINEs_ALL_Dcit,
                            "bottom_right_hor_edge1");

                        hv_is_glass_bottom_right_hor_edge1_exist_tuple.Dispose();
                        hv_is_glass_bottom_right_hor_edge1_exist_tuple = 1;
                        HOperatorSet.SetDictTuple(hv_PANEL_GLASS_LINEs_ALL_Dcit, "is_glass_bottom_right_hor_edge1_exist_tuple",
                            hv_is_glass_bottom_right_hor_edge1_exist_tuple);
                        //*************************************
                        //get_contour_xld (GLASS_BR_VER_edge1_MTG_RST_Xld, BR_RowV, BR_ColV)
                        //get_contour_xld (GLASS_BR_HOR_edge1_MTG_RST_Xld, BR_RowH, BR_ColH)
                        //tuple_sort_index (BR_RowV, brv_sidx)
                        //tuple_sort_index (BR_ColH, brh_sidx)

                        //hypBR_BeginRow := BR_RowV[brv_sidx[|brv_sidx|-1]]
                        //hypBR_BeginCol := BR_ColV[brv_sidx[|brv_sidx|-1]]
                        //hypBR_EndRow := BR_RowH[brh_sidx[|brh_sidx|-1]]
                        //hypBR_EndCol := BR_ColH[brh_sidx[|brh_sidx|-1]]

                        //gen_contour_polygon_xld (BR_Ver_HYP_Edge1, [hypBR_BeginRow,hypBR_EndRow], [hypBR_BeginCol,hypBR_EndCol])
                        //set_dict_object (BR_Ver_HYP_Edge1, PANEL_GLASS_LINEs_ALL_Dcit, 'bottom_right_hyp_edge1')
                    }
                }
                ho_RIGHT_EDGE3.Dispose();
                ho_PANEL_COF_REGION.Dispose();
                ho_COF_first_REGION.Dispose();
                ho_Cross.Dispose();
                ho_UR_VER_edge1_MTG_INIT_LINE.Dispose();
                ho_GLASS_UR_VER_edge1_MTG_RST_Xld.Dispose();
                ho_COF_last_REGION.Dispose();
                ho_BR_VER_edge1_MTG_INIT_LINE.Dispose();
                ho_GLASS_BR_VER_edge1_MTG_RST_Xld.Dispose();
                ho_UP_EDGE1.Dispose();
                ho_GLASS_UR_HOR_edge1_MTG_RST_Xld.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_GLASS_BR_HOR_edge1_MTG_RST_Xld.Dispose();
                ho_UR_HYP_INI_Xld.Dispose();
                ho_UR_HYP_INI_LINE.Dispose();
                ho_GLASS_UR_HYP_edge1_MTG_RST_Xld.Dispose();
                ho_UR_Ver_HYP_Edge1.Dispose();
                ho_BR_HYP_INI_Xld.Dispose();
                ho_BR_HYP_INI_LINE.Dispose();
                ho_GLASS_BR_HYP_edge1_MTG_RST_Xld.Dispose();
                ho_BR_Ver_HYP_Edge1.Dispose();

                hv_ProductSpecDict.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_re3_Row.Dispose();
                hv_re3_Col.Dispose();
                hv_re3_sidx.Dispose();
                hv_BeginRowUR.Dispose();
                hv_BeginColUR.Dispose();
                hv__COF1UL_val.Dispose();
                hv_EndRowUR.Dispose();
                hv_EndColUR.Dispose();
                hv_IsOverlapping.Dispose();
                hv_UR_VER_edge1_MtgOBjParamDcit.Dispose();
                hv_UR_VER_edge1_MtgParamDcit.Dispose();
                hv_is_glass_up_right_ver_edge1_exist_tuple.Dispose();
                hv_MTG_Number.Dispose();
                hv_is_glass_up_right_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_up_right_hor_edge1_exist_tuple.Dispose();
                hv_sidx.Dispose();
                hv_COF_Num.Dispose();
                hv__COF1BR_val.Dispose();
                hv_BeginRowBR.Dispose();
                hv_BeginColBR.Dispose();
                hv_EndRowBR.Dispose();
                hv_EndColBR.Dispose();
                hv_BR_VER_edge1_MtgOBjParamDcit.Dispose();
                hv_BR_VER_edge1_MtgParamDcit.Dispose();
                hv_is_glass_bottom_right_ver_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_right_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_right_hor_edge1_exist_tuple.Dispose();
                hv_UP_RowBeginH.Dispose();
                hv_UP_ColBeginH.Dispose();
                hv_UP_RowEndH.Dispose();
                hv_UP_ColEndH.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_UR_RowV.Dispose();
                hv_UR_ColV.Dispose();
                hv_UR_HYP_INI_Len.Dispose();
                hv_Nr2.Dispose();
                hv_Nc2.Dispose();
                hv_Dist2.Dispose();
                hv_iRow.Dispose();
                hv_iColumn.Dispose();
                hv_HomMat2D.Dispose();
                hv_UR_HYP_edge1_MtgOBjParamDcit.Dispose();
                hv_UR_HYP_edge1_MtgParamDcit.Dispose();
                hv_UR_RowHYP.Dispose();
                hv_UR_ColHYP.Dispose();
                hv_UR_iRowEnd.Dispose();
                hv_UR_iColumnEnd.Dispose();
                hv_UR_HOR_Len.Dispose();
                hv_UR_iRowBegin.Dispose();
                hv_UR_iColBegin.Dispose();
                hv_BR_HYP_INI_Len.Dispose();
                hv_BR_RowV.Dispose();
                hv_BR_ColV.Dispose();
                hv_BT_RowBeginH.Dispose();
                hv_BT_ColBeginH.Dispose();
                hv_BT_RowEndH.Dispose();
                hv_BT_ColEndH.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_BR_HYP_edge1_MtgOBjParamDcit.Dispose();
                hv_BR_HYP_edge1_MtgParamDcit.Dispose();
                hv_BR_RowHYP.Dispose();
                hv_BR_ColHYP.Dispose();
                hv_BR_iRowBegin.Dispose();
                hv_BR_iColumnBegin.Dispose();
                hv_BR_RowBeginH.Dispose();
                hv_BR_ColBeginH.Dispose();
                hv_BR_RowEndH.Dispose();
                hv_BR_ColEndH.Dispose();
                hv_BR_HOR_Len.Dispose();
                hv_BR_iRowEnd.Dispose();
                hv_BR_iColEnd.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_RIGHT_EDGE3.Dispose();
                ho_PANEL_COF_REGION.Dispose();
                ho_COF_first_REGION.Dispose();
                ho_Cross.Dispose();
                ho_UR_VER_edge1_MTG_INIT_LINE.Dispose();
                ho_GLASS_UR_VER_edge1_MTG_RST_Xld.Dispose();
                ho_COF_last_REGION.Dispose();
                ho_BR_VER_edge1_MTG_INIT_LINE.Dispose();
                ho_GLASS_BR_VER_edge1_MTG_RST_Xld.Dispose();
                ho_UP_EDGE1.Dispose();
                ho_GLASS_UR_HOR_edge1_MTG_RST_Xld.Dispose();
                ho_BT_EDGE1.Dispose();
                ho_GLASS_BR_HOR_edge1_MTG_RST_Xld.Dispose();
                ho_UR_HYP_INI_Xld.Dispose();
                ho_UR_HYP_INI_LINE.Dispose();
                ho_GLASS_UR_HYP_edge1_MTG_RST_Xld.Dispose();
                ho_UR_Ver_HYP_Edge1.Dispose();
                ho_BR_HYP_INI_Xld.Dispose();
                ho_BR_HYP_INI_LINE.Dispose();
                ho_GLASS_BR_HYP_edge1_MTG_RST_Xld.Dispose();
                ho_BR_Ver_HYP_Edge1.Dispose();

                hv_ProductSpecDict.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_re3_Row.Dispose();
                hv_re3_Col.Dispose();
                hv_re3_sidx.Dispose();
                hv_BeginRowUR.Dispose();
                hv_BeginColUR.Dispose();
                hv__COF1UL_val.Dispose();
                hv_EndRowUR.Dispose();
                hv_EndColUR.Dispose();
                hv_IsOverlapping.Dispose();
                hv_UR_VER_edge1_MtgOBjParamDcit.Dispose();
                hv_UR_VER_edge1_MtgParamDcit.Dispose();
                hv_is_glass_up_right_ver_edge1_exist_tuple.Dispose();
                hv_MTG_Number.Dispose();
                hv_is_glass_up_right_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_up_right_hor_edge1_exist_tuple.Dispose();
                hv_sidx.Dispose();
                hv_COF_Num.Dispose();
                hv__COF1BR_val.Dispose();
                hv_BeginRowBR.Dispose();
                hv_BeginColBR.Dispose();
                hv_EndRowBR.Dispose();
                hv_EndColBR.Dispose();
                hv_BR_VER_edge1_MtgOBjParamDcit.Dispose();
                hv_BR_VER_edge1_MtgParamDcit.Dispose();
                hv_is_glass_bottom_right_ver_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_right_hyp_edge1_exist_tuple.Dispose();
                hv_is_glass_bottom_right_hor_edge1_exist_tuple.Dispose();
                hv_UP_RowBeginH.Dispose();
                hv_UP_ColBeginH.Dispose();
                hv_UP_RowEndH.Dispose();
                hv_UP_ColEndH.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_UR_RowV.Dispose();
                hv_UR_ColV.Dispose();
                hv_UR_HYP_INI_Len.Dispose();
                hv_Nr2.Dispose();
                hv_Nc2.Dispose();
                hv_Dist2.Dispose();
                hv_iRow.Dispose();
                hv_iColumn.Dispose();
                hv_HomMat2D.Dispose();
                hv_UR_HYP_edge1_MtgOBjParamDcit.Dispose();
                hv_UR_HYP_edge1_MtgParamDcit.Dispose();
                hv_UR_RowHYP.Dispose();
                hv_UR_ColHYP.Dispose();
                hv_UR_iRowEnd.Dispose();
                hv_UR_iColumnEnd.Dispose();
                hv_UR_HOR_Len.Dispose();
                hv_UR_iRowBegin.Dispose();
                hv_UR_iColBegin.Dispose();
                hv_BR_HYP_INI_Len.Dispose();
                hv_BR_RowV.Dispose();
                hv_BR_ColV.Dispose();
                hv_BT_RowBeginH.Dispose();
                hv_BT_ColBeginH.Dispose();
                hv_BT_RowEndH.Dispose();
                hv_BT_ColEndH.Dispose();
                hv_IsOverlapping1.Dispose();
                hv_BR_HYP_edge1_MtgOBjParamDcit.Dispose();
                hv_BR_HYP_edge1_MtgParamDcit.Dispose();
                hv_BR_RowHYP.Dispose();
                hv_BR_ColHYP.Dispose();
                hv_BR_iRowBegin.Dispose();
                hv_BR_iColumnBegin.Dispose();
                hv_BR_RowBeginH.Dispose();
                hv_BR_ColBeginH.Dispose();
                hv_BR_RowEndH.Dispose();
                hv_BR_ColEndH.Dispose();
                hv_BR_HOR_Len.Dispose();
                hv_BR_iRowEnd.Dispose();
                hv_BR_iColEnd.Dispose();

                
            }
        }

        public void PANEL_JUDGE_CHIPPING_RESULT(HObject ho_Image, HTuple hv_Params_Dict,
            HTuple hv_PANEL_LINEs_ALL_Dict, out HTuple hv_PANEL_JUDGE_CHIPPING_RESULT_Dict,
            out HTuple hv_RESULT)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho__SIDE_CHIPPING = null, ho_NG_CHIPPING = null;
            HObject ho_CHIPPING_OBJ = null;

            // Local control variables 

            HTuple hv_SystemDict = new HTuple(), hv_pixel_size = new HTuple();
            HTuple hv_JudgeDict = new HTuple(), hv_chipping_mm_width = new HTuple();
            HTuple hv_chipping_mm_height = new HTuple(), hv__PIXEL_SIZE = new HTuple();
            HTuple hv__JUDGE_CHIPPING_Width_mm_Thr = new HTuple();
            HTuple hv__JUDGE_CHIPPING_Height_mm_Thr = new HTuple();
            HTuple hv__JUDGE_CHIPPING_Width_pix_Thr = new HTuple();
            HTuple hv__JUDGE_CHIPPING_Height_pix_Thr = new HTuple();
            HTuple hv_GenParamValue = new HTuple(), hv_Length = new HTuple();
            HTuple hv_Index = new HTuple(), hv_ParamsName = new HTuple();
            HTuple hv_Number = new HTuple(), hv_Index1 = new HTuple();
            HTuple hv_Height = new HTuple(), hv_Width = new HTuple();
            HTuple hv_Ratio = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho__SIDE_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_NG_CHIPPING);
            HOperatorSet.GenEmptyObj(out ho_CHIPPING_OBJ);
            hv_PANEL_JUDGE_CHIPPING_RESULT_Dict = new HTuple();
            hv_RESULT = new HTuple();
            try
            {
                hv_RESULT.Dispose();
                hv_RESULT = 1;

                hv_PANEL_JUDGE_CHIPPING_RESULT_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_JUDGE_CHIPPING_RESULT_Dict);
                hv_PANEL_JUDGE_CHIPPING_RESULT_Dict.Dispose();
                HOperatorSet.CopyDict(hv_PANEL_LINEs_ALL_Dict, new HTuple(), new HTuple(),
                    out hv_PANEL_JUDGE_CHIPPING_RESULT_Dict);

                //* 取得參數
                //系統參數
                hv_SystemDict.Dispose();
                HOperatorSet.GetDictTuple(hv_Params_Dict, "SystemDict", out hv_SystemDict);
                hv_pixel_size.Dispose();
                HOperatorSet.GetDictTuple(hv_SystemDict, "pixel_size", out hv_pixel_size);
                //判斷條件
                hv_JudgeDict.Dispose();
                HOperatorSet.GetDictTuple(hv_Params_Dict, "JudgeDict", out hv_JudgeDict);
                hv_chipping_mm_width.Dispose();
                HOperatorSet.GetDictTuple(hv_JudgeDict, "chipping_mm_width", out hv_chipping_mm_width);
                hv_chipping_mm_height.Dispose();
                HOperatorSet.GetDictTuple(hv_JudgeDict, "chipping_mm_height", out hv_chipping_mm_height);

                hv__PIXEL_SIZE.Dispose();
                hv__PIXEL_SIZE = new HTuple(hv_pixel_size);

                hv__JUDGE_CHIPPING_Width_mm_Thr.Dispose();
                hv__JUDGE_CHIPPING_Width_mm_Thr = new HTuple(hv_chipping_mm_width);
                hv__JUDGE_CHIPPING_Height_mm_Thr.Dispose();
                hv__JUDGE_CHIPPING_Height_mm_Thr = new HTuple(hv_chipping_mm_height);

                hv__JUDGE_CHIPPING_Width_pix_Thr.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv__JUDGE_CHIPPING_Width_pix_Thr = hv__JUDGE_CHIPPING_Width_mm_Thr / hv__PIXEL_SIZE;
                }
                hv__JUDGE_CHIPPING_Height_pix_Thr.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv__JUDGE_CHIPPING_Height_pix_Thr = hv__JUDGE_CHIPPING_Height_mm_Thr / hv__PIXEL_SIZE;
                }


                hv_GenParamValue.Dispose();
                HOperatorSet.GetDictParam(hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, "keys", new HTuple(),
                    out hv_GenParamValue);
                hv_Length.Dispose();
                HOperatorSet.TupleLength(hv_GenParamValue, out hv_Length);

                HTuple end_val26 = hv_Length - 1;
                HTuple step_val26 = 1;
                for (hv_Index = 0; hv_Index.Continue(end_val26, step_val26); hv_Index = hv_Index.TupleAdd(step_val26))
                {

                    //如果不是 xld_chipping 命名
                    hv_ParamsName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ParamsName = hv_GenParamValue.TupleSelect(
                            hv_Index);
                    }
                    if ((int)(new HTuple(((((hv_GenParamValue.TupleSelect(hv_Index))).TupleStrstr(
                        "xld_chipping"))).TupleLess(0))) != 0)
                    {
                        continue;
                    }

                    //if (strstr(GenParamValue[Index],'bottom') >= 0)
                    //stop ()
                    //endif

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__SIDE_CHIPPING.Dispose();
                        HOperatorSet.GetDictObject(out ho__SIDE_CHIPPING, hv_PANEL_JUDGE_CHIPPING_RESULT_Dict,
                            hv_GenParamValue.TupleSelect(hv_Index));
                    }
                    //記錄每個邊的檢測結果
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.SetDictTuple(hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, hv_ParamsName + "_result",
                            1);
                    }
                    hv_Number.Dispose();
                    HOperatorSet.CountObj(ho__SIDE_CHIPPING, out hv_Number);
                    ho_NG_CHIPPING.Dispose();
                    HOperatorSet.GenEmptyObj(out ho_NG_CHIPPING);
                    HTuple end_val43 = hv_Number;
                    HTuple step_val43 = 1;
                    for (hv_Index1 = 1; hv_Index1.Continue(end_val43, step_val43); hv_Index1 = hv_Index1.TupleAdd(step_val43))
                    {

                        ho_CHIPPING_OBJ.Dispose();
                        HOperatorSet.SelectObj(ho__SIDE_CHIPPING, out ho_CHIPPING_OBJ, hv_Index1);
                        hv_Height.Dispose(); hv_Width.Dispose(); hv_Ratio.Dispose();
                        HOperatorSet.HeightWidthRatioXld(ho_CHIPPING_OBJ, out hv_Height, out hv_Width,
                            out hv_Ratio);

                        if ((int)((new HTuple(hv_Height.TupleGreaterEqual(hv__JUDGE_CHIPPING_Width_pix_Thr))).TupleAnd(
                            new HTuple(hv_Width.TupleGreaterEqual(hv__JUDGE_CHIPPING_Width_pix_Thr)))) != 0)
                        {
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.ConcatObj(ho_NG_CHIPPING, ho_CHIPPING_OBJ, out ExpTmpOutVar_0
                                    );
                                ho_NG_CHIPPING.Dispose();
                                ho_NG_CHIPPING = ExpTmpOutVar_0;
                            }
                            //記錄每個邊的檢測結果
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                HOperatorSet.SetDictTuple(hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, hv_ParamsName + "_result",
                                    0);
                            }
                            //總檢測結果
                            hv_RESULT.Dispose();
                            hv_RESULT = 0;
                        }
                    }

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.SetDictObject(ho_NG_CHIPPING, hv_PANEL_JUDGE_CHIPPING_RESULT_Dict,
                            (hv_GenParamValue.TupleSelect(hv_Index)) + "_NG");
                    }
                }

                ho__SIDE_CHIPPING.Dispose();
                ho_NG_CHIPPING.Dispose();
                ho_CHIPPING_OBJ.Dispose();

                hv_SystemDict.Dispose();
                hv_pixel_size.Dispose();
                hv_JudgeDict.Dispose();
                hv_chipping_mm_width.Dispose();
                hv_chipping_mm_height.Dispose();
                hv__PIXEL_SIZE.Dispose();
                hv__JUDGE_CHIPPING_Width_mm_Thr.Dispose();
                hv__JUDGE_CHIPPING_Height_mm_Thr.Dispose();
                hv__JUDGE_CHIPPING_Width_pix_Thr.Dispose();
                hv__JUDGE_CHIPPING_Height_pix_Thr.Dispose();
                hv_GenParamValue.Dispose();
                hv_Length.Dispose();
                hv_Index.Dispose();
                hv_ParamsName.Dispose();
                hv_Number.Dispose();
                hv_Index1.Dispose();
                hv_Height.Dispose();
                hv_Width.Dispose();
                hv_Ratio.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__SIDE_CHIPPING.Dispose();
                ho_NG_CHIPPING.Dispose();
                ho_CHIPPING_OBJ.Dispose();

                hv_SystemDict.Dispose();
                hv_pixel_size.Dispose();
                hv_JudgeDict.Dispose();
                hv_chipping_mm_width.Dispose();
                hv_chipping_mm_height.Dispose();
                hv__PIXEL_SIZE.Dispose();
                hv__JUDGE_CHIPPING_Width_mm_Thr.Dispose();
                hv__JUDGE_CHIPPING_Height_mm_Thr.Dispose();
                hv__JUDGE_CHIPPING_Width_pix_Thr.Dispose();
                hv__JUDGE_CHIPPING_Height_pix_Thr.Dispose();
                hv_GenParamValue.Dispose();
                hv_Length.Dispose();
                hv_Index.Dispose();
                hv_ParamsName.Dispose();
                hv_Number.Dispose();
                hv_Index1.Dispose();
                hv_Height.Dispose();
                hv_Width.Dispose();
                hv_Ratio.Dispose();

                
            }
        }

        public void PANEL_METROLGY_MULTI_LINES(HObject ho_Image, HObject ho_MtgInit_Lines_Xld,
            out HObject ho_MtgRst_Xld, HTuple hv_MtgOBjParamDcit, HTuple hv_MtgParamDcit)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho__MTG_Polygon, ho_iLINE = null, ho_edge1_MTG_MeasRec2 = null;
            HObject ho_CrossM = null;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_line_dir_val = new HTuple(), hv_mtg_dir_val = new HTuple();
            HTuple hv_column_offset_val = new HTuple(), hv_meas_L1 = new HTuple();
            HTuple hv_meas_L2 = new HTuple(), hv_meas_sigma = new HTuple();
            HTuple hv_meas_thr = new HTuple(), hv_min_score_val = new HTuple();
            HTuple hv_meas_trans_val = new HTuple(), hv_meas_select_val = new HTuple();
            HTuple hv_measure_distance_val = new HTuple(), hv_distance_threshold_val = new HTuple();
            HTuple hv_Number = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Length = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Col = new HTuple(), hv__Sidx = new HTuple();
            HTuple hv_Num = new HTuple(), hv_BeginRow = new HTuple();
            HTuple hv_BeginCol = new HTuple(), hv_EndRow = new HTuple();
            HTuple hv_EndCol = new HTuple(), hv_MetrologyHandle = new HTuple();
            HTuple hv__MTG_Idx = new HTuple(), hv_RowM = new HTuple();
            HTuple hv_ColumnM = new HTuple(), hv__MTG_Params = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_MtgRst_Xld);
            HOperatorSet.GenEmptyObj(out ho__MTG_Polygon);
            HOperatorSet.GenEmptyObj(out ho_iLINE);
            HOperatorSet.GenEmptyObj(out ho_edge1_MTG_MeasRec2);
            HOperatorSet.GenEmptyObj(out ho_CrossM);
            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                ho_MtgRst_Xld.Dispose();
                HOperatorSet.GenEmptyObj(out ho_MtgRst_Xld);

                //擬合方向
                hv_line_dir_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgOBjParamDcit, "line_dir", out hv_line_dir_val);
                hv_mtg_dir_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgOBjParamDcit, "mtg_dir", out hv_mtg_dir_val);
                hv_column_offset_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgOBjParamDcit, "column_offset", out hv_column_offset_val);

                //擬合參數
                hv_meas_L1.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "MeasureLength1", out hv_meas_L1);
                hv_meas_L2.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "MeasureLength2", out hv_meas_L2);
                hv_meas_sigma.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "MeasureSigma", out hv_meas_sigma);
                hv_meas_thr.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "MeasureThreshold", out hv_meas_thr);
                hv_min_score_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "min_score", out hv_min_score_val);
                hv_meas_trans_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "measure_transition", out hv_meas_trans_val);
                hv_meas_select_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "measure_select", out hv_meas_select_val);
                hv_measure_distance_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "measure_distance", out hv_measure_distance_val);
                hv_distance_threshold_val.Dispose();
                HOperatorSet.GetDictTuple(hv_MtgParamDcit, "distance_threshold", out hv_distance_threshold_val);

                ho__MTG_Polygon.Dispose();
                HOperatorSet.GenEmptyObj(out ho__MTG_Polygon);
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_MtgInit_Lines_Xld, out hv_Number);
                HTuple end_val22 = hv_Number;
                HTuple step_val22 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val22, step_val22); hv_Index = hv_Index.TupleAdd(step_val22))
                {

                    ho_iLINE.Dispose();
                    HOperatorSet.SelectObj(ho_MtgInit_Lines_Xld, out ho_iLINE, hv_Index);


                    //如果 線 太短 就略過(裁切後剩餘的過少)
                    hv_Length.Dispose();
                    HOperatorSet.LengthXld(ho_iLINE, out hv_Length);
                    if ((int)(new HTuple(hv_Length.TupleLess(20))) != 0)
                    {
                        continue;
                    }

                    hv_Row.Dispose(); hv_Col.Dispose();
                    HOperatorSet.GetContourXld(ho_iLINE, out hv_Row, out hv_Col);
                    //擬合線的方向

                    if ((int)(new HTuple(hv_line_dir_val.TupleEqual("vertical"))) != 0)
                    {
                        hv__Sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_Row, out hv__Sidx);
                        hv_Num.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Num = new HTuple(hv__Sidx.TupleLength()
                                );
                        }
                        if ((int)(new HTuple(hv_mtg_dir_val.TupleEqual("left_to_right"))) != 0)
                        {
                            //由左往右擬合
                            hv_BeginRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                            hv_BeginCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                            hv_EndRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                            hv_EndCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                        }
                        else
                        {
                            //由右往左擬合
                            hv_BeginRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                            hv_BeginCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                            hv_EndRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                            hv_EndCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                        }
                    }
                    else
                    {
                        hv__Sidx.Dispose();
                        HOperatorSet.TupleSortIndex(hv_Col, out hv__Sidx);
                        hv_Num.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Num = new HTuple(hv__Sidx.TupleLength()
                                );
                        }
                        if ((int)(new HTuple(hv_mtg_dir_val.TupleEqual("down_to_up"))) != 0)
                        {
                            //由下往上擬合
                            hv_BeginRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                            hv_BeginCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                            hv_EndRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                            hv_EndCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                        }
                        else
                        {
                            //由上往下擬合
                            hv_BeginRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                            hv_BeginCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_BeginCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(0));
                            }
                            hv_EndRow.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndRow = hv_Row.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                            hv_EndCol.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_EndCol = hv_Col.TupleSelect(
                                    hv__Sidx.TupleSelect(hv_Num - 1));
                            }
                        }
                    }

                    if ((int)(new HTuple(hv_column_offset_val.TupleNotEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_BeginCol = hv_BeginCol + hv_column_offset_val;
                                hv_BeginCol.Dispose();
                                hv_BeginCol = ExpTmpLocalVar_BeginCol;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_EndCol = hv_EndCol + hv_column_offset_val;
                                hv_EndCol.Dispose();
                                hv_EndCol = ExpTmpLocalVar_EndCol;
                            }
                        }
                    }

                    hv_MetrologyHandle.Dispose();
                    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv__MTG_Idx.Dispose();
                        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, hv_BeginRow,
                            hv_BeginCol, hv_EndRow, hv_EndCol, hv_meas_L1, hv_meas_L2, hv_meas_sigma,
                            hv_meas_thr, ((((new HTuple("min_score")).TupleConcat("measure_transition")).TupleConcat(
                            "measure_select")).TupleConcat("measure_distance")).TupleConcat("distance_threshold"),
                            ((((((hv_min_score_val.TupleConcat(hv_meas_trans_val))).TupleConcat(hv_meas_select_val))).TupleConcat(
                            hv_measure_distance_val))).TupleConcat(hv_distance_threshold_val), out hv__MTG_Idx);
                    }


                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);


                    ho_edge1_MTG_MeasRec2.Dispose(); hv_RowM.Dispose(); hv_ColumnM.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_edge1_MTG_MeasRec2, hv_MetrologyHandle,
                        hv__MTG_Idx, "all", out hv_RowM, out hv_ColumnM);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_CrossM.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_CrossM, hv_RowM, hv_ColumnM, 6, (new HTuple(45)).TupleRad()
                            );
                    }
                    hv__MTG_Params.Dispose();
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv__MTG_Idx, "all",
                        "result_type", "all_param", out hv__MTG_Params);

                    //產生 contour 不是兩點的直線 polygon
                    //get_metrology_object_result_contour (_MTG_Contours, MetrologyHandle, _MTG_Idx, 'all', 1.5)
                    ho__MTG_Polygon.Dispose();
                    HOperatorSet.GenEmptyObj(out ho__MTG_Polygon);
                    if ((int)(new HTuple((new HTuple(hv__MTG_Params.TupleLength())).TupleGreater(
                        0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho__MTG_Polygon.Dispose();
                            HOperatorSet.GenContourPolygonXld(out ho__MTG_Polygon, ((hv__MTG_Params.TupleSelect(
                                0))).TupleConcat(hv__MTG_Params.TupleSelect(2)), ((hv__MTG_Params.TupleSelect(
                                1))).TupleConcat(hv__MTG_Params.TupleSelect(3)));
                        }
                    }

                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_MtgRst_Xld, ho__MTG_Polygon, out ExpTmpOutVar_0
                            );
                        ho_MtgRst_Xld.Dispose();
                        ho_MtgRst_Xld = ExpTmpOutVar_0;
                    }
                }



                ho__MTG_Polygon.Dispose();
                ho_iLINE.Dispose();
                ho_edge1_MTG_MeasRec2.Dispose();
                ho_CrossM.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_line_dir_val.Dispose();
                hv_mtg_dir_val.Dispose();
                hv_column_offset_val.Dispose();
                hv_meas_L1.Dispose();
                hv_meas_L2.Dispose();
                hv_meas_sigma.Dispose();
                hv_meas_thr.Dispose();
                hv_min_score_val.Dispose();
                hv_meas_trans_val.Dispose();
                hv_meas_select_val.Dispose();
                hv_measure_distance_val.Dispose();
                hv_distance_threshold_val.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Length.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv__Sidx.Dispose();
                hv_Num.Dispose();
                hv_BeginRow.Dispose();
                hv_BeginCol.Dispose();
                hv_EndRow.Dispose();
                hv_EndCol.Dispose();
                hv_MetrologyHandle.Dispose();
                hv__MTG_Idx.Dispose();
                hv_RowM.Dispose();
                hv_ColumnM.Dispose();
                hv__MTG_Params.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__MTG_Polygon.Dispose();
                ho_iLINE.Dispose();
                ho_edge1_MTG_MeasRec2.Dispose();
                ho_CrossM.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_line_dir_val.Dispose();
                hv_mtg_dir_val.Dispose();
                hv_column_offset_val.Dispose();
                hv_meas_L1.Dispose();
                hv_meas_L2.Dispose();
                hv_meas_sigma.Dispose();
                hv_meas_thr.Dispose();
                hv_min_score_val.Dispose();
                hv_meas_trans_val.Dispose();
                hv_meas_select_val.Dispose();
                hv_measure_distance_val.Dispose();
                hv_distance_threshold_val.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Length.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv__Sidx.Dispose();
                hv_Num.Dispose();
                hv_BeginRow.Dispose();
                hv_BeginCol.Dispose();
                hv_EndRow.Dispose();
                hv_EndCol.Dispose();
                hv_MetrologyHandle.Dispose();
                hv__MTG_Idx.Dispose();
                hv_RowM.Dispose();
                hv_ColumnM.Dispose();
                hv__MTG_Params.Dispose();

                
            }
        }

        public void PANEL_OBJECT_AFFINE_INVERT(HObject ho_Image, HTuple hv_PANEL_LINEs_ALL_Dict,
            HTuple hv_Hom_Mat_2D, out HTuple hv_PANEL_LINEs_ALL_Invert_Affine_Dict, out HTuple hv_Hom_Mat_2D_Invert)
        {




            // Local iconic variables 

            HObject ho_OBJ = null, ho_OBJ_Affine = null;

            // Local control variables 

            HTuple hv_GenParamValue = new HTuple(), hv_Length = new HTuple();
            HTuple hv_Index = new HTuple(), hv_t1 = new HTuple(), hv_ParamName = new HTuple();
            HTuple hv_Class = new HTuple(), hv_t2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_OBJ);
            HOperatorSet.GenEmptyObj(out ho_OBJ_Affine);
            hv_PANEL_LINEs_ALL_Invert_Affine_Dict = new HTuple();
            hv_Hom_Mat_2D_Invert = new HTuple();
            try
            {
                //count_seconds (T1)
                hv_Hom_Mat_2D_Invert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_Hom_Mat_2D, out hv_Hom_Mat_2D_Invert);
                hv_GenParamValue.Dispose();
                HOperatorSet.GetDictParam(hv_PANEL_LINEs_ALL_Dict, "keys", new HTuple(), out hv_GenParamValue);
                hv_PANEL_LINEs_ALL_Invert_Affine_Dict.Dispose();
                HOperatorSet.CreateDict(out hv_PANEL_LINEs_ALL_Invert_Affine_Dict);
                hv_Length.Dispose();
                HOperatorSet.TupleLength(hv_GenParamValue, out hv_Length);

                HTuple end_val6 = hv_Length - 1;
                HTuple step_val6 = 1;
                for (hv_Index = 0; hv_Index.Continue(end_val6, step_val6); hv_Index = hv_Index.TupleAdd(step_val6))
                {
                    hv_t1.Dispose();
                    HOperatorSet.CountSeconds(out hv_t1);

                    hv_ParamName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ParamName = hv_GenParamValue.TupleSelect(
                            hv_Index);
                    }
                    if ((int)(new HTuple(((hv_ParamName.TupleStrstr("_tuple"))).TupleGreaterEqual(
                        0))) != 0)
                    {
                        continue;
                    }

                    ho_OBJ.Dispose();
                    HOperatorSet.GetDictObject(out ho_OBJ, hv_PANEL_LINEs_ALL_Dict, hv_ParamName);
                    hv_Class.Dispose();
                    HOperatorSet.GetObjClass(ho_OBJ, out hv_Class);

                    if ((int)(new HTuple(((hv_Class.TupleStrstr("xld_cont"))).TupleGreaterEqual(
                        0))) != 0)
                    {
                        ho_OBJ_Affine.Dispose();
                        HOperatorSet.AffineTransContourXld(ho_OBJ, out ho_OBJ_Affine, hv_Hom_Mat_2D_Invert);
                        //* 仿射轉換 region 太耗時 -此案要 300 ms
                        //    *elseif(strstr (Class, 'region') >= 0)
                        //affine_trans_region (OBJ, OBJ_Affine, Hom_Mat_2D_Invert, 'nearest_neighbor')
                    }
                    else
                    {
                        //OBJ 是空物件（例.沒有 chipping）
                        HOperatorSet.SetDictObject(ho_OBJ, hv_PANEL_LINEs_ALL_Invert_Affine_Dict,
                            hv_ParamName);
                        continue;
                    }

                    HOperatorSet.SetDictObject(ho_OBJ_Affine, hv_PANEL_LINEs_ALL_Invert_Affine_Dict,
                        hv_ParamName);

                    hv_t2.Dispose();
                    HOperatorSet.CountSeconds(out hv_t2);
                    //t := (t2-t1)*1000
                }
                //count_seconds (T2)
                //T := (T2-T1)*1000
                ho_OBJ.Dispose();
                ho_OBJ_Affine.Dispose();

                hv_GenParamValue.Dispose();
                hv_Length.Dispose();
                hv_Index.Dispose();
                hv_t1.Dispose();
                hv_ParamName.Dispose();
                hv_Class.Dispose();
                hv_t2.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_OBJ.Dispose();
                ho_OBJ_Affine.Dispose();

                hv_GenParamValue.Dispose();
                hv_Length.Dispose();
                hv_Index.Dispose();
                hv_t1.Dispose();
                hv_ParamName.Dispose();
                hv_Class.Dispose();
                hv_t2.Dispose();

                
            }
        }

        public void PANEL_OBJECT_AFFINE_TO_ORTHOGONAL(HObject ho_Image, HObject ho_PANEL_WHOLE_ROI_Xld,
            HObject ho_PANEL_WHOLE_Xld, HObject ho_PANEL_AA_Xld, HObject ho_PANEL_PCB_Xld,
            HObject ho_PANEL_COF_Xld, out HObject ho_Image_ORTH, out HObject ho_PANEL_WHOLE_ROI_Xld_ORTH,
            out HObject ho_PANEL_WHOLE_Xld_ORTH, out HObject ho_PANEL_AA_Xld_ORTH, out HObject ho_PANEL_AA_FIT_R2_CONT_ORTH,
            out HObject ho_PANEL_COF_Xld_ORTH, out HObject ho_PANEL_PCB_Xld_ORTH, out HTuple hv_Hom_Mat2D_ORTH)
        {



            // Local iconic variables 

            HObject ho_PANEL_AA_FIT_R2_CONT;

            // Local control variables 

            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Length1 = new HTuple();
            HTuple hv_Length2 = new HTuple(), hv_PointOrder = new HTuple();
            HTuple hv_AngOFM = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_ROI_Xld_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_Xld_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_Xld_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_FIT_R2_CONT_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_COF_Xld_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_Xld_ORTH);
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_FIT_R2_CONT);
            hv_Hom_Mat2D_ORTH = new HTuple();
            try
            {
                //* 導正
                //將 AA Region，擬合成 R2，並取得 旋轉角度
                //gen_contour_region_xld (PANEL_AA_Xld, PANEL_AA_CONT, 'border')
                hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_Length1.Dispose(); hv_Length2.Dispose(); hv_PointOrder.Dispose();
                HOperatorSet.FitRectangle2ContourXld(ho_PANEL_AA_Xld, "tukey", -1, 0, 0, 3,
                    2, out hv_Row, out hv_Column, out hv_Phi, out hv_Length1, out hv_Length2,
                    out hv_PointOrder);
                ho_PANEL_AA_FIT_R2_CONT.Dispose();
                HOperatorSet.GenRectangle2ContourXld(out ho_PANEL_AA_FIT_R2_CONT, hv_Row, hv_Column,
                    hv_Phi, hv_Length1, hv_Length2);
                //旋轉
                if ((int)(new HTuple(hv_Phi.TupleGreaterEqual(0))) != 0)
                {
                    hv_AngOFM.Dispose();
                    hv_AngOFM = 90.0;
                }
                else
                {
                    hv_AngOFM.Dispose();
                    hv_AngOFM = -90.0;
                }
                hv_HomMat2DIdentity.Dispose();
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Hom_Mat2D_ORTH.Dispose();
                    HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, (hv_AngOFM.TupleRad()) - hv_Phi,
                        hv_Column, hv_Row, out hv_Hom_Mat2D_ORTH);
                }
                //affine_trans_image (Image_RotRst, Image_RotRst_OFM, HomMat2DRotate, 'constant', 'false')
                //affine_trans_image (Image_illum, Image_illum_OFM, HomMat2DRotate, 'constant', 'false')
                //affine_trans_image (Image_Emphasize, Image_Emphasize_OFM, HomMat2DRotate, 'constant', 'false')
                ho_Image_ORTH.Dispose();
                HOperatorSet.AffineTransImage(ho_Image, out ho_Image_ORTH, hv_Hom_Mat2D_ORTH,
                    "constant", "false");
                ho_PANEL_WHOLE_ROI_Xld_ORTH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PANEL_WHOLE_ROI_Xld, out ho_PANEL_WHOLE_ROI_Xld_ORTH,
                    hv_Hom_Mat2D_ORTH);
                ho_PANEL_WHOLE_Xld_ORTH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PANEL_WHOLE_Xld, out ho_PANEL_WHOLE_Xld_ORTH,
                    hv_Hom_Mat2D_ORTH);
                ho_PANEL_AA_Xld_ORTH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PANEL_AA_Xld, out ho_PANEL_AA_Xld_ORTH,
                    hv_Hom_Mat2D_ORTH);
                ho_PANEL_COF_Xld_ORTH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PANEL_COF_Xld, out ho_PANEL_COF_Xld_ORTH,
                    hv_Hom_Mat2D_ORTH);
                ho_PANEL_PCB_Xld_ORTH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PANEL_PCB_Xld, out ho_PANEL_PCB_Xld_ORTH,
                    hv_Hom_Mat2D_ORTH);
                ho_PANEL_AA_FIT_R2_CONT_ORTH.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PANEL_AA_FIT_R2_CONT, out ho_PANEL_AA_FIT_R2_CONT_ORTH,
                    hv_Hom_Mat2D_ORTH);


                ho_PANEL_AA_FIT_R2_CONT.Dispose();

                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_PointOrder.Dispose();
                hv_AngOFM.Dispose();
                hv_HomMat2DIdentity.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_PANEL_AA_FIT_R2_CONT.Dispose();

                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_PointOrder.Dispose();
                hv_AngOFM.Dispose();
                hv_HomMat2DIdentity.Dispose();

                
            }
        }

        public void PANEL_REGION_SEGMENT(HObject ho_Image, out HObject ho_PANEL_WHOLE_Xld,
            out HObject ho_PANEL_AA_Xld, out HObject ho_PANEL_COF_Xld, out HObject ho_PANEL_PCB_Xld,
            HTuple hv_ParamsDict)
        {




            // Local iconic variables 

            HObject ho_Region, ho_PANEL_WHOLE_TEMP_REGION;
            HObject ho_PANEL_TEMP_AA_PCB, ho_ConnectedRegions, ho_PANEL_AA_TEMP_REGION;
            HObject ho_RegionDifference, ho_ConnectedRegions2, ho_SelectedRegions4;
            HObject ho_PANEL_PCB_REGION, ho_COF_Union, ho_RegionOpening;
            HObject ho_ConnectedRegions1, ho_SelectedRegions, ho_PANEL_COF_REGION;
            HObject ho_RegionClosing, ho_RegionBorder, ho_RegionOpening1;
            HObject ho_ConnectedRegions3, ho_SelectedRegions1, ho_RegionUnion2;
            HObject ho_RegionDilation, ho_Skeleton, ho_ConnectedRegions5;
            HObject ho_SelectedRegions3, ho_UP_LINE_REGION, ho_SelectedRegions2;
            HObject ho_BT_LINE_REGION, ho_CONN_UP_LINE_REGION, ho_CONN_BT_LINE_REGION;
            HObject ho_CONN_HOR_LINEs_REGION, ho_CONN_HOR_LINEs_REGION_Dilation;
            HObject ho_RegionDifference1, ho_ConnectedRegions4, ho_PANEL_AA_REGION;
            HObject ho_RegionUnion, ho_RegionUnion1, ho_PANEL_WHOLE_REGION;

            // Local control variables 

            HTuple hv_ProductSpecDict = new HTuple(), hv_cof_width = new HTuple();
            HTuple hv_cof_height = new HTuple(), hv_COF_Width = new HTuple();
            HTuple hv_COF_Height = new HTuple(), hv_Width = new HTuple();
            HTuple hv_Height = new HTuple(), hv_glass_width = new HTuple();
            HTuple hv_GLASS_Width = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_Xld);
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_Xld);
            HOperatorSet.GenEmptyObj(out ho_PANEL_COF_Xld);
            HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_Xld);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_TEMP_REGION);
            HOperatorSet.GenEmptyObj(out ho_PANEL_TEMP_AA_PCB);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_TEMP_REGION);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_PANEL_PCB_REGION);
            HOperatorSet.GenEmptyObj(out ho_COF_Union);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_PANEL_COF_REGION);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_RegionBorder);
            HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion2);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_Skeleton);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions5);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions3);
            HOperatorSet.GenEmptyObj(out ho_UP_LINE_REGION);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
            HOperatorSet.GenEmptyObj(out ho_BT_LINE_REGION);
            HOperatorSet.GenEmptyObj(out ho_CONN_UP_LINE_REGION);
            HOperatorSet.GenEmptyObj(out ho_CONN_BT_LINE_REGION);
            HOperatorSet.GenEmptyObj(out ho_CONN_HOR_LINEs_REGION);
            HOperatorSet.GenEmptyObj(out ho_CONN_HOR_LINEs_REGION_Dilation);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference1);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions4);
            HOperatorSet.GenEmptyObj(out ho_PANEL_AA_REGION);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
            HOperatorSet.GenEmptyObj(out ho_PANEL_WHOLE_REGION);
            try
            {
                hv_ProductSpecDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "ProductSpecDict", out hv_ProductSpecDict);
                hv_cof_width.Dispose();
                HOperatorSet.GetDictTuple(hv_ProductSpecDict, "cof_width", out hv_cof_width);
                hv_cof_height.Dispose();
                HOperatorSet.GetDictTuple(hv_ProductSpecDict, "cof_height", out hv_cof_height);

                //COF
                hv_COF_Width.Dispose();
                hv_COF_Width = new HTuple(hv_cof_width);
                hv_COF_Height.Dispose();
                hv_COF_Height = new HTuple(hv_cof_height);

                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                //導角玻璃
                hv_ProductSpecDict.Dispose();
                HOperatorSet.GetDictTuple(hv_ParamsDict, "ProductSpecDict", out hv_ProductSpecDict);
                hv_glass_width.Dispose();
                HOperatorSet.GetDictTuple(hv_ProductSpecDict, "glass_width", out hv_glass_width);
                hv_GLASS_Width.Dispose();
                hv_GLASS_Width = new HTuple(hv_glass_width);



                ho_Region.Dispose();
                HOperatorSet.Threshold(ho_Image, out ho_Region, 45, 255);
                ho_PANEL_WHOLE_TEMP_REGION.Dispose();
                HOperatorSet.FillUpShape(ho_Region, out ho_PANEL_WHOLE_TEMP_REGION, "area",
                    1, 5e4);
                //（注）在背景處 靠中間有高灰階干擾

                //* 取得 AA 區 (樣板)
                //正常下 開運算後 只剩 AA 和 PCB

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_PANEL_TEMP_AA_PCB.Dispose();
                    HOperatorSet.OpeningRectangle1(ho_PANEL_WHOLE_TEMP_REGION, out ho_PANEL_TEMP_AA_PCB,
                        3, hv_COF_Height * 2);
                }
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_PANEL_TEMP_AA_PCB, out ho_ConnectedRegions);
                ho_PANEL_AA_TEMP_REGION.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_PANEL_AA_TEMP_REGION,
                    "max_area", 70);



                //* 取得 PCB 區
                //1.PCB 板會有 單1塊 和 分離的 2塊
                ho_RegionDifference.Dispose();
                HOperatorSet.Difference(ho_PANEL_TEMP_AA_PCB, ho_PANEL_AA_TEMP_REGION, out ho_RegionDifference
                    );
                ho_ConnectedRegions2.Dispose();
                HOperatorSet.Connection(ho_RegionDifference, out ho_ConnectedRegions2);
                ho_SelectedRegions4.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions2, out ho_SelectedRegions4, "area",
                    "and", 5e5, 9e9);
                ho_PANEL_PCB_REGION.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions4, out ho_PANEL_PCB_REGION);
                ho_PANEL_PCB_Xld.Dispose();
                HOperatorSet.GenContourRegionXld(ho_PANEL_PCB_REGION, out ho_PANEL_PCB_Xld,
                    "border");


                //* 取得每塊 COF Region
                ho_COF_Union.Dispose();
                HOperatorSet.Difference(ho_PANEL_WHOLE_TEMP_REGION, ho_PANEL_TEMP_AA_PCB, out ho_COF_Union
                    );
                ho_RegionOpening.Dispose();
                HOperatorSet.OpeningRectangle1(ho_COF_Union, out ho_RegionOpening, 21, 3);
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions1);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions, (new HTuple("rectangularity")).TupleConcat(
                    "area"), "and", (new HTuple(0.9)).TupleConcat(2e5), (new HTuple(1.0)).TupleConcat(
                    8e5));
                ho_PANEL_COF_REGION.Dispose();
                HOperatorSet.SortRegion(ho_SelectedRegions, out ho_PANEL_COF_REGION, "character",
                    "true", "row");
                ho_PANEL_COF_Xld.Dispose();
                HOperatorSet.GenContourRegionXld(ho_PANEL_COF_REGION, out ho_PANEL_COF_Xld,
                    "border");

                //* 精準捉出 AA 區
                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenter(ho_PANEL_AA_TEMP_REGION, out hv_Area, out hv_Row, out hv_Column);
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingRectangle1(ho_PANEL_AA_TEMP_REGION, out ho_RegionClosing,
                    65, 3);
                ho_PANEL_AA_TEMP_REGION.Dispose();
                HOperatorSet.FillUp(ho_RegionClosing, out ho_PANEL_AA_TEMP_REGION);
                ho_RegionBorder.Dispose();
                HOperatorSet.Boundary(ho_PANEL_AA_TEMP_REGION, out ho_RegionBorder, "inner");
                ho_RegionOpening1.Dispose();
                HOperatorSet.OpeningRectangle1(ho_RegionBorder, out ho_RegionOpening1, 3, 1);
                ho_ConnectedRegions3.Dispose();
                HOperatorSet.Connection(ho_RegionOpening1, out ho_ConnectedRegions3);
                //選擇上側的 region 水平邊緣
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions3, out ho_SelectedRegions1, "row",
                    "and", 25, hv_Row);
                //當 PANEL 放斜時，則有些 垂直 region 不會消失，需再濾除
                ho_RegionUnion2.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions1, out ho_RegionUnion2);
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_RegionUnion2, out ho_RegionDilation, 7,
                    3);
                ho_Skeleton.Dispose();
                HOperatorSet.Skeleton(ho_RegionDilation, out ho_Skeleton);
                ho_ConnectedRegions5.Dispose();
                HOperatorSet.Connection(ho_Skeleton, out ho_ConnectedRegions5);
                ho_SelectedRegions3.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions5, out ho_SelectedRegions3, "contlength",
                    "and", 5e2, 9e9);
                ho_UP_LINE_REGION.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions3, out ho_UP_LINE_REGION);



                //選擇下側的 region 水平邊緣
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_SelectedRegions2.Dispose();
                    HOperatorSet.SelectShape(ho_ConnectedRegions3, out ho_SelectedRegions2, "row",
                        "and", hv_Row, hv_Height - 25);
                }
                //當 PANEL 放斜時，則有些 垂直 region 不會消失，需再濾除
                ho_RegionUnion2.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions2, out ho_RegionUnion2);
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_RegionUnion2, out ho_RegionDilation, 7,
                    3);
                ho_Skeleton.Dispose();
                HOperatorSet.Skeleton(ho_RegionDilation, out ho_Skeleton);
                ho_ConnectedRegions5.Dispose();
                HOperatorSet.Connection(ho_Skeleton, out ho_ConnectedRegions5);
                ho_SelectedRegions3.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions5, out ho_SelectedRegions3, "contlength",
                    "and", 5e2, 9e9);
                ho_BT_LINE_REGION.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions3, out ho_BT_LINE_REGION);


                ho_CONN_UP_LINE_REGION.Dispose();
                SAMPLING_LINE_REGION_CONNECT(ho_Image, ho_UP_LINE_REGION, out ho_CONN_UP_LINE_REGION,
                    "horizontal", 10, 50);
                ho_CONN_BT_LINE_REGION.Dispose();
                SAMPLING_LINE_REGION_CONNECT(ho_Image, ho_BT_LINE_REGION, out ho_CONN_BT_LINE_REGION,
                    "horizontal", 10, 50);
                ho_CONN_HOR_LINEs_REGION.Dispose();
                HOperatorSet.Union2(ho_CONN_UP_LINE_REGION, ho_CONN_BT_LINE_REGION, out ho_CONN_HOR_LINEs_REGION
                    );
                //PANEL 放太斜，雖然扣掉邊線，但對角像素仍有相連可能
                ho_CONN_HOR_LINEs_REGION_Dilation.Dispose();
                HOperatorSet.DilationRectangle1(ho_CONN_HOR_LINEs_REGION, out ho_CONN_HOR_LINEs_REGION_Dilation,
                    3, 3);
                ho_RegionDifference1.Dispose();
                HOperatorSet.Difference(ho_PANEL_AA_TEMP_REGION, ho_CONN_HOR_LINEs_REGION_Dilation,
                    out ho_RegionDifference1);
                ho_ConnectedRegions4.Dispose();
                HOperatorSet.Connection(ho_RegionDifference1, out ho_ConnectedRegions4);
                ho_PANEL_AA_REGION.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions4, out ho_PANEL_AA_REGION, "max_area",
                    70);
                ho_PANEL_AA_Xld.Dispose();
                HOperatorSet.GenContourRegionXld(ho_PANEL_AA_REGION, out ho_PANEL_AA_Xld, "border");

                //* 整合 PANEL 元件
                //取得 背景干擾 region
                ho_RegionUnion.Dispose();
                HOperatorSet.Union2(ho_PANEL_AA_REGION, ho_PANEL_COF_REGION, out ho_RegionUnion
                    );
                ho_RegionUnion1.Dispose();
                HOperatorSet.Union2(ho_RegionUnion, ho_PANEL_PCB_REGION, out ho_RegionUnion1
                    );
                ho_PANEL_WHOLE_REGION.Dispose();
                HOperatorSet.ClosingRectangle1(ho_RegionUnion1, out ho_PANEL_WHOLE_REGION,
                    25, 25);
                ho_PANEL_WHOLE_Xld.Dispose();
                HOperatorSet.GenContourRegionXld(ho_PANEL_WHOLE_REGION, out ho_PANEL_WHOLE_Xld,
                    "border");
                ho_Region.Dispose();
                ho_PANEL_WHOLE_TEMP_REGION.Dispose();
                ho_PANEL_TEMP_AA_PCB.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_PANEL_AA_TEMP_REGION.Dispose();
                ho_RegionDifference.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_PANEL_PCB_REGION.Dispose();
                ho_COF_Union.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions.Dispose();
                ho_PANEL_COF_REGION.Dispose();
                ho_RegionClosing.Dispose();
                ho_RegionBorder.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_RegionUnion2.Dispose();
                ho_RegionDilation.Dispose();
                ho_Skeleton.Dispose();
                ho_ConnectedRegions5.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_UP_LINE_REGION.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_BT_LINE_REGION.Dispose();
                ho_CONN_UP_LINE_REGION.Dispose();
                ho_CONN_BT_LINE_REGION.Dispose();
                ho_CONN_HOR_LINEs_REGION.Dispose();
                ho_CONN_HOR_LINEs_REGION_Dilation.Dispose();
                ho_RegionDifference1.Dispose();
                ho_ConnectedRegions4.Dispose();
                ho_PANEL_AA_REGION.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionUnion1.Dispose();
                ho_PANEL_WHOLE_REGION.Dispose();

                hv_ProductSpecDict.Dispose();
                hv_cof_width.Dispose();
                hv_cof_height.Dispose();
                hv_COF_Width.Dispose();
                hv_COF_Height.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Region.Dispose();
                ho_PANEL_WHOLE_TEMP_REGION.Dispose();
                ho_PANEL_TEMP_AA_PCB.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_PANEL_AA_TEMP_REGION.Dispose();
                ho_RegionDifference.Dispose();
                ho_ConnectedRegions2.Dispose();
                ho_SelectedRegions4.Dispose();
                ho_PANEL_PCB_REGION.Dispose();
                ho_COF_Union.Dispose();
                ho_RegionOpening.Dispose();
                ho_ConnectedRegions1.Dispose();
                ho_SelectedRegions.Dispose();
                ho_PANEL_COF_REGION.Dispose();
                ho_RegionClosing.Dispose();
                ho_RegionBorder.Dispose();
                ho_RegionOpening1.Dispose();
                ho_ConnectedRegions3.Dispose();
                ho_SelectedRegions1.Dispose();
                ho_RegionUnion2.Dispose();
                ho_RegionDilation.Dispose();
                ho_Skeleton.Dispose();
                ho_ConnectedRegions5.Dispose();
                ho_SelectedRegions3.Dispose();
                ho_UP_LINE_REGION.Dispose();
                ho_SelectedRegions2.Dispose();
                ho_BT_LINE_REGION.Dispose();
                ho_CONN_UP_LINE_REGION.Dispose();
                ho_CONN_BT_LINE_REGION.Dispose();
                ho_CONN_HOR_LINEs_REGION.Dispose();
                ho_CONN_HOR_LINEs_REGION_Dilation.Dispose();
                ho_RegionDifference1.Dispose();
                ho_ConnectedRegions4.Dispose();
                ho_PANEL_AA_REGION.Dispose();
                ho_RegionUnion.Dispose();
                ho_RegionUnion1.Dispose();
                ho_PANEL_WHOLE_REGION.Dispose();

                hv_ProductSpecDict.Dispose();
                hv_cof_width.Dispose();
                hv_cof_height.Dispose();
                hv_COF_Width.Dispose();
                hv_COF_Height.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_glass_width.Dispose();
                hv_GLASS_Width.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();

                
            }
        }

        public void REF_EDGE4_FILTER(HObject ho_Image, HObject ho_Edge, HObject ho_Ref_Edge,
            out HObject ho_Edge_Filter, HTuple hv_LineDir, HTuple hv_RefDist, HTuple hv_FilterLengthThr,
            HTuple hv_DistThr, HTuple hv_AngThr)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho__e_Line = null, ho__ref_Edge = null;
            HObject ho__ref_Edge_Num_ = null;

            // Local control variables 

            HTuple hv_e_Num = new HTuple(), hv_Index = new HTuple();
            HTuple hv__e_Len = new HTuple(), hv_e_RowP = new HTuple();
            HTuple hv_e_ColP = new HTuple(), hv_e_Phi = new HTuple();
            HTuple hv_e_ang = new HTuple(), hv_Ang_ORTH = new HTuple();
            HTuple hv_dAng = new HTuple(), hv_RowRange = new HTuple();
            HTuple hv_Area = new HTuple(), hv__e_Row = new HTuple();
            HTuple hv__e_Col = new HTuple(), hv__ref_Edge_Num = new HTuple();
            HTuple hv_ref_RowP = new HTuple(), hv_ref_ColP = new HTuple();
            HTuple hv_ref_Phi = new HTuple(), hv_ref_Ang = new HTuple();
            HTuple hv_e_Ang = new HTuple(), hv_ref_Area = new HTuple();
            HTuple hv_ref_Row = new HTuple(), hv_ref_Column = new HTuple();
            HTuple hv_e_Area1 = new HTuple(), hv_e_Row = new HTuple();
            HTuple hv_e_Column = new HTuple(), hv_MinDist = new HTuple();
            HTuple hv_MaxDist = new HTuple(), hv_dROW = new HTuple();
            HTuple hv_dCOL = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Edge_Filter);
            HOperatorSet.GenEmptyObj(out ho__e_Line);
            HOperatorSet.GenEmptyObj(out ho__ref_Edge);
            HOperatorSet.GenEmptyObj(out ho__ref_Edge_Num_);
            try
            {

                //跟 參考 edge 比較 角度 和 距離 (edge1 的 強健性佳)
                ho_Edge_Filter.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Edge_Filter);

                hv_e_Num.Dispose();
                HOperatorSet.CountObj(ho_Edge, out hv_e_Num);
                HTuple end_val5 = hv_e_Num;
                HTuple step_val5 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val5, step_val5); hv_Index = hv_Index.TupleAdd(step_val5))
                {

                    ho__e_Line.Dispose();
                    HOperatorSet.SelectObj(ho_Edge, out ho__e_Line, hv_Index);
                    hv__e_Len.Dispose();
                    HOperatorSet.LengthXld(ho__e_Line, out hv__e_Len);

                    if ((int)(new HTuple(hv__e_Len.TupleLess(hv_FilterLengthThr))) != 0)
                    {
                        continue;
                    }

                    //跟 正交角度 相比

                    //gen_region_line (ROI_0, 57.0195, 50.4101, 254.57, 75.5317)
                    //r := [57.0195,254.57]
                    //c := [50.4101,75.5317]
                    //gen_contour_polygon_xld (test, r, c)
                    //get_contour_xld (test, rP, cP)
                    //line_orientation (rP[1], c[1], rP[0], c[0], p)
                    //t_ang := deg(p)

                    hv_e_RowP.Dispose(); hv_e_ColP.Dispose();
                    HOperatorSet.GetContourXld(ho__e_Line, out hv_e_RowP, out hv_e_ColP);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_e_Phi.Dispose();
                        HOperatorSet.LineOrientation(hv_e_RowP.TupleSelect(0), hv_e_ColP.TupleSelect(
                            0), hv_e_RowP.TupleSelect(1), hv_e_ColP.TupleSelect(1), out hv_e_Phi);
                    }
                    hv_e_ang.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_e_ang = ((hv_e_Phi.TupleDeg()
                            )).TupleAbs();
                    }
                    if ((int)(new HTuple(hv_LineDir.TupleEqual("vertical"))) != 0)
                    {
                        hv_Ang_ORTH.Dispose();
                        hv_Ang_ORTH = 90.0;
                        hv_dAng.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_dAng = ((hv_Ang_ORTH - hv_e_ang)).TupleAbs()
                                ;
                        }
                    }
                    else
                    {
                        hv_Ang_ORTH.Dispose();
                        hv_Ang_ORTH = 0.0;
                        hv_dAng.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_dAng = ((hv_Ang_ORTH - hv_e_ang)).TupleAbs()
                                ;
                        }
                    }
                    if ((int)(new HTuple(hv_dAng.TupleGreater(2.0))) != 0)
                    {
                        continue;
                    }


                    hv_RowRange.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowRange = hv__e_Len / 4;
                    }

                    hv_Area.Dispose(); hv__e_Row.Dispose(); hv__e_Col.Dispose();
                    HOperatorSet.AreaCenterPointsXld(ho__e_Line, out hv_Area, out hv__e_Row,
                        out hv__e_Col);
                    //選出和 Edge 對應 參考的 Edge 線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__ref_Edge.Dispose();
                        HOperatorSet.SelectShapeXld(ho_Ref_Edge, out ho__ref_Edge, "row_points",
                            "and", hv__e_Row - hv_RowRange, hv__e_Row + hv_RowRange);
                    }
                    hv__ref_Edge_Num.Dispose();
                    HOperatorSet.CountObj(ho__ref_Edge, out hv__ref_Edge_Num);

                    if ((int)(new HTuple(hv__ref_Edge_Num.TupleEqual(0))) != 0)
                    {
                        //如果沒有找到 對應的 Edge (可能 自己就偏離太多)
                        continue;
                    }
                    //確保只選到1條
                    ho__ref_Edge_Num_.Dispose();
                    HOperatorSet.SelectObj(ho__ref_Edge, out ho__ref_Edge_Num_, 1);

                    //比較角度
                    hv_ref_RowP.Dispose(); hv_ref_ColP.Dispose();
                    HOperatorSet.GetContourXld(ho__ref_Edge, out hv_ref_RowP, out hv_ref_ColP);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ref_Phi.Dispose();
                        HOperatorSet.LineOrientation(hv_ref_RowP.TupleSelect(0), hv_ref_ColP.TupleSelect(
                            0), hv_ref_RowP.TupleSelect(1), hv_ref_ColP.TupleSelect(1), out hv_ref_Phi);
                    }
                    hv_ref_Ang.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ref_Ang = ((hv_ref_Phi.TupleDeg()
                            )).TupleAbs();
                    }

                    hv_e_RowP.Dispose(); hv_e_ColP.Dispose();
                    HOperatorSet.GetContourXld(ho__e_Line, out hv_e_RowP, out hv_e_ColP);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_e_Phi.Dispose();
                        HOperatorSet.LineOrientation(hv_e_RowP.TupleSelect(0), hv_e_ColP.TupleSelect(
                            0), hv_e_RowP.TupleSelect(1), hv_e_ColP.TupleSelect(1), out hv_e_Phi);
                    }
                    hv_e_Ang.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_e_Ang = ((hv_e_Phi.TupleDeg()
                            )).TupleAbs();
                    }

                    hv_dAng.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_dAng = ((hv_ref_Ang - hv_e_Ang)).TupleAbs()
                            ;
                    }
                    if ((int)(new HTuple(hv_dAng.TupleGreater(hv_AngThr))) != 0)
                    {
                        //如果 邊緣角度 和 參考邊緣角度差太多
                        continue;
                    }

                    //比較距離
                    hv_ref_Area.Dispose(); hv_ref_Row.Dispose(); hv_ref_Column.Dispose();
                    HOperatorSet.AreaCenterPointsXld(ho__ref_Edge, out hv_ref_Area, out hv_ref_Row,
                        out hv_ref_Column);
                    hv_e_Area1.Dispose(); hv_e_Row.Dispose(); hv_e_Column.Dispose();
                    HOperatorSet.AreaCenterPointsXld(ho__e_Line, out hv_e_Area1, out hv_e_Row,
                        out hv_e_Column);

                    hv_MinDist.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_MinDist = hv_RefDist - hv_DistThr;
                    }
                    hv_MaxDist.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_MaxDist = hv_RefDist + hv_DistThr;
                    }

                    if ((int)(new HTuple(hv_LineDir.TupleEqual("vertical"))) != 0)
                    {
                        hv_dROW.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_dROW = ((hv_ref_Column - hv_e_Column)).TupleAbs()
                                ;
                        }
                        if ((int)((new HTuple(hv_dROW.TupleLess(hv_MinDist))).TupleOr(new HTuple(hv_dROW.TupleGreater(
                            hv_MaxDist)))) != 0)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        hv_dCOL.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_dCOL = ((hv_ref_Row - hv_e_Row)).TupleAbs()
                                ;
                        }
                        if ((int)((new HTuple(hv_dCOL.TupleLess(hv_MinDist))).TupleOr(new HTuple(hv_dCOL.TupleGreater(
                            hv_MaxDist)))) != 0)
                        {
                            continue;
                        }
                    }

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Edge_Filter, ho__e_Line, out ExpTmpOutVar_0);
                        ho_Edge_Filter.Dispose();
                        ho_Edge_Filter = ExpTmpOutVar_0;
                    }
                }
                ho__e_Line.Dispose();
                ho__ref_Edge.Dispose();
                ho__ref_Edge_Num_.Dispose();

                hv_e_Num.Dispose();
                hv_Index.Dispose();
                hv__e_Len.Dispose();
                hv_e_RowP.Dispose();
                hv_e_ColP.Dispose();
                hv_e_Phi.Dispose();
                hv_e_ang.Dispose();
                hv_Ang_ORTH.Dispose();
                hv_dAng.Dispose();
                hv_RowRange.Dispose();
                hv_Area.Dispose();
                hv__e_Row.Dispose();
                hv__e_Col.Dispose();
                hv__ref_Edge_Num.Dispose();
                hv_ref_RowP.Dispose();
                hv_ref_ColP.Dispose();
                hv_ref_Phi.Dispose();
                hv_ref_Ang.Dispose();
                hv_e_Ang.Dispose();
                hv_ref_Area.Dispose();
                hv_ref_Row.Dispose();
                hv_ref_Column.Dispose();
                hv_e_Area1.Dispose();
                hv_e_Row.Dispose();
                hv_e_Column.Dispose();
                hv_MinDist.Dispose();
                hv_MaxDist.Dispose();
                hv_dROW.Dispose();
                hv_dCOL.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__e_Line.Dispose();
                ho__ref_Edge.Dispose();
                ho__ref_Edge_Num_.Dispose();

                hv_e_Num.Dispose();
                hv_Index.Dispose();
                hv__e_Len.Dispose();
                hv_e_RowP.Dispose();
                hv_e_ColP.Dispose();
                hv_e_Phi.Dispose();
                hv_e_ang.Dispose();
                hv_Ang_ORTH.Dispose();
                hv_dAng.Dispose();
                hv_RowRange.Dispose();
                hv_Area.Dispose();
                hv__e_Row.Dispose();
                hv__e_Col.Dispose();
                hv__ref_Edge_Num.Dispose();
                hv_ref_RowP.Dispose();
                hv_ref_ColP.Dispose();
                hv_ref_Phi.Dispose();
                hv_ref_Ang.Dispose();
                hv_e_Ang.Dispose();
                hv_ref_Area.Dispose();
                hv_ref_Row.Dispose();
                hv_ref_Column.Dispose();
                hv_e_Area1.Dispose();
                hv_e_Row.Dispose();
                hv_e_Column.Dispose();
                hv_MinDist.Dispose();
                hv_MaxDist.Dispose();
                hv_dROW.Dispose();
                hv_dCOL.Dispose();

                
            }
        }

        public void REF_EXIST_EDGE_FILTER(HObject ho_Image, HObject ho_Edges, HObject ho_Ref_Edges,
            out HObject ho_Edges_Filter, HTuple hv_LineDir)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho__e_Line = null, ho__ref_Edge = null;
            HObject ho__ref_Edge_Num_ = null;

            // Local control variables 

            HTuple hv_e_Num = new HTuple(), hv_Index = new HTuple();
            HTuple hv__e_Len = new HTuple(), hv_RowRange = new HTuple();
            HTuple hv_Area = new HTuple(), hv__e_Row = new HTuple();
            HTuple hv__e_Col = new HTuple(), hv__ref_Edge_Num = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Edges_Filter);
            HOperatorSet.GenEmptyObj(out ho__e_Line);
            HOperatorSet.GenEmptyObj(out ho__ref_Edge);
            HOperatorSet.GenEmptyObj(out ho__ref_Edge_Num_);
            try
            {
                //參考 edge 是否存在
                ho_Edges_Filter.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Edges_Filter);

                hv_e_Num.Dispose();
                HOperatorSet.CountObj(ho_Edges, out hv_e_Num);
                HTuple end_val4 = hv_e_Num;
                HTuple step_val4 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val4, step_val4); hv_Index = hv_Index.TupleAdd(step_val4))
                {

                    ho__e_Line.Dispose();
                    HOperatorSet.SelectObj(ho_Edges, out ho__e_Line, hv_Index);
                    hv__e_Len.Dispose();
                    HOperatorSet.LengthXld(ho__e_Line, out hv__e_Len);

                    hv_RowRange.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowRange = hv__e_Len / 4;
                    }

                    hv_Area.Dispose(); hv__e_Row.Dispose(); hv__e_Col.Dispose();
                    HOperatorSet.AreaCenterPointsXld(ho__e_Line, out hv_Area, out hv__e_Row,
                        out hv__e_Col);
                    //選出和 Edge 對應 參考的 Edge 線
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho__ref_Edge.Dispose();
                        HOperatorSet.SelectShapeXld(ho_Ref_Edges, out ho__ref_Edge, "row_points",
                            "and", hv__e_Row - hv_RowRange, hv__e_Row + hv_RowRange);
                    }
                    hv__ref_Edge_Num.Dispose();
                    HOperatorSet.CountObj(ho__ref_Edge, out hv__ref_Edge_Num);

                    if ((int)(new HTuple(hv__ref_Edge_Num.TupleEqual(0))) != 0)
                    {
                        //如果沒有找到 對應的 Edge (可能 自己就偏離太多)
                        continue;
                    }
                    //確保只選到1條
                    ho__ref_Edge_Num_.Dispose();
                    HOperatorSet.SelectObj(ho__ref_Edge, out ho__ref_Edge_Num_, 1);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Edges_Filter, ho__e_Line, out ExpTmpOutVar_0);
                        ho_Edges_Filter.Dispose();
                        ho_Edges_Filter = ExpTmpOutVar_0;
                    }
                }

                ho__e_Line.Dispose();
                ho__ref_Edge.Dispose();
                ho__ref_Edge_Num_.Dispose();

                hv_e_Num.Dispose();
                hv_Index.Dispose();
                hv__e_Len.Dispose();
                hv_RowRange.Dispose();
                hv_Area.Dispose();
                hv__e_Row.Dispose();
                hv__e_Col.Dispose();
                hv__ref_Edge_Num.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho__e_Line.Dispose();
                ho__ref_Edge.Dispose();
                ho__ref_Edge_Num_.Dispose();

                hv_e_Num.Dispose();
                hv_Index.Dispose();
                hv__e_Len.Dispose();
                hv_RowRange.Dispose();
                hv_Area.Dispose();
                hv__e_Row.Dispose();
                hv__e_Col.Dispose();
                hv__ref_Edge_Num.Dispose();

                
            }
        }

        public void SAMPLING_LINE_REGION_CONNECT(HObject ho_Image, HObject ho_RegionLine,
            out HObject ho_ConnLineRegion, HTuple hv_Dir, HTuple hv_CutPointNum, HTuple hv_SamplingNum)
        {




            // Local iconic variables 

            HObject ho_LINE_Xld;

            // Local control variables 

            HTuple hv_T1 = new HTuple(), hv_Rows = new HTuple();
            HTuple hv_Columns = new HTuple(), hv_sidx = new HTuple();
            HTuple hv_ROWs = new HTuple(), hv_COLs = new HTuple();
            HTuple hv_Index = new HTuple(), hv_T2 = new HTuple(), hv_T = new HTuple();
            HTuple hv_ROWs1 = new HTuple(), hv_COLs1 = new HTuple();
            HTuple hv_ROWs2 = new HTuple(), hv_COLs2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ConnLineRegion);
            HOperatorSet.GenEmptyObj(out ho_LINE_Xld);
            try
            {
                hv_T1.Dispose();
                HOperatorSet.CountSeconds(out hv_T1);
                hv_Rows.Dispose(); hv_Columns.Dispose();
                HOperatorSet.GetRegionPoints(ho_RegionLine, out hv_Rows, out hv_Columns);

                if ((int)(new HTuple(hv_Dir.TupleEqual("vertical"))) != 0)
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_Rows, out hv_sidx);
                }
                else
                {
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_Columns, out hv_sidx);
                }

                //按順序重構 point
                hv_ROWs.Dispose();
                hv_ROWs = new HTuple();
                hv_COLs.Dispose();
                hv_COLs = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_sidx.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ROWs = hv_ROWs.TupleConcat(
                                hv_Rows.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_ROWs.Dispose();
                            hv_ROWs = ExpTmpLocalVar_ROWs;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_COLs = hv_COLs.TupleConcat(
                                hv_Columns.TupleSelect(hv_sidx.TupleSelect(hv_Index)));
                            hv_COLs.Dispose();
                            hv_COLs = ExpTmpLocalVar_COLs;
                        }
                    }
                }
                hv_T2.Dispose();
                HOperatorSet.CountSeconds(out hv_T2);
                hv_T.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_T = (hv_T2 - hv_T1) * 1000;
                }

                //從一側採樣的範圍
                hv_ROWs1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROWs1 = hv_ROWs.TupleSelectRange(
                        hv_CutPointNum, hv_CutPointNum + hv_SamplingNum);
                }
                hv_COLs1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_COLs1 = hv_COLs.TupleSelectRange(
                        hv_CutPointNum, hv_CutPointNum + hv_SamplingNum);
                }
                //從另一側採樣的範圍
                hv_ROWs2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ROWs2 = hv_ROWs.TupleSelectRange(
                        (new HTuple(hv_ROWs.TupleLength())) - (hv_CutPointNum + hv_SamplingNum), (new HTuple(hv_ROWs.TupleLength()
                        )) - hv_CutPointNum);
                }
                hv_COLs2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_COLs2 = hv_COLs.TupleSelectRange(
                        (new HTuple(hv_COLs.TupleLength())) - (hv_CutPointNum + hv_SamplingNum), (new HTuple(hv_COLs.TupleLength()
                        )) - hv_CutPointNum);
                }
                //連結 兩側的線
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_LINE_Xld.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_LINE_Xld, hv_ROWs1.TupleConcat(hv_ROWs2),
                        hv_COLs1.TupleConcat(hv_COLs2));
                }

                ho_ConnLineRegion.Dispose();
                HOperatorSet.GenRegionContourXld(ho_LINE_Xld, out ho_ConnLineRegion, "filled");


                ho_LINE_Xld.Dispose();

                hv_T1.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_sidx.Dispose();
                hv_ROWs.Dispose();
                hv_COLs.Dispose();
                hv_Index.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();
                hv_ROWs1.Dispose();
                hv_COLs1.Dispose();
                hv_ROWs2.Dispose();
                hv_COLs2.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_LINE_Xld.Dispose();

                hv_T1.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_sidx.Dispose();
                hv_ROWs.Dispose();
                hv_COLs.Dispose();
                hv_Index.Dispose();
                hv_T2.Dispose();
                hv_T.Dispose();
                hv_ROWs1.Dispose();
                hv_COLs1.Dispose();
                hv_ROWs2.Dispose();
                hv_COLs2.Dispose();

                
            }
        }

        public void SEGMENT_LINE_BY_LENGTH(HObject ho_PolygenLine_Xld, out HObject ho_SegmentPolygenLineRst_Xld,
            HTuple hv_SegmentLenth)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_iLINE_OFM, ho_SegLINE = null, ho_SegLINE_Affine = null;

            // Local control variables 

            HTuple hv_Row2 = new HTuple(), hv_Col1 = new HTuple();
            HTuple hv_Phi1 = new HTuple(), hv_AngOFM = new HTuple();
            HTuple hv_HomMat2D = new HTuple(), hv_Length = new HTuple();
            HTuple hv_PartNum = new HTuple(), hv_Row4 = new HTuple();
            HTuple hv_Col2 = new HTuple(), hv_SortIdx = new HTuple();
            HTuple hv_BeginRow = new HTuple(), hv_BeginCol = new HTuple();
            HTuple hv_EndRow = new HTuple(), hv_EndCol = new HTuple();
            HTuple hv_HomMat2DInvert = new HTuple(), hv_Index1 = new HTuple();
            HTuple hv_Row1 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_SegmentPolygenLineRst_Xld);
            HOperatorSet.GenEmptyObj(out ho_iLINE_OFM);
            HOperatorSet.GenEmptyObj(out ho_SegLINE);
            HOperatorSet.GenEmptyObj(out ho_SegLINE_Affine);
            try
            {


                hv_Row2.Dispose(); hv_Col1.Dispose();
                HOperatorSet.GetContourXld(ho_PolygenLine_Xld, out hv_Row2, out hv_Col1);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Phi1.Dispose();
                    HOperatorSet.LineOrientation(hv_Row2.TupleSelect(0), hv_Col1.TupleSelect(0),
                        hv_Row2.TupleSelect(1), hv_Col1.TupleSelect(1), out hv_Phi1);
                }


                //用勾股定理解會太麻煩，將線段轉到和 XY座標對齊
                if ((int)(new HTuple(hv_Phi1.TupleGreaterEqual(0.0))) != 0)
                {
                    hv_AngOFM.Dispose();
                    hv_AngOFM = 90.0;
                }
                else
                {
                    hv_AngOFM.Dispose();
                    hv_AngOFM = -90.0;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_Row2.TupleSelect(0), hv_Col1.TupleSelect(
                        0), hv_Phi1, 0, 0, hv_AngOFM.TupleRad(), out hv_HomMat2D);
                }
                ho_iLINE_OFM.Dispose();
                HOperatorSet.AffineTransContourXld(ho_PolygenLine_Xld, out ho_iLINE_OFM, hv_HomMat2D);


                ho_SegmentPolygenLineRst_Xld.Dispose();
                HOperatorSet.GenEmptyObj(out ho_SegmentPolygenLineRst_Xld);
                //線段數量
                hv_Length.Dispose();
                HOperatorSet.LengthXld(ho_iLINE_OFM, out hv_Length);
                hv_PartNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_PartNum = (hv_Length / hv_SegmentLenth) + 1;
                }

                hv_Row4.Dispose(); hv_Col2.Dispose();
                HOperatorSet.GetContourXld(ho_iLINE_OFM, out hv_Row4, out hv_Col2);
                hv_SortIdx.Dispose();
                HOperatorSet.TupleSortIndex(hv_Row4, out hv_SortIdx);
                hv_BeginRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginRow = hv_Row4.TupleSelect(
                        hv_SortIdx.TupleSelect(0));
                }
                hv_BeginCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginCol = hv_Col2.TupleSelect(
                        hv_SortIdx.TupleSelect(0));
                }
                hv_EndRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndRow = hv_Row4.TupleSelect(
                        hv_SortIdx.TupleSelect((new HTuple(hv_SortIdx.TupleLength())) - 1));
                }
                hv_EndCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndCol = hv_Row4.TupleSelect(
                        hv_SortIdx.TupleSelect((new HTuple(hv_SortIdx.TupleLength())) - 1));
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);

                HTuple end_val29 = hv_PartNum - 1;
                HTuple step_val29 = 1;
                for (hv_Index1 = 0; hv_Index1.Continue(end_val29, step_val29); hv_Index1 = hv_Index1.TupleAdd(step_val29))
                {
                    //用勾股定理解會太麻煩，將線段轉到和 XY座標對齊
                    hv_Row1.Dispose();
                    hv_Row1 = new HTuple(hv_BeginRow);
                    hv_Col1.Dispose();
                    hv_Col1 = new HTuple(hv_BeginCol);
                    if ((int)(new HTuple(((hv_BeginRow + hv_SegmentLenth)).TupleLess(hv_EndRow))) != 0)
                    {
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = hv_BeginRow + hv_SegmentLenth;
                        }
                    }
                    else
                    {
                        hv_Row2.Dispose();
                        hv_Row2 = new HTuple(hv_EndCol);
                    }

                    hv_Col2.Dispose();
                    hv_Col2 = new HTuple(hv_BeginCol);

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_SegLINE.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_SegLINE, hv_Row1.TupleConcat(hv_Row2),
                            hv_Col1.TupleConcat(hv_Col2));
                    }
                    ho_SegLINE_Affine.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_SegLINE, out ho_SegLINE_Affine, hv_HomMat2DInvert);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_SegmentPolygenLineRst_Xld, ho_SegLINE_Affine, out ExpTmpOutVar_0
                            );
                        ho_SegmentPolygenLineRst_Xld.Dispose();
                        ho_SegmentPolygenLineRst_Xld = ExpTmpOutVar_0;
                    }

                    hv_BeginRow.Dispose();
                    hv_BeginRow = new HTuple(hv_Row2);
                    hv_BeginCol.Dispose();
                    hv_BeginCol = new HTuple(hv_Col2);
                }

                ho_iLINE_OFM.Dispose();
                ho_SegLINE.Dispose();
                ho_SegLINE_Affine.Dispose();

                hv_Row2.Dispose();
                hv_Col1.Dispose();
                hv_Phi1.Dispose();
                hv_AngOFM.Dispose();
                hv_HomMat2D.Dispose();
                hv_Length.Dispose();
                hv_PartNum.Dispose();
                hv_Row4.Dispose();
                hv_Col2.Dispose();
                hv_SortIdx.Dispose();
                hv_BeginRow.Dispose();
                hv_BeginCol.Dispose();
                hv_EndRow.Dispose();
                hv_EndCol.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_Index1.Dispose();
                hv_Row1.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_iLINE_OFM.Dispose();
                ho_SegLINE.Dispose();
                ho_SegLINE_Affine.Dispose();

                hv_Row2.Dispose();
                hv_Col1.Dispose();
                hv_Phi1.Dispose();
                hv_AngOFM.Dispose();
                hv_HomMat2D.Dispose();
                hv_Length.Dispose();
                hv_PartNum.Dispose();
                hv_Row4.Dispose();
                hv_Col2.Dispose();
                hv_SortIdx.Dispose();
                hv_BeginRow.Dispose();
                hv_BeginCol.Dispose();
                hv_EndRow.Dispose();
                hv_EndCol.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_Index1.Dispose();
                hv_Row1.Dispose();

                
            }
        }

        public void SEGMENT_LINE_TO_POLYGON_BY_LENGTH(HObject ho_RegionLine, out HObject ho_PolygonLines,
            HTuple hv_Dir, HTuple hv_CuttingLength)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_iLINE_OFM, ho_intersection_line = null;
            HObject ho_RegionIntersection = null, ho_RegionClipped = null;
            HObject ho_Skeleton = null, ho_Contours = null, ho_Polygon = null;
            HObject ho_Polygon_Affine = null;

            // Local control variables 

            HTuple hv_Phi = new HTuple(), hv_Rows = new HTuple();
            HTuple hv_Columns = new HTuple(), hv_sidx = new HTuple();
            HTuple hv_BeginRow = new HTuple(), hv_BeginCol = new HTuple();
            HTuple hv_AngOFM = new HTuple(), hv_HomMat2D = new HTuple();
            HTuple hv_ContLength = new HTuple(), hv_PartNum = new HTuple();
            HTuple hv_Row4 = new HTuple(), hv_Col2 = new HTuple();
            HTuple hv_SortIdx = new HTuple(), hv_EndRow = new HTuple();
            HTuple hv_EndCol = new HTuple(), hv_HomMat2DInvert = new HTuple();
            HTuple hv_clip_buffer = new HTuple(), hv_is_last = new HTuple();
            HTuple hv_Index = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Col1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_END_POINT = new HTuple(), hv_RowBegin = new HTuple();
            HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
            HTuple hv_ColEnd = new HTuple(), hv_Nr1 = new HTuple();
            HTuple hv_Nc1 = new HTuple(), hv_Dist1 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_PolygonLines);
            HOperatorSet.GenEmptyObj(out ho_iLINE_OFM);
            HOperatorSet.GenEmptyObj(out ho_intersection_line);
            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
            HOperatorSet.GenEmptyObj(out ho_RegionClipped);
            HOperatorSet.GenEmptyObj(out ho_Skeleton);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_Polygon);
            HOperatorSet.GenEmptyObj(out ho_Polygon_Affine);
            try
            {

                ho_PolygonLines.Dispose();
                HOperatorSet.GenEmptyObj(out ho_PolygonLines);

                //取得 region line 的 方向
                hv_Phi.Dispose();
                HOperatorSet.OrientationRegion(ho_RegionLine, out hv_Phi);
                hv_Rows.Dispose(); hv_Columns.Dispose();
                HOperatorSet.GetRegionPoints(ho_RegionLine, out hv_Rows, out hv_Columns);
                if ((int)(new HTuple(hv_Dir.TupleEqual("vertical"))) != 0)
                {
                    //垂直 region line
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_Rows, out hv_sidx);
                    hv_BeginRow.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRow = hv_Rows.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_BeginCol.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginCol = hv_Columns.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                }
                else
                {
                    //水平 region line
                    hv_sidx.Dispose();
                    HOperatorSet.TupleSortIndex(hv_Columns, out hv_sidx);
                    hv_BeginRow.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginRow = hv_Rows.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                    hv_BeginCol.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_BeginCol = hv_Columns.TupleSelect(
                            hv_sidx.TupleSelect(0));
                    }
                }
                //用勾股定理解會太麻煩，將線段轉到和 XY座標對齊
                if ((int)(new HTuple(hv_Phi.TupleGreaterEqual(0.0))) != 0)
                {
                    hv_AngOFM.Dispose();
                    hv_AngOFM = 90.0;
                }
                else
                {
                    hv_AngOFM.Dispose();
                    hv_AngOFM = -90.0;
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2D.Dispose();
                    HOperatorSet.VectorAngleToRigid(hv_BeginRow, hv_BeginCol, hv_Phi, 0, 0, hv_AngOFM.TupleRad()
                        , out hv_HomMat2D);
                }
                ho_iLINE_OFM.Dispose();
                HOperatorSet.AffineTransRegion(ho_RegionLine, out ho_iLINE_OFM, hv_HomMat2D,
                    "nearest_neighbor");



                //線段數量
                hv_ContLength.Dispose();
                HOperatorSet.Contlength(ho_iLINE_OFM, out hv_ContLength);
                hv_PartNum.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_PartNum = ((hv_ContLength / hv_CuttingLength)).TupleInt()
                        ;
                }

                hv_Row4.Dispose(); hv_Col2.Dispose();
                HOperatorSet.GetRegionPoints(ho_iLINE_OFM, out hv_Row4, out hv_Col2);
                hv_SortIdx.Dispose();
                HOperatorSet.TupleSortIndex(hv_Row4, out hv_SortIdx);
                hv_BeginRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginRow = hv_Row4.TupleSelect(
                        hv_SortIdx.TupleSelect(0));
                }
                hv_BeginCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_BeginCol = hv_Col2.TupleSelect(
                        hv_SortIdx.TupleSelect(0));
                }
                hv_EndRow.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndRow = hv_Row4.TupleSelect(
                        hv_SortIdx.TupleSelect((new HTuple(hv_SortIdx.TupleLength())) - 1));
                }
                hv_EndCol.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_EndCol = hv_Row4.TupleSelect(
                        hv_SortIdx.TupleSelect((new HTuple(hv_SortIdx.TupleLength())) - 1));
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);

                hv_clip_buffer.Dispose();
                hv_clip_buffer = 45;
                hv_is_last.Dispose();
                hv_is_last = 0;
                HTuple end_val42 = hv_PartNum - 1;
                HTuple step_val42 = 1;
                for (hv_Index = 0; hv_Index.Continue(end_val42, step_val42); hv_Index = hv_Index.TupleAdd(step_val42))
                {
                    //用勾股定理解會太麻煩，將線段轉到和 XY座標對齊
                    hv_Row1.Dispose();
                    hv_Row1 = new HTuple(hv_BeginRow);
                    hv_Col1.Dispose();
                    hv_Col1 = new HTuple(hv_BeginCol);
                    if ((int)(new HTuple(((hv_BeginRow + hv_CuttingLength)).TupleLess(hv_EndRow))) != 0)
                    {
                        hv_Row2.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Row2 = hv_BeginRow + hv_CuttingLength;
                        }
                    }
                    else
                    {
                        hv_Row2.Dispose();
                        hv_Row2 = new HTuple(hv_EndCol);
                        hv_is_last.Dispose();
                        hv_is_last = 1;
                    }

                    hv_Col2.Dispose();
                    hv_Col2 = new HTuple(hv_BeginCol);

                    //產生交接 Region Line
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_intersection_line.Dispose();
                        HOperatorSet.GenRegionLine(out ho_intersection_line, hv_Row2, -hv_clip_buffer,
                            hv_Row2, hv_clip_buffer);
                    }
                    //交接點
                    ho_RegionIntersection.Dispose();
                    HOperatorSet.Intersection(ho_intersection_line, ho_iLINE_OFM, out ho_RegionIntersection
                        );
                    hv_END_POINT.Dispose();
                    HOperatorSet.RegionFeatures(ho_RegionIntersection, (new HTuple("row")).TupleConcat(
                        "column"), out hv_END_POINT);
                    //擷取
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_RegionClipped.Dispose();
                        HOperatorSet.ClipRegion(ho_iLINE_OFM, out ho_RegionClipped, hv_Row1, hv_Col1 - hv_clip_buffer,
                            hv_END_POINT.TupleSelect(0), (hv_END_POINT.TupleSelect(1)) + hv_clip_buffer);
                    }
                    //擬合直線 polygon
                    ho_Skeleton.Dispose();
                    HOperatorSet.Skeleton(ho_RegionClipped, out ho_Skeleton);
                    ho_Contours.Dispose();
                    HOperatorSet.GenContoursSkeletonXld(ho_Skeleton, out ho_Contours, 1, "filter");

                    hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr1.Dispose(); hv_Nc1.Dispose(); hv_Dist1.Dispose();
                    HOperatorSet.FitLineContourXld(ho_Contours, "tukey", -1, 0, 5, 2, out hv_RowBegin,
                        out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr1, out hv_Nc1,
                        out hv_Dist1);

                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Polygon.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_Polygon, hv_RowBegin.TupleConcat(
                            hv_RowEnd), hv_ColBegin.TupleConcat(hv_ColEnd));
                    }
                    ho_Polygon_Affine.Dispose();
                    HOperatorSet.AffineTransContourXld(ho_Polygon, out ho_Polygon_Affine, hv_HomMat2DInvert);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_PolygonLines, ho_Polygon_Affine, out ExpTmpOutVar_0
                            );
                        ho_PolygonLines.Dispose();
                        ho_PolygonLines = ExpTmpOutVar_0;
                    }

                    hv_BeginRow.Dispose();
                    hv_BeginRow = new HTuple(hv_Row2);
                    hv_BeginCol.Dispose();
                    hv_BeginCol = new HTuple(hv_Col2);

                    if ((int)(hv_is_last) != 0)
                    {
                        break;
                    }
                }



                ho_iLINE_OFM.Dispose();
                ho_intersection_line.Dispose();
                ho_RegionIntersection.Dispose();
                ho_RegionClipped.Dispose();
                ho_Skeleton.Dispose();
                ho_Contours.Dispose();
                ho_Polygon.Dispose();
                ho_Polygon_Affine.Dispose();

                hv_Phi.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_sidx.Dispose();
                hv_BeginRow.Dispose();
                hv_BeginCol.Dispose();
                hv_AngOFM.Dispose();
                hv_HomMat2D.Dispose();
                hv_ContLength.Dispose();
                hv_PartNum.Dispose();
                hv_Row4.Dispose();
                hv_Col2.Dispose();
                hv_SortIdx.Dispose();
                hv_EndRow.Dispose();
                hv_EndCol.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_clip_buffer.Dispose();
                hv_is_last.Dispose();
                hv_Index.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_END_POINT.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_iLINE_OFM.Dispose();
                ho_intersection_line.Dispose();
                ho_RegionIntersection.Dispose();
                ho_RegionClipped.Dispose();
                ho_Skeleton.Dispose();
                ho_Contours.Dispose();
                ho_Polygon.Dispose();
                ho_Polygon_Affine.Dispose();

                hv_Phi.Dispose();
                hv_Rows.Dispose();
                hv_Columns.Dispose();
                hv_sidx.Dispose();
                hv_BeginRow.Dispose();
                hv_BeginCol.Dispose();
                hv_AngOFM.Dispose();
                hv_HomMat2D.Dispose();
                hv_ContLength.Dispose();
                hv_PartNum.Dispose();
                hv_Row4.Dispose();
                hv_Col2.Dispose();
                hv_SortIdx.Dispose();
                hv_EndRow.Dispose();
                hv_EndCol.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_clip_buffer.Dispose();
                hv_is_last.Dispose();
                hv_Index.Dispose();
                hv_Row1.Dispose();
                hv_Col1.Dispose();
                hv_Row2.Dispose();
                hv_END_POINT.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Nr1.Dispose();
                hv_Nc1.Dispose();
                hv_Dist1.Dispose();

                
            }
        }

        public void SUPPLY_EDGE_LINEs(HObject ho_Image, HObject ho_REF_EDGE_LINEs, HObject ho_EDGE_LINEs,
            out HObject ho_SUPPLY_RESULT_EDGE_LINEs, HTuple hv_Dir, HTuple hv_Offset_Dist)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_REF_EDGE_LINEs_Sorted = null, ho_EDGE_LINEs_Sorted = null;
            HObject ho_REF_LINE = null, ho_DEST_LINE = null, ho_SUPPLY_LINE = null;

            // Local control variables 

            HTuple hv__RANGE = new HTuple(), hv_Number = new HTuple();
            HTuple hv_Index = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Length = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_SUPPLY_RESULT_EDGE_LINEs);
            HOperatorSet.GenEmptyObj(out ho_REF_EDGE_LINEs_Sorted);
            HOperatorSet.GenEmptyObj(out ho_EDGE_LINEs_Sorted);
            HOperatorSet.GenEmptyObj(out ho_REF_LINE);
            HOperatorSet.GenEmptyObj(out ho_DEST_LINE);
            HOperatorSet.GenEmptyObj(out ho_SUPPLY_LINE);
            try
            {
                if ((int)(new HTuple(hv_Dir.TupleEqual("vertical"))) != 0)
                {
                    ho_REF_EDGE_LINEs_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_REF_EDGE_LINEs, out ho_REF_EDGE_LINEs_Sorted,
                        "character", "true", "row");
                    ho_EDGE_LINEs_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_EDGE_LINEs, out ho_EDGE_LINEs_Sorted, "character",
                        "true", "row");
                }
                else
                {
                    ho_REF_EDGE_LINEs_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_REF_EDGE_LINEs, out ho_REF_EDGE_LINEs_Sorted,
                        "character", "true", "column");
                    ho_EDGE_LINEs_Sorted.Dispose();
                    HOperatorSet.SortContoursXld(ho_EDGE_LINEs, out ho_EDGE_LINEs_Sorted, "character",
                        "true", "column");
                }

                ho_SUPPLY_RESULT_EDGE_LINEs.Dispose();
                HOperatorSet.GenEmptyObj(out ho_SUPPLY_RESULT_EDGE_LINEs);

                //遍歷 所有 參考線，找對應的 目標線
                //如果沒有 目標線，則從 參考線 複製橫移 代替
                hv__RANGE.Dispose();
                hv__RANGE = 25;
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_REF_EDGE_LINEs_Sorted, out hv_Number);
                HTuple end_val14 = hv_Number;
                HTuple step_val14 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val14, step_val14); hv_Index = hv_Index.TupleAdd(step_val14))
                {
                    ho_REF_LINE.Dispose();
                    HOperatorSet.SelectObj(ho_REF_EDGE_LINEs_Sorted, out ho_REF_LINE, hv_Index);
                    //尋找對應的目標線
                    hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.AreaCenterPointsXld(ho_REF_LINE, out hv_Area, out hv_Row, out hv_Column);
                    if ((int)(new HTuple(hv_Dir.TupleEqual("vertical"))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_DEST_LINE.Dispose();
                            HOperatorSet.SelectShapeXld(ho_EDGE_LINEs_Sorted, out ho_DEST_LINE, "row_points",
                                "and", hv_Row - hv__RANGE, hv_Row + hv__RANGE);
                        }
                    }
                    else
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_DEST_LINE.Dispose();
                            HOperatorSet.SelectShapeXld(ho_EDGE_LINEs_Sorted, out ho_DEST_LINE, "column_points",
                                "and", hv_Column - hv__RANGE, hv_Column + hv__RANGE);
                        }
                    }

                    hv_Length.Dispose();
                    HOperatorSet.LengthXld(ho_DEST_LINE, out hv_Length);
                    if ((int)(new HTuple((new HTuple(hv_Length.TupleLength())).TupleEqual(0))) != 0)
                    {
                        //如果沒有 對應的 線
                        hv_HomMat2DIdentity.Dispose();
                        HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                        if ((int)(new HTuple(hv_Dir.TupleEqual("vertical"))) != 0)
                        {
                            hv_HomMat2DTranslate.Dispose();
                            HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, 0, hv_Offset_Dist,
                                out hv_HomMat2DTranslate);
                        }
                        else
                        {
                            hv_HomMat2DTranslate.Dispose();
                            HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, hv_Offset_Dist, 0,
                                out hv_HomMat2DTranslate);
                        }
                        ho_SUPPLY_LINE.Dispose();
                        HOperatorSet.AffineTransContourXld(ho_REF_LINE, out ho_SUPPLY_LINE, hv_HomMat2DTranslate);
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_SUPPLY_RESULT_EDGE_LINEs, ho_SUPPLY_LINE, out ExpTmpOutVar_0
                                );
                            ho_SUPPLY_RESULT_EDGE_LINEs.Dispose();
                            ho_SUPPLY_RESULT_EDGE_LINEs = ExpTmpOutVar_0;
                        }
                    }
                    else
                    {
                        //如果有 對應的 線，就直接拿來用
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_SUPPLY_RESULT_EDGE_LINEs, ho_DEST_LINE, out ExpTmpOutVar_0
                                );
                            ho_SUPPLY_RESULT_EDGE_LINEs.Dispose();
                            ho_SUPPLY_RESULT_EDGE_LINEs = ExpTmpOutVar_0;
                        }
                    }

                }

                ho_REF_EDGE_LINEs_Sorted.Dispose();
                ho_EDGE_LINEs_Sorted.Dispose();
                ho_REF_LINE.Dispose();
                ho_DEST_LINE.Dispose();
                ho_SUPPLY_LINE.Dispose();

                hv__RANGE.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Length.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_REF_EDGE_LINEs_Sorted.Dispose();
                ho_EDGE_LINEs_Sorted.Dispose();
                ho_REF_LINE.Dispose();
                ho_DEST_LINE.Dispose();
                ho_SUPPLY_LINE.Dispose();

                hv__RANGE.Dispose();
                hv_Number.Dispose();
                hv_Index.Dispose();
                hv_Area.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Length.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();

                
            }
        }

        public void WRITE_IMAGE(HObject ho_Image, HTuple hv_RESULT, HTuple hv_Directory,
            HTuple hv__1D_Barcode_String, HTuple hv_Format, HTuple hv_IsClearImage)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_MSecond = new HTuple(), hv_Second = new HTuple();
            HTuple hv_Minute = new HTuple(), hv_Hour = new HTuple();
            HTuple hv_Day = new HTuple(), hv_YDay = new HTuple(), hv_Month = new HTuple();
            HTuple hv_Year = new HTuple(), hv_RESULT_str = new HTuple();
            HTuple hv_Date_str = new HTuple(), hv_FileName = new HTuple();
            HTuple hv_DirectoryPath = new HTuple(), hv_Substrings = new HTuple();
            HTuple hv_DirPath = new HTuple(), hv_Index = new HTuple();
            HTuple hv_FileExists = new HTuple(), hv_Path = new HTuple();
            // Initialize local and output iconic variables 
            try
            {
                hv_MSecond.Dispose(); hv_Second.Dispose(); hv_Minute.Dispose(); hv_Hour.Dispose(); hv_Day.Dispose(); hv_YDay.Dispose(); hv_Month.Dispose(); hv_Year.Dispose();
                HOperatorSet.GetSystemTime(out hv_MSecond, out hv_Second, out hv_Minute, out hv_Hour,
                    out hv_Day, out hv_YDay, out hv_Month, out hv_Year);

                hv_RESULT_str.Dispose();
                hv_RESULT_str = "OK";
                if ((int)(new HTuple(hv_RESULT.TupleEqual(0))) != 0)
                {
                    hv_RESULT_str.Dispose();
                    hv_RESULT_str = "NG";
                }
                else if ((int)(new HTuple(hv_RESULT.TupleEqual(-1))) != 0)
                {
                    hv_RESULT_str.Dispose();
                    hv_RESULT_str = "UNG";
                }

                //取得 年月日
                hv_Date_str.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Date_str = ((hv_Year.TupleString(
                        ".4")) + (hv_Month.TupleString(".2"))) + (hv_Day.TupleString(".2"));
                }
                hv_FileName.Dispose();
                hv_FileName = new HTuple(hv_Date_str);

                if ((int)(new HTuple((new HTuple(hv__1D_Barcode_String.TupleLength())).TupleGreater(
                    0))) != 0)
                {
                    //有找到 1D 條碼 (時間到 秒，避免覆蓋)
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_FileName = (((hv_FileName + "_") + (hv_Hour.TupleString(
                                ".2"))) + (hv_Minute.TupleString(".2"))) + (hv_Second.TupleString(".2"));
                            hv_FileName.Dispose();
                            hv_FileName = ExpTmpLocalVar_FileName;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_FileName = (hv_FileName + "_") + (hv__1D_Barcode_String.TupleSelect(
                                0));
                            hv_FileName.Dispose();
                            hv_FileName = ExpTmpLocalVar_FileName;
                        }
                    }
                }
                else
                {
                    //沒有找到 1D 條碼 (時間到 秒，避免覆蓋)
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_FileName = (((hv_FileName + "_") + (hv_Hour.TupleString(
                                ".2"))) + (hv_Minute.TupleString(".2"))) + (hv_Second.TupleString(".2"));
                            hv_FileName.Dispose();
                            hv_FileName = ExpTmpLocalVar_FileName;
                        }
                    }
                }

                //建立資料夾
                hv_DirectoryPath.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_DirectoryPath = (((hv_Directory + "\\") + hv_Date_str) + "\\") + hv_RESULT_str;
                }

                hv_Substrings.Dispose();
                HOperatorSet.TupleSplit(hv_DirectoryPath, "\\", out hv_Substrings);
                hv_DirPath.Dispose();
                hv_DirPath = "";
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_Substrings.TupleLength()
                    )) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_DirPath = (hv_DirPath + (hv_Substrings.TupleSelect(
                                hv_Index))) + "\\";
                            hv_DirPath.Dispose();
                            hv_DirPath = ExpTmpLocalVar_DirPath;
                        }
                    }
                    hv_FileExists.Dispose();
                    HOperatorSet.FileExists(hv_DirPath, out hv_FileExists);
                    if ((int)(new HTuple(hv_FileExists.TupleLessEqual(0))) != 0)
                    {
                        HOperatorSet.MakeDir(hv_DirPath);
                    }
                }


                hv_Path.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Path = (((hv_DirectoryPath + "\\") + hv_FileName) + "_") + hv_RESULT_str;
                }

                HOperatorSet.WriteImage(ho_Image, hv_Format, 0, hv_Path);

                if ((int)(hv_IsClearImage) != 0)
                {
                    ho_Image.Dispose();
                }


                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_RESULT_str.Dispose();
                hv_Date_str.Dispose();
                hv_FileName.Dispose();
                hv_DirectoryPath.Dispose();
                hv_Substrings.Dispose();
                hv_DirPath.Dispose();
                hv_Index.Dispose();
                hv_FileExists.Dispose();
                hv_Path.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_MSecond.Dispose();
                hv_Second.Dispose();
                hv_Minute.Dispose();
                hv_Hour.Dispose();
                hv_Day.Dispose();
                hv_YDay.Dispose();
                hv_Month.Dispose();
                hv_Year.Dispose();
                hv_RESULT_str.Dispose();
                hv_Date_str.Dispose();
                hv_FileName.Dispose();
                hv_DirectoryPath.Dispose();
                hv_Substrings.Dispose();
                hv_DirPath.Dispose();
                hv_Index.Dispose();
                hv_FileExists.Dispose();
                hv_Path.Dispose();

                
            }
        }

        public void WRITE_IMAGE_PAINT_RESULT(HObject ho_ImageForDrawing, out HObject ho_Image_DRAW,
            HTuple hv_Scale, HTuple hv_Draw_Line_Width, HTuple hv_Directory, HTuple hv_Format,
            HTuple hv_ParamsDict, HTuple hv_PANEL_JUDGE_CHIPPING_RESULT_Dict, HTuple hv_BARCODE_RESULT_Dict,
            HTuple hv_RESULT)
        {




            // Local control variables 

            HTuple hv__1D_BARCODE_String = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image_DRAW);
            try
            {
                if ((int)(new HTuple(hv_RESULT.TupleEqual(0))) != 0)
                {
                    //是 NG 才畫圖
                    ho_Image_DRAW.Dispose();
                    DRAWING_NG_IMAGE_DETECT_RESULT(ho_ImageForDrawing, out ho_Image_DRAW, hv_Scale,
                        hv_Draw_Line_Width, hv_ParamsDict, hv_PANEL_JUDGE_CHIPPING_RESULT_Dict,
                        hv_BARCODE_RESULT_Dict, hv_RESULT);
                }
                else
                {
                    ho_Image_DRAW.Dispose();
                    HOperatorSet.ZoomImageFactor(ho_ImageForDrawing, out ho_Image_DRAW, 0.5,
                        0.5, "constant");
                }


                hv__1D_BARCODE_String.Dispose();
                HOperatorSet.GetDictTuple(hv_BARCODE_RESULT_Dict, "1d_barcode_string", out hv__1D_BARCODE_String);
                WRITE_IMAGE(ho_Image_DRAW, hv_RESULT, hv_Directory, hv__1D_BARCODE_String,
                    hv_Format, 1);

                ho_ImageForDrawing.Dispose();


                hv__1D_BARCODE_String.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv__1D_BARCODE_String.Dispose();

                
            }
        }

    }
}
