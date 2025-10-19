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
using unis.common.file_IO;
using System.Runtime.InteropServices;
using unis.socket;
using unis.socket.client;
using unis.common.converter;

namespace unis.presentation.view.menu
{
    public partial class ImportLogFm : BasicStyle3Fm
    {
        //string m_strInitDir;
        string m_strFolderPath;
        int m_TerminalID;
        int m_LogTotalCount;
        int m_ProcessingIndex;

        int m_nSaveCount;
        int m_nSkipCount;
        int m_nTotalCount;

        public ImportLogFm()
        {
            InitializeComponent();
            //InitControlText();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_GETLOGFROMFILE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_GETLOGFROMFILE);

            btnImport.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            col_tid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_uid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_uniqueID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_mode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void ImportLogFm_Load(object sender, EventArgs e)
        {
            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;
            if (ph.Command == (byte)unis.socket.SocketManager.CMD.SEND_USBACCESSLOG)
            {
                this.SafeInvoke(l => timer_event.Stop());

                if (ph.ErrorCode[0] == '0')
                {
                    this.SafeInvoke(l =>
                    {
                        lsvLog.Items[m_ProcessingIndex].SubItems[9].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                        m_ProcessingIndex++;
                        if (m_ProcessingIndex < m_LogTotalCount)
                            SendLogData();
                        else
                        {
                            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
                        }
                    });
                }
                else
                {
                    this.SafeInvoke(l =>
                     {
                         string strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), BitConverter.ToInt32(ph.ErrorCode, 0));
                         lsvLog.Items[m_ProcessingIndex].SubItems[9].Text = strStatus;
                         lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS);
                     });
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            lsvLog.Items.Clear();

            m_nTotalCount = 0;
            m_nSkipCount = 0;
            m_nSaveCount = 0;

            btnImport.Enabled = false;

            FolderBrowserDialog fb = new FolderBrowserDialog();
            if (fb.ShowDialog(this) == DialogResult.OK)
            {
                WaitDialog.Show(true);
                
                m_strFolderPath = fb.SelectedPath;
                if (fb.SelectedPath.Contains("_logdata"))
                {
                    int nPos = fb.SelectedPath.IndexOf("_logdata");
                    string strTerminal = fb.SelectedPath.Remove(0, nPos - 8);
                    strTerminal = strTerminal.Remove(8);
                    m_TerminalID = Convert.ToInt32(strTerminal);
                    if (m_TerminalID > 0)
                    {
                        //string strPath = folderDlg.SelectedPath + "\\mnt\\nand\\database\\log\\*.dat";
                        string strPath = fb.SelectedPath + "\\mnt\\nand\\database\\log\\";
                        //string searchPatterns = "*.dat|*.txt";
                        string searchPatterns = "*.dat";
                        string[] files = searchPatterns.Split('|').SelectMany(searchPattern => Directory.GetFiles(strPath, searchPattern)).ToArray();

                        for (int iFile = 0; iFile < files.Length; iFile++)
                        {
                            ProcessLogData(files[iFile], strTerminal);
                        }
                    }
                }
                else
                {
                    if (fb.SelectedPath.Length > 8)
                    {
                        string strTerminal = fb.SelectedPath.Length > 8 ? fb.SelectedPath.Substring(fb.SelectedPath.Length - 8, 8) : "";
                        if (Common.IsNumeric(strTerminal))
                        {
                            m_TerminalID = Convert.ToInt32(strTerminal);
                            if (m_TerminalID > 0)
                            {
                                string strPath = fb.SelectedPath + "\\log\\";
                                string searchPatterns = "*.dat";
                                string[] files = searchPatterns.Split('|').SelectMany(searchPattern => Directory.GetFiles(strPath, searchPattern)).ToArray();

                                for (int iFile = 0; iFile < files.Length; iFile++)
                                {
                                    ProcessLogData(files[iFile], strTerminal);
                                }
                            }
                        }
                    }
                }

                WaitDialog.Close();
            }
            btnImport.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            m_LogTotalCount = lsvLog.Items.Count;
            if (m_LogTotalCount > 0)
            {
                btnSave.Enabled = false;
                m_ProcessingIndex = 0;
                SendLogData();

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_IMPORTLOG_FILE, LOG.PROC_INSERT, "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        int ProcessLogData(string strFilePath, string strTerminalID)
        {
            if (File.Exists(strFilePath))
            {
                FileManager fileMgr = new FileManager();
                byte[] byteArr = fileMgr.ReadByteArray(strFilePath, FileAccess.Read);
                int nSize = 0;
                int nLogDataSize = Marshal.SizeOf(new Pk_log_data_30());
                while (byteArr.Length > nSize)
                {
                    byte[] byteTempArr = new byte[nLogDataSize];
                    Common.memcpy(byteTempArr, 0, byteArr, nSize, nLogDataSize);
                    Pk_log_data_30 logData = new Pk_log_data_30();
                    common.converter.DataManager.ByteToStruct(byteTempArr, logData);

                    if (!IsExistLog(logData, Convert.ToInt32(strTerminalID)))
                    {
                        if (SystemConfig.ServerConfig.Gerneral.savemode == 0 || logData.Result == 0)
                        {
                            string strLog;
                            if (logData.UserID == -1)
                                strLog = string.Format("{0:d4}{1:d2}{2:d2}{3:d2}{4:d2}{5:d2}{6}", logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day, logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec, logData.UserID);
                            else
                                strLog = string.Format("{0:d4}{1:d2}{2:d2}{3:d2}{4:d2}{5:d2}{6:d3}", logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day, logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec, logData.UserID);

                            byte[] pPictureData = FindPictureFromLocalDisk(strLog);
                            SaveTerminalAccessLog(m_TerminalID, logData, pPictureData);

                            m_nSaveCount++;
                        }
                        else
                        {
                            m_nSkipCount++;
                        }
                    }
                    else
                    {
                        m_nSkipCount++;
                    }

                    m_nTotalCount++;
                    nSize += nLogDataSize;

                }
            }
            lblStatus.Text = string.Format("Total Log : {0},  Old Log : {1},  New Log : {2}", m_nTotalCount, m_nSkipCount, m_nSaveCount);
            return 0;
        }

        bool IsExistLog(Pk_log_data_30 logData, int terminalID)
        {
            byte[] d_UserID = new byte[4];
            byte[] dwLen = new byte[4];

            string strDate = string.Format("{0:d4}{1:d2}{2:d2}", logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day);
            string strTime = string.Format("{0:d2}{1:d2}{2:d2}", logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec);

            string strQuery;
            strQuery = string.Format("where C_Date = '{0}' and C_Time = '{1}' and L_TID = {2} and L_UID = {3}", strDate, strTime, terminalID, logData.UserID);
            byte dwError = SocketManager.UDBClient.dbRecordRead("tEnter", 1, strQuery,
                                        "L_UID", UDBClient.DefColType.COL_LONG, d_UserID, 4, dwLen);
            if ((byte)UDBClient.DefRsp.RSP_NODATA == dwError)
                return false;
            return true;
        }

        private byte[] FindPictureFromLocalDisk(string strLog)
        {
            byte[] pPictureData = null;
            string strPath = "";

            int nPos = m_strFolderPath.IndexOf("_logdata");
            if (nPos >= 0)
                strPath = m_strFolderPath + "\\mnt\\nand\\database\\log\\pictures\\";
            else
                strPath = m_strFolderPath + "\\log\\pictures\\";

            DirectoryInfo dInfo = new DirectoryInfo(strPath);
            if (dInfo.Exists)
            {
                System.IO.DirectoryInfo[] sdInfo = dInfo.GetDirectories("*", System.IO.SearchOption.AllDirectories);

                foreach (System.IO.DirectoryInfo info in sdInfo)
                {
                    string str = "";
                    if (strLog.Contains("-1"))
                        str = string.Format("{0}{1}\\UU{2}.jpg", strPath, info.Name, strLog);
                    else
                        str = string.Format("{0}{1}\\UR{2}.jpg", strPath, info.Name, strLog);
                    if (File.Exists(str))
                    {
                        FileManager fileMgr = new FileManager();
                        byte[] fileBuff = fileMgr.ReadByteArray(str, FileAccess.Read);
                        //Image img = Image.FromFile(str);
                        Picture_header ph = new Picture_header();
                        pPictureData = new byte[fileBuff.Length + Marshal.SizeOf(ph)];
                        ph.Type = new byte[4];
                        Common.memcpy(ph.Type, 0, Common.GetBytes("jpg"), 0, 3);
                        ph.Size = fileBuff.Length;
                        byte[] phBuff = DataManager.StructToByte(ph);

                        Common.memcpy(pPictureData, 0, phBuff, 0, Marshal.SizeOf(ph));
                        Common.memcpy(pPictureData, Marshal.SizeOf(ph), fileBuff, 0, fileBuff.Length);
                        return pPictureData;
                    }
                }
            }
            return pPictureData;
        }

        private int SaveTerminalAccessLog(int TerminalID, Pk_log_data_30 pLogData, byte[] pPictureData)
        {
            //byte dwRet = 0;
            byte[] d_UserName = new byte[SIZE.USER_NAME + 1];
            byte[] d_Unique = new byte[SIZE.USER_UNIQUEID + 1];
            byte[] d_Office = new byte[SIZE.OFFICE_CODE + 1];
            byte[] d_Post = new byte[SIZE.POST_CODE + 1];
            int d_UserID;
            int d_TerminalID;
            int d_MatchingType;
            int d_Mode;
            int d_Result;
            byte[] d_Type = new byte[4];
            byte[] d_Card = new byte[SIZE.CARDNUM + 1];
            int d_Etc;
            byte dwError;
            int nItem = lsvLog.Items.Count;
            byte[] dwLen = new byte[4];
            int nType;

            if (pLogData.TimeInfo.year != 65535)
            {
                string str;
                string strQuery;
                string strDate = string.Format("{0:d4}{1:d2}{2:d2}", pLogData.TimeInfo.year, pLogData.TimeInfo.mon, pLogData.TimeInfo.day);
                string strTime = string.Format("{0:d2}{1:d2}{2:d2}", pLogData.TimeInfo.hour, pLogData.TimeInfo.min, pLogData.TimeInfo.sec);
                d_Card = pLogData.RFID;
                d_TerminalID = TerminalID;
                d_UserID = pLogData.UserID;
                d_MatchingType = pLogData.MatchingType;
                d_Result = pLogData.Result;
                d_Mode = pLogData.Mode;
                bool isPicture = pPictureData != null ? true : false;
                d_Etc = pLogData.TimeInfo.dummy; // 식수모드
                nType = 1;
                string strUserName = "", strUnique = "";

                // Access Log
                byte[] l_name = new byte[4];
                byte[] l_unique = new byte[4];
                strQuery = string.Format("where L_ID = {0}", pLogData.UserID);
                dwError = SocketManager.UDBClient.dbRecordRead("tUser", 3, strQuery,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_UserName, d_UserName.Length, l_name,
                    "C_Unique", UDBClient.DefColType.COL_VCHAR, d_Unique, d_Unique.Length, l_unique,
                    "L_Type", UDBClient.DefColType.COL_LONG, d_Type, 4, dwLen);

                if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                {
                    strUserName = Common.GetString(d_UserName, 0, BitConverter.ToInt32(l_name, 0));
                    strUnique = Common.GetString(d_Unique, 0, BitConverter.ToInt32(l_unique, 0));

                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUserName);
                        strUserName = Common.GetString(tmpArr);
                        strUserName = strUserName.Replace("\0", "");
                        // 사원번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                        strUnique = Common.GetString(tmpArr);
                        strUnique = strUnique.Replace("\0", "");
                    }

                    nType = BitConverter.ToInt32(d_Type, 0);

                    if (nType == 0) // User Type
                    {
                        // 사원
                        strQuery = string.Format("where L_UID = {0}", pLogData.UserID);
                        dwError = SocketManager.UDBClient.dbRecordRead("tEmploye", 2, strQuery,
                            "C_Office", UDBClient.DefColType.COL_VCHAR, d_Office, d_Office.Length, dwLen,
                            "C_Post", UDBClient.DefColType.COL_VCHAR, d_Post, d_Post.Length, dwLen);
                    }
                    else
                    {
                        // 방문객
                        strQuery = string.Format("where L_UID = {0}", pLogData.UserID);
                        dwError = SocketManager.UDBClient.dbRecordRead("tVisitor", 2, strQuery,
                            "C_Office", UDBClient.DefColType.COL_VCHAR, d_Office, d_Office.Length, dwLen,
                            "C_Post", UDBClient.DefColType.COL_VCHAR, d_Post, d_Post.Length, dwLen);
                    }
                }

                string strEventTime = string.Format("{0} {1}", strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));
                ListViewItem lvi = new ListViewItem(strEventTime);
                lvi.Checked = true;
                //출입문 ID
                lvi.SubItems.Add(d_TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                //출입자 ID
                if (d_UserID < 0)
                    str = Global.NONE_DEFINED;
                else
                    str = d_UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                lvi.SubItems.Add(str);
                //출입자 NAME
                lvi.SubItems.Add(strUserName);
                //출입자 주민번호
                lvi.SubItems.Add(strUnique);
                //출입자 Class(User or Visitor)
                if (nType == 0)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                else if (nType == 1)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                else
                    str = Global.NONE_DEFINED;
                lvi.SubItems.Add(str);
                //출입 Mode
                if (d_Mode == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);
                else if (d_Mode == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2);
                else if (d_Mode == 3) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_ACCESS);
                else if (d_Mode == 4) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3);
                else if (d_Mode == 5) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4);
                else if (d_Mode == 48) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_0);
                else if (d_Mode == 49) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_1);
                else if (d_Mode == 50) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_2);
                else if (d_Mode == 51) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_3);
                else if (d_Mode == 52) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_4);
                else if (d_Mode == 53) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_5);
                else if (d_Mode == 54) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_6);
                else if (d_Mode == 55) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_7);
                else if (d_Mode == 56) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_8);
                else if (d_Mode == 57) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_9);
                else if (d_Mode == 64) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_0);
                else if (d_Mode == 65) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_1);
                else if (d_Mode == 66) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_2);
                else if (d_Mode == 67) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_3);
                else if (d_Mode == 68) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_4);
                else if (d_Mode == 69) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_5);
                else if (d_Mode == 70) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_6);
                else if (d_Mode == 71) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_7);
                else if (d_Mode == 72) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_8);
                else if (d_Mode == 73) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_9);
                else if (d_Mode > 100 && d_Mode <= 160)
                {
                    str = string.Format("Ext:{0:02}", d_Mode - 100);
                }
                else
                    str = Global.NONE_DEFINED;
                lvi.SubItems.Add(str);
                //출입 Type
                if (d_MatchingType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                else if (d_MatchingType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                else if (d_MatchingType == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
                else if (d_MatchingType == 3) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
                else if (d_MatchingType == 4) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE4);
                else if (d_MatchingType == 5) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                else if (d_MatchingType == 6) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                else str = Global.NONE_DEFINED;
                lvi.SubItems.Add(str);
                //출입 Result
                switch (d_Result)
                {
                    case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                    case 0x01: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER)); break;
                    case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); break;
                    case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); break;
                    case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); break;
                    case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); break;
                    case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); break;
                    case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); break;
                    case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); break;
                    case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); break;
                    case 0x21: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DURESS)); break;
                    default:
                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                        break;
                }

                Usb_log_info pLogInfo = new Usb_log_info();
                pLogInfo.LogData = pLogData;

                // 사진 데이터
                if (isPicture)
                {
                    lvi.ImageIndex = 0;

                    Picture_header ph = new Picture_header();
                    byte[] byteTempArr = new byte[Marshal.SizeOf(ph)];
                    Common.memcpy(byteTempArr, 0, pPictureData, 0, Marshal.SizeOf(ph));
                    DataManager.ByteToStruct(byteTempArr, ph);
                    pLogInfo.PictureDataLength = ph.Size + Marshal.SizeOf(ph);
                    Common.memcpy(pLogInfo.PictureData, 0, pPictureData, 0, pLogInfo.PictureDataLength);
                }

                lvi.Tag = pLogInfo;
                lvi.SubItems.Add(""); // 상태값
                lsvLog.Items.Add(lvi);
            }

            return 0;
        }

        private void SendLogData()
        {
            int ExtraLen = 0;

            if (m_ProcessingIndex < m_LogTotalCount)
            {
                lsvLog.EnsureVisible(m_ProcessingIndex);

                Usb_log_info pLogInfo = new Usb_log_info();
                //byte[] logBuff = (byte[])lsvLog.Items[m_ProcessingIndex].Tag;
                //DataManager.ByteToStruct(logBuff, pLogInfo);
                pLogInfo = (Usb_log_info)lsvLog.Items[m_ProcessingIndex].Tag;

                ExtraLen = Marshal.SizeOf(pLogInfo.LogData) + pLogInfo.PictureDataLength;

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)SocketManager.CMD.SEND_USBACCESSLOG;
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param1 = 0;
                ph.Param2 = 1;
                ph.Param3[0] = 0x02;
                ph.Param3[1] = 0x00;
                ph.Param3[3] = Common.IsValidPicture(pLogInfo.PictureData, pLogInfo.PictureDataLength) ? (byte)1 : (byte)0;
                ph.ErrorCode = Common.GetBytes("0000");
                ph.ExtraDataLen = (ushort)ExtraLen;
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(pLogInfo.LogData));
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(pLogInfo.PictureData, pLogInfo.PictureDataLength);

                byte[] exDataBuff = new byte[Marshal.SizeOf(pLogInfo.LogData) + pLogInfo.PictureDataLength];
                Common.memcpy(exDataBuff, 0, DataManager.StructToByte(pLogInfo.LogData), 0, Marshal.SizeOf(pLogInfo.LogData));
                Common.memcpy(exDataBuff, Marshal.SizeOf(pLogInfo.LogData), pLogInfo.PictureData, 0, pLogInfo.PictureDataLength);

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), exDataBuff, false);
                timer_event.Start();
            }
        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USBACCESSLOG;
            ph.ClientID = SystemConfig.CID;
            ph.ErrorCode = Common.GetBytes("1010");
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }

        private void ImportLogFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }


    }
}
