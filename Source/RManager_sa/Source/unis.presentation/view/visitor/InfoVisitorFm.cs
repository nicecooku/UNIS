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
using System.IO;
using unis.socket;
using unis.common.converter;
using System.Drawing.Drawing2D;
using unis.socket.client;
using System.Runtime.InteropServices;
using unis.presentation.popup;
using UNIONCOMM.SDK.UCBioBSP;
using System.Diagnostics;
using unis.controls;
using unis.presentation.view.employee;


namespace unis.presentation.view.visitor
{
#if _UNIS_BASIC
    public partial class InfoVisitorFm : BasicStyle3Fm_Basic
#else
    public partial class InfoVisitorFm : BasicStyle3Fm
#endif
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB info, int id);
        public event UpdateDelegate onUpdate;

        //멤버번수
        #region Database field
        int d_id;               //사용자 ID
        string d_name;          //사용자 이름
        string d_unique;        //고유번호
        string d_address;       //주소
        string d_remark;
        int d_type;             //타입
        string d_regdate;       //등록일자
        int d_optdatelimit;
        string d_datelimit;
        string d_office;
        string d_post;
        string d_company;
        string d_info;
        string d_accessgroup;
        string d_goal;
        string d_target;


        //string d_staff;

        //string d_authority;
        //string d_work;
        //string d_meal;
        //string d_money;
        string d_phone;
        string d_email;


        //      int m_nAuthTypeSelectCount;
        int d_authvalue;

        string d_password;
        //string d_cardnum;
        int d_identify;
        int d_verifylevel;

        string d_passbackstatus;
        //string d_notice;
        //int d_isnotice;
        //string d_usermsg;
        //string d_indexno;
        int d_blacklist;
#if _CRYPTO
	string	d_remotepwd;
#else
        //string	d_remotepwd[SIZE_REMOTEPWD+1];	
        //string d_remotepwd;
#endif

        //int d_logonlocked;
        int d_exceptpassback;
        //int d_Partition;

        // Finger Data(textFIR의 BIN Data)
        int d_iswidechar;
        string d_textfir;
        // Picture Data(Binary)
        byte[] d_picture;
        int l_picture;


        //VoipData
        //int d_voipused;
        //int d_dooropen;
        //int d_autoanswer;
        //int d_enablemeta1;
        //int d_enablemeta2;
        //int d_ringcount1;
        //int d_ringcount2;
        //string d_loginid1;
        //string d_loginid2;
        //string d_sipaddr1;
        //string d_sipaddr2;


        // Card Layout Data
        //int d_cardsize;
        //int d_cardtype;
        //int d_readtype;
        //int d_templatesize;
        //int d_templatecount;
        //int d_index;
        //int d_sector;
        //int d_block;
        //int d_start;
        //int d_length;
        //int d_keytype;
        //BYTE d_keyvalue[20];	

        // Face
        int d_Face1toN;
        int d_Iris1toN;


        // Mobile key
        int d_mobile_keytype = 1;
        int d_imkeyissue = 0;   //저장시 즉시발급
        string d_mobilephone = "";
        string d_countrycode = "";
        string d_mobile_period = "";
        byte[] d_uuid = new byte[SIZE.UUID];
        string d_keyno = "";

        #endregion

        int longSize = 4;
        bool m_ChangedFinger;
        bool m_ChangedRFID;

        string m_strOldAccessGroup;

        //UCBioAPI
        UCBioAPI.Type.WINDOW_OPTION winOption;
        //short openedDeviceID;
        UCBioAPI.Type.HFIR hEnrolledFIR;
        UCBioAPI.Type.FIR_TEXTENCODE m_curFIR;


        JOB m_procType;
        public int UserID { get; set; }

        DBFunction m_dbFunc = new DBFunction();
        SocketFunction m_socFunc = new SocketFunction();

        //bool m_bInitRemotePwd;

        public InfoVisitorFm(JOB procType)
        {
            InitializeComponent();

            if (Global.MainFormSize.Height <= 768)
                this.Height = 748;

            m_procType = procType;
            //TopSize = new Size(this.Width, 40);

            try
            {
                Region = System.Drawing.Region.FromHrgn(WinAPI.CreateRoundRectRgn(0, 0, Width, Height, 5, 5));
            }
            catch (Exception)
            { }

            //InitControlText();

            //        expando_card.Collapsed = true;
            //      expando_pwd.Collapsed = true;
            //    expando_face.Collapsed = true;

            this.winOption = new UCBioAPI.Type.WINDOW_OPTION();
            this.hEnrolledFIR = null;
            //this.openedDeviceID = UCBioAPI.Type.DEVICE_ID.NONE;

            m_curFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
            m_curFIR.TextFIR = null;
            m_curFIR.IsWideChar = false;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onClientInfo);
        }

        private void InfoVisitorFm_Load(object sender, EventArgs e)
        {
            // Edit 입력 자릿수 결정
            if (SystemConfig.ServerConfig.uidCipher > 0) txtID.MaxLength = SystemConfig.ServerConfig.uidCipher;
            else txtID.MaxLength = Global.MAX_USERIDEDITSIZE;
            if (SystemConfig.ServerConfig.uniqueCipher > 0) txtUnique.MaxLength = SystemConfig.ServerConfig.uniqueCipher;
            else txtUnique.MaxLength = SIZE.UNIQUEID;

            txtName.MaxLength = SIZE.NAME;
            txtVisitorOffice.MaxLength = SIZE.COMPANY;
            txtVisitorInfo.MaxLength = SIZE.INFO;
            txtTel.MaxLength = SIZE.PHONE;
            txtEmail.MaxLength = SIZE.EMAIL;
            txtAddress.MaxLength = SIZE.ADDRESS;
            txtEtc.MaxLength = SIZE.ETC;
            txtVisitGoal.MaxLength = SIZE.GOAL;
            txtVisitTarget.MaxLength = SIZE.TARGET;
            txtInputPwd.MaxLength = SIZE.PASSWORD;
            txtConfirmPwd.MaxLength = SIZE.PASSWORD;
            dtRegDate.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYMDHMS0);
            dtLimitStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtLimitEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            //
            lblCombination.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COMBINATION);
            chkFp.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            //          chkFpCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            chkPw.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            chkCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            chkMobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);

            // Verify Level 1-9
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL0);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL1);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL2);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL3);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL4);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL5);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL6);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL7);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL8);
            cbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL9);

            // Register Level 1-9
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL1);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL2);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL3);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL4);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL5);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL6);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL7);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL8);
            cbRegLevel.Items.Add(Global.DEF_MARK_LEVEL9);

            //g_InitInfo0.SecurityLevelForEnroll


            this.winOption = new UCBioAPI.Type.WINDOW_OPTION();
            this.hEnrolledFIR = null;
            //this.openedDeviceID = UCBioAPI.Type.DEVICE_ID.NONE;

            /*
            m_curFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
            m_curFIR.TextFIR = null;
            m_curFIR.IsWideChar = false;
            */

            //m_nAuthTypeSelectCount = 0;

            cbAndor.Items.Add("OR");
            cbAndor.Items.Add("AND");
            cbAndor.SelectedIndex = 0;

            RefreshContent();

            // 관리자 권한 세분
            if (m_procType == JOB.PROC_INSERT)
            {
                btnFinish.Visible = false;
                btnBlacklist.Visible = false;

                InitializeData();

            }
            else if (m_procType == JOB.PROC_MODIFY)
            {
                btnFinish.Visible = true;
                txtID.Enabled = false; // 수정시 ID 변경 못함
                if (SystemConfig.ServerConfig.Gerneral.blacklist == 1)
                    btnBlacklist.Visible = true;
                else
                    btnBlacklist.Visible = false;

                if (SystemConfig.LogonInfo.auth.Blacklist_change)
                    btnBlacklist.Enabled = true;
                else
                    btnBlacklist.Enabled = false;

                SetDataToView();

                // 권한 처리
                if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자
                {
                    cbVisitPost.Enabled = false;
                    cbVisitPost.Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo, SystemConfig.LogonInfo.cPost);
                    cbVisitOffice.Enabled = false;
                    cbVisitOffice.Text = Common.GetCodeNameString(SystemConfig.BranchInfo, SystemConfig.LogonInfo.cOffice);
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
                {
                    cbVisitOffice.Enabled = false;
                    cbVisitOffice.Text = Common.GetCodeNameString(SystemConfig.BranchInfo, SystemConfig.LogonInfo.cOffice);
                }

                CheckAuthMode(); // RQA Unis_0546
            }

#if _UNIS_BASIC
            ChangedBtnColor_UNIS_Basic();
            expando_mobileKey.Hide();
            btnBlacklist.Hide();
            chkMobileKey.Hide();
#endif
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // 기본 정보
            grbBasic.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO);
            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID);
            lblVisitorCompany.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_COMPANY);
            lblVisitorInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_INFO);
            lblTel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            lblEmail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);
            lblAddress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS);
            lblEtc.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
            lblRegDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);
            lblLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);


            // 방문 정보
            gbVisitInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_INFO);
            lblVisitBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH);
            lblVisitDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_DEPARTMENT);
            lblVisitTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PERSON);
            lblVisitPerpose.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PURPOSE);
            lblAccessGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            lblVisitPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PERIOD);

            // 인증 수단
            grbAuthType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);

            // 사진 정보
            grbPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE_INFO);
            btnCapturePicture.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CAPTURE);
            btnAddPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDeletePicture.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);

            // 지문 정보
            expando_finger.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FP_INFO);
            lblRegLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGISTLEVEL);
            lblAuthenLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHLEVEL);
            chkIdentify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
            btnEnroll.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ENROLL);
            btnDeleteFinger.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //btnDuress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS_FINGER);

            // 카드 정보
            expando_card.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_INFO);
            btnReadCard.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CARD_READING);
            btnAddCard.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDeleteCard.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);

            // 비밀번호 정보
            expando_pwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_INFO);
            lblInputPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTPWD);
            lblConfirmPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRMPWD);

            // MobileKey
            expando_mobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_INFO);
            //rdbMobile_Once.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_ONCE);
            //rdbMobile_Period.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_PERIOD);
            lblMkeyPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);
            lblMobile_CoutryCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COUNTRY_CODE);
            chkImkeyIssue.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_IMMEDIATELY_ISSUE);
            lblMobile_PhoneNumber.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER);
            btnDiscard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DISCARD);

            // 얼굴 정보
            //expando_face.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FACE_INFO);
            //chkFaceIndentify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
            //btnRegFace.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            //btnAddFace.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            //btnDeleteFace.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            //btnAdminRestrict.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ADMIN_RESTRICT);

            // 하단 버튼
            //	MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnClose.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDM_VISIT_FINISH);
            btnBlacklist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST);
            btnVisitorSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_VISITOR_SEARCH);

            //MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            //관리자 권한 세분
            if (m_procType == JOB.PROC_INSERT)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_VISITOR_INSERT);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_VISITOR_ADD);

                btnProcess.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
                this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
                this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
                this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            }
            else if (m_procType == JOB.PROC_MODIFY)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_VISITOR_MODIFY);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_VISITOR_MODIFY);

                btnProcess.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
                this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_green;
                this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_green_click;
                this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_green;
            }


        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnFinish.Font = Font;
            btnBlacklist.Font = Font;
            btnProcess.Font = Font;
            btnClose.Font = Font;

            btnAddPicture.Font = Font;
            btnDeletePicture.Font = Font;
            btnCapturePicture.Font = Font;
            btnVisitorSearch.Font = Font;

            taskPane1.Font = Font;
            expando_finger.Font = Font;
            expando_pwd.Font = Font;
            expando_card.Font = Font;
            btnEnroll.Font = Font;
            btnDeleteFinger.Font = Font;
            btnReadCard.Font = Font;
            btnAddCard.Font = Font;
            btnDeleteCard.Font = Font;


        }



        private void RefreshContent()
        {
            //string strQuery;

            //권한에 따른 소속정보 리스트 작업
            if (SystemConfig.LogonInfo.auth.mgrScope == 0)  //부서관리자    ==> 사업장 정보 변경 안됨
            {
                cbVisitOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbVisitOffice.SelectedIndex = 0;
                cbVisitOffice.Enabled = false;

                cbVisitPost.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                cbVisitPost.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));
                cbVisitPost.SelectedIndex = 1;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1)  //사업장 관리자
            {
                // 자기사업장 & 미지정만 표시
                cbVisitOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbVisitOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbVisitOffice.SelectedIndex = 1;

                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbVisitPost.Items.Add(Common.GetCodeNameString(cn));
                }
                cbVisitPost.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

            }
            else // 전체 관리자
            {
                foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
                {
                    cbVisitOffice.Items.Add(Common.GetCodeNameString(cn));
                }
                cbVisitOffice.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbVisitPost.Items.Add(Common.GetCodeNameString(cn));
                }
                cbVisitPost.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));
            }

            foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
            {
                cbAccessGroup.Items.Add(Common.GetCodeNameString(cn));
            }

            foreach (CodeName anti in SystemConfig.AntiPassbackInfo.GetCodeNames())
            {
                cbArea.Items.Add(string.Format("{0} : {1}", anti.Code, anti.Name));
            }

            //      foreach (UserCard uc in SystemConfig.UserCardInfo.GetUserCardList(UserID))
            //    {
            //         lsCardList.Items.Add(uc.CardNum);
            //     }
        }

        private void InitializeData()
        {
            RequestBlankID();   //다음 빈자리 ID 서버에게 요청함 by kks

            txtName.Text = "";
            dtRegDate.Value = DateTime.Now;

            //if (SystemConfig.ServerConfig.Gerneral.uniquetype == 1)  남아공 요청 2019.06.10
            //{
            //    txtUnique.Enabled = false;
            //    txtUnique.Text = txtID.Text;
            //}
            //else
            {
                txtUnique.Text = "";
            }


            dtLimitStart.Value = dtLimitEnd.Value = DateTime.Now;
            chkIdentify.Checked = true;
            //cbRegLevel.SelectedIndex = 0;
            cbRegLevel.SelectedIndex = (int)Global.BioAPI_initInfo0.SecurityLevelForEnroll - 1;
            cbVerifyLevel.SelectedIndex = 0;
            cbVisitOffice.SelectedIndex = 0;
            cbVisitPost.SelectedIndex = 0;

            cbArea.SelectedIndex = cbArea.FindString(Global.NONE_DEFINED);  //미지정

            cbAndor.SelectedIndex = 0;
            //         m_nAuthTypeSelectCount = 0;
            chkFp.Checked = false;
            chkPw.Checked = false;
            chkCard.Checked = false;
            chkMobileKey.Checked = false;

            EnableFP(false);
            EnablePW(false);
            EnableCard(false);
            EnableMobileKey(false);
            //           chkFpCard.Checked = false;

            cbAccessGroup.SelectedIndex = 0;
            m_strOldAccessGroup = Global.NONE_DEFINED;

            txtVisitTarget.Text = "";
            txtVisitGoal.Text = "";
            txtVisitorOffice.Text = "";
            txtVisitorInfo.Text = "";
            txtTel.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtEtc.Text = "";
            txtCardNumber.Text = "";
            txtInputPwd.Text = "";
            txtConfirmPwd.Text = "";

            cbArea.SelectedIndex = 0;
            lsbCard.Items.Clear();

            //지문정보 초기화
            m_curFIR.TextFIR = null;
            //사진정보 초기화
            picVisitorPicture.Image = null;

            //모바일키 날짜 초기화
            dtpMobile_Start.Value = DateTime.Now;
            dtpMobile_End.Value = DateTime.Now.AddDays(365);
            txtMobile_CountryCode.Text = "";
            txtMobile_PhoneNumber.Text = "";
            chkImkeyIssue.Checked = false;

            txtName.Focus();
        }

        private void RequestBlankID()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_BLANKID;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = 2; // 방문자 ID 요청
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
            //txtID.Text = BitConverter.ToInt32(bArrUsrID, 0).ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');

        }

        private void SetDataToView()
        {
            string str;

            DBFunction dbFunc = new DBFunction();
            User user = dbFunc.GetUser(UserID);
            Visitor visitor = dbFunc.GetVisitor(UserID);

            if (user == null)
            {
                user = dbFunc.GetUser(UserID);
                if (user == null)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_ID));
                    // 관련 자료들 모두 삭제
                    str = string.Format("where L_Id = {0}", UserID);
                    SocketManager.UDBClient.dbRecordDelete("tEmploye", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserFinger", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserCard", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserPicture", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserFace", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserIris", str);
                    return;
                }
            }
            if (visitor == null)
                MessageBoxEx.Show("There is no information to tVisitor database.");

            txtID.Text = UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            txtName.Text = user.Name;

            if (user.RegDate.Length == 14)
                dtRegDate.Value = new DateTime(int.Parse(user.RegDate.Remove(4)), int.Parse(user.RegDate.Remove(0, 4).Remove(2)), int.Parse(user.RegDate.Remove(0, 6).Remove(2)), int.Parse(user.RegDate.Remove(0, 8).Remove(2)), int.Parse(user.RegDate.Remove(0, 10).Remove(2)), int.Parse(user.RegDate.Remove(0, 12)));
            else
                dtRegDate.Value = DateTime.Now;

            if (user.DateLimit.Length == 16)
            {
                dtLimitStart.Value = new DateTime(int.Parse(user.DateLimit.Substring(0, 4)),
                                                  int.Parse(user.DateLimit.Substring(4, 2)),
                                                  int.Parse(user.DateLimit.Substring(6, 2)));
                dtLimitEnd.Value = new DateTime(int.Parse(user.DateLimit.Substring(8, 4)),
                                                int.Parse(user.DateLimit.Substring(12, 2)),
                                                int.Parse(user.DateLimit.Substring(14, 2)));
            }
            else
            {
                dtLimitStart.Value = dtLimitEnd.Value = DateTime.Now;
            }

            txtUnique.Text = user.Unique;
            txtInputPwd.Text = txtConfirmPwd.Text = user.Password;
            txtVisitTarget.Text = visitor.Target;
            txtVisitGoal.Text = visitor.Goal;
            txtVisitorOffice.Text = visitor.Company;
            txtVisitorInfo.Text = visitor.Info;
            txtTel.Text = visitor.Phone;
            txtEmail.Text = visitor.Email;
            txtAddress.Text = visitor.Address;
            txtEtc.Text = visitor.Remark;
            //cbArea.SelectedIndex = cbArea.FindString(user.PassbackStatus);
            cbArea.SelectedIndex = user.PassbackStatus.Length > 0 ? cbArea.FindString(user.PassbackStatus) : cbArea.FindString(Global.NONE_DEFINED);
            m_strOldAccessGroup = user.AccessGroup; // 권한 밖의 출입그룹 지정자의 정보변경시 이전 출입그룹을 그대로 지정해주기 위해 이전코드 보관함.

            cbVisitOffice.SelectedIndex = cbVisitOffice.FindString(string.IsNullOrEmpty(visitor.Office) ? Global.NONE_DEFINED : visitor.Office);
            cbVisitPost.SelectedIndex = cbVisitPost.FindString(string.IsNullOrEmpty(visitor.Post) ? Global.NONE_DEFINED : visitor.Post);
            cbAccessGroup.SelectedIndex = cbAccessGroup.FindString(string.IsNullOrEmpty(user.AccessGroup) ? Global.NONE_DEFINED : user.AccessGroup);


#if true // 확장된 인증 수단
            byte[] auth_ex = new byte[2];
            Common.memcpy(auth_ex, 0, user.AuthValue);

            //memcpy(&up, &auth_ex[0], sizeof(USER_PROPERTY));
            //memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));
            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte(auth_ex[0]);
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up_ex.SetByte(auth_ex[1]);

            chkFp.Checked = up.finger;
            chkPw.Checked = up.password;
            chkCard.Checked = up.card;
            //chkFace.Checked = up_ex.face;
            chkMobileKey.Checked = up_ex.mobilekey;
            //chkIRIS.Checked = up_ex.iris;
            cbAndor.SelectedIndex = up.operation ? 1 : 0;
#else
            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte((byte)user.AuthValue);
            DisplayAuthProperty(up);
#endif




            //방문객 사진
            //UserPicture usrPicture = SystemConfig.UserPictureInfo.GetUserPicture(UserID);
            UserPicture usrPicture = m_dbFunc.GetUserPictuer(UserID);
            if (usrPicture != null && usrPicture.Picture != null && usrPicture.Picture.Length > 0)
            {
                byte[] bArrPicture = usrPicture.Picture;
                int i = 0;
                byte[] bArrLen = new byte[4];
                for (i = 0; i < 4; i++)
                {
                    bArrLen[i] = bArrPicture[i + 4];
                }
                int nLen = BitConverter.ToInt32(bArrLen, 0);
                byte[] bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = bArrPicture[i + 8];
                }
                if (bimgArr.Length > 0)
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap bmp = new Bitmap(ms);
                    picVisitorPicture.Image = bmp;
                }
            }


            // 카드 정보            
            List<UserCard> usrCardList = dbFunc.GetUserCard(UserID);
            foreach (UserCard item in usrCardList)
            {
                lsbCard.Items.Add(item.CardNum);
            }
            //if (SystemConfig.UserCardInfo != null)
            //{
            //    UserCard[] usrCardArr = SystemConfig.UserCardInfo.GetUserCardList(UserID).ToArray();
            //    for (int ucidx = 0; ucidx < usrCardArr.Length; ucidx++)
            //    {
            //        lsbCard.Items.Add(usrCardArr[ucidx].CardNum);
            //    }
            //}

            //지문데이터 처리          
            UserFinger usrFinger = dbFunc.GetUserFinger(UserID);
            //UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(UserID);
            //if (usrFinger != null && usrFinger.TextFIR != null)
            if (usrFinger != null && !string.IsNullOrEmpty(usrFinger.strTextFIR))
            {
                m_curFIR.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                m_curFIR.TextFIR = usrFinger.strTextFIR;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                usrFinger.strTextFIR = "";

            }
            chkIdentify.Checked = Convert.ToBoolean(user.Identify); //Face 1to N
            cbRegLevel.SelectedIndex = (int)Global.BioAPI_initInfo0.SecurityLevelForEnroll - 1;
            cbVerifyLevel.SelectedIndex = user.VerifyLevel;


            EnableAccessMeasure();

            // Mobile Key     
            dtpMobile_Start.Enabled = true;
            dtpMobile_End.Enabled = false;
            UserMobileKey usrImkey = dbFunc.GetUserMobileKey(UserID);

            if (usrImkey != null)
            {
                chkImkeyIssue.Checked = usrImkey.NowIssue == 1 ? true : false;
                if (string.IsNullOrEmpty(usrImkey.period))
                {
                    dtpMobile_Start.Value = DateTime.Now;
                    dtpMobile_End.Value = DateTime.Now.AddDays(365);
                }
                else
                {
                    dtpMobile_Start.Value = new DateTime(int.Parse(usrImkey.period.Substring(0, 4)), int.Parse(usrImkey.period.Substring(4, 2)), int.Parse(usrImkey.period.Substring(6, 2)));//,
                    //0, 0, 0);
                    //int.Parse(usrImkey.period.Substring(8, 2)), int.Parse(usrImkey.period.Substring(10, 2)), 0);
                    dtpMobile_End.Value = new DateTime(int.Parse(usrImkey.period.Substring(12, 4)), int.Parse(usrImkey.period.Substring(16, 2)), int.Parse(usrImkey.period.Substring(18, 2)));//,
                    //23, 59, 59);
                    //int.Parse(usrImkey.period.Substring(20, 2)), int.Parse(usrImkey.period.Substring(22, 2)), 0);
                }

                Common.memcpy(d_uuid, 0, usrImkey.UUID, 0, SIZE.UUID);
                d_keyno = usrImkey.KeyNo;

                txtMobile_CountryCode.Text = usrImkey.CountryCode;
                txtMobile_PhoneNumber.Text = usrImkey.MobilePhone;

                if (usrImkey.UUID == null || string.IsNullOrEmpty(Common.GetString(usrImkey.UUID)))
                {
                    dtpMobile_Start.Enabled = true;
                    dtpMobile_End.Enabled = false;
                    txtMobile_CountryCode.Enabled = true;
                    txtMobile_PhoneNumber.Enabled = true;
                    chkImkeyIssue.Enabled = true;
                }
                else
                {
                    dtpMobile_Start.Enabled = false;
                    dtpMobile_End.Enabled = false;
                    txtMobile_CountryCode.Enabled = false;
                    txtMobile_PhoneNumber.Enabled = false;
                    chkImkeyIssue.Enabled = false;
                }
            }
            else
            {
                dtpMobile_Start.Enabled = true;
                dtpMobile_End.Enabled = false;
                txtMobile_CountryCode.Enabled = true;
                txtMobile_PhoneNumber.Enabled = true;
                chkImkeyIssue.Enabled = true;

                dtpMobile_Start.Value = DateTime.Now;
                dtpMobile_End.Value = DateTime.Now.AddDays(365);
            }

            if (chkMobileKey.Checked)
                GetMobileKeyStatus();


        }

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|EMF-Plus (*.emf)|*.emf|EMF-Dual (*.emf)|*.emf|EMF (*.emf)|*.emf|PNG (*.png)|*.png|GIF (*.gif)|*.gif|TIFF (*.tif)|*.tif |All file(*.*)|*.*";
            ofd.FilterIndex = 2;
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
                Bitmap nimg = new Bitmap(fs);
                //Bitmap newImage = new Bitmap(320, 240);
                Bitmap newImage = new Bitmap(160, 120);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                    gr.DrawImage(nimg, new Rectangle(0, 0, 160, 120));
                }
                picVisitorPicture.Image = newImage;
                fs.Close();
            }
        }

        private void cbAuthType_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableAccessMeasure();
        }


        private void EnableAccessMeasure()
        {
            EnableFP(chkFp.Checked);
            EnablePW(chkPw.Checked);
            EnableCard(chkCard.Checked);
            EnableMobileKey(chkMobileKey.Checked);

            //switch (cbAuthType.SelectedIndex)
            //{
            //    case 0: // FP
            //        EnableFP(true);
            //        EnablePW(false);
            //        EnableCard(false);
            //        break;
            //    case 1: // FpCard
            //        EnableFP(true);			// 지문카드 2006.12.14
            //        EnablePW(false);
            //        EnableCard(false);
            //        break;
            //    case 2: // PW
            //        EnableFP(false);
            //        EnablePW(true);
            //        EnableCard(false);
            //        break;
            //    case 3: // Card
            //        EnableFP(false);
            //        EnablePW(false);
            //        EnableCard(true);
            //        break;
            //    case 4: // Card or FP
            //        EnableFP(true);
            //        EnablePW(false);
            //        EnableCard(true);
            //        break;
            //    case 5: // Card and FP
            //        EnableFP(true);
            //        EnablePW(false);
            //        EnableCard(true);
            //        chkIdentify.Checked = false;
            //        chkIdentify.Enabled = false;
            //        break;
            //    case 6: // Card or PW
            //        EnableFP(false);
            //        EnablePW(true);
            //        EnableCard(true);
            //        break;
            //    case 7: // Card and PW
            //        EnableFP(false);
            //        EnablePW(true);
            //        EnableCard(true);
            //        break;
            //    case 8: // (ID and FP) or (Card and FP)
            //        EnableFP(true);
            //        EnablePW(false);
            //        EnableCard(true);
            //        chkIdentify.Checked = false;
            //        chkIdentify.Enabled = false;
            //        break;
            //    case 9: // (ID and PW) or (Card and PW)
            //        EnableFP(false);
            //        EnablePW(true);
            //        EnableCard(true);
            //        break;
            //    case 10:
            //    case 11:
            //        EnableFP(true);
            //        EnablePW(true);
            //        EnableCard(false);
            //        break;
            //    case 12:
            //        EnableFP(true);
            //        EnablePW(true);
            //        EnableCard(true);
            //        break;

            //}
        }

        private void EnableFP(bool bFlag)
        {
            expando_finger.Collapsed = !bFlag;

            btnEnroll.Enabled = bFlag;
            chkIdentify.Enabled = bFlag;
            cbVerifyLevel.Enabled = bFlag;
            cbRegLevel.Enabled = bFlag;
        }

        private void EnablePW(bool bFlag)
        {
            expando_pwd.Collapsed = !bFlag;

            txtInputPwd.Enabled = bFlag;
            txtConfirmPwd.Enabled = bFlag;
        }

        private void EnableCard(bool bFlag)
        {
            expando_card.Collapsed = !bFlag;

            txtCardNumber.Enabled = bFlag;
            lsbCard.Enabled = bFlag;
            btnReadCard.Enabled = bFlag;
            btnAddCard.Enabled = bFlag;
            btnDeleteCard.Enabled = bFlag;
        }

        //방문객 히스토리 검색창
        private void btnVisitorSearch_Click(object sender, EventArgs e)
        {
            InfoGetVisitedFm addDlg = new InfoGetVisitedFm();
            addDlg.onUpdate += new InfoGetVisitedFm.UpdateDelegate(addDlg_onUpdate);
            addDlg.ShowDialog(this);
        }

        void addDlg_onUpdate(InfoGetVisitedFm infoGetVisted)
        {
            InitializeData();

            txtName.Text = this.d_name = infoGetVisted.d_name;
            txtUnique.Text = this.d_unique = infoGetVisted.d_unique;
            txtEtc.Text = this.d_remark = infoGetVisted.d_remark;
            this.d_regdate = infoGetVisted.d_regdate;
            txtTel.Text = this.d_phone = infoGetVisted.d_phone;
            this.d_info = infoGetVisted.d_info;
            txtEmail.Text = this.d_email = infoGetVisted.d_email;
            this.txtVisitorOffice.Text = this.d_company = infoGetVisted.d_company;
            this.txtAddress.Text = this.d_address = infoGetVisted.d_address;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (m_procType == JOB.PROC_INSERT) //사원 추가
            {
                if (!SystemConfig.LogonInfo.auth.Emp_add)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER));
                    return;
                }
                if (Regist())
                    InitializeData();

            }
            else if (m_procType == JOB.PROC_MODIFY) // 사원 수정
            {
                if (!SystemConfig.LogonInfo.auth.Emp_mod)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MOD_USER));
                    return;
                }
                if (Modify())
                    Close();
            }
            //m_bInitRemotePwd = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool CheckValidInput(JOB type)
        {
            if (SystemConfig.ServerConfig.Gerneral.useVid > 0)
            {
                if (SystemConfig.ServerConfig.Gerneral.maxVid > 0 && (Convert.ToInt32(txtID.Text) < SystemConfig.ServerConfig.Gerneral.minVid || Convert.ToInt32(txtID.Text) > SystemConfig.ServerConfig.Gerneral.maxVid))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                    return false;
                }
            }
            // 필수 입력 Check
            switch (type)
            {
                case JOB.PROC_INSERT:
                    if (string.IsNullOrEmpty(txtID.Text) || int.Parse(txtID.Text) <= 0 || int.Parse(txtID.Text) > Global.MAX_USERIDNUM)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                        txtID.Focus();
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtName.Text))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                        txtName.Focus();
                        return false;
                    }
                    if (Common.GetLength(txtName.Text) > SIZE.NAME)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtName.Focus();
                        return false;
                    }
                    //if (!string.IsNullOrEmpty(txtEmail.Text) && !new RegexUtilities().IsValidEmail(txtEmail.Text))
                    //{
                    //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_EMAIL));
                    //    txtEmail.Focus();
                    //    return false;
                    //}
                    if (dtLimitStart.Value > dtLimitEnd.Value)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA));
                        dtLimitStart.Focus();
                        return false;
                    }
                    break;
                case JOB.PROC_MODIFY:
                    if (string.IsNullOrEmpty(txtID.Text) || int.Parse(txtID.Text) <= 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                        txtID.Focus();
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtName.Text))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                        txtName.Focus();
                        return false;
                    }
                    if (Common.GetLength(txtName.Text) > SIZE.NAME)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtName.Focus();
                        return false;
                    }
                    //if (!string.IsNullOrEmpty(txtEmail.Text) && !new RegexUtilities().IsValidEmail(txtEmail.Text))
                    //{
                    //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_EMAIL));
                    //    txtEmail.Focus();
                    //    return false;
                    //}                   
                    if (dtLimitStart.Value > dtLimitEnd.Value)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA));
                        dtLimitStart.Focus();
                        return false;
                    }
                    break;
                case JOB.PROC_DELETE:
                    if (string.IsNullOrEmpty(txtID.Text) || int.Parse(txtID.Text) <= 0 || int.Parse(txtID.Text) > Global.MAX_USERIDNUM)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                        return false;
                    }
                    break;
                case JOB.PROC_BLACKLIST:
                    if (string.IsNullOrEmpty(txtID.Text) || int.Parse(txtID.Text) <= 0 || int.Parse(txtID.Text) > Global.MAX_USERIDNUM)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IDINVALID));
                        return false;
                    }

                    if (string.IsNullOrEmpty(txtName.Text))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                        return false;
                    }
                    break;
                default:
                    return false;

                // 폼 로딩때 길이 제한함
                //if (!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_PHONE), SIZE_PHONE)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_EMAIL), SIZE_EMAIL)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_ADDRESS), SIZE_ADDRESS)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_PWD0), SIZE_PASSWORD)) return false;
                //if (!CheckStringLength(GetDlgItem(IDC_ED_PWD1), SIZE_PASSWORD)) return false;
            }
            return true;
        }

        private bool CheckAdminPassword()
        {
            if (chkPw.Checked)
            {
                string strPwd = txtInputPwd.Text.Trim();
                if (string.IsNullOrEmpty(strPwd))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                    txtInputPwd.Focus();
                    return false;
                }
                if (strPwd != txtConfirmPwd.Text.Trim())
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                    txtInputPwd.Focus();
                    return false;
                }
            }

            return true;
        }
        private bool CheckDuplicateCardNumber()
        {
            string wq;
            string strCard;
            string strMsg;
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];

            string strName = "";
            int nUID = 0;

            for (int i = 0; i < lsbCard.Items.Count; i++)
            {
                Array.Clear(d_id, 0, d_id.Length); Array.Clear(l_id, 0, l_id.Length);
                Array.Clear(d_name, 0, d_name.Length); Array.Clear(l_name, 0, l_name.Length);
                Array.Clear(d_blacklist, 0, d_blacklist.Length); Array.Clear(l_blacklist, 0, l_blacklist.Length);

                strCard = lsbCard.Items[i].ToString();
                wq = string.Format("where a.L_ID = b.L_UID and b.C_CardNum = '{0}' and b.L_UID <> {1}", strCard, UserID);
                byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, iUserCard b", 3, wq,
                    "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                    "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                    "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    nUID = Convert.ToInt32(BitConverter.ToInt32(d_id, 0));
                    strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                        strName = Common.GetString(tmpArr);
                        strName = strName.Replace("\0", "");
                    }

                    if (string.IsNullOrEmpty(strName)) strName = Global.NONE_DEFINED;

                    if (SystemConfig.ServerConfig.Gerneral.blacklist == 1 && BitConverter.ToInt32(d_blacklist, 0) == 1)
                    {
                        strMsg = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_BLACKLIST_CARDINFO), nUID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, strCard);
                        strMsg = strMsg + string.Format("(ID:{0},Name:{1},CARD:{2})", nUID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, strCard);
                        strMsg = "\n" + strMsg;
                        strMsg = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_CARD) + strMsg;
                    }
                    else
                    {
                        strMsg = string.Format("[CARD={0},USER={1}:{2}] {3}", strCard, nUID, strName, MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_CARDDUPLICATE));
                        lsbCard.Items.RemoveAt(i);       // 중복난 카드번호는 List에서 삭제처리 181012 otk
                    } 
                    MessageBoxEx.Show(strMsg);
                    return false;
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser,iUserCard] Fail to check duplicate card of Visitor");
                    return false;
                }
                else // NoData
                {
                }
            }
            return true;
        }


        private void GetDataFromView()
        {
            d_id = int.Parse(txtID.Text);
            d_name = txtName.Text;
            d_password = txtInputPwd.Text;
            d_unique = txtUnique.Text;

            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
            {
                // 이름 암호화      
                byte[] tmpArr = new byte[65];
                unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, txtName.Text);
                d_name = Common.GetString(tmpArr);
                d_name = d_name.Replace("\0", "");
                // UNIQE 암호화      
                Array.Clear(tmpArr, 0, tmpArr.Length);
                unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, txtUnique.Text);
                d_unique = Common.GetString(tmpArr);
                d_unique = d_unique.Replace("\0", "");
                // 단말기 비밀번호 암호화      
                Array.Clear(tmpArr, 0, tmpArr.Length);
                unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, txtInputPwd.Text);
                d_password = Common.GetString(tmpArr);
                d_password = d_password.Replace("\0", "");
            }

            d_type = Global.USER_VISITOR;
            d_optdatelimit = 1; // 무조건 방문 기간 제한
            d_datelimit = dtLimitStart.Value.ToString("yyyyMMdd") + dtLimitEnd.Value.ToString("yyyyMMdd");
            d_regdate = dtRegDate.Value.ToString("yyyyMMddHHmmss");
            d_office = Common.GetCode(cbVisitOffice.Text);
            d_post = Common.GetCode(cbVisitPost.Text);

            // 관리권한 밖의 출입그룹으로 이미 지정된 경우 Combo에서 선택되지 않고 넘어옴 ==> 이전값 그대로 유지시켜 줌
            //d_accessgroup = Common.GetCode(cbAccessGroup.Text);
            if (cbAccessGroup.Text == "")
                d_accessgroup = m_strOldAccessGroup;
            else
                d_accessgroup = cbAccessGroup.Text.Remove(Common.GetCodeSize(cbAccessGroup.Text));

            d_company = txtVisitorOffice.Text;
            d_info = txtVisitorInfo.Text;
            d_goal = txtVisitGoal.Text;
            d_target = txtVisitTarget.Text;
            d_phone = txtTel.Text;
            d_email = txtEmail.Text;
            d_address = txtAddress.Text;
            d_remark = txtEtc.Text;
            d_passbackstatus = Common.GetCode(cbArea.Text);

            d_identify = chkIdentify.Checked ? 1 : 0;
            //          d_Face1toN = chkFaceIndentify.Checked ? 1 : 0;
            d_verifylevel = cbVerifyLevel.SelectedIndex;
            d_blacklist = 0;
            d_exceptpassback = 0;

#if true    //hwang
            byte[] dataBuff = new byte[2];
            USER_PROPERTY up = new USER_PROPERTY();
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up.identify = d_identify == 0 ? false : true;
            up.operation = cbAndor.SelectedIndex == 0 ? false : true;
            up.card = chkCard.Checked;
            up.password = chkPw.Checked;
            up.finger = chkFp.Checked;
            //up_ex.face = chkFace.Checked;
            up_ex.mobilekey = chkMobileKey.Checked;
            //up_ex.iris = chkIRIS.Checked;
            dataBuff[0] = up.GetByte();
            dataBuff[1] = up_ex.GetByte();
            d_authvalue = dataBuff[0] << 0;
            d_authvalue += dataBuff[1] << 8;
#else
            USER_PROPERTY up = new USER_PROPERTY();
            up.identify = chkIdentify.Checked;
            if (cbAndor.SelectedIndex == 1)
                up.operation = true;
            else
                up.operation = false;

  //          up.fpcard = chkFpCard.Checked;
            up.password = chkPw.Checked;
            up.card = chkCard.Checked;
            up.finger = chkFp.Checked;

            d_authvalue = GetAuthValue(up);
#endif


            // 카드번호 부분 리스트에서 직접 컨트롤 함.

            // 지문 데이타 얻기
            d_iswidechar = m_curFIR.IsWideChar ? 1 : 0;
            if (string.IsNullOrEmpty(m_curFIR.TextFIR))
            {

            }
            else
            {
                if (Common.GetLength(m_curFIR.TextFIR.Length) > SIZE.FINGER)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVER_FPDATASIZE));
                    d_textfir = "";
                }
                else
                    d_textfir = m_curFIR.TextFIR;
            }

            //사진 이미지 데이터 얻음
            if (picVisitorPicture.Image != null)
            {
                byte[] imgArr;
                MemoryStream ms = new MemoryStream();
                picVisitorPicture.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                imgArr = ms.ToArray();

                if (imgArr.Length <= SIZE.PICTURE)
                {
                    // DB에 저장할 데이터 생성
                    d_picture = new byte[SIZE.PICTURE_BUFF];
                    Buffer.BlockCopy(Encoding.Default.GetBytes("JPG"), 0, d_picture, 0, 3);
                    Buffer.BlockCopy(BitConverter.GetBytes(imgArr.Length), 0, d_picture, 4, 4);
                    Buffer.BlockCopy(imgArr, 0, d_picture, 8, imgArr.Length);
                    l_picture = imgArr.Length + Marshal.SizeOf(new Picture_header());
                }
                else
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVER_PICTURESIZE));
                }
            }


            // Mobile key
            d_mobile_keytype = 1;
            d_imkeyissue = chkImkeyIssue.Checked == true ? 1 : 0;
            d_mobilephone = txtMobile_PhoneNumber.Text;
            d_countrycode = txtMobile_CountryCode.Text;
            d_mobile_period = dtpMobile_Start.Value.ToString("yyyyMMdd") + "0000";
            d_mobile_period += dtpMobile_End.Value.ToString("yyyyMMdd") + "2359";
        }

        private bool Regist()
        {
            if (!CheckNecessaryField()) return false;
            if (!CheckValidInput(JOB.PROC_INSERT)) return false;
            if (!CheckAdminPassword()) return false;
            if (!CheckDuplicateCardNumber()) return false;
            if (!CheckFillFingerPrint()) return false; // 추가시는 무조건 지문 등록 갯수 체크함
            if (!CheckSelectedAuthType()) return false;

            string wq;
            byte[] id = new byte[4]; byte[] l_id = new byte[4];
            byte[] name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            wq = string.Format("where L_ID = {0}", Convert.ToInt32(txtID.Text));
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, wq,
                "L_ID", UDBClient.DefColType.COL_LONG, id, id.Length, l_id);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_IDDUPLICATE));
                //============================
                // 중복ID 시 ID 재배치
                // 181012 otk
                //============================
                RequestBlankID();
                //============================
                return false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                GetDataFromView();

                User user = new User();
                user.ID = d_id;
                user.Name = txtName.Text;
                user.Unique = txtUnique.Text;
                user.Password = txtInputPwd.Text;

                Visitor visitor = new Visitor();
                UserCards usrCards = new UserCards();
                UserFinger usrFinger = new UserFinger();
                UserPicture usrPicture = new UserPicture();


                //모바일키 전화번호 중복체크
                if (chkMobileKey.Checked == true /* && d_imkeyissue == 1*/)
                {
                    if (Common.GetLength(d_mobilephone) > 0)
                    {
                        byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
                        string strQ = "";
                        strQ += string.Format("On (a.L_ID  = b.L_UID) where a.L_ID <> {0} and b.C_MobilePhone = '{1}'", d_id, d_mobilephone);
                        retVal = SocketManager.UDBClient.dbRecordRead("tUser a left outer join iUserMobileKey b", 1, strQ,
                            "COUNT(1)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
                        if (BitConverter.ToInt32(d_count, 0) > 0)
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_PHONE_NUMBER));
                            
                            txtMobile_PhoneNumber.Focus();
                            return false;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(txtUnique.Text))      // 방문객 생성 시 사원번호 체크 하도록 수정 181114 (사원번호는 무조건 체크해야함)
                {
                    string strQuery;

                    strQuery = string.Format("where C_Unique = '{0}'", txtUnique.Text);
                    retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, strQuery,
                               "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_UNIQUEIDDUPLICATE));
                        return false;
                    }
                }

                bool bResult = true;
                try
                {
                    string strRetMsg = "";
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[SetTransact Off] Fail to Modify Visitor");
                        MessageBoxEx.Show("[SetTransact Off] Fail to Modify Visitor");
                        return false;
                    }

                    int a = Common.GetLength(d_identify);
                    retVal = SocketManager.UDBClient.dbRecordWrite(DBTable.tUser, 16,
                        "L_ID", UDBClient.DefColType.COL_LONG, user.ID = d_id, longSize,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                        "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                        "L_Type", UDBClient.DefColType.COL_LONG, user.Type = d_type, Common.GetLength(d_type),
                        "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, Common.GetLength(d_regdate),
                        "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit = d_optdatelimit, longSize,
                        "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit = d_datelimit, Common.GetLength(d_datelimit),
                        "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue = d_authvalue, longSize,
                        "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, Common.GetLength(d_password),
                        "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify = d_identify, longSize,
                        "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel = d_verifylevel, longSize,
                        "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, longSize,
                        "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup = d_accessgroup, Common.GetLength(d_accessgroup),
                        "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus = d_passbackstatus, Common.GetLength(d_passbackstatus),
                        "L_ExceptPassback", UDBClient.DefColType.COL_LONG, user.ExceptPassback = d_exceptpassback, longSize,
                        "L_FaceIdentify", UDBClient.DefColType.COL_LONG, user.FaceIdentify = d_Face1toN, longSize);

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[W:tUser] Fail to Regist Visitor";
                        bResult = false;
                        goto labelProcStop;
                    }

                    retVal = SocketManager.UDBClient.dbRecordWrite(DBTable.tVisitor, 11,
                        "L_UID", UDBClient.DefColType.COL_LONG, visitor.ID = d_id, longSize,
                        "C_Office", UDBClient.DefColType.COL_VCHAR, visitor.Office = d_office, Common.GetLength(d_office),
                        "C_Post", UDBClient.DefColType.COL_VCHAR, visitor.Post = d_post, Common.GetLength(d_post),
                        "C_Target", UDBClient.DefColType.COL_VCHAR, visitor.Target = d_target, Common.GetLength(d_target),
                        "C_Goal", UDBClient.DefColType.COL_VCHAR, visitor.Goal = d_goal, Common.GetLength(d_goal),
                        "C_Company", UDBClient.DefColType.COL_VCHAR, visitor.Company = d_company, Common.GetLength(d_company),
                        "C_Info", UDBClient.DefColType.COL_VCHAR, visitor.Info = d_info, Common.GetLength(d_info),
                        "C_Phone", UDBClient.DefColType.COL_VCHAR, visitor.Phone = d_phone, Common.GetLength(d_phone),
                        "C_Email", UDBClient.DefColType.COL_VCHAR, visitor.Email = d_email, Common.GetLength(d_email),
                        "C_Address", UDBClient.DefColType.COL_VCHAR, visitor.Address = d_address, Common.GetLength(d_address),
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, visitor.Remark = d_remark, Common.GetLength(d_remark));

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[W:tVisitor] Fail to Regist Visitor";
                        bResult = false;
                        goto labelProcStop;
                    }

                    //카드 정보 등록(리스트에서 직접 처리함)
                    for (int i = 0; i < lsbCard.Items.Count; i++)
                    {
                        string strCardNum = lsbCard.Items[i].ToString();
                        retVal = SocketManager.UDBClient.dbRecordWrite(DBTable.iUserCard, 2,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, strCardNum, strCardNum.Length,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserCard] Fail to Regist Visitor";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }


                    // 지문 정보 등록

                    if (m_curFIR.TextFIR != null)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                                    "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, longSize,
                                    "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, Common.GetLength(d_textfir));
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserFinger] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }


                    // 사진 정보 등록
                    if (picVisitorPicture.Image != null)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                    "L_UID", UDBClient.DefColType.COL_LONG, usrPicture.ID = d_id, longSize,
                                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, usrPicture.Picture = (byte[])d_picture.Clone(), d_picture.Length);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserPicture] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }


                    //모바일키 정보 등록
                    if (chkMobileKey.Checked == true && d_mobilephone.Length > 0)
                    {
                        //kr 일경우 앞에 핸드폰 앞자리가 0이 아닐경우 강제로 0을 붙여 처리함.
                        if (d_countrycode.Equals("82") == true)
                        {
                            if (d_mobilephone.Substring(0, 1).Equals("0") == false)
                            {
                                d_mobilephone = "0" + d_mobilephone;
                            }
                        }

                        string strQ;
                        strQ = string.Format("where L_UID = {0}", d_id);
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);

                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                            "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, Common.GetLength(d_mobilephone),
                            "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, Common.GetLength(d_countrycode),
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_mobile_keytype, longSize,
                            "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_mobile_period, Common.GetLength(d_mobile_period),
                            "L_NowIssue", UDBClient.DefColType.COL_LONG, d_imkeyissue, longSize
                            );
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserMobileKey] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }

                labelProcStop:
                    if (bResult) // All Process OK
                    {
                        SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                        SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                        m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_VISITOR, LOG.DETAIL_INFOMATION, LOG.PROC_INSERT, txtID.Text.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                        if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                            System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                        else
                            System.Threading.Thread.Sleep(100);

                        // 메모리에 넣기
                        SystemConfig.UserInfo.Add(user);
                        SystemConfig.VisitorInfo.Add(visitor);

                        if (onUpdate != null)
                            onUpdate(JOB.PROC_INSERT, int.Parse(txtID.Text));

                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                        up1.finger = m_ChangedFinger;
                        up1.rfid = m_ChangedRFID;
                        m_socFunc.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_INSERT, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                        m_ChangedFinger = false;
                        m_ChangedRFID = false;

                        //m_dbFunc.InsertAutoDownList(JOB.CLASS_VISITOR, JOB.PROC_INSERT, d_id, d_accessgroup, d_office); // 방문객은 단말기로 내려가지 않음
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                        SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                        log.Error(strRetMsg);
                        MessageBoxEx.Show(strRetMsg);
                    }
                }
                catch (Exception ex)
                {
                    SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                    log.Error("[R:tVisitor] Fail to Regist Visitor", ex, new StackTrace());
                    MessageBoxEx.Show("[R:tVisitor] Fail to Regist Visitor");
                }

                return bResult;
            }
            else
            {
                log.Error("[R:tVisitor] Fail to Regist Visitor");
                MessageBoxEx.Show("[R:tVisitor] Fail to Regist Visitor");

                return false;
            }

        }

        private bool Modify()
        {
            if (!CheckNecessaryField()) return false;
            if (!CheckValidInput(JOB.PROC_MODIFY)) return false;
            if (!CheckAdminPassword()) return false;
            if (!CheckDuplicateCardNumber()) return false;
            if (m_ChangedFinger)
            {
                if (!CheckFillFingerPrint()) return false;
            }
            if (!CheckSelectedAuthType()) return false;

            string wq;

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];

            int nUid = Convert.ToInt32(txtID.Text);
            d_id = BitConverter.GetBytes(nUid);

            wq = string.Format("where L_ID = {0}", Convert.ToInt32(txtID.Text));
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, wq,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                return false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //고유번호 입력시는 중복체크함.
                string strQ = "";

                if (txtUnique.Text.Length > 0)
                {
                    string strName = Common.GetString(name, 0, BitConverter.ToInt32(l_name, 0));
                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                        strName = Common.GetString(tmpArr);
                        strName = strName.Replace("\0", "");
                    }

                    strQ = string.Format("where L_ID <> {0}", nUid);

                    DBFunction dbFunc = new DBFunction();
                    retVal = dbFunc.DBRecordGetNameWithUnique("tUser", txtUnique.Text, strName, strQ);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DUPLICATE_VISITORUNIQUE));
                        return false;
                    }
                }


                GetDataFromView();

                User user = SystemConfig.UserInfo.GetUser(nUid);
                user.ID = nUid;
                user.Name = txtName.Text;
                user.Unique = txtUnique.Text;
                user.Password = txtInputPwd.Text;
                Visitor visitor = SystemConfig.VisitorInfo.GetVisitor(nUid);
                UserCards usrCards = new UserCards();
                //UserFinger usrFinger = new UserFinger();


                //모바일키 전화번호 중복체크
                if (chkMobileKey.Checked == true /* && d_imkeyissue == 1*/)
                {
                    if (Common.GetLength(d_mobilephone) > 0)
                    {
                        byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
                        strQ += string.Format("On (a.L_ID  = b.L_UID) where a.L_ID <> {0} and b.C_MobilePhone = '{1}'", d_id, d_mobilephone);
                        retVal = SocketManager.UDBClient.dbRecordRead("tUser a left outer join iUserMobileKey b", 1, strQ,
                            "COUNT(1)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
                        if (BitConverter.ToInt32(d_count, 0) > 0)
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_PHONE_NUMBER));
                            
                            txtMobile_PhoneNumber.Focus();
                            return false;
                        }
                    }
                }


                bool bResult = true;
                string strRetMsg = "";
                try
                {
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[T:OFF] Fail to Modify Visitor");
                        return false;
                    }

                    wq = string.Format("where L_ID = {0}", nUid);
                    retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 15, wq,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                        "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                        "L_Type", UDBClient.DefColType.COL_LONG, user.Type = d_type, Common.GetLength(d_type),
                        "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, Common.GetLength(d_regdate),
                        "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit = d_optdatelimit, Common.GetLength(d_optdatelimit),
                        "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit = d_datelimit, Common.GetLength(d_datelimit),
                        "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue = d_authvalue, Common.GetLength(d_authvalue),
                        "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, Common.GetLength(d_password),
                        "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify = d_identify, Common.GetLength(d_identify),
                        "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel = d_verifylevel, Common.GetLength(d_identify),
                        "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, Common.GetLength(d_blacklist),
                        "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup = d_accessgroup, Common.GetLength(d_accessgroup),
                        "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus = d_passbackstatus, Common.GetLength(d_passbackstatus),
                        "L_ExceptPassback", UDBClient.DefColType.COL_LONG, user.ExceptPassback = d_exceptpassback, Common.GetLength(d_exceptpassback),
                        "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, longSize);

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[W:tUser] Fail to Modify Visitor";
                        bResult = false;
                        goto labelProcStop;
                    }

                    wq = string.Format("where L_UID = {0}", nUid);
                    retVal = SocketManager.UDBClient.dbRecordUpdate("tVisitor", 10, wq,
                        "C_Office", UDBClient.DefColType.COL_VCHAR, visitor.Office = d_office, Common.GetLength(d_office),
                        "C_Post", UDBClient.DefColType.COL_VCHAR, visitor.Post = d_post, Common.GetLength(d_post),
                        "C_Target", UDBClient.DefColType.COL_VCHAR, visitor.Target = d_target, Common.GetLength(d_target),
                        "C_Goal", UDBClient.DefColType.COL_VCHAR, visitor.Goal = d_goal, Common.GetLength(d_goal),
                        "C_Company", UDBClient.DefColType.COL_VCHAR, visitor.Company = d_company, Common.GetLength(d_company),
                        "C_Info", UDBClient.DefColType.COL_VCHAR, visitor.Info = d_info, Common.GetLength(d_info),
                        "C_Phone", UDBClient.DefColType.COL_VCHAR, visitor.Phone = d_phone, Common.GetLength(d_phone),
                        "C_Email", UDBClient.DefColType.COL_VCHAR, visitor.Email = d_email, Common.GetLength(d_email),
                        "C_Address", UDBClient.DefColType.COL_VCHAR, visitor.Address = d_address, Common.GetLength(d_address),
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, visitor.Remark = d_remark, Common.GetLength(d_remark));

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[U:tVisitor] Fail to Modify Visitor";
                        bResult = false;
                        goto labelProcStop;
                    }

                    retVal = SocketManager.UDBClient.dbRecordDelete("iUserCard", wq);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[D:iUserCard] Fail to Modify Visitor";
                        bResult = false;
                        goto labelProcStop;
                    }

                    string sCardNum;
                    for (int i = 0; i < lsbCard.Items.Count; i++)
                    {
                        sCardNum = lsbCard.Items[i].ToString();
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserCard", 2,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, sCardNum, Common.GetLength(sCardNum),
                            "L_UID", UDBClient.DefColType.COL_LONG, nUid, longSize);

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[FP:iUserCard] Fail to Modify Visitor";
                            bResult = false;
                            goto labelProcStop;
                        }

                        UserCard usrCard = new UserCard();
                        usrCard.ID = nUid;
                        usrCard.CardNum = sCardNum;
                        usrCards.Add(usrCard);
                    }

                    // 지문 정보 수정               
                    wq = string.Format("where L_UID = {0}", nUid);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFinger", 1, wq,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (!string.IsNullOrEmpty(d_textfir)) // 지문이 이미 등록되어 있는경우 Update
                        {
                            retVal = SocketManager.UDBClient.dbRecordUpdate("iUserFinger", 2, wq,
                                        "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                                        "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, Common.GetLength(d_textfir));

                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[U:iUserFinger] Fail to Modify Employee";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                        else // 등록된 지문 삭제
                        {
                            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", wq);
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[D:iUserFinger] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        // 지문이 등록되어 있지 않은 경우 Insert
                        if (!string.IsNullOrEmpty(d_textfir))
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
                                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                                        "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                                        "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, Common.GetLength(d_textfir));
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iUserFinger] Fail to Regist Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }


                    //사진정보 수정                
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserPicture", 1, wq,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (d_picture != null && l_picture > Marshal.SizeOf(new Picture_header()))
                        {
                            retVal = SocketManager.UDBClient.dbRecordUpdate("iUserPicture", 1, wq,
                                        "B_Picture", UDBClient.DefColType.COL_LVBINARY, /*usrPicture.Picture =*/ (byte[])d_picture.Clone(), l_picture);
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[U:iUserPicture] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                        else
                        {
                            retVal = SocketManager.UDBClient.dbRecordDelete("iUserPicture", wq);
                        }

                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        if (d_picture != null && d_picture.Length > Marshal.SizeOf(new Picture_header()))
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                        "L_UID", UDBClient.DefColType.COL_LONG, nUid, longSize,
                                        "B_Picture", UDBClient.DefColType.COL_LVBINARY, /*usrPicture.Picture =*/ d_picture, d_picture.Length);
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iUserPicture] Fail to Regist Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }


                    //모바일키 정보 등록
                    if (chkMobileKey.Checked == true && d_mobilephone.Length > 0 && d_keyno.Length <= 0)
                    { //kr 일경우 앞에 핸드폰 앞자리가 0이 아닐경우 강제로 0을 붙여 처리함.
                        if (d_countrycode.Equals("82") == true)
                        {
                            if (d_mobilephone.Substring(0, 1).Equals("0") == false)
                            {
                                d_mobilephone = "0" + d_mobilephone;
                            }
                        }

                        strQ = string.Format("where L_UID = {0}", nUid);  // RQA Unis_0547
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);

                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                            "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, Common.GetLength(d_mobilephone),
                            "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, Common.GetLength(d_countrycode),
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_mobile_keytype, longSize,
                            "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_mobile_period, Common.GetLength(d_mobile_period),
                            "L_NowIssue", UDBClient.DefColType.COL_LONG, d_imkeyissue, longSize
                            );
                    }

                labelProcStop:
                    if (bResult == true)
                    {
                        m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_VISITOR, LOG.DETAIL_INFOMATION, LOG.PROC_MODIFY, nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                        retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                        retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                        if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                        else
                            System.Threading.Thread.Sleep(100);

                        //메모리에 넣기
                        SystemConfig.UserInfo.Update(user);
                        SystemConfig.VisitorInfo.Update(visitor);

                        if (onUpdate != null)
                            onUpdate(JOB.PROC_MODIFY, nUid);

                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                        up1.finger = m_ChangedFinger;
                        up1.rfid = m_ChangedRFID;
                        m_socFunc.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_MODIFY, nUid, up1, new CHANGED_USERDATA_PROPERTY_2());
                        m_ChangedFinger = false;
                        m_ChangedRFID = false;

                        //m_dbFunc.InsertAutoDownList(JOB.CLASS_VISITOR, JOB.PROC_MODIFY, nUid, d_accessgroup, d_office);

                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
                    }
                    else
                    {
                        retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                        retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                        log.Error(strRetMsg);
                        MessageBoxEx.Show(strRetMsg);
                    }
                }
                catch (Exception ex)
                {
                    retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                    log.Error("[R:tVisitor] Fail to Modify Visitor", ex, new StackTrace());
                    MessageBoxEx.Show("[R:tVisitor] Fail to Modify Visitor");
                }
                return bResult;
            }
            else
            {
                log.Error("[R:tUser] Fail to Modify Visitor");
                return false;
            }
        }

        private bool CheckNecessaryField()
        {
            //long cnt = 0;
            for (int i = 0; i < SystemConfig.ServerConfig.NecessityField.nfCntVisitor; i++)
            {
                //if (SystemConfig.ServerConfig.NecessityField.Employee[i].Necessify) // 필수 입력항목이면
                if (SystemConfig.ServerConfig.NecessityField.Visitor[i].Necessify) // 필수 입력항목이면
                {
                    if (!IsInputNecessityField(i))
                    {
                        string str = SystemConfig.ServerConfig.NecessityField.Visitor[i].Title + ":" + MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NECESSITY_FIELD);
                        MessageBoxEx.Show(str);
                        return false;
                    }
                }
            }

            //if (m_nAuthTypeSelectCount == 0)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_AUTH_METHOD));
            //    return false;
            //}

            //if (m_nAuthTypeSelectCount == 1 && cbAndor.SelectedIndex == 1)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_OR_COMBINATION));
            //    return false;
            //}
            return true;
        }

        private bool IsInputNecessityField(int nIndex)
        {
            switch (nIndex)
            {
                case 0:
                    if (txtID.Text.Equals("") == true) return false;
                    break;
                case 1:
                    if (txtName.Text.Equals("") == true) return false;
                    break;
                case 2:
                    if (txtUnique.Text.Equals("") == true) return false;
                    break;
                case 3:
                    if (txtVisitorOffice.Text.Equals("") == true) return false;
                    break;
                case 4:
                    if (txtVisitorInfo.Text.Equals("") == true) return false;
                    break;
                case 5:
                    if (txtTel.Text.Equals("") == true) return false;
                    break;
                case 6:
                    if (txtEmail.Text.Equals("") == true) return false;
                    break;
                case 7:
                    if (txtAddress.Text.Equals("") == true) return false;
                    break;
                case 8:
                    if (cbVisitOffice.Text.Equals("") == true || cbVisitOffice.Text.Substring(0, GetCodeSize(cbVisitOffice.Text)).Equals(Global.NONE_DEFINED) == true) return false;
                    break;
                case 9:
                    if (cbVisitPost.Text.Equals("") == true || cbVisitPost.Text.Substring(0, GetCodeSize(cbVisitPost.Text)).Equals(Global.NONE_DEFINED) == true) return false;
                    break;
                case 10:
                    if (txtVisitTarget.Text.Equals("") == true) return false;
                    break;
                case 11:
                    if (txtVisitGoal.Text.Equals("") == true) return false;
                    break;
                case 12:
                    if (cbAccessGroup.Text.Equals("") == true || cbAccessGroup.Text.Substring(0, GetCodeSize(cbAccessGroup.Text)).Equals(Global.NONE_DEFINED) == true) return false;
                    break;
            }
            return true;
        }

        private int GetCodeSize(string strCodeName)
        {
            int nCodeLen = strCodeName.IndexOf(" : ");
            return nCodeLen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            picVisitorPicture.Image = null;
        }

        private void btnBlacklist_Click(object sender, EventArgs e)
        {
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRM_BLACKLIST), "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            if (!CheckValidInput(JOB.PROC_BLACKLIST)) return;

            byte[] id = new byte[4]; byte[] l_id = new byte[4];
            byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];

            //long len;
            string str;
            str = string.Format("where L_Id = {0}", Convert.ToInt32(txtID.Text));
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, str,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // None Record
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                return;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // Exist Record
            {
                GetDataFromView();
                bool bResult = true;

                User user = SystemConfig.UserInfo.GetUser(d_id);
                Visitor visitor = SystemConfig.VisitorInfo.GetVisitor(d_id);

                // 블랙리스트 플래그 처리, 권한 일반사용자로 변경, 등록일시를 현재로 수정
                int d_blacklist = 1;
                string d_authority = Global.NONE_DEFINED; int l_authority = Common.GetLength(d_authority);
                string d_regdate = DateTime.Now.ToString("yyyyMMddHHmmss"); int l_regdate = Common.GetLength(d_regdate);

                
                string strQ;
                strQ = string.Format("where L_ID = {0}", d_id);
                retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 2, strQ,
                            "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, longSize,
                            "C_RegDate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, l_regdate);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[U:tUser] Fail to Change Blacklist");
                    MessageBoxEx.Show("[U:tUser] Fail to Change Blacklist");
                    bResult = false;
                    goto labelProcStop;
                }

            labelProcStop:
                if (bResult) // All Process OK
                {                  
                    m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_VISITOR, LOG.DETAIL_INFOMATION, LOG.PROC_BLACKLIST, txtID.Text.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                        System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else
                        System.Threading.Thread.Sleep(100);

                    SystemConfig.UserInfo.Update(user);
                    SystemConfig.VisitorInfo.Update(visitor);

                    if (onUpdate != null)
                        onUpdate(JOB.PROC_BLACKLIST, int.Parse(txtID.Text));
                    m_socFunc.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_BLACKLIST, int.Parse(txtID.Text), new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                    m_dbFunc.InsertAutoDownList(JOB.CLASS_VISITOR, JOB.PROC_MODIFY, int.Parse(txtID.Text), d_accessgroup, Global.NONE_DEFINED);

                    Close();
                }
               
                return;
            }
            else // Access Error
            {
                log.Error("[R:tUser] Fail to Change Blacklist");
                MessageBoxEx.Show("[R:tUser] Fail to Change Blacklist");
                return;
            }
        }

        private void btnFingerEnroll_Click(object sender, EventArgs e)
        {
            UCBioAPI.Type.HFIR hNewFIR = new UCBioAPI.Type.HFIR();
            UCBioAPI.Type.INPUT_FIR inFIR = new UCBioAPI.Type.INPUT_FIR();

            if (m_curFIR.TextFIR != null)
            {
                inFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFIR.InputFIR.TextFIR = m_curFIR;
            }

            SystemConfig.ServerConfig.FingerPrint.EnrollUserID = UserID;

            ModifyWindowOption();

            try
            {
                // Open device
                uint ret = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                if (ret != UCBioAPI.Error.NONE)
                {
                    MessageBoxEx.Show(string.Format("{0} (Error : 0x{1}x)", MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), ret));
                }

                ret = Global.ucBioAPI.Enroll(inFIR, out hNewFIR, null, UCBioAPI.Type.TIMEOUT.DEFAULT, null, winOption);
                if (ret == UCBioAPI.Error.NONE)
                {
                    UCBioAPI.Type.FIR_TEXTENCODE tempFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
                    Global.ucBioAPI.GetTextFIRFromHandle(hNewFIR, out tempFIR, false);

                    // 데이터 카피해둠 (NULL 포함)
                    m_curFIR.IsWideChar = tempFIR.IsWideChar;
                    m_curFIR.TextFIR = tempFIR.TextFIR;

                    // If you want to save fir data then this FIR data write to DB or File.
                    this.hEnrolledFIR = hNewFIR;
                    //MessageBoxEx.Show("Enroll Function Success!");
                    //ret = Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                    //MessageBoxEx.Show("Device Close Success!");

                    m_ChangedFinger = true;
                }
                else if (ret == UCBioAPI.Error.USER_CANCEL)
                {// 그냥 통과
                }
                else
                {
                    MessageBoxEx.Show(string.Format("Enroll Function Failed! - {0}", ret));
                }

            }
            catch (Exception ex)
            {
                MessageBoxEx.Show(string.Format("Enroll Function Failed - {0}", ex.Message));
            }
            finally
            {
                m_enrollInitInfo = null;
                m_enrollCallback = null;

                // Close Device if before opened
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }

        UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.ENROLL_CALLBACK_0 m_enrollCallback;
        UCBioAPI.Type.ENROLL_INIT_INFO m_enrollInitInfo;

        private void ModifyWindowOption()
        {
            m_enrollCallback = new UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.ENROLL_CALLBACK_0(MyEnrollCallbackFunction);
            m_enrollInitInfo = new UCBioAPI.Type.ENROLL_INIT_INFO();
            m_enrollInitInfo.StructureType = 1;
            m_enrollInitInfo.EnrollCallBackInfo = new UCBioAPI.Type.ENROLL_CALLBACK_INFO_0();
            m_enrollInitInfo.EnrollCallBackInfo.CallBackFunction = m_enrollCallback;
            Global.ucBioAPI.SetEnrollInitInfo(m_enrollInitInfo);
        }

        private void btnFingerDel_Click(object sender, EventArgs e)
        {
            m_ChangedFinger = true;
            m_curFIR.TextFIR = null;

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_FPDELETE));

        }

        uint MyCaptureCallbackFunction(ref UCBioAPI.Type.WINDOW_CALLBACK_PARAM_0 pParam0, IntPtr pUserParam)
        {
            //SetImageQualityText(pParam0.Quality.ToString());
            return UCBioAPI.Error.NONE;

        }

        uint MyFinishCallbackFunction(ref UCBioAPI.Type.WINDOW_CALLBACK_PARAM_1 pParam1, IntPtr pUserParam)
        {
            string strResult = null;

            switch (pParam1.Result)
            {
                case UCBioAPI.Error.ENROLL_EVENT_PLACE:
                    strResult = string.Format("{0} (Place finger)", pParam1.Result);
                    //AlarmMsgPopup.Show(strResult);
                    break;
                case UCBioAPI.Error.ENROLL_EVENT_HOLD:
                    strResult = string.Format("{0} (Hold finger)", pParam1.Result);
                    //AlarmMsgPopup.Show(strResult);
                    break;
                case UCBioAPI.Error.ENROLL_EVENT_REMOVE:
                    strResult = string.Format("{0} (Remove finger)", pParam1.Result);
                    //AlarmMsgPopup.Show(strResult);
                    break;
                case UCBioAPI.Error.ENROLL_EVENT_PLACE_AGAIN:
                    strResult = string.Format("{0} (Place finger)", pParam1.Result);
                    //AlarmMsgPopup.Show(strResult);
                    break;
                case UCBioAPI.Error.ENROLL_EVENT_PROCESS:
                    {  /*
                        if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch)
                        {
                            uint retBioValue;
                            UCBioAPI.Type.INPUT_FIR inFIR = new UCBioAPI.Type.INPUT_FIR();
                            byte[] templateData = new byte[SIZE.FINGER];

                            UCBioAPI.Type.TEMPLATE_TYPE templateSize = 0;
                            if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                                templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                            else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                                templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                            else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                                templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                            else templateSize = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                            /*
                            memcpy(&templateData[0], pEnrollParam0->Template[0], templateSize);
                            memcpy(&templateData[templateSize], pEnrollParam0->Template[1], templateSize);
                            //	UCBioAPI_RETURN err = UCBioAPI_TemplateToFIR(sc.hUCBioAPI, templateData, templateSize, templateSize, UCBioAPI_FIR_PURPOSE_IDENTIFY, &hFIR);

                            SocketManager.UDBClient.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[i].Template[0].Data, 0, (int)templateType);
                            templateSize += (uint)templateType;
                            SocketManager.UDBClient.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[i].Template[1].Data, 0, (int)templateType);
                            templateSize += (uint)templateType;


                            UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                            uint err = export.TemplateToFIREx(
                           templateBuff,
                           templateSize, // 2 개씩 있음(2*templateType)
                           templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
                                // UCBioAPI_TEMPLATE_TYPE_SIZE400,
                           UCBioAPI.Type.FIR_PURPOSE.VERIFY,
                           out hTemplateSour);

                            uint err = UCBioAPI_TemplateToFIREx(sc.hUCBioAPI, templateData, templateSize * 2, templateSize, templateSize, UCBioAPI_FIR_PURPOSE_IDENTIFY, &hFIR);
                            if (err == UCBioAPIERROR_NONE)
                            {
                                inFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                                inFIR.InputFIR.FIRinBSP = &hFIR;
                            }
                            else
                            {
                                BSPErrorMsg("Failed to create checked FIR!", err);
                                retBioValue = 1;
                            }

                            SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;

                            // by kkstest
                            Stopwatch stopWath = Stopwatch.StartNew();

                            // 패스트 매칭
                            UCBioAPI_FASTSEARCH_FP_INFO fpInfo;
                            err = UCBioAPI_IdentifyFIRFromFastSearchDB(sc.hUCBioAPI, &inFIR, sc.levelSameFp, &fpInfo, NULL);

                            stopWath.Stop();

                            string str = string.Format("[RSP:{0}] time = {1}", err, stopWath.ElapsedMilliseconds);
                            log.Error(str);

                            if (err == UCBioAPI.Error.NONE) // 인증 성공
                            {
                                if (sc.EnrollUserID != fpInfo.ID) // 자신 ID 아님 ==> 유사지문 or 블랙리스트 지문 체크
                                {
                                    // 유사지문자 정보 얻기
                                    str.Format("where L_ID = {0}", fpInfo.ID);
                                    byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
                                    byte[] d_blacklist = new byte[4]; // 기본 사용자
                                    byte[] l_blacklist = new byte[4];

                                    byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 2, str,
                                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                                        "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist);

                                    int nBlacklist = BitConverter.ToInt32(d_blacklist, 0);
                                    if (SystemConfig.ServerConfig.Gerneral.blacklist != 0 && nBlacklist == 1) // 블랙리스트 지문
                                    {
                                        str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_BLACKLIST_FPINFO),
                                            Val2Str(fpInfo.ID, SystemConfig.ServerConfig.uidCipher), d_name, Common.GetFingerName(fpInfo.FingerID));
                                        str = "\n" + str;
                                        str = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_FP) + str;
                                        MessageBoxEx.Show(str);
                                        retBioValue = 1;
                                    }
                                    else if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0) // 유사지문 체크
                                    {
                                        str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_SAMEFP_INFO),
                                            Val2Str(fpInfo.ID, SystemConfig.ServerConfig.uidCipher), d_name, Common.GetFingerName(fpInfo.FingerID));
                                        str = "\n" + str;
                                        str = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_EXISTSAMEFP) + str;
                                        MessageBoxEx.Show(str);
                                        retBioValue = 1;
                                    }
                                }
                               
                            }
                            else if (err == (uint)UCBioAPI.Error.FASTSEARCH_IDENTIFY_FAIL) // 인증 실패
                            {
                                retBioValue = UCBioAPI.Error.NONE; ;
                            }
                            else // 인증 에러
                            {
                                BSPErrorMsg("Failed to identify FastSearch !", err);
                                retBioValue = 1;
                            }

                            // 생성 DB 삭제
                            //UCBioAPI_ClearFastSearchDB(sc.hUCBioAPI);

                            //UCBioAPI_FreeFIRHandle(hFIR);

                            return retBioValue;
                        }
                         */

                        strResult = string.Format("{0} (Processing)", pParam1.Result);
                        //AlarmMsgPopup.Show(strResult);
                    }
                    break;
                case UCBioAPI.Error.ENROLL_EVENT_MATCH_FAILED:
                    strResult = string.Format("{0} (Match failed)", pParam1.Result);
                    break;
                case UCBioAPI.Error.USER_CANCEL:
                    strResult = string.Format("{0} (User cancel)", pParam1.Result);
                    break;
                case UCBioAPI.Error.CAPTURE_TIMEOUT:
                    strResult = string.Format("{0} (Timeout)", pParam1.Result);
                    break;
                case UCBioAPI.Error.NONE:
                    strResult = string.Format("{0} (OK)", pParam1.Result);
                    break;
                default:
                    strResult = string.Format("{0}", pParam1.Result);

                    break;
            }
            //SetFinishResultText(strResult);
            return UCBioAPI.Error.NONE;
        }

        uint MyEnrollCallbackFunction(ref UCBioAPI.Type.ENROLL_CALLBACK_PARAM_0 pParam0, IntPtr pUserParam)
        {
            try
            {
                UInt32 Quality1 = pParam0.Quality1;
                UInt32 Quality2 = pParam0.Quality2;

                UInt32 TemplateSize1 = pParam0.TemplateSize1;
                UInt32 TemplateSize2 = pParam0.TemplateSize2;

                Byte[] TemplateData1 = new Byte[TemplateSize1];
                Byte[] TemplateData2 = new Byte[TemplateSize2];

                Marshal.Copy(pParam0.Template1, TemplateData1, 0, (int)TemplateSize1);
                Marshal.Copy(pParam0.Template2, TemplateData2, 0, (int)TemplateSize2);


                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch)
                {
                    uint retBioValue = 0;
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

                    Common.memcpy(templateData, 0, TemplateData1, 0, TemplateData1.Length);
                    Common.memcpy(templateData, TemplateData1.Length, TemplateData2, 0, TemplateData2.Length);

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
                        BSPErrorMsg("Failed to create checked FIR!", err);
                        retBioValue = 1;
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
                                MessageBoxEx.Show(str);
                                retBioValue = 1;
                            }
                            else if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0) // 유사지문 체크
                            {
                                str = string.Format( MultiLanguage.GetText(MultiLanUnique.TDF_SAMEFP_INFO),
                                    fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, Common.GetFingerName(fpInfo.FingerID));
                                str = "\n" + str;
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_EXISTSAMEFP) + str;
                                MessageBoxEx.Show(str);
                                retBioValue = 1;
                            }
                        }
                    }
                    else if (err == (uint)UCBioAPI.Error.FASTSEARCH_IDENTIFY_FAIL) // 인증 실패
                    {
                        retBioValue = UCBioAPI.Error.NONE; ;
                    }
                    else // 인증 에러
                    {
                        BSPErrorMsg("Failed to identify FastSearch !", err);
                        retBioValue = 1;
                    }

                    // 생성 DB 삭제
                    //UCBioAPI_ClearFastSearchDB(sc.hUCBioAPI);

                    //UCBioAPI_FreeFIRHandle(hFIR);

                    return retBioValue;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Common.ExtractExceptionMsg(ex));
            }

            return UCBioAPI.Error.NONE;
        }

        private void btnReadCard_Click(object sender, EventArgs e)
        {
            // 카드 레이아웃 얻어서
            // 일반카드(시리얼인증만), 지문카드는 시리얼번호 읽고
            // 데이타 카드는 레이아웃에 맞춰서 읽어들이자
            // 시리얼 번호 인증에 대해서 형식, 길이를 처리함.(단 미지정 or 지문카드 ==> RF:3,5Decimal, SC:Hexa String로 함.


            byte[] d_cardsize = new byte[4];
            byte[] d_cardtype = new byte[4];
            byte[] d_readtype = new byte[4];
            byte[] d_templatesize = new byte[4];
            byte[] d_templatecount = new byte[4];
            byte[] d_index = new byte[4];
            //byte[] d_sector= new byte[4];
            //byte[] d_block= new byte[4];
            //byte[] d_start= new byte[4];
            //byte[] d_length= new byte[4];
            //byte[] d_keytype= new byte[4];
            byte[] len = new byte[4];

            int serialType = 0; // 기본 지정
            int nCardSize = 0;
            int nCardtype = 0;
            int nReadtype = 0;
            int nTemplatesize = 0;
            int nTemplatecount = 0;

            byte retVal = SocketManager.UDBClient.dbRecordRead("iCardInfo", 5, "",
                    "L_CardSize", UDBClient.DefColType.COL_LONG, d_cardsize, 4, len,
                    "L_CardType", UDBClient.DefColType.COL_LONG, d_cardtype, 4, len,
                    "L_ReadType", UDBClient.DefColType.COL_LONG, d_readtype, 4, len,
                    "L_TemplateSize", UDBClient.DefColType.COL_LONG, d_templatesize, 4, len,
                    "L_TemplateCount", UDBClient.DefColType.COL_LONG, d_templatecount, 4, len);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                nCardSize = BitConverter.ToInt32(d_cardsize, 0);
                nCardtype = BitConverter.ToInt32(d_cardtype, 0);
                nReadtype = BitConverter.ToInt32(d_readtype, 0);
                nTemplatesize = BitConverter.ToInt32(d_templatesize, 0);
                nTemplatecount = BitConverter.ToInt32(d_templatecount, 0);


                serialType = BitConverter.ToInt32(d_templatesize, 0);

                if (nCardtype == 1)
                {
                    serialType = 0; // 지문카드 ==> 기본으로 처리
                }
                else // 데이타 카드 중 MAD카드도 기본 시리얼로 처리
                {
                    if (nReadtype == 2)
                    {
                        serialType = 0; // MAD 카드 ==> 기본으로 처리
                    }
                }
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                serialType = 0; // 없음 ==> 기본으로 처리
            }
            else // RSP_ERROR
            {
                MessageBoxEx.Show("[R:iCardInfo] Fail to Read Card");
                return;
            }

            uint nNumDevice;
            short[] pDeviceID;
            UCBioAPI.Type.DEVICE_INFO_EX[] pDeviceInfoEx;
            short DeviceID = 0;

            uint err = Global.ucBioAPI.EnumerateDevice(out nNumDevice, out pDeviceID, out pDeviceInfoEx);
            if (err == UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Error.NONE)
            {
                if (nNumDevice > 0)
                {
                    for (int i = 0; i < nNumDevice; i++)
                    {
                        DeviceID = pDeviceID[i];
                        break;
                    }
                }
            }
            else
            {
                BSPErrorMsg(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), err);
                return;
            }

            if ((err = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO)) != UCBioAPI.Error.NONE)
            {
                BSPErrorMsg(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), err);
                return;
            }

            try
            {
                txtCardNumber.Text = "Reading...";
                txtCardNumber.Refresh();

                txtCardNumber.Text = "";

                UNIONCOMM.SDK.UCBioBSP.UCBioAPI.SmartCard smartCard = new UCBioAPI.SmartCard(Global.ucBioAPI);

                if (nCardtype == 0 && nReadtype == 1) // 데이타 카드 ==> Layout 규약에 맞게 데이타 읽자
                {
                    // Card Reader Power On
                    err = smartCard.RFPowerOn();
                    if (err != UCBioAPI.Error.NONE)
                    {
                        BSPErrorMsg("Failed to ready Card Reader.!", err);
                        txtCardNumber.Text = "Read Error. !!!";
                        txtCardNumber.Refresh();
                        return;
                    }
                    byte[] d_sector = new byte[4]; byte[] l_sector = new byte[4];
                    byte[] d_block = new byte[4]; byte[] l_block = new byte[4];
                    byte[] d_start = new byte[4]; byte[] l_start = new byte[4];
                    byte[] d_length = new byte[4]; byte[] l_length = new byte[4];
                    byte[] d_keytype = new byte[4]; byte[] l_keytype = new byte[4];
                    byte[] d_keyvalue = new byte[20]; byte[] l_keyvalue = new byte[4];

                    byte[] keyValue = new byte[20];
                    byte[] buff = new byte[32];
                    //short buffLen;
                    string carddata;
                    // Card Layout 데로 카드 읽어서 Data 완성함.
                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("iCardLayout", 6, "order by L_Index",
                        "L_Sector", UDBClient.DefColType.COL_LONG, d_sector, d_sector.Length, l_sector,
                        "L_Block", UDBClient.DefColType.COL_LONG, d_block, d_block.Length, l_block,
                        "L_Start", UDBClient.DefColType.COL_LONG, d_start, d_start.Length, l_start,
                        "L_Length", UDBClient.DefColType.COL_LONG, d_length, d_length.Length, l_length,
                        "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, d_keytype.Length, l_keytype,
                        "C_KeyValue", UDBClient.DefColType.COL_CHAR, d_keyvalue, d_keyvalue.Length, l_keyvalue);
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                int nSector = BitConverter.ToInt32(d_sector, 0);
                                int nBlock = BitConverter.ToInt32(d_block, 0);
                                int nStart = BitConverter.ToInt32(d_start, 0);
                                int nLength = BitConverter.ToInt32(d_length, 0);
                                int nKeytype = BitConverter.ToInt32(d_keytype, 0);
                                int nKeyvalue = BitConverter.ToInt32(d_keyvalue, 0);

                                Common.StrToHex(d_keyvalue, ref keyValue, 12);

                                //카드 Block 읽어 카드값에 저장
                                //err = UCBioAPI_SC_ReadBlock(sc.hUCBioAPI, d_keytype, d_sector, d_block, keyValue, buff, &buffLen, UCBioAPI_SC_LED_TOGGLE);
                                err = smartCard.ReadBlock((byte)nSector, (byte)nBlock, out buff, keyValue, UCBioAPI.SmartCard.AUTH_MODE.KEYA, UCBioAPI.SmartCard.LED_MODE.TOGGLE);
                                if (err == UCBioAPI.Error.NONE)
                                {
                                    carddata = "";
                                    carddata = Common.GetString(buff, nStart, nLength);
                                    txtCardNumber.Text += carddata;
                                }
                                else
                                {
                                    // 기타 에러 상황
                                    BSPErrorMsg("Failed to get Card Data!!!", err);
                                    txtCardNumber.Text = "";
                                }
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            MessageBoxEx.Show("[FR:iCardLayout] Fail to Read Card");
                            txtCardNumber.Text = "Read Error. !!!";
                        }
                    }
                    finally
                    { retVal = SocketManager.UDBClient.dbFetchEnd(); }

                    // Card Reader Power OFF
                    smartCard.RFPowerOff();
                }
                else // 일반 시리얼 혹은 지문카드 ==> 시리얼 번호 읽자
                {
                    byte[] buff = new byte[SIZE.CARDNUM];
                    byte bLen = 0;

                    err = smartCard.ReadSerial(out buff);
                    if (err == UCBioAPI.Error.NONE)
                    {
                        // 정상 처리
                        byte[] sCardNum = new byte[SIZE.CARDNUM];
                        if (DeviceID == UCBioAPI.Type.DEVICE_NAME.FOH02RF || DeviceID == UCBioAPI.Type.DEVICE_NAME.FOH02RF_W || DeviceID == UCBioAPI.Type.DEVICE_NAME.FOH02CRF)  // RF 카드리더기
                        {
                            if (serialType == 0) serialType = 3; // RF 기본 지정 ==> 3,5 Decimal
                        }
                        else // SC 카드리더기
                        {
                            if (serialType == 0) serialType = 1; // SC 기본 지정 ==> 8자리 HEX String
                        }

                        if (serialType == 1) // Hex String
                        {
                            byte[] temp = new byte[SIZE.CARDNUM];
                            if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                            {
                                for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                                {
                                    temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                                }
                                Common.HexToStr(sCardNum, temp, SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum);
                            }
                            else
                            {
                                Common.HexToStr(sCardNum, buff, (byte)buff.Length);
                                bLen = (byte)buff.Length;
                            }
                            txtCardNumber.Text = Common.GetString(sCardNum, 0, SIZE.CARDNUM);
                        }
                        else if (serialType == 2) // Decimal String
                        {
                            byte[] temp = new byte[SIZE.CARDNUM];
                            if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                            {
                                for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                                {
                                    temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                                }
                                //HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
                                int valSerial = Common.HexToVal(temp, SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum);
                                txtCardNumber.Text = string.Format("{0:D10}", valSerial);
                            }
                            else
                            {
                                int idxStart = 0;
                                if (bLen > 4)
                                {
                                    idxStart = bLen - 4; // 앞부분 날리고 4자리를 Decimal로 표시함.
                                    bLen = 4;
                                }
                                int valSerial = Common.HexToVal(buff, idxStart, bLen);
                                txtCardNumber.Text = string.Format("{0:D10}", valSerial);
                            }
                        }
                        else if (serialType == 3) // 3,5 Decimal
                        {
                            //ushort sDecimal = 0;
                            //sDecimal = buff[3];
                            //sDecimal = (ushort)(sDecimal << 8 | buff[4]);
                            //txtCardNumber.Text = string.Format("{0:d3}{1:d5}", buff[2], sDecimal);

                            ushort sDecimal = 0;

                            if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                            {
                                byte[] temp = new byte[SIZE.CARDNUM];
                                for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                                {
                                    temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                                }
                                sDecimal = temp[3];
                                sDecimal = (ushort)(sDecimal << 8 | temp[4]);
                                txtCardNumber.Text = string.Format("{0:d3}{1:d5}", temp[2], sDecimal);
                            }
                            else
                            {
                                sDecimal = buff[3];
                                sDecimal = (ushort)(sDecimal << 8 | buff[4]);
                                txtCardNumber.Text = string.Format("{0:d3}{1:d5}", buff[2], sDecimal);
                            }
                        }
                    }
                    else if (err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_DEVICE || err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_FIRMWARE)
                    {
                        // 장비 점검 
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_CARDREADER));
                        txtCardNumber.Text = "";
                    }
                    else if (err == UCBioAPI.Error.FUNCTION_FAIL)
                    {
                        // 시간 초과
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_TIMEOVER_CARDREAD));
                        txtCardNumber.Text = "";
                    }
                    else
                    {
                        // 기타 에러 상황
                        BSPErrorMsg("Failed to get Card Serial Number!", err);
                        txtCardNumber.Text = "";
                    }
                }
            }
            catch { }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }

        private void btnCardAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCardNumber.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CARDNUMBER));
                return;
            }
            if (lsbCard.FindStringExact(txtCardNumber.Text, 0) >= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CARDNUMBER));
                return;
            }
            if (lsbCard.Items.Count >= Global.MAX_REG_CARD)
            {
                MessageBoxEx.Show(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDF_OVER_MAXCARD).Replace("%d", "5")));
                return;
            }

            lsbCard.Items.Add(txtCardNumber.Text.ToUpper());

            txtCardNumber.Text = "";
        }

        private void btnDeletePicture_Click(object sender, EventArgs e)
        {
            picVisitorPicture.Image = null;
        }

        private void btnCardDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCardNumber.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CARDNUMBER));
                return;
            }
            if (lsbCard.FindStringExact(txtCardNumber.Text, 0) < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CARDNUMBER));
                return;
            }
            lsbCard.Items.Remove(txtCardNumber.Text);
        }

        private void btnCamInput_Click(object sender, EventArgs e)
        {
            if (File.Exists(string.Format("{0}\\DirectShowLib-2005.dll", Global.StartupPath)))
            {// DirectShow Library
                WebCamOptionFm optionDlg = new WebCamOptionFm();
                if (optionDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    if (optionDlg.ImageBuffer == null) return;

                    MemoryStream ms = new MemoryStream(optionDlg.ImageBuffer);
                    Bitmap nimg = new Bitmap(ms);

                    //Bitmap newImage = new Bitmap(320, 240);
                    Bitmap newImage = new Bitmap(160, 120);
                    using (Graphics gr = Graphics.FromImage(newImage))
                    {
                        gr.SmoothingMode = SmoothingMode.HighQuality;
                        gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                        gr.DrawImage(nimg, new Rectangle(0, 0, 160, 120));
                    }
                    picVisitorPicture.Image = newImage;

                }
            }
            else
            {
                timerCapCapture.Stop();
                // winAPI 방식
                webCamCapture1.CaptureHeight = picVisitorPicture.Height;
                webCamCapture1.CaptureWidth = picVisitorPicture.Width;

                webCamCapture1.Start(0);
                timerCapCapture = new Timer();
                timerCapCapture.Interval = 1000;
                timerCapCapture.Tick += new System.EventHandler(timerCapCapture_Tick);
                nCapCaputeTick = 6;
                timerCapCapture.Start();
            }
        }

        private void webCamCapture1_ImageCaptured(object source, unis.controls.WebcamEventArgs e)
        {
            this.picVisitorPicture.Image = e.WebCamImage;
        }

        int nCapCaputeTick;
        private void timerCapCapture_Tick(object sender, System.EventArgs e)
        {
            nCapCaputeTick--;

            using (SolidBrush br = new SolidBrush(Color.BlueViolet))
            {
                string drawString = string.Format("{0}", nCapCaputeTick);
                System.Drawing.Font drawFont = new System.Drawing.Font("Arial", 32);

                StringFormat sf = new StringFormat();
                sf.FormatFlags = StringFormatFlags.DirectionRightToLeft;

                //System.Drawing.Graphics formGraphics = this.CreateGraphics();
                System.Drawing.Graphics formGraphics = picVisitorPicture.CreateGraphics();

                formGraphics.DrawString(drawString, drawFont, br, new PointF(picVisitorPicture.Width / 2 + 20, picVisitorPicture.Height / 2 - 20), sf);

                drawFont.Dispose();
                formGraphics.Dispose();
            }

            if (nCapCaputeTick == 0)
            {
                timerCapCapture.Stop();
                webCamCapture1.Stop();
                picVisitorPicture.Refresh();
                return;
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            // 고유번호 있어야만 방문기록 작성가능함.
            if (!CheckValidInput(JOB.PROC_DELETE)) return;

            d_id = Convert.ToInt32(txtID.Text);
            //string str;
            byte retVal;

            // 방문객 정보얻고 방문객 삭제
            User usr = SystemConfig.UserInfo.GetUser(d_id);
            Visitor vstor = SystemConfig.VisitorInfo.GetVisitor(d_id);
            if (usr == null && vstor == null)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                return;
            }

            // 방문자 정보 삭제
            DBFunction dbFunc = new DBFunction();
            if (dbFunc.DBDeleteVisitor(d_id))
            {
                SystemConfig.UserInfo.Remove(d_id);
                SystemConfig.VisitorInfo.Remove(d_id);

                // 리스트에 삭제
                if (onUpdate != null)
                    onUpdate(JOB.PROC_DELETE, d_id);

                // tVisited 저장
                // 최종 방문일 수정
                string strLastdate = DateTime.Now.ToString("yyyyMMdd");
                retVal = SocketManager.UDBClient.dbRecordWrite("tVisited", 10,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, usr.Name, Common.GetLength(usr.Name),
                        "C_Unique", UDBClient.DefColType.COL_VCHAR, usr.Unique, Common.GetLength(usr.Unique),
                        "C_Regdate", UDBClient.DefColType.COL_CHAR, usr.RegDate, Common.GetLength(usr.RegDate),
                        "C_LastDate", UDBClient.DefColType.COL_CHAR, strLastdate, Common.GetLength(strLastdate),
                        "C_Company", UDBClient.DefColType.COL_VCHAR, vstor.Company, Common.GetLength(vstor.Company),
                        "C_Info", UDBClient.DefColType.COL_VCHAR, vstor.Info, Common.GetLength(vstor.Info),
                        "C_Phone", UDBClient.DefColType.COL_VCHAR, vstor.Phone, Common.GetLength(vstor.Phone),
                        "C_Email", UDBClient.DefColType.COL_VCHAR, vstor.Email, Common.GetLength(vstor.Email),
                        "C_Address", UDBClient.DefColType.COL_VCHAR, vstor.Address, Common.GetLength(vstor.Address),
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, vstor.Remark, Common.GetLength(vstor.Remark));
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // OK
                {
                    //Visited vst = new Visited();
                    //vst.Name = usr.Name;
                    //vst.Unique = usr.Unique;
                    //vst.RegDate = usr.RegDate;
                    //vst.LastDate = strLastdate;
                    //vst.Company = vstor.Company;
                    //vst.Info = vstor.Info;
                    //vst.Phone = vstor.Phone;
                    //vst.Email = vstor.Email;
                    //vst.Address = vstor.Address;
                    //vst.Remark = vstor.Remark;
                    //SystemConfig.VisitedInfo.Add(vst);
                }
                else
                {
                    log.Error("[W:tVisited] Fail to Finish Visitor");
                }
            }
            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FINISH));
            this.Close();


        }

        private void cbRegLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            Global.BioAPI_initInfo0.SecurityLevelForEnroll = string.IsNullOrEmpty(cbRegLevel.Text) ? (uint)0 : (uint)cbRegLevel.SelectedIndex + 1;
            uint err = Global.ucBioAPI.SetInitInfo(Global.BioAPI_initInfo0);// UCBioAPI_RETURN err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
            if (err != UCBioAPI.Error.NONE) //if (err != UCBioAPIERROR_NONE)
            {
                BSPErrorMsg("Failed to set init information!", err);
            }
        }

        private void BSPErrorMsg(string szMsg, uint err)
        {
            string szFormat = string.Format("{0} (Error : 0x{1:x})", szMsg, err);
            MessageBoxEx.Show(szFormat);
        }

        //       private void DisplayAuthProperty(USER_PROPERTY user_property)
        //       {
        //           m_nAuthTypeSelectCount = 0;
        //           chkFp.Checked = user_property.finger;
        //           if (chkFp.Checked) m_nAuthTypeSelectCount++;

        ////           chkFpCard.Checked = user_property.fpcard;
        ////           if (chkFpCard.Checked) m_nAuthTypeSelectCount++;

        //           chkPw.Checked = user_property.password;
        //           if (chkPw.Checked) m_nAuthTypeSelectCount++;

        //           chkCard.Checked = user_property.card;
        //           if (chkCard.Checked) m_nAuthTypeSelectCount++;

        //           if (user_property.operation)
        //               cbAndor.SelectedIndex = 1;
        //           else
        //               cbAndor.SelectedIndex = 0;

        //           chkIdentify.Checked = user_property.identify;

        //           //if (m_nAuthTypeSelectCount == 1 && chkFpCard.Checked == true)
        //           //{
        //           //    chkFp.Enabled = false;
        //           //    chkPw.Enabled = false;
        //           //    chkCard.Enabled = false;
        //           //    cbAndor.Enabled = false;
        //           //}
        //       }

        private int GetAuthValue(USER_PROPERTY up)
        {
            byte[] vtype = new byte[4];
            vtype[0] |= (byte)((up.identify ? 1 : 0) << 6);
            vtype[0] |= (byte)((up.operation ? 1 : 0) << 5);
            vtype[0] |= (byte)((up.cardid ? 1 : 0) << 4);
            vtype[0] |= (byte)((up.card ? 1 : 0) << 3);
            vtype[0] |= (byte)((up.password ? 1 : 0) << 2);
            vtype[0] |= (byte)((up.fpcard ? 1 : 0) << 1);
            vtype[0] |= (byte)((up.finger ? 1 : 0) << 0);

            return BitConverter.ToInt32(vtype, 0);
        }

        //private void chkFp_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkFp.Checked)
        //    {
        //        m_nAuthTypeSelectCount++;
        //        CheckAuthTypeCount();
        //    }
        //    else
        //    {
        //        m_nAuthTypeSelectCount--;
        //    }
        //    EnableAccessMeasure();
        //}

        //private void chkFpCard_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkFpCard.Checked)
        //    {
        //        chkFp.Checked = false;
        //        chkCard.Checked = false;
        //        chkPw.Checked = false;
        //        chkFpCard.Checked = true;

        //        cbAndor.SelectedIndex = 0;
        //        m_nAuthTypeSelectCount = 1;

        //        chkFp.Enabled = false;
        //        chkPw.Enabled = false;
        //        chkCard.Enabled = false;
        //        cbAndor.Enabled = false;
        //    }
        //    else
        //    {
        //        m_nAuthTypeSelectCount--;
        //        chkFp.Enabled = true;
        //        chkPw.Enabled = true;
        //        chkCard.Enabled = true;
        //        cbAndor.Enabled = true;
        //    }
        //    EnableAccessMeasure();
        //}

        //private void chkPw_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkPw.Checked)
        //    {
        //        m_nAuthTypeSelectCount++;
        //        CheckAuthTypeCount();
        //    }
        //    else
        //    {
        //        m_nAuthTypeSelectCount--;
        //    }
        //    EnableAccessMeasure();
        //}

        //private void chkCard_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkCard.Checked)
        //    {
        //        m_nAuthTypeSelectCount++;
        //        CheckAuthTypeCount();
        //    }
        //    else
        //    {
        //        m_nAuthTypeSelectCount--;
        //    }
        //    EnableAccessMeasure();
        //}

        //private bool CheckAuthTypeCount()
        //{
        //    if (m_nAuthTypeSelectCount >= 3 && chkPw.Checked == true && cbAndor.SelectedIndex == 0)
        //    {
        //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_OR_PASSWORD));
        //        return false;
        //    }

        //    else if (m_nAuthTypeSelectCount >= 4)
        //    {
        //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_SELECT_THREE));
        //        return false;
        //    }
        //    return true;
        //}

        private void lsbCard_Click(object sender, EventArgs e)
        {
            txtCardNumber.Text = lsbCard.SelectedItem.ToString();
        }

        private void expando_finger_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_finger.Collapsed) taskPane1.ScrollControlIntoView(expando_finger);//Opened
        }

        private void expando_pwd_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_pwd.Collapsed) taskPane1.ScrollControlIntoView(expando_pwd);//Opened
        }

        private void expando_card_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_card.Collapsed) taskPane1.ScrollControlIntoView(expando_card);//Opened
        }

        private void expando_mobileKey_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_mobileKey.Collapsed) taskPane1.ScrollControlIntoView(expando_mobileKey);//Opened
        }

        //private void chkMobileKey_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkMobileKey.Checked)
        //    {
        //        m_nAuthTypeSelectCount++;
        //        CheckAuthTypeCount();
        //    }
        //    else
        //    {
        //        m_nAuthTypeSelectCount--;
        //    }
        //    EnableAccessMeasure();
        //}

        void Client_onClientInfo(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.REQUEST_BLANKID)
            {
                if (e.PacketHeader.ClientID != SystemConfig.CID) return;// 본인것 아닌경우 제외
                if ((byte)m_procType == (byte)JOB.PROC_INSERT && e.PacketHeader.Param1 == 2)// 수정시 ID 변경안함(이전에 요청된 Blank ID임)
                {
                    this.SafeInvoke(l =>
                        {
                            txtID.Text = e.PacketHeader.Param2.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                            //if (SystemConfig.ServerConfig.Gerneral.uniquetype == 1)  남아공 요청 2019.06.10
                            //    txtUnique.Text = txtID.Text;
                        });


                    //this.Invoke(new MethodInvoker(delegate { txtID.Text = e.PacketHeader.Param2.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'); }));
                    //Invoke(new UpdateUIDelegate(UpdateUI), new object[] { true }); // 이렇게 해볼 것

                }
            }
            else if (e.PacketHeader.Command == (byte)SocketManager.CMD.MOBILEKEY_DISCARD)
            {
                if (e.PacketHeader.Param2 == 0)  //정상처리 되었다면
                {
                    this.SafeInvoke(l => dtpMobile_Start.Enabled = true);
                    this.SafeInvoke(l => dtpMobile_End.Enabled = false);
                    this.SafeInvoke(l => txtMobile_CountryCode.Enabled = true);
                    this.SafeInvoke(l => txtMobile_PhoneNumber.Enabled = true);

                    this.SafeInvoke(l => RemoveMobileKeyInfo(e.PacketHeader.Param1));
                }
                else
                {
                    string strMsg = Common.GetMkeyErrorCode(e.PacketHeader.Param2);
                    this.SafeInvoke(I => MessageBoxEx.Show(strMsg));
                }
            }
            else if (e.PacketHeader.Command == (byte)SocketManager.CMD.MOBILEKEY_VALIDATION)
            {
                switch (e.PacketHeader.Param2)
                {
                    case 0:     //존재한다면                        
                        break;
                    case 404:   //모바일키가 없습니다.
                    case 406:   //폐기된 키
                    case 508:   //권한이 없는 사용자
                        {
                            this.SafeInvoke(l => dtpMobile_Start.Enabled = true);
                            this.SafeInvoke(l => dtpMobile_End.Enabled = false);
                            this.SafeInvoke(l => txtMobile_CountryCode.Enabled = true);
                            this.SafeInvoke(l => txtMobile_PhoneNumber.Enabled = true);
                            this.SafeInvoke(l => RemoveMobileKeyInfo(e.PacketHeader.Param1));
                        }
                        break;
                    default:    //기타 오류
                        break;
                }
            }
        }

        private void RemoveMobileKeyInfo(int uid)
        {
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_office = new byte[SIZE.CODE4 + 1]; byte[] l_office = new byte[4];

            string strQ = "";
            strQ += string.Format("where u.L_ID = e.L_UID and u.L_ID = {0}", uid);
            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser u, tVisitor e", 2, strQ,
                "u.C_AccessGroup", UDBClient.DefColType.COL_VCHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup,
                "e.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQ = string.Format("where L_UID = {0}", uid);
                retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //if (onUpdate != null)
                    //    onUpdate(JOB.PROC_MODIFY, d_id);
                    CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                    up1.finger = m_ChangedFinger;
                    up1.rfid = m_ChangedRFID;
                    m_socFunc.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_MODIFY, uid, up1, new CHANGED_USERDATA_PROPERTY_2());
                    m_ChangedFinger = false;
                    m_ChangedRFID = false;

                    //               string sAccessGroup = "";
                    //                string sOffice = "";
                    //                sAccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    //                  sOffice = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    //                  m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, sAccessGroup, sOffice);

                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_DISCARDED));
                }
            }

            //모바일키 정보 초기화
            chkImkeyIssue.Checked = false;
            chkImkeyIssue.Enabled = true;
            txtMobile_CountryCode.Text = "";
            txtMobile_PhoneNumber.Text = "";
            d_keyno = "";

            dtpMobile_Start.Value = DateTime.Now;
            dtpMobile_End.Value = DateTime.Now.AddDays(365);
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_DISCARD), "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (string.IsNullOrEmpty(Common.GetString(d_uuid)) != true)
                {
                    string sKeyCode = "";
                    byte[] byUUID = new byte[SIZE.UUID * 2];
                    Common.HexToStr(byUUID, d_uuid, SIZE.UUID);
                    sKeyCode = Common.GetString(byUUID, 0, byUUID.Length);

                    PACKET_HEADER ph = new PACKET_HEADER();
                    ph.Start = SocketManager.START_MARK; //0x21;
                    ph.Command = (byte)SocketManager.CMD.MOBILEKEY_DISCARD;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = 0;
                    ph.Param1 = UserID;
                    ph.Param2 = 0;
                    ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
                    ph.ExtraDataLen = (ushort)Common.GetLength(sKeyCode);
                    ph.HeaderCheckSum = unis.common.converter.DataManager.GetHeaderCheckSum(unis.common.converter.DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(Common.GetBytes(sKeyCode), ph.ExtraDataLen);
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), Common.GetBytes(sKeyCode), false);
                }
                else
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOT_EXIST_MOBILE_KEY));
                }
            }
        }

        private void EnableMobileKey(bool bFlag)
        {
            expando_mobileKey.Collapsed = !bFlag;
            dtpMobile_Start.Enabled = bFlag;
            //dtpMobile_End.Enabled = bFlag;
            txtMobile_CountryCode.Enabled = bFlag;
            txtMobile_PhoneNumber.Enabled = bFlag;
        }

        private void chkAuthType_CheckedChanged(object sender, EventArgs e)
        {
            CheckBoxEx chkBox = (CheckBoxEx)sender;

            int nCheckCount = 0;
            if (chkFp.Checked) nCheckCount++;
            if (chkPw.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            // if (chkFace.Checked) nCheckCount++;
            if (chkMobileKey.Checked) nCheckCount++;

            if (nCheckCount >= 3 && chkPw.Checked && cbAndor.SelectedIndex == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_OR_PASSWORD));
                chkBox.Checked = !chkBox.Checked;
                return;
            }
            else if (nCheckCount >= 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_SELECT_THREE));
                chkBox.Checked = !chkBox.Checked;
                return;
            }

            if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT))
            {
                expando_finger.Collapsed = !chkFp.Checked;
                EnableFP(chkFp.Checked);

            }
            //else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2)) // FPCard
            //{
            //    if (chkFPCard.Checked)
            //    {
            //        chkFP.Checked = false;
            //        chkPw.Checked = false;
            //        chkCard.Checked = false;
            //        chkFace.Checked = false;
            //        chkMobileKey.Checked = false;
            //        chkFP.Enabled = false;
            //        chkPw.Enabled = false;
            //        chkCard.Enabled = false;
            //        chkFace.Enabled = false;
            //        chkMobileKey.Enabled = false;

            //        EnableFP(true);
            //        EnablePW(chkPw.Checked);
            //        EnableCard(chkCard.Checked);
            //        EnableFace(chkFace.Checked);
            //        EnableMobileKey(chkMobileKey.Checked);
            //    }
            //    else
            //    {
            //        chkFP.Enabled = true;
            //        chkPw.Enabled = true;
            //        chkCard.Enabled = true;
            //        chkFace.Enabled = true;
            //        chkMobileKey.Enabled = true;
            //    }
            //}
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD)) // Pw
            {
                expando_pwd.Collapsed = !chkPw.Checked;
                EnablePW(chkPw.Checked);
            }
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3)) // Card
            {
                expando_card.Collapsed = !chkCard.Checked;
                EnableCard(chkCard.Checked);
            }
            //else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_FACE)) // Face
            //{
            //    expando_face.Collapsed = !chkFace.Checked;
            //    EnableFace(chkFace.Checked);
            //}
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY)) // Mobile Key
            {
                expando_mobileKey.Collapsed = !chkMobileKey.Checked;
                EnableMobileKey(chkMobileKey.Checked);
            }
            if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_IRIS))
            { }

            CheckAuthMode();
        }

        private bool CheckFillFingerPrint()
        {
            // 지문 등록 갯수 안채움 ==> 통과
            if (SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye == 0) return true;
            // 인증 수단 지문 관련없음 ==> 통과
            if (!chkFp.Checked) return true;
            //if (cbbAthentiType.SelectedIndex == 2 ||	// 비밀번호
            //    cbbAthentiType.SelectedIndex == 3 ||	// 카드
            //    cbbAthentiType.SelectedIndex == 6 ||	// 카드 or 비번
            //    cbbAthentiType.SelectedIndex == 7 || 	// 카드 and 비번
            //    cbbAthentiType.SelectedIndex == 9)		// (ID or 카드) and 비번
            //    return true;

            bool bResult = true;

            if (m_curFIR.TextFIR == null) // 지문 입력 없음 ==> 무조건 FALSE
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INSUFFICENT_FINGERPRINT));
                bResult = false;
            }
            else // 지문 입력 있음 ==> 갯수 체크            
            {
                // 지문 입력 갯수 체크함
                UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
                UCBioAPI.Export.EXPORT_DATA exportData;

                inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inputFIR.InputFIR.TextFIR = m_curFIR;

                UCBioAPI.Type.TEMPLATE_TYPE templateType;
                if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                else
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                uint dwRet = export.FIRToTemplate(inputFIR, out exportData, templateType);

                if (exportData.FingerNum < SystemConfig.ServerConfig.FingerPrint.regFpNum)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INSUFFICENT_FINGERPRINT));
                    bResult = false;
                }
                else // 동일 손가락 등록유무 체크
                {
                    if (IsSameFingerInFIR(exportData, templateType)) bResult = false;
                }

                //UCBioAPI_FreeExportData(&ExportData);
            }

            return bResult;
        }

        private bool IsSameFingerInFIR(UCBioAPI.Export.EXPORT_DATA ExportData, UCBioAPI.Type.TEMPLATE_TYPE templateType)
        {
            // 한손가락씩 모두 매칭하여 체크함(0,1,2인경우 0:1, 0:2, 1:2)
            bool bSameFP = false;
            byte[] templateBuff = new byte[SIZE.FINGER + 1];
            uint templateSize;

            UCBioAPI.Type.INPUT_FIR sourFIR = new UCBioAPI.Type.INPUT_FIR();
            UCBioAPI.Type.HFIR hTemplateSour = null;
            UCBioAPI.Type.INPUT_FIR destFIR = new UCBioAPI.Type.INPUT_FIR();
            UCBioAPI.Type.HFIR hTemplateDest = null;

            int i = 0;
            while (bSameFP == false && i < (ExportData.FingerNum - 1)) // 중복 입력 손가락 찾을때 까지만
            {
                templateSize = 0;

                Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[i].Template[0].Data, 0, (int)templateType);
                templateSize += (uint)templateType;
                Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[i].Template[1].Data, 0, (int)templateType);
                templateSize += (uint)templateType;

                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);

                uint err = export.TemplateToFIREx(
                    templateBuff,
                    templateSize, // 2 개씩 있음(2*templateType)
                    templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
                    // UCBioAPI_TEMPLATE_TYPE_SIZE400,
                    UCBioAPI.Type.FIR_PURPOSE.VERIFY,
                    out hTemplateSour);

                sourFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                sourFIR.InputFIR.FIRinBSP = hTemplateSour;

                int j = i + 1;
                while (bSameFP == false && j < ExportData.FingerNum) // 중복 입력 손가락 찾을때 까지만
                {
                    templateSize = 0;
                    Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[j].Template[0].Data, 0, (int)templateType);
                    templateSize += (uint)templateType;
                    Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[j].Template[1].Data, 0, (int)templateType);
                    templateSize += (uint)templateType;

                    err = export.TemplateToFIREx(
                        templateBuff,
                        templateSize, // 2 개씩 있음(2*templateType)
                        templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
                        // UCBioAPI_TEMPLATE_TYPE_SIZE400,
                        UCBioAPI.Type.FIR_PURPOSE.VERIFY,
                        out hTemplateDest);
                    destFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                    destFIR.InputFIR.FIRinBSP = hTemplateDest;

                    bool bRET;
                    err = Global.ucBioAPI.VerifyMatch(sourFIR, destFIR, out bRET, null);
                    if (bRET)
                    {
                        // 인증 성공 ==> 동일 손가락 입력되어 있음
                        bSameFP = true;
                        string str;
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_ENROLL_FINGER);
                        str += "\r\n";
                        str += "[";
                        str += Common.GetFingerName(ExportData.FingerInfo[i].FingerID);
                        str += " , ";
                        str += Common.GetFingerName(ExportData.FingerInfo[j].FingerID);
                        str += "]";
                        MessageBoxEx.Show(str);
                    }
                    else
                    {
                        // 인증 실패 ==> 모두 다른 손가락들 입력되었음
                    }
                    //UCBioAPI_FreeFIRHandle(hTemplateDest);
                    j++;
                }
                //UCBioAPI_FreeFIRHandle(hTemplateSour);
                i++;
            }
            return bSameFP;
        }

        private bool CheckSelectedAuthType()
        {
            int nCheckCount = 0;
            if (chkFp.Checked) nCheckCount++;
            if (chkPw.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            // if (chkFace.Checked) nCheckCount++;
            if (chkMobileKey.Checked) nCheckCount++;

            if (nCheckCount >= 3 && chkPw.Checked && cbAndor.SelectedIndex == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_OR_PASSWORD));
                return false;
            }
            else if (nCheckCount >= 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_SELECT_THREE));
                return false;
            }
            else if (nCheckCount == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_AUTH_METHOD));
                return false;
            }
            else if (nCheckCount == 1 && cbAndor.SelectedIndex == 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_OR_COMBINATION));
                return false;
            }
            else if (chkMobileKey.Checked == true && chkCard.Checked == true)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOT_USED_MKEY_CARD));
                return false;
            }
            else if (chkMobileKey.Checked == true && cbAndor.SelectedIndex == 1) //모바일카드와 And 조합은 사용 못함.
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_AND_COMBO));
                return false;
            }

            return true;
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            //if (SystemConfig.ServerConfig.Gerneral.uniquetype == 1) txtUnique.Text = txtID.Text;  남아공 요청 2019.06.10
        }

        private void InfoVisitorFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onClientInfo);
        }

        private void cbAndor_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckAuthMode();
        }

        private void CheckAuthMode()
        {
            // Card=mobileKey>FP>Face>Iris>PW   인증 우선 순위
            // 지문 & 비밀번호 -> 1:n = true
            // 지문 & 카드 -> 1:n = false

            if (chkFp.Checked)
            {
                chkIdentify.Enabled = true;
                chkIdentify.Checked = true;
            }
            //if (chkFace.Checked)
            //{
            //    chkFaceIndentify.Enabled = true;
            //    chkFaceIndentify.Checked = true;
            //}

            if (cbAndor.SelectedIndex == 1)  //And
            {
                chkIdentify.Enabled = true;
                //chkFaceIndentify.Enabled = true;
                chkIdentify.Checked = true;
                //chkFaceIndentify.Checked = true;

                if (chkFp.Checked)
                {
                    if (chkCard.Checked || chkMobileKey.Checked)
                    {
                        chkIdentify.Enabled = false;
                        chkIdentify.Checked = false;
                    }
                }

                //if (chkFace.Checked)
                //{
                //    if (chkCard.Checked || chkFP.Checked || chkMobileKey.Checked)
                //    {
                //        chkFaceIndentify.Enabled = false;
                //        chkFaceIndentify.Checked = false;
                //    }
                //}
            }

        }

        private void GetMobileKeyStatus()
        {
            //if (string.IsNullOrEmpty(Common.GetString(d_uuid)) != true)
            if (d_keyno.Length > 0)
            {
                //string sKeyCode = "";
                //byte[] byUUID = new byte[SIZE.UUID * 2];
                //Common.HexToStr(byUUID, d_uuid, SIZE.UUID);
                //sKeyCode = Common.GetString(byUUID, 0, byUUID.Length);

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)SocketManager.CMD.MOBILEKEY_VALIDATION;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = 0;
                ph.Param1 = UserID;
                ph.Param2 = 0;
                ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
                ph.ExtraDataLen = (ushort)d_keyno.Length;
                ph.HeaderCheckSum = unis.common.converter.DataManager.GetHeaderCheckSum(unis.common.converter.DataManager.StructToByte(ph));
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(Common.GetBytes(d_keyno), ph.ExtraDataLen);
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), Common.GetBytes(d_keyno), false);
            }
            else
            {
                log.Info(MultiLanguage.GetText(MultiLanUnique.TDS_NOT_EXIST_MOBILE_KEY));
            }
        }

        private void ChangedBtnColor_UNIS_Basic()
        {
            // 사진등록[추가]
            btnAddPicture.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnAddPicture.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnAddPicture.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnAddPicture.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 사진등록[삭제]
            btnDeletePicture.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDeletePicture.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDeletePicture.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnDeletePicture.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 영상 입력
            btnCapturePicture.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnCapturePicture.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnCapturePicture.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnCapturePicture.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 방문자 조회
            btnVisitorSearch.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnVisitorSearch.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnVisitorSearch.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnVisitorSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 방문완료
            btnFinish.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnFinish.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnFinish.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnFinish.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 지문등록
            btnEnroll.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnEnroll.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnEnroll.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnEnroll.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 지문삭제
            btnDeleteFinger.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDeleteFinger.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDeleteFinger.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnDeleteFinger.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 카드읽기
            btnReadCard.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnReadCard.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnReadCard.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnReadCard.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 카드추가
            btnAddCard.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnAddCard.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnAddCard.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnAddCard.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // 카드삭제
            btnDeleteCard.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDeleteCard.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDeleteCard.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnDeleteCard.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
        }
    }
}
