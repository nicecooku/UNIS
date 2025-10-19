using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common.file_IO;
using unis.datamodel;
using unis.socket.client;
using unis.socket;
using unis.common;
using unis.controls;

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalView : UserControl, IBasicStyle
    {
        public delegate void UpdateTerminalHandler(JOB job, int tid, string name);
        public event UpdateTerminalHandler onUpdateTerminal;

        private LogManager log = new common.LogManager(LogType.Manager);

        //string[] m_listColumn = { "TDS_NAME", "TDS_BRANCH", "TDC_INSTALL_TYPE", "TDS_FUNCTION", "TDS_ZONE_ENTER", "TDS_ZONE_EXIT", "TDC_REMOTE_CONTROL", "TDS_LOCATION", "TDS_IPADDRESS", "TDS_MACADDR", "TDS_VERSION", "TDS_TIMEZONE", "TDC_TYPE" };
        const string m_listColumn = "TDS_NAME/120/true,TDS_BRANCH/100/true,TDC_INSTALL_TYPE/100/true,TDS_FUNCTION/80/true,TDS_ZONE_ENTER/80/true,TDS_ZONE_EXIT/120/true,TDC_REMOTE_CONTROL/120/true,TDS_LOCATION/120/true,TDS_IPADDRESS/155/true,TDS_MACADDR/120/true,TDS_VERSION/155/true,TDS_TIMEZONE/120/true,TDC_TYPE/120/true";
        ColumnInfos m_colLst;

        enum TNL : int
        {
            ID = 1,
            NAME,
            OFFICE,
            INSTALL,
            FUNCTION,
            AREAIN,
            AREAOUT,
            REMOTE,
            PLACE,
            IPADDR,
            MACADDR,
            VERSION,
            TIMEZONE,
            TYPE
        };

        ContextPopup m_lstMenu;
        ucListMenuPopup ctmPopup;

        public ucTerminalView()
        {
            InitializeComponent();

            m_colLst = new ColumnInfos();
            FileManager fileMgr = new FileManager();
            string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\TerminalListColumn.dat", Global.StartupPath));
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

            //lsvTerminal.SortList = true;
            
            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

            // context menu
            ctmPopup = new ucListMenuPopup();
            ctmPopup.onClick += ctmPopup_onClick;
            m_lstMenu = new ContextPopup(ctmPopup);
            //m_lstMenu.Resizable = true;


        }

        #region IBasicStyle 멤버
        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL);

            //btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL);
            //btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL);
            //btnFirmware.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPGRADE_FIRMWARE);
            //btnSetOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL);
            //btnSetAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_ADMIN);
            //btnSendUserFileToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_USERFILE_DOWNLOAD);

            // 기능변경
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSetColumns.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            btnRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);

            //mnuRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            //mnuSetColumn.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            //mnuPrintMenu.Text = MultiLanguage.GetText(MultiLanUnique.TDM_PRINT);
            //mnuPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDM_PRINT);

            int cCount = 0;

            this.lsvTerminal.ClearColumns();

            ColumnHeaderEx column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            column.Width = 25;
            this.lsvTerminal.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // m_ResourceManager.GetString(item);
            column.Width = 80;
            this.lsvTerminal.AddColumn(column);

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
                    this.lsvTerminal.AddColumn(column);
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
            lsvTerminal.UpdateColumns();
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);
            btnAdd.Font = font;
            btnDelete.Font = font;
            btnFirmware.Font = font;
            btnSetOption.Font = font;
            btnSetAdmin.Font = font;
#if !_UNIS_BASIC
            btnSendUserFileToTerminal.Font = font;
#endif
            ctmPopup.Font = font;

            pophelpCtrl.TextFontName = font.Name;

            // 위치 지정
#if _UNIS_BASIC
            btnSetAdmin.Location = new Point(pnlTop.Width - btnSetAdmin.Size.Width - 60, 20);
#else
            
#endif
            btnSave.Location = new Point(pnlTop.Width - btnSave.Size.Width - 60, 20);
            btnRefresh.Location = new Point(btnSave.Location.X - btnRefresh.Size.Width - 20, 20);
            btnSetColumns.Location = new Point(btnRefresh.Location.X - btnSetColumns.Size.Width - 20, 20);
            btnFind.Location = new Point(btnSetColumns.Location.X - btnFind.Size.Width - 20, 20);
           
            pnlTop.Invalidate();
        }

        public void InitData()
        {
            this.SafeInvoke(l =>
            {

                // 단말기 관리권한이 있고 사업장 관리자 이상만 처리가능함.
                if (!SystemConfig.LogonInfo.auth.TerminalMgr) return;
                lsvTerminal.ClearItems();

                if (SystemConfig.m_mapTerminalDVRInfo == null)
                    SystemConfig.m_mapTerminalDVRInfo = new Dictionary<int, Terminal_DvrInfo>();
                SystemConfig.m_mapTerminalDVRInfo.Clear();

                lsvTerminal.BeginUpdate();
                List<Terminal> tList = SystemConfig.TerminalInfo.GetTerminals();
                //foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                for (int nidx = tList.Count - 1; nidx >= 0; nidx--)
                {
                    Terminal t = tList[nidx];
                    if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                    {
                        if (SystemConfig.LogonInfo.cOffice != t.Office && t.Office != Global.NONE_DEFINED) continue;
                    }
                    else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                        continue;

                    AddTerminalToList(t);

#if !_UNIS_BASIC
                    //DVR
                    Terminal_DvrInfo pInfo = new Terminal_DvrInfo();
                    pInfo.dvrID = t.DVRID;
                    pInfo.chnl[0] = t.DVRChannel1;
                    pInfo.chnl[1] = t.DVRChannel2;
                    SystemConfig.m_mapTerminalDVRInfo.Add(t.ID, pInfo);
#endif

                }
                lsvTerminal.EndUpdate();

                lsvTerminal.SortColumn(1, true);


                pophelpCtrl.TitleText = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_INFO);// "Employee List";
                pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGTERMINALLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvTerminal.Items.Count);

#if _UNIS_BASIC
            btnSendUserFileToTerminal.Hide();
#endif

                m_lstMenu.Hide();

                if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                    btnShwoSlideMenu.Visible = true;
                else
                    btnShwoSlideMenu.Visible = false;
            });

            return;

            #region 직접 DB에서 조회
            //SystemConfig.TerminalInfo = new Terminals();
            //lsvTerminal.ClearItems();


            //byte[] d_id = new byte[4];
            //byte[] d_name = new byte[SIZE.NAME + 1];
            //byte[] d_install = new byte[4];
            //byte[] d_fnwork = new byte[4];
            //byte[] d_fnmeal = new byte[4];
            //byte[] d_fnschool = new byte[4];
            //byte[] d_version = new byte[SIZE.VERSION + 1];
            //byte[] d_office = new byte[SIZE.OFFICE_CODE + 1];
            //byte[] d_place = new byte[SIZE.PLACE + 1];
            //byte[] d_ipaddr = new byte[SIZE.IPADDR + 1];
            //byte[] d_passback = new byte[4];
            //byte[] d_areain = new byte[SIZE.CODE4 + 1];
            //byte[] d_areaout = new byte[SIZE.CODE4 + 1];
            //byte[] d_remote = new byte[4];
            //byte[] d_tzUseFlag = new byte[4];
            //byte[] d_tzBias = new byte[4];
            //byte[] d_tzIndex = new byte[4];
            //byte[] d_tzKeyName = new byte[128];
            //byte[] d_type = new byte[4];
            //byte[] d_MacAddr = new byte[SIZE.MAC_ADDR + 1];
            //byte[] d_regDate = new byte[SIZE.DATETIME + 1];
            //byte[] d_remark = new byte[SIZE.REMARK + 1];
            //byte[] d_softPassback = new byte[4];

            //byte[] l_id = new byte[4];
            //byte[] l_name = new byte[4];
            //byte[] l_install = new byte[4];
            //byte[] l_fnwork = new byte[4];
            //byte[] l_fnmeal = new byte[4];
            //byte[] l_fnschool = new byte[4];
            //byte[] l_version = new byte[4];
            //byte[] l_office = new byte[4];
            //byte[] l_place = new byte[4];
            //byte[] l_ipaddr = new byte[4];
            //byte[] l_passback = new byte[4];
            //byte[] l_areain = new byte[4];
            //byte[] l_areaout = new byte[4];
            //byte[] l_remote = new byte[4];
            //byte[] l_tzUseFlag = new byte[4];
            //byte[] l_tzBias = new byte[4];
            //byte[] l_tzIndex = new byte[4];
            //byte[] l_tzKeyName = new byte[4];
            //byte[] l_type = new byte[4];
            //byte[] l_macaddr = new byte[4];
            //byte[] l_regDate = new byte[4];
            //byte[] l_remark = new byte[4];
            //byte[] l_softPassback = new byte[4];

            //string str;
            //if (SystemConfig.LogonInfo.auth.mgrScope == 2) //전체
            //    str = "order by l_id"; // 조건 없음
            //else //사업장 ==> 소속 사업장 단말기만 가능
            //    str = string.Format("where C_Office = '{0}' or C_Office = '{1}' order by l_id", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);


            //byte retVal = SocketManager.UDBClient.dbFetchRead("tTerminal", 23, "",
            //    "L_Id", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
            //    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            //    "L_FnWork", UDBClient.DefColType.COL_LONG, d_fnwork, d_fnwork.Length, l_fnwork,
            //    "L_FnMeal", UDBClient.DefColType.COL_LONG, d_fnmeal, d_fnmeal.Length, l_fnmeal,
            //    "L_FnSchool", UDBClient.DefColType.COL_LONG, d_fnschool, d_fnschool.Length, l_fnschool,
            //    "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
            //    "C_Place", UDBClient.DefColType.COL_VCHAR, d_place, d_place.Length, l_place,
            //    "C_RegDate", UDBClient.DefColType.COL_CHAR, d_regDate, d_regDate.Length, l_regDate,
            //    //"C_CommType", UDBClient.DefColType.COL_VCHAR, d_commType, d_commType, l_commType,
            //    "C_IPAddr", UDBClient.DefColType.COL_VCHAR, d_ipaddr, d_ipaddr.Length, l_ipaddr,
            //    //"L_IPPort", UDBClient.DefColType.COL_LONG, d_ipPort, d_ipPort, l_ipPort,
            //    //"L_ComPort", UDBClient.DefColType.COL_LONG, d_comPort, d_comPort, l_comPort,                
            //    "L_InstallType", UDBClient.DefColType.COL_LONG, d_install, d_install.Length, l_install,
            //    "C_Version", UDBClient.DefColType.COL_VCHAR, d_version, d_version.Length, l_version,
            //    "L_Passback", UDBClient.DefColType.COL_LONG, d_passback, d_passback.Length, l_passback,
            //    "C_AreaIn", UDBClient.DefColType.COL_CHAR, d_areain, d_areain.Length, l_areain,
            //    "C_AreaOut", UDBClient.DefColType.COL_CHAR, d_areaout, d_areaout.Length, l_areaout,
            //    "L_RemoteCtrl", UDBClient.DefColType.COL_LONG, d_remote, d_remote.Length, l_remote,
            //    "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark,
            //    "L_SoftPassback", UDBClient.DefColType.COL_LONG, d_softPassback, d_softPassback.Length, l_softPassback,
            //    "L_tzUseFlag", UDBClient.DefColType.COL_LONG, d_tzUseFlag, 4, l_tzUseFlag,
            //    "L_tzBias", UDBClient.DefColType.COL_LONG, d_tzBias, d_tzBias.Length, l_tzBias,
            //    "L_tzIndex", UDBClient.DefColType.COL_LONG, d_tzIndex, d_tzIndex.Length, l_tzIndex,
            //    "C_tzKeyName", UDBClient.DefColType.COL_VCHAR, d_tzKeyName, d_tzKeyName.Length, l_tzKeyName,
            //    "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            //    "C_MacAddr", UDBClient.DefColType.COL_CHAR, d_MacAddr, d_MacAddr.Length, l_macaddr
            //    );

            //while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbFetchGet();
            //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        Terminal t = new Terminal();
            //        t.ID = BitConverter.ToInt32(d_id, 0);
            //        t.Name = Common.GetString(d_name, 0, (int)BitConverter.ToInt32(l_name, 0));
            //        t.InstallType = BitConverter.ToInt32(d_install, 0);
            //        t.FnWork = BitConverter.ToInt32(d_fnwork, 0);
            //        t.FnMeal = BitConverter.ToInt32(d_fnmeal, 0);
            //        t.FnSchool = BitConverter.ToInt32(d_fnschool, 0);
            //        t.Version = Common.GetString(d_version, 0, BitConverter.ToInt32(l_version, 0));
            //        t.Office = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
            //        t.Place = Common.GetString(d_place, 0, BitConverter.ToInt32(l_place, 0));
            //        t.IPAddr = Common.GetString(d_ipaddr, 0, BitConverter.ToInt32(l_ipaddr, 0));
            //        t.passback = BitConverter.ToInt32(d_passback, 0);
            //        t.AreaIn = Common.GetString(d_areain, 0, BitConverter.ToInt32(l_areain, 0));
            //        t.AreaOut = Common.GetString(d_areaout, 0, BitConverter.ToInt32(l_areaout, 0));
            //        t.RemoteCtrl = BitConverter.ToInt32(d_remote, 0);
            //        t.tzUseFlag = BitConverter.ToInt32(d_tzUseFlag, 0);
            //        t.tzBias = BitConverter.ToInt32(d_tzBias, 0);
            //        t.tzIndex = BitConverter.ToInt32(d_tzIndex, 0);
            //        t.tzKeyName = Common.GetString(d_tzKeyName, 0, BitConverter.ToInt32(l_tzKeyName, 0));
            //        t.Type = BitConverter.ToInt32(d_type, 0);
            //        t.MacAddr = Common.GetString(d_MacAddr, 0, BitConverter.ToInt32(l_macaddr, 0));
            //        t.RegDate = Common.GetString(d_regDate, 0, BitConverter.ToInt32(l_regDate, 0));
            //        t.Remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
            //        t.SoftPassback = BitConverter.ToInt32(d_softPassback, 0);
            //        SystemConfig.TerminalInfo.Add(t);
            //    }
            //}
            //SocketManager.UDBClient.dbFetchEnd();
            #endregion


        }

        public void Destroy()
        { }
        #endregion


        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;
            //if (ph.Command == (byte)unis.socket.SocketManager.CMD.BROADCAST_SYNCH_DATA)
            //{
            //    if (ph.ClientID == SystemConfig.CID) return; // 본인 것 제외


            //}
            // else 
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.REQUEST_FWVERSION)
            {
                int nItem = -1;
                this.SafeInvoke(l => nItem = GetListItemWithID(ph.TerminalID));
                if (nItem >= 0)
                {
                    string strVer = Common.GetString(e.ExtraData, 0, ph.ExtraDataLen);
                    this.SafeInvoke(l => lsvTerminal.Items[nItem].SubItems[(int)TNL.VERSION].Text = strVer);
                    Terminal t = SystemConfig.TerminalInfo.GetTerminal(ph.TerminalID);
                    SystemConfig.TerminalInfo.Update(t);
                }
            }
            else if (e.PacketHeader.Command == (byte)SocketManager.CMD.NOTIFY_LOGON)
            {
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                this.SafeInvoke(l => ModifyTerminalToList(t));
            }
        }

        private void RefreshData()
        {
            SystemConfig.TerminalInfo.Clear();
            DBFunction dbFunc = new DBFunction();
            SystemConfig.TerminalInfo = dbFunc.GetTerminals();
        }

        public void UpdateIDLen()
        {
            int nCount = lsvTerminal.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                int nId = Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text);
                lsvTerminal.Items[i].SubItems[1].Text = nId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            }
        }

        public void AddTerminalToList(Terminal t)
        {
            if (GetListItemWithID(t.ID) >= 0) return;

            string strTemp = null;
            ListViewItem lvi = new ListViewItem();
            lvi.Name = t.ID.ToString();
            lvi.SubItems.Add(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
            if (m_colLst.Visible("TDS_NAME"))
                lvi.SubItems.Add(t.Name);
            if (m_colLst.Visible("TDS_BRANCH"))
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office));
            if (m_colLst.Visible("TDC_INSTALL_TYPE"))
            {
                if (t.InstallType == 0)
                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FIXED));
                else
                    lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_PORTABLE));
            }

            strTemp = "";
            if (m_colLst.Visible("TDS_FUNCTION"))
            {
                if (t.FnWork == 1)
                    strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE);
                if (t.FnMeal == 1)
                {
                    if (strTemp.Length > 0)
                        strTemp += "," + MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
                    else
                        strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
                }
                if (t.FnSchool == 1)
                {
                    if (strTemp.Length > 0)
                        strTemp += "," + MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
                    else
                        strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
                }
                lvi.SubItems.Add(strTemp);
            }
            if (m_colLst.Visible("TDS_ZONE_ENTER"))
                lvi.SubItems.Add(t.AreaIn);
            if (m_colLst.Visible("TDS_ZONE_EXIT"))
                lvi.SubItems.Add(t.AreaOut);

            if (m_colLst.Visible("TDC_REMOTE_CONTROL"))
            {
                if (t.passback == 1) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK1);
                else if (t.passback == 2) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK2);
                else strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
                strTemp = t.RemoteCtrl.ToString();
                lvi.SubItems.Add(strTemp);
            }
            //lvi.SubItems.Add(t.RemoteCtrl);
            if (m_colLst.Visible("TDS_LOCATION"))
                lvi.SubItems.Add(t.Place);
            if (m_colLst.Visible("TDS_IPADDRESS"))
                lvi.SubItems.Add(t.IPAddr);
            if (m_colLst.Visible("TDS_MACADDR"))
                lvi.SubItems.Add(t.MacAddr);
            if (m_colLst.Visible("TDS_VERSION"))
                lvi.SubItems.Add(t.Version);
            //if (t.Version.Length > 6)
            //{
            //    strTemp = t.Version.Remove(6);
            //    if (strTemp == "AC1000")
            //        lvi.ImageKey = strTemp + ".bmp";
            //    else if (strTemp == "AC5000")
            //        lvi.ImageKey = strTemp + ".bmp";
            //    else if (strTemp == "AC6000")
            //        lvi.ImageKey = strTemp + ".bmp";
            //}
            if (m_colLst.Visible("TDS_TIMEZONE"))
            {
                TimeZoneInfo tzi;
                try
                {
                    if (string.IsNullOrEmpty(t.tzKeyName))
                        tzi = TimeZoneInfo.Local;
                    else
                        tzi = TimeZoneInfo.FindSystemTimeZoneById(t.tzKeyName);
                }
                catch { tzi = TimeZoneInfo.Local; }
                lvi.SubItems.Add(tzi.DisplayName);
            }

            if (m_colLst.Visible("TDC_TYPE"))
            {
                if (t.Type == (int)TerminalType.NORMAL) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL);
                else if (t.Type == (int)TerminalType.MCP040) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_CONTROLLER);
                else if (t.Type == (int)TerminalType.DUMMY) strTemp = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                lvi.SubItems.Add(strTemp);
            }

            //lsvTerminal.Items.Add(lvi);
            lsvTerminal.InsertItem(0, lvi);


            pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGTERMINALLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvTerminal.Items.Count);
        }


        void ctmPopup_onClick(ClickType type)
        {
            m_lstMenu.Hide();

            if (type == ClickType.Refresh)
            {
                RefreshData();
                InitData();
            }
            else if (type == ClickType.SetColumns)
            {
                SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Terminal);
                if (setColumn.ShowDialog(this) == DialogResult.OK)
                {
                    FileManager fileMgr = new FileManager();
                    string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\TerminalListColumn.dat", Global.StartupPath));
                    if (!string.IsNullOrEmpty(strReadDat))
                    {
                        string[] strTemp = strReadDat.Split(new char[] { ',' });
                        m_colLst.Set(strReadDat.Split(','));
                    }

                    InitControlText();
                    InitData();
                }
            }
            else if (type == ClickType.Find)
            {
                FindTerminalFm dlg = new FindTerminalFm();
                dlg.onFind += new FindTerminalFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick += dlg_onDoubleClick;
                dlg.ShowDialog(this);
                dlg.onFind -= new FindTerminalFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick -= dlg_onDoubleClick;
            }
            //else if (type == ClickType.Print)
            //{
            //    m_lstMenu.Hide(); // 프린트 다이얼로그 나오기 전에 숨김
            //    lsvTerminal.Print("Terminal LIst");
            //}
            else if (type == ClickType.Save)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv) |*.csv";
                sfd.FileName = string.Format("TerminalViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
                if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                    return;
                }

                WaitDialog.Show(true);
                WaitDialog.Message(Global.strProcessing);

                lsvTerminal.SaveTextFile(sfd.FileName, 1, true);
                WaitDialog.Close();
            }
        }



        private void mnuRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
            InitData();
        }

        private void mnuSetColumn_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Terminal);
            if (setColumn.ShowDialog(this) == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\TerminalListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(strReadDat))
                {
                    string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));
                }

                InitControlText();
                InitData();
            }
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvTerminal.Preview("Terminal List");
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvTerminal.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvTerminal.Print("Terminal LIst");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_add)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL));
                return;
            }

#if _UNIS_BASIC
            InfoTerminalFm_Basic dlg = new InfoTerminalFm_Basic(JOB.PROC_INSERT);
            dlg.onUpdate += new InfoTerminalFm_Basic.UpdateDelegate(itf_onUpdate);
#else
            InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_INSERT);
            dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(itf_onUpdate);
#endif
            dlg.ShowDialog(this);
        }

        private void lsvTerminal_MouseClick(object sender, MouseEventArgs e)
        {
            //if (e.Button == System.Windows.Forms.MouseButtons.Right)
            //    m_lstMenu.Show(lsvTerminal);
        }

        private void lsvTerminal_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_mod)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MOD_TERMINAL));
                return;
            }

            if (lsvTerminal.SelectedItems.Count < 1) return;
            int tid = Convert.ToInt32(lsvTerminal.SelectedItems[0].SubItems[1].Text);
            if (tid < 1) return;

#if _UNIS_BASIC
            InfoTerminalFm_Basic dlg = new InfoTerminalFm_Basic(JOB.PROC_MODIFY);
            dlg.onUpdate += new InfoTerminalFm_Basic.UpdateDelegate(itf_onUpdate);
#else
            InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_MODIFY);
            dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(itf_onUpdate);
#endif
            dlg.TID = tid;
            dlg.ShowDialog(this);
        }

        void itf_onUpdate(JOB type, int tid)
        {
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null) return;

            onUpdateTerminal(type, tid, t.Name);
            if (type == JOB.PROC_INSERT)
            {
                AddTerminalToList(t);
            }
            else if (type == JOB.PROC_MODIFY)
            {
                this.SafeInvoke(l => ModifyTerminalToList(t));
            }
        }

        public void ModifyTerminalToList(Terminal t)
        {
            if (t == null) return;

            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                int nIdx = 1;
                if (lsvTerminal.Items[i].SubItems[nIdx++].Text == t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'))
                {
                    if (m_colLst.Visible("TDS_NAME"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.Name;
                    if (m_colLst.Visible("TDS_BRANCH"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = (Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office));
                    if (m_colLst.Visible("TDC_INSTALL_TYPE"))
                    {
                        if (t.InstallType == 0)
                            lsvTerminal.Items[i].SubItems[nIdx++].Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIXED);
                        else
                            lsvTerminal.Items[i].SubItems[nIdx++].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PORTABLE);
                    }
                    string strTemp = "";
                    if (m_colLst.Visible("TDS_FUNCTION"))
                    {
                        if (t.FnWork == 1)
                            strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE);
                        if (t.FnMeal == 1)
                        {
                            if (strTemp.Length > 0) strTemp += "," + MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
                            else
                                strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
                        }
                        if (t.FnSchool == 1)
                        {
                            if (strTemp.Length > 0) strTemp += "," + MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
                            else
                                strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
                        }
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = strTemp;
                    }
                    if (m_colLst.Visible("TDS_ZONE_ENTER"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.AreaIn;
                    if (m_colLst.Visible("TDS_ZONE_EXIT"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.AreaOut;
                    if (m_colLst.Visible("TDC_REMOTE_CONTROL"))
                    {
                        if (t.passback == 1) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK1);
                        else if (t.passback == 2) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK2);
                        else strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
                        strTemp = t.RemoteCtrl.ToString();
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = strTemp;
                    }
                    //lvi.SubItems.Add(t.RemoteCtrl);
                    if (m_colLst.Visible("TDS_LOCATION"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.Place;
                    if (m_colLst.Visible("TDS_IPADDRESS"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.IPAddr;
                    if (m_colLst.Visible("TDS_MACADDR"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.MacAddr;
                    if (m_colLst.Visible("TDS_VERSION"))
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = t.Version;

                    if (m_colLst.Visible("TDS_TIMEZONE"))
                    {
                        if (string.IsNullOrEmpty(t.tzKeyName))
                        {
                            TimeZoneInfo tzinfo = TimeZoneInfo.Local;
                            t.tzKeyName = tzinfo.Id;
                        }
                        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(t.tzKeyName);
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = (tzi.DisplayName);
                    }
                    if (m_colLst.Visible("TDC_TYPE"))
                    {
                        if (t.Type == 0) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL);
                        else if (t.Type == 2) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_CONTROLLER);
                        else if (t.Type == 3) strTemp = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                        lsvTerminal.Items[i].SubItems[nIdx++].Text = strTemp;
                    }
                    break;
                }
            }
        }

        public void ModifyViewItemWithCode(JOB job, MultiLanUnique col, string code, string name)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                int colIndex = 1;

                if (m_colLst.Visible("TDS_NAME"))
                {
                    colIndex++;
                }
                if (m_colLst.Visible("TDS_BRANCH"))
                {
                    colIndex++;
                    if (col == MultiLanUnique.TDS_BRANCH && code == Common.GetCode(lsvTerminal.Items[i].SubItems[colIndex].Text))
                    {
                        if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                            lsvTerminal.Items[i].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                        else if (job == JOB.PROC_DELETE)
                            lsvTerminal.Items[i].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        continue;
                    }

                }
            }
        }

        //public void ModifyTerminalToList(Terminal t)
        //{
        //    for (int i = 0; i < lsvTerminal.Items.Count; i++)
        //    {
        //        if (lsvTerminal.Items[i].SubItems[(int)TNL.ID].Text == t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'))
        //        {
        //            if (m_colLst.Visible("TDS_NAME"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.NAME].Text = t.Name;
        //            if (m_colLst.Visible("TDS_BRANCH"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.OFFICE].Text = (Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office));
        //            if (m_colLst.Visible("TDC_INSTALL_TYPE"))
        //            {
        //                if (t.InstallType == 0)
        //                    lsvTerminal.Items[i].SubItems[(int)TNL.INSTALL].Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIXED);
        //                else
        //                    lsvTerminal.Items[i].SubItems[(int)TNL.INSTALL].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PORTABLE);
        //            }
        //            string strTemp = "";
        //            if (m_colLst.Visible("TDS_FUNCTION"))
        //            {
        //                if (t.FnWork == 1)
        //                    strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE);
        //                if (t.FnMeal == 1)
        //                {
        //                    if (strTemp.Length > 0) strTemp += "," + MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
        //                    else
        //                        strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
        //                }
        //                if (t.FnSchool == 1)
        //                {
        //                    if (strTemp.Length > 0) strTemp += "," + MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
        //                    else
        //                        strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);
        //                }
        //                lsvTerminal.Items[i].SubItems[(int)TNL.FUNCTION].Text = strTemp;
        //            }
        //            if (m_colLst.Visible("TDS_ZONE_ENTER"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.AREAIN].Text = t.AreaIn;
        //            if (m_colLst.Visible("TDS_ZONE_EXIT"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.AREAOUT].Text = t.AreaOut;
        //            if (m_colLst.Visible("TDC_REMOTE_CONTROL"))
        //            {
        //                if (t.passback == 1) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK1);
        //                else if (t.passback == 2) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK2);
        //                else strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
        //                strTemp = t.RemoteCtrl.ToString();
        //                lsvTerminal.Items[i].SubItems[(int)TNL.REMOTE].Text = strTemp;
        //            }
        //            //lvi.SubItems.Add(t.RemoteCtrl);
        //            if (m_colLst.Visible("TDS_LOCATION"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.PLACE].Text = t.Place;
        //            if (m_colLst.Visible("TDS_IPADDRESS"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.IPADDR].Text = t.IPAddr;
        //            if (m_colLst.Visible("TDS_MACADDR"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.MACADDR].Text = t.MacAddr;
        //            if (m_colLst.Visible("TDS_VERSION"))
        //                lsvTerminal.Items[i].SubItems[(int)TNL.VERSION].Text = t.Version;

        //            if (m_colLst.Visible("TDS_TIMEZONE"))
        //            {
        //                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(t.tzKeyName);
        //                lsvTerminal.Items[i].SubItems[(int)TNL.TIMEZONE].Text = (tzi.DisplayName);
        //            }
        //            if (m_colLst.Visible("TDC_TYPE"))
        //            {
        //                if (t.Type == 0) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL);
        //                else if (t.Type == 2) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_CONTROLLER);
        //                else if (t.Type == 3) strTemp = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
        //                lsvTerminal.Items[i].SubItems[(int)TNL.TYPE].Text = strTemp;
        //            }
        //            break;
        //        }
        //    }
        //}

        public void ModifyTerminalToList(int tId, string tName, string strIP, string ver, string macAddr)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].SubItems[(int)TNL.ID].Text == tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'))
                {
                    int nIdx;
                    if (m_colLst.Visible("TDS_NAME") && !string.IsNullOrEmpty(tName))
                    {
                        nIdx = m_colLst.IndexOf("TDS_NAME");
                        lsvTerminal.Items[i].SubItems[nIdx].Text = tName;
                    }
                    if (m_colLst.Visible("TDS_IPADDRESS") && !string.IsNullOrEmpty(strIP))
                    {
                        nIdx = m_colLst.IndexOf("TDS_IPADDRESS");
                        lsvTerminal.Items[i].SubItems[nIdx + 2].Text = strIP;
                    }
                    if (m_colLst.Visible("TDS_MACADDR") && !string.IsNullOrEmpty(macAddr))
                    {
                        nIdx = m_colLst.IndexOf("TDS_MACADDR");
                        lsvTerminal.Items[i].SubItems[nIdx + 2].Text = macAddr;
                    }
                    if (m_colLst.Visible("TDS_VERSION") && !string.IsNullOrEmpty(macAddr))
                    {
                        nIdx = m_colLst.IndexOf("TDS_VERSION");
                        lsvTerminal.Items[i].SubItems[nIdx + 2].Text = macAddr;
                    }
                    break;
                }
            }
        }

        public bool DeleteTerminalToList(int tid)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].SubItems[(int)TNL.ID].Text == tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'))
                {
                    lsvTerminal.Items.RemoveAt(i);
                    onUpdateTerminal(JOB.PROC_DELETE, tid, "");
                    pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGTERMINALLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvTerminal.Items.Count);
                    return true;
                }
            }

            return false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_del)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL));
                return;
            }

            CodeNames cns = new CodeNames();
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].Checked)
                    cns.Add(lsvTerminal.Items[i].SubItems[1].Text, "");
            }

            DeleteConfirmFm dletefm = new DeleteConfirmFm(MainClassType.Terminal, cns);
            dletefm.onDelete += new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
            dletefm.ShowDialog(this);
        }

        void dletefm_onDelete(int id, bool isSucces)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text) == id && isSucces)
                {
                    lsvTerminal.Items[i].Remove();
                    break;
                }

            }
            onUpdateTerminal(JOB.PROC_DELETE, id, "");
            //DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
            pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGTERMINALLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvTerminal.Items.Count);
        }

        private void btnFirmware_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_upgrade)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_UPGRADE_FIRMWARE));
                return;
            }

            try
            {
                OpenFileDialog openFileDlg = new OpenFileDialog();
                openFileDlg.RestoreDirectory = true;
                //openFileDlg.InitialDirectory = @"C:\";
                openFileDlg.Filter = "bin file(*.bin)|*.bin|All File(*.*)|*.*";
                openFileDlg.FilterIndex = 2;
                openFileDlg.Multiselect = false;
                openFileDlg.RestoreDirectory = true;
                if (openFileDlg.ShowDialog(this) == DialogResult.OK)
                {
                    FirmwareUpgradeFm fu = new FirmwareUpgradeFm(openFileDlg.FileName);
                    fu.ShowDialog(this);

                }
            }
            catch (Exception ex)
            { MessageBoxEx.Show(ex.Message); }

            
        }

        private void btnSetAdmin_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_admin)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_ADMIN));
                return;
            }

            SetAdminTerminalFm dlg = new SetAdminTerminalFm();
            dlg.ShowDialog(this);
            
        }

        private void btnSendUserFileToTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_sendfile)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_USERFILE_DOWNLOAD));
                return;
            }
            SendUserFileToTerminalFm dlg = new SendUserFileToTerminalFm();
            dlg.ShowDialog(this);

        }

        private int GetListItemWithID(int tid)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].SubItems[(int)TNL.ID].Text == tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'))
                    return i;
            }
            return -1;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnSetOption_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_option)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL));
                return;
            }

            int nTerminalID = -1;
            if (lsvTerminal.SelectedItems.Count > 0)
            {
                nTerminalID = Convert.ToInt32(lsvTerminal.SelectedItems[0].SubItems[1].Text);

                Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTerminalID);
                if (t.Type == (int)TerminalType.MCP040)
                {
                    SetTerminalMCPOptionFm mcpDlg = new SetTerminalMCPOptionFm();
                    if (lsvTerminal.SelectedItems.Count > 0)
                        mcpDlg.m_selectTerminal = lsvTerminal.SelectedItems[0].SubItems[1].Text;
                    mcpDlg.ShowDialog(this);
                    return;
                }


            }

            SetTerminalOptionFm dlg = new SetTerminalOptionFm();
            if (lsvTerminal.SelectedItems.Count > 0)
                dlg.m_selectTerminal = lsvTerminal.SelectedItems[0].SubItems[1].Text;
            dlg.ShowDialog(this);

        }

        void dlg_onFind(int id)
        {
            int idx = lsvTerminal.Items.IndexOfKey(id.ToString());
            if (idx > -1)
            {
                lsvTerminal.SelectedItems.Clear();
                lsvTerminal.Items[idx].EnsureVisible();
                lsvTerminal.Items[idx].Selected = true;
                lsvTerminal.Items[idx].Focused = true;
                //lsvTerminal.Items[idx].Checked = true;
            }
        }

        void dlg_onDoubleClick(int tid)
        {
            if (lsvTerminal.Items.IndexOfKey(tid.ToString()) < 0) return;
            if (tid < 1) return;

#if _UNIS_BASIC
            InfoTerminalFm_Basic dlg = new InfoTerminalFm_Basic(JOB.PROC_MODIFY);
            dlg.onUpdate += new InfoTerminalFm_Basic.UpdateDelegate(itf_onUpdate);
#else
            InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_MODIFY);
            dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(itf_onUpdate);
#endif
            dlg.TID = tid;
            dlg.ShowDialog(this);
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnAdd.Location.X + btnAdd.Size.Width + 10, 22, 1, 12));
            //e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnAdd.Location.X + btnAdd.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnFind.Location.X + btnFind.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnFind.Location.X + btnFind.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSetColumns.Location.X + btnSetColumns.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSetColumns.Location.X + btnSetColumns.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnRefresh.Location.X + btnRefresh.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnRefresh.Location.X + btnRefresh.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSave.Location.X + btnSave.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSave.Location.X + btnSave.Size.Width + 11, 22, 1, 12));

            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));
        }

        private void ucTerminalView_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Size.Height - pnlTop.Height);
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindTerminalFm dlg = new FindTerminalFm();
            dlg.onFind += new FindTerminalFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick += dlg_onDoubleClick;
            dlg.ShowDialog(this);
            dlg.onFind -= new FindTerminalFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick -= dlg_onDoubleClick;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
            InitData();
        }

        private void btnSetColumns_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Terminal);
            if (setColumn.ShowDialog(this) == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\TerminalListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(strReadDat))
                {
                    string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));
                }

                InitControlText();
                InitData();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("TerminalViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvTerminal.SaveTextFile(sfd.FileName, 1, true);
            WaitDialog.Close();
        }











    }
}
