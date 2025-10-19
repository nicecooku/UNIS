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
using UNIONCOMM.SDK.UCBioBSP;
using unis.socket;
using unis.socket.client;
using unis.common.file_IO;
using System.Threading;

namespace unis.presentation.view
{
#if _UNIS_BASIC
    public partial class FindUserFm : BasicStyle3Fm_Basic
#else
    public partial class FindUserFm : BasicStyle3Fm
#endif
    {
        public delegate void FindUserDelegate(int id, int page);
        public delegate bool SearchUserDelegate(int id);

        public event SearchUserDelegate onFind;
        public event FindUserDelegate onClick;
        public event FindUserDelegate onDoubleClick;

        private int m_nUserType;
        private int m_nBlacklist;
        private int m_PageRowCount;
        //public ListView.ListViewItemCollection ListViewItems { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">0:USER_EMPLOYE, 1:USER_VISITOR</param>
        public FindUserFm(int type, int row = 0)
        {
            InitializeComponent();
            //InitControlText();

            if (type == Global.USER_BLACKLIST)
                m_nBlacklist = 0;
            //else
                m_nUserType = type;
            m_PageRowCount = row;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SEARCH_USER);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_FIND_USER);

            btnReadCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDREADING);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            lblFindContents.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINDCONTENTS);
            grbOption.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINDOPTION);
            chkUpperLopper.Text = MultiLanguage.GetText(MultiLanUnique.TDC_UPLOPPER);
            chkFullChar.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FULLCHAR);
            //GetDlgItem(IDC_BT_CARD_READ).Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDREADING));
            //GetDlgItem(IDC_BT_SEARCH_CARD).Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_CARD));
            //GetDlgItem(IDC_BT_SEARCH_FP).Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_FP));

            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_card.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDSERIAL);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS); // 사원, 방문객, 블랙리스트

            cbbClass.Items.Clear();
            cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ID));
            cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME));
            cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID));
            cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CARD));

            if (SystemConfig.ServerConfig.FingerPrint.FindUserByFP == 1)
                cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FP));
        }

        public override void InitFont()
        {
            base.InitFont();

            btnFind.Font = Font;
            btnReadCard.Font = Font;
            btnClose.Font = Font;
        }

        private void FindUserFm_Load(object sender, EventArgs e)
        {
            //if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == false)
            //{
            //    // 강제로 FastSearchEngine을 사용토록 함
            //    popup.AlarmMsgPopupFm.Show("강제로 FastSearchEngine을 사용토록 합니다.");
            //    SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;
            //    Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
            //    uint err = Global.BioAPI_fastSearch.InitEngine();
            //    if (err == UCBioAPI.Error.NONE)
            //    {
            //        SystemConfig.ServerConfig.FingerPrint.InitFastSearch = true;
            //    }
            //    else
            //    {
            //        MessageBoxEx.Show(string.Format("Failed to initialize FastSearch Engine! (Error:{0})", err));
            //        SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
            //    }
            //    if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch)
            //    {
            //        DBFunction dbFunc = new DBFunction();
            //        List<UserFinger> usrFinger = dbFunc.GetUserFingerList();
            //        Thread fingerThread = new Thread(new ThreadStart(delegate()
            //        {
            //            Common.CreateFastSearchData(usrFinger.ToArray());
            //        }));
            //        fingerThread.Start();
            //    }


            //    SystemConfig.ServerConfig.FingerPrint.InitFastSearch = true;
            //}

            cbbClass.SelectedIndex = 1;

            FileManager fileMgr = new FileManager();
            string strLatest = fileMgr.ReadToEnd(string.Format(@"{0}\config\FindUsrLatestFindStr.dat", Global.StartupPath));
            if (!string.IsNullOrEmpty(strLatest))
            {
                string[] strLatestArr = strLatest.Split(',');
                for (int i = 0; i < strLatestArr.Length; i++)
                {
                    if (!string.IsNullOrEmpty(strLatestArr[i]))
                        cbbFind.Items.Add(strLatestArr[i]);
                }
            }
        }

        private void cbbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbFind.Enabled = true;
            lsvFind.Items.Clear();
            btnReadCard.Visible = false;

            if (cbbClass.SelectedIndex == 0) // ID
            {
                btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
                col_card.Width = 0;
            }
            else if (cbbClass.SelectedIndex == 1) // Name
            {
                btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
                col_card.Width = 0;
            }
            else if (cbbClass.SelectedIndex == 2) // Unique
            {
                btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
                col_card.Width = 0;
            }
            else if (cbbClass.SelectedIndex == 3) // Card
            {
                btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
                col_card.Width = 100;
                btnReadCard.Visible = true;
            }
            else if (cbbClass.SelectedIndex == 4) // FP
            {
                cbbFind.Enabled = false;
                btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_FP);
                col_card.Width = 0;
            }
        }
        private int GetPage(int idx)
        {
            int Page = idx / m_PageRowCount;
            if (idx % m_PageRowCount > 0)  Page++;
            return Page;
        }

        private void Find()
        {
            lsvFind.Items.Clear();

            if (string.IsNullOrEmpty(cbbFind.Text) && cbbClass.SelectedIndex != 3 && cbbClass.SelectedIndex != 4)
                return;

            int nIdx = 1; //페이지처리위해
            if (cbbClass.SelectedIndex == 0) // 아이디
            {
                bool isFind = false;

                foreach (User usr in SystemConfig.UserInfo.GetUsers(m_nUserType, m_nBlacklist))
                {
                    isFind = false;
                    if (chkFullChar.Checked)
                    {
                        if (usr.ID.ToString().Contains(cbbFind.Text))
                        {
                            isFind = true;
                        }
                    }
                    else
                    {
                        if (usr.ID.ToString().Contains(cbbFind.Text))
                        {
                            isFind = true;
                        }
                    }
                    if (isFind)
                    {
                        bool isAdd = true;
                        if (onFind != null)
                            isAdd = onFind(usr.ID);

                        if (isAdd)
                        {
                            ListViewItem lvi = new ListViewItem(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                            lvi.SubItems.Add(usr.Name);
                            lvi.SubItems.Add(usr.Unique);
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add(usr.Type == 0 ? MultiLanguage.GetText(MultiLanUnique.TDS_USER) : MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                            lvi.SubItems.Add(GetPage(nIdx).ToString());
                            lsvFind.Items.Add(lvi);
                        }
                    }
                    nIdx++;
                }
            }
            else if (cbbClass.SelectedIndex == 1) // 이름
            {
                bool isFind = false;
                foreach (User usr in SystemConfig.UserInfo.GetUsers(m_nUserType, m_nBlacklist))
                {
                    string strUsrName = usr.Name;
                    string strFind = cbbFind.Text;
                    if (!chkUpperLopper.Checked)
                    {
                        strUsrName = strUsrName.ToUpper();
                        strFind = strFind.ToUpper();
                    }

                    isFind = false;
                    if (chkFullChar.Checked)
                    {
                        if (strUsrName == strFind)
                            isFind = true;
                    }
                    else
                    {
                        if (strUsrName.Contains(strFind))
                            isFind = true;
                    }
                    if (isFind)
                    {
                        bool isAdd = true;
                        if (onFind != null)
                            isAdd = onFind(usr.ID);

                        if (isAdd)
                        {
                            ListViewItem lvi = new ListViewItem(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                            lvi.SubItems.Add(usr.Name);
                            lvi.SubItems.Add(usr.Unique);
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add(usr.Type == 0 ? MultiLanguage.GetText(MultiLanUnique.TDS_USER) : MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                            lvi.SubItems.Add(GetPage(nIdx).ToString());
                            lsvFind.Items.Add(lvi);
                        }
                    }
                    nIdx++;
                }
            }
            else if (cbbClass.SelectedIndex == 2) // 사원번호
            {
                bool isFind = false;
                foreach (User usr in SystemConfig.UserInfo.GetUsers(m_nUserType, m_nBlacklist))
                {
                    string strUsrUnique = usr.Unique;
                    string strFind = cbbFind.Text;
                    if (!chkUpperLopper.Checked)
                    {
                        strUsrUnique = strUsrUnique.ToUpper();
                        strFind = strFind.ToUpper();
                    }

                    isFind = false;
                    if (chkFullChar.Checked)
                    {
                        if (strUsrUnique == strFind)
                            isFind = true;
                    }
                    else
                    {
                        if (strUsrUnique.Contains(strFind))
                            isFind = true;
                    }
                    if (isFind)
                    {
                        bool isAdd = true;
                        if (onFind != null)
                            isAdd = onFind(usr.ID);

                        if (isAdd)
                        {
                            ListViewItem lvi = new ListViewItem(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                            lvi.SubItems.Add(usr.Name);
                            lvi.SubItems.Add(usr.Unique);
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add(usr.Type == 0 ? MultiLanguage.GetText(MultiLanUnique.TDS_USER) : MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                            lvi.SubItems.Add(GetPage(nIdx).ToString());
                            lsvFind.Items.Add(lvi);
                        }
                    }
                    nIdx++;
                }
            }
            else if (cbbClass.SelectedIndex == 3) // 카드번호
            {
                if (!string.IsNullOrEmpty(cbbFind.Text))
                    FindCardUser();
            }
            else if (cbbClass.SelectedIndex == 4) // 지문
            {
                try
                {
                    uint ret = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                    if (ret != UCBioAPI.Error.NONE)
                    {
                        MessageBoxEx.Show(string.Format("{0} (Error : 0x{1}x)", MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), ret));
                        return;
                    }

                    SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;

                    UCBioAPI.Type.HFIR CapturedFIR;
                    //UCBioAPI.Type.HFIR AuditData = new UCBioAPI.Type.HFIR();
                    //UCBioAPI.Type.WINDOW_OPTION WindowOption = new UCBioAPI.Type.WINDOW_OPTION();
                    ret = Global.ucBioAPI.Capture(UCBioAPI.Type.FIR_PURPOSE.VERIFY, out CapturedFIR, UCBioAPI.Type.TIMEOUT.DEFAULT, null, null);
                    if (ret == UCBioAPI.Error.NONE)
                    {
                        UCBioAPI.FastSearch.FP_INFO fpInfo;
                        UCBioAPI.FastSearch.CALLBACK_INFO_0 callbackInfo = new UCBioAPI.FastSearch.CALLBACK_INFO_0();
                        //UCBioAPI.FastSearch m_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                        uint err = Global.BioAPI_fastSearch.Identify(CapturedFIR, (uint)SystemConfig.ServerConfig.FingerPrint.levelSameFp, out fpInfo, callbackInfo);
                        if (err == UCBioAPI.Error.NONE)
                        {
                            User usr = SystemConfig.UserInfo.GetUser((int)fpInfo.ID);
                            if (m_nUserType == usr.Type)
                            {
                                bool isAdd = true;
                                if (onFind != null)
                                    isAdd = onFind(usr.ID);
                                if (isAdd)
                                {
                                    ListViewItem lvi = new ListViewItem(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                    lvi.SubItems.Add(usr.Name);
                                    lvi.SubItems.Add(usr.Unique);
                                    lvi.SubItems.Add(usr.Type == 0 ? MultiLanguage.GetText(MultiLanUnique.TDS_USER) : MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                                    lsvFind.Items.Add(lvi);
                                }
                            }
                        }
                    }
                    else if (ret == UCBioAPI.Error.FASTSEARCH_IDENTIFY_FAIL)
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));  // 조회결과 없음}
                    else
                        BSPErrorMsg("Failed to identify FastSearch !", ret);
                }
                catch (Exception ex)
                {
                    MessageBoxEx.Show(ex.Message);
                }
                finally
                {
                    Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                }
            }

            if (lsvFind.Items.Count <= 0)
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101));

            if (!cbbFind.Items.Contains(cbbFind.Text) && !string.IsNullOrEmpty(cbbFind.Text))
                cbbFind.Items.Insert(0, cbbFind.Text);

            FileManager fileMgr = new FileManager();
            string strLatestFind = "";
            for (int i = 0; i < cbbFind.Items.Count; i++)
            {
                if (i > 10) break;
                strLatestFind += cbbFind.Items[i];
                strLatestFind += ",";
            }
            fileMgr.Write(string.Format(@"{0}\config\FindUsrLatestFindStr.dat", Global.StartupPath), strLatestFind, System.IO.FileMode.Create);
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                Find();
            }
            catch (Exception ex) { MessageBoxEx.Show(ex.Message); }
        }

        private void btnReadCard_Click(object sender, EventArgs e)
        {
            ReadCardSerial();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FindCardUser()
        {
            lsvFind.Items.Clear();

            bool isFind = false;

            DBFunction dbFunc = new DBFunction();
            UserCards usrCards = dbFunc.GetUserCards();
            foreach (UserCard ucard in usrCards.GetUserCards())
            {
                string strUsrCard = ucard.CardNum;
                string strFind = cbbFind.Text;
                if (!chkUpperLopper.Checked) //카드는 대소문자 구분 안함
                {
                    //strUsrUnique = strUsrUnique.ToUpper();
                    strFind = strFind.ToUpper();
                }

                isFind = false;
                if (chkFullChar.Checked)
                {
                    if (strUsrCard == strFind)
                        isFind = true;
                }
                else
                {
                    if (strUsrCard.Contains(strFind))
                        isFind = true;
                }
                if (isFind)
                {
                    User usr = SystemConfig.UserInfo.GetUser(ucard.ID);
                    if (usr.Type != m_nUserType) continue;

                    bool isAdd = true;
                    if (onFind != null)
                        isAdd = onFind(usr.ID);
                    if (isAdd)
                    {
                        ListViewItem lvi = new ListViewItem(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                        lvi.SubItems.Add(usr.Name);
                        lvi.SubItems.Add(usr.Unique);
                        lvi.SubItems.Add(strUsrCard);
                        lvi.SubItems.Add(usr.Type == 0 ? MultiLanguage.GetText(MultiLanUnique.TDS_USER) : MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                        lsvFind.Items.Add(lvi);
                    }
                }
            }
        }

        private void ReadCardSerial()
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

            uint nNumDevice = 0;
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

            try
            {

                if ((err = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO)) != UCBioAPI.Error.NONE)
                {
                    BSPErrorMsg(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), err);
                    return;
                }

                cbbFind.Text = "Reading...";
                cbbFind.Refresh();

                cbbFind.Text = "";

                UNIONCOMM.SDK.UCBioBSP.UCBioAPI.SmartCard smartCard = new UCBioAPI.SmartCard(Global.ucBioAPI);

                if (nCardtype == 0 && nReadtype == 1) // 데이타 카드 ==> Layout 규약에 맞게 데이타 읽자
                {
                    // Card Reader Power On
                    err = smartCard.RFPowerOn();
                    if (err != UCBioAPI.Error.NONE)
                    {
                        BSPErrorMsg("Failed to ready Card Reader.!", err);
                        cbbFind.Text = "Read Error. !!!";
                        cbbFind.Refresh();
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
                                    cbbFind.Text += carddata;
                                }
                                else
                                {
                                    // 기타 에러 상황
                                    BSPErrorMsg("Failed to get Card Data!!!", err);
                                    cbbFind.Text = "";
                                }
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            MessageBoxEx.Show("[FR:iCardLayout] Fail to Read Card");
                            cbbFind.Text = "Read Error. !!!";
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
                            cbbFind.Text = Common.GetString(sCardNum, 0, SIZE.CARDNUM);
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
                                cbbFind.Text = string.Format("{0:D10)", valSerial);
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
                                cbbFind.Text = string.Format("(0:D10)", valSerial);
                            }
                        }
                        else if (serialType == 3) // 3,5 Decimal
                        {
                            //ushort sDecimal = 0;
                            //sDecimal = buff[3];
                            //sDecimal = (ushort)(sDecimal << 8 | buff[4]);
                            //cbbFind.Text = string.Format("{0:d3}{1:d5}", buff[2], sDecimal);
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
                                cbbFind.Text = string.Format("{0:d3}{1:d5}", temp[2], sDecimal);
                            }
                            else
                            {
                                sDecimal = buff[3];
                                sDecimal = (ushort)(sDecimal << 8 | buff[4]);
                                cbbFind.Text = string.Format("{0:d3}{1:d5}", buff[2], sDecimal);
                            }
                        }
                    }
                    else if (err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_DEVICE || err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_FIRMWARE)
                    {
                        // 장비 점검 
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_CARDREADER));
                        cbbFind.Text = "";
                    }
                    else if (err == UCBioAPI.Error.FUNCTION_FAIL)
                    {
                        // 시간 초과
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_TIMEOVER_CARDREAD));
                        cbbFind.Text = "";
                    }
                    else
                    {
                        // 기타 에러 상황
                        BSPErrorMsg("Failed to get Card Serial Number!", err);
                        cbbFind.Text = "";
                    }
                }
            }
            catch { }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }


        private void BSPErrorMsg(string szMsg, uint err)
        {
            string szFormat = string.Format("{0} (Error : 0x{1:x})", szMsg, err);
            MessageBoxEx.Show(szFormat);
        }

        private void lsvFind_MouseClick(object sender, MouseEventArgs e)
        {
            if (lsvFind.SelectedItems.Count < 1) return;
            onClick(Convert.ToInt32(lsvFind.SelectedItems[0].SubItems[0].Text), Convert.ToInt32(lsvFind.SelectedItems[0].SubItems[5].Text));
        }

        private void lsvFind_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvFind.SelectedItems.Count < 1) return;
            onDoubleClick(Convert.ToInt32(lsvFind.SelectedItems[0].SubItems[0].Text), Convert.ToInt32(lsvFind.SelectedItems[0].SubItems[5].Text));

        }

        private void txtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Find();
            }
        }






    }
}
