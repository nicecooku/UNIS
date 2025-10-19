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
using System.Runtime.InteropServices;
using unis.socket;
using unis.socket.client;
using unis.common.converter;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common.file_IO;

namespace unis.presentation.view.menu
{
    public partial class ExportUserToUSBFm : BasicStyleFm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        enum TNU : int
        {
            CHECK = 0,
            USERID,
            NAME,
            UNIQUEID,
            BRANCH,
            DEPARTMENT,
            TITLE,
            AUTHORITY,
            //ACCESSGROUP,
            //CODE_TA,
            //CODE_MEAL,
            //CODE_PAYROLL,
            //AUTH_TYPE,
            //IDENTIFY,
            //AUTH_PWD,
            //AUTH_CARD,
            //AUTH_FPDATA,
            //LOGON_PWD,
            //BLACKLIST,
        }

        enum TNV : int
        {
            CHECK = 0,
            USERID,
            NAME,
            SOCIALID,
            ACCESSGROUP,
            //VISITOR_COMPANY,
            //VISITOR_INFO,
            //VISIT_BRANCH,
            //VISIT_DEPARTMENT,
            //VISIT_PERSON,
            //VISIT_PURPOSE,
            //AUTH_TYPE,
            //IDENTIFY,
            //AUTH_PWD,
            //AUTH_CARD,
            //AUTH_FPDATA,
            //LOGON_PWD,
            //BLACKLIST,
        }

        public ListView.CheckedListViewItemCollection m_list;

        byte[] m_ExtraData = new byte[SIZE.EXTRA_DATASIZE];
        byte[] m_FaceData = new byte[SIZE.EXTRA_DATASIZE * 2];
        byte[] m_IrisData = new byte[SIZE.EXTRA_DATASIZE * 2];


        byte[] d_Name = new byte[SIZE.USER_NAME + 1]; byte[] l_Name = new byte[4];
        byte[] d_Unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_Unique = new byte[4];
        byte[] d_Post = new byte[SIZE.NAME + 1]; byte[] l_Post = new byte[4];
        byte[] d_OptDateLimit = new byte[4];
        byte[] d_DateLimit = new byte[17]; byte[] l_DateLimit = new byte[4];
        byte[] d_AccessType = new byte[4];
        //byte[] d_Password = new byte[9]; byte[] l_Password = new byte[4];
        byte[] d_Password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_Password = new byte[4];
        byte[] d_Identify = new byte[4];
        byte[] d_VerifyLevel = new byte[4];
        byte[] d_AccessGroup = new byte[5]; byte[] l_AccessGroup = new byte[4];
        byte[] d_Notice = new byte[SIZE.NOTICE + 1];
        byte[] d_IsWideChar = new byte[4];
        byte[] d_Finger = new byte[SIZE.FINGER + 1]; // 2011-02-14일 Buffer Size 변경(10000->15000) : 10지문시 10000바이트 넘음. 이재우
        byte[] d_Face = new byte[SIZE.FACE]; byte[] l_Face = new byte[4];
        byte[] d_Iris = new byte[SIZE.IRIS]; byte[] l_Iris = new byte[4];
        byte[] d_UserType = new byte[4]; byte[] l_UserType = new byte[4];
        byte[] d_Card = new byte[SIZE.CARDNUM + 1]; byte[] l_Card = new byte[4];
        byte[] d_Codenew = new byte[SIZE.CODE4 + 1];
        byte[] d_blacklist = new byte[4];
        byte[] d_exceptpassback = new byte[4];
        byte[] d_Partition = new byte[4];
        byte[] dwLen = new byte[4];
        byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
        byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
        byte[] d_DuressFinger = new byte[SIZE.MAX_FINGER]; byte[] l_DuressFinger = new byte[4];
        //인증수단확장
        byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];

        public ExportUserToUSBFm()
        {
            InitializeComponent();
        }

        private void ExportUserToUSBFm_Load(object sender, EventArgs e)
        {
            //string strAuthority;
            int nCount = m_list.Count;
            //m_nSelRecord = 0;
            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            for (int i = 0; i < nCount; i++)
            {
                //m_nSelRecord ++;


                WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING), i + 1, m_list.Count);

                string str;
                str = m_list[i].SubItems[(int)TNU.AUTHORITY].Text;
                if (str.Contains("2000"))
                {
                    // 관리자
                    ListViewItem lvi = new ListViewItem();
                    lvi.Name = m_list[i].SubItems[(int)TNU.USERID].Text;                    
                    lvi.SubItems.Add(m_list[i].SubItems[(int)TNU.USERID].Text);
                    lvi.SubItems.Add(m_list[i].SubItems[(int)TNU.NAME].Text);
                    
                    lsvAdmin.Items.Add(lvi);

                }
            }
            WaitDialog.Close();

            // 이동식 드라이브를 찾아서 추가한다.
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            for (int i = 0; i < allDrives.Length; i++)
            {
                switch (allDrives[i].DriveType)
                {
                    case DriveType.CDRom:
                        break;
                    case DriveType.Fixed:
                        break;
                    case DriveType.Network:
                        break;
                    case DriveType.NoRootDirectory:
                        break;
                    case DriveType.Ram:
                        break;
                    case DriveType.Removable:
                        {
                            cbbDrive.Items.Add(allDrives[i].Name);
                        }
                        break;
                    case DriveType.Unknown:
                        break;
                    default:
                        break;
                }
            }
            if (cbbDrive.Items.Count > 0)
            {
                cbbDrive.SelectedIndex = 0;
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_EXPORTUSERTOUSB);

            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_COPY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            lblAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_ADMIN);

            //this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER_COPYTO_USB);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            //ushort HeaderLen = 0;
            int DataLen = 0;
            USB_USER_INFO usbUserInfo = new USB_USER_INFO();
            int TerminalID = 0;
            int nSelRecord = m_list.Count, nRecord = 0, nTotalSize = 0, nMaxReocrds = 100;
            int nProgress = 0;
            string strPath;
            string strDrive;

            USB_FILE_HEADER fh = new USB_FILE_HEADER();
            fh.Format = 0x01;
            fh.Encryption = 1;
            fh.RecordNum = 0; // 나중에 계산
            fh.UserInfoSize = (ushort)Marshal.SizeOf(new USB_USER_INFO());
            fh.TotalSize = 0; // 나중에 계산

            strDrive = cbbDrive.Text;

            if (string.IsNullOrEmpty(cbbDrive.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILECOPY));
                return;
            }

            strPath = string.Format("{0}unisuser", strDrive);

            // 폴더내 모든 폴더와 파일 삭제
            DirectoryInfo dir = new DirectoryInfo(strPath);
            if (dir.Exists)
                dir.Delete(true);    // false로 할 경우 하위 폴더와 폴더 내의 파일들은 삭제가 안된다.
            dir = new DirectoryInfo(strPath);
            if (!dir.Exists)
                dir.Create();

            // 레코드 개수를 미리 구한다.
            progressBar1.Maximum = nSelRecord;

            nRecord = 0;

            byte[] pBuffer = new byte[30000 * 1024];
            int pos = 0;

            for (int i = 0; i < m_list.Count; i++)
            {
                strPath = string.Format("{0}unisuser\\{1:d4}.dat", strDrive, i > 0 ? i / nMaxReocrds : 0);

                int UserID = Convert.ToInt32(m_list[i].SubItems[(int)TNU.USERID].Text);

                usbUserInfo = new USB_USER_INFO();
                usbUserInfo.pkUserInfo = new PK_USER_INFO();
                usbUserInfo.Type[0] = (byte)'U';
                usbUserInfo.Type[1] = (byte)'R';

                MakeUserInfo(UserID, TerminalID, usbUserInfo.pkUserInfo);

                Array.Clear(m_ExtraData, 0, m_ExtraData.Length);
                DataLen = MakeUserData(UserID, usbUserInfo.pkUserInfo, m_ExtraData);
                usbUserInfo.Length = Marshal.SizeOf(new USB_USER_INFO()) + DataLen;
                nTotalSize += usbUserInfo.Length; // 파일헤더를 제외한 길이

                byte[] usbUserinfoArr = DataManager.StructToByte(usbUserInfo);
                Common.memcpy(pBuffer, Marshal.SizeOf(new USB_FILE_HEADER()) + pos, usbUserinfoArr, 0, usbUserinfoArr.Length);
                pos += Marshal.SizeOf(new USB_USER_INFO());
                Common.memcpy(pBuffer, Marshal.SizeOf(new USB_FILE_HEADER()) + pos, m_ExtraData, 0, DataLen);
                pos += DataLen;

                nRecord++;
                nSelRecord--;
                progressBar1.Value = ++nProgress;

                if (i != 0)
                {
                    if ((i / nMaxReocrds != (i + 1) / nMaxReocrds) || nSelRecord == 0)
                    {
                        // 레코드 마지막
                        fh.RecordNum = (ushort)nRecord;
                        fh.TotalSize = (uint)nTotalSize;
                        byte[] fhArr = DataManager.StructToByte(fh);
                        Common.memcpy(pBuffer, 0, fhArr, 0, Marshal.SizeOf(new USB_FILE_HEADER()));

                        //Directory.CreateDirectory(strPath);                        
                        FileStream fs = File.Create(strPath);
                        fs.Close();
                        SaveUserData(strPath, pBuffer, nTotalSize);
                        nRecord = 0;
                        nTotalSize = 0;
                        pos = 0;
                    }
                }
                else
                {
                    if (nSelRecord == 0)
                    {
                        fh.RecordNum = (ushort)nRecord;
                        fh.TotalSize = (uint)nTotalSize;
                        byte[] fhArr = DataManager.StructToByte(fh);
                        Common.memcpy(pBuffer, 0, fhArr, 0, Marshal.SizeOf(new USB_FILE_HEADER()));

                        //Directory.CreateDirectory(strPath);
                        FileStream fs = File.Create(strPath);
                        fs.Close();
                        SaveUserData(strPath, pBuffer, nTotalSize);

                        nRecord = 0;
                        nTotalSize = 0;
                        pos = 0;
                    }
                }

                /*
    #ifdef _AC7000_MULTI
                // 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
                memset(FaceData, 0, sizeof(FaceData));
                int faceLen  = MakeFaceData(UserID, &usbUserInfo.pkUserInfo, FaceData);
    #endif
                */

            }
            pBuffer = null;

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_EXPORTUSER_USB, LOG.PROC_SEND, "");

            btnSave.Enabled = true;
            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private int MakeUserInfo(int UserID, int TerminalID, PK_USER_INFO pUserInfo)
        {
            string strQuery;

            Array.Clear(d_Name, 0x00, d_Name.Length);
            Array.Clear(d_Unique, 0x00, d_Unique.Length);
            Array.Clear(d_Password, 0x00, d_Password.Length);
            Array.Clear(d_DuressFinger, 0x00, d_DuressFinger.Length);
            Array.Clear(l_DuressFinger, 0, l_DuressFinger.Length);
            Array.Clear(d_blacklist, 0, d_blacklist.Length);
            Array.Clear(d_exceptpassback, 0, d_exceptpassback.Length);

            strQuery = string.Format("where L_Id = {0}", UserID);

            byte dwError = SocketManager.UDBClient.dbRecordRead("tUser", 16, strQuery,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_Name, d_Name.Length, l_Name,
                "C_Unique", UDBClient.DefColType.COL_VCHAR, d_Unique, d_Unique.Length, l_Unique,
                "L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_OptDateLimit, 4, dwLen,
                "C_DateLimit", UDBClient.DefColType.COL_CHAR, d_DateLimit, d_DateLimit.Length, l_DateLimit,
                "L_AccessType", UDBClient.DefColType.COL_LONG, d_AccessType, 4, dwLen,
                "C_Password", UDBClient.DefColType.COL_VCHAR, d_Password, d_Password.Length, l_Password,
                "L_Identify", UDBClient.DefColType.COL_LONG, d_Identify, 4, dwLen,
                "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_VerifyLevel, 4, dwLen,
                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_AccessGroup, d_AccessGroup.Length, l_AccessGroup,
                "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4, dwLen,
                "L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, 4, dwLen,
                "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, 4, dwLen,
                "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, 4, dwLen,
                "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, 4, dwLen,
                "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_DuressFinger, d_DuressFinger.Length, l_DuressFinger,
                "L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue);

            if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
            {
                string strName = Common.GetString(d_Name, 0, BitConverter.ToInt32(l_Name, 0));
                string strUnique = Common.GetString(d_Unique, 0, BitConverter.ToInt32(l_Unique, 0));
                string strPwd = Common.GetString(d_Password, 0, BitConverter.ToInt32(l_Password, 0));
                byte[] tmpArr = new byte[65];
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // 이름                    
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                    strName = Common.GetString(tmpArr);
                    strName = strName.Replace("\0", "");
                    // 사원번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                    strUnique = Common.GetString(tmpArr);
                    strUnique = strUnique.Replace("\0", "");
                    // 단말기 비밀번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strPwd);
                    strPwd = Common.GetString(tmpArr);
                    strPwd = strPwd.Replace("\0", "");
                }

                pUserInfo.UserID = UserID;

                string strUserID = UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');

                int nAccessValue = BitConverter.ToInt32(d_AuthValue, 0);
                byte[] auth_ex = new byte[2];
                Common.memcpy(auth_ex, 0, nAccessValue);
                //memcpy(&up, &auth_ex[0], sizeof(USER_PROPERTY));
                //memcpy(&up_ex, &auth_ex[1], sizeof(USER_PROPERTY_EX));
                USER_PROPERTY usrProperty = pUserInfo.User_Property();
                usrProperty.SetByte(auth_ex[0]);
                USER_PROPERTY_EX usrPropertyEx = new USER_PROPERTY_EX();
                usrPropertyEx.SetByte(auth_ex[1]);

                int nItem = lsvAdmin.Items.IndexOfKey(strUserID);
                if (nItem >= 0)
                    usrProperty.admin = true;
                else
                    usrProperty.admin = false;

                pUserInfo.User_Property(usrProperty);
                pUserInfo.User_PropertyEx(usrPropertyEx);

                // 이전 인증 방식
                //                int nAccessType = BitConverter.ToInt32(d_AccessType, 0);
                //                USER_PROPERTY usrProperty = pUserInfo.User_Property();
                //                if (nItem >= 0)
                //                    usrProperty.admin = true;
                //                else
                //                    usrProperty.admin = false;

                //                //usrProperty.admin = IsAdmin(TerminalID, UserID);  // 사용안함
                //                switch (nAccessType)
                //                {
                //                    case 0:
                //                        usrProperty.finger = true;
                //                        break;
                //                    case 1:
                //                        usrProperty.fpcard = true;
                //                        break;
                //                    case 2:
                //                        usrProperty.password = true;
                //                        break;
                //                    case 3:
                //                        usrProperty.card = true;
                //                        break;
                //                    case 4:
                //                        usrProperty.card = true;
                //                        usrProperty.finger = true;
                //                        break;
                //                    case 5:
                //                        usrProperty.operation = true;
                //                        usrProperty.card = true;
                //                        usrProperty.finger = true;
                //                        break;
                //                    case 6:
                //                        usrProperty.card = true;
                //                        usrProperty.password = true;
                //                        break;
                //                    case 7:
                //                        usrProperty.operation = true;
                //                        usrProperty.card = true;
                //                        usrProperty.password = true;
                //                        break;
                //                    case 8:
                //                        usrProperty.cardid = true;
                //                        usrProperty.finger = true;
                //                        break;
                //                    case 9:
                //                        usrProperty.cardid = true;
                //                        usrProperty.password = true;
                //                        break;
                //                    case 10:
                //                        usrProperty.operation = true;
                //                        usrProperty.finger = true;
                //                        usrProperty.password = true;
                //                        break;
                //                    case 11:
                //                        usrProperty.finger = true;
                //                        usrProperty.password = true;
                //                        break;
                //                    case 12:
                //                        usrProperty.operation = true;
                //                        usrProperty.card = true;
                //                        usrProperty.finger = true;
                //                        usrProperty.password = true;
                //                        break;
                //                }
                //                pUserInfo.User_Property(usrProperty);


                //#if _AC7000
                //                if (nAccessType > 12)
                //                {
                //                    // AuthTypeEx > 0 경우 usrProperty는 단말기에 사용되지 않으나
                //                    // 단말기로 인증 데이터 전송시 usrProperty를 체크하기 대문에 일단 설정 해준다. by 이재우
                //                    pUserInfo.AuthTypeEx = (byte)(nAccessType + 1);
                //                    Common.GetUserPropertyFromAuthTypeEx(pUserInfo);

                //                }
                //#endif



                pUserInfo.SecuLevel.SetVerify(Convert.ToByte(BitConverter.ToInt32(d_VerifyLevel, 0)));
                pUserInfo.OptDateLimit = Convert.ToByte(BitConverter.ToInt32(d_OptDateLimit, 0));

                USER_PROPERTY up = pUserInfo.User_Property();
                up.identify = Convert.ToBoolean(BitConverter.ToInt32(d_Identify, 0));
                pUserInfo.User_Property(up);

                ACCESS_FLAG accessFlag = pUserInfo.Access_Flag();
                accessFlag.Face1toN = Convert.ToBoolean(BitConverter.ToInt32(d_Face1toN, 0)); // 2014.8.28 이재우 추가
                accessFlag.Iris1toN = Convert.ToBoolean(BitConverter.ToInt32(d_Iris1toN, 0)); // 2014.8.28 이재우 추가

                pUserInfo.StartDate = Common.ConvertDateLimit(d_DateLimit, 0);
                pUserInfo.EndDate = Common.ConvertDateLimit(d_DateLimit, 8);

                //pUserInfo.AccessGroup, d_AccessGroup, SIZE_CODE4);
                Buffer.BlockCopy(d_AccessGroup, 0, pUserInfo.AccessGroup, 0, d_AccessGroup.Length > SIZE.CODE4 ? SIZE.CODE4 : d_AccessGroup.Length);

                //memcpy(pUserInfo.UserName, d_Name, SIZE_TUSERNAME);                
                tmpArr = Common.GetBytes(strName);
                Buffer.BlockCopy(tmpArr, 0, pUserInfo.UserName, 0, tmpArr.Length > SIZE.TUSERNAME ? SIZE.TUSERNAME : tmpArr.Length);

                //memcpy(pUserInfo.Unique, d_Unique, SIZE_UNIQUEID);
                tmpArr = Common.GetBytes(strUnique);
                Buffer.BlockCopy(tmpArr, 0, pUserInfo.Unique, 0, tmpArr.Length > SIZE.UNIQUEID ? SIZE.UNIQUEID : tmpArr.Length);

                //memcpy(pUserInfo.Password, d_Password, SIZE_PASSWORD);
                tmpArr = Common.GetBytes(strPwd);
                Buffer.BlockCopy(tmpArr, 0, pUserInfo.Password, 0, tmpArr.Length > SIZE.PASSWORD ? SIZE.PASSWORD : tmpArr.Length);


                if (SystemConfig.ServerConfig.Gerneral.blacklist == 1 && BitConverter.ToInt32(d_blacklist, 0) == 1)
                    accessFlag.blacklist = true; // blacklist
                else
                    accessFlag.blacklist = false; //  일반
                if (BitConverter.ToInt32(d_exceptpassback, 0) == 1)
                    accessFlag.exceptpassback = true; // Except Passback Flag
                else accessFlag.exceptpassback = false;

                pUserInfo.Access_Flag(accessFlag);
                pUserInfo.Partition = Convert.ToByte(BitConverter.ToInt32(d_Partition, 0));

            }
            return Marshal.SizeOf(new PK_USER_INFO());
        }


        int MakeUserData(long UserID, PK_USER_INFO pUserInfo, byte[] pExtraData)
        {
            string strQuery = "";
            int dwError = 0;
            int dwExtraLen = 0;
            int dwFingerLen = 0, dwFaceLen = 0, dwIrisLen = 0;
            short sLen = 0;
            byte[] dwLen = new byte[4];
            UCBioAPI.Type.FIR_TEXTENCODE textFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
            UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
            UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();

            // 얼굴 데이터 가져오기

#if _AC7000
            // #ifndef _AC7000_MULTI
            byte[] d_Face = new byte[SIZE.FACE]; byte[] l_Face = new byte[4];

            strQuery = string.Format("WHERE L_UID = {0}", UserID);
            dwError = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_Face, d_Face.Length, l_Face);
            dwFaceLen = BitConverter.ToInt32(l_Face, 0);
            if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFaceLen > 0 && pUserInfo.AuthTypeEx > 13)
            {
                int pos = 0;
                int FaceNumber = 0;
                int TotalLen = 0;
                int FaceType = 0;

                // FACE_DATA 구조체 참고 
                Common.memcpy(ref TotalLen, d_Face, pos); pos += 4; // total data length
                Common.memcpy(ref FaceType, d_Face, pos); pos += 4; // Face Type skip
                Common.memcpy(ref FaceNumber, d_Face, pos); pos += 4;

                for (int i = 0; i < FaceNumber; i++)
                {
                    pExtraData[dwExtraLen] = 0x08; dwExtraLen += 1;
                    int DataLen = 0;
                    Common.memcpy(ref DataLen, d_Face, pos); pos += 4;
                    sLen = (short)DataLen;
                    byte[] sLenArr = BitConverter.GetBytes(sLen);
                    Common.memcpy(pExtraData, dwExtraLen, sLenArr, 0, 2); dwExtraLen += 2;
                    pos += 4; // skip reserved area
                    Common.memcpy(pExtraData, dwExtraLen, d_Face, pos, DataLen); dwExtraLen += DataLen;
                    pos += DataLen;
                }
            }
            // #endif
#endif
            byte[] d_Iris = new byte[SIZE.IRIS]; byte[] l_Iris = new byte[4];

            strQuery = string.Format("WHERE L_UID = {0}", UserID);
            dwError = SocketManager.UDBClient.dbRecordRead("iUserIris", 1, strQuery,
                "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_Iris, d_Iris.Length, l_Iris);
            dwIrisLen = BitConverter.ToInt32(l_Iris, 0);
            if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwIrisLen > 0 && pUserInfo.AuthTypeEx > 13)
            {
                int pos = 0;
                int IrisNumber = 0;
                int TotalLen = 0;
                int IrisType = 0;

                // IRIS_DATA 구조체 참고 
                Common.memcpy(ref TotalLen, d_Iris, pos); pos += 4; // total data length
                Common.memcpy(ref IrisType, d_Iris, pos); pos += 4; // Iris Type skip
                Common.memcpy(ref IrisNumber, d_Iris, pos); pos += 4;

                for (int i = 0; i < IrisNumber; i++)
                {
                    pExtraData[dwExtraLen] = 0x0A; dwExtraLen += 1;
                    int DataLen = 0;
                    Common.memcpy(ref DataLen, d_Iris, pos); pos += 4;
                    sLen = (short)DataLen;
                    byte[] sLenArr = BitConverter.GetBytes(sLen);
                    Common.memcpy(pExtraData, dwExtraLen, sLenArr, 0, 2); dwExtraLen += 2;
                    pos += 4; // skip reserved area
                    Common.memcpy(pExtraData, dwExtraLen, d_Iris, pos, DataLen); dwExtraLen += DataLen;
                    pos += DataLen;
                }
            }

            if (pUserInfo.User_Property().finger == true)
            {
                byte[] d_IsWideChar = new byte[4];
                byte[] d_Finger = new byte[SIZE.FINGER + 1]; // 2011-02-14일 Buffer Size 변경(10000->15000) : 10지문시 10000바이트 넘음. 이재우
                byte[] l_Finger = new byte[4];

                strQuery = string.Format("WHERE L_UID = {0}", UserID);
                dwError = SocketManager.UDBClient.dbRecordRead("iUserFinger", 2, strQuery,
                    "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_IsWideChar, 4, dwLen,
                    "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_Finger, d_Finger.Length, l_Finger);
                dwFingerLen = BitConverter.ToInt32(l_Finger, 0);
                if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFingerLen > 0)
                {
                    // 지문
                    textFIR.IsWideChar = BitConverter.ToInt32(d_IsWideChar, 0) == 0 ? false : true;
                    textFIR.TextFIR = Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));

                    inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                    inputFIR.InputFIR.TextFIR = textFIR;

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


                    // 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
                    byte[] fpDown = new byte[10]; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
                    int i;
                    for (i = 0; i < exportData.FingerNum; i++)
                    {
                        if (exportData.FingerInfo[i].FingerID > (byte)UCBioAPI.Type.FINGER_ID.UNKNOWN && exportData.FingerInfo[i].FingerID < 11)
                            fpDown[exportData.FingerInfo[i].FingerID - 1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
                        else
                        {
                            //fOccurErrorForFingerID = true;
                            log.Error(string.Format("Finger ID Error.!!!!(MakeUserData) {0}", UserID));
                        }
                    }

                    long fpCount = 0, fpIdx;
                    for (i = 0; i < 10; i++)
                    {
                        fpIdx = SystemConfig.ServerConfig.FingerPrint.fingerOrder[i] - '0';
                        if (fpIdx < 0 || fpIdx > 9) break;
                        if (fpDown[fpIdx] == 1)  // 손가락 존재함
                        {
                            fpDown[fpIdx]++;
                            fpCount++;
                            if (fpCount == SystemConfig.ServerConfig.FingerPrint.downFpNum) break;
                        }
                    }

                    for (i = 0; i < exportData.FingerNum; i++)
                    {
                        if (exportData.FingerInfo[i].FingerID - 1 < 0 || fpDown[exportData.FingerInfo[i].FingerID - 1] < 2) continue; // 다운로드 대상이 아님
                        if (exportData.FingerInfo[i].FingerID < (int)UCBioAPI.Type.FINGER_ID.RIGHT_THUMB || exportData.FingerInfo[i].FingerID > (int)UCBioAPI.Type.FINGER_ID.LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip

                        byte[] tempArr = new byte[2];
                        /*
                        pExtraData[dwExtraLen] = 1; dwExtraLen += 1;
                        sLen = (short)(exportData.FingerInfo[i].Template[0].Data.Length * exportData.SamplesPerFinger);                        
                        Common.memcpy(tempArr, 0, sLen);
                        Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[0].Data, 0, exportData.FingerInfo[i].Template[0].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[0].Data.Length;
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[1].Data, 0, exportData.FingerInfo[i].Template[1].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[1].Data.Length;
                        */
                        // 지문정보자료(6)추가하여 보냄(V-Terminal에서만 사용함)
                        pExtraData[dwExtraLen] = 6; dwExtraLen += 1;
                        sLen = (short)(exportData.FingerInfo[i].Template[0].Data.Length * exportData.SamplesPerFinger + 4);
                        tempArr = new byte[2];
                        Common.memcpy(tempArr, 0, sLen);
                        Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                        pExtraData[dwExtraLen] = (byte)SystemConfig.ServerConfig.FingerPrint.TemplateFormat; dwExtraLen += 1; // 지문 타입
                        pExtraData[dwExtraLen] = exportData.FingerInfo[i].FingerID; dwExtraLen += 1; // 손가락 종류
                        pExtraData[dwExtraLen] = d_DuressFinger[exportData.FingerInfo[i].FingerID - 1]; dwExtraLen += 1; // 협박 지문
                        pExtraData[dwExtraLen] = 0; dwExtraLen += 1; //Dummy
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[0].Data, 0, exportData.FingerInfo[i].Template[0].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[0].Data.Length;
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[1].Data, 0, exportData.FingerInfo[i].Template[1].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[1].Data.Length;

                    }

                    //dwRet = UCBioAPI_FreeExportData(&exportData);
                    //free(TextFIR.TextFIR);
                }
            }

            if (pUserInfo.User_Property().card == true || pUserInfo.User_Property().cardid == true || pUserInfo.User_Property().fpcard)
            {
                byte[] d_Card = new byte[SIZE.CARDNUM + 1]; byte[] l_Card = new byte[4];

                strQuery = string.Format("WHERE L_UID = {0}", UserID);
                try
                {
                    dwError = SocketManager.UDBClient.dbFetchRead("iUserCard", 1, strQuery,
                        "C_CardNum", UDBClient.DefColType.COL_CHAR, d_Card, d_Card.Length, l_Card);

                    if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                    {
                        string strPattern = @"^[a-zA-Z0-9]*$";
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strCardNo = Common.GetString(d_Card, 0, BitConverter.ToInt32(l_Card, 0)).Replace("\0", "");
                            bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
                            if (isMatch)
                            {
                                pExtraData[dwExtraLen] = 0x02; dwExtraLen += 1;
                                sLen = SIZE.CARDNUM; // Card 길이는 고정 24바이트 사용. 절대 수정 금지. AC6000 버그로 인해 수정됨. 이재우
                                byte[] tempArr = new byte[2];
                                Common.memcpy(tempArr, 0, sLen);
                                Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                                Common.memcpy(pExtraData, dwExtraLen, d_Card, 0, sLen); dwExtraLen += sLen;
                            }
                            else
                            {
                                log.Info(string.Format("[ExportUserToUSBFm] Invalid card value : {0}, User ID :{1}", strCardNo, UserID));
                            }
                            Array.Clear(d_Card, 0, d_Card.Length);
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }
            // 등록 사진 데이타 생성
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];

            strQuery = string.Format("WHERE L_UID = {0}", UserID);
            dwError = SocketManager.UDBClient.dbRecordRead("iUserPicture", 1, strQuery,
                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture);

            if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
            {
                sLen = (short)BitConverter.ToInt32(l_picture, 0);
                if (sLen > 0)
                {
                    pExtraData[dwExtraLen] = 0x03; dwExtraLen += 1;
                    byte[] tempArr = new byte[2];
                    Common.memcpy(tempArr, 0, sLen);
                    Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                    Common.memcpy(pExtraData, dwExtraLen, d_picture, 0, sLen); dwExtraLen += sLen;
                }
            }

            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1];
            byte[] l_usermsg = new byte[4];
            // User Message 생성 ==> by kks
            strQuery = string.Format("WHERE L_ID = {0}", UserID);
            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                    "C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg);

            sLen = (short)BitConverter.ToInt32(l_usermsg, 0);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK && sLen > 0)
            {
                pExtraData[dwExtraLen] = 0x04; dwExtraLen += 1; // UserMessage
                sLen += 1; // Null 포함
                byte[] tempArr = new byte[2];
                Common.memcpy(tempArr, 0, sLen);
                Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                Common.memcpy(pExtraData, dwExtraLen, d_usermsg, 0, sLen); dwExtraLen += sLen;

            }

            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];

            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];


            byte[] d_loginid1 = new byte[20 + 1]; byte[] l_loginid1 = new byte[4];
            byte[] d_loginid2 = new byte[20 + 1]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36 + 1]; byte[] l_sipaddr1 = new byte[4];
            byte[] d_sipaddr2 = new byte[36 + 1]; byte[] l_sipaddr2 = new byte[4];
            byte[] d_post = new byte[SIZE.DEPTNAME + 1]; byte[] l_post = new byte[4];
            byte[] d_code = new byte[SIZE.DEPTNAME + 1]; byte[] l_code = new byte[4];


            strQuery = string.Format("WHERE a.L_ID = {0} and a.L_ID = b.L_UID and b.C_Post = c.c_code", UserID);
            retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cPost c", 13, strQuery,
                    "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
                    "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
                    "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
                    "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                    "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                    "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                    "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                    "a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, d_enablemeta2.Length, l_enablemeta2,
                    "a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, d_ringcount2.Length, l_ringcount2,
                    "a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, d_loginid2.Length, l_loginid2,
                    "a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, d_sipaddr2.Length, l_sipaddr2,
                    "c.c_name", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
                    "c.c_code", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, l_code);

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:tUser] Fail to get download VoipInfo.!!!");
            }
            else
            {
                int nVoipUsed = BitConverter.ToInt32(d_voipused, 0);
                if (nVoipUsed > 0) // Voip 사용
                {
                    int nAutoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                    int nDooropen = BitConverter.ToInt32(d_dooropen, 0);

                    int nEnablemeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                    int nRingcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                    int nEnablemeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                    int nRingcount2 = BitConverter.ToInt32(d_ringcount2, 0);

                    int nLoginid1 = BitConverter.ToInt32(d_loginid1, 0);
                    int nLoginid2 = BitConverter.ToInt32(d_loginid2, 0);

                    int nSipaddr1 = BitConverter.ToInt32(d_sipaddr1, 0);
                    int nSipaddr2 = BitConverter.ToInt32(d_sipaddr2, 0);

                    VOIPDATA_USER_DATA voipdata_user_data = new VOIPDATA_USER_DATA();
                    voipdata_user_data.header = new VOIPDATA_USER_HEADER_ST();
                    voipdata_user_data.header.version[0] = 0;
                    voipdata_user_data.header.version[1] = 1;

                    voipdata_user_data.user_info = new VOIPDATA_USER_INFO();
                    voipdata_user_data.header.size = (short)Marshal.SizeOf(voipdata_user_data.user_info);
                    voipdata_user_data.user_info.property_permission = 0; //null

                    int nLen = Marshal.SizeOf(voipdata_user_data.header) + Marshal.SizeOf(voipdata_user_data.user_info);

                    //permission
                    if (nVoipUsed > 0)
                        voipdata_user_data.user_info.property_permission |= Global.VOIPDATA_PERMISSION_FLAG_ENABLE;
                    if (nAutoanswer > 0)
                        voipdata_user_data.user_info.property_permission |= Global.VOIPDATA_PERMISSION_FLAG_AUTOANSWER;
                    if (nDooropen > 0)
                        voipdata_user_data.user_info.property_permission |= Global.VOIPDATA_PERMISSION_FLAG_DOOROPEN;
                    //Reserved
                    //memset(voipdata_user_data.user_info.property_reserved, 0x00, sizeof(voipdata_user_data.user_info.Property.reserved));
                    Array.Clear(voipdata_user_data.user_info.property_reserved, 0, voipdata_user_data.user_info.property_reserved.Length);
                    //department name
                    //memset(voipdata_user_data.user_info.Property.department, 0x00, SIZE_DEPTNAME);    
                    Array.Clear(voipdata_user_data.user_info.property_department, 0, SIZE.DEPTNAME);
                    Common.memcpy(voipdata_user_data.user_info.property_department, 0, d_post, 0, SIZE.DEPTNAME);

                    Common.memcpy(voipdata_user_data.user_info.property_department_code, 0, d_code, 0, SIZE.CODE4);

                    //for(int i = 0; i < 2; i++)
                    //{
                    //meta
                    //memset(voipdata_user_data.user_info.Addr[i].meta, 0, sizeof(voipdata_user_data.user_info.Addr[i].meta));
                    //if(d_enablemeta[i] > 0)
                    //    voipdata_user_data.user_info.Addr[i].meta[0] = 0;
                    //if(d_ringcount[i] > 0)
                    //    voipdata_user_data.user_info.Addr[i].meta[1] = d_ringcount[i];
                    ////login id 1
                    //memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
                    //if(strlen(d_loginid[i]) > 0)
                    //    memcpy(&voipdata_user_data.user_info.Addr[i].logon_id, d_loginid[i], strlen(d_loginid[i]));

                    ////sip addr
                    //memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
                    //if(strlen(d_sipaddr[i]) > 0)
                    //    memcpy(&voipdata_user_data.user_info.Addr[i].sip_addr, d_sipaddr[i], strlen(d_sipaddr[i]));
                    //}

                    // 1
                    if (nEnablemeta1 > 0)
                        voipdata_user_data.user_info.addr1_meta[0] = 0;
                    if (nRingcount1 > 0)
                        voipdata_user_data.user_info.addr1_meta[1] = (byte)nRingcount1;
                    //login id 1
                    //memset(voipdata_user_data.user_info.addr_logon_id1, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
                    if (nLoginid1 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr1_logon_id, 0, d_loginid1, 0, d_loginid1.Length);

                    //sip addr
                    //memset(voipdata_user_data.user_info.addr_sip_addr1, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
                    if (nSipaddr1 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr1_sip_addr, 0, d_sipaddr1, 0, d_sipaddr1.Length);

                    // 2
                    if (nEnablemeta2 > 0)
                        voipdata_user_data.user_info.addr2_meta[0] = 0;
                    if (nRingcount2 > 0)
                        voipdata_user_data.user_info.addr2_meta[1] = (byte)nRingcount2;
                    //login id 1
                    //memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
                    if (nLoginid2 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr2_logon_id, 0, d_loginid2, 0, d_loginid2.Length);

                    //sip addr
                    //memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
                    if (nSipaddr2 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr2_sip_addr, 0, d_sipaddr2, 0, d_sipaddr2.Length);

                    pExtraData[dwExtraLen] = 0x07; dwExtraLen += 1;

                    byte[] tempArr = new byte[2];
                    Common.memcpy(tempArr, 0, nLen);
                    Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;

                    tempArr = DataManager.StructToByte(voipdata_user_data.header);
                    Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, Marshal.SizeOf(voipdata_user_data.header)); dwExtraLen += Marshal.SizeOf(voipdata_user_data.header);

                    tempArr = DataManager.StructToByte(voipdata_user_data.user_info);
                    Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, Marshal.SizeOf(voipdata_user_data.user_info)); dwExtraLen += Marshal.SizeOf(voipdata_user_data.user_info);
                }
            }
            //MobileKey
            if (pUserInfo.User_PropertyEx().mobilekey == true)
            {
                byte[] d_countrycode = new byte[SIZE.COUNTRYCODE + 1]; byte[] l_countrycode = new byte[4];
                byte[] d_mobilephone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_mobilephone = new byte[4];
                byte[] d_issuecount = new byte[4]; byte[] l_issuecount = new byte[4];
                byte[] d_uuid = new byte[SIZE.UUID + 1]; byte[] l_uuid = new byte[4];

                string strQ = "";
                strQ = string.Format("On (a.L_ID = b.L_UID) where a.L_ID = {0}", UserID);

                retVal = SocketManager.UDBClient.dbRecordRead("tUser a left outer join iUserMobileKey b", 4, strQ,
                    "b.C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, d_countrycode.Length, l_countrycode,
                    "b.L_IssueCount", UDBClient.DefColType.COL_LONG, d_issuecount, d_issuecount.Length, l_issuecount,
                    "b.C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, d_mobilephone.Length, l_mobilephone,
                    "b.B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length, l_uuid);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (string.IsNullOrEmpty(Common.GetString(d_uuid)) != true)
                    {
                        PK_MKEY_INFO pkMkeyInfo = new PK_MKEY_INFO();

                        Common.memcpy(pkMkeyInfo.phone_info.countrycode, 0, d_countrycode, 0, SIZE.COUNTRYCODE);
                        Common.memcpy(pkMkeyInfo.phone_info.phonenumber, 0, d_mobilephone, 0, SIZE.MOBILEPHONE);
                        pkMkeyInfo.issuecount = (byte)BitConverter.ToInt32(d_issuecount, 0);
                        Common.memcpy(pkMkeyInfo.uuid, 0, d_uuid, 0, SIZE.UUID);

                        pExtraData[dwExtraLen] = 0x0B; dwExtraLen += 1;
                        int nLen = Marshal.SizeOf(new PK_MKEY_INFO());
                        byte[] tmpArr = new byte[2];
                        Common.memcpy(tmpArr, 0, nLen);
                        Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, 2); dwExtraLen += 2;

                        //Common.memcpy(pExtraData, dwExtraLen, pkMkeyInfo, 0, SIZE.LEN_UUID); dwExtraLen += SIZE.LEN_UUID;
                        tmpArr = DataManager.StructToByte(pkMkeyInfo);
                        Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, tmpArr.Length); dwExtraLen += Marshal.SizeOf(pkMkeyInfo);

                    }
                }
                else
                {
                    log.Error("[R:tUser a left outer join iUserMobilekey b] Fail to get download MobileKeyInfo.!!!");
                }
            }


            return dwExtraLen;
        }

        private int MakeFaceData(int UserID, PK_USER_INFO pUserInfo, byte[] pFaceData)
        {
            //if (!m_AuthType.bFace)
            //{
            //    pUserInfo.AuthTypeEx = 0;
            //    return 0; // 얼굴인식 지원하지 않는 단말기
            //}

            string strQuery;
            int dwError = 0;
            int dwExtraLen = 0;
            int dwFaceLen = 0;
            short sLen = 0;
            byte[] dwLen = new byte[4];

            byte[] d_Face = new byte[SIZE.FACE]; byte[] l_Face = new byte[4];

            // 얼굴 데이터 가져오기
            strQuery = string.Format("WHERE L_UID = {0}", UserID);
            dwError = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_Face, d_Face.Length, l_Face);

            dwFaceLen = BitConverter.ToInt32(l_Face, 0);
            if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFaceLen > 0 && pUserInfo.AuthTypeEx > 13)
            {
                int pos = 0;
                int FaceNumber = 0;
                int TotalLen = 0;
                int FaceType = 0;

                // FACE_DATA 구조체 참고 
                byte[] tempArr = new byte[4];
                Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // total data length
                TotalLen = BitConverter.ToInt32(tempArr, 0);
                Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // Face Type skip
                FaceType = BitConverter.ToInt32(tempArr, 0);
                Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4;
                FaceNumber = BitConverter.ToInt32(tempArr, 0);

                for (int i = 0; i < FaceNumber; i++)
                {
                    pFaceData[dwExtraLen] = 0x08;
                    dwExtraLen += 1;
                    int DataLen;

                    tempArr = new byte[4];
                    Common.memcpy(tempArr, 0, d_Face, pos, 4);
                    pos += 4; // total data length
                    DataLen = BitConverter.ToInt32(tempArr, 0);

                    sLen = (short)DataLen;

                    tempArr = new byte[2];
                    IntPtr tmp = (IntPtr)sLen;
                    Marshal.WriteIntPtr(tempArr, 0, tmp);

                    Common.memcpy(pFaceData, dwExtraLen, tempArr, 0, 2);
                    dwExtraLen += 2;
                    pos += 4; // skip reserved area
                    Common.memcpy(pFaceData, dwExtraLen, d_Face, pos, DataLen);
                    dwExtraLen += DataLen;
                    pos += DataLen;
                }
            }

            return dwExtraLen;

        }
        private int MakeIrisData(int UserID, PK_USER_INFO pUserInfo, byte[] pIrisData)
        {
            //if (!m_AuthType.bFace)
            //{
            //    pUserInfo.AuthTypeEx = 0;
            //    return 0; // 얼굴인식 지원하지 않는 단말기
            //}

            string strQuery;
            int dwError = 0;
            int dwExtraLen = 0;
            int dwIrisLen = 0;
            short sLen = 0;
            byte[] dwLen = new byte[4];

            byte[] d_Iris = new byte[SIZE.IRIS]; byte[] l_Iris = new byte[4];

            // 얼굴 데이터 가져오기
            strQuery = string.Format("WHERE L_UID = {0}", UserID);
            dwError = SocketManager.UDBClient.dbRecordRead("iUserIris", 1, strQuery,
                "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_Iris, d_Iris.Length, l_Iris);

            dwIrisLen = BitConverter.ToInt32(l_Iris, 0);
            if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwIrisLen > 0 && pUserInfo.AuthTypeEx > 13)
            {
                int pos = 0;
                int IrisNumber = 0;
                int TotalLen = 0;
                int IrisType = 0;

                // IRIS_DATA 구조체 참고 
                byte[] tempArr = new byte[4];
                Common.memcpy(tempArr, 0, d_Iris, pos, 4); pos += 4; // total data length
                TotalLen = BitConverter.ToInt32(tempArr, 0);
                Common.memcpy(tempArr, 0, d_Iris, pos, 4); pos += 4; // Iris Type skip
                IrisType = BitConverter.ToInt32(tempArr, 0);
                Common.memcpy(tempArr, 0, d_Iris, pos, 4); pos += 4;
                IrisNumber = BitConverter.ToInt32(tempArr, 0);

                for (int i = 0; i < IrisNumber; i++)
                {
                    pIrisData[dwExtraLen] = 0x0A;
                    dwExtraLen += 1;
                    int DataLen;

                    tempArr = new byte[4];
                    Common.memcpy(tempArr, 0, d_Iris, pos, 4);
                    pos += 4; // total data length
                    DataLen = BitConverter.ToInt32(tempArr, 0);

                    sLen = (short)DataLen;

                    tempArr = new byte[2];
                    IntPtr tmp = (IntPtr)sLen;
                    Marshal.WriteIntPtr(tempArr, 0, tmp);

                    Common.memcpy(pIrisData, dwExtraLen, tempArr, 0, 2);
                    dwExtraLen += 2;
                    pos += 4; // skip reserved area
                    Common.memcpy(pIrisData, dwExtraLen, d_Iris, pos, DataLen);
                    dwExtraLen += DataLen;
                    pos += DataLen;
                }
            }

            return dwExtraLen;

        }
        bool SaveUserData(string strPath, byte[] pBuffer, int len)
        {
            byte[] fhArr = new byte[Marshal.SizeOf(new USB_FILE_HEADER())];
            Common.memcpy(fhArr, 0, pBuffer, 0, fhArr.Length);

            USB_FILE_HEADER fh = new USB_FILE_HEADER();
            DataManager.ByteToStruct(fhArr, fh);

            int nUsbFileHeaderLen = Marshal.SizeOf(new USB_FILE_HEADER());

            if (fh.Encryption == 1)
            {
                // 암호화 진행
                int cryptoCount = len / 16;
                if ((len % 16) > 0) cryptoCount++;
                byte[] tempBuff = new byte[16];
                for (int i = 0; i < cryptoCount; i++)
                {
                    //Common.memcpy(tempBuff, 0, pBuffer, Marshal.SizeOf(new USB_FILE_HEADER()) + i * 16, 16);
                    //byte[] retBuff = unis.common.crypto.SEED.Encrypt(tempBuff, Global.PdwRoundKey);
                    //Common.memcpy(pBuffer, Marshal.SizeOf(new USB_FILE_HEADER()) + i * 16, tempBuff, 0, 16);

                    //SeedEncrypt(&pBuffer[sizeof(USB_FILE_HEADER) + i * 16], Global.PdwRoundKey);           
                    Array.Clear(tempBuff, 0, tempBuff.Length);
                    Common.memcpy(tempBuff, 0, pBuffer, nUsbFileHeaderLen + i * 16, 16);
                    common.crypto.Seed256.RNativeAPI_SeedEncrypt(tempBuff);
                    Common.memcpy(pBuffer, nUsbFileHeaderLen + i * 16, tempBuff, 0, 16);
                }
                fh.TotalSize = (uint)cryptoCount * 16;
                fhArr = DataManager.StructToByte(fh);
                Common.memcpy(pBuffer, 0, fhArr, 0, nUsbFileHeaderLen);
            }

            FileManager fileMgr = new FileManager();
            if (fileMgr.WriteByteArray(strPath, pBuffer, (int)(nUsbFileHeaderLen + fh.TotalSize))) // len))
            {
                return true;
            }
            else
            {
                progressBar1.Value = 0;
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILECOPY));
            }

            return false;
        }
    }
}