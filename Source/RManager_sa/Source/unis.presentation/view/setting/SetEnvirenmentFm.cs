using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using unis.common;
using unis.datamodel;
using unis.socket.client;
using unis.socket;
using System.Threading;
using System.Runtime.InteropServices;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common.converter;
using unis.common.file_IO;
using Microsoft.Win32;
//using Microsoft.Win32.TaskScheduler;

namespace unis.presentation.view.setting
{
    public partial class SetEnvirenmentFm : BasicStyle3Fm
    {
        private LogManager udb_log = new common.LogManager(LogType.Database);

        public delegate void ChangeEnvirenmentsHandler(bool cLan, bool cFont, bool cTidLen, bool cUidLen, bool cFP);
        public event ChangeEnvirenmentsHandler onChangeEnvirenments;

        //[DllImport("RManagerDlg.dll")]
        //public static extern uint RNativeAPI_EncrytoString(byte[] pDest, string pSour);
        //[DllImport("RManagerDlg.dll")]
        //public static extern uint RNativeAPI_DecrytoString(byte[] pDest, string pSour);



        #region Init Instance
        /// <summary>
        /// Form dialog table
        /// </summary>
        private Hashtable panelTable = new Hashtable();

        ucSetLocalGeneral m_localGeneral;
        ucSetConnection m_connection;
        ucSetPicturePopup m_picturePopup;
        ucSetAlarmPopup m_alarmOption;

        ucServerGeneral m_serverGerneral;
        ucSetFPOption m_fingerprint;
        ucSetTerminalControl m_terminalControl;
        ucSetNecessityField m_necessifyField;

        ucSetPasswordOption m_password;
        ucSetMail m_mail;
        ucSetTNAOption m_tnaOption;
        ucOtherOption m_otherOption;
        #endregion

        bool isNewSetting = false;

        RManager m_RConfig;
        ServerConfig m_svrConfig;
        PasswordConfig m_pwdConfig;
        MailConfig m_mailConfig;

        int m_origEncryptedUserinfo;

        public class UpdateSatus
        {
            public bool localGeneral { get; set; }
            public bool connection { get; set; }
            public bool alarmPopup { get; set; }
            public bool picturePopup { get; set; }

            public bool serverGeneral { get; set; }
            public bool fingerprint { get; set; }
            public bool necessifyField { get; set; }

            public bool mail { get; set; }
            public bool password { get; set; }

            public bool emergencyControl { get; set; }
            public bool tnaOption { get; set; }

            public bool otherOption { get; set; }
        }

        UpdateSatus m_updateStatus;

        public enum SelectControlEnum
        {
            // 로컬 환경 설정
            LocalGeneral,
            Connection,
            AlarmPopup,
            PicturePopup,

            // 서버 환경 설정
            ServerGeneral,
            FPOption,
            EmergencyControl,
            NecessityFeld,

            Password,
            Mail,
            TNAOption,

            OtherOption
        }

        public SetEnvirenmentFm()
        {
            WaitDialog.Show(false);
            WaitDialog.Message ( Global.strProcessing);

            InitializeComponent();

            WaitDialog.Message ( "Init control..");
            m_localGeneral = new ucSetLocalGeneral();
            m_localGeneral.onUpdate += new ucSetLocalGeneral.UpdateDelegate(m_localGeneral_onUpdate);
            m_connection = new ucSetConnection();
            m_connection.onUpdate += new ucSetConnection.UpdateDelegate(m_connection_onUpdate);
            m_alarmOption = new ucSetAlarmPopup();
            m_alarmOption.onUpdate += new ucSetAlarmPopup.UpdateDelegate(m_alarmOption_onUpdate);
            m_picturePopup = new ucSetPicturePopup();
            m_picturePopup.onUpdate += new ucSetPicturePopup.UpdateDelegate(m_picturePopup_onUpdate);

            m_serverGerneral = new ucServerGeneral();
            m_serverGerneral.onUpdate += new ucServerGeneral.UpdateDelegate(m_serverGerneral_onUpdate);
            m_fingerprint = new ucSetFPOption();
            m_fingerprint.onUpdate += new ucSetFPOption.UpdateDelegate(m_fingerprint_onUpdate);
            m_terminalControl = new ucSetTerminalControl();
            m_terminalControl.onUpdate += new ucSetTerminalControl.UpdateDelegate(m_terminalControl_onUpdate);
            m_necessifyField = new ucSetNecessityField();

            m_mail = new ucSetMail();
            m_mail.onUpdate += new ucSetMail.UpdateDelegate(m_mail_onUpdate);
            m_password = new ucSetPasswordOption();
            m_password.onUpdate += new ucSetPasswordOption.UpdateDelegate(m_password_onUpdate);
            m_tnaOption = new ucSetTNAOption();
            m_tnaOption.onUpdate += new ucSetTNAOption.UpdateDelegate(m_tnaOption_onUpdate);
            m_otherOption = new ucOtherOption();
            m_otherOption.onUpdate += new ucOtherOption.UpdateDelegate(m_otherOption_onUpdate);


            Control[] controlPanels = new Control[12];
            controlPanels[0] = m_localGeneral;
            controlPanels[1] = m_connection;
            controlPanels[2] = m_alarmOption;
            controlPanels[3] = m_picturePopup;

            controlPanels[4] = m_serverGerneral;
            controlPanels[5] = m_fingerprint;

            controlPanels[6] = m_mail;
            controlPanels[7] = m_password;
            controlPanels[8] = m_terminalControl;
            controlPanels[9] = m_tnaOption;

            controlPanels[10] = m_otherOption;
            controlPanels[11] = m_necessifyField;

            pnlControl.Controls.AddRange(controlPanels);
            for (int i = 0; i < controlPanels.Length; i++)
            {
                controlPanels[i].Dock = DockStyle.Fill;
                controlPanels[i].Visible = true;
            }

            panelTable.Add(SelectControlEnum.LocalGeneral, m_localGeneral);
            panelTable.Add(SelectControlEnum.Connection, m_connection);
            panelTable.Add(SelectControlEnum.AlarmPopup, m_alarmOption);
            panelTable.Add(SelectControlEnum.PicturePopup, m_picturePopup);

            panelTable.Add(SelectControlEnum.ServerGeneral, m_serverGerneral);
            panelTable.Add(SelectControlEnum.FPOption, m_fingerprint);
            panelTable.Add(SelectControlEnum.EmergencyControl, m_terminalControl);
            panelTable.Add(SelectControlEnum.NecessityFeld, m_necessifyField);

            panelTable.Add(SelectControlEnum.Mail, m_mail);
            panelTable.Add(SelectControlEnum.Password, m_password);
            panelTable.Add(SelectControlEnum.TNAOption, m_tnaOption);
            panelTable.Add(SelectControlEnum.OtherOption, m_otherOption);
        }

        private void SetEnvirenmentFm_Load(object sender, EventArgs e)
        {
            WaitDialog.Message( "Init tree menu..");
            InitTree();

            DBFunction dbFunction = new DBFunction();
            SystemConfig.ServerConfig = dbFunction.GetServerConfig();
            SystemConfig.PwdConfig = dbFunction.GetPasswordConfig();
            SystemConfig.ServerConfig.NecessityField = dbFunction.GetNecessityField();


            m_mailConfig = dbFunction.GetMailConfig();

            SystemConfig.ServerConfig.TNA = dbFunction.GetWorkConfig();

            WaitDialog.Message( "Init configuration..");
            InitCofig();

            m_origEncryptedUserinfo = SystemConfig.ServerConfig.Gerneral.encryptedUserinfo;

            //if (SystemConfig.LogonInfo.auth.setLocal)//SystemConfig.LogonInfo.uid==0)
            //    SelectPanel(SelectControlEnum.LocalGeneral);
            //else if (SystemConfig.LogonInfo.auth.setServer)//SystemConfig.LogonInfo.uid==0)                        
            //    SelectPanel(SelectControlEnum.ServerGeneral);
            //else if (SystemConfig.LogonInfo.auth.setPwd)//SystemConfig.LogonInfo.uid==0)                        
            //    SelectPanel(SelectControlEnum.Password);
            //else if (SystemConfig.LogonInfo.auth.setMail)//SystemConfig.LogonInfo.uid==0)                        
            //    SelectPanel(SelectControlEnum.Mail);
            //else if (SystemConfig.LogonInfo.auth.setWorkOption)//SystemConfig.LogonInfo.uid==0)                        
            //    SelectPanel(SelectControlEnum.TNAOption);
            //else if (SystemConfig.LogonInfo.auth.setEtc)
            //    SelectPanel(SelectControlEnum.OtherOption);
            //else
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY)); 
            //    this.Close();
            //}


            //if (SystemConfig.LogonInfo.auth.Set_local)//SystemConfig.LogonInfo.uid==0)
            //{
            //    SelectPanel(SelectControlEnum.LocalGeneral);
            //    m_localGeneral.grbGeneral.Enabled = true;
            //    m_localGeneral.grbLimit.Enabled = true;
            //    m_localGeneral.grbMonitor.Enabled = true;
            //}
            //else
            //{                
            //    m_localGeneral.grbGeneral.Enabled = false;
            //    m_localGeneral.grbLimit.Enabled = false;
            //    m_localGeneral.grbMonitor.Enabled = false;
            //}

            WaitDialog.Close();

            WinAPI.SetForegroundWindow(this.Handle);
        }



        void m_localGeneral_onUpdate(bool isNewValue)
        {
            m_updateStatus.localGeneral = isNewValue;

            UpdateControlEnable();
        }

        void m_connection_onUpdate(bool isNewValue)
        {
            m_updateStatus.connection = isNewValue;
            UpdateControlEnable();
        }

        void m_alarmOption_onUpdate(bool isNewValue)
        {
            m_updateStatus.alarmPopup = isNewValue;
            UpdateControlEnable();
        }


        void m_picturePopup_onUpdate(bool isNewValue)
        {
            m_updateStatus.picturePopup = isNewValue;
            UpdateControlEnable();
        }

        void m_serverGerneral_onUpdate(bool isNewValue, ServerGeneralConfig config)
        {
            m_updateStatus.serverGeneral = isNewValue;
            //m_svrConfig.FingerPrint.FindUserByFP = config.blacklist;

            UpdateControlEnable();
        }


        void m_fingerprint_onUpdate(bool isNewValue)
        {
            m_updateStatus.fingerprint = isNewValue;
            UpdateControlEnable();
        }

        void m_terminalControl_onUpdate(bool isNewValue)
        {
            m_updateStatus.emergencyControl = isNewValue;
            UpdateControlEnable();
        }

        void m_password_onUpdate(bool isNewValue)
        {
            m_updateStatus.password = isNewValue;
            UpdateControlEnable();
        }

        void m_mail_onUpdate(bool isNewValue)
        {
            m_updateStatus.mail = isNewValue;
            UpdateControlEnable();
        }

        void m_tnaOption_onUpdate(bool isNewValue)
        {
            m_updateStatus.tnaOption = isNewValue;
            UpdateControlEnable();
        }

        void m_otherOption_onUpdate(bool isNewValue)
        {
            m_updateStatus.otherOption = isNewValue;
            UpdateControlEnable();
        }



        private void UpdateControlEnable()
        {
            if (m_updateStatus.localGeneral || m_updateStatus.alarmPopup || m_updateStatus.picturePopup || m_updateStatus.connection
                || m_updateStatus.serverGeneral || m_updateStatus.fingerprint || m_updateStatus.emergencyControl || m_updateStatus.necessifyField
                || m_updateStatus.mail || m_updateStatus.password || m_updateStatus.tnaOption
                || m_updateStatus.otherOption)
            {
                btnApply.Enabled = true;
                //btnApply.ColorBase = Color.Gainsboro;
                //btnApply.ColorOn = Color.FromArgb(255, 214, 78);
            }
            else
            {
                btnApply.Enabled = false;
                //btnApply.ColorBase = Color.Transparent;// Color.Gainsboro;
                //btnApply.ColorOn = Color.Transparent;
            }
        }




        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENVIRONMENT_SETTINGS);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ENVIRENMENT);


            btnInit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET);
            btnOk.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_Cancel);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);

            m_localGeneral.InitControlText();
            m_connection.InitControlText();
            m_picturePopup.InitControlText();
            m_alarmOption.InitControlText();

            m_serverGerneral.InitControlText();
            m_fingerprint.InitControlText();
            m_terminalControl.InitControlText();
            m_necessifyField.InitControlText();

            m_password.InitControlText();
            m_mail.InitControlText();

            m_tnaOption.InitControlText();

            m_otherOption.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            trvSelectMenu.Font = base.Font;

            m_localGeneral.InitFont(base.Font);
            m_connection.InitFont(base.Font);
            m_picturePopup.InitFont(base.Font);
            m_alarmOption.InitFont(base.Font);

            m_serverGerneral.InitFont(base.Font);
            m_fingerprint.InitFont(base.Font);
            m_necessifyField.InitFont(base.Font);

            m_password.InitFont(base.Font);
            m_terminalControl.InitFont(base.Font);
            m_mail.InitFont(base.Font);
            m_tnaOption.InitFont(base.Font);

            m_otherOption.InitFont(base.Font);

            btnInit.Font = Font;
            btnOk.Font = Font;
            btnApply.Font = Font;
            btnCancel.Font = Font;

        }

        #region Treeview & Change control
        private void SelectPanel(SelectControlEnum panelName)
        {
            ICollection keys = panelTable.Keys;
            ArrayList panelNames = new ArrayList(keys);
            foreach (object obj in panelNames)
            {
                SelectControlEnum name = (SelectControlEnum)obj;
                Control panel = panelTable[name] as Control;
                if (!(name.Equals(panelName)))
                {
                    panel.Visible = false;
                }
                else
                {
                    panel.Visible = true;
                }
            }
        }

        private void InitTree()
        {
            trvSelectMenu.Nodes.Clear();

            //imageList1.Images.Add(global::unis.presentation.Properties.Resources.NoneDot);
            string strEmpty = "     ";
            trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_LOCAL_OPTION) + strEmpty);
            trvSelectMenu.Nodes[0].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_GENERAL) + strEmpty);
            trvSelectMenu.Nodes[0].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_CONNECT) + strEmpty);
            trvSelectMenu.Nodes[0].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_ALARM_POPUP) + strEmpty);
            trvSelectMenu.Nodes[0].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_PICTURE_POPUP) + strEmpty);
            trvSelectMenu.Nodes[0].ImageIndex = 1;
            trvSelectMenu.Nodes[0].Nodes[0].ImageIndex = 1;
            trvSelectMenu.Nodes[0].Nodes[1].ImageIndex = 1;
            trvSelectMenu.Nodes[0].Nodes[2].ImageIndex = 1;
            trvSelectMenu.Nodes[0].Nodes[3].ImageIndex = 1;

            trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_OPTION) + strEmpty);
            trvSelectMenu.Nodes[1].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_GENERAL) + strEmpty);
            trvSelectMenu.Nodes[1].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_FP_OPTION) + strEmpty);
            trvSelectMenu.Nodes[1].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_EMERGENCY_OPTION) + strEmpty);
            trvSelectMenu.Nodes[1].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_NECESSARY_CONTENTS) + strEmpty);
            trvSelectMenu.Nodes[1].Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION) + strEmpty);
            trvSelectMenu.Nodes[1].ImageIndex = 1;
            trvSelectMenu.Nodes[1].Nodes[0].ImageIndex = 1;
            trvSelectMenu.Nodes[1].Nodes[1].ImageIndex = 1;
            trvSelectMenu.Nodes[1].Nodes[2].ImageIndex = 1;
            trvSelectMenu.Nodes[1].Nodes[3].ImageIndex = 1;
            trvSelectMenu.Nodes[1].Nodes[4].ImageIndex = 1;

            trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_PWD_SECURITY) + strEmpty);
            trvSelectMenu.Nodes[2].ImageIndex = 1;

            //trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION) + strEmpty);
            //trvSelectMenu.Nodes[3].ImageIndex = 1;

            if (SystemConfig.bUnisWork)
            {
                trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_TNA_OPTION) + strEmpty);
                trvSelectMenu.Nodes[3].ImageIndex = 1;

                trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION) + strEmpty);
                trvSelectMenu.Nodes[4].ImageIndex = 1;
            }
            else
            {
                trvSelectMenu.Nodes.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION) + strEmpty);
                trvSelectMenu.Nodes[3].ImageIndex = 1;
            }

            trvSelectMenu.SelectedImageIndex = 0;

            trvSelectMenu.ExpandAll();
        }

        private void trvSelectMenu_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Font f1 = new Font(this.Font, FontStyle.Regular);
            Font f2 = new Font(this.Font, FontStyle.Bold);

            foreach (TreeNode item in trvSelectMenu.Nodes)
            {
                for (int isnode = 0; isnode < item.Nodes.Count; isnode++)
                    item.Nodes[isnode].NodeFont = f1;
                item.NodeFont = f1;
            }

            ((TreeView)sender).SelectedNode.NodeFont = f2;
            if (((TreeView)sender).SelectedNode.Level == 0)
            {
                switch (((TreeView)sender).SelectedNode.Index)
                {
                    case 0: //"로컬 환경 설정 ":
                        this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_LOCAL_OPTION);

                        if (SystemConfig.LogonInfo.auth.Set_local)//SystemConfig.LogonInfo.uid==0)
                        {
                            SelectPanel(SelectControlEnum.LocalGeneral);
                            m_localGeneral.grbGeneral.Enabled = true;
                            m_localGeneral.grbLimit.Enabled = true;
                            m_localGeneral.grbMonitor.Enabled = true;
                        }
                        else
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_LOCAL));

                        break;
                    case 1: //"서버 환경 설정 ":
                        this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_OPTION);
                        if (SystemConfig.LogonInfo.auth.Set_server)//SystemConfig.LogonInfo.uid==0)                                                
                            SelectPanel(SelectControlEnum.ServerGeneral);
                        else
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETSETVER));
                        break;
                    case 2: //"비밀번호 보안 설정 ":
                        this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECURITY);
                        if (SystemConfig.LogonInfo.auth.Set_pwd)//SystemConfig.LogonInfo.uid==0)                        
                            SelectPanel(SelectControlEnum.Password);
                        else
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETPWD));
                        break;
                    //case 3: //"메일 환경 설정 ":
                    //    this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION);
                    //    if (SystemConfig.LogonInfo.auth.Set_mail)//SystemConfig.LogonInfo.uid==0)                        
                    //        SelectPanel(SelectControlEnum.Mail);
                    //    else
                    //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETMAIL));
                    //    break;
                    case 3: //"근태 옵션 설정 ":
                        if (SystemConfig.bUnisWork)
                        {
                            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_TNA_OPTION);
                            if (SystemConfig.LogonInfo.auth.Set_work)//SystemConfig.LogonInfo.uid==0)                        
                                SelectPanel(SelectControlEnum.TNAOption);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETWORKOPTION));
                        }
                        else
                        {
                            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION);
                            if (SystemConfig.LogonInfo.auth.Set_etc)//SystemConfig.LogonInfo.uid==0)                        
                                SelectPanel(SelectControlEnum.OtherOption);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETWORKOPTION));
                        }
                        break;
                    case 4: //"기타 옵션 설정 ":
                        this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION);
                        if (SystemConfig.LogonInfo.auth.Set_etc)//SystemConfig.LogonInfo.uid==0)                        
                            SelectPanel(SelectControlEnum.OtherOption);
                        else
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETETCOPTION));
                        break;
                    default:
                        break;
                }
            }
            else if (((TreeView)sender).SelectedNode.Level == 1)
            {
                if (((TreeView)sender).SelectedNode.Parent.Index == 0)//"로컬 환경 설정 ")
                {
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCAL_OPTION_SETTING);

                    switch (((TreeView)sender).SelectedNode.Index)
                    {
                        case 0://"기본 설정 ":
                            if (SystemConfig.LogonInfo.auth.Set_local)//SystemInfo.AuthorityInfo.GetAuthority(SystemInfo.LoginInfo.AuthorityCode).GeneralSet == 1)
                                SelectPanel(SelectControlEnum.LocalGeneral);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_LOCAL));

                            break;
                        case 1://"서버 연결 설정 ":
                            if (SystemConfig.LogonInfo.auth.Set_local)//SystemConfig.LogonInfo.uid==0)
                            {
                                m_connection.InitData();
                                SelectPanel(SelectControlEnum.Connection);
                            }
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_LOCAL));
                            break;
                        case 2: // "알람 팝업 ":
                            if (SystemConfig.LogonInfo.auth.Set_local)
                                SelectPanel(SelectControlEnum.AlarmPopup);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_LOCAL));
                            break;
                        case 3: //"사진 팝업 ":
                            if (SystemConfig.LogonInfo.auth.Set_local)
                                SelectPanel(SelectControlEnum.PicturePopup);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_LOCAL));
                            break;

                        default:
                            break;
                    }
                }
                else if (((TreeView)sender).SelectedNode.Parent.Index == 1) // "서버 환경 설정 ")
                {
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SERVER_OPTION_SETTING);

                    switch (((TreeView)sender).SelectedNode.Index)
                    {
                        case 0: //"기본 설정 ":
                            if (SystemConfig.LogonInfo.auth.Set_server)
                                SelectPanel(SelectControlEnum.ServerGeneral);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETSETVER));
                            break;
                        case 1: //"지문 옵션 ":
                            if (SystemConfig.LogonInfo.auth.Set_server)
                                SelectPanel(SelectControlEnum.FPOption);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETSETVER));
                            break;

                        case 2: //"긴급 상황 설정 ":
                            if (SystemConfig.LogonInfo.auth.Set_server)//SystemConfig.LogonInfo.uid==0)                        
                                SelectPanel(SelectControlEnum.EmergencyControl);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETSETVER));
                            break;
                        case 3: //"필수 항목 설정 ":
                            if (SystemConfig.LogonInfo.auth.Set_server)//SystemConfig.LogonInfo.uid==0)                        
                                SelectPanel(SelectControlEnum.NecessityFeld);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETSETVER));
                            break;
                        case 4: // 메일 설정
                            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION);
                            if (SystemConfig.LogonInfo.auth.Set_mail)//SystemConfig.LogonInfo.uid==0)                        
                                SelectPanel(SelectControlEnum.Mail);
                            else
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_SETMAIL));
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        #endregion

        private void InitCofig()
        {
            m_updateStatus = new UpdateSatus();

            m_RConfig = new RManager();

            // Local General
            m_RConfig.General = new GeneralConfig();
            m_RConfig.General.Language = SystemConfig.RemoteConfig.General.Language;
            m_RConfig.General.FontName = SystemConfig.RemoteConfig.General.FontName;
            m_RConfig.General.FontSize = SystemConfig.RemoteConfig.General.FontSize;
            m_RConfig.General.FontColor = SystemConfig.RemoteConfig.General.FontColor;
            m_RConfig.General.FontBold = SystemConfig.RemoteConfig.General.FontBold;
            m_RConfig.General.MapDisplayName = SystemConfig.RemoteConfig.General.MapDisplayName;
            m_RConfig.General.DoorRemoteCtrol = SystemConfig.RemoteConfig.General.DoorRemoteCtrol;
            m_RConfig.General.MonitorLstMaxCnt = SystemConfig.RemoteConfig.General.MonitorLstMaxCnt;
            m_RConfig.General.SearchLstMaxCnt = SystemConfig.RemoteConfig.General.SearchLstMaxCnt;
            m_RConfig.General.TerminalMonitor = SystemConfig.RemoteConfig.General.TerminalMonitor;
            m_RConfig.General.ClientMonitor = SystemConfig.RemoteConfig.General.ClientMonitor;
            m_RConfig.General.SystemSyncMonitor = SystemConfig.RemoteConfig.General.SystemSyncMonitor;
            m_RConfig.General.InitMonitorLstViewCnt = SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt;
            m_RConfig.General.Encoding = SystemConfig.RemoteConfig.General.Encoding;
            m_RConfig.General.AuthFailListColor = SystemConfig.RemoteConfig.General.AuthFailListColor;
            m_RConfig.General.NoAuthUserListColor = SystemConfig.RemoteConfig.General.NoAuthUserListColor;
            m_RConfig.General.AutoUpdate = SystemConfig.RemoteConfig.General.AutoUpdate;
            m_RConfig.General.MenuCollapsed = SystemConfig.RemoteConfig.General.MenuCollapsed;
            m_localGeneral.Config = m_RConfig.General;
            // Auto Upgrade
            m_RConfig.AutoUpdate = new AutoUpdateConfig();
            m_RConfig.AutoUpdate.UpdateAddress = SystemConfig.RemoteConfig.AutoUpdate.UpdateAddress;
            m_RConfig.AutoUpdate.UpdateList = SystemConfig.RemoteConfig.AutoUpdate.UpdateList;
            m_RConfig.AutoUpdate.AfterExeFile = SystemConfig.RemoteConfig.AutoUpdate.AfterExeFile;
            m_localGeneral.AutoUpConfig = m_RConfig.AutoUpdate;


            // Connection
            m_RConfig.Connection = new ConnectionConfig();
            m_RConfig.Connection.UDBServerIP = SystemConfig.RemoteConfig.Connection.UDBServerIP;
            m_RConfig.Connection.UDBServerPort = SystemConfig.RemoteConfig.Connection.UDBServerPort;
            m_RConfig.Connection.UNIS_ServerIP = SystemConfig.RemoteConfig.Connection.UNIS_ServerIP;
            m_RConfig.Connection.UNIS_ServerPort = SystemConfig.RemoteConfig.Connection.UNIS_ServerPort;
            m_RConfig.Connection.ServiceManagerPort = SystemConfig.RemoteConfig.Connection.ServiceManagerPort;
            m_connection.Config = m_RConfig.Connection;

            // Picture Popup
            m_RConfig.PicturePopup = new PicturePopupConfig();
            m_RConfig.PicturePopup.MaxPopup = SystemConfig.RemoteConfig.PicturePopup.MaxPopup;
            m_RConfig.PicturePopup.PopupSize = SystemConfig.RemoteConfig.PicturePopup.PopupSize;
            m_RConfig.PicturePopup.CloseTime = SystemConfig.RemoteConfig.PicturePopup.CloseTime;
            m_RConfig.PicturePopup.TerminalList = SystemConfig.RemoteConfig.PicturePopup.TerminalList;
            m_RConfig.PicturePopup.RegPictureMain = SystemConfig.RemoteConfig.PicturePopup.RegPictureMain;
            m_RConfig.PicturePopup.TopMost = SystemConfig.RemoteConfig.PicturePopup.TopMost;
            m_RConfig.PicturePopup.AutoPostion = SystemConfig.RemoteConfig.PicturePopup.AutoPostion;
            m_RConfig.PicturePopup.PosX = SystemConfig.RemoteConfig.PicturePopup.PosX;
            m_RConfig.PicturePopup.PosY = SystemConfig.RemoteConfig.PicturePopup.PosY;
            m_RConfig.PicturePopup.OnlySuccess = SystemConfig.RemoteConfig.PicturePopup.OnlySuccess;
            m_picturePopup.Config = m_RConfig.PicturePopup;

            // Alarm Popup
            m_RConfig.AlarmPopup = new AlarmPopupConfig();
            m_RConfig.AlarmPopup.PopupMax = SystemConfig.RemoteConfig.AlarmPopup.PopupMax;
            m_RConfig.AlarmPopup.PopupSize = SystemConfig.RemoteConfig.AlarmPopup.PopupSize;
            m_RConfig.AlarmPopup.PopupTime = SystemConfig.RemoteConfig.AlarmPopup.PopupTime;
            m_RConfig.AlarmPopup.SoundType = SystemConfig.RemoteConfig.AlarmPopup.SoundType;
            m_RConfig.AlarmPopup.SoundFile = SystemConfig.RemoteConfig.AlarmPopup.SoundFile;
            m_RConfig.AlarmPopup.MatchingFail = SystemConfig.RemoteConfig.AlarmPopup.MatchingFail;
            m_RConfig.AlarmPopup.Disconnect = SystemConfig.RemoteConfig.AlarmPopup.Disconnect;
            m_RConfig.AlarmPopup.CoverOpen = SystemConfig.RemoteConfig.AlarmPopup.CoverOpen;
            m_RConfig.AlarmPopup.DoorPick = SystemConfig.RemoteConfig.AlarmPopup.DoorPick;
            m_RConfig.AlarmPopup.NotClose = SystemConfig.RemoteConfig.AlarmPopup.NotClose;
            m_RConfig.AlarmPopup.LockError = SystemConfig.RemoteConfig.AlarmPopup.LockError;
            m_RConfig.AlarmPopup.Blacklist = SystemConfig.RemoteConfig.AlarmPopup.Blacklist;
            m_RConfig.AlarmPopup.DuressFinger = SystemConfig.RemoteConfig.AlarmPopup.DuressFinger;

            int acuValue = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.GetValue();
            m_RConfig.AlarmPopup.ACUAlarm.SetBits(acuValue);

            //m_RConfig.AlarmPopup.ACUAlarm = (ACUAlarmInfo)SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Clone();

            m_alarmOption.Config = m_RConfig.AlarmPopup;

            m_svrConfig = new ServerConfig();
            m_svrConfig.Gerneral = new ServerGeneralConfig();
            m_svrConfig.Gerneral.uniquetype = SystemConfig.ServerConfig.Gerneral.uniquetype;
            m_svrConfig.Gerneral.autoup = SystemConfig.ServerConfig.Gerneral.autoup;
            m_svrConfig.Gerneral.autoSynUserOnlyConnTerminal = SystemConfig.ServerConfig.Gerneral.autoSynUserOnlyConnTerminal;
            m_svrConfig.Gerneral.downtime = SystemConfig.ServerConfig.Gerneral.downtime;
            m_svrConfig.Gerneral.savemode = SystemConfig.ServerConfig.Gerneral.savemode;
            m_svrConfig.Gerneral.doorevent = SystemConfig.ServerConfig.Gerneral.doorevent;
            m_svrConfig.Gerneral.IsUserOverwrite = SystemConfig.ServerConfig.Gerneral.IsUserOverwrite;
            m_svrConfig.Gerneral.transPicture = SystemConfig.ServerConfig.Gerneral.transPicture;
            m_svrConfig.Gerneral.autodown = SystemConfig.ServerConfig.Gerneral.autodown;
            m_svrConfig.Gerneral.blacklist = SystemConfig.ServerConfig.Gerneral.blacklist;
            m_svrConfig.Gerneral.authdata = SystemConfig.ServerConfig.Gerneral.authdata;
            m_svrConfig.Gerneral.encryptedPacket = SystemConfig.ServerConfig.Gerneral.encryptedPacket;
            m_svrConfig.Gerneral.encryptedUserinfo = SystemConfig.ServerConfig.Gerneral.encryptedUserinfo;
            m_svrConfig.Gerneral.adminRestrict = SystemConfig.ServerConfig.Gerneral.adminRestrict;
            m_svrConfig.Gerneral.defNotAccess = SystemConfig.ServerConfig.Gerneral.defNotAccess;
            m_svrConfig.Gerneral.blockingTime = SystemConfig.ServerConfig.Gerneral.blockingTime;
            m_svrConfig.Gerneral.picturepath = SystemConfig.ServerConfig.Gerneral.picturepath;
            m_svrConfig.Gerneral.picturepath2 = SystemConfig.ServerConfig.Gerneral.picturepath2;
            m_svrConfig.Gerneral.tSockPort = SystemConfig.ServerConfig.Gerneral.tSockPort;
            m_svrConfig.Gerneral.polltime = SystemConfig.ServerConfig.Gerneral.polltime;
            m_svrConfig.Gerneral.LoginAsUniqueID = SystemConfig.ServerConfig.Gerneral.LoginAsUniqueID;
            //(string.IsNullOrEmpty(txtTidLength.Text) ? 4 : Convert.ToInt32(txtTidLength.Text)) != SystemConfig.ServerConfig.tidCipher
            //(string.IsNullOrEmpty(txtUidLength.Text) ? 8 : Convert.ToInt32(txtUidLength.Text)) != SystemConfig.ServerConfig.uidCipher
            //(string.IsNullOrEmpty(txtUniqueLength.Text) ? 20 : Convert.ToInt32(txtUniqueLength.Text)) != SystemConfig.ServerConfig.uniqueCipher

            m_svrConfig.Gerneral.useVid = SystemConfig.ServerConfig.Gerneral.useVid;
            m_svrConfig.Gerneral.minVid = SystemConfig.ServerConfig.Gerneral.minVid;
            m_svrConfig.Gerneral.maxVid = SystemConfig.ServerConfig.Gerneral.maxVid;
            m_svrConfig.Gerneral.accesslogdays = SystemConfig.ServerConfig.Gerneral.accesslogdays;
            m_svrConfig.Gerneral.eventlogdays = SystemConfig.ServerConfig.Gerneral.eventlogdays;
            m_svrConfig.Gerneral.cmddowndays = SystemConfig.ServerConfig.Gerneral.cmddowndays;
            m_svrConfig.Gerneral.MainLogoData = SystemConfig.ServerConfig.Gerneral.MainLogoData;
            m_svrConfig.Gerneral.Language = SystemConfig.ServerConfig.Gerneral.Language;

            //m_svrConfig.Gerneral.FaceServerAuth = SystemConfig.ServerConfig.Gerneral.FaceServerAuth;
            //m_svrConfig.Gerneral.FaceSerial = SystemConfig.ServerConfig.Gerneral.FaceSerial;

            //#Elevator
            m_svrConfig.Gerneral.BasementFloorCount = SystemConfig.ServerConfig.Gerneral.BasementFloorCount;
            m_svrConfig.Gerneral.GroundFloorCount = SystemConfig.ServerConfig.Gerneral.GroundFloorCount;
            //`#elevator


            m_serverGerneral.Config = m_svrConfig.Gerneral;

            // Fingerprint
            m_svrConfig.FingerPrint = new FingerPrintConfig();
            m_svrConfig.FingerPrint.regSameFp = SystemConfig.ServerConfig.FingerPrint.regSameFp;
            m_svrConfig.FingerPrint.levelSameFp = SystemConfig.ServerConfig.FingerPrint.levelSameFp;
            m_svrConfig.FingerPrint.fillFingerEmploye = SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye;
            m_svrConfig.FingerPrint.TemplateFormat = SystemConfig.ServerConfig.FingerPrint.TemplateFormat;
            m_svrConfig.FingerPrint.regFpNum = SystemConfig.ServerConfig.FingerPrint.regFpNum;
            m_svrConfig.FingerPrint.downFpNum = SystemConfig.ServerConfig.FingerPrint.downFpNum;
            m_svrConfig.FingerPrint.fingerOrder = SystemConfig.ServerConfig.FingerPrint.fingerOrder;
            m_svrConfig.FingerPrint.IsAuthorizedFingerSave = SystemConfig.ServerConfig.FingerPrint.IsAuthorizedFingerSave;
            m_svrConfig.FingerPrint.IsUnAuthorizedFingerSave = SystemConfig.ServerConfig.FingerPrint.IsUnAuthorizedFingerSave;
            m_svrConfig.FingerPrint.FingerPath = SystemConfig.ServerConfig.FingerPrint.FingerPath;
            m_svrConfig.FingerPrint.FindUserByFP = SystemConfig.ServerConfig.FingerPrint.FindUserByFP;
            m_svrConfig.FingerPrint.InitFastSearch = SystemConfig.ServerConfig.FingerPrint.InitFastSearch;
            m_svrConfig.FingerPrint.LiveDetectLevel = SystemConfig.ServerConfig.FingerPrint.LiveDetectLevel;
            m_fingerprint.Config = m_svrConfig.FingerPrint;


            // Emergency 
            m_svrConfig.Emergency = new EmergencyConfig();
            m_svrConfig.Emergency.fireRange = SystemConfig.ServerConfig.Emergency.fireRange;
            m_svrConfig.Emergency.fireOpen = SystemConfig.ServerConfig.Emergency.fireOpen;
            m_svrConfig.Emergency.fireAlarm = SystemConfig.ServerConfig.Emergency.fireAlarm;
            m_svrConfig.Emergency.fireFinish = SystemConfig.ServerConfig.Emergency.fireFinish;
            m_svrConfig.Emergency.panicRange = SystemConfig.ServerConfig.Emergency.panicRange;
            m_svrConfig.Emergency.panicOpen = SystemConfig.ServerConfig.Emergency.panicOpen;
            m_svrConfig.Emergency.panicAlarm = SystemConfig.ServerConfig.Emergency.panicAlarm;
            m_svrConfig.Emergency.panicFinish = SystemConfig.ServerConfig.Emergency.panicFinish;
            m_svrConfig.Emergency.crisisRange = SystemConfig.ServerConfig.Emergency.crisisRange;
            m_svrConfig.Emergency.crisisOpen = SystemConfig.ServerConfig.Emergency.crisisOpen;
            m_svrConfig.Emergency.crisisAlarm = SystemConfig.ServerConfig.Emergency.crisisAlarm;
            m_svrConfig.Emergency.crisisFinish = SystemConfig.ServerConfig.Emergency.crisisFinish;
            m_terminalControl.Config = m_svrConfig.Emergency;

            // Password
            m_pwdConfig = new PasswordConfig();
            m_pwdConfig.nDayLimit = SystemConfig.PwdConfig.nDayLimit;
            m_pwdConfig.nWrongLimit = SystemConfig.PwdConfig.nWrongLimit;
            m_pwdConfig.szFirstChgPW = SystemConfig.PwdConfig.szFirstChgPW;
            m_pwdConfig.szUpperLowerSame = SystemConfig.PwdConfig.szUpperLowerSame;
            m_pwdConfig.nInitValue = SystemConfig.PwdConfig.nInitValue;
            m_pwdConfig.szInitPwd = SystemConfig.PwdConfig.szInitPwd;
            m_pwdConfig.szNotAllowOldPW = SystemConfig.PwdConfig.szNotAllowOldPW;
            m_pwdConfig.szNotAllowDupChar = SystemConfig.PwdConfig.szNotAllowDupChar;
            m_pwdConfig.szNotAllowSameID = SystemConfig.PwdConfig.szNotAllowSameID;
            m_pwdConfig.nLengthMin = SystemConfig.PwdConfig.nLengthMin;
            m_pwdConfig.nLengthMax = SystemConfig.PwdConfig.nLengthMax;
            m_pwdConfig.szCreateOpt = SystemConfig.PwdConfig.szCreateOpt;
            m_pwdConfig.szOptUpper = SystemConfig.PwdConfig.szOptUpper;
            m_pwdConfig.szOptLower = SystemConfig.PwdConfig.szOptLower;
            m_pwdConfig.szOptNumber = SystemConfig.PwdConfig.szOptNumber;
            m_pwdConfig.szOptSymbol = SystemConfig.PwdConfig.szOptSymbol;
            m_password.Config = m_pwdConfig;

            // Email
            m_mail.Config = m_mailConfig;

            // 근태
            m_svrConfig.TNA = new TimeAttendance();
            m_svrConfig.TNA.autoExecTime = SystemConfig.ServerConfig.TNA.autoExecTime;
            m_svrConfig.TNA.minuteDigit = SystemConfig.ServerConfig.TNA.minuteDigit;
            m_svrConfig.TNA.moneyDigit = SystemConfig.ServerConfig.TNA.moneyDigit;
            m_svrConfig.TNA.sumPeriodType = SystemConfig.ServerConfig.TNA.sumPeriodType;
            m_svrConfig.TNA.sumStartDay = SystemConfig.ServerConfig.TNA.sumStartDay;
            m_svrConfig.TNA.timeShape = SystemConfig.ServerConfig.TNA.timeShape;

            if (SystemConfig.LogonInfo.auth.mgrScope == 2)
            {
                m_svrConfig.TNA.wLastResultDate = SystemConfig.ServerConfig.TNA.wLastResultDate;
                m_svrConfig.TNA.wLastSumDate = SystemConfig.ServerConfig.TNA.wLastSumDate;
                m_svrConfig.TNA.wLastSumWeek = SystemConfig.ServerConfig.TNA.wLastSumWeek;
            }
            else
            {
                m_svrConfig.TNA.wLastResultDate = SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate;
                m_svrConfig.TNA.wLastSumDate = SystemConfig.RemoteConfig.WorkLastProc.LastProcSummDate;
                m_svrConfig.TNA.wLastSumWeek = SystemConfig.RemoteConfig.WorkLastProc.LastProcSummWeek;
            }
            m_svrConfig.TNA.nStartWeekDay = SystemConfig.ServerConfig.TNA.nStartWeekDay;
            m_svrConfig.TNA.nAlarmWeekTotal = SystemConfig.ServerConfig.TNA.nAlarmWeekTotal;
            m_svrConfig.TNA.nAlarmWeekExtra = SystemConfig.ServerConfig.TNA.nAlarmWeekExtra;

            m_svrConfig.TNA.nSaeAllUsed = SystemConfig.ServerConfig.TNA.nSaeAllUsed;
            m_svrConfig.TNA.nNeisUsed = SystemConfig.ServerConfig.TNA.nNeisUsed;
            m_svrConfig.TNA.NeisSavePath = SystemConfig.ServerConfig.TNA.NeisSavePath;
            // 시도행정 추가 - 191209 otk
            m_svrConfig.TNA.nSidoUsed = SystemConfig.ServerConfig.TNA.nSidoUsed;
            m_svrConfig.TNA.SidoSavePath = SystemConfig.ServerConfig.TNA.SidoSavePath;
            m_tnaOption.Config = m_svrConfig.TNA;

            // 기타
            m_RConfig.Other = new OtherConfig();
            m_RConfig.Other.Paxton = new PaxtonConfig();
            m_RConfig.Other.Paxton.Used = SystemConfig.RemoteConfig.Other.Paxton.Used;
            m_RConfig.Other.Paxton.IpAddress = SystemConfig.RemoteConfig.Other.Paxton.IpAddress;
            m_RConfig.Other.Paxton.Port = SystemConfig.RemoteConfig.Other.Paxton.Port;
            m_RConfig.Other.Paxton.UserID = SystemConfig.RemoteConfig.Other.Paxton.UserID;
            m_RConfig.Other.Paxton.UserPw = SystemConfig.RemoteConfig.Other.Paxton.UserPw;
            m_RConfig.Other.Avigilon = new AvigilonConfig();
            m_RConfig.Other.Avigilon.Used = SystemConfig.RemoteConfig.Other.Avigilon.Used;
            m_RConfig.Other.Avigilon.Address = SystemConfig.RemoteConfig.Other.Avigilon.Address;
            m_RConfig.Other.Avigilon.Port = SystemConfig.RemoteConfig.Other.Avigilon.Port;
            m_RConfig.Other.Avigilon.UserID = SystemConfig.RemoteConfig.Other.Avigilon.UserID;
            m_RConfig.Other.Avigilon.UserPw = SystemConfig.RemoteConfig.Other.Avigilon.UserPw;
            m_otherOption.Config = m_RConfig.Other;

        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INITSETTINGS), MultiLanguage.GetText(MultiLanUnique.TDS_OK), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                m_RConfig.General = new GeneralConfig();
                m_RConfig.General.Language = 0;
                m_RConfig.General.MapDisplayName = false;
                m_RConfig.General.AutoUpdate = 0;
                m_RConfig.General.DoorRemoteCtrol = 0;
                m_RConfig.General.TerminalMonitor = true;
                m_RConfig.General.ClientMonitor = true;
                m_RConfig.General.SystemSyncMonitor = true;
                m_RConfig.General.MonitorLstMaxCnt = 5000;
                m_RConfig.General.SearchLstMaxCnt = 10000;
                m_RConfig.General.InitMonitorLstViewCnt = 0;
                m_RConfig.General.Encoding = Encoding.Default.EncodingName;
                m_RConfig.General.AuthFailListColor = "255,255,0";
                m_RConfig.General.NoAuthUserListColor = "255,255,0";
                m_RConfig.General.AutoUpdate = 0;
                m_RConfig.General.MenuCollapsed = true;
                m_localGeneral.Config = m_RConfig.General;
                // Auto Update
                m_RConfig.AutoUpdate = new AutoUpdateConfig();
                m_RConfig.AutoUpdate.UpdateAddress = "http://127.0.0.1/";
                m_RConfig.AutoUpdate.UpdateList = "UnisUpdateList.txt";
                m_RConfig.AutoUpdate.AfterExeFile = "UNIS_RManager.exe";
                m_localGeneral.AutoUpConfig = m_RConfig.AutoUpdate;

                m_RConfig.Connection = new ConnectionConfig();
                m_RConfig.Connection.UDBServerIP = "127.0.0.1";
                m_RConfig.Connection.UDBServerPort = 9872;
                m_RConfig.Connection.UNIS_ServerIP = "127.0.0.1";
                m_RConfig.Connection.UNIS_ServerPort = 9871;
                m_RConfig.Connection.ServiceManagerPort = 9874;
                m_connection.Config = m_RConfig.Connection;

                // Picture Popup
                m_RConfig.PicturePopup = new PicturePopupConfig();
                m_RConfig.PicturePopup.MaxPopup = 5;
                m_RConfig.PicturePopup.PopupSize = 1;
                m_RConfig.PicturePopup.CloseTime = 100;
                m_RConfig.PicturePopup.TerminalList = "";
                m_RConfig.PicturePopup.OnlySuccess = false;
                m_picturePopup.Config = m_RConfig.PicturePopup;

                // Alarm Popup
                m_RConfig.AlarmPopup = new AlarmPopupConfig();
                m_RConfig.AlarmPopup.PopupMax = 5;
                m_RConfig.AlarmPopup.PopupSize = 1;
                m_RConfig.AlarmPopup.PopupTime = 100;
                m_RConfig.AlarmPopup.SoundType = 0;
                m_RConfig.AlarmPopup.SoundFile = "";
                m_RConfig.AlarmPopup.MatchingFail = false;
                m_RConfig.AlarmPopup.Disconnect = false;
                m_RConfig.AlarmPopup.CoverOpen = false;
                m_RConfig.AlarmPopup.DoorPick = false;
                m_RConfig.AlarmPopup.NotClose = false;
                m_RConfig.AlarmPopup.LockError = false;
                m_RConfig.AlarmPopup.Blacklist = false;
                m_RConfig.AlarmPopup.DuressFinger = false;
                m_alarmOption.Config = m_RConfig.AlarmPopup;


                // Server General
                m_svrConfig.Gerneral = new ServerGeneralConfig();
                m_svrConfig.Gerneral.uniquetype = 1;
                m_svrConfig.Gerneral.autoup = 1;
                m_svrConfig.Gerneral.tSockPort = 9870;
                m_svrConfig.Gerneral.polltime = 10;
                m_serverGerneral.Config = m_svrConfig.Gerneral;

                // Fingerprint
                m_svrConfig.FingerPrint = new FingerPrintConfig();
                m_svrConfig.FingerPrint.regSameFp = 0;
                m_svrConfig.FingerPrint.fillFingerEmploye = 0;
                m_svrConfig.FingerPrint.TemplateFormat = 0;
                m_svrConfig.FingerPrint.regFpNum = 5;
                m_svrConfig.FingerPrint.downFpNum = 5;
                m_svrConfig.FingerPrint.IsUnAuthorizedFingerSave = 0;
                m_svrConfig.FingerPrint.IsAuthorizedFingerSave = 0;
                m_svrConfig.FingerPrint.fingerOrder = Global.DEF_FINGER_ORDER;
                m_svrConfig.FingerPrint.FingerPath = "";
                m_svrConfig.FingerPrint.FindUserByFP = 0;
                m_svrConfig.FingerPrint.LiveDetectLevel = 0;
                m_fingerprint.Config = m_svrConfig.FingerPrint;

                // Emergency
                m_svrConfig.Emergency = new EmergencyConfig();
                m_terminalControl.Config = m_svrConfig.Emergency;

                // Password
                m_pwdConfig = new PasswordConfig();
                m_password.Config = m_pwdConfig;

                m_mailConfig = new MailConfig();
                m_mail.Config = m_mailConfig;

                // TNA
                m_svrConfig.TNA = new TimeAttendance();
                m_svrConfig.TNA.wLastResultDate = "20150101";
                m_svrConfig.TNA.wLastSumDate = "20150101";
                m_tnaOption.Config = m_svrConfig.TNA;

                // 기타               
                m_RConfig.Other = new OtherConfig();
                m_RConfig.Other.Paxton = new PaxtonConfig();
                m_RConfig.Other.Paxton.Used = false;
                m_RConfig.Other.Paxton.IpAddress = "127.0.0.1";
                m_RConfig.Other.Paxton.Port = 8025;
                m_RConfig.Other.Paxton.UserID = "System engineer";
                m_RConfig.Other.Paxton.UserPw = "net2";
                m_RConfig.Other.Avigilon = new AvigilonConfig();
                m_RConfig.Other.Avigilon.Used = false;
                m_RConfig.Other.Avigilon.Address = "127.0.0.1";
                m_RConfig.Other.Avigilon.Port = 9875;
                m_RConfig.Other.Avigilon.UserID = "admin";
                m_RConfig.Other.Avigilon.UserPw = "";
                m_otherOption.Config = m_RConfig.Other;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (m_updateStatus.localGeneral || m_updateStatus.alarmPopup || m_updateStatus.picturePopup || m_updateStatus.connection
               || m_updateStatus.serverGeneral || m_updateStatus.fingerprint
               || m_updateStatus.emergencyControl || m_updateStatus.mail || m_updateStatus.password || m_updateStatus.tnaOption
               || m_updateStatus.otherOption)
            {
                btnApply.PerformClick();
                this.Close();
            }

            if (isNewSetting)
                this.DialogResult = DialogResult.OK;
            else
                this.DialogResult = DialogResult.Cancel;

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            bool isChangeLan = false, isChangeFont = false, isChangeUidLen = false, isChangeTidLen = false, isChangeFP = false;

            DBFunction dbFunc = new DBFunction();
            SocketFunction sockFunc = new SocketFunction();

            #region 로컬 환경 설정
            // 일반
            if (m_updateStatus.localGeneral)
            {
                if (SystemConfig.RemoteConfig.General.Language != m_localGeneral.Config.Language)
                    isChangeLan = true;
                if (SystemConfig.RemoteConfig.General.FontName != m_localGeneral.Config.FontName
                    || SystemConfig.RemoteConfig.General.FontSize != m_localGeneral.Config.FontSize
                    || SystemConfig.RemoteConfig.General.FontBold != m_localGeneral.Config.FontBold
                    || SystemConfig.RemoteConfig.General.FontColor != m_localGeneral.Config.FontColor)
                    isChangeFont = true;

                SystemConfig.RemoteConfig.General = m_localGeneral.Config;
                SystemConfig.RemoteConfig.AutoUpdate = m_localGeneral.AutoUpConfig;

                if (isChangeLan || isChangeFont)
                {
                    InitTree();
                }

                InitControlText();
                InitFont();

                SystemConfig.RemoteConfig.AutoUpdate = m_localGeneral.AutoUpConfig;
                //FileManager fileMgr = new FileManager();
                //fileMgr.WriteLIne(string.Format(@"{0}\config\SmartAutoUpdater.ini", Global.StartupPath), string.Format("http://{0}/", SystemConfig.RemoteConfig.Connection.UNIS_ServerIP), System.IO.FileMode.Create);
                //fileMgr.WriteLIne(string.Format(@"{0}\config\SmartAutoUpdater.ini", Global.StartupPath), SystemConfig.RemoteConfig.AutoUpdate.UpdateList, System.IO.FileMode.Append);
                //fileMgr.WriteLIne(string.Format(@"{0}\config\SmartAutoUpdater.ini", Global.StartupPath), SystemConfig.RemoteConfig.AutoUpdate.AfterExeFile, System.IO.FileMode.Append);

                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_LOCAL_GENERAL, LOG.PROC_MODIFY, "");

            }
            // 서버 연결          
            if (m_updateStatus.connection)
            {
                if (SystemConfig.RemoteConfig.Connection.UDBServerIP != m_connection.Config.UDBServerIP || SystemConfig.RemoteConfig.Connection.UDBServerPort != m_connection.Config.UDBServerPort)
                {
                    SystemConfig.RemoteConfig.Connection.UDBServerIP = m_connection.Config.UDBServerIP;
                    SystemConfig.RemoteConfig.Connection.UDBServerPort = m_connection.Config.UDBServerPort;
                    SocketManager.UDBClient.Close();
                    SystemConfig.isUDBSvrConnected = false;
                }
                if (SystemConfig.RemoteConfig.Connection.UNIS_ServerIP != m_connection.Config.UNIS_ServerIP || SystemConfig.RemoteConfig.Connection.UNIS_ServerPort != m_connection.Config.UNIS_ServerPort)
                {
                    SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = m_connection.Config.UNIS_ServerIP;
                    SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = m_connection.Config.UNIS_ServerPort;
                    SystemConfig.isSvrConnected = false;
                    SocketManager.Client.Close();
                }

                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_LOCAL_CONNECT, LOG.PROC_MODIFY, "");
            }

            // 경고창 설정
            if (m_updateStatus.alarmPopup)
            {
                SystemConfig.RemoteConfig.AlarmPopup = m_alarmOption.Config;
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_LOCAL_ALARM, LOG.PROC_MODIFY, "");
            }

            // 사진 팝업
            if (m_updateStatus.picturePopup)
            {
                SystemConfig.RemoteConfig.PicturePopup = m_picturePopup.Config;
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_LOCAL_PICTURE, LOG.PROC_MODIFY, "");
            }

            #endregion

            #region 서버 환경 설정
            // 일반
            if (m_updateStatus.serverGeneral)
            {
                // 암호화 변경 확인
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo != m_serverGerneral.Config.encryptedUserinfo)
                {
                    ChangeCryptoInfo(m_serverGerneral.Config.encryptedUserinfo);
                }
                // 사용자 아이디 길이 변경 확인
                if (SystemConfig.ServerConfig.uidCipher != (string.IsNullOrEmpty(m_serverGerneral.txtUidLength.Text) ? 8 : Convert.ToInt32(m_serverGerneral.txtUidLength.Text)))
                    isChangeUidLen = true;
                // 단말기 아이디 길이 변경 확인
                if (SystemConfig.ServerConfig.tidCipher != (string.IsNullOrEmpty(m_serverGerneral.txtTidLength.Text) ? 8 : Convert.ToInt32(m_serverGerneral.txtTidLength.Text)))
                    isChangeTidLen = true;

                SystemConfig.ServerConfig.Gerneral = m_serverGerneral.Config;
                if (m_serverGerneral.Config.blacklist == 1) // 유사지문 체크 변경
                {
                    if (m_fingerprint.Config.regSameFp == 1)
                    {
                        m_fingerprint.Config.regSameFp = 0;
                        m_updateStatus.fingerprint = true;
                    }
                }

                SystemConfig.ServerConfig.tidCipher = Convert.ToInt32(m_serverGerneral.txtTidLength.Text);
                SystemConfig.ServerConfig.uidCipher = Convert.ToInt32(m_serverGerneral.txtUidLength.Text);
                SystemConfig.ServerConfig.uniqueCipher = Convert.ToInt32(m_serverGerneral.txtUniqueLength.Text);
            }

            // 지문 설정
            if (m_updateStatus.fingerprint)
            {
                isChangeFP = true;

                // 지문 템플릿이 바꼈다면
                if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat != m_fingerprint.Config.TemplateFormat)
                {
                    if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_WARNING_TEMPLATE_FORMAT), "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        // 모든 사용자 지문을 초기화 한다.
                        byte retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", "");
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            int UserID = 0;
                            
                            sockFunc.BroadcastClientModify(JOB.CLASS_FINGERPRINT, JOB.PROC_DELETE, UserID, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                            List<UserFinger> usrFinger = dbFunc.GetUserFingerList();
                            Thread fingerThread = new Thread(new ThreadStart(delegate() { Common.CreateFastSearchData(usrFinger.ToArray()); }));
                            fingerThread.Start();
                        }
                    }
                    else
                        m_fingerprint.Config.TemplateFormat = SystemConfig.ServerConfig.FingerPrint.TemplateFormat;
                }

                // 유사지문 체크위한 FastSearch Engine 처리
                if (m_fingerprint.Config.regSameFp == 0) // 유사지문 등록허용 안함 ==> FastSearch Engine 사용
                {
                    // 2019.04.11 이재우 수정
                    if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == false)
                    {
                        // FastSearch Engine Init      
                        Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                        uint err = Global.BioAPI_fastSearch.InitEngine();
                        if (err == UCBioAPI.Error.NONE)
                        {
                            SystemConfig.ServerConfig.FingerPrint.InitFastSearch = true;

                            UCBioAPI.FastSearch.INIT_INFO_0 InitInfo;
                            err = Global.BioAPI_fastSearch.GetInitInfo(out InitInfo);
                            if (err == UCBioAPI.Error.NONE)
                            {
                                InitInfo.SearchType = 2; /* 0 = Default / 1 = MaxScore Method / 2 = NSearch */
                                Global.BioAPI_fastSearch.SetInitInfo(InitInfo);
                            }

                            List<UserFinger> usrFinger = dbFunc.GetUserFingerList();
                            Thread.Sleep(100);
                            Thread fingerThread = new Thread(new ThreadStart(delegate()
                            {
                                Common.CreateFastSearchData(usrFinger.ToArray());
                            }));
                            fingerThread.Start();
                            Thread.Sleep(500);
                        }
                        else
                        {
                            MessageBoxEx.Show(string.Format("Failed to initialize FastSearch Engine! {0}", err));
                            SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
                        }
                    }
                }
                else // 유사지문 등록허용 함 ==> FastSearch Engine 해지
                {
                    if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                    {
                        Global.BioAPI_fastSearch.TerminateEngine();
                        //UCBioAPI_TerminateFastSearchEngine(sc.hUCBioAPI);
                        SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
                    }
                }

                SystemConfig.ServerConfig.FingerPrint = m_fingerprint.Config;
            }

            // 긴급상황 설정
            if (m_updateStatus.emergencyControl)
            {
                SystemConfig.ServerConfig.Emergency = m_terminalControl.Config;
            }

            if (m_updateStatus.serverGeneral || m_updateStatus.fingerprint || m_updateStatus.emergencyControl)
            {
                if (dbFunc.SetServerConfig(SystemConfig.ServerConfig))
                {
                    if (m_updateStatus.serverGeneral)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_GENERAL, LOG.PROC_MODIFY, "");
                    if (m_updateStatus.fingerprint)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_FINGERPRINT, LOG.PROC_MODIFY, "");
                    if (m_updateStatus.emergencyControl)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_EMERGENCY, LOG.PROC_MODIFY, "");

                    sockFunc.BroadcastClientModify(JOB.CLASS_CONFIG, JOB.PROC_MODIFY, SystemConfig.LogonInfo.uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                }
            }

            #endregion

            #region 메일 환경 설정
            if (m_updateStatus.mail)
            {
                m_mailConfig = m_mail.Config;
                if (dbFunc.SetMailConfig(m_mailConfig))
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_MAIL, LOG.PROC_MODIFY, "");
                    sockFunc.BroadcastClientModify(JOB.CLASS_MAIL, JOB.PROC_MODIFY, SystemConfig.LogonInfo.uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
            }
            #endregion

            #region 비밀번호 보안 설정
            if (m_updateStatus.password) // 비밀번호 정보가 변경 되었다면
            {
                SystemConfig.PwdConfig = m_password.Config;
                if (dbFunc.SetPasswordConfig(SystemConfig.PwdConfig))
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_PWD_SECURITY, LOG.PROC_MODIFY, "");
                    sockFunc.BroadcastClientModify(JOB.CLASS_CONFIG_PWD, JOB.PROC_MODIFY, SystemConfig.LogonInfo.uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
            }
            #endregion

            #region 근태 관리 설정
            if (m_updateStatus.tnaOption)
            {
                SystemConfig.ServerConfig.TNA = m_tnaOption.Config;

                if (SystemConfig.RemoteConfig.WorkLastProc == null)
                    SystemConfig.RemoteConfig.WorkLastProc = new WorkLastProcConfig();
                SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate = m_tnaOption.dtpLastProc.Value.ToString("yyyyMMdd");
                //INIUtil iniUtil = new INIUtil(string.Format("{0}\\UNIS.ini", Global.StartupPath));
                //iniUtil.SetIniValue("Work_Result", "Last_Proc_Date", SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate);
                RegistryUtil regUtil = new RegistryUtil(@"Software\UnionCommunity\Remote Manager\Work_Result");
                regUtil.WriteRegistry("Last_Proc_Date", SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate);
                SystemConfig.RemoteConfig.WorkLastProc.LastProcSummDate = m_tnaOption.dtpLastSum.Value.ToString("yyyyMMdd");
                SystemConfig.RemoteConfig.WorkLastProc.LastProcSummWeek = 1;
                if (SystemConfig.LogonInfo.auth.mgrScope == 2) SystemConfig.ServerConfig.TNA.wLastSumWeek = 1;

                if (dbFunc.SetWorkConfig(SystemConfig.ServerConfig.TNA))
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_TNA, LOG.PROC_MODIFY, "");
                    sockFunc.BroadcastClientModify(JOB.CLASS_CONFIG_WORK, JOB.PROC_MODIFY, SystemConfig.LogonInfo.uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
            }
            #endregion

            #region 기타 옵션 설정
            if (m_updateStatus.otherOption)
            {
                SystemConfig.RemoteConfig.Other = m_otherOption.Config;

                m_otherOption.SetRemoteAccessConfig();

                try
                {
                    RegistryKey rkApp = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);

                    if (m_otherOption.Config.Paxton.Used)
                    {
                        rkApp.SetValue("QEManager", string.Format("{0}\\QEManager.exe", Global.StartupPath)); //  Application.ExecutablePath.ToString());

                        // ↓작업 스케줄러 등록 방법 (관리 권한 상승에 따른 자동 실행이 안될 때)
                        //using (TaskService taskService = new TaskService())
                        //{
                        //    TaskDefinition taskDefinition = taskService.NewTask();
                        //    // 일반
                        //    taskDefinition.Principal.DisplayName = "Quick Enrool Manager";
                        //    taskDefinition.RegistrationInfo.Description = "Auto Start";
                        //    LogonTrigger login = new LogonTrigger();
                        //    taskDefinition.Principal.UserId = string.Concat(Environment.UserDomainName, "\\", Environment.UserName);
                        //    taskDefinition.Principal.LogonType = TaskLogonType.InteractiveToken;
                        //    taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
                        //    taskDefinition.Triggers.Add(login);
                        //    // 조건
                        //    taskDefinition.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
                        //    taskDefinition.Settings.DisallowStartIfOnBatteries = false;
                        //    taskDefinition.Settings.StopIfGoingOnBatteries = false;
                        //    taskDefinition.Settings.AllowHardTerminate = false;
                        //    taskDefinition.Settings.StartWhenAvailable = false;
                        //    taskDefinition.Settings.RunOnlyIfNetworkAvailable = false;
                        //    taskDefinition.Settings.IdleSettings.StopOnIdleEnd = false;
                        //    taskDefinition.Settings.IdleSettings.RestartOnIdle = false;
                        //    // 설정
                        //    taskDefinition.Settings.AllowDemandStart = false;
                        //    taskDefinition.Settings.Enabled = true;
                        //    taskDefinition.Settings.Hidden = false;
                        //    taskDefinition.Settings.RunOnlyIfIdle = false;
                        //    taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.Zero;
                        //    taskDefinition.Settings.Priority = System.Diagnostics.ProcessPriorityClass.High;
                        //    // 동작
                        //    taskDefinition.Actions.Add(new ExecAction(string.Format("{0}\\QEManager.exe", Global.StartupPath)));
                        //    // 등록
                        //    taskService.RootFolder.RegisterTaskDefinition("QEManager", taskDefinition);
                        //}

                        uint proDup = 0;
                        System.Diagnostics.Process[] processlist = System.Diagnostics.Process.GetProcesses();
                        for (int i = 0; i < processlist.Length; i++)
                        {
                            string processName = processlist[i].ProcessName;// 프로세스 이름 얻기
                            if (processName.Equals("QEManager"))
                            {
                                //                    processlist[i].Kill();
                                //                    processlist[i].PriorityClass = ProcessPriorityClass.RealTime;
                                proDup = 1;
                                break;
                            }
                        }

                        if (proDup == 1)          // 이미 실행 되었으면
                            MessageBox.Show("QEManager..Already app. is Running");
                        else if (proDup == 0)       // 실행 안되었으면
                        {
                            System.Diagnostics.Process proc = new System.Diagnostics.Process();
                            proc.StartInfo.FileName = string.Format("{0}\\QEManager.exe", Global.StartupPath);
                            proc.Start();
                        }
                    }
                    else
                    {
                        rkApp.DeleteValue("QEManager", false);

                        // ↓작업 스케줄러 삭제 방법
                        //using (TaskService taskService = new TaskService())
                        //{
                        //    taskService.RootFolder.DeleteTask("QEManager");
                        //}

                        foreach (System.Diagnostics.Process proc in System.Diagnostics.Process.GetProcesses())
                        {
                            if (proc.ProcessName.StartsWith("QEManager"))
                                proc.Kill();
                        }

                        //System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        //proc.StartInfo.FileName = string.Format("{0}\\QEManager.exe", Global.StartupPath);
                        //proc.Kill();
                    }
                    rkApp.Close();



                }
                catch { }

                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ENVIRONMENT, LOG.DETAIL_SERVER_OTHERMODULE, LOG.PROC_MODIFY, "");                    

            }
            #endregion

            InitCofig();

            XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));

            if (onChangeEnvirenments != null)
                onChangeEnvirenments(isChangeLan, isChangeFont, isChangeTidLen, isChangeUidLen, isChangeFP);
            btnApply.Enabled = false;

            isNewSetting = true;

            WaitDialog.Close();
        }

        /// <summary>
        /// Cryto
        /// </summary>
        /// <param name="?">0: To Decrypt 1: To Encrypt</param>
        private void ChangeCryptoInfo(int crypto)
        {
            // 사용자 정보 변경
            List<User> usrList = SystemConfig.UserInfo.GetUsers();
            for (int i = 0; i < usrList.Count; i++)
            {
                User usr = usrList[i];
                string strName = usr.Name, strUnique = usr.Unique, strRemotePw = usr.RemotePW;
                string strPassword = usr.Password;

                if (crypto == 1)
                {
                    // 이름
                    byte[] byteBuff = new byte[65];
                    common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, strName);
                    strName = Common.GetString(byteBuff);
                    strName = strName.Replace("\0", "");
                    // 고유번호
                    Array.Clear(byteBuff, 0, byteBuff.Length);
                    common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, strUnique);
                    strUnique = Common.GetString(byteBuff);
                    strUnique = strUnique.Replace("\0", "");
                    // 비밀번호(단말기용)
                    Array.Clear(byteBuff, 0, byteBuff.Length);
                    common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, strPassword);
                    strPassword = Common.GetString(byteBuff);
                    strPassword = strPassword.Replace("\0", "");
                    // 원격 비밀번호
                    Array.Clear(byteBuff, 0, byteBuff.Length);
                    common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, strRemotePw);
                    strRemotePw = Common.GetString(byteBuff);
                    strRemotePw = strRemotePw.Replace("\0", "");
                }

                //if (usr.Type == 0)
                //{//
                string strQ = string.Format("where L_ID = {0}", usr.ID);
                byte retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 4, strQ,
                              "C_Name", UDBClient.DefColType.COL_VCHAR, strName, Common.GetLength(strName),
                              "C_Unique", UDBClient.DefColType.COL_CHAR, strUnique, Common.GetLength(strUnique),
                              "C_Password", UDBClient.DefColType.COL_CHAR, strPassword, Common.GetLength(strPassword),
                              "C_RemotePW", UDBClient.DefColType.COL_CHAR, strRemotePw, Common.GetLength(strRemotePw));
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    udb_log.Error(string.Format("[U:tUser] Encryp,Decryption failure UID:{0}", usr.ID));
                }
                //}

                WaitDialog.Message( string.Format("{0} ID:{1}", Global.strProcessing, usr.ID), i, usrList.Count);
            }
        }

        private void SetEnvirenmentFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_localGeneral.onUpdate -= m_localGeneral_onUpdate;
            m_connection.onUpdate -= m_connection_onUpdate;
            m_alarmOption.onUpdate -= m_alarmOption_onUpdate;
            m_picturePopup.onUpdate -= m_picturePopup_onUpdate;

            m_serverGerneral.onUpdate -= m_serverGerneral_onUpdate;
            m_fingerprint.onUpdate -= m_fingerprint_onUpdate;
            m_terminalControl.onUpdate -= m_terminalControl_onUpdate;

            m_mail.onUpdate -= m_mail_onUpdate;
            m_password.onUpdate -= m_password_onUpdate;
            m_tnaOption.onUpdate -= m_tnaOption_onUpdate;
            m_otherOption.onUpdate -= m_otherOption_onUpdate;

            m_localGeneral.Destroy();
            m_connection.Destroy();
            m_picturePopup.Destroy();
            m_alarmOption.Destroy();

            m_serverGerneral.Destroy();
            m_fingerprint.Destroy();
            m_necessifyField.Destroy();

            m_password.Destroy();
            m_terminalControl.Destroy();
            m_mail.Destroy();
            m_tnaOption.Destroy();

            m_otherOption.Destroy();
        }



        //define the icon file path
        //string minusPath = Application.StartupPath + Path.DirectorySeparatorChar + "minus.png";
        //string plusPath = Application.StartupPath + Path.DirectorySeparatorChar + "plus.png";
        //string nodePath = Application.StartupPath + Path.DirectorySeparatorChar + "directory.png";

        Image plusImg = global::unis.presentation.Properties.Resources.treeview_minus;
        Image minusImg = global::unis.presentation.Properties.Resources.treeview_dot1;
        Image nodeImg = global::unis.presentation.Properties.Resources.NoneDot;

        Font tagFont = new Font("Helvetica", 8, FontStyle.Bold);


        private void trvSelectMenu_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            // Draw the background and node text for a selected node. 
            if ((e.State & TreeNodeStates.Selected) != 0)
            {
                // Draw the background of the selected node. The NodeBounds 
                // method makes the highlight rectangle large enough to 
                // include the text of a node tag, if one is present.
                e.Graphics.FillRectangle(Brushes.Green, NodeBounds(e.Node));

                // Retrieve the node font. If the node font has not been set, 
                // use the TreeView font.
                Font nodeFont1 = e.Node.NodeFont;
                if (nodeFont1 == null) nodeFont1 = ((TreeView)sender).Font;

                // Draw the node text.
                e.Graphics.DrawString(e.Node.Text, nodeFont1, Brushes.White,
                    Rectangle.Inflate(e.Bounds, 2, 0));
            }

            // Use the default background and node text. 
            else
            {
                e.DrawDefault = true;
            }

            // If a node tag is present, draw its string representation  
            // to the right of the label text. 
            if (e.Node.Tag != null)
            {
                e.Graphics.DrawString(e.Node.Tag.ToString(), tagFont,
                    Brushes.Yellow, e.Bounds.Right + 2, e.Bounds.Top);
            }

            // If the node has focus, draw the focus rectangle large, making 
            // it large enough to include the text of the node tag, if present. 
            if ((e.State & TreeNodeStates.Focused) != 0)
            {
                using (Pen focusPen = new Pen(Color.Black))
                {
                    focusPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                    Rectangle focusBounds = NodeBounds(e.Node);
                    focusBounds.Size = new Size(focusBounds.Width - 1,
                    focusBounds.Height - 1);
                    e.Graphics.DrawRectangle(focusPen, focusBounds);
                }
            }


            return;




            Rectangle nodeRect = e.Node.Bounds;
            /*--------- 1. draw expand/collapse icon ---------*/
            Point ptExpand = new Point(nodeRect.Location.X - 20, nodeRect.Location.Y + 2);
            Image expandImg = null;
            if (e.Node.IsExpanded || e.Node.Nodes.Count < 1)
                //expandImg = Image.FromFile(minusPath);
                expandImg = minusImg;
            else
                //expandImg = Image.FromFile(plusPath);
                expandImg = plusImg;

            Graphics g = Graphics.FromImage(expandImg);
            IntPtr imgPtr = g.GetHdc();
            g.ReleaseHdc();
            e.Graphics.DrawImage(expandImg, ptExpand);

            /*--------- 2. draw node icon ---------*/
            Point ptNodeIcon = new Point(nodeRect.Location.X - 4, nodeRect.Location.Y + 2);
            //Image nodeImg = Image.FromFile(nodePath);
            //Image nodeImg = nodeImg;

            g = Graphics.FromImage(nodeImg);
            imgPtr = g.GetHdc();
            g.ReleaseHdc();
            e.Graphics.DrawImage(nodeImg, ptNodeIcon);
            /*--------- 3. draw node text ---------*/
            Font nodeFont = e.Node.NodeFont;
            if (nodeFont == null)
                nodeFont = ((TreeView)sender).Font;
            //Brush textBrush = SystemBrushes.WindowText;
            Brush textBrush = new SolidBrush(Color.White);
            //to highlight the text when selected
            if ((e.State & TreeNodeStates.Focused) != 0)
                textBrush = SystemBrushes.HotTrack;
            //Inflate to not be cut
            Rectangle textRect = nodeRect;
            //need to extend node rect
            textRect.Width += 40;
            e.Graphics.DrawString(e.Node.Text, nodeFont, textBrush, Rectangle.Inflate(textRect, -12, 0));

        }

        // Returns the bounds of the specified node, including the region  
        // occupied by the node label and any node tag displayed. 
        private Rectangle NodeBounds(TreeNode node)
        {
            // Set the return value to the normal node bounds.
            Rectangle bounds = node.Bounds;
            if (node.Tag != null)
            {
                // Retrieve a Graphics object from the TreeView handle 
                // and use it to calculate the display width of the tag.
                Graphics g = trvSelectMenu.CreateGraphics();
                int tagWidth = (int)g.MeasureString
                    (node.Tag.ToString(), tagFont).Width + 6;

                // Adjust the node bounds using the calculated value.
                bounds.Offset(tagWidth / 2, 0);
                bounds = Rectangle.Inflate(bounds, tagWidth / 2, 0);
                g.Dispose();
            }

            return bounds;

        }

        private void btnDB_DoubleClick(object sender, EventArgs e)
        {
            SetDatabaseFm dlg = new SetDatabaseFm();
            dlg.ShowDialog();
        }




    }
}
