using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using System.Runtime.InteropServices;
using unis.common.converter;
using unis.common.file_IO;

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_Alarm : UserControl, IBasicStyle
    {
        public List<Alarm_Config> AlarmList { get; set; }
        public bool m_isMcp040Control = false;

        public ucTerminalOption_Alarm()
        {
            InitializeComponent();

            AlarmList = new List<Alarm_Config>();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbInput.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_INPUT);

            col_alTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALARMTIME);
            col_duTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_DURATION);
            col_content.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CONTENT);

            if (m_isMcp040Control)
                lblSetTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_ONTIME);
            else
                lblSetTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALARMTIME);
            lblHour.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOUR);
            lblMin.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MINUTE);
            lblSetting.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);

            chkSun.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0);
            chkMon.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK1);
            chkTue.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK2);
            chkWed.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK3);
            chkThu.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK4);
            chkFri.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK5);
            chkSat.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK6);
            chkHol.Text = MultiLanguage.GetText(MultiLanUnique.TDC_OFFHOLIDAY);

            lblDuration.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_DURATION);
            lblSecond.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SECOND);
            lblContents.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CONTENT);

            btnImport.Text = MultiLanguage.GetText(MultiLanUnique.TDM_GET);
            btnSaveFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);

            string str;
            cbbSetting.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_EVERYDAY));

            str = string.Format("{0}~{1}", MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON), MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI));
            cbbSetting.Items.Add(str);

            str = string.Format("{0}~{1}", MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON), MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT));
            cbbSetting.Items.Add(str);

            str = string.Format("{0}~{1}", MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT), MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN));
            cbbSetting.Items.Add(str);

            cbbSetting.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RELEASE));
            cbbSetting.SelectedIndex = 0;
            cbbSetting_SelectedIndexChanged(null, null);
        }

        public void InitFont(Font font)
        {
            btnAdd.Font = font;
            btnModify.Font = font;
            btnDelete.Font = font;
            btnImport.Font = font;
            btnSaveFile.Font = font;
            cbbSetting.Font = font;
        }

        public void InitData()
        {
            RefreshList();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void RefreshList()
        {
            lsvAlarm.Items.Clear();
            string strTime, strDelayTime;

            if (AlarmList == null) return;
            foreach (Alarm_Config item in AlarmList)
            {
                strTime = string.Format("{0:d2}:{1:d2}", item.Hour, item.Min);
                strDelayTime = string.Format("{0:d2}", item.Duration);
                ListViewItem lvi = new ListViewItem(strTime);
                lvi.SubItems.Add(strDelayTime);
                lvi.SubItems.Add("");
                lsvAlarm.Items.Add(lvi);
            }
        }

        private void cbbSetting_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cbbSetting.SelectedIndex;
            switch (idx)
            {
                case 0:
                    chkSun.Checked = true;
                    chkMon.Checked = true;
                    chkTue.Checked = true;
                    chkWed.Checked = true;
                    chkThu.Checked = true;
                    chkFri.Checked = true;
                    chkSat.Checked = true;
                    break;
                case 1:
                    chkSun.Checked = false;
                    chkMon.Checked = true;
                    chkTue.Checked = true;
                    chkWed.Checked = true;
                    chkThu.Checked = true;
                    chkFri.Checked = true;
                    chkSat.Checked = false;
                    break;
                case 2:
                    chkSun.Checked = false;
                    chkMon.Checked = true;
                    chkTue.Checked = true;
                    chkWed.Checked = true;
                    chkThu.Checked = true;
                    chkFri.Checked = true;
                    chkSat.Checked = true;
                    break;
                case 3:
                    chkSun.Checked = true;
                    chkMon.Checked = false;
                    chkTue.Checked = false;
                    chkWed.Checked = false;
                    chkThu.Checked = false;
                    chkFri.Checked = false;
                    chkSat.Checked = true;
                    break;
                case 4:
                    chkSun.Checked = false;
                    chkMon.Checked = false;
                    chkTue.Checked = false;
                    chkWed.Checked = false;
                    chkThu.Checked = false;
                    chkFri.Checked = false;
                    chkSat.Checked = false;
                    chkHol.Checked = false;
                    break;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string str = string.Format("{0:00}:{1:00}", nudHour.Value, nudMinute.Value);

            if (GetItemIndex(str) >= 0)
            {                
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_TIME));
                return;
            }
            if(nudHour.Value > 23 ||  nudMinute.Value > 59)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                return;
            }

            Alarm_Config pAlarm = new Alarm_Config();
            pAlarm.Duration = (byte)nudSecond.Value;
            pAlarm.Hour = (byte)nudHour.Value;
            pAlarm.Min = (byte)nudMinute.Value;

            WeekDay_Flag wf = new WeekDay_Flag();
            wf.Sunday = chkSun.Checked ? (byte)1 : (byte)0;
            wf.Monday = chkMon.Checked ? (byte)1 : (byte)0;
            wf.Tuesday = chkTue.Checked ? (byte)1 : (byte)0;
            wf.Wednesday = chkWed.Checked ? (byte)1 : (byte)0;
            wf.Thursday = chkThu.Checked ? (byte)1 : (byte)0;
            wf.Friday = chkFri.Checked ? (byte)1 : (byte)0;
            wf.Saturday = chkSat.Checked ? (byte)1 : (byte)0;
            wf.OffHoliday = chkHol.Checked ? (byte)1 : (byte)0;
            pAlarm.SetWeekDayFlag(wf);

            AlarmList.Add(pAlarm);

            //리스트에 추가

            string strTime, strDelayTime;
            strTime = string.Format("{0}:{1}", nudHour.Value.ToString().PadLeft(2, '0'), nudMinute.Value.ToString().PadLeft(2, '0'));
            strDelayTime = string.Format("{0}", nudSecond.Value.ToString().PadLeft(2, '0'));
            ListViewItem lvi = new ListViewItem(strTime);
            lvi.SubItems.Add(strDelayTime);
            lvi.SubItems.Add(txtContents.Text);
            lsvAlarm.Items.Add(lvi);

            InitValue();
        }
        
        private void btnModify_Click(object sender, EventArgs e)
        {
            if (lsvAlarm.SelectedItems.Count < 0)
            {
                return;
            }

            if (nudHour.Value > 23 || nudMinute.Value > 59)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                return;
            }

            bool isExists = false;
            Alarm_Config ac = new Alarm_Config();

            string strSelTime = lsvAlarm.SelectedItems[0].SubItems[0].Text;
            string[] strSelTimeArr = strSelTime.Split(':');

            for (int i = 0; i < AlarmList.Count; i++)
            {
                //if (AlarmList[i].Hour == (byte)nudHour.Value && AlarmList[i].Min == (byte)nudMinute.Value)
                if (AlarmList[i].Hour == Convert.ToByte(strSelTimeArr[0]) && AlarmList[i].Min == Convert.ToByte(strSelTimeArr[1]))
                {
                    ac = AlarmList[i];
                    AlarmList.RemoveAt(i);
                    isExists = true;
                    break;
                }
            }
                        
            if (!isExists) return;

            //데이터 변경
            ac.Duration = (byte)nudSecond.Value;
            ac.Hour = (byte)nudHour.Value;
            ac.Min = (byte)nudMinute.Value;
            WeekDay_Flag wf = new WeekDay_Flag();
            wf.Sunday = chkSun.Checked ? (byte)1 : (byte)0;
            wf.Monday = chkMon.Checked ? (byte)1 : (byte)0;
            wf.Tuesday = chkTue.Checked ? (byte)1 : (byte)0;
            wf.Wednesday = chkWed.Checked ? (byte)1 : (byte)0;
            wf.Thursday = chkThu.Checked ? (byte)1 : (byte)0;
            wf.Friday = chkFri.Checked ? (byte)1 : (byte)0;
            wf.Saturday = chkSat.Checked ? (byte)1 : (byte)0;
            wf.OffHoliday = chkHol.Checked ? (byte)1 : (byte)0;
            ac.SetWeekDayFlag(wf);
            AlarmList.Add(ac);

            string strTime, strDelayTime;
            strTime = string.Format("{0:00}:{1:00}", nudHour.Value, nudMinute.Value);
            strDelayTime = string.Format("{0:00}", nudSecond.Value);
            //int nIdx = FindItemIndexFromList(strTime);
            lsvAlarm.SelectedItems[0].SubItems[0].Text = strTime;
            lsvAlarm.SelectedItems[0].SubItems[1].Text = strDelayTime;
            lsvAlarm.SelectedItems[0].SubItems[2].Text = txtContents.Text;

            InitValue();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            bool isExists = false;
            //Alarm_Config ac;

            for (int i = AlarmList.Count - 1; i >= 0; i--)
            {
                if (AlarmList[i].Hour == (byte)nudHour.Value && AlarmList[i].Min == (byte)nudMinute.Value)
                {
                    AlarmList.RemoveAt(i);
                    isExists = true;
                    break;
                }
            }

            if (!isExists) return;

            string strTime;
            strTime = string.Format("{0:00}:{1:00}", nudHour.Value, nudMinute.Value);
            int nIdx = FindItemIndexFromList(strTime);
            lsvAlarm.Items.RemoveAt(nIdx);

            InitValue();
        }

        private void InitValue()
        {
            nudHour.Value = 0;
            nudMinute.Value = 0;
            nudSecond.Value = 0;
            txtContents.Text = "";
            cbbSetting.SelectedIndex = 0;
            cbbSetting_SelectedIndexChanged(null, null);
        }

        private int FindItemIndexFromList(string str)
        {
            for (int i = 0; i < lsvAlarm.Items.Count; i++)
            {
                if (lsvAlarm.Items[i].SubItems[0].Text == str)
                    return i;
            }

            return -1;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            FileManager fileMgr = new FileManager();
            byte[] buffer = fileMgr.ReadByteArray(string.Format("{0}\\Alarm.dat", Global.StartupPath), System.IO.FileAccess.Read);
            if (buffer == null) return;

            
            int nSize = Marshal.SizeOf(new Alarm_Config()) + 50;
            byte[] bTempArr = new byte[nSize - 50];
            byte[] bTempArr1 = new byte[50];

            lsvAlarm.Items.Clear();
            AlarmList.Clear();

            for (int i = 0; i < buffer.Length / nSize; i++)
            {
                Common.memcpy(bTempArr, 0, buffer, i * nSize, nSize - 50);
                Alarm_Config ac = new Alarm_Config();
                ac = (Alarm_Config)DataManager.ByteToStruct(bTempArr, ac);
                AlarmList.Add(ac);
                Common.memcpy(bTempArr1, 0, buffer, i * nSize + 8, 50);
                string strCotents = Common.GetString(bTempArr1);

                string strTime, strDelayTime;
                strTime = string.Format("{0:d2}:{1:d2}", ac.Hour, ac.Min);
                strDelayTime = string.Format("{0:d2}", ac.Duration);
                ListViewItem lvi = new ListViewItem(strTime);
                lvi.SubItems.Add(strDelayTime);
                lvi.SubItems.Add(strCotents);
                lsvAlarm.Items.Add(lvi);

            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            Alarm_Config ac = new Alarm_Config();
            int nSize = Marshal.SizeOf(ac) + 50;

            byte[] saveByteArr = new byte[AlarmList.Count * nSize];

            for (int i = 0; i < AlarmList.Count; i++)
            {
                ac = AlarmList[i];
                byte[] bArr = DataManager.StructToByte(ac);
                Common.memcpy(saveByteArr, i * nSize, bArr, 0, bArr.Length);
                string strTmp = string.Format("{0:d2}:{1:d2}", ac.Hour, ac.Min);
                int idx = GetItemIndex(strTmp);
                byte[] arrTmp = Common.GetBytes(lsvAlarm.Items[idx].SubItems[2].Text);
                Common.memcpy(saveByteArr, (i * nSize) + 8, arrTmp, 0, arrTmp.Length);
            }

            FileManager fileMgr = new FileManager();
            fileMgr.WriteByteArray(string.Format("{0}\\Alarm.dat", Global.StartupPath), saveByteArr);

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lsvAlarm_MouseClick(object sender, MouseEventArgs e)
        {
            if (lsvAlarm.SelectedIndices.Count < 0) return;
            string strSelTime = lsvAlarm.SelectedItems[0].SubItems[0].Text;

            bool isExists = false;
            Alarm_Config ac = new Alarm_Config();

            for (int i = AlarmList.Count - 1; i >= 0; i--)
            {
                string strTime = string.Format("{0:d2}:{1:d2}", AlarmList[i].Hour, AlarmList[i].Min);

                if (strSelTime == strTime)
                {
                    isExists = true;
                    ac = AlarmList[i];
                    break;
                }
            }

            if (!isExists) return;

            nudSecond.Value = ac.Duration;
            nudHour.Value = ac.Hour;
            nudMinute.Value = ac.Min;
            WeekDay_Flag wf = ac.GetWeekDayFlag();
            chkSun.Checked = wf.Sunday == 0 ? false : true;
            chkMon.Checked = wf.Monday == 0 ? false : true;
            chkTue.Checked = wf.Tuesday == 0 ? false : true;
            chkWed.Checked = wf.Wednesday == 0 ? false : true;
            chkThu.Checked = wf.Thursday == 0 ? false : true;
            chkFri.Checked = wf.Friday == 0 ? false : true;
            chkSat.Checked = wf.Saturday == 0 ? false : true;
            chkHol.Checked = wf.OffHoliday == 0 ? false : true;

        }

        private int GetItemIndex(string str)
        {
            for (int i = 0; i < lsvAlarm.Items.Count; i++)
            {
                if (lsvAlarm.Items[i].SubItems[0].Text == str)
                    return i;
            }

            return -1;
        }
    }
}
