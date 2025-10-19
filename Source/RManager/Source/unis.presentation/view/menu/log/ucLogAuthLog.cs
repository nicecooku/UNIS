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
using unis.common.converter;
using System.Runtime.InteropServices;
using unis.presentation.popup;

namespace unis.presentation.view.menu
{
    public partial class ucLogAuthLog : UserControl, IBasicStyle
    {
        protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("unis");

        enum Col : int
        {
            MNT_Check = 0,
            MNT_TIME,
            MNT_TERMINAL,
            MNT_USERID,
            MNT_USERNAME,
            MNT_UNIQUE
        };

        public ucLogAuthLog()
        {
            InitializeComponent();

            InitControlText();

            // 권한에 따른 조회 기능 제한
            if (!SystemConfig.LogonInfo.auth.delResult) // 삭제 권한 없음
            {
                btnDelete.Enabled = false;
            }

            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서관리자
            {
                cbbTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
                cbbTarget.Enabled = false;
                // 소속 부서만 표시
                cbbKey.Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));
                //string str;
                //str = string.Format("where c_code = '{0}'", SystemConfig.LogonInfo.cPost);
                //GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), SocketManager.UDBClient, "cPost", str);
                cbbKey.SelectedIndex = 0;
                cbbKey.Enabled = false;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                cbbTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
                cbbTarget.Enabled = false;
                // 소속 사업장만 표시
                cbbTarget.Text = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));
                //CString str;
                //str.Format("where c_code = '%s'", sc.logon.cOffice);
                //GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), SocketManager.UDBClient, "cOffice", str);
                cbbKey.SelectedIndex = 0;
                cbbKey.Enabled = false;
            }
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTING_CONDITION);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);
            lblMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            lblResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            //btnclose MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE));
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDM_PRINT);
            //GetDlgItem(IDC_BT_PAPER)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_PAPER));
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_COLUMN));
            //GetDlgItem(IDC_BT_UPLOADLOG)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_RECEIVE_FROM_TERMIAL));

            cbbTarget.Items.Clear();
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
            cbbTarget.SelectedIndex = 0;

            cbbKey.Enabled = false;
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            cbbResult.SelectedIndex = 0;

            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4));

            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_4));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_5));
            cbbMode.SelectedIndex = 0;

            col_recFile.Text = "";
            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            col_terminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_userID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            col_userName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_uniqueID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_mode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            col_property.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROPERTY);
            col_extDevice.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXTERNAL_DEVICE);

        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            throw new NotImplementedException();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbKey.Items.Clear();

            if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL))
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    cbbKey.Items.Add(string.Format("{0} : {1}", t.ID, t.Name));
                }
                //cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_ALL_TERMINAL)); // 전체선택 먼저입력
                cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)); // 전체선택 먼저입력
                cbbKey.Enabled = true;
                cbbKey.SelectedIndex = 0;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_USER))
            {
                foreach (User usr in SystemConfig.UserInfo.GetUsers(0, 1))
                {
                    cbbKey.Items.Add(string.Format("{0} : {1}", usr.ID, usr.Name));
                }
                //cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_ALL_USER)); // 전체선택 먼저입력
                cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)); // 전체선택 먼저입력
                cbbKey.Enabled = true;
                cbbKey.SelectedIndex = 0;

                //GetDlgItem(IDC_ST_SCCDKEY)->ShowWindow(SW_SHOW);
                //GetDlgItem(IDC_ED_SCCDKEY)->ShowWindow(SW_SHOW);
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR))
            {
                foreach (User usr in SystemConfig.UserInfo.GetUsers(1, 1))
                {
                    cbbKey.Items.Add(string.Format("{0} : {1}", usr.ID, usr.Name));
                }

                //cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_ALL_VISITOR)); // 전체선택 먼저입력
                cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)); // 전체선택 먼저입력
                cbbKey.Enabled = true;
                cbbKey.SelectedIndex = 0;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP))
            {
                foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
                {
                    cbbKey.Items.Add(Common.GetCodeNameString(cn));
                }
                //SetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), sc.listAccess);

                cbbKey.Enabled = true;
                cbbKey.SelectedIndex = 0;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
                {
                    //GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), SocketManager.UDBClient, "cOffice");
                    foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
                    {
                        cbbKey.Items.Add(Common.GetCodeNameString(cn));
                    }
                    cbbKey.Enabled = true;
                    cbbKey.SelectedIndex = 0;
                }
                else // 소속 사업장만 표시
                {
                    //CString str;
                    //str.Format("where c_code = '%s'", sc.logon.cOffice);
                    //GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), SocketManager.UDBClient, "cOffice", str);

                    cbbKey.Text = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));
                    cbbKey.Enabled = false;
                    cbbKey.SelectedIndex = 0;
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
                {
                    //GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), SocketManager.UDBClient, "cPost");
                    foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                    {
                        cbbKey.Items.Add(Common.GetCodeNameString(cn));
                    }

                    cbbKey.Enabled = true;
                    cbbKey.SelectedIndex = 0;
                }
                else
                {
                    //CString str;
                    //str.Format("where c_code = '%s'", sc.logon.cPost);
                    //GetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), SocketManager.UDBClient, "cPost", str);
                    cbbKey.Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));

                    cbbKey.Enabled = false;
                    cbbKey.SelectedIndex = 0;
                }
            }
            else // 모든 기록 조회
            {
                cbbKey.Enabled = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            WaitDialog.Show();

            lsvData.Items.Clear();


            int nCount = 0;
            string strQuery; strQuery = "";
            string strTable; strTable = "";
            string strExtTable; strExtTable = "";
            MakeSearchCondition(ref strQuery, ref strExtTable);

            byte retVal = SocketManager.UDBClient.dbGetRecordCount("tEnter", strQuery, ref nCount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (nCount < 1)
                {
                    WaitDialog.Close();
                    return;
                }
            }

            strQuery += " order by tEnter.C_Date, tEnter.C_Time";

            if (strExtTable.Length > 0)
                strTable = " tEnter, " + strExtTable;
            else
                strTable = " tEnter";


            //bool bResult = true;
            //string	str;

            byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
            byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
            byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
            byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
            byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4];
            byte[] d_Etc = new byte[4]; byte[] l_Etc = new byte[4];
            byte[] d_web = new byte[5]; byte[] l_web = new byte[4];
            byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];
            byte[] d_property = new byte[SIZE.LOG_PROPERTY + 1]; byte[] l_property = new byte[4];
            byte[] d_device = new byte[4]; byte[] l_device = new byte[4];
            byte[] d_jobCode = new byte[4]; byte[] l_jobCode = new byte[4];
            byte[] d_OverCount = new byte[4]; byte[] l_OverCount = new byte[4];
            byte[][] d_NvrChannel = new byte[SIZE.MAX_NVR_CHANNEL][]; byte[] l_NvrChannel = new byte[4];
            d_NvrChannel[0] = new byte[4];
            d_NvrChannel[1] = new byte[4];
            d_NvrChannel[2] = new byte[4];
            d_NvrChannel[3] = new byte[4];

            int idx = 0;

            //byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
            //retVal = SocketManager.UDBClient.dbRecordRead(strTable, 1, strQuery,
            //              "Count(*)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    nCount = BitConverter.ToInt32(d_count, 0);
            //    if (nCount < 1)
            //    {
            //        WaitDialog.Close();
            //        return;
            //    }
            //}



            retVal = SocketManager.UDBClient.dbFetchRead(strTable, 21, strQuery,
                            "distinct tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                            "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                            "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                            "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                            "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                            "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                            "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                            "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                            "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                            "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                            "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                            "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                            "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                            "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device,
                            "tEnter.L_OverCount", UDBClient.DefColType.COL_LONG, d_OverCount, d_OverCount.Length, l_OverCount,
                            "tEnter.L_NvrChannel1", UDBClient.DefColType.COL_LONG, d_NvrChannel[0], d_NvrChannel[0].Length, l_NvrChannel,
                            "tEnter.L_NvrChannel2", UDBClient.DefColType.COL_LONG, d_NvrChannel[1], d_NvrChannel[1].Length, l_NvrChannel,
                            "tEnter.L_NvrChannel3", UDBClient.DefColType.COL_LONG, d_NvrChannel[2], d_NvrChannel[2].Length, l_NvrChannel,
                            "tEnter.L_NvrChannel4", UDBClient.DefColType.COL_LONG, d_NvrChannel[3], d_NvrChannel[3].Length, l_NvrChannel
                            );
            lsvData.BeginUpdate();
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (idx >= SystemConfig.RemoteConfig.General.SearchLstMaxCnt)
                {
                    idx = -1;
                    break;
                }

                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                    string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                    int nTid = BitConverter.ToInt32(d_tid, 0);
                    int nUid = BitConverter.ToInt32(d_uid, 0);
                    string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    string strCard = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                    int nUserType = BitConverter.ToInt32(d_user, 0);
                    int nMode = BitConverter.ToInt32(d_mode, 0);
                    int nMatchingType = BitConverter.ToInt32(d_type, 0);
                    int nResult = BitConverter.ToInt32(d_result, 0);
                    string strProperty = Common.GetString(d_property, 0, BitConverter.ToInt32(l_property, 0));
                    int nJobCode = BitConverter.ToInt32(d_jobCode, 0);
                    int nIsPicture = BitConverter.ToInt32(d_ispicture, 0);
                    int nEtc = BitConverter.ToInt32(d_Etc, 0);
                    int nDevice = BitConverter.ToInt32(d_device, 0);

                    ListViewItem lsv = new ListViewItem();
                    // 인증 시각
                    string str = "";
                    string strEventTime = string.Format("{0} {1}",
                        strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));
                    lsv.SubItems.Add(strEventTime);

                    // 단말기 정보 표시
                    if (SystemConfig.TerminalInfo.Contains(nTid))
                    {
                        str = string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), SystemConfig.TerminalInfo.GetTerminal(nTid).Name);
                        lsv.SubItems.Add(str);
                    }
                    else
                    {
                        lsv.SubItems.Add(nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                    }

                    //사용자 ID
                    if (nUid < 0)
                        str = Global.NONE_DEFINED;
                    else
                        str = nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    lsv.SubItems.Add(str);

                    // 현재 tEnter에서도 이름/주민번호가 정보가 있는데 왜 tUser에서 읽어야 하는지를 모르겠음.
                    // 추정하건데 초창기버전에서는 tEnter에 해당 정보가 없어 별도로 DB에서 읽어서 넣으준 것으로 추정됨
                    // 인증성공 기록에 한해서 UserType에 따라 ViewEmploye, ViewVisitor에서 얻어서 넣어주게 수정했음 ==> by kks(2013.11.12)

                    //출입자 NAME
                    if (strName.Length == 0 && nResult == 0)
                        lsv.SubItems.Add(SystemConfig.UserInfo.GetUser(nUid) != null ? SystemConfig.UserInfo.GetUser(nUid).Name : "");
                    else
                        lsv.SubItems.Add(strName);

                    //출입자 주민번호
                    if (strUnique.Length == 0 && nResult == 0)
                        lsv.SubItems.Add(SystemConfig.UserInfo.GetUser(nUid) != null ? SystemConfig.UserInfo.GetUser(nUid).Unique : "");
                    else
                        lsv.SubItems.Add(strUnique);

                    // 단말기 기능정보 얻기                  
                    int d_FnWork = SystemConfig.TerminalInfo.GetTerminal(nTid).FnWork;
                    int d_FnMeal = SystemConfig.TerminalInfo.GetTerminal(nTid).FnMeal;
                    int d_FnSchool = SystemConfig.TerminalInfo.GetTerminal(nTid).FnSchool;

                    if (d_FnMeal == 1)
                    {
                        //출입자 Class(User or Visitor)
                        if (nUserType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                        else if (nUserType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                        else str = Global.NONE_DEFINED;

                        // 식사구분(사용자 구분에 표시 ==> 방문객은 인증실패)
                        switch (nEtc)
                        {
                            case 0:
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1);
                                break;
                            case 1:
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2);
                                break;
                            case 2:
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3);
                                break;
                            case 3:
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_4);
                                break;
                            case 4:
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_5);
                                break;
                            default:
                                str = (Global.NONE_DEFINED);
                                break;
                        }
                        lsv.SubItems.Add(str);

                        // 메뉴구분(펑션키 ==> Mode에 표시)
                        if (nMode == 1)
                            str = "Meal 1";
                        else if (nMode == 2)
                            str = "Meal 2";
                        else if (nMode == 4)
                            str = "Meal 3";
                        else if (nMode == 5)
                            str = "Meal 4";
                        else
                            str = Global.NONE_DEFINED;
                        lsv.SubItems.Add(str);
                    }
                    else
                    {
                        //출입자 Class(User or Visitor)
                        if (nUserType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                        else if (nUserType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                        else str = Global.NONE_DEFINED;
                        lsv.SubItems.Add(str);

                        //출입 Mode
                        if (nMode == 1)
                        {
                            if (d_FnWork == 1)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);
                            else
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_1);
                        }
                        else if (nMode == 2)
                        {
                            if (d_FnWork == 1)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2);
                            else
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_2);
                        }
                        else if (nMode == 3)
                        {
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_ACCESS);
                        }
                        else if (nMode == 4)
                        {
                            if (d_FnWork == 1)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3);
                            else
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_3);
                        }
                        else if (nMode == 5)
                        {
                            if (d_FnWork == 1)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4);
                            else
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_4);
                        }
                        else if (nMode == 241) // 0xF1
                        {
                            // In data for people count
                            str = "In";
                        }
                        else if (nMode == 242) // 0xF2
                        {
                            // In data for people count
                            str = "Out";
                        }
                        else if (nMode == 48) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_0);
                        else if (nMode == 49) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_1);
                        else if (nMode == 50) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_2);
                        else if (nMode == 51) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_3);
                        else if (nMode == 52) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_4);
                        else if (nMode == 53) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_5);
                        else if (nMode == 54) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_6);
                        else if (nMode == 55) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_7);
                        else if (nMode == 56) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_8);
                        else if (nMode == 57) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_9);
                        else if (nMode == 64) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_0);
                        else if (nMode == 65) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_1);
                        else if (nMode == 66) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_2);
                        else if (nMode == 67) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_3);
                        else if (nMode == 68) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_4);
                        else if (nMode == 69) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_5);
                        else if (nMode == 70) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_6);
                        else if (nMode == 71) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_7);
                        else if (nMode == 72) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_8);
                        else if (nMode == 73) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_9);
                        else if (nMode > 100 && nMode <= 160)
                        {
                            str = string.Format("Ext:{0}", nMode - 100);
                        }
                        else str = Global.NONE_DEFINED;


                        lsv.SubItems.Add(str);
                    }

                    //출입 Type
                    if (nMatchingType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                    else if (nMatchingType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                    else if (nMatchingType == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
                    else if (nMatchingType == 3) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
                    else if (nMatchingType == 4) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE4);
                    else if (nMatchingType == 5) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5); // 1:N Face
                    else if (nMatchingType == 6) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6); // 1:1 Face
                    else if (nMatchingType == 0x10) str = "RFID";  // RFID for People Count
                    else if (nMatchingType == 0xF0) str = "Inside";  // Inside Open Switch
                    else str = Global.NONE_DEFINED;
                    lsv.SubItems.Add(str);
                    //출입 Result
                    //itoa(d_result, (char*)str.GetBuffer(0), 10);
                    switch (nResult)
                    {
                        case 0x00: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                        case 0x01: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER)); break;
                        case 0x02: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); break;
                        case 0x03: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); break;
                        case 0x04: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); break;
                        case 0x05: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); break;
                        case 0x06: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); break;
                        case 0x09: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); break;
                        case 0x0a: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); break;
                        case 0x0b: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY)); break;
                        case 0x0c: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME)); break;
                        case 0x0d: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE)); break;
                        case 0x0e: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD)); break;
                        case 0x0f: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT)); break;
                        case 0x10: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT)); break;
                        case 0x11: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT)); break;
                        case 0x20: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); break;
                        case 0x21: lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DURESS_FINGER)); break;
                        default:
                            lsv.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                            break;
                    }
                    if (nIsPicture > 0)
                    {
                        lsv.ImageIndex = 0;
                        //m_lclist.SetItem(idx, ACL_TIME, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
                    }
                    else
                    {
                        // m_lclist.SetItem(idx, ACL_TIME, LVIF_IMAGE, NULL, 0, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
                    }

                    // 로그 속성
                    lsv.SubItems.Add(strProperty);

                    if (nDevice == 0)
                        str = "";
                    else if (nDevice == 1)
                        str = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                    else if (nDevice - 2 >= 0 && nDevice - 2 < 8)
                    {
                        // MCP-040 Reader ID
                        str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_READER), nDevice - 2);
                    }
                    else if (nDevice - 2 >= 8 && nDevice - 2 <= 11)
                    {
                        // Wiegand 1 ~ 4
                        long WiegandID = nDevice - 2 - 7;
                        str = string.Format("Wiegand {0}", WiegandID);
                    }


                    lsv.SubItems.Add(str);

                    str = string.Format("{0}", d_OverCount);
                    lsv.SubItems.Add(str);

                    lsvData.Items.Insert(0, lsv);

                    idx++;
                    WaitDialog.Message = string.Format("Processing {0}/{1}", idx, nCount);
                }
                else
                {
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[FR:tEnter] Fail to get Result.!!!");
            }
            SocketManager.UDBClient.dbFetchEnd();
            lsvData.EndUpdate();
            WaitDialog.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.delResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }

            if (lsvData.Items.Count < 1)
            {
                MessageBoxEx.Show("There is no delete list.");
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_RESULT), "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                // tEnter : a, 기타 테이블 : b
                string strSql; strSql = "";
                string strQuery; strQuery = "";
                //string strTable; 
                //string strTable = "";
                string strExtTable; strExtTable = "";
                MakeSearchCondition(ref strQuery, ref strExtTable);

                lsvData.SaveTextFile(string.Format("{0}\\logs\\{1}_del.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")));

                if (strExtTable.Length > 0)
                    strSql = string.Format("delete from tEnter where exists (select tEnter.C_Date, tEnter.C_Time, tEnter.L_TID, tEnter.L_UID from {0} {1})", strExtTable, strQuery);
                else
                    strSql = string.Format("delete from tEnter {0}", strQuery);

                byte retVal = SocketManager.UDBClient.dbExecuteQuery(strSql);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvData.Items.Clear();
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));
                }
                else
                {
                    MessageBoxEx.Show("[D:tEnter] Fail to Delete Log.!!!");
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog SaveFileDlg = new SaveFileDialog();
            SaveFileDlg.InitialDirectory = @"C:\";
            SaveFileDlg.Filter = "Excel File(*.xls)|*.xls|Text File(*.txt)|*.txt|All File(*.*)|*.*";
            SaveFileDlg.FilterIndex = 1;
            SaveFileDlg.RestoreDirectory = true;
            if (SaveFileDlg.ShowDialog() == DialogResult.OK)
            {
                if (SaveFileDlg.FileName.EndsWith("txt") || SaveFileDlg.FileName.EndsWith("csv"))
                {
                    if (lsvData.SaveTextFile(SaveFileDlg.FileName))
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE));
                }
                else if (SaveFileDlg.FileName.EndsWith("xls"))
                {
                    if (lsvData.SaveExcelFile(SaveFileDlg.FileName))
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE));
                }

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ctmPrint.Show(btnPrint, new Point());
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvData.Preview("인증 기록");
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvData.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvData.Print("인증 기록");
        }

        private void MakeSearchCondition(ref string strQuery, ref string strExtTable)
        {
            // tEnter 테이블은 무조건 a로 명명함, 추가 테이블(b)는 조건에 따라 변경됨
            strExtTable = "";

            int id;
            string strFilter = "";

            strQuery += " where 1 = 1 ";

            if (dtpStartDate.Checked)
            {
                strFilter = string.Format(" and  (tEnter.C_Date > '{0}' or (tEnter.C_Date = '{0}' and tEnter.C_Time > '{1}00')) ",
                    dtpStartDate.Value.ToString("yyyyMMdd"),
                    dtpStartDate.Value.ToString("HHmm"));

                strQuery += strFilter;
            }
            if (dtpEndDate.Checked)
            {

                strFilter = string.Format(" and (tEnter.C_Date < '{0}' or (tEnter.C_Date = '{0}' and tEnter.C_Time <= '{1}00')) ",
                    dtpEndDate.Value.ToString("yyyyMMdd"),
                    dtpEndDate.Value.ToString("HHmm"));

                strQuery += strFilter;
            }

            if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL)) // 단말기 
            {
                if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 선택지정
                {
                    id = cbbKey.SelectedIndex;
                    strFilter = string.Format(" and tEnter.L_TID = {0}", id);
                    strQuery += strFilter;  // 조건절 추가
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_USER))
            {
                if (cbbKey.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and tEnter.L_UserType = 0");
                    strQuery += strFilter;  // 조건절 추가
                }
                else // 사원 서택
                {
                    id = cbbKey.SelectedIndex;
                    strFilter = string.Format(" and tEnter.L_UID = {0}", id);
                    strQuery += strFilter;  // 조건절 추가
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR))
            {
                if (cbbKey.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and tEnter.L_UserType = 1");
                    strQuery += strFilter;  // 조건절 추가
                }
                else // 방문객 서택
                {
                    id = cbbKey.SelectedIndex;
                    strFilter = string.Format(" and tEnter.L_UID = {0}", id);
                    strQuery += strFilter;  // 조건절 추가
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP))
            {
                if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and tEnter.L_UID = tUser.L_ID and tUser.C_AccessGroup = '{0}'", cbbKey.Text.Remove((int)SIZE.CODE4));
                    strQuery += strFilter;  // 조건절 추가
                }
                strExtTable = "tUser ";
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            {
                if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and ((tEnter.L_UID = tEmploye.L_UID and tEmploye.C_Office = '{0}') or (tEnter.C_Office = '{1}'))",
                        cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)), cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strQuery += strFilter;  // 조건절 추가
                }
                strExtTable = "tEmploye ";
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT))
            {
                if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and ((tEnter.L_UID = tEmploye.L_UID and tEmploye.C_Post = '{0}') or (tEnter.C_Post = '{1}'))",
                        cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)), cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strQuery += strFilter;  // 조건절 추가
                }
                strExtTable = "tEmploye ";
            }

            int nItem = cbbMode.SelectedIndex;
            if (nItem != 0)
            {
                // F1 ~ F4

                switch (nItem)
                {
                    case 1: // F1
                    case 2: // F2
                        strFilter = string.Format(" and tEnter.L_Mode = {0}", nItem);
                        break;
                    case 3: // F3
                    case 4: // F4
                        strFilter = string.Format(" and tEnter.L_Mode = {0}", nItem + 1);
                        break;
                    case 5: // 조식
                    case 6: // 중식
                    case 7: // 석식
                    case 8: // 야식
                    case 9: // 간식
                        strFilter = string.Format(" and tEnter.L_Etc = {0}", nItem - 5);
                        break;
                }

                strQuery += strFilter;
            }

            if (cbbResult.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
            {
                strFilter = string.Format(" and tEnter.L_Result = 0");
                strQuery += strFilter;  // 조건절 추가
            }
            else if (cbbResult.Text == MultiLanguage.GetText(MultiLanUnique.TDS_FAIL))
            {
                strFilter = string.Format(" and tEnter.L_Result <> 0");
                strQuery += strFilter;  // 조건절 추가
            }
        }

        private void lsvData_MouseClick(object sender, MouseEventArgs e)
        {
            int index = lsvData.SelectedIndices[0];
            RequestPictureToServer(index, "Monitor Result");
        }

        private bool RequestPictureToServer(int nItem, string pszListName)
        {
            string strDateTime = "";
            string strTerminalID = "";
            string strUserID = "";
            string strUserName = "";


            string strListName = pszListName;

            if (strListName == "Monitor Result")
            {

                strDateTime = lsvData.Items[nItem].SubItems[(int)Col.MNT_TIME].Text;
                strTerminalID = lsvData.Items[nItem].SubItems[(int)Col.MNT_TERMINAL].Text;
                strUserID = lsvData.Items[nItem].SubItems[(int)Col.MNT_USERID].Text;
                strUserName = lsvData.Items[nItem].SubItems[(int)Col.MNT_USERNAME].Text;
            }
            else if (strListName == "Log Search")
            {
                //lv.iSubItem = 1;

                //ListCtrl.GetItemText(nItem, ACL_TIME, szDateTime, sizeof(szDateTime));
                //ListCtrl.GetItemText(nItem, ACL_TERMINAL, szTerminalID, (szTerminalID));
                //ListCtrl.GetItemText(nItem, ACL_USERID, szUserID, (szUserID));
                //ListCtrl.GetItemText(nItem, ACL_USERNAME, szUserName, (szUserName));


            }
            else
            {
                return false;
            }

            if (PicturePopup.RealTime.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
            {
                PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
            }
            if (!PicturePopup.RealTime.Contains(strDateTime))
            {
                PicturePopupFm picPopupDlg = new PicturePopupFm();
                picPopupDlg.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
                picPopupDlg.TID = Convert.ToInt32(strTerminalID.Remove(SystemConfig.ServerConfig.tidCipher));
                picPopupDlg.UID = strUserID == "****" ? 0 : Convert.ToInt32(strUserID);
                picPopupDlg.EventTime = strDateTime;
                PicturePopup.RealTime.Insert(picPopupDlg);
                PicturePopup.LastPopup = 0;
            }

            string strTimeInfo = strDateTime;
            strTimeInfo = strTimeInfo.Replace("-", "");
            strTimeInfo = strTimeInfo.Replace(" ", "");
            strTimeInfo = strTimeInfo.Replace(":", "");

            if (string.IsNullOrEmpty(strTimeInfo)) return false;

            PICTURE_INFO pi = new PICTURE_INFO();
            pi.TimeInfo_year = Convert.ToUInt16(strTimeInfo.Remove(4, strTimeInfo.Length - 4));
            pi.TimeInfo_mon = Convert.ToByte(strTimeInfo.Remove(6, strTimeInfo.Length - 6).Remove(0, 4));
            pi.TimeInfo_day = Convert.ToByte(strTimeInfo.Remove(8, strTimeInfo.Length - 8).Remove(0, 6));
            pi.TimeInfo_hour = Convert.ToByte(strTimeInfo.Remove(10, strTimeInfo.Length - 10).Remove(0, 8));
            pi.TimeInfo_min = Convert.ToByte(strTimeInfo.Remove(12, strTimeInfo.Length - 12).Remove(0, 10));
            pi.TimeInfo_sec = Convert.ToByte(strTimeInfo.Remove(0, 12));
            pi.TerminalID = Convert.ToInt32(strTerminalID.Split(':')[0]);
            pi.UserID = Convert.ToInt32(strUserID == "****" ? "-1" : strUserID);
            if (pi.UserID == 0) pi.UserID = -1;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_PICTURE;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x01; // Get Picture
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(pi);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(pi), ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(pi), false);

            return true;
        }

        void picPopupDlg_onClose(PicturePopupFm obj)
        {
            PicturePopup.RealTime.Remove(obj);
        }








    }
}
