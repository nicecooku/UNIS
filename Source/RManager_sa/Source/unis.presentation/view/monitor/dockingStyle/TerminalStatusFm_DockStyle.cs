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

namespace unis.presentation.view.monitor
{
    public partial class TerminalStatusFm_DockStyle : Form, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        private void TerminalStatusFm_Load(object sender, EventArgs e)
        {

        }

        public TerminalStatusFm_DockStyle()
        {
            InitializeComponent();

            InitTreeview();
        }

        #region IBasicStyle 멤버
        public void InitControlText()
        {

        }

        public void InitFont(Font font)
        {
            this.Font = base.Font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void InitTreeview()
        {
            //this.SafeInvoke(l => trvTerminal.Nodes.Clear());
            trvTerminal.Nodes.Clear();

            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                InsertTerminal(t);
            }

            trvTerminal.ExpandAll();
        }

        private void InsertTerminal(Terminal t)
        {
            string strOffice = Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office);

            if (!trvTerminal.Nodes.ContainsKey(t.Office))
                trvTerminal.Nodes.Add(t.Office, strOffice);

            int index = trvTerminal.Nodes.IndexOfKey(t.Office);

            //string terminal = string.Format("{0}-{1} / {2} / {3}", t.ID, t.Name, t.IPAddr, t.Version);
            string terminal = string.Format("{0} {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
            trvTerminal.Nodes[index].Nodes.Add(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), terminal);
            if (t.Status > 0)
                trvTerminal.Nodes[index].Nodes[trvTerminal.Nodes[index].Nodes.Count - 1].ImageIndex = (int)TerminalStatusIcon.Connect;
            else
                trvTerminal.Nodes[index].Nodes[trvTerminal.Nodes[index].Nodes.Count - 1].ImageIndex = (int)TerminalStatusIcon.Disconnect;
        }

        public void UpdateAllTerminalStatus(TerminalStatusIcon state)
        {
            for (int i = 0; i < trvTerminal.Nodes.Count; i++)
            {
                for (int j = 0; j < trvTerminal.Nodes[i].Nodes.Count; j++)
                {
                    trvTerminal.Nodes[i].Nodes[j].ImageIndex = (int)state;
                }
            }
        }

        public void UpdateTerminalStatus(int tid, uint state)
        {
            Terminal_status_2 ts2 = new Terminal_status_2();
            ts2.nTS = state;
            Terminal_state ts = ts2.GetTerminalStatus();
            UpdateTerminalStatus(tid, ts);
        }

        public void UpdateTerminalStatus(int tid, Terminal_state ts)
        {
            int imgIndex = 0;

            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null) return;

            if (ts.conn == 0) // 단절
            {
                imgIndex = (int)TerminalStatusIcon.Disconnect;
                log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_DISCONNECT), tid));

                Terminal upt = SystemConfig.TerminalInfo.GetTerminal(tid);
                upt.Status = 0;
                SystemConfig.TerminalInfo.Update(upt);
            }
            else if (ts.fire == 1) // 화재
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
                    Terminal upt = SystemConfig.TerminalInfo.GetTerminal(tid);
                    upt.Status = 1;
                    SystemConfig.TerminalInfo.Update(upt);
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
                Terminal upt = SystemConfig.TerminalInfo.GetTerminal(tid);
                upt.Status = 1;
                SystemConfig.TerminalInfo.Update(upt);
            }


            for (int i = 0; i < trvTerminal.Nodes.Count; i++)
            {
                int index = trvTerminal.Nodes[i].Nodes.IndexOfKey(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                if (index >= 0)
                {
                    if (t.Type == (int)TerminalType.MCP040 && imgIndex != (int)TerminalStatusIcon.Disconnect && imgIndex != (int)TerminalStatusIcon.Cover)
                    {
                        imgIndex = (int)TerminalStatusIcon.Connect;
                    }

                    this.SafeInvoke(l =>
                    {
                        trvTerminal.Nodes[i].Nodes[index].ImageIndex = imgIndex;
                        trvTerminal.SelectedNode = trvTerminal.Nodes[i].Nodes[index];
                    });
                    break;
                }
            }

            // 위치 형상화
            unis.presentation.view.map.MapSignal.UpdateMapSignal(tid, ts);

        }

        public bool UpdateTerminalStatusForACU(int tid, uint state, int logClass, int logDetail) // 쓰지 않은 듯
        {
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


        public void SetTerminalStatus(char type, int tId, string tName, Terminal_state ts, string strIP, string ver, string macAddr)
        {

            string strTemp;

            string strId = string.Format("{0}", tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            TreeNode tNode = FindTerminalToTreeView(tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            switch (type)
            {
                case 'L': // Terminal List
                    if (tNode == null) return; // Gate Id 없음
                    //if (!string.IsNullOrEmpty(strIP)) 
                    //    m_lcterminal.SetItemText(nItem, TSL_IP, strIP);
                    //if (strMacAddr) 
                    //    m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
                    //if (strVer)
                    //    m_lcterminal.SetItemText(nItem, TSL_VERSION, strVer);

                    //((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(gateId, TNL_NAME, strTerminalName);
                    //ModifySignal(gateId, state); // 시그날 변경
                    UpdateTerminalStatus(tId, ts);
                    // Event에는 삽입 없음.
                    break;
                case 'T': //Terminal Log OFF
                    if (tNode == null) return; // Gate Id 없음
                    UpdateTerminalStatus(tId, ts); // 시그날 변경
                    break;
                case 'C': // Client에 의한 Gete Cut ==> 시그날은 표시하되 이벤트는 남기지 않음
                  
                    if (tId == 0) // All Gate
                    {
                        Terminal_state newts = new Terminal_state();

                        foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                        {
                            UpdateTerminalStatus(t.ID, newts);
                        }
                    }
                    else // Select Gate
                    {
                        if (tNode == null) return;
                        //Terminal_state newts = new Terminal_state();
                        UpdateTerminalStatus(tId, ts);
                    }
                    break;
                case 'A': // Gate Info Add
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
                case 'M': // Gate Info Modify
                    if (tNode == null) return; // Gate Id 없음
                    strTemp = string.Format("{0} {1}", strId, tName);
                    tNode.Text = strTemp;
                    break;
                case 'D': // Gate Info Delete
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
                            this.SafeInvoke(l => trvTerminal.SelectedNode = trvTerminal.Nodes[i].Nodes[j]);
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

            ctmOpen.Visible = false;
            ctmUnlock.Visible = false;
            ctmLock.Visible = false;
            ctmArm.Visible = false;
            ctmDisArm.Visible = false;
            ctmStatus.Visible = false;

            if (((TreeView)sender).SelectedNode.Level == 0)
            {
                return;
            }
            if (e.Button == MouseButtons.Right)
            {
                if (SystemConfig.RemoteConfig.General.DoorRemoteCtrol == 1) return;
                string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
                if (strID.Trim() == "****") return;
                int tid = Convert.ToInt32(strID);
                if (tid < 0) return;
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
                if (t == null) return;
                if (t.RemoteCtrl == 1) return; // 해당 출입문 원격제어 기능 사용 막음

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
                    ctmOpen.Visible = true;
                    ctmUnlock.Visible = true;
                    ctmLock.Visible = true;
                    ctmArm.Visible = true;
                    ctmDisArm.Visible = true;
                    ctmStatus.Visible = true;
                    ctmOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN);
                    ctmUnlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
                    ctmLock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
                    ctmArm.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ARM);
                    ctmDisArm.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DISARM);
                    ctmStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDM_STATUS);
                }
                else
                {
                    ctmOpen.Visible = true;
                    ctmUnlock.Visible = true;
                    ctmLock.Visible = true;
                    ctmOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN);
                    ctmUnlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
                    ctmLock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);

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
                TreeNode node = trvTerminal.SelectedNode; //node.Index
                string tid = node.Text.Remove(SystemConfig.ServerConfig.tidCipher);

                ShowTerminalDetailFm showDetailFm = new ShowTerminalDetailFm(Convert.ToInt32(tid));
                showDetailFm.Show();
            }
            catch { }
        }      

    }
}
