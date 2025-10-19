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
    public partial class ProcWorkMenuFm : Form, IBasicStyle
    {
        public int m_nStartPosition = 50;
        public int m_nBtnWidth;
        public Point m_Position;

        int m_totalWidth = 500;

        [DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RMGRAPI_ExecWorkProcessDlg();

        [DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RMGRAPI_ModifyWorkResultDlg();

        public ProcWorkMenuFm()
        {
            InitializeComponent();
            InitControlText();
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

            // 위치 지정
            this.Width = m_totalWidth = btnProcEmpWork.Width + btnModWorkResult.Width + btnSearchPeriodResult.Width + btnSearchPersonResult.Width + 100;
            btnSearchPersonResult.Location = new Point(this.Width - btnSearchPersonResult.Width - 20, 15);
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
        }

        public void InitData()
        {
            throw new NotImplementedException();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void ShowMenu()
        {
            int nScreenWidth = Screen.PrimaryScreen.Bounds.Width;
            int nXPos = Global.MainFormLocation.X + m_Position.X;
            //if (nScreenWidth < nXPos + this.Width)
            if (Global.MainFormSize.Width - m_Position.X < this.Width)
            {
                this.Location = new Point(Global.MainFormLocation.X + m_Position.X - (this.Width - (Global.MainFormSize.Width - m_Position.X)) - 5, Global.MainFormLocation.Y + m_Position.Y + 50);
                m_nStartPosition = (this.Width - (Global.MainFormSize.Width - m_Position.X)) + 5 + (m_nBtnWidth / 2);
            }
            else
            {
                this.Location = new Point(Global.MainFormLocation.X + m_Position.X, Global.MainFormLocation.Y + m_Position.Y + 50);
                m_nStartPosition = (m_nBtnWidth / 2);
            }

            timer_close.Interval = 2000;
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
        }

        private void btnProcEmpWork_Click(object sender, EventArgs e)
        {
            RMGRAPI_ExecWorkProcessDlg();
        }

        private void btnModWorkResult_Click(object sender, EventArgs e)
        {
            RMGRAPI_ModifyWorkResultDlg();
        }

        private void btnSearchPeriodResult_Click(object sender, EventArgs e)
        {// 기간별 근태 조회
            MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchPeriodResult);
            /*
            SearchPeriodResultFm dlg = new SearchPeriodResultFm();
            dlg.ShowDialog(this);
            */
        }

        private void btnSearchPersonResult_Click(object sender, EventArgs e)
        {// 개인별 근태 조회
            MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchPersonResult);
            /*
            SearchPersonResultFm dlg = new SearchPersonResultFm();
            dlg.ShowDialog(this);
            */
        }

    }
}
