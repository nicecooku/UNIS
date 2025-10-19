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
using unis.common.converter;
using unis.socket.client;

namespace unis.presentation.view.terminal
{
    public partial class InfoTerminalFm_Basic : BasicStyle3Fm_Basic
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB type, int id);
        public event UpdateDelegate onUpdate;

        JOB m_procType;

        TimeZoneInfo m_timeZoneinfo;

        public int TID { get; set; }

        DBFunction m_dbFunc = new DBFunction();
        SocketFunction m_socFunc = new SocketFunction();


        #region database field
        int d_id;
        string d_name;
        int d_fnwork = 0;
        int d_fnmeal;
        int d_fnschool;
        string d_version;
        string d_office;
        string d_place;
        string d_regdate;
        int d_passback;
        string d_areain;
        string d_areaout;
        int d_remote;
        string d_remark;
        int d_tzUseFlag;
        int d_tzBias;
        int d_tzIndex;
        string d_tzKeyName;
        int d_installType;
        int d_softPassback;

        int d_TerminalType;
        string[] d_ReaderName = new string[Global.MAX_ACU_READER];
        string[] d_WiegandName = new string[4];

        //long d_status;
        #endregion

        public InfoTerminalFm_Basic(JOB type)
        {
            InitializeComponent();

            m_procType = type;

            //InitControlText();
            //InitFont();

            for (int i = 0; i < Global.MAX_ACU_READER; i++)
                d_ReaderName[i] = "";
            for (int i = 0; i < 4; i++)
                d_WiegandName[i] = "";

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            lblRemark.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
            lblRegDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);
            lblPassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK);
            lblAreaIn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_ENTER);
            lblAreaOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_EXIT);
            lblAbleAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_ADMIN);
            lblSelectAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_ADMIN);
            chkWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE);
            chkMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
            chkSchool.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
            lblInstallType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INSTALL_TYPE);
            lblType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);

            lblDvrSet.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_DVR);

            lblRemoteCtrl.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL);
            chkTimezone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);

            btnClose.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            btnSetReader.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_READER);

            if (m_procType == JOB.PROC_INSERT)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_INSERT);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_ADD);
                btnProcess.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);

                this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
                this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
                this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            }
            else
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_MODIFY);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_MODIFY);
                btnProcess.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);

                this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_green;
                this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_green_click;
                this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_green;

                txtID.Enabled = false;
            }

            lblBasicInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO);
            //grbAntipassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK);
            grbAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGN_ADMIN);
            //grbFunction.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);
            lblFunction.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);

#if _UNIS_BASIC
            lblAntipassback.Hide();
            grbAntipassback.Hide();
            chkSoftPassback.Hide();
            lblAreaIn.Hide();
            lblAreaOut.Hide();
            cbbAreaIn.Hide();
            cbbAreaOut.Hide();

            // DVR HIDE
            lblDvrSet.Hide();
            panel1.Hide();
#else
            lblAntipassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK);
            chkSoftPassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK);
#endif
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            //grbBasic.Font = base.Font;
            grbFunction.Font = base.Font;
            grbAntipassback.Font = base.Font;
            grbAdmin.Font = base.Font;

            btnProcess.Font = Font;
            btnClose.Font = Font;
        }

        private void InfoTerminalFm_Load(object sender, EventArgs e)
        {
            if (SystemConfig.ServerConfig.tidCipher > 0)
                txtID.MaxLength = SystemConfig.ServerConfig.tidCipher;
            else
                txtID.MaxLength = Global.MAX_GATEIDEDITSIZE;
            txtName.MaxLength = SIZE.NAME;
            txtLocation.MaxLength = SIZE.PLACE;
            txtRemark.MaxLength = SIZE.REMARK;

            cbbPassback.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE));
            cbbPassback.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK1));
            cbbPassback.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK2));

            cbbInstallType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FIXED));
            cbbInstallType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_PORTABLE));

            dtpRegDate.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYMDHMS0);

            cbbRemoteCtrl.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL0));
            cbbRemoteCtrl.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL1));
            cbbRemoteCtrl.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL2));

            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CONTROLLER));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER));

            colAbleID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINID);
            colAbleName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            colSelectID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINID);
            colSelectName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            txtDVRIP.Enabled = false;

            RefreshContent();

            try
            {

                if (m_procType == JOB.PROC_INSERT) InitializeData();
                else if (m_procType == JOB.PROC_MODIFY) RefreshData();                
            }
            catch (Exception ex)
            { log.Error(ex.Message); }
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.REQUEST_BLANKID)
            {
                if (e.PacketHeader.ClientID != SystemConfig.CID) return;
                if (m_procType == JOB.PROC_INSERT && e.PacketHeader.Param1 == 1) // 수정시 ID 변경안함(이전에 요청된 Blank ID임)
                {
                    this.SafeInvoke(s => txtID.Text = e.PacketHeader.Param2.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                }
            }
        }

        private void RefreshContent()
        {
            // 사업장 
            if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 0;
            }
            else
            {
                foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
                {
                    cbbBranch.Items.Add(Common.GetCodeNameString(cn));
                }                
                cbbBranch.SelectedIndex = 0;
            }

            foreach (CodeName passback in SystemConfig.AntiPassbackInfo.GetCodeNames())
            {
                cbbAreaIn.Items.Add(string.Format("{0} : {1}", passback.Code, passback.Name));
                cbbAreaOut.Items.Add(string.Format("{0} : {1}", passback.Code, passback.Name));
            }

#if !_UNIS_BASIC
            //DVR
            var infos = TimeZoneInfo.GetSystemTimeZones();
            foreach (var info in infos)
            {
                //Console.WriteLine(info.Id);
                //Console.WriteLine(info.DisplayName);
                cbbTimezone.Items.Add(info.DisplayName);
            }

            cbbDVRID.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            foreach (DvrInfo item in SystemConfig.m_mapDVRInfo.Values)
            {
                cbbDVRID.Items.Add(string.Format("{0}", item.dvrID));
            }
            cbbDVRID.SelectedIndex = 0;

            //DVR Channel
            for (int i = 0; i <= 16; i++)
            {
                string str = "";
                if (i == 0)
                {
                    str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));	//지정없음
                }
                else
                {
                    str = string.Format("{0}", i);
                }
                cbbDVRCh1.Items.Add(str);
                cbbDVRCh2.Items.Add(str);
            }
            cbbDVRCh1.SelectedIndex = 0;
            cbbDVRCh2.SelectedIndex = 0;
#endif
        }

        private void InitializeData()
        {
            RequestBlankID();

            txtName.Text = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체 관리자
                cbbBranch.SelectedIndex = 0;
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
                cbbBranch.SelectedText = SystemConfig.LogonInfo.cOffice;
            cbbInstallType.SelectedIndex = 0;
            txtLocation.Text = "";
            dtpRegDate.Value = DateTime.Now;
            cbbRemoteCtrl.SelectedIndex = 0;
            cbbType.SelectedIndex = 0;

            chkTimezone.Checked = false;
            cbbTimezone.SelectedIndex = cbbTimezone.FindString(TimeZoneInfo.Local.DisplayName); // 참조 : http://www.c-sharpcorner.com/UploadFile/c25b6d/various-operations-performed-on-timezoneinfo-using-C-Sharp/
            m_timeZoneinfo = TimeZoneInfo.Local;
            //if (m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
            //{
            //    int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
            //    m_cbTimeZone.SetCurSel(nItem);
            //    m_tziNative = tzi.TziNative();
            //}

            chkWork.Checked = false;
            chkMeal.Checked = false;
            chkSchool.Checked = false;

            cbbAreaIn.SelectedIndex = 0;
            cbbAreaOut.SelectedIndex = 0;
            chkSoftPassback.Checked = false;

            //===================================
            // UNIS_BASIC 은 DVR 사용안함
            // 180223 otk
            //===================================
            //cbbDVRID.SelectedIndex = 0;
            //txtDVRIP.Text = "";
            //cbbDVRCh1.SelectedIndex = 0;
            //cbbDVRCh2.SelectedIndex = 0;
            //===================================

            txtRemark.Text = "";
            cbbPassback.SelectedIndex = 0;
            // 단말관리자 리스트에 표시
            if (lsvSelect.Items.Count > 0)
            {
                for (int i = 0; i < lsvSelect.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvSelect.Items[i].Text);
                    lvi.SubItems.Add(lsvSelect.Items[i].SubItems[1].Text);
                    lsvAble.Items.Add(lvi);
                }

                lsvSelect.Items.Clear();
            }
        }

        private void RefreshData()
        {
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(TID);
            if (t == null)
            {
                string str = string.Format("where L_TID = {0}", TID);
                SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", str);
                SocketManager.UDBClient.dbRecordDelete("iCantTerminal", str);
                SocketManager.UDBClient.dbRecordDelete("iAccessArea", str);
                SocketManager.UDBClient.dbRecordDelete("iAcceptTime", str);
                SocketManager.UDBClient.dbRecordDelete("tCmdDown", str);
                SocketManager.UDBClient.dbRecordDelete("iZoneInfo", str);
            }
            else
            {
                //=====================
                // 베이직은 DVR 안씀
                // 180223 otk
                //=====================
                // DVR
                //SetDVRInfo(1, TID);
                //=====================
            }

            SetDataToView(t);	// View에 단말기 Data Setting
            SetAbleAdminList(); // 단말관리자 리스트에 표시
            MoveSelectedAdminList();

        }

        private void GetDataFromView()
        {
            d_id = Convert.ToInt32(txtID.Text);
            d_name = txtName.Text;
            d_fnwork = chkWork.Checked ? 1 : 0;
            d_fnmeal = chkMeal.Checked ? 1 : 0;
            d_fnschool = chkSchool.Checked ? 1 : 0;
            d_version = "0000";
            d_office = cbbBranch.Text.Split(':')[0].Trim();
            d_place = txtLocation.Text;
            d_regdate = dtpRegDate.Value.ToString("yyyyMMddHHmmss");
            d_passback = cbbPassback.SelectedIndex;
            d_areain = cbbAreaIn.Text.Split(':')[0].Trim();
            d_areaout = cbbAreaOut.Text.Split(':')[0].Trim();
            d_remote = cbbRemoteCtrl.SelectedIndex;
            d_remark = txtRemark.Text;
            d_tzUseFlag = chkTimezone.Checked ? 1 : 0;
            //int    d_tzBias;						
            //int    d_tzIndex;						
            //string	d_tzKeyName;
            d_installType = cbbInstallType.SelectedIndex;
            d_softPassback = chkSoftPassback.Checked ? 1 : 0;

            if (cbbType.SelectedIndex == 0)
                d_TerminalType = 0;
            else if (cbbType.SelectedIndex == 1)
                d_TerminalType = 2;
            else if (cbbType.SelectedIndex == 2)
                d_TerminalType = 3;

            //d_status = 0;  // 현재상태 단절

            TimezoneSelectedIndex();
        }

        private void SetDataToView(Terminal t)
        {
            string str;

            txtID.Text = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            txtName.Text = t.Name;
            chkWork.Checked = Convert.ToBoolean(t.FnWork);
            chkMeal.Checked = Convert.ToBoolean(t.FnMeal);
            chkSchool.Checked = Convert.ToBoolean(t.FnSchool);
            str = t.RegDate;
            if (str.Length > 0)
            {
                str = str.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "-").Insert(4, "-");
                dtpRegDate.Value = Convert.ToDateTime(str);
            }
            else
                dtpRegDate.Value = DateTime.Today;
            cbbBranch.SelectedIndex = cbbBranch.FindString(t.Office);
            cbbPassback.SelectedIndex = t.passback;
            cbbInstallType.SelectedIndex = t.InstallType;
            cbbAreaIn.SelectedIndex = cbbAreaIn.FindString(t.AreaIn);
            cbbAreaOut.SelectedIndex = cbbAreaOut.FindString(t.AreaOut);
            cbbRemoteCtrl.SelectedIndex = t.RemoteCtrl;
            txtLocation.Text = t.Place;
            txtRemark.Text = t.Remark;
            if (t.tzUseFlag < 0) t.tzUseFlag = 0;
            chkTimezone.Checked = t.tzUseFlag == 0 ? false : true;
            chkSoftPassback.Checked = Convert.ToBoolean(t.SoftPassback);

            if (t.Type == 2)
            {
                cbbType.SelectedIndex = 1;// Controller
                cbbAreaIn.Enabled = false;
                cbbAreaOut.Enabled = false;
                chkSoftPassback.Enabled = false;
                btnSetReader.Visible = true;
            }
            else
            {
                if (t.Type == 0)
                    cbbType.SelectedIndex = 0;
                else if (t.Type == 3)
                    cbbType.SelectedIndex = 2;
                cbbAreaIn.Enabled = true;
                cbbAreaOut.Enabled = true;
                chkSoftPassback.Enabled = true;
                btnSetReader.Visible = false;
            }
            if (string.IsNullOrEmpty(t.tzKeyName))
            {
                TimeZoneInfo tzinfo = TimeZoneInfo.Local;
                t.tzKeyName = tzinfo.Id;
            }
            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(t.tzKeyName);
            m_timeZoneinfo = tzi;
            cbbTimezone.SelectedIndex = cbbTimezone.FindString(tzi.DisplayName);

            for (int i = 0; i < Global.MAX_ACU_READER; i++) d_ReaderName[i] = t.ReaderName[i]; // 2016.01.19 이재우 추가. 화면 팝업후 리더 설정 없이 수정 시 리더 이름 초기화 되는 문제 수정
            for (int i = 0; i < 4; i++) d_WiegandName[i] = t.WiegandName[i];

            //TimeZoneInfo tzi; memset(&tzi, 0, sizeof(TimeZoneInfo));
            ////if(m_objTzi.FindTimeZoneFromIndex(d_tzIndex, d_tzBias, tzi) == TRUE)
            //if (m_objTzi.FindTimeZoneFromKeyName(d_tzKeyName, d_tzBias, tzi) == TRUE)
            //{
            //    int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
            //    m_cbTimeZone.SetCurSel(nItem);
            //    m_tziNative = tzi.TziNative();
            //}
            //else
            //{
            //    if (m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
            //    {
            //        int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
            //        m_cbTimeZone.SetCurSel(nItem);
            //        m_tziNative = tzi.TziNative();
            //    }
            //}
        }

        private void MoveSelectedAdminList()
        {
            lsvSelect.Items.Clear();

            byte retVal;
            byte[] d_uid = new byte[4];
            byte[] l_uid = new byte[4];
            int uid;

            string str;
            str = string.Format("where L_TID = {0}", TID);
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iTerminalAdmin", 1, str,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        // Able List에 있으면  Select List로 이동
                        uid = BitConverter.ToInt32(d_uid, 0);
                        str = uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        ListViewItem lvi = lsvAble.FindItemWithText(str);
                        if (lsvAble.Items != null)
                            lsvAble.Items.Remove(lvi);
                        if (lvi != null)
                            lsvSelect.Items.Add(lvi);
                        else
                            lsvSelect.Items.Add(new ListViewItem(str));
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:iTerminalAdmin] Fail to get Terminal Admin.!!!");
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void RequestBlankID()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_BLANKID;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = 1; // 단말기 ID 요청
            ph.Param2 = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
            //return;           

            //byte[] retInfo = SocketManager.Client.SendMessage(DataManager.StructToByte(ph), true);
            //byte[] bArrUsrID = new byte[4];
            //bArrUsrID[0] = retInfo[12];
            //bArrUsrID[1] = retInfo[13];
            //bArrUsrID[2] = retInfo[14];
            //bArrUsrID[3] = retInfo[15];
            //txtID.Text = BitConverter.ToInt32(bArrUsrID, 0).ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');

        }

        private void SetAbleAdminList()
        {
            // 일단 모조리 삭제 하고
            lsvAble.Items.Clear();
            // Admin List 등록(사원뷰의 관리자 중 단말관리자만 입력)
            string strAuthority, strOffice, strName;
            string strID;
            //string strQ;

            //byte retVal;
            byte[] d_mgrTerminal = new byte[4];
            byte[] d_mgrScope = new byte[4];
            byte[] len = new byte[4];

            //Users usrs = SystemConfig.UserInfo.GetUsers(0, 1);
            //User[] usrArry = usrs.GetUsers().ToArray();
            //int nUsrCount = usrArry.Length;

            Dictionary<int, Employee> empArray = SystemConfig.EmployeeInfo.GetEmployees();
            Employee[] queryArr = empArray.Where(c => c.Value.Authority != Global.NONE_DEFINED).ToDictionary(c => c.Key, c => c.Value).Values.ToArray();
            //Employee[] queryArr = (from emp in empArray where emp.Authority != Global.NONE_DEFINED select emp).ToArray();
            for (int i = 0; i < queryArr.Length; i++)
            {
                //if (usrArry[i].Type == 1) continue;
                //Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usrArry[i].ID);
                //if (emp.Authority == Global.NONE_DEFINED) continue;
                strName = SystemConfig.UserInfo.GetUser(queryArr[i].ID).Name;
                strOffice = queryArr[i].Office;
                strAuthority = queryArr[i].Authority;
                if(string.IsNullOrEmpty(strAuthority ))
                    strAuthority = "****";

                CodeName authCn = SystemConfig.AuthorityInfo.GetCodeName(strAuthority);
                if (authCn == null) continue;
                AuthorityItem auth = (AuthorityItem)authCn.ExInfo;

                bool nMgrTerminal = auth.TerminalMgr;
                int nMmgrScope = auth.mgrScope;

                if (nMgrTerminal) // 단말 관리권한 있다 ==> 관리버위에 따라 
                {
                    strID = queryArr[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');

                    if (nMmgrScope == 2) // 전체 관리자 ==> 다때려 쳐넣자
                    {
                        ListViewItem lvi = new ListViewItem(strID);
                        lvi.SubItems.Add(strName);
                        lvi.Text = strID;
                        lsvAble.Items.Add(lvi);
                    }
                    else // 사업장 관리자 ==> 해장 사업장 단말기 혹은 미지정 단말기만 쳐넣자
                    {
                        if ((cbbBranch.Text.Remove(cbbBranch.Text.IndexOf(' ')) == Global.NONE_DEFINED)
                            || (strOffice == cbbBranch.Text.Remove(cbbBranch.Text.IndexOf(' '))))
                        {
                            ListViewItem lvi = new ListViewItem(strID);
                            lvi.SubItems.Add(strName);
                            lvi.Text = strID;
                            lsvAble.Items.Add(lvi);
                        }
                    }
                }
            }
        }

        private void localtimer_Tick(object sender, EventArgs e)
        {
            // 참조 : http://www.xiirus.net/articles/article-_net-convert-datetime-from-one-timezone-to-another-7e44y.aspx
            /*
            TimeZoneInfo timeZoneInfo;
            DateTime dateTime;
            //Set the time zone information to US Mountain Standard Time 
            timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time");
            //Get date and time in US Mountain Standard Time 
            dateTime = TimeZoneInfo.ConvertTime(DateTime.Now, timeZoneInfo);
            //Print out the date and time
            Console.WriteLine(dateTime.ToString("yyyy-MM-dd HH-mm-ss"));
            */
            if (m_timeZoneinfo != null)
            {
                DateTime dateTime = TimeZoneInfo.ConvertTime(DateTime.Now, m_timeZoneinfo);
                lblCurTime.Text = dateTime.ToString("yyyy/MM/dd HH:mm:ss");
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (m_procType == JOB.PROC_INSERT) // 단말기 추가
            {
                if (Regist())
                    InitializeData();
            }
            else if (m_procType == JOB.PROC_MODIFY) // 단말기 수정
            {
                if (Modify())
                    Close();

            }
        }

        private bool Regist()
        {
            if (!CheckNecessaryField()) return false;
            if (!CheckValidInput(JOB.PROC_INSERT)) return false;

            int tid = Convert.ToInt32(txtID.Text);
            if (SystemConfig.TerminalInfo.GetTerminal(tid) != null)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_IDDUPLICATE));
            }


            GetDataFromView();
            int d_status = 0;  // 현재상태 단절

            //===================================
            // 베이직에서는 DVR 사용안함
            // 180223 otk
            //===================================
            //DVR
            //int nDvrID = cbbDVRID.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRID.Text);
            //int nDvrCh1 = cbbDVRCh1.SelectedIndex <= 0 ? 0 : Convert.ToInt32(cbbDVRCh1.Text);
            //int nDvrCh2 = cbbDVRCh2.SelectedIndex <= 0 ? 0 : Convert.ToInt32(cbbDVRCh2.Text);
            //===================================

            // 위치형상화 초기화
            //string d_mapcode = Global.NONE_DEFINED;
            Terminal t = new Terminal();
            //t.ReaderName = new string[Global.MAX_ACU_READER];
            //for (int i = 0; i < Global.MAX_ACU_READER; i++) t.ReaderName[i] = "";

            byte retVal = SocketManager.UDBClient.dbRecordWrite("tTerminal", 21,
                "L_ID", UDBClient.DefColType.COL_LONG, t.ID = d_id, 4,
                "C_Name", UDBClient.DefColType.COL_VCHAR, t.Name = d_name, Common.GetLength(d_name),
                "L_FnWork", UDBClient.DefColType.COL_LONG, t.FnWork = d_fnwork, 4,
                "L_Fnmeal", UDBClient.DefColType.COL_LONG, t.FnMeal = d_fnmeal, 4,
                "L_Fnschool", UDBClient.DefColType.COL_LONG, t.FnSchool = d_fnschool, 4,
                "C_Office", UDBClient.DefColType.COL_VCHAR, t.Office = d_office, Common.GetLength(d_office),
                "L_Passback", UDBClient.DefColType.COL_LONG, t.passback = d_passback, 4,
                "L_InstallType", UDBClient.DefColType.COL_LONG, t.InstallType = d_installType, 4,
                "C_AreaIn", UDBClient.DefColType.COL_CHAR, t.AreaIn = d_areain, Common.GetLength(d_areain),
                "C_AreaOut", UDBClient.DefColType.COL_CHAR, t.AreaOut = d_areaout, Common.GetLength(d_areaout),
                "L_RemoteCtrl", UDBClient.DefColType.COL_LONG, t.RemoteCtrl = d_remote, 4,
                "C_Regdate", UDBClient.DefColType.COL_CHAR, t.RegDate = d_regdate, Common.GetLength(d_regdate),
                "C_Place", UDBClient.DefColType.COL_VCHAR, t.Place = d_place, Common.GetLength(d_place),
                "C_Remark", UDBClient.DefColType.COL_VCHAR, t.Remark = d_remark, Common.GetLength(d_remark),
                "L_tzUseFlag", UDBClient.DefColType.COL_LONG, t.tzUseFlag = d_tzUseFlag, 4,
                "L_tzBias", UDBClient.DefColType.COL_LONG, t.tzBias = d_tzBias, 4,
                "L_tzIndex", UDBClient.DefColType.COL_LONG, t.tzIndex = d_tzIndex, 4,
                "C_tzKeyName", UDBClient.DefColType.COL_VCHAR, t.tzKeyName = d_tzKeyName, Common.GetLength(d_tzKeyName),
                "L_Status", UDBClient.DefColType.COL_LONG, t.Status = d_status, 4,
                "L_SoftPassback", UDBClient.DefColType.COL_LONG, t.SoftPassback = d_softPassback, 4,
                "L_Type", UDBClient.DefColType.COL_LONG, t.Type = d_TerminalType, 4
                //DVR
                //"L_DVRID", UDBClient.DefColType.COL_LONG, t.DVRID = nDvrID, 4,
                //"L_Chnl1", UDBClient.DefColType.COL_LONG, t.DVRChannel1 = nDvrCh1, 4,
                //"L_Chnl2", UDBClient.DefColType.COL_LONG, t.DVRChannel2 = nDvrCh2, 4
                //~DVR
                //"C_ReaderName0", UDBClient.DefColType.COL_VCHAR, t.ReaderName[0] = d_ReaderName[0], Common.GetLength(d_ReaderName[0]),
                //"C_ReaderName1", UDBClient.DefColType.COL_VCHAR, t.ReaderName[1] = d_ReaderName[1], Common.GetLength(d_ReaderName[1]),
                //"C_ReaderName2", UDBClient.DefColType.COL_VCHAR, t.ReaderName[2] = d_ReaderName[2], Common.GetLength(d_ReaderName[2]),
                //"C_ReaderName3", UDBClient.DefColType.COL_VCHAR, t.ReaderName[3] = d_ReaderName[3], Common.GetLength(d_ReaderName[3]),
                //"C_ReaderName4", UDBClient.DefColType.COL_VCHAR, t.ReaderName[4] = d_ReaderName[4], Common.GetLength(d_ReaderName[4]),
                //"C_ReaderName5", UDBClient.DefColType.COL_VCHAR, t.ReaderName[5] = d_ReaderName[5], Common.GetLength(d_ReaderName[5]),
                //"C_ReaderName6", UDBClient.DefColType.COL_VCHAR, t.ReaderName[6] = d_ReaderName[6], Common.GetLength(d_ReaderName[6]),
                //"C_ReaderName7", UDBClient.DefColType.COL_VCHAR, t.ReaderName[7] = d_ReaderName[7], Common.GetLength(d_ReaderName[7])
                );
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK) // OK
            {
                log.Error("[W:tTerminal] : Fail to Regist Terminal");
                MessageBoxEx.Show("[W:tTerminal] : Fail to Regist Terminal");
                return false;
            }

            retVal = SocketManager.UDBClient.dbRecordWrite("iACUInfo", 13,
                "L_TID", UDBClient.DefColType.COL_LONG, t.ID = d_id, 4,
                "C_ReaderName0", UDBClient.DefColType.COL_VCHAR, t.ReaderName[0] = d_ReaderName[0], Common.GetLength(d_ReaderName[0]),
                "C_ReaderName1", UDBClient.DefColType.COL_VCHAR, t.ReaderName[1] = d_ReaderName[1], Common.GetLength(d_ReaderName[1]),
                "C_ReaderName2", UDBClient.DefColType.COL_VCHAR, t.ReaderName[2] = d_ReaderName[2], Common.GetLength(d_ReaderName[2]),
                "C_ReaderName3", UDBClient.DefColType.COL_VCHAR, t.ReaderName[3] = d_ReaderName[3], Common.GetLength(d_ReaderName[3]),
                "C_ReaderName4", UDBClient.DefColType.COL_VCHAR, t.ReaderName[4] = d_ReaderName[4], Common.GetLength(d_ReaderName[4]),
                "C_ReaderName5", UDBClient.DefColType.COL_VCHAR, t.ReaderName[5] = d_ReaderName[5], Common.GetLength(d_ReaderName[5]),
                "C_ReaderName6", UDBClient.DefColType.COL_VCHAR, t.ReaderName[6] = d_ReaderName[6], Common.GetLength(d_ReaderName[6]),
                "C_ReaderName7", UDBClient.DefColType.COL_VCHAR, t.ReaderName[7] = d_ReaderName[7], Common.GetLength(d_ReaderName[7]),
                "C_WiegandName1", UDBClient.DefColType.COL_VCHAR, t.WiegandName[0] = d_WiegandName[0], Common.GetLength(d_WiegandName[0]),
                "C_WiegandName2", UDBClient.DefColType.COL_VCHAR, t.WiegandName[1] = d_WiegandName[1], Common.GetLength(d_WiegandName[1]),
                "C_WiegandName3", UDBClient.DefColType.COL_VCHAR, t.WiegandName[2] = d_WiegandName[2], Common.GetLength(d_WiegandName[2]),
                "C_WiegandName4", UDBClient.DefColType.COL_VCHAR, t.WiegandName[3] = d_WiegandName[3], Common.GetLength(d_WiegandName[3])
                );
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK) // OK
            {
                log.Error("[W:iACUInfo] : Fail to Regist ACUInfo");
                MessageBoxEx.Show("[W:iACUInfo] : Fail to Regist ACUInfo");
                return false;
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // OK
            {
                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                else System.Threading.Thread.Sleep(100);

                //===================================
                // 베이직에서는 DVR 사용안함
                // 180223 otk
                //===================================
                //DVR
                //SetDVRInfo(0, d_id);
                //===================================

                RefreshTerminalAdmin(); // 해당 단말기의 관리자 DB갱신         

                m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_INFOMATION, LOG.PROC_INSERT, d_id.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                SystemConfig.TerminalInfo.Add(t); // 단말기 메모리에 추가
                SystemConfig.TerminalInfo.Sort();

                // 리스트에 추가
                if (onUpdate != null)
                    onUpdate(JOB.PROC_INSERT, int.Parse(txtID.Text));

                //((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->RefreshTabData(0);
                m_socFunc.BroadcastClientModify(JOB.CLASS_TERMINAL, JOB.PROC_INSERT, d_id, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                m_dbFunc.DeleteAutoDownCommand(JOB.CLASS_TERMINAL, tid);

                //  이동식은 커맨드 생성안함
                if (d_installType != 1) m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_INSERT, d_id, "", d_office);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            else
            {
                log.Error("[W:tTerminal] : Fail to Regist Terminal");
                MessageBoxEx.Show("[W:tTerminal] : Fail to Regist Terminal");
                return false;
            }
        }

        private bool Modify()
        {
        // byte bb=   SocketManager.UDBClient.dbExecuteQuery("Update Set tEmploye C_Authority = '****'");

            string str;

            if (!CheckNecessaryField()) return false;
            if (!CheckValidInput(JOB.PROC_MODIFY)) return false;

            int tid = Convert.ToInt32(txtID.Text);
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null)
            {

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                // 관련 자료들 모두 삭제
                str = string.Format("where L_TID = {0}", tid);
                SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", str);
                SocketManager.UDBClient.dbRecordDelete("iCantTerminal", str);
                SocketManager.UDBClient.dbRecordDelete("iAccessArea", str);
                SocketManager.UDBClient.dbRecordDelete("iAcceptTime", str);
                SocketManager.UDBClient.dbRecordDelete("tCmdDown", str);
            }
            else
            {
                GetDataFromView();

                byte retVal;

                if (d_installType == 1) // 이동형 단말기 ==> 기존 Command있으면 모두 삭제
                {
                    str = string.Format("Delete from tAutoDown where L_TID = {0}", tid);
                    retVal = SocketManager.UDBClient.dbExecuteQuery(str);
                    str = string.Format("Delete from tCommandDown where L_TID = {0}", tid);
                    retVal = SocketManager.UDBClient.dbExecuteQuery(str);
                }

                //===================================
                // 베이직에서는 DVR 사용안함
                // 180223 otk
                //===================================
                //DVR
                //int nDvrID = cbbDVRID.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRID.Text);
                //int nDvrCh1 = cbbDVRCh1.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRCh1.Text);
                //int nDvrCh2 = cbbDVRCh2.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRCh2.Text);
                //===================================

                str = string.Format("where L_ID = {0}", tid);
                retVal = SocketManager.UDBClient.dbRecordUpdate("tTerminal", 19, str,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, t.Name = d_name, Common.GetLength(d_name),
                    "L_FnWork", UDBClient.DefColType.COL_LONG, t.FnWork = d_fnwork, 4,
                    "L_Fnmeal", UDBClient.DefColType.COL_LONG, t.FnMeal = d_fnmeal, 4,
                    "L_Fnschool", UDBClient.DefColType.COL_LONG, t.FnSchool = d_fnschool, 4,
                    "C_Office", UDBClient.DefColType.COL_VCHAR, t.Office = d_office, Common.GetLength(d_office),
                    "L_Passback", UDBClient.DefColType.COL_LONG, t.passback = d_passback, 4,
                    "L_InstallType", UDBClient.DefColType.COL_LONG, t.InstallType = d_installType, 4,
                    "C_AreaIn", UDBClient.DefColType.COL_CHAR, t.AreaIn = d_areain, Common.GetLength(d_areain),
                    "C_AreaOut", UDBClient.DefColType.COL_CHAR, t.AreaOut = d_areaout, Common.GetLength(d_areaout),
                    "L_RemoteCtrl", UDBClient.DefColType.COL_LONG, t.RemoteCtrl = d_remote, 4,
                    "C_Regdate", UDBClient.DefColType.COL_CHAR, t.RegDate = d_regdate, Common.GetLength(d_regdate),
                    "C_Place", UDBClient.DefColType.COL_VCHAR, t.Place = d_place, Common.GetLength(d_place),
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, t.Remark = d_remark, Common.GetLength(d_remark),
                    "L_tzUseFlag", UDBClient.DefColType.COL_LONG, t.tzUseFlag = d_tzUseFlag, 4,
                    "L_tzBias", UDBClient.DefColType.COL_LONG, t.tzBias = d_tzBias, 4,
                    "L_tzIndex", UDBClient.DefColType.COL_LONG, t.tzIndex = d_tzIndex, 4,
                    "C_tzKeyName", UDBClient.DefColType.COL_VCHAR, t.tzKeyName = d_tzKeyName, Common.GetLength(d_tzKeyName),
                    "L_SoftPassback", UDBClient.DefColType.COL_LONG, t.SoftPassback = d_softPassback, 4,
                    "L_Type", UDBClient.DefColType.COL_LONG, t.Type = d_TerminalType, 4
                    //DVR
                    //"L_DVRID", UDBClient.DefColType.COL_LONG, nDvrID, 4,
                    //"L_Chnl1", UDBClient.DefColType.COL_LONG, nDvrCh1, 4,
                    //"L_Chnl2", UDBClient.DefColType.COL_LONG, nDvrCh2, 4
                    //~DVR
                    //"C_ReaderName0", UDBClient.DefColType.COL_VCHAR, t.ReaderName[0] = d_ReaderName[0], Common.GetLength(d_ReaderName[0]),
                    //"C_ReaderName1", UDBClient.DefColType.COL_VCHAR, t.ReaderName[1] = d_ReaderName[1], Common.GetLength(d_ReaderName[1]),
                    //"C_ReaderName2", UDBClient.DefColType.COL_VCHAR, t.ReaderName[2] = d_ReaderName[2], Common.GetLength(d_ReaderName[2]),
                    //"C_ReaderName3", UDBClient.DefColType.COL_VCHAR, t.ReaderName[3] = d_ReaderName[3], Common.GetLength(d_ReaderName[3]),
                    //"C_ReaderName4", UDBClient.DefColType.COL_VCHAR, t.ReaderName[4] = d_ReaderName[4], Common.GetLength(d_ReaderName[4]),
                    //"C_ReaderName5", UDBClient.DefColType.COL_VCHAR, t.ReaderName[5] = d_ReaderName[5], Common.GetLength(d_ReaderName[5]),
                    //"C_ReaderName6", UDBClient.DefColType.COL_VCHAR, t.ReaderName[6] = d_ReaderName[6], Common.GetLength(d_ReaderName[6]),
                    //"C_ReaderName7", UDBClient.DefColType.COL_VCHAR, t.ReaderName[7] = d_ReaderName[7], Common.GetLength(d_ReaderName[7])
                 );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK) // OK
                {
                    log.Error("[U:tTerminal] : Fail to Modify Terminal");
                    return false;
                }

                str = string.Format("where L_TID = {0}", tid);
                retVal = SocketManager.UDBClient.dbRecordUpdate("iACUInfo", 12, str,
                    "C_ReaderName0", UDBClient.DefColType.COL_VCHAR, t.ReaderName[0] = d_ReaderName[0], Common.GetLength(d_ReaderName[0]),
                    "C_ReaderName1", UDBClient.DefColType.COL_VCHAR, t.ReaderName[1] = d_ReaderName[1], Common.GetLength(d_ReaderName[1]),
                    "C_ReaderName2", UDBClient.DefColType.COL_VCHAR, t.ReaderName[2] = d_ReaderName[2], Common.GetLength(d_ReaderName[2]),
                    "C_ReaderName3", UDBClient.DefColType.COL_VCHAR, t.ReaderName[3] = d_ReaderName[3], Common.GetLength(d_ReaderName[3]),
                    "C_ReaderName4", UDBClient.DefColType.COL_VCHAR, t.ReaderName[4] = d_ReaderName[4], Common.GetLength(d_ReaderName[4]),
                    "C_ReaderName5", UDBClient.DefColType.COL_VCHAR, t.ReaderName[5] = d_ReaderName[5], Common.GetLength(d_ReaderName[5]),
                    "C_ReaderName6", UDBClient.DefColType.COL_VCHAR, t.ReaderName[6] = d_ReaderName[6], Common.GetLength(d_ReaderName[6]),
                    "C_ReaderName7", UDBClient.DefColType.COL_VCHAR, t.ReaderName[7] = d_ReaderName[7], Common.GetLength(d_ReaderName[7]),
                    "C_WiegandName1", UDBClient.DefColType.COL_VCHAR, t.WiegandName[0] = d_WiegandName[0], Common.GetLength(d_WiegandName[0]),
                    "C_WiegandName2", UDBClient.DefColType.COL_VCHAR, t.WiegandName[1] = d_WiegandName[1], Common.GetLength(d_WiegandName[1]),
                    "C_WiegandName3", UDBClient.DefColType.COL_VCHAR, t.WiegandName[2] = d_WiegandName[2], Common.GetLength(d_WiegandName[2]),
                    "C_WiegandName4", UDBClient.DefColType.COL_VCHAR, t.WiegandName[3] = d_WiegandName[3], Common.GetLength(d_WiegandName[3])
                 );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK) // OK
                {
                    log.Error("[U:iACUInfo] : Fail to Modify ACUInfo");
                    return false;
                }

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // OK
                {
                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else System.Threading.Thread.Sleep(100);

                    //===================================
                    // 베이직에서는 DVR 사용안함
                    // 180223 otk
                    //===================================
                    // DVR
                    //Terminal_DvrInfo pInfo = SystemConfig.m_mapTerminalDVRInfo[tid];
                    //pInfo.dvrID = cbbDVRID.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRID.Text);
                    //pInfo.chnl[0] = cbbDVRCh1.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRCh1.Text);
                    //pInfo.chnl[1] = cbbDVRCh2.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRCh2.Text);
                    //===================================

                    RefreshTerminalAdmin(); // 해당 단말기의 관리자 DB갱신
                    m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_INFOMATION, LOG.PROC_MODIFY, txtID.Text.PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                    SystemConfig.TerminalInfo.Update(t);
                    //View List 수정                    
                    if (onUpdate != null)
                        onUpdate(JOB.PROC_MODIFY, tid);

                    m_socFunc.BroadcastClientModify(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, tid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                    //  이동식은 커맨드 생성안함
                    if (d_installType != 1)
                        m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, tid, "****", cbbBranch.Text.Split(':')[0].Trim());
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Error
                {
                    log.Error("[U:tTerminal] : Fail to Modify Terminal");
                    return false;
                }
            }
            return true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool CheckValidInput(JOB type)
        {
            switch (type)
            {
                case JOB.PROC_INSERT:
                case JOB.PROC_MODIFY:
                    if (!Common.IsNumeric(txtID.Text) || Convert.ToInt32(txtID.Text) <= 0 || Convert.ToInt32(txtID.Text) > Global.MAX_GATEIDNUM)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtName.Text))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                        return false;
                    }

                    if (Common.GetLength(txtName.Text) > SIZE.NAME)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtName.Focus();
                        return false;
                    }
                    if (Common.GetLength(txtLocation.Text) > SIZE.PLACE)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtLocation.Focus();
                        return false;
                    }
                    if (Common.GetLength(txtRemark.Text) > SIZE.REMARK)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtRemark.Focus();
                        return false;
                    }
                    if (dtpRegDate.Value > DateTime.Now)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATE));
                        dtpRegDate.Focus();
                        return false;
                    }

                    break;
                case JOB.PROC_DELETE:
                    if (!Common.IsNumeric(txtID.Text) || Convert.ToInt32(txtID.Text) <= 0 || Convert.ToInt32(txtID.Text) > Global.MAX_GATEIDNUM)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                        return false;
                    }
                    break;
            }
            return true;
        }

        private bool RefreshTerminalAdmin() // 해당 단말기의 관리자 DB갱신
        {
            // 리스트에 있는 사용자에 대한 삭제 ==> 재등록
            byte retVal;
            int uid;
            int tid = Convert.ToInt32(txtID.Text);
            int nCount, nItem;

            string str;
            // Able List 삭제
            nCount = lsvAble.Items.Count;
            for (nItem = 0; nItem < nCount; nItem++)
            {
                uid = Convert.ToInt32(lsvAble.Items[nItem].SubItems[0].Text);
                str = string.Format("where L_TID = {0} and L_UID = {1}", tid, uid);
                retVal = SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", str);
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[D:iTerminalAdmin] Fail to delete admin.!!!");
                    return false;
                }
            }
            // Select List 삽입(읽어보고 없으면 삽입)
            byte[] d_tid = new byte[4];
            byte[] len = new byte[4];

            nCount = lsvSelect.Items.Count;
            for (nItem = 0; nItem < nCount; nItem++)
            {
                uid = Convert.ToInt32(lsvSelect.Items[nItem].SubItems[0].Text);
                str = string.Format("where L_TID = {0} and L_UID = {1}", tid, uid);
                retVal = SocketManager.UDBClient.dbRecordRead("iTerminalAdmin", 1, str,
                            "L_TID", UDBClient.DefColType.COL_LONG, d_tid, 4, len);
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:iTerminalAdmin] Fail to get Terminal admin.!!!");
                    return false;
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iTerminalAdmin", 2,
                                    "L_TID", UDBClient.DefColType.COL_LONG, tid, 4,
                                    "L_UID", UDBClient.DefColType.COL_LONG, uid, 4);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[W:iTerminalAdmin] Fail to write Terminal admin.!!!");
                        return false;
                    }
                }
            }
            return true;
        }

        private void cbbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetAbleAdminList();
        }

        private void cbbTimezone_SelectedIndexChanged(object sender, EventArgs e)
        {
            TimezoneSelectedIndex();
        }

        private void TimezoneSelectedIndex()
        {
            foreach (TimeZoneInfo zone in TimeZoneInfo.GetSystemTimeZones())
            {
                if (cbbTimezone.Text == zone.DisplayName)
                {
                    m_timeZoneinfo = zone;
                    cbbTimezone.SelectedIndex = cbbTimezone.FindString(zone.DisplayName);
                    d_tzBias = (int)-m_timeZoneinfo.BaseUtcOffset.TotalMinutes; ; // 참조 : http://stackoverflow.com/questions/948091/timezoneinfo-to-time-zone-information-structure
                    //double daylightBias = adjustmentRule == null ? -60 : -adjustmentRule.DaylightDelta.TotalMinutes; // Not sure why default is -60, or why this number needs to be negated, but it does.

                    d_tzIndex = 0;
                    d_tzKeyName = zone.Id;
                    return;
                }
            }
            m_timeZoneinfo = TimeZoneInfo.Local;
            cbbTimezone.SelectedIndex = cbbTimezone.FindString(m_timeZoneinfo.DisplayName);
            d_tzBias = (int)-m_timeZoneinfo.BaseUtcOffset.TotalMinutes;
            d_tzIndex = 0;
            d_tzKeyName = m_timeZoneinfo.Id;
        }

        private void cbbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbType.SelectedIndex == 1)
            {
                cbbAreaIn.Enabled = false;
                cbbAreaOut.Enabled = false;
                chkSoftPassback.Enabled = false;
                btnSetReader.Visible = true;
            }
            else
            {
                cbbAreaIn.Enabled = true;
                cbbAreaOut.Enabled = true;
                chkSoftPassback.Enabled = true;
                btnSetReader.Visible = false;
            }
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            if (lsvAble.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvAble.SelectedItems.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvAble.SelectedItems[i].Text);
                    lvi.SubItems.Add(lsvAble.SelectedItems[i].SubItems[1].Text);
                    lsvSelect.Items.Add(lvi);
                }

                for (int i = lsvAble.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvAble.Items.RemoveAt(lsvAble.SelectedItems[i].Index);
                }
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            if (lsvSelect.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvSelect.SelectedItems.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvSelect.SelectedItems[i].Text);
                    lvi.SubItems.Add(lsvSelect.SelectedItems[i].SubItems[1].Text);
                    lsvAble.Items.Add(lvi);
                }

                for (int i = lsvSelect.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvSelect.Items.RemoveAt(lsvSelect.SelectedItems[i].Index);
                }
            }
        }

        private void btnRightAll_Click(object sender, EventArgs e)
        {
            if (lsvAble.Items.Count > 0)
            {
                for (int i = 0; i < lsvAble.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvAble.Items[i].Text);
                    lvi.SubItems.Add(lsvAble.Items[i].SubItems[1].Text);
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
                    ListViewItem lvi = new ListViewItem(lsvSelect.Items[i].Text);
                    lvi.SubItems.Add(lsvSelect.Items[i].SubItems[1].Text);
                    lsvAble.Items.Add(lvi);
                }

                lsvSelect.Items.Clear();
            }
        }

        bool CheckNecessaryField()
        {
            // 단말기 필수 입력 항목 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
            //long cnt = 0;
            for (int i = 0; i < SystemConfig.ServerConfig.NecessityField.nfCntTerminal; i++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Terminal[i].Necessify) // 필수 입력항목이면
                {
                    if (!IsInputNecessityField(i))
                    {
                        string str;
                        str = SystemConfig.ServerConfig.NecessityField.Terminal[i].Title + ":" + MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NECESSITY_FIELD);
                        MessageBoxEx.Show(str);
                        return false;
                    }
                }
            }
            return true;
        }

        bool IsInputNecessityField(int index)
        {
            // 필수 입력 항목 입력 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // ID
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // Name
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH); // 사업장
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_ENTER);
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_EXIT);
            //	theApp.nfTerminal[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_ADMIN);

            switch (index)
            {
                case 0: // ID
                    if (string.IsNullOrEmpty(txtID.Text)) return false;
                    break;
                case 1: // Name
                    if (string.IsNullOrEmpty(txtName.Text)) return false;
                    break;
                case 2: // 사업장
                    if (cbbBranch.SelectedIndex == 0 || cbbBranch.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 3: // 위치
                    if (string.IsNullOrEmpty(txtLocation.Text)) return false;
                    break;
                case 4: // 구역입구
                    if (cbbAreaIn.SelectedIndex == 0 || cbbAreaIn.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 5: // 구역출구
                    if (cbbAreaOut.SelectedIndex == 0 || cbbAreaOut.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 6: // 지정된 관리자
                    if (lsvSelect.Items.Count == 0) return false;
                    break;
            }
            return true;
        }

        //DVR
        private void SetDVRInfo(int nType, int nTid)
        {
            switch (nType)
            {
                case 0:	//신규
                    {
                        Terminal_DvrInfo pTerminalDVRInfo = new Terminal_DvrInfo();
                        pTerminalDVRInfo.dvrID = cbbDVRID.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRID.Text);
                        pTerminalDVRInfo.chnl[0] = cbbDVRCh1.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRCh1.Text);
                        pTerminalDVRInfo.chnl[1] = cbbDVRCh2.SelectedIndex == 0 ? 0 : Convert.ToInt32(cbbDVRCh2.Text);

                        //SystemConfig.m_mapTerminalDVRInfo[nTid] = pTerminalDVRInfo;
                        if (SystemConfig.m_mapTerminalDVRInfo == null) SystemConfig.m_mapTerminalDVRInfo = new Dictionary<int, Terminal_DvrInfo>();
                        SystemConfig.m_mapTerminalDVRInfo.Remove(nTid);
                        SystemConfig.m_mapTerminalDVRInfo.Add(nTid, pTerminalDVRInfo);
                    }
                    break;
                case 1:
                    {
                        Terminal_DvrInfo pTerminalDVRInfo = SystemConfig.m_mapTerminalDVRInfo[nTid];
                        if (pTerminalDVRInfo != null)
                        {
                            if (pTerminalDVRInfo.dvrID == 0)
                                cbbDVRID.SelectedIndex = 0;
                            else
                                cbbDVRID.Text = pTerminalDVRInfo.dvrID.ToString();

                            if (pTerminalDVRInfo.chnl[0] == 0)
                                cbbDVRCh1.SelectedIndex = 0;
                            else
                                cbbDVRCh1.Text = pTerminalDVRInfo.chnl[0].ToString();
                            if (pTerminalDVRInfo.chnl[1] == 0)
                                cbbDVRCh2.SelectedIndex = 0;
                            else
                                cbbDVRCh2.Text = pTerminalDVRInfo.chnl[1].ToString();
                        }

                        if (SystemConfig.m_mapDVRInfo.ContainsKey(pTerminalDVRInfo.dvrID))
                        {
                            DvrInfo pDVRInfo = SystemConfig.m_mapDVRInfo[pTerminalDVRInfo.dvrID];
                            txtDVRIP.Text = pDVRInfo.dvrIP;
                        }
                    }
                    break;
            }
        }

        private void cbbDVRID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbDVRID.SelectedIndex == 0) return;

            int nSel = Convert.ToInt32(cbbDVRID.Text);

            if (nSel < 0)
            {
                return;
            }

            if (SystemConfig.m_mapDVRInfo.ContainsKey(nSel))
            {
                DvrInfo pDVRInfo = SystemConfig.m_mapDVRInfo[nSel];
                txtDVRIP.Text = pDVRInfo.dvrIP;
                //GetDlgItem(IDC_ED_DVRIP)->SetWindowText(m_dvrIP);
            }
            else
            {
                txtDVRIP.Text = "";
            }
        }

        private void InfoTerminalFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        private void btnSetReader_Click(object sender, EventArgs e)
        {
            SetReaderNameFm dlg = new SetReaderNameFm();
            dlg.m_TerminalID = Convert.ToInt32(txtID.Text);
            dlg.m_procType = m_procType;
            dlg.onUpdate += new SetReaderNameFm.UpdateDelegate(itf_onUpdate);
            dlg.ShowDialog(this);
        }

        void itf_onUpdate(int Type, string[] readerName, string[] wiegandName)
        {
            if (Type == 1)
            {
                d_ReaderName = readerName;
                d_WiegandName = wiegandName;
            }
        }

        private void InfoTerminalFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void InfoTerminalFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

    }
}
