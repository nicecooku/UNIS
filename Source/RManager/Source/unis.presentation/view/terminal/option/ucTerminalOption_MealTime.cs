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

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_MealTime : UserControl, IBasicStyle
    {
        public ucTerminalOption_MealTime()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbInput.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_INPUT);

            lblBreakfast.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST);
            lblLunch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH);
            lblDinner.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER);
            lblLateSack.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK);
            lblSnack.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK);

            chkDuplicate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALLOW_DUPLICATE);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        {

        }

        public void Destroy()
        {
            //throw new NotImplementedException();
        }

        #endregion

        private void stBreakfast_Leave(object sender, EventArgs e)
        {
            if (stBreakfast.Text == "00:00~00:00") return;

            string[] strArr = stBreakfast.Text.Split('~');

            string[] strTmp = strArr[0].Split(':');
            int nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
            strTmp = strArr[1].Split(':');
            int nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

            if(!ValidationCheck(0, nStart, nEnd))
            {
                //stBreakfast.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST));               
            }
        }

        private void stLunch_Leave(object sender, EventArgs e)
        {
            if (stLunch.Text == "00:00~00:00") return;

            string[] strArr = stLunch.Text.Split('~');

            string[] strTmp = strArr[0].Split(':');
            int nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
            strTmp = strArr[1].Split(':');
            int nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

            if(!ValidationCheck(1, nStart, nEnd))
            {
                //stLunch.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH));
            }
        }

        private void stDiner_Leave(object sender, EventArgs e)
        {
            if (stDiner.Text == "00:00~00:00") return;

            string[] strArr = stDiner.Text.Split('~');

            string[] strTmp = strArr[0].Split(':');
            int nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
            strTmp = strArr[1].Split(':');
            int nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

            if(!ValidationCheck(2, nStart, nEnd))
            {
                //stDiner.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER));
            }
        }

        private void stSnack_Leave(object sender, EventArgs e)
        {
            if (stSnack.Text == "00:00~00:00") return;

            string[] strArr = stSnack.Text.Split('~');

            string[] strTmp = strArr[0].Split(':');
            int nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
            strTmp = strArr[1].Split(':');
            int nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

            if(!ValidationCheck(3, nStart, nEnd))
            {
                //stSnack.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK));
            }
        }

        private void stLateSnack_Leave(object sender, EventArgs e)
        {
            if (stLateSnack.Text == "00:00~00:00") return;

            string[] strArr = stLateSnack.Text.Split('~');

            string[] strTmp = strArr[0].Split(':');
            int nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
            strTmp = strArr[1].Split(':');
            int nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

            if(!ValidationCheck(4, nStart, nEnd))
            {
                //stLateSnack.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK));
            }
        }

        private bool ValidationCheck(int sep, int sTime, int eTime)
        {
            string[] strArr;
            int nStart, nEnd;

            if (sep != 0)
            {
                strArr = stBreakfast.Text.Split('~');
                string[] strTmp = strArr[0].Split(':');
                nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
                strTmp = strArr[1].Split(':');
                nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

                if ((nStart > sTime && nStart > eTime) || (nEnd < sTime && nEnd < eTime))
                { // 정상
                }
                else
                { return false; }
            }
            if (sep != 1) // stLunch 비교
            {
                strArr = stLunch.Text.Split('~');
                string[] strTmp = strArr[0].Split(':');
                nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
                strTmp = strArr[1].Split(':');
                nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

                if ((nStart > sTime && nStart > eTime) || (nEnd < sTime && nEnd < eTime))
                { // 정상
                }
                else
                { return false; }
            }
            if (sep != 2) // stDiner 비교
            {
                strArr = stDiner.Text.Split('~');
                string[] strTmp = strArr[0].Split(':');
                nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
                strTmp = strArr[1].Split(':');
                nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

                if ((nStart > sTime && nStart > eTime) || (nEnd < sTime && nEnd < eTime))
                { // 정상
                }
                else
                { return false; }
            }
            if (sep != 3) // stSnack 비교
            {
                strArr = stSnack.Text.Split('~');
                string[] strTmp = strArr[0].Split(':');
                nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
                strTmp = strArr[1].Split(':');
                nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

                if ((nStart > sTime && nStart > eTime) || (nEnd < sTime && nEnd < eTime))
                { // 정상
                }
                else
                { return false; }
            }
            if (sep != 4) // stLateSnack 비교
            {
                strArr = stLateSnack.Text.Split('~');
                string[] strTmp = strArr[0].Split(':');
                nStart = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);
                strTmp = strArr[1].Split(':');
                nEnd = (Convert.ToInt32(strTmp[0]) * 60) + Convert.ToInt32(strTmp[1]);

                if ((nStart > sTime && nStart > eTime) || (nEnd < sTime && nEnd < eTime))
                { // 정상
                }
                else
                { return false; }
            }


            return true;
        }        



    }
}
