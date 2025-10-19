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
using unis.common.converter;
using unis.socket.client;
using System.Runtime.InteropServices;
using UNIONCOMM.SDK.UCBioBSP;
using System.Threading;

namespace unis.presentation.view.employee
{
#if _UNIS_BASIC
    public partial class TerminalUsrMgrFm : BasicStyle3Fm_Basic
#else
    public partial class TerminalUsrMgrFm : BasicStyle3Fm
#endif
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB info, int id);
        public event UpdateDelegate onUpdate;


        int m_upcount, m_upbase;
        int m_UserCount;
        int m_ProcessIndex;
        int m_UserCheckedCount;
        byte m_CmdFlag;

        int m_UserID;
        //int m_UserCheckedIndex;
        int m_UserCheckedIndex;
        //public int m_UserCheckedIndex
        //{
        //    get
        //    {
        //        int retVal = -1;
        //        this.SafeInvoke(l => retVal = nUserCheckIndex);
        //        return retVal;
        //    }
        //    set
        //    {
        //        this.SafeInvoke(l => nUserCheckIndex = value);
        //    }
        //}

        private readonly object _syncReceivedLock = new object();
        private readonly object _syncIndexLock = new object();

        //private static int usrChkIndex;
        //private int m_CurSelUserIndex
        //{
        //    get { lock (_syncIndexLock) { return usrChkIndex; } }
        //    set { lock (_syncIndexLock) { usrChkIndex = value; } }
        //}

        //int m_nCheckIndex;

        byte[] m_faceData = new byte[SIZE.EXTRA_DATASIZE * 2];
        int m_faceLen;
        byte[] m_irisData = new byte[SIZE.EXTRA_DATASIZE * 2];
        int m_irisLen;
        bool m_IsUpdate;

        PK_USER_INFO m_UserInfo = new PK_USER_INFO();
        int m_TerminalID;

        int m_nCardCount = 0;
        int m_nFPCount = 0;
        int m_nFaceCount = 0;
        int m_nIrisCount = 0;

        #region db field
        int d_id; //int l_id;
        byte[] d_name = new byte[SIZE.USER_NAME]; int l_name;
        byte[] d_unique = new byte[SIZE.USER_UNIQUEID]; int l_unique;
        int d_type; //int l_type;
        byte[] d_regdate = new byte[SIZE.DATETIME]; int l_regdate;
        int d_optdatelimit; //int l_optdatelimit;
        byte[] d_datelimit = new byte[SIZE.PERIOD]; int l_datelimit;
        byte[] d_office = new byte[SIZE.OFFICE_CODE]; int l_office;
        byte[] d_post = new byte[SIZE.POST_CODE]; int l_post;
        byte[] d_staff = new byte[SIZE.STAFF_CODE]; int l_staff;
        byte[] d_accessgroup = new byte[SIZE.CODE4]; int l_accessgroup;
        byte[] d_authority = new byte[SIZE.CODE4]; int l_authority;
        byte[] d_work = new byte[SIZE.CODE4]; int l_work;
        byte[] d_meal = new byte[SIZE.CODE4]; int l_meal;
        byte[] d_money = new byte[SIZE.CODE4]; int l_money;
        byte[] d_phone = new byte[SIZE.PHONE]; int l_phone;
        byte[] d_email = new byte[SIZE.EMAIL]; int l_email;
        byte[] d_address = new byte[SIZE.ADDRESS]; int l_address;
        int d_blacklist;

#if true    //hwang: 20150727
        int d_authvalue;
#else
        int d_accesstype; //int l_accesstype;
#endif
        //byte[] d_password = new byte[SIZE.PASSWORD];// int l_password;
        byte[] d_password = new byte[SIZE.CRYPTO_64]; int l_password;
        byte[] d_cardnum = new byte[SIZE.CARDNUM]; int l_cardnum;
        int d_identify; //int l_identify;
        int d_verifylevel; //int l_verifylevel;
        byte[] d_remark = new byte[SIZE.REMARK]; int l_remark;
        byte[] d_passbackstatus = new byte[SIZE.CODE4]; int l_passbackstatus;
        byte[] d_notice = new byte[SIZE.MESSAGE]; int l_notice;
        int d_isnotice; int l_isnotice;

        byte[][] m_szCardNumber = new byte[12][];

        // Finger Data(textFIR의 BIN Data)
        int d_iswidechar; //long l_iswidechar;
        byte[] d_textfir = new byte[SIZE.FINGER]; int l_textfir;
        // Picture Data(Binary)
        byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; int l_picture;

        byte[] d_face = new byte[80000]; int l_face; // 현재 4026 bytes * 10 (1개당 4026 bytes 이며 최대 10개)
        byte[] d_iris = new byte[80000]; int l_iris; // 
        long d_voipused;
        //int l_voipused;
        int d_dooropen;
        //int l_dooropen;
        int d_autoanswer;
        //int l_autoanswer;
        byte[] d_enablemeta = new byte[2]; byte[] l_enablemeta = new byte[2];
        byte[] d_ringcount = new byte[2]; byte[] l_ringcount = new byte[2];
        byte[][] d_loginid = new byte[2][]; byte[] l_loginid = new byte[2];
        byte[][] d_sipaddr = new byte[2][]; byte[] l_sipaddr = new byte[2];
        byte[] d_postname = new byte[SIZE.NAME]; //int l_postname;

        int d_Partition;
        //int l_Partition; // ACU 파티션 접근 정보
        // Face
        int d_Face1toN;
        //int l_Face1toN;
        int d_Iris1toN;

        byte[] d_DuressFinger = new byte[SIZE.MAX_FINGER]; //int l_DuressFinger;

        //MobileKey
        byte[] d_countrycode = new byte[SIZE.COUNTRYCODE + 1]; //byte[] l_countrycode = new byte[4];
        byte[] d_mobilephone = new byte[SIZE.MOBILEPHONE + 1]; //byte[] l_mobilephone = new byte[4];
        int l_countrycode;
        int l_mobilephone;

        int d_issuecount;
        byte[] d_uuid = new byte[SIZE.UUID]; byte[] l_uuid = new byte[4];
        int d_keytype;

        // User Message
        byte[] d_userMsg = new byte[SIZE.MESSAGE + 1]; int l_userMsg;

        #endregion

        ManualResetEvent m_DuplFaceMREvent = new ManualResetEvent(false);
        bool m_isDupliFace = false;
        int m_nDuplFaceID;

        SocketFunction m_socFunc = new SocketFunction();


        public TerminalUsrMgrFm()
        {
            InitializeComponent();
            //InitControlText();

            if (!SystemConfig.LogonInfo.auth.Emp_del)
                btnDelete.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.Emp_add)
                btnUpLoad.Enabled = false;

            //string strQ;
            if (SystemConfig.LogonInfo.auth.mgrScope == 1)	//사업장 관리자
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (t.Office == Global.NONE_DEFINED || t.Office == SystemConfig.LogonInfo.cOffice)
                    {
                        if (t.Status > 0)
                            cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
                    }
                }
            }
            else
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (t.Status > 0)
                        cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));

                }
            }

            // card arr
            for (int nCardArrIdx = 0; nCardArrIdx < 12; nCardArrIdx++)
            {
                m_szCardNumber[nCardArrIdx] = new byte[SIZE.CARDNUM];
            }
            for (int i = 0; i < 2; i++)
            {
                d_loginid[i] = new byte[20];
                d_sipaddr[i] = new byte[36];
            }

            if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 1)
                chkCheckDupleFP.Enabled = false;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_USER_MGR); // Title
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_TERMINALUSER); // Title

            lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);
            //GetDlgItem(IDC_FR_USER).Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER_INFO));

            txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID_OR_NAME);

            btnLoad.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RECALL);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnAllDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DELETE_ALL);
            btnUpLoad.Text = MultiLanguage.GetText(MultiLanUnique.TDM_GET);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            grbOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);
            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            chkCheckDupleFP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_SIMILAR_FP);
            chkCheckDupleFA.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_SIMILAR_FA);
            chkConfirmUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRM_DELETEUSER);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            col_accGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
            col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);

#if _UNIS_BASIC
            ChangeBtnColor();
#endif
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnLoad.Font = Font;
            btnDelete.Font = Font;
            btnAllDelete.Font = Font;
            btnUpLoad.Font = Font;
            btnClose.Font = Font;
        }

        #region Button Click Event
        private void btnLoad_Click(object sender, EventArgs e)
        {
            m_ProcessIndex = 0;
            if (cbbTerminal.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
            lblCount.Text = "0";

            lsvUser.Focus();
            lsvUser.Items.Clear();

            m_upbase = 0;
            m_upcount = 0;
            m_UserCount = 0;

            EnableButton(false);

            m_CmdFlag = 0x03; // Get Count

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = m_CmdFlag;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            timer_event.Start();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int nCount = lsvUser.CheckedItems.Count;
            if (nCount == lsvUser.Items.Count)
            {
                //m_UserID = -1; // 전체삭제
                btnAllDelete.PerformClick();
                return;
            }
            else
                m_UserID = 0; // 개별 삭제

            m_UserCheckedIndex = -1;
            m_ProcessIndex = 0;

            for (int i = 0; i < lsvUser.Items.Count; i++)
            {
                lsvUser.Items[i].SubItems[6].Text = "";
            }

            if (nCount > 0 && cbbTerminal.SelectedIndex >= 0)
            {
                if (chkConfirmUser.Checked)
                {
                    WaitDialog.Show(false);
                    WaitDialog.Message(Global.strProcessing);

                    CodeNames cns = new CodeNames();
                    for (int i = 0; i < nCount; i++)
                    {
                        WaitDialog.Message(string.Format("{0}/{1}", i, nCount));

                        CodeName cn = new CodeName();
                        cn.Code = lsvUser.CheckedItems[i].SubItems[1].Text;
                        cn.Name = lsvUser.CheckedItems[i].SubItems[2].Text;
                        cns.Add(cn);
                    }
                    WaitDialog.Close();
                    DeleteConfirmFm dlg = new DeleteConfirmFm(MainClassType.Temp, cns);
                    if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        GetNextDeleteUserData();
                }
                else
                {
                    if (MessageBoxEx.Show(this, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE) + string.Format(" ({0}: {1})", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), nCount), "", MessageBoxButtons.YesNo) == DialogResult.No) return;
                    GetNextDeleteUserData();
                }


            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
        }

        private void btnAllDelete_Click(object sender, EventArgs e)
        {
            m_ProcessIndex = 0;
            if (cbbTerminal.SelectedIndex >= 0)
            {
                if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.YesNo) == DialogResult.No) return;
                m_UserCheckedIndex = -1;
                m_UserID = -1; // 무조건 모두 삭제
                GetNextDeleteUserData();
            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));

        }

        private void btnUpLoad_Click(object sender, EventArgs e)
        {
            m_ProcessIndex = 0;
            if (lsvUser.CheckedItems.Count > 0 && cbbTerminal.SelectedIndex >= 0)
            {
                m_UserCheckedIndex = -1;
                m_UserCheckedCount = lsvUser.CheckedItems.Count;
                m_CmdFlag = 0x06; // Get User Data
                GetNextUserData();
            }
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            timer_event.Stop();
            timer_event.Dispose();
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvUser.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("TerminalUsers_{0}.csv", Common.GetCode(cbbTerminal.Text));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvUser.SaveTextFile(sfd.FileName, 1);
            WaitDialog.Close();
        }
        #endregion

        private void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            lock (_syncReceivedLock)
            {
                PACKET_HEADER bh = e.PacketHeader;
                byte[] exBuff = e.ExtraData == null ? null : (byte[])e.ExtraData.Clone();

                if (bh.Command == (byte)SocketManager.CMD.SEND_USER3_FACE)
                {
                    this.SafeInvoke(l => timer_event.Stop());
                    this.SafeInvoke(l => GetUserFaceData(bh, e.ExtraData));
                }
                else if (bh.Command == (byte)SocketManager.CMD.SEND_USER3)
                {
                    this.SafeInvoke(l => timer_event.Stop());
                    switch (bh.Param3[0]) // Sub Parameter
                    {
                        case 0x01: // Add User
                            break;
                        case 0x02: // Delete User
                            this.SafeInvoke(l => DeleteUser(bh));
                            break;
                        case 0x03: // Get User Count
                            this.SafeInvoke(l => GetUserCount(bh));
                            if (bh.ExtraDataLen > 0)
                            {// 단말기 사용자 카운트 정보 가져오기
                                //USER_DATA_INFO udi = new USER_DATA_INFO();                                
                                //DataManager.ByteToStruct(e.ExtraData, udi);
                                //codeHelper.MessageText = udi.
                            }
                            break;
                        case 0x04: // Get User Info
                            this.SafeInvoke(l => GetUserInfo(bh, e.ExtraData));
                            break;
                        case 0x06: // Get User Data
                            this.SafeInvoke(l => GetUserData(bh, e.ExtraData));
                            break;
                    }
                }
                else if (bh.Command == (byte)SocketManager.CMD.REQUEST_DUPLICATE_FACE)
                {
                    if (bh.Param2 > 0)
                    {
                        m_isDupliFace = true;
                        m_nDuplFaceID = bh.Param2;
                    }
                    m_DuplFaceMREvent.Set();
                }
            }
        }

        private void GetUserFaceData(PACKET_HEADER bh, byte[] exData)
        {
            string strStatus = "";
            string strQuery;

#if _AC7000_MULTI
            if (bh.Param2 > 0)
            {
                // 아직 오는중
                Common.memcpy(m_faceData, m_faceLen, exData, 0, bh.ExtraDataLen);
                m_faceLen += bh.ExtraDataLen;
            }
            else
            {
                // 수신 완료			
                /*
                byte[] d_name = new byte[128]; byte[] l_name = new byte[4];
                strQuery = string.Format("where L_ID = {0}", m_UserInfo.UserID);
                byte dwError = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                m_IsUpdate = false;
                if (dwError == (byte)UDBClient.DefRsp.RSP_OK)
                */
                m_IsUpdate = false;
                User usr = SystemConfig.UserInfo.GetUser(m_UserInfo.UserID);
                if (usr != null)
                {
                    if (SystemConfig.ServerConfig.Gerneral.IsUserOverwrite == 0)
                    {
                        lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE);
                        GetNextUserData();
                        Array.Clear(m_faceData, 0, m_faceData.Length);
                        m_faceLen = 0;
                        return;
                    }
                    else
                    {
                        m_IsUpdate = true;

                    }
                }
                Common.memcpy(m_faceData, m_faceLen, exData, 0, bh.ExtraDataLen);
                m_faceLen += bh.ExtraDataLen;

                string strDupleFace = "";
                if (ProcessFaceData(m_faceData, m_faceLen, ref strDupleFace) == false)
                {
                    if (m_UserCheckedIndex >= 0)
                    {
                        lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = string.Format("{0}(Face ExtraData Error)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                        lsvUser.Items[m_UserCheckedIndex].SubItems[7].Text = strDupleFace;
                        GetNextUserData();
                    }
                    return;
                }

                try
                {
                    bool bResult = false;
                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

                    if (AddUserInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (AddEmployeInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            if (AddCardInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                if (AddFingerInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    if (AddFaceInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                    {
                                        if (AddIrisInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                        {
                                            bResult = true;
                                            SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                                            SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                                            // View List Update
                                            ACCESS_FLAG accessFlag = m_UserInfo.Access_Flag();
                                            if (onUpdate != null)
                                            {
                                                if (accessFlag.blacklist == false)
                                                    onUpdate(JOB.PROC_MODIFY, d_id);
                                                else
                                                    onUpdate(JOB.PROC_BLACKLIST, d_id);
                                            }

                                            CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                                            if (m_nFPCount == 1) up1.finger = true;
                                            if (m_nCardCount == 1) up1.rfid = true;

                                            DBFunction dbFunc = new DBFunction();
                                            if (m_IsUpdate == true)
                                            {
                                                if (accessFlag.blacklist == false)
                                                {
                                                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_MODIFY, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                                                    if (m_socFunc == null) m_socFunc = new SocketFunction();
                                                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                                                }
                                                else
                                                {
                                                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_BLACKLIST, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                                                    if (m_socFunc == null) m_socFunc = new SocketFunction();
                                                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_BLACKLIST, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                                                }
                                            }
                                            else
                                            {
                                                if (accessFlag.blacklist == false)
                                                {
                                                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_INSERT, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                                                    if (m_socFunc == null) m_socFunc = new SocketFunction();
                                                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                                                }
                                                else
                                                {
                                                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_BLACKLIST, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                                                    if (m_socFunc == null) m_socFunc = new SocketFunction();
                                                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_BLACKLIST, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                                                }
                                            }

                                            lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                            lsvUser.Items[m_UserCheckedIndex].Checked = false;
                                        }

                                    }
                                }
                                else
                                {
                                    strStatus = string.Format("{0}(Add Finger Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                }
                            }
                            else
                            {
                                strStatus = string.Format("{0}(Add Card Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                            }
                        }
                        else
                        {
                            strStatus = string.Format("{0}(Add Employee Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                        }
#if _VOIP //hwang: voip
				SetVoipInfo(m_UserInfo.UserID);						
#endif //
                    }
                    else
                    {
                        strStatus = string.Format("{0}(Add User Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                    }

                    if (bResult == false)
                    {
                        SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                        SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                        lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = strStatus;
                    }
                }
                catch (Exception ex)
                {
                    SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                    lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = ex.ToString();
                }

                GetNextUserData();
            }
#endif

        }

        private void DeleteUser(PACKET_HEADER bh)
        {
            DBFunction dbFunc = new DBFunction();

            if (bh.Param1 == -1)// 0xffffffff) // Del All
            {
                if (bh.ErrorCode[0] == '0') // Process OK
                {
                    lsvUser.Items.Clear();
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
                    lblCount.Text = lsvUser.Items.Count.ToString();

                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_DELETE, "All user", "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                }
                else
                {
                    lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));
                }
                EnableButton(true);
            }
            else // Delete User
            {
                if (bh.ErrorCode[0] == '0') // Process OK
                {
                    lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);

                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_DELETE, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                    lsvUser.Items[m_UserCheckedIndex].Checked = false;

                    GetNextDeleteUserData();
                }
                else
                {
                    lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                    lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));

                    EnableButton(true);
                }
            }

        }

        private void GetUserCount(PACKET_HEADER bh)
        {
            m_upcount = bh.Param2;
            if (bh.ErrorCode[0] == '0')
            {
                if (m_upcount > m_upbase)
                {
                    bh = new PACKET_HEADER();
                    bh.Start = SocketManager.START_MARK; //0x21;
                    bh.Command = (byte)SocketManager.CMD.SEND_USER3;
                    bh.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    bh.TerminalID = m_TerminalID;
                    bh.Param1 = m_upbase;
                    if ((m_upcount - m_upbase) > SIZE.MAX_USERUPCOUNT)
                        bh.Param2 = SIZE.MAX_USERUPCOUNT;
                    else
                        bh.Param2 = m_upcount - m_upbase;
                    bh.Param3[0] = 0x04; // Get User Info
                    bh.ExtraDataLen = 0;
                    bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                    bh.ExtraCheckSum = 0;
                    SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

                    timer_event.Start();
                }
                else
                {
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NONE_TERMINAL_USER);
                    EnableButton(true);
                }
            }
            else
            {
                lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));
                EnableButton(true);
            }
        }

        private void GetUserInfo(PACKET_HEADER bh, byte[] exData)
        {
            try
            {
                if (bh.ErrorCode[0] == '0')
                {
                    m_upbase = bh.Param1 + bh.Param2;
                    int index = 0;
                    byte[] tempArr = new byte[Marshal.SizeOf(new PK_USER_INFO())];
                    for (int i = 0; i < bh.Param2; i++)
                    {
                        m_UserInfo = new PK_USER_INFO();
                        Common.memcpy(tempArr, 0, exData, index, Marshal.SizeOf(new PK_USER_INFO()));
                        m_UserInfo = (PK_USER_INFO)DataManager.ByteToStruct(tempArr, m_UserInfo);
                        index += Marshal.SizeOf(new PK_USER_INFO());

                        string strUserID = m_UserInfo.UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        string strUserName = Common.GetString(m_UserInfo.UserName, 0, SIZE.TUSERNAME).Replace("\0", "");
                        string strAccessGroup = Common.GetString(m_UserInfo.AccessGroup, 0, SIZE.CODE4);

                        //if (lsvUser.Items.ContainsKey(strUserID))
                        //    break;
                        strUserID = string.IsNullOrEmpty(strUserID) ? "0" : strUserID;
                        bool isExist = SystemConfig.UserInfo.Contains(Convert.ToInt32(strUserID));

                        ListViewItem lvi = new ListViewItem();
                        lvi.Checked = !isExist;
                        //lvi.Name = strUserID;
                        lvi.SubItems.Add(strUserID);
                        lvi.SubItems.Add(strUserName);

                        /*
                        int AuthType = GetAuthType(m_UserInfo.User_Property());

#if _AC7000
                        // 이 값이 1 ~ 26의 값을 갖는 경우 UserProperty의 AuthType 보다 우선된다.
                        // 
                        if (m_UserInfo.AuthTypeEx > 0) AuthType = m_UserInfo.AuthTypeEx - 1;
#endif

                        string strAuthType = GetAuthTypeString(AuthType);
                        */

                        int AuthValue = m_UserInfo.Property;
                        AuthValue += m_UserInfo.Property_Ex << 8;

                        string strAuthType = DataManager.GetAuthTypeFromAuthValue(AuthValue);

                        lvi.SubItems.Add(strAuthType);
                        lvi.SubItems.Add(strAccessGroup);
                        if (m_UserInfo.User_Property().admin)
                            lvi.SubItems.Add("Admin");
                        else
                            lvi.SubItems.Add("User");

                        lvi.SubItems.Add(""); // 상태값
                        lvi.SubItems.Add(""); // 기타
                        lsvUser.Items.Add(lvi);


                        m_UserCount++;
                        //lCount.Text = m_UserCount.ToString();
                        lblCount.Text = string.Format("{0} / {1}", m_UserCount, m_upcount);



                        //lsvUser.Items[lsvUser.Items.Count-1].Selected = true;
                        //lsvUser.Items[lsvUser.Items.Count-1].EnsureVisible();
                        //UpdateData(FALSE);
                    }

                    if (m_upcount > m_upbase)
                    {
                        bh = new PACKET_HEADER();
                        bh.Start = SocketManager.START_MARK; //0x21;
                        bh.Command = (byte)SocketManager.CMD.SEND_USER3;
                        bh.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                        bh.TerminalID = m_TerminalID;
                        bh.Param1 = m_upbase;
                        if ((m_upcount - m_upbase) > SIZE.MAX_USERUPCOUNT)
                            bh.Param2 = SIZE.MAX_USERUPCOUNT;
                        else
                            bh.Param2 = m_upcount - m_upbase;
                        bh.Param3[0] = 0x04; // Get User Info
                        bh.ExtraDataLen = 0;
                        bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                        bh.ExtraCheckSum = 0;
                        SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

                        timer_event.Start();
                    }
                    else
                    {
                        //CheckDifferentUser();
                        lsvUser.SortColumn(1, true);
                        lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
                        EnableButton(true);
                    }
                }
                else
                {
                    lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));
                    EnableButton(true);
                }

                //lsvUser.SortColumn(1);

            }
            catch (Exception e)
            {
                lblStatus.Text = e.Message;
            }
        }

        private void GetUserData(PACKET_HEADER bh, byte[] exData)
        {
            try
            {
                if (bh.ErrorCode[0] == '0') // Process OK
                {
                    //string strQuery;

                    if (bh.Param3[1] == 0x00)
                    {
                        // UserInfo
                    }
                    else
                    {
                        //if(ph.Command == CMD_SEND_USER3 & ph.Param3[5] != 0) break; // CMD_SEND_USER3_FACE 데이터 계속 있음
                        // UserInfo + UserData

                        Array.Clear(m_faceData, 0, m_faceData.Length);
                        m_faceLen = 0;
                        Array.Clear(m_irisData, 0, m_irisData.Length);
                        m_irisLen = 0;

                        int nUserInfoLen = Marshal.SizeOf(new PK_USER_INFO());

                        if (exData.Length >= nUserInfoLen)
                        {
                            m_UserInfo = new PK_USER_INFO();
                            byte[] tempArr = new byte[nUserInfoLen];
                            Common.memcpy(tempArr, 0, exData, 0, nUserInfoLen);
                            DataManager.ByteToStruct(tempArr, m_UserInfo);

                            string strQuery = string.Format("where L_ID = {0}", m_UserInfo.UserID);

                            // 이미 등록된 사용자 인지 검사
                            if (bh.Param3[5] == 0)
                            {
                                // 추가 데이터가 없는 경우에만 중복 검사한다.
                                // 추가 데이터가 있는 경우에는 CMD_SEND_USER3_FACE에서 중복검사 실행

                                /*
                                byte[] d_name = new byte[SIZE.NAME]; byte[] l_name = new byte[4];
                                byte dwError = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                                                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                                m_IsUpdate = false;

                                if (dwError == (byte)UDBClient.DefRsp.RSP_OK)
                                */
                                m_IsUpdate = false;
                                User usr = SystemConfig.UserInfo.GetUser(m_UserInfo.UserID); // 속도 개선을 위해 메모리 DB 검색. 2015.10.21 이재우
                                if (usr != null)
                                {
                                    if (SystemConfig.ServerConfig.Gerneral.IsUserOverwrite == 0)
                                    {
                                        lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE);
                                        GetNextUserData();

                                        return;
                                    }
                                    else
                                    {
                                        m_IsUpdate = true;
                                        // 서버 사용자를 단말기 사용자로 덮어쓴다.
                                        /*
                                        if(DBDeleteEmploye(m_UserInfo.UserID))
                                        {
                                            ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->DeleteViewItemWithID(m_UserInfo.UserID);
                                        }
                                        */

                                    }
                                }
                            }

                            int nUsrInfoLen = Marshal.SizeOf(new PK_USER_INFO());
                            byte[] exArr = new byte[bh.ExtraDataLen - nUsrInfoLen];
                            if (exArr.Length > 0)
                                Common.memcpy(exArr, 0, exData, nUsrInfoLen, exArr.Length);

                            string strProcDataMsg = "";
                            if (ProcessExtraData(exArr, bh.ExtraDataLen, ref strProcDataMsg) == false)
                            {
                                if (m_UserCheckedIndex >= 0) 
                                {
                                    lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = string.Format("{0}(ExtraData Error)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                    lsvUser.Items[m_UserCheckedIndex].SubItems[7].Text = strProcDataMsg;
                                    GetNextUserData();
                                }
                                return;
                            }

#if _AC7000
                            if (m_UserInfo.User_PropertyEx().face && bh.Param3[5] == 0)  //얼굴데이터 체크 추가
                            {
                                lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = string.Format("{0}(Face ExtraData Error)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                lsvUser.Items[m_UserCheckedIndex].SubItems[7].Text = "No authentication data";
                                GetNextUserData();
                                return;
                            }

                            if (bh.Param3[5] > 0) return; // 추가 데이터 있음. CMD_SEND_MULTI_USERDATA(0x26)에서 처리
#endif

                            bool bResult = false;
                            string strStatus = "";

                            try
                            {
                                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

                                if (AddUserInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    if (AddEmployeInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                    {
                                        if (AddCardInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                        {
                                            if (AddFingerInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                            {
                                                if (AddFaceInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                                {
                                                    if (AddIrisInfo() == (byte)UDBClient.DefRsp.RSP_OK)
                                                    {

                                                        bResult = true;
                                                        SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_COMMIT);
                                                        SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                                                        ACCESS_FLAG accessFlag = m_UserInfo.Access_Flag();
                                                        if (onUpdate != null)
                                                        {
                                                            if (accessFlag.blacklist == false)
                                                                onUpdate(JOB.PROC_MODIFY, d_id); // 사원 리스트 수정
                                                            else
                                                                onUpdate(JOB.PROC_BLACKLIST, d_id); // 블랙리스트로 처리
                                                        }


                                                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                                                        if (m_nFPCount > 0) up1.finger = true;
                                                        if (m_nCardCount > 0) up1.rfid = true;

                                                        DBFunction dbFunc = new DBFunction();
                                                        if (m_socFunc == null) m_socFunc = new SocketFunction();

                                                        if (m_IsUpdate == true)
                                                        {
                                                            if (accessFlag.blacklist == false)
                                                            {
                                                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_MODIFY, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                                                m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                                                            }
                                                            else
                                                            {
                                                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_BLACKLIST, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                                                m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_BLACKLIST, d_id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                                                            }

                                                        }
                                                        else
                                                        {
                                                            if (accessFlag.blacklist == false)
                                                            {
                                                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_INSERT, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                                                m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                                                            }
                                                            else
                                                            {
                                                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_TERMINAL_USER, LOG.PROC_BLACKLIST, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + bh.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                                                m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_BLACKLIST, d_id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                                                            }
                                                        }
                                                        lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                                        lsvUser.Items[m_UserCheckedIndex].Checked = false;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                strStatus = string.Format("{0}(Add Finger Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                            }
                                        }
                                        else
                                        {
                                            strStatus = string.Format("{0}(Add Card Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                        }
                                    }
                                    else
                                    {
                                        strStatus = string.Format("{0}(Add Employe Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                    }
#if _Voip //hwang: voip
							SetVoipInfo(m_UserInfo.UserID);						
#endif //
                                }
                                else
                                {
                                    strStatus = string.Format("{0}(Add User Info)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                }

                                if (bResult == false)
                                {
                                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                                    lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = strStatus;
                                }
                            }
                            catch (Exception ex)
                            {
                                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                                lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = ex.ToString();
                            }

                            GetNextUserData();
                        }
                    }
                }
                else // Error
                {
                    lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(bh.ErrorCode));
                    GetNextUserData();

                }

            }
            catch (Exception e)
            {
                lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), e.ToString());
                lblStatus.Text = e.Message;
                GetNextUserData();
            }
        }

        private void GetNextUserData()
        {
            m_UserCheckedIndex = GetNextCheckedItem(m_UserCheckedIndex + 1); // From First

            if (m_UserCheckedIndex == -1)
            {
                lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
                EnableButton(true);
                // 사용자 업로드 완료시 서버의 메모리 DB를 다시 로드 한다
                if (SystemConfig.TerminalInfo.Count > 0)// GetCheckItemCount() > 0)  ?? 
                {
                    CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                    up1.finger = true;
                    up1.rfid = true;
                    if (m_socFunc == null) m_socFunc = new SocketFunction();
                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, -1, up1, new CHANGED_USERDATA_PROPERTY_2());
                }
                return;
            }

            m_ProcessIndex++;
            lblCount.Text = string.Format("{0} / {1}", m_ProcessIndex, m_UserCheckedCount);
            m_UserID = Convert.ToInt32(lsvUser.Items[m_UserCheckedIndex].SubItems[1].Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param1 = m_UserID;
            ph.Param3[0] = m_CmdFlag;
            ph.Param3[1] = 0x01;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            timer_event.Start();
            lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = Global.strProcessing;
            //lsvUser.EndUpdate();
            lsvUser.Items[m_UserCheckedIndex].Selected = true;
            lsvUser.Items[m_UserCheckedIndex].EnsureVisible();
            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
            EnableButton(false);
        }

        private void GetNextDeleteUserData()
        {
            if (m_UserID != -1) // 개별 삭제시만
            {
                m_UserCheckedIndex = GetNextCheckedItem(m_UserCheckedIndex + 1);// From First

                if (m_UserCheckedIndex == -1)
                {
                    m_UserID = 0;
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

                    // 삭제완료된 사용자 리스트 삭제(뒤에서 부터 삭제해 올라옴)
                    string str = "";
                    int nIdx = lsvUser.Items.Count - 1;
                    while (nIdx >= 0)
                    {
                        str = lsvUser.Items[nIdx].SubItems[6].Text;
                        if (str == MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
                            lsvUser.Items.RemoveAt(nIdx);

                        nIdx--;
                    }
                    lblCount.Text = lsvUser.Items.Count.ToString();
                    EnableButton(true);
                    return;
                }
                else
                {
                    m_UserID = Convert.ToInt32(lsvUser.Items[m_UserCheckedIndex].SubItems[1].Text);
                }
            }

            EnableButton(false);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param1 = m_UserID;
            ph.Param3[0] = m_CmdFlag = 0x02;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            timer_event.Start();
        }

        private bool ProcessFaceData(byte[] pExtraData, int ExtraDataLen, ref string retMsg)
        {
            byte bDataType = 0x00;
            //ushort dwLen = 0;
            int Index = 0;
            int Pos = 0;
            //ushort dwRet = 0;

            m_nFaceCount = 0;

            FACE_DATA fd = new FACE_DATA();

            //	if(m_UserInfo.Property.finger == 1 || m_UserInfo.Property.card == 1)
            //	{
            // 얼굴 데이터 구조체 생성
            fd.Length = Marshal.SizeOf(fd);
            fd.FaceInfo = new FACE_BLOCK[SIZE.MAX_FACE];

            while (ExtraDataLen > Index)
            {
                short DataLen = 0;
                if (ExtraDataLen < 3) break;
                bDataType = pExtraData[Pos]; Pos++;
                byte[] tempArr = new byte[2];
                Common.memcpy(tempArr, 0, pExtraData, Pos, 2); Pos += 2;
                DataLen = BitConverter.ToInt16(tempArr, 0);

                if (ExtraDataLen < DataLen + 3) break;

                if (bDataType == 0x08)	//Face 정보자료
                {
                    fd.FaceNumber++;
                    if (fd.FaceInfo[m_nFaceCount] == null) fd.FaceInfo[m_nFaceCount] = new FACE_BLOCK();
                    fd.FaceInfo[m_nFaceCount].Length = Marshal.SizeOf(new FACE_BLOCK());
                    fd.FaceInfo[m_nFaceCount].Data = new byte[DataLen];
                    fd.FaceInfo[m_nFaceCount].Length = DataLen;
                    Common.memcpy(fd.FaceInfo[m_nFaceCount].Data, 0, pExtraData, Pos, DataLen);

                    if (chkCheckDupleFA.Checked)
                    {
                        if (fd.FaceNumber > 1)
                        {
                            m_isDupliFace = false;
                            m_nDuplFaceID = -1;
                            //RequestDuplicateFaceCheck((byte[])fd.FaceInfo[m_nFaceCount].Data.Clone(), DataLen);
                            m_socFunc.SendRequestDuplicateFaceCheck((byte[])fd.FaceInfo[m_nFaceCount].Data.Clone(), DataLen);
                            m_DuplFaceMREvent.WaitOne(3000);
                            m_DuplFaceMREvent.Reset();

                            if (m_isDupliFace)
                            {
                                retMsg = string.Format("Similar face ID:{0}", m_nDuplFaceID);
                                return false;
                            }
                        }
                    }

                    m_nFaceCount++;
                }

                Pos += DataLen;
                Index += DataLen + 3;
            }

            if (m_nFaceCount > 0)
            {
                // Record Format = Total Length(4) + Face Type(4) + Face Count(4) + Data(n)
                // Data Format = Length(4) + Reserved(4) + fd(n)
                int idx = 4;
                Common.memcpy(d_face, idx, fd.FaceType, 0, 4); idx += 4;
                Common.memcpy(d_face, idx, fd.FaceNumber, 0, 4); idx += 4;
                for (int i = 0; i < fd.FaceNumber; i++)
                {
                    Common.memcpy(d_face, idx, fd.FaceInfo[i].Length, 0, 4); idx += 4;
                    idx += 4; // Reserved
                    Common.memcpy(d_face, idx, fd.FaceInfo[i].Data, 0, fd.FaceInfo[i].Length); idx += fd.FaceInfo[i].Length;
                }
                Common.memcpy(d_face, 0, idx, 0, 4);
                l_face = idx;

                if (fd.FaceInfo != null)
                {
                    for (int i = 0; i < fd.FaceNumber; i++)
                    {
                        if (fd.FaceInfo[i].Data != null)
                        {
                            //Array.Clear(fd.FaceInfo[i].Data, 0, fd.FaceInfo[i].Data.Length);
                            fd.FaceInfo[i].Data = null;
                        }
                    }
                }
            }

            if (fd.FaceInfo != null)
                fd.FaceInfo = null;
            //	}	    
            Array.Clear(m_faceData, 0, m_faceData.Length);

            m_faceLen = 0;

            if (m_IsUpdate == true)
            {
                //여기 들어온것은 얼굴데이터가 있는것임
            }

            return true;
        }

        private int GetAuthType(USER_PROPERTY UserProperty)
        {
            int AuthType = 0;

            byte vtype = 0x00;
            vtype |= (byte)((UserProperty.operation ? 1 : 0) << 5);
            vtype |= (byte)((UserProperty.cardid ? 1 : 0) << 4);
            vtype |= (byte)((UserProperty.card ? 1 : 0) << 3);
            vtype |= (byte)((UserProperty.password ? 1 : 0) << 2);
            vtype |= (byte)((UserProperty.fpcard ? 1 : 0) << 1);
            vtype |= (byte)((UserProperty.finger ? 1 : 0) << 0);

            switch (vtype)
            {
                case 1: // FP
                    AuthType = 0;
                    break;
                case 2: // FPCard
                    AuthType = 1;
                    break;
                case 4: // PW
                    AuthType = 2;
                    break;
                case 8: // Card
                    AuthType = 3;
                    break;
                case 9: // Card or FP
                    AuthType = 4;
                    break;
                case 41: // Card and FP
                    AuthType = 5;
                    break;
                case 12: // Card or PW
                    AuthType = 6;
                    break;
                case 44: // Card and PW
                    AuthType = 7;
                    break;
                case 17: // (ID and FP) or (Card and FP)
                    AuthType = 8;
                    break;
                case 20: // (ID and PW) or (Card and PW)
                    AuthType = 9;
                    break;
                case 37:
                    AuthType = 10;
                    break;
                case 5: // FP and PW
                    AuthType = 11;
                    break;
                case 45: // Car and PW and FP
                    AuthType = 12;
                    break;
                default:
                    AuthType = 12;
                    break;

            }
            return AuthType;
        }

        private string GetAuthTypeString(int AuthType)
        {
            switch (AuthType)
            {
                case 0:
                    return Global.AUTHTYPE_01_FP;
                case 1:
                    return Global.AUTHTYPE_02_FP_CARD;
                case 2:
                    return Global.AUTHTYPE_03_PW;
                case 3:
                    return Global.AUTHTYPE_04_CD;
                case 4:
                    return Global.AUTHTYPE_05_CD_OR_FP;
                case 5:
                    return Global.AUTHTYPE_06_CD_AND_FP;
                case 6:
                    return Global.AUTHTYPE_07_CD_OR_PW;
                case 7:
                    return Global.AUTHTYPE_08_CD_AND_PW;
                case 8:
                    return Global.AUTHTYPE_09_ID_OR_CD_AND_FP;
                case 9:
                    return Global.AUTHTYPE_10_ID_OR_CD_AND_PW;
                case 10:
                    return Global.AUTHTYPE_11_FP_AND_PW;
                case 11:
                    return Global.AUTHTYPE_12_FP_OR_PW;
                case 12:
                    return Global.AUTHTYPE_13_CD_AND_PW_AND_FP;
                case 13:
                    return Global.AUTHTYPE_14_FA;
                case 14:
                    return Global.AUTHTYPE_15_FA_OR_PW;
                case 15:
                    return Global.AUTHTYPE_16_CD_OR_FA;
                case 16:
                    return Global.AUTHTYPE_17_FP_OR_FA;
                case 17:
                    return Global.AUTHTYPE_18_CD_OR_FP_OR_FA;
                case 18:
                    return Global.AUTHTYPE_19_CD_AND_FA;
                case 19:
                    return Global.AUTHTYPE_20_ID_FA_OR_CD_FA;
                case 20:
                    return Global.AUTHTYPE_21_FP_AND_FA;
                case 21:
                    return Global.AUTHTYPE_22_FA_AND_PW;
                case 22:
                    return Global.AUTHTYPE_23_CD_AND_FP_AND_FA;
                case 23:
                    return Global.AUTHTYPE_24_CD_AND_FA_AND_PW;
                case 24:
                    return Global.AUTHTYPE_25_FP_AND_FA_AND_PW;
                case 25:
                    return Global.AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW;
            }
            return "";
        }

        private bool ProcessExtraData(byte[] pExtraData, int ExtraDataLen, ref string retMsg)
        {
            byte bDataType = 0x00;
            int Index = 0;
            int Pos = 0;
            uint dwRet = 0;

            UCBioAPI.Type.FIR_TEXTENCODE TextFIR;
            UCBioAPI.Type.HFIR hFIR = null;
            UCBioAPI.Export.EXPORT_DATA ExportData = new UCBioAPI.Export.EXPORT_DATA();

            FACE_DATA fd = new FACE_DATA();
            IRIS_DATA irisd = new IRIS_DATA();

            m_nCardCount = 0;
            m_nFPCount = 0;
            m_nFaceCount = 0;
            m_nIrisCount = 0;

            Array.Clear(d_textfir, 0, d_textfir.Length);

            //l_iswidechar = 4;//sizeof(LONG);
            l_textfir = 0;
            l_picture = 0;

            // VoIP 데이터 초기화. 2013.10.230이재우 
            d_voipused = 0;
            d_dooropen = 0;
            d_autoanswer = 0;
            Array.Clear(d_ringcount, 0, d_ringcount.Length);
            for (int i = 0; i < d_loginid.Length; i++)
            {
                Array.Clear(d_loginid[i], 0, d_loginid[i].Length);
            }
            for (int i = 0; i < d_sipaddr.Length; i++)
            {
                Array.Clear(d_sipaddr[i], 0, d_sipaddr[i].Length);
            }

            Array.Clear(d_enablemeta, 0, d_enablemeta.Length);
            Array.Clear(d_face, 0, d_face.Length);
            Array.Clear(d_DuressFinger, 0, d_DuressFinger.Length);

            //mobilekey 초기화
            Array.Clear(d_countrycode, 0, d_countrycode.Length);
            Array.Clear(d_mobilephone, 0, d_mobilephone.Length);
            d_issuecount = 0;
            Array.Clear(d_uuid, 0, d_uuid.Length);
            d_keytype = 1;

            l_face = 0;
            l_iris = 0;
            //l_DuressFinger = 0;

            //	if(m_UserInfo.Property.finger == 1 || m_UserInfo.Property.card == 1)
            //	{
            Index += Marshal.SizeOf(new PK_USER_INFO());

            UCBioAPI.Type.TEMPLATE_TYPE templateType;
            if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
            else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
            else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
            else
                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)
            ExportData.TemplateType = (uint)templateType;

            int TemplateSize = (int)ExportData.TemplateType; // 2017.12.26 이재우 추가

            //ExportData.Length = sizeof(UCBioAPI_EXPORT_DATA);
            ExportData.FingerInfo = new UCBioAPI.Export.FINGER_BLOCK[SIZE.MAX_FINGER];//(UCBioAPI_FINGER_BLOCK*)malloc(ExportData.FingerInfo, MAX_FINGER*sizeof(UCBioAPI_FINGER_BLOCK));

            // 얼굴 데이터 구조체 생성
            fd.Length = Marshal.SizeOf(new FACE_DATA());
            fd.FaceInfo = new FACE_BLOCK[SIZE.MAX_FACE];
            fd.FaceNumber = 0;

            irisd.Length = Marshal.SizeOf(irisd);
            irisd.IrisInfo = new IRIS_BLOCK[SIZE.MAX_IRIS];
            irisd.IrisNumber = 0;

            while (ExtraDataLen > Index)
            {
                short DataLen = 0;
                if (ExtraDataLen < 3) break;
                bDataType = pExtraData[Pos]; Pos++;

                Common.memcpy(ref DataLen, pExtraData, Pos); Pos += 2;
                if (ExtraDataLen < DataLen + 3) break;


                if (bDataType == 0x01)
                {
                    // 지문
                    ExportData.FingerNum++;
                    ExportData.SamplesPerFinger = 2;
                    //ExportData.FingerInfo = (UCBioAPI_FINGER_BLOCK*)realloc(ExportData.FingerInfo, ExportData.FingerNum*sizeof(UCBioAPI_FINGER_BLOCK));
                    //ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
                    ExportData.FingerInfo[m_nFPCount].FingerID = ExportData.FingerNum;
                    ExportData.FingerInfo[m_nFPCount].Template = new UCBioAPI.Export.TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
                    //ExportData.FingerInfo[m_nFPCount].Template[0].Length = 400;
                    ExportData.FingerInfo[m_nFPCount].Template[0].Data = new byte[TemplateSize];
                    //ExportData.FingerInfo[m_nFPCount].Template[1].Length = 400;
                    ExportData.FingerInfo[m_nFPCount].Template[1].Data = new byte[TemplateSize];
                    Common.memcpy(ExportData.FingerInfo[m_nFPCount].Template[0].Data, 0, pExtraData, Pos, TemplateSize);
                    Common.memcpy(ExportData.FingerInfo[m_nFPCount].Template[1].Data, 0, pExtraData, Pos + TemplateSize, TemplateSize);
                    m_nFPCount++;
                }
                else if (bDataType == 0x06) // 지문 정보 자료
                {
                    // 지문정보(type:1, finger:1, 지문종류:1, dummy:1, fpdata(n)
                    ExportData.FingerNum++;
                    ExportData.SamplesPerFinger = 2;
                    //ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
                    ExportData.FingerInfo[m_nFPCount].FingerID = pExtraData[Pos + 1];
                    if (ExportData.FingerInfo[m_nFPCount].FingerID > 0) d_DuressFinger[ExportData.FingerInfo[m_nFPCount].FingerID - 1] = pExtraData[Pos + 2];
                    ExportData.FingerInfo[m_nFPCount].Template = new UCBioAPI.Export.TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
                    //ExportData.FingerInfo[m_nFPCount].Template[0].Length = 400;
                    ExportData.FingerInfo[m_nFPCount].Template[0].Data = new byte[TemplateSize];
                    //ExportData.FingerInfo[m_nFPCount].Template[1].Length = 400;
                    ExportData.FingerInfo[m_nFPCount].Template[1].Data = new byte[TemplateSize];
                    Common.memcpy(ExportData.FingerInfo[m_nFPCount].Template[0].Data, 0, pExtraData, Pos + 4, TemplateSize);
                    Common.memcpy(ExportData.FingerInfo[m_nFPCount].Template[1].Data, 0, pExtraData, Pos + TemplateSize + 4, TemplateSize);

                    if (chkCheckDupleFP.Checked)
                    {
                        retMsg = "";
                        if (!IsSameFingerInFIR(ExportData.FingerInfo[m_nFPCount], templateType, ref retMsg))
                        {
                            return false;
                        }
                    }

                    m_nFPCount++;

                }
                else if (bDataType == 0x02)
                {
                    // 카드				
                    Array.Clear(m_szCardNumber[m_nCardCount], 0, m_szCardNumber[m_nCardCount].Length);
                    Common.memcpy(m_szCardNumber[m_nCardCount], 0, pExtraData, Pos, DataLen > SIZE.CARDNUM ? SIZE.CARDNUM : DataLen);
                    m_nCardCount++;
                }
                else if (bDataType == 0x03)
                {
                    // 사진
                    Array.Clear(d_picture, 0, d_picture.Length);
                    Common.memcpy(d_picture, 0, pExtraData, Pos, DataLen > SIZE.PICTURE_BUFF ? SIZE.PICTURE_BUFF : DataLen);
                    l_picture = DataLen;
                }
                else if (bDataType == 0x04)
                {
                    Array.Clear(d_userMsg, 0, d_userMsg.Length);
                    Common.memcpy(d_userMsg, 0, pExtraData, Pos, DataLen > SIZE.MESSAGE ? SIZE.MESSAGE : DataLen);
                    l_userMsg = DataLen;
                }
                else if (bDataType == 0x07)	//Voip 정보자료
                {
                    VOIPDATA_USER_DATA voipdata_user_data = new VOIPDATA_USER_DATA();
                    byte[] voipUsrDataArr = new byte[Marshal.SizeOf(voipdata_user_data)];
                    Common.memcpy(voipUsrDataArr, 0, pExtraData, Pos, Marshal.SizeOf(voipdata_user_data));
                    DataManager.ByteToStruct(voipUsrDataArr, voipdata_user_data);
                    //memcpy(&voipdata_user_data, &pExtraData[Pos], sizeof(VOIPDATA_USER_DATA));

                    if ((voipdata_user_data.user_info.property_permission & Global.VOIPDATA_PERMISSION_FLAG_ENABLE) != 0)
                        d_voipused = 1;
                    else
                        d_voipused = 0;

                    if ((voipdata_user_data.user_info.property_permission & Global.VOIPDATA_PERMISSION_FLAG_AUTOANSWER) != 0)
                        d_autoanswer = 1;
                    else
                        d_autoanswer = 0;

                    if ((voipdata_user_data.user_info.property_permission & Global.VOIPDATA_PERMISSION_FLAG_DOOROPEN) != 0)
                        d_dooropen = 1;
                    else
                        d_dooropen = 0;

                    for (int i = 0; i < 2; i++)
                    {
                        //    Array.Clear(d_loginid[i], 0, d_loginid[i].Length);
                        //    Array.Clear(d_sipaddr[i], 0, d_sipaddr[i].Length);

                        d_loginid[i] = new byte[20];
                        d_sipaddr[i] = new byte[36];

                        d_enablemeta[i] = (i == 0 ? voipdata_user_data.user_info.addr1_meta[0] : voipdata_user_data.user_info.addr2_meta[0]);
                        d_ringcount[i] = (i == 0 ? voipdata_user_data.user_info.addr1_meta[1] : voipdata_user_data.user_info.addr2_meta[1]);
                        Common.memcpy(d_loginid[i], 0, i == 0 ? voipdata_user_data.user_info.addr1_logon_id : voipdata_user_data.user_info.addr2_logon_id, 0, voipdata_user_data.user_info.addr2_logon_id.Length);
                        Common.memcpy(d_sipaddr[i], 0, i == 0 ? voipdata_user_data.user_info.addr1_sip_addr : voipdata_user_data.user_info.addr2_sip_addr, 0, voipdata_user_data.user_info.addr2_sip_addr.Length);
                    }
                }
                else if (bDataType == 0x08)	//Face 정보자료
                {
                    fd.FaceNumber++;
                    //fd.FaceInfo[m_nFaceCount].Length = sizeof(FACE_BLOCK);
                    fd.FaceInfo[m_nFaceCount] = new FACE_BLOCK();
                    fd.FaceInfo[m_nFaceCount].Data = new byte[DataLen];
                    fd.FaceInfo[m_nFaceCount].Length = DataLen;
                    Common.memcpy(fd.FaceInfo[m_nFaceCount].Data, 0, pExtraData, Pos, DataLen);

                    m_nFaceCount++;
                }
                else if (bDataType == 0x0A)	//홍채 정보자료
                {
                    irisd.IrisNumber++;
                    irisd.IrisInfo[m_nIrisCount] = new IRIS_BLOCK();
                    irisd.IrisInfo[m_nIrisCount].Data = new byte[DataLen];
                    irisd.IrisInfo[m_nIrisCount].Length = DataLen;
                    Common.memcpy(irisd.IrisInfo[m_nIrisCount].Data, 0, pExtraData, Pos, DataLen);

                    m_nIrisCount++;

                }
                else if (bDataType == 0x0B)  //Mobilekey
                {
                    PK_MKEY_INFO mkey_info = new PK_MKEY_INFO();
                    byte[] tmpArr = new byte[Marshal.SizeOf(mkey_info)];
                    Common.memcpy(tmpArr, 0, pExtraData, Pos, Marshal.SizeOf(mkey_info));
                    DataManager.ByteToStruct(tmpArr, mkey_info);
                    Common.memcpy(d_countrycode, 0, mkey_info.phone_info.countrycode, 0, SIZE.COUNTRYCODE);
                    Common.memcpy(d_mobilephone, 0, mkey_info.phone_info.phonenumber, 0, SIZE.MOBILEPHONE);
                    d_issuecount = mkey_info.issuecount;
                    Common.memcpy(d_uuid, 0, mkey_info.uuid, 0, SIZE.UUID);
                    d_keytype = 1;
                }

                Pos += DataLen;
                Index += DataLen + 3;
            }

            if (m_nFPCount > 0)
            {
                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                dwRet = export.ImportDataToFIR(ExportData, UCBioAPI.Type.FIR_PURPOSE.ENROLL, out hFIR);
                if (dwRet == UCBioAPI.Error.NONE)
                {
                    dwRet = Global.ucBioAPI.GetTextFIRFromHandle(hFIR, out TextFIR, false);
                    if (dwRet != UCBioAPI.Error.NONE)
                    {
                        retMsg = "Fail GetTextFIRFromHandle()";
                        return false;
                    }
                }
                else
                {
                    retMsg = "Fail ImportDataToFIR()";
                    return false;
                }

                ExportData.FingerInfo = null;

                d_textfir = Common.GetBytes(TextFIR.TextFIR);
                l_textfir = d_textfir.Length;
                d_iswidechar = TextFIR.IsWideChar ? 1 : 0;
                
            }

            if (m_nFaceCount > 0)
            {
                // DB Record Format = Total Length(4) + Face Type(4) + Face Count(4) + Data(n)
                // Data Format = Length(4) + Reserved(4) + fd(n)
                int idx = 4;
                Common.memcpy(d_face, idx, fd.FaceType, 0, 4); idx += 4;
                Common.memcpy(d_face, idx, fd.FaceNumber, 0, 4); idx += 4;
                for (int i = 0; i < fd.FaceNumber; i++)
                {
                    Common.memcpy(d_face, idx, fd.FaceInfo[i].Length, 0, 4); idx += 4;
                    idx += 4; // Reserved
                    Common.memcpy(d_face, idx, fd.FaceInfo[i].Data, 0, fd.FaceInfo[i].Length); idx += fd.FaceInfo[i].Length;
                }
                Common.memcpy(d_face, 0, idx);
                l_face = idx;

                fd.FaceInfo = null;
            }

            if (m_nIrisCount > 0)
            {
                // DB Record Format = Total Length(4) + Iris Type(4) + Iris Count(4) + Data(n)
                // Data Format = Length(4) + Reserved(4) + Iris Data(n)
                int idx = 4;
                Common.memcpy(d_iris, idx, irisd.IrisType, 0, 4); idx += 4;
                Common.memcpy(d_iris, idx, irisd.IrisNumber, 0, 4); idx += 4;
                for (int i = 0; i < irisd.IrisNumber; i++)
                {
                    Common.memcpy(d_iris, idx, irisd.IrisInfo[i].Length, 0, 4); idx += 4;
                    idx += 4; // Reserved
                    Common.memcpy(d_iris, idx, irisd.IrisInfo[i].Data, 0, irisd.IrisInfo[i].Length); idx += irisd.IrisInfo[i].Length;
                }
                Common.memcpy(d_iris, 0, idx);
                l_iris = idx;

                irisd.IrisInfo = null;
            }
   
            if (m_IsUpdate == true)
            {
                if (m_UserInfo.User_Property().operation == true)
                {
                    // AND
                    if (m_UserInfo.User_Property().finger)
                    {
                        if (l_textfir == 0) return false;
                    }

                    if (m_UserInfo.User_Property().card || m_UserInfo.User_Property().cardid)
                    {
                        if (m_nCardCount == 0) return false;
                    }

                }
                else
                {
                    // OR
                    if (m_UserInfo.User_Property().finger)
                    {
                        if (l_textfir > 0) return true;
                    }

                    if (m_UserInfo.User_Property().card || m_UserInfo.User_Property().cardid)
                    {
                        if (m_nCardCount > 0) return true;
                    }

                    if (m_UserInfo.User_Property().password) return true;
                    if (m_UserInfo.AuthTypeEx > 13) return true;           

                    //MobileKey
                    if (m_UserInfo.User_PropertyEx().mobilekey)
                    {
                        return true;
                    }

                    retMsg = "No authentication data";
                    return false;
                }
            }
            return true;
        }

        byte AddUserInfo()
        {
            byte retVal = 0;

            d_id = m_UserInfo.UserID;

            if (m_UserInfo.User_Property().identify == true) d_identify = 1;
            else d_identify = 0;

            if (m_UserInfo.Access_Flag().Face1toN == true) d_Face1toN = 1;
            else d_Face1toN = 0;

            if (m_UserInfo.Access_Flag().Iris1toN == true) d_Iris1toN = 1;
            else d_Iris1toN = 0;

            if (m_UserInfo.User_Property().operation && m_UserInfo.User_Property().card && m_UserInfo.User_Property().finger) d_identify = 0;  //by cider, RQA 요청

            byte vtype = 0x00;
            vtype |= (byte)((m_UserInfo.User_Property().operation ? 1 : 0) << 5);
            vtype |= (byte)((m_UserInfo.User_Property().cardid ? 1 : 0) << 4);
            vtype |= (byte)((m_UserInfo.User_Property().card ? 1 : 0) << 3);
            vtype |= (byte)((m_UserInfo.User_Property().password ? 1 : 0) << 2);
            vtype |= (byte)((m_UserInfo.User_Property().fpcard ? 1 : 0) << 1);
            vtype |= (byte)((m_UserInfo.User_Property().finger ? 1 : 0) << 0);

#if true    //hwang: 20150727
            if (m_UserInfo.AuthTypeEx > 13 && m_UserInfo.AuthTypeEx <= 26)
            {
                USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
                up_ex.face = true;
                m_UserInfo.User_PropertyEx(up_ex);
            }
            
            d_authvalue = m_UserInfo.Property;
            d_authvalue += m_UserInfo.Property_Ex << 8;

#else
            d_accesstype = GetAuthType(m_UserInfo.User_Property());
#endif


#if _AC7000

#if true    //hwang: 20150727
#else
            if (m_UserInfo.AuthTypeEx > 0) d_accesstype = m_UserInfo.AuthTypeEx - 1;
#endif

#endif

            Array.Clear(d_name, 0, d_name.Length);
            Common.memcpy(d_name, 0, m_UserInfo.UserName, 0, SIZE.TUSERNAME); l_name = SIZE.TUSERNAME;
            Array.Clear(d_unique, 0, d_unique.Length);
            Common.memcpy(d_unique, 0, m_UserInfo.Unique, 0, SIZE.UNIQUEID); //l_unique = SIZE.UNIQUEID;            
            d_type = 0; //l_type = 4;
            string strRegDate = DateTime.Now.ToString("yyyyMMddHHmmss");
            d_regdate = Common.GetBytes(strRegDate);
            l_regdate = d_regdate.Length;
            d_optdatelimit = m_UserInfo.OptDateLimit; //l_optdatelimit = 4;
            if (d_optdatelimit == 0)
            {
                strRegDate = DateTime.Now.ToString("yyyyMMddyyyyMMdd");
                d_datelimit = Common.GetBytes(strRegDate);
                l_datelimit = d_datelimit.Length;
            }
            else
            {
                short StartYear = 0, EndYear = 0;
                Common.memcpy(ref StartYear, m_UserInfo.StartDate, 0);
                Common.memcpy(ref EndYear, m_UserInfo.EndDate, 0);
                string strDateLimit = string.Format("{0:d4}{1:d2}{2:d2}{3:d4}{4:d2}{5:d2}", StartYear, m_UserInfo.StartDate[2], m_UserInfo.StartDate[3], EndYear, m_UserInfo.EndDate[2], m_UserInfo.EndDate[3]);
                d_datelimit = Common.GetBytes(strDateLimit);
                l_datelimit = d_datelimit.Length;
            }
            d_passbackstatus = Common.GetBytes(Global.NONE_DEFINED);
            l_passbackstatus = d_passbackstatus.Length;

            Array.Clear(d_password, 0, d_password.Length);

            //if(m_UserInfo.Property.password == 1) 
            //if(m_IsUpdate == TRUE) // 수정 by 이재우 2014.07.21
            {
                /*
                CString strQ;
                strQ.Format("where L_ID=%d", m_UserInfo.UserID);
                retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQ,
                    "C_Password", UDBClient.DefColType.COL_LONG, &nCount, sizeof LONG, &dwLen);
                */
                byte[] szPassword = new byte[SIZE.PASSWORD];
                Common.memcpy(szPassword, 0, m_UserInfo.Password, 0, SIZE.PASSWORD);
                if (szPassword.Length > 0)
                {
                    Common.memcpy(d_password, 0, m_UserInfo.Password, 0, SIZE.PASSWORD);

                    //l_password = SIZE.PASSWORD;
                }
                else
                {
                    //l_password = 0; // 서버 데이터 보존
                }
            }
            //else
            //{
            //	l_password = 0;
            //}
            d_verifylevel = m_UserInfo.SecuLevel.GetVerify(); //l_verifylevel = 4;
            d_accessgroup = Common.GetBytes(Global.NONE_DEFINED);
            l_accessgroup = d_accessgroup.Length;
            if (m_UserInfo.AccessGroup[0] != 0)
            {
                Common.memcpy(d_accessgroup, 0, m_UserInfo.AccessGroup, 0, SIZE.CODE4);
            }

            d_isnotice = 0;
            l_isnotice = 4;
            d_notice = Common.GetBytes("");
            l_notice = 0;

            d_Partition = m_UserInfo.Partition;

            string strName = Common.GetString(d_name, 0, SIZE.TUSERNAME);
            l_name = Common.GetLength(strName);
            string strUnique = Common.GetString(d_unique, 0, SIZE.UNIQUEID);
            l_unique = Common.GetLength(strUnique);
            string strPwd = Common.GetString(d_password, 0, SIZE.PASSWORD);
            l_password = Common.GetLength(strPwd);

            ACCESS_FLAG accessFlag = m_UserInfo.Access_Flag();  // 2018.1.8 이재우 추가
            d_blacklist = Convert.ToInt32(accessFlag.blacklist);

            //모바일카드 
            string strCountryCode = Common.GetString(d_countrycode, 0, SIZE.COUNTRYCODE);
            l_countrycode = Common.GetLength(strCountryCode);
            string strMobilePhone = Common.GetString(d_mobilephone, 0, SIZE.MOBILEPHONE);
            l_mobilephone = Common.GetLength(strMobilePhone);

            // 모바일 카드 or 작업 181102 otk
            if(strCountryCode.Length > 0)
            {
                USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
                up_ex.mobilekey = true;
                m_UserInfo.User_PropertyEx(up_ex);
            }

            //~모바일카드

            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
            {
                // Name 암호화      
                byte[] tmpArr = new byte[65];
                unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strName);
                d_name = (byte[])tmpArr.Clone();
                l_name = 64;
                // UNIQE 암호화      
                Array.Clear(tmpArr, 0, tmpArr.Length);
                unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strUnique);
                d_unique = (byte[])tmpArr.Clone();
                l_unique = 64;
                // 단말기 비밀번호 암호화      
                Array.Clear(tmpArr, 0, tmpArr.Length);
                unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strPwd);
                d_password = (byte[])tmpArr.Clone();
                l_password = 64;
            }

            if (m_IsUpdate == true)
            {
                string strWhere;
                strWhere = string.Format("where L_ID = {0}", d_id);

                if (strName.Length == 0)
                {
                    // 단말기의 사용자 이름이 NULL인경우 서버의 정보로 설정한다. 이재우-2014-09-30                    
                    User usr = SystemConfig.UserInfo.GetUser(d_id);
                    string strUserName = usr != null ? usr.Name : "";
                    byte[] tmpName = Common.GetBytes(strUserName);
                    Common.memcpy(d_name, 0, tmpName, 0, tmpName.Length > SIZE.NAME ? SIZE.NAME : tmpName.Length);
                    l_name = d_name.Length;
                }

                if (strPwd.Length == 0)
                {
                    // 서버 비밀번호 유지
                    retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 12, strWhere,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, l_name,
                                "C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length,
#if true    //hwang
 "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, 4,
#else
                                "L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, 4,
#endif
 "L_Identify", UDBClient.DefColType.COL_LONG, d_identify, 4,
                                "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, 4,
                                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length,
                                "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, l_passbackstatus,
                                "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, 4,
                                "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, 4,
                                "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, 4,
                                "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_DuressFinger, d_DuressFinger.Length,
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4
                        //"C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_userMsg, l_userMsg
                                );
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[U:tUser] Fail to Update User Data.!!!");
                        return retVal;
                    }


                }
                else
                {

                    retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 13, strWhere,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, l_name,
                                "C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length,
#if true    //hwang
 "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, 4,
#else
                                "L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, 4,
#endif
 "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, l_password,
                                "L_Identify", UDBClient.DefColType.COL_LONG, d_identify, 4,
                                "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, 4,
                                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length,
                                "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, l_passbackstatus,
                                "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, 4,
                                "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, 4,
                                "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, 4,
                                "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_DuressFinger, d_DuressFinger.Length,
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4
                                );
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[U:tUser] Fail to Update User Data.!!!");
                        return retVal;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    // 메모리 업데이트
                    User upUser = SystemConfig.UserInfo.GetUser(d_id);
                    upUser.Name = Common.GetString(d_name);
                    upUser.RegDate = Common.GetString(d_regdate);
                    upUser.AuthValue = d_authvalue;
                    upUser.Identify = d_identify;
                    if (strPwd.Length > 0)
                        upUser.Password = strPwd;
                    upUser.VerifyLevel = d_verifylevel;
                    upUser.AccessGroup = Common.GetString(d_accessgroup);
                    upUser.PassbackStatus = Common.GetString(d_passbackstatus);
                    upUser.Partition = d_Partition;
                    upUser.FaceIdentify = d_Face1toN;
                    upUser.IrisIdentify = d_Iris1toN;
                    upUser.DuressFinger = (byte[])d_DuressFinger.Clone();
                    SystemConfig.UserInfo.Update(upUser);
                }

                //MobileKey


                if (Common.GetLength(Common.GetString(d_mobilephone)) > 0)
                {
                    // 사용자 업로드 시 모바일 카드가 없는 단말기에서 사용자 upload 시 폰번호를 강제로 지우는 현상 수정 181102 otk
                    string str;
                    str = string.Format("where L_UID = {0}", d_id);
                    retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", str);


                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                        "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, 4,
                        "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, l_countrycode,
                        "L_IssueCount", UDBClient.DefColType.COL_LONG, d_issuecount, 4,
                        "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, l_mobilephone,
                        "B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[W:iUserMobileKey] Fail to write UserMobileKey Data.!!!");
                    }
                }
            }
            else
            {
                // 사용자 정보 등록
                retVal = SocketManager.UDBClient.dbRecordWrite("tUser", 21,
                            "L_ID", UDBClient.DefColType.COL_LONG, d_id, 4,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, l_name,
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, l_unique,
                            "L_Type", UDBClient.DefColType.COL_LONG, d_type, 4,
                            "C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, d_regdate.Length,
                            "L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, 4,
                            "C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, d_datelimit.Length,
#if true
 "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, 4,
#else
                            "L_AccessType", UDBClient.DefColType.COL_LONG, d_accesstype, 4,
#endif
 "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, l_password,
                            "L_Identify", UDBClient.DefColType.COL_LONG, d_identify, 4,
                            "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, 4,
                            "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length,
                            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, l_passbackstatus,
                            "L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, l_isnotice,
                            "C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, l_notice,
                            "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, 4,
                            "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, 4,
                            "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, 4,
                            "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_DuressFinger, d_DuressFinger.Length,
                            "C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_userMsg, l_userMsg,
                            "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4
                            );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:tUser] Fail to write User Data.!!!");
                    return retVal;
                }

                //MobileKey
                string str;
                str = string.Format("where L_UID = {0}", d_id);
                retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", str);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[D:iUserMobileKey] Fail to Delete UserMobileKey Data.!!!");
                }

                if (Common.GetLength(Common.GetString(d_mobilephone)) > 0)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                        "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, 4,
                        "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, l_countrycode,
                        "L_IssueCount", UDBClient.DefColType.COL_LONG, d_issuecount, 4,
                        "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, l_mobilephone,
                        "B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[W:tUser] Fail to Write UserMobileKey Data.!!!");
                    }
                }
            }

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                //SocketManager.UDBClient.ErrorMessage("[W:tUser] Fail to Regist Employe");
            }
            else
            {
                // 사진 저장
                if (l_picture > 0)
                {
                    string strWhere;
                    byte[] temp = new byte[4];
                    byte[] Len = new byte[4];
                    strWhere = string.Format("where L_UID = {0}", d_id);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserPicture", 1, strWhere,
                                "L_UID", UDBClient.DefColType.COL_LONG, temp, 4, Len);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {

                        retVal = SocketManager.UDBClient.dbRecordUpdate("iUserPicture", 1, strWhere,
                                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, l_picture);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[U:iUserPicture] Fail to Update UserPicture Data.!!!");
                        }
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, l_picture);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[W:iUserPicture] Fail to Write UserPicture Data.!!!");
                        }
                    }
                    else
                    {
                        lsvUser.Items[m_UserCheckedIndex].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        log.Error("[R:iUserPicture] Fail to Read UserPicture Data.!!!");

                    }
                }

                // 관리자 등록
                if (m_UserInfo.User_Property().admin == true)
                {
                    string strWhere;
                    byte[] UserID = new byte[4];
                    byte[] Len = new byte[4];
                    strWhere = string.Format("where L_TID={0} and L_UID = {1}", m_TerminalID, d_id);

                    uint ret = SocketManager.UDBClient.dbRecordRead("iTerminalAdmin", 1, strWhere,
                        "L_TID", UDBClient.DefColType.COL_LONG, UserID, 4, Len);
                    if (ret == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iTerminalAdmin", 2,
                                    "L_TID", UDBClient.DefColType.COL_LONG, m_TerminalID, 4,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[W:iTerminalAdmin] Fail to Write TerminalAdmin Data.!!!");
                        }
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[R:iTerminalAdmin] Fail to Read TerminalAdmin Data.!!!");
                    }
                }
            }

            return retVal;
        }

        byte AddEmployeInfo()
        {
            if (m_IsUpdate == true)
                return (byte)UDBClient.DefRsp.RSP_OK;

            byte retVal = 0;

            d_office = Common.GetBytes(Global.NONE_DEFINED);
            l_office = d_office.Length;
            d_post = Common.GetBytes(Global.NONE_DEFINED);
            l_post = d_post.Length;
            d_staff = Common.GetBytes(Global.NONE_DEFINED);
            l_staff = d_staff.Length;
            if (m_UserInfo.User_Property().admin)
            {
                d_authority = Common.GetBytes("2000");
                l_authority = d_authority.Length;
            }
            else
            {
                d_authority = Common.GetBytes(Global.NONE_DEFINED);
                l_authority = d_authority.Length;
            }
            d_work = Common.GetBytes(Global.NONE_DEFINED);
            l_work = d_work.Length;
            d_meal = Common.GetBytes(Global.NONE_DEFINED);
            l_meal = d_meal.Length;
            d_money = Common.GetBytes(Global.NONE_DEFINED);
            l_money = d_money.Length;
            d_phone = Common.GetBytes("");
            l_phone = d_phone.Length;
            d_email = Common.GetBytes("");
            l_email = d_email.Length;
            d_address = Common.GetBytes("");
            l_address = d_address.Length;
            d_remark = Common.GetBytes("");
            l_remark = d_remark.Length;

            // 사원정보 등록
            retVal = SocketManager.UDBClient.dbRecordWrite("tEmploye", 12,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                        "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, l_office,
                        "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, l_post,
                        "C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, l_staff,
                        "C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, l_authority,
                        "C_Work", UDBClient.DefColType.COL_CHAR, d_work, l_work,
                        "C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, l_meal,
                        "C_Money", UDBClient.DefColType.COL_CHAR, d_money, l_money,
                        "C_Phone", UDBClient.DefColType.COL_VCHAR, d_phone, l_phone,
                        "C_Email", UDBClient.DefColType.COL_VCHAR, d_email, l_email,
                        "C_Address", UDBClient.DefColType.COL_VCHAR, d_address, l_address,
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, l_remark);

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:tEmploye] Fail to Regist Employe");
            }

            return retVal;
        }

        byte AddCardInfo()
        {
            byte retVal = (byte)UDBClient.DefRsp.RSP_OK;

            if (m_IsUpdate == true)
            {
                //		if(!m_UserInfo.Property.card && !m_UserInfo.Property.cardid) return (byte)UDBClient.DefRsp.RSP_OK;
                string strWhere;
                strWhere = string.Format("where L_UID={0}", d_id);
                if (m_nCardCount > 0)
                    SocketManager.UDBClient.dbRecordDelete("iUserCard", strWhere);
                //SystemConfig.UserCardInfo.Remove(d_id);
            }

            for (int i = 0; i < m_nCardCount; i++)
            {
                d_cardnum = m_szCardNumber[i];
                l_cardnum = d_cardnum.Length;

                string strCard = Common.GetString(d_cardnum).Replace("\0", "");

                if (Common.GetString(d_cardnum).Length > 0)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserCard", 2,
                        "C_CardNum", UDBClient.DefColType.COL_VCHAR, strCard, Common.GetLength(strCard),
                        //"C_CardNum", UDBClient.DefColType.COL_VCHAR, d_cardnum, l_cardnum,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[W:iUserCard] Fail to write UserCard Data.!!!");
                        return retVal;
                    }
                }
                //SystemConfig.UserCardInfo.Add(new UserCard() { ID = d_id, CardNum = strCard });
            }

            return retVal;
        }

        byte AddFingerInfo()
        {
            byte retVal = 0;

            if (m_IsUpdate == true)
            {
                //		if(!m_UserInfo.Property.finger) return (byte)UDBClient.DefRsp.RSP_OK;
                string strWhere;
                strWhere = string.Format("where L_UID={0}", d_id);
                if (Common.GetString(d_textfir).Length > 0)
                    SocketManager.UDBClient.dbRecordDelete("iUserFinger", strWhere);
            }
            // 지문 정보 등록
            l_textfir = d_textfir.Length;
            if (Common.GetString(d_textfir).Length > 0)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                            "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                            "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, l_textfir);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iUserFinger] Fail to write UserFinger Data.!!!");
                }
            }

            return retVal;
        }

        byte AddFaceInfo()
        {
            byte retVal = 0;

            if (m_IsUpdate == true)
            {
                //		if(!m_UserInfo.Property.finger) return (byte)UDBClient.DefRsp.RSP_OK;
                string strWhere;
                strWhere = string.Format("where L_UID={0}", d_id);
                if (l_face > 0)
                    SocketManager.UDBClient.dbRecordDelete("iUserFace", strWhere);
            }

            if (l_face > 0)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iUserFace", 2,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                            "B_Face", UDBClient.DefColType.COL_LVBINARY, d_face, l_face);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iUserFace] Fail to write UserFace Data.!!!");
                }
            }

            return retVal;
        }
        byte AddIrisInfo()
        {
            byte retVal = 0;

            if (m_IsUpdate == true)
            {
                //		if(!m_UserInfo.Property.finger) return (byte)UDBClient.DefRsp.RSP_OK;
                string strWhere;
                strWhere = string.Format("where L_UID={0}", d_id);
                if (l_iris > 0)
                    SocketManager.UDBClient.dbRecordDelete("iUserIris", strWhere);
            }

            if (l_iris > 0)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iUserIris", 2,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                            "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, l_iris);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iUserIris] Fail to write UserIris Data.!!!");
                }
            }

            return retVal;
        }
        private int GetNextCheckedItem(int idx)
        {
            for (int i = idx; i < lsvUser.Items.Count; i++)
            {
                if (lsvUser.Items[i].Checked)
                {
                    return i;
                }
            }
            return -1;
        }

        private void cbbTerminal_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_UserCount = 0;

            if (string.IsNullOrEmpty(cbbTerminal.Text))
            {
                cbbTerminal.SelectedIndex = 0;
            }
            else
            {
                m_TerminalID = Convert.ToInt32(cbbTerminal.Text.Remove(SystemConfig.ServerConfig.tidCipher));
            }

            lsvUser.Items.Clear();
            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRESS_RECALL);
            lblCount.Text = "0";
        }

        private void EnableButton(bool bStauts)
        {
            this.SafeInvoke(l =>
            {
                if (SystemConfig.LogonInfo.auth.Emp_mod)
                {
                    btnDelete.Enabled = bStauts;
                    btnAllDelete.Enabled = bStauts;
                }
                else
                {
                    btnDelete.Enabled = false;
                    btnAllDelete.Enabled = false;
                }

                if (SystemConfig.LogonInfo.auth.Emp_add)
                    btnUpLoad.Enabled = bStauts;
                else
                    btnUpLoad.Enabled = false;

                btnLoad.Enabled = bStauts;
                cbbTerminal.Enabled = bStauts;

            });
        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = m_CmdFlag;
            ph.ErrorCode = Common.GetBytes("1010");
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;

            SocketReceivedInfoEvent sre = new SocketReceivedInfoEvent();
            sre.PacketHeader = ph;
            Client_onSocketReceive(this, sre);
        }

        private void SetVoipInfo(int uid)
        {
            //	if(m_IsUpdate)
            {
                string str;
                str = string.Format("where L_ID = {0}", d_id);
                byte retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 11, str,
                            "L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, 4,
                            "L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, 4,
                            "L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, 4,
                            "L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta[0], 4,
                            "L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount[0], 4,
                            "C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid[0], d_loginid[0].Length,
                            "C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr[0], d_sipaddr[0].Length,
                            "L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta[1], 4,
                            "L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount[1], 4,
                            "C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid[1], d_loginid[1].Length,
                            "C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr[1], d_sipaddr[1].Length);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:tUser] Fail to write Voip Data.!!!");
                }
            }
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)  //RQA Unis_0542
            {
                bool bFind = false;

                for (int idx = 0; idx < lsvUser.Items.Count; idx++) lsvUser.Items[idx].Selected = false;

                for (int idx = 0; idx < lsvUser.Items.Count; idx++)
                {
                    //if (lsvUser.Items[idx].SubItems[1].Text == txtFind.Text.PadLeft(SystemConfig.ServerConfig.uidCipher, '0') || lsvUser.Items[idx].SubItems[2].Text.Trim() == txtFind.Text.Trim())
                    if (lsvUser.Items[idx].SubItems[1].Text.Contains(txtFind.Text) || lsvUser.Items[idx].SubItems[2].Text.Contains(txtFind.Text))
                    {
                        lsvUser.Items[idx].Selected = true;
                        lsvUser.Items[idx != 0 ? idx - 1 : 0].EnsureVisible();
                        lsvUser.Focus();
                        bFind = true;
                        //return;
                    }
                }
                
                if (bFind == false)
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
            }
        }

        private bool IsSameFingerInFIR(UCBioAPI.Export.FINGER_BLOCK tData, UCBioAPI.Type.TEMPLATE_TYPE templateType1, ref string retMsg)
        {
            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch)
            {
                UCBioAPI.Type.INPUT_FIR inFIR = new UCBioAPI.Type.INPUT_FIR();
                UCBioAPI.Type.HFIR hTemplateSour = null; //hFIR
                byte[] templateData = new byte[SIZE.FINGER];

                UCBioAPI.Type.TEMPLATE_TYPE templateSize = 0;
                UCBioAPI.Type.TEMPLATE_TYPE templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                {
                    templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                }
                else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                {
                    templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                }
                else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                {
                    templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                }
                else templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                Common.memcpy(templateData, 0, tData.Template[0].Data, 0, tData.Template[0].Data.Length);
                Common.memcpy(templateData, tData.Template[0].Data.Length, tData.Template[1], 0, tData.Template[1].Data.Length);

                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                uint err = export.TemplateToFIREx(templateData,
                              (uint)templateSize * 2, // 2 개씩 있음(2*templateType)
                               templateType, // UCBioAPI_TEMPLATE_TYPE_SIZE400,
                               UCBioAPI.Type.FIR_PURPOSE.DENTIFY,
                               out hTemplateSour);

                if (err == UCBioAPI.Error.NONE)
                {
                    inFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                    inFIR.InputFIR.FIRinBSP = hTemplateSour;

                }
                else
                {
                    retMsg = "Failed to create checked FIR!";
                    return false;
                }

                SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;

                // 패스트 매칭
                UCBioAPI.FastSearch.FP_INFO fpInfo;
                UCBioAPI.FastSearch.CALLBACK_INFO_0 callinfo = new UCBioAPI.FastSearch.CALLBACK_INFO_0();
                err = Global.BioAPI_fastSearch.Identify(inFIR, (uint)SystemConfig.ServerConfig.FingerPrint.levelSameFp, out fpInfo, callinfo);

                if (err == UCBioAPI.Error.NONE) // 인증 성공
                {
                    if (SystemConfig.ServerConfig.FingerPrint.EnrollUserID != fpInfo.ID) // 자신 ID 아님 ==> 유사지문 or 블랙리스트 지문 체크
                    {
                        // 유사지문자 정보 얻기
                        string str = string.Format("where L_ID = {0}", fpInfo.ID);
                        byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
                        byte[] d_blacklist = new byte[4]; // 기본 사용자
                        byte[] l_blacklist = new byte[4];

                        byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 2, str,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist);

                        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            // 이름
                            byte[] tmpArr = new byte[65];
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                            strName = Common.GetString(tmpArr);
                            strName = strName.Replace("\0", "");
                        }

                        int nBlacklist = BitConverter.ToInt32(d_blacklist, 0);
                        if (SystemConfig.ServerConfig.Gerneral.blacklist != 0 && nBlacklist == 1) // 블랙리스트 지문
                        {
                            str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_BLACKLIST_FPINFO),
                                fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, Common.GetFingerName(fpInfo.FingerID));
                            str = "\n" + str;
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_FP) + str;
                            retMsg = str;
                            return false;
                        }
                        else if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0) // 유사지문 체크
                        {
                            str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_SAMEFP_INFO),
                                fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, Common.GetFingerName(fpInfo.FingerID));
                            str = "\n" + str;
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_EXISTSAMEFP) + str;
                            retMsg = str;
                            return false;
                        }
                    }
                }
                else // 인증 에러
                {
                    retMsg = "Failed to identify FastSearch !";
                    return false;
                }
            }

            return true;
        }

        //private void RequestDuplicateFaceCheck(byte[] buff, int buffSize)
        //{
        //    PACKET_HEADER ph = new PACKET_HEADER();
        //    ph.Start = SocketManager.START_MARK;
        //    ph.Command = (byte)SocketManager.CMD.REQUEST_DUPLICATE_FACE;
        //    ph.ClientID = SystemConfig.CID;
        //    ph.TerminalID = 0;
        //    ph.Param1 = 0; // 0:요청 1:응답            
        //    ph.ErrorCode = Common.GetBytes("1010");
        //    ph.ExtraDataLen = (ushort)buffSize;
        //    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
        //    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(buff);
        //    SocketManager.Client.SendMessage(ph, buff, buffSize, false);
        //}

        private void TerminalUsrMgrFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

#if _UNIS_BASIC
        //====================================
        // UNIS BASIC 용버튼 색 변경
        // 180222 otk
        //====================================
        public void ChangeBtnColor()
        {
            // [불러오기]
            btnLoad.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnLoad.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnLoad.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnLoad.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [삭제]
            btnDelete.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDelete.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [전체삭제]
            btnAllDelete.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnAllDelete.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnAllDelete.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnAllDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
        }
#endif

    }
}
