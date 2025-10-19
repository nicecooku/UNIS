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
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.meal
{
    public partial class ucCalendarMealDay : UserControl, IBasicStyle
    {
        Color m_color1;
        Color m_color2;
        int m_clientOpcity = 255;

        DateTime m_date;
        bool m_isEnter;

        public ucCalendarMealDay()
        {
            InitializeComponent();

            InitControlText();

            m_color1 = Color.FromArgb(m_clientOpcity, 255, 255, 255);
            m_color2 = Color.FromArgb(m_clientOpcity, 244, 244, 244);
            lblMsg.Text = "";

            this.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    Font.Size, FontStyle.Regular);
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblBreakfast.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1);
            lblLunch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2);
            lblDinner.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3);

        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        public void SetCount(DateTime dt, int inCount, int outCount, int remaindCount, string msg)
        {
            m_date = dt;
            lblInResult.Text = inCount.ToString();
            lblOutResult.Text = outCount.ToString();
            lblRemaindResult.Text = remaindCount.ToString();
            lblMsg.Text = msg;
        }

        public void SetColor(Color color1, Color color2)
        {
            m_color1 = color1;
            m_color2 = color2;

        }

        private void ucCalendarMealDay_MouseEnter(object sender, EventArgs e)
        {
            BackColor = Color.FromArgb(44, 46, 58);
            m_isEnter = true;

        }

        private void ucCalendarMealDay_MouseLeave(object sender, EventArgs e)
        {
            BackColor = Color.FromArgb(30, 33, 38);
            m_isEnter = false;

        }

        private void ucCalendarMealDay_MouseClick(object sender, MouseEventArgs e)
        {
            int x = this.Width - 17;
            if (e.X > x && e.Y < 18)
            {
                GetMealCount();
            }
        }

        private void ucCalendarMealDay_Paint(object sender, PaintEventArgs e)
        {
            if (m_isEnter)
            {
                int x = this.Width - 17;
                e.Graphics.DrawImage(global::unis.presentation.Properties.Resources.refresh, x, 1, 15, 15);
            }
        }

        public void GetMealCount()
        {
            int nBreakfastCnt = 0;
            int nLunchCnt = 0;
            int nDinnerCnt = 0;
            int nEtcCnt = 0;

            byte[] d_type = new byte[4];
            byte[] d_count = new byte[4];
            byte[] l_type = new byte[4];
            byte[] l_count = new byte[4];

            string wq = string.Format("where a.C_Date = '{0}'", m_date.ToString("yyyyMMdd"));
            //관리자에 따라 조건 필터링
            if (SystemConfig.LogonInfo.auth.mgrScope == 1)   // 사업장
            {
                wq = wq + "and (a.C_Office = '" + SystemConfig.LogonInfo.cOffice + "' or a.C_Office = '****')";
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 0)  //부서
            {
                wq = wq + "and (a.C_Post = '" + SystemConfig.LogonInfo.cPost + "' or a.C_Post = '****')";
            }

            wq = wq + " and a.C_Date = b.C_Date and a.C_Time = b.C_Time ";
            wq = wq + " and a.L_TID = b.L_TID and a.L_UID = b.L_UID ";
            wq = wq + " group by b.L_MealType";

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter a, tMealEnter b", 2, wq,
                            "b.L_MealType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                            "sum(b.L_MealCount)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int type = BitConverter.ToInt32(d_type, 0);
                        int count = BitConverter.ToInt32(d_count, 0);

                        switch (type)
                        {
                            case 0:
                                nBreakfastCnt += count;
                                break;
                            case 1:
                                nLunchCnt += count;
                                break;
                            case 2:
                                nDinnerCnt += count;
                                break;
                            default:
                                nEtcCnt += count;
                                break;
                        }

                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        //bResult = false;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    //bResult = false;
                }

                lblInResult.Text = nBreakfastCnt.ToString();
                lblOutResult.Text = nLunchCnt.ToString();
                lblRemaindResult.Text = nDinnerCnt.ToString();
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }


        }



    }
}
