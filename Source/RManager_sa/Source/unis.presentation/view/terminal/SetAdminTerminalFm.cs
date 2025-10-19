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

namespace unis.presentation.view.terminal
{
#if _UNIS_BASIC
    public partial class SetAdminTerminalFm : BasicStyle3Fm_Basic
#else
    public partial class SetAdminTerminalFm : BasicStyle3Fm
#endif
    {
        private LogManager log = new LogManager(LogType.Manager);

        public SetAdminTerminalFm()
        {
            InitializeComponent();

            //InitControlText();
            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SET_TERMINAL_ADMIN); // Title
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_SETADMIN); //"관리자별 관리 할 수 있는 단말기를 지정합니다";

            lblAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN);
            lblPossibeTid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_TERMINAL);
            lblSelectionTid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_TERMINAL);
            btnApply.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            grbSetTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGN_TERMINAL);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_ableID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_ableName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_check1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_selectID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_selectName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbSetTerminal.Font = base.Font;

            btnApply.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData()
        {
            // Admin Combo 등록(사원뷰의 관리자 중 단말관리자만 입력)
            string str, strQ;

            byte retVal;
            byte[] d_mgr = new byte[4];
            byte[] len = new byte[4];

            //Employee[] empArry = SystemConfig.EmployeeInfo.GetEmployees().ToArray();
            Employee[] empArry = SystemConfig.EmployeeInfo.GetEmployees().Where(c => c.Value.Authority != Global.NONE_DEFINED).ToDictionary(c => c.Key, c => c.Value).Values.ToArray();
            for (int i = 0; i < empArry.Length; i++)
            {
                if (empArry[i].Authority != Global.NONE_DEFINED)
                {
                    // 관리속성 가져와서 단말기 관리자만 처리			        
                    strQ = string.Format("where c_code = '{0}'", empArry[i].Authority);
                    retVal = SocketManager.UDBClient.dbRecordRead("cAuthority", 1, strQ,
                        "L_mgrTerminal", UDBClient.DefColType.COL_LONG, d_mgr, d_mgr.Length, len);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[R:cAuthority] Fail to get Admin Authority");
                        return;
                    }
                    if (BitConverter.ToInt32(d_mgr, 0) == 1) // 단말 관리권한 있다
                    {
                        User user = SystemConfig.UserInfo.GetUser(empArry[i].ID);

                        str = string.Format("{0} : {1}", empArry[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), user.Name);
                        cbbAdmin.Items.Add(str);
                    }
                }
            }

        }

        private void cbbAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 기존 단말기 정보 Clear
            lsvAble.Items.Clear();
            lsvSelect.Items.Clear();

            string str;

            // 해당 관리자의 Authority Code 얻기
            string AuthorityCode;
            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(cbbAdmin.Text.Split(':')[0].Trim()));
            AuthorityCode = emp.Authority;


            // 관리자의 관리범위 얻기
            byte[] mgrScope = new byte[4];
            byte[] len = new byte[4];
            str = string.Format("where C_Code = '{0}'", AuthorityCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAuthority", 1, str,
                "L_MgrScope", UDBClient.DefColType.COL_LONG, mgrScope, mgrScope.Length, len);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[R:cAuthority] Fail to get admin mgrScope");
                return;
            }

            // 사업장 범위자인 경우 사업장 코드 얻기
            string strMgrOffice = "";
            if (BitConverter.ToInt32(mgrScope, 0) == 1)
                strMgrOffice = emp.Office;

            string strID, strName, strOffice;
            foreach (Terminal terminal in SystemConfig.TerminalInfo.GetTerminals())
            {
                strID = terminal.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                strName = terminal.Name;
                strOffice = terminal.Office;

                if (BitConverter.ToInt32(mgrScope, 0) == 1)
                {
                    if ((strMgrOffice == strOffice) || strOffice == Global.NONE_DEFINED)
                    {
                        ListViewItem lvi = new ListViewItem();
                        lvi.SubItems.Add(strID);
                        lvi.SubItems.Add(strName);
                        lvi.Text = strID;
                        lsvAble.Items.Add(lvi);
                    }
                }
                else
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(strID);
                    lvi.SubItems.Add(strName);
                    lvi.Text = strID;
                    lsvAble.Items.Add(lvi);
                }
            }

            // 현재 설정된 리스트 셋팅
            //bool bResult = true;
            byte[] d_tid = new byte[4];
            byte[] l_tid = new byte[4];
            str = string.Format("where L_UID = {0}", emp.ID);
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iTerminalAdmin", 1, str,
                            "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        str = BitConverter.ToInt32(d_tid, 0).ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                        /*
                        LVFINDINFO	lvfi;
                        lvfi.flags = LVFI_STRING;
                        lvfi.psz = str.GetBuffer(0);
                        int nItem = m_able.FindItem(&lvfi);
                        */

                        ListViewItem lvi = lsvAble.FindItemWithText(str);
                        if (lvi != null) // Exsit ==> Select 로 이동
                        {
                            ListViewItem nlvi = new ListViewItem();
                            nlvi.SubItems.Add(lvi.SubItems[1].Text);
                            nlvi.SubItems.Add(lvi.SubItems[2].Text);
                            lsvSelect.Items.Add(nlvi);
                            lsvAble.Items.Remove(lvi);
                        }
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:iTerminal] Fail to get selected List.!!!");
                    //bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            // 해당 관리자의 관리단말기 모조리 삭제하고 다시 저장한다.
            int uid = Convert.ToInt32(cbbAdmin.Text.Split(':')[0].Trim());
            string strQ;
            strQ = string.Format("where L_UID = {0}", uid);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iTerminalAdmin] Fail to set Terminal Admin");
                return;
            }
            // 새로 설정된 관리자 저장하자            
            int tid;
            string strTIDs = "";
            for (int idx = 0; idx < lsvSelect.Items.Count; idx++)
            {
                tid = Convert.ToInt32(lsvSelect.Items[idx].SubItems[1].Text);
                retVal = SocketManager.UDBClient.dbRecordWrite("iTerminalAdmin", 2,
                            "L_TID", UDBClient.DefColType.COL_LONG, tid, 4,
                            "L_UID", UDBClient.DefColType.COL_LONG, uid, 4);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iTerminalAdmin] Fail to set Terminal Admin");
                    return;
                }
                strTIDs += tid.ToString() + ",";
            }
            if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
            else System.Threading.Thread.Sleep(100);
            // 단말관리자 단말기로 자동 다운로드 처리함(사용자 다운 처리함)
            DBFunction dbFunc = new DBFunction();
            dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, Global.NONE_DEFINED, Global.NONE_DEFINED);

            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_ASSIGN_ADMIN, LOG.PROC_MODIFY, uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strTIDs);

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_SETTING));

            //this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRight_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < lsvAble.Items.Count; i++)
            {
                if (lsvAble.Items[i].Checked)
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(lsvAble.Items[i].SubItems[1].Text);
                    lvi.SubItems.Add(lsvAble.Items[i].SubItems[2].Text);
                    lsvSelect.Items.Add(lvi);
                }
            }

            for (int i = lsvAble.Items.Count - 1; i >= 0; i--)
            {
                if (lsvAble.Items[i].Checked)
                    lsvAble.Items.RemoveAt(lsvAble.Items[i].Index);
            }

        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lsvSelect.Items.Count; i++)
            {
                if (lsvSelect.Items[i].Checked)
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(lsvSelect.Items[i].SubItems[1].Text);
                    lvi.SubItems.Add(lsvSelect.Items[i].SubItems[2].Text);
                    lsvAble.Items.Add(lvi);
                }
            }

            for (int i = lsvSelect.Items.Count - 1; i >= 0; i--)
            {
                if (lsvSelect.Items[i].Checked)
                    lsvSelect.Items.RemoveAt(lsvSelect.Items[i].Index);
            }
        }

        private void btnRightAll_Click(object sender, EventArgs e)
        {
            if (lsvAble.Items.Count > 0)
            {
                for (int i = 0; i < lsvAble.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(lsvAble.Items[i].SubItems[1].Text);
                    lvi.SubItems.Add(lsvAble.Items[i].SubItems[2].Text);
                    lsvSelect.Items.Add(lvi);
                }

                lsvAble.Items.Clear();
            }
        }

        private void btnLeftAll_Click(object sender, EventArgs e)
        {
            if (lsvSelect.Items.Count > 0)
            {
                for (int i = 0; i < lsvSelect.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(lsvSelect.Items[i].SubItems[1].Text);
                    lvi.SubItems.Add(lsvSelect.Items[i].SubItems[2].Text);
                    lsvAble.Items.Add(lvi);
                }

                lsvSelect.Items.Clear();
            }
        }
    }
}
