using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common.file_IO;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;
using System.Runtime.InteropServices;
using unis.common.converter;
using unis.presentation.popup;

namespace unis.presentation.view.monitor
{
    public partial class AuthentiLogListFm_DockStyle : Form
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        string[] m_listColumn = { "TDS_TERMINAL", "TDS_USERID", "TDS_NAME", "TDC_UNIQUE_NUMBER", "TDS_ACCESSGROUP", "TDS_CLASS", "TDS_MODE", "TDS_TYPE", "TDS_RESULT", "TDC_EXTERNAL_DEVICE", "TDC_OVERCOUNT" };
        List<string> m_colLst;

        enum Col : int
        {
            MNT_TIME = 0,
            MNT_TERMINAL,
            MNT_USERID,
            MNT_USERNAME,
            MNT_UNIQUE,
            MNT_GROUP,
            MNT_CLASS,
            MNT_MODE,
            MNT_TYPE,
            MNT_RESULT,
            MNT_REMARK,
            MNT_OVERCOUNT,
        };

        public AuthentiLogListFm_DockStyle()
        {
            InitializeComponent();

            //SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onClientInfo);


            FileManager fileMgr = new FileManager();
            string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strReadDat))
            {
                m_colLst = new List<string>();
                foreach (string item in m_listColumn)
                {
                    m_colLst.Add(item);
                }
            }
            else
            {
                string[] strTemp = strReadDat.Split(new char[] { ',' });
                m_colLst = strTemp.ToList();
            }
            AddLatestAuthentiLog();
        }

        public void InitControlText()
        {
            int cCount = 1;
            this.lsvEvent.Columns.Clear();

            ColumnHeader column;
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText("TDS_TIME"); // m_ResourceManager.GetString(item);
            column.Width = 150;
            column.TextAlign = HorizontalAlignment.Center;
            column.ImageIndex = cCount++;
            this.lsvEvent.Columns.Add(column);

            foreach (string item in m_listColumn)
            {
                if (m_colLst.Count < 2 || m_colLst.Contains(item))
                {
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                    column.Width = 100;
                    column.TextAlign = HorizontalAlignment.Center;
                    column.ImageIndex = cCount++;
                    this.lsvEvent.Columns.Add(column);

                }
                else // 포함 안됨
                {
                    //column = new ColumnHeader();
                    //column.Text = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                    //column.Width = 0;
                    //column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    //this.lsvEmployee.Columns.Add(column);
                    cCount++;
                }
            }
        }

        #region Context Menu
        private void mnuClear_Click(object sender, EventArgs e)
        {
            lsvEvent.Items.Clear();
        }

        private void mnuSetColumn_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Monitoring);
            if (setColumn.ShowDialog() == DialogResult.OK)
            {
                lsvEvent.Items.Clear();

                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath));
                string[] strTemp = strReadDat.Split(new char[] { ',' });
                m_colLst = strTemp.ToList();
                InitControlText();
            }
        }
        #endregion

        public void AddCertifyResult(int TerminalID, Pk_log_data_30 logData, byte[] pPictureData, string strTName, string strUName, string strUnique, string strAccess, long nUserType)
        {
            string strEventTime;

            string str = "";//, strTemp;
            string szQuery;

            // 모니터링에 로그 표시 (최대 개수가 넘으면 마지막 리스트 제거)
            if (lsvEvent.Items.Count > SystemConfig.RemoteConfig.General.MonitorLstMaxCnt && SystemConfig.RemoteConfig.General.MonitorLstMaxCnt > 0)
                this.SafeInvoke(l => lsvEvent.Items.RemoveAt(SystemConfig.RemoteConfig.General.MonitorLstMaxCnt));

            // 인증 시각
            strEventTime = string.Format("{0}-{1}-{2} {3}:{4}:{5}", logData.TimeInfo.year, logData.TimeInfo.mon.ToString().PadLeft(2, '0'), logData.TimeInfo.day.ToString().PadLeft(2, '0'), logData.TimeInfo.hour.ToString().PadLeft(2, '0'), logData.TimeInfo.min.ToString().PadLeft(2, '0'), logData.TimeInfo.sec.ToString().PadLeft(2, '0'));

            // 테일게이트 검사 2012-03-27 kyc
            if (logData.MatchingType == 0xA1/*0x00:insert , 0xA1:update*/)
            {
                szQuery = null;

                for (int i = 0; i < 50; i++)
                {
                    string strTerminalID, strDate, strUserID;

                    strDate = lsvEvent.Items[i].SubItems[(int)Col.MNT_TIME].Text;
                    strUserID = lsvEvent.Items[i].SubItems[(int)Col.MNT_USERID].Text;
                    strTerminalID = lsvEvent.Items[i].SubItems[(int)Col.MNT_TERMINAL].Text;

                    if (strEventTime == strDate)
                    {
                        strTerminalID = strTerminalID.Remove(SystemConfig.ServerConfig.tidCipher, strTerminalID.Length - SystemConfig.ServerConfig.tidCipher);
                        if (logData.JobCode == int.Parse(strTerminalID))
                        {
                            if (logData.UserID == int.Parse(strUserID))
                            {
                                string strPassCount;
                                strPassCount = string.Format("{0}", logData.InCount/*OverCount*/);

                                lsvEvent.Items[i].SubItems[(int)Col.MNT_OVERCOUNT].Text = strPassCount;

                                if (logData.InCount > 1)
                                    lsvEvent.Items[i].ForeColor = Color.Red;

                                if (true)//SystemConfig.RemoteConfig.AlarmPopup.TailGate)
                                {
                                    if (AlarmPopup.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
                                    {
                                        AlarmPopup.Close(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);                                        
                                    }
                                    AlarmPopupFm alarmPopupDlg = new AlarmPopupFm(TerminalID, logData.UserID, strDate, "Unauthorized access", "");
                                    alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
                                    AlarmPopup.Insert(alarmPopupDlg);
                                    AlarmPopup.Show();
                                }

                                //CRect  rectListView;
                                //CStatic *pStatic;
                                //pStatic= (CStatic *)GetDlgItem(IDC_LC_RESULT); 
                                //pStatic->GetWindowRect(rectListView);
                                //ScreenToClient(&rectListView);	

                                //InvalidateRect(rectListView,TRUE);
                                return;
                            }
                        }
                    }
                }
                return;
            }
            // 테일게이트 검사 끝

            ListViewItem lvi = new ListViewItem(strEventTime);

            // 단말기 정보 표시
            if (m_colLst.Contains("TDS_TERMINAL"))
            {
                str = string.Format("{0} : {1}", TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strTName);
                lvi.SubItems.Add(str);
            }

            // 사용자 ID
            if (m_colLst.Contains("TDS_USERID"))
            {
                if (logData.UserID > 0)
                    str = logData.UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                else
                    str = Global.NONE_DEFINED;
                lvi.SubItems.Add(str);
            }

            // User Info
            if (m_colLst.Contains("TDS_NAME"))
                lvi.SubItems.Add(strUName);
            if (m_colLst.Contains("TDC_UNIQUE_NUMBER"))
                lvi.SubItems.Add(strUnique);
            if (m_colLst.Contains("TDS_ACCESSGROUP"))
                lvi.SubItems.Add(strAccess);

            //인증모드
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(TerminalID);
            if (t.FnMeal == 1)
            {
                // 사용자 구분 ==> 식사 구분으로 사용(방문객은 무조건 인증 실패)
                switch (logData.TimeInfo.dummy)
                {
                    case 0x00:
                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1));
                        break;
                    case 0x01:
                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2));
                        break;
                    case 0x02:
                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3));
                        break;
                    case 0x03:
                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_4));
                        break;
                    case 0x04:
                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_5));
                        break;
                    default:
                        lvi.SubItems.Add(Global.NONE_DEFINED);
                        break;
                }

                // Function Mode (메뉴 선택 모드)
                if (logData.Mode == 1)
                    str = "Meal 1";
                else if (logData.Mode == 2)
                    str = "Meal 2";
                else if (logData.Mode == 4)
                    str = "Meal 3";
                else if (logData.Mode == 5)
                    str = "Meal 4";
                else
                    str = Global.NONE_DEFINED;
                lvi.SubItems.Add(str);
            }
            else
            {
                // 사용자 구분
                if (m_colLst.Contains("TDS_CLASS"))
                {
                    if (nUserType == Global.USER_EMPLOYE)
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                    else // 모두 방문자로 처리
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                    lvi.SubItems.Add(str);
                }

                if (m_colLst.Contains("TDS_MODE"))
                {
                    switch (logData.Mode)
                    {
                        case 0x01:
                            if (t.FnWork == 1)
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1));
                            else
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_1));
                            break;
                        case 0x02:
                            if (t.FnWork == 1)
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2));
                            else
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_2));
                            break;
                        case 0x03:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_ACCESS));
                            break;
                        case 0x04:
                            if (t.FnWork == 1)
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3));
                            else
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_3));
                            break;
                        case 0x05:
                            if (t.FnWork == 1)
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4));
                            else
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_4));
                            break;

                        default: // Invalid Value
                            {
                                // Double Function

                                switch (logData.Mode)
                                {
                                    case 0xF1:
                                        lvi.SubItems.Add("In");
                                        break;
                                    case 0xF2:
                                        lvi.SubItems.Add("Out");
                                        break;
                                    case 0x30: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_0)); break;
                                    case 0x31: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_1)); break;
                                    case 0x32: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_2)); break;
                                    case 0x33: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_3)); break;
                                    case 0x34: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_4)); break;
                                    case 0x35: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_5)); break;
                                    case 0x36: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_6)); break;
                                    case 0x37: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_7)); break;
                                    case 0x38: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_8)); break;
                                    case 0x39: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_9)); break;
                                    case 0x40: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_0)); break;
                                    case 0x41: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_1)); break;
                                    case 0x42: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_2)); break;
                                    case 0x43: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_3)); break;
                                    case 0x44: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_4)); break;
                                    case 0x45: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_5)); break;
                                    case 0x46: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_6)); break;
                                    case 0x47: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_7)); break;
                                    case 0x48: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_8)); break;
                                    case 0x49: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_9)); break;
                                    default:
                                        if (logData.Mode > 0x64/*100*/ && logData.Mode <= 0xA0/*160*/)
                                        {
                                            str = string.Format("Ext:{0}", (logData.Mode - 0x64).ToString().PadLeft(2, '0'));
                                            lvi.SubItems.Add(str);
                                        }
                                        break;
                                }
                                break;
                            }
                    }
                }

                // 인증 타입
                if (m_colLst.Contains("TDS_TYPE"))
                {
                    switch (logData.MatchingType)
                    {
                        case 0x00:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0)); break;
                        case 0x01:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1)); break;
                        case 0x02:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2)); break;
                        case 0x03:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3)); break;
                        case 0x04:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE4)); break;
                        case 0x05:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5)); break; // 1:N FACE
                        case 0x06:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6)); break; // 1:1 FACE
                        case 0xFF:
                            lvi.SubItems.Add("People Count"); break;
                        case 0x10: // RFID for People Count
                            lvi.SubItems.Add("RFID"); break;
                        case 0xF0: // Inside Open Switch
                            lvi.SubItems.Add("Inside"); break;
                        default: // Invalid Value
                            lvi.SubItems.Add("####"); break;
                    }
                }

                if (m_colLst.Contains("TDS_RESULT"))
                {
                    switch (logData.Result)
                    {
                        case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                        case 0x01:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER));
                            lvi.ForeColor = Color.Red;
                            break;
                        case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); lvi.ForeColor = Color.Red; break;
                        case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); lvi.ForeColor = Color.Red; break;
                        case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); lvi.ForeColor = Color.Red; break;
                        case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); lvi.ForeColor = Color.Red; break;
                        case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); lvi.ForeColor = Color.Red; break;
                        case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); lvi.ForeColor = Color.Red; break;
                        case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); lvi.ForeColor = Color.Red; break;
                        case 0x0b: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY)); lvi.ForeColor = Color.Red; break;
                        case 0x0c: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME)); lvi.ForeColor = Color.Red; break;
                        case 0x0d: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE)); lvi.ForeColor = Color.Red; break;
                        case 0x0e: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD)); lvi.ForeColor = Color.Red; break;
                        case 0x0f: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT)); lvi.ForeColor = Color.Red; break;
                        case 0x10: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT)); lvi.ForeColor = Color.Red; break;
                        case 0x11: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT)); lvi.ForeColor = Color.Red; break;
                        case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); lvi.ForeColor = Color.Red; break;
                        default:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                            lvi.ForeColor = Color.Red;
                            break;
                    }
                }

                if (m_colLst.Contains("TDC_EXTERNAL_DEVICE"))
                {
                    if (logData.Device == 0)
                        str = "";
                    else if (logData.Device == 1)
                        str = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                    else if (logData.Device - 2 >= 0 && logData.Device - 2 <= 8)
                    {
                        // MCP-040 Reader ID
                        long ReaderID = logData.Device - 2;
                        str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_READER), ReaderID);

                    }
                    else if (logData.Device - 2 >= 8 && logData.Device - 2 <= 11)
                    {
                        int nWiegandID = logData.Device - 2 - 7;
                        str = string.Format("Wiegand {0}", nWiegandID);
                    }
                    lvi.SubItems.Add(str);
                }

                //#ifdef _TAIL_GATE
                if (m_colLst.Contains("TDC_OVERCOUNT"))
                {
                    string strPassCount;
                    strPassCount = string.Format("{0}", logData.Zone/*OverCount*/);
                    lvi.SubItems.Add(strPassCount);
                }
                //#endif

                /*
                    if(pLogData->MatchedTime > 0)
                        str.Format("%.3f/%d", (float)((float)pLogData->MatchedTime/1000), pLogData->TemplateCount);
                    else
                        str.Format("%.3f/%d", (float)0, pLogData->TemplateCount);
                */


                byte[] d_id = new byte[4];
                byte[] d_picture = new byte[SIZE.PICTURE_BUFF + 1]; byte[] l_picture = new byte[4];
                byte[] len = new byte[4];

                szQuery = string.Format(" where L_UID = {0}", logData.UserID);

                byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserPicture, 2, szQuery,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                    );

                if (pPictureData != null || Common.IsValidPicture(d_picture, BitConverter.ToInt32(l_picture, 0)))
                {
                    if (pPictureData != null)
                        lvi.ImageIndex = 0;
                    if (SystemConfig.RemoteConfig.PicturePopup.MaxPopup > 0)
                    {
                        if (SystemConfig.RemoteConfig.PicturePopup.TerminalList != null)
                        {
                            string[] strTArr = SystemConfig.RemoteConfig.PicturePopup.TerminalList.Split(',');
                            bool isExist = false;
                            for (int i = 0; i < strTArr.Length; i++)
                            {
                                if ((string.IsNullOrEmpty(strTArr[i]) ? 0 : Convert.ToInt32(strTArr[i])) == TerminalID)
                                {
                                    isExist = true;
                                    break;
                                }
                            }
                            if (isExist)
                            {
                                this.SafeInvoke(l =>
                               {
                                   if (!PicturePopup.RealTime.Contains(strEventTime))
                                   {
                                       if (PicturePopup.RealTime.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
                                       {
                                           PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
                                       }

                                       PicturePopup.RealTime.Insert(TerminalID, logData.UserID, strUName, strEventTime, pPictureData);
                                       //pp.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
                                       //PicturePopup.RealTime.Insert(pp);
                                       PicturePopup.LastPopup = 0;
                                       PicturePopup.RealTime.Show();
                                   }
                               });

                            }
                        }
                    }
                }
            }

            this.SafeInvoke(l => lsvEvent.Items.Insert(0, lvi));

        }

        public void UpdateCertifyResult(int TerminalID, Pk_log_data_30 pLogData, byte[] pPictureData)
        {
            string strEventTime;
            strEventTime = string.Format("{0}-{1}-{2} {3}:{4}:{5}", pLogData.TimeInfo.year, pLogData.TimeInfo.mon, pLogData.TimeInfo.day, pLogData.TimeInfo.hour, pLogData.TimeInfo.min, pLogData.TimeInfo.sec);

            for (int i = 0; i < lsvEvent.Items.Count; i++)
            {
                string strListEventTime;
                string strTerminalID;
                string strUserName;
                string strUserID;
                int nUserID;

                strListEventTime = lsvEvent.Items[i].SubItems[(int)Col.MNT_TIME].Text;
                if (strEventTime == strListEventTime)
                {
                    strTerminalID = lsvEvent.Items[i].SubItems[(int)Col.MNT_TERMINAL].Text;
                    strUserID = lsvEvent.Items[i].SubItems[(int)Col.MNT_USERID].Text;
                    if (strUserID == Global.NONE_DEFINED) nUserID = -1;
                    else nUserID = Convert.ToInt32(strUserID);

                    if (TerminalID == Convert.ToInt32(strTerminalID) && pLogData.UserID == nUserID)
                    {
                        if (pPictureData.Length > 0)
                        {
                            lsvEvent.Items[i].ImageIndex = 0;//, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);

                            //m_lcresult.SetItem(0, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
                            // 사진 이미지가 올라온 경우 팝업
                            if (SystemConfig.RemoteConfig.PicturePopup.MaxPopup > 0)
                            {
                                string[] strTArr = SystemConfig.RemoteConfig.PicturePopup.TerminalList.Split(',');
                                bool isExist = false;
                                for (int idx = 0; idx < strTArr.Length; idx++)
                                {
                                    if (Convert.ToInt32(strTArr[idx]) == TerminalID)
                                        isExist = true;
                                }
                                if (isExist)
                                {
                                    for (int j = 0; j < SystemConfig.RemoteConfig.AlarmPopup.PopupMax; j++)
                                    {
                                        //if(m_pPictureDlg[j])
                                        //{
                                        //    if(strcmp(m_pPictureDlg[j]->m_szTime, szEventTime) == 0 && m_pPictureDlg[j]->m_TerminalID == TerminalID)
                                        //    {
                                        //        m_pPictureDlg[j]->InitImage(pPictureData);
                                        //        return;
                                        //    }
                                        //}
                                    }

                                    strUserName = lsvEvent.Items[i].SubItems[3].Text;

                                    if (!PicturePopup.RealTime.Contains(strEventTime))
                                    {
                                        if (PicturePopup.RealTime.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
                                        {
                                            PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
                                        }

                                        PicturePopupFm picPopup = new PicturePopupFm(TerminalID, nUserID, strUserName, strEventTime, pPictureData);
                                        picPopup.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);

                                        PicturePopup.RealTime.Insert(picPopup);
                                        PicturePopup.LastPopup = 0; 
                                        this.SafeInvoke(l => PicturePopup.RealTime.Show());
                                    }
                                }
                            }
                        }
                        break;
                    }
                }
            }

        }

        private void lsvEvent_MouseClick(object sender, MouseEventArgs e)
        {
            int index = lsvEvent.SelectedIndices[0];
            RequestPictureToServer(index, "Monitor Result");
        }

        private bool RequestPictureToServer(int nItem, string pszListName)
        {
            string strDateTime = "";
            string strTerminalID = "";
            string strUserID = "";
            string strUserName = "";


            string strListName = pszListName;

            if (strListName == "Monitor Result")
            {

                strDateTime = lsvEvent.Items[nItem].SubItems[(int)Col.MNT_TIME].Text;
                strTerminalID = lsvEvent.Items[nItem].SubItems[(int)Col.MNT_TERMINAL].Text;
                strUserID = lsvEvent.Items[nItem].SubItems[(int)Col.MNT_USERID].Text;
                strUserName = lsvEvent.Items[nItem].SubItems[(int)Col.MNT_USERNAME].Text;
            }
            else if (strListName == "Log Search")
            {
                //lv.iSubItem = 1;

                //ListCtrl.GetItemText(nItem, ACL_TIME, szDateTime, sizeof(szDateTime));
                //ListCtrl.GetItemText(nItem, ACL_TERMINAL, szTerminalID, (szTerminalID));
                //ListCtrl.GetItemText(nItem, ACL_USERID, szUserID, (szUserID));
                //ListCtrl.GetItemText(nItem, ACL_USERNAME, szUserName, (szUserName));


            }
            else
            {
                return false;
            }

            if (!PicturePopup.RealTime.Contains(strDateTime))
            {
                if (PicturePopup.RealTime.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
                {
                    PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
                }
                
                int tid = Convert.ToInt32(strTerminalID.Remove(SystemConfig.ServerConfig.tidCipher));
                int uid = strUserID == "****" ? 0 : Convert.ToInt32(strUserID);
                PicturePopup.RealTime.Insert(tid, uid, strUserName, strDateTime, null);                
                PicturePopup.LastPopup = 0;
            }

            string strTimeInfo = strDateTime;
            strTimeInfo = strTimeInfo.Replace("-", "");
            strTimeInfo = strTimeInfo.Replace(" ", "");
            strTimeInfo = strTimeInfo.Replace(":", "");

            if (string.IsNullOrEmpty(strTimeInfo)) return false;

            PICTURE_INFO pi = new PICTURE_INFO();
            pi.TimeInfo_year = Convert.ToUInt16(strTimeInfo.Remove(4, strTimeInfo.Length - 4));
            pi.TimeInfo_mon = Convert.ToByte(strTimeInfo.Remove(6, strTimeInfo.Length - 6).Remove(0, 4));
            pi.TimeInfo_day = Convert.ToByte(strTimeInfo.Remove(8, strTimeInfo.Length - 8).Remove(0, 6));
            pi.TimeInfo_hour = Convert.ToByte(strTimeInfo.Remove(10, strTimeInfo.Length - 10).Remove(0, 8));
            pi.TimeInfo_min = Convert.ToByte(strTimeInfo.Remove(12, strTimeInfo.Length - 12).Remove(0, 10));
            pi.TimeInfo_sec = Convert.ToByte(strTimeInfo.Remove(0, 12));
            pi.TerminalID = Convert.ToInt32(strTerminalID.Split(':')[0]);
            pi.UserID = Convert.ToInt32(strUserID == "****" ? "-1" : strUserID);
            if (pi.UserID == 0) pi.UserID = -1;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_PICTURE;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x01; // Get Picture
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(pi);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(pi), ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(pi), false);



            //if(m_pSavedPicDlg == NULL)
            //{
            //    m_pSavedPicDlg = new CPopupPictureDlg(this);
            //    m_pSavedPicDlg->m_pParentClient = (CWnd*)&ListCtrl;
            //    m_pSavedPicDlg->m_ImageType = 1;
            //    m_pSavedPicDlg->m_Index = 0;
            //    m_pSavedPicDlg->Create(CPopupPictureDlg::IDD, GetDesktopWindow());
            //}

            //string strEventTime;
            //strEventTime.Format("Time: %04d-%02d-%02d %02d:%02d:%02d", 
            //    pi.ti.year, pi.ti.mon, pi.ti.day,
            //    pi.ti.hour, pi.ti.min, pi.ti.sec);
            //m_pSavedPicDlg->InitData(pi.TerminalID, pi.UserID, szUserName, strEventTime, NULL);
            //m_pSavedPicDlg->DisplayWindow();
            //m_pSavedPicDlg->ShowWindow(SW_SHOW);

            return true;
        }

        void picPopupDlg_onClose(PicturePopupFm obj)
        {
            PicturePopup.RealTime.Remove(obj);
        }

        static void alarmPopupDlg_onClose(AlarmPopupFm obj)
        {
            AlarmPopup.Remove(obj);
        }

        private void AddLatestAuthentiLog()
        {
            int nLstCount = SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt;
            if (nLstCount < 1)
                return;

            byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
            byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
            byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
            byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
            byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4];
            byte[] d_Etc = new byte[4]; byte[] l_Etc = new byte[4];
            byte[] d_web = new byte[5]; byte[] l_web = new byte[4];
            byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];
            byte[] d_property = new byte[SIZE.LOG_PROPERTY + 1]; byte[] l_property = new byte[4];
            byte[] d_device = new byte[4]; byte[] l_device = new byte[4];
            byte[] d_jobCode = new byte[4]; byte[] l_jobCode = new byte[4];

            string strTopCount = string.Format("Top {0} C_Date", nLstCount);

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tEnter, 16, "order by c_date desc , c_time desc",
                    strTopCount, UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                    "C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                    "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                    "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                    "C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                    "L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                    "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                    "L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                    "L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                    "C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                    "L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                    "L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                    "L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                    "L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device
                    //"L_OverCount", UDBClient.DefColType.COL_LONG, d_OverCount,  LONG, l_OverCount,
                    //"L_NvrChannel1",UDBClient.DefColType. COL_LONG, d_NvrChannel[0],  LONG, l_NvrChannel,
                    //"L_NvrChannel2", UDBClient.DefColType.COL_LONG, d_NvrChannel[1],  LONG, l_NvrChannel,
                    //"L_NvrChannel3",UDBClient.DefColType. COL_LONG, d_NvrChannel[2],  LONG, l_NvrChannel,
                    //"L_NvrChannel4",UDBClient.DefColType. COL_LONG, d_NvrChannel[3],  LONG, l_NvrChannel
                );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                        string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                        int nTid = BitConverter.ToInt32(d_tid, 0);
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        string strCard = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                        int nUserType = BitConverter.ToInt32(d_user, 0);
                        int nMode = BitConverter.ToInt32(d_mode, 0);
                        int nMatchingType = BitConverter.ToInt32(d_type, 0);
                        int nResult = BitConverter.ToInt32(d_result, 0);
                        string strProperty = Common.GetString(d_property, 0, BitConverter.ToInt32(l_property, 0));
                        int nJobCode = BitConverter.ToInt32(d_jobCode, 0);
                        int nIsPicture = BitConverter.ToInt32(d_ispicture, 0);
                        int nEtc = BitConverter.ToInt32(d_Etc, 0);
                        int nDevice = BitConverter.ToInt32(d_device, 0);

                        // ------------------------------------------------------------------------------------------
                        // 인증 시각
                        string str = "";
                        string strEventTime = string.Format("{0} {1}",
                            strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));

                        ListViewItem lvi = new ListViewItem(strEventTime);

                        // 단말기 정보 표시
                        if (m_colLst.Contains("TDS_TERMINAL"))
                        {
                            str = string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), SystemConfig.TerminalInfo.GetTerminal(nTid).Name);
                            lvi.SubItems.Add(str);
                        }

                        // 사용자 ID
                        if (m_colLst.Contains("TDS_USERID"))
                        {
                            if (nUid > 0)
                                str = nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                            else
                                str = Global.NONE_DEFINED;
                            lvi.SubItems.Add(str);
                        }

                        // User Info
                        if (m_colLst.Contains("TDS_NAME"))
                            lvi.SubItems.Add(strName);
                        if (m_colLst.Contains("TDC_UNIQUE_NUMBER"))
                            lvi.SubItems.Add(strUnique);

                        if (m_colLst.Contains("TDS_ACCESSGROUP"))
                        {
                            if (SystemConfig.UserInfo != null)
                            {
                                User usr = SystemConfig.UserInfo.GetUser(nUid);
                                if (usr == null)
                                {
                                    str = "";
                                }
                                else
                                {
                                    str = string.Format("{0} : {1}", SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup).Code, SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup).Name);
                                }
                                lvi.SubItems.Add(str);
                            }
                        }

                        //인증모드
                        Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);
                        if (t.FnMeal == 1)
                        {
                            // 사용자 구분 ==> 식사 구분으로 사용(방문객은 무조건 인증 실패)
                            //switch (logData.TimeInfo.dummy)
                            //{
                            //    case 0x00:
                            //        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1));
                            //        break;
                            //    case 0x01:
                            //        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2));
                            //        break;
                            //    case 0x02:
                            //        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3));
                            //        break;
                            //    case 0x03:
                            //        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_4));
                            //        break;
                            //    case 0x04:
                            //        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_5));
                            //        break;
                            //    default:
                            //        lvi.SubItems.Add(Global.NONE_DEFINED);
                            //        break;
                            //}

                            //// Function Mode (메뉴 선택 모드)
                            //if (logData.Mode == 1)
                            //    str = "Meal 1";
                            //else if (logData.Mode == 2)
                            //    str = "Meal 2";
                            //else if (logData.Mode == 4)
                            //    str = "Meal 3";
                            //else if (logData.Mode == 5)
                            //    str = "Meal 4";
                            //else
                            //    str = Global.NONE_DEFINED;
                            //lvi.SubItems.Add(str);
                        }
                        else
                        {
                            // 사용자 구분
                            if (m_colLst.Contains("TDS_CLASS"))
                            {
                                if (nUserType == Global.USER_EMPLOYE)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                                else // 모두 방문자로 처리
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                                lvi.SubItems.Add(str);
                            }

                            if (m_colLst.Contains("TDS_MODE"))
                            {
                                switch (nMode)
                                {
                                    case 0x01:
                                        if (t.FnWork == 1)
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1));
                                        else
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_1));
                                        break;
                                    case 0x02:
                                        if (t.FnWork == 1)
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2));
                                        else
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_2));
                                        break;
                                    case 0x03:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_ACCESS));
                                        break;
                                    case 0x04:
                                        if (t.FnWork == 1)
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3));
                                        else
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_3));
                                        break;
                                    case 0x05:
                                        if (t.FnWork == 1)
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4));
                                        else
                                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_4));
                                        break;

                                    default: // Invalid Value
                                        {
                                            // Double Function

                                            switch (nMode)
                                            {
                                                case 0xF1:
                                                    lvi.SubItems.Add("In");
                                                    break;
                                                case 0xF2:
                                                    lvi.SubItems.Add("Out");
                                                    break;
                                                case 0x30: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_0)); break;
                                                case 0x31: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_1)); break;
                                                case 0x32: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_2)); break;
                                                case 0x33: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_3)); break;
                                                case 0x34: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_4)); break;
                                                case 0x35: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_5)); break;
                                                case 0x36: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_6)); break;
                                                case 0x37: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_7)); break;
                                                case 0x38: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_8)); break;
                                                case 0x39: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_9)); break;
                                                case 0x40: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_0)); break;
                                                case 0x41: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_1)); break;
                                                case 0x42: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_2)); break;
                                                case 0x43: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_3)); break;
                                                case 0x44: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_4)); break;
                                                case 0x45: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_5)); break;
                                                case 0x46: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_6)); break;
                                                case 0x47: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_7)); break;
                                                case 0x48: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_8)); break;
                                                case 0x49: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_9)); break;
                                                default:
                                                    if (nMode > 0x64/*100*/ && nMode <= 0xA0/*160*/)
                                                    {
                                                        str = string.Format("Ext:{0}", (nMode - 0x64).ToString().PadLeft(2, '0'));
                                                        lvi.SubItems.Add(str);
                                                    }
                                                    break;
                                            }
                                            break;
                                        }
                                }
                            }

                            // 인증 타입
                            if (m_colLst.Contains("TDS_TYPE"))
                            {
                                switch (nMatchingType)
                                {
                                    case 0x00:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0)); break;
                                    case 0x01:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1)); break;
                                    case 0x02:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2)); break;
                                    case 0x03:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3)); break;
                                    case 0x04:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE4)); break;
                                    case 0x05:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5)); break; // 1:N FACE
                                    case 0x06:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6)); break; // 1:1 FACE
                                    case 0xFF:
                                        lvi.SubItems.Add("People Count"); break;
                                    case 0x10: // RFID for People Count
                                        lvi.SubItems.Add("RFID"); break;
                                    case 0xF0: // Inside Open Switch
                                        lvi.SubItems.Add("Inside"); break;
                                    default: // Invalid Value
                                        lvi.SubItems.Add("####"); break;
                                }
                            }
                            if (m_colLst.Contains("TDS_RESULT"))
                            {
                                switch (nResult)
                                {
                                    case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                                    case 0x01:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER));
                                        lvi.ForeColor = Color.Red;
                                        break;
                                    case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); lvi.ForeColor = Color.Red; break;
                                    case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); lvi.ForeColor = Color.Red; break;
                                    case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); lvi.ForeColor = Color.Red; break;
                                    case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); lvi.ForeColor = Color.Red; break;
                                    case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); lvi.ForeColor = Color.Red; break;
                                    case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); lvi.ForeColor = Color.Red; break;
                                    case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); lvi.ForeColor = Color.Red; break;
                                    case 0x0b: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY)); lvi.ForeColor = Color.Red; break;
                                    case 0x0c: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME)); lvi.ForeColor = Color.Red; break;
                                    case 0x0d: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE)); lvi.ForeColor = Color.Red; break;
                                    case 0x0e: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD)); lvi.ForeColor = Color.Red; break;
                                    case 0x0f: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT)); lvi.ForeColor = Color.Red; break;
                                    case 0x10: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT)); lvi.ForeColor = Color.Red; break;
                                    case 0x11: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT)); lvi.ForeColor = Color.Red; break;
                                    case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); lvi.ForeColor = Color.Red; break;
                                    default:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                        lvi.ForeColor = Color.Red;
                                        break;
                                }
                            }

                            if (m_colLst.Contains("TDC_EXTERNAL_DEVICE"))
                            {
                                if (nDevice == 0)
                                    str = "";
                                else if (nDevice == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                                else if (nDevice - 2 >= 0 && nDevice - 2 <= 8)
                                {
                                    // MCP-040 Reader ID
                                    long ReaderID = nDevice - 2;
                                    str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_READER), ReaderID);

                                }
                                lvi.SubItems.Add(str);
                            }

                            if (nIsPicture == 1)
                                lvi.ImageIndex = 0;

                            //#ifdef _TAIL_GATE
                            //string strPassCount;
                            //strPassCount = string.Format("{0}", logData.Zone/*OverCount*/);
                            //lvi.SubItems.Add(strPassCount);
                            //#endif

                            /*
                                if(pLogData->MatchedTime > 0)
                                    str.Format("%.3f/%d", (float)((float)pLogData->MatchedTime/1000), pLogData->TemplateCount);
                                else
                                    str.Format("%.3f/%d", (float)0, pLogData->TemplateCount);
                            */

                            // Picture
                            //byte[] d_id = new byte[4];
                            //byte[] d_picture = new byte[SIZE.PICTURE_BUFF + 1]; byte[] l_picture = new byte[4];
                            //byte[] len = new byte[4];

                            //string szQuery = string.Format(" where L_UID = {0}", nUid);

                            //retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserPicture, 2, szQuery,
                            //    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                            //    "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                            //    );

                            //if (pPictureData != null || Common.IsValidPicture(d_picture, BitConverter.ToInt32(l_picture, 0)))
                            //{
                            //    if (pPictureData != null)
                            //        lvi.ImageIndex = 0;
                            //    if (SystemConfig.RemoteConfig.PicturePopup.MaxPopup > 0)
                            //    {
                            //        string[] strTArr = SystemConfig.RemoteConfig.PicturePopup.TerminalList.Split(',');
                            //        bool isExist = false;
                            //        for (int i = 0; i < strTArr.Length; i++)
                            //        {
                            //            if (Convert.ToInt32(strTArr[i]) == TerminalID)
                            //                isExist = true;
                            //        }
                            //        if (isExist)
                            //        {
                            //            //SortPopupWindow();
                            //            //m_pPictureDlg[0] = new CPopupPictureDlg(this);
                            //            //if(sc.almPopupMax > 10) m_pPictureDlg[0]->startY = 350; // 알람 사용시 사진은 300 이상부터에서 출력
                            //            //else if(sc.almPopupMax > 0) m_pPictureDlg[0]->startY = 250; 
                            //            //else m_pPictureDlg[0]->startY = 0;
                            //            //m_pPictureDlg[0]->Create(CPopupPictureDlg::IDD, GetDesktopWindow());
                            //            //m_pPictureDlg[0]->m_Index = 0;
                            //            //m_pPictureDlg[0]->InitData(TerminalID, pLogData->UserID, strUName, strEventTime, pPictureData);
                            //            //if(IsValidPicture(d_RegPicture, l_RegPicture) == TRUE) m_pPictureDlg[0]->LoadRegPicture(&d_RegPicture[(PICTURE_HEADER)], l_RegPicture-(PICTURE_HEADER));
                            //            //m_pPictureDlg[0]->ShowWindow(SW_SHOW);
                            //        }
                            //    }
                            //}
                            // End picture

                        }

                        lsvEvent.Items.Add(lvi);
                        // ------------------------------------------------------------------------------------------

                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:iUserCard] Fail to get User Card List.!!!");
                    //bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        //void Client_onClientInfo(object sender, unis.datamodel.SocketReceivedInfoEvent e)
        //{
        //    switch ((SocketManager.CMD)e.PacketHeader.Command)
        //    {
        //        case SocketManager.CMD.REQUEST_PICTURE:
        //            {
        //                string strEventTime, strUserName;
        //                if (e.PacketHeader.ExtraDataLen > 0)
        //                {
        //                    if (Common.IsValidPicture(e.ExtraData, e.PacketHeader.ExtraDataLen))
        //                    {
        //                        // 이미지 팝업                                
        //                        //PicturePopupFm pp =  new PicturePopupFm(e.PacketHeader.TerminalID, e.PacketHeader.ClientID, "", e.ExtraData);
        //                        PicturePopupFm pp = PicturePopup.PopupList[0];
        //                        //pp.TID = e.PacketHeader.TerminalID;
        //                        //pp.UID = e.PacketHeader.ClientID;
        //                        if (pp.DataBuff == null)
        //                            pp.DataBuff = new byte[e.ExtraData.Length];
        //                        pp.DataBuff = e.ExtraData;
        //                        this.SafeInvoke(l => pp.Show());
        //                    }
        //                }
        //            }
        //            break;

        //    }
        //}

    }
}
