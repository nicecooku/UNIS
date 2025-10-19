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
using unis.controls;

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_Lock : UserControl, IBasicStyle
    {
        public byte[] m_scheduletmp = new byte[300];

        private ucTimeLine[] m_scheduleTimes;

        int[][] m_setLockArr = new int[3][];
        int[][] m_setOpenArr = new int[3][];


        public ucTerminalOption_Lock()
        {
            InitializeComponent();

            m_scheduleTimes = new ucTimeLine[10];
            m_scheduleTimes[0] = tlSun;
            m_scheduleTimes[1] = tlMon;
            m_scheduleTimes[2] = tlTue;
            m_scheduleTimes[3] = tlWed;
            m_scheduleTimes[4] = tlThu;
            m_scheduleTimes[5] = tlFri;
            m_scheduleTimes[6] = tlSat;
            m_scheduleTimes[7] = tlHol1;
            m_scheduleTimes[8] = tlHol2;
            m_scheduleTimes[9] = tlHol3;

            m_setLockArr[0] = new int[2];
            m_setLockArr[1] = new int[2];
            m_setLockArr[2] = new int[2];

            m_setOpenArr[0] = new int[2];
            m_setOpenArr[1] = new int[2];
            m_setOpenArr[2] = new int[2];


            txtLockTime1.Text = "00:00~00:00";
            txtLockTime2.Text = "00:00~00:00";
            txtLockTime3.Text = "00:00~00:00";

            txtOpenTime1.Text = "00:00~00:00";
            txtOpenTime2.Text = "00:00~00:00";
            txtOpenTime3.Text = "00:00~00:00";

            txtDoorSec.Text = "3000";
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
             grbInput.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_INPUT);

            lblSetLock.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED);
            lblSetOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OPEN);
            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_STATEMENT);

            lblSun.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN);
            lblMon.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON);
            lblTue.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE);
            lblWed.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED);
            lblThu.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU);
            lblFri.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI);
            lblSat.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT);
            lblHol1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOLIDAY1);
            lblHol2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOLIDAY2);
            lblHol3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOLIDAY3);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            lblDoorDuration.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DOOROPEN_DURATION);
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            cbbType.Font = font;
            btnApply.Font = font;

        }

        public void InitData()
        {
            cbbType.Items.Clear();
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ALL));
            string str;
            str = string.Format("{0}~{1}", MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON), MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI));
            cbbType.Items.Add(str);
            str = string.Format("{0}~{1}", MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT), MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN));
            cbbType.Items.Add(str);
            str = string.Format("{0} 1,2,3", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));
            cbbType.Items.Add(str);
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT));
            str = string.Format("{0} 1", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));
            cbbType.Items.Add(str);
            str = string.Format("{0} 2", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));
            cbbType.Items.Add(str);
            str = string.Format("{0} 3", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));
            cbbType.Items.Add(str);
            cbbType.SelectedIndex = 0;

        }

        public void Destroy()
        {

        }

        #endregion

        private void btnApply_Click(object sender, EventArgs e)
        {
            string[] strTemp;
            foreach (Control ctr in grbInput.Controls)
            {
                if(ctr is MaskedTextBox)
                {                    
                    strTemp = ctr.Text.Split(new char[] { '~' });
                    if (Convert.ToInt32(strTemp[0].Replace(":", "" )) > Convert.ToInt32(strTemp[1].Replace(":" , "")))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME));
                        ctr.Focus();
                        return;
                    }
                }
            }
          

            //for (int i = 0; i < 10; i++)
            //{
            //    m_scheduleTimes[i].Clear();
            //    m_scheduleTimes[i].Refresh();
            //}

            //Array.Clear(m_scheduletmp, 0, m_scheduletmp.Length);



            byte[] bScheduleArr = new byte[30];
            for (int i = 0; i < 3; i++)
            {
                byte[] locktime = new byte[4];
                byte[] opentime = new byte[4];
                if (i == 0)
                {
                    string[] strSE = txtLockTime1.Text.Split(new char[] { '~' });
                    string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                    string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                    locktime[0] = string.IsNullOrEmpty(strSHHmm[0]) ? (byte)0 : Convert.ToByte(strSHHmm[0]);
                    locktime[1] = string.IsNullOrEmpty(strSHHmm[1]) ? (byte)0 : Convert.ToByte(strSHHmm[1]);
                    locktime[2] = string.IsNullOrEmpty(strEHHmm[0]) ? (byte)0 : Convert.ToByte(strEHHmm[0]);
                    locktime[3] = string.IsNullOrEmpty(strEHHmm[1]) ? (byte)0 : Convert.ToByte(strEHHmm[1]);
                    strSE = txtOpenTime1.Text.Split(new char[] { '~' });
                    strSHHmm = strSE[0].Split(new char[] { ':' });
                    strEHHmm = strSE[1].Split(new char[] { ':' });
                    opentime[0] = string.IsNullOrEmpty(strSHHmm[0]) ? (byte)0 : Convert.ToByte(strSHHmm[0]);
                    opentime[1] = string.IsNullOrEmpty(strSHHmm[1]) ? (byte)0 : Convert.ToByte(strSHHmm[1]);
                    opentime[2] = string.IsNullOrEmpty(strEHHmm[0]) ? (byte)0 : Convert.ToByte(strEHHmm[0]);
                    opentime[3] = string.IsNullOrEmpty(strEHHmm[1]) ? (byte)0 : Convert.ToByte(strEHHmm[1]);

                }
                else if (i == 1)
                {
                    string[] strSE = txtLockTime2.Text.Split(new char[] { '~' });
                    string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                    string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                    locktime[0] = string.IsNullOrEmpty(strSHHmm[0]) ? (byte)0 : Convert.ToByte(strSHHmm[0]);
                    locktime[1] = string.IsNullOrEmpty(strSHHmm[1]) ? (byte)0 : Convert.ToByte(strSHHmm[1]);
                    locktime[2] = string.IsNullOrEmpty(strEHHmm[0]) ? (byte)0 : Convert.ToByte(strEHHmm[0]);
                    locktime[3] = string.IsNullOrEmpty(strEHHmm[1]) ? (byte)0 : Convert.ToByte(strEHHmm[1]);
                    strSE = txtOpenTime2.Text.Split(new char[] { '~' });
                    strSHHmm = strSE[0].Split(new char[] { ':' });
                    strEHHmm = strSE[1].Split(new char[] { ':' });
                    opentime[0] = string.IsNullOrEmpty(strSHHmm[0]) ? (byte)0 : Convert.ToByte(strSHHmm[0]);
                    opentime[1] = string.IsNullOrEmpty(strSHHmm[1]) ? (byte)0 : Convert.ToByte(strSHHmm[1]);
                    opentime[2] = string.IsNullOrEmpty(strEHHmm[0]) ? (byte)0 : Convert.ToByte(strEHHmm[0]);
                    opentime[3] = string.IsNullOrEmpty(strEHHmm[1]) ? (byte)0 : Convert.ToByte(strEHHmm[1]);
                }
                else if (i == 2)
                {
                    string[] strSE = txtLockTime3.Text.Split(new char[] { '~' });
                    string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                    string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                    locktime[0] = string.IsNullOrEmpty(strSHHmm[0]) ? (byte)0 : Convert.ToByte(strSHHmm[0]);
                    locktime[1] = string.IsNullOrEmpty(strSHHmm[1]) ? (byte)0 : Convert.ToByte(strSHHmm[1]);
                    locktime[2] = string.IsNullOrEmpty(strEHHmm[0]) ? (byte)0 : Convert.ToByte(strEHHmm[0]);
                    locktime[3] = string.IsNullOrEmpty(strEHHmm[1]) ? (byte)0 : Convert.ToByte(strEHHmm[1]);
                    strSE = txtOpenTime3.Text.Split(new char[] { '~' });
                    strSHHmm = strSE[0].Split(new char[] { ':' });
                    strEHHmm = strSE[1].Split(new char[] { ':' });
                    opentime[0] = string.IsNullOrEmpty(strSHHmm[0]) ? (byte)0 : Convert.ToByte(strSHHmm[0]);
                    opentime[1] = string.IsNullOrEmpty(strSHHmm[1]) ? (byte)0 : Convert.ToByte(strSHHmm[1]);
                    opentime[2] = string.IsNullOrEmpty(strEHHmm[0]) ? (byte)0 : Convert.ToByte(strEHHmm[0]);
                    opentime[3] = string.IsNullOrEmpty(strEHHmm[1]) ? (byte)0 : Convert.ToByte(strEHHmm[1]);
                }

                // Lock 스케줄 테이블 
                bScheduleArr[(i * 5) + 0] = 0x01;
                bScheduleArr[(i * 5) + 1] = locktime[0];
                bScheduleArr[(i * 5) + 2] = locktime[1];
                bScheduleArr[(i * 5) + 3] = locktime[2];
                bScheduleArr[(i * 5) + 4] = locktime[3];
                // Open 스케줄 테이블 
                bScheduleArr[(i * 5) + 15] = 0x01;
                bScheduleArr[(i * 5) + 16] = opentime[0];
                bScheduleArr[(i * 5) + 17] = opentime[1];
                bScheduleArr[(i * 5) + 18] = opentime[2];
                bScheduleArr[(i * 5) + 19] = opentime[3];
            }


            int nSelect = cbbType.SelectedIndex;

            switch (nSelect)
            {
                case 0:
                    for (int i = 0; i < 10; i++)
                    {
                        m_scheduleTimes[i].Clear();

                        Common.memcpy(m_scheduletmp, i * 30, bScheduleArr, 0, 30);
                        for (int j = 0; j < 3; j++)
                        {
                            string strMsg;
                            // Lock 스케줄 테이블                             
                            m_scheduleTimes[i].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                            // Open 스케줄 테이블 
                            m_scheduleTimes[i].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                            m_scheduleTimes[i].Refresh();
                        }
                    }
                    break;
                case 1:
                    for (int i = 1; i < 6; i++)
                    {
                        m_scheduleTimes[i].Clear();

                        Common.memcpy(m_scheduletmp, i * 30, bScheduleArr, 0, 30);
                        for (int j = 0; j < 3; j++)
                        {
                            string strMsg;
                            // Lock 스케줄 테이블                             
                            m_scheduleTimes[i].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                            // Open 스케줄 테이블 
                            m_scheduleTimes[i].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                            m_scheduleTimes[i].Refresh();
                        }
                    }

                    break;
                case 2:
                    Common.memcpy(m_scheduletmp, 0, bScheduleArr, 0, 30);
                    Common.memcpy(m_scheduletmp, 6 * 30, bScheduleArr, 0, 30);
                    m_scheduleTimes[0].Clear();
                    m_scheduleTimes[6].Clear();

                    for (int j = 0; j < 3; j++)
                    {
                        string strMsg;
                        // Lock 스케줄 테이블                             
                        m_scheduleTimes[0].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                        // Open 스케줄 테이블 
                        m_scheduleTimes[0].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                        m_scheduleTimes[0].Refresh();
                    }
                    for (int j = 0; j < 3; j++)
                    {
                        string strMsg;
                        // Lock 스케줄 테이블                             
                        m_scheduleTimes[6].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                        // Open 스케줄 테이블 
                        m_scheduleTimes[6].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                        m_scheduleTimes[6].Refresh();
                    }
                    break;
                case 3:
                    for (int i = 7; i < 10; i++)
                    {
                        m_scheduleTimes[i].Clear();

                        Common.memcpy(m_scheduletmp, i * 30, bScheduleArr, 0, 30);
                        for (int j = 0; j < 3; j++)
                        {
                            string strMsg;
                            // Lock 스케줄 테이블                             
                            m_scheduleTimes[i].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                            // Open 스케줄 테이블 
                            m_scheduleTimes[i].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                            m_scheduleTimes[i].Refresh();
                        }
                    }
                    break;
                default:
                    Common.memcpy(m_scheduletmp, (nSelect - 4) * 30, bScheduleArr, 0, 30);
                    m_scheduleTimes[nSelect - 4].Clear();
                    for (int j = 0; j < 3; j++)
                    {
                        string strMsg;
                        // Lock 스케줄 테이블                             
                        m_scheduleTimes[nSelect - 4].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                        // Open 스케줄 테이블 
                        m_scheduleTimes[nSelect - 4].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                        m_scheduleTimes[nSelect - 4].Refresh();
                    }
                    break;
            }
        }

        public void UpdateSchedule()
        {
            byte[] bScheduleArr = new byte[30];
            for (int i = 0; i < 10; i++)
            {
                m_scheduleTimes[i].Clear();

                Common.memcpy(bScheduleArr, 0, m_scheduletmp, i * 30, 30);
                for (int j = 0; j < 3; j++)
                {
                    string strMsg;
                    // Lock 스케줄 테이블                             
                    m_scheduleTimes[i].SetValue(0, bScheduleArr[(j * 5) + 1], bScheduleArr[(j * 5) + 2], bScheduleArr[(j * 5) + 3], bScheduleArr[(j * 5) + 4], out strMsg);
                    // Open 스케줄 테이블 
                    m_scheduleTimes[i].SetValue(1, bScheduleArr[(j * 5) + 16], bScheduleArr[(j * 5) + 17], bScheduleArr[(j * 5) + 18], bScheduleArr[(j * 5) + 19], out strMsg);
                    m_scheduleTimes[i].Refresh();
                }

            }

            tlSetLock.Clear();
            tlSetOpen.Clear();
   
        }


        private bool tlSetLock_onChangedValue(int index1, int index2, string value)
        {
            return CheckDupLock(index2, value);
        }

        private bool CheckDupLock(int index2, string value)
        {
            string[] strSE = value.Split(new char[] { '~' });
            string[] strSHM = strSE[0].Split(new char[] { ':' });
            string[] strEHM = strSE[1].Split(new char[] { ':' });
            int nSHour = Convert.ToInt32(strSHM[0]);
            int nSMinute = Convert.ToInt32(strSHM[1]);
            int nEHour = Convert.ToInt32(strEHM[0]);
            int nEMinute = Convert.ToInt32(strEHM[1]);

            int nSTime = (nSHour * 60) + nSMinute;
            int nETime = (nEHour * 60) + nEMinute;

            for (int i = 0; i < 3; i++)
            {
                if (m_setOpenArr[i][0] == 0 && m_setOpenArr[i][1] == 0) continue;

                if ((nSTime >= m_setOpenArr[i][0] && nETime <= m_setOpenArr[i][1])
                    || (nSTime >= m_setOpenArr[i][0] && nSTime <= m_setOpenArr[i][1])
                    || (nETime >= m_setOpenArr[i][0] && nETime <= m_setOpenArr[i][1]))
                {
                    return false;
                }
            }

            m_setLockArr[index2][0] = nSTime;
            m_setLockArr[index2][1] = nETime;

            if (index2 == 0)
            {
                txtLockTime1.Text = value;
            }
            else if (index2 == 1)
            {
                txtLockTime2.Text = value;
            }
            else if (index2 == 2)
            {
                txtLockTime3.Text = value;
            }

            return true;
        }

        private bool tlSetOpen_onChangedValue(int index1, int index2, string value)
        {
            return CheckDupOpen(index2, value);
        }

        private bool CheckDupOpen(int index2, string value)
        {
            string[] strSE = value.Split(new char[] { '~' });
            string[] strSHM = strSE[0].Split(new char[] { ':' });
            string[] strEHM = strSE[1].Split(new char[] { ':' });
            int nSHour = Convert.ToInt32(strSHM[0]);
            int nSMinute = Convert.ToInt32(strSHM[1]);
            int nEHour = Convert.ToInt32(strEHM[0]);
            int nEMinute = Convert.ToInt32(strEHM[1]);

            int nSTime = (nSHour * 60) + nSMinute;
            int nETime = (nEHour * 60) + nEMinute;


            for (int i = 0; i < 3; i++)
            {
                if (m_setLockArr[i][0] == 0 && m_setLockArr[i][1] == 0) continue;

                if ((nSTime >= m_setLockArr[i][0] && nETime <= m_setLockArr[i][1])
                    || (nSTime >= m_setLockArr[i][0] && nSTime <= m_setLockArr[i][1])
                    || (nETime >= m_setLockArr[i][0] && nETime <= m_setLockArr[i][1]))
                {
                    return false;
                }
            }

            m_setOpenArr[index2][0] = nSTime;
            m_setOpenArr[index2][1] = nETime;


            if (index2 == 0)
            {
                txtOpenTime1.Text = value;
            }
            else if (index2 == 1)
            {
                txtOpenTime2.Text = value;
            }
            else if (index2 == 2)
            {
                txtOpenTime3.Text = value;
            }

            return true;
        }

        private void txtLockTime1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!CheckDupLock(0, txtLockTime1.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_LOCKTIME));
                    return;
                }

                string[] strSE = txtLockTime1.Text.Split(new char[] { '~' });
                string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                string strMsg;
                tlSetLock.ChangeValue(0, 0, strSHHmm[0] == "" ? 0 : Convert.ToInt32(strSHHmm[0]), strSHHmm[1] == "" ? 0 : Convert.ToInt32(strSHHmm[1]), strEHHmm[0] == "" ? 0 : Convert.ToInt32(strEHHmm[0]), strEHHmm[1] == "" ? 0 : Convert.ToInt32(strEHHmm[1]), out strMsg);
                tlSetLock.Refresh();
            }
        }

        private void txtLockTime2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!CheckDupLock(1, txtLockTime2.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_LOCKTIME));
                    return;
                }
                string[] strSE = txtLockTime2.Text.Split(new char[] { '~' });
                string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                string strMsg;
                tlSetLock.ChangeValue(0, 1, strSHHmm[0] == "" ? 0 : Convert.ToInt32(strSHHmm[0]), strSHHmm[1] == "" ? 0 : Convert.ToInt32(strSHHmm[1]), strEHHmm[0] == "" ? 0 : Convert.ToInt32(strEHHmm[0]), strEHHmm[1] == "" ? 0 : Convert.ToInt32(strEHHmm[1]), out strMsg);
                tlSetLock.Refresh();
            }
        }

        private void txtLockTime3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!CheckDupLock(2, txtLockTime3.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_LOCKTIME));
                    return;
                }
                string[] strSE = txtLockTime3.Text.Split(new char[] { '~' });
                string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                string strMsg;
                tlSetLock.ChangeValue(0, 2, strSHHmm[0] == "" ? 0 : Convert.ToInt32(strSHHmm[0]), strSHHmm[1] == "" ? 0 : Convert.ToInt32(strSHHmm[1]), strEHHmm[0] == "" ? 0 : Convert.ToInt32(strEHHmm[0]), strEHHmm[1] == "" ? 0 : Convert.ToInt32(strEHHmm[1]), out strMsg);
                tlSetLock.Refresh();
            }
        }

        private void txtOpenTime1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!CheckDupOpen(0, txtOpenTime1.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_LOCKTIME));
                    return;
                }
                string[] strSE = txtOpenTime1.Text.Split(new char[] { '~' });
                string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                string strMsg;
                tlSetOpen.ChangeValue(0, 0, strSHHmm[0] == "" ? 0 : Convert.ToInt32(strSHHmm[0]), strSHHmm[1] == "" ? 0 : Convert.ToInt32(strSHHmm[1]), strEHHmm[0] == "" ? 0 : Convert.ToInt32(strEHHmm[0]), strEHHmm[1] == "" ? 0 : Convert.ToInt32(strEHHmm[1]), out strMsg);
                tlSetOpen.Refresh();
            }
        }

        private void txtOpenTime2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!CheckDupOpen(1, txtOpenTime2.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_LOCKTIME));
                    return;
                }
                string[] strSE = txtOpenTime2.Text.Split(new char[] { '~' });
                string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                string strMsg;
                tlSetOpen.ChangeValue(0, 1, strSHHmm[0] == "" ? 0 : Convert.ToInt32(strSHHmm[0]), strSHHmm[1] == "" ? 0 : Convert.ToInt32(strSHHmm[1]), strEHHmm[0] == "" ? 0 : Convert.ToInt32(strEHHmm[0]), strEHHmm[1] == "" ? 0 : Convert.ToInt32(strEHHmm[1]), out strMsg);
                tlSetOpen.Refresh();
            }
        }

        private void txtOpenTime3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!CheckDupOpen(2, txtOpenTime3.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_LOCKTIME));
                    return;
                }
                string[] strSE = txtOpenTime3.Text.Split(new char[] { '~' });
                string[] strSHHmm = strSE[0].Split(new char[] { ':' });
                string[] strEHHmm = strSE[1].Split(new char[] { ':' });
                string strMsg;
                tlSetOpen.ChangeValue(0, 2, strSHHmm[0] == "" ? 0 : Convert.ToInt32(strSHHmm[0]), strSHHmm[1] == "" ? 0 : Convert.ToInt32(strSHHmm[1]), strEHHmm[0] == "" ? 0 : Convert.ToInt32(strEHHmm[0]), strEHHmm[1] == "" ? 0 : Convert.ToInt32(strEHHmm[1]), out strMsg);
                tlSetOpen.Refresh();
            }
        }

        private void tlSun_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlSun.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN);
        }

        private void tlMon_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlMon.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON);

        }

        private void tlTue_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlTue.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE);

        }

        private void tlWed_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlWed.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED);

        }

        private void tlThu_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlThu.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU);

        }

        private void tlFri_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlFri.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI);

        }

        private void tlSat_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlSat.GetValue());
            cbbType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT);

        }

        private void tlHol1_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlHol1.GetValue());
            cbbType.Text = string.Format("{0} 1", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));

        }

        private void tlHol2_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlHol2.GetValue());
            cbbType.Text = string.Format("{0} 2", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));

        }

        private void tlHol3_MouseClick(object sender, MouseEventArgs e)
        {
            SetTimeText(tlHol3.GetValue());
            cbbType.Text = string.Format("{0} 3", MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY));
        }

        private void SetTimeText(string[][] strArr)
        {
            tlSetLock.Clear();
            tlSetOpen.Clear();

            KeyEventArgs keyEvt = new KeyEventArgs(Keys.Enter);
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (strArr[i][j] != "00:00~00:00")
                    {
                        if (i == 0)
                        {
                            if (j == 0)
                            {
                                txtLockTime1.Text = strArr[i][j];
                                txtLockTime1_KeyUp(this, keyEvt);
                            }
                            else if (j == 1)
                            {
                                txtLockTime2.Text = strArr[i][j];
                                txtLockTime2_KeyUp(this, keyEvt);
                            }
                            else
                            {
                                txtLockTime3.Text = strArr[i][j];
                                txtLockTime3_KeyUp(this, keyEvt);
                            }
                        }
                        else
                        {
                            if (j == 0)
                            {
                                txtOpenTime1.Text = strArr[i][j];
                                txtOpenTime1_KeyUp(this, keyEvt);
                            }
                            else if (j == 1)
                            {
                                txtOpenTime2.Text = strArr[i][j];
                                txtOpenTime2_KeyUp(this, keyEvt);
                            }
                            else
                            {
                                txtOpenTime3.Text = strArr[i][j];
                                txtOpenTime3_KeyUp(this, keyEvt);
                            }
                        }
                    }
                }
            }
        }

        private void txtDoorSec_TextChanged(object sender, EventArgs e)
        {
            // 30초 Max 설정
        }





    }
}
