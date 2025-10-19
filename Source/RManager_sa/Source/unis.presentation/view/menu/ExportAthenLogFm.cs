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
using unis.socket.client;
using unis.common.converter;
using unis.common.file_IO;

namespace unis.presentation.view.menu
{
    public partial class ExportAthenLogFm : BasicStyleFm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public ExportAthenLogFm()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAKE_LOG_FILE);

            // Text 변경
            lblFromTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            btnCreate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CREATE);

            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            cbbResult.SelectedIndex = 0;

        }

        public override void InitFont()
        {
            /*
            Font font = new Font(SystemConfig.RemoteConfig.General.FontName,
                SystemConfig.RemoteConfig.General.FontSize,
                SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular);
            this.Font = font;
            */
            base.InitFont();
            this.Font = base.Font;
            btnCreate.Font = Font;
        }


        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void btnCreate_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            dtpStart.Value = new DateTime(dtpStart.Value.Year, dtpStart.Value.Month, dtpStart.Value.Day);
            dtpEnd.Value = new DateTime(dtpEnd.Value.Year, dtpEnd.Value.Month, dtpEnd.Value.Day);
            TimeSpan ts = dtpEnd.Value - dtpStart.Value;

            if (ts.TotalDays < 0)
            {
                dtpEnd.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            if (ts.TotalDays > 99) // 최대 99일 적용
            {
                dtpEnd.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_99));
                return;
            }

            //SetText(GetDlgItem(IDC_ST_STATUS), MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT));

            // 기간 지정	
            string strPeriod1 = dtpStart.Value.ToString("yyyyMMdd");
            string strPeriod2 = dtpEnd.Value.ToString("yyyyMMdd");

            // 전체 로그 카운트 읽기
            string strQ;
            strQ = string.Format(" where C_Date >= '{0}' and C_Date <= '{1}' ", strPeriod1, strPeriod2);
            if (cbbResult.SelectedIndex == 1)
                strQ = strQ + "and L_Result = 0";
            else if (cbbResult.SelectedIndex == 2)
                strQ = strQ + " and L_Result <> 0";

            byte[] d_totCount = new byte[4];
            byte[] len = new byte[4];
            byte retVal = SocketManager.UDBClient.dbRecordRead("tEnter", 1, strQ,
                                    "COUNT(*)", UDBClient.DefColType.COL_LONG, d_totCount, d_totCount.Length, len);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[R:tEnter] Fail to get record count");
                return;
            }
            int totCount = BitConverter.ToInt32(d_totCount, 0);
            if (totCount == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NODATA_PROCESS));
                return;
            }

            prbProcess.Maximum = totCount;

            // 파일 지정
            //string sPath;
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Data Files (*.dat) |*.dat|XML Files (*.xml) |*.xml";
            sfd.Title = "Save log data";
            sfd.FileName = string.Format("log_{0}", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {// 기록을 모두 읽어들이면서 저장함

                if (sfd.FileName.EndsWith("dat") == false && sfd.FileName.EndsWith("xml") == false) MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                //if (sfd.FileName.EndsWith("xml") == false) MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));

                System.IO.File.Delete(sfd.FileName);

                string strFileFormat = sfd.FileName.Remove(0, sfd.FileName.Length - 3).ToLower();

                bool bResult = true;
                int curCount = 0;
                byte[] bufRec = new byte[184]; // 1Record size = 184 Device 추가
                int bufIdx;
                byte checksum = 0;
                if (strFileFormat == "dat")
                {
                    byte[] tmpBuff = new byte[4];
                    Common.memcpy(tmpBuff, 0, totCount);
                    FileManager fileMgr = new FileManager();
                    fileMgr.WriteByteArray(sfd.FileName, tmpBuff, 4);
                    checksum += DataManager.GetExtraCheckSum(tmpBuff, tmpBuff.Length);

                }
                AthenticationLogs athenLogs = new AthenticationLogs();

                // 사용되는 Buffer
                byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
                byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
                byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
                byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];

                byte[] d_userName; byte[] l_name = new byte[4];
                byte[] d_userUnique; byte[] l_unique = new byte[4];
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    d_userName = new byte[SIZE.USER_NAME + 1];
                    d_userUnique = new byte[SIZE.USER_UNIQUEID + 1];
                }
                else
                {
                    d_userName = new byte[SIZE.NAME + 1];
                    d_userUnique = new byte[SIZE.UNIQUEID + 1];
                }

                byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
                byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
                byte[] d_card = new byte[SIZE.CARDNUM + 1]; byte[] l_card = new byte[4];
                byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
                byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
                byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
                byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
                byte[] d_etc = new byte[4]; byte[] l_etc = new byte[4];
                byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4]; // 사진은 무조건 없음으로 처리함
                byte[] d_device = new byte[4]; byte[] l_device = new byte[4];

                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tEnter", 16, strQ,        // 더미리더 추가 190827 otk
                                    "C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                                    "C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                                    "L_TID", UDBClient.DefColType.COL_LONG, d_tid, 4, l_tid,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, 4, l_uid,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_userName, d_userName.Length, l_name,
                                    "C_Unique", UDBClient.DefColType.COL_VCHAR, d_userUnique, d_userUnique.Length, l_unique,
                                    "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                                    "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
                                    "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                                    "L_UserType", UDBClient.DefColType.COL_LONG, d_user, 4, l_user,
                                    "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, 4, l_mode,
                                    "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, 4, l_type,
                                    "L_Result", UDBClient.DefColType.COL_LONG, d_result, 4, l_result,
                                    "L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, 4, l_ispicture,
                                    "L_Device", UDBClient.DefColType.COL_LONG, d_device, 4, l_device,
                                    "L_Etc", UDBClient.DefColType.COL_LONG, d_etc, 4, l_etc);
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strName = Common.GetString(d_userName, 0, BitConverter.ToInt32(l_name, 0));
                            string strUnique = Common.GetString(d_userUnique, 0, BitConverter.ToInt32(l_unique, 0));

                            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                            {
                                // 이름
                                byte[] tmpArr = new byte[65];
                                unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                                strName = Common.GetString(tmpArr);
                                strName = strName.Replace("\0", "");
                                // 고유번호
                                Array.Clear(tmpArr, 0, tmpArr.Length);
                                unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                                strUnique = Common.GetString(tmpArr);
                                strUnique = strUnique.Replace("\0", "");
                            }


                            if (strFileFormat == "dat")
                            {
                                bufIdx = 0;
                                Array.Clear(bufRec, 0, bufRec.Length);
                                Common.memcpy(bufRec, bufIdx, d_date, 0, 8); bufIdx += 8;
                                Common.memcpy(bufRec, bufIdx, d_time, 0, 6); bufIdx += 6;
                                Common.memcpy(bufRec, bufIdx, d_tid, 0, 4); bufIdx += 4;
                                Common.memcpy(bufRec, bufIdx, d_uid, 0, 4); bufIdx += 4;
                                int nLength = Common.GetLength(strName);
                                Common.memcpy(bufRec, bufIdx, Common.GetBytes(strName), 0, nLength < 30 ? nLength : 30); bufIdx += 30;
                                nLength = Common.GetLength(strUnique);
                                Common.memcpy(bufRec, bufIdx, Common.GetBytes(strUnique), 0, nLength < 20 ? nLength : 20); bufIdx += 20;
                                Common.memcpy(bufRec, bufIdx, d_office, 0, 30); bufIdx += 30;
                                Common.memcpy(bufRec, bufIdx, d_post, 0, 30); bufIdx += 30;
                                Common.memcpy(bufRec, bufIdx, d_card, 0, 24); bufIdx += 24;
                                Common.memcpy(bufRec, bufIdx, d_user, 0, 4); bufIdx += 4;
                                Common.memcpy(bufRec, bufIdx, d_mode, 0, 4); bufIdx += 4;
                                Common.memcpy(bufRec, bufIdx, d_type, 0, 4); bufIdx += 4;
                                Common.memcpy(bufRec, bufIdx, d_result, 0, 4); bufIdx += 4;
                                Common.memcpy(bufRec, bufIdx, d_ispicture, 0, 4); bufIdx += 4;
                                Common.memcpy(bufRec, bufIdx, d_device, 0, 4); bufIdx += 4;     // 더미리더추가 190827 otk
                                Common.memcpy(bufRec, bufIdx, d_etc, 0, 4); bufIdx += 4;
                                checksum += DataManager.GetExtraCheckSum(bufRec, bufIdx);
                                FileManager fileMgr = new FileManager();
                                fileMgr.WriteByteArray(sfd.FileName, bufRec, bufIdx, System.IO.FileMode.Append);
                            }
                            else
                            {
                                AthenticationLog athentiLog = new AthenticationLog();
                                athentiLog.Date = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                                athentiLog.Time = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                                athentiLog.TID = BitConverter.ToInt32(d_tid, 0);
                                athentiLog.UID = BitConverter.ToInt32(d_uid, 0);
                                //athentiLog.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                                athentiLog.Name = strName;
                                athentiLog.Unique = strUnique;
                                athentiLog.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                                athentiLog.Office = athentiLog.Office.Replace("\0", "");
                                athentiLog.Post = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                                athentiLog.Post = athentiLog.Post.Replace("\0", "");
                                athentiLog.Card = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                                athentiLog.Card = athentiLog.Card.Replace("\0", "");
                                athentiLog.UserType = BitConverter.ToInt32(d_user, 0);
                                athentiLog.Mode = BitConverter.ToInt32(d_mode, 0);
                                athentiLog.MatchingType = BitConverter.ToInt32(d_type, 0);
                                athentiLog.Result = BitConverter.ToInt32(d_result, 0);
                                athentiLog.Device = BitConverter.ToInt32(d_device, 0);      // 더미리더표시 추가 190827 otk
                                athentiLog.Etc = BitConverter.ToInt32(d_etc, 0);
                                athenLogs.Add(athentiLog);
                            }

                            curCount++;
                            lblStatus.Text = string.Format("{0} {1}/{2}", Global.strProcessing, curCount, totCount);
                            prbProcess.Value = curCount;
                            lblStatus.Refresh();
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[FR:tEnter] Fail to read Access_LOG");
                        bResult = false;
                    }
                }
                finally
                { retVal = SocketManager.UDBClient.dbFetchEnd(); }

                if (bResult)
                {
                    if (strFileFormat == "dat")
                    {
                        byte[] tmpBuff = new byte[1];
                        tmpBuff[0] = checksum;
                        FileManager fileMgr = new FileManager();
                        fileMgr.WriteByteArray(sfd.FileName, tmpBuff, 1, System.IO.FileMode.Append);

                    }
                    else
                    {
                        XmlManager.XMLSerialize(sfd.FileName, athenLogs, typeof(AthenticationLogs));
                    }
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    System.IO.File.Delete(sfd.FileName);
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));
                }

                if (bResult)
                {
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_CREATE_LOGFILE, LOG.PROC_INSERT, strPeriod1 + strPeriod2);

                }
                else
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS);

            }

        }

    }

}
