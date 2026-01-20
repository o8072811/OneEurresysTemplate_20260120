using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
namespace OneEuresysTemplate
{
    public class ClS_AUToDelDirMod
    {
        public double DirectorySize;
        public double DataDirLmt;
        public double DataDirToLmtPCt;
        public double DataDirMargPCt;
        public bool IsSync;
        public EventWaitHandle eventWaitHandle;
        private const double GB_ByteUnit = 1073741824;

        public ClS_AUToDelDirMod()
        {

        }

        /// <summary>
        /// 取得目前己使用的容量百分比，並計算剩於容量
        /// </summary>
        /// <param name="dirPath">資料夾路徑</param>
        /// <returns>目前己使用的容量百分比</returns>
        public double CalcDirInfo(string dirPath)
        {
            dirPath.TrimEnd('\\');

            if (!Directory.Exists(dirPath))
                return 0.0;//Directory.CreateDirectory(dirPath);

            // 取得目前使用容量
            DirectorySize = (double)(ClS_FilesMod.GetDirectoryLength(dirPath)) / GB_ByteUnit;

            DataDirToLmtPCt = (double)(DirectorySize / DataDirLmt) * 100.0; // 己使用容量百分比
            DataDirMargPCt = 100.0 - DataDirToLmtPCt; // 剩於容量百分比
            DataDirMargPCt = (DataDirMargPCt < 0) ? 0 : DataDirMargPCt; // 不讓剩於容量顯示有小於0的情形??

            return DirectorySize;
        }

    }

    public class ClS_FilesMod
    {
        /// <summary>
        /// 複製資料夾
        /// </summary>
        /// <param name="sourceDirName"></param>
        /// <param name="destDirName"></param>
        /// <param name="withoutCopyDir"></param>
        /// <param name="copySubDirs"></param>
        public static void DirectoryCopy(string sourceDirName, string destDirName, string[] withoutCopyDir, bool copySubDirs)
        {
            // Get the subdirectories for the specified directory.
            DirectoryInfo dir = new DirectoryInfo(sourceDirName);

            //if (!dir.Exists)
            //{
            //    throw new DirectoryNotFoundException(
            //        "Source directory does not exist or could not be found: "
            //        + sourceDirName);
            //}

            DirectoryInfo[] dirs = dir.GetDirectories();

            // If the destination directory doesn't exist, create it.       
            Directory.CreateDirectory(destDirName);

            // Get the files in the directory and copy them to the new location.
            FileInfo[] files = dir.GetFiles();
            foreach (FileInfo file in files)
            {
                string tempPath = Path.Combine(destDirName, file.Name);
                file.CopyTo(tempPath, false);
            }

            // If copying subdirectories, copy them and their contents to new location.
            bool isWithoutCopyDir = false;
            if (copySubDirs)
            {
                foreach (DirectoryInfo subdir in dirs)
                {
                    isWithoutCopyDir = false;
                    for (int i = 0; i < withoutCopyDir.Length; i++)
                    {
                        if (subdir.Name.Equals(withoutCopyDir[i])) { isWithoutCopyDir = true; break; }
                    }

                    if (isWithoutCopyDir) continue;

                    string tempPath = Path.Combine(destDirName, subdir.Name);
                    DirectoryCopy(subdir.FullName, tempPath, withoutCopyDir, copySubDirs);
                }
            }
        }
        public static long GetDirectoryLength(string dirPath)
        {
            //判斷給定的路徑是否存在,如果不存在則退出
            if (!Directory.Exists(dirPath))
                return 0;

            long len = 0;

            //定義一個DirectoryInfo物件
            DirectoryInfo di = new DirectoryInfo(dirPath);

            //通過GetFiles方法,獲取di目錄中的所有檔案的大小
            foreach (FileInfo fi in di.GetFiles())
            {
                len += fi.Length;
            }

            //獲取di中所有的資料夾,並存到一個新的物件陣列中,以進行遞迴
            DirectoryInfo[] dis = di.GetDirectories();
            if (dis.Length > 0)
            {
                for (int i = 0; i < dis.Length; i++)
                {
                    len += GetDirectoryLength(dis[i].FullName);
                }
            }
            return len;
        }

        private List<string> ListDirFullPath = new List<string>();
        /// <summary>
        /// 列出指定目錄下的所有目錄路徑
        /// </summary>
        /// <param name="dirInfo"></param>
        public void ListSubDirFullPath(DirectoryInfo dirInfo, ref List<string> dirList)
        {
            if (!dirInfo.Exists) return;

            DirectoryInfo[] _dirInfo = dirInfo.GetDirectories();

            for (int i = 0; i < _dirInfo.Length; i++)
            {
                dirList.Add(_dirInfo[i].FullName);
                ListSubDirFullPath(_dirInfo[i], ref dirList);
            }
        }

        /// <summary>
        /// 取得根目錄下所有指定 第 N 層的資料夾路徑
        /// </summary>
        /// <param name="dirInfo"></param>
        /// <param name="dirLevel"></param>
        /// <param name="dirList"></param>
        public void ListSubDirFullPathByLevel(DirectoryInfo dirInfo, int dirLevel, ref List<string> dirList)
        {
            ListSubDirFullPath(dirInfo, ref dirList);

            int srcDirLvl = (dirInfo.FullName.Split('\\').Length);

            List<string> tmpList = new List<string>();
            tmpList.Clear();
            foreach (string dirPath in dirList)
            {
                if (dirPath.Split('\\').Length.Equals(dirLevel + srcDirLvl))
                    tmpList.Add(dirPath);
            }
            dirList.Clear();
            dirList.AddRange(tmpList);
        }

        public void Delete_DirectoryByLevel(string rootDir, int dirLevel)
        {
            List<string> LtDirList = new List<string>();
            LtDirList.Clear();

            ListSubDirFullPathByLevel(new DirectoryInfo(rootDir.TrimEnd('\\')), dirLevel + 1, ref LtDirList);

            DirectoryInfo[] aDi = new DirectoryInfo[LtDirList.Count];
            for (int i = 0; i < LtDirList.Count; i++)
            {
                aDi[i] = new DirectoryInfo(LtDirList[i]);
            }

            if (aDi.Length < 1) return;

            // 排序資料夾（舊=>新）
            aDi.OrderBy(x => x.LastWriteTime);
            aDi[0].Delete(true);
        }

        /// <summary>
        /// 刪除指定時間之前的所有資料夾和檔案
        /// </summary>
        /// <param name="dirPath"></param>
        /// <param name="dt"></param>
        /// <returns>資料夾不存在</returns>
        public bool DeleteDirByTime(string dirPath, DateTime dt, bool recursive, bool thread)
        {
            //判斷給定的路徑是否存在,如果不存在則退出
            if (!Directory.Exists(dirPath))
                return false;

            DirectoryInfo di = new DirectoryInfo(dirPath);
            FileInfo[] files = di.GetFiles();
            foreach (FileInfo file in files)
            {
                if (file.CreationTime < dt)
                {
                    if (thread)
                    {
                        (new Thread(() => {
                            file.Delete();
                        })).Start();
                    }
                    else
                    {
                        file.Delete();
                    }
                }
            }

            DirectoryInfo[] subDirectories = di.GetDirectories();
            foreach (DirectoryInfo subDirectory in subDirectories)
            {
                if (subDirectory.CreationTime < dt)
                {
                    if (thread)
                    {
                        (new Thread(() => {
                            subDirectory.Delete(true);
                        })).Start();
                    }
                    else
                    {
                        subDirectory.Delete(true);
                    }
                }
            }
            return true;
        }
    }

    public class ClS_AutoDelDataPar
    {
        public bool Use;
        public string DataDirRootDir;
        //public int DeleteDirLvl;
        public double DataDirSizeLmt;
        public double DataDirAlarmMarg;
        public int DeleteDirLevel;
        public ClS_AutoDelDataPar()
        {
            Use = false;
            DataDirRootDir = string.Empty;
            //DeleteDirLvl = 3;
            DataDirSizeLmt = 50.0;
            DataDirAlarmMarg = 1.0;

            DeleteDirLevel = 1;
        }

        public ClS_AutoDelDataPar DeepCopy()
        {
            ClS_AutoDelDataPar par = (ClS_AutoDelDataPar)this.MemberwiseClone();
            par.Use = this.Use;
            par.DataDirRootDir = this.DataDirRootDir;

            //par.DeleteDirLvl = this.DeleteDirLvl;
            par.DataDirSizeLmt = this.DataDirSizeLmt;
            par.DataDirAlarmMarg = this.DataDirAlarmMarg;
            par.DeleteDirLevel = this.DeleteDirLevel;

            return par;
        }
    }
}
