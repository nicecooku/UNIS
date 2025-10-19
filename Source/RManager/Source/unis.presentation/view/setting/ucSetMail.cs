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
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.setting
{
    public partial class ucSetMail : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private MailConfig m_oldConfig;
        private MailConfig m_newConfig;

        public MailConfig Config
        {
            set
            {
                m_newConfig = value;

                m_oldConfig = new MailConfig();
                m_oldConfig.nAttachPicture = m_newConfig.nAttachPicture;
                m_oldConfig.nBlacklist = m_newConfig.nBlacklist;
                m_oldConfig.nCounterError = m_newConfig.nCounterError;
                m_oldConfig.nCoverOpen = m_newConfig.nCoverOpen;
                m_oldConfig.nDisconnect = m_newConfig.nDisconnect;
                m_oldConfig.nDoorPick = m_newConfig.nDoorPick;
                m_oldConfig.nDuress = m_newConfig.nDuress;
                m_oldConfig.nEmergency = m_newConfig.nEmergency;
                m_oldConfig.nExternal = m_newConfig.nExternal;
                m_oldConfig.nLockError = m_newConfig.nLockError;
                m_oldConfig.nMailFlag = m_newConfig.nMailFlag;
                m_oldConfig.nMailPort = m_newConfig.nMailPort;
                m_oldConfig.nMailSecurity = m_newConfig.nMailSecurity;
                m_oldConfig.nMatchingFail = m_newConfig.nMatchingFail;
                m_oldConfig.nNotClose = m_newConfig.nNotClose;
                m_oldConfig.nSecurity = m_newConfig.nSecurity;
                m_oldConfig.nTailGateError = m_newConfig.nTailGateError;
                m_oldConfig.nNoPermission = m_newConfig.nNoPermission;
                m_oldConfig.sMailBCC = m_newConfig.sMailBCC;
                m_oldConfig.sMailCC = m_newConfig.sMailCC;
                m_oldConfig.sMailFROM = m_newConfig.sMailFROM;
                m_oldConfig.sMailID = m_newConfig.sMailID;
                m_oldConfig.sMailPWD = m_newConfig.sMailPWD;
                m_oldConfig.sMailSender = m_newConfig.sMailSender;
                m_oldConfig.sMailServer = m_newConfig.sMailServer;
                m_oldConfig.sMailTO = m_newConfig.sMailTO;

                int ACUAlarm = m_newConfig.ACUAlarm.GetValue();
                m_oldConfig.ACUAlarm.SetBits(ACUAlarm);

                chkAttachPicture.Checked = m_newConfig.nAttachPicture == 0 ? false : true;
                chkBlacklist.Checked = m_newConfig.nBlacklist == 0 ? false : true;
                //m_newConfig.nCounterError;
                chkCoverOpen.Checked = m_newConfig.nCoverOpen == 0 ? false : true;
                chkDisconnect.Checked = m_newConfig.nDisconnect == 0 ? false : true;
                chkDoorPick.Checked = m_newConfig.nDoorPick == 0 ? false : true;
                chkDuress.Checked = m_newConfig.nDuress == 0 ? false : true;
                chkEmergency.Checked = m_newConfig.nEmergency == 0 ? false : true;
                chkExternal.Checked = m_newConfig.nExternal == 0 ? false : true;
                chkLockError.Checked = m_newConfig.nLockError == 0 ? false : true;
                chkUseMail.Checked = m_newConfig.nMailFlag == 0 ? false : true;
                txtPort.Text = m_newConfig.nMailPort.ToString();
                chkMatchingFail.Checked = m_newConfig.nMatchingFail == 0 ? false : true; ;
                chkNotClose.Checked = m_newConfig.nNotClose == 0 ? false : true;
                chkNoPermission.Checked = m_newConfig.nNoPermission == 0 ? false : true;
                //cbbSetSecurity.SelectedIndex= m_newConfig.nMailSecurity;
                cbbSetSecurity.SelectedIndex = m_newConfig.nSecurity;

                //m_newConfig.nTailGateError;
                txtBCC.Text = m_newConfig.sMailBCC;
                txtCC.Text = m_newConfig.sMailCC;
                txtFrom.Text = m_newConfig.sMailFROM;
                txtID.Text = m_newConfig.sMailID;
                txtPwd.Text = m_newConfig.sMailPWD;
                txtSender.Text = m_newConfig.sMailSender;
                txtServer.Text = m_newConfig.sMailServer;
                txtTo.Text = m_newConfig.sMailTO;

                chkMedical.Checked = m_newConfig.ACUAlarm.Medical;
                chkFireAlarms.Checked = m_newConfig.ACUAlarm.FireAlarms;
                chkPanicAlarms.Checked = m_newConfig.ACUAlarm.PanicAlarms;
                chkBurglarAlarms.Checked = m_newConfig.ACUAlarm.BurglarAlarms;
                chkGeneralAlarms.Checked = m_newConfig.ACUAlarm.GeneralAlarms;
                chkHourNonBurglary.Checked = m_newConfig.ACUAlarm.HourNonBurglary;
                chkSystemPeripheralTroubles.Checked = m_newConfig.ACUAlarm.SystemPeripheralTroubles;
                chkSounderTroubles.Checked = m_newConfig.ACUAlarm.SounderRelayTroubles;
                chkSystemTroubles.Checked = m_newConfig.ACUAlarm.SystemTroubles;
                chkFireSupervisory.Checked = m_newConfig.ACUAlarm.FireSupervisory;
                chkCommDisables.Checked = m_newConfig.ACUAlarm.CommunicationDisables;
                chkSystemPeripheralDisables.Checked = m_newConfig.ACUAlarm.SystemPeripheralDisables;
                chkSounderDisables.Checked = m_newConfig.ACUAlarm.SounderRelayDisables;
                chkSystemDisables.Checked = m_newConfig.ACUAlarm.SystemDisables;
                chkAccessControl.Checked = m_newConfig.ACUAlarm.AccessControl;
                chkRemoteAccess.Checked = m_newConfig.ACUAlarm.RemoteAccess;
                chkOpenClose.Checked = m_newConfig.ACUAlarm.OpenClose;
                chkSensor.Checked = m_newConfig.ACUAlarm.Sensor;
                chkProtectionLoop.Checked = m_newConfig.ACUAlarm.ProtectionLoop;
                chkCommTroubles.Checked = m_newConfig.ACUAlarm.CommunicationTroubles;
                chkMiscellaneous.Checked = m_newConfig.ACUAlarm.Miscellaneous;
                chkSpecialCodes.Checked = m_newConfig.ACUAlarm.SpecialCodes;
                chkPersonnelMonitoring.Checked = m_newConfig.ACUAlarm.PersonnelMonitoring;
                chkScheduling.Checked = m_newConfig.ACUAlarm.Scheduling;
                chkEventLog.Checked = m_newConfig.ACUAlarm.EventLog;
                chkTestMisc.Checked = m_newConfig.ACUAlarm.TestMisc;
                chkBypasses.Checked = m_newConfig.ACUAlarm.Bypasses;
                chkExpand.Checked = m_newConfig.ACUAlarm.Expand;

            }
            get { return m_newConfig; }
        }

        public ucSetMail()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {

            // Text 변경
            //SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_ALARM_OPTION_SETTING)); // Title
            chkUseMail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USE_MAIL_SERVICE);
            chkAttachPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ATTACH_PICTURE);

            lblServer.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_SERVER);
            lblPort.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_PORT);
            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_ID);
            lblPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_PWD);
            lblFrom.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_FROM);
            lblSender.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_SENDER);
            lblTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_TO);
            lblCC.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_CC);
            lblBCC.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_BCC);

            chkDisconnect.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL11);
            chkCoverOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL15);
            chkDoorPick.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25);
            chkNotClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26);
            chkLockError.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28);
            chkEmergency.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS4);
            chkExternal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS5);
            chkBlacklist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT);
            //GetDlgItem(IDC_CH_COUNTER_ERROR)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_ERROR));
            //GetDlgItem(IDC_CH_TAILGATE)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_TAILGATE_ERROR));
            chkMatchingFail.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MATCHING_FAIL);
            chkDuress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS);
            chkNoPermission.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION);

            lblAddrSample.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS_SAMPLE);



            grbMailConfig.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_CONFIG);
            expando_basic.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_SELECT);

            string str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_ACU), MultiLanguage.GetText(MultiLanUnique.TDC_MAIL_SELECT));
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

            //보안 설정
            lblSetSecurity.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SMTP_SECURITY);
            cbbSetSecurity.Items.Clear();
            cbbSetSecurity.Items.Add("No Security");
            cbbSetSecurity.Items.Add("TLS");
            cbbSetSecurity.Items.Add("SSL");
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            grbMailConfig.Font = font;
            expando_basic.Font = font;
            expando_acu.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void chkUseMail_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nMailFlag = chkUseMail.Checked ? 1 : 0;
            if (chkUseMail.Checked)
            {
                grbMailConfig.Enabled = true;
                expando_basic.Enabled = true;                
            }
            else
            {
                grbMailConfig.Enabled = false;
                expando_basic.Enabled = false;
            }
            UpdateConfigValue();
        }

        private void chkAttachPicture_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nAttachPicture = chkAttachPicture.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void cbbSetSecurity_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_newConfig.nSecurity = cbbSetSecurity.SelectedIndex;
            UpdateConfigValue();
        }

        private void txtServer_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailServer = txtServer.Text;
            UpdateConfigValue();
        }

        private void txtPort_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPort.Text))
            {
                m_newConfig.nMailPort = 0;
            }
            else
            {
                m_newConfig.nMailPort = Convert.ToInt32(txtPort.Text);
            }
            UpdateConfigValue();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailID = txtID.Text;
            UpdateConfigValue();
        }

        private void txtPwd_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailPWD = txtPwd.Text;
            UpdateConfigValue();
        }

        private void txtFrom_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailFROM = txtFrom.Text;
            UpdateConfigValue();
        }

        private void txtSender_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailSender = txtSender.Text;
            UpdateConfigValue();
        }

        private void txtTo_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailTO = txtTo.Text;
            UpdateConfigValue();
        }

        private void txtCC_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailCC = txtCC.Text;
            UpdateConfigValue();
        }

        private void txtBCC_TextChanged(object sender, EventArgs e)
        {
            m_newConfig.sMailBCC = txtBCC.Text;
            UpdateConfigValue();
        }

        private void chkDisconnect_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nDisconnect = chkDisconnect.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkCoverOpen_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nCoverOpen = chkCoverOpen.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkDoorPick_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nDoorPick = chkDoorPick.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkNotClose_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nNotClose = chkNotClose.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkLockError_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nLockError = chkLockError.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkEmergency_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nEmergency = chkEmergency.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkExternal_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nExternal = chkExternal.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkBlacklist_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nBlacklist = chkBlacklist.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkMatchingFail_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nMatchingFail = chkMatchingFail.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkDuress_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nDuress = chkDuress.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkNoPermission_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.nNoPermission = chkNoPermission.Checked ? 1 : 0;
            UpdateConfigValue();

        }

        private void UpdateConfigValue()
        {
            if (m_oldConfig.nAttachPicture != m_newConfig.nAttachPicture
                || m_oldConfig.nBlacklist != m_newConfig.nBlacklist
                || m_oldConfig.nCounterError != m_newConfig.nCounterError
                || m_oldConfig.nCoverOpen != m_newConfig.nCoverOpen
                || m_oldConfig.nDisconnect != m_newConfig.nDisconnect
                || m_oldConfig.nDoorPick != m_newConfig.nDoorPick
                || m_oldConfig.nDuress != m_newConfig.nDuress
                || m_oldConfig.nEmergency != m_newConfig.nEmergency
                || m_oldConfig.nExternal != m_newConfig.nExternal
                || m_oldConfig.nLockError != m_newConfig.nLockError
                || m_oldConfig.nMailFlag != m_newConfig.nMailFlag
                || m_oldConfig.nMailPort != m_newConfig.nMailPort
                || m_oldConfig.nMailSecurity != m_newConfig.nMailSecurity
                || m_oldConfig.nMatchingFail != m_newConfig.nMatchingFail
                || m_oldConfig.nNotClose != m_newConfig.nNotClose
                || m_oldConfig.nSecurity != m_newConfig.nSecurity
                || m_oldConfig.nTailGateError != m_newConfig.nTailGateError
                || m_oldConfig.nNoPermission != m_newConfig.nNoPermission
                || m_oldConfig.sMailBCC != m_newConfig.sMailBCC
                || m_oldConfig.sMailCC != m_newConfig.sMailCC
                || m_oldConfig.sMailFROM != m_newConfig.sMailFROM
                || m_oldConfig.sMailID != m_newConfig.sMailID
                || m_oldConfig.sMailPWD != m_newConfig.sMailPWD
                || m_oldConfig.sMailSender != m_newConfig.sMailSender
                || m_oldConfig.sMailServer != m_newConfig.sMailServer
                || m_oldConfig.sMailTO != m_newConfig.sMailTO)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void chkUseMail_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_USEMAIL);
        }

        private void chkAttachPicture_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ATTACHPICTURE);
        }

        private void cbbSetSecurity_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILSECURITY);
        }

        private void txtServer_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILSERVER);
        }

        private void txtPort_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILPORT);
        }

        private void txtID_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILID);
        }

        private void txtPwd_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILPWD);
        }

        private void txtFrom_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILFROM);
        }

        private void txtSender_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILSENDER);
        }

        private void txtTo_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILTO);
        }

        private void txtCC_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILCC);
        }

        private void txtBCC_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAILBCC);
        }

        /// <summary>
        /// MCP Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkMedical_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.Medical = chkMedical.Checked;

            if (m_oldConfig.ACUAlarm.Medical != m_newConfig.ACUAlarm.Medical)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨
        }

        private void chkFireAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.FireAlarms = chkFireAlarms.Checked;

            if (m_oldConfig.ACUAlarm.FireAlarms != m_newConfig.ACUAlarm.FireAlarms)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkPanicAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.PanicAlarms = chkPanicAlarms.Checked;
            if (m_oldConfig.ACUAlarm.PanicAlarms != m_newConfig.ACUAlarm.PanicAlarms)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkBurglarAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.BurglarAlarms = chkBurglarAlarms.Checked;
            if (m_oldConfig.ACUAlarm.BurglarAlarms != m_newConfig.ACUAlarm.BurglarAlarms)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkGeneralAlarms_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.GeneralAlarms = chkGeneralAlarms.Checked;
            if (m_oldConfig.ACUAlarm.GeneralAlarms != m_newConfig.ACUAlarm.GeneralAlarms)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkHourNonBurglary_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.HourNonBurglary = chkHourNonBurglary.Checked;
            if (m_oldConfig.ACUAlarm.HourNonBurglary != m_newConfig.ACUAlarm.HourNonBurglary)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkFireSupervisory_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.FireSupervisory = chkFireSupervisory.Checked;
            if (m_oldConfig.ACUAlarm.FireSupervisory != m_newConfig.ACUAlarm.FireSupervisory)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSystemTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SystemTroubles = chkSystemTroubles.Checked;
            if (m_oldConfig.ACUAlarm.SystemTroubles != m_newConfig.ACUAlarm.SystemTroubles)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSounderTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SounderRelayTroubles = chkSounderTroubles.Checked;
            if (m_oldConfig.ACUAlarm.SounderRelayTroubles != m_newConfig.ACUAlarm.SounderRelayTroubles)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkSystemPeripheralTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SystemPeripheralTroubles = chkSystemPeripheralTroubles.Checked;
            if (m_oldConfig.ACUAlarm.SystemPeripheralTroubles != m_newConfig.ACUAlarm.SystemPeripheralTroubles)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkCommTroubles_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.CommunicationTroubles = chkCommTroubles.Checked;
            if (m_oldConfig.ACUAlarm.CommunicationTroubles != m_newConfig.ACUAlarm.CommunicationTroubles)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkProtectionLoop_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.ProtectionLoop = chkProtectionLoop.Checked;
            if (m_oldConfig.ACUAlarm.ProtectionLoop != m_newConfig.ACUAlarm.ProtectionLoop)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSensor_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.Sensor = chkSensor.Checked;
            if (m_oldConfig.ACUAlarm.Sensor != m_newConfig.ACUAlarm.Sensor)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkOpenClose_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.OpenClose = chkOpenClose.Checked;
            if (m_oldConfig.ACUAlarm.OpenClose != m_newConfig.ACUAlarm.OpenClose)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkRemoteAccess_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.RemoteAccess = chkRemoteAccess.Checked;
            if (m_oldConfig.ACUAlarm.RemoteAccess != m_newConfig.ACUAlarm.RemoteAccess)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); }// 기존 설정값 변경됨

        }

        private void chkAccessControl_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.AccessControl = chkAccessControl.Checked;
            if (m_oldConfig.ACUAlarm.AccessControl != m_newConfig.ACUAlarm.AccessControl)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSystemDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SystemDisables = chkSystemDisables.Checked;
            if (m_oldConfig.ACUAlarm.SystemDisables != m_newConfig.ACUAlarm.SystemDisables)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSounderDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SounderRelayDisables = chkSounderDisables.Checked;
            if (m_oldConfig.ACUAlarm.SounderRelayDisables != m_newConfig.ACUAlarm.SounderRelayDisables)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSystemPeripheralDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SystemPeripheralDisables = chkSystemPeripheralDisables.Checked;
            if (m_oldConfig.ACUAlarm.SystemPeripheralDisables != m_newConfig.ACUAlarm.SystemPeripheralDisables)
            { if (onUpdate != null) onUpdate(true); }// 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkCommDisables_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.CommunicationDisables = chkCommDisables.Checked;
            if (m_oldConfig.ACUAlarm.CommunicationDisables != m_newConfig.ACUAlarm.CommunicationDisables)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkBypasses_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.Bypasses = chkBypasses.Checked;
            if (m_oldConfig.ACUAlarm.Bypasses != m_newConfig.ACUAlarm.Bypasses)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkTestMisc_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.TestMisc = chkTestMisc.Checked;
            if (m_oldConfig.ACUAlarm.TestMisc != m_newConfig.ACUAlarm.TestMisc)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkEventLog_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.EventLog = chkEventLog.Checked;
            if (m_oldConfig.ACUAlarm.EventLog != m_newConfig.ACUAlarm.EventLog)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkScheduling_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.Scheduling = chkScheduling.Checked;
            if (m_oldConfig.ACUAlarm.Scheduling != m_newConfig.ACUAlarm.Scheduling)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkPersonnelMonitoring_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.PersonnelMonitoring = chkPersonnelMonitoring.Checked;
            if (m_oldConfig.ACUAlarm.PersonnelMonitoring != m_newConfig.ACUAlarm.PersonnelMonitoring)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkSpecialCodes_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.SpecialCodes = chkSpecialCodes.Checked;
            if (m_oldConfig.ACUAlarm.SpecialCodes != m_newConfig.ACUAlarm.SpecialCodes)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkMiscellaneous_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.Miscellaneous = chkMiscellaneous.Checked;
            if (m_oldConfig.ACUAlarm.Miscellaneous != m_newConfig.ACUAlarm.Miscellaneous)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void chkExpand_CheckedChanged(object sender, EventArgs e)
        {
            m_newConfig.ACUAlarm.Expand = chkExpand.Checked;
            if (m_oldConfig.ACUAlarm.Expand != m_newConfig.ACUAlarm.Expand)
            { if (onUpdate != null) onUpdate(true); } // 기존 설정값 변경됨
            else
            { if (onUpdate != null) onUpdate(false); } // 기존 설정값 변경됨

        }

        private void ucSetMail_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

      


    }
}
