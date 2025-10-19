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

namespace unis.presentation.view.work
{
    public partial class ucCalendarWorkDay : UserControl, IBasicStyle
    {
        Color m_color1;
        Color m_color2;
        int m_clientOpcity = 255;

        DateTime m_date;
        bool m_isEnter;

        public ucCalendarWorkDay()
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
            lblAttend.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);

            lblAbsent.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ABSENTEEISM);
            lblLate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LATE);

            //lblLeave.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2);
            //lblEtc.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
        }

        public void InitFont(Font font)
        {
            this.Font = base.Font;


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

        private void ucCalendarWorkDay_MouseEnter(object sender, EventArgs e)
        {
            BackColor = Color.FromArgb(44, 46, 58);
            m_isEnter = true;
        }

        private void ucCalendarWorkDay_MouseLeave(object sender, EventArgs e)
        {
            BackColor = Color.FromArgb(30, 33, 38);
            m_isEnter = false;
        }

        private void ucCalendarWorkDay_MouseClick(object sender, MouseEventArgs e)
        {
            int x = this.Width - 17;
            if (e.X > x && e.Y < 18)
            {
                GetWorkCount();
            }
        }

        public void GetWorkCount()
        {
            int nAttendanceCnt = 0;
            int nAbsentCnt = 0;
            int nLateCnt = 0;

            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_workState = new byte[4]; byte[] l_workState = new byte[4];
            byte[] d_late = new byte[4]; byte[] l_late = new byte[4];

            //string wq = string.Format("where C_WorkDate = '{0}' and L_Complete=1 group by l_uid, l_mode", dt.ToString("yyyyMMdd"));
            string wq = string.Format("where C_WorkDate = '{0}' and L_Complete=1 and L_WorkState <> 0", m_date.ToString("yyyyMMdd"));

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 3, wq,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "L_WorkState", UDBClient.DefColType.COL_LONG, d_workState, d_workState.Length, l_workState,
                            "L_LateTime", UDBClient.DefColType.COL_LONG, d_late, d_late.Length, l_late);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        int nWorkState = BitConverter.ToInt32(d_workState, 0);
                        int nLateTime = BitConverter.ToInt32(d_late, 0);
                        if (nWorkState == 1)
                            nAttendanceCnt++;
                        else if (nWorkState == 2)
                            nAbsentCnt++;
                        if (nLateTime > 0)
                            nLateCnt++;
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

                lblInResult.Text = nAttendanceCnt.ToString();
                lblOutResult.Text = nAbsentCnt.ToString();
                lblRemaindResult.Text = nLateCnt.ToString();
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void ucCalendarWorkDay_Paint(object sender, PaintEventArgs e)
        {
            if (m_isEnter)
            {
                int x = this.Width - 17;
                e.Graphics.DrawImage(global::unis.presentation.Properties.Resources.refresh, x, 1, 15, 15);
            }
        }

        private void lblInResult_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Attend");
            ShowUserWorkList dlg = new ShowUserWorkList(1, m_date);
            dlg.ShowDialog();
        }

        private void lblOutResult_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Absent");
            ShowUserWorkList dlg = new ShowUserWorkList(2, m_date);
            dlg.ShowDialog();
        }

        private void lblRemaindResult_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Late");
            ShowUserWorkList dlg = new ShowUserWorkList(3, m_date);
            dlg.ShowDialog();
        }


    }
}
