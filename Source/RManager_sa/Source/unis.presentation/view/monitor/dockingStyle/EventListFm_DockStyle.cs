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

namespace unis.presentation.view.monitor
{
    public partial class EventListFm_DockStyle : Form
    {
        public EventListFm_DockStyle()
        {
            InitializeComponent();
        }

        public void InitControlText()
        {
            colTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            colTID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            colTName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALNAME);
            colPartition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            colAccount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXCONTROL_ACCOUNT);
            colClass.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            colEvent.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EVENT);
            colDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_QUALIFIER);
            colTargetID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            colRemark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
        }

        public void InsertEventList(DateTime dt, int tid, int uid, int log_class, int log_detail)
        {
            InsertEventList(dt, tid, uid, log_class, log_detail, null);
        }

        public void InsertEventList(DateTime dt, int tid, int uid, int log_class, int log_detail, byte[] pszEvent)
        {
            bool fAlarm = false;

            // 권한 있는 단말기만 처리
            string strTerminalID;
            string strTerminalName;
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null) return;

            if (lsvEvent.Items.Count > SystemConfig.RemoteConfig.General.MonitorLstMaxCnt && SystemConfig.RemoteConfig.General.MonitorLstMaxCnt > 0)
                this.SafeInvoke(l => lsvEvent.Items.RemoveAt(SystemConfig.RemoteConfig.General.MonitorLstMaxCnt));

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
                        strRemark = string.Format("{0} 18 {1} {2} {3} {4}", str.Remove(4), str.Remove(0, 6).Remove(1), str.Remove(0, 7).Remove(3), str.Remove(0, 10).Remove(2), str.Remove(0, 12).Remove(3));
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
            this.SafeInvoke(l => lsvEvent.Items.Insert(0, lvi));

            if (fAlarm)
            {
                this.SafeInvoke(l =>
                {
                    if (AlarmPopup.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
                    {
                        AlarmPopup.Close(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);                        
                    }
                    AlarmPopupFm alarmPopupDlg;
                    string strID = string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID), strTerminalID);
                    if (log_class >= 100)
                    {
                        //AlarmPopup.StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strClass);
                        alarmPopupDlg = new AlarmPopupFm(tid, tid, strEventTime, strDetail, strClass);
                    }
                    else
                    {
                        //AlarmPopup.StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strRemark);
                        alarmPopupDlg = new AlarmPopupFm(tid, tid, strEventTime, strDetail, strRemark);
                    }
                    alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
                    AlarmPopup.Insert(alarmPopupDlg);
                    AlarmPopup.Show();
                });
            }
        }

        void alarmPopupDlg_onClose(AlarmPopupFm obj)
        {
            AlarmPopup.Remove(obj);
        }

        private void mnuClear_Click(object sender, EventArgs e)
        {
            lsvEvent.Items.Clear();
        }
    }
}
