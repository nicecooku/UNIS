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
using UNIONCOMM.SDK.UCBioBSP;
using unis.presentation.popup;
using System.Diagnostics;
using unis.controls;
using DirectShowLib;
using System.Drawing.Imaging;
using System.Threading;
//사원번호 유니크하게 하지 않기
namespace unis.presentation.view.employee
{
    public partial class InfoEmployeeFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB info, int id);
        public event UpdateDelegate onUpdate;

        JOB m_procType;
        public int UserID { get; set; }

        DBFunction m_dbFunc = new DBFunction();
        SocketFunction m_socFunc = new SocketFunction();

        bool m_bInitRemotePwd;

        #region Database field
        int UID;
        string d_name;
        string d_unique;
        int d_type;
        string d_regdate;
        int d_optdatelimit;
        string d_datelimit;
        string d_office;
        string d_post;
        string d_staff;
        string d_accessgroup;
        string d_authority;
        string d_work;
        string d_meal;
        string d_money;
        string d_phone;
        string d_email;
        string d_address;
        int d_accesstype;
        string d_password;
        string d_cardnum;
        int d_identify;
        int d_verifylevel;
        string d_remark;
        string d_passbackstatus;
        string d_notice;
        int d_isnotice;
        string d_usermsg;
        //string d_indexno;
        int d_blacklist;
        byte[] d_duressfinger = new byte[10]; byte[] l_duressfinger = new byte[4];

        //인증수단확장
        int d_AuthValue; byte[] l_AuthValue = new byte[4];
        //string	d_remotepwd[SIZE_REMOTEPWD+1];	
        string d_remotepwd;

        int d_logonlocked;
        int d_exceptpassback;
        int d_Partition;

        // Finger Data(textFIR의 BIN Data)
        int d_iswidechar;
        string d_textfir;

        // Picture Data(Binary)
        byte[] d_picture;
        int l_picture;

        //VoipData
        int d_voipused = 0;
        int d_dooropen = 0;
        int d_autoanswer = 0;
        int d_enablemeta1 = 0;
        int d_enablemeta2 = 0;
        int d_ringcount1 = 0;
        int d_ringcount2 = 0;
        string d_loginid1;
        string d_loginid2;
        string d_sipaddr1;
        string d_sipaddr2;

        // Face
        int d_Face1toN;
        byte[] d_faceA = new byte[SIZE.FACE]; int l_faceA;

        // Iris
        int d_Iris1toN;
        byte[] d_iris = new byte[SIZE.IRIS]; int l_iris;

        // Mobile key
        int d_mobile_keytype = 1;
        int d_imkeyissue = 0;   //저장시 즉시발급
        string d_mobilephone = "";
        string d_countrycode = "";
        string d_mobile_period = "";
        byte[] d_uuid = new byte[SIZE.UUID];
        string d_keyno = "";


        int longSize = 4;
        #endregion

        string m_szOriginRemotePwd;
        bool m_ChangedFinger;
        bool m_ChangedRFID;

        bool m_fmLoaded;


        UCBioAPI.Type.WINDOW_OPTION winOption;
        //short openedDeviceID;
        UCBioAPI.Type.HFIR hEnrolledFIR;
        UCBioAPI.Type.FIR_TEXTENCODE m_curFIR;

        /// <summary>
        /// 제어 가능한 Access Group
        /// </summary>
        List<CodeName> lstUseAG;
        string m_strOldAccessGroup;

        FACE_DATA m_fd = new FACE_DATA();
        IRIS_DATA m_irisd = new IRIS_DATA();

        //int m_nAuthTypeSelectCount = 0;        

        public InfoEmployeeFm(JOB procType)
        {

            // 클립보드 파일 내용
            //IDataObject ClipData = System.Windows.Forms.Clipboard.GetDataObject();
            //if (ClipData.GetDataPresent(DataFormats.FileDrop))
            //{
            //    string[] s = (string[])System.Windows.Forms.Clipboard.GetData(DataFormats.FileDrop);                
            //}


            InitializeComponent();

            //if (Global.MainFormSize.Width <= 1024)
            //    this.Width = 1024;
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
            /*
            expando_finger.Collapsed = true;
            expando_card.Collapsed = true;
            expando_pwd.Collapsed = true;
            expando_face.Collapsed = true;
            expando_mobileKey.Collapsed = true;
            */

            this.winOption = new UCBioAPI.Type.WINDOW_OPTION();
            this.hEnrolledFIR = null;
            //this.openedDeviceID = UCBioAPI.Type.DEVICE_ID.NONE;

            m_curFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
            m_curFIR.TextFIR = null;
            m_curFIR.IsWideChar = false;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onClientInfo);
        }

        private void InfoEmployeeFm_Load(object sender, EventArgs e)
        {

            // Edit 입력 자릿수 결정
            if (SystemConfig.ServerConfig.uidCipher > 0) txtID.MaxLength = SystemConfig.ServerConfig.uidCipher;
            else txtID.MaxLength = Global.MAX_USERIDEDITSIZE;

            if (SystemConfig.ServerConfig.uniqueCipher > 0) txtUnique.MaxLength = SystemConfig.ServerConfig.uniqueCipher;
            else txtUnique.MaxLength = SIZE.UNIQUEID;

            txtName.MaxLength = SIZE.NAME;
            txtCardNumber.MaxLength = SIZE.CARDNUM;
            txtTel.MaxLength = SIZE.PHONE;
            txtEmail.MaxLength = SIZE.EMAIL;
            txtAddress.MaxLength = SIZE.ADDRESS;
            txtEtc.MaxLength = SIZE.REMARK;
            txtTInputPwd.MaxLength = SIZE.PASSWORD;
            txtTConfirmPwd.MaxLength = SIZE.PASSWORD;

            dtRegDate.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYMDHMS0);
            dtLimitStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtLimitEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            btnAdminRestrict.Enabled = false;
            d_loginid1 = "";
            d_loginid2 = "";
            d_sipaddr1 = "";
            d_sipaddr2 = "";

            #region 과거 인증방법 (selecte combobox index)
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_01_FP);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_02_FP_CARD);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_03_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_04_CD);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_05_CD_OR_FP);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_06_CD_AND_FP);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_07_CD_OR_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_08_CD_AND_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_09_ID_OR_CD_AND_FP);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_10_ID_OR_CD_AND_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_11_FP_AND_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_12_FP_OR_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_13_CD_AND_PW_AND_FP);

            //#if _AC7000
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_14_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_15_FA_OR_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_16_CD_OR_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_17_FP_OR_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_18_CD_OR_FP_OR_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_19_CD_AND_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_20_ID_FA_OR_CD_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_21_FP_AND_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_22_FA_AND_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_23_CD_AND_FP_AND_FA);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_24_CD_AND_FA_AND_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_25_FP_AND_FA_AND_PW);
            //            cbbAthentiType.Items.Add(Global.AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW);
            //#endif
            #endregion

            // Verify Level 1-9
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL0);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL1);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL2);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL3);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL4);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL5);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL6);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL7);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL8);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL9);

            // Register Level 1-9
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL1);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL2);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL3);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL4);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL5);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL6);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL7);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL8);
            cbbRegLevel.Items.Add(Global.DEF_MARK_LEVEL9);

            cbbPeriodLimitType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DATELIMIT0));
            cbbPeriodLimitType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DATELIMIT1));
            cbbPeriodLimitType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DATELIMIT2));


            RefreshContent();

            // 관리자 권한 세분
            if (m_procType == JOB.PROC_INSERT)
            {
                btnBlackList.Visible = false;

                InitializeData();
                if (!SystemConfig.LogonInfo.auth.Emp_regAdmin) // 관리자 등록 권한 없음 ==> Disable
                {
                    cbbAuthority.Enabled = false;
                }
            }
            else if (m_procType == JOB.PROC_MODIFY)
            {
                txtID.Enabled = false; // 수정시 ID 변경 못함
                if (SystemConfig.ServerConfig.Gerneral.blacklist == 1)
                    btnBlackList.Visible = true;
                else
                    btnBlackList.Visible = false;

                if (SystemConfig.LogonInfo.auth.Blacklist_change)
                    btnBlackList.Enabled = true;
                else
                    btnBlackList.Enabled = false;

                SetDataToView();
                if (!SystemConfig.LogonInfo.auth.Emp_regAdmin) // 관리자 등록 권한 없음 ==> Disable
                {
                    cbbAuthority.Enabled = false;
                }


                // 권한 처리
                if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자
                {
                    //cbbDept.Enabled = false;
                    //cbbDept.Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo, SystemConfig.LogonInfo.cPost);
                    //cbbBranch.Enabled = false;
                    //cbbBranch.Text = Common.GetCodeNameString(SystemConfig.BranchInfo, SystemConfig.LogonInfo.cOffice);
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
                {
                    //cbbBranch.Enabled = false;
                    //cbbBranch.Text = Common.GetCodeNameString(SystemConfig.BranchInfo, SystemConfig.LogonInfo.cOffice);
                }

                CheckAuthMode();

             
            }                       
          
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            pnlMain.VerticalScroll.Value = 0;
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            base.InitControlText();

            // 기본 정보
            lblBasicinfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO);
            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            lblPosition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);

            lblAuthority.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY);
            lblTna.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
            lblMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
            lblPay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL);
            lblRegDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);

            lblTel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            lblEmail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);
            lblAddress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS);
            lblEtc.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
            lblAccGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            lblLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            chkNotice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MESSAGE);
            lblUserMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDC_USER_MESSAGE);

            //lblAuthenType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            lblPeriodLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AC_DATE_RANGE);
            chkExceptPassback.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_PASSBACK);
            lblAcuPartition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACU_PARTITION);

            btnVoip.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_CONFIG);

            expando_exinfo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXTEND_INFO);
            expando_restrict.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESTRICTION);
            expando_remotePwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RA_PWD_INFO);
            expando_etc.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ETC);

            // 사진 정보
            grbPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE_INFO);
            btnCapturePicture.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CAPTURE);
            btnAddPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDeletePicture.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);

            // 인증 수단
            lblAuthType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            lblAuthCombination.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COMBINATION);
            chkFP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            chkFPCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            chkPw.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            chkCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            chkFace.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            chkMobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);
            chkIris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS);

            // 지문 정보
            expando_finger.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FP_INFO);
            lblRegLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGISTLEVEL);
            lblAuthenLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHLEVEL);
            chkIdentify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
            btnEnroll.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ENROLL);
            btnDeleteFinger.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnDuress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS_FINGER);
            btnEnrollFromTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENROLL_FROM_TERMINAL);

            // 비밀번호 정보
            expando_pwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_INFO);
            grbTerminalPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TM_PWD_INFO);
            lblTInputPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTPWD);
            lblTConfirmPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRMPWD);
            //grbRemotePwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RA_PWD_INFO);
            lblRInputPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTPWD);
            lblRConfirmPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRMPWD);
            chkLoginLock.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOGON_LOCKED);
            btnInitRemotePwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITIALIZATION);

            // 카드 정보
            expando_card.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_INFO);
            btnReadCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDREADING);
            btnAddCard.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDeleteCard.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnReadCardFromT.Text = MultiLanguage.GetText(MultiLanUnique.TDC_READFROMTERMINAL);

            // 얼굴 정보
            expando_face.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FACE_INFO);
            chkFaceIndentify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
            btnRegFace.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            btnAddFace.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDeleteFace.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
            // 홍채 정보
            expando_iris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS_INFO);
            chkIrisIndentify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE7);
            btnRegIris.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            //btnAddIris.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDeleteIris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            btnAdminRestrict.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ADMIN_RESTRICT);
            chkPartition1.Text = "1";
            chkPartition2.Text = "2";
            chkPartition3.Text = "3";
            chkPartition4.Text = "4";

            // MobileKey
            expando_mobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_INFO);
            //rdbMobile_Once.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_ONCE);
            //rdbMobile_Period.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_PERIOD);
            lblMkeyPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);
            lblMobile_CoutryCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COUNTRY_CODE);
            lblMobile_PhoneNumber.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER);
            chkimmediatelyIssue.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_IMMEDIATELY_ISSUE);
            btnDiscard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DISCARD);


            // 하단 버튼
            //	MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnClose.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnBlackList.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST);


            if (m_procType == JOB.PROC_INSERT)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_USER_INSERT);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_ADD); //"사원 정보를 추가합니다.";
                btnProcess.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);

                this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
                this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
                this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            }
            else
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_USER_MODIFY);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_MODIFY); //"사원 정보를 수정합니다.";
                btnProcess.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);

                this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_green;
                this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_green_click;
                this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_green;
            }

            // 
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            //grbBasic.Font = base.Font;

            btnBlackList.Font = Font;
            btnProcess.Font = Font;
            btnClose.Font = Font;

            taskPane1.Font = base.Font;
            taskPane2.Font = Font;
            expando_exinfo.Font = Font;
            expando_restrict.Font = Font;
            expando_remotePwd.Font = Font;
            expando_etc.Font = Font;

            expando_finger.Font = Font;
            expando_pwd.Font = Font;
            expando_card.Font = Font;
            expando_face.Font = Font;
            expando_iris.Font = Font;
            expando_mobileKey.Font = Font;



            btnAddPicture.Font = Font;
            btnDeletePicture.Font = Font;
            btnCapturePicture.Font = Font;

            btnAdminRestrict.Font = Font;
            btnInitRemotePwd.Font = Font;
            btnVoip.Font = Font;

            btnEnroll.Font = Font;
            btnDeleteFinger.Font = Font;
            btnDuress.Font = Font;

            btnReadCard.Font = Font;
            btnAddCard.Font = Font;
            btnDeleteCard.Font = Font;

            btnRegFace.Font = Font;
            btnAddFace.Font = Font;
            btnDeleteFace.Font = Font;

            btnRegIris.Font = Font;
            //btnAddFace.Font = Font;
            btnDeleteIris.Font = Font;
        }

        #endregion



        private void RefreshContent()
        {
            // 권한에 따른 소속정보 리스트 작업
            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
            {
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 0;
                cbbBranch.Enabled = false;

                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));
                cbbDept.SelectedIndex = 1;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                // 자기사업장 & 미지정만 표시
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 1;

                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cn));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

            }
            else // 전체 관리자
            {
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbbBranch.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbbBranch.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

                cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int j = 0; j < cnArr.Length; j++)
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cnArr[j]));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));
            }

            foreach (CodeName cn in SystemConfig.StaffInfo.GetCodeNames())
            {
                cbbPosition.Items.Add(Common.GetCodeNameString(cn));
            }

            if (SystemConfig.LogonInfo.uid != 0)
            {// 자기보다 하위 권한만 설정 가능
                cbbAuthority.Items.Add(Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(Global.NONE_DEFINED)));

                foreach (CodeName cn in SystemConfig.AuthorityInfo.GetCodeNames())
                {
                    int nMgrScop = SystemConfig.LogonInfo.auth.mgrScope;
                    if (nMgrScop >= ((AuthorityItem)cn.ExInfo).mgrScope)
                        cbbAuthority.Items.Add(Common.GetCodeNameString(cn));
                }
            }
            else // 전체 관리자일경우 모든 권한
            {
                foreach (CodeName cn in SystemConfig.AuthorityInfo.GetCodeNames())
                {
                    cbbAuthority.Items.Add(Common.GetCodeNameString(cn));
                }
            }

            foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
            {
                cbbAccGroup.Items.Add(Common.GetCodeNameString(cn));
            }

            if (SystemConfig.WorkTypeInfo == null)
            {
                cbbTna.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                cbbTna.SelectedIndex = 0;
            }
            else
                foreach (CodeName wt in SystemConfig.WorkTypeInfo.GetCodeNames())
                {
                    cbbTna.Items.Add(string.Format("{0} : {1}", wt.Code, wt.Name));
                }
            if (cbbTna.FindString(Global.NONE_DEFINED) < 0)
                cbbTna.Items.Insert(0, (string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE))));

            if (SystemConfig.MealTypeInfo == null)
            {
                cbbMeal.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                cbbMeal.SelectedIndex = 0;
            }
            else
                foreach (MealType mt in SystemConfig.MealTypeInfo.GetMealTypes())
                {
                    cbbMeal.Items.Add(string.Format("{0} : {1}", mt.Code, mt.Name));
                }
            if (cbbMeal.FindString(Global.NONE_DEFINED) < 0)
                cbbMeal.Items.Insert(0, (string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE))));

            if (SystemConfig.WorkMoneyInfo == null)
            {
                cbbPay.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                cbbPay.SelectedIndex = 0;
            }
            else

                foreach (CodeName wm in SystemConfig.WorkMoneyInfo.GetCodeNames())
                {
                    cbbPay.Items.Add(string.Format("{0} : {1}", wm.Code, wm.Name));
                }
            if (cbbPay.FindString(Global.NONE_DEFINED) < 0)
                cbbPay.Items.Insert(0, (string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE))));

            foreach (CodeName anti in SystemConfig.AntiPassbackInfo.GetCodeNames())
            {
                cbbLocation.Items.Add(string.Format("{0} : {1}", anti.Code, anti.Name));
            }

        }

        void Client_onClientInfo(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.REQUEST_BLANKID)
            {
                if (e.PacketHeader.ClientID != SystemConfig.CID) return;// 본인것 아닌경우 제외
                if ((byte)m_procType == (byte)JOB.PROC_INSERT && e.PacketHeader.Param1 == 0)// 수정시 ID 변경안함(이전에 요청된 Blank ID임)
                {
                    this.SafeInvoke(l =>
                        {
                            txtID.Text = e.PacketHeader.Param2.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                            if (SystemConfig.ServerConfig.Gerneral.uniquetype == 1)
                                txtUnique.Text = txtID.Text;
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
                            this.SafeInvoke(l =>
                                {
                                    dtpMobile_Start.Enabled = true;
                                    dtpMobile_End.Enabled = false;
                                    txtMobile_CountryCode.Enabled = true;
                                    txtMobile_PhoneNumber.Enabled = true;
                                    RemoveMobileKeyInfo(e.PacketHeader.Param1);
                                });
                        }
                        break;
                    default:    //기타 오류
                        break;
                }
            }
        }

        private void InitializeData()
        {//	m_id = Val2Str(GetBlankID(), sc.uidCipher); // 다음 빈자리 ID
            RequestBlankID(); // 다음 빈자리 ID 서버에게 요청함 by kks

            txtName.Text = "";
            dtRegDate.Value = DateTime.Now;

            if (SystemConfig.ServerConfig.Gerneral.uniquetype == 1)  // 사용자ID 동일사용
            {
                txtUnique.Enabled = false;
                txtUnique.Text = txtID.Text;
            }
            else
            {
                txtUnique.Text = "";
            }
            //cbbAthentiType.SelectedIndex = 0;
            txtTInputPwd.Text = txtTConfirmPwd.Text = "";
            cbbPeriodLimitType.SelectedIndex = 0;
            dtLimitStart.Value = dtLimitEnd.Value = DateTime.Now;
            chkIdentify.Checked = true;
            //cbbRegLevel
            //m_registLevel.Format("%d", g_InitInfo0.SecurityLevelForEnroll);
            cbbRegLevel.SelectedIndex = (int)Global.BioAPI_initInfo0.SecurityLevelForEnroll - 1;
            cbbVerifyLevel.SelectedIndex = 0;

            // 로그온에따른 사업장 및 부서 표시
            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서관리자
            {
                cbbBranch.SelectedIndex = 0; // 사업장 미지정
                cbbDept.SelectedIndex = cbbDept.FindString(SystemConfig.LogonInfo.cPost); // 로그온자의 부서
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장
            {
                cbbBranch.SelectedIndex = cbbBranch.FindString(SystemConfig.LogonInfo.cOffice); // 로그온자의 사업장		
                cbbDept.SelectedIndex = 0; // 부서 미지정
            }
            else // 전체
            {
                cbbBranch.SelectedIndex = 0;// 사업장 미지정
                cbbDept.SelectedIndex = 0; // 부서 미지정
            }

            cbbPosition.SelectedIndex = cbbPosition.FindString(Global.NONE_DEFINED); // 미지정
            cbbAuthority.SelectedIndex = cbbAuthority.FindString(Global.NONE_DEFINED); // 미지정
            cbbAccGroup.SelectedIndex = cbbAccGroup.FindString(Global.NONE_DEFINED); // 미지정
            cbbTna.SelectedIndex = cbbTna.FindString(Global.NONE_DEFINED); // 미지정
            cbbMeal.SelectedIndex = cbbMeal.FindString(Global.NONE_DEFINED); // 미지정           
            cbbPay.SelectedIndex = cbbPay.FindString(Global.NONE_DEFINED); // 미지정
            txtTel.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtEtc.Text = "";
            txtCardNumber.Text = "";
            txtNotice.Text = "";
            cbbLocation.SelectedIndex = cbbLocation.FindString(Global.NONE_DEFINED);
            txtUserMsg.Text = "";

            //m_strIndexNo = "";
            m_strOldAccessGroup = Global.NONE_DEFINED;

            txtRInputPwd.Text = txtRConfirmPwd.Text = "";
            chkPartition1.Checked = true; // Default
            chkPartition2.Checked = false;
            chkPartition3.Checked = false;
            chkPartition4.Checked = false;

            d_duressfinger = new byte[10];
            lsbCard.Items.Clear();

            picUserPicture.Image = null;

            cbbAuthCombination.SelectedIndex = 0;
            chkFP.Enabled = true;
            chkPw.Enabled = true;
            chkCard.Enabled = true;
            chkFace.Enabled = true;
            chkIris.Enabled = true;
            chkMobileKey.Enabled = true;

            chkFP.Checked = false;
            chkPw.Checked = false;
            chkFPCard.Checked = false;
            chkCard.Checked = false;
            chkFace.Checked = false;
            chkIris.Checked = false;
            chkMobileKey.Checked = false;

            EnableFP(false);
            EnablePW(false);
            EnableCard(false);
            EnableFace(false);
            EnableIris(false);
            EnableMobileKey(false);

            //얼굴정보 초기화 2019.06.12
            m_fd = new FACE_DATA();
            d_faceA = new byte[SIZE.FACE];
            l_faceA = 0;
            
            // 홍채정보 초기화
            m_irisd = new IRIS_DATA();
            d_iris = new byte[SIZE.IRIS];
            l_iris = 0;

            // 지문 정보 초기화
            m_curFIR.TextFIR = null;
            // 제어 가능한 Access Group 초기화
            if (lstUseAG == null)
                lstUseAG = new List<CodeName>();
            else
                lstUseAG.Clear();

            //모바일키 날짜 초기화
            dtpMobile_Start.Value = DateTime.Now;
            dtpMobile_End.Value = DateTime.Now.AddDays(365);
            txtMobile_CountryCode.Text = "";
            txtMobile_PhoneNumber.Text = "";
            chkimmediatelyIssue.Checked = false;

            chkFaceIndentify.Checked = true;
            chkIrisIndentify.Checked = true;

            // 설정에 따른 변경값 적용
            SelchangeCbOptDateLimit();
            EnableAccessMeasure();
            //SelchangeCbAuthority(1); // loding 시 파라미터 = 1

            txtName.Focus();
          
        }

        private void SelchangeCbOptDateLimit()
        {
            if (cbbPeriodLimitType.SelectedIndex == 0)
            {
                dtLimitStart.Enabled = false;
                dtLimitEnd.Enabled = false;
            }
            else
            {
                dtLimitStart.Enabled = true;
                dtLimitEnd.Enabled = true;
            }
        }

        /// <summary>
        /// 기존 사원 정보 셋팅
        /// v3.x RefreshData 와 같은 기능
        /// </summary>
        private void SetDataToView()
        {
            string str;
            DBFunction dbFunc = new DBFunction();

            User user = dbFunc.GetUser(UserID);
            Employee employee = dbFunc.GetEmployee(UserID);

            //User user = SystemConfig.UserInfo.GetUser(UserID);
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
                    //SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", str);
                    return;
                }
            }
            if (employee == null)
                MessageBoxEx.Show("There is no information to tEmploye database.");

            //Employee employee = SystemConfig.EmployeeInfo.GetEmployee(UserID);

            txtID.Text = UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            txtName.Text = user.Name;

            if (user.RegDate.Trim().Length == 14)
                dtRegDate.Value = new DateTime(int.Parse(user.RegDate.Remove(4)), int.Parse(user.RegDate.Remove(0, 4).Remove(2)), int.Parse(user.RegDate.Remove(0, 6).Remove(2)), int.Parse(user.RegDate.Remove(0, 8).Remove(2)), int.Parse(user.RegDate.Remove(0, 10).Remove(2)), int.Parse(user.RegDate.Remove(0, 12)));
            else
                dtRegDate.Value = DateTime.Now;

            m_szOriginRemotePwd = user.RemotePW;

            txtUnique.Text = user.Unique;


            m_strOldAccessGroup = user.AccessGroup; // 권한 밖의 출입그룹 지정자의 정보변경시 이전 출입그룹을 그대로 지정해주기 위해 이전코드 보관함.
            txtTInputPwd.Text = txtTConfirmPwd.Text = user.Password;
            cbbPeriodLimitType.SelectedIndex = user.OptDateLimit;
            txtRInputPwd.Text = txtRConfirmPwd.Text = user.RemotePW;

            chkLoginLock.Checked = Convert.ToBoolean(user.LogonLocked);

            if (user.DateLimit.Trim().Length == 16)
            {
                dtLimitStart.Value = new DateTime(int.Parse(user.DateLimit.Remove(4)), int.Parse(user.DateLimit.Remove(0, 4).Remove(2)), int.Parse(user.DateLimit.Remove(0, 6).Remove(2)));
                int yyyy = int.Parse(user.DateLimit.Substring(8, 4)); yyyy = yyyy > 9998 ? 9998 : yyyy;
                dtLimitEnd.Value = new DateTime(yyyy, int.Parse(user.DateLimit.Remove(0, 12).Remove(2)), int.Parse(user.DateLimit.Remove(0, 14)));
            }
            else
            {
                dtLimitStart.Value = DateTime.Now;
                dtLimitEnd.Value = DateTime.Now;
            }

            cbbBranch.SelectedIndex = cbbBranch.FindString(string.IsNullOrEmpty(employee.Office) ? Global.NONE_DEFINED : employee.Office);
            if (cbbBranch.SelectedIndex < 0) cbbBranch.SelectedIndex = 0;
            cbbDept.SelectedIndex = cbbDept.FindString(string.IsNullOrEmpty(employee.Post) ? Global.NONE_DEFINED : employee.Post);
            if (cbbDept.SelectedIndex < 0) cbbDept.SelectedIndex = 0;
            cbbPosition.SelectedIndex = cbbPosition.FindString(string.IsNullOrEmpty(employee.Staff) ? Global.NONE_DEFINED : employee.Staff);
            if (cbbPosition.SelectedIndex < 0) cbbPosition.SelectedIndex = 0;
            cbbAuthority.SelectedIndex = cbbAuthority.FindString(string.IsNullOrEmpty(employee.Authority) ? Global.NONE_DEFINED : employee.Authority);
            if (cbbAuthority.SelectedIndex < 0) cbbAuthority.SelectedIndex = 0;
            cbbAccGroup.SelectedIndex = cbbAccGroup.FindString(string.IsNullOrEmpty(user.AccessGroup) ? Global.NONE_DEFINED : user.AccessGroup);
            if (cbbAccGroup.SelectedIndex < 0) cbbAccGroup.SelectedIndex = 0;
            cbbTna.SelectedIndex = cbbTna.FindString(string.IsNullOrEmpty(employee.Work) ? Global.NONE_DEFINED : employee.Work);
            if (cbbTna.SelectedIndex < 0) cbbTna.SelectedIndex = 0;
            cbbMeal.SelectedIndex = cbbMeal.FindString(string.IsNullOrEmpty(employee.Meal) ? Global.NONE_DEFINED : employee.Meal);
            if (cbbMeal.SelectedIndex < 0) cbbMeal.SelectedIndex = 0;
            cbbPay.SelectedIndex = cbbPay.FindString(string.IsNullOrEmpty(employee.Money) ? Global.NONE_DEFINED : employee.Money);
            if (cbbPay.SelectedIndex < 0) cbbPay.SelectedIndex = 0;
            txtTel.Text = employee.Phone;
            txtEmail.Text = employee.Email;
            txtAddress.Text = employee.Address;
            txtEtc.Text = employee.Remark;
            cbbLocation.SelectedIndex = user.PassbackStatus.Length > 0 ? cbbLocation.FindString(user.PassbackStatus) : cbbLocation.FindString(Global.NONE_DEFINED);
            txtNotice.Text = user.Notice;
            chkNotice.Checked = Convert.ToBoolean(user.IsNotice);
            chkExceptPassback.Checked = Convert.ToBoolean(user.ExceptPassback);
            txtUserMsg.Text = user.UserMessage;
            //m_strIndexNo = d_indexno;

            chkPartition1.Checked = (user.Partition & 1) == 0 ? false : true;
            chkPartition2.Checked = (user.Partition & 2) == 0 ? false : true;
            chkPartition3.Checked = (user.Partition & 4) == 0 ? false : true;
            chkPartition4.Checked = (user.Partition & 8) == 0 ? false : true;

            m_szOriginRemotePwd = user.RemotePW;

            //if (cbbAthentiType.Items.Count <= user.AccessType)
            //{
            //    MessageBoxEx.Show("The authentication type is not supported.");
            //    cbbAthentiType.SelectedIndex = 0;
            //}
            //else
            //    cbbAthentiType.SelectedIndex = user.AccessType;

            byte[] auth_ex = new byte[2];
            Common.memcpy(auth_ex, 0, user.AuthValue);

            //memcpy(&up, &auth_ex[0], sizeof(USER_PROPERTY));
            //memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));
            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte(auth_ex[0]);
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up_ex.SetByte(auth_ex[1]);

            chkFP.Checked = up.finger;
            chkFPCard.Checked = up.fpcard;
            chkPw.Checked = up.password;
            chkCard.Checked = up.card;
            chkFace.Checked = up_ex.face;
            chkMobileKey.Checked = up_ex.mobilekey;
            chkIris.Checked = up_ex.iris;
            cbbAuthCombination.SelectedIndex = up.operation ? 1 : 0;

            if (chkFPCard.Checked)
            {
                chkFP.Checked = false;
                chkPw.Checked = false;
                chkCard.Checked = false;
                chkFace.Checked = false;
                chkIris.Checked = false;
                chkMobileKey.Checked = false;
                chkFP.Enabled = false;
                chkPw.Enabled = false;
                chkCard.Enabled = false;
                chkFace.Enabled = false;
                chkIris.Enabled = false;
                chkMobileKey.Enabled = false;

                EnableFP(chkFP.Checked);
                EnablePW(chkPw.Checked);
                EnableCard(chkCard.Checked);
                EnableFace(chkFace.Checked);
                EnableIris(chkIris.Checked);
                EnableMobileKey(chkMobileKey.Checked);
            }


            // 카드 정보
            List<UserCard> usrCardList = dbFunc.GetUserCard(UserID);
            foreach (UserCard item in usrCardList)
            {
                lsbCard.Items.Add(item.CardNum);
            }

            //UserCard[] usrCardArr = SystemConfig.UserCardInfo.GetUserCardList(UserID).ToArray();
            //for (int ucidx = 0; ucidx < usrCardArr.Length; ucidx++)
            //{
            //    lsbCard.Items.Add(usrCardArr[ucidx].CardNum);
            //}
            //}

            // 지문 데이타 처리            
            UserFinger usrFinger = dbFunc.GetUserFinger(UserID);
            //UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(UserID);
            //if (usrFinger != null && usrFinger.TextFIR != null)
            if (usrFinger != null && !string.IsNullOrEmpty(usrFinger.strTextFIR))
            {
                m_curFIR.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                m_curFIR.TextFIR = usrFinger.strTextFIR;//Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
            }
            chkIdentify.Checked = Convert.ToBoolean(user.Identify);
            cbbRegLevel.SelectedIndex = (int)Global.BioAPI_initInfo0.SecurityLevelForEnroll - 1;
            cbbVerifyLevel.SelectedIndex = user.VerifyLevel;
            d_duressfinger = user.DuressFinger;


            // 사진 정보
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
                //byte[] bimgArr = new byte[up.Picture.Length - 8];
                byte[] bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = bArrPicture[i + 8];
                }
                if (bimgArr.Length > 0)
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap nimg = new Bitmap(ms);
                    picUserPicture.Image = nimg;
                }

            }

            // 얼굴 정보
            btnRegFace.Enabled = true;
            btnAddFace.Enabled = false;
            btnDeleteFace.Enabled = false;
            //UserFace usrFace = SystemConfig.UserFaceInfo.GetUserFace(UserID);            
            UserFace usrFace = dbFunc.GetUserFace(UserID);
            if (usrFace != null)
            {
                byte[] bArr = new byte[4];
                Common.memcpy(bArr, 0, usrFace.Face, 0, 4);
                m_fd.Length = BitConverter.ToInt32(bArr, 0);

                bArr = new byte[4];
                Common.memcpy(bArr, 0, usrFace.Face, 4, 4);
                m_fd.FaceType = BitConverter.ToInt32(bArr, 0);

                bArr = new byte[4];
                Common.memcpy(bArr, 0, usrFace.Face, 8, 4);
                m_fd.FaceNumber = BitConverter.ToInt32(bArr, 0);

                //m_fd.FaceInfo = new FACE_BLOCK[m_fd.FaceNumber];
                //FACE_BLOCK fb = new FACE_BLOCK();
                //int fbSize = Marshal.SizeOf(fb);
                //int idx = 8;
                //for (int i = 0; i < m_fd.FaceNumber; i++)
                //{
                //    bArr = new byte[m_fd.Length];
                //    Common.memcpy(bArr, 0, usrFace.Face, idx, fbSize);

                //    fb = new FACE_BLOCK();
                //    DataManager.ByteToStruct(bArr, fb);

                //    m_fd.FaceInfo[i] = fb;
                //    idx = idx + ((i + 1) * fbSize);
                //}

                d_faceA = (byte[])usrFace.Face.Clone();
                //l_faceA = d_faceA.Length;
                l_faceA = usrFace.FaceLen;

                if (m_fd.FaceNumber == 0)
                {
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = false;
                    btnDeleteFace.Enabled = false;
                }
                if (m_fd.FaceNumber >= 6)
                {
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = false;
                    btnDeleteFace.Enabled = true;
                }
                else
                {
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = true;
                    btnDeleteFace.Enabled = true;
                }
            }
            else
            {
                btnRegFace.Enabled = true;
                btnAddFace.Enabled = false;
                btnDeleteFace.Enabled = false;
            }
            chkFaceIndentify.Checked = Convert.ToBoolean(user.FaceIdentify);


            // 홍채 정보
            btnRegIris.Enabled = true;
            //btnAddFace.Enabled = false;
            btnDeleteIris.Enabled = false;
            UserIris usrIris = dbFunc.GetUserIris(UserID);

            if (usrIris != null)
            {
                byte[] bArr = new byte[4];
                Common.memcpy(bArr, 0, usrIris.Iris, 0, 4);
                m_irisd.Length = BitConverter.ToInt32(bArr, 0);

                bArr = new byte[4];
                Common.memcpy(bArr, 0, usrIris.Iris, 4, 4);
                m_irisd.IrisType = BitConverter.ToInt32(bArr, 0);

                bArr = new byte[4];
                Common.memcpy(bArr, 0, usrIris.Iris, 8, 4);
                m_irisd.IrisNumber = BitConverter.ToInt32(bArr, 0);

                d_iris = (byte[])usrIris.Iris.Clone();
                //l_faceA = d_faceA.Length;
                l_iris = usrIris.IrisLen;

                if (m_irisd.IrisNumber == 0)
                {
                    btnRegIris.Enabled = true;
                    //btnAddFace.Enabled = false;
                    btnDeleteIris.Enabled = false;
                }
                if (m_irisd.IrisNumber >= 6)
                {
                    btnRegIris.Enabled = true;
                    //btnAddFace.Enabled = false;
                    btnDeleteIris.Enabled = true;
                }
                else
                {
                    btnRegIris.Enabled = true;
                    //btnAddFace.Enabled = true;
                    btnDeleteIris.Enabled = true;
                }
            }
            else
            {
                btnRegIris.Enabled = true;
                //btnAddFace.Enabled = false;
                btnDeleteIris.Enabled = false;
            }
            
            chkIrisIndentify.Checked = Convert.ToBoolean(user.IrisIdentify);

            //권한 제한 정보 얻기
            if (lstUseAG == null)
                lstUseAG = new List<CodeName>();
            else
                lstUseAG.Clear();
            if (SystemConfig.ServerConfig.Gerneral.adminRestrict == 1)
            {
                str = string.Format("where L_UId = {0}", UserID);
                byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
                byte retVal;
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("iAdminRestrict", 1, str,
                     "C_AccessGroup", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, l_code);
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            CodeName cn = new CodeName();
                            cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            lstUseAG.Add(cn);
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBoxEx.Show("[FR:iAdminRestrict] Fail to Refresh Employe.!!!");
                    }
                }
                finally
                {
                    retVal = SocketManager.UDBClient.dbFetchEnd();
                }
            }

            // 설정에 따른 변경값 적용
            SelchangeCbOptDateLimit();
            EnableAccessMeasure();
            //SelchangeCbAuthority();

            //안티패스백 상태



            // Mobile Key     
            dtpMobile_Start.Enabled = true;
            dtpMobile_End.Enabled = false;
            UserMobileKey usrImkey = dbFunc.GetUserMobileKey(UserID);

            if (usrImkey != null)
            {
                chkimmediatelyIssue.Checked = usrImkey.NowIssue == 1 ? true : false;
                if (string.IsNullOrEmpty(usrImkey.period))
                {
                    dtpMobile_Start.Value = DateTime.Now;
                    dtpMobile_End.Value = DateTime.Now.AddDays(365);
                }
                else
                {
                    dtpMobile_Start.Value = new DateTime(int.Parse(usrImkey.period.Substring(0, 4)), int.Parse(usrImkey.period.Substring(4, 2)), int.Parse(usrImkey.period.Substring(6, 2))); //,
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
                    chkimmediatelyIssue.Enabled = true;
                }
                else
                {
                    dtpMobile_Start.Enabled = false;
                    dtpMobile_End.Enabled = false;
                    txtMobile_CountryCode.Enabled = false;
                    txtMobile_PhoneNumber.Enabled = false;
                    chkimmediatelyIssue.Enabled = false;
                }
            }
            else
            {
                dtpMobile_Start.Enabled = true;
                dtpMobile_End.Enabled = false;
                txtMobile_CountryCode.Enabled = true;
                txtMobile_PhoneNumber.Enabled = true;
                chkimmediatelyIssue.Enabled = true;

                dtpMobile_Start.Value = DateTime.Now;
                dtpMobile_End.Value = DateTime.Now.AddDays(365);
            }

            if (chkMobileKey.Checked)
                GetMobileKeyStatus();

            // VOIP 세팅
            if (user.UserVoip != null)
            {
                d_voipused = user.UserVoip.Voipused;
                d_dooropen = user.UserVoip.Dooropen;
                d_autoanswer = user.UserVoip.Autoanswer;
                d_enablemeta1 = user.UserVoip.EnableMeta1;
                d_ringcount1 = user.UserVoip.Ringcount1;
                d_loginid1 = user.UserVoip.Loginid1 == null ? "" : user.UserVoip.Loginid1;
                d_sipaddr1 = user.UserVoip.Sipaddr1 == null ? "" : user.UserVoip.Sipaddr1;
                d_enablemeta2 = user.UserVoip.EnableMeta2;
                d_ringcount2 = user.UserVoip.Ringcount2;
                d_loginid2 = user.UserVoip.Loginid2 == null ? "" : user.UserVoip.Loginid2;
                d_sipaddr2 = user.UserVoip.Sipaddr2 == null ? "" : user.UserVoip.Sipaddr2;
            }


            //CheckAuthMode();
        }

        private void GetDataFromView()
        {
            UID = int.Parse(txtID.Text);
            d_name = txtName.Text;
            d_password = txtTInputPwd.Text;
            d_remotepwd = txtRInputPwd.Text;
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
                common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, txtTInputPwd.Text);
                d_password = Common.GetString(tmpArr);
                d_password = d_password.Replace("\0", "");
                // 원격비밀번호 암호화
                Array.Clear(tmpArr, 0, tmpArr.Length);
                common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, txtRInputPwd.Text);
                d_remotepwd = Common.GetString(tmpArr);
                d_remotepwd = d_remotepwd.Replace("\0", "");
            }


            d_type = Global.USER_EMPLOYE;

            d_logonlocked = (chkLoginLock.Checked ? 1 : 0);

            d_optdatelimit = cbbPeriodLimitType.SelectedIndex;
            d_datelimit = dtLimitStart.Value.ToString("yyyyMMdd") + dtLimitEnd.Value.ToString("yyyyMMdd");
            d_regdate = dtRegDate.Value.ToString("yyyyMMddHHmmss");
            d_office = cbbBranch.Text.Remove(Common.GetCodeSize(cbbBranch.Text));
            d_post = cbbDept.Text.Remove(Common.GetCodeSize(cbbDept.Text));
            d_staff = cbbPosition.Text.Remove(Common.GetCodeSize(cbbPosition.Text));
            d_authority = cbbAuthority.Text.Remove(Common.GetCodeSize(cbbAuthority.Text));

            // 관리권한 밖의 출입그룹으로 이미 지정된 경우 Combo에서 선택되지 않고 넘어옴 ==> 이전값 그대로 유지시켜 줌
            if (cbbAccGroup.Text == "")
                d_accessgroup = m_strOldAccessGroup;
            else
                d_accessgroup = cbbAccGroup.Text.Remove(Common.GetCodeSize(cbbAccGroup.Text));

            d_work = cbbTna.Text.Trim().Length > 0 ? cbbTna.Text.Remove(Common.GetCodeSize(cbbTna.Text)) : Global.NONE_DEFINED;
            d_meal = cbbMeal.Text.Trim().Length > 0 ? cbbMeal.Text.Remove(Common.GetCodeSize(cbbMeal.Text)) : Global.NONE_DEFINED;
            d_money = cbbPay.Text.Trim().Length > 0 ? cbbPay.Text.Remove(Common.GetCodeSize(cbbPay.Text)) : Global.NONE_DEFINED;
            d_phone = txtTel.Text;
            d_email = txtEmail.Text;
            d_address = txtAddress.Text;
            d_remark = txtEtc.Text;
            d_notice = txtNotice.Text;
            d_passbackstatus = cbbLocation.Text.Trim().Length > 0 ? cbbLocation.Text.Remove(Common.GetCodeSize(cbbLocation.Text)) : Global.NONE_DEFINED;
            d_usermsg = txtUserMsg.Text;
            //l_indexno = sprintf(d_indexno, m_strIndexNo);

            d_identify = chkIdentify.Checked ? 1 : 0;
            d_Face1toN = chkFaceIndentify.Checked ? 1 : 0;
            d_Iris1toN = chkIrisIndentify.Checked ? 1 : 0;
            d_isnotice = chkNotice.Checked ? 1 : 0;
            d_verifylevel = string.IsNullOrEmpty(cbbVerifyLevel.Text) ? 0 : Convert.ToInt32(cbbVerifyLevel.Text.Remove(1));
            //d_accesstype = cbbAthentiType.SelectedIndex;

            //인증수단 확장
            byte[] dataBuff = new byte[2];
            USER_PROPERTY up = new USER_PROPERTY();
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up.identify = d_identify == 0 ? false : true;
            up.operation = cbbAuthCombination.SelectedIndex == 0 ? false : true;
            up.card = chkCard.Checked;
            up.password = chkPw.Checked;
            up.fpcard = chkFPCard.Checked;
            up.finger = chkFP.Checked;
            up_ex.face = chkFace.Checked;
            up_ex.mobilekey = chkMobileKey.Checked;
            up_ex.iris = chkIris.Checked;
            dataBuff[0] = up.GetByte();
            dataBuff[1] = up_ex.GetByte();
            d_AuthValue = dataBuff[0] << 0;
            d_AuthValue += dataBuff[1] << 8;



            d_blacklist = 0;
            d_exceptpassback = chkExceptPassback.Checked ? 1 : 0;
            //d_Partition = m_chkPartition1 + m_chkPartition2*2 + m_chkPartition3*4 + m_chkPartition4*8;
            d_Partition = (chkPartition1.Checked ? 1 : 0) + (chkPartition2.Checked ? 1 * 2 : 0) + (chkPartition3.Checked ? 1 * 4 : 0) + (chkPartition4.Checked ? 1 * 8 : 0);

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

            // 사진 이미지 데이타 얻음
            if (picUserPicture.Image != null)
            {
                byte[] imgArr;
                MemoryStream ms = new MemoryStream();
                picUserPicture.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                imgArr = ms.ToArray();

                if (imgArr.Length <= SIZE.PICTURE)
                {
                    // DB에 저장할 데이타 생성
                    d_picture = new byte[SIZE.PICTURE_BUFF];
                    Buffer.BlockCopy(Encoding.Default.GetBytes("JPG"), 0, d_picture, 0, 3);
                    Buffer.BlockCopy(BitConverter.GetBytes(imgArr.Length), 0, d_picture, 4, 4);
                    Buffer.BlockCopy(imgArr, 0, d_picture, 8, imgArr.Length);
                    l_picture = imgArr.Length + Marshal.SizeOf(new Picture_header());
                }
                else
                {
                    //l_picture = 0;
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVER_PICTURESIZE));
                    //return

                    // 이미지 줄이기
                    Bitmap nimg = new Bitmap((Image)picUserPicture.Image.Clone());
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
                    picUserPicture.Image = newImage;
                    picUserPicture.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    imgArr = ms.ToArray();

                    //if (imgArr.Length <= SIZE.PICTURE)
                    //{  // DB에 저장할 데이타 생성
                    d_picture = new byte[SIZE.PICTURE_BUFF];
                    Buffer.BlockCopy(Encoding.Default.GetBytes("JPG"), 0, d_picture, 0, 3);
                    Buffer.BlockCopy(BitConverter.GetBytes(imgArr.Length), 0, d_picture, 4, 4);
                    Buffer.BlockCopy(imgArr, 0, d_picture, 8, imgArr.Length);
                    l_picture = imgArr.Length + Marshal.SizeOf(new Picture_header());
                    //}

                }
            }
            else
            {
                l_picture = 0;
            }

            // Mobile key
            d_mobile_keytype = 1;
            d_imkeyissue = chkimmediatelyIssue.Checked == true ? 1 : 0;
            d_mobilephone = txtMobile_PhoneNumber.Text;
            d_countrycode = txtMobile_CountryCode.Text;
            d_mobile_period = dtpMobile_Start.Value.ToString("yyyyMMdd") + "0000";
            d_mobile_period += dtpMobile_End.Value.ToString("yyyyMMdd") + "2359";

        }

        private void EnableAccessMeasure()
        {
            EnableFP(chkFP.Checked);
            EnablePW(chkPw.Checked);
            EnableCard(chkCard.Checked);
            EnableFace(chkFace.Checked);
            EnableIris(chkIris.Checked);
            EnableMobileKey(chkMobileKey.Checked);

            //            switch (cbbAthentiType.Text)
            //            {
            //                case Global.AUTHTYPE_01_FP: // FP
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(false);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_02_FP_CARD: // FpCard
            //                    EnableFP(true);			// 지문카드 2006.12.14
            //                    EnablePW(false);
            //                    EnableCard(false);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_03_PW: // PW
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(false);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_04_CD: // Card
            //                    EnableFP(false);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_05_CD_OR_FP: // Card or FP
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_06_CD_AND_FP: // Card and FP
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    chkIdentify.Checked = false;
            //                    chkIdentify.Enabled = false;
            //                    break;
            //                case Global.AUTHTYPE_07_CD_OR_PW: // Card or PW
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_08_CD_AND_PW: // Card and PW
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_09_ID_OR_CD_AND_FP: // (ID and FP) or (Card and FP)
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    chkIdentify.Checked = false;
            //                    chkIdentify.Enabled = false;
            //                    break;
            //                case Global.AUTHTYPE_10_ID_OR_CD_AND_PW: // (ID and PW) or (Card and PW)
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_11_FP_AND_PW:
            //                case Global.AUTHTYPE_12_FP_OR_PW:
            //                    EnableFP(true);
            //                    EnablePW(true);
            //                    EnableCard(false);
            //                    EnableFace(false);
            //                    break;
            //                case Global.AUTHTYPE_13_CD_AND_PW_AND_FP:
            //                    EnableFP(true);
            //                    EnablePW(true);
            //                    EnableCard(true);
            //                    EnableFace(false);
            //                    break;
            //#if _AC7000
            //                case Global.AUTHTYPE_14_FA:
            //                    EnableFP(false);
            //                    EnablePW(false);
            //                    EnableCard(false);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_15_FA_OR_PW:
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(false);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_16_CD_OR_FA:
            //                    EnableFP(false);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_17_FP_OR_FA:
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(false);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_18_CD_OR_FP_OR_FA:
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_19_CD_AND_FA:
            //                    EnableFP(false);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_20_ID_FA_OR_CD_FA:
            //                    EnableFP(false);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_21_FP_AND_FA:
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(false);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_22_FA_AND_PW:
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(false);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_23_CD_AND_FP_AND_FA:
            //                    EnableFP(true);
            //                    EnablePW(false);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_24_CD_AND_FA_AND_PW:
            //                    EnableFP(false);
            //                    EnablePW(true);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_25_FP_AND_FA_AND_PW:
            //                    EnableFP(true);
            //                    EnablePW(true);
            //                    EnableCard(false);
            //                    EnableFace(true);
            //                    break;
            //                case Global.AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW:
            //                    EnableFP(true);
            //                    EnablePW(true);
            //                    EnableCard(true);
            //                    EnableFace(true);
            //                    break;
            //#endif
            //            }

        }

        private void EnableFP(bool bFlag)
        {
            expando_finger.Collapsed = !bFlag;

            chkIdentify.Enabled = bFlag;
            cbbVerifyLevel.Enabled = bFlag;
            cbbRegLevel.Enabled = bFlag;
            btnEnroll.Enabled = bFlag;
            btnDeleteFinger.Enabled = bFlag;
            btnDuress.Enabled = bFlag;
        }

        private void EnablePW(bool bFlag)
        {
            expando_pwd.Collapsed = !bFlag;

            txtTInputPwd.Enabled = bFlag;
            txtTConfirmPwd.Enabled = bFlag;
        }

        private void EnableCard(bool bFlag)
        {
            expando_card.Collapsed = !bFlag;

            txtCardNumber.Enabled = bFlag;
            lsbCard.Enabled = bFlag;
            //btnInitRemotePwd.Enabled = bFlag;
            btnReadCard.Enabled = bFlag;
            btnAddCard.Enabled = bFlag;
            btnDeleteCard.Enabled = bFlag;
        }

        private void EnableFace(bool bFlag)
        {
            expando_face.Collapsed = !bFlag;
            chkFaceIndentify.Enabled = bFlag;
            btnRegFace.Enabled = bFlag;
            btnAddFace.Enabled = bFlag;
            btnDeleteFace.Enabled = bFlag;

            if (m_fd.FaceNumber == 0)
            {
                btnRegFace.Enabled = true;
                btnAddFace.Enabled = false;
                btnDeleteFace.Enabled = false;
            }
            if (m_fd.FaceNumber >= 6)
            {
                btnRegFace.Enabled = true;
                btnAddFace.Enabled = false;
                btnDeleteFace.Enabled = true;
            }
        }
        private void EnableIris(bool bFlag)
        {
            expando_iris.Collapsed = !bFlag;
            chkIrisIndentify.Enabled = bFlag;
            btnRegIris.Enabled = bFlag;
            //btnAddIris.Enabled = bFlag;
            btnDeleteIris.Enabled = bFlag;

            if (m_irisd.IrisNumber == 0)
            {
                btnRegIris.Enabled = true;
                //btnAddFace.Enabled = false;
                btnDeleteIris.Enabled = false;
            }
            if (m_irisd.IrisNumber >= 6)
            {
                btnRegIris.Enabled = true;
                //btnAddFace.Enabled = false;
                btnDeleteIris.Enabled = true;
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

        private void SelchangeCbAuthority()
        {

            if (cbbAuthority.Text.Length > 0 && cbbAuthority.Text.Remove(4) != Global.NONE_DEFINED) // 관리자 ==> 비밀번호 입력
            {
                txtRInputPwd.Enabled = true;
                txtRConfirmPwd.Enabled = true;
                if (m_fmLoaded) expando_remotePwd.Collapsed = false;
            }
            else
            {
                txtRInputPwd.Enabled = false;
                txtRConfirmPwd.Enabled = false;
                if (m_fmLoaded) expando_remotePwd.Collapsed = true;
            }

            EnableAdminRestrict();
        }

        //private void cbbAthentiType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //EnableAccessMeasure();
        //    if (cbbAthentiType.SelectedIndex == 0)
        //    {
        //        chkIdentify.Checked = true;
        //        chkFaceIndentify.Checked = true;
        //    }
        //    else
        //    {
        //        chkIdentify.Checked = false;
        //        chkFaceIndentify.Checked = false;
        //    }

        //}

        private void cbbAuthCombination_SelectedIndexChanged(object sender, EventArgs e)
        {
            //chkIdentify.Enabled = !chkIdentify.Enabled;
            //chkFaceIndentify.Enabled = !chkFaceIndentify.Enabled;
            //chkIdentify.Checked = !chkIdentify.Checked;
            //chkFaceIndentify.Checked = !chkFaceIndentify.Checked;

            CheckAuthMode();
        }

        private void CheckAuthMode()
        {
            // Card=mobileKey>FP>Face>Iris>PW   인증 우선 순위
            // 지문 & 비밀번호 -> 1:n = true
            // 지문 & 카드 -> 1:n = false

            if (chkFP.Checked)
            {
                chkIdentify.Enabled = true;
                chkIdentify.Checked = true;
            }
            //if (chkFace.Checked) // AC7000 얼굴 인증은 인증 순서를 타지 않음
            //{
            //    chkFaceIndentify.Enabled = true;
            //    chkFaceIndentify.Checked = true;
            //}

            if (cbbAuthCombination.SelectedIndex == 1)  //And
            {
                chkIdentify.Enabled = true;
                //chkFaceIndentify.Enabled = true;  // AC7000 얼굴 인증은 인증 순서를 타지 않음
                chkIdentify.Checked = true;
                //chkFaceIndentify.Checked = true;  // AC7000 얼굴 인증은 인증 순서를 타지 않음

                if (chkFP.Checked)
                {
                    if (chkCard.Checked || chkMobileKey.Checked)
                    {
                        chkIdentify.Enabled = false;
                        chkIdentify.Checked = false;
                    }
                }

                //if (chkFace.Checked) // AC7000 얼굴 인증은 인증 순서를 타지 않음
                //{ 
                //if (chkCard.Checked || chkFP.Checked || chkMobileKey.Checked)
                //{
                //    chkFaceIndentify.Enabled = false;
                //    chkFaceIndentify.Checked = false;
                //}
                //}
            }

            // 모바일 카드 or 시 지문카드만 안되도록 수정 181102 otk
            if (chkMobileKey.Checked)
                chkFPCard.Enabled = false;

        }

        private void cbbPeriodLimitType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelchangeCbOptDateLimit();
        }

        private void cbbAuthority_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelchangeCbAuthority();
            m_fmLoaded = true;
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            if (SystemConfig.ServerConfig.Gerneral.uniquetype == 1) txtUnique.Text = txtID.Text;
        }


        private void RequestBlankID()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_BLANKID;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = 0; // 사용자 ID 요청
            ph.Param2 = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
            //return;           

            //byte[] retInfo = SocketManager.Client.SendMessage(DataManager.StructToByte(ph), true);
            //if (retInfo == null)
            //{
            //    txtID.Text = "";
            //}
            //else
            //{
            //    byte[] bArrUsrID = new byte[4];
            //    bArrUsrID[0] = retInfo[12];
            //    bArrUsrID[1] = retInfo[13];
            //    bArrUsrID[2] = retInfo[14];
            //    bArrUsrID[3] = retInfo[15];
            //    txtID.Text = BitConverter.ToInt32(bArrUsrID, 0).ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            //}
        }

        private void btnVoip_Click(object sender, EventArgs e)
        {
            InfoUserVoipFm uservoipFm = new InfoUserVoipFm();
            uservoipFm.onUpdate += new InfoUserVoipFm.UpdateDelegate(uservoip_onUpdate);
            User usr = SystemConfig.UserInfo.GetUser(UserID);
            if (usr == null)
                uservoipFm.VoipInfo = null;
            else
                uservoipFm.VoipInfo = usr.UserVoip;
            uservoipFm.ShowDialog(this);
        }

        void uservoip_onUpdate(UserVoipInfo voipInfo)
        {
            d_voipused = voipInfo.Voipused;
            d_dooropen = voipInfo.Dooropen;
            d_autoanswer = voipInfo.Autoanswer;
            d_enablemeta1 = voipInfo.EnableMeta1;
            d_ringcount1 = voipInfo.Ringcount1;
            d_loginid1 = voipInfo.Loginid1;
            d_sipaddr1 = voipInfo.Sipaddr1;
            d_enablemeta2 = voipInfo.EnableMeta2;
            d_ringcount2 = voipInfo.Ringcount2;
            d_loginid2 = voipInfo.Loginid2;
            d_sipaddr2 = voipInfo.Sipaddr2;
        }

        private void btnAdminRestrict_Click(object sender, EventArgs e)
        {
            SetAdminRestrictFm dlg = new SetAdminRestrictFm();
            dlg.UseAG = lstUseAG;
            if (dlg.ShowDialog(this) == DialogResult.OK)
                lstUseAG = dlg.UseAG;
        }


        // 참조 사이트 : http://stackoverflow.com/questions/87753/resizing-an-image-without-losing-any-quality
        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|EMF-Plus (*.emf)|*.emf|EMF-Dual (*.emf)|*.emf|EMF (*.emf)|*.emf|PNG (*.png)|*.png|GIF (*.gif)|*.gif|TIFF (*.tif)|*.tif |All file(*.*)|*.*";
            ofd.FilterIndex = 2;
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
                try
                {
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
                    picUserPicture.Image = newImage;
                }
                catch (Exception ex)
                {
                    MessageBoxEx.Show(ex.Message, "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    fs.Close();
                }
            }


            //OpenFileDialog ofd = new OpenFileDialog();
            //ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|EMF-Plus (*.emf)|*.emf|EMF-Dual (*.emf)|*.emf|EMF (*.emf)|*.emf|PNG (*.png)|*.png|GIF (*.gif)|*.gif|TIFF (*.tif)|*.tif |All file(*.*)|*.*";
            //ofd.FilterIndex = 2;
            //if (ofd.ShowDialog(this) == DialogResult.OK)
            //{
            //    int nWidth = 320;
            //    int nHeight = 240;
            //    FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
            //    Bitmap nimg = new Bitmap(fs);
            //    Bitmap newImage = null;

            //    do
            //    {
            //        nWidth = (int)(nWidth / 1.2);
            //        nHeight = (int)(nHeight / 1.2);

            //        newImage = new Bitmap(nWidth, nHeight);
            //        using (Graphics gr = Graphics.FromImage(newImage))
            //        {
            //            gr.SmoothingMode = SmoothingMode.HighQuality;
            //            gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
            //            gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
            //            gr.DrawImage(nimg, new Rectangle(0, 0, nWidth, nHeight));
            //        }
            //        fs.Close();
            //        newImage.Save(string.Format("{0}\\tmp.jpg", Global.StartupPath));

            //        fs = new FileStream(string.Format("{0}\\tmp.jpg", Global.StartupPath), FileMode.Open);
            //        nimg = new Bitmap(fs);
            //    } while (fs.Length > 7000);

            //    picUserPicture.Image = nimg;

            //    fs.Close();
            //    // 이미지 사이즈 줄이기 또 다른 방법
            //    // Bitmap objBitmap = new Bitmap(objImage, new Size(227, 171));
            //}


        }

        private void btnDeletePicture_Click(object sender, EventArgs e)
        {
            picUserPicture.Image = null;
        }

        private void btnCapturePicture_Click(object sender, EventArgs e)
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
                    picUserPicture.Image = newImage;

                }
            }
            else
            {
                timerCapCapture.Stop();
                // winAPI 방식
                webCamCapture1.CaptureHeight = picUserPicture.Height;
                webCamCapture1.CaptureWidth = picUserPicture.Width;

                webCamCapture1.Start(0);
                timerCapCapture = new System.Windows.Forms.Timer();
                timerCapCapture.Interval = 1000;
                timerCapCapture.Tick += new System.EventHandler(timerCapCapture_Tick);
                nCapCaputeTick = 6;
                timerCapCapture.Start();
            }
        }

        private void btnEnroll_Click(object sender, EventArgs e)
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
                    MessageBoxEx.Show(string.Format("{0} (Error : 0x{1:x})", MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), ret));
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
                MessageBoxEx.Show(string.Format("Enroll Function Failed - {0}", ex.ToString()));
            }
            finally
            {
                m_enrollInitInfo = null;
                m_enrollCallback = null;

                // Close Device if before opened
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }


        private void btnDeleteFinger_Click(object sender, EventArgs e)
        {
            m_ChangedFinger = true;
            m_curFIR.TextFIR = null;

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), MultiLanguage.GetText(MultiLanUnique.TDS_AUDITLOG_FPDELETE));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RegDuressInfoFm dlg = new RegDuressInfoFm();
            dlg.m_curFIR = m_curFIR;
            dlg.m_duressfinger = d_duressfinger;
            if (dlg.ShowDialog(this) == DialogResult.OK)
                d_duressfinger = dlg.m_duressfinger;
        }

        private void btnEnrollFromTerminal_Click(object sender, EventArgs e)
        {
            SystemConfig.ServerConfig.FingerPrint.EnrollUserID = Convert.ToInt32(txtID.Text);

            RegErollFromTerminal dlg = new RegErollFromTerminal();

            uint ret = UCBioAPI.Error.NONE;

            UCBioAPI.Export.EXPORT_DATA ExportData = new UCBioAPI.Export.EXPORT_DATA();

            dlg.m_pExportData = ExportData;
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ret = dlg.m_ErrorCode;
                if (ret == UCBioAPI.Error.NONE)
                {
                    ExportData = dlg.m_pExportData;
                    UCBioAPI.Type.HFIR hNewFIR;

                    //ret = UCBioAPI_ImportDataToFIR(sc.hUCBioAPI, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hNewFIR);
                    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                    ret = export.ImportDataToFIR(ExportData, UCBioAPI.Type.FIR_PURPOSE.ENROLL, out hNewFIR);
                    if (ret == UCBioAPI.Error.NONE)
                    {
                        /*
                        UCBioAPI_EXPORT_DATA_PTR	m_pExportData;

                        m_pExportData = new UCBioAPI_EXPORT_DATA;
                        memset(m_pExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));

                        UCBioAPI_INPUT_FIR InputFIR;
                        InputFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
                        InputFIR.InputFIR.FIRinBSP = &hNewFIR;
                        ret = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, m_pExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
                        if(ret != UCBioAPIERROR_NONE)
                        {   
                            CString szFormat;
                            szFormat.Format(_T("FIRToTempleate is failed! (Error : 0x%02x)"), ret);
                            AfxMessageBox(szFormat, MB_ICONERROR);
                        }
		
                        // 지문 데이터 Text에 넣기
			
                        DWORD		dwRet = 0;
                        UCBioAPI_FIR_HANDLE hFIR = NULL;
                        UCBioAPI_FIR_TEXTENCODE	tempFIR;

                        dwRet = UCBioAPI_ImportDataToFIR(sc.hUCBioAPI, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hFIR);
                        if(dwRet == UCBioAPIERROR_NONE)
                        {
                            dwRet = UCBioAPI_GetTextFIRFromHandle(hFIR, &tempFIR, FALSE);
                            if(dwRet != UCBioAPIERROR_NONE)
                                return;
                        }
                        */
                        UCBioAPI.Type.FIR_TEXTENCODE tempFIR;
                        //ret = UCBioAPI_GetTextFIRFromHandle(hNewFIR, &tempFIR, FALSE);            
                        ret = Global.ucBioAPI.GetTextFIRFromHandle(hNewFIR, out tempFIR, false);
                        if (ret == UCBioAPI.Error.NONE)
                        {
                            // 데이타 카피해둠(NULL포함)
                            //m_curFIR.IsWideChar = tempFIR.IsWideChar;
                            //UINT nStringLength = strlen(tempFIR.TextFIR) + 1; // NULL포함
                            //SAFE_DELETE(m_curFIR.TextFIR);
                            //m_curFIR.TextFIR = (UCBioAPI_CHAR_PTR)new BYTE[nStringLength];
                            //memcpy(m_curFIR.TextFIR, tempFIR.TextFIR, nStringLength);
                            m_curFIR.TextFIR = tempFIR.TextFIR;
                            // 관련 자료 삭제
                            //UCBioAPI_FreeTextFIR(&tempFIR);
                        }
                        //UCBioAPI_FreeFIRHandle(hNewFIR);

                        m_ChangedFinger = true;



                    }
                    //UCBioAPI_FreeExportData(&ExportData);

                }

                //char lstEnrollTID[64]={0,};
                //sprintf(lstEnrollTID, m_strTerminal);

            }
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

                    //byte[] keyValue = new byte[20];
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

                                byte[] keyValue = new byte[20];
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
                    {
                        retVal = SocketManager.UDBClient.dbFetchEnd();
                    }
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
                        //byte[] sCardNum = new byte[48];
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
                            if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                            {
                                byte[] temp = new byte[SIZE.CARDNUM];
                                for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                                {
                                    temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                                }
                                Common.HexToStr(sCardNum, temp, SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum);
                            }
                            else
                            {
                                //string sss = Common.GetString(buff);
                                Common.HexToStr(sCardNum, buff, (byte)buff.Length);
                                bLen = (byte)buff.Length;
                            }
                            txtCardNumber.Text = Common.GetString(sCardNum, 0, SIZE.CARDNUM);
                        }
                        else if (serialType == 2) // Decimal String
                        {
                            if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                            {
                                byte[] temp = new byte[SIZE.CARDNUM];

                                for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                                {
                                    temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                                }
                                //HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
                                uint valSerial = (uint)Common.HexToVal(temp, SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum);
                                txtCardNumber.Text = string.Format("{0:d10}", valSerial);
                            }
                            else
                            {
                                bLen = (byte)buff.Length;
                                int idxStart = 0;
                                if (bLen > 4)
                                {
                                    idxStart = bLen - 4; // 앞부분 날리고 4자리를 Decimal로 표시함.
                                    bLen = 4;
                                }
                                uint valSerial = (uint)Common.HexToVal(buff, idxStart, bLen);
                                txtCardNumber.Text = string.Format("{0:d10}", valSerial);
                            }
                        }
                        else if (serialType == 3) // 3,5 Decimal
                        {
                            try
                            {
                                // RF Card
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
                            catch
                            {
                                // SC Card
                                byte[] temp = new byte[SIZE.CARDNUM];

                                for (int i = 0; i < 4; i++)
                                {
                                    temp[i] = buff[3 - i];
                                }

                                uint valSerial = (uint)Common.HexToVal(temp, 0, 4);
                                txtCardNumber.Text = string.Format("{0:d10}", valSerial);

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
            catch (Exception ex)
            {
                MessageBoxEx.Show(Common.ExtractExceptionMsg(ex));
            }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }

        private void btnReadCardFromT_Click(object sender, EventArgs e)
        {
            ReadCardFromTerminalFm dlg = new ReadCardFromTerminalFm();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                foreach (string item in dlg.CardList)
                {
                    if (string.IsNullOrEmpty(item))
                    {
                        //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CARDNUMBER));
                        continue;
                    }
                    if (lsbCard.FindStringExact(item, 0) >= 0)
                    {
                        //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CARDNUMBER));
                        continue;
                    }
                    if (lsbCard.Items.Count >= Global.MAX_REG_CARD)
                    {
                        //MessageBoxEx.Show(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDF_OVER_MAXCARD).Replace("%d", "5")));
                        continue;
                    }

                    lsbCard.Items.Add(item);

                }

                txtCardNumber.Text = "";
                txtCardNumber.Focus();
            }
        }

        private void btnAddCard_Click(object sender, EventArgs e)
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
            txtCardNumber.Focus();
        }

        private void btnDeleteCard_Click(object sender, EventArgs e)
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

        private void btnInitRemotePwd_Click(object sender, EventArgs e)
        {
            if (SystemConfig.PwdConfig.nInitValue == 0)
            {
                txtRInputPwd.Text = SystemConfig.PwdConfig.szInitPwd;
                txtRConfirmPwd.Text = SystemConfig.PwdConfig.szInitPwd;
            }
            else if (SystemConfig.PwdConfig.nInitValue == 1)
            {
                txtRInputPwd.Text = txtUnique.Text;
                txtRConfirmPwd.Text = txtUnique.Text;
            }

            m_bInitRemotePwd = true;
        }

        /// <summary>
        /// 사용자 정보란 필수 입력 Check
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private bool CheckValidInput(JOB type)
        {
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
                    if (Common.GetLength(txtUserMsg.Text) > 20)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtUserMsg.Focus();
                        return false;
                    }
                    if (dtLimitStart.Value > dtLimitEnd.Value)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATE));
                        dtLimitStart.Focus();
                        return false;
                    }
                    // 폼 로딩때 길이 제한함
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_PHONE), SIZE_PHONE)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_EMAIL), SIZE_EMAIL)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_ADDRESS), SIZE_ADDRESS)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_PWD0), SIZE_PASSWORD)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_PWD1), SIZE_PASSWORD)) return false;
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
                    if (Common.GetLength(txtUserMsg.Text) > 20)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                        txtUserMsg.Focus();
                        return false;
                    }
                    if (dtLimitStart.Value > dtLimitEnd.Value)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATE));
                        dtLimitStart.Focus();
                        return false;
                    }
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_UNIQUE), SIZE_UNIQUEID)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_PHONE), SIZE_PHONE)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_EMAIL), SIZE_EMAIL)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_ADDRESS), SIZE_ADDRESS)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_PWD0), SIZE_PASSWORD)) return false;
                    //if (!CheckStringLength(GetDlgItem(IDC_ED_PWD1), SIZE_PASSWORD)) return false;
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

                    if (string.IsNullOrEmpty(txtName.Text) || Common.GetLength(txtName.Text) > SIZE.NAME)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                        return false;
                    }
                    break;
                default:
                    return false;
            }
            return true;
        }


        /// <summary>
        /// 단말기 비밀번호 체크
        /// </summary>
        /// <returns></returns>
        bool CheckAdminPassword()
        {
            if (chkPw.Checked)
            {
                string strPwd = txtTInputPwd.Text.Trim();
                if (string.IsNullOrEmpty(strPwd))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                    txtTInputPwd.Focus();
                    return false;
                }
                if (strPwd != txtTConfirmPwd.Text.Trim())
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                    txtTInputPwd.Focus();
                    return false;
                }
                if (Common.GetLength(txtTInputPwd.Text) > 30)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                    txtTInputPwd.Focus();
                    return false;
                }
            }
            /*
            switch (cbbAthentiType.SelectedIndex)
            {
                case 2:		// 비밀번호
                case 6:		// 카드 or 비번
                case 7:		// 카드 and 비번
                case 9:		// (ID or 카드) and 비번
                case 10:	// 지문 and 비번
                case 11:	// 지문 or 비번
                case 12:	// 카드 and 비번 and 지문
                    string strPwd = txtTInputPwd.Text.Trim();
                    if (strPwd.Length == 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                        txtTInputPwd.Focus();
                        return false;
                    }
                    if (strPwd != txtTConfirmPwd.Text.Trim())
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                        txtTInputPwd.Focus();
                        return false;
                    }
                    break;
            }
             * */

            return true;

        }

        bool CheckAccessMeasure()
        {/* 사용하지 않음
            // 인증 수단 체크 ==> 지문사용자가 아니면 지문 정보 지워버리자(유사지문 체크시 문제가됨)
            switch (cbbAthentiType.SelectedIndex)
            {
                case 0:		// 지문
                    if (m_curFIR.TextFIR == NULL)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    break;
                case 1:		// 지문카드(카드 시리얼번호는 카드 발급때 읽어서 추가함
                    if (m_curFIR.TextFIR == NULL)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    break;
                case 2:		// 비밀번호
                    if (txtTInputPwd.Text.Length == 0)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    // 지문 정보 초기화
                    SAFE_DELETE(m_curFIR.TextFIR);
                    break;
                case 3:		// 카드
                    if (lsbCard.Items.Count == 0)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    // 지문 정보 초기화
                    SAFE_DELETE(m_curFIR.TextFIR);
                    break;
                case 4:		// 카드 or 지문
                    if ((lsbCard.Items.Count == 0) && (m_curFIR.TextFIR == NULL))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    break;
                case 5:		// 카드 and 지문
                    if ((lsbCard.Items.Count == 0) || (m_curFIR.TextFIR == NULL))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    break;
                case 6:		// 카드 or 비번
                    if ((lsbCard.Items.Count == 0) && (txtTInputPwd.Text.Length == 0))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    // 지문 정보 초기화
                    SAFE_DELETE(m_curFIR.TextFIR);
                    break;
                case 7:		// 카드 and 비번
                    if ((lsbCard.Items.Count == 0) || (txtTInputPwd.Text.Length == 0))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    // 지문 정보 초기화
                    SAFE_DELETE(m_curFIR.TextFIR);
                    break;
                case 8:		// (ID or 카드) and 지문
                    if (m_curFIR.TextFIR == NULL)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    break;
                case 9:		// (ID or 카드) and 비번
                    if (txtTInputPwd.Text.Length == 0)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    // 지문 정보 초기화
                    SAFE_DELETE(m_curFIR.TextFIR);
                    break;
                case 10:	// 지문 and 비번
                    if ((m_curFIR.TextFIR == NULL) || (txtTInputPwd.Text.Length == 0))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    break;
                case 11:	// 지문 or 비번
                    if ((m_curFIR.TextFIR == NULL) && (txtTInputPwd.Text.Length == 0))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    break;
                case 12:	// 카드 and 비번 and 지문
                    if ((lsbCard.Items.Count == 0) || (txtTInputPwd.Text.Length == 0) || (m_curFIR.TextFIR == NULL))
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ACCESSTYPE)); return false; }
                    if (txtTInputPwd.Text != txtTConfirmPwd.Text)
                    { MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM)); return false; }
                    break;
            }
          * */
            return true;
        }

        /// <summary>
        /// 카드값 중복 체크
        /// </summary>
        /// <returns></returns>
        bool CheckDuplicateCardNumber()
        {
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME]; byte[] l_name = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
            //byte[] len = new byte[4];
            string wq;

            string strCard, strMsg;
            int count = lsbCard.Items.Count;
            for (int i = 0; i < count; i++)
            {
                //blacklist = 0;

                strCard = lsbCard.Items[i].ToString();
                wq = string.Format("where a.L_ID = b.L_UID and b.C_CardNum = '{0}' and b.L_UID <> {1}", strCard, txtID.Text);
                byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, iUserCard b", 3, wq,
                            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
                            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    // 카드번호 중복
                    string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    string strUserID = BitConverter.ToInt32(d_id, 0).ToString();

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
                        strMsg = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_BLACKLIST_CARDINFO), strUserID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, strCard);
                        strMsg = strMsg + string.Format("(ID:{0},Name:{1},CARD:{2})", strUserID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, strCard);
                        strMsg = "\n" + strMsg;
                        strMsg = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_CARD) + strMsg;
                    }
                    else
                    {
                        strMsg = string.Format("[CARD={0},USER={1}:{2}] {3}", strCard, strUserID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_CARDDUPLICATE));
                    }
                    MessageBoxEx.Show(strMsg);
                    return false;
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser,iUserCard] Fail to check duplicate card of Employe");
                    return false;
                }
                else // NoData
                {
                }
            }
            return true;
        }

        /// <summary>
        /// 로그인 관리자 비밀번호 체크
        /// </summary>
        /// <returns></returns>
        private bool CheckRemotePassword()
        {
            if (Common.GetLength(txtRInputPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
                return false;
            }

            string szQuery;
            string szMessage;
            byte[] nId = new byte[4];
            byte[] len = new byte[4];
            byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;

            if (txtRInputPwd.Text != txtRConfirmPwd.Text) // 확인 비밀번호 동일 체크
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                txtRConfirmPwd.Focus();
                return false;
            }

            if (txtRInputPwd.Text.Trim().Length == 0)
            {
                if (cbbAuthority.Text.Remove(4) == Global.NONE_DEFINED) return true; // 일반 사용자인 경우 입력 없으면 통과 (관리자는 입력 필수)
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                expando_remotePwd.Collapsed = false;//Opened
                txtRInputPwd.Focus();
                return false;
            }

            if (m_bInitRemotePwd)
            {
                // 초기화 된것은 아래 조건 무시
                return true;
            }

            if (txtRInputPwd.Text.Length == 64) // 기존 암호화된 비밀번호
            {
                return true;
            }

            if (SystemConfig.PwdConfig.nLengthMin > txtRInputPwd.Text.Length || txtRInputPwd.Text.Length > SystemConfig.PwdConfig.nLengthMax)
            {
                szMessage = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_LENGTH), SystemConfig.PwdConfig.nLengthMin, SystemConfig.PwdConfig.nLengthMax);
                MessageBoxEx.Show(szMessage);
                txtRInputPwd.Focus();
                return false;
            }

            if (SystemConfig.PwdConfig.szNotAllowOldPW == "Y" && txtRInputPwd.Text != m_szOriginRemotePwd)  //by cider
            {
                // 과거 비밀번호 체크
                string strPwd = txtRInputPwd.Text;
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1) // SEED암호화 적용
                {
                    //strPwd = CryptoService.CreateSaltedSHA256(d_remotepwd);

                    byte[] byteBuff = new byte[65];
                    common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, strPwd);
                    strPwd = Common.GetString(byteBuff);
                    strPwd = strPwd.Replace("\0", "");
                }

                szQuery = string.Format("where L_UID = {0} and C_NewRemotePW = '{1}' and C_Action <> 'I' ", Convert.ToInt32(txtID.Text), strPwd);

                retVal = SocketManager.UDBClient.dbRecordRead("tPasswdHistory", 1, szQuery,
                    "L_UID", UDBClient.DefColType.COL_LONG, nId, nId.Length, len);
                if (retVal != (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PREV_PWD));
                    txtRInputPwd.Focus();
                    return false;
                }
            }

            if (SystemConfig.PwdConfig.szNotAllowDupChar == "Y")
            {
                for (int i = 1; i < txtRInputPwd.Text.Length; i++)
                {
                    if (string.Compare(txtRInputPwd.Text, i, txtRInputPwd.Text, i + 1, 1) == 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DUP_CHAR));
                        txtRInputPwd.Focus();
                        return false;
                    }
                }
            }

            if (SystemConfig.PwdConfig.szNotAllowSameID == "Y")
            {
                if (txtID.Text == txtRInputPwd.Text)
                {
                    // ID와 동일한 비밀번호 사용 불가
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SAME_ID));
                    txtRInputPwd.Focus();
                    return false;
                }
            }

            if (SystemConfig.PwdConfig.szCreateOpt == "Y")
            {
                if (SystemConfig.PwdConfig.szOptUpper == "Y")
                {
                    if (txtRInputPwd.Text.IndexOfAny(("ABCDEFGHIJKLMNOPQRSTUVWXYZ").ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_UPPERCASE));
                        txtRInputPwd.Focus();
                        return false;
                    }
                }
                if (SystemConfig.PwdConfig.szOptLower == "Y")
                {
                    if (txtRInputPwd.Text.IndexOfAny(("abcdefghijklmnopqrstuvwxyz").ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_LOWERCASE));
                        txtRInputPwd.Focus();
                        return false;
                    }
                }
                if (SystemConfig.PwdConfig.szOptNumber == "Y")
                {
                    if (txtRInputPwd.Text.IndexOfAny(("0123456789").ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NUMERIC));
                        txtRInputPwd.Focus();
                        return false;
                    }
                }
                if (SystemConfig.PwdConfig.szOptSymbol == "Y")
                {
                    if (txtRInputPwd.Text.IndexOfAny(("~!@#$%^&*()_?").ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SYMBOL));
                        txtRInputPwd.Focus();
                        return false;
                    }
                }
            }


            return true;
        }

        /// <summary>
        /// 지문 등록 갯수 체크
        /// </summary>
        /// <returns></returns>
        private bool CheckFillFingerPrint()
        {
            // 인증 수단 지문 관련없음 ==> 통과
            if (!chkFP.Checked) return true;

            // 지문 등록 갯수 안채움 && 유사지문 허용 ==> 통과
            if (SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye == 0
                && SystemConfig.ServerConfig.FingerPrint.regSameFp == 1) return true;

            if (m_curFIR.TextFIR == null) // 지문 입력 없음 ==> 무조건 FALSE
            {
                // 지문 등록 갯수 안채 && 지문 입력 없음 ==> FALSE
                if (SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye == 1)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INSUFFICENT_FINGERPRINT));
                    return false;
                }
            }
            else // 지문 입력 있음 ==> 갯수 및 유사지문 체크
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

                // 지문 등록 갯수 채움 체크
                if (SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye == 1)
                {
                    if (exportData.FingerNum < SystemConfig.ServerConfig.FingerPrint.regFpNum)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INSUFFICENT_FINGERPRINT));
                        return false;
                    }
                }

                // 동일 손가락 등록유무 체크
                if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0)
                {
                    if (IsSameFingerInFIR(exportData, templateType)) return false;
                }

                //UCBioAPI_FreeExportData(&ExportData);
            }

            return true;
        }

        /// <summary>
        /// 사용자 필수 입력 항목 체크 (항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
        /// </summary>
        /// <returns></returns>
        private bool CheckNecessaryField()
        {
            for (int i = 0; i < SystemConfig.ServerConfig.NecessityField.nfCntEmploye; i++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Employee[i].Necessify) // 필수 입력항목이면
                {
                    if (!IsInputNecessityField(i))
                    {
                        string str = SystemConfig.ServerConfig.NecessityField.Employee[i].Title + ":" + MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NECESSITY_FIELD);
                        MessageBoxEx.Show(str);
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 인증 수단 선택 체크
        /// </summary>
        /// <returns></returns>
        private bool CheckSelectedAuthType()
        {
            int nCheckCount = 0;
            if (chkFP.Checked) nCheckCount++;
            if (chkPw.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            if (chkFace.Checked) nCheckCount++;
            if (chkIris.Checked) nCheckCount++;
            if (chkMobileKey.Checked) nCheckCount++;

            if (nCheckCount >= 3 && chkPw.Checked && cbbAuthCombination.SelectedIndex == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_OR_PASSWORD));
                return false;
            }
            else if (nCheckCount >= 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_SELECT_THREE));
                return false;
            }
            else if (nCheckCount == 0 && !chkFPCard.Checked)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_AUTH_METHOD));
                return false;
            }
            else if (nCheckCount == 1 && cbbAuthCombination.SelectedIndex == 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_OR_COMBINATION));
                return false;
            }
            else if (chkMobileKey.Checked == true && chkCard.Checked == true)
            {
                // 모바일 카드 "AND" 사용불가, "OR" 사용 가능하도록 추가 181102 otk
                int nSel = cbbAuthCombination.SelectedIndex;
                if(nSel == 1)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOT_USED_MKEY_CARD));
                    return false;
                }
            }
            else if (chkMobileKey.Checked == true && cbbAuthCombination.SelectedIndex == 1) //모바일카드와 And 조합은 사용 못함.
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_AND_COMBO));
                return false;
            }

            // 모바일키 인증수단만 있는 사용자는 단말기 관리자로 지정할 수 없음
            if (chkMobileKey.Checked)
            {
                if (cbbAuthority.SelectedIndex == 2)
                {
                    // Mobilekey user can not assign the an administrator.
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_ASSIGN_ADMIN));
                    return false;
                }
            }
            //else if (nCheckCount == 2 && chkPw.Checked && chkMobileKey.Checked) 
            //{
            //    if (cbbAuthority.SelectedIndex == 2)
            //    {
            //        // Mobilekey user can not assign to an administrator.
            //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_ASSIGN_ADMIN));
            //        return false;
            //    }
            //}

            return true;
        }

        private bool IsInputNecessityField(int index)
        {
            // 필수 입력 항목 입력 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // ID
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // Name
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID); // 사원번호
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);
            //	theApp.nfEmploye[cnt].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS);

            switch (index)
            {
                case 0: // ID
                    if (string.IsNullOrEmpty(txtID.Text)) return false;
                    break;
                case 1: // Name
                    if (string.IsNullOrEmpty(txtName.Text)) return false;
                    break;
                case 2: // Unique
                    if (string.IsNullOrEmpty(txtUnique.Text)) return false;
                    break;
                case 3: // 사업장
                    if (cbbBranch.SelectedIndex == 0 || cbbBranch.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 4: // 부서
                    if (cbbDept.SelectedIndex == 0 || cbbDept.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 5: // 직위
                    if (cbbPosition.SelectedIndex == 0 || cbbPosition.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 6: // 관리권한
                    if (cbbAuthority.SelectedIndex == 0 || cbbAuthority.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 7: // 출입그룹
                    if (cbbAccGroup.SelectedIndex == 0 || cbbAccGroup.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 8: // 근태 코드
                    if (cbbTna.SelectedIndex == 0 || cbbTna.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 9: // 식수 코드
                    if (cbbMeal.SelectedIndex == 0 || cbbMeal.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 10: // 시급 코드
                    if (cbbPay.SelectedIndex == 0 || cbbPay.Text.Remove(4) == Global.NONE_DEFINED) return false;
                    break;
                case 11: // 전화번호
                    if (string.IsNullOrEmpty(txtTel.Text)) return false;
                    break;
                case 12: // eMail
                    if (string.IsNullOrEmpty(txtEmail.Text)) return false;
                    break;
                case 13: // address
                    if (string.IsNullOrEmpty(txtAddress.Text)) return false;
                    break;
            }
            return true;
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
                    try
                    {
                        err = Global.ucBioAPI.VerifyMatch(sourFIR, destFIR, out bRET, null);
                    }
                    catch (Exception ex)
                    {
                        bRET = false;
                    }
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

        private bool CreateCardData()
        {
            // Card Layout Data
            byte[] d_cardsize = new byte[4]; byte[] l_cardsize = new byte[4];
            byte[] d_cardtype = new byte[4]; byte[] l_cardtype = new byte[4];
            byte[] d_readtype = new byte[4]; byte[] l_readtype = new byte[4];
            byte[] d_templatesize = new byte[4]; byte[] l_templatesize = new byte[4];
            byte[] d_templatecount = new byte[4]; byte[] l_templatecount = new byte[4];
            //long d_index;			long l_index;
            //long d_sector;			long l_sector;
            //long d_block;			long l_block;
            //long d_start;			long l_start;
            //long d_length;			long l_length;
            //long d_keytype;			long l_keytype;
            //BYTE d_keyvalue[20];	long l_keyvalue;

            // 지문 카드 정보 얻기
            // 기존 설정된 지문카드 레이아웃 정보 리스트 디스플레이
            byte retVal = SocketManager.UDBClient.dbRecordRead("iCardInfo", 5, "",
                    "L_CardSize", UDBClient.DefColType.COL_LONG, d_cardsize, 4, l_cardsize,
                    "L_CardType", UDBClient.DefColType.COL_LONG, d_cardtype, 4, l_cardtype,
                    "L_ReadType", UDBClient.DefColType.COL_LONG, d_readtype, 4, l_readtype,
                    "L_TemplateSize", UDBClient.DefColType.COL_LONG, d_templatesize, 4, l_templatesize,
                    "L_TemplateCount", UDBClient.DefColType.COL_LONG, d_templatecount, 4, l_templatecount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) // Error
            {
                MessageBoxEx.Show("[R:iFpCardLayout] Fail to Get CardInfo");
                return false;
            }
            int nCardSize = BitConverter.ToInt32(d_cardsize, 0);
            int nCardtype = BitConverter.ToInt32(d_cardtype, 0);
            int nReadtype = BitConverter.ToInt32(d_readtype, 0);
            int nTemplatesize = BitConverter.ToInt32(d_templatesize, 0);
            int nTemplatecount = BitConverter.ToInt32(d_templatecount, 0);

            if (nCardtype != 1)  // 지문카드 아님
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_FPCARDLAYOUT));
                return false;
            }

            FpCard_Header ud = new FpCard_Header();
            ud.UserID = UID;							// 사용자 ID
            ud.AuthType = 0x00;							// 인증 타입 : 일단 지문사용자로 한정
            ud.AccessGroup = Common.GetBytes(d_accessgroup);	// 출입권한에 대한 그룹
            //ud.Password =  d_password.ToCharArray();			// 비밀번호(미사용시 0x00)            
            Common.memcpy(ud.Password, 0, Common.GetBytes(d_password), 0, Common.GetLength(d_password));
            ud.TemplateSize = nTemplatesize;			// 지문 데이터 크기(256, 320, 400, 800)
            ud.TemplateCount = (byte)nTemplatecount;			// 저장된 지문 개수
            ud.OptDateLimit = (byte)d_optdatelimit;
            ud.StartDate = Common.ConvertDateLimit(Common.GetBytes(d_datelimit), 0);
            ud.EndDate = Common.ConvertDateLimit(Common.GetBytes(d_datelimit), 8);

            IssueFPCardFm dlg = new IssueFPCardFm();
            dlg.m_cardSize = BitConverter.ToInt32(d_cardsize, 0);
            dlg.m_cardType = BitConverter.ToInt32(d_cardtype, 0);
            dlg.pUD = ud;
            dlg.m_curFIR = m_curFIR;
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                txtCardNumber.Text = dlg.CardSerial;	// 발급된 카드번호 ==> Card List에 추가
                d_cardnum = txtCardNumber.Text;
                //l_cardnum = sprintf(d_cardnum, "%s", m_CardNum.GetBuffer(0));

                if (string.IsNullOrEmpty(txtCardNumber.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CARDNUMBER));
                    return false;
                }
                if (lsbCard.FindStringExact(txtCardNumber.Text, 0) >= 0)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CARDNUMBER));
                    return false;
                }
                //if (lsbCard.Items.Count >= Global.MAX_REG_CARD)
                //{
                //    MessageBoxEx.Show(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDF_OVER_MAXCARD).Replace("%d", "5")));
                //    return;
                //}
                lsbCard.Items.Add(txtCardNumber.Text);

            }
            return false;
        }



        private void btnBlackList_Click(object sender, EventArgs e)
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

                User user = SystemConfig.UserInfo.GetUser(UID);
                Employee employee = SystemConfig.EmployeeInfo.GetEmployee(UID);

                // 블랙리스트 플래그 처리, 권한 일반사용자로 변경, 등록일시를 현재로 수정
                int d_blacklist = 1;
                string d_authority = Global.NONE_DEFINED; int l_authority = Common.GetLength(d_authority);
                string d_regdate = DateTime.Now.ToString("yyyyMMddHHmmss"); int l_regdate = Common.GetLength(d_regdate);

                string strRetMsg = "";
                try
                {
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[SetTransact Off] Fail to Change Blacklist");
                        return;
                    }

                    string strQ;
                    strQ = string.Format("where L_ID = {0}", UID);

                    retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 2, strQ,
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, longSize,
                                "C_RegDate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, l_regdate);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[U:tUser] Fail to Change Blacklist";
                        bResult = false;
                        goto labelProcStop;
                    }

                    strQ = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQ,
                                "C_Authority", UDBClient.DefColType.COL_CHAR, employee.Authority = d_authority, l_authority);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[U:tEmploye] Fail to Change Blacklist";
                        bResult = false;
                        goto labelProcStop;
                    }

                    // 만일 관리자에서 블랙리스트 변경시 iTerminalAdmin table에서 해당 ID를 삭제한다.
                    strQ = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", strQ);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        strRetMsg = "[W:iTerminalAdmin] Fail to Change Blacklist.";
                        bResult = false;
                        goto labelProcStop;
                    }

                labelProcStop:
                    if (bResult) // All Process OK
                    {
                        retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                        retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBoxEx.Show("[SetTransact On] Fail to Change Blacklist");
                            return;
                        }

                        m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_INFOMATION, LOG.PROC_BLACKLIST, txtID.Text.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                        if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                            System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                        else
                            System.Threading.Thread.Sleep(100);

                        SystemConfig.UserInfo.Update(user);
                        SystemConfig.EmployeeInfo.Update(employee);

                        if (onUpdate != null)
                            onUpdate(JOB.PROC_BLACKLIST, int.Parse(txtID.Text));

                        m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_BLACKLIST, int.Parse(txtID.Text), new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                        m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, int.Parse(txtID.Text), d_accessgroup, Global.NONE_DEFINED);

                        Close();
                    }
                    else
                    {
                        retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                        retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBoxEx.Show("[SetTransact On] Fail to Change Blacklist");
                            return;
                        }

                        MessageBoxEx.Show(strRetMsg);
                    }
                }
                catch (Exception ex)
                {
                    retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show("[SetTransact On] Fail to Change Blacklist");
                        return;
                    }

                    log.Error("[R:tUser] Fail to Change Blacklist", ex, new StackTrace());
                }
                return;
            }
            else // Access Error
            {
                log.Error("[R:tUser] Fail to Change Blacklist");
                return;
            }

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
                if (Regist() == true)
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
            m_bInitRemotePwd = false;
        }

        private bool Regist()
        {
            string szPwdUpdateDate; int l_szPwdUpdateDate = 0;
            string szAction;

            szPwdUpdateDate = DateTime.Now.ToString("yyyyMMddHHmmss");
            l_szPwdUpdateDate = Common.GetLength(szPwdUpdateDate);

            if (!CheckNecessaryField()) return false;
            if (!CheckValidInput(JOB.PROC_INSERT)) return false;
            if (!CheckAdminPassword()) return false;
            if (!CheckDuplicateCardNumber()) return false;
            if (!CheckRemotePassword()) return false;
            // 추가시는 무조건 지문 등록 갯수 체크함
            if (!CheckFillFingerPrint()) return false;
            if (!CheckSelectedAuthType()) return false;

            int i = 0;
            int iCount = 0;

            byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];

            string str = string.Format("where L_Id = {0}", Convert.ToInt32(txtID.Text));
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, str,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, Common.GetLength(name), l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // None Record
            {
                int uid = Convert.ToInt32(txtID.Text);
                //===========================================
                // 사용자 권한 상관없이 사용자 삭제되는 현상
                // 권한설정 확인 하도록 수정
                // 181010 otk
                //===========================================
                if (SystemConfig.LogonInfo.auth.Emp_del == true)
                {
                    if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_USER), MultiLanguage.GetText(MultiLanUnique.TDS_MSG_IDDUPLICATE), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DBFunction dbFunction = new DBFunction();
                        bool isSuccess = dbFunction.DBDeleteEmploye(uid);
                        if (isSuccess)
                        {
                            SystemConfig.UserInfo.Remove(uid);
                            SystemConfig.EmployeeInfo.Remove(uid);
                        }
                    }
                    else
                        RequestBlankID();
                }
                else
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    RequestBlankID();
                }
                //===========================================

                return false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // None Record
            {
                if (!string.IsNullOrEmpty(txtUnique.Text))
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

                GetDataFromView();

                User user = new User();
                user.ID = UID;
                user.Name = txtName.Text;
                user.Unique = txtUnique.Text;
                user.RemotePW = txtRInputPwd.Text;
                user.Password = txtTInputPwd.Text;

                user.UserVoip = new UserVoipInfo();
                Employee employee = new Employee();
                //UserCards usrCards = new UserCards();

                //모바일키 전화번호 중복체크
                if (chkMobileKey.Checked == true /* && d_imkeyissue == 1*/)
                {
                    //if (Common.GetLength(d_countrycode) <= 0)
                    //{
                    //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_COUNTRY_CODE));
                    //    return false;
                    //}
                    //if (Common.GetLength(d_mobilephone) <= 0)
                    //{
                    //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PHONE_NUMBER));
                    //    return false;
                    //}

                    if (Common.GetLength(d_mobilephone) > 0)
                    {
                        byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
                        string strQ = "";
                        strQ += string.Format("On (a.L_ID  = b.L_UID) where a.L_ID <> {0} and b.C_MobilePhone = '{1}'", UID, d_mobilephone);
                        retVal = SocketManager.UDBClient.dbRecordRead("tUser a left outer join iUserMobileKey b", 1, strQ,
                            "COUNT(1)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
                        if (BitConverter.ToInt32(d_count, 0) > 0)
                        {
                            MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_PHONE_NUMBER));

                            txtMobile_PhoneNumber.Focus();
                            return false;
                        }
                    }
                }

                bool bResult = true;

                // 기존에 처리하지 못한 커맨드 삭제
                m_dbFunc.DeleteAutoDownCommand(JOB.CLASS_EMPLOYE, UID);

                if (chkFPCard.Checked) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
                {
                    if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD0), "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        CreateCardData();
                    }
                }

                // 사용자 정보 등록

                try
                {
                    string strRetMsg = "";
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

                    retVal = SocketManager.UDBClient.dbRecordWrite("tUser", 38,
                                "L_ID", UDBClient.DefColType.COL_LONG, UID, longSize,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                                "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                                "L_Type", UDBClient.DefColType.COL_LONG, user.Type = d_type, longSize,
                                "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, Common.GetLength(d_regdate),
                                "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit = d_optdatelimit, longSize,
                                "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit = d_datelimit, Common.GetLength(d_datelimit),
                                "L_AccessType", UDBClient.DefColType.COL_LONG, user.AccessType = d_accesstype, longSize,
                                "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, Common.GetLength(d_password),
                                "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify = d_identify, longSize,
                                "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel = d_verifylevel, longSize,
                                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup = d_accessgroup, Common.GetLength(d_accessgroup),
                                "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus = d_passbackstatus, Common.GetLength(d_passbackstatus),
                                "L_IsNotice", UDBClient.DefColType.COL_LONG, user.IsNotice = d_isnotice, longSize,
                                "C_UserMessage", UDBClient.DefColType.COL_VCHAR, user.UserMessage = d_usermsg, Common.GetLength(d_usermsg),
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, longSize,
                                "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, Common.GetLength(d_remotepwd),
                                "L_LogonLocked", UDBClient.DefColType.COL_LONG, user.LogonLocked = d_logonlocked, longSize,
                                "C_UdatePassword", UDBClient.DefColType.COL_CHAR, user.UdatePassword = szPwdUpdateDate, Common.GetLength(szPwdUpdateDate),
                                "C_Notice", UDBClient.DefColType.COL_VCHAR, user.Notice = d_notice, Common.GetLength(d_notice),
                                "L_ExceptPassback", UDBClient.DefColType.COL_LONG, user.ExceptPassback = d_exceptpassback, longSize,
                                "L_Partition", UDBClient.DefColType.COL_LONG, user.Partition = d_Partition, longSize,
                                "L_VOIPUsed", UDBClient.DefColType.COL_LONG, user.UserVoip.Voipused = d_voipused, longSize,
                                "L_DoorOpen", UDBClient.DefColType.COL_LONG, user.UserVoip.Dooropen = d_dooropen, longSize,
                                "L_AutoAnswer", UDBClient.DefColType.COL_LONG, user.UserVoip.Autoanswer = d_autoanswer, longSize,
                                "L_EnableMeta1", UDBClient.DefColType.COL_LONG, user.UserVoip.EnableMeta1 = d_enablemeta1, longSize,
                                "L_RingCount1", UDBClient.DefColType.COL_LONG, user.UserVoip.Ringcount1 = d_ringcount1, longSize,
                                "C_LoginID1", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Loginid1 = d_loginid1, Common.GetLength(d_loginid1),
                                "C_SipAddr1", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Sipaddr1 = d_sipaddr1, Common.GetLength(d_sipaddr1),
                                "L_EnableMeta2", UDBClient.DefColType.COL_LONG, user.UserVoip.EnableMeta2 = d_enablemeta2, longSize,
                                "L_RingCount2", UDBClient.DefColType.COL_LONG, user.UserVoip.Ringcount2 = d_ringcount2, longSize,
                                "C_LoginID2", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Loginid2 = d_loginid2, Common.GetLength(d_loginid2),
                                "C_SipAddr2", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Sipaddr2 = d_sipaddr2, Common.GetLength(d_sipaddr2),
                                "L_FaceIdentify", UDBClient.DefColType.COL_LONG, user.FaceIdentify = d_Face1toN, longSize,
                                "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, user.DuressFinger = d_duressfinger, d_duressfinger.Length,
                                "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue = d_AuthValue, longSize,
                                "L_RegServer", UDBClient.DefColType.COL_LONG, user.RegServer = 1, longSize,
                                "L_IrisIdentify", UDBClient.DefColType.COL_LONG, user.IrisIdentify = d_Iris1toN, longSize
                                );
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[W:tUser] Fail to Regist Employe";
                        bResult = false;
                        goto labelProcStop;
                    }

                    szAction = "N";
                    retVal = SocketManager.UDBClient.dbRecordWrite("tPasswdHistory", 5,
                                "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
                                "C_NewRemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, Common.GetLength(d_remotepwd),
                                "C_Action", UDBClient.DefColType.COL_CHAR, szAction, Common.GetLength(szAction),
                                "L_AdminID", UDBClient.DefColType.COL_LONG, SystemConfig.LogonInfo.uid, longSize,
                                "C_UDateTime", UDBClient.DefColType.COL_CHAR, szPwdUpdateDate, Common.GetLength(szPwdUpdateDate));
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[W:tPasswdHistory] Fail to Regist Password History";
                        bResult = false;
                        goto labelProcStop;
                    }

                    // 사원정보 등록
                    retVal = SocketManager.UDBClient.dbRecordWrite("tEmploye", 12,
                                "L_UID", UDBClient.DefColType.COL_LONG, employee.ID = UID, longSize,
                                "C_Office", UDBClient.DefColType.COL_VCHAR, employee.Office = d_office, Common.GetLength(d_office),
                                "C_Post", UDBClient.DefColType.COL_VCHAR, employee.Post = d_post, Common.GetLength(d_post),
                                "C_Staff", UDBClient.DefColType.COL_VCHAR, employee.Staff = d_staff, Common.GetLength(d_staff),
                                "C_Authority", UDBClient.DefColType.COL_CHAR, employee.Authority = d_authority, Common.GetLength(d_authority),
                                "C_Work", UDBClient.DefColType.COL_CHAR, employee.Work = d_work, Common.GetLength(d_work),
                                "C_Meal", UDBClient.DefColType.COL_CHAR, employee.Meal = d_meal, Common.GetLength(d_meal),
                                "C_Money", UDBClient.DefColType.COL_CHAR, employee.Money = d_money, Common.GetLength(d_money),
                                "C_Phone", UDBClient.DefColType.COL_VCHAR, employee.Phone = d_phone, Common.GetLength(d_phone),
                                "C_Email", UDBClient.DefColType.COL_VCHAR, employee.Email = d_email, Common.GetLength(d_email),
                                "C_Address", UDBClient.DefColType.COL_VCHAR, employee.Address = d_address, Common.GetLength(d_address),
                                "C_Remark", UDBClient.DefColType.COL_VCHAR, employee.Remark = d_remark, Common.GetLength(d_remark)
                                );
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[W:tEmploye] Fail to Regist Employe";
                        bResult = false;
                        goto labelProcStop;
                    }

                    // 카드 정보 등록(리스트에서 직접 처리함.)
                    iCount = lsbCard.Items.Count;
                    for (i = 0; i < iCount; i++)
                    {
                        d_cardnum = lsbCard.Items[i].ToString();

                        UserCard usrCard = new UserCard();
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserCard", 2,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, usrCard.CardNum = d_cardnum, Common.GetLength(d_cardnum),
                            "L_UID", UDBClient.DefColType.COL_LONG, usrCard.ID = UID, longSize);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserCard] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                        //usrCards.Add(usrCard);
                    }

                    // 지문 정보 등록
                    if (m_curFIR.TextFIR != null)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
                                    "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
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
                    if (picUserPicture.Image != null)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                    "L_UID", UDBClient.DefColType.COL_LONG, /*usrPicture.ID =*/ UID, longSize,
                                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, /*usrPicture.Picture =*/ (byte[])d_picture.Clone(), l_picture);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserPicture] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }

                    // 얼굴 정보 등록
                    if (l_faceA > 0)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserFace", 2,
                                    "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
                                    "B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, l_faceA);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserFace] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                    // 홍채 정보 등록
                    if (l_iris > 0)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserIris", 2,
                                    "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
                                    "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, l_iris);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:iUserIris] Fail to Regist Employe";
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
                        strQ = string.Format("where L_UID = {0}", UID);
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);

                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                            "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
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

                    // 권한 제한 정보 등록(삭제후 재등록)
                    if (SystemConfig.ServerConfig.Gerneral.adminRestrict == 1)
                    {
                        string strQ = string.Format("delete from iAdminRestrict where l_uid = {0}", UID);
                        retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[D:iAdminRestrict] Fail to Regist Employe.!!!";
                            bResult = false;
                            goto labelProcStop;
                        }

                        //byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];                    
                        foreach (CodeName cn in lstUseAG)
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iAdminRestrict", 2,
                                        "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
                                        "C_AccessGroup", UDBClient.DefColType.COL_VCHAR, cn.Code, Common.GetLength(cn.Code));
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iAdminRestrict] Fail to Regist Employe.!!!";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }

                labelProcStop:
                    if (bResult) // All Process OK
                    {
                        SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                        SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                        // 사용자 추가 건 Histroy에 추가 - 181122 otk
                        int nflag = 0;      // 0: 추가, 1: 변경
                        SaveHistoyUser(SystemConfig.LogonInfo.sName, nflag);
                        
                        m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_INFOMATION, LOG.PROC_INSERT, txtID.Text.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                        if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                            System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                        else
                            System.Threading.Thread.Sleep(100);

                        // 메모리에 넣기
                        SystemConfig.UserInfo.Add(user);
                        SystemConfig.UserInfo.Sort();
                        SystemConfig.EmployeeInfo.Add(employee);

                        if (onUpdate != null)
                            onUpdate(JOB.PROC_INSERT, int.Parse(txtID.Text));
                                                
                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                        up1.finger = m_ChangedFinger;
                        up1.rfid = m_ChangedRFID;
                        m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, UID, up1, new CHANGED_USERDATA_PROPERTY_2());

                        m_ChangedFinger = false;
                        m_ChangedRFID = false;
                        m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, UID, d_accessgroup, d_office);

                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST));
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

                    StackTrace st = new StackTrace();
                    log.Error("[R:tUser] Fail to Regist Employe", ex, st);
                    MessageBox.Show("[R:tUser] Fail to Regist Employe");
                }

                return bResult;
            }
            else // Error
            {
                log.Error("[R:tUser] Fail to Regist Employe");
                MessageBoxEx.Show("[R:tUser] Fail to Regist Employe");
                return false;
            }
        }

        // 사용자 추가 건 Histroy에 추가 - 181122 otk
        private void SaveHistoyUser(string strLoginnm, int flag)
        {
            if(flag == 0)       // 등록
            {
                string strusrstat = "";
                strusrstat = string.Format("등록");

                byte retVal = SocketManager.UDBClient.dbRecordWrite("tHistoryUser", 15,
                    "l_id", UDBClient.DefColType.COL_LONG, UID, longSize,
                    "c_name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                    "c_unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                    "c_regdate", UDBClient.DefColType.COL_CHAR, d_regdate, Common.GetLength(d_regdate),
                    "c_accessgroup", UDBClient.DefColType.COL_VCHAR, d_accessgroup, Common.GetLength(d_accessgroup),
                    "L_Authvalue", UDBClient.DefColType.COL_LONG, l_AuthValue, longSize,
                    "c_office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                    "c_post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                    "c_staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff),
                    "c_authority", UDBClient.DefColType.COL_VCHAR, d_authority, Common.GetLength(d_authority),
                    "c_work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work),
                    "c_meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal),
                    "hisdate", UDBClient.DefColType.COL_CHAR, d_regdate, Common.GetLength(d_regdate),
                    "Loginusrnm", UDBClient.DefColType.COL_VCHAR, strLoginnm, Common.GetLength(strLoginnm),
                    "c_usrstat", UDBClient.DefColType.COL_VCHAR, strusrstat, Common.GetLength(strusrstat));
                if(retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strInsertinfo = "";
                    strInsertinfo = string.Format("History Insert User Save fail !!");
                    log.Info(strInsertinfo);
                }
            }
            else if(flag == 1)      // 변경
            {
                // 현재 변경한 날짜
                DateTime sCurDT;
                string strDT = "";
                sCurDT = DateTime.Now;
                strDT = string.Format("{0:D4}{1:D2}{2:D2}{3:D2}{4:D2}{5:D2}", sCurDT.Year, sCurDT.Month, sCurDT.Day, sCurDT.Hour, sCurDT.Minute, sCurDT.Second);

                // 사용자 상태값
                string strusrstat = "", strq = "";
                strusrstat = string.Format("변경");

                byte retVal = SocketManager.UDBClient.dbRecordWrite("tHistoryUser", 15,
                    "l_id", UDBClient.DefColType.COL_LONG, UID, longSize,
                    "c_name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                    "c_unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                    "c_regdate", UDBClient.DefColType.COL_CHAR, d_regdate, Common.GetLength(d_regdate),
                    "c_accessgroup", UDBClient.DefColType.COL_VCHAR, d_accessgroup, Common.GetLength(d_accessgroup),
                    "L_Authvalue", UDBClient.DefColType.COL_LONG, l_AuthValue, longSize,
                    "c_office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                    "c_post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                    "c_staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff),
                    "c_authority", UDBClient.DefColType.COL_VCHAR, d_authority, Common.GetLength(d_authority),
                    "c_work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work),
                    "c_meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal),
                    "hisdate", UDBClient.DefColType.COL_CHAR, strDT, Common.GetLength(strDT),
                    "Loginusrnm", UDBClient.DefColType.COL_VCHAR, strLoginnm, Common.GetLength(strLoginnm),
                    "c_usrstat", UDBClient.DefColType.COL_VCHAR, strusrstat, Common.GetLength(strusrstat));
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strInsertinfo = "";
                    strInsertinfo = string.Format("History Modify User Save fail !!");
                    log.Info(strInsertinfo);
                }
            }
        }

        private bool Modify()
        {
            if (string.IsNullOrEmpty(cbbAuthority.Text)) // 상위 관리자라서 관리권한이 뜨지 않음
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return false;
            }

            string szPwdUpdateDate;
            string szMustChangePassword;
            string szAction;
            int nWrongCount = 0, nLogonLocked = 1;

            if (!CheckNecessaryField()) return false;
            if (!CheckValidInput(JOB.PROC_MODIFY)) return false;
            if (!CheckAdminPassword()) return false;
            //	if(!CheckAccessMeasure()) return false;
            if (!CheckDuplicateCardNumber()) return false;
            if (!CheckRemotePassword()) return false;
            // 수정시는 지문 변경 있을때만 지문갯수 체크함 ==> 다른정보 변경은 통과
            if (m_ChangedFinger)
            {
                if (!CheckFillFingerPrint()) return false;
            }
            if (!CheckSelectedAuthType()) return false;

            szPwdUpdateDate = DateTime.Now.ToString("yyyyMMddHHmmss");

            int i = 0;
            int iCount = 0;

            byte[] id = new byte[4]; byte[] l_id = new byte[4];
            byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];

            string strQuery = string.Format("where L_Id = {0}", Convert.ToInt32(txtID.Text));
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, strQuery,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // None Record
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                return false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // Exist Record
            {
                if (txtUnique.Text.Length > 0)
                {
                    strQuery = string.Format("where L_ID <> {0} and C_Unique = '{1}'", Convert.ToInt32(txtID.Text), txtUnique.Text);

                    retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, strQuery,
                               "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_UNIQUEIDDUPLICATE));
                        return false;
                    }
                }

                GetDataFromView();
                bool bResult = true;

                //var watch = System.Diagnostics.Stopwatch.StartNew();

                User user = SystemConfig.UserInfo.GetUser(UID);
                user.ID = UID;
                user.Name = txtName.Text;
                user.Unique = txtUnique.Text;
                user.Password = txtTInputPwd.Text; // 단말기 비밀번호
                user.RemotePW = txtRInputPwd.Text; // 원격 비밀번호

                Employee employee = SystemConfig.EmployeeInfo.GetEmployee(UID);
                //UserCards usrCards = new UserCards();

                //모바일키 전화번호 중복체크
                if (chkMobileKey.Checked == true /* && d_imkeyissue == 1*/)
                {
                    //if (Common.GetLength(d_countrycode) <= 0)
                    //{
                    //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_COUNTRY_CODE));
                    //    return false;
                    //}
                    //if (Common.GetLength(d_mobilephone) <= 0)
                    //{
                    //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PHONE_NUMBER));
                    //    return false;
                    //}

                    if (Common.GetLength(d_mobilephone) > 0)
                    {
                        byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
                        string strQ = "";
                        strQ += string.Format("On (a.L_ID  = b.L_UID) where a.L_ID <> {0} and b.C_MobilePhone = '{1}'", UID, d_mobilephone);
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

                // 기존에 처리하지 못한 커맨드 삭제
                m_dbFunc.DeleteAutoDownCommand(JOB.CLASS_EMPLOYE, UID);


                if (chkFPCard.Checked) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
                {
                    if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD0), "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        CreateCardData();
                    }
                }

                try
                {
                    string strRetMsg = ""; // DB 결과 메세지
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show("[SetTransact] Fail to Modify Employe");
                        return false;
                    }

                    strQuery = string.Format("where L_Id = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 36, strQuery,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                                "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                                "L_Type", UDBClient.DefColType.COL_LONG, user.Type = d_type, longSize,
                                "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, Common.GetLength(d_regdate),
                                "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit = d_optdatelimit, longSize,
                                "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit = d_datelimit, Common.GetLength(d_datelimit),
                                "L_AccessType", UDBClient.DefColType.COL_LONG, user.AccessType = d_accesstype, longSize,
                                "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, Common.GetLength(d_password),
                                "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify = d_identify, longSize,
                                "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel = d_verifylevel, longSize,
                                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup = d_accessgroup, Common.GetLength(d_accessgroup),
                                "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus = d_passbackstatus, Common.GetLength(d_passbackstatus),
                                "L_IsNotice", UDBClient.DefColType.COL_LONG, user.IsNotice = d_isnotice, longSize,
                                "C_UserMessage", UDBClient.DefColType.COL_VCHAR, user.UserMessage = d_usermsg, Common.GetLength(d_usermsg),
                                "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, longSize,
                                "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, Common.GetLength(d_remotepwd),
                                "L_LogonLocked", UDBClient.DefColType.COL_LONG, user.LogonLocked = d_logonlocked, longSize,
                                "C_Notice", UDBClient.DefColType.COL_VCHAR, user.Notice = d_notice, Common.GetLength(d_notice),
                                "L_ExceptPassback", UDBClient.DefColType.COL_LONG, user.ExceptPassback = d_exceptpassback, longSize,
                                "L_Partition", UDBClient.DefColType.COL_LONG, user.Partition = d_Partition, longSize,
                                "L_VOIPUsed", UDBClient.DefColType.COL_LONG, user.UserVoip.Voipused = d_voipused, longSize,
                                "L_DoorOpen", UDBClient.DefColType.COL_LONG, user.UserVoip.Dooropen = d_dooropen, longSize,
                                "L_AutoAnswer", UDBClient.DefColType.COL_LONG, user.UserVoip.Autoanswer = d_autoanswer, longSize,
                                "L_EnableMeta1", UDBClient.DefColType.COL_LONG, user.UserVoip.EnableMeta1 = d_enablemeta1, longSize,
                                "L_RingCount1", UDBClient.DefColType.COL_LONG, user.UserVoip.Ringcount1 = d_ringcount1, longSize,
                                "C_LoginID1", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Loginid1 = d_loginid1, Common.GetLength(d_loginid1),
                                "C_SipAddr1", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Sipaddr1 = d_sipaddr1, Common.GetLength(d_sipaddr1),
                                "L_EnableMeta2", UDBClient.DefColType.COL_LONG, user.UserVoip.EnableMeta2 = d_enablemeta2, longSize,
                                "L_RingCount2", UDBClient.DefColType.COL_LONG, user.UserVoip.Ringcount2 = d_ringcount2, longSize,
                                "C_LoginID2", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Loginid2 = d_loginid2, Common.GetLength(d_loginid2),
                                "C_SipAddr2", UDBClient.DefColType.COL_VCHAR, user.UserVoip.Sipaddr2 = d_sipaddr2, Common.GetLength(d_sipaddr2),
                                "L_FaceIdentify", UDBClient.DefColType.COL_LONG, user.FaceIdentify = d_Face1toN, longSize,
                                "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, user.DuressFinger = d_duressfinger, d_duressfinger.Length,
                                "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue = d_AuthValue, longSize,
                                "L_RegServer", UDBClient.DefColType.COL_LONG, user.RegServer = 1, longSize,
                                "L_IrisIdentify", UDBClient.DefColType.COL_LONG, user.IrisIdentify = d_Iris1toN, longSize
                                );

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[U:tUser] Fail to Modify Employe";
                        bResult = false;
                        goto labelProcStop;
                    }

                    if (m_szOriginRemotePwd == d_remotepwd || m_bInitRemotePwd)
                    {
                        if (m_bInitRemotePwd)
                        {
                            szAction = "I";
                            szMustChangePassword = "Y";
                        }
                        else
                        {
                            szAction = "U";
                            szMustChangePassword = "N";
                        }
                        retVal = SocketManager.UDBClient.dbRecordWrite("tPasswdHistory", 6,
                                    "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
                                    "C_OldRemotePW", UDBClient.DefColType.COL_VCHAR, m_szOriginRemotePwd, Common.GetLength(m_szOriginRemotePwd),
                                    "C_NewRemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, Common.GetLength(d_remotepwd),
                                    "C_Action", UDBClient.DefColType.COL_CHAR, szAction, Common.GetLength(szAction),
                                    "L_AdminID", UDBClient.DefColType.COL_LONG, SystemConfig.LogonInfo.uid, longSize,
                                    "C_UDateTime", UDBClient.DefColType.COL_CHAR, szPwdUpdateDate, Common.GetLength(szPwdUpdateDate));

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[W:tPasswdHistory] Fail to Regist Password History";
                            bResult = false;
                            goto labelProcStop;
                        }

                        strQuery = string.Format("where L_Id = {0}", UID);
                        if (m_bInitRemotePwd)
                        {
                            nLogonLocked = 0;
                            SocketManager.UDBClient.dbRecordUpdate("tUser", 4, strQuery,
                                        "C_UdatePassword", UDBClient.DefColType.COL_CHAR, user.UdatePassword = szPwdUpdateDate, Common.GetLength(szPwdUpdateDate),
                                        "C_MustChgPwd", UDBClient.DefColType.COL_CHAR, user.MustChgPwd = szMustChangePassword, Common.GetLength(szMustChangePassword),
                                        "L_WrongCount", UDBClient.DefColType.COL_LONG, user.WrongCount = nWrongCount, longSize,
                                        "L_LogonLocked", UDBClient.DefColType.COL_LONG, user.LogonLocked = nLogonLocked, longSize);
                        }

                        else
                        {
                            SocketManager.UDBClient.dbRecordUpdate("tUser", 2, strQuery,
                                        "C_UdatePassword", UDBClient.DefColType.COL_CHAR, user.UdatePassword = szPwdUpdateDate, Common.GetLength(szPwdUpdateDate),
                                        "C_MustChgPwd", UDBClient.DefColType.COL_CHAR, user.MustChgPwd = szMustChangePassword, Common.GetLength(szMustChangePassword));
                        }
                    }

                    strQuery = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 11, strQuery,
                                "C_Office", UDBClient.DefColType.COL_VCHAR, employee.Office = d_office, Common.GetLength(d_office),
                                "C_Post", UDBClient.DefColType.COL_VCHAR, employee.Post = d_post, Common.GetLength(d_post),
                                "C_Staff", UDBClient.DefColType.COL_VCHAR, employee.Staff = d_staff, Common.GetLength(d_staff),
                                "C_Authority", UDBClient.DefColType.COL_CHAR, employee.Authority = d_authority, Common.GetLength(d_authority),
                                "C_Work", UDBClient.DefColType.COL_CHAR, employee.Work = d_work, Common.GetLength(d_work),
                                "C_Meal", UDBClient.DefColType.COL_CHAR, employee.Meal = d_meal, Common.GetLength(d_meal),
                                "C_Money", UDBClient.DefColType.COL_CHAR, employee.Money = d_money, Common.GetLength(d_money),
                                "C_Phone", UDBClient.DefColType.COL_VCHAR, employee.Phone = d_phone, Common.GetLength(d_phone),
                                "C_Email", UDBClient.DefColType.COL_VCHAR, employee.Email = d_email, Common.GetLength(d_email),
                                "C_Address", UDBClient.DefColType.COL_VCHAR, employee.Address = d_address, Common.GetLength(d_address),
                                "C_Remark", UDBClient.DefColType.COL_VCHAR, employee.Remark = d_remark, Common.GetLength(d_remark)
                                );
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[U:tEmploye] Fail to Modify Employe";
                        bResult = false;
                        goto labelProcStop;
                    }

                    // 카드 정보 수정(리스트에서 직접 처리함.) ==> 삭제 후 재입력
                    strQuery = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordDelete("iUserCard", strQuery);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strRetMsg = "[D:iUserCard] Fail to Modify Employe";
                        bResult = false;
                        goto labelProcStop;
                    }
                    iCount = lsbCard.Items.Count;
                    for (i = 0; i < iCount; i++)
                    {
                        d_cardnum = lsbCard.Items[i].ToString();
                        UserCard usrCard = new UserCard();
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserCard", 2,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, usrCard.CardNum = d_cardnum, Common.GetLength(d_cardnum),
                            "L_UID", UDBClient.DefColType.COL_LONG, usrCard.ID = UID, longSize);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[FP:iUserCard] Fail to Modify Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                        //usrCards.Add(usrCard);
                    }

                    // 지문 정보 수정               
                    strQuery = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFinger", 1, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, id, longSize, l_id);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (!string.IsNullOrEmpty(d_textfir)) // 지문이 이미 등록되어 있는경우 Update
                        {
                            retVal = SocketManager.UDBClient.dbRecordUpdate("iUserFinger", 2, strQuery,
                                        "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                                        "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, Common.GetLength(d_textfir));

                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[U:iUserFinger] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                        else // 등록된 지문 삭제
                        {
                            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", strQuery);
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
                                        "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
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

                    // 사진 정보 수정
                    strQuery = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserPicture", 1, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, id, longSize, l_id);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (d_picture != null && l_picture > Marshal.SizeOf(new Picture_header()))
                        {
                            retVal = SocketManager.UDBClient.dbRecordUpdate("iUserPicture", 1, strQuery,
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
                            retVal = SocketManager.UDBClient.dbRecordDelete("iUserPicture", strQuery);
                        }

                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        if (d_picture != null && l_picture > Marshal.SizeOf(new Picture_header()))
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                        "L_UID", UDBClient.DefColType.COL_LONG, /*usrPicture.ID =*/ UID, longSize,
                                        "B_Picture", UDBClient.DefColType.COL_LVBINARY, /*usrPicture.Picture =*/ d_picture, l_picture);
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iUserPicture] Fail to Regist Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }

                    // 얼굴 정보 수정
                    byte[] d_uid = new byte[4];
                    byte[] l_uid = new byte[4];
                    strQuery = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize, l_uid);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (l_faceA > 0) // 얼굴이 이미 등록되어 있는경우 Update
                        {
                            retVal = SocketManager.UDBClient.dbRecordUpdate("iUserFace", 2, strQuery,
                                    "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
                                    "B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, l_faceA);

                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[U:iUserFace] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                        else // 등록된 얼굴 삭제
                        {
                            retVal = SocketManager.UDBClient.dbRecordDelete("iUserFace", strQuery);
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[D:iUserFace] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        // 얼굴이 등록되어 있지 않은 경우 Insert
                        if (l_faceA > 0)
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iUserFace", 2,
                                        "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
                                        "B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, l_faceA);

                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iUserFace] Fail to Regist Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }

                    // 홍채 정보 수정
                    //byte[] d_uid = new byte[4];
                    //byte[] l_uid = new byte[4];
                    strQuery = string.Format("where L_UID = {0}", UID);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserIris", 1, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize, l_uid);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (l_iris > 0) // 홍채가 이미 등록되어 있는경우 Update
                        {
                            retVal = SocketManager.UDBClient.dbRecordUpdate("iUserIris", 2, strQuery,
                                    "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
                                    "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, l_iris);

                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[U:iUserIris] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                        else // 등록된 얼굴 삭제
                        {
                            retVal = SocketManager.UDBClient.dbRecordDelete("iUserIris", strQuery);
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[D:iUserIris] Fail to Modify Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        // 홍채가 등록되어 있지 않은 경우 Insert
                        if (l_iris > 0)
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iUserIris", 2,
                                        "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
                                        "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, l_iris);

                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iUserIris] Fail to Regist Employe";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }

                    //모바일키 정보 등록
                    //if (chkMobileKey.Checked == true && d_mobilephone.Length > 0 && d_keyno.Length <= 0)
                    if (chkMobileKey.Checked == true && d_mobilephone.Length > 0 && Common.GetString(d_uuid).Length <= 0)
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
                        strQ = string.Format("where L_UID = {0}", UID);
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);

                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                            "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
                            "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, Common.GetLength(d_mobilephone),
                            "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, Common.GetLength(d_countrycode),
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_mobile_keytype, longSize,
                            "C_ImkeyPeriod", UDBClient.DefColType.COL_CHAR, d_mobile_period, Common.GetLength(d_mobile_period),
                            "L_NowIssue", UDBClient.DefColType.COL_LONG, d_imkeyissue, longSize
                            );
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            strRetMsg = "[W:iUserMobileKey] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }

                    // 만일 관리자에서 일반사용자로 변경시 iTerminalAdmin table에서 해당 ID를 삭제한다.

                    if (d_authority == Global.NONE_DEFINED)
                    {
                        strQuery = string.Format("where L_UID = {0}", UID);
                        retVal = SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", strQuery);

                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            strRetMsg = "[W:iTerminalAdmin] Fail to Regist Employe";
                            bResult = false;
                            goto labelProcStop;
                        }
                    }

                    // 권한 제한 정보 등록(삭제후 재등록)
                    if (SystemConfig.ServerConfig.Gerneral.adminRestrict == 1)
                    {
                        string strQ = string.Format("delete from iAdminRestrict where l_uid = {0}", UID);
                        retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            strRetMsg = "[D:iAdminRestrict] Fail to Regist Employe.!!!";
                            bResult = false;
                            goto labelProcStop;
                        }

                        foreach (CodeName cn in lstUseAG)
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iAdminRestrict", 2,
                                        "L_UID", UDBClient.DefColType.COL_LONG, UID, 4,
                                        "C_AccessGroup", UDBClient.DefColType.COL_VCHAR, cn.Code, Common.GetLength(cn.Code));
                            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strRetMsg = "[W:iAdminRestrict] Fail to Regist Employe.!!!";
                                bResult = false;
                                goto labelProcStop;
                            }
                        }
                    }

                //watch.Stop();
                //var elapsedMs = watch.ElapsedMilliseconds;

            labelProcStop:
                    if (bResult) // All Process OK
                    {
                        retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                        retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBoxEx.Show("[SetTransact On] Fail to Modify Employe");
                            return false;
                        }

                        // 사용자 변경 시 히스토리에 저장 - 181122 otk
                        int nflag = 1;
                        SaveHistoyUser(SystemConfig.LogonInfo.sName, nflag);

                        m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_INFOMATION, LOG.PROC_MODIFY, UID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                        if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                        else
                            System.Threading.Thread.Sleep(100);

                        SystemConfig.UserInfo.Update(user);
                        SystemConfig.EmployeeInfo.Update(employee);

                        if (onUpdate != null)
                            onUpdate(JOB.PROC_MODIFY, UID);

                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                        up1.finger = m_ChangedFinger;
                        up1.rfid = m_ChangedRFID;
                        m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, UID, up1, new CHANGED_USERDATA_PROPERTY_2());
                        m_ChangedFinger = false;
                        m_ChangedRFID = false;

                        m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, UID, d_accessgroup, d_office);

                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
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

                    log.Error("[R:tUser] Fail to Modify Employe", ex, new StackTrace());
                    MessageBoxEx.Show("[R:tUser] Fail to Modify Employe");
                    return false;
                }

                return bResult;
            }
            else // Access Error
            {
                log.Error("[R:tUser] Fail to Modify Employe");
                return false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InfoEmployeeFm_FormClosed(object sender, FormClosedEventArgs e)
        {
            //this.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO); // ucEmployee view에서
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onClientInfo);
        }

        private void EnableAdminRestrict()
        {
            if (SystemConfig.LogonInfo.uid != 0 || SystemConfig.ServerConfig.Gerneral.adminRestrict != 1) // not master or not use Restrict ==> Disable
            {
                btnAdminRestrict.Enabled = false;
            }
            else
            {
                if (!string.IsNullOrEmpty(cbbAuthority.Text) && cbbAuthority.Text.Remove(4) != Global.NONE_DEFINED) // 해당 사원이 관리자인 경우만 설정가능함
                {
                    btnAdminRestrict.Enabled = true;
                }
                else
                {
                    btnAdminRestrict.Enabled = false;
                }
            }
        }

        UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.ENROLL_CALLBACK_0 m_enrollCallback;
        UCBioAPI.Type.ENROLL_INIT_INFO m_enrollInitInfo;
        private void ModifyWindowOption()
        {
            //UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.WINDOW_CALLBACK_0 captureCallback = new UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.WINDOW_CALLBACK_0(MyCaptureCallbackFunction);
            //this.winOption.CaptureCallBackInfo = new UCBioAPI.Type.CALLBACK_INFO_0();
            //this.winOption.CaptureCallBackInfo.CallBackFunction = captureCallback;

            //UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.WINDOW_CALLBACK_1 finishCallback = new UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.WINDOW_CALLBACK_1(MyFinishCallbackFunction);
            //this.winOption.FinishCallBackInfo = new UCBioAPI.Type.CALLBACK_INFO_1();
            //this.winOption.FinishCallBackInfo.CallBackFunction = finishCallback;

            m_enrollCallback = new UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.ENROLL_CALLBACK_0(MyEnrollCallbackFunction);
            m_enrollInitInfo = new UCBioAPI.Type.ENROLL_INIT_INFO();
            m_enrollInitInfo.StructureType = 1;
            m_enrollInitInfo.EnrollCallBackInfo = new UCBioAPI.Type.ENROLL_CALLBACK_INFO_0();
            m_enrollInitInfo.EnrollCallBackInfo.CallBackFunction = m_enrollCallback;
            Global.ucBioAPI.SetEnrollInitInfo(m_enrollInitInfo);
        }

        byte[] m_templateData;
        uint MyCaptureCallbackFunction(ref UCBioAPI.Type.WINDOW_CALLBACK_PARAM_0 pParam0, IntPtr pUserParam)
        {
            byte[] buffer = new byte[SIZE.FINGER];
            Marshal.Copy(pParam0.ImageBuf, buffer, 0, buffer.Length);

            m_templateData = (byte[])buffer.Clone();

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
                    // AlarmMsgPopup.Show(strResult);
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
                    {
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
                                str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_SAMEFP_INFO),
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


        private void chkIdentify_CheckedChanged(object sender, EventArgs e)
        {
            m_ChangedFinger = true;
        }


        private void BSPErrorMsg(string szMsg, uint err)
        {
            string szFormat = string.Format("{0} (Error : 0x{1:x})", szMsg, err);
            MessageBoxEx.Show(szFormat);
        }

        private void btnRegFace_Click(object sender, EventArgs e)
        {
            // 등록 개수가 6개 이상인경우는 재등록 필요 (풀등록)
            // 등록 개수 6개 미만은 추가 등록 가능

            RegFaceFm dlg = new RegFaceFm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                if (dlg.m_faceLen > 0)
                {
                    d_faceA = (byte[])dlg.m_pFaceData.Clone();
                    l_faceA = dlg.m_faceLen;
                }

                byte[] bArr = new byte[4];
                Common.memcpy(bArr, 0, d_faceA, 8, 4);
                m_fd.FaceNumber = BitConverter.ToInt32(bArr, 0);

                if (m_fd.FaceNumber == 0)
                {// 미등록 상태
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = false;
                    btnDeleteFace.Enabled = false;
                }
                if (m_fd.FaceNumber >= 6)
                {// 풀 등록 상태
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = false;
                    btnDeleteFace.Enabled = true;
                }
                else
                {// 추가 가능한 상태
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = true;
                    btnDeleteFace.Enabled = true;
                }
            }
        }

        private void btnAddFace_Click(object sender, EventArgs e)
        {
            // 등록 개수가 6개 이상인경우는 재등록 필요 (풀등록)
            // 등록 개수 6개 미만은 추가 등록 가능

            // 추가 등록
            RegFaceFm dlg = new RegFaceFm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                if (dlg.m_faceLen > 0)
                {
                    // 기존 데이터 뒤에 이어 붙인다.
                    byte[] bArr = new byte[4];
                    Common.memcpy(bArr, 0, dlg.m_pFaceData, 8, 4);
                    int nFaceNumber = BitConverter.ToInt32(bArr, 0);
                    m_fd.FaceNumber += nFaceNumber;

                    if (m_fd.FaceNumber > 10)
                    {
                        MessageBoxEx.Show("Exceeded the maximum number of registered face");
                        return;
                    }
                    //UserFace uf = SystemConfig.UserFaceInfo.GetUserFace(UserID);
                    DBFunction dbFunc = new DBFunction();
                    UserFace usrFace = dbFunc.GetUserFace(UserID);

                    Common.memcpy(d_faceA, 0, usrFace.Face, 0, usrFace.FaceLen);

                    l_faceA += dlg.m_faceLen - 12;
                    Array.Clear(bArr, 0, 4);
                    Common.memcpy(bArr, 0, l_faceA);
                    Common.memcpy(d_faceA, 0, bArr, 0, 4);
                    Array.Clear(bArr, 0, 4);
                    Common.memcpy(bArr, 0, m_fd.FaceNumber);
                    Common.memcpy(d_faceA, 8, bArr, 0, 4);

                    Common.memcpy(d_faceA, usrFace.FaceLen, dlg.m_pFaceData, 12, dlg.m_faceLen - 12);


                }

                if (m_fd.FaceNumber == 0)
                {// 미등록 상태
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = false;
                    btnDeleteFace.Enabled = false;
                }
                if (m_fd.FaceNumber >= 6)
                {// 풀 등록 상태
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = false;
                    btnDeleteFace.Enabled = true;
                }
                else
                {// 추가 가능한 상태
                    btnRegFace.Enabled = true;
                    btnAddFace.Enabled = true;
                    btnDeleteFace.Enabled = true;
                }
            }
        }

        private void btnDeleteFace_Click(object sender, EventArgs e)
        {
            m_fd = new FACE_DATA();
            d_faceA = new byte[SIZE.FACE];
            l_faceA = 0;

            // 미등록 상태
            btnRegFace.Enabled = true;
            btnAddFace.Enabled = false;
            btnDeleteFace.Enabled = false;

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), MultiLanguage.GetText(MultiLanUnique.TDS_FACE_INFO));
        }

        private void webCamCapture1_ImageCaptured(object source, unis.controls.WebcamEventArgs e)
        {
            this.picUserPicture.Image = e.WebCamImage;

        }

        int nCapCaputeTick;
        private void timerCapCapture_Tick(object sender, EventArgs e)
        {
            nCapCaputeTick--;

            //System.Drawing.Graphics formGraphics = this.CreateGraphics();
            System.Drawing.Graphics formGraphics = picUserPicture.CreateGraphics();

            using (SolidBrush br = new SolidBrush(Color.BlueViolet))
            {
                string drawString = string.Format("{0}", nCapCaputeTick);
                System.Drawing.Font drawFont = new System.Drawing.Font("Arial", 32);

                StringFormat sf = new StringFormat();
                sf.FormatFlags = StringFormatFlags.DirectionRightToLeft;

                formGraphics.DrawString(drawString, drawFont, br, new PointF(picUserPicture.Width / 2 + 20, picUserPicture.Height / 2 - 20), sf);
                sf.Dispose();
                drawFont.Dispose();
            }

            if (nCapCaputeTick == 0)
            {
                Rectangle[] rt = new Rectangle[1];
                rt[0] = new Rectangle(0, 0, picUserPicture.Width, picUserPicture.Height);
                formGraphics.FillRectangles(Brushes.WhiteSmoke, rt);

                timerCapCapture.Stop();
                webCamCapture1.Stop();

                picUserPicture.Refresh();
            }

            formGraphics.Dispose();
        }

        private void cbbRegLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            Global.BioAPI_initInfo0.SecurityLevelForEnroll = string.IsNullOrEmpty(cbbRegLevel.Text) ? (uint)0 : (uint)cbbRegLevel.SelectedIndex + 1;
            uint err = Global.ucBioAPI.SetInitInfo(Global.BioAPI_initInfo0);// UCBioAPI_RETURN err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
            if (err != UCBioAPI.Error.NONE) //if (err != UCBioAPIERROR_NONE)
            {
                BSPErrorMsg("Failed to set init information!", err);
            }
        }

        private void chkAuthType_CheckedChanged(object sender, EventArgs e)
        {
            CheckBoxEx chkBox = (CheckBoxEx)sender;

            int nCheckCount = 0;
            if (chkFP.Checked) nCheckCount++;
            if (chkPw.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            if (chkFace.Checked) nCheckCount++;
            if (chkMobileKey.Checked) nCheckCount++;
            if (chkIris.Checked) nCheckCount++; 

            if (nCheckCount >= 3 && chkPw.Checked && cbbAuthCombination.SelectedIndex == 0)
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
                expando_finger.Collapsed = !chkFP.Checked;
                EnableFP(chkFP.Checked);

            }
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2)) // FPCard
            {
                if (chkFPCard.Checked)
                {
                    chkFP.Checked = false;
                    chkPw.Checked = false;
                    chkCard.Checked = false;
                    chkFace.Checked = false;
                    chkIris.Checked = false;
                    chkMobileKey.Checked = false;

                    chkFP.Enabled = false;
                    chkPw.Enabled = false;
                    chkCard.Enabled = false;
                    chkFace.Enabled = false;
                    chkIris.Enabled = false;
                    chkMobileKey.Enabled = false;

                    EnableFP(true);
                    EnablePW(chkPw.Checked);
                    EnableCard(chkCard.Checked);
                    EnableFace(chkFace.Checked);
                    EnableIris(chkIris.Checked);
                    EnableMobileKey(chkMobileKey.Checked);
                }
                else
                {
                    chkFP.Enabled = true;
                    chkPw.Enabled = true;
                    chkCard.Enabled = true;
                    chkFace.Enabled = true;
                    chkIris.Enabled = true;
                    chkMobileKey.Enabled = true;
                }
            }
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
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_FACE)) // Face
            {
                expando_face.Collapsed = !chkFace.Checked;
                EnableFace(chkFace.Checked);
            }
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_IRIS)) // IRIS
            {
                expando_iris.Collapsed = !chkIris.Checked;
                EnableIris(chkIris.Checked);
            }
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY)) // Mobile Key
            {
                // 모바일 카드 or 시 지문카드 빼고 전부 허용 181102 otk
                if (chkMobileKey.Checked == true)
                    chkFPCard.Enabled = false;
                else
                    chkFPCard.Enabled = true;

                expando_mobileKey.Collapsed = !chkMobileKey.Checked;
                EnableMobileKey(chkMobileKey.Checked);
            }

            CheckAuthMode();
        }

        private void lsbCard_Click(object sender, EventArgs e)
        {
            if (lsbCard.SelectedItem != null) txtCardNumber.Text = lsbCard.SelectedItem.ToString();
        }

        private void expando_remotePwd_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_remotePwd.Collapsed) taskPane2.ScrollControlIntoView(expando_remotePwd);//Opened
        }
        private void expando_etc_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_etc.Collapsed) taskPane2.ScrollControlIntoView(expando_etc);//Opened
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

        private void expando_face_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_face.Collapsed) taskPane1.ScrollControlIntoView(expando_face);//Opened
        }

        private void expando_mobileKey_SizeChanged(object sender, EventArgs e)
        {
            if (!expando_mobileKey.Collapsed) taskPane1.ScrollControlIntoView(expando_mobileKey);//Opened
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_DISCARD), "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //if (string.IsNullOrEmpty(Common.GetString(d_uuid)) != true/* && txtMobile_PhoneNumber.Text.Length > 0*/)
                string strUUID = Common.GetString(d_uuid, 0, SIZE.UUID);
                if (Common.GetLength(strUUID) > 0)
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

        private void RemoveMobileKeyInfo(int uid)
        {
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];
            byte[] d_office = new byte[SIZE.CODE4 + 1]; byte[] l_office = new byte[4];

            string strQ = "";
            strQ += string.Format("where u.L_ID = e.L_UID and u.L_ID = {0}", uid);
            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser u, tEmploye e", 2, strQ,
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
                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, up1, new CHANGED_USERDATA_PROPERTY_2());
                    m_ChangedFinger = false;
                    m_ChangedRFID = false;

                    string sAccessGroup = "";
                    string sOffice = "";
                    sAccessGroup = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                    sOffice = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                    m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, sAccessGroup, sOffice);

                    //모바일키 정보 초기화
                    chkimmediatelyIssue.Checked = false;
                    chkimmediatelyIssue.Enabled = true;
                    //            txtMobile_CountryCode.Text = "";
                    //            txtMobile_PhoneNumber.Text = "";
                    d_keyno = "";
                    System.Array.Clear(d_uuid, 0, SIZE.UUID);

                    dtpMobile_Start.Value = DateTime.Now;
                    dtpMobile_End.Value = DateTime.Now.AddDays(365);

                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_DISCARDED));
                }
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

        private void txtRInputPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtRInputPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
            }
        }

        private void txtRConfirmPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtRConfirmPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
            }
        }

        private void txtTInputPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtTInputPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
            }
        }

        private void txtTInputPwd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
                e.Handled = true;
        }

        private void txtTConfirmPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtTConfirmPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
            }
        }

        private void txtTConfirmPwd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
                e.Handled = true;
        }

        private void dtpMobile_Start_ValueChanged(object sender, EventArgs e)
        {
            dtpMobile_End.Value = dtpMobile_Start.Value.AddDays(365);
        }

        // 이재우:2019-08-22
        private void btnRegIris_Click(object sender, EventArgs e)
        {
            RegIrisFm dlg = new RegIrisFm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                if (dlg.m_irisLen > 0)
                {
                    d_iris = (byte[])dlg.m_pIrisData.Clone();
                    l_iris = dlg.m_irisLen;
                }

                byte[] bArr = new byte[4];
                Common.memcpy(bArr, 0, d_iris, 8, 4);
                m_irisd.IrisNumber = BitConverter.ToInt32(bArr, 0);

                if (m_irisd.IrisNumber == 0)
                {// 미등록 상태
                    btnRegIris.Enabled = true;
                    //btnAddIris.Enabled = false;
                    btnDeleteIris.Enabled = false;
                }
                if (m_irisd.IrisNumber >= 6)
                {// 풀 등록 상태
                    btnRegIris.Enabled = true;
                    //btnAddIris.Enabled = false;
                    btnDeleteIris.Enabled = true;
                }
                else
                {// 추가 가능한 상태
                    btnRegIris.Enabled = true;
                    //btnAddIris.Enabled = true;
                    btnDeleteIris.Enabled = true;
                }
            }
        }

        private void btnDeleteIris_Click(object sender, EventArgs e)
        {
            m_irisd = new IRIS_DATA();
            d_iris = new byte[SIZE.IRIS];
            l_iris = 0;

            // 미등록 상태
            btnRegIris.Enabled = true;
            //btnAddFace.Enabled = false;
            btnDeleteIris.Enabled = false;

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), MultiLanguage.GetText(MultiLanUnique.TDS_IRIS_INFO));
        }










    }
}
