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

namespace unis.presentation.view.work
{
    public partial class ucProcWorkSummaryMenu : UserControl, IBasicStyle
    {

        public int m_nStartPosition = 50;
        public int m_nBtnWidth;
        public Point m_Position;

        int m_totalWidth = 500;

        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_ExecWorkSummaryDlg();

        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_ModifyWorkSummaryDlg();



        public ucProcWorkSummaryMenu()
        {
            InitializeComponent();
            InitControlText();
        }

        private void ProcWorkSummaryMenuFm_Load(object sender, EventArgs e)
        {
            ShowMenu();
        }
      
        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnProcWorkSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_SUMMARY);
            btnModWorkSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_SUMMARY);
            btnSearchPeriodSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY);
            btnSearchPersonSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_SUMMARY);

            // 위치 지정
            this.Width = m_totalWidth = btnProcWorkSummary.Width + btnModWorkSummary.Width + btnSearchPeriodSummary.Width + btnSearchPersonSummary.Width + 100;
            btnSearchPersonSummary.Location = new Point(this.Width - btnSearchPersonSummary.Width - 20, 15);
            btnSearchPeriodSummary.Location = new Point(btnSearchPersonSummary.Location.X - btnSearchPeriodSummary.Width - 20, 15);
            btnModWorkSummary.Location = new Point(btnSearchPeriodSummary.Location.X - btnModWorkSummary.Width - 20, 15);
            btnProcWorkSummary.Location = new Point(btnModWorkSummary.Location.X - btnProcWorkSummary.Width - 20, 15);
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            btnProcWorkSummary.Font = font;
            btnModWorkSummary.Font = font;
            btnSearchPeriodSummary.Font = font;
            btnSearchPersonSummary.Font = font;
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

        private void ProcWorkSummaryMenuFm_MouseEnter(object sender, EventArgs e)
        {
            timer_close.Stop();
        }

        private void ProcWorkSummaryMenuFm_MouseLeave(object sender, EventArgs e)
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

        private void btnProcWorkSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            //RMGRAPI_ExecWorkSummaryDlg();
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.ProcWorkSummary);
            
            //ProcWorkSummaryFm dlg = new ProcWorkSummaryFm();
            //dlg.ShowDialog();
        }

        private void btnModWorkSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            //RMGRAPI_ModifyWorkSummaryDlg();
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.ModWorkSummary);
            //ModWorkSummaryFm dlg = new ModWorkSummaryFm();
            //dlg.ShowDialog();
        }

        private void btnSearchPeriodSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SearchPeriodSummary);
            //SearchPeriodSummaryFm dlg = new SearchPeriodSummaryFm();
            //ShowForm.Show(dlg);
        }

        private void btnSearchPersonSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SearchPersonSummary);
            //SearchPersonSummaryFm dlg = new SearchPersonSummaryFm();
            //ShowForm.Show(dlg);
        }

    }
}
