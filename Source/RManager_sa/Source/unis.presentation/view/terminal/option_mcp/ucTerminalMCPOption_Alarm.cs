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
    public partial class ucTerminalMCPOption_Alarm : UserControl, IBasicStyle
    {
        public List<MCP_Alarm_Config> AlarmList { get; set; }
        public bool m_isMcp040Control = false;

        public ucTerminalMCPOption_Alarm()
        {
            InitializeComponent();

            AlarmList = new List<MCP_Alarm_Config>();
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
            lblAutoArm.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTOARM_PARTITIOIN);
            lblAutoDisArm.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTODISARM_PARTITIOIN);
            lblOutput.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_OUTPUT);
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
        }

        public void InitFont(Font font)
        {
            throw new NotImplementedException();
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
            foreach (MCP_Alarm_Config item in AlarmList)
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
            MCP_Alarm_Config pAlarm = new MCP_Alarm_Config();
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

            MCP040_Bit_Flag aap = new MCP040_Bit_Flag();
            aap.b0 = chkAutoArm1.Checked ? (byte)1 : (byte)0;
            aap.b1 = chkAutoArm2.Checked ? (byte)1 : (byte)0;
            aap.b2 = chkAutoArm3.Checked ? (byte)1 : (byte)0;
            aap.b3 = chkAutoArm4.Checked ? (byte)1 : (byte)0;
            pAlarm.SetBitFlag(0, aap);

            MCP040_Bit_Flag adp = new MCP040_Bit_Flag();
            adp.b0 = chkAutoDisArm1.Checked ? (byte)1 : (byte)0;
            adp.b1 = chkAutoDisArm2.Checked ? (byte)1 : (byte)0;
            adp.b2 = chkAutoDisArm3.Checked ? (byte)1 : (byte)0;
            adp.b3 = chkAutoDisArm4.Checked ? (byte)1 : (byte)0;
            pAlarm.SetBitFlag(1, adp);

            MCP040_Bit_Flag opt = new MCP040_Bit_Flag();
            opt.b0 = chkOutput1.Checked ? (byte)1 : (byte)0;
            opt.b1 = chkOutput2.Checked ? (byte)1 : (byte)0;
            opt.b2 = chkOutput3.Checked ? (byte)1 : (byte)0;
            opt.b3 = chkOutput4.Checked ? (byte)1 : (byte)0;
            opt.b4 = chkOutput5.Checked ? (byte)1 : (byte)0;
            opt.b5 = chkOutput6.Checked ? (byte)1 : (byte)0;
            opt.b6 = chkOutput7.Checked ? (byte)1 : (byte)0;
            opt.b7 = chkOutput8.Checked ? (byte)1 : (byte)0;
            pAlarm.SetBitFlag(2, opt);

            AlarmList.Add(pAlarm);

            //리스트에 추가

            string strTime, strDelayTime;
            strTime = string.Format("{0}:{1}", nudHour.Value.ToString().PadLeft(2, '0'), nudMinute.Value.ToString().PadLeft(2, '0'));
            strDelayTime = string.Format("{0}", nudSecond.Value.ToString().PadLeft(2, '0'));
            ListViewItem lvi = new ListViewItem(strTime);
            lvi.SubItems.Add(strDelayTime);
            lvi.SubItems.Add(txtContents.Text);
            lsvAlarm.Items.Add(lvi);
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            bool isExists = false;
            MCP_Alarm_Config ac = new MCP_Alarm_Config();

            foreach (MCP_Alarm_Config pAlarm in AlarmList)
            {
                if (pAlarm.Hour == (byte)nudHour.Value && pAlarm.Min == (byte)nudMinute.Value)
                {
                    ac = pAlarm;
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

            MCP040_Bit_Flag aap = new MCP040_Bit_Flag();
            aap.b0 = chkAutoArm1.Checked ? (byte)1 : (byte)0;
            aap.b1 = chkAutoArm2.Checked ? (byte)1 : (byte)0;
            aap.b2 = chkAutoArm3.Checked ? (byte)1 : (byte)0;
            aap.b3 = chkAutoArm4.Checked ? (byte)1 : (byte)0;
            ac.SetBitFlag(0, aap);

            MCP040_Bit_Flag adp = new MCP040_Bit_Flag();
            adp.b0 = chkAutoDisArm1.Checked ? (byte)1 : (byte)0;
            adp.b1 = chkAutoDisArm2.Checked ? (byte)1 : (byte)0;
            adp.b2 = chkAutoDisArm3.Checked ? (byte)1 : (byte)0;
            adp.b3 = chkAutoDisArm4.Checked ? (byte)1 : (byte)0;
            ac.SetBitFlag(1, adp);

            MCP040_Bit_Flag opt = new MCP040_Bit_Flag();
            opt.b0 = chkOutput1.Checked ? (byte)1 : (byte)0;
            opt.b1 = chkOutput2.Checked ? (byte)1 : (byte)0;
            opt.b2 = chkOutput3.Checked ? (byte)1 : (byte)0;
            opt.b3 = chkOutput4.Checked ? (byte)1 : (byte)0;
            opt.b4 = chkOutput5.Checked ? (byte)1 : (byte)0;
            opt.b5 = chkOutput6.Checked ? (byte)1 : (byte)0;
            opt.b6 = chkOutput7.Checked ? (byte)1 : (byte)0;
            opt.b7 = chkOutput8.Checked ? (byte)1 : (byte)0;
            ac.SetBitFlag(2, opt);

            string strTime, strDelayTime;
            strTime = string.Format("{0:00}:{1:00}", nudHour.Value, nudMinute.Value);
            strDelayTime = string.Format("{0:00}", nudSecond.Value);
            int nIdx = FindItemIndexFromList(strTime);
            lsvAlarm.Items[nIdx].SubItems[1].Text = strDelayTime;
            lsvAlarm.Items[nIdx].SubItems[2].Text = txtContents.Text;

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
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Open Binary File";
            ofd.Filter = "Schedult File(*.sch)|*.sch";
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                //byte[] buffer = fileMgr.ReadByteArray(string.Format("{0}\\Alarm.dat", Global.StartupPath));
                byte[] buffer = fileMgr.ReadByteArray(ofd.FileName, System.IO.FileAccess.Read);
                if (buffer == null) return;

                MCP_Alarm_Config ac = new MCP_Alarm_Config();
                int nSize = Marshal.SizeOf(ac);
                int nCount = buffer.Length / (nSize + 50);
                byte[] bTempArr = new byte[nSize];
                byte[] btContentArr = new byte[50];

                lsvAlarm.Items.Clear();
                AlarmList.Clear();

                for (int i = 0; i < nCount; i++)
                {
                    ac = new MCP_Alarm_Config();
                    Common.memcpy(bTempArr, 0, buffer, (i * nSize) + (i * 50), nSize);
                    ac = (MCP_Alarm_Config)DataManager.ByteToStruct(bTempArr, ac);
                    AlarmList.Add(ac);

                    string strTime, strDelayTime;
                    strTime = string.Format("{0:d2}:{1:d2}", ac.Hour, ac.Min);
                    strDelayTime = string.Format("{0:d2}", ac.Duration);

                    Array.Clear(btContentArr, 0, btContentArr.Length);
                    Common.memcpy(btContentArr, 0, buffer, (i * nSize) + (i * 50) + nSize, 50);
                    string strContent = Common.GetString(btContentArr, 0, 50);

                    ListViewItem lvi = new ListViewItem(strTime);
                    lvi.SubItems.Add(strDelayTime);
                    lvi.SubItems.Add(strContent);
                    lsvAlarm.Items.Add(lvi);

                }
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Schedult File(*.sch)|*.sch";
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                MCP_Alarm_Config ac = new MCP_Alarm_Config();
                int nSize = Marshal.SizeOf(ac);

                byte[] saveByteArr = new byte[(AlarmList.Count * nSize) + (AlarmList.Count * 50)];

                for (int i = 0; i < AlarmList.Count; i++)
                {
                    ac = AlarmList[i];
                    byte[] bArr = DataManager.StructToByte(ac);
                    Common.memcpy(saveByteArr, (i * nSize) + (i * 50), bArr, 0, bArr.Length);

                    string strTime = string.Format("{0:d2}:{1:d2}", ac.Hour, ac.Min);
                    int nIdx = FindItemIndexFromList(strTime);
                    byte[] btContentArr = Common.GetBytes(lsvAlarm.Items[nIdx].SubItems[2].Text);
                    Common.memcpy(saveByteArr, (i * nSize) + (i * 50) + nSize, btContentArr, 0, btContentArr.Length);
                }

                FileManager fileMgr = new FileManager();
                //fileMgr.WriteByteArray(string.Format("{0}\\Alarm.dat", Global.StartupPath), saveByteArr);
                fileMgr.WriteByteArray(sfd.FileName, saveByteArr);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lsvAlarm_MouseClick(object sender, MouseEventArgs e)
        {
            //if (lsvAlarm.SelectedIndices.Count < 0) return;
            //string strSelTime = lsvAlarm.SelectedItems[0].SubItems[0].Text;

            //bool isExists = false;
            //Alarm_Config ac = new Alarm_Config();

            //for (int i = AlarmList.Count - 1; i >= 0; i--)
            //{
            //    string strTime = string.Format("{0:d2}:{1:d2}", AlarmList[i].Hour, AlarmList[i].Min);

            //    if (strSelTime == strTime)
            //    {
            //        isExists = true;
            //        ac = AlarmList[i];
            //        break;
            //    }
            //}

            //if (!isExists) return;

            //nudSecond.Value = ac.Duration;
            //nudHour.Value = ac.Hour;
            //nudMinute.Value = ac.Min;
            //WeekDay_Flag wf = ac.GetWeekDayFlag();
            //chkSun.Checked = wf.Sunday == 0 ? false : true;
            //chkMon.Checked = wf.Monday == 0 ? false : true;
            //chkTue.Checked = wf.Tuesday == 0 ? false : true;
            //chkWed.Checked = wf.Wednesday == 0 ? false : true;
            //chkThu.Checked = wf.Thursday == 0 ? false : true;
            //chkFri.Checked = wf.Friday == 0 ? false : true;
            //chkSat.Checked = wf.Saturday == 0 ? false : true;
            //chkHol.Checked = wf.OffHoliday == 0 ? false : true;

        }

        private void lsvAlarm_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvAlarm.SelectedIndices.Count < 0) return;
            string strSelTime = lsvAlarm.SelectedItems[0].SubItems[0].Text;

            bool isExists = false;
            MCP_Alarm_Config ac = new MCP_Alarm_Config();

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

            MCP040_Bit_Flag aaf = ac.GetBitFlag(0);
            MCP040_Bit_Flag adf = ac.GetBitFlag(1);
            MCP040_Bit_Flag output = ac.GetBitFlag(2);

            chkAutoArm1.Checked = aaf.b0 == 0 ? false : true;
            chkAutoArm2.Checked = aaf.b1 == 0 ? false : true;
            chkAutoArm3.Checked = aaf.b2 == 0 ? false : true;
            chkAutoArm4.Checked = aaf.b3 == 0 ? false : true;

            chkAutoDisArm1.Checked = adf.b0 == 0 ? false : true;
            chkAutoDisArm2.Checked = adf.b1 == 0 ? false : true;
            chkAutoDisArm3.Checked = adf.b2 == 0 ? false : true;
            chkAutoDisArm4.Checked = adf.b3 == 0 ? false : true;

            chkOutput1.Checked = output.b0 == 0 ? false : true;
            chkOutput2.Checked = output.b1 == 0 ? false : true;
            chkOutput3.Checked = output.b2 == 0 ? false : true;
            chkOutput4.Checked = output.b3 == 0 ? false : true;
            chkOutput5.Checked = output.b4 == 0 ? false : true;
            chkOutput6.Checked = output.b5 == 0 ? false : true;
            chkOutput7.Checked = output.b6 == 0 ? false : true;
            chkOutput8.Checked = output.b7 == 0 ? false : true;

            txtContents.Text = lsvAlarm.SelectedItems[0].SubItems[2].Text;
        }


    }
}
