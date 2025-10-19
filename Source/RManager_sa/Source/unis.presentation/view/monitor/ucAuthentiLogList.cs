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
using unis.controls;

namespace unis.presentation.view.monitor
{
    public partial class ucAuthentiLogList : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        //string[] m_listColumn = { "TDS_TERMINAL", "TDS_USERID", "TDS_NAME", "TDC_UNIQUE_NUMBER", "TDS_BRANCH", "TDS_DEPARTMENT", "TDS_TITLE", "TDS_LOCATION", "TDS_ACCESSGROUP", "TDS_CLASS", "TDS_MODE", "TDS_TYPE", "TDS_CARDSERIAL", "TDS_RESULT", "TDC_EXTERNAL_DEVICE", "TDC_PASS_COUNT" };
        const string m_listColumn = "TDS_TERMINAL/120/true,TDS_USERID/120/true,TDS_NAME/120/true,TDC_UNIQUE_NUMBER/120/true,TDS_BRANCH/120/true,TDS_DEPARTMENT/120/false,TDS_TITLE/120/false,TDS_LOCATION/120/true,TDS_ACCESSGROUP/120/true,TDS_CLASS/120/true,TDS_MODE/120/true,TDS_TYPE/120/true,TDS_CARDSERIAL/120/true,TDS_RESULT/120/true,TDC_EXTERNAL_DEVICE/120/true,TDC_PASS_COUNT/120/true";
        ColumnInfos m_colLst;

        enum Col : int
        {
            MNT_TIME = 0,
            MNT_TERMINAL,
            MNT_USERID,
            MNT_USERNAME,
            MNT_UNIQUE,
            MNT_BRANCH,
            MNT_DEPARTMENT,
            MNT_TITLE,
            MNT_LOCATION,
            MNT_GROUP,
            MNT_CLASS,
            MNT_MODE,
            MNT_TYPE,
            MNT_RESULT,
            MNT_REMARK,
            MNT_EXTERNAL_DEVICE,
            MNT_PASSCOUNT
        };

        ContextPopup m_lstMenu;
        readonly object _syncLock = new object();

        public ucAuthentiLogList()
        {
            InitializeComponent();

            //SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onClientInfo);

            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            lsvEvent.ContextMenuStrip = ctmColList;

            m_colLst = new ColumnInfos();
            FileManager fileMgr = new FileManager();
            string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strReadDat))
            {
                m_colLst.Set(m_listColumn.Split(','));
            }
            else
            {
                m_colLst.Set(strReadDat.Split(','));
                if (m_colLst.Count < 2)
                    m_colLst.Set(m_listColumn.Split(','));
            }
                      

            // context menu
            ucListMenuPopup ctmPopup = new ucListMenuPopup();
            ctmPopup.onClick += ctmPopup_onClick;
            m_lstMenu = new ContextPopup(ctmPopup);
            m_lstMenu.Resizable = true;
        }

        #region IBasicStyle 멤버
        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_ACCESSLOGSTATUS);

            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            mnuClear.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LISTCLEAR);
            mnuSetColumn.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);

            this.lsvEvent.ClearColumns();

            ColumnHeaderEx column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText("TDS_TIME"); // m_ResourceManager.GetString(item);
            column.Width = 150;
            this.lsvEvent.AddColumn(column);

            foreach (ColumnInfo item in m_colLst.Gets())
            {
                string name = item.Name;
                int size = item.Size;
                bool visible = item.Visible;

                if (visible)
                {
                    column = new ColumnHeaderEx();
                    column.ColumnText = MultiLanguage.GetText(name); // m_ResourceManager.GetString(item);                    
                    column.Width = size;
                    //column.ImageIndex = cCount;
                    this.lsvEvent.AddColumn(column);
                }
            }

            lsvEvent.UpdateColumns();
        }

        public void InitFont(Font font)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            this.Font = font;
            this.lsvEvent.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);
            ctmColList.Font = font;
        }

        public void InitData()
        {
            try
            {
                AddLatestAuthentiLog();
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        public void Destroy()
        {
        }

        #endregion

        #region Context Menu
        void ctmPopup_onClick(ClickType type)
        {
            if (type == ClickType.Clear)
            {
                lsvEvent.ClearItems();
            }
            else if (type == ClickType.SetColumns)
            {
                SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Monitoring);
                if (setColumn.ShowDialog() == DialogResult.OK)
                {
                    lsvEvent.ClearItems();

                    FileManager fileMgr = new FileManager();
                    string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath));
                    if (!string.IsNullOrEmpty(strReadDat))
                    {
                        //string[] strTemp = strReadDat.Split(new char[] { ',' });
                        m_colLst.Set(strReadDat.Split(','));
                    }
                    InitControlText();
                }
            }
        }

        private void mnuClear_Click(object sender, EventArgs e)
        {
            lsvEvent.ClearItems();
        }

        private void mnuSetColumn_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Monitoring);
            if (setColumn.ShowDialog() == DialogResult.OK)
            {
                //lsvEvent.ClearItems();

                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(strReadDat))
                {
                    //string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));
                }
                InitControlText();
            }
        }
        #endregion

        public void AddCertifyResult(Terminal terminal, Pk_log_data_30 logData, byte[] pPictureData, string strUName, string strUnique, string strLocation, string strAccess, long nUserType)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            lock (_syncLock)
            {
                string strEventTime;

                string str = "";
                //string strTemp;
                string szQuery;

                // 모니터링에 로그 표시 (최대 개수가 넘으면 마지막 리스트 제거)
                if (lsvEvent.Items.Count >= SystemConfig.RemoteConfig.General.MonitorLstMaxCnt && SystemConfig.RemoteConfig.General.MonitorLstMaxCnt > 0)
                {
                    //int nListCount=10;

                    this.SafeInvoke(l => lsvEvent.Items.Clear());
                    //{                             
                    //    if (lsvEvent.Items.Count > nListCount)
                    //    {
                    //        ListViewItem[] items = new ListViewItem[nListCount];

                    //        for (int i = 0; i < nListCount; i++)
                    //        {
                    //            items[i] = lsvEvent.Items[i];
                    //        }

                    //        lsvEvent.Items.Clear();

                    //        for (int i = items.Length-1; i >= 0; i--)
                    //        {
                    //            lsvEvent.Items.Add(items[i]);
                    //        }
                    //    }
                    //    else
                    //    {
                    //        lsvEvent.Items.RemoveAt(SystemConfig.RemoteConfig.General.MonitorLstMaxCnt);
                    //    }
                    //});
                }

                // 인증 시각
                strEventTime = string.Format("{0}-{1}-{2} {3}:{4}:{5}", logData.TimeInfo.year, logData.TimeInfo.mon.ToString().PadLeft(2, '0'), logData.TimeInfo.day.ToString().PadLeft(2, '0'), logData.TimeInfo.hour.ToString().PadLeft(2, '0'), logData.TimeInfo.min.ToString().PadLeft(2, '0'), logData.TimeInfo.sec.ToString().PadLeft(2, '0'));

                #region 테일게이트 검사 2012-03-27 kyc
                //if (logData.MatchingType == 0xA1/*0x00:insert , 0xA1:update*/)
                //{
                //    szQuery = null;

                //    for (int i = 0; i < 50; i++)
                //    {
                //        string strTerminalID, strDate, strUserID;

                //        strDate = lsvEvent.Items[i].SubItems[(int)Col.MNT_TIME].Text;
                //        strUserID = lsvEvent.Items[i].SubItems[(int)Col.MNT_USERID].Text;
                //        strTerminalID = lsvEvent.Items[i].SubItems[(int)Col.MNT_TERMINAL].Text;

                //        if (strEventTime == strDate)
                //        {
                //            strTerminalID = strTerminalID.Remove(SystemConfig.ServerConfig.tidCipher, strTerminalID.Length - SystemConfig.ServerConfig.tidCipher);
                //            if (logData.JobCode == int.Parse(strTerminalID))
                //            {
                //                if (logData.UserID == int.Parse(strUserID))
                //                {
                //                    string strPassCount;
                //                    strPassCount = string.Format("{0}", logData.InCount/*OverCount*/);

                //                    lsvEvent.Items[i].SubItems[(int)Col.MNT_PASSCOUNT].Text = strPassCount;

                //                    if (logData.InCount > 1)
                //                        lsvEvent.Items[i].ForeColor = Color.Red;

                //                    if (true)//SystemConfig.RemoteConfig.AlarmPopup.TailGate)
                //                    {
                //                        //AlarmPopupFm apf = new AlarmPopupFm();
                //                        //AlarmPopup.StartAlarmProcess("Terminal ID: " + strTerminalID, "IBox ID: " + strUserID, strDate, "Unauthorized access", "");
                //                        if (AlarmPopup.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
                //                        {
                //                            AlarmPopup.Close(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);
                //                        }
                //                        string strResult = Common.GetAuthResultText((int)logData.Result);
                //                        AlarmPopupFm alarmPopupDlg = new AlarmPopupFm(TerminalID, logData.UserID, strDate, "Unauthorized access", strResult);
                //                        alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
                //                        AlarmPopup.Insert(alarmPopupDlg);
                //                        AlarmPopup.Show();
                //                    }

                //                    //CRect  rectListView;
                //                    //CStatic *pStatic;
                //                    //pStatic= (CStatic *)GetDlgItem(IDC_LC_RESULT); 
                //                    //pStatic->GetWindowRect(rectListView);
                //                    //ScreenToClient(&rectListView);	

                //                    //InvalidateRect(rectListView,TRUE);
                //                    return;
                //                }
                //            }
                //        }
                //    }
                //    return;
                //}
                // 테일게이트 검사 끝
                #endregion

                ListViewItem lvi = new ListViewItem(strEventTime);
                lvi.Name = string.Format("{0}-{1}", strEventTime, terminal.ID);

                // 단말기 정보 표시
                if (m_colLst.Visible("TDS_TERMINAL"))
                {
                    str = string.Format("{0} : {1}", terminal.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), terminal.Name);
                    lvi.SubItems.Add(str);
                }

                // 사용자 ID
                if (m_colLst.Visible("TDS_USERID"))
                {
                    if (logData.UserID > 0)
                        str = logData.UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    else
                        str = Global.NONE_DEFINED;
                    lvi.SubItems.Add(str);
                }

                // User Info
                if (m_colLst.Visible("TDS_NAME"))
                    lvi.SubItems.Add(strUName);
                if (m_colLst.Visible("TDC_UNIQUE_NUMBER"))
                    lvi.SubItems.Add(strUnique);
                if (m_colLst.Visible("TDS_BRANCH"))
                {
                    Employee emp = SystemConfig.EmployeeInfo.GetEmployee(logData.UserID);
                    if (emp == null)
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                    else
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(emp.Office)));
                }
                if (m_colLst.Visible("TDS_DEPARTMENT"))
                {
                    Employee emp = SystemConfig.EmployeeInfo.GetEmployee(logData.UserID);
                    if (emp == null)
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                    else
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post)));
                }
                if (m_colLst.Visible("TDS_TITLE"))
                {
                    Employee emp = SystemConfig.EmployeeInfo.GetEmployee(logData.UserID);
                    if (emp == null)
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(Global.NONE_DEFINED)));
                    else
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(emp.Staff)));
                }
                if (m_colLst.Visible("TDS_LOCATION"))
                {
                    lvi.SubItems.Add(strLocation);
                }
                if (m_colLst.Visible("TDS_ACCESSGROUP"))
                    lvi.SubItems.Add(strAccess);

                // 사용자 구분
                if (m_colLst.Visible("TDS_CLASS"))
                {
                    if (terminal.FnMeal == 1) // 식수일 경우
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
                    }
                    else
                    {
                        if (nUserType == Global.USER_EMPLOYE)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                        else // 모두 방문자로 처리
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                        lvi.SubItems.Add(str);
                    }
                }

                //인증모드
                if (m_colLst.Visible("TDS_MODE"))
                {
                    str = Global.NONE_DEFINED;

                    if (terminal.FnMeal == 1) // 식수일 경우
                    {
                        // Function Mode (메뉴 선택 모드)
                        if (logData.Mode == 1)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU1);
                        else if (logData.Mode == 2)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU2);
                        else if (logData.Mode == 4)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU3);
                        else if (logData.Mode == 5)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU4);
                        else
                            str = Global.NONE_DEFINED;
                    }
                    else
                    {
                        switch (logData.Mode)
                        {
                            case 0x01:
                                if (terminal.FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_1);
                                break;
                            case 0x02:
                                if (terminal.FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_2);
                                break;
                            case 0x03:
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_ACCESS);
                                break;
                            case 0x04:
                                if (terminal.FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_3);
                                break;
                            case 0x05:
                                if (terminal.FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_4);
                                break;

                            default: // Invalid Value
                                {
                                    // Double Function

                                    switch (logData.Mode)
                                    {
                                        case 0xF1:
                                            str = "In";
                                            break;
                                        case 0xF2:
                                            str = "Out";
                                            break;
                                        case 0x30: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_0); break;
                                        case 0x31: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_1); break;
                                        case 0x32: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_2); break;
                                        case 0x33: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_3); break;
                                        case 0x34: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_4); break;
                                        case 0x35: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_5); break;
                                        case 0x36: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_6); break;
                                        case 0x37: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_7); break;
                                        case 0x38: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_8); break;
                                        case 0x39: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_9); break;
                                        case 0x40: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_0); break;
                                        case 0x41: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_1); break;
                                        case 0x42: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_2); break;
                                        case 0x43: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_3); break;
                                        case 0x44: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_4); break;
                                        case 0x45: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_5); break;
                                        case 0x46: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_6); break;
                                        case 0x47: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_7); break;
                                        case 0x48: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_8); break;
                                        case 0x49: str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_9); break;
                                        default:
                                            if (logData.Mode > 0x64/*100*/ && logData.Mode <= 0xA0/*160*/)
                                            {
                                                //str = string.Format("Ext:{0}", (logData.Mode - 0x64).ToString().PadLeft(2, '0'));
                                                str = MultiLanguage.GetText(string.Format("TDS_AUTH_MODE_EX{0}", (logData.Mode - 0x64).ToString()));
                                            }
                                            break;
                                    }
                                    break;
                                }
                        }
                    }

                    lvi.SubItems.Add(str);
                }

                // 인증 타입
                if (m_colLst.Visible("TDS_TYPE"))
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
                        case 0x07:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY)); break;
                        case 0x08:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE_8)); break;//1:N 홍채인식
                        case 0x09:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE_9)); break;//1:1 홍채인식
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

                if (m_colLst.Visible("TDS_CARDSERIAL"))
                {
                    string strCardNo = Common.GetString(logData.RFID);
                    lvi.SubItems.Add(strCardNo);
                }

                if (m_colLst.Visible("TDS_RESULT"))
                {
                    switch (logData.Result)
                    {
                        case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                        case 0x01:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER));
                            lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor);
                            break;
                        case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); lvi.ForeColor = Color.Red; break;
                        case 0x0b: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0c: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0d: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0e: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0f: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x10: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x11: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); lvi.ForeColor = Color.ForestGreen; break;
                        case 0x21: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DURESS)); lvi.ForeColor = Color.Red; break;
                        case 0x22: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_LOW_ISSUECOUNT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x23: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_MKEY_EXPIRED)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x24: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_PHONE_MISMATCH)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x25: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_PERIOD_BEFORE)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        default:
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                            lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor);// Color.Red;
                            break;
                    }
                }
                else
                {
                    switch (logData.Result)
                    {
                        case 0x01:
                            lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor);
                            break;
                        case 0x02: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x03: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x04: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x05: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x06: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x09: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0a: lvi.ForeColor = Color.Red; break;
                        case 0x0b: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0c: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0d: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0e: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x0f: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x10: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x11: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x20: lvi.ForeColor = Color.ForestGreen; break;
                        case 0x21: lvi.ForeColor = Color.Red; break;
                        case 0x22: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x23: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x24: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        case 0x25: lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                        default:
                            lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor);// Color.Red;
                            break;
                    }
                }

                if (m_colLst.Visible("TDC_EXTERNAL_DEVICE"))
                {
                    if (logData.Device == 0)
                        str = "";
                    else if (logData.Device == 1)
                        str = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                    else if (logData.Device - 2 >= 0 && logData.Device - 2 < 8) // 2016.02.15 이재우 수정. (logData.Device - 2 >= 0 && logData.Device - 2 <= 8)
                    {
                        // MCP-040 Reader ID
                        long ReaderID = logData.Device - 2;
                        //str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_READER), ReaderID);
                        string strReaderName = "";
                        //foreach (Terminal tmn in SystemConfig.TerminalInfo.GetTerminals())
                        //{
                        //    if (ReaderID > 7) break; // 2016.02.15 이재우 추가.

                        //    if (tmn.ID == TerminalID)
                        //    {
                        //        strReaderName = tmn.ReaderName[ReaderID];
                        //    }
                        //}
                        if (ReaderID <= 7)
                        {
                            if (terminal.ReaderName.Length > ReaderID)
                                strReaderName = terminal.ReaderName[ReaderID];
                        }

                        if (strReaderName.Length == 0)
                            str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_READER), ReaderID);
                        else
                            str = string.Format("{0} : {1}", ReaderID, strReaderName);

                    }
                    else if (logData.Device - 2 >= 8 && logData.Device - 2 <= 13)
                    {
                        int nWiegandID = logData.Device - 2 - 7;
                        string strWiegandName = "";
                        if (terminal.WiegandName != null && terminal.WiegandName.Length > nWiegandID - 1)
                            strWiegandName = terminal.WiegandName[nWiegandID - 1];

                        if (strWiegandName.Length == 0)
                            str = string.Format("Wiegand {0}", nWiegandID);
                        else
                            str = string.Format("{0} : {1}", nWiegandID, strWiegandName);
                    }
                    lvi.SubItems.Add(str);
                }

                //#ifdef _TAIL_GATE
                if (m_colLst.Visible("TDC_OVERCOUNT"))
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


                byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
                byte[] d_picture = new byte[SIZE.PICTURE_BUFF + 1]; byte[] l_picture = new byte[4];


                szQuery = string.Format(" where L_UID = {0}", logData.UserID);

                byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.iUserPicture, 2, szQuery,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                    "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                    );

                if (pPictureData != null || Common.IsValidPicture(d_picture, BitConverter.ToInt32(l_picture, 0)))
                {
                    if (pPictureData != null)
                        lvi.ImageIndex = 0;
                    if (SystemConfig.RemoteConfig.PicturePopup.MaxPopup > 0)
                    {
                        if (logData.Result != 0 && SystemConfig.RemoteConfig.PicturePopup.OnlySuccess)
                        { // 성공일 경우만 팝업
                        }
                        else
                        {
                            if (SystemConfig.RemoteConfig.PicturePopup.TerminalList != null)
                            {
                                string[] strTArr = SystemConfig.RemoteConfig.PicturePopup.TerminalList.Split(',');
                                bool isExist = false;
                                for (int i = 0; i < strTArr.Length; i++)
                                {
                                    if ((string.IsNullOrEmpty(strTArr[i]) ? 0 : Convert.ToInt32(strTArr[i])) == terminal.ID)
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

                                            //PicturePopupFm pp = new PicturePopupFm(TerminalID, logData.UserID, strUName, strEventTime, pPictureData);
                                            //pp.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);

                                            //PicturePopup.RealTime.Insert(pp);
                                            //PicturePopup.LastPopup = 0;                                    
                                            //PicturePopup.RealTime.Show();

#if USC_Univ
                                            User usr = SystemConfig.UserInfo.GetUser(logData.UserID);
                                            if (usr == null)
                                                PicturePopup.RealTime.Insert(terminal.ID, logData.UserID, strUName, "", "", strEventTime, pPictureData);
                                            else
                                                PicturePopup.RealTime.Insert(terminal.ID, logData.UserID, strUName, usr.Unique, usr.UserMessage, strEventTime, pPictureData);

#else

                                            PicturePopup.RealTime.Insert(terminal.ID, logData.UserID, strUName, strEventTime, pPictureData);
#endif

                                            PicturePopup.LastPopup = 0;
                                            PicturePopup.RealTime.Show();

                                        }
                                    });

                                }
                            }
                        }
                    }
                }


                this.SafeInvoke(l => lsvEvent.InsertItems(0, lvi));
            }
        }

        public void UpdateCertifyResult(int TerminalID, Pk_log_data_30 pLogData, byte[] pPictureData)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            lock (_syncLock)
            {
                string strEventTime, strFindString;
                strEventTime = string.Format("{0:d4}-{1:d2}-{2:d2} {3:d2}:{4:d2}:{5:d2}", pLogData.TimeInfo.year, pLogData.TimeInfo.mon, pLogData.TimeInfo.day, pLogData.TimeInfo.hour, pLogData.TimeInfo.min, pLogData.TimeInfo.sec);
                strFindString = string.Format("{0}-{1}", strEventTime, TerminalID);

                int nIdx = lsvEvent.Items.IndexOfKey(strFindString);
                //for (int i = 0; i < lsvEvent.Items.Count; i++)
                if (nIdx >= 0)
                {
                    string strListEventTime;
                    string strTerminalID;
                    string strUserName;
                    string strUserID;
                    int nUserID;

                    strListEventTime = lsvEvent.Items[nIdx].SubItems[(int)Col.MNT_TIME].Text;
                    if (strEventTime == strListEventTime)
                    {
                        strTerminalID = lsvEvent.Items[nIdx].SubItems[(int)Col.MNT_TERMINAL].Text;
                        strUserID = lsvEvent.Items[nIdx].SubItems[(int)Col.MNT_USERID].Text;
                        if (strUserID == Global.NONE_DEFINED) nUserID = -1;
                        else nUserID = Convert.ToInt32(strUserID);

                        if (TerminalID == Convert.ToInt32(Common.GetCode(strTerminalID)) && (pLogData.Result == 0 ? pLogData.UserID == nUserID : true))
                        {
                            if (pPictureData != null && pPictureData.Length > 0)
                            {
                                lsvEvent.Items[nIdx].ImageIndex = 0;//, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);

                                //m_lcresult.SetItem(0, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
                                // 사진 이미지가 올라온 경우 팝업
                                if (SystemConfig.RemoteConfig.PicturePopup.MaxPopup > 0)
                                {
                                    if (pLogData.Result != 0 && SystemConfig.RemoteConfig.PicturePopup.OnlySuccess)
                                    { // 성공일 경우만 팝업
                                    }
                                    else
                                    {
                                        string[] strTArr = SystemConfig.RemoteConfig.PicturePopup.TerminalList == null ? new string[0] : SystemConfig.RemoteConfig.PicturePopup.TerminalList.Split(',');
                                        bool isExist = false;
                                        for (int idx = 0; idx < strTArr.Length; idx++)
                                        {
                                            if (!string.IsNullOrEmpty(strTArr[idx]) && Convert.ToInt32(strTArr[idx]) == TerminalID)
                                                isExist = true;
                                        }
                                        if (isExist)
                                        {
                                            //for (int j = 0; j < SystemConfig.RemoteConfig.AlarmPopup.PopupMax; j++)
                                            //{
                                            //if(m_pPictureDlg[j])
                                            //{
                                            //    if(strcmp(m_pPictureDlg[j]->m_szTime, szEventTime) == 0 && m_pPictureDlg[j]->m_TerminalID == TerminalID)
                                            //    {
                                            //        m_pPictureDlg[j]->InitImage(pPictureData);
                                            //        return;
                                            //    }
                                            //}
                                            //}

                                            strUserName = lsvEvent.Items[nIdx].SubItems[3].Text;

                                            PicturePopupFm picForm = PicturePopup.RealTime.Get(strEventTime);
                                            if (picForm == null)
                                            {
                                                if (PicturePopup.RealTime.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
                                                {
                                                    //this.SafeInvoke(l => PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1));
                                                    PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
                                                }

                                                //PicturePopupFm picPopup = new PicturePopupFm(TerminalID, nUserID, strUserName, strEventTime, pPictureData);
                                                //picPopup.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
                                                //PicturePopup.RealTime.Insert(picPopup);
                                                //PicturePopup.LastPopup = 0;
                                                //this.SafeInvoke(l => PicturePopup.RealTime.Show());


#if USC_Univ
                                                User usr = SystemConfig.UserInfo.GetUser(nUserID);
                                                if (usr == null)
                                                    PicturePopup.RealTime.Insert(TerminalID, nUserID, strUserName, "", "", strEventTime, pPictureData);
                                                else
                                                    PicturePopup.RealTime.Insert(TerminalID, nUserID, strUserName, usr.Unique, usr.UserMessage, strEventTime, pPictureData);
#else
                                                //PicturePopup.RealTime.Insert(TerminalID, logData.UserID, strUserName, strEventTime, pPictureData);
                                                PicturePopup.RealTime.Insert(TerminalID, nUserID, strUserName, strEventTime, pPictureData);
#endif



                                                PicturePopup.LastPopup = 0;
                                                //this.SafeInvoke(l => PicturePopup.RealTime.Show());
                                                PicturePopup.RealTime.Show();
                                            }
                                            else
                                            {
                                                picForm.UpdatePicture(pPictureData);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {

                }
            }
        }

        private void lsvEvent_MouseClick(object sender, MouseEventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_authLog) return;
            if (lsvEvent.SelectedIndices.Count < 1) return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                int index = lsvEvent.SelectedIndices[0];
                RequestPictureToServer(index, "Monitor Result");
            }
            else if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                //m_lstMenu.Show(lsvEvent);
            }
            //this.Focus();
            lsvEvent.Focus();
        }

        private void lsvEvent_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            if (lsvEvent.SelectedIndices.Count < 1) return;

            int index = lsvEvent.SelectedIndices[0];

            string strEventTime = lsvEvent.SelectedItems[0].SubItems[0].Text;
            string strTid = lsvEvent.SelectedItems[0].SubItems[1].Text;

            ExcuteDVRPlayer(Convert.ToInt32(strTid.Remove(Common.GetCodeSize(strTid))), Convert.ToInt32(strEventTime.Substring(0, 4)),
                Convert.ToInt32(strEventTime.Substring(5, 2)), Convert.ToInt32(strEventTime.Substring(8, 2)),
                Convert.ToInt32(strEventTime.Substring(11, 2)), Convert.ToInt32(strEventTime.Substring(14, 2)), Convert.ToInt32(strEventTime.Substring(17, 2)));

        }

        private void lsvEvent_onSelectedIndexChanged(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_authLog)
                return;

            if (lsvEvent.SelectedIndices.Count < 1) return;
            int index = lsvEvent.SelectedIndices[0];
            RequestPictureToServer(index, "Monitor Result");

            this.Focus();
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


            int tid = Convert.ToInt32(Common.GetCode(strTerminalID));
            int uid = strUserID == "****" ? 0 : Convert.ToInt32(strUserID); ;
            PicturePopup.ListClick.Update(tid, uid, strUserName, strDateTime, null);
            PicturePopup.LastPopup = 1;


            //if (!PicturePopup.Contains(strDateTime))
            //{
            //    if (PicturePopup.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
            //    {
            //        PicturePopup.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
            //    }
            //    PicturePopupFm picPopupDlg = new PicturePopupFm();
            //    picPopupDlg.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
            //    picPopupDlg.TID = Convert.ToInt32(strTerminalID.Remove(SystemConfig.ServerConfig.tidCipher));
            //    picPopupDlg.UID = strUserID == "****" ? 0 : Convert.ToInt32(strUserID);
            //    picPopupDlg.EventTime = strDateTime;
            //    PicturePopup.Insert(picPopupDlg);
            //}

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


            return true;
        }

        //void picPopupDlg_onClose(PicturePopupFm obj)
        //{
        //    PicturePopup.RealTime.Remove(obj);
        //}

        //void picClickPopupDlg_onClose(PicturePopupFm obj)
        //{
        //    PicturePopup.ClickPicPopup.onClose -= new PicturePopupFm.CloseDelegate(picClickPopupDlg_onClose);
        //    PicturePopup.ClickPicPopup.Dispose();
        //    PicturePopup.ClickPicPopup.Close();
        //    PicturePopup.ClickPicPopup = null;
        //}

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
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
            byte[] d_accessgroup = new byte[SIZE.CODE4 + 1]; byte[] l_accessgroup = new byte[4];

            string strQuery = "";
            // 관리자 별
            if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                strQuery = string.Format(" where (tEnter.C_Office = '{1}' or tEnter.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 0)// 부서
            {
                strQuery = string.Format(" where (tEnter.C_Office = '{1}' or tEnter.C_Office = '{2}') and (tEnter.C_Post = '{3}' or tEnter.C_Post = '{4}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }

            if (SocketManager.UDBClient.dbType == 3)
            {
                if (strQuery.Length > 0)
                    strQuery += string.Format(" and rownum < {0}", SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt);
                else
                    strQuery += string.Format("where rownum < {0}", SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt);
            }
            else if (SocketManager.UDBClient.dbType == 1 || SocketManager.UDBClient.dbType == 2)
            {
                strQuery += " order by tEnter.C_Date desc, tEnter.C_Time desc";
            }
            else
            {
                return;
                strQuery += " order by tEnter.C_Date desc, tEnter.C_Time desc";
            }


            byte retVal;
            try
            {
                if (SocketManager.UDBClient.dbType == 3)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tEnter left outer join tUser on tEnter.L_UID=tUser.L_ID", 19, strQuery,
                          "distinct tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                           "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                           "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                           "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                           "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                           "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                           "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                           "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                           "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                           "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                           "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                           "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                           "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                           "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                           "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                           "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device,
                           "tEnter.C_Office", UDBClient.DefColType.COL_CHAR, d_office, d_office.Length, l_office,
                           "tUser.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
                           "tUser.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup
                       );
                }
                else if (SocketManager.UDBClient.dbType == 1 || SocketManager.UDBClient.dbType == 2)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tEnter left outer join tUser on tEnter.L_UID=tUser.L_ID", 19, strQuery,
                               string.Format("distinct top {0} tEnter.C_Date", SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt), UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                               "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                               "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                               "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                               "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                               "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                               "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                               "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                               "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                               "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                               "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                               "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                               "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                               "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                               "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                               "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device,
                               "tEnter.C_Office", UDBClient.DefColType.COL_CHAR, d_office, d_office.Length, l_office,
                               "tUser.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
                               "tUser.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup
                               );
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tEnter left outer join tUser on tEnter.L_UID=tUser.L_ID", 19, strQuery,
                               "tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                               "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                               "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                               "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                               "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                               "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                               "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                               "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                               "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                               "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                               "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                               "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                               "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                               "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                               "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                               "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device,
                               "tEnter.C_Office", UDBClient.DefColType.COL_CHAR, d_office, d_office.Length, l_office,
                               "tUser.C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus,
                               "tUser.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, d_accessgroup.Length, l_accessgroup
                               );
                }

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        if (lsvEvent.Items.Count > SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt) break;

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
                        string strOffice = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));

                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            // 이름
                            byte[] tmpArr = new byte[65];
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                            strName = Common.GetString(tmpArr);
                            strName = strName.Replace("\0", "");
                            // 사원번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                            strUnique = Common.GetString(tmpArr);
                            strUnique = strUnique.Replace("\0", "");
                        }


                        // ------------------------------------------------------------------------------------------
                        // 인증 시각
                        string str = "";
                        string strEventTime = string.Format("{0} {1}",
                            strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"));

                        ListViewItem lvi = new ListViewItem(strEventTime);
                        lvi.Name = strEventTime;

                        // 단말기 정보 표시
                        Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);
                        if (m_colLst.Visible("TDS_TERMINAL"))
                        {
                            string strTName = "";
                            if (t != null)
                                strTName = t.Name;
                            str = string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strTName);
                            lvi.SubItems.Add(str);
                        }

                        // 사용자 ID
                        if (m_colLst.Visible("TDS_USERID"))
                        {
                            if (nUid > 0)
                                str = nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                            else
                                str = Global.NONE_DEFINED;
                            lvi.SubItems.Add(str);
                        }

                        // User Info
                        if (m_colLst.Visible("TDS_NAME"))
                            lvi.SubItems.Add(strName);
                        if (m_colLst.Visible("TDC_UNIQUE_NUMBER"))
                            lvi.SubItems.Add(strUnique);

                        if (m_colLst.Visible("TDS_BRANCH"))
                        {
                            CodeName cn = SystemConfig.BranchInfo.GetCodeName(strOffice);
                            if (cn == null)
                                lvi.SubItems.Add(Common.GetCodeNameString(cn));
                            else
                                lvi.SubItems.Add(Common.GetCodeNameString(cn));
                        }
                        if (m_colLst.Visible("TDS_DEPARTMENT"))
                        {
                            lvi.SubItems.Add("");
                        }
                        if (m_colLst.Visible("TDS_TITLE"))
                        {
                            lvi.SubItems.Add("");
                        }
                        if (m_colLst.Visible("TDS_LOCATION"))
                        {
                            string strLocation = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                            str = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, strLocation);
                            lvi.SubItems.Add(str);
                        }
                        if (m_colLst.Visible("TDS_ACCESSGROUP"))
                        {
                            string strAccess = Common.GetString(d_accessgroup, 0, BitConverter.ToInt32(l_accessgroup, 0));
                            str = Common.GetCodeNameString(SystemConfig.AccessInfo, strAccess);
                            lvi.SubItems.Add(str);
                        }

                        //인증모드
                        if (t == null)
                        {
                            if (m_colLst.Visible("TDS_CLASS"))
                            {
                                lvi.SubItems.Add(Global.NONE_DEFINED);
                            }
                            if (m_colLst.Visible("TDS_MODE"))
                            {
                                lvi.SubItems.Add(Global.NONE_DEFINED);
                            }
                        }
                        else
                        {
                            if (t.FnMeal == 1)
                            {
                                // 사용자 구분 ==> 식사 구분으로 사용(방문객은 무조건 인증 실패)
                                if (m_colLst.Visible("TDS_CLASS"))
                                {
                                    switch (nEtc) //logData.TimeInfo.dummy)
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
                                }
                                if (m_colLst.Visible("TDS_MODE"))
                                {
                                    // Function Mode (메뉴 선택 모드)
                                    if (nMode == 1)
                                        str = "Meal 1";
                                    else if (nMode == 2)
                                        str = "Meal 2";
                                    else if (nMode == 4)
                                        str = "Meal 3";
                                    else if (nMode == 5)
                                        str = "Meal 4";
                                    else if (nMode == 3)
                                        str = "Meal 5";
                                    else
                                        str = Global.NONE_DEFINED;
                                    lvi.SubItems.Add(str);
                                }
                            }
                            else
                            {
                                // 사용자 구분
                                if (m_colLst.Visible("TDS_CLASS"))
                                {
                                    if (nUserType == Global.USER_EMPLOYE)
                                        str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                                    else // 모두 방문자로 처리
                                        str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                                    lvi.SubItems.Add(str);
                                }

                                if (m_colLst.Visible("TDS_MODE"))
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
                                                        else
                                                            lvi.SubItems.Add("####");
                                                        break;
                                                }
                                                break;
                                            }
                                    }
                                }
                            }
                            // 인증 타입
                            if (m_colLst.Visible("TDS_TYPE"))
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
                                    case 0x07:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY)); break;
                                    case 0x08:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE7)); break; // 1:N Iris
                                    case 0x09:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE8)); break; // 1:1 Iris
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
                            if (m_colLst.Visible("TDS_CARDSERIAL"))
                            {
                                lvi.SubItems.Add(strCard);
                            }
                            if (m_colLst.Visible("TDS_RESULT"))
                            {
                                switch (nResult)
                                {
                                    case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                                    case 0x01:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER));
                                        lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor);
                                        break;
                                    case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); lvi.ForeColor = Color.Red; break;
                                    case 0x0b: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x0c: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x0d: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x0e: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x0f: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x10: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x11: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT)); lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.AuthFailListColor); break;
                                    case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); lvi.ForeColor = Color.ForestGreen; break;
                                    case 0x21: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DURESS)); lvi.ForeColor = Color.Red; break;
                                    default:
                                        lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                        lvi.ForeColor = Color.Red;
                                        break;
                                }
                            }

                            if (m_colLst.Visible("TDC_EXTERNAL_DEVICE"))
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

                        lsvEvent.AddItem(lvi);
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

        private void ExcuteDVRPlayer(int tid, int year, int month, int day, int hour, int minute, int second)
        {
            Terminal_DvrInfo pTerminalDVRInfo = SystemConfig.m_mapTerminalDVRInfo[tid];
            if (pTerminalDVRInfo != null && SystemConfig.m_mapDVRInfo.ContainsKey(pTerminalDVRInfo.dvrID))
            {
                int hWnd = (int)WinAPI.FindWindow(null, string.Format("DVRPlayer"));

                if (hWnd <= 0)
                {
                    System.Diagnostics.ProcessStartInfo run = new System.Diagnostics.ProcessStartInfo();
                    run.FileName = string.Format("{0}\\DVRPlayer.exe", Global.StartupPath);
                    System.Diagnostics.Process.Start(run);
                }

                int nRetryCount = 0;
                while (nRetryCount < 10)
                {
                    hWnd = (int)WinAPI.FindWindow(null, string.Format("DVRPlayer"));
                    if (hWnd > 0)
                    {
                        break;
                    }
                    else
                    {
                        nRetryCount++;
                        System.Threading.Thread.Sleep(500);
                    }
                }

                if (hWnd > 0)
                {
                    DvrInfo pDVRInfo = SystemConfig.m_mapDVRInfo[pTerminalDVRInfo.dvrID];

                    DVRConfig dvrConfig = new DVRConfig();
                    Common.memcpy(dvrConfig.ip, 0, Common.GetBytes(pDVRInfo.dvrIP), 0, Common.GetLength(pDVRInfo.dvrIP));
                    dvrConfig.port = pDVRInfo.dvrPort;
                    Common.memcpy(dvrConfig.id, 0, Common.GetBytes(pDVRInfo.dvrLoginID), 0, Common.GetLength(pDVRInfo.dvrLoginID));
                    Common.memcpy(dvrConfig.pwd, 0, Common.GetBytes(pDVRInfo.dvrLoginPW), 0, Common.GetLength(pDVRInfo.dvrLoginPW));

                    dvrConfig.port = pDVRInfo.dvrPort;

                    DateTime eventTime = new DateTime(year, month, day, hour, minute, second);
                    eventTime.AddSeconds(-pDVRInfo.prevTime);
                    dvrConfig.ti.year = (ushort)eventTime.Year;
                    dvrConfig.ti.mon = (byte)eventTime.Month;
                    dvrConfig.ti.day = (byte)eventTime.Day;
                    dvrConfig.ti.hour = (byte)eventTime.Hour;
                    dvrConfig.ti.min = (byte)eventTime.Minute;
                    dvrConfig.ti.sec = (byte)eventTime.Second;

                    dvrConfig.channel[0] = pTerminalDVRInfo.chnl[0];
                    dvrConfig.channel[1] = pTerminalDVRInfo.chnl[1];


                    //COPYDATASTRUCT_DVR copyData = new COPYDATASTRUCT_DVR();
                    //copyData.dwData = (IntPtr)(0x0400 + 105);
                    //copyData.cbData = Marshal.SizeOf(dvrConfig);
                    //copyData.lpData =Marshal. DataManager.StructToByte(dvrConfig);
                    //IntPtr copyDataBuff = IntPtrAlloc(copyData);   
                    //WinAPI.SendMessage((IntPtr)hWnd, WinAPI.WM_COPYDATA, IntPtr.Zero, copyDataBuff);




                    COPYDATASTRUCT_DVR copyData = new COPYDATASTRUCT_DVR();
                    copyData.dwData = (IntPtr)(0x0400 + 105);
                    copyData.cbData = Marshal.SizeOf(dvrConfig);
                    byte[] dvrConfigArr = DataManager.StructToByte(dvrConfig);
                    IntPtr unmanagedPointer = Marshal.AllocHGlobal(dvrConfigArr.Length);
                    Marshal.Copy(dvrConfigArr, 0, unmanagedPointer, dvrConfigArr.Length);
                    copyData.lpData = unmanagedPointer;
                    IntPtr copyDataBuff = IntPtrAlloc(copyData);
                    //IntPtr copyDataBuff = Marshal.AllocHGlobal(Marshal.SizeOf(copyData));
                    //Marshal.StructureToPtr(copyData, copyDataBuff, true);

                    WinAPI.SendMessage((IntPtr)hWnd, WinAPI.WM_COPYDATA, IntPtr.Zero, copyDataBuff);

                    Marshal.FreeCoTaskMem(copyData.lpData);
                    Marshal.FreeCoTaskMem(copyDataBuff);

                }
                else
                {
                    MessageBoxEx.Show("Not Found DVRPlayer");
                }
            }

        }

        [StructLayout(LayoutKind.Sequential)]
        public struct COPYDATASTRUCT_DVR
        {
            public IntPtr dwData;
            public int cbData;
            //public byte[] lpData;
            public IntPtr lpData;

        }

        public static IntPtr IntPtrAlloc<T>(T param)
        {
            IntPtr retval = Marshal.AllocHGlobal(Marshal.SizeOf(param));
            Marshal.StructureToPtr(param, retval, false);
            return (retval);
        }

        private void ucAuthentiLogList_Resize(object sender, EventArgs e)
        {
            lsvEvent.Size = new Size(this.Width - 5, this.Height - pnlTop.Height);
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
