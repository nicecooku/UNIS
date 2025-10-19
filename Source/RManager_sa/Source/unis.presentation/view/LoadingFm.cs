using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using unis.common;
using System.Runtime.InteropServices;

namespace unis.presentation.view
{
    public partial class LoadingFm : Form
    {
        public delegate void ShowDelegate();
        public event ShowDelegate onShow;
        public bool m_bParentFm;

        public LoadingFm()
        {
            InitializeComponent();

            //this.BackColor = Color.FromArgb(192, 192, 255);
            //lblMsg.BackColor = Color.FromArgb(202, 202, 255);

            loadingCircle1.Active = true;
            loadingCircle1.InnerCircleRadius = 10;
            loadingCircle1.OuterCircleRadius = 15;
            loadingCircle1.SpokeThickness = 3;

            //this.TopLevel = true;

            try
            {
                Region = System.Drawing.Region.FromHrgn(WinAPI.CreateRoundRectRgn(0, 0, Width, Height, 5, 5));
            }
            catch { }
        }

        private void LoadingFm_Load(object sender, EventArgs e)
        {
            int mX = 0, mY = 0;

            if (m_bParentFm == false)
            {
                // MainFm을 기중으로 계산
                mX = Global.MainFormLocationEx.X + Global.MainFormSize.Width;
                mY = Global.MainFormLocationEx.Y + Global.MainFormSize.Height;
            }
            else
            {
                // ParentFm을 기준으로 계산
                mX = Global.ParentDlgPoint.X + Global.ParentDlgSize.Width;
                mY = Global.ParentDlgPoint.Y + Global.ParentDlgSize.Height;
            }
            int x = (mX / 2) - this.Width / 2;
            int y = (mY / 2) - this.Height / 2;
            this.Location = new Point(x, y);

            //WaitDialog.Message( string.Format("{0} {1}/{2}", Global.strProcessing, idx, nCount);

        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (onShow != null)
                onShow();
        }

        public string StatusMsg
        {
            get { return lblMsg.Text; }
            set
            {
                this.SafeInvoke(l => lblMsg.Text = value);
            }
        }

        public void SetMessage(string msg, int cCount, int tCount)
        {
            this.SafeInvoke(l =>
            {
                string strMsg = "";
                if (cCount > 0)
                    strMsg = string.Format("{0} {1}/{2}", msg, cCount, tCount);
                else
                    strMsg = msg;

                lblMsg.Text = strMsg;
                this.Text = strMsg;
            });

            if (tCount > 0)
            {
                //TaskbarProgress.SetState(this.Handle, TaskbarProgress.TaskbarStates.Indeterminate);
                TaskbarProgress.SetValue(this.Handle, cCount, tCount);
                TaskbarProgress.SetState(this.Handle, TaskbarProgress.TaskbarStates.Normal);
                if (cCount == tCount) TaskbarProgress.SetState(this.Handle, TaskbarProgress.TaskbarStates.NoProgress);
            }
            else
                TaskbarProgress.SetState(this.Handle, TaskbarProgress.TaskbarStates.NoProgress);

        }

        public void InvokeShow()
        {
            this.SafeInvoke(l => this.ShowDialog());
        }

        public void CloseWnd()
        {
            this.SafeInvoke(l => this.ShowDialog());
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void stopTimer_Tick(object sender, EventArgs e)
        {
            picClose.Visible = true;
        }
             

    }

    public class WaitDialog
    {
        private static Thread t;
        private static LoadingFm loadingDlg;
        public static IWin32Window m_owner;

        private static ManualResetEvent m_ManualRsEvt = new ManualResetEvent(true);
        private static ManualResetEvent m_CloseManualRsEvt = new ManualResetEvent(true);

        public static bool m_bParentFm;

        //public static void Show(IWin32Window owner = null)
        /// <summary>
        /// false=MainFm을 기준, true=Parent를 기준
        /// </summary>
        /// <param name="bParenFm"></param>
        public static void Show(bool bParenFm)
        {
            try
            {
                m_bParentFm = bParenFm; // false=MainFm을 기준, true=Parent를 기준
                m_ManualRsEvt.WaitOne(10000);
                m_ManualRsEvt.Reset();
                if (IsActive)
                {
                    Close();
                    Thread.Sleep(500);
                }

                //m_owner = owner;

                t = new Thread(new ThreadStart(ShowForm));
                t.IsBackground = true;
                t.Start();
                IsActive = true;
            }
            catch
            {
                IsActive = false;
            }

        }

        private delegate void StatusChangedHandle1();
        public static void Close()
        {
            try
            {
                m_bParentFm = false; //초기화
                m_ManualRsEvt.WaitOne(20000);

                if (loadingDlg != null)
                    loadingDlg.Invoke(new StatusChangedHandle1(delegate() { loadingDlg.Close(); }));

                m_CloseManualRsEvt.WaitOne(10000);
                if (t != null && t.IsAlive) t.Abort();

            }
            catch (System.Security.SecurityException) { }
            catch (Exception ex) { MessageBox.Show(string.Format("1-{0}", ex.ToString())); }
            finally
            {
                t = null;
                loadingDlg = null;
                IsActive = false;
                m_ManualRsEvt.Set();
            }

        }

        private delegate void StatusChangedHandle(string msg, int c, int t);
        //public static string Message
        //{
        //    set
        //    {
        //        try
        //        {
        //            if (t.IsAlive && loadingDlg != null)
        //            {
        //                if (loadingDlg.InvokeRequired)
        //                {
        //                    //loadingDlg.Invoke(new StatusChangedHandle(delegate(string str) { loadingDlg.StatusMsg = value; }), new object[] { value });
        //                    loadingDlg.Invoke(new StatusChangedHandle(loadingDlg.SetMessage), new object[] { value });
        //                }                        
        //            }

        //        }
        //        catch { }
        //    }
        //}       
        public static void Message(string msg)
        {
            Message(msg, 0, 0);
        }
        public static void Message(string msg, int cCount, int tCount)
        {
            try
            {
                if (t.IsAlive && loadingDlg != null)
                {
                    if (loadingDlg.InvokeRequired)
                    {
                        loadingDlg.Invoke(new StatusChangedHandle(loadingDlg.SetMessage), new object[] { msg, cCount, tCount });
                    }
                }

            }
            catch { }
        }

        private static void ShowForm()
        {
            try
            {
                //IWin32Window ow = (IWin32Window)owner;

                m_CloseManualRsEvt.Reset();

                loadingDlg = new LoadingFm();
                loadingDlg.onShow += new LoadingFm.ShowDelegate(loadingDlg_onShow);

                //loadingDlg.TopLevel = true;
                loadingDlg.m_bParentFm = m_bParentFm;

                //loadingDlg.ShowDialog(m_owner);
                loadingDlg.ShowDialog();

            }
            catch (Exception ex) { MessageBox.Show(string.Format("2-{0}", ex.ToString())); }
            finally
            {
                m_CloseManualRsEvt.Set();
            }
        }

        static void loadingDlg_onShow()
        {
            m_ManualRsEvt.Set();
        }

        public static bool IsActive { get; set; }
    }


    //public class WaitDialog
    //{
    //    private static Thread t;
    //    private static LoadingFm loadingDlg;

    //    private static ManualResetEvent m_ManualRsEvt = new ManualResetEvent(true);

    //    public static void Show()
    //    {
    //        try
    //        {
    //            m_ManualRsEvt.WaitOne(10000);
    //            m_ManualRsEvt.Reset();
    //            if (IsActive)
    //            {
    //                Close();
    //            }

    //            t = new Thread(new ThreadStart(ShowForm));
    //            t.IsBackground = true;
    //            t.Start();

    //            IsActive = true;

    //        }
    //        catch
    //        {
    //            IsActive = false;
    //        }

    //    }

    //    private delegate void StatusChangedHandle1();
    //    public static void Close()
    //    {
    //        try
    //        {
    //            m_ManualRsEvt.WaitOne(20000);

    //            if (t.IsAlive && loadingDlg != null)
    //            {
    //                try
    //                {
    //                    //loadingDlg.CloseWnd()
    //                    loadingDlg.Invoke(
    //                        new StatusChangedHandle1(delegate() { loadingDlg.Close(); }));
    //                    t.Abort();
    //                }
    //                catch { }
    //                //loadingDlg.Invoke(
    //                //    new StatusChangedHandle1(delegate() { loadingDlg.Close(); }));                         
    //            }

    //        }
    //        catch (System.Security.SecurityException) { }
    //        catch { }
    //        finally
    //        {
    //            t = null;
    //            loadingDlg = null;
    //            IsActive = false;
    //            m_ManualRsEvt.Set();
    //        }

    //    }

    //    private delegate void StatusChangedHandle(string msg);
    //    public static string Message
    //    {
    //        set
    //        {
    //            try
    //            {
    //                if (t.IsAlive && loadingDlg != null)
    //                {
    //                    if (loadingDlg.InvokeRequired)
    //                    {
    //                        //loadingDlg.Invoke(new StatusChangedHandle(delegate(string str) { loadingDlg.StatusMsg = value; }), new object[] { value });
    //                        loadingDlg.Invoke(new StatusChangedHandle(loadingDlg.SetMessage), new object[] { value });
    //                    }
    //                    loadingDlg.StatusMsg = value;
    //                }

    //            }
    //            catch { }
    //        }
    //    }

    //    private static void ShowForm()
    //    {
    //        try
    //        {
    //            loadingDlg = new LoadingFm();
    //            loadingDlg.onShow += new LoadingFm.ShowDelegate(loadingDlg_onShow);
    //            loadingDlg.TopLevel = true;
    //            if (!loadingDlg.InvokeRequired)
    //                loadingDlg.ShowDialog();
    //            else
    //                loadingDlg.InvokeShow();
    //        }
    //        catch { }

    //    }

    //    static void loadingDlg_onShow()
    //    {
    //        m_ManualRsEvt.Set();
    //    }

    //    public static bool IsActive { get; set; }
    //}



    // -----------------------------------------------------------------------

    public static class TaskbarProgress
    {
        public enum TaskbarStates
        {
            NoProgress = 0,
            Indeterminate = 0x1,
            Normal = 0x2,
            Error = 0x4,
            Paused = 0x8
        }

        [ComImport()]
        [Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ITaskbarList3
        {
            // ITaskbarList
            [PreserveSig]
            void HrInit();
            [PreserveSig]
            void AddTab(IntPtr hwnd);
            [PreserveSig]
            void DeleteTab(IntPtr hwnd);
            [PreserveSig]
            void ActivateTab(IntPtr hwnd);
            [PreserveSig]
            void SetActiveAlt(IntPtr hwnd);

            // ITaskbarList2
            [PreserveSig]
            void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fFullscreen);

            // ITaskbarList3
            [PreserveSig]
            void SetProgressValue(IntPtr hwnd, UInt64 ullCompleted, UInt64 ullTotal);
            [PreserveSig]
            void SetProgressState(IntPtr hwnd, TaskbarStates state);
        }

        [ComImport()]
        [Guid("56fdf344-fd6d-11d0-958a-006097c9a090")]
        [ClassInterface(ClassInterfaceType.None)]
        private class TaskbarInstance
        {
        }

        private static ITaskbarList3 taskbarInstance = (ITaskbarList3)new TaskbarInstance();
        private static bool taskbarSupported = Environment.OSVersion.Version >= new Version(6, 1);

        public static void SetState(IntPtr windowHandle, TaskbarStates taskbarState)
        {
            if (taskbarSupported) taskbarInstance.SetProgressState(windowHandle, taskbarState);
        }

        public static void SetValue(IntPtr windowHandle, double progressValue, double progressMax)
        {
            if (taskbarSupported) taskbarInstance.SetProgressValue(windowHandle, (ulong)progressValue, (ulong)progressMax);
        }
    }
}
