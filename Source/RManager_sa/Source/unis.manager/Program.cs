using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using unis.loader;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace unis.manager
{
    static class Program
    {
        // The FindWindow function retrieves the handle to the top-level window whose class name and window name match the specified strings. 
        [DllImport("User32", EntryPoint = "FindWindow")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        // This is especially useful for test automation to make sure the Application Under Test (AUT) retains focus before manipulating it. 
        [DllImport("user32.dll")]
        public static extern void SetForegroundWindow(IntPtr hWnd);

        // You can use ShowWindow to hide a window, even if your app didn't create it! Simply call ShowWindow(hWnd, 0);
        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_SHOWNORMAL = 1;


        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (!IsAppRunning())
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                UnisContext ctx = new UnisContext();
                Application.Run(ctx);
            }
            else
            {
                MessageBox.Show("This is already running.");

                Process[] processlist = Process.GetProcesses();
                foreach (Process process in processlist)
                {
                    if (process.ProcessName.Equals("UNIS_RManager"))
                    {
                        // retrieves the handle
                        IntPtr procHandler = FindWindow(null, process.MainWindowTitle);
                        // show window
                        ShowWindow(procHandler, SW_SHOWNORMAL);
                        SetForegroundWindow(procHandler);
                        break;
                    }
                }
            }
        }

        public static bool IsAppRunning() //Program이 실행중인지 Check
        {
            return false;  // 다중 실행 

            //System.Diagnostics.Process aProcess = System.Diagnostics.Process.GetCurrentProcess();
            //string aProcName = aProcess.ProcessName;
            ////             aProcName = Application.ProductName;

            //if (System.Diagnostics.Process.GetProcessesByName(aProcName).Length > 1)
            //    return true;
            //else
            //    return false;
        }
    }
}
