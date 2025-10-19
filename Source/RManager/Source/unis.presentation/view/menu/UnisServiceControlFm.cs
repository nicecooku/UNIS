using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class UnisServiceControlFm : BasicStyleFm
    {
        IClientManager m_svManager;

        public UnisServiceControlFm()
        {
            InitializeComponent();
        }

        private void UnisServiceControlFm_Load(object sender, EventArgs e)
        {
            //SERVICE_CONTROL_INFO

            m_svManager = new ClientManager(SocketType.SyncSocket);
            if (m_svManager.Connect(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, SystemConfig.RemoteConfig.Connection.ServiceManagerPort < 1 ? 9874 : SystemConfig.RemoteConfig.Connection.ServiceManagerPort))
            {
                m_svManager.onSocketReceive += Client_onSocketReceive;
            }

            GetServiceStatus(0);

            timer_refresh.Start();
        }

        private void GetServiceStatus(int OnlyStatus)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SERVICE_CONTROL;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x00;    //get          
            ph.Param3[1] = (byte)OnlyStatus;    //Only Service Status                                                  
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            byte[] tmpArr = DataManager.StructToByte(ph);
            byte[] sendArr = new byte[4 + tmpArr.Length];
            Common.memcpy(sendArr, 0, sendArr.Length);
            Common.memcpy(sendArr, 4, tmpArr, 0, tmpArr.Length);
            m_svManager.SendMessage(sendArr, false);
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SERVICECONTROL);

            chkAutoRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTOREFRESH);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            chkUNIS_AutoStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_START);
            chkUNIS_Stop.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STOP);
            lblUNIS_Status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);

            chkUDB_AutoStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_START);
            chkUDB_Stop.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STOP);
            lblUDB_Status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);

            chkUwork_AutoStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_START);
            chkUWork_Stop.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STOP);
            lblUwork_Status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);

            chkCmd_AutoStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_START);
            chkCmd_Stop.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STOP);
            lblCmd_Status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.SERVICE_CONTROL)
            {
                SERVICE_CONTROL_INFO scinfo = new SERVICE_CONTROL_INFO();
                int nSize = Marshal.SizeOf(scinfo);
                byte[] btArr = new byte[nSize];
                Common.memcpy(btArr, 0, e.ExtraData, 0, nSize);
                DataManager.ByteToStruct(btArr, scinfo);

                if (e.PacketHeader.Param3[1] == 0) // 1인경우는 Status 값만 이용함.
                {
                    chkUNIS_AutoStart.Checked = scinfo.UServer_AutoStart == 'Y' ? true : false;
                    chkUNIS_Stop.Checked = scinfo.UServer_SetStop == 'Y' ? true : false;
                    chkUDB_AutoStart.Checked = scinfo.UDBServer_AutoStart == 'Y' ? true : false;
                    chkUDB_Stop.Checked = scinfo.UDBServer_SetStop == 'Y' ? true : false;
                    chkUwork_AutoStart.Checked = scinfo.UWORKServer_AutoStart == 'Y' ? true : false;
                    chkUWork_Stop.Checked = scinfo.UWORKServer_SetStop == 'Y' ? true : false;
                    chkCmd_AutoStart.Checked = scinfo.CMDServer_AutoStart == 'Y' ? true : false;
                    chkCmd_Stop.Checked = scinfo.CMDServer_SetStop == 'Y' ? true : false;
                }
                this.SafeInvoke(s => txtUNIS_status.Text = GetStatusStr(scinfo.UServer_Status));
                this.SafeInvoke(s => txtUDB_status.Text = GetStatusStr(scinfo.UDBServer_Status));
                this.SafeInvoke(s => txtUWork_status.Text = GetStatusStr(scinfo.UWORKServer_Status));
                this.SafeInvoke(s => txtCmd_status.Text = GetStatusStr(scinfo.CMDServer_Status));
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            SERVICE_CONTROL_INFO scinfo = new SERVICE_CONTROL_INFO();
            scinfo.UServer_AutoStart = chkUNIS_AutoStart.Checked ? 'Y' : 'N';
            scinfo.UServer_SetStop = chkUNIS_Stop.Checked ? 'Y' : 'N';

            scinfo.UDBServer_AutoStart = chkUDB_AutoStart.Checked ? 'Y' : 'N';
            scinfo.UDBServer_SetStop = chkUDB_Stop.Checked ? 'Y' : 'N';

            scinfo.UWORKServer_AutoStart = chkUwork_AutoStart.Checked ? 'Y' : 'N';
            scinfo.UWORKServer_SetStop = chkUWork_Stop.Checked ? 'Y' : 'N';

            scinfo.CMDServer_AutoStart = chkCmd_AutoStart.Checked ? 'Y' : 'N';
            scinfo.CMDServer_SetStop = chkCmd_Stop.Checked ? 'Y' : 'N';

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SERVICE_CONTROL;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x01;    //set                                    
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(scinfo);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(scinfo));

            byte[] phArr = DataManager.StructToByte(ph);
            byte[] exArr = DataManager.StructToByte(scinfo);

            byte[] sendArr = new byte[4 + phArr.Length + exArr.Length];
            Common.memcpy(sendArr, 0, sendArr.Length);
            Common.memcpy(sendArr, 4, phArr, 0, phArr.Length);
            Common.memcpy(sendArr, 4 + phArr.Length, exArr, 0, exArr.Length);

            m_svManager.SendMessage(sendArr, false);

            txtUNIS_status.Text = Global.strProcessing;
            txtUDB_status.Text = Global.strProcessing;
            txtUWork_status.Text = Global.strProcessing;
            txtCmd_status.Text = Global.strProcessing;

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SYSTEM, LOG.DETAIL_SERVICE_MANAGER, LOG.PROC_APPLY, "");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }      

        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoRefresh.Checked)
                timer_refresh.Start();
            else
                timer_refresh.Stop();
        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            if (chkAutoRefresh.Checked)
                GetServiceStatus(1);
        }

        private string GetStatusStr(char stus)
        {
            int nStatus = Convert.ToInt32(stus.ToString());
            if (nStatus == 0x00000001)
                return "SERVICE_STOPPED";
            else if (nStatus == 0x00000002)
                return "SERVICE_START_PENDING";
            else if (nStatus == 0x00000003)
                return "SERVICE_STOP_PENDING";
            else if (nStatus == 0x00000004)
                return "SERVICE_RUNNING";
            else if (nStatus == 0x00000005)
                return "SERVICE_CONTINUE_PENDING";
            else if (nStatus == 0x00000006)
                return "SERVICE_PAUSE_PENDING";
            else if (nStatus == 0x00000007)
                return "SERVICE_PAUSED";

            return "";
        }

        private void UnisServiceControlFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_svManager.onSocketReceive -= Client_onSocketReceive;
            m_svManager.Close();

            timer_refresh.Stop();

        }





    }
}
