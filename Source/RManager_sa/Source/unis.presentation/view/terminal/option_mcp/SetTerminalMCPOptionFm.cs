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
using unis.socket.client;

namespace unis.presentation.view.terminal
{
    public partial class SetTerminalMCPOptionFm : BasicStyle3Fm
    {
        ucTerminalMCPOption_Reader m_reader;
        ucTerminalMCPOption_Partition m_partition;
        ucTerminalMCPOption_Zone m_zone;
        ucTerminalMCPOption_InOut m_inout;
        ucTerminalMCPOption_LockSetting m_lockSetting;
        ucTerminalMCPOption_Network m_network;
        ucTerminalMCPOption_System m_system;
        ucTerminalMCPOption_Lock m_lock;
        ucTerminalMCPOption_Holiday m_holiday;
        ucTerminalMCPOption_Alarm m_alarm;

        public string m_selectTerminal;

        int m_TerminalID = -1;
        byte m_cmdPara;
        private SocketManager.CMD m_cmdType;

        TerminalConfig_Flag m_tcFlag;

        MCP040_Appconfig m_appConfig;

        public SetTerminalMCPOptionFm()
        {
            InitializeComponent();
            WaitDialog.Show(false);

            //WaitDialog.Message(Global.strProcessing);

            WaitDialog.Message( "Init reader control..");
            m_reader = new ucTerminalMCPOption_Reader();
            customTabControl1.Items.Add(m_reader);
            WaitDialog.Message( "Init partition control..");
            m_partition = new ucTerminalMCPOption_Partition();
            customTabControl1.Items.Add(m_partition);
            WaitDialog.Message( "Init zone control..");
            m_zone = new ucTerminalMCPOption_Zone();
            customTabControl1.Items.Add(m_zone);
            WaitDialog.Message( "Init inout control..");
            m_inout = new ucTerminalMCPOption_InOut();
            customTabControl1.Items.Add(m_inout);
            WaitDialog.Message( "Init lock setting control..");
            m_lockSetting = new ucTerminalMCPOption_LockSetting();
            customTabControl1.Items.Add(m_lockSetting);
            WaitDialog.Message( "Init network control..");
            m_network = new ucTerminalMCPOption_Network();
            customTabControl1.Items.Add(m_network);
            WaitDialog.Message( "Init system control..");
            m_system = new ucTerminalMCPOption_System();
            customTabControl1.Items.Add(m_system);
            WaitDialog.Message( "Init lock control..");
            m_lock = new ucTerminalMCPOption_Lock();
            customTabControl1.Items.Add(m_lock);
            WaitDialog.Message( "Init holiday control..");
            m_holiday = new ucTerminalMCPOption_Holiday();
            customTabControl1.Items.Add(m_holiday);
            WaitDialog.Message( "Init alarm control..");
            m_alarm = new ucTerminalMCPOption_Alarm();
            customTabControl1.Items.Add(m_alarm);
            customTabControl1.SelectedIndex = 0; // 초기탭

            m_tcFlag = new TerminalConfig_Flag();

            SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);

            InitData();

            WaitDialog.Close();
        }

        private void SetTerminalOptionFm_Load(object sender, EventArgs e)
        {
            //WaitDialog.Show(false);
            //WaitDialog.Message(Global.strProcessing);

            for (int i = 0; i < cbbTerminal.Items.Count; i++)
            {
                if (cbbTerminal.Items[i].ToString().Remove(SystemConfig.ServerConfig.tidCipher) == m_selectTerminal)
                {
                    cbbTerminal.SelectedIndex = i;
                    break;
                }
            }
            //WaitDialog.Close();
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_TERMINAL); // Title
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_OPTION);

            lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);

            btnGet.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            //btnOtherSet.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OTHER_TERMINAL_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            tab_reader.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_CONSOLE_OPTION);
            tab_partition.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            tab_zone.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE);
            tab_inout.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_PROGRAMMABLE);
            tab_lockSetting.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_DOOR);
            tab_network.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NETWORK);
            tab_system.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_SYSTEM);
            tab_lock.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_LOCK);
            tab_holiday.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY);
            tab_schedules.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_SIREN);

            m_reader.InitControlText();
            m_partition.InitControlText();
            m_zone.InitControlText();
            m_inout.InitControlText();
            m_lockSetting.InitControlText();
            m_network.InitControlText();
            m_system.InitControlText();
            m_lock.InitControlText();
            m_holiday.InitControlText();
            m_alarm.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        public void InitData()
        {
            if (SystemConfig.LogonInfo.auth.mgrScope == 1)	//사업장 관리자
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (t.Type == 2 && (t.Office == Global.NONE_DEFINED || t.Office == SystemConfig.LogonInfo.cOffice))
                    {
                        cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
                    }
                }
            }
            else
            {
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (t.Type == 2)
                    {
                        cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
                    }
                }
            }
            if (cbbTerminal.Items.Count > 0)
            {
                //GetTerminalOption();
            }
            else
            {
                //ChangeChildControlStatus(false);
            }

            m_reader.InitData();
            m_partition.InitData();
            m_zone.InitData();
            m_inout.InitData();
            m_lockSetting.InitData();
            m_network.InitData();
            m_system.InitData();
            m_lock.InitData();
            m_holiday.InitData();
            m_alarm.InitData();
        }

        public void Destroy()
        {

        }

        #endregion

        void Client_onSocketReceive(object sender, unis.datamodel.SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;
            SocketManager.CMD cmd = (SocketManager.CMD)e.PacketHeader.Command;

            switch (cmd)
            {
                case unis.socket.SocketManager.CMD.SET_MCP040:
                    this.SafeInvoke(l => SetMCP040(ph, e.ExtraData));
                    break;
                case unis.socket.SocketManager.CMD.SEND_CONFIG_EX:
                    this.SafeInvoke(l => SetConfigEx(ph, e.ExtraData));
                    break;
                case unis.socket.SocketManager.CMD.SEND_SIREN:		// 식수시간 설정
                    this.SafeInvoke(l => SetSiren(ph, e.ExtraData));
                    break;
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetTerminalOption()
        {
            if (m_TerminalID <= 0) return;

            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
            ChangeControlStatus(false);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)(m_cmdType = SocketManager.CMD.SET_MCP040);
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = m_cmdPara = 0x00;

            //if(m_tabCtrl.m_tab3->m_ckaadmin == true) bh.Param3[1] = 0x01;
            ph.Param3[1] = 0x01; // 항상 관리자는 출입허용

            switch (customTabControl1.SelectedIndex)
            {
                case 7: // lock
                    {
                        ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
                        Terminal_Config_Flag tcf = new Terminal_Config_Flag();
                        tcf.sc = 1;
                        m_tcFlag.SetTerminalConfigFlag(tcf);
                        ph.Param3[3] = m_tcFlag.TCF;
                        ph.Param3[2] = 0x01;	//schedule_config_ex
                        Terminal_Config_Flag_Ex1 tcf_ex1 = new Terminal_Config_Flag_Ex1();
                        m_tcFlag.SetTerminalConfigFlag(tcf_ex1);
                        ph.Param3[4] = m_tcFlag.TCF_Ex1;
                        ph.Param3[7] = (byte)m_lock.m_readerIndex;
                    }
                    break;
                case 8: // holiday
                    {
                        ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
                        Terminal_Config_Flag tcf = new Terminal_Config_Flag();
                        tcf.sc = 1;
                        m_tcFlag.SetTerminalConfigFlag(tcf);
                        ph.Param3[3] = m_tcFlag.TCF;
                        ph.Param3[2] = 0x01;	//schedule_config_ex
                        Terminal_Config_Flag_Ex1 tcf_ex1 = new Terminal_Config_Flag_Ex1();
                        m_tcFlag.SetTerminalConfigFlag(tcf_ex1);
                        ph.Param3[4] = m_tcFlag.TCF_Ex1;
                        ph.Param3[7] = 0;
                    }
                    break;
                case 9:
                    ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_SIREN);  //Siren Schedule
                    break;
            }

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

            if (customTabControl1.SelectedIndex == 9) // siren            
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
            else if (customTabControl1.SelectedIndex == 7 || customTabControl1.SelectedIndex == 8) // Holiday & Lock                
            {
                Terminal_Config tc = new Terminal_Config();
                Terminal_Config_Ex1 tx1 = new Terminal_Config_Ex1();
                Terminal_Config_Ex2 tx2 = new Terminal_Config_Ex2();
                Schedule_Config_Ex sx = new Schedule_Config_Ex();

                int tclen = Marshal.SizeOf(tc);
                int tx1len = Marshal.SizeOf(tx1);
                int tx2len = Marshal.SizeOf(tx2);
                int sxlen = Marshal.SizeOf(sx);


                //SetBasicOption(tc);
                SetExpandOption(tx1, sx);

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param3[0] = m_cmdPara = 0x01;
                ph.Param3[2] = 0x01;
                ph.Param3[7] = (byte)m_lock.m_readerIndex;

                Terminal_Config_Flag tcFlag = new Terminal_Config_Flag();
                tcFlag.sc = 1;
                ph.Param3[3] = PrimitiveConversion.ToByte(tcFlag);
                ph.Param3[4] = 0x00;

                ph.ExtraDataLen = (ushort)(tx1len + tx2len + tclen + sxlen);
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = 0;
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(tx1));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(tx2));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(tc));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(sx));

                byte[] extData = new byte[SIZE.MAX_SOCKET_BUFFSIZE];
                int idx = 0;
                Common.memcpy(extData, idx, DataManager.StructToByte(tx1), 0, tx1len); idx += tx1len;
                Common.memcpy(extData, idx, DataManager.StructToByte(tx2), 0, tx2len); idx += tx2len;
                Common.memcpy(extData, idx, DataManager.StructToByte(tc), 0, tclen); idx += tclen;
                Common.memcpy(extData, idx, DataManager.StructToByte(sx), 0, sxlen); idx += sxlen;

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), extData, tclen + tx1len + tx2len + sxlen, false);

                timer_event.Start();
            }
            else
            {
                MCP040_OPTION_FLAG optionFlag = new MCP040_OPTION_FLAG();

                if (customTabControl1.SelectedIndex == 0)
                {

                    //if(!m_tabCtrl.m_tab1->UpdateData(true)) 
                    //        {
                    //            ChangeControlStatus(true);
                    //            return;
                    //        }
                    optionFlag.Console = true;
                    m_appConfig.reader = m_reader.m_reader;

                    // Passback 정보 iPassback table에 저장		
                    string strQ = string.Format("delete from iPassback where L_TID={0}", m_TerminalID);
                    SocketManager.UDBClient.dbExecuteQuery(strQ);

                    for (int i = 0; i < Global.MAX_CP040_READER; i++)
                    {
                        byte[] d_AreaIn = new byte[4];
                        byte[] d_AreaOut = new byte[4];
                        string d_Lockout = "";
                        string d_Remark = "";
                        Common.memcpy(d_AreaIn, 0, m_appConfig.reader[i].pb.entry, 0, SIZE.CODE4);
                        Common.memcpy(d_AreaOut, 0, m_appConfig.reader[i].pb.exit, 0, SIZE.CODE4);
                        d_Lockout = string.Format("{0:d2}{1:d2}{2:d2}", m_appConfig.reader[i].pb.time_hour, m_appConfig.reader[i].pb.time_min, m_appConfig.reader[i].pb.time_sec);
                        int Type = m_appConfig.reader[i].pb.type;

                        byte retVal = SocketManager.UDBClient.dbRecordWrite("iPassback", 7,
                                        "L_TID", UDBClient.DefColType.COL_LONG, m_TerminalID, 4,
                                        "L_RID", UDBClient.DefColType.COL_LONG, i, 4,
                                        "C_AreaIn", UDBClient.DefColType.COL_VCHAR, d_AreaIn, 4/*Common.GetLength(d_AreaIn)*/,
                                        "C_AreaOut", UDBClient.DefColType.COL_VCHAR, d_AreaOut, 4/*Common.GetLength(d_AreaOut)*/,
                                        "L_Type", UDBClient.DefColType.COL_LONG, Type, 4,
                                        "C_LockoutTime", UDBClient.DefColType.COL_VCHAR, d_Lockout, Common.GetLength(d_Lockout),
                                        "C_Remark", UDBClient.DefColType.COL_VCHAR, d_Remark, Common.GetLength(d_Remark));
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                        }
                    }
                }
                else if (customTabControl1.SelectedIndex == 1) // Partition
                {
                    //if(!m_tabCtrl.m_tab2->UpdateData(true)) 
                    //{
                    //    ChangeControlStatus(true);
                    //    return;
                    //}
                    optionFlag.Partition = true;
                    m_appConfig.part = m_partition.m_partition;
                }
                else if (customTabControl1.SelectedIndex == 2) // Zone
                {
                    //if(!m_tabCtrl.m_tab3->UpdateData(true)) 
                    //{
                    //    ChangeControlStatus(true);
                    //    return;
                    //}
                    optionFlag.Zone = true;
                    m_appConfig.zone = m_zone.m_zone;
                }
                else if (customTabControl1.SelectedIndex == 3) // PGM
                {
                    //if(!m_tabCtrl.m_tab4->UpdateData(true)) 
                    //{
                    //    ChangeControlStatus(true);
                    //    return;
                    //}
                    optionFlag.PgmOutput = true;
                    optionFlag.PgmInput = true;
                    m_appConfig.pgm = m_inout.m_pgmOutputs;
                    m_appConfig.inputs = m_inout.m_pgmInputs;
                }
                else if (customTabControl1.SelectedIndex == 4) // Door
                {
                    //if(!m_tabCtrl.m_tab5->UpdateData(true)) 
                    //{
                    //    ChangeControlStatus(true);
                    //    return;
                    //}
                    optionFlag.Door = true;
                    m_appConfig.door = m_lockSetting.m_door;
                }
                else if (customTabControl1.SelectedIndex == 5) // Net
                {
                    //if(!m_tabCtrl.m_tab6->UpdateData(true)) 
                    //{
                    //    ChangeControlStatus(true);
                    //    return;
                    //}
                    optionFlag.Network = true;
                    //m_tabCtrl.m_tab6->UpdateData(true);
                    m_appConfig.netSettings = m_network.GetValue();

                    //m_appConfig.netSettings.nettype = m_tabCtrl.m_tab6->m_staticip;
                    //m_appConfig.netSettings.sport = m_tabCtrl.m_tab6->m_sport;

                    //m_tabCtrl.m_tab6->m_cip.GetAddress(m_appConfig.netSettings.addr_cip.uc[0], m_appConfig.netSettings.addr_cip.uc[1], m_appConfig.netSettings.addr_cip.uc[2], m_appConfig.netSettings.addr_cip.uc[3]);
                    //m_tabCtrl.m_tab6->m_subnet.GetAddress(m_appConfig.netSettings.addr_subnet.uc[0], m_appConfig.netSettings.addr_subnet.uc[1], m_appConfig.netSettings.addr_subnet.uc[2], m_appConfig.netSettings.addr_subnet.uc[3]);
                    //m_tabCtrl.m_tab6->m_gw.GetAddress(m_appConfig.netSettings.addr_gw.uc[0], m_appConfig.netSettings.addr_gw.uc[1], m_appConfig.netSettings.addr_gw.uc[2], m_appConfig.netSettings.addr_gw.uc[3]);
                    //m_tabCtrl.m_tab6->m_sip.GetAddress(m_appConfig.netSettings.addr_sip.uc[0], m_appConfig.netSettings.addr_sip.uc[1], m_appConfig.netSettings.addr_sip.uc[2], m_appConfig.netSettings.addr_sip.uc[3]);
                    //m_tabCtrl.m_tab6->m_dhcpCip.GetAddress(m_appConfig.netSettings.dhcp_addr_cip.uc[0], m_appConfig.netSettings.dhcp_addr_cip.uc[1], m_appConfig.netSettings.dhcp_addr_cip.uc[2], m_appConfig.netSettings.dhcp_addr_cip.uc[3]);
                    //m_tabCtrl.m_tab6->m_dhcpSubnet.GetAddress(m_appConfig.netSettings.dhcp_addr_subnet.uc[0], m_appConfig.netSettings.dhcp_addr_subnet.uc[1], m_appConfig.netSettings.dhcp_addr_subnet.uc[2], m_appConfig.netSettings.dhcp_addr_subnet.uc[3]);
                    //m_tabCtrl.m_tab6->m_dhcpGw.GetAddress(m_appConfig.netSettings.dhcp_addr_gw.uc[0], m_appConfig.netSettings.dhcp_addr_gw.uc[1], m_appConfig.netSettings.dhcp_addr_gw.uc[2], m_appConfig.netSettings.dhcp_addr_gw.uc[3]);

                }
                else if (customTabControl1.SelectedIndex == 6) // System
                {
                    //if (!m_tabCtrl.m_tab7->UpdateData(true))
                    //{
                    //    ChangeControlStatus(true);
                    //    return;
                    //}
                    optionFlag.System = true;
                    //m_tabCtrl.m_tab7->UpdateData(true);
                    m_appConfig.sysOpt = m_system.GetValue();
                    //m_appConfig.sysOpt.ForceArm = m_tabCtrl.m_tab7->m_forceArm;
                    //m_appConfig.sysOpt.time_sync = m_tabCtrl.m_tab7->m_timeSync;
                    //m_appConfig.sysOpt.zoneEOL = m_tabCtrl.m_tab7->m_zoneReg;
                    //m_appConfig.sysOpt.insoplog = m_tabCtrl.m_tab7->m_insoplog;
                    //m_appConfig.sysOpt.term_id = m_tabCtrl.m_tab7->m_tid;
                    //m_appConfig.sysOpt.LineTestTime = m_tabCtrl.m_tab7->m_lineTime;
                    //m_appConfig.sysOpt.connectmode = m_tabCtrl.m_tab7->m_ConnectMode;
                    //m_appConfig.sysOpt.passbackmode = m_tabCtrl.m_tab7->m_serverPassback;

                }

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK; //0x21;
                ph.Command = (byte)(m_cmdType = SocketManager.CMD.SET_MCP040);
                ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                ph.TerminalID = m_TerminalID;
                ph.Param3[0] = 0x01;
                ph.Param2 = optionFlag.GetValue();
                ph.ExtraDataLen = (ushort)Marshal.SizeOf(m_appConfig);
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(m_appConfig));
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(m_appConfig), false);

                timer_event.Start();
            }
        }

        private void SetBasicOption(Terminal_Config tc)
        {
            //SetBasicOption(tc, null);
        }

        private void SetExpandOption(Terminal_Config_Ex1 tx1, Schedule_Config_Ex sx)
        {
            sx.bSchedule = m_lock.m_schedule[m_lock.m_readerIndex].scheduletmp;
            sx.bHoliday = m_holiday.m_holidaytmp;

        }

        private void SetMCP040(PACKET_HEADER ph, byte[] extraData)
        {
            timer_event.Stop();

            if (ph.Param3[0] == 0x00) // Get Config
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {
                    lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                    ChangeControlStatus(true);
                    ChangeChildControlStatus(true);
                    m_appConfig = new MCP040_Appconfig();
                    m_appConfig.Set(extraData);
                    SetConfig(m_appConfig);

                }
                else
                {
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(ph.ErrorCode));
                    ChangeControlStatus(false);
                    btnSet.Enabled = false;
                    btnGet.Enabled = true;
                    btnClose.Enabled = true;
                    return;
                }
            }
            else if (ph.Param3[0] == 0x01) // Set Config
            {
                ChangeControlStatus(true);
                if (ph.ErrorCode[0] == '0')
                {	// 성공
                    lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                    
                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_MCP_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "CONFIG");
                }
                else
                {
                    //실패
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(ph.ErrorCode));
                }
            }
        }

        private void SetConfig(MCP040_Appconfig config)
        {
            // Console
            m_reader.m_reader = config.reader;
            m_reader.UpdateTab();
            // Partition
            m_partition.m_partition = config.part;
            m_partition.UpdateTab();
            // Zone
            m_zone.m_zone = config.zone;
            m_zone.UpdateTab();
            // PGM
            m_inout.m_pgmOutputs = config.pgm;
            m_inout.m_pgmInputs = config.inputs;
            m_inout.UpdateTab();
            // Door
            m_lockSetting.m_door = config.door;
            m_lockSetting.UpdateTab();
            // Net	
            m_network.m_netInfo = config.netSettings;
            m_network.UpdateTab();
            // System
            m_system.m_option = config.sysOpt;
            m_system.UpdateTab();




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


                    //GetBasicOption(tc, new Schedule_Config());	 ///
                    GetExpandOption(ph.Param3[7], sx);	 ///
                    //tx2는 현재 사용하지 않는다.
                    ChangeChildControlStatus(true);
                    //if (ph.Param2 == 6000)
                    //    m_general.chkAutoEnter.Enabled = false;
                    //else
                    //    m_general.chkAutoEnter.Enabled = true;

                }
                else
                {
                    // 에러
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(ph.ErrorCode));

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
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_MCP_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "CONFIG EX");
                }
                else
                {
                    //실패                   
                    int nErrorCode = BitConverter.ToInt32(ph.ErrorCode, 0);
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), nErrorCode);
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

                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(ph.ErrorCode));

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
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_MCP_OPTION, LOG.PROC_MODIFY, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "SIREN");
                }
                else
                {
                    //실패                   
                    lblMsg.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(ph.ErrorCode));
                }
            }
        }

        private void GetExpandOption(int scheduleIndex, Schedule_Config_Ex sx)
        {
            if (sx != null)
            {
                if (customTabControl1.SelectedIndex == 7)
                {
                    m_lock.m_schedule[scheduleIndex].scheduletmp = (byte[])sx.bSchedule.Clone();
                    m_lock.UpdateSchedule();
                }
                else if (customTabControl1.SelectedIndex == 8)
                {
                    m_holiday.m_holidaytmp = (byte[])sx.bHoliday.Clone();
                    m_holiday.SetHoliday();
                }
            }

        }

        private void GetAllLockConfig()
        {
            if (m_TerminalID == 0) return;

            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
            ChangeControlStatus(false);

            if (customTabControl1.SelectedIndex == 7 || customTabControl1.SelectedIndex == 8) // Lock or Holiday
            {
                for (int index = 0; index < 4; index++)
                {
                    PACKET_HEADER ph = new PACKET_HEADER();
                    ph.Start = SocketManager.START_MARK; //0x21;
                    ph.Command = (byte)SocketManager.CMD.SET_MCP040;
                    ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    ph.TerminalID = m_TerminalID;
                    ph.Param3[0] = m_cmdPara = 0x00;

                    ph.Command = (byte)(m_cmdType = SocketManager.CMD.SEND_CONFIG_EX);
                    Terminal_Config_Flag tcf = new Terminal_Config_Flag();
                    tcf.sc = 1;
                    m_tcFlag.SetTerminalConfigFlag(tcf);
                    ph.Param3[3] = m_tcFlag.TCF;
                    ph.Param3[2] = 0x01;	//schedule_config_ex
                    Terminal_Config_Flag_Ex1 tcf_ex1 = new Terminal_Config_Flag_Ex1();
                    m_tcFlag.SetTerminalConfigFlag(tcf_ex1);
                    ph.Param3[4] = m_tcFlag.TCF_Ex1;
                    ph.Param3[7] = (byte)index;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                }
            }
            ChangeControlStatus(false);
            timer_event.Start();

        }

        private void ChangeChildControlStatus(bool status)
        {
            //this.Enabled = status;
            customTabControl1.Enabled = status;
        }

        private void ChangeControlStatus(bool status)
        {
            cbbTerminal.Enabled = status;
            btnGet.Enabled = status;
            btnSet.Enabled = status;
            btnClose.Enabled = status;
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
            MCP_Alarm_Config pAlarm = new MCP_Alarm_Config();
            int nSize = Marshal.SizeOf(pAlarm);

            m_alarm.lsvAlarm.Items.Clear();
            m_alarm.AlarmList.Clear();

            for (int i = 0; i < nCount; i++)
            {
                pAlarm = new MCP_Alarm_Config();
                byte[] tempArr = new byte[nSize];
                Common.memcpy(tempArr, 0, pData, i * nSize, nSize);
                pAlarm = (MCP_Alarm_Config)DataManager.ByteToStruct(tempArr, pAlarm);
                if (m_alarm.AlarmList == null)
                    m_alarm.AlarmList = new List<MCP_Alarm_Config>();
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
            GetTerminalOption();
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GetTerminalOption();
        }

        private void customTabControl1_SelectedIndexChanged(int index, string name)
        {
            //GetTerminalOption();

            if (m_TerminalID > 0)
            {
                if (customTabControl1.SelectedIndex < 7)
                {
                    // 			if(m_configType!=1)
                    // 			{
                    // 				m_configType=1;
                    GetTerminalOption();
                    // 			}
                }
                else if (customTabControl1.SelectedIndex == 7) // Lock 
                {
                    // 			if(m_configType!=2)
                    // 			{
                    // 				m_configType=2;
                    GetAllLockConfig();
                    //OnBtGet();
                    // 			}
                }
                else if (customTabControl1.SelectedIndex == 8) // Holiday
                {
                    // 			if(m_configType!=3)
                    // 			{
                    // 				m_configType=3;
                    GetTerminalOption();
                    // 			}
                }
                else if (customTabControl1.SelectedIndex > 8) // Siren
                {
                    // 			if(m_configType!=4)
                    // 			{
                    // 				m_configType=4;
                    GetTerminalOption();
                    // 			}
                }
            }

        }

        private void SetTerminalOptionFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;

        }

        private void SetTerminalMCPOptionFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SetTerminalMCPOptionFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }






    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class MCP040_Appconfig
    {
        // struct flashinfo sectinfo;
        public MCP_NetInfo netSettings;
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Global.MAX_CP040_READER)]
        public ReaderOptions[] reader;     // max reader + 2(wiegand)
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Global.MAX_CP040_PARTITION)]
        public MCP_Partition[] part;
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Global.MAX_CP040_ZONE)]
        public MCP_Zone[] zone;
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Global.MAX_CP040_PGM)]
        public MCP_Output[] pgm;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Global.MAX_CP040_DOOR)]
        public MCP_DoorOption[] door;
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = Global.MAX_CP040_INPUT)]
        public MCP_Input[] inputs;
        public MCP_SystemOptions sysOpt;
        public Udp_setconfig udpset;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 116)]
        public byte[] resv; // MCP-040에서는 11bytes 할당됨. 2015.02.23 이재우 확인

        public MCP040_Appconfig()
        {
            resv = new byte[116];
        }

        public byte[] Get()
        {
            return DataManager.StructToByte(this);
        }

        public void Set(byte[] buff)
        {
            byte[] btArr = new byte[Marshal.SizeOf(new MCP040_Appconfig())];
            if (buff.Length > btArr.Length)
                Common.memcpy(btArr, 0, buff, 0, btArr.Length);
            else
                Common.memcpy(btArr, 0, buff, 0, buff.Length);
            common.converter.DataManager.ByteToStruct(btArr, this);
        }

    }

}
