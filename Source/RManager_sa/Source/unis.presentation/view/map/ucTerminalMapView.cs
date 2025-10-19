using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;
using System.IO;
using unis.common.converter;
using unis.common.file_IO;
using unis.common;
using unis.controls;

namespace unis.presentation.view.map
{
    public partial class ucTerminalMapView : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);
        private LogManager udb_log = new common.LogManager(LogType.Database);

        string[] m_listColumn = { "TDS_TERMINALNAME", "TDC_MAPCODE", "TDC_MAP_NAME", "TDS_PARTITION", "TDS_EXCONTROL_ACCOUNT", "TDS_CLASS", "TDC_EVENT", "TDS_QUALIFIER", "TDS_ID", "TDC_REMARK" };
        List<string> m_colLst;

        /// <summary>
        /// 전체 도면
        /// </summary>
        ucZoneLocation m_zoneLocation;

        /// <summary>
        /// Zone 활성화 여부 분별하기 위해 사용
        /// </summary>
        Dictionary<string, ucMapZone> m_zoneList = new Dictionary<string, ucMapZone>();
        /// <summary>
        /// Terminal 활성화 여부 분별하기 위해 사용
        /// </summary>
        Dictionary<int, ucMapTerminal> m_terminalList = new Dictionary<int, ucMapTerminal>();

        /// <summary>
        /// Current select code
        /// </summary>
        private string m_selectCode;

        public ucTerminalMapView()
        {
            InitializeComponent();

            lsvMap.Location = new Point(5, 10);
            lsvMap.Size = new Size(tabList.ControlSize.Width - 10, tabList.ControlSize.Height - 15);
            lsvMap.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            tabList.Items.Add(lsvMap);

            m_zoneLocation = new ucZoneLocation();
            //m_zoneLocation.pnlMain.ContextMenuStrip = ctmZone; 
            m_zoneLocation.Location = new Point(5, 10);
            m_zoneLocation.Size = new Size(tabList.ControlSize.Width - 10, tabList.ControlSize.Height - 15);
            m_zoneLocation.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            tabList.Items.Add(m_zoneLocation);
            tabList.SelectedIndex = 0; //초기탭
            //
            //InitData();

            MapSignal.onUpdateMapSignal += new MapSignal.UpdateMapSignalHandler(MapSignal_onUpdateMapSignal);

            //FileManager fileMgr = new FileManager();
            //string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MapEventListColumn.dat", Global.StartupPath));
            //string[] strTemp = strReadDat.Split(new char[] { ',' });
            //m_colLst = strTemp.ToList();
            //if (m_colLst.Count < 2)
                m_colLst = m_listColumn.ToList();

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION);

            btnWizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnRegTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETTERMINAL);
            btnZoneDrawing.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETDRAWING);

           
            tabBtn_list.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_LISTVIEW);
            tabBtn_img.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_IMAGEVIEW);

            //col_shortCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHORTCODE);
            //col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            //col_fileName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME);

            //col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            //col_tid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            //col_tName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALNAME);
            //col_mapCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAPCODE);
            //col_mapName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAP_NAME);
            //col_partition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            //col_account.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXCONTROL_ACCOUNT);
            //col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            //col_event.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EVENT);
            //col_qualifier.Text = MultiLanguage.GetText(MultiLanUnique.TDS_QUALIFIER);
            //col_targetID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            //col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);


            // 맵 리스트
            this.lsvMap.ClearColumns();
            ColumnHeaderEx column = new ColumnHeaderEx();
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDC_SHORTCODE); // m_ResourceManager.GetString(item);
            column.Width = 100;
            this.lsvMap.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // m_ResourceManager.GetString(item);
            column.Width = 80;
            this.lsvMap.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME); // m_ResourceManager.GetString(item);
            column.Width = 150;
            this.lsvMap.AddColumn(column);
            lsvMap.UpdateColumns();

            // 이벤트 리스트
            this.lsvEvent.ClearColumns();
            column = new ColumnHeaderEx();
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_TIME); // m_ResourceManager.GetString(item);
            column.Width = 150;
            this.lsvEvent.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID); // m_ResourceManager.GetString(item);
            column.Width = 80;
            this.lsvEvent.AddColumn(column);

            foreach (string item in m_listColumn)
            {
                if (m_colLst.Contains(item))
                {
                    column = new ColumnHeaderEx();
                    column.ColumnText = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);                    
                    column.Width = 80;
                    this.lsvEvent.AddColumn(column);
                }
                else // 포함 안됨
                {
                }
            }

            lsvEvent.UpdateColumns();

            m_zoneLocation.InitControlText();
            ucTerminalLocation1.InitControlText();
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;
            split_TopBottom.Font = font;
            split_LeftRight.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                     lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            lsvMap.Font = font;
            m_zoneLocation.InitFont(font);
            ucTerminalLocation1.InitFont(font);

            // 위치 지정
            btnZoneDrawing.Location = new Point(pnlTop.Width - btnZoneDrawing.Size.Width - 60, 20);
            btnRegTerminal.Location = new Point(btnZoneDrawing.Location.X - btnRegTerminal.Size.Width - 20, 20);
            btnWizard.Location = new Point(btnRegTerminal.Location.X - btnWizard.Size.Width - 20, 20);
        }

        public void InitData()
        { 
           

            SynchMapImage();

            SetMapItemView();

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void Destroy()
        { }
        #endregion

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            switch ((SocketManager.CMD)e.PacketHeader.Command)
            {
                case SocketManager.CMD.NOTIFY_TERMINAL_STATE:
                    {
                        Time_info ti = new Time_info();
                        DataManager.ByteToStruct(e.PacketHeader.Param3, ti);
                        DateTime dt = new DateTime(ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec);

                        int log_class = Common.HIWORD(e.PacketHeader.Param2);
                        int log_detail = Common.LOWORD(e.PacketHeader.Param2);
                        this.SafeInvoke(l => InsertEventList(dt, e.PacketHeader.TerminalID, e.PacketHeader.Param1, log_class, log_detail));
                        // 위치형상화 전달
                    }
                    break;
                case SocketManager.CMD.NOTIFY_ACU_ALARM:
                    {
                        Time_info ti = new Time_info();
                        DataManager.ByteToStruct(e.PacketHeader.Param3, ti);
                        DateTime dt = new DateTime(ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec);
                        Alarm_data alarmData = new Alarm_data();
                        DataManager.ByteToStruct(e.ExtraData, alarmData);

                        int log_class = Common.HIWORD(e.PacketHeader.Param2);
                        int log_detail = Common.LOWORD(e.PacketHeader.Param2);
                        this.SafeInvoke(l => InsertEventList(dt, e.PacketHeader.TerminalID, 0, log_class, log_detail, alarmData.Source));
                        // 위치형상화로 전달

                    }
                    break;
                default:
                    break;
            }
        }

        void MapSignal_onUpdateMapSignal(int tid, Terminal_state ts)
        {
            // Zone 상태 업데이트
            MapTerminal mapT = SystemConfig.MapTerminals.GetMapTerminal(tid);
            if (mapT == null) return;
            int nIdx = m_zoneLocation.pnlMain.Controls.IndexOfKey(mapT.MapCode);
            if (nIdx > -1)
            {
                ucMapZone mapZone = (ucMapZone)m_zoneLocation.pnlMain.Controls[nIdx];
                mapZone.UpdateZoneStatus();
            }
            
            if (m_terminalList.Count < 1 || !m_terminalList.ContainsKey(tid)) return;
            //m_terminalList[tid].UpdateTerminalStatus(ts); // 단말기 상태 업데이트
            foreach (KeyValuePair<int, ucMapTerminal> item in m_terminalList)
            {
                if (item.Key == tid)
                    item.Value.UpdateTerminalStatus(ts); // 단말기 상태 업데이트

            }          
        }

        private void btnWizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Map_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS));
                return;
            }

            WizardMapFm dlg = new WizardMapFm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                InitData();
            }
        }

        private void btnRegTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Map_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION));
                return;
            }
            RegTerminalDrawingFm regTDraw = new RegTerminalDrawingFm();
            regTDraw.onUpdate += new RegTerminalDrawingFm.UpdateDelegate(regTDraw_onUpdate);
            regTDraw.ShowDialog();
        }

        void regTDraw_onUpdate(JOB proc, string code)
        {
            SetMapItemView();
        }

        private void SynchMapImage()
        {
            SystemConfig.MapImgs = new MapImages();
            SystemConfig.MapTerminals = new MapTerminals();

            //CreateDirectoryWithFullPath(theApp.m_szMapFold);

            byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_filename = new byte[31]; byte[] l_filename = new byte[4];
            byte[] d_filesize = new byte[4]; byte[] l_filesize = new byte[4];
            byte[] d_posx = new byte[4]; byte[] l_posx = new byte[4];
            byte[] d_posy = new byte[4]; ; byte[] l_posy = new byte[4];
            byte retVal;
            // 전체 도면 Item 얻기
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("tMapImage", 4, "",
                                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                                "C_FileName", UDBClient.DefColType.COL_VCHAR, d_filename, d_filename.Length, l_filename,
                                "L_FileSize", UDBClient.DefColType.COL_LONG, d_filesize, d_filesize.Length, l_filesize);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MapImage mapimg = new MapImage();
                        string code = mapimg.Code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)).Trim();
                        string name = mapimg.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        string fileName = mapimg.FileName = Common.GetString(d_filename, 0, BitConverter.ToInt32(l_filename, 0));
                        int fileSize = mapimg.FileSize = BitConverter.ToInt32(d_filesize, 0);

                        SystemConfig.MapImgs.Add(mapimg);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    udb_log.Error("[FR:iMapDrawing] Fail to get Map Item Info(Drawing).!!!");
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
            

            MapImages mapImgs = new MapImages();
            mapImgs = SystemConfig.MapImgs;

            foreach (MapImage mapimg in mapImgs.GetMapImages())
            {
                string strQ = "";
                string strFilePath = string.Format("{0}\\MapImage\\{1}", Global.StartupPath, mapimg.FileName);

                if (false)// File.Exists(strFilePath))
                {
                    FileStream stream = new FileStream(strFilePath, FileMode.Open, FileAccess.Read);
                    Bitmap nimg = new Bitmap(stream);
                    mapimg.FileImage = nimg;
                }
                else
                {
                    byte[] d_fileData = new byte[mapimg.FileSize];
                    byte[] l_fileData = new byte[4];
                    strQ = string.Format(" where C_Code = '{0}'", mapimg.Code);
                    retVal = SocketManager.UDBClient.dbRecordRead("tMapImage", 1, strQ,
                        "B_FileData", UDBClient.DefColType.COL_LVBINARY, d_fileData, mapimg.FileSize, l_fileData);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //cf.WriteHuge(fileData, d_filesize);
                        mapimg.FileData = d_fileData;
                    }
                    else
                    {
                        udb_log.Error("[R:tMapImage] Fail to get File Data.!!!");
                    }
                }

                // 전체 도면 Item 얻기
                if (mapimg.Code != Global.NONE_DEFINED)
                {
                    strQ = string.Format(" where C_MapCode = '{0}'", mapimg.Code);
                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("iMapDrawing", 2, strQ,
                                "L_PosX", UDBClient.DefColType.COL_LONG, d_posx, d_posx.Length, l_posx,
                                "L_PosY", UDBClient.DefColType.COL_LONG, d_posy, d_posy.Length, l_posy);
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                int nPosX = BitConverter.ToInt32(d_posx, 0);
                                int nPosY = BitConverter.ToInt32(d_posy, 0);

                                mapimg.PosX = nPosX;
                                mapimg.PosY = nPosY;
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            udb_log.Error("[FR:iMapDrawing] Fail to get Map Item Info(Drawing).!!!");
                        }
                    }
                    finally
                    { SocketManager.UDBClient.dbFetchEnd(); }
                }
            }

            // 단말기 위치 가져오기
            d_code = new byte[SIZE.CODE4 + 1]; l_code = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            d_posx = new byte[4]; l_posx = new byte[4];
            d_posy = new byte[4]; l_posy = new byte[4];
            byte[] d_size = new byte[4];
            byte[] d_len = new byte[4];

            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iMapTerminal", 6, "",
                            "C_MapCode", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                            "L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                            "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                            "L_PosX", UDBClient.DefColType.COL_LONG, d_posx, d_posx.Length, l_posx,
                            "L_PosY", UDBClient.DefColType.COL_LONG, d_posy, d_posy.Length, l_posy,
                            "L_Size", UDBClient.DefColType.COL_LONG, d_size, d_size.Length, d_len
                            );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MapTerminal mapTmn = new MapTerminal();
                        string code = mapTmn.MapCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        int tid = mapTmn.TID = BitConverter.ToInt32(d_tid, 0);
                        int type = mapTmn.Type = BitConverter.ToInt32(d_type, 0);
                        int posX = mapTmn.PosX = BitConverter.ToInt32(d_posx, 0);
                        int posY = mapTmn.PosY = BitConverter.ToInt32(d_posy, 0);
                        int nSize = mapTmn.Size = BitConverter.ToInt32(d_size, 0);
                        if (SystemConfig.TerminalInfo.Contains(tid))
                        {
                            SystemConfig.MapTerminals.Add(mapTmn);
                        }
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    udb_log.Error("[FR:iMapTerminal] Fail to get Map Item Info(Terminal).!!!");
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

        }

        private void SetMapItemView()
        {
            m_zoneLocation.pnlMain.BackgroundImage = null;
            
            // 단말기 위치 초기화
            ucTerminalLocation1.pnlMain.BackgroundImage = null;
            m_terminalList.Clear();
            int nTLCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nTLCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucTerminalLocation1.pnlMain.Controls.RemoveAt(i);
            }


            m_zoneList.Clear();
            lsvMap.Items.Clear();
            foreach (MapImage item in SystemConfig.MapImgs.GetMapImages())
            {
                if (item.Code == Global.NONE_DEFINED) continue;

                ListViewItem lvi = new ListViewItem(item.Code);
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add(item.FileName);
                lsvMap.Items.Add(lvi);
            }


            int nCount = m_zoneLocation.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                if (m_zoneLocation.pnlMain.Controls[i] is ucMapZone)
                    m_zoneLocation.pnlMain.Controls.RemoveAt(i);
            }

            foreach (MapImage item in SystemConfig.MapImgs.GetMapImages())
            {
                if (item.Code == Global.NONE_DEFINED)
                {
                    m_zoneLocation.pnlMain.BackgroundImage = SystemConfig.MapImgs.GetMapImage(Global.NONE_DEFINED).FileImage;
                }
                else
                {
                    if (item.PosX != -1 && item.PosY != -1)
                    {
                        if (item.PosX > 640)
                            item.PosX = 320;
                        if (item.PosY > 480)
                            item.PosY = 240;

                        ucMapZone map = new ucMapZone(item.Code, item.Name);
                        map.UpdateZoneStatus();
                        map.Name = item.Code;
                        map.MouseClick += new MouseEventHandler(zoneMap_MouseClick);

                        int xPoint = m_zoneLocation.pnlMain.Size.Width * item.PosX / 640;
                        int yPoint = m_zoneLocation.pnlMain.Size.Height * item.PosY / 480;
                        map.Location = new Point(xPoint, yPoint);
                        map.MouseDoubleClick += new MouseEventHandler(map_MouseDoubleClick);
                        m_zoneLocation.pnlMain.Controls.Add(map);
                        m_zoneList.Add(item.Code, map);
                    }
                }
            }
        }

        public void InsertEventList(DateTime dt, int tid, int uid, int log_class, int log_detail)
        {
            InsertEventList(dt, tid, uid, log_class, log_detail, null);
        }

        public void InsertEventList(DateTime dt, int tid, int uid, int log_class, int log_detail, byte[] pszEvent)
        {
            //bool fAlarm = false;

            //bool ret = Common.CheckACUAlarmAuthority(log_class);
            //if (ret == false) return;

            /*
            switch(log_class) // 권한 체크
            {
                case 100: // ACU Alarm 이벤트 // Medical Alarm 
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.Medical == false) return; break; }
                case 110: // ACU Alarm 이벤트 // Fire Alarm
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.FireAlarms == false) return; break; }
                case 120: // ACU Alarm 이벤트 // Panic Alarm
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.PanicAlarms == false) return; break; }
                case 130: // ACU Alarm 이벤트 // Burglar Alarm
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.BurglarAlarms == false) return; break; }
                case 140: // ACU Alarm 이벤트 // General Alarm
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.GeneralAlarms == false) return; break; }
                case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.HourNonBurglary == false) return; break; }
                case 200: // ACU Alarm 이벤트 // Fire Supervisory
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.FireSupervisory == false) return; break; }
                case 300: // ACU Alarm 이벤트 // System Trouble
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.SystemTroubles == false) return; break; }
                case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.SounderRelayTroubles == false) return; break; }
                case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.SystemPeripheralTroubles == false) return; break; }
                case 350: // ACU Alarm 이벤트 // Communication Troubles
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.CommunicationTroubles == false) return; break; }
                case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.ProtectionLoop == false) return; break; }
                case 380: // ACU Alarm 이벤트 // Sensor Trouble
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.Sensor == false) return; break; }
                case 400: // ACU Alarm 이벤트 // Open/Close
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.OpenClose == false) return; break; }
                case 410: // ACU Alarm 이벤트 // Remote Access
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.RemoteAccess == false) return; break; }
                case 420: // ACU Alarm 이벤트 // Access Control
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.AccessControl == false) return; break; }
                case 500: // ACU Alarm 이벤트 // System Disable
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.SystemDisables == false) return; break; }
                case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.SounderRelayDisables == false) return; break; }
                case 530: // ACU Alarm 이벤트 // System Peripheral Disable
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.SystemPeripheralDisables == false) return; break; }
                case 550: // ACU Alarm 이벤트 // Communication Disable
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.CommunicationDisables == false) return; break; }
                case 570: // ACU Alarm 이벤트 // Bypass
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.Bypasses == false) return; break; }
                case 600: // ACU Alarm 이벤트 // Test/Misc.
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.TestMisc == false) return; break; }
                case 700:
                    { if (SystemConfig.RemoteConfig.AlarmPopup.acuAlarm.Other == false) return; break; }
             }
             */
            // 권한 있는 단말기만 처리
            string strTerminalID;
            string strTerminalName;
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null) return;

            if (lsvEvent.Items.Count > SystemConfig.RemoteConfig.General.MonitorLstMaxCnt && SystemConfig.RemoteConfig.General.MonitorLstMaxCnt > 0)
                lsvEvent.Items.RemoveAt(SystemConfig.RemoteConfig.General.MonitorLstMaxCnt);

            strTerminalName = t.Name;



            strTerminalID = tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');

            string strClass = null, strDetail = null, strRemark = null;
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
                        //strRemark = string.Format("{0} 18 {1} {2} {3} {4}", str.Remove(4), str.Remove(0, 6).Remove(1), str.Remove(0, 7).Remove(3), str.Remove(0, 10).Remove(2), str.Remove(0, 12).Remove(3));
                        strRemark = string.Format("{0} 18 {1} {2} {3} {4}", str.Substring(0, 4), str.Substring(6, 1), str.Substring(7, 3), str.Substring(10, 2), str.Substring(12, 3));
                        break;
                    }
            }


            switch (log_detail)
            {
                case 11:
                    //if (SystemConfig.RemoteConfig.AlarmPopup.Disconnect)
                    //    fAlarm = true;
                    break;
                case 15:
                    //if (SystemConfig.RemoteConfig.AlarmPopup.CoverOpen) 
                    //    fAlarm = true;
                    break;
                case 25:
                    //if (SystemConfig.RemoteConfig.AlarmPopup.DoorPick) 
                    //fAlarm = true;
                    break;
                case 26:
                    //if (SystemConfig.RemoteConfig.AlarmPopup.NotClose) 
                    //fAlarm = true;
                    break;
                case 28:
                    //if (SystemConfig.RemoteConfig.AlarmPopup.LockError) 
                    //fAlarm = true;
                    break;
                case 39:
                    //if (SystemConfig.RemoteConfig.AlarmPopup.Blacklist) 
                    //fAlarm = true;
                    break;
                case 41:
                case 42:
                case 43:
                case 44:
                case 45:
                case 46:
                    //fAlarm = true; // 무조건 알람(긴급상황)
                    break;
                case 51:
                case 52:
                case 53:
                case 54:
                case 55:
                case 56:
                case 57:
                case 58:
                    //fAlarm = true; // 무조건 알람(외부신호)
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
                //fAlarm = true;
            }

            string strEventTime = dt.ToString("yyyy-MM-dd HH:mm:ss");
            string strMapCode, strMapName;

            MapTerminal mapTerminal = SystemConfig.MapTerminals.GetMapTerminal(tid);
            if (mapTerminal == null)
            {
                strMapCode = "";
                strMapName = "";
            }
            else
            {
                strMapCode = SystemConfig.MapTerminals.GetMapTerminal(tid).MapCode;
                strMapName = SystemConfig.MapImgs.GetMapImage(strMapCode).Name;
            }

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
            lvi.SubItems.Add(strMapCode);
            lvi.SubItems.Add(strMapName);
            lvi.SubItems.Add(strPartition);
            lvi.SubItems.Add(strAccount);
            lvi.SubItems.Add(strClass);
            lvi.SubItems.Add(strDetail);
            lvi.SubItems.Add(strQualifier);
            lvi.SubItems.Add(strTargetID);
            lvi.SubItems.Add(strRemark);
            lvi.ImageIndex = nIcon;
            //m_lcevent.SetItem(0, 0, LVIF_IMAGE, NULL, nIcon, INDEXTOSTATEIMAGEMASK(nIcon), LVIS_STATEIMAGEMASK, 0);
            lsvEvent.Items.Insert(0, lvi);

        }



        void map_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ucMapZone mapZone = (ucMapZone)sender;
            m_selectCode = mapZone.Code;

            SetTerminalMap(m_selectCode);
        }


         private void lsvMap_onSelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMap.SelectedItems.Count == 0) return;

            m_selectCode = lsvMap.SelectedItems[0].SubItems[0].Text.Trim();

            if (string.IsNullOrEmpty(m_selectCode)) return;

            SetTerminalMap(m_selectCode);
        }

        private void SetTerminalMap(string strCode)
        {
            if (string.IsNullOrEmpty(strCode)) return;

            m_terminalList.Clear();

            MapImage mapimg = SystemConfig.MapImgs.GetMapImage(strCode);

            ucTerminalLocation1.pnlMain.BackgroundImage = mapimg.FileImage;
            ucTerminalLocation1.Code = strCode;

            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucTerminalLocation1.pnlMain.Controls.RemoveAt(i);
            }

            foreach (MapTerminal item in SystemConfig.MapTerminals.GetMapTerminals(strCode))
            {
                if (item.PosX > 640)
                    item.PosX = 320;
                if (item.PosY > 480)
                    item.PosY = 240;
                ucMapTerminal map = new ucMapTerminal(item.TID, SystemConfig.TerminalInfo.GetTerminal(item.TID).Name);
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(item.TID);
                //Terminal_state ts = new Terminal_state();
                //if (t.Status > 0) 
                //    ts.conn = 1;
                //ts.door = 2;
                map.UpdateTerminalStatus(t.TerminalStatus);
                map.MouseClick += new MouseEventHandler(terminalMap_MouseClick);
                //map.onUpdate += new ucMapTerminal.UpdateDelegate(map_onUpdate);
                /*
               *  최초 등록된 사이즈 640 x 480
               *  현재 이미지 사이즈가 가로 새로 200씩 늘어난 840 x 680
               *  
               *  X 좌표 구하기 x = 10
               *  640:10 = 840:x
               *  640x = 8400
               *  16x = 210
               *  x= 210/16 = 105/8
               *  
               *  Y 좌표 구하기 y = 10
               *  480:10 = 680:y
               *  480y = 6800
               *  12y = 170
               *  y = 85/6
               * 
               */
                int xPoint = ucTerminalLocation1.Size.Width * item.PosX / 640;
                int yPoint = ucTerminalLocation1.Size.Height * item.PosY / 480;
                map.Location = new Point(xPoint, yPoint);
                map.UpdateSize(item.Size);
                ucTerminalLocation1.pnlMain.Controls.Add(map);
                m_terminalList.Add(item.TID, map);
            }
        }


        //void m_terminalLocation_MouseClick(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Right)
        //    {
        //        ctmTermina.Show(new Point(Control.MousePosition.X, Control.MousePosition.Y));
        //    }
        //}

        void zoneMap_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                SetActiveZoneControl(((ucMapZone)sender).Code);
                m_zoneLocation.pnlMain.Refresh();
            }
            catch { }
        }

        void terminalMap_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                SetActiveTerminalControl(((ucMapTerminal)sender).TID);
                ucTerminalLocation1.pnlMain.Refresh();
            }
            catch { }
        }

        //private int m_nSelectTid;
        //void map_onUpdate(JOB type, int tid)
        //{
        //    if (type == JOB.CLASS_CONTROL)
        //    {
        //        m_nSelectTid = tid;
        //        ctmTerminalCotrol.Show(new Point(Control.MousePosition.X, Control.MousePosition.Y));
        //    }
        //}

        private void ctmRefresh_Click(object sender, EventArgs e)
        {
            m_zoneLocation.Size = new Size(tabList.ControlSize.Width, tabList.ControlSize.Height);
            //m_terminalLocation.ParentSize = new Size(splitContainer2.Panel2.Width, splitContainer2.Panel2.Height);
            m_zoneLocation.Location = new Point(0, 0);

            SetMapItemView();
        }

        private void ctmTerminal_Refresh_Click(object sender, EventArgs e)
        {
            ucTerminalLocation1.Location = new Point(10, 15);
            ucTerminalLocation1.Size = new Size(pnlDetailView.Width - 20, pnlDetailView.Height - 25);
            ////m_terminalLocation.ParentSize = new Size(splitContainer2.Panel2.Width, splitContainer2.Panel2.Height);
            //ucTerminalLocation1.Location = new Point(0, 0);
        }

        private void ctmTSize_20_Click(object sender, EventArgs e)
        {
            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucMapTerminal ctr = ucTerminalLocation1.pnlMain.Controls[i] as ucMapTerminal;
                if (ctr != null) ctr.UpdateSize(20);
            }
            UpdateTerminalSize(20);
        }

        private void ctmTSize_40_Click(object sender, EventArgs e)
        {
            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucMapTerminal ctr = ucTerminalLocation1.pnlMain.Controls[i] as ucMapTerminal;
                if (ctr != null) ctr.UpdateSize(40);
            }
            UpdateTerminalSize(40);
        }

        private void ctmTSize_50_Click(object sender, EventArgs e)
        {
            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucMapTerminal ctr = ucTerminalLocation1.pnlMain.Controls[i] as ucMapTerminal;
                if (ctr != null) ctr.UpdateSize(50);
            }
            UpdateTerminalSize(50);
        }

        private void ctmTSize_60_Click(object sender, EventArgs e)
        {
            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucMapTerminal ctr = ucTerminalLocation1.pnlMain.Controls[i] as ucMapTerminal;
                if (ctr != null) ctr.UpdateSize(60);
            }
            UpdateTerminalSize(60);
        }

        private void ctmTSize_80_Click(object sender, EventArgs e)
        {
            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucMapTerminal ctr = ucTerminalLocation1.pnlMain.Controls[i] as ucMapTerminal;
                if (ctr != null) ctr.UpdateSize(80);
            }
            UpdateTerminalSize(80);
        }

        private void ctmTSize_100_Click(object sender, EventArgs e)
        {
            int nCount = ucTerminalLocation1.pnlMain.Controls.Count;
            for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            {
                ucMapTerminal ctr = ucTerminalLocation1.pnlMain.Controls[i] as ucMapTerminal;
                if (ctr != null) ctr.UpdateSize(100);
            }
            UpdateTerminalSize(100);
        }

        private void UpdateTerminalSize(int size)
        {
            //byte[] d_len = new byte[4];
            string strQ = string.Format(" Where C_MapCode ='{0}'", m_selectCode);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("iMapTerminal", 1, strQ,
                "L_Size", UDBClient.DefColType.COL_LONG, size, 4);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                List<MapTerminal> mtList = SystemConfig.MapTerminals.GetMapTerminals(m_selectCode);
                foreach (MapTerminal item in mtList)
                {
                    item.Size = size;
                    SystemConfig.MapTerminals.Update(item);
                    //UpdateSize(size);    
                }
            }
        }

        private void btnZoneDrawing_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Map_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION));
                return;
            }
            RegDrawingFm regDraw = new RegDrawingFm();
            if (regDraw.ShowDialog() == DialogResult.OK)
                SetMapItemView();
        }


        private void ctmClear_Click(object sender, EventArgs e)
        {
            lsvEvent.Items.Clear();
        }

        private void SetActiveZoneControl(string key)
        {
            foreach (KeyValuePair<string, ucMapZone> item in m_zoneList)
            {
                if (item.Key == key)
                    item.Value.IsActice = true;
                else
                    item.Value.IsActice = false;
            }
        }

        private void SetActiveTerminalControl(int key)
        {
            foreach (KeyValuePair<int, ucMapTerminal> item in m_terminalList)
            {
                if (item.Key == key)
                    item.Value.IsActice = true;
                else
                    item.Value.IsActice = false;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnWizard.Location.X + btnWizard.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnWizard.Location.X + btnWizard.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnRegTerminal.Location.X + btnRegTerminal.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnRegTerminal.Location.X + btnRegTerminal.Size.Width + 11, 22, 1, 12));
            //e.Graphics.FillRectangle(oSeparationBrush, new Rectangle(btnZoneDrawing.Location.X + btnZoneDrawing.Size.Width + 10, 20, 1, 20));

            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));
        }

        private void lsvEvent_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvEvent.SelectedItems.Count < 1) return;
            SetTerminalMap(lsvEvent.SelectedItems[0].SubItems[3].Text);
        }


        private void ucTerminalMapView_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Height - pnlTop.Height);

        }

        private void ucTerminalLocation1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ctmTermina.Show(new Point(Control.MousePosition.X, Control.MousePosition.Y));
            }
        }

        // 사이즈 변경에 따른
        private void tabList_Resize(object sender, EventArgs e)
        {
            //m_zoneLocation.ParentSize = tabList.ControlSize;

            //if (m_zoneLocation.Size.Height < m_zoneLocation.ParentSize.Height || m_zoneLocation.Size.Width < m_zoneLocation.ParentSize.Width)
            //    m_zoneLocation.Size = m_zoneLocation.ParentSize;

        }

        private void pnlDetailView_Resize(object sender, EventArgs e)
        {
            ucTerminalLocation1.ParentSize = new Size(pnlDetailView.Width - 20, pnlDetailView.Height - 20);// pnlDetailView.Size;

            //if (ucTerminalLocation1.Size.Height < pnlDetailView.Size.Height || ucTerminalLocation1.Size.Width < pnlDetailView.Size.Width)                
            //    ucTerminalLocation1.Size = new Size(pnlDetailView.Width - 20, pnlDetailView.Height - 25);
            ucTerminalLocation1.Location = new Point(10, 15);
            ucTerminalLocation1.Size = new Size(pnlDetailView.Width - 20, pnlDetailView.Height - 25);

        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

       



        //






    }

    public static class MapSignal
    {
        public delegate void UpdateMapSignalHandler(int tid, Terminal_state ts);
        public static event UpdateMapSignalHandler onUpdateMapSignal;

        public static void UpdateMapSignal(int tid, Terminal_state ts)
        {
            if (onUpdateMapSignal != null)
            {
                onUpdateMapSignal(tid, ts);
            }
        }
    }
}
