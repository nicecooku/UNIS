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
using unis.presentation.popup;
using unis.controls;

namespace unis.presentation.view.monitor
{
    public partial class ucEventList : UserControl, IBasicStyle
    {
        string[] m_listColumn = { "TDS_TIME", "TDS_TERMINALID", "TDS_TERMINALNAME", "TDS_PARTITION", "TDS_EXCONTROL_ACCOUNT", "TDS_CLASS", "TDC_EVENT", "TDS_QUALIFIER", "TDS_ID", "TDC_REMARK" };

        readonly object _syncLock = new object();

        public ucEventList()
        {
            InitializeComponent();

            if (!SystemConfig.LogonInfo.auth.Monitor_event)
                return;

            lsvEvent.ContextMenuStrip = ctmList;
        }

        #region IBasicStyle 멤버
        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_EVENTLIST);

            if (!SystemConfig.LogonInfo.auth.Monitor_event)
                return;

            mnuClear.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LISTCLEAR);

            bool isFirst = true;
            this.lsvEvent.ClearColumns();
            foreach (string item in m_listColumn)
            {
                ColumnHeaderEx column = new ColumnHeaderEx();
                column.ColumnText = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                if (isFirst) column.Width = 150;
                else column.Width = 80;
                this.lsvEvent.AddColumn(column);

            }

            lsvEvent.UpdateColumns();
        }

        public void InitFont(Font font)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_event)
                return;

            this.Font = font;
            this.lsvEvent.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);
            ctmList.Font = font;
        }

        public void InitData()
        {
        }

        public void Destroy()
        {
        }

        #endregion

        public void InsertEventList(DateTime dt, int tid, int uid, int log_class, int log_detail)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_event)
                return;

            InsertEventList(dt, tid, uid, log_class, log_detail, null);
        }

        public void InsertEventList(DateTime dt, int tid, int uid, int log_class, int log_detail, byte[] pszEvent)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_event)
                return;

            lock (_syncLock)
            {
                bool fAlarm = false;

                // 권한 있는 단말기만 처리
                string strTerminalID;
                string strTerminalName;
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
                if (t == null) return;

                if (lsvEvent.Items.Count > SystemConfig.RemoteConfig.General.MonitorLstMaxCnt && SystemConfig.RemoteConfig.General.MonitorLstMaxCnt > 0)
                {
                    //int nListCount = 10;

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

                    //        for (int i = items.Length - 1; i >= 0; i--)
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

                strTerminalName = t.Name;



                strTerminalID = tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');

                string strClass = "", strDetail = "", strRemark = "";
                string strName;

                // 아이콘 표시
                //string strSource(pszEvent);
                MapFunc mf = new MapFunc();
                int nIcon = mf.GetMapEventString(log_class, log_detail, ref strClass, ref strDetail, pszEvent, pszEvent == null ? 0 : pszEvent.Length);

                switch (log_class)
                {
                    case 3:
                        {
                            User user = SystemConfig.UserInfo.GetUser(uid);

                            if (log_detail == 39) // 블랙리스트 인증시도
                            {
                                strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS3);
                                if (uid == 0) // 마스타
                                {
                                    strName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
                                }
                                else
                                {
                                    strName = user.Name;
                                }
                            }
                            else // 일반 출입문 조작
                            {
                                strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS3);
                                if (uid == 0) // 마스타
                                {
                                    strName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
                                }
                                else
                                {
                                    strName = user.Name;
                                }
                            }
                            strRemark = string.Format("USER({0}:{1})", uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName);
                        } break;
                    case 6: // 피플카운트
                        {
                            if (Common.HiByte(log_detail) == 70)
                            {
                                strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_ERROR);
                                strRemark = string.Format("ZoneID : {0}", Common.LoByte(log_detail));
                            }
                            else if (Common.HiByte(log_detail) == 71)
                            {
                                strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_RECOVERY);
                                strRemark = string.Format("ZoneID : {0}", Common.LoByte(log_detail));
                            }
                            break;
                        }
                    case 100: // ACU Alarm 이벤트 // Medical Alarm 
                    case 110: // ACU Alarm 이벤트 // Fire Alarm
                    case 120: // ACU Alarm 이벤트 // Panic Alarm
                    case 130: // ACU Alarm 이벤트 // Burglar Alarm
                    case 140: // ACU Alarm 이벤트 // General Alarm
                    case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
                    case 200: // ACU Alarm 이벤트 // Fire Supervisory
                    case 300: // ACU Alarm 이벤트 // System Trouble
                    case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
                    case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
                    case 350: // ACU Alarm 이벤트 // Communication Troubles
                    case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
                    case 380: // ACU Alarm 이벤트 // Sensor Trouble
                    case 400: // ACU Alarm 이벤트 // Open/Close
                    case 410: // ACU Alarm 이벤트 // Remote Access
                    case 420: // ACU Alarm 이벤트 // Access Control
                    case 500: // ACU Alarm 이벤트 // System Disable
                    case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
                    case 530: // ACU Alarm 이벤트 // System Peripheral Disable
                    case 550: // ACU Alarm 이벤트 // Communication Disable
                    case 570: // ACU Alarm 이벤트 // Bypass
                    case 600: // ACU Alarm 이벤트 // Test/Misc.
                    case 700:
                        {
                            string str = Common.GetString(pszEvent);
                            // 2016-03-21 이재우 수정. str.Remove(0, 12).Remove(3) 여기서 오류 발생
                            //strRemark = string.Format("{0} 18 {1} {2} {3} {4}", str.Remove(4), str.Remove(0, 6).Remove(1), str.Remove(0, 7).Remove(3), str.Remove(0, 10).Remove(2), str.Remove(0, 12).Remove(3));
                            strRemark = string.Format("{0} 18 {1} {2} {3} {4}", str.Substring(0, 4), str.Substring(6, 1), str.Substring(7, 3), str.Substring(10, 2), str.Substring(12, 3));
                            fAlarm = true;
                            break;
                        }
                }


                switch (log_detail)
                {
                    case 11: if (SystemConfig.RemoteConfig.AlarmPopup.Disconnect) fAlarm = true;
                        break;
                    case 15: if (SystemConfig.RemoteConfig.AlarmPopup.CoverOpen) fAlarm = true;
                        break;
                    case 25: if (SystemConfig.RemoteConfig.AlarmPopup.DoorPick) fAlarm = true;
                        break;
                    case 26: if (SystemConfig.RemoteConfig.AlarmPopup.NotClose) fAlarm = true;
                        break;
                    case 28: if (SystemConfig.RemoteConfig.AlarmPopup.LockError) fAlarm = true;
                        break;
                    case 39: if (SystemConfig.RemoteConfig.AlarmPopup.Blacklist) fAlarm = true;
                        break;
                    case 41:
                    case 42:
                    case 43:
                    case 44:
                    case 45:
                    case 46:
                        fAlarm = true; // 무조건 알람(긴급상황)
                        break;
                    case 48:
                        if (SystemConfig.RemoteConfig.AlarmPopup.DuressFinger) fAlarm = true;
                        break;
                    case 51:
                    case 52:
                    case 53:
                    case 54:
                    case 55:
                    case 56:
                    case 57:
                    case 58:
                        fAlarm = true; // 무조건 알람(외부신호)
                        break;
                    case 65:
                        //if (SystemConfig.RemoteConfig.AlarmPopup.TailGate == 1) fAlarm = true;
                        break;
                    case 70:
                    case 71:
                        //if (SystemConfig.RemoteConfig.AlarmPopup.CounterError == 1) fAlarm = true;
                        break;
                    default:
                        break;
                }

                if (log_detail >= 100)
                {
                    // ACU Alarm
                    fAlarm = true;
                }

                string strEventTime = dt.ToString("yyyy-MM-dd HH:mm:ss");
                Alarm_data data = new Alarm_data();
                string strQualifier = null, strAccount = null, strPartition = null, strTargetID = null;
                if (pszEvent != null)
                {
                    Common.ParsingACUAlarmString(pszEvent, pszEvent.Length, data);
                    if (data.Qualifier == 1)
                        strQualifier = MultiLanguage.GetText(MultiLanUnique.TDS_ALARM);
                    else if (data.Qualifier == 3)
                        strQualifier = MultiLanguage.GetText(MultiLanUnique.TDS_RESTORE);

                    strAccount = string.Format("{0}", data.Account.ToString().PadLeft(4, '0'));
                    strPartition = string.Format("{0}", data.Partition.ToString().PadLeft(2, '0'));
                    strTargetID = string.Format("{0}", data.TargetID.ToString().PadLeft(3, '0'));
                    strRemark = Common.GetString(pszEvent, 0, pszEvent.Length - 1);
                }

                ListViewItem lvi = new ListViewItem(strEventTime);
                lvi.SubItems.Add(strTerminalID);
                lvi.SubItems.Add(strTerminalName);
                lvi.SubItems.Add(strPartition);
                lvi.SubItems.Add(strAccount);
                lvi.SubItems.Add(strClass);
                lvi.SubItems.Add(strDetail);
                lvi.SubItems.Add(strQualifier);
                lvi.SubItems.Add(strTargetID);
                lvi.SubItems.Add(strRemark);
                lvi.ImageIndex = nIcon;
                //m_lcevent.SetItem(0, 0, LVIF_IMAGE, NULL, nIcon, INDEXTOSTATEIMAGEMASK(nIcon), LVIS_STATEIMAGEMASK, 0);
                                               
                //System.Threading.ThreadPool.QueueUserWorkItem(delegate
                //{
                //    lsvEvent.BeginInvoke(new Action(() => lsvEvent.InsertItem(0, lvi)));
                //});

                //this.SafeInvoke(l => lsvEvent.InsertItems(0, lvi));
                if (lsvEvent.InvokeRequired)
                {
                    lsvEvent.BeginInvoke(new Action(() => lsvEvent.InsertItem(0, lvi)));
                    //lsvEvent.Invoke(new StatusChangedHandle(InsertItem), new object[] { lvi });                   
                }
                else
                {
                    lsvEvent.InsertItem(0, lvi);
                }
                

                bool ret = Common.CheckACUAlarmAuthority(log_class);
                if (ret == false) return;

                if (fAlarm)
                {
                    this.SafeInvoke(l =>
                    {
                        if (AlarmPopup.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
                        {
                            AlarmPopup.Close(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);
                        }
                        AlarmPopupFm alarmPopupDlg;
                        //string strID = string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID), strTerminalID);

                        int nUid = 0;
                        if (log_class == 3 || log_detail == 39 || log_detail == 48)
                            nUid = uid;
                        if (log_class >= 100)
                        {
                            //AlarmPopup.StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strClass);
                            alarmPopupDlg = new AlarmPopupFm(tid, nUid, strEventTime, strClass, strDetail);
                        }
                        else
                        {
                            //AlarmPopup.StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strRemark);
                            alarmPopupDlg = new AlarmPopupFm(tid, nUid, strEventTime, strDetail, strRemark);
                        }
                        alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
                        AlarmPopup.Insert(alarmPopupDlg);
                        AlarmPopup.Show();
                    });
                }
            }
        }

        //private delegate void StatusChangedHandle(ListViewItem lvi);
        //public void InsertItem(ListViewItem lvi)
        //{
        //    lsvEvent.InsertItems(0, lvi);
        //}

        void alarmPopupDlg_onClose(AlarmPopupFm obj)
        {
            AlarmPopup.Remove(obj);
            AlarmPopup.SetAutoLocation();
        }

        private void mnuClear_Click(object sender, EventArgs e)
        {
            lsvEvent.Items.Clear();
        }

        private void ucEventList_Resize(object sender, EventArgs e)
        {
            lsvEvent.Size = new Size(this.Width - 5, this.Height - pnlTop.Height);
        }


    }
}
