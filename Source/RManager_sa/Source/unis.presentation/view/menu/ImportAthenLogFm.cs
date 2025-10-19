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
using unis.common.converter;
using unis.socket.client;
using unis.socket;
using unis.common.file_IO;

namespace unis.presentation.view.menu
{
    public partial class ImportAthenLogFm : BasicStyleFm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        AthenticationLogs m_athentiLogs;
        byte[] m_bufRec;

        public ImportAthenLogFm()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MERGE_LOG_FILE);

            // Text 변경
            lblFileName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME);
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnMerge.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MERGE);
        }

        public override void InitFont()
        {
            /*
            Font font = new Font(SystemConfig.RemoteConfig.General.FontName,
                SystemConfig.RemoteConfig.General.FontSize,
                SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular);
            this.Font = font;

            btnMerge.Font = Font;
            */
            base.InitFont();
            this.Font = base.Font;
            btnMerge.Font = Font;
        }

        public void InitData()
        { }

        public void Destroy()
        { }
        #endregion

        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Data Files (*.dat) |*.dat|XML Files (*.xml) |*.xml";
                ofd.Title = "Merge log data";

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    string strFileFormat = ofd.FileName.Remove(0, ofd.FileName.Length - 3).ToLower();
                    if (strFileFormat == "dat")
                    {
                        int bufSize = 184;  // 더미리더 180 -> 185로 변경
                        byte checksum = 0;

                        //m_bufRec = new byte[256]; // 1Record size = 180                 
                        FileManager fileMgr = new FileManager();
                        m_bufRec = fileMgr.ReadByteArray(ofd.FileName, System.IO.FileAccess.Read);
                        if (m_bufRec.Length < 4)
                        {
                            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILEREAD);
                            return;
                        }
                        byte[] tmpBuff = new byte[4];
                        Common.memcpy(tmpBuff, 0, m_bufRec, 0, 4);
                        int totCount = BitConverter.ToInt32(tmpBuff, 0);

                        if (m_bufRec.Length != (4 + (totCount * bufSize) + 1))
                        {
                            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILEREAD);
                            return;
                        }

                        tmpBuff = new byte[4];
                        Common.memcpy(tmpBuff, 0, m_bufRec, 0, 4);
                        checksum += DataManager.GetExtraCheckSum(tmpBuff, tmpBuff.Length);

                        for (int i = 0; i < totCount; i++)
                        {
                            tmpBuff = new byte[bufSize];
                            Common.memcpy(tmpBuff, 0, m_bufRec, i * bufSize + 4, bufSize);
                            checksum += DataManager.GetExtraCheckSum(tmpBuff, bufSize);
                        }
                        if (checksum != m_bufRec[m_bufRec.Length - 1])
                        {
                            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRM_MODIFIED_FILE),"",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                            {
                                lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILEREAD);
                                m_bufRec = null;
                                return;
                            }
                        }

                        lblStatus.Text = "";
                        lblCount.Text = totCount.ToString();
                        prbProcess.Maximum = totCount;
                        prbProcess.Value = 0;
                    }
                    else
                    {
                        m_athentiLogs = (AthenticationLogs)XmlManager.XMLDeserialize(ofd.FileName, typeof(AthenticationLogs));
                        lblCount.Text = m_athentiLogs.Count().ToString();
                        prbProcess.Maximum = m_athentiLogs.Count();
                        prbProcess.Value = 0;
                    }

                    txtPath.Text = ofd.FileName;
                }
                ofd.Dispose();
            }
            catch(Exception ex)
            {
                MessageBoxEx.Show(Common.ExtractExceptionMsg(ex), MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILEREAD));
                //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILEOPEN));

            }
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPath.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_FILEOPEN));
                return;
            }


            btnMerge.Enabled = false;

            // 통상은 UNIS에 직접 넣음(단 커스트마이징등 데이타 입력시 별도 처리가 필요한 곳은 Temp에 삽입함 ==> 서버가 프로세서 처리하면서 넣음)
            bool bUnisTemp = false; // true;


            UDBClient unisTemp = null;
            if (bUnisTemp)
            {
                unisTemp = new UDBClient("Import auth log");
                string Version = "";

                if (unisTemp.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version) == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (unisTemp.dbConnect(Global.UNIS_Temp, Global.UNIS_Temp_User, Global.UNIS_Temp_Pwd) == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                    }
                    else bUnisTemp = false;
                }
                else bUnisTemp = false;

            }

            bool bResult = true;
            // 데이타 읽어서 반영 ==> udbTemp에 넣음(다른 작업 그대로 수행토록)
            string strFileFormat = txtPath.Text.Remove(0, txtPath.Text.Length - 3).ToLower();
            if (strFileFormat == "dat")
            {
                bResult = MergeDatData(bUnisTemp, unisTemp);
            }
            else
            {
                if (m_athentiLogs == null || m_athentiLogs.Count() < 1)
                {
                    MessageBoxEx.Show("There is no log to be merged.");
                    return;
                }

                bResult = MergeXmlData(bUnisTemp, unisTemp);
            }

            if (bResult)
            {
                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_MERGE_LOGFILE, LOG.PROC_INSERT, lblCount.Text+" Count", txtPath.Text);

                lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
            }
            else
                lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS);

            btnMerge.Enabled = true;

            if (bUnisTemp)
            {
                unisTemp.dbDisconnect();
                unisTemp.svrDisconnect();
            }
        }

        private bool MergeDatData(bool bUnisTemp, UDBClient unisTemp)
        {
            bool bResult = true;
            int bufSize = 184;
            int totCount = Convert.ToInt32(lblCount.Text), curCount = 0;
            int bufIdx = 0;
            int longSize = 4;

            byte retVal;
            byte[] d_date = new byte[SIZE.DATEONLY];
            byte[] d_time = new byte[SIZE.TIMEONLY];
            byte[] d_tid = new byte[4];
            byte[] d_uid = new byte[4];
            
            //byte[] d_name = new byte[SIZE.NAME];
            //byte[] d_userName = new byte[SIZE.USER_NAME];
            //byte[] d_unique = new byte[SIZE.UNIQUEID];
            //byte[] d_userUnique = new byte[SIZE.USER_UNIQUEID];

            byte[] d_userName; int l_userName = SIZE.NAME;
            byte[] d_userUnique; int l_userUnique = SIZE.UNIQUEID;
            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
            {
                d_userName = new byte[SIZE.USER_NAME];
                d_userUnique = new byte[SIZE.USER_UNIQUEID];
            }
            else
            {
                d_userName = new byte[SIZE.NAME];
                d_userUnique = new byte[SIZE.UNIQUEID];
            }


            byte[] d_office = new byte[SIZE.OFFICE_CODE];
            byte[] d_post = new byte[SIZE.POST_CODE];
            byte[] d_card = new byte[SIZE.CARDNUM];
            byte[] d_user = new byte[4];
            byte[] d_mode = new byte[4];
            byte[] d_type = new byte[4];
            byte[] d_result = new byte[4];
            byte[] d_ispicture = new byte[4];
            byte[] d_device = new byte[4];      //더미리더표시 추가 190827 otk
            byte[] d_etc = new byte[4];
            byte[] len = new byte[4];

            for (int idx = 0; idx < totCount; idx++)
            {
                // 버퍼 초기화
                Array.Clear(d_date, 0x00, d_date.Length);
                Array.Clear(d_time, 0x00, d_time.Length);
                Array.Clear(d_tid, 0, d_tid.Length);
                Array.Clear(d_uid, 0, d_uid.Length);
                Array.Clear(d_userName, 0x00, d_userName.Length);
                Array.Clear(d_userUnique, 0x00, d_userUnique.Length);
                Array.Clear(d_office, 0x00, d_office.Length);
                Array.Clear(d_post, 0x00, d_post.Length);
                Array.Clear(d_card, 0x00, d_card.Length);
                Array.Clear(d_user, 0, d_user.Length);
                Array.Clear(d_mode, 0, d_mode.Length);
                Array.Clear(d_type, 0, d_type.Length);
                Array.Clear(d_result, 0, d_result.Length);
                Array.Clear(d_ispicture, 0, d_ispicture.Length);
                Array.Clear(d_device, 0, d_device.Length);      //더미리더표시 추가 190827 otk
                Array.Clear(d_etc, 0, d_etc.Length);

                bufIdx = idx * bufSize + 4;
                Common.memcpy(d_date, 0, m_bufRec, bufIdx, 8); bufIdx += 8;
                Common.memcpy(d_time, 0, m_bufRec, bufIdx, 6); bufIdx += 6;
                Common.memcpy(d_tid, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_uid, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_userName, 0, m_bufRec, bufIdx, 30); bufIdx += 30;
                Common.memcpy(d_userUnique, 0, m_bufRec, bufIdx, 20); bufIdx += 20;
                Common.memcpy(d_office, 0, m_bufRec, bufIdx, 30); bufIdx += 30;
                Common.memcpy(d_post, 0, m_bufRec, bufIdx, 30); bufIdx += 30;
                Common.memcpy(d_card, 0, m_bufRec, bufIdx, 24); bufIdx += 24;
                Common.memcpy(d_user, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_mode, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_type, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_result, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_ispicture, 0, m_bufRec, bufIdx, 4); bufIdx += 4;
                Common.memcpy(d_device, 0, m_bufRec, bufIdx, 4); bufIdx += 4;   //더미리더표시 추가 190827 otk     
                Common.memcpy(d_etc, 0, m_bufRec, bufIdx, 4); bufIdx += 4;               
                                
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // 이름 암호화      
                    byte[] tmpArr = new byte[65];
                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, Common.GetString(d_userName));
                    d_userName = (byte[])tmpArr.Clone();
                    l_userName=64;

                    // UNIQE 암호화      
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, Common.GetString(d_userUnique));
                    d_userUnique = (byte[])tmpArr.Clone();
                    l_userUnique=64;
                }


                if (bUnisTemp) // UNIS_Temp에 넣어둠 ==> 서버에서 알아서 진행함
                {
                    retVal = unisTemp.dbRecordWrite("tEnter", 16,       // 더미리도 추가 15 -> 16 190827 otk
                                        "C_Date", UDBClient.DefColType.COL_CHAR, d_date, Common.GetLength(d_date),
                                        "C_Time", UDBClient.DefColType.COL_CHAR, d_time, Common.GetLength(d_time),
                                        "L_TID", UDBClient.DefColType.COL_LONG, d_tid, longSize,
                                        "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize,
                                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_userName, l_userName,
                                        "C_Unique", UDBClient.DefColType.COL_VCHAR, d_userUnique, l_userUnique,
                                        "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                                        "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                                        "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, Common.GetLength(d_card),
                                        "L_UserType", UDBClient.DefColType.COL_LONG, d_user, longSize,
                                        "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, longSize,
                                        "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, longSize,
                                        "L_Result", UDBClient.DefColType.COL_LONG, d_result, longSize,
                                        "L_IsPicture", UDBClient.DefColType.COL_LONG, 0, longSize,
                                        "L_Device", UDBClient.DefColType.COL_LONG, 0, longSize,
                                        "L_Etc", UDBClient.DefColType.COL_LONG, d_etc, longSize);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        curCount++;
                    }
                    else
                    {
                        log.Error("[W:tEnter] Fail to insert record at UNIS_Temp");
                        bResult = false;
                    }
                }
                else // UNIS에 직접 기록함
                {
                    // 기존 기록 있는지 확인
                    byte[] tid = new byte[4]; byte[] l_tid = new byte[4];
                    string strDate = Common.GetString(d_date, 0, 8);
                    string strTime = Common.GetString(d_time, 0, 6);
                    int nTid = BitConverter.ToInt32(d_tid, 0);
                    int nUid = BitConverter.ToInt32(d_uid, 0);
                    string strQ = string.Format(" where C_Date = '{0}' and C_Time = '{1}' and L_TID = {2} and L_UID = {3}", strDate, strTime, nTid, nUid);
                    retVal = SocketManager.UDBClient.dbRecordRead("tEnter", 1, strQ,
                        "L_TID", UDBClient.DefColType.COL_LONG, tid, tid.Length, l_tid);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // 있으면 패스
                    {
                        curCount++;
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // 없으면 삽입
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("tEnter", 16,       // 더미리도 추가 15 -> 16 190827 otk
                                    "C_Date", UDBClient.DefColType.COL_CHAR, d_date, Common.GetLength(d_date),
                                    "C_Time", UDBClient.DefColType.COL_CHAR, d_time, Common.GetLength(d_time),
                                    "L_TID", UDBClient.DefColType.COL_LONG, d_tid, longSize,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_userName, Common.GetLength(d_userName),
                                    "C_Unique", UDBClient.DefColType.COL_VCHAR, d_userUnique, Common.GetLength(d_userUnique),
                                    "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                                    "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                                    "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, Common.GetLength(d_card),
                                    "L_UserType", UDBClient.DefColType.COL_LONG, d_user, longSize,
                                    "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, longSize,
                                    "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, longSize,
                                    "L_Result", UDBClient.DefColType.COL_LONG, d_result, longSize,
                                    "L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, longSize,
                                    "L_Device", UDBClient.DefColType.COL_LONG, d_device, longSize,
                                    "L_Etc", UDBClient.DefColType.COL_LONG, d_etc, longSize);
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            curCount++;
                        }
                        else
                        {
                            log.Error("[W:tEnter] Fail to insert record");
                            bResult = false;
                        }
                    }
                    else
                    {
                        log.Error("[R:tEnter] Fail to get record");
                        bResult = false;
                    }
                }
                lblStatus.Text = string.Format("{0} {1}/{2}", Global.strProcessing, curCount, totCount);
                lblStatus.Refresh();
                prbProcess.Value = curCount;

                if (!bResult)
                    return false;
            }

            return bResult;
        }

        private bool MergeXmlData(bool bUnisTemp, UDBClient unisTemp)
        {
            bool bResult = true;
            int totCount = 0, curCount = 0;

            byte retVal;
            string d_date;
            string d_time;
            int d_tid;
            int d_uid;
            string d_name;
            string d_unique;
            string d_office;
            string d_post;
            string d_card;
            int d_user;
            int d_mode;
            int d_type;
            int d_result;
            int d_ispicture = 0;
            int d_etc;
            int longSize = 4;

            foreach (AthenticationLog item in m_athentiLogs.GetCodeNames())
            {
                d_date = item.Date;
                d_time = item.Time;
                d_tid = item.TID;
                d_uid = item.UID;
                d_name = item.Name;
                d_unique = item.Unique;
                d_office = item.Office;
                d_post = item.Post;
                d_card = item.Card;
                d_user = item.UserType;
                d_mode = item.Mode;
                d_type = item.MatchingType;
                d_result = item.Result;
                d_etc = item.Etc;


                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // UNIQE 암호화      
                    byte[] tmpArr = new byte[65];
                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, d_name);
                    d_name = Common.GetString(tmpArr);
                    d_name = d_name.Replace("\0", "");
                    // UNIQE 암호화      
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, d_unique);
                    d_unique = Common.GetString(tmpArr);
                    d_unique = d_unique.Replace("\0", "");
                   
                }


                if (bUnisTemp) // UNIS_Temp에 넣어둠 ==> 서버에서 알아서 진행함
                {
                    retVal = unisTemp.dbRecordWrite("tEnter", 15,
                                "C_Date", UDBClient.DefColType.COL_CHAR, d_date, Common.GetLength(d_date),
                                "C_Time", UDBClient.DefColType.COL_CHAR, d_time, Common.GetLength(d_time),
                                "L_TID", UDBClient.DefColType.COL_LONG, d_tid, longSize,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                                "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                                "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                                "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                                "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, Common.GetLength(d_card),
                                "L_UserType", UDBClient.DefColType.COL_LONG, d_user, longSize,
                                "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, longSize,
                                "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, longSize,
                                "L_Result", UDBClient.DefColType.COL_LONG, d_result, longSize,
                                "L_IsPicture", UDBClient.DefColType.COL_LONG, 0, longSize,
                                "L_Etc", UDBClient.DefColType.COL_LONG, d_etc, longSize);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        curCount++;
                    }
                    else
                    {
                        log.Error("[W:tEnter] Fail to insert record at UNIS_Temp");
                        bResult = false;
                    }
                }
                else // UNIS에 직접 기록함
                {
                    // 기존 기록 있는지 확인
                    string strQ;
                    byte[] tid = new byte[4]; byte[] l_tid = new byte[4];
                    strQ = string.Format(" where C_Date = '{0}' and C_Time = '{1}' and L_TID = {2} and L_UID = {3}", d_date, d_time, d_tid, d_uid);
                    retVal = SocketManager.UDBClient.dbRecordRead("tEnter", 1, strQ,
                        "L_TID", UDBClient.DefColType.COL_LONG, tid, tid.Length, l_tid);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // 있으면 패스
                    {
                        curCount++;
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // 없으면 삽입
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("tEnter", 15,
                                    "C_Date", UDBClient.DefColType.COL_CHAR, d_date, Common.GetLength(d_date),
                                    "C_Time", UDBClient.DefColType.COL_CHAR, d_time, Common.GetLength(d_time),
                                    "L_TID", UDBClient.DefColType.COL_LONG, d_tid, longSize,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                                    "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                                    "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                                    "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                                    "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, Common.GetLength(d_card),
                                    "L_UserType", UDBClient.DefColType.COL_LONG, d_user, longSize,
                                    "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, longSize,
                                    "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, longSize,
                                    "L_Result", UDBClient.DefColType.COL_LONG, d_result, longSize,
                                    "L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, longSize,
                                    "L_Etc", UDBClient.DefColType.COL_LONG, d_etc, longSize);


                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            curCount++;
                        }
                        else
                        {
                            log.Error("[W:tEnter] Fail to insert record");
                            bResult = false;
                        }
                    }
                    else
                    {
                        log.Error("[R:tEnter] Fail to get record");
                        bResult = false;
                    }
                }
                lblStatus.Text = string.Format("{0} {1}/{2}", Global.strProcessing, curCount, totCount);
                lblStatus.Refresh();

                prbProcess.Value = curCount;
                if (!bResult)
                    break;
            }
            return bResult;
        }
    }
}
