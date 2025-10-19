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
using UNIONCOMM.SDK.UCBioBSP;
using unis.common.converter;

namespace unis.presentation.view.employee
{
#if _UNIS_BASIC
    public partial class SearchAuthTypeFm : BasicStyle3Fm_Basic
#else
    public partial class SearchAuthTypeFm : BasicStyle3Fm
#endif
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public JOB JobType;
        List<string> m_strAuthArray;


        public SearchAuthTypeFm()
        {
            InitializeComponent();
        }

        private void SearchAuthTypeFm_Load(object sender, EventArgs e)
        {
            //InitControlText();

            m_strAuthArray = new List<string>();
            m_strAuthArray.Add(Global.AUTHTYPE_01_FP);
            m_strAuthArray.Add(Global.AUTHTYPE_02_FP_CARD);
            m_strAuthArray.Add(Global.AUTHTYPE_03_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_04_CD);
            m_strAuthArray.Add(Global.AUTHTYPE_05_CD_OR_FP);
            m_strAuthArray.Add(Global.AUTHTYPE_06_CD_AND_FP);
            m_strAuthArray.Add(Global.AUTHTYPE_07_CD_OR_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_08_CD_AND_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_09_ID_OR_CD_AND_FP);
            m_strAuthArray.Add(Global.AUTHTYPE_10_ID_OR_CD_AND_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_11_FP_AND_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_12_FP_OR_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_13_CD_AND_PW_AND_FP);

            m_strAuthArray.Add(Global.AUTHTYPE_14_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_15_FA_OR_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_16_CD_OR_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_17_FP_OR_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_18_CD_OR_FP_OR_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_19_CD_AND_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_20_ID_FA_OR_CD_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_21_FP_AND_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_22_FA_AND_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_23_CD_AND_FP_AND_FA);
            m_strAuthArray.Add(Global.AUTHTYPE_24_CD_AND_FA_AND_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_25_FP_AND_FA_AND_PW);
            m_strAuthArray.Add(Global.AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW);

        }

        public override void InitControlText()
        {
            base.InitControlText();

            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            //btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID_OR_NAME_UNIQUEID);

            if (JobType == JOB.CLASS_EMPLOYE)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SEARCH_METHOD_EMPLOYE);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_SEARCH_AUTHTYPE);

                col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                col_socialid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
                col_authType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
                col_authPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD);
                col_card.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CARD);
                col_fp.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FP);
                col_face.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FACE_COUNT);
                col_iris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS_COUNT);

                DisplayEmployeList();
            }
            else if (JobType == JOB.CLASS_VISITOR)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SEARCH_METHOD_VISITOR);
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_VISITOR_SEARCH_AUTHTYPE);

                col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                col_socialid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID);
                col_authType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
                col_authPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD);
                col_card.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CARD);
                col_fp.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FP);
                col_face.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FACE_COUNT);
                col_iris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS_COUNT);

                DisplayVisitorList();
            }

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void DisplayEmployeList()
        {
            // 2015.10.24 이재우. 메모리DB에서 모든 정보 로드하도록 수정함.
            lsvData.Items.Clear();

            string str = "";
            List<User> usrList = SystemConfig.UserInfo.GetUsers(0, 1);
            for (int i = 0; i < usrList.Count; i++)
            {
                ListViewItem lvi = new ListViewItem(usrList[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.SubItems.Add(usrList[i].Name);
                lvi.SubItems.Add(usrList[i].Unique);
                lvi.SubItems.Add(DataManager.GetAuthTypeFromAuthValue(usrList[i].AuthValue));
                if (usrList[i].Password.Length > 0) str = "Y";
                else str = "N";
                lvi.SubItems.Add(str);
                DBFunction dbFunc = new DBFunction();
                int nCardCount = dbFunc.GetUserCard(usrList[i].ID).Count; //SystemConfig.UserCardInfo.Count(usrList[i].ID);
                lvi.SubItems.Add(nCardCount.ToString());
                lvi.SubItems.Add(usrList[i].FingerCount.ToString());
                lvi.SubItems.Add(usrList[i].FaceCount.ToString());
                lvi.SubItems.Add(usrList[i].IrisCount.ToString());
                lvi.SubItems.Add("");
                lsvData.Items.Add(lvi);
                //lsvData.EnsureVisible(i); // 이거하면 속도 엄청 느려짐 ㅠㅠ
            }
            lsvData.SortColumn(0);
        }

        private void DisplayVisitorList()
        {
            // 2015.10.24 이재우. 메모리DB에서 모든 정보 로드하도록 수정함.
            lsvData.Items.Clear();

            string str = "";
            List<User> usrList = SystemConfig.UserInfo.GetUsers(1, 1);
            for (int i = 0; i < usrList.Count; i++)
            {
                ListViewItem lvi = new ListViewItem(usrList[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.SubItems.Add(usrList[i].Name);
                lvi.SubItems.Add(usrList[i].Unique);
                lvi.SubItems.Add(DataManager.GetAuthTypeFromAuthValue(usrList[i].AuthValue));
                if (usrList[i].Password.Length > 0) str = "Y";
                else str = "N";
                lvi.SubItems.Add(str);
                DBFunction dbFunc = new DBFunction();
                int nCardCount = dbFunc.GetUserCard(usrList[i].ID).Count;
                lvi.SubItems.Add(nCardCount.ToString());
                lvi.SubItems.Add(usrList[i].FingerCount.ToString());
                lvi.SubItems.Add(usrList[i].FaceCount.ToString());
                lvi.SubItems.Add(usrList[i].IrisCount.ToString());
                /*
                lvi.SubItems.Add("");
                lvi.SubItems.Add("");
                lvi.SubItems.Add("");
                lvi.SubItems.Add("");
                lvi.SubItems.Add("");
                */
                lvi.SubItems.Add("");
                lsvData.Items.Add(lvi);
            }
            lsvData.SortColumn(0);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (JobType == JOB.CLASS_EMPLOYE)
                DisplayEmployeList(); // 2015.10.24 이재우 수정함.
            else
                DisplayVisitorList(); // 2015.10.24 이재우 수정함.
            return;

            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);

            try
            {
                string strQ;
                byte retVal;
                //string strPwd;

                int uid;
                int nFpCount;
                int nCardCount;

                // 리스트의 모든 UID에 대한 인증수단 출력
                int nCount = lsvData.Items.Count;
                for (int idx = 0; idx < nCount; idx++)
                {
                    string str;

                    uid = Convert.ToInt32(lsvData.Items[idx].SubItems[0].Text);

                    // 비밀번호
                    User usr = SystemConfig.UserInfo.GetUser(uid);
                    if (usr != null)
                    {
                        //lsvData.Items[idx].SubItems[3].Text = usr.AccessType.ToString();
                        string strAuthValueString = DataManager.GetAuthTypeFromAuthValue(usr.AuthValue);
                        lsvData.Items[idx].SubItems[3].Text = strAuthValueString;
                        if (usr.Password.Length > 0) str = "Y";
                        else str = "N";
                        lsvData.Items[idx].SubItems[4].Text = str;
                    }
                    else
                    {
                        byte[] d_authType = new byte[4]; byte[] l_authType = new byte[4];
                        byte[] d_authValue = new byte[4]; byte[] l_authValue = new byte[4];
                        byte[] d_authPwd = new byte[SIZE.PASSWORD + 1]; byte[] l_authPwd = new byte[4];

                        Array.Clear(d_authType, 0, d_authType.Length);
                        Array.Clear(d_authPwd, 0, d_authPwd.Length);
                        strQ = string.Format("where L_ID = {0}", uid);
                        retVal = SocketManager.UDBClient.dbRecordRead("tUser", 3, strQ,
                                    "L_AccessType", UDBClient.DefColType.COL_LONG, d_authType, d_authType.Length, l_authType,
                                    "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authValue, d_authValue.Length, l_authValue,
                                    "C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, d_authPwd.Length, l_authPwd);
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            str = "Error";
                            lsvData.Items[idx].SubItems[3].Text = str;
                            lsvData.Items[idx].SubItems[4].Text = str;
                        }
                        else
                        {
                            string strAuthValueString = DataManager.GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authValue, 0));
                            lsvData.Items[idx].SubItems[3].Text = m_strAuthArray[BitConverter.ToInt32(d_authType, 0)];
                            if (BitConverter.ToInt32(l_authPwd, 0) > 0) str = "Y";
                            else str = "N";
                            lsvData.Items[idx].SubItems[4].Text = str;
                        }
                    }
                    
                    // 카드
                    DBFunction dbFunc = new DBFunction();
                    List<UserCard> usrCards = dbFunc.GetUserCard(uid); // SystemConfig.UserCardInfo.GetUserCardList(uid);
                    if (usrCards.Count > 0)
                    {
                        str = string.Format("{0}", usrCards.Count);
                        lsvData.Items[idx].SubItems[5].Text = str;
                    }
                    else
                    {
                        lsvData.Items[idx].SubItems[5].Text = "0";

                        //nCardCount = 0;
                        //byte[] d_card = new byte[SIZE.CARDNUM + 1]; byte[] l_card = new byte[4];
                        //strQ = string.Format("where L_UID = {0}", uid);
                        //retVal = SocketManager.UDBClient.dbFetchRead("iUserCard", 1, strQ,
                        //        "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card);
                        //while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        //{
                        //    //Array.Clear(d_card, 0, d_card.Length); Array.Clear(l_card, 0, l_card.Length);
                        //    retVal = SocketManager.UDBClient.dbFetchGet();
                        //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        //    {
                        //        if (BitConverter.ToInt32(d_card, 0) > 0) nCardCount++;
                        //    }
                        //}
                        //if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        //{
                        //    str = "Error";
                        //    lsvData.Items[idx].SubItems[5].Text = str;
                        //}
                        //else
                        //{
                        //    str = string.Format("{0}", nCardCount);
                        //    lsvData.Items[idx].SubItems[5].Text = str;
                        //}
                        //SocketManager.UDBClient.dbFetchEnd();
                    }

                    // 지문                    
                    UserFinger usrFinger = dbFunc.GetUserFinger(uid);
                    //UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(uid);

                    if (usrFinger != null)
                    {
                        nFpCount = 0;

                        UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                        tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                        tFir.TextFIR = usrFinger.strTextFIR;//Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                        UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                        inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                        inFir.InputFIR.TextFIR = tFir;
                        UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                        UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);

                        if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400) // UNION type (400)
                            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                        else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
                            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE500);
                        else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
                            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE600);
                        else  // 기본 UNION Type
                            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);

                        nFpCount = pExportData.FingerNum;

                        lsvData.Items[idx].SubItems[6].Text = nFpCount.ToString();
                    }
                    else
                    {
                        lsvData.Items[idx].SubItems[6].Text = "0";

                        //nFpCount = 0;
                        //byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
                        //byte[] d_wideChar = new byte[4]; byte[] l_wideChar = new byte[4];

                        //Array.Clear(d_textfir, 0, d_textfir.Length); Array.Clear(l_textfir, 0, l_textfir.Length);
                        //strQ = string.Format("where L_UID = {0}", uid);
                        //retVal = SocketManager.UDBClient.dbRecordRead("iUserFinger", 2, strQ,
                        //        "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_wideChar, 4, l_wideChar,
                        //        "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir);
                        //if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        //{
                        //    str = "Error";
                        //    lsvData.Items[idx].SubItems[6].Text = str;
                        //}
                        //else
                        //{
                        //    nFpCount = 0;
                        //    if (BitConverter.ToInt32(l_textfir, 0) > 0)
                        //    {
                        //        UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                        //        tFir.IsWideChar = BitConverter.ToInt32(d_wideChar, 0) == 0 ? false : true;
                        //        tFir.TextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                        //        UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                        //        inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                        //        inFir.InputFIR.TextFIR = tFir;
                        //        UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                        //        UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);

                        //        if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400) // UNION type (400)
                        //            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                        //        else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
                        //            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE500);
                        //        else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
                        //            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE600);
                        //        else  // 기본 UNION Type
                        //            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);

                        //        nFpCount = pExportData.FingerNum;
                        //    }

                        //    lsvData.Items[idx].SubItems[6].Text = nFpCount.ToString();
                        //}
                    }

                    // 얼굴 정보                    
                    //UserFace usrFace = SystemConfig.UserFaceInfo.GetUserFace(uid);                    
                    UserFace usrFace = dbFunc.GetUserFace(uid);
                    if (usrFace != null)
                    {
                        int pos = 0;
                        int FaceNumber = 0;
                        int TotalLen = 0;
                        int FaceType = 0;

                        // FACE_DATA 구조체 참고 
                        byte[] tempArr = new byte[4];
                        Common.memcpy(tempArr, 0, usrFace.Face, pos, 4); pos += 4; // total data length
                        TotalLen = BitConverter.ToInt32(tempArr, 0);
                        Common.memcpy(tempArr, 0, usrFace.Face, pos, 4); pos += 4; // Face Type skip
                        FaceType = BitConverter.ToInt32(tempArr, 0);
                        Common.memcpy(tempArr, 0, usrFace.Face, pos, 4); pos += 4;
                        FaceNumber = BitConverter.ToInt32(tempArr, 0);
                        lsvData.Items[idx].SubItems[7].Text = FaceNumber.ToString();
                    }
                    else
                    {
                        lsvData.Items[idx].SubItems[7].Text = "0";

                        //byte[] dwLen = new byte[4];
                        //byte[] d_Face = new byte[SIZE.FACE + 1]; byte[] l_Face = new byte[4];

                        //// 얼굴 데이터 가져오기
                        //try
                        //{
                        //    //UserFace usrFace = SystemConfig.UserFaceInfo.GetUserFace(uid);

                        //    string strQuery = string.Format("WHERE L_UID = {0}", uid);
                        //    byte dwError = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                        //          "B_Face", UDBClient.DefColType.COL_LVBINARY, d_Face, d_Face.Length, l_Face);

                        //    int dwFaceLen = BitConverter.ToInt32(l_Face, 0);
                        //    if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFaceLen > 0)
                        //    {
                        //        int pos = 0;
                        //        int FaceNumber = 0;
                        //        int TotalLen = 0;
                        //        int FaceType = 0;

                        //        // FACE_DATA 구조체 참고 
                        //        byte[] tempArr = new byte[4];
                        //        Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // total data length
                        //        TotalLen = BitConverter.ToInt32(tempArr, 0);
                        //        Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // Face Type skip
                        //        FaceType = BitConverter.ToInt32(tempArr, 0);
                        //        Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4;
                        //        FaceNumber = BitConverter.ToInt32(tempArr, 0);
                        //        lsvData.Items[idx].SubItems[7].Text = FaceNumber.ToString();
                        //    }
                        //    else
                        //    {
                        //        lsvData.Items[idx].SubItems[7].Text = "0";
                        //    }
                        //}
                        //catch { lsvData.Items[idx].SubItems[7].Text = "0"; }
                    }
                    // 홍채 정보                    
                    //UserIris usrIris = SystemConfig.UserIrisInfo.GetUserIris(uid);                    
                    UserIris usrIris = dbFunc.GetUserIris(uid);
                    if (usrIris != null)
                    {
                        int pos = 0;
                        int IrisNumber = 0;
                        int TotalLen = 0;
                        int IrisType = 0;

                        // IRIS_DATA 구조체 참고 
                        byte[] tempArr = new byte[4];
                        Common.memcpy(tempArr, 0, usrIris.Iris, pos, 4); pos += 4; // total data length
                        TotalLen = BitConverter.ToInt32(tempArr, 0);
                        Common.memcpy(tempArr, 0, usrIris.Iris, pos, 4); pos += 4; // Iris Type skip
                        IrisType = BitConverter.ToInt32(tempArr, 0);
                        Common.memcpy(tempArr, 0, usrIris.Iris, pos, 4); pos += 4;
                        IrisNumber = BitConverter.ToInt32(tempArr, 0);
                        lsvData.Items[idx].SubItems[7].Text = IrisNumber.ToString();
                    }
                    else
                    {
                        lsvData.Items[idx].SubItems[7].Text = "0";

                        //byte[] dwLen = new byte[4];
                        //byte[] d_Face = new byte[SIZE.FACE + 1]; byte[] l_Face = new byte[4];

                        //// 얼굴 데이터 가져오기
                        //try
                        //{
                        //    //UserFace usrFace = SystemConfig.UserFaceInfo.GetUserFace(uid);

                        //    string strQuery = string.Format("WHERE L_UID = {0}", uid);
                        //    byte dwError = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                        //          "B_Face", UDBClient.DefColType.COL_LVBINARY, d_Face, d_Face.Length, l_Face);

                        //    int dwFaceLen = BitConverter.ToInt32(l_Face, 0);
                        //    if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFaceLen > 0)
                        //    {
                        //        int pos = 0;
                        //        int FaceNumber = 0;
                        //        int TotalLen = 0;
                        //        int FaceType = 0;

                        //        // FACE_DATA 구조체 참고 
                        //        byte[] tempArr = new byte[4];
                        //        Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // total data length
                        //        TotalLen = BitConverter.ToInt32(tempArr, 0);
                        //        Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // Face Type skip
                        //        FaceType = BitConverter.ToInt32(tempArr, 0);
                        //        Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4;
                        //        FaceNumber = BitConverter.ToInt32(tempArr, 0);
                        //        lsvData.Items[idx].SubItems[7].Text = FaceNumber.ToString();
                        //    }
                        //    else
                        //    {
                        //        lsvData.Items[idx].SubItems[7].Text = "0";
                        //    }
                        //}
                        //catch { lsvData.Items[idx].SubItems[7].Text = "0"; }
                    }

                    WaitDialog.Message(Global.strProcessing, idx, nCount);

                    lsvData.EnsureVisible(idx);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            WaitDialog.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string str = txtFind.Text;

                for (int i = 0; i < lsvData.Items.Count; i++)
                {
                    if (lsvData.Items[i].SubItems[0].Text == str || lsvData.Items[i].SubItems[1].Text == str || lsvData.Items[i].SubItems[2].Text == str)
                    {
                        lsvData.EndUpdate();
                        lsvData.Items[i != 0 ? i - 1 : 0].EnsureVisible();
                        lsvData.Items[i].Selected = true;
                        lsvData.Items[i].Focused = true;
                        lsvData.Focus();
                        break;
                    }
                }
            }
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}
