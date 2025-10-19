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
using unis.socket;
using unis.socket.client;
using Microsoft.Win32;
using System.Collections;
using unis.common.file_IO;
using System.IO;
using System.Runtime.InteropServices;
using unis.common.converter;
using System.Text.RegularExpressions;
using System.Collections.Specialized;

namespace unis.presentation.view.menu.tool
{
    public partial class AccessGroupShiftFm : BasicStyle3Fm
    {
        private LogManager udb_log = new common.LogManager(LogType.Database);

        SocketFunction m_socFunc = new SocketFunction();

        int m_nSpinCount = 0;

        bool m_bModify = false;


        string m_strAccessGroup;
        byte[] d_accessgroup = new byte[SIZE.CODE4 + 1];
        byte[] l_accessgroup = new byte[4];

        byte[] d_basicdate = new byte[SIZE.DATEONLY + 1];
        byte[] l_basicdate = new byte[4];

        byte[] d_spinday = new byte[4];
        byte[] l_spinday = new byte[4];

        byte[] d_shiftcode = new byte[256];
        byte[] l_shiftcode = new byte[4];


        public AccessGroupShiftFm()
        {
            InitializeComponent();

            RefreshControl();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //Text
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GROUP_SHIFT_SETTINGS);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCGROUPHSHIFT);

            lbSetAccessGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ACCESS_GROUP);
            lbStartDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_STARTDATE);
            lbRepeat.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SPIN_COUNT);

            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnSendToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SENDTOTERMINAL);

            col_accGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            col_startDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_STARTDATE);
            col_spinCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SPIN_COUNT);
            col_shiftCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ACCESS_SHIFT_CODE);

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_dayWeek.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK);
            col_accShift.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ACCESS_SHIFT_CODE);
            col_dirInput.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DIRECT_INPUT);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void RefreshControl()
        {

            this.lsvSchedule.AddSubItem = true;
            StringCollection grades = new StringCollection();
            //grades.AddRange(new string[] { "A", "B", "C", "D", "E" });
            foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
            {
                grades.Add(Common.GetCodeNameString(cn));
            }

            // Set the combobox
            lsvSchedule.AddComboBoxCell(-1, 2, grades);
            lsvSchedule.AddEditableCell(-1, 3);


            dtStartDate.CustomFormat = "yyyy-MM-dd";



            //출입그룹
            foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
            {
                this.cbAccessGroup.Items.Add(Common.GetCodeNameString(cn));
            }
            this.cbAccessGroup.SelectedIndex = 0;

            //주기
            string str = "";
            for (int i = 1; i <= 30; i++)
            {
                str = string.Format("{0} {1}", i, MultiLanguage.GetText(MultiLanUnique.TDC_DATE));
                cbRepeat.Items.Add(str);
            }

            LoadAccessShiftSchedule();
        }

        private bool LoadAccessShiftSchedule()
        {
            bool bResult = true;

            string strAccessGroup;
            string strDate = "";
            string strSpinDays = "";
            string strShiftCode = "";
            string str = "";

            int idx = 0;
            int nSpinDay = 0;
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("tAccessShiftSchedule", 4, "",
                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
                "C_BasicDate", UDBClient.DefColType.COL_CHAR, d_basicdate, d_basicdate.Length, l_basicdate,
                "L_SpinDays", UDBClient.DefColType.COL_LONG, d_spinday, d_spinday.Length, l_spinday,
                "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, d_shiftcode, d_shiftcode.Length, l_shiftcode);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strAccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                        ListViewItem lvi = new ListViewItem(strAccessGroup);
                        //AccessGroup


                        //Date
                        strDate = Common.GetString(d_basicdate);
                        strDate = string.Format("{0:s4}-{1:s2}-{2:s2}", strDate.Substring(0, 4), strDate.Substring(4, 2), strDate.Substring(6, 2));
                        lvi.SubItems.Add(strDate);

                        //Spin Days
                        nSpinDay = Convert.ToInt32(BitConverter.ToInt32(d_spinday, 0));
                        strSpinDays = string.Format("{0} {1}", nSpinDay, MultiLanguage.GetText(MultiLanUnique.TDC_DATE));
                        lvi.SubItems.Add(strSpinDays);

                        strShiftCode = Common.GetString(d_shiftcode);
                        str = "";
                        for (idx = 0; idx < nSpinDay; idx++)
                        {
                            str += string.Format("{0},", strShiftCode.Substring(idx * 4, 4));
                        }
                        lvi.SubItems.Add(str);

                        lsvAccessGroupShift.Items.Add(lvi);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    bResult = false;
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
            cbRepeat.SelectedIndex = 6;
            m_nSpinCount = 6; //7일 기본으로 설정

            cbRepeat_SelectedIndexChanged(this, new EventArgs());
            return bResult;
        }

        private void cbRepeat_SelectedIndexChanged(object sender, EventArgs e)
        {
            lsvSchedule.Items.Clear();

            string str = "";
            DateTime tDay = dtStartDate.Value;

            int nSel = cbRepeat.SelectedIndex;
            m_nSpinCount = nSel;

            string strShiftCode;
            //int shiftLen = Common.GetString(d_shiftcode).Length;
            string strModAccCode = "";
            if (lsvAccessGroupShift.SelectedItems.Count > 0)
                strModAccCode = lsvAccessGroupShift.SelectedItems[0].SubItems[3].Text;

            for (int i = 0; i < m_nSpinCount + 1; i++)
            {
                str = string.Format("{0:d4}-{1:d2}-{2:d2}", tDay.Year, tDay.Month, tDay.Day);

                ListViewItem lvi = new ListViewItem(str);

                str = SystemConfig.yoil[(int)tDay.DayOfWeek];
                lvi.SubItems.Add(str);

                if ((i * 4 + i) < strModAccCode.Length)
                {
                    strShiftCode = strModAccCode.Substring(i * 4 + i, 4);
                    str = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(strShiftCode));
                }
                else
                {
                    str = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                }

                lvi.SubItems.Add(str);

                lvi.SubItems.Add("");   //입력


                tDay = tDay.AddDays(1);

                lsvSchedule.Items.Add(lvi);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string strCode = cbAccessGroup.Text.Substring(0, SIZE.CODE4);
            if (strCode.Equals(Global.NONE_DEFINED) == true)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_ACCESS_GROUP));
                cbAccessGroup.Focus();
                return;
            }

            if (lsvAccessGroupShift.FindItemWithText(strCode) != null)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_SHIFT_SCHEDULE));
                cbAccessGroup.Focus();
                return;
            }

            if (!GetAccessShiftScheduleData()) return;

            string str = "";
            ListViewItem lvi = new ListViewItem(strCode);
            str = string.Format("{0:d4}-{1:d2}-{2:d2}", dtStartDate.Value.Year, dtStartDate.Value.Month, dtStartDate.Value.Day);
            lvi.SubItems.Add(str);

            str = string.Format("{0} {1}", m_nSpinCount + 1, MultiLanguage.GetText(MultiLanUnique.TDC_DATE));
            lvi.SubItems.Add(str);

            lvi.SubItems.Add(m_strAccessGroup);
            lsvAccessGroupShift.Items.Add(lvi);

            m_bModify = true;
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            string strCode = cbAccessGroup.Text.Substring(0, SIZE.CODE4);
            if (strCode.Equals(Global.NONE_DEFINED) == true)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_ACCESS_GROUP));
                cbAccessGroup.Focus();
                return;
            }


            int nIdx = -1;
            for (int i = 0; i < lsvAccessGroupShift.Items.Count; i++)
            {
                if (lsvAccessGroupShift.Items[i].SubItems[0].Text.Equals(strCode) == true)
                {
                    nIdx = i;
                    break;
                }
            }

            if (nIdx < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_SHIFT_SCHEDULE));
                cbAccessGroup.Focus();
                return;
            }

            if (!GetAccessShiftScheduleData()) return;


            string str = "";
            lsvAccessGroupShift.Items[nIdx].SubItems[0].Text = strCode;

            str = string.Format("{0:d4}-{1:d2}-{2:d2}", dtStartDate.Value.Year, dtStartDate.Value.Month, dtStartDate.Value.Day);
            lsvAccessGroupShift.Items[nIdx].SubItems[1].Text = str;

            str = string.Format("{0} {1}", m_nSpinCount + 1, MultiLanguage.GetText(MultiLanUnique.TDC_DATE));
            lsvAccessGroupShift.Items[nIdx].SubItems[2].Text = str;

            //str = Common.GetString(d_shiftcode);
            lsvAccessGroupShift.Items[nIdx].SubItems[3].Text = m_strAccessGroup;

            m_bModify = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string strCode = cbAccessGroup.Text.Substring(0, SIZE.CODE4);
            if (strCode.Equals(Global.NONE_DEFINED) == true)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_ACCESS_GROUP));
                cbAccessGroup.Focus();
                return;
            }


            int nIdx = -1;
            for (int i = 0; i < lsvAccessGroupShift.Items.Count; i++)
            {
                if (lsvAccessGroupShift.Items[i].SubItems[0].Text.Equals(strCode) == true)
                {
                    nIdx = i;
                    break;
                }
            }

            if (nIdx < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_SHIFT_SCHEDULE));
                cbAccessGroup.Focus();
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            lsvAccessGroupShift.Items[nIdx].Remove();

            m_bModify = true;
        }

        private bool GetAccessShiftScheduleData()
        {
            int nCount = lsvSchedule.Items.Count;

            string str = "";
            string strDayShiftCode = "";
            int nItem = 0;
            //string strShiftCode = "";
            for (nItem = 0; nItem < nCount; nItem++)
            {
                str = lsvSchedule.Items[nItem].SubItems[3].Text;
                if (str.Length > 0) // 직접 입력 있음
                {
                    if (!Common.IsRightCode(str, SIZE.CODE4))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESS_GROUP));
                        lsvSchedule.Items[nItem].Selected = true;
                        return false;
                    }

                    //직접입력 리스트에 적용
                    strDayShiftCode = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(str));
                    if (strDayShiftCode == "")
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESS_GROUP));
                        lsvSchedule.Items[nItem].Selected = true;
                        return false;
                    }

                    lsvSchedule.Items[nItem].SubItems[2].Text = strDayShiftCode;
                    lsvSchedule.Items[nItem].SubItems[3].Text = "";
                }
            }

            //리스트의 코드 생성
            m_strAccessGroup = "";
            for (nItem = 0; nItem < nCount; nItem++)
            {
                str = lsvSchedule.Items[nItem].SubItems[2].Text;
                if (str.Length < SIZE.CODE4 || (str.Substring(0, SIZE.CODE4) == Global.NONE_DEFINED))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESS_GROUP));
                    lsvSchedule.Items[nItem].Selected = true;
                    lsvSchedule.Focus();
                    return false;
                }
                m_strAccessGroup += str.Substring(0, SIZE.CODE4);
                m_strAccessGroup += ",";
                //Common.memcpy(d_shiftcode, 0, System.Text.Encoding.Default.GetBytes(strShiftCode), 0, strShiftCode.Length);
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveAccessShiftSchedule())
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool SaveAccessShiftSchedule()
        {
            bool bResult = true;

            //기존 DB 내용 삭제
            byte retVal = SocketManager.UDBClient.dbRecordDelete("tAccessShiftSchedule", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                udb_log.Error("[D:tAccessShiftSchedule] Fail to Save Access Shift Schedule.!!!");
                return false;
            }

            //전체 내용 DB 저장
            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            string str = "";

            string strAccessGroup = "";
            string strBasicDate = "";
            string strShiftCode = "";
            int nIdx;
            int nSpinDays;
            string strTemp = "";

            int nCount = lsvAccessGroupShift.Items.Count;
            for (int nItem = 0; nItem < nCount; nItem++)
            {
                strAccessGroup = lsvAccessGroupShift.Items[nItem].SubItems[0].Text;
                strTemp = lsvAccessGroupShift.Items[nItem].SubItems[1].Text;
                strBasicDate = string.Format("{0}{1}{2}", strTemp.Substring(0, 4), strTemp.Substring(5, 2), strTemp.Substring(8, 2));
                strTemp = lsvAccessGroupShift.Items[nItem].SubItems[2].Text.Replace(MultiLanguage.GetText(MultiLanUnique.TDC_DATE), ""); //Regex.Replace(lsvAccessGroupShift.Items[nItem].SubItems[2].Text, @"\D", "");
                nSpinDays = int.Parse(strTemp);
                str = lsvAccessGroupShift.Items[nItem].SubItems[3].Text;

                strTemp = "";
                for (nIdx = 0; nIdx < nSpinDays; nIdx++)
                {
                    strTemp += str.Substring(nIdx * 5, 4);
                }
                strShiftCode = strTemp;

                retVal = SocketManager.UDBClient.dbRecordWrite("tAccessShiftSchedule", 4,
                            "C_AccessGroup", UDBClient.DefColType.COL_CHAR, strAccessGroup, Common.GetLength(strAccessGroup),
                            "C_BasicDate", UDBClient.DefColType.COL_CHAR, strBasicDate, Common.GetLength(strBasicDate),
                            "L_SpinDays", UDBClient.DefColType.COL_LONG, nSpinDays, 4,
                            "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, strShiftCode, Common.GetLength(strShiftCode));
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bResult = false;
                    break;
                }
            }

            if (bResult == true)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_ACCESSGROUP_SHIFT, LOG.PROC_MODIFY, "");

                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS_GROUP_SHIFT, JOB.PROC_MODIFY, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }
            return bResult;
        }

        private void btnSendToTerminal_Click(object sender, EventArgs e)
        {
            if (m_bModify)
            {
                if (!SaveAccessShiftSchedule())
                {
                    return;
                }
            }

            int idx = 0;
            int i = 0;
            byte[] pData = new byte[65000];
            byte[] d_Accessgroup = new byte[SIZE.CODE4 + 1];

            string str, strTemp;
            int nCount = lsvAccessGroupShift.Items.Count;
            int nSpinDay = 0;

            Time_info ti = new Time_info();

            for (int nItem = 0; nItem < nCount; nItem++)
            {
                str = lsvAccessGroupShift.Items[nItem].SubItems[0].Text;    //Access Group
                d_Accessgroup = System.Text.Encoding.Default.GetBytes(str);
                Common.memcpy(pData, idx, d_Accessgroup, 0, 4); idx += 4;

                str = lsvAccessGroupShift.Items[nItem].SubItems[1].Text;  //Basic Date
                ti.year = Convert.ToUInt16(str.Substring(0, 4));
                ti.mon = Convert.ToByte(str.Substring(5, 2));
                ti.day = Convert.ToByte(str.Substring(8, 2));
                Common.memcpy(pData, idx, ti.year, 0, 2); idx += 2;
                Common.memcpy(pData, idx, ti.mon, 0, 1); idx += 1;
                Common.memcpy(pData, idx, ti.day, 0, 1); idx += 1;
                //DataManager.ByteToStruct(e.PacketHeader.Param3, ti);

                str = lsvAccessGroupShift.Items[nItem].SubItems[2].Text.Replace(MultiLanguage.GetText(MultiLanUnique.TDC_DATE), "");  //Regex.Replace(lsvAccessGroupShift.Items[nItem].SubItems[2].Text, @"\D", "");                
                nSpinDay = int.Parse(str);
                pData[idx] = (byte)nSpinDay; idx += 1;          //SpinDays
                idx += 3;       //Dummy

                str = lsvAccessGroupShift.Items[nItem].SubItems[3].Text;    //Shift Code
                strTemp = "";

                for (i = 0; i < nSpinDay; i++)
                {
                    strTemp += str.Substring(i * 5, 4);
                }

                d_shiftcode = Common.GetBytes(strTemp);
                Common.memcpy(pData, idx, d_shiftcode, 0, 4 * nSpinDay); idx += (4 * nSpinDay);
            }

            SyncTerminalFm syncTerminal = new SyncTerminalFm();
            syncTerminal.m_SendType = SocketManager.CMD.SEND_ACCESS_SCHEDULE;
            syncTerminal.m_nShiftCount = nCount;
            syncTerminal.m_ProcessCount = 0;
            syncTerminal.m_pSynchData = pData;
            syncTerminal.m_nSynchLen = idx;
            syncTerminal.ShowDialog();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lsvAccessGroupShift_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvAccessGroupShift.SelectedItems.Count <= 0) return;

            int nItem = lsvAccessGroupShift.SelectedIndices[0];

            string str;
            string strTemp;
            int nSpinDays;

            str = lsvAccessGroupShift.Items[nItem].SubItems[0].Text;    //AccesGroup
            int nSel = cbAccessGroup.FindString(str);
            if (nSel >= 0)
            {
                cbAccessGroup.SelectedIndex = nSel;
            }

            str = lsvAccessGroupShift.Items[nItem].SubItems[1].Text;  //Basic Date
            DateTime sDate = new DateTime(int.Parse(str.Substring(0, 4)), int.Parse(str.Substring(5, 2)), int.Parse(str.Substring(8, 2)), 0, 0, 0);
            dtStartDate.Value = sDate;

            str = lsvAccessGroupShift.Items[nItem].SubItems[2].Text;    //Spin days
            nSel = cbRepeat.FindString(str);
            if (nSel >= 0)
            {
                cbRepeat.SelectedIndex = nSel;
            }

            nSpinDays = int.Parse(str.Replace(MultiLanguage.GetText(MultiLanUnique.TDC_DATE), ""));
            m_nSpinCount = nSpinDays - 1;

            str = lsvAccessGroupShift.Items[nItem].SubItems[3].Text;
            strTemp = "";

            for (int idx = 0; idx < nSpinDays; idx++)
            {
                strTemp += str.Substring(idx * 5, 4);
            }


            cbRepeat_SelectedIndexChanged(this, new EventArgs());
        }


    }
}
