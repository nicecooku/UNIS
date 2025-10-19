using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;
using unis.presentation.popup;
using System.Runtime.InteropServices;
using unis.presentation.view.terminal;

namespace unis.presentation.view.monitor
{
    public partial class ucTerminalStatus : UserControl, IBasicStyle
    {
        public delegate void UpdateTerminalHandler(JOB job, int id, string etc);
        public event UpdateTerminalHandler onUpdateTerminalMonitor;

        private LogManager log = new common.LogManager(LogType.Manager);

        private int m_selectedTerminalID;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);

        private enum ScrollBarDirection
        {
            SB_HORZ = 0,
            SB_VERT = 1,
            SB_CTL = 2,
            SB_BOTH = 3
        }

        public ucTerminalStatus()
        {
            InitializeComponent();

            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            trvTerminal.ContextMenuStrip = ctmSendTerminal;

            //InitTreeview();
            m_selectedTerminalID = -1;

            trvTerminal.MouseWheel += trvTerminal_MouseWheel;
            vScrollbar.MouseWheel += trvTerminal_MouseWheel;

            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
            {
                picRefresh.Visible = false;
                lblRefresh.Visible = false;
            }
        }




        #region IBasicStyle 멤버
        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TERMINALSTATUS);

            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;
            
            // 
            ctmOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmUnlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmNormalSetupOptions.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL);

            // MCP
            ctmACU_Open.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmACU_Unlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmACU_Lock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmACU_Arm.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ARM);
            ctmACU_DisArm.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DISARM);
            ctmACU_Status.Text = MultiLanguage.GetText(MultiLanUnique.TDM_STATUS);
            ctmACUSetupOptions.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL);

            ctmACU_Open1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 1);
            ctmACU_Unlock1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 1);
            ctmACU_Lock1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 1);
            ctmACU_Arm1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 1);
            ctmACU_DisArm1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 1);
            ctmACU_Open2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 2);
            ctmACU_Unlock2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 2);
            ctmACU_Lock2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 2);
            ctmACU_Arm2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 2);
            ctmACU_DisArm2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 2);
            ctmACU_Open3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 3);
            ctmACU_Unlock3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 3);
            ctmACU_Lock3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 3);
            ctmACU_Arm3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 3);
            ctmACU_DisArm3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 3);
            ctmACU_Open4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 4);
            ctmACU_Unlock4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 4);
            ctmACU_Lock4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 4);
            ctmACU_Arm4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 4);
            ctmACU_DisArm4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION), 4);


        }

        public void InitFont(Font font)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            this.Font = base.Font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);
            lblRefresh.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblRefresh.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);
            ctmSendTerminal.Font = font;
            ctmACU.Font = font;
            pnlTreeView.Font = font;
        }

        public void InitData()
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            InitTreeview();
        }

        public void Destroy()
        {
        }
        #endregion

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            ShowScrollBar(pnlTreeView.Handle, (int)ScrollBarDirection.SB_BOTH, false);
        }

        private void InitTreeview()
        {
            lblRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);

            //this.SafeInvoke(l => trvTerminal.Nodes.Clear());
            trvTerminal.Nodes.Clear();

            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                InsertTerminal(t);
            }

            trvTerminal.ExpandAll();
            trvTerminal.Sort();
        }

        private void InsertTerminal(Terminal t)
        {
            string strOffice = Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office);

            if (!trvTerminal.Nodes.ContainsKey(t.Office))
                trvTerminal.Nodes.Add(t.Office, strOffice);

            int index = trvTerminal.Nodes.IndexOfKey(t.Office);
            if (index < 0)
                index = 0;

            string terminal = string.Format("{0} {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
            trvTerminal.Nodes[index].Nodes.Add(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), terminal);
            int nSubNodeIdx = trvTerminal.Nodes[index].Nodes.IndexOfKey(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
            if (false)//t.Status > 0)
            {
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].ImageIndex = (int)TerminalStatusIcon.Connect;
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].SelectedImageIndex = (int)TerminalStatusIcon.Connect;
            }
            else
            {
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].ImageIndex = (int)TerminalStatusIcon.Disconnect;
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].SelectedImageIndex = (int)TerminalStatusIcon.Disconnect;
            }

            // 스크롤 Visible 여부 검토
            trvTerminal.Height = (trvTerminal.GetNodeCount(true) + 1) * 20 + 30;
            if (trvTerminal.Height + 33 < pnlTreeView.Height)
            {
                trvTerminal.Height = pnlTreeView.Height - 33;
                trvTerminal.Width = pnlTreeView.Width;

                vScrollbar.Visible = false;
            }
            else
            {
                vScrollbar.Minimum = 0;
                vScrollbar.Maximum = this.pnlTreeView.DisplayRectangle.Height;
                vScrollbar.LargeChange = vScrollbar.Maximum / vScrollbar.Height + this.pnlTreeView.Height;
                vScrollbar.SmallChange = 15;
                vScrollbar.Value = Math.Abs(this.pnlTreeView.AutoScrollPosition.Y);

                vScrollbar.Visible = true;
            }
        }

        public void UpdateAllTerminalStatus(TerminalStatusIcon state)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            for (int i = 0; i < trvTerminal.Nodes.Count; i++)
            {
                for (int j = 0; j < trvTerminal.Nodes[i].Nodes.Count; j++)
                {
                    trvTerminal.Nodes[i].Nodes[j].ImageIndex = (int)state;
                    trvTerminal.Nodes[i].Nodes[j].SelectedImageIndex = (int)state;
                }
            }
        }

        public void UpdateTerminalStatus(int tid, uint state, string strIP, string ver, string macAddr)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            Terminal_status_2 ts2 = new Terminal_status_2();
            ts2.nTS = state;
            Terminal_state ts = ts2.GetTerminalStatus();
            UpdateTerminalStatus(tid, ts, strIP, ver, macAddr);
        }

        public void UpdateTerminalStatus(int tid, Terminal_state ts, string strIP, string ver, string macAddr)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            int imgIndex = 0;

            Terminal curTerminal = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (curTerminal == null) return;

            if (!string.IsNullOrEmpty(strIP))
                curTerminal.IPAddr = strIP;
            //if (!string.IsNullOrEmpty(ver))
            //    curTerminal.Version = ver;
            if (!string.IsNullOrEmpty(macAddr))
                curTerminal.MacAddr = macAddr;

            if (ts.conn == 0) // 단절
            {
                imgIndex = (int)TerminalStatusIcon.Disconnect;
                log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_DISCONNECT), tid));

                curTerminal.Status = 0;
                SystemConfig.TerminalInfo.Update(curTerminal);
            }
            else // 연결된 상태
            {
                curTerminal.Status = 2;
                curTerminal.TerminalStatus = ts;

                if (ts.fire == 1) // 화재
                {
                    imgIndex = (int)TerminalStatusIcon.Fire;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_FIRE), tid));
                }
                else if (ts.panic == 1) // 패닉
                {
                    imgIndex = (int)TerminalStatusIcon.Panic;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_PANIC), tid));
                }
                else if (ts.crisis == 1) // 비상
                {
                    imgIndex = (int)TerminalStatusIcon.Crisis;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_CRISIS), tid));
                }
                else if (ts.door == 3) // 침입
                {
                    if (SystemConfig.RemoteConfig.AlarmPopup.DoorPick) //알람처리
                    {
                        imgIndex = (int)TerminalStatusIcon.DoorPick;
                        log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_PICK), tid));
                    }
                    else // 알람 미처리 ==> 단순 문열림
                    {
                        imgIndex = (int)TerminalStatusIcon.Open;
                        log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN), tid));
                    }
                }
                else if (ts.cover == 1 && SystemConfig.RemoteConfig.AlarmPopup.CoverOpen) // 커버열림
                {
                    imgIndex = (int)TerminalStatusIcon.Cover;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_COVER_OPEN), tid));
                }
                else if (ts.door == 4) // 방치
                {
                    if (SystemConfig.RemoteConfig.AlarmPopup.NotClose) //알람처리
                    {
                        imgIndex = (int)TerminalStatusIcon.NotClose;
                        log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_NOT_CLOSE), tid));
                    }
                    else // 알람 미처리 ==> 단순 문열림
                    {
                        imgIndex = (int)TerminalStatusIcon.Open;
                        log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN), tid));
                    }
                }
                else if (ts.dlock == 1 && SystemConfig.RemoteConfig.AlarmPopup.LockError) // 락 고장
                {
                    imgIndex = (int)TerminalStatusIcon.LockError;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_LOCK_ERROR), tid));
                }
                else if (ts.tlock == 1) // 단말 잠김
                {
                    imgIndex = (int)TerminalStatusIcon.TLock;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED), tid));
                }
                else if (ts.tlock == 2) // 단말 폐쇄
                {
                    imgIndex = (int)TerminalStatusIcon.Shutdown;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_SHUTDOWN), tid));
                }
                else if (ts.extnal1 == 1) // 외부 접점 1
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal2 == 1) // 외부 접점 2
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal3 == 1) // 외부 접점 3
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal4 == 1) // 외부 접점 4
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.door == 1) // 열림
                {
                    imgIndex = (int)TerminalStatusIcon.Open;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_OPEN), tid));
                }
                else if (ts.door == 0) // 닫힘 시정/해정 표시
                {
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CLOSE), tid));
                    if (ts.dopt == 0)
                    {
                        imgIndex = (int)TerminalStatusIcon.Close;
                    }
                    else
                    {
                        imgIndex = (int)TerminalStatusIcon.Unlock;
                    }
                }
                else if (ts.door == 2) // 미체크시 ==> 해정시 표시, 시정시는 연결
                {
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT), tid));
                    if (ts.dopt == 0)
                    {
                        imgIndex = (int)TerminalStatusIcon.Connect;
                        curTerminal.Status = 1;
                    }
                    else
                    {
                        imgIndex = (int)TerminalStatusIcon.Unlock;
                    }
                }
                else // 연결
                {
                    imgIndex = (int)TerminalStatusIcon.Connect;
                    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT), tid));
                    curTerminal.Status = 1;
                }

                SystemConfig.TerminalInfo.Update(curTerminal);
            }

            for (int i = 0; i < trvTerminal.Nodes.Count; i++)
            {
                int index = trvTerminal.Nodes[i].Nodes.IndexOfKey(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                if (index >= 0)
                {
                    if (curTerminal.Type == (int)TerminalType.MCP040 && imgIndex != (int)TerminalStatusIcon.Disconnect && imgIndex != (int)TerminalStatusIcon.Cover)
                    {
                        imgIndex = (int)TerminalStatusIcon.Connect;
                    }

                    this.SafeInvoke(l =>
                    {
                        trvTerminal.Nodes[i].Nodes[index].ImageIndex = imgIndex;
                        trvTerminal.Nodes[i].Nodes[index].SelectedImageIndex = imgIndex;
                        //trvTerminal.SelectedNode = trvTerminal.Nodes[i].Nodes[index];
                    });
                    break;
                }
            }

            // 위치 형상화
            map.MapSignal.UpdateMapSignal(tid, ts);

        }

        public bool UpdateTerminalStatusForACU(int tid, uint state, int logClass, int logDetail) // 쓰지 않은 듯
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return false;

            /*
             	bool fAlarm = true;
	            ACU_STATE	as; memset(&as, 0, sizeof(ACU_STATE));
	            as.state = state;

	            int		nItem;
	            char	strId[10];
	            CString	strTerminalName; strTerminalName = _T("");

	            strcpy(strId, Val2Str(tid, sc.tidCipher));
	            nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_PARTIAL);
	            if(nItem < 0) return false; // 해당 단말기 없음

	            // 우선 순위별로 텍스트 및 아이콘 표시
	            long	nMode = LED_MODE_CONNECT;
	            CString	strState;


	            if(nItem < 0 || nMode < 0) return false;

	            // 단말기 리스트에는 연결 또는 단절만 표시한다.
	            m_lcterminal.SetItem(nItem, TSL_ICON, LVIF_IMAGE, NULL, nMode, INDEXTOSTATEIMAGEMASK(nMode), LVIS_STATEIMAGEMASK, 0);

	            return fAlarm;
             */

            return false;
        }

        public bool IsGateNewVersion(string id)
        {
            //int nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, id, LVFI_PARTIAL);
            //if(nItem < 0) return(false);

            //char ver[5]={0,};
            //m_lcterminal.GetItemText(nItem, TSL_VERSION, ver, sizeof(ver));

            //if(strcmp(ver, "2.10") > 0)
            //    return(true);
            //else
            //    return(false);
            return false;
        }


        public void SetTerminalStatus(JOB type, int tId, string tName, Terminal_state ts, string strIP, string ver, string macAddr)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            string strTemp;
            string strId = string.Format("{0}", tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            TreeNode tNode = FindTerminalToTreeView(tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            switch (type)
            {
                case JOB.PROC_TERMINALLIST:// 'L': // Terminal List
                    if (tNode == null) return; // Gate Id 없음
                    //if (!string.IsNullOrEmpty(strIP)) 
                    //    m_lcterminal.SetItemText(nItem, TSL_IP, strIP);
                    //if (strMacAddr) 
                    //    m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
                    //if (strVer)
                    //    m_lcterminal.SetItemText(nItem, TSL_VERSION, strVer);

                    //((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(gateId, TNL_NAME, strTerminalName);
                    //ModifySignal(gateId, state); // 시그날 변경
                    UpdateTerminalStatus(tId, ts, strIP, ver, macAddr);

                    // Event에는 삽입 없음.
                    break;
                case JOB.PROC_LOGOFF:// 'T': //Terminal Log OFF
                    if (tNode == null) return; // Gate Id 없음
                    UpdateTerminalStatus(tId, ts, strIP, ver, macAddr); // 시그날 변경
                    break;
                case JOB.PROC_GATECUT:// 'C': // Client에 의한 Gete Cut ==> 시그날은 표시하되 이벤트는 남기지 않음

                    if (tId == 0) // All Gate
                    {
                        Terminal_state newts = new Terminal_state();

                        foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                        {
                            UpdateTerminalStatus(t.ID, newts, strIP, ver, macAddr);
                        }
                    }
                    else // Select Gate
                    {
                        if (tNode == null) return;
                        //Terminal_state newts = new Terminal_state();
                        UpdateTerminalStatus(tId, ts, strIP, ver, macAddr);
                    }
                    break;
                case JOB.PROC_INSERT:// 'A': // Gate Info Add
                    if (tNode == null) // 기존 없음
                    {
                        //strTemp = string.Format("{0} {1}", strId, tName);

                        //int nItem = m_lcterminal.InsertItem(0, "", 0);
                        //m_lcterminal.SetItemText(nItem, TSL_TERMINAL, strTemp);
                        //if (strMacAddr) m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
                        //m_lcterminal.SetItem(nItem, TSL_TRAFFIC, LVIF_IMAGE | LVIF_TEXT, "", 15, NULL, LVIS_STATEIMAGEMASK, 0);
                        //m_lcterminal.SortTextItems(TSL_TERMINAL, TRUE);

                        ////단말기 대수가 많을경우 프로그램 로딩 시간에 영향줌, 필요시 TerminalListSortTextItems() 호출사용. by cider 2012.05.16
                        ////m_lcterminal.SortTextItems(0, TRUE);
                        //TERMINAL_STATE ts;
                        //ts.state = 0;
                        //ts.each.conn = 0; // 단절
                        //ModifySignal(atol(strId), ts.state);
                        InsertTerminal(SystemConfig.TerminalInfo.GetTerminal(tId));
                    }
                    break;
                case JOB.PROC_MODIFY:// 'M': // Gate Info Modify
                    if (tNode == null) return; // Gate Id 없음
                    Terminal tinfo = SystemConfig.TerminalInfo.GetTerminal(tId);
                    string strBranch = Common.GetCode(tNode.Parent.Text);
                    if (strBranch == tinfo.Office)
                    {
                        strTemp = string.Format("{0} {1}", strId, string.IsNullOrEmpty(tName) ? tinfo.Name : tName);
                        tNode.Text = strTemp;
                    }
                    else
                    {
                        trvTerminal.Nodes.Remove(tNode);
                        InsertTerminal(tinfo);
                        trvTerminal.ExpandAll();
                        SocketFunction sockFunc = new SocketFunction();
                        sockFunc.SendRequireTerminalInfo();
                    }
                    break;
                case JOB.PROC_DELETE:// 'D': // Gate Info Delete
                    if (tNode == null) return; // Gate Id 없음
                    trvTerminal.Nodes.Remove(tNode);
                    break;
            }

        }

        private TreeNode FindTerminalToTreeView(string tid)
        { // 찾기, 다음 찾기 만들지 유무
            try
            {
                int startNode = 0;
                for (int i = startNode; i < trvTerminal.Nodes.Count; i++)
                {
                    for (int j = 0; j < trvTerminal.Nodes[i].Nodes.Count; j++)
                    {
                        if (trvTerminal.Nodes[i].Nodes[j].Text.Split(' ')[0] == tid)
                        {
                            //this.SafeInvoke(l => trvTerminal.SelectedNode = trvTerminal.Nodes[i].Nodes[j]);
                            return trvTerminal.Nodes[i].Nodes[j];
                        }
                    }
                }
            }
            catch { }
            return null;
        }


        private void picRefresh_Click(object sender, EventArgs e)
        {
            InitTreeview();

            SocketFunction m_socketFun = new SocketFunction();
            m_socketFun.SendRequireTerminalInfo();
        }

        private void trvTerminal_MouseClick(object sender, MouseEventArgs e)
        {
            Point Position = new Point(0, 0);
            Position.X = e.X;
            Position.Y = e.Y;
            TreeNode clickNode = this.trvTerminal.GetNodeAt(Position);
            trvTerminal.SelectedNode = clickNode;

            trvTerminal.ContextMenuStrip = null;
            //ctmOpen.Visible = false;
            //ctmUnlock.Visible = false;
            //ctmLock.Visible = false;
            //ctmNormalSetupOptions.Visible = false;

            if (((TreeView)sender).SelectedNode.Level == 0)
            {
                return;
            }
            if (e.Button == MouseButtons.Right)
            {
                string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
                if (strID.Trim() == "****") return;
                int tid = m_selectedTerminalID = Convert.ToInt32(strID);
                if (tid < 0) return;

                Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
                if (t == null) return;
                
                byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
                TerminalType nType;
                string strQuery = string.Format(" where L_ID = {0}", tid);

                byte retVal = SocketManager.UDBClient.dbRecordRead("tTerminal", 1, strQuery,
                  "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    nType = TerminalType.NORMAL;
                }
                nType = (TerminalType)BitConverter.ToInt32(d_type, 0);


                if (nType == TerminalType.MCP040)
                {
                    trvTerminal.ContextMenuStrip = ctmACU;

                    ctmACU_Open.Visible = true;
                    ctmACU_Unlock.Visible = true;
                    ctmACU_Lock.Visible = true;
                    ctmACUSetupOptions.Visible = true;                    

                    if (t.RemoteCtrl == 1 || SystemConfig.RemoteConfig.General.DoorRemoteCtrol == 1) // 해당 출입문 원격제어 기능 사용 막음
                    {
                        ctmACU_Open.Visible = false;
                        ctmACU_Unlock.Visible = false;
                        ctmACU_Lock.Visible = false;                        
                    }
                    else if (SystemConfig.RemoteConfig.General.DoorRemoteCtrol == 2 || t.RemoteCtrl == 2)
                    {
                        ctmACU_Unlock.Visible = false;
                        ctmACU_Lock.Visible = false;
                    }
                }
                else
                {
                    trvTerminal.ContextMenuStrip = ctmSendTerminal;

                    ctmOpen.Visible = true;
                    ctmUnlock.Visible = true;
                    ctmLock.Visible = true;
                    ctmNormalSetupOptions.Visible = true;

                    if (t.RemoteCtrl == 1 || SystemConfig.RemoteConfig.General.DoorRemoteCtrol == 1) // 해당 출입문 원격제어 기능 사용 막음
                    {
                        ctmOpen.Visible = false;
                        ctmUnlock.Visible = false;
                        ctmLock.Visible = false;                        
                    }
                    else if (SystemConfig.RemoteConfig.General.DoorRemoteCtrol == 2 || t.RemoteCtrl == 2)
                    {
                        ctmUnlock.Visible = false;
                        ctmLock.Visible = false;
                    }
                     
                }
            }
        }


        private void ctmOpen_Click(object sender, EventArgs e)
        {
            string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
            if (strID.Trim() == "****") return;
            int tid = Convert.ToInt32(strID);
            if (tid < 0) return;

            // E-Map으로 보내서 처리함.
            SocketFunction socFunction = new SocketFunction();
            socFunction.SendDoorOpenCommand(tid, SystemConfig.LogonInfo.uid, 0);
        }

        private void ctmUnlock_Click(object sender, EventArgs e)
        {
            string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
            if (strID.Trim() == "****") return;
            int tid = Convert.ToInt32(strID);
            if (tid < 0) return;

            // E-Map으로 보내서 처리함.
            SocketFunction socFunction = new SocketFunction();
            socFunction.SendDoorOpenCommand(tid, SystemConfig.LogonInfo.uid, 1);
        }

        private void ctmLock_Click(object sender, EventArgs e)
        {
            string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
            if (strID.Trim() == "****") return;
            int tid = Convert.ToInt32(strID);
            if (tid < 0) return;

            // E-Map으로 보내서 처리함.
            SocketFunction socFunction = new SocketFunction();
            socFunction.SendDoorOpenCommand(tid, SystemConfig.LogonInfo.uid, 2);
        }

        private void ctmArm_Click(object sender, EventArgs e)
        {

        }

        private void ctmDisArm_Click(object sender, EventArgs e)
        {

        }

        private void ctmStatus_Click(object sender, EventArgs e)
        {

        }

        private void trvTerminal_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (trvTerminal.SelectedNode.Level < 1) return;
                if (e.Button == MouseButtons.Right) return;

                if (!SystemConfig.LogonInfo.auth.Terminal_mod) return;

                TreeNode node = trvTerminal.SelectedNode; //node.Index
                string tid = node.Text.Remove(SystemConfig.ServerConfig.tidCipher);

#if _UNIS_BASIC
                InfoTerminalFm_Basic dlg = new InfoTerminalFm_Basic(JOB.PROC_MODIFY);
                dlg.onUpdate += new InfoTerminalFm_Basic.UpdateDelegate(itf_onUpdate);
#else
                InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_MODIFY);
                dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(itf_onUpdate);
#endif
                dlg.TID = Convert.ToInt32(tid);
                dlg.ShowDialog(this);

                /*
                ShowTerminalDetailFm showDetailFm = new ShowTerminalDetailFm(Convert.ToInt32(tid));
                showDetailFm.Show();
                */
            }
            catch { }
        }

        void itf_onUpdate(JOB type, int tid)
        {
            SetTerminalStatus(type, tid, "", new Terminal_state(), null, null, null);


            if (onUpdateTerminalMonitor != null)
                onUpdateTerminalMonitor(type, tid, "");
        }

        private void ctmACU_Open1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 0, 1);
        }

        private void ctmACU_Open2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 0, 2);
        }

        private void ctmACU_Open3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 0, 3);
        }

        private void ctmACU_Open4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 0, 4);
        }

        private void ctmACU_Unlock1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 1, 1);
        }

        private void ctmACU_Unlock2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 1, 2);
        }

        private void ctmACU_Unlock3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 1, 3);

        }

        private void ctmACU_Unlock4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 1, 4);
        }

        private void ctmACU_Lock1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 2, 1);

        }

        private void ctmACU_Lock2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 2, 2);

        }

        private void ctmACU_Lock3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 2, 3);

        }

        private void ctmACU_Lock4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 2, 4);

        }

        private void ctmACU_Arm1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 3, 1);
        }

        private void ctmACU_Arm2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 3, 2);
        }

        private void ctmACU_Arm3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 3, 3);
        }

        private void ctmACU_Arm4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 3, 4);
        }

        private void ctmACU_DisArm1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 4, 1);
        }

        private void ctmACU_DisArm2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 4, 2);
        }

        private void ctmACU_DisArm3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 4, 3);
        }

        private void ctmACU_DisArm4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_selectedTerminalID, SystemConfig.LogonInfo.uid, 4, 4);
        }

        private void ctmACU_Status_Click(object sender, EventArgs e)
        {
            ACUDetailStatusFm dlg = new ACUDetailStatusFm();
            dlg.m_terminalID = m_selectedTerminalID;
            dlg.ShowDialog();
        }

        private void vScrollbar_Scroll(object sender, EventArgs e)
        {
            pnlTreeView.AutoScrollPosition = new Point(0, vScrollbar.Value);

            //vScrollbar.Invalidate();

            trvTerminal.Focus();
        }

        private void pnlTreeView_Resize(object sender, EventArgs e)
        {
            trvTerminal.Height = (trvTerminal.GetNodeCount(true) + 1) * 20 + 30;
            if (trvTerminal.Height + 33 < pnlTreeView.Height)
            {
                trvTerminal.Height = pnlTreeView.Height -33;
                trvTerminal.Width = pnlTreeView.Width;

                vScrollbar.Visible = false;
            }
            else
            {
                vScrollbar.Minimum = 0;
                vScrollbar.Maximum = this.pnlTreeView.DisplayRectangle.Height;
                vScrollbar.LargeChange = vScrollbar.Maximum / vScrollbar.Height + this.pnlTreeView.Height;
                vScrollbar.SmallChange = 15;
                vScrollbar.Value = Math.Abs(this.pnlTreeView.AutoScrollPosition.Y);

                vScrollbar.Visible = true;
            }
        }

        private void trvTerminal_KeyDown(object sender, KeyEventArgs e)
        {
            int nSIndex = pnlTreeView.Height / 20; nSIndex = nSIndex - 2;
            vScrollbar.Value = (trvTerminal.SelectedNode.Index - nSIndex < 0 ? 0 : trvTerminal.SelectedNode.Index - nSIndex) * 20;
            pnlTreeView.AutoScrollPosition = new Point(0, vScrollbar.Value);

        }

        void trvTerminal_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta >= 0)
            {
                vScrollbar.Value -= 20;
                if (vScrollbar.Value < 0) vScrollbar.Value = 0;
            }
            else
            {
                vScrollbar.Value += 20;
                if (vScrollbar.Value > vScrollbar.Maximum - vScrollbar.LargeChange) vScrollbar.Value -= 20;
            }

            pnlTreeView.AutoScrollPosition = new Point(0, vScrollbar.Value);

        }

        private void ctmNormalSetupOptions_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_option)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL));
                return;
            }

            string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
            if (strID.Trim() == "****") return;

            SetTerminalOptionFm dlg = new SetTerminalOptionFm();
            dlg.m_selectTerminal = strID;
            dlg.ShowDialog(this);
        }

        private void ctmACUSetupOptions_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_option)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL));
                return;
            }
            string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
            if (strID.Trim() == "****") return;

            SetTerminalMCPOptionFm mcpDlg = new SetTerminalMCPOptionFm();
            mcpDlg.m_selectTerminal = strID;
            mcpDlg.ShowDialog(this);

        }





    }
}
