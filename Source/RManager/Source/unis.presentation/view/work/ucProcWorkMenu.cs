using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using unis.common.converter;

namespace unis.presentation.view.work
{
    public partial class ucProcWorkMenu : UserControl, IBasicStyle
    {
        public int m_nStartPosition = 50;
        public int m_nBtnWidth;
        public Point m_Position;

        int m_totalWidth = 500;

        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_ExecWorkProcessDlg();

        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_ModifyWorkResultDlg();

        //[DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RNativeAPI_SetSystemConfig(byte[] Data, int DataLen);

        //[DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RNativeAPI_SetProcResultEnv(string Period1, string Period2);
        ////public static extern uint RNativeAPI_SetProcResultEnv(IntPtr sc, int len, string Period1, string Period2);

        //[DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RNativeAPI_UDBConnect(string OdbcName, string LogonID, string LogonPW);

        //[DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RNativeAPI_UDBDisconnect();

        public ucProcWorkMenu()
        {
            InitializeComponent();
            InitControlText();

            /*
            //byte[] sc = new byte[sizeof(Global.rnlConfig)];
            Global.rnlConfig = new Global.RNativeLibConfig();
            Global.rnlConfig.bUnisWork = 1;

            byte[] ip = Common.GetBytes(SystemConfig.RemoteConfig.Connection.UDBServerIP);

            Buffer.BlockCopy(ip, 0, Global.rnlConfig.udbServerIP, 0, ip.Length);
            //Global.rnlConfig.udbServerIP = Common.GetBytes(SystemConfig.RemoteConfig.Connection.UDBServerIP);
            Global.rnlConfig.udbServerPort = SystemConfig.RemoteConfig.Connection.UDBServerPort;

            string strPeriod1 = "20151001";
            string strPeriod2 = "20151101";
            //IntPtr sc = Marshal.AllocHGlobal(Marshal.SizeOf(Global.rnlConfig));
            //Marshal.StructureToPtr(Global.rnlConfig, sc, false);

            uint bResult = RNativeAPI_SetSystemConfig(DataManager.StructToByte(Global.rnlConfig), Marshal.SizeOf(Global.rnlConfig));

            bResult = RNativeAPI_UDBConnect("UNIS", "unisusr", "unisamho");
            bResult = RNativeAPI_SetProcResultEnv(strPeriod1, strPeriod2);
            RNativeAPI_UDBDisconnect();
            */

        }

        private void ProcWorkMenuFm_Load(object sender, EventArgs e)
        {
            ShowMenu();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnProcEmpWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_PROCESS);
            btnModWorkResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_RESULT);
            btnSearchPeriodResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT);
            btnSearchPersonResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_RESULT);
            btnSearchWeekResult.Text = MultiLanguage.GetText(MultiLanUnique.TDC_OUTPUT_WEEK_RESULT);

            // 위치 지정
            this.Width = m_totalWidth = btnProcEmpWork.Width + btnModWorkResult.Width + btnSearchPeriodResult.Width + btnSearchPersonResult.Width + btnSearchWeekResult.Width + 120;
            btnSearchWeekResult.Location = new Point(this.Width - btnSearchWeekResult.Width - 20, 15);
            btnSearchPersonResult.Location = new Point(btnSearchWeekResult.Location.X - btnSearchPersonResult.Width - 20, 15);
            btnSearchPeriodResult.Location = new Point(btnSearchPersonResult.Location.X - btnSearchPeriodResult.Width - 20, 15);
            btnModWorkResult.Location = new Point(btnSearchPeriodResult.Location.X - btnModWorkResult.Width - 20, 15);
            btnProcEmpWork.Location = new Point(btnModWorkResult.Location.X - btnProcEmpWork.Width - 20, 15);
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            btnProcEmpWork.Font = font;
            btnModWorkResult.Font = font;
            btnSearchPeriodResult.Font = font;
            btnSearchPersonResult.Font = font;
            btnSearchWeekResult.Font = font;
        }

        public void InitData()
        {
        }

        public void Destroy()
        {
        }

        #endregion

        public void ShowMenu()
        {
            this.Show();
        }

        public void HideMenu()
        {
            timer_close.Interval = 1000;
            timer_close.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddLine(m_nStartPosition, 0, m_nStartPosition - 8, 5);
            path.AddLine(m_nStartPosition - 8, 5, m_nStartPosition + 8, 5);
            path.AddLine(m_nStartPosition + 8, 5, m_nStartPosition, 0);
            path.CloseFigure();
            SolidBrush sBrush = new SolidBrush(Color.FromArgb(146, 205, 25));
            e.Graphics.FillPath(sBrush, path);
            Rectangle rec3 = new Rectangle(0, 5, m_totalWidth, 45);
            e.Graphics.FillRectangle(sBrush, rec3);

            // 분리선
            //Brush oSeparationBrush = new SolidBrush(Color.FromArgb(255, 255, 255));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnRegWorkShift.Location.X + btnRegWorkShift.Size.Width + 10, 20, 1, 20));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnRegWorkType.Location.X + btnRegWorkType.Size.Width + 10, 20, 1, 20));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnSetEmployeeWork.Location.X + btnSetEmployeeWork.Size.Width + 10, 20, 1, 20));

        }

        private void ProcWorkMenuFm_MouseEnter(object sender, EventArgs e)
        {
            timer_close.Stop();
        }

        private void ProcWorkMenuFm_MouseLeave(object sender, EventArgs e)
        {
            timer_close.Interval = 100;
            timer_close.Start();
        }

        private void btn_MouseEnter(object sender, EventArgs e)
        {
            timer_close.Stop();
        }

        private void timer_close_Tick(object sender, EventArgs e)
        {
            //this.Close();
            this.Hide();

            timer_close.Stop();
        }

        private void btnProcEmpWork_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            //RMGRAPI_ExecWorkProcessDlg();
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.ProcEmpWork);
        }

        private void btnModWorkResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            //RMGRAPI_ModifyWorkResultDlg();            
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.ModWorkResult);
        }

        private void btnSearchPeriodResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            // 기간별 근태 조회
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SearchPeriodResult);
        }

        private void btnSearchPersonResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            // 개인별 근태 조회
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SearchPersonResult);
        }
        private void btnSearchWeekResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SearchWeekResult);
        }
    }
}
