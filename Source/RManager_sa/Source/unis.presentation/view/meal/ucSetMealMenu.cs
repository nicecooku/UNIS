using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using System.Drawing.Drawing2D;

namespace unis.presentation.view.meal
{
    public partial class ucSetMealMenu : UserControl, IBasicStyle
    {
        public int m_nStartPosition = 50;

        int m_totalWidth = 500;

        public ucSetMealMenu()
        {
            InitializeComponent();

            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                               ControlStyles.UserPaint, true);//중요합니다.

           // base.SetStyle(ControlStyles.Selectable | ControlStyles.FixedHeight, false);

            base.SetStyle(ControlStyles.ResizeRedraw, true);

            this.TabStop = false;

            this.BackColor = Color.Transparent;//중요합니다.


        }

        protected override void OnPaintBackground(PaintEventArgs pevent)//중요합니다.
        {
            base.OnPaintBackground(pevent);
        }


        public void InitControlText()
        {
            btnWizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnSetCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE);
            btnRegMealsCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE);
            btnRegMealPay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY);
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            //btnWizard.Font = font;
            //btnSetCode.Font = font;
            //btnRegMealsCode.Font = font;
            //btnRegMealPay.Font = font;

            // 위치 지정
            this.Width = m_totalWidth = btnRegMealPay.Width + btnRegMealsCode.Width + btnRegMealPay.Width + btnWizard.Width + 100;
            btnRegMealPay.Location = new Point(this.Width - btnRegMealPay.Width - 20, 15);
            btnRegMealsCode.Location = new Point(btnRegMealPay.Location.X - btnRegMealsCode.Width - 20, 15);
            btnSetCode.Location = new Point(btnRegMealsCode.Location.X - btnSetCode.Width - 20, 15);
            btnWizard.Location = new Point(btnSetCode.Location.X - btnWizard.Width - 20, 15);
        }

        public void InitData()
        {

        }

        public void Destroy()
        {

        }

        public void ShowMenu()
        {
            this.Show();
        }

        public void HideMenu()
        {
            timer_close.Interval = 1000;
            timer_close.Start();
        }

        private void btnWizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.Meal, SubClassType.WizardMeal);
            
            //wizard.WizardMealFm dlg = new wizard.WizardMealFm();
            //dlg.ShowDialog();
        }

        private void btnSetCode_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.Meal, SubClassType.SetMealCode);
            
            //RegMealCodeFm dlg = new RegMealCodeFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void btnRegMealsCode_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.Meal, SubClassType.SetMealsCode);
            //RegMealsCodeFm dlg = new RegMealsCodeFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void btnRegMealPay_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.Meal, SubClassType.SetMealPay);
            //RegMealPayFm dlg = new RegMealPayFm();
            //dlg.ShowDialog((IWin32Window)SystemConfig.m_mainFm);
        }

        private void ucSetMealMenu_MouseEnter(object sender, EventArgs e)
        {
            timer_close.Stop();
        }

        private void ucSetMealMenu_MouseLeave(object sender, EventArgs e)
        {
            timer_close.Interval = 100;
            timer_close.Start();
        }

        private void timer_close_Tick(object sender, EventArgs e)
        {
            this.Hide();

            timer_close.Stop();
        }

        private void ucSetMealMenu_Paint(object sender, PaintEventArgs e)
        {
            //e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            //GraphicsPath path = new GraphicsPath();
            //path.StartFigure();
            //path.AddLine(m_nStartPosition, 0, m_nStartPosition - 8, 5);
            //path.AddLine(m_nStartPosition - 8, 5, m_nStartPosition + 8, 5);
            //path.AddLine(m_nStartPosition + 8, 5, m_nStartPosition, 0);
            //path.CloseFigure();
            //SolidBrush sBrush = new SolidBrush(Color.FromArgb(146, 205, 25));
            //e.Graphics.FillPath(sBrush, path);
            //Rectangle rec3 = new Rectangle(0, 5, m_totalWidth, 45);
            //e.Graphics.FillRectangle(sBrush, rec3);
        }


    }
}
