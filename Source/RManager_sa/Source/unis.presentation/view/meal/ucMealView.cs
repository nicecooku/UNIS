using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.controls;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.meal
{
    public partial class ucMealView : UserControl, IBasicStyle
    {
        //private LogManager log = new common.LogManager(LogType.Manager);
        private LogManager log = new common.LogManager(LogType.Manager);

        CalanderPanel m_calanderPnl;
        CalanderYoilPanel m_calanderYoilPanel;


        public ucMealView()
        {
            InitializeComponent();

            #region Initailze Calander
            // 달력 컨트롤 초기화
            DateTime now = DateTime.Now;
            m_calanderPnl = new CalanderPanel(MainClassType.Meal);
            m_calanderPnl.Dock = DockStyle.Fill;
            m_calanderPnl.setRowColumns(6/*GetRowCount(now)*/, 7);  //컬럼이 7개 로우가 6개 설정
            m_calanderPnl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(59)))), ((int)(((byte)(70)))));
            pnlCalendar.Controls.Add(m_calanderPnl);
            m_calanderPnl.setMonth(now);

            m_calanderYoilPanel = new CalanderYoilPanel();
            m_calanderYoilPanel.Dock = DockStyle.Fill;
            m_calanderYoilPanel.setRowColumns(7);  //컬럼이 7개 로우가 6개 설정
            pnlDayOfWeek.Controls.Add(m_calanderYoilPanel);
            m_calanderYoilPanel.setText();

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(now.Month), now.Year);
            #endregion

            //if (m_setMealMenu == null)
            //{
            //    m_setMealMenu = new SetMealMenuFm();
            //}

            btnSetMeal.ForeColor = Color.White;
            btnSearchHistroy.ForeColor = Color.White;
            btnSearchDept.ForeColor = Color.White;
            btnSearchUser.ForeColor = Color.White;
            btnProcMeal.ForeColor = Color.White;
        }


        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL);

            //btnWizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnProcMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_MEAL_MANUALLY);
            btnSearchHistroy.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY);
            btnSearchDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST);
            btnSearchUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON);
            btnSetMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            //btnSetCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE);            
            //btnRegMealsCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE);
            //btnRegMealPay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY);


            m_calanderYoilPanel.setText();

            btnDownYear.Text = "<<";
            btnDownMonth.Text = "<";
            btnUpYear.Text = ">>";
            btnUpMonth.Text = ">";

            SetMealMenu.InitControlText();
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;
            pnlCalendar.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            btnSearchHistroy.Font = font;
            btnSearchDept.Font = font;
            btnSearchUser.Font = font;
            btnSetCode.Font = font;

            lblYear.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblYear.Font.Size, FontStyle.Regular);
            //lblYear.Font = font;

            SetMealMenu.InitFont(font);

            // 위치 지정
            //btnRegMealPay.Location = new Point(pnlTop.Width - btnRegMealPay.Size.Width - 20, 20);
            //btnRegMealsCode.Location = new Point(btnRegMealPay.Location.X - btnRegMealsCode.Size.Width - 20, 20);
            //btnSetCode.Location = new Point(btnRegMealsCode.Location.X - btnSetCode.Size.Width - 20, 20);
            btnSetMeal.Location = new Point(pnlTop.Width - btnSetMeal.Size.Width - 60, 20);
            btnSearchUser.Location = new Point(btnSetMeal.Location.X - btnSearchUser.Size.Width - 20, 20);
            btnSearchDept.Location = new Point(btnSearchUser.Location.X - btnSearchDept.Size.Width - 20, 20);
            btnSearchHistroy.Location = new Point(btnSearchDept.Location.X - btnSearchHistroy.Size.Width - 20, 20);
            btnProcMeal.Location = new Point(btnSearchHistroy.Location.X - btnProcMeal.Size.Width - 20, 20);
            // btnWizard.Location = new Point(btnSearchHistroy.Location.X - btnWizard.Size.Width - 20, 20);

            pnlTop.Invalidate();
        }

        public void InitData()
        {
            SetMealMenu.InitData();

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void Destroy()
        {
            SetMealMenu.Destroy();
        }
        #endregion

        #region Calander event
        private int GetRowCount(DateTime DayNow)
        {
            DateTime Start = new DateTime(DayNow.Year, DayNow.Month, 1);  //그달이 시작하는 날을 지정해준다(항상 1일부터시작)
            int End = DateTime.DaysInMonth(DayNow.Year, DayNow.Month);    //그달의 맨 마지막 날을 알아온다
            int week = (int)Start.DayOfWeek;                        //그달의 시작하는 요일을알아온다(0:Sunday,1:Monday,2:Tuesday ~ 6:Saturday)
            int weekCnt = (int)Math.Floor((double)(End / 7));       //그달의 맨 마지막 요일에서 일주일로 나눈 몫을 가지고 온다
            int modNum = End % 7;                                   //그달의 맨 마지막 요일에서 일주일로 나눈 나머지 값을 가지고 온다.
            int RowNum = 0;


            // 첫주가 Sunday 부터 시작하지 않을경우
            if (week != 0)
            {
                if ((week + modNum) <= 7)
                    //시작하는 주의 요일 값과 나머지 값을 더해서 7 이하일 경우에는 기존 주 값에 1값을 더해준다
                    RowNum = weekCnt + 1;
                else
                    //시작하는 주의 요일 값과 나머지 값을 더해서 7 이상일때는 기존 주에 2를 더해준다.
                    RowNum = weekCnt + 2;
            }
            else
            {
                // 첫주가 Sunday 부터 시작할 경우
                if (modNum != 0)
                    //나머지 값이 0 이상일때는 1만더해준다
                    RowNum = weekCnt + 1;
                else
                    //나머지 값이 0 일때는 Sunday 부터 시작하는 2월달이다
                    RowNum = weekCnt;
            }
            return RowNum;
        }

        private void uMain_SizeChanged(object sender, EventArgs e)
        {
            if (m_calanderYoilPanel != null)
                m_calanderYoilPanel.setText();

            //             m_calanderYoilPanel.Refresh();
            //             m_calanderPnl.Refresh();

        }

        private void btnYearDown_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime DownDate = new DateTime(tmpDate.Year - 1, tmpDate.Month, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(DownDate.Month), DownDate.Year);

            m_calanderPnl.setMonth(DownDate);

        }

        private void btnMonthDown_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime DownDate;
            if (tmpDate.Month > 1)
                DownDate = new DateTime(tmpDate.Year, tmpDate.Month - 1, 1);
            //DownDate = new DateTime(tmpDate.Year, tmpDate.Month - 1, tmpDate.Day);
            else
                DownDate = new DateTime(tmpDate.Year - 1, 12, 1);
            //DownDate = new DateTime(tmpDate.Year - 1, 12, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(DownDate.Month), DownDate.Year);

            m_calanderPnl.setMonth(DownDate);
        }

        private void btnMonthUp_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime UpDate;
            if (tmpDate.Month < 12)
                UpDate = new DateTime(tmpDate.Year, tmpDate.Month + 1, tmpDate.Day);
            else
                UpDate = new DateTime(tmpDate.Year + 1, 1, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(UpDate.Month), UpDate.Year);
            m_calanderPnl.setMonth(UpDate);
        }

        private void btnYearUp_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime UpDate = new DateTime(tmpDate.Year + 1, tmpDate.Month, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(UpDate.Month), UpDate.Year);

            m_calanderPnl.setMonth(UpDate);

        }
        #endregion

        private void btnDownYear_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime DownDate = new DateTime(tmpDate.Year - 1, tmpDate.Month, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(DownDate.Month), DownDate.Year);

            m_calanderPnl.setMonth(DownDate);
        }

        private void btnDownMonth_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime DownDate;
            if (tmpDate.Month > 1)
                DownDate = new DateTime(tmpDate.Year, tmpDate.Month - 1, 1);
            //DownDate = new DateTime(tmpDate.Year, tmpDate.Month - 1, tmpDate.Day);
            else
                DownDate = new DateTime(tmpDate.Year - 1, 12, 1);
            //DownDate = new DateTime(tmpDate.Year - 1, 12, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(DownDate.Month), DownDate.Year);
            m_calanderPnl.setMonth(DownDate);

            monthCalendar1.Visible = false;
        }

        private void btnUpMonth_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime UpDate;
            if (tmpDate.Month < 12)
                UpDate = new DateTime(tmpDate.Year, tmpDate.Month + 1, tmpDate.Day);
            else
                UpDate = new DateTime(tmpDate.Year + 1, 1, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(UpDate.Month), UpDate.Year);
            m_calanderPnl.setMonth(UpDate);

            monthCalendar1.Visible = false;
        }

        private void btnUpYear_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime UpDate = new DateTime(tmpDate.Year + 1, tmpDate.Month, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(UpDate.Month), UpDate.Year);
            m_calanderPnl.setMonth(UpDate);
        }

        private void btnProcMeal_Click(object sender, EventArgs e)
        {
            ProcEmployeeMealFm dlg = new ProcEmployeeMealFm();
            dlg.ShowDialog();
        }

        private void btnSetCode_Click(object sender, EventArgs e)
        {
            RegMealCodeFm setMealCodeDlg = new RegMealCodeFm();
            setMealCodeDlg.ShowDialog(this);
        }

        private void btnRegMealsCode_Click(object sender, EventArgs e)
        {
            RegMealsCodeFm regMealsDlg = new RegMealsCodeFm();
            regMealsDlg.ShowDialog(this);
        }

        private void btnRegMealPay_Click(object sender, EventArgs e)
        {
            RegMealPayFm regMealPayDlg = new RegMealPayFm();
            regMealPayDlg.ShowDialog(this);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnSearchDept_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_outDept)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST));
                return;
            }
            SearchDeptFm searchDeptDlg = new SearchDeptFm();
            searchDeptDlg.ShowDialog(this);
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_outPerson)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON));
                return;
            }
            SearchPersonFm searchPersonDlg = new SearchPersonFm();
            searchPersonDlg.ShowDialog(this);
        }

        private void btnSearchHistroy_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_outRecord)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY));
                return;
            }

            SearchRecordFm dlg = new SearchRecordFm();
            dlg.ShowDialog(this);
        }

        private void btnWizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SET));
                return;
            }

            wizard.WizardMealFm dlg = new wizard.WizardMealFm();
            dlg.ShowDialog(this);
        }

        //SetMealMenuFm m_setMealMenu;
        private void btnSetMeal_MouseEnter(object sender, EventArgs e)
        {
            //m_setMealMenu.m_Position = btnSetMeal.Location;
            //m_setMealMenu.m_nBtnWidth = btnSetMeal.Width;
            //m_setMealMenu.Show();
            //m_setMealMenu.ShowMenu();

            if (this.Width < btnSetMeal.Location.X + SetMealMenu.Width)
                SetMealMenu.Location = new Point(this.Width - SetMealMenu.Width - 30, btnSetMeal.Location.Y + 30);
            else
                SetMealMenu.Location = new Point(btnSetMeal.Location.X - 30, btnSetMeal.Location.Y + 30);
            SetMealMenu.ShowMenu();
        }

        private void btnSetMeal_MouseLeave(object sender, EventArgs e)
        {
            SetMealMenu.HideMenu();
        }

        private void btnSetMeal_Click(object sender, EventArgs e)
        {
            btnSetMeal_MouseEnter(this, new EventArgs());
        }


        void m_setMealMenu_onUpdate(JOB info, int id)
        {
            //if (onUpdate != null)
            //    onUpdate(MainClassType.Employee, info, id);

        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnWizard.Location.X + btnWizard.Size.Width + 10, 20, 1, 18));
            //e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnWizard.Location.X + btnWizard.Size.Width + 11, 20, 1, 18));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSearchHistroy.Location.X + btnSearchHistroy.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSearchHistroy.Location.X + btnSearchHistroy.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSearchDept.Location.X + btnSearchDept.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSearchDept.Location.X + btnSearchDept.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSearchUser.Location.X + btnSearchUser.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSearchUser.Location.X + btnSearchUser.Size.Width + 11, 22, 1, 12));

            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSetCode.Location.X + btnSetCode.Size.Width + 10, 20, 1, 18));
            //e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSetCode.Location.X + btnSetCode.Size.Width + 11, 20, 1, 18));

            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnRegMealsCode.Location.X + btnRegMealsCode.Size.Width + 10, 20, 1, 18));
            //e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnRegMealsCode.Location.X + btnRegMealsCode.Size.Width + 11, 20, 1, 18));

            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));

        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void lblYear_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            //this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(e.Start.Month), e.Start.Year);

            //m_calanderPnl.setMonth(e.Start);

            //monthCalendar1.Visible = false;
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(e.Start.Month), e.Start.Year);

            m_calanderPnl.setMonth(e.Start);

            monthCalendar1.Visible = false;
        }

        private void ucMealView_Resize(object sender, EventArgs e)
        {
            tableMain.Location = new Point(0, pnlTop.Height);
            tableMain.Size = new Size(this.Width, this.Height - pnlTop.Height);

            pnlDayOfWeek.Location = new Point(2, 1);
            pnlDayOfWeek.Size = new Size(this.pnlMain.Width - 4, 40);
            pnlCalendar.Location = new Point(2, pnlDayOfWeek.Height - 2);
            pnlCalendar.Size = new Size(this.pnlMain.Width - 4, this.pnlMain.Height - pnlDayOfWeek.Height - 3);

            pnlYoil.Location = new Point((pnlSkipCalendar.Width / 2) - (pnlYoil.Width / 2), (pnlSkipCalendar.Height / 2) - (pnlYoil.Height / 2));

            monthCalendar1.Location = new Point(pnlYoil.Location.X - 5, pnlYoil.Location.Y + pnlTop.Height + pnlYoil.Height);
        }

      















    }
}
