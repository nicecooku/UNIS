using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.datamodel;
using unis.common;
using System.Runtime.InteropServices;
using unis.common.converter;

namespace unis.presentation.view.terminal
{
#if _UNIS_BASIC
    public partial class SetTerminalOptionFm : BasicStyle3Fm_Basic
#else
    public partial class SetTerminalOptionFm : BasicStyle3Fm
#endif
    {
        ucTerminalOption_Alarm m_alarm;
        ucTerminalOption_General m_general;
        ucTerminalOption_Holiday m_holiday;
        ucTerminalOption_Lock m_lock;
        ucTerminalOption_MealTime m_mealTime;
        ucTerminalOption_Network m_network;
        ucTerminalOption_Voip m_voip;

        public string m_selectTerminal;

        int m_TerminalID = -1;
        byte m_cmdPara;
        private SocketManager.CMD m_cmdType;

        TerminalConfig_Flag m_tcFlag;

        public SetTerminalOptionFm()
        {
            InitializeComponent();

            WaitDialog.Show(false);
            //WaitDialog.Message(Global.strProcessing);

#if _UNIS_BASIC
            WaitDialog.Message("Init general control..");
            m_general = new ucTerminalOption_General();
            customTabControl1.Items.Add(m_general);
            WaitDialog.Message("Init network control..");
            m_network = new ucTerminalOption_Network();
            customTabControl1.Items.Add(m_network);
            WaitDialog.Message("Init meal control..");
            m_mealTime = new ucTerminalOption_MealTime();
            customTabControl1.Items.Add(m_mealTime);
#else
            WaitDialog.Message("Init general control..");
            m_general = new ucTerminalOption_General();
            customTabControl1.Items.Add(m_general);
            WaitDialog.Message ("Init network control..");
            m_network = new ucTerminalOption_Network();
            customTabControl1.Items.Add(m_network);
            WaitDialog.Message ( "Init lock control..");
            m_lock = new ucTerminalOption_Lock();
            customTabControl1.Items.Add(m_lock);
            WaitDialog.Message ( "Init holiday control..");
            m_holiday = new ucTerminalOption_Holiday();
            customTabControl1.Items.Add(m_holiday);
            WaitDialog.Message ( "Init alarm control..");
            m_alarm = new ucTerminalOption_Alarm();
            customTabControl1.Items.Add(m_alarm);
            WaitDialog.Message ( "Init meal control..");
            m_mealTime = new ucTerminalOption_MealTime();
            customTabControl1.Items.Add(m_mealTime);
            WaitDialog.Message ( "Init voip control..");
            m_voip = new ucTerminalOption_Voip();
            customTabControl1.Items.Add(m_voip);
#endif
            customTabControl1.SelectedIndex = 0; // 초기탭
            m_tcFlag = new TerminalConfig_Flag();

            SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);

            WaitDialog.Close();
        }

        private void SetTerminalOptionFm_Load(object sender, EventArgs e)
        {
            InitData();

            for (int i = 0; i < cbbTerminal.Items.Count; i++)
            {
                if (cbbTerminal.Items[i].ToString().Remove(SystemConfig.ServerConfig.tidCipher) == m_selectTerminal)
                {
                    cbbTerminal.SelectedIndex = i;
                    break;
                }
            }

            if (cbbTerminal.Items.Count > 0)
            {
                GetTerminalOption();
            }
            else
            {
                ChangeChildControlStatus(false);
            }

        }


        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams cp = base.CreateParams;
        //        //cp.ExStyle |= 0x00000020;//WS_EX_TRANSPARENT 
        //        cp.ExStyle |= 0x00000200;//WS_EX_TRANSPARENT 
        //        return cp;
        //    }
        //}

        //private int opacity;
        //public int Opacity
        //{
        //    get { return opacity; }
        //    set
        //    {
        //        opacity = value;
        //        this.InvalidateEx();
        //    }
        //}

        //protected override void OnPaintBackground(PaintEventArgs e)
        //{
        //    Color bk = Color.FromArgb(Opacity, this.BackColor);
        //    e.Graphics.FillRectangle(new SolidBrush(bk), e.ClipRectangle);
        //}

        //protected void InvalidateEx()
        //{
        //    if (Parent == null)
        //        return;

        //    Rectangle rc = new Rectangle(this.Location, this.Size);
        //    Parent.Invalidate(rc, true);
        //}

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_TERMINAL); // Title
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_OPTION);

            lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);

            btnGet.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnOtherSet.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OTHER_TERMINAL_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

#if _UNIS_BASIC
            tab_general.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC);
            tab_network.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NETWORK);
            tab_lock.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEAL_TIME);

            tab_holiday.Hide();
            tab_siren.Hide();
            tab_mealtime.Hide();
            tab_voip.Hide();

            m_general.InitControlText();
            m_mealTime.InitControlText();
            m_network.InitControlText();

            ChangedBtnColor_UNIS_Basic();
#else
            tab_general.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC);
            tab_network.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NETWORK);
            tab_lock.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_LOCK);
            tab_holiday.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY);
            tab_siren.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_SIREN);
            tab_mealtime.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEAL_TIME);
            tab_voip.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_CONFIG);

            m_alarm.InitControlText();
            m_general.InitControlText();
            m_holiday.InitControlText();
            m_lock.InitControlText();
            m_mealTime.InitControlText();
            m_network.InitControlText();
            m_voip.InitControlText();
#endif
        }

        public override void InitFont()
        {
            base.InitFont();
            this.Font = base.Font;

            btnGet.Font = Font;
            btnSet.Font = Font;
            btnOtherSet.Font = Font;
            btnClose.Font = Font;

#if _UNIS_BASIC
            m_general.InitFont(Font);
            m_mealTime.InitFont(Font);
            m_network.InitFont(Font);
#else
            m_alarm.InitFont(Font);
            m_general.InitFont(Font);
            m_holiday.InitFont(Font);
            m_lock.InitFont(Font);
            m_mealTime.InitFont(Font);
            m_network.InitFont(Font);
            m_voip.InitFont(Font);
#endif
        }

        public void InitData()
        {

#if _UNIS_BASIC
            m_general.InitData();
            m_mealTime.InitData();
            m_network.InitData();
#else
            m_alarm.InitData();
            m_general.InitData();
            m_holiday.InitData();
            m_lock.InitData();
            m_mealTime.InitData();
            m_network.InitData();
            m_voip.InitData();
#endif

            // string strQ;
            if (SystemConfig.LogonInfo.auth.mgrScope == 1)	//사업장 관리자
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (t.Type != 2 && (t.Office == Global.NONE_DEFINED || t.Office == SystemConfig.LogonInfo.cOffice))
                    {
                        cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
                    }
                }
            }
            else
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (t.Type != 2)
                    {
                        cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
                    }
                }
            }

        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        void Client_onSocketReceive(object sender, unis.datamodel.SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;
            SocketManager.CMD cmd = (SocketManager.CMD)e.PacketHeader.Command;

            switch (cmd)
            {
                case unis.socket.SocketManager.CMD.SEND_CONFIG_EX:
                    this.SafeInvoke(l => SetConfigEx(ph, e.ExtraData));
                    break;
                case unis.socket.SocketManager.CMD.SEND_SIREN:
                    this.SafeInvoke(l => SetSiren(ph, e.ExtraData));
                    break;
                case unis.socket.SocketManager.CMD.SEND_MEALCONFIG:		// 식수시간 설정
                    this.SafeInvoke(l => SetMailConfig(ph, e.ExtraData));
                    break;
                case unis.socket.SocketManager.CMD.VOIP_CONFIGURATION:
                    this.SafeInvoke(l => SetVOIPConfig(ph, e.ExtraData));
                    break;
            }

        }


        private void SetConfigEx(PACKET_HEADER ph, byte[] extraData)
        {
            timer_event.Stop();
            if (ph.Param3[0] == 0x00) // Get Config
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {
                    // 성공
                    lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

                    int tx1len = Marshal.SizeOf(new Terminal_Config_Ex1());
                    int tx2len = Marshal.SizeOf(new Terminal_Config_Ex2());
                    int tclen = Marshal.SizeOf(new Terminal_Config());
                    int sclen = Marshal.SizeOf(new Schedule_Config());
                    int sxlen = Marshal.SizeOf(new Schedule_Config_Ex());
                    Terminal_Config_Ex1 tx1 = new Terminal_Config_Ex1();
                    Terminal_Config_Ex2 tx2 = new Terminal_Config_Ex2();
                    Terminal_Config tc = new Terminal_Config();
                    Schedule_Config scc = new Schedule_Config();
                    Schedule_Config_Ex sx = new Schedule_Config_Ex();

                    byte[] tempArr = new byte[tx1len];
                    Common.memcpy(tempArr, 0, extraData, 0, tx1len);
                    DataManager.ByteToStruct(tempArr, tx1);

                    tempArr = new byte[tx2len];
                    Common.memcpy(tempArr, 0, extraData, tx1len, tx2len);
                    DataManager.ByteToStruct(tempArr, tx2);

                    tempArr = new byte[tclen];
                    Common.memcpy(tempArr, 0, extraData, tx1len + tx2len, tclen);
                    DataManager.ByteToStruct(tempArr, tc);

                    tempArr = new byte[sxlen];
                    Common.memcpy(tempArr, 0, extraData, tx1len + tx2len + tclen, sxlen);
                    DataManager.ByteToStruct(tempArr, sx);


                    GetBasicOption(tc, new Schedule_Config());	 ///
                    GetExpandOption(tx1, tx2, sx);	 ///
                    //tx2는 현재 사용하지 않는다.
                    ChangeChildControlStatus(true);
                    if (ph.Param2 == 6000)
                        m_general.chkAutoEnter.Enabled = false;
                    else
                        m_general.chkAutoEnter.Enabled = true;

                }
                else
                {
                    // 에러
                    //int nErrorCode = BitConverter.ToInt32(ph.ErrorCode, 0);
                    string strErrorCode = Common.GetString(ph.ErrorCode);
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), strErrorCode);

                    m_general.cbbIdentifyLevel.SelectedIndex = 0;
                    m_general.cbbVerifyLevel.SelectedIndex = 0;
                    m_general.cbbSoundVolume.SelectedIndex = 10;
                    m_general.chkAutoEnter.Checked = false;

                    btnClose.Enabled = true;

                    ChangeChildControlStatus(false);

                }
            }
            else if (ph.Param3[0] == 0x01) // Set Config
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {	// 성공
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
                    
                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_TERMINAL_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "CONFIG");

                }
                else
                {
                    //실패                   
                    //int nErrorCode = BitConverter.ToInt32(ph.ErrorCode, 0);
                    string strErrorCode = Common.GetString(ph.ErrorCode);
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), strErrorCode);
                }
            }
        }

        private void SetSiren(PACKET_HEADER ph, byte[] extraData)
        {
            timer_event.Stop();

            if (ph.Param3[0] == 0x00) // Get Config
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {
                    // 성공
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));

                    //byte* pAlarmData;
                    //pAlarmData = new BYTE[rcvLen];
                    //ZeroMemory(pAlarmData, rcvLen);
                    //memcpy(pAlarmData, &rcvBuf[LEN_HEADER], rcvLen-LEN_HEADER);
                    GetSirenOption(extraData, ph.Param2);

                    ChangeChildControlStatus(true);
                }
                else
                {
                    // 에러

                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), ph.ErrorCode);

                    btnClose.Enabled = true;
                    ChangeChildControlStatus(false);
                }
            }
            else if (ph.Param3[0] == 0x01) // Set Config
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {	// 성공
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));

                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_TERMINAL_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "SIREN");
                }
                else
                {
                    //실패                   
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), ph.ErrorCode);
                }
            }
        }

        private void SetMailConfig(PACKET_HEADER ph, byte[] extraData)
        {
            timer_event.Stop();

            ChangeControlStatus(true);
            if (ph.Param3[0] == 0x00) // Get Config
            {
                if (ph.ErrorCode[0] == '0')
                {	// 성공
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));

                    Terminal_Meal_Config tmc = new Terminal_Meal_Config();
                    int tclen = Marshal.SizeOf(tmc);

                    byte[] tempArr = new byte[tclen];
                    Common.memcpy(tempArr, 0, extraData, 0, tclen);
                    tmc = (Terminal_Meal_Config)DataManager.ByteToStruct(tempArr, tmc);

                    m_mealTime.stBreakfast.Text = string.Format("{0}:{1}~{2}:{3}", tmc.breakfast.sHour, tmc.breakfast.sMinute, tmc.breakfast.eHour, tmc.breakfast.eMinute);
                    m_mealTime.stLunch.Text = string.Format("{0}:{1}~{2}:{3}", tmc.lunch.sHour, tmc.lunch.sMinute, tmc.lunch.eHour, tmc.lunch.eMinute);
                    m_mealTime.stDiner.Text = string.Format("{0}:{1}~{2}:{3}", tmc.dinner.sHour, tmc.dinner.sMinute, tmc.dinner.eHour, tmc.dinner.eMinute);
                    m_mealTime.stSnack.Text = string.Format("{0}:{1}~{2}:{3}", tmc.snack.sHour, tmc.snack.sMinute, tmc.snack.eHour, tmc.snack.eMinute);
                    m_mealTime.stLateSnack.Text = string.Format("{0}:{1}~{2}:{3}", tmc.latesnack.sHour, tmc.latesnack.sMinute, tmc.latesnack.eHour, tmc.latesnack.eMinute);

                    m_mealTime.chkDuplicate.Checked = tmc.duplicate == 0 ? false : true;

                    //TRACE1("Month Limit : %d\n", tmc.month_limit);
                    //TRACE1("Day Limit : %d\n", tmc.day_limit);
                    //TRACE1("Print string : %s\n", tmc.meal_name);

                }
                else
                {
                    //실패                   
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), ph.ErrorCode);
                }
            }
            else if (ph.Param3[0] == 0x01) // Set Config
            {
                if (ph.ErrorCode[0] == '0')
                {	// 성공
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));

                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_TERMINAL_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "MEAL TIME");
                }
                else
                {
                    //실패
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), ph.ErrorCode);
                }
            }
        }

        private void SetVOIPConfig(PACKET_HEADER ph, byte[] extraData)
        {
            timer_event.Stop();
            ChangeControlStatus(true);
            //btnOtherSet.Enabled = false;

            if (ph.Param3[0] == 0x00) // Get Config
            {
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

                if (extraData != null && extraData.Length > 0)
                {
                    m_voip.GetExtraData(extraData, ph.ExtraDataLen, ph.Param3[1]);
                }
            }
            else  //Set 
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {	// 성공
                    lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_TERMINAL_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "VOIP");
                }
                else
                {
                    //실패                   
                    lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS);
                }
            }
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            try
            {
                GetTerminalOption();
            }
            catch
            {
                btnClose.Enabled = true;
            }
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            try
            {
                SetTerminalOption();
            }
            catch
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Enabled = true;
                btnClose.Enabled = true;
            }
        }

        private void btnOtherSet_Click(object sender, EventArgs e)
        {
            if (m_TerminalID < 1) return;

            byte[] pOptionData;
            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK; ;
            bh.ClientID = SystemConfig.CID;
            bh.TerminalID = m_TerminalID;

            if (customTabControl1.SelectedIndex == 4)	//Siren Schedule 추가 2010.06.10
            {
                int nCount = m_alarm.AlarmList.Count;

                bh.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_SIREN);
                bh.Param2 = nCount;
                bh.Param3[0] = 0x01;  //설정
                bh.ExtraDataLen = (ushort)(nCount * Marshal.SizeOf(new Alarm_Config()));
                pOptionData = SetSirenOption();
            }
            else if (customTabControl1.SelectedIndex == 5) // 식수설정 * 2013.3.13 이재우 추가(식수 설정 다른 단말로 적용 코드 누락 되어 있었음)
            {
                Terminal_Meal_Config tmc = new Terminal_Meal_Config();

                bh.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_MEALCONFIG);
                bh.Param3[0] = 0x01;  //설정
                bh.ExtraDataLen = (ushort)Marshal.SizeOf(new Terminal_Meal_Config());

                pOptionData = new byte[bh.ExtraDataLen];

                string[] strArr = m_mealTime.stBreakfast.Text.Split('~');//{0}:{1}~{2}:{3}
                tmc.breakfast.sHour = Convert.ToByte(strArr[0].Split(':')[0]);
                tmc.breakfast.sMinute = Convert.ToByte(strArr[0].Split(':')[1]);
                tmc.breakfast.eHour = Convert.ToByte(strArr[1].Split(':')[0]);
                tmc.breakfast.eMinute = Convert.ToByte(strArr[1].Split(':')[1]);

                strArr = m_mealTime.stLunch.Text.Split('~');//{0}:{1}~{2}:{3}
                tmc.lunch.sHour = Convert.ToByte(strArr[0].Split(':')[0]);
                tmc.lunch.sMinute = Convert.ToByte(strArr[0].Split(':')[1]);
                tmc.lunch.eHour = Convert.ToByte(strArr[1].Split(':')[0]);
                tmc.lunch.eMinute = Convert.ToByte(strArr[1].Split(':')[1]);

                strArr = m_mealTime.stDiner.Text.Split('~');//{0}:{1}~{2}:{3}
                tmc.dinner.sHour = Convert.ToByte(strArr[0].Split(':')[0]);
                tmc.dinner.sMinute = Convert.ToByte(strArr[0].Split(':')[1]);
                tmc.dinner.eHour = Convert.ToByte(strArr[1].Split(':')[0]);
                tmc.dinner.eMinute = Convert.ToByte(strArr[1].Split(':')[1]);

                strArr = m_mealTime.stLateSnack.Text.Split('~');//{0}:{1}~{2}:{3}
                tmc.latesnack.sHour = Convert.ToByte(strArr[0].Split(':')[0]);
                tmc.latesnack.sMinute = Convert.ToByte(strArr[0].Split(':')[1]);
                tmc.latesnack.eHour = Convert.ToByte(strArr[1].Split(':')[0]);
                tmc.latesnack.eMinute = Convert.ToByte(strArr[1].Split(':')[1]);

                strArr = m_mealTime.stSnack.Text.Split('~');//{0}:{1}~{2}:{3}
                tmc.snack.sHour = Convert.ToByte(strArr[0].Split(':')[0]);
                tmc.snack.sMinute = Convert.ToByte(strArr[0].Split(':')[1]);
                tmc.snack.eHour = Convert.ToByte(strArr[1].Split(':')[0]);
                tmc.snack.eMinute = Convert.ToByte(strArr[1].Split(':')[1]);

                // 일제한, 월제한 임시로 최대치로 셋팅
                tmc.month_limit = 65535;
                tmc.day_limit = 255;
                tmc.duplicate = m_mealTime.chkDuplicate.Checked ? (byte)1 : (byte)0;

                bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                bh.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(tmc));

                pOptionData = DataManager.StructToByte(tmc);
            }
            /*
           else if(m_tabCtrl.m_tabCurrent == 6)
           {
               bh.Command = cmdType = CMD_VOIP_CONFIGURATION;
               bh.Param3[0] = cmdPara = 0x01; // Set Info
	   
               if(m_tabCtrl.m_tab7->m_ctl_RdConfiguration.GetCheck())
               {
                   bh.Param3[1] = 0x00; 	   
               }
               else
               {
                   bh.Param3[1] = 0x01;
                   int nTotalSize = 0;
                   m_tabCtrl.m_tab7->OnBtnSaveTree();
                   nTotalSize += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
                   nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept);
                   nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num);
                   nTotalSize += (m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num * sizeof(VOIPDATA_DEPARTMENT_NODE));

                   bh.ExtraDataLen = nTotalSize;
                   pOptionData = (BYTE*)malloc(bh.ExtraDataLen);
                   memcpy(pOptionData, m_tabCtrl.m_tab7->pVoipdata_Department_List, nTotalSize);   
               }
           }
           */
            else
            {

                Terminal_Config tc = new Terminal_Config();
                int tclen = Marshal.SizeOf(tc);

                Terminal_Config_Ex1 tx1 = new Terminal_Config_Ex1();
                Terminal_Config_Ex2 tx2 = new Terminal_Config_Ex2();
                Schedule_Config_Ex sx = new Schedule_Config_Ex();
                int tx1len = Marshal.SizeOf(tx1);
                int tx2len = Marshal.SizeOf(tx2);
                int sxlen = Marshal.SizeOf(sx);

                SetBasicOption(tc);
                SetExpandOption(tx1, tx2, sx);

                bh.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
                bh.Param3[0] = m_cmdPara = 0x01; // Set Info
                bh.Param3[2] = 0x01;

                if (customTabControl1.SelectedIndex == 0)	// 기본옵션
                {
                    m_tcFlag.TCF = 0xff;
                    bh.Param3[3] = m_tcFlag.TCF;

                    Terminal_Config_Flag_Ex1 tcf_ex1 = new Terminal_Config_Flag_Ex1();
                    tcf_ex1.idkey = 1;
                    tcf_ex1.passback = 1;
                    tcf_ex1.limitedlevel = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex1);
                    bh.Param3[4] = m_tcFlag.TCF_Ex1;
                    bh.Param3[1] = 0x01;
                    
                    Terminal_Config_Flag_Ex2 tcf_ex2 = new Terminal_Config_Flag_Ex2();
                    tcf_ex2.dooropen = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex2);
                    bh.Param3[5] = m_tcFlag.TCF_Ex2;
                }
                else if (customTabControl1.SelectedIndex == 1)	// 확장옵션
                {
                    m_tcFlag.TCF = 0x00;
                    bh.Param3[1] = 0x01;
                    bh.Param3[3] = m_tcFlag.TCF;
                    m_tcFlag.TCF = 0x00;

                    Terminal_Config_Flag_Ex1 tcf_ex1 = new Terminal_Config_Flag_Ex1();
                    tcf_ex1.connect = 1;
                    tcf_ex1.work = 1;
                    tcf_ex1.textprint = 1;

#if _DEBUG
			tcf_ex1.server = 1;
#endif
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex1);
                    bh.Param3[4] = m_tcFlag.TCF_Ex1;

                    Terminal_Config_Flag_Ex2 tcf_ex2 = new Terminal_Config_Flag_Ex2();
                    tcf_ex2.dooropen = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex2);
                    bh.Param3[5] = m_tcFlag.TCF_Ex2;
                }
                else
                {
                    Terminal_Config_Flag tcf = new Terminal_Config_Flag();
                    tcf.sc = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf);
                    bh.Param3[3] = m_tcFlag.TCF;
                    m_tcFlag.TCF_Ex1 = 0x00;
                    bh.Param3[4] = m_tcFlag.TCF_Ex1;
                    m_tcFlag.TCF_Ex2 = 0x00;
                    bh.Param3[5] = m_tcFlag.TCF_Ex2;
                }

                bh.ExtraDataLen = (ushort)(tx1len + tx2len + tclen + sxlen);

                pOptionData = new byte[bh.ExtraDataLen];
                Common.memcpy(pOptionData, 0, DataManager.StructToByte(tx1), 0, tx1len);
                Common.memcpy(pOptionData, tx1len, DataManager.StructToByte(tx2), 0, tx2len);
                Common.memcpy(pOptionData, tx1len + tx2len, DataManager.StructToByte(tc), 0, tclen);
                Common.memcpy(pOptionData, tx1len + tx2len + tclen, DataManager.StructToByte(sx), 0, sxlen);
            }

            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_pHeader = bh;
            dlg.m_pExtraData = pOptionData;
            dlg.m_SendType = m_cmdType;
            dlg.ShowDialog();

            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

            pOptionData = null;

            ChangeControlStatus(true);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetBasicOption(Terminal_Config tc)
        {
            SetBasicOption(tc, null);
        }

        private void SetBasicOption(Terminal_Config tc, Schedule_Config sc)
        {
            //m_tabCtrl.m_tab1->UpdateData(TRUE);          

            tc.sl.SetIdentify((byte)(m_general.cbbIdentifyLevel.SelectedIndex + 3));
            tc.sl.SetVerify((byte)(m_general.cbbVerifyLevel.SelectedIndex + 1));
            tc.use_voice = string.IsNullOrEmpty(m_general.cbbSoundVolume.Text) ? (byte)0 : Convert.ToByte(m_general.cbbSoundVolume.Text);
            tc.autoenter = m_general.chkAutoEnter.Checked ? (byte)1 : (byte)0x00;
            tc.id_length = Convert.ToByte(m_general.txtIdLength.Text);
        }

        private void GetBasicOption(Terminal_Config tc, Schedule_Config sc)
        {
            m_general.cbbIdentifyLevel.SelectedIndex = tc.sl.GetIdentify() - 3;
            m_general.cbbVerifyLevel.SelectedIndex = tc.sl.GetVerify() - 1;
            m_general.cbbSoundVolume.Text = tc.use_voice.ToString();
            m_general.chkAutoEnter.Checked = tc.autoenter == 0 ? false : true;
            m_general.txtIdLength.Text = tc.id_length.ToString();

            //m_tabCtrl.m_tab1->UpdateData(FALSE);
        }

        private void SetExpandOption(Terminal_Config_Ex1 tx1, Terminal_Config_Ex2 tx2, Schedule_Config_Ex sx)
        {
            string[] strArr = null;

            //단말기확장정보
            if (m_network.rdbNetMode2.Checked)
            {
                tx1.Ni.type = 0x00;
                strArr = m_network.txtTerminalIp.Text.Split(new char[] { '.' });
                tx1.Ni.ip = new byte[4];
                tx1.Ni.ip[3] = Convert.ToByte(Convert.ToInt32(strArr[0]));
                tx1.Ni.ip[2] = Convert.ToByte(Convert.ToInt32(strArr[1]));
                tx1.Ni.ip[1] = Convert.ToByte(Convert.ToInt32(strArr[2]));
                tx1.Ni.ip[0] = Convert.ToByte(Convert.ToInt32(strArr[3]));

                strArr = m_network.txtSubnetMask.Text.Split(new char[] { '.' });
                tx1.Ni.subnet = new byte[4];
                tx1.Ni.subnet[3] = Convert.ToByte(Convert.ToInt32(strArr[0]));
                tx1.Ni.subnet[2] = Convert.ToByte(Convert.ToInt32(strArr[1]));
                tx1.Ni.subnet[1] = Convert.ToByte(Convert.ToInt32(strArr[2]));
                tx1.Ni.subnet[0] = Convert.ToByte(Convert.ToInt32(strArr[3]));

                strArr = m_network.txtGateway.Text.Split(new char[] { '.' });
                tx1.Ni.gateway = new byte[4];
                tx1.Ni.gateway[3] = Convert.ToByte(Convert.ToInt32(strArr[0]));
                tx1.Ni.gateway[2] = Convert.ToByte(Convert.ToInt32(strArr[1]));
                tx1.Ni.gateway[1] = Convert.ToByte(Convert.ToInt32(strArr[2]));
                tx1.Ni.gateway[0] = Convert.ToByte(Convert.ToInt32(strArr[3]));
            }
            else
            {
                tx1.Ni.type = 0x01;
                tx1.Ni.ip = new byte[4];
                tx1.Ni.subnet = new byte[4];
                tx1.Ni.gateway = new byte[4];
            }

            tx1.Connect = Convert.ToByte(m_network.cbbAuthMode.SelectedIndex);
            tx1.Work = Convert.ToByte(m_network.cbbOperationMode.SelectedIndex);
            //서버정보
            strArr = m_network.txtServerIp.Text.Split(new char[] { '.' });
            tx1.Si.ip = new byte[4];
            tx1.Si.ip[3] = Convert.ToByte(Convert.ToInt32(strArr[0]));
            tx1.Si.ip[2] = Convert.ToByte(Convert.ToInt32(strArr[1]));
            tx1.Si.ip[1] = Convert.ToByte(Convert.ToInt32(strArr[2]));
            tx1.Si.ip[0] = Convert.ToByte(Convert.ToInt32(strArr[3]));

            tx1.Si.port = Convert.ToInt16(m_network.txtServerPort.Text);
            tx1.Passback = Convert.ToByte(m_general.cbbAntipassbackLevel.SelectedIndex);
            tx1.UserKey = Convert.ToByte(m_general.cbbUserKey.SelectedIndex);
            tx1.LimitedLevel = Convert.ToByte(m_general.cbbLimitedLevel.SelectedIndex);
            tx1.Name = new byte[32];
            byte[] tempArr = Common.GetBytes(m_network.txtMealText.Text);
            Common.memcpy(tx1.Name, 0, tempArr, 0, tempArr.Length);

#if !_UNIS_BASIC
            sx.bSchedule = m_lock.m_scheduletmp;
            sx.bHoliday = m_holiday.m_holidaytmp;
#endif
            tx2.DoorOpen = Convert.ToInt32(m_lock.txtDoorSec.Text); //Door Open Duration
     
        }

        private void GetExpandOption(Terminal_Config_Ex1 tx1, Terminal_Config_Ex2 tx2, Schedule_Config_Ex sx)
        {

            if (tx1 != null)
            {
                if (tx1.Ni.type == 1)
                {
                    m_network.rdbNetMode1.Checked = true;
                }
                else
                {
                    m_network.rdbNetMode2.Checked = true;
                    m_network.txtTerminalIp.Text = string.Format("{0}.{1}.{2}.{3}", tx1.Ni.ip[3], tx1.Ni.ip[2], tx1.Ni.ip[1], tx1.Ni.ip[0]);
                    m_network.txtSubnetMask.Text = string.Format("{0}.{1}.{2}.{3}", tx1.Ni.subnet[3], tx1.Ni.subnet[2], tx1.Ni.subnet[1], tx1.Ni.subnet[0]);
                    m_network.txtGateway.Text = string.Format("{0}.{1}.{2}.{3}", tx1.Ni.gateway[3], tx1.Ni.gateway[2], tx1.Ni.gateway[1], tx1.Ni.gateway[0]);
                }

                m_network.cbbAuthMode.SelectedIndex = tx1.Connect;
                m_network.cbbOperationMode.SelectedIndex = tx1.Work;

                //서버정보
                m_network.txtServerIp.Text = string.Format("{0}.{1}.{2}.{3}", tx1.Si.ip[3], tx1.Si.ip[2], tx1.Si.ip[1], tx1.Si.ip[0]);
                m_network.txtServerPort.Text = tx1.Si.port.ToString();

                m_network.txtMealText.Text = Common.GetString(tx1.Name);

                m_general.cbbAntipassbackLevel.SelectedIndex = tx1.Passback;
                m_general.cbbUserKey.SelectedIndex = tx1.UserKey;
                m_general.cbbLimitedLevel.SelectedIndex = tx1.LimitedLevel;
            }

            if (sx != null)
            {
#if !_UNIS_BASIC
                m_lock.m_scheduletmp = (byte[])sx.bSchedule.Clone();
                m_lock.UpdateSchedule();
                m_holiday.m_holidaytmp = (byte[])sx.bHoliday.Clone();
                m_holiday.SetHoliday();
#endif
            }

            if (tx2 != null)
            {
                m_lock.txtDoorSec.Text = tx2.DoorOpen.ToString();
            }
            
        }

        private void ChangeChildControlStatus(bool bStatus)
        {
            m_general.Enabled = bStatus;
            m_network.ChangeControlStatus(bStatus);

#if !_UNIS_BASIC
            m_lock.Enabled = bStatus;
            m_holiday.Enabled = bStatus;
#endif
        }

        private void ChangeControlStatus(bool status)
        {
            this.Enabled = status;
        }

        private byte[] SetSirenOption()
        {
            int nCount = m_alarm.AlarmList.Count;
            int nSize = Marshal.SizeOf(new Alarm_Config());
            byte[] bArr = new byte[nCount * nSize];
            byte[] bTempArr;
            for (int i = 0; i < nCount; i++)
            {
                bTempArr = DataManager.StructToByte(m_alarm.AlarmList[i]);
                Common.memcpy(bArr, i * nSize, bTempArr, 0, nSize);
            }

            return bArr;
        }

        private void GetSirenOption(byte[] pData, int nCount)
        {
            Alarm_Config pAlarm = new Alarm_Config();
            int nSize = Marshal.SizeOf(pAlarm);

            m_alarm.lsvAlarm.Items.Clear();
            m_alarm.AlarmList.Clear();

            for (int i = 0; i < nCount; i++)
            {
                pAlarm = new Alarm_Config();
                byte[] tempArr = new byte[nSize];
                Common.memcpy(tempArr, 0, pData, i * nSize, nSize);
                pAlarm = (Alarm_Config)DataManager.ByteToStruct(tempArr, pAlarm);
                if (m_alarm.AlarmList == null)
                    m_alarm.AlarmList = new List<Alarm_Config>();
                m_alarm.AlarmList.Add(pAlarm);
            }

            m_alarm.RefreshList();
        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)m_cmdType;// (byte)SocketManager.CMD.NOTIFY_CLIENTLOGOFF;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = m_cmdPara;
            ph.ErrorCode = Common.GetBytes("1010");
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            //SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            SocketReceivedInfoEvent errEvent = new SocketReceivedInfoEvent();
            errEvent.PacketHeader = ph;
            Client_onSocketReceive(this, errEvent);

            ChangeControlStatus(true);

        }

        private void cbbTerminal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbTerminal.Text)) return;

            m_TerminalID = Convert.ToInt32(cbbTerminal.Text.Remove(SystemConfig.ServerConfig.tidCipher));

            Terminal t = SystemConfig.TerminalInfo.GetTerminal(m_TerminalID);
            string strType = t.Version.Remove(6);
            m_general.UpdateControlValue(strType);

            customTabControl1.Tabs[6].Visible = false;
            switch (strType.Trim().ToUpper())
            {
                case "AC1000":
                case "AC2100":
                case "AC2500":
                case "AC2200":
                case "AC4000":
                case "AC5000":
                case "AC5100":
                case "AC6000":
                    break;
                case "AC7000":
                case "AC1100":
                case "GO-C1":
                    customTabControl1.Tabs[6].Visible = true;
                    break;
                default:
                    customTabControl1.Tabs[6].Visible = false;
                    break;
            }



            GetTerminalOption();
        }

        private void GetTerminalOption()
        {
            if (m_TerminalID <= 0) return;

            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
            ChangeControlStatus(false);
            btnOtherSet.Enabled = true;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = m_cmdPara = 0x00;

            //if(m_tabCtrl.m_tab3->m_ckaadmin == TRUE) bh.Param3[1] = 0x01;
            ph.Param3[1] = 0x01; // 항상 관리자는 출입허용

#if _UNIS_BASIC
            switch (customTabControl1.SelectedIndex)
            {
                case 0:
                    break;
                case 1:
                    m_tcFlag.TCF = 0x00;
                    ph.Param3[3] = m_tcFlag.TCF;
                    ph.Param3[2] = 0x00;	//schedule_config      
                    m_tcFlag.TCF_Ex1 = 0xff;
                    ph.Param3[4] = m_tcFlag.TCF_Ex1;
                    break;
                case 2:
                case 3:
                    ph = new PACKET_HEADER();
                    ph.Start = SocketManager.START_MARK; //0x21;
                    ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_MEALCONFIG);
                    ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    ph.TerminalID = m_TerminalID;
                    ph.Param3[0] = 0x00;
                    break;
            }
#else
            switch (customTabControl1.SelectedIndex)
            {
                case 0:
                    break;
                case 1:
                    m_tcFlag.TCF = 0x00;
                    ph.Param3[3] = m_tcFlag.TCF;
                    ph.Param3[2] = 0x00;	//schedule_config      
                    m_tcFlag.TCF_Ex1 = 0xff;
                    ph.Param3[4] = m_tcFlag.TCF_Ex1;
                    break;
                case 2:
                case 3:
                    Terminal_Config_Flag tcf = new Terminal_Config_Flag();
                    tcf.sc = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf);
                    ph.Param3[3] = m_tcFlag.TCF;
                    ph.Param3[2] = 0x01;	//schedule_config_ex
                    Terminal_Config_Flag_Ex1 tcf_ex1 = new Terminal_Config_Flag_Ex1();
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex1);
                    ph.Param3[4] = m_tcFlag.TCF_Ex1;
                    Terminal_Config_Flag_Ex2 tcf_ex2 = new Terminal_Config_Flag_Ex2();
                    tcf_ex2.dooropen = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex2);
                    ph.Param3[5] = m_tcFlag.TCF_Ex2;
                    break;
                case 4:
                    //ph.Command = m_cmdType = (byte)unis.socket.SocketManager.CMD.SEND_SIREN;  //Siren Schedule
                    ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_SIREN);  //Siren Schedule
                    break;
                case 5:
                    ph = new PACKET_HEADER();
                    ph.Start = SocketManager.START_MARK; //0x21;
                    ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_MEALCONFIG);
                    ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    ph.TerminalID = m_TerminalID;
                    ph.Param3[0] = 0x00;

                    break;
                case 6:
                    btnOtherSet.Enabled = false; // voip 는 단말기별 설정값을 다르게 해야 함
                    ph = new PACKET_HEADER();
                    ph.Start = SocketManager.START_MARK; //0x21;
                    ph.Command = (byte)(m_cmdType = SocketManager.CMD.VOIP_CONFIGURATION);
                    ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    ph.TerminalID = m_TerminalID;
                    ph.Param3[0] = 0x00;
                    //Configuration 정보 먼저 전송
                    ph.Param3[1] = 0x00;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = 0;
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                    //Post Tree 바로 또 전송함.
                    //ph.Param3[1] = 0x01;
                    //ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    //ph.ExtraCheckSum = 0;
                    //SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                    ChangeChildControlStatus(false);

                    timer_event.Start();

                    return;
            }
#endif

            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;

            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            ChangeChildControlStatus(false);

            timer_event.Start();
        }

        private void SetTerminalOption()
        {
            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            ChangeControlStatus(false);

#if _UNIS_BASIC
            if(customTabControl1.SelectedIndex > 2)
            {
                return;
            }
#endif

            if (customTabControl1.SelectedIndex == 4)	//Siren Schedule 추가 2010.06.10
            {
                int nCount = m_alarm.AlarmList.Count;

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_SIREN);
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param2 = nCount;
                ph.Param3[0] = 0x01;
                ph.ExtraDataLen = (ushort)(nCount * Marshal.SizeOf(new Alarm_Config()));
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                byte[] extraArr = SetSirenOption();
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(extraArr, ph.ExtraDataLen);
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), extraArr, false);

                timer_event.Start();
            }
#if _UNIS_BASIC
            else if (customTabControl1.SelectedIndex == 2) // 식수설정
#else
            else if (customTabControl1.SelectedIndex == 5) // 식수설정
#endif
            {
                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;                
                ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_MEALCONFIG);
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param3[0] = 0x01;
                ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Terminal_Meal_Config());
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));

                Terminal_Meal_Config tmc = new Terminal_Meal_Config();
                string[] strSE = m_mealTime.stBreakfast.Text.Split(new char[] { '~' });
                string[] strSHM = strSE[0].Split(new char[] { ':' });
                string[] strEHM = strSE[1].Split(new char[] { ':' });
                tmc.breakfast.sHour = Convert.ToByte(strSHM[0]);
                tmc.breakfast.sMinute = Convert.ToByte(strSHM[1]);
                tmc.breakfast.eHour = Convert.ToByte(strEHM[0]);
                tmc.breakfast.eMinute = Convert.ToByte(strEHM[1]);

                strSE = m_mealTime.stLunch.Text.Split(new char[] { '~' });
                strSHM = strSE[0].Split(new char[] { ':' });
                strEHM = strSE[1].Split(new char[] { ':' });
                tmc.lunch.sHour = Convert.ToByte(strSHM[0]);
                tmc.lunch.sMinute = Convert.ToByte(strSHM[1]);
                tmc.lunch.eHour = Convert.ToByte(strEHM[0]);
                tmc.lunch.eMinute = Convert.ToByte(strEHM[1]);

                strSE = m_mealTime.stDiner.Text.Split(new char[] { '~' });
                strSHM = strSE[0].Split(new char[] { ':' });
                strEHM = strSE[1].Split(new char[] { ':' });
                tmc.dinner.sHour = Convert.ToByte(strSHM[0]);
                tmc.dinner.sMinute = Convert.ToByte(strSHM[1]);
                tmc.dinner.eHour = Convert.ToByte(strEHM[0]);
                tmc.dinner.eMinute = Convert.ToByte(strEHM[1]);

                strSE = m_mealTime.stLateSnack.Text.Split(new char[] { '~' });
                strSHM = strSE[0].Split(new char[] { ':' });
                strEHM = strSE[1].Split(new char[] { ':' });
                tmc.latesnack.sHour = Convert.ToByte(strSHM[0]);
                tmc.latesnack.sMinute = Convert.ToByte(strSHM[1]);
                tmc.latesnack.eHour = Convert.ToByte(strEHM[0]);
                tmc.latesnack.eMinute = Convert.ToByte(strEHM[1]);

                strSE = m_mealTime.stSnack.Text.Split(new char[] { '~' });
                strSHM = strSE[0].Split(new char[] { ':' });
                strEHM = strSE[1].Split(new char[] { ':' });
                tmc.snack.sHour = Convert.ToByte(strSHM[0]);
                tmc.snack.sMinute = Convert.ToByte(strSHM[1]);
                tmc.snack.eHour = Convert.ToByte(strEHM[0]);
                tmc.snack.eMinute = Convert.ToByte(strEHM[1]);

                // 일제한, 월제한 임시로 최대치로 셋팅
                tmc.month_limit = Convert.ToUInt16(65535);
                tmc.day_limit = 255;
                tmc.duplicate = m_mealTime.chkDuplicate.Checked ? (byte)1 : (byte)0;

                byte[] bExtArr = DataManager.StructToByte(tmc);
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(bExtArr);
                SocketManager.Client.SendMessage(ph, bExtArr, false);

                timer_event.Start();
            }
            else if (customTabControl1.SelectedIndex == 6)	//Config, Voip 설정값
            {
                // AC7000 만 지원

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)SocketManager.CMD.VOIP_CONFIGURATION;
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param3[0] = m_cmdPara = 0x01; // Set Info

                byte[] extData = new byte[SIZE.MAX_SOCKET_BUFFSIZE];
                this.SafeInvoke(l => m_voip.SaveConfiguration(extData));
                ph.Param3[1] = 0x00;


                //FILE *pFile;
                //long lSize;
                //size_t result;
                //CString str;
                //str.Format("%s%s", theApp.m_szProgramDir , INIPATH);
                //pFile = fopen(str, "rb");
                //if(pFile != NULL)
                //{
                //    fseek(pFile, 0, SEEK_END);
                //    lSize = ftell(pFile);
                //    rewind(pFile);
                //    result = fread(&extData, 1, lSize, pFile);
                //    if(result == lSize)
                //    {
                //        fclose(pFile);
                //    }
                //}

                ph.ExtraDataLen = 256 + 32 + 32;
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(extData);
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), extData, ph.ExtraDataLen, false);

                //    bh.Start = START_MARK;
                //    bh.Command = CMD_VOIP_CONFIGURATION;	//hwang: voip
                //    bh.ClientID = m_ClientID;
                //    bh.TerminalID = m_TerminalID;
                //    bh.Param3[0] = 0x01;	//Set
                //    bh.Param3[1] = 0x01;	//Department
                //    int nTotalSize = 0, idx = 0;
                //    m_tabCtrl.m_tab7->OnBtnSaveTree();
                //    memset(extData, 0x00, sizeof(extData));

                //    if(m_tabCtrl.m_tab7->pVoipdata_Department_List != NULL)
                //    {
                //        nTotalSize += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
                //        nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept);
                //        nTotalSize += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num);
                //        nTotalSize += (m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num * sizeof(VOIPDATA_DEPARTMENT_NODE));

                //        memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->header, sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST));	idx += sizeof(VOIPDATA_DEPARTMENT_LIST_HEADER_ST);
                //        memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->dept, sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept));			idx += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->dept);
                //        memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num, sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num));	idx += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num);
                //        memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3, sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3));	idx += sizeof(m_tabCtrl.m_tab7->pVoipdata_Department_List->reserved3);
                //        for(int i = 0; i < m_tabCtrl.m_tab7->pVoipdata_Department_List->node_num; i++)
                //        {
                //            memcpy(&extData[idx], &m_tabCtrl.m_tab7->pVoipdata_Department_List->node[i], sizeof(VOIPDATA_DEPARTMENT_NODE) );	
                //            idx += sizeof(VOIPDATA_DEPARTMENT_NODE);
                //        }

                ////		memcpy(&extData, m_tabCtrl.m_tab7->pVoipdata_Department_List, nTotalSize);
                //    }
                //    ph.ExtraDataLen = nTotalSize;		
                //    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph)); 
                //    ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&extData, bh.ExtraDataLen);
                //            SocketManager.Client.SendMessage(DataManager.StructToByte(ph),bExtArr, false);

                timer_event.Start();

            }
            else
            {
                Terminal_Config tc = new Terminal_Config();
                Terminal_Config_Ex1 tx1 = new Terminal_Config_Ex1();
                Terminal_Config_Ex2 tx2 = new Terminal_Config_Ex2();
                Schedule_Config_Ex sx = new Schedule_Config_Ex();

                int tclen = Marshal.SizeOf(tc);
                int tx1len = Marshal.SizeOf(new Terminal_Config_Ex1());
                int tx2len = Marshal.SizeOf(new Terminal_Config_Ex2());
                int sxlen = Marshal.SizeOf(new Schedule_Config_Ex());


                SetBasicOption(tc);
                SetExpandOption(tx1, tx2, sx);

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param3[0] = m_cmdPara = 0x01;
                ph.Param3[2] = 0x01;

                if (customTabControl1.SelectedIndex == 0)	// 기본옵션
                {
                    m_tcFlag.TCF = 0xff;
                    ph.Param3[3] = m_tcFlag.TCF;
                    m_tcFlag.TCF_Ex1 = 0x00;

                    Terminal_Config_Flag_Ex1 tcFlagEx = new Terminal_Config_Flag_Ex1();
                    tcFlagEx.idkey = 1;
                    tcFlagEx.passback = 1;
                    tcFlagEx.limitedlevel = 1;
                    ph.Param3[4] = PrimitiveConversion.ToByte(tcFlagEx);

                    ph.Param3[1] = 0x01;

                }
                else if (customTabControl1.SelectedIndex == 1)	// 확장옵션
                {
                    m_tcFlag.TCF = 0x00;
                    ph.Param3[1] = 0x01;
                    ph.Param3[3] = m_tcFlag.TCF;
                    Terminal_Config_Flag_Ex1 tcFlagEx = new Terminal_Config_Flag_Ex1();
                    tcFlagEx.work = 1;
                    tcFlagEx.connect = 1;
                    tcFlagEx.textprint = 1;

#if _DEBUG
			tcFlagEx.server = 1;
			/*
			tcFlagEx.network = 1;
			tx1.ni.type =1;
			*/
#endif
                    /*
			memset(&tcFlagEx, 0xff, 1);
			tcFlagEx.idkey = 0;
			tcFlagEx.passback = 0;
			tcFlagEx.limitedlevel = 0;
			*/
                    ph.Param3[4] = PrimitiveConversion.ToByte(tcFlagEx);
                   
                }
                else
                {
                    Terminal_Config_Flag tcFlag = new Terminal_Config_Flag();
                    tcFlag.sc = 1;
                    ph.Param3[3] = PrimitiveConversion.ToByte(tcFlag);
                    ph.Param3[4] = 0x00;
                    
                    Terminal_Config_Flag_Ex2 tcFlagEx2 = new Terminal_Config_Flag_Ex2();  
                    tcFlagEx2.dooropen = 1;
                    ph.Param3[5] = PrimitiveConversion.ToByte(tcFlagEx2);
                }

                ph.ExtraDataLen = (ushort)(tx1len + tx2len + tclen + sxlen);

                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = 0;
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(tx1));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(tx2));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(tc));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(sx));
#if _DEBUG
		byte a[10000]={0,};
		memcpy(a, &bh, LEN_HEADER);
		memcpy(&a[LEN_HEADER], &tx1, tx1len);
		memcpy(&a[LEN_HEADER+tx1len], &tx2, tx2len);
		memcpy(&a[LEN_HEADER+tx1len+tx2len], &tc, tclen);
		memcpy(&a[LEN_HEADER+tx1len+tx2len+tclen], &sx, sxlen);
		FILE* fp = fopen("c:\\sch_unis.bin", "wb");
		if(fp) fwrite(a, 1, LEN_HEADER+bh.ExtraDataLen,fp); fclose(fp);
#endif
                byte[] extData = new byte[SIZE.MAX_SOCKET_BUFFSIZE];
                int idx = 0;
                Common.memcpy(extData, idx, DataManager.StructToByte(tx1), 0, tx1len); idx += tx1len;
                Common.memcpy(extData, idx, DataManager.StructToByte(tx2), 0, tx2len); idx += tx2len;
                Common.memcpy(extData, idx, DataManager.StructToByte(tc), 0, tclen); idx += tclen;
                Common.memcpy(extData, idx, DataManager.StructToByte(sx), 0, sxlen); idx += sxlen;

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), extData, tclen + tx1len + tx2len + sxlen, false);

                timer_event.Start();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTerminalOption();
        }

        private void customTabControl1_SelectedIndexChanged(int index, string name)
        {
            GetTerminalOption();
        }

        private void SetTerminalOptionFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);

        }

#if _UNIS_BASIC
        private void ChangedBtnColor_UNIS_Basic()
        {
            // [새로고침]
            btnGet.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnGet.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnGet.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnGet.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [적용]
            btnSet.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnSet.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnSet.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnSet.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [다른 장치에 적용]
            btnOtherSet.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnOtherSet.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnOtherSet.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnOtherSet.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
        }
#endif
    }
}
