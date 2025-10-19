using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common;
using unis.datamodel;
using unis.presentation.view;
using unis.presentation.view.employee;
using unis.socket;
using unis.socket.client;

namespace BEManager
{
    public partial class RegUserFm : BasicStyleFm
    {
        /// <summary>
        /// 폼의 좌표를 저장할 변수
        /// </summary>
        private Point mouse_offset;
        private Point m_loc;
        private int m_theWidth;
        private int m_pright;
        private int m_pbottom;
        //private ResizeLocation m_rLoc;


        public delegate void CloseDelegate(RegUserFm obj);
        public event CloseDelegate onClosed;

        private LogManager log = new LogManager(LogType.Manager);

        DBFunction m_dbFunc = new DBFunction();
        SocketFunction m_socFunc = new SocketFunction();

        /// <summary>
        /// Net2에서는 CardNo
        /// </summary>
        public int UserID { get; set; }
        /// <summary>
        /// Net2에서 UserID로 쓰임
        /// </summary>
        public string UserUnique { get; set; }


        UCBioAPI.Type.WINDOW_OPTION winOption;
        //short openedDeviceID;
        UCBioAPI.Type.HFIR hEnrolledFIR;
        UCBioAPI.Type.FIR_TEXTENCODE m_curFIR;
        UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.ENROLL_CALLBACK_0 enrollCallback;

        bool m_ChangedFinger;
        bool m_ChangedRFID;

        FACE_DATA m_fd = new FACE_DATA();

        //bool is_enrollExCollapsed;

        #region Database field
        int d_id;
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



#if _CRYPTO
        string d_remotepwd;
#else
        //string	d_remotepwd[SIZE_REMOTEPWD+1];	
        string d_remotepwd;
#endif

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


        // Card Layout Data

        //BYTE d_keyvalue[20];	

        // Face
        int d_Face1toN;
        byte[] d_faceA = new byte[SIZE.FACE]; int l_faceA;

        // Mobile key
        int d_mobile_keytype;
        int d_imkeyissue;   //저장시 즉시발급
        string d_mobilephone;
        string d_countrycode;
        string d_mobile_period;
        byte[] d_uuid = new byte[SIZE.UUID];


        int longSize = 4;
        #endregion

        /// <summary>
        /// 0:Add, 1:Mod
        /// </summary>
        int m_Type = 0;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">0:Add, 1:Mod</param>
        public RegUserFm(int type)
        {
            InitializeComponent();

            m_Type = type;

            //try
            //{
            //    Region = System.Drawing.Region.FromHrgn(WinAPI.CreateRoundRectRgn(0, 0, Width, Height, 5, 5));
            //}
            //catch (Exception)
            //{ }

            this.winOption = new UCBioAPI.Type.WINDOW_OPTION();
            this.hEnrolledFIR = null;
            //this.openedDeviceID = UCBioAPI.Type.DEVICE_ID.NONE;

            m_curFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
            m_curFIR.TextFIR = null;
            m_curFIR.IsWideChar = false;

            this.Size = new Size(346, 491);
        }

        private void RegUserFm_Load(object sender, EventArgs e)
        {

            txtUserID.Text = UserID.ToString();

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
            cbbRegLevel.SelectedIndex = 4;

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
            cbbVerifyLevel.SelectedIndex = 0;



            cbbAuthCombination.Items.Add("OR");
            cbbAuthCombination.Items.Add("AND");
            cbbAuthCombination.SelectedIndex = 0;

            d_loginid1 = "";
            d_loginid2 = "";
            d_sipaddr1 = "";
            d_sipaddr2 = "";


            if (m_Type == 0)
            {
                this.Text += " (Add)";
            }
            else
            {
                this.Text += " (Modify)";

                SetDataToView();
            }
        }

        private void RegUserFm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (onClosed != null) onClosed(this);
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
                    MessageBox.Show(string.Format("Failed to Initialize the Fingerprint Scanner (Error : 0x{0}x)", ret));
                    //return;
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
                    //MessageBox.Show("Enroll Function Success!");
                    //ret = Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                    //MessageBox.Show("Device Close Success!");

                    m_ChangedFinger = true;
                }
                else if (ret == UCBioAPI.Error.USER_CANCEL)
                {// 그냥 통과
                }
                else
                {
                    MessageBox.Show(string.Format("Enroll Function Failed! - {0}", ret));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Enroll Function Failed - {0}", ex.Message));
            }
            finally
            {
                m_enrollInitInfo = null;
                m_enrollCallback = null;

                // Close Device if before opened
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);

            }

            if (m_Type == 0)
            {
                if (Regist())
                    this.Close();
            }
            else
            {
                if (Modify())
                    this.Close();
            }



        }

        private void btnEnrollEx_Click(object sender, EventArgs e)
        {
            if (btnAdvanced.Text == "Advanced Enroll >>")
            {
                this.Size = new Size(840, 491);
                btnAdvanced.Text = "Advanced Enroll <<";
            }
            else
            {
                this.Size = new Size(346, 491);
                btnAdvanced.Text = "Advanced Enroll >>";
            }

            this.Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
            //string strResult = null;
            //strResult = string.Format("FingerID ==> {0}", pParam0.FingerID);
            //SetFinishResultText(strResult);

            UInt32 Quality1 = pParam0.Quality1;
            UInt32 Quality2 = pParam0.Quality2;

            UInt32 TemplateSize1 = pParam0.TemplateSize1;
            UInt32 TemplateSize2 = pParam0.TemplateSize2;

            Byte[] TemplateData1 = new Byte[TemplateSize1];
            Marshal.Copy(pParam0.Template1, TemplateData1, 0, (int)TemplateSize1);

            Byte[] TemplateData2 = new Byte[TemplateSize2];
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


                //memcpy(&templateData[0], pEnrollParam0->Template[0], templateSize);
                //memcpy(&templateData[templateSize], pEnrollParam0->Template[1], templateSize);
                //templateData = m_templateData;                
                Common.memcpy(templateData, 0, TemplateData1, 0, TemplateData1.Length);
                Common.memcpy(templateData, TemplateData1.Length, TemplateData2, 0, TemplateData2.Length);

                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                //uint err = export.TemplateToFIR(templateData,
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

                // by kkstest
                Stopwatch stopWath = Stopwatch.StartNew();

                // 패스트 매칭
                UCBioAPI.FastSearch.FP_INFO fpInfo;
                //UCBioAPI.FastSearch fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                //err = fastSearch.Identify(inFIR, (uint)SystemConfig.ServerConfig.FingerPrint.levelSameFp, out fpInfo, null);
                err = Global.BioAPI_fastSearch.Identify(inFIR, (uint)SystemConfig.ServerConfig.FingerPrint.levelSameFp, out fpInfo, new UCBioAPI.FastSearch.CALLBACK_INFO_0());

                stopWath.Stop();
                string str = string.Format("[RSP:{0}] time = {1}", err, stopWath.ElapsedMilliseconds);
                //log.Debug(str);

                if (err == UCBioAPI.Error.NONE) // 인증 성공
                {
                    if (SystemConfig.ServerConfig.FingerPrint.EnrollUserID != fpInfo.ID) // 자신 ID 아님 ==> 유사지문 or 블랙리스트 지문 체크
                    {
                        // 유사지문자 정보 얻기
                        str = string.Format("where L_ID = {0}", fpInfo.ID);
                        byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
                        byte[] d_blacklist = new byte[4]; // 기본 사용자
                        byte[] l_blacklist = new byte[4];

                        byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 2, str,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist);

                        int nBlacklist = BitConverter.ToInt32(d_blacklist, 0);
                        if (SystemConfig.ServerConfig.Gerneral.blacklist != 0 && nBlacklist == 1) // 블랙리스트 지문
                        {
                            str = string.Format("Blacklist Info(ID: {0}, Name: {1}, FP: {2})",
                                fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), Common.GetString(d_name), Common.GetFingerName(fpInfo.FingerID));
                            str = "\n" + str;
                            str = "Blacklisted Fingerprint!!!" + str;
                            MessageBox.Show(str);
                            retBioValue = 1;
                        }
                        else if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0) // 유사지문 체크
                        {
                            str = string.Format("Similar FP(ID: {0}, Name: {1}, FP: {2})",
                                fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'),
                                Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)),
                                Common.GetFingerName(fpInfo.FingerID));
                            str = "\n" + str;
                            str = "Similar fingerprint exists. Please Select Another Finger" + str;
                            MessageBox.Show(str);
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

            return UCBioAPI.Error.NONE;
            //            return UCBioAPI.Error.USER_CANCEL;
        }

        private void BSPErrorMsg(string szMsg, uint err)
        {
            string szFormat = string.Format("{0} (Error : 0x{1:x})", szMsg, err);
            MessageBox.Show(szFormat);
        }

        private bool Regist()
        {
            string szPwdUpdateDate; int l_szPwdUpdateDate = 0;
            string szAction;

            szPwdUpdateDate = DateTime.Now.ToString("yyyyMMddHHmmss");

            l_szPwdUpdateDate = Common.GetLength(szPwdUpdateDate);

            if (!CheckAdminPassword()) return false;
            if (!CheckDuplicateCardNumber()) return false;
            // 추가시는 무조건 지문 등록 갯수 체크함
            if (!CheckFillFingerPrint()) return false;
            if (!CheckSelectedAuthType()) return false;

            int i = 0;
            int iCount = 0;

            byte[] id = new byte[4]; byte[] l_id = new byte[4];
            byte[] name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

            string str = string.Format("where L_Id = {0}", UserID);
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, str,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, Common.GetLength(name), l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // None Record
            {
                MessageBox.Show("The ID is already registered. Please input new ID");
                return false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // None Record
            {
                //if (!string.IsNullOrEmpty(d_unique))
                //{
                //    string strQuery;

                //    strQuery = string.Format("where C_Unique = '{0}'", d_unique);
                //    retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, strQuery,
                //               "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
                //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                //    {
                //        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_UNIQUEIDDUPLICATE));
                //        return false;
                //    }
                //}

                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

                GetDataFromView();

                User user = new User();
                user.UserVoip = new UserVoipInfo();
                Employee employee = new Employee();
                UserCards usrCards = new UserCards();
                //UserFinger usrFinger = new UserFinger();
                //UserPicture usrPicture = new UserPicture();


                //모바일키 전화번호 중복체크
                //if (chkMobileKey.Checked == true /* && d_imkeyissue == 1*/)
                //{
                //    if (Common.GetLength(d_countrycode) <= 0)
                //    {
                //        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_COUNTRY_CODE));
                //        return false;
                //    }
                //    if (Common.GetLength(d_mobilephone) <= 0)
                //    {
                //        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PHONE_NUMBER));
                //        return false;
                //    }

                //    byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
                //    string strQ = "";
                //    strQ += string.Format("On (a.L_ID  = b.L_UID) where a.L_ID <> {0} and b.C_MobilePhone = '{1}'", d_id, d_mobilephone);
                //    retVal = SocketManager.UDBClient.dbRecordRead("tUser a left outer join iUserMobileKey b", 1, strQ,
                //        "COUNT(1)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
                //    if (BitConverter.ToInt32(d_count, 0) > 0)
                //    {
                //        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_PHONE_NUMBER));
                //        SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                //        txtMobile_PhoneNumber.Focus();
                //        return false;
                //    }
                //}

                bool bResult = true;

                //if (chkFPCard.Checked) // 지문 카드 ==> 지문카드 발급 확인후 서버저장
                //{
                //    if (MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD0), "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                //    {
                //        CreateCardData();
                //    }
                //}
#if _CRYPTO
                if (d_remotepwd.Length > 0 && Common.GetLength(d_remotepwd) != 64) // 입력한 비밀번호 ==> 암호화
                {
                    //			BYTE	cryptopwd[32]={0,};
                    //			sha256_execute((BYTE*)d_remotepwd, l_remotepwd, cryptopwd);
                    //			memset(d_remotepwd, 0x00, sizeof(d_remotepwd));
                    //			HexToStr((BYTE*)d_remotepwd, cryptopwd, 32);
                    //			l_remotepwd = Common.GetLength(d_remotepwd);
                    d_remotepwd = CryptoService.CreateSaltedSHA256(d_remotepwd);
                }
#endif

                // 사용자 정보 등록

                retVal = SocketManager.UDBClient.dbRecordWrite("tUser", 36,
                            "L_ID", UDBClient.DefColType.COL_LONG, user.ID = d_id, longSize,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, user.Name = d_name, Common.GetLength(d_name),
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, user.Unique = d_unique, Common.GetLength(d_unique),
                            "L_Type", UDBClient.DefColType.COL_LONG, user.Type = d_type, longSize,
                            "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate = d_regdate, Common.GetLength(d_regdate),
                            "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit = d_optdatelimit, longSize,
                            "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit = d_datelimit, Common.GetLength(d_datelimit),
                            "L_AccessType", UDBClient.DefColType.COL_LONG, user.AccessType = d_accesstype, longSize,
                            "C_Password", UDBClient.DefColType.COL_VCHAR, user.Password = d_password, Common.GetLength(d_password),
                            "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify = d_identify, longSize,
                            "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel = d_verifylevel, longSize,
                            "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup = d_accessgroup, Common.GetLength(d_accessgroup),
                            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus = d_passbackstatus, Common.GetLength(d_passbackstatus),
                            "L_IsNotice", UDBClient.DefColType.COL_LONG, user.IsNotice = d_isnotice, longSize,
                            "C_UserMessage", UDBClient.DefColType.COL_VCHAR, user.UserMessage = d_usermsg, Common.GetLength(d_usermsg),
                            "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist = d_blacklist, longSize,

#if _CRYPTO
 "P_RemotePW", UDBClient.DefColType.COL_VCHAR, user.RemotePW = d_remotepwd, Common.GetLength(d_remotepwd),
#else
 "C_RemotePW", UDBClient.DefColType.COL_VCHAR, user.RemotePW = d_remotepwd, Common.GetLength(d_remotepwd),
#endif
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
                            "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue = d_AuthValue, longSize
                            );

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("[W:tUser] Fail to Regist Employe");
                    bResult = false;
                    goto labelProcStop;
                }

                szAction = "N";
                retVal = SocketManager.UDBClient.dbRecordWrite("tPasswdHistory", 5,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                            "C_NewRemotePW", UDBClient.DefColType.COL_VCHAR, d_remotepwd, Common.GetLength(d_remotepwd),
                            "C_Action", UDBClient.DefColType.COL_CHAR, szAction, Common.GetLength(szAction),
                            "L_AdminID", UDBClient.DefColType.COL_LONG, SystemConfig.LogonInfo.uid, longSize,
                            "C_UDateTime", UDBClient.DefColType.COL_CHAR, szPwdUpdateDate, Common.GetLength(szPwdUpdateDate));

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("[W:tPasswdHistory] Fail to Regist Password History");
                    bResult = false;
                    goto labelProcStop;
                }

                // 사원정보 등록
                retVal = SocketManager.UDBClient.dbRecordWrite("tEmploye", 12,
                            "L_UID", UDBClient.DefColType.COL_LONG, employee.ID = d_id, longSize,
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
                    // MobileKey
                    /*
                            "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, employee.MobilePhone = d_mobilephone, Common.GetLength(d_mobilephone),
                            "C_CountryCode", UDBClient.DefColType.COL_VCHAR, employee.CountryCode = d_countrycode, Common.GetLength(d_countrycode),
                            "L_KeyType", UDBClient.DefColType.COL_LONG, employee.KeyType = d_mobile_keytype, longSize,
                            "C_StartDate", UDBClient.DefColType.COL_CHAR, employee.StartDate = d_mobile_startdate, Common.GetLength(d_mobile_startdate),
                            "C_EndDate", UDBClient.DefColType.COL_CHAR, employee.EndDate = d_mobile_enddate, Common.GetLength(d_mobile_enddate)
                    */
                            );

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("[W:tEmploye] Fail to Regist Employe");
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
                        "L_UID", UDBClient.DefColType.COL_LONG, usrCard.ID = d_id, longSize);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("[W:iUserCard] Fail to Regist Employe");
                        bResult = false;
                        goto labelProcStop;
                    }
                    usrCards.Add(usrCard);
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
                        MessageBox.Show("[W:iUserFinger] Fail to Regist Employe");
                        bResult = false;
                        goto labelProcStop;
                    }

                }

                // 사진 정보 등록
                if (picUserPicture.Image != null)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                "L_UID", UDBClient.DefColType.COL_LONG, /*usrPicture.ID =*/ d_id, longSize,
                                "B_Picture", UDBClient.DefColType.COL_LVBINARY, /*usrPicture.Picture =*/ (byte[])d_picture.Clone(), l_picture);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("[W:iUserPicture] Fail to Regist Employe");
                        bResult = false;
                        goto labelProcStop;
                    }
                }

                // 얼굴 정보 등록
                if (l_faceA > 0)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserFace", 2,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, d_faceA.Length);
                }

                //모바일키 정보 등록
                //if (chkMobileKey.Checked == true && d_mobilephone.Length > 0)
                //{
                //    string strQ;
                //    strQ = string.Format("where L_UID = {0}", d_id);
                //    retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);

                //    retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                //        "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                //        "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, Common.GetLength(d_mobilephone),
                //        "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, Common.GetLength(d_countrycode),
                //        "L_KeyType", UDBClient.DefColType.COL_LONG, d_mobile_keytype, longSize,
                //        "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_mobile_period, Common.GetLength(d_mobile_period),
                //        "L_NowIssue", UDBClient.DefColType.COL_LONG, d_imkeyissue, longSize
                //        );
                //}


                // 권한 제한 정보 등록(삭제후 재등록)
                //if (SystemConfig.ServerConfig.Gerneral.adminRestrict == 1)
                //{
                //    string strQ = string.Format("delete from iAdminRestrict where l_uid = {0}", d_id);
                //    retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                //    {
                //        MessageBox.Show("[D:iAdminRestrict] Fail to Regist Employe.!!!");
                //        bResult = false;
                //        goto labelProcStop;
                //    }

                //    //byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];                    
                //    foreach (CodeName cn in lstUseAG)
                //    {
                //        retVal = SocketManager.UDBClient.dbRecordWrite("iAdminRestrict", 2,
                //                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                //                    "C_AccessGroup", UDBClient.DefColType.COL_VCHAR, cn.Code, Common.GetLength(cn.Code));
                //        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                //        {
                //            MessageBox.Show("[W:iAdminRestrict] Fail to Regist Employe.!!!");
                //            bResult = false;
                //            goto labelProcStop;
                //        }
                //    }
                //}

                if (chkAdminUser.Checked)
                {
                    foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                    {
                        int tid = t.ID;

                        retVal = SocketManager.UDBClient.dbRecordWrite("iTerminalAdmin", 2,
                                "L_TID", UDBClient.DefColType.COL_LONG, tid, 4,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4);
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            MessageBox.Show("[W:iTerminalAdmin] Fail to write Terminal admin.!!!");
                            bResult = false;
                        }
                    }
                }


            labelProcStop:
                if (bResult) // All Process OK
                {
                    m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_INFOMATION, LOG.PROC_INSERT, UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                        System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else
                        System.Threading.Thread.Sleep(100);
                    // 리스트에 추가
                    //((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InsertViewItemWithID(d_id);

                    // 메모리에 넣기
                    SystemConfig.UserInfo.Add(user);
                    SystemConfig.EmployeeInfo.Add(employee);
                    //SystemConfig.UserCardInfo.Remove(d_id); // 해당된 ID 카드 모두 삭제 
                    //SystemConfig.UserCardInfo.Adds(usrCards);
                    //SystemConfig.UserPictureInfo.Add(usrPicture);

                    //usrFinger.ID = d_id; ;
                    //usrFinger.IsWideChar = d_iswidechar;
                    //if (string.IsNullOrEmpty(d_textfir))
                    //{
                    //    usrFinger.TextFIR = null;
                    //    usrFinger.TextFirSize = 0;
                    //}
                    //else
                    //{
                    //    usrFinger.TextFIR = Common.GetBytes(d_textfir);
                    //    usrFinger.TextFirSize = usrFinger.TextFIR.Length;
                    //}
                    //SystemConfig.UserFingerInfo.Add(usrFinger);

                    //if (l_faceA > 0)
                    //{
                    //    UserFace usrFace = new UserFace();
                    //    usrFace.ID = d_id;
                    //    usrFace.Face = (byte[])d_faceA.Clone();
                    //    SystemConfig.UserFaceInfo.Add(usrFace);
                    //}
                    // 메모리에 넣기 끝


                    CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                    up1.finger = m_ChangedFinger;
                    up1.rfid = m_ChangedRFID;
                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());

                    m_ChangedFinger = false;
                    m_ChangedRFID = false;
                    m_dbFunc.InsertAutoDownList(SocketManager.UDBClient, JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id, d_accessgroup, d_office);

                    AddFastSerachEngine(d_id, d_iswidechar, d_textfir);

                    MessageBox.Show("Registration Complete!");
                }
                else
                {
                    SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                }

                return bResult;
            }
            else // Error
            {
                log.Error("[R:tUser] Fail to Regist Employe");
                return false;
            }
        }

        private bool Modify()
        {
            string szPwdUpdateDate;
            string szMustChangePassword;
            string szAction;
            int nWrongCount = 0, nLogonLocked = 1;

            szPwdUpdateDate = DateTime.Now.ToString("yyyyMMddHHmmss");

            if (!CheckAdminPassword()) return false;
            //	if(!CheckAccessMeasure()) return false;
            if (!CheckDuplicateCardNumber()) return false;
            // 수정시는 지문 변경 있을때만 지문갯수 체크함 ==> 다른정보 변경은 통과
            if (m_ChangedFinger)
            {
                if (!CheckFillFingerPrint()) return false;
            }
            if (!CheckSelectedAuthType()) return false;


            int i = 0;
            int iCount = 0;
            //int UserID = 0;
            //int UserIDLen = 0;

            byte[] id = new byte[4]; byte[] l_id = new byte[4];
            byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];

            string strQuery = string.Format("where L_Id = {0}", Convert.ToInt32(UserID));
            byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, strQuery,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // None Record
            {
                MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                return false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // Exist Record
            {
                if (UserUnique.Length > 0)
                {
                    strQuery = string.Format("where L_ID <> {0} and C_Unique = '{1}'", Convert.ToInt32(UserID), UserUnique);

                    retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tUser, 1, strQuery,
                               "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        ///////

                        //retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tUser, 1, strQuery,
                        //        "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);

                        //while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        //{
                        //    retVal = SocketManager.UDBClient.dbFetchGet();
                        //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        //    {

                        //    }
                        //}
                        //SocketManager.UDBClient.dbFetchEnd();

                        ///////

                        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_UNIQUEIDDUPLICATE));
                        return false;
                    }
                }

                // Old Passer Delete
                //DBAddCommandDeleteUser(atoi(m_id)); // 왜 있는거죠?

                GetDataFromView();

                bool bResult = true;
                retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("[SetTransact] Fail to Modify Employe");
                    return false;
                }

                User user = SystemConfig.UserInfo.GetUser(d_id);
                user.ID = d_id;
                user.Name = txtUserName.Text;
                user.Unique = UserUnique;
                user.Password = txtTInputPwd.Text; // 단말기 비밀번호
                //user.RemotePW = txtRInputPwd.Text; // 원격 비밀번호

                Employee employee = SystemConfig.EmployeeInfo.GetEmployee(d_id);
                UserCards usrCards = new UserCards();


                strQuery = string.Format("where L_Id = {0}", d_id);
                retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 35, strQuery,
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
                            "L_RegServer", UDBClient.DefColType.COL_LONG, user.RegServer = 1, longSize
                            );

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("[U:tUser] Fail to Modify Employe");
                    bResult = false;
                    goto labelProcStop;
                }

                strQuery = string.Format("where L_UID = {0}", d_id);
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
                    MessageBox.Show("[U:tEmploye] Fail to Modify Employe");
                    bResult = false;
                    goto labelProcStop;
                }


                // 카드 정보 수정(리스트에서 직접 처리함.) ==> 삭제 후 재입력
                strQuery = string.Format("where L_UID = {0}", d_id);
                retVal = SocketManager.UDBClient.dbRecordDelete("iUserCard", strQuery);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("[D:iUserCard] Fail to Modify Employe");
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
                        "L_UID", UDBClient.DefColType.COL_LONG, usrCard.ID = d_id, longSize);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("[FP:iUserCard] Fail to Modify Employe");
                        bResult = false;
                        goto labelProcStop;
                    }
                    usrCards.Add(usrCard);
                }

                // 지문 정보 수정               
                strQuery = string.Format("where L_UID = {0}", d_id);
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
                            MessageBox.Show("[U:iUserFinger] Fail to Modify Employe");
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                    else // 등록된 지문 삭제
                    {
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", strQuery);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[D:iUserFinger] Fail to Modify Employe");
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
                            MessageBox.Show("[W:iUserFinger] Fail to Regist Employe");
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                }

                // 사진 정보 수정
                strQuery = string.Format("where L_UID = {0}", d_id);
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
                            MessageBox.Show("[U:iUserPicture] Fail to Modify Employe");
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                    else
                    {
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserPicture", strQuery);
                        //SystemConfig.UserPictureInfo.Remove(d_id);
                    }

                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    if (d_picture != null && l_picture > Marshal.SizeOf(new Picture_header()))
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                    "L_UID", UDBClient.DefColType.COL_LONG, /*usrPicture.ID =*/ d_id, longSize,
                                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, /*usrPicture.Picture =*/ d_picture, l_picture);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[W:iUserPicture] Fail to Regist Employe");
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                }

                // 얼굴 정보 수정
                byte[] d_uid = new byte[4];
                byte[] l_uid = new byte[4];
                strQuery = string.Format("where L_UID = {0}", d_id);
                retVal = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize, l_uid);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (l_faceA > 0) // 얼굴이 이미 등록되어 있는경우 Update
                    {
                        retVal = SocketManager.UDBClient.dbRecordUpdate("iUserFace", 2, strQuery,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, l_faceA);

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[U:iUserFace] Fail to Modify Employe");
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                    else // 등록된 얼굴 삭제
                    {
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserFace", strQuery);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[D:iUserFace] Fail to Modify Employe");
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
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                                    "B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, l_faceA);

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[W:iUserFace] Fail to Regist Employe");
                            bResult = false;
                            goto labelProcStop;
                        }
                    }
                }



                // 만일 관리자에서 일반사용자로 변경시 iTerminalAdmin table에서 해당 ID를 삭제한다.

                if (d_authority == Global.NONE_DEFINED)
                {
                    strQuery = string.Format("where L_UID = {0}", d_id);
                    retVal = SocketManager.UDBClient.dbRecordDelete("iTerminalAdmin", strQuery);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBox.Show("[W:iTerminalAdmin] Fail to Regist Employe");
                        bResult = false;
                        goto labelProcStop;
                    }
                }

                // 권한 제한 정보 등록(삭제후 재등록)
            //if (SystemConfig.ServerConfig.Gerneral.adminRestrict == 1)
            //{
            //    string strQ = string.Format("delete from iAdminRestrict where l_uid = {0}", d_id);
            //    retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
            //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        MessageBox.Show("[D:iAdminRestrict] Fail to Regist Employe.!!!");
            //        bResult = false;
            //        goto labelProcStop;
            //    }

                //    foreach (CodeName cn in lstUseAG)
            //    {
            //        retVal = SocketManager.UDBClient.dbRecordWrite("iAdminRestrict", 2,
            //                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
            //                    "C_AccessGroup", UDBClient.DefColType.COL_VCHAR, cn.Code, Common.GetLength(cn.Code));
            //        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            //        {
            //            MessageBox.Show("[W:iAdminRestrict] Fail to Regist Employe.!!!");
            //            bResult = false;
            //            goto labelProcStop;
            //        }
            //    }
            //}

            labelProcStop:
                if (bResult) // All Process OK
                {
                    m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_INFOMATION, LOG.PROC_MODIFY, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                    retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else
                        System.Threading.Thread.Sleep(100);

                    SystemConfig.UserInfo.Update(user);
                    SystemConfig.EmployeeInfo.Update(employee);
                    //SystemConfig.UserCardInfo.Updates(d_id, usrCards);
                    //SystemConfig.UserPictureInfo.Update(usrPicture);

                    // View List Update
                    //((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(d_id);

                    CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                    up1.finger = m_ChangedFinger;
                    up1.rfid = m_ChangedRFID;
                    m_socFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());
                    m_ChangedFinger = false;
                    m_ChangedRFID = false;

                    //if (chkMobileKey.Checked)
                    //    Thread.Sleep(500);

                    m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, d_id, d_accessgroup, d_office);

                    AddFastSerachEngine(d_id, d_iswidechar, d_textfir);

                    MessageBox.Show("Completed the modification");
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                    retVal = SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                    MessageBox.Show("Add User failed.");
                }

                return bResult;
            }
            else // Access Error
            {
                log.Error("[R:tUser] Fail to Modify Employe");
                return false;
            }
        }

        bool CheckAdminPassword()
        {
            if (chkPw.Checked || chkAdminUser.Checked)
            {
                string strPwd = txtTInputPwd.Text.Trim();
                if (string.IsNullOrEmpty(strPwd))
                {
                    MessageBox.Show("Please input the password correctly");
                    txtTInputPwd.Focus();
                    return false;
                }
                if (strPwd != txtTConfirmPwd.Text.Trim())
                {
                    MessageBox.Show("Failed to confirmed password. Please try it gain");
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
                        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                        txtTInputPwd.Focus();
                        return false;
                    }
                    if (strPwd != txtTConfirmPwd.Text.Trim())
                    {
                        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                        txtTInputPwd.Focus();
                        return false;
                    }
                    break;
            }
             * */

            return true;

        }

        bool CheckDuplicateCardNumber()
        {
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME]; byte[] l_name = new byte[4];
            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
            //byte[] len = new byte[4];
            string wq;

            string strCard, strMsg;
            int count = lsbCard.Items.Count;
            for (int i = 0; i < count; i++)
            {
                //blacklist = 0;

                strCard = lsbCard.Items[i].ToString();
                wq = string.Format("where a.L_ID = b.L_UID and b.C_CardNum = '{0}' and b.L_UID <> {1}", strCard, UserID);
                byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, iUserCard b", 3, wq,
                            "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                            "a.L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, d_blacklist.Length, l_blacklist,
                            "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    // 카드번호 중복
                    string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    string strUserID = BitConverter.ToInt32(d_id, 0).ToString();

                    if (d_name[0] == 0) strName = Global.NONE_DEFINED;

                    if (SystemConfig.ServerConfig.Gerneral.blacklist == 1 && BitConverter.ToInt32(d_blacklist, 0) == 1)
                    {
                        strMsg = string.Format("Blacklist Info(ID: {0}, Name: {1}, CARD: {2})",
                            strUserID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'),
                            strName,
                            strCard);
                        strMsg = strMsg + string.Format("(ID:{0},Name:{1},CARD:{2})", strUserID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName, strCard);
                        strMsg = "\n" + strMsg;
                        strMsg = "Blacklisted Card!!!" + strMsg;
                    }
                    else
                    {
                        strMsg = string.Format("[CARD={0},USER={1}:{2}] This card number in use already", strCard, strUserID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName);
                    }
                    MessageBox.Show(strMsg);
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

        private bool CheckFillFingerPrint()
        {
            // 인증 수단 지문 관련없음 ==> 통과
            if (!chkFP.Checked) return true;

            // 지문 등록 갯수 안채움 && 유사지문 허용 ==> 통과
            if (SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye == 0
                && SystemConfig.ServerConfig.FingerPrint.regSameFp == 1) return true;
            
            if (m_curFIR.TextFIR == null)
            {
                // 지문 등록 갯수 안채 && 지문 입력 없음 ==> FALSE
                if (SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye == 1)
                    return false;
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
                        MessageBox.Show("You have not enrolled te required No. of fingerprints");
                        return false;
                    }
                }

                // 동일 손가락 등록유무 체크
                if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0) 
                {
                    if (IsSameFingerInFIR(exportData, templateType)) 
                        return false;
                }

                //UCBioAPI_FreeExportData(&ExportData);
            }

            return true;
        }

        private bool CheckSelectedAuthType()
        {
            int nCheckCount = 0;
            if (chkFP.Checked) nCheckCount++;
            if (chkPw.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            if (chkFace.Checked) nCheckCount++;

            if (nCheckCount >= 3 && chkPw.Checked && cbbAuthCombination.SelectedIndex == 0)
            {
                MessageBox.Show("OR conditions are only two possible combinations of passwords");
                return false;
            }
            else if (nCheckCount >= 4)
            {
                MessageBox.Show("Certification means that you can select only up to three.");
                return false;
            }
            else if (nCheckCount == 1 && cbbAuthCombination.SelectedIndex == 1)
            {
                MessageBox.Show("Please set up a means of authentication combined 'OR'");
                return false;
            }

            return true;
        }

        private void chkAuthType_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkBox = (CheckBox)sender;

            int nCheckCount = 0;
            if (chkFP.Checked) nCheckCount++;
            if (chkPw.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            if (chkFace.Checked) nCheckCount++;

            if (nCheckCount >= 3 && chkPw.Checked && cbbAuthCombination.SelectedIndex == 0)
            {
                MessageBox.Show("OR conditions are only two possible combinations");
                chkBox.Checked = !chkBox.Checked;
                return;
            }
            else if (nCheckCount >= 4)
            {
                MessageBox.Show("Certification means that you can select only up to three.");
                chkBox.Checked = !chkBox.Checked;
                return;
            }

            if (chkBox.Text == "FingerPrint")
            {
                grbFP.Enabled = chkFP.Checked;
                //EnableFP(chkFP.Checked);

            }
            else if (chkBox.Text == "PIN") // Pw
            {
                grbPw.Enabled = chkPw.Checked;
                //EnablePW(chkPw.Checked);
            }
            else if (chkBox.Text == "Card") // Card
            {
                grbCard.Enabled = chkCard.Checked;
                //EnableCard(chkCard.Checked);
            }
            else if (chkBox.Text == "Face") // Face
            {
                grbFace.Enabled = chkFace.Checked;
                //EnableFace(chkFace.Checked);
            }
            //else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY)) // Mobile Key
            //{
            //    expando_mobileKey.Collapsed = !chkMobileKey.Checked;
            //    EnableMobileKey(chkMobileKey.Checked);
            //}
            if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_IRIS))
            { }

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
                        str = "WARNING!! Duplicate fingerprints were enrolled.!!!";
                        str += "\r\n";
                        str += "[";
                        str += Common.GetFingerName(ExportData.FingerInfo[i].FingerID);
                        str += " , ";
                        str += Common.GetFingerName(ExportData.FingerInfo[j].FingerID);
                        str += "]";
                        MessageBox.Show(str);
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

        private void AddFastSerachEngine(int uid, int iswidechar, string textfir)
        {
            if (string.IsNullOrEmpty(textfir))
            {
                if (Global.BioAPI_fastSearch != null)
                    Global.BioAPI_fastSearch.RemoveUser((uint)uid);
            }
            else
            {
                UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                tFir.IsWideChar = iswidechar == 0 ? false : true;
                tFir.TextFIR = textfir;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFir.InputFIR.TextFIR = tFir;
                UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);

                // 지문 정보 읽어서 리스트 추가하자(유사지문 체크위해 로그온 사용자 범위아니라도 모두 추가함)
                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                {
                    Global.BioAPI_fastSearch.RemoveUser((uint)uid);
                    UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                    Global.BioAPI_fastSearch.AddFIR(inFir, (uint)uid, out sampleInfo);
                }
            }
        }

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
                    MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_ID));
                    // 관련 자료들 모두 삭제
                    str = string.Format("where L_Id = {0}", UserID);
                    SocketManager.UDBClient.dbRecordDelete("tEmploye", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserFinger", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserCard", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserPicture", str);
                    SocketManager.UDBClient.dbRecordDelete("iUserFace", str);
                    //SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", str);
                    return;
                }
            }
            if (employee == null)
                MessageBox.Show("There is no information to tEmploye database.");

            txtUserID.Text = UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            //txtUserName.Text = user.Name;
            //if (user.RegDate.Trim().Length == 14)
            //    dtRegDate.Value = new DateTime(int.Parse(user.RegDate.Remove(4)), int.Parse(user.RegDate.Remove(0, 4).Remove(2)), int.Parse(user.RegDate.Remove(0, 6).Remove(2)), int.Parse(user.RegDate.Remove(0, 8).Remove(2)), int.Parse(user.RegDate.Remove(0, 10).Remove(2)), int.Parse(user.RegDate.Remove(0, 12)));
            //else
            //    dtRegDate.Value = DateTime.Now;

            //m_szOriginRemotePwd = user.RemotePW;

            //txtUnique.Text = user.Unique;


            //m_strOldAccessGroup = user.AccessGroup; // 권한 밖의 출입그룹 지정자의 정보변경시 이전 출입그룹을 그대로 지정해주기 위해 이전코드 보관함.
            txtTInputPwd.Text = txtTConfirmPwd.Text = user.Password;
            //cbbPeriodLimitType.SelectedIndex = user.OptDateLimit;
            //txtRInputPwd.Text = txtRConfirmPwd.Text = user.RemotePW;

            //chkLoginLock.Checked = Convert.ToBoolean(user.LogonLocked);

            //if (user.DateLimit.Trim().Length == 16)
            //{
            //    dtLimitStart.Value = new DateTime(int.Parse(user.DateLimit.Remove(4)), int.Parse(user.DateLimit.Remove(0, 4).Remove(2)), int.Parse(user.DateLimit.Remove(0, 6).Remove(2)));
            //    dtLimitEnd.Value = new DateTime(int.Parse(user.DateLimit.Remove(0, 8).Remove(4)), int.Parse(user.DateLimit.Remove(0, 12).Remove(2)), int.Parse(user.DateLimit.Remove(0, 14)));
            //}
            //else
            //{
            //    dtLimitStart.Value = DateTime.Now;
            //    dtLimitEnd.Value = DateTime.Now;
            //}

            //cbbBranch.SelectedIndex = cbbBranch.FindString(string.IsNullOrEmpty(employee.Office) ? Global.NONE_DEFINED : employee.Office);
            //if (cbbBranch.SelectedIndex < 0) cbbBranch.SelectedIndex = 0;
            //cbbDept.SelectedIndex = cbbDept.FindString(string.IsNullOrEmpty(employee.Post) ? Global.NONE_DEFINED : employee.Post);
            //if (cbbDept.SelectedIndex < 0) cbbDept.SelectedIndex = 0;
            //cbbPosition.SelectedIndex = cbbPosition.FindString(string.IsNullOrEmpty(employee.Staff) ? Global.NONE_DEFINED : employee.Staff);
            //if (cbbPosition.SelectedIndex < 0) cbbPosition.SelectedIndex = 0;
            //cbbAuthority.SelectedIndex = cbbAuthority.FindString(string.IsNullOrEmpty(employee.Authority) ? Global.NONE_DEFINED : employee.Authority);
            //if (cbbAuthority.SelectedIndex < 0) cbbAuthority.SelectedIndex = 0;
            //cbbAccGroup.SelectedIndex = cbbAccGroup.FindString(string.IsNullOrEmpty(user.AccessGroup) ? Global.NONE_DEFINED : user.AccessGroup);
            //if (cbbAccGroup.SelectedIndex < 0) cbbAccGroup.SelectedIndex = 0;
            //cbbTna.SelectedIndex = cbbTna.FindString(string.IsNullOrEmpty(employee.Work) ? Global.NONE_DEFINED : employee.Work);
            //if (cbbTna.SelectedIndex < 0) cbbTna.SelectedIndex = 0;
            //cbbMeal.SelectedIndex = cbbMeal.FindString(string.IsNullOrEmpty(employee.Meal) ? Global.NONE_DEFINED : employee.Meal);
            //if (cbbMeal.SelectedIndex < 0) cbbMeal.SelectedIndex = 0;
            //cbbPay.SelectedIndex = cbbPay.FindString(string.IsNullOrEmpty(employee.Money) ? Global.NONE_DEFINED : employee.Money);
            //if (cbbPay.SelectedIndex < 0) cbbPay.SelectedIndex = 0;
            //txtTel.Text = employee.Phone;
            //txtEmail.Text = employee.Email;
            //txtAddress.Text = employee.Address;
            //txtEtc.Text = employee.Remark;
            //cbbLocation.SelectedIndex = user.PassbackStatus.Length > 0 ? cbbLocation.FindString(user.PassbackStatus) : cbbLocation.FindString(Global.NONE_DEFINED);
            //txtNotice.Text = user.Notice;
            //chkNotice.Checked = Convert.ToBoolean(user.IsNotice);
            //chkExceptPassback.Checked = Convert.ToBoolean(user.ExceptPassback);
            //txtUserMsg.Text = user.UserMessage;


            //chkPartition1.Checked = (user.Partition & 1) == 0 ? false : true;
            //chkPartition2.Checked = (user.Partition & 2) == 0 ? false : true;
            //chkPartition3.Checked = (user.Partition & 4) == 0 ? false : true;
            //chkPartition4.Checked = (user.Partition & 8) == 0 ? false : true;

            //m_szOriginRemotePwd = user.RemotePW;


            byte[] auth_ex = new byte[2];
            Common.memcpy(auth_ex, 0, user.AuthValue);

            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte(auth_ex[0]);
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up_ex.SetByte(auth_ex[1]);

            chkFP.Checked = up.finger;
            //chkFPCard.Checked = up.fpcard;
            chkPw.Checked = up.password;
            chkCard.Checked = up.card;
            chkFace.Checked = up_ex.face;
            //chkMobileKey.Checked = up_ex.mobilekey;
            //chkIRIS.Checked = up_ex.iris;
            cbbAuthCombination.SelectedIndex = up.operation ? 1 : 0;

            //if (chkFPCard.Checked)
            //{
            //    chkFP.Checked = false;
            //    chkPw.Checked = false;
            //    chkCard.Checked = false;
            //    chkFace.Checked = false;
            //    chkMobileKey.Checked = false;
            //    chkFP.Enabled = false;
            //    chkPw.Enabled = false;
            //    chkCard.Enabled = false;
            //    chkFace.Enabled = false;
            //    chkMobileKey.Enabled = false;

            //    EnableFP(chkFP.Checked);
            //    EnablePW(chkPw.Checked);
            //    EnableCard(chkCard.Checked);
            //    EnableFace(chkFace.Checked);
            //    EnableMobileKey(chkMobileKey.Checked);
            //}


            // 카드 정보
            //if (SystemConfig.UserCardInfo != null)
            //{
            //    UserCard[] usrCardArr = SystemConfig.UserCardInfo.GetUserCardList(UserID).ToArray();
            //    for (int ucidx = 0; ucidx < usrCardArr.Length; ucidx++)
            //    {
            //        lsbCard.Items.Add(usrCardArr[ucidx].CardNum);
            //    }
            //}
            List<UserCard> usrCardList = dbFunc.GetUserCard(UserID);
            foreach (UserCard item in usrCardList)
            {
                lsbCard.Items.Add(item.CardNum);
            }

            // 지문 데이타 처리            
            UserFinger usrFinger = dbFunc.GetUserFinger(UserID);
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
                    Bitmap nimg = new Bitmap(ms);
                    picUserPicture.Image = nimg;
                }

            }

            // 얼굴 정보
            btnRegFace.Enabled = true;
            btnAddFace.Enabled = false;
            btnDeleteFace.Enabled = false;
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

                d_faceA = (byte[])usrFace.Face.Clone();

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




            ////권한 제한 정보 얻기
            //if (lstUseAG == null)
            //    lstUseAG = new List<CodeName>();
            //else
            //    lstUseAG.Clear();
            //if (SystemConfig.ServerConfig.Gerneral.adminRestrict == 1)
            //{
            //    str = string.Format("where L_UId = {0}", UserID);
            //    byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1]; byte[] l_code = new byte[4];
            //    byte retVal;
            //    try
            //    {
            //        retVal = SocketManager.UDBClient.dbFetchRead("iAdminRestrict", 1, str,
            //         "C_AccessGroup", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, l_code);
            //        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //        {
            //            retVal = SocketManager.UDBClient.dbFetchGet();
            //            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //            {
            //                CodeName cn = new CodeName();
            //                cn.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
            //                lstUseAG.Add(cn);
            //            }
            //        }
            //        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            //        {
            //            MessageBox.Show("[FR:iAdminRestrict] Fail to Refresh Employe.!!!");
            //        }
            //    }
            //    finally
            //    {
            //        retVal = SocketManager.UDBClient.dbFetchEnd();
            //    }
            //}

            //// 설정에 따른 변경값 적용
            //SelchangeCbOptDateLimit();
            //EnableAccessMeasure();


            //// Mobile Key     
            //dtpMobile_Start.Enabled = true;
            //dtpMobile_End.Enabled = false;
            //UserMobileKey usrImkey = dbFunc.GetUserMobileKey(UserID);

            //if (usrImkey != null)
            //{
            //    chkimmediatelyIssue.Checked = usrImkey.NowIssue == 1 ? true : false;
            //    if (string.IsNullOrEmpty(usrImkey.period))
            //    {
            //        dtpMobile_Start.Value = DateTime.Now;
            //        dtpMobile_End.Value = DateTime.Now.AddDays(365);
            //    }
            //    else
            //    {
            //        dtpMobile_Start.Value = new DateTime(int.Parse(usrImkey.period.Substring(0, 4)), int.Parse(usrImkey.period.Substring(4, 2)), int.Parse(usrImkey.period.Substring(6, 2))); //,
            //        dtpMobile_End.Value = new DateTime(int.Parse(usrImkey.period.Substring(12, 4)), int.Parse(usrImkey.period.Substring(16, 2)), int.Parse(usrImkey.period.Substring(18, 2)));//,
            //    }

            //    Common.memcpy(d_uuid, 0, usrImkey.UUID, 0, SIZE.UUID);
            //    d_keyno = usrImkey.KeyNo;

            //    txtMobile_CountryCode.Text = usrImkey.CountryCode;
            //    txtMobile_PhoneNumber.Text = usrImkey.MobilePhone;

            //    if (usrImkey.UUID == null || string.IsNullOrEmpty(Common.GetString(usrImkey.UUID)))
            //    {
            //        dtpMobile_Start.Enabled = true;
            //        dtpMobile_End.Enabled = false;
            //        txtMobile_CountryCode.Enabled = true;
            //        txtMobile_PhoneNumber.Enabled = true;
            //        chkimmediatelyIssue.Enabled = true;
            //    }
            //    else
            //    {
            //        dtpMobile_Start.Enabled = false;
            //        dtpMobile_End.Enabled = false;
            //        txtMobile_CountryCode.Enabled = false;
            //        txtMobile_PhoneNumber.Enabled = false;
            //        chkimmediatelyIssue.Enabled = false;
            //    }
            //}
            //else
            //{
            //    dtpMobile_Start.Enabled = true;
            //    dtpMobile_End.Enabled = false;
            //    txtMobile_CountryCode.Enabled = true;
            //    txtMobile_PhoneNumber.Enabled = true;
            //    chkimmediatelyIssue.Enabled = true;

            //    dtpMobile_Start.Value = DateTime.Now;
            //    dtpMobile_End.Value = DateTime.Now.AddDays(365);
            //}

            //if (chkMobileKey.Checked)
            //    GetMobileKeyStatus();

            // VOIP 세팅
            //if (user.UserVoip != null)
            //{
            //    d_voipused = user.UserVoip.Voipused;
            //    d_dooropen = user.UserVoip.Dooropen;
            //    d_autoanswer = user.UserVoip.Autoanswer;
            //    d_enablemeta1 = user.UserVoip.EnableMeta1;
            //    d_ringcount1 = user.UserVoip.Ringcount1;
            //    d_loginid1 = user.UserVoip.Loginid1 == null ? "" : user.UserVoip.Loginid1;
            //    d_sipaddr1 = user.UserVoip.Sipaddr1 == null ? "" : user.UserVoip.Sipaddr1;
            //    d_enablemeta2 = user.UserVoip.EnableMeta2;
            //    d_ringcount2 = user.UserVoip.Ringcount2;
            //    d_loginid2 = user.UserVoip.Loginid2 == null ? "" : user.UserVoip.Loginid2;
            //    d_sipaddr2 = user.UserVoip.Sipaddr2 == null ? "" : user.UserVoip.Sipaddr2;
            //}

        }


        private void GetDataFromView()
        {
            d_id = UserID;
            d_name = txtUserName.Text;
            d_password = txtTInputPwd.Text;
            d_remotepwd = "";
            d_unique = UserUnique.PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            d_type = Global.USER_EMPLOYE;

            d_logonlocked = 0;

            d_optdatelimit = 0;
            d_datelimit = DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("yyyyMMdd");
            d_regdate = DateTime.Now.ToString("yyyyMMddHHmmss");
            d_office = Global.NONE_DEFINED;
            d_post = Global.NONE_DEFINED;
            d_staff = Global.NONE_DEFINED;

            if (chkAdminUser.Checked)
                d_authority = "2000";
            else
                d_authority = Global.NONE_DEFINED;

            // 관리권한 밖의 출입그룹으로 이미 지정된 경우 Combo에서 선택되지 않고 넘어옴 ==> 이전값 그대로 유지시켜 줌
            d_accessgroup = Global.NONE_DEFINED;

            d_work = Global.NONE_DEFINED;
            d_meal = Global.NONE_DEFINED;
            d_money = Global.NONE_DEFINED;
            d_phone = "";
            d_email = "";
            d_address = "";
            d_remark = "";
            d_notice = "";
            d_passbackstatus = Global.NONE_DEFINED;
            d_usermsg = "";

            d_identify = chkIdentify.Checked ? 1 : 0;
            d_Face1toN = chkFaceIndentify.Checked ? 1 : 0;
            d_isnotice = 0;
            d_verifylevel = string.IsNullOrEmpty(cbbVerifyLevel.Text) ? 0 : Convert.ToInt32(cbbVerifyLevel.Text.Remove(1));
            d_accesstype = 0;

            //인증수단 확장
            byte[] dataBuff = new byte[2];
            USER_PROPERTY up = new USER_PROPERTY();
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up.identify = d_identify == 0 ? false : true;
            up.operation = cbbAuthCombination.SelectedIndex == 0 ? false : true;
            up.card = chkCard.Checked;
            up.password = chkPw.Checked;
            up.finger = true;
            up_ex.face = chkFace.Checked;
            dataBuff[0] = up.GetByte();
            dataBuff[1] = up_ex.GetByte();
            d_AuthValue = dataBuff[0] << 0;
            d_AuthValue += dataBuff[1] << 8;

            d_blacklist = 0;
            d_exceptpassback = 0;
            d_Partition = 0;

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
                    MessageBox.Show("Standard for fingerprint's data length exceeded");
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
                    l_picture = 0;
                    MessageBox.Show("Standard for picture's data size exceeded");
                }
            }
            else
            {
                l_picture = 0;
            }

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

        private void chkIdentify_CheckedChanged(object sender, EventArgs e)
        {
            m_ChangedFinger = true;
        }

        private void btnReadCard_Click(object sender, EventArgs e)
        {
            log.Debug("Read Card");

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
                    log.Debug("FPCard ==> Process as default");
                }
                else // 데이타 카드 중 MAD카드도 기본 시리얼로 처리
                {
                    log.Debug("Data cards, the MAD card also performs basic serial");

                    if (nReadtype == 2)
                    {
                        serialType = 0; // MAD 카드 ==> 기본으로 처리
                        log.Debug("MAD Card ==> Process as default");
                    }
                }
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                serialType = 0; // 없음 ==> 기본으로 처리
                log.Debug("No Cardinfo ==> Process as default");
            }
            else // RSP_ERROR
            {
                MessageBox.Show("[R:iCardInfo] Fail to Read Card");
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
                BSPErrorMsg("Failed to Initialize the Fingerprint Scanner", err);
                return;
            }

            if ((err = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO)) != UCBioAPI.Error.NONE)
            {
                BSPErrorMsg("Failed to Initialize the Fingerprint Scanner", err);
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
                    log.Debug("Data card ==> Read data according to layout code");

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
                                    log.Debug(string.Format("buff:{0}, buff Len:{1},, nStart:{2}, nLength:{3}", Common.GetString(buff), buff.Length, nStart, nLength));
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
                            MessageBox.Show("[FR:iCardLayout] Fail to Read Card");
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
                    log.Debug("General serial or fingerprint card ==> Serial number read");

                    byte[] buff = new byte[SIZE.CARDNUM];
                    byte bLen = 0;

                    err = smartCard.ReadSerial(out buff);
                    if (err != UCBioAPI.Error.NONE)
                        err = smartCard.ReadSerial(out buff);

                    if (err == UCBioAPI.Error.NONE)
                    {
                        log.Debug("Normal processing");
                        if (buff == null || buff.Length == 0)
                        {
                            log.Debug("Card serial buff is null or empty");
                        }
                        else
                        {
                            log.Debug(string.Format("Card serial buff , Len:{0}", buff.Length));
                        }

                        // 정상 처리
                        byte[] sCardNum = new byte[SIZE.CARDNUM];
                        if (DeviceID == UCBioAPI.Type.DEVICE_NAME.FOH02RF || DeviceID == UCBioAPI.Type.DEVICE_NAME.FOH02RF_W || DeviceID == UCBioAPI.Type.DEVICE_NAME.FOH02CRF)  // RF 카드리더기
                        {
                            if (serialType == 0)
                            {
                                serialType = 3; // RF 기본 지정 ==> 3,5 Decimal
                                log.Debug("RF Default assignment ==> 3,5 Decimal");
                            }
                        }
                        else // SC 카드리더기
                        {
                            if (serialType == 0)
                            {
                                serialType = 1; // SC 기본 지정 ==> 8자리 HEX String
                                log.Debug("SC Default assignment ==> 8 HEX String");
                            }
                        }

                        if (serialType == 1) // Hex String
                        {
                            log.Debug("SerialType : Hex String");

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
                                Common.HexToStr(sCardNum, buff, (byte)buff.Length);
                                bLen = (byte)buff.Length;
                            }
                            txtCardNumber.Text = Common.GetString(sCardNum, 0, SIZE.CARDNUM);
                        }
                        else if (serialType == 2) // Decimal String
                        {
                            log.Debug("SerialType : Decimal String");
                            if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                            {
                                byte[] temp = new byte[SIZE.CARDNUM];

                                for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                                {
                                    temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                                }
                                //HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
                                int valSerial = Common.HexToVal(temp, SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum);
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
                                int valSerial = Common.HexToVal(buff, idxStart, bLen);
                                txtCardNumber.Text = string.Format("{0:d10}", valSerial);
                            }
                        }
                        else if (serialType == 3) // 3,5 Decimal
                        {
                            log.Debug("SerialType : 3,5 Decimal");
                            log.Debug(string.Format("buff[2]:{0}, buff[3]:{1}, buff[4]:{2}", buff[2], buff[3], buff[4]));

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
                        MessageBox.Show("Please check the card reader");
                        txtCardNumber.Text = "";
                    }
                    else if (err == UCBioAPI.Error.FUNCTION_FAIL)
                    {
                        // 시간 초과
                        MessageBox.Show("Please read the card again");
                        txtCardNumber.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Card Reading Timeout.. Try Again!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 기타 에러 상황
                        //BSPErrorMsg("Failed to get Card Serial Number!", err);
                        txtCardNumber.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Common.ExtractExceptionMsg(ex));
            }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }

        private void btnAddCard_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCardNumber.Text))
            {
                MessageBox.Show("Please read the card No or scan it directly");
                return;
            }
            if (lsbCard.FindStringExact(txtCardNumber.Text, 0) >= 0)
            {
                MessageBox.Show("The card's number already exists");
                return;
            }
            if (lsbCard.Items.Count >= Global.MAX_REG_CARD)
            {
                MessageBox.Show("You have exceeded the Max. No. of Card Registrations (Max : 5)");
                return;
            }

            lsbCard.Items.Add(txtCardNumber.Text);
            txtCardNumber.Text = "";
        }

        private void btnDelCard_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCardNumber.Text))
            {
                MessageBox.Show("Please read the card No or scan it directly");
                return;
            }
            if (lsbCard.FindStringExact(txtCardNumber.Text, 0) < 0)
            {
                MessageBox.Show("There is a card number conflict");
                return;
            }

            lsbCard.Items.Remove(txtCardNumber.Text);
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
                picUserPicture.Image = newImage;
                fs.Close();
            }
        }

        private void btnDeletePicture_Click(object sender, EventArgs e)
        {
            picUserPicture.Image = null;
        }

        private void chkFaceIndentify_CheckedChanged(object sender, EventArgs e)
        {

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

                    //UserFace uf = SystemConfig.UserFaceInfo.GetUserFace(UserID);
                    DBFunction dbFunc = new DBFunction();
                    UserFace usrFace = dbFunc.GetUserFace(UserID);
                    Common.memcpy(d_faceA, 0, usrFace.Face, 0, usrFace.Face.Length);
                    Common.memcpy(d_faceA, l_faceA, dlg.m_pFaceData, 12, dlg.m_faceLen - 12);
                    l_faceA += dlg.m_faceLen - 12;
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
        }

        private void chkFP_CheckedChanged(object sender, EventArgs e)
        {
            grbFP.Enabled = chkFP.Checked;
        }

        private void chkCard_CheckedChanged(object sender, EventArgs e)
        {
            grbCard.Enabled = chkCard.Checked;
        }

        private void chkPw_CheckedChanged(object sender, EventArgs e)
        {
            grbPw.Enabled = chkPw.Checked;
        }

        private void chkFace_CheckedChanged(object sender, EventArgs e)
        {
            grbFace.Enabled = chkFace.Checked;
        }

        private void chkAdminUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAdminUser.Checked)
            {
                chkPw.Checked = true;
            }
            else
            {
                chkPw.Checked = false;
            }
        }

        private void RegUserFm_Paint(object sender, PaintEventArgs e)
        {
            //using (Pen p = new Pen(Color.FromArgb(150, 150, 150), 1))
            //{
            //    e.Graphics.DrawLine(p, 0, 0, 0, this.Height);
            //    e.Graphics.DrawLine(p, this.Width - 1, 0, this.Width - 1, this.Height);
            //    e.Graphics.DrawLine(p, 0, this.Height - 1, this.Width, this.Height - 1);
            //}


        }

        private void pnlTop_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);
        }

        private void pnlTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }
        }

        private void RegUserFm_Resize(object sender, EventArgs e)
        {
            //int nX = (this.Width / 2) - (picLogo.Width / 2);
            //picLogo.Location = new Point(nX, 8);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            User usr = m_dbFunc.GetUser(UserID);

            if (usr == null)
            {
                Regist();
                m_Type = 1;
            }
            else
            {
                Modify();

            }
        }

        private void lsbCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbCard.SelectedItems.Count > 0)
                txtCardNumber.Text = lsbCard.SelectedItems[0].ToString();
        }



    }
}
