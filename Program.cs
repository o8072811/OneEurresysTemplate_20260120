using HalconDotNet;
using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace OneEuresysTemplate
{
    static class Program
    {
        [System.Runtime.InteropServices.DllImport("halcon.dll", EntryPoint = "__autd_pk__")]
        public static extern void __autd_pk__(uint data1, uint data2, uint data3, uint data4, byte[] k, int klen);


        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 確認是否重複開啟
            Process[] ps = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
            if (ps.Length > 1)
            {
                MessageBox.Show($"{Process.GetCurrentProcess().ProcessName} is activated...");
                System.Threading.Thread.Sleep(1000);
                System.Environment.Exit(1);
            }

            try
            {
                byte[] pk = new byte[] {  0x22,0xfb,0xd7,0x25,0xd6,0xb3,0x3c,0x1b,0x41,0xcc,0x5f,0xd3,0xb5,0xe8,0x57,
  0xef,0x68,0xb9,0x51,0xcf,0xda,0x48,0xd0,0x7b,0xc1,0x77,0xea,0xf0,0x77,0x1b, 0x95,0xa3 };

                //__autd_pk__(0x62cd7dac, 0x70a3fe75, 0x467d75e2, 0x617303c6, pk, pk.Length);

                HOperatorSet.GetSystem("version", out HTuple info);

                //if (!Utilities.CheckMacAddress())
                //{
                //    MessageBox.Show("Mac Verification Failed!");
                //    return;
                //}

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FormMain());
                Application.ThreadException += new ThreadExceptionEventHandler(OnThreadException);
                AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(UnhandledException_EventHandler);

            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("get_system"))
                    MessageBox.Show("License Verification Failed!");
                else
                {
                    MessageBox.Show(ex.ToString());
                }
                Application.Exit();
            }
        }

        static void UnhandledException_EventHandler(object sender, UnhandledExceptionEventArgs e)
        {
        }

        static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
        }
    }
}
