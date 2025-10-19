using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;
using System.Collections;

namespace unis.presentation.view.access
{
#if _UNIS_BASIC
    public partial class InfoAccessAreaFm : BasicStyle3Fm_Basic
#else
    public partial class InfoAccessAreaFm : BasicStyle3Fm
#endif
    {
        public delegate void UpdateDelegate(string code, string name, string remark);
        public event UpdateDelegate onUpdate;

        //public delegate void Update_GetDataFromDBDelegate(int nTab);
        //public event Update_GetDataFromDBDelegate upDlg_onUpdate_GetDataFromDB;

        Dictionary<string, bool> terminalTable = new Dictionary<string, bool>();

        public string m_strCode;

        DBFunction m_dbFunc = new DBFunction();
        SocketFunction m_socFunc = new SocketFunction();

        public InfoAccessAreaFm()
        {
            InitializeComponent();
        }

        private void InfoAccessAreaFm_Load(object sender, EventArgs e)
        {
            // 코드 초기화
            GetAccessArea();
            // 출입 시간 초기화
            RefreshContents();
            // 단말기 리스트 초기화
            MakeTerminalList();

            cbAreaCode.Text = m_strCode;
            cbAreaCode_SelectedIndexChanged(this, new EventArgs());
            cbAreaCode.Focus();

        }

        #region IBasicStyle
        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSAREA);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ACCAREA_INFO);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            lbAreaCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lbAreaName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            gbAreaSchedule.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME);
            gbTerminalAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL);

            lbDoor1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 1);
            lbDoor2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 2);
            lbDoor3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 3);
            lbDoor4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 4);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_access.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSAREA);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnClose.Font = Font;
        }
        #endregion

        private void GetAccessArea()
        {
            cbAreaCode.Items.Clear();

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("cAccessArea", 1, "",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        if (!strCode.Equals(Global.NONE_DEFINED))
                        {
                            cbAreaCode.Items.Add(strCode);
                        }
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void RefreshContents()
        {
            cbAccessTime1.Items.Clear();
            cbAccessTime2.Items.Clear();
            cbAccessTime3.Items.Clear();
            cbAccessTime4.Items.Clear();

            string strType;

            strType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
            cbAccessTime1.Items.Add(strType);
            cbAccessTime2.Items.Add(strType);
            cbAccessTime3.Items.Add(strType);
            cbAccessTime4.Items.Add(strType);

            byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("cAccessTime", 2, "",
                    "C_Code", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, l_code,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strType = string.Format("{0} : {1}", Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)), Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));
                        cbAccessTime1.Items.Add(strType);
                        cbAccessTime2.Items.Add(strType);
                        cbAccessTime3.Items.Add(strType);
                        cbAccessTime4.Items.Add(strType);
                    }
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            cbAccessTime1.SelectedIndex = 0;
            cbAccessTime2.SelectedIndex = 0;
            cbAccessTime3.SelectedIndex = 0;
            cbAccessTime4.SelectedIndex = 0;
        }

        private void MakeTerminalList()
        {
            //lsvTerminal.Items.Clear();
            //SystemConfig.TerminalInfo.Sort();
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                string strAccArea = "";

                byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
                byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

                string strQ = string.Format(" Where a.L_TID={0}", t.ID);

                try
                {
                    // cAccessTime -> cAccessArea 로 변경 180525 otk UNIS Debug
                    byte retVal = SocketManager.UDBClient.dbFetchRead("iAccessArea a left outer join cAccessArea b on a.C_Code = b.C_Code", 2, strQ,
                                            "a.C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                            "b.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                            strAccArea += string.Format("{0}:{1}, ", strCode.Replace("\0", ""), strName);
                        }
                    }
                }
                catch { }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }

                string strTid = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                if (lsvTerminal.Items.ContainsKey(strTid))
                {
                    int idx = lsvTerminal.Items.IndexOfKey(strTid);
                    lsvTerminal.Items[idx].SubItems[3].Text = strAccArea;
                }
                else
                {
                    ListViewItem item = new ListViewItem();
                    item.Name = strTid;
                    item.SubItems.Add(strTid);
                    item.SubItems.Add(t.Name);
                    item.SubItems.Add(strAccArea);
                    lsvTerminal.Items.Add(item);
                }
            }
        }

        private void cbAreaCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strQ;

            string strName;
            string[] strAccessTime = new string[SIZE.MAX_ACU_DOOR];
            string strArea = cbAreaCode.Text;

            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] l_name = new byte[4];

            byte[] d_AccessTimeCode1 = new byte[SIZE.CODE4 + 1];
            byte[] d_AccessTimeCode2 = new byte[SIZE.CODE4 + 1];
            byte[] d_AccessTimeCode3 = new byte[SIZE.CODE4 + 1];
            byte[] d_AccessTimeCode4 = new byte[SIZE.CODE4 + 1];

            byte[] l_AccessTimeCode1 = new byte[4];
            byte[] l_AccessTimeCode2 = new byte[4];
            byte[] l_AccessTimeCode3 = new byte[4];
            byte[] l_AccessTimeCode4 = new byte[4];

            terminalTable.Clear();

            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                lsvTerminal.Items[i].Checked = false;
            }

            strQ = string.Format("where C_Code = '{0}'", strArea);

            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessArea", 5, strQ,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "C_AccessTime", UDBClient.DefColType.COL_VCHAR, d_AccessTimeCode1, d_AccessTimeCode1.Length, l_AccessTimeCode1,
                "C_AccessTime2", UDBClient.DefColType.COL_VCHAR, d_AccessTimeCode2, d_AccessTimeCode2.Length, l_AccessTimeCode2,
                "C_AccessTime3", UDBClient.DefColType.COL_VCHAR, d_AccessTimeCode3, d_AccessTimeCode3.Length, l_AccessTimeCode3,
                "C_AccessTime4", UDBClient.DefColType.COL_VCHAR, d_AccessTimeCode4, d_AccessTimeCode4.Length, l_AccessTimeCode4);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                txtName.Text = strName;

                strAccessTime[0] = Common.GetString(d_AccessTimeCode1, 0, BitConverter.ToInt32(l_AccessTimeCode1, 0));
                strAccessTime[1] = Common.GetString(d_AccessTimeCode2, 0, BitConverter.ToInt32(l_AccessTimeCode2, 0));
                strAccessTime[2] = Common.GetString(d_AccessTimeCode3, 0, BitConverter.ToInt32(l_AccessTimeCode3, 0));
                strAccessTime[3] = Common.GetString(d_AccessTimeCode4, 0, BitConverter.ToInt32(l_AccessTimeCode4, 0));

                byte[] d_code = new byte[SIZE.CODE4 + 1];
                byte[] l_code = new byte[4];

                string strAccess;
                for (int i = 0; i < SIZE.MAX_ACU_DOOR; i++)
                {
                    strAccess = "";
                    strQ = string.Format("where C_Code = '{0}'", strAccessTime[i]);
                    retVal = SocketManager.UDBClient.dbRecordRead("cAccessTime", 2, strQ,
                        "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strAccess = string.Format("{0} : {1}", Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)), Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));

                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        strAccess = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) // Error
                    {
                        MessageBoxEx.Show("[R:cAccessTime] Fail to Get AccessTime");
                    }

                    switch (i)
                    {
                        case 0:
                            cbAccessTime1.SelectedIndex = cbAccessTime1.FindString(strAccess);
                            break;
                        case 1:
                            cbAccessTime2.SelectedIndex = cbAccessTime2.FindString(strAccess);
                            break;
                        case 2:
                            cbAccessTime3.SelectedIndex = cbAccessTime3.FindString(strAccess);
                            break;
                        case 3:
                            cbAccessTime4.SelectedIndex = cbAccessTime4.FindString(strAccess);
                            break;
                        default:
                            break;
                    }
                }

                string strTable;
                if (SystemConfig.LogonInfo.auth.mgrScope == 1)   //사업장
                {
                    strTable = "iAccessArea a, tTerminal b ";
                    strQ = string.Format(" where a.L_Tid = b.L_ID and (b.C_Office = '{0}' or b.C_Office = '{1}') and a.C_Code = '{2}'", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, strArea);
                }
                else
                {
                    strTable = "iAccessArea a";
                    strQ = string.Format(" where a.C_Code = '{0}'", strArea);
                }

                byte[] d_id = new byte[4];
                byte[] l_id = new byte[4];

                retVal = SocketManager.UDBClient.dbFetchRead(strTable, 1, strQ,
                    "a.L_TID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strTid;
                        int nItem = 0;

                        strTid = string.Format("{0}", BitConverter.ToInt32(d_id, 0).ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                        if ((nItem = FindItemWithColumnID(1, strTid)) != -1)
                        {
                            lsvTerminal.Items[nItem].Checked = true;
                        }
                    }
                }
                SocketManager.UDBClient.dbFetchEnd();
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) // Error
            {
                MessageBoxEx.Show("[R:cAccessArea] Fail to Get AccessArea");
            }
        }



        private int GetListItemWithCode(string strcode, int col, object str)
        {
            str = "";

            int nItem = -1;
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].SubItems[1].Text.Equals(strcode))
                {
                    nItem = i;
                    str = lsvTerminal.Items[i].SubItems[col].Text;
                    break;
                }
            }

            return nItem;
        }

        private int FindItemWithColumnID(int nCol, string strText)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].SubItems[nCol].Text.Equals(strText))
                {
                    return i;
                }
            }

            return -1;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string strQ = "";

            string strCode = "";
            string strName = "";
            string strAccessTimeCode1 = "";
            string strAccessTimeCode2 = "";
            string strAccessTimeCode3 = "";
            string strAccessTimeCode4 = "";
            string strRemark = "";

            byte[] d_code = new byte[SIZE.CODE4 + 1];

            int d_Flag = 1;
            byte[] l_len = new byte[4];

            if (!CheckCodeAndName(SIZE.CODE4, SIZE.NAME))
            {
                return;
            }

            strCode = cbAreaCode.Text;
            strName = txtName.Text;
            strAccessTimeCode1 = cbAccessTime1.Text.Substring(0, 4);
            strAccessTimeCode2 = cbAccessTime2.Text.Substring(0, 4);
            strAccessTimeCode3 = cbAccessTime3.Text.Substring(0, 4);
            strAccessTimeCode4 = cbAccessTime4.Text.Substring(0, 4);


            strQ = string.Format("where C_Code = '{0}'", strCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessArea", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_len);

            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            bool bResult = true;

            bool isInsert = false;
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //Update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessArea", 7, strQ,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_Flag, 4,
                    "C_AccessTime", UDBClient.DefColType.COL_CHAR, strAccessTimeCode1, Common.GetLength(strAccessTimeCode1),
                    "C_AccessTime2", UDBClient.DefColType.COL_CHAR, strAccessTimeCode2, Common.GetLength(strAccessTimeCode2),
                    "C_AccessTime3", UDBClient.DefColType.COL_CHAR, strAccessTimeCode3, Common.GetLength(strAccessTimeCode3),
                    "C_AccessTime4", UDBClient.DefColType.COL_CHAR, strAccessTimeCode4, Common.GetLength(strAccessTimeCode4),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }
            else
            {
                isInsert = true;
                //Insert
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessArea", 8,
                    "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_Flag, 4,
                    "C_AccessTime", UDBClient.DefColType.COL_CHAR, strAccessTimeCode1, Common.GetLength(strAccessTimeCode1),
                    "C_AccessTime2", UDBClient.DefColType.COL_CHAR, strAccessTimeCode2, Common.GetLength(strAccessTimeCode2),
                    "C_AccessTime3", UDBClient.DefColType.COL_CHAR, strAccessTimeCode3, Common.GetLength(strAccessTimeCode3),
                    "C_AccessTime4", UDBClient.DefColType.COL_CHAR, strAccessTimeCode4, Common.GetLength(strAccessTimeCode4),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                bResult = false;
            }
            else
            {
                retVal = SocketManager.UDBClient.dbRecordDelete("iAccessArea", strQ);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bResult = false;
                }

                string strTid = "";
                int nTid = 0;
                int nTotalCount = lsvTerminal.Items.Count;
                for (int i = 0; i < nTotalCount; i++)
                {
                    if (lsvTerminal.Items[i].Checked)
                    {
                        strTid = lsvTerminal.Items[i].SubItems[1].Text;
                        nTid = Convert.ToInt32(strTid);
                        retVal = SocketManager.UDBClient.dbRecordWrite("iAccessArea", 2,
                            "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                            "L_Tid", UDBClient.DefColType.COL_LONG, nTid, 4);

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            bResult = false;
                            break;
                        }
                    }
                }
            }

            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                    System.Threading.Thread.Sleep(500); //자료 Commit 시간 확보                 
                else
                    System.Threading.Thread.Sleep(100); //자료 Commit 시간 확보   


                if (onUpdate != null)
                    onUpdate(strCode, strName, string.Format("{0},{1},{2},{3}", strAccessTimeCode1, strAccessTimeCode2, strAccessTimeCode3, strAccessTimeCode4));

                DBFunction dbFunc = new DBFunction();
                if (isInsert)
                    cbAreaCode.Items.Add(strCode);

                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSAREA, LOG.PROC_MODIFY, strCode);
                
                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                MakeTerminalList();

                //단말기 사용자 동기화 처리                
                if (SystemConfig.ServerConfig.Gerneral.autodown == 1)
                {
                    int nTotalCount = lsvTerminal.Items.Count;
                    int nTid = 0;
                    string strText;
                    for (int i = 0; i < nTotalCount; i++)
                    {
                        strText = lsvTerminal.Items[i].SubItems[1].Text;
                        nTid = int.Parse(strText);

                        if (lsvTerminal.Items[i].Checked)
                        {
                            if (terminalTable.ContainsKey(strText) == true)
                            {
                                if (terminalTable[strText] == true) // 최초값은 체크, 현재도 체크 (변화 없음)
                                {
                                    //pass
                                }
                                else // 최초에 체크가 안되었으나 현재만 체크된 상황(구역에서 추가된 단말기 )
                                {
                                    m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, nTid, "****", "****");
                                }
                            }
                        }
                        else
                        {
                            if (terminalTable.ContainsKey(strText) == true)
                            {
                                if (terminalTable[strText] == true) // 최초값은 체크, 현재는 해제 ( 구역에서 삭제된 단말기 )
                                {
                                    m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, nTid, "****", "****");
                                }
                                else // 최초값은 해제, 현재도 체크해제 (변화 없음)
                                {
                                    //pass
                                }
                            }
                        }
                    }
                }

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        bool CheckCodeAndName(int nCodeLen, int nNameLen)
        {
            string strCode = "";
            string strName = "";

            strCode = cbAreaCode.Text;
            strName = txtName.Text;

            if (strCode.Equals(Global.NONE_DEFINED))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAreaCode.Focus();
                return false;
            }

            if (nCodeLen == SIZE.CODE2 || nCodeLen == SIZE.CODE4)
            {
                if (!Common.IsRightCode(strCode, nCodeLen))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    cbAreaCode.Focus();
                    return false;
                }
            }
            else
            {
                if (!Common.IsRightCode(strCode, 0))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbAreaCode.Focus();
                    return false;
                }
            }

            if (strName.Length == 0 || Common.GetLength(strName) > SIZE.NAME)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (!CheckCodeLength(nCodeLen))
            {
                return false;
            }

            if (!CheckNameLength(nNameLen))
            {
                return false;
            }

            return true;
        }

        bool CheckCodeLength(int nSize)
        {
            string strCode;
            strCode = cbAreaCode.Text;

            if (strCode.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAreaCode.Focus();
                return false;
            }
            return true;
        }

        bool CheckNameLength(int nSize)
        {
            string strName;
            strName = txtName.Text;

            if (strName.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                cbAreaCode.Focus();
                return false;
            }
            return true;
        }

        private void lsvTerminal_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            int nIdx = e.Item.Index;

            bool bCheck = e.Item.Checked;

            string strID = lsvTerminal.Items[nIdx].SubItems[1].Text;
            if (terminalTable.ContainsKey(strID))
                terminalTable.Remove(strID);

            terminalTable.Add(strID, bCheck);
        }
    }
}
