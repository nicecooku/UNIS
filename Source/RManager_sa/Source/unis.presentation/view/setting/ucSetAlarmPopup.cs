using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.setting
{
    public partial class ucSetAlarmPopup : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private AlarmPopupConfig m_config;
        public AlarmPopupConfig Config
        {
            set
            {
                m_config = value;

                txtMaxCount.Text = m_config.PopupMax.ToString();
                txtWndSize.Text = m_config.PopupSize.ToString();
                txtCloseTime.Text = m_config.PopupTime.ToString();

                if (m_config.SoundType == 0)
                    rdbNoUse.Checked = true;
                else if (m_config.SoundType == 1)
                    rdbBuzz.Checked = true;
                else if (m_config.SoundType == 2)
                    rdbSound.Checked = true;
                txtFileName.Text = m_config.SoundFile;

                chkMatchingFail.Checked = m_config.MatchingFail;
                chkDisconnect.Checked = m_config.Disconnect;
                chkCoverOpen.Checked = m_config.CoverOpen;
                chkDoorPick.Checked = m_config.DoorPick;
                chkNotClose.Checked = m_config.NotClose;
                chkLockError.Checked = m_config.LockError;
                chkBlacklist.Checked = m_config.Blacklist;
                chkDuressFinger.Checked = m_config.DuressFinger;

                chkMedical.Checked = m_config.ACUAlarm.Medical;
                chkFireAlarms.Checked = m_config.ACUAlarm.FireAlarms;
                chkPanicAlarms.Checked = m_config.ACUAlarm.PanicAlarms;
                chkBurglarAlarms.Checked = m_config.ACUAlarm.BurglarAlarms;
                chkGeneralAlarms.Checked = m_config.ACUAlarm.GeneralAlarms;
                chkHourNonBurglary.Checked = m_config.ACUAlarm.HourNonBurglary;
                chkSystemPeripheralTroubles.Checked = m_config.ACUAlarm.SystemPeripheralTroubles;
                chkSounderTroubles.Checked = m_config.ACUAlarm.SounderRelayTroubles;
                chkSystemTroubles.Checked = m_config.ACUAlarm.SystemTroubles;
                chkFireSupervisory.Checked = m_config.ACUAlarm.FireSupervisory;
                chkCommDisables.Checked = m_config.ACUAlarm.CommunicationDisables ;
                chkSystemPeripheralDisables.Checked = m_config.ACUAlarm.SystemPeripheralDisables ;
                chkSounderDisables.Checked = m_config.ACUAlarm.SounderRelayDisables;
                chkSystemDisables.Checked = m_config.ACUAlarm.SystemDisables;
                chkAccessControl.Checked = m_config.ACUAlarm.AccessControl;
                chkRemoteAccess.Checked = m_config.ACUAlarm.RemoteAccess;
                chkOpenClose.Checked = m_config.ACUAlarm.OpenClose;
                chkSensor.Checked = m_config.ACUAlarm.Sensor;
                chkProtectionLoop.Checked = m_config.ACUAlarm.ProtectionLoop;
                chkCommTroubles.Checked = m_config.ACUAlarm.CommunicationTroubles;
                chkMiscellaneous.Checked = m_config.ACUAlarm.Miscellaneous;
                chkSpecialCodes.Checked = m_config.ACUAlarm.SpecialCodes;
                chkPersonnelMonitoring.Checked = m_config.ACUAlarm.PersonnelMonitoring;
                chkScheduling.Checked = m_config.ACUAlarm.Scheduling;
                chkEventLog.Checked = m_config.ACUAlarm.EventLog;
                chkTestMisc.Checked = m_config.ACUAlarm.TestMisc;
                chkBypasses.Checked = m_config.ACUAlarm.Bypasses;
                chkExpand.Checked = m_config.ACUAlarm.Expand;

            }
            get { return m_config; }
        }

        public ucSetAlarmPopup()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblMaxCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_POPUP_MAX);
            lblWndSize.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_POPUP_SIZE);
            lblCloseTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_POPUP_TIME);
            grbSound.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ALARM_SOUND);

            rdbNoUse.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NOT_USE);
            rdbBuzz.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_BUZZ);
            rdbSound.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_SOUND);

            lblFileName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME);
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            expando_basic.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALARM_SELECT);
            chkDisconnect.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL11);
            chkMatchingFail.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MATCHING_FAIL);
            chkCoverOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL15);
            chkDoorPick.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25);
            chkNotClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26);
            chkLockError.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28);
            chkBlacklist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT);
            chkDuressFinger.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS);

            string str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_ACU), MultiLanguage.GetText(MultiLanUnique.TDS_ALARM_SELECT));
            expando_acu.Text = str;

            chkMedical.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_100");
            chkFireAlarms.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_110");
            chkPanicAlarms.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_120");
            chkBurglarAlarms.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_130");
            chkGeneralAlarms.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_140");
            chkHourNonBurglary.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_150");
            chkFireSupervisory.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_200");
            chkSystemTroubles.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_300");
            chkSounderTroubles.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_320");
            chkSystemPeripheralTroubles.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_330");
            chkCommTroubles.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_350");
            chkProtectionLoop.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_370");
            chkSensor.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_380");
            chkOpenClose.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_400");
            chkRemoteAccess.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_411");
            chkAccessControl.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_421");
            chkSystemDisables.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_501");
            chkSounderDisables.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_520");
            chkSystemPeripheralDisables.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_531");
            chkCommDisables.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_551");
            chkBypasses.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_570");
            chkTestMisc.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_601");
            chkEventLog.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_621");
            chkScheduling.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_630");
            chkPersonnelMonitoring.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_641");
            chkSpecialCodes.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_651");
            chkMiscellaneous.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_654");
            chkExpand.Text = MultiLanguage.GetText("TDS_MCP040_ALARMCLASS_700");
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            grbSound.Font = font;
            expando_basic.Font = font;
            expando_acu.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void txtMaxCount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMaxCount.Text))
            {
                m_config.PopupMax = Convert.ToInt32(txtMaxCount.Text);
                if (m_config.PopupMax < 0)
                {
                    m_config.PopupMax = 0;
                    txtMaxCount.Text = m_config.PopupMax.ToString();
                }
                if (m_config.PopupMax > 50)
                {
                    m_config.PopupMax = 50;
                    txtMaxCount.Text = m_config.PopupMax.ToString();
                }
                UpdateConfigValue();
            }
        }

        private void txtWndSize_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtWndSize.Text))
            {
                m_config.PopupSize = Convert.ToInt32(txtWndSize.Text);
                if (m_config.PopupSize < 0)
                    m_config.PopupSize = 0;
                if (m_config.PopupSize > 2)
                    m_config.PopupSize = 2;
                txtWndSize.Text = m_config.PopupSize.ToString();
                UpdateConfigValue();
            }
        }

        private void txtCloseTime_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCloseTime.Text))
            {
                m_config.PopupTime = Convert.ToInt32(txtCloseTime.Text);
                if (m_config.PopupTime < 0)
                    m_config.PopupTime = 0;
                if (m_config.PopupTime > 600)
                    m_config.PopupTime = 600;
                txtCloseTime.Text = m_config.PopupTime.ToString();
                UpdateConfigValue();
            }
        }

        private void rdbNoUse_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbNoUse.Checked)
            {
                txtFileName.Enabled = false;
                btnFind.Enabled = false;

                m_config.SoundType = 0;
                UpdateConfigValue();
            }
        }

        private void rdbBuzz_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbBuzz.Checked)
            {
                txtFileName.Enabled = false;
                btnFind.Enabled = false;

                m_config.SoundType = 1;
                UpdateConfigValue();
            }
        }

        private void rdbSound_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSound.Checked)
            {
                txtFileName.Enabled = true;
                btnFind.Enabled = true;

                m_config.SoundType = 2;
                UpdateConfigValue();
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDlg = new OpenFileDialog();
            //openFileDlg.Filter = "mp3 files|*.mp3|wav files|*.wav";
            openFileDlg.Filter = "wav files|*.wav";
            if (openFileDlg.ShowDialog(this) == DialogResult.OK)
            {
                m_config.SoundFile = openFileDlg.FileName;
                txtFileName.Text = openFileDlg.FileName;
                UpdateConfigValue();
            }
        }

        private void chkMatchingFail_CheckedChanged(object sender, EventArgs e)
        {
            m_config.MatchingFail = chkMatchingFail.Checked;
            UpdateConfigValue();

        }

        private void chkDisconnect_CheckedChanged(object sender, EventArgs e)
        {
            m_config.Disconnect = chkDisconnect.Checked;
            UpdateConfigValue();
        }

        private void chkCoverOpen_CheckedChanged(object sender, EventArgs e)
        {
            m_config.CoverOpen = chkCoverOpen.Checked;
            UpdateConfigValue();
        }

        private void chkDoorPick_CheckedChanged(object sender, EventArgs e)
        {
            m_config.DoorPick = chkDoorPick.Checked;
            UpdateConfigValue();
        }

        private void chkNotClose_CheckedChanged(object sender, EventArgs e)
        {
            m_config.NotClose = chkNotClose.Checked;
            UpdateConfigValue();
        }

        private void chkLockError_CheckedChanged(object sender, EventArgs e)
        {
            m_config.LockError = chkLockError.Checked;
            UpdateConfigValue();
        }

        private void chkBlacklist_CheckedChanged(object sender, EventArgs e)
        {
            m_config.Blacklist = chkBlacklist.Checked;
            UpdateConfigValue();
        }

        private void chkDuressFinger_CheckedChanged(object sender, EventArgs e)
        {
            m_config.DuressFinger = chkDuressFinger.Checked;
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.RemoteConfig.AlarmPopup.PopupMax != m_config.PopupMax || SystemConfig.RemoteConfig.AlarmPopup.PopupSize != m_config.PopupSize || SystemConfig.RemoteConfig.AlarmPopup.PopupTime != m_config.PopupTime
                || SystemConfig.RemoteConfig.AlarmPopup.SoundType != m_config.SoundType || SystemConfig.RemoteConfig.AlarmPopup.SoundFile != m_config.SoundFile
                || SystemConfig.RemoteConfig.AlarmPopup.MatchingFail != m_config.MatchingFail || SystemConfig.RemoteConfig.AlarmPopup.Disconnect != m_config.Disconnect
                || SystemConfig.RemoteConfig.AlarmPopup.CoverOpen != m_config.CoverOpen || SystemConfig.RemoteConfig.AlarmPopup.DoorPick != m_config.DoorPick
                || SystemConfig.RemoteConfig.AlarmPopup.NotClose != m_config.NotClose || SystemConfig.RemoteConfig.AlarmPopup.LockError != m_config.LockError
                || SystemConfig.RemoteConfig.AlarmPopup.Blacklist != m_config.Blacklist || SystemConfig.RemoteConfig.AlarmPopup.DuressFinger != m_config.DuressFinger)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void txtMaxCount_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAXPOPUP);
        }

        private void txtWndSize_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPSIZE);
        }

        private void txtCloseTime_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPDELAYTIME);
        }

        private void rdbNoUse_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NOALARMSOUND);
        }

        private void rdbBuzz_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ALARMBUZZ);
        }

        private void rdbSound_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ALARMSOUND);
        }

        private void txtFileName_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ALARMFILEFIND);
        }

        private void chkMatchingFail_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void chkNotClose_MouseEnter(object sender, EventArgs e)
        {

        }

        private void chkDisconnect_MouseEnter(object sender, EventArgs e)
        {

        }

        private void chkCoverOpen_MouseEnter(object sender, EventArgs e)
        {

        }

        private void chkDoorPick_MouseEnter(object sender, EventArgs e)
        {

        }

        private void chkLockError_MouseEnter(object sender, EventArgs e)
        {

        }

        private void chkBlacklist_MouseEnter(object sender, EventArgs e)
        {

        }

        private void chkDuressFinger_MouseEnter(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// MCP Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkMedical_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.Medical = chkMedical.Checked;

            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Medical != m_config.ACUAlarm.Medical)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨
        }

        private void chkFireAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.FireAlarms = chkFireAlarms.Checked;

            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.FireAlarms != m_config.ACUAlarm.FireAlarms)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkPanicAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.PanicAlarms = chkPanicAlarms.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.PanicAlarms != m_config.ACUAlarm.PanicAlarms)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkBurglarAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.BurglarAlarms = chkBurglarAlarms.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.BurglarAlarms != m_config.ACUAlarm.BurglarAlarms)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkGeneralAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.GeneralAlarms = chkGeneralAlarms.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.GeneralAlarms != m_config.ACUAlarm.GeneralAlarms)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkHourNonBurglary_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.HourNonBurglary = chkHourNonBurglary.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.HourNonBurglary != m_config.ACUAlarm.HourNonBurglary)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkFireSupervisory_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.FireSupervisory = chkFireSupervisory.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.FireSupervisory != m_config.ACUAlarm.FireSupervisory)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSystemTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SystemTroubles = chkSystemTroubles.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemTroubles != m_config.ACUAlarm.SystemTroubles)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSounderTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SounderRelayTroubles = chkSounderTroubles.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SounderRelayTroubles != m_config.ACUAlarm.SounderRelayTroubles)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkSystemPeripheralTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SystemPeripheralTroubles = chkSystemPeripheralTroubles.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemPeripheralTroubles != m_config.ACUAlarm.SystemPeripheralTroubles)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkCommTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.CommunicationTroubles = chkCommTroubles.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.CommunicationTroubles != m_config.ACUAlarm.CommunicationTroubles)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkProtectionLoop_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.ProtectionLoop = chkProtectionLoop.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.ProtectionLoop != m_config.ACUAlarm.ProtectionLoop)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSensor_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.Sensor = chkSensor.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Sensor != m_config.ACUAlarm.Sensor)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkOpenClose_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.OpenClose = chkOpenClose.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.OpenClose != m_config.ACUAlarm.OpenClose)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkRemoteAccess_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.RemoteAccess = chkRemoteAccess.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.RemoteAccess != m_config.ACUAlarm.RemoteAccess)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkAccessControl_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.AccessControl = chkAccessControl.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.AccessControl != m_config.ACUAlarm.AccessControl)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSystemDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SystemDisables = chkSystemDisables.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemDisables != m_config.ACUAlarm.SystemDisables)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSounderDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SounderRelayDisables = chkSounderDisables.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SounderRelayDisables != m_config.ACUAlarm.SounderRelayDisables)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSystemPeripheralDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SystemPeripheralDisables = chkSystemPeripheralDisables.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemPeripheralDisables != m_config.ACUAlarm.SystemPeripheralDisables)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkCommDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.CommunicationDisables = chkCommDisables.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.CommunicationDisables != m_config.ACUAlarm.CommunicationDisables)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkBypasses_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.Bypasses = chkBypasses.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Bypasses != m_config.ACUAlarm.Bypasses)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkTestMisc_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.TestMisc = chkTestMisc.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.TestMisc != m_config.ACUAlarm.TestMisc)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkEventLog_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.EventLog = chkEventLog.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.EventLog != m_config.ACUAlarm.EventLog)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkScheduling_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.Scheduling = chkScheduling.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Scheduling != m_config.ACUAlarm.Scheduling)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkPersonnelMonitoring_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.PersonnelMonitoring = chkPersonnelMonitoring.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.PersonnelMonitoring != m_config.ACUAlarm.PersonnelMonitoring)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSpecialCodes_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.SpecialCodes = chkSpecialCodes.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SpecialCodes != m_config.ACUAlarm.SpecialCodes)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkMiscellaneous_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.Miscellaneous = chkMiscellaneous.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Miscellaneous != m_config.ACUAlarm.Miscellaneous)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkExpand_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ACUAlarm.Expand = chkExpand.Checked;
            if (SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Expand != m_config.ACUAlarm.Expand)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }



    }
}
