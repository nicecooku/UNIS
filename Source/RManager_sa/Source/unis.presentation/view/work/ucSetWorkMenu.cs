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
using unis.presentation.view.work.wizard;

namespace unis.presentation.view.work
{
    public partial class ucSetWorkMenu : UserControl, IBasicStyle
    {
        //public delegate void UpdateDelegate(JOB info, int id);
        //public event UpdateDelegate onUpdate;

        public int m_nStartPosition = 50;
        public int m_nBtnWidth;
        public Point m_Position;

        int m_totalWidth = 500;


        public ucSetWorkMenu()
        {
            InitializeComponent();

            InitControlText();
        }

        private void SetWorkMenuFm_Load(object sender, EventArgs e)
        {
            ShowMenu();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnWizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnRegWorkShift.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_SHIFT);
            btnRegWorkType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_TYPE);
            btnSetEmployeeWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_EMPLOYE_WORK);
            btnRegPayMoney.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_PAYMONEY);

            // 위치 지정
            this.Width = m_totalWidth = btnWizard.Width + btnRegWorkShift.Width + btnRegWorkType.Width + btnSetEmployeeWork.Width + btnRegPayMoney.Width + 120;
            btnRegPayMoney.Location = new Point(this.Width - btnRegPayMoney.Width - 20, 15);
            btnSetEmployeeWork.Location = new Point(btnRegPayMoney.Location.X - btnSetEmployeeWork.Width - 20, 15);
            btnRegWorkType.Location = new Point(btnSetEmployeeWork.Location.X - btnRegWorkType.Width - 20, 15);
            btnRegWorkShift.Location = new Point(btnRegWorkType.Location.X - btnRegWorkShift.Width - 20, 15);
            btnWizard.Location = new Point(btnRegWorkShift.Location.X - btnWizard.Width - 20, 15);

        }

        public void InitFont(Font font)
        {
            this.Font = font;

            btnWizard.Font = font;
            btnRegWorkShift.Font = font;
            btnRegWorkType.Font = font;
            btnSetEmployeeWork.Font = font;
            btnRegPayMoney.Font = font;
        }

        public void InitData()
        { }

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
            Rectangle rec3 = new Rectangle(0, 5, m_totalWidth, 40);
            e.Graphics.FillRectangle(sBrush, rec3);

            // 분리선
            //Brush oSeparationBrush = new SolidBrush(Color.FromArgb(255, 255, 255));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnRegWorkShift.Location.X + btnRegWorkShift.Size.Width + 10, 20, 1, 20));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnRegWorkType.Location.X + btnRegWorkType.Size.Width + 10, 20, 1, 20));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnSetEmployeeWork.Location.X + btnSetEmployeeWork.Size.Width + 10, 20, 1, 20));

        }

        private void btn_MouseEnter(object sender, EventArgs e)
        {
            timer_close.Stop();
        }

        private void SetWorkMenuFm_MouseEnter(object sender, EventArgs e)
        {
            timer_close.Stop();
        }

        private void SetWorkMenuFm_MouseLeave(object sender, EventArgs e)
        {
            timer_close.Interval = 100;
            timer_close.Start();
        }

        private void timer_close_Tick(object sender, EventArgs e)
        {
            //this.Close();
            this.Hide();
            timer_close.Stop();
        }

        private void btnRegWorkShift_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.RegWorkShift);
            //RegWorkShiftFm dlg = new RegWorkShiftFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void btnRegWorkType_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.RegWorkType);
            //RegWorkTypeFm dlg = new RegWorkTypeFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void btnSetEmployeeWork_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SetEmployeeWork);
            //SetEmployeeWorkFm dlg = new SetEmployeeWorkFm();
            //dlg.onUpdate += new SetEmployeeWorkFm.UpdateDelegate(setEmpWork_onUpdate);
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void btnRegPayMoney_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.RegPayMoney);
            //RegPayMoneyFm dlg = new RegPayMoneyFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void btnWizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.WizardWork);
            //WizardWorkFm dlg = new WizardWorkFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        //void setEmpWork_onUpdate(JOB info, int id)
        //{
        //    if (onUpdate != null)
        //        onUpdate(info, id);
        //}
    }
}
