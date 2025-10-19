using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using unis.common;
using unis.controls;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.monitor
{
    public partial class ACUDetailStatusFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public int m_terminalID;

        public ACUDetailStatusFm()
        {
            InitializeComponent();
        }

        private void ACUDetailStatusFm_Load(object sender, EventArgs e)
        {
            BasicStyleMessage = string.Format("{0} {1}", m_terminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), SystemConfig.TerminalInfo.GetTerminal(m_terminalID).Name);
            LoadStatus();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            string str = string.Format("{0} {1} {2}", MultiLanguage.GetText(MultiLanUnique.TDS_ACU), MultiLanguage.GetText(MultiLanUnique.TDS_QUALIFIER), MultiLanguage.GetText(MultiLanUnique.TDS_STATUS));
            this.Text = str;
            lblPartition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            lblZone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE);
            lblLock.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCK);
            lblReader.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER);

            btnDetailStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ACU_WEBBROWSER); //MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL);

            ctmLock1_open.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmLock1_unlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock1_lock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmLock2_open.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmLock2_unlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock2_lock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmLock3_open.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmLock3_unlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock3_lock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmLock4_open.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmLock4_unlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock4_lock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);

            txtPartition1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtPartition2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtPartition3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtPartition4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone5.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone6.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone7.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtZone8.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtLock1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtLock2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtLock3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtLock4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader5.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader6.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader7.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);
            txtReader8.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE);

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnDetailStatus_Click(object sender, EventArgs e)
        {
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(m_terminalID);

            ShowACUWebBrowserFm dlg = new ShowACUWebBrowserFm();
            dlg.Uri = string.Format("http://{0}/", t.IPAddr);
            dlg.ShowDialog();
        }

        private void LoadStatus()
        {
            byte[] szPartition = new byte[13]; byte[] l_szPartition = new byte[4];
            byte[] szZone = new byte[25]; byte[] l_szZone = new byte[4];
            byte[] szLock = new byte[13]; byte[] l_szLock = new byte[4];
            byte[] szReader = new byte[25]; byte[] l_szReader = new byte[4];
            byte[][] szReaderVer = new byte[Global.MAX_ACU_READER][]; byte[][] l_szReaderVer = new byte[Global.MAX_ACU_READER][];
            byte[] len = new byte[4];
            //ACU_STATUS status; memset(&status, 0, sizeof(ACU_STATUS));

            for (int i = 0; i < szReaderVer.Length; i++)
            {
                szReaderVer[i] = new byte[129];
                l_szReaderVer[i] = new byte[4];
            }

            //string strQ = string.Format("where L_ID={0}", m_terminalID);
            string strQ = string.Format("where L_TID={0}", m_terminalID);
            //byte retVal = SocketManager.UDBClient.dbRecordRead("tTerminal", 12, strQ,
            byte retVal = SocketManager.UDBClient.dbRecordRead("iACUInfo", 12, strQ,
                "C_PartitionStatus", UDBClient.DefColType.COL_VCHAR, szPartition, szPartition.Length, l_szPartition,
                "C_ZoneStatus", UDBClient.DefColType.COL_VCHAR, szZone, szZone.Length, l_szZone,
                "C_LockStatus", UDBClient.DefColType.COL_VCHAR, szLock, szLock.Length, l_szLock,
                "C_ReaderStatus", UDBClient.DefColType.COL_VCHAR, szReader, szReader.Length, l_szReader,
                "C_ReaderVer1", UDBClient.DefColType.COL_VCHAR, szReaderVer[0], szReaderVer[0].Length, l_szReaderVer[0],
                "C_ReaderVer2", UDBClient.DefColType.COL_VCHAR, szReaderVer[1], szReaderVer[1].Length, l_szReaderVer[1],
                "C_ReaderVer3", UDBClient.DefColType.COL_VCHAR, szReaderVer[2], szReaderVer[2].Length, l_szReaderVer[2],
                "C_ReaderVer4", UDBClient.DefColType.COL_VCHAR, szReaderVer[3], szReaderVer[3].Length, l_szReaderVer[3],
                "C_ReaderVer5", UDBClient.DefColType.COL_VCHAR, szReaderVer[4], szReaderVer[4].Length, l_szReaderVer[4],
                "C_ReaderVer6", UDBClient.DefColType.COL_VCHAR, szReaderVer[5], szReaderVer[5].Length, l_szReaderVer[5],
                "C_ReaderVer7", UDBClient.DefColType.COL_VCHAR, szReaderVer[6], szReaderVer[6].Length, l_szReaderVer[6],
                "C_ReaderVer8", UDBClient.DefColType.COL_VCHAR, szReaderVer[7], szReaderVer[7].Length, l_szReaderVer[7]);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //string strPartitionStatus = Common.GetString(szPartition, 0, BitConverter.ToInt32(l_szPartition,0));
                //string strZoneStatus = Common.GetString(szZone, 0, BitConverter.ToInt32(l_szZone,0));
                //string strLockStatus = Common.GetString(szLock, 0, BitConverter.ToInt32(l_szLock,0));
                //string strReaderStatus = Common.GetString(szReader, 0, BitConverter.ToInt32(l_szReader,0));
                //string strReaderVer1 = Common.GetString(szReaderVer[0], 0, BitConverter.ToInt32(l_szReaderVer[0],0));
                //string strReaderVer2 = Common.GetString(szReaderVer[1], 0, BitConverter.ToInt32(l_szReaderVer[1],0));
                //string strReaderVer3 = Common.GetString(szReaderVer[2], 0, BitConverter.ToInt32(l_szReaderVer[2],0));
                //string strReaderVer4 = Common.GetString(szReaderVer[3], 0, BitConverter.ToInt32(l_szReaderVer[3],0));
                //string strReaderVer5 = Common.GetString(szReaderVer[4], 0, BitConverter.ToInt32(l_szReaderVer[4],0));
                //string strReaderVer6 = Common.GetString(szReaderVer[5], 0, BitConverter.ToInt32(l_szReaderVer[5],0));
                //string strReaderVer7 = Common.GetString(szReaderVer[6], 0, BitConverter.ToInt32(l_szReaderVer[6],0));
                //string strReaderVer8 = Common.GetString(szReaderVer[7], 0, BitConverter.ToInt32(l_szReaderVer[7],0));

                //if(Common.GetLength(strPartitionStatus) != Global.MAX_ACU_PARTITION 
                //    || Common.GetLength(strZoneStatus) != Global.MAX_ACU_ZONE 
                //    || Common.GetLength(strLockStatus) != Global.MAX_ACU_LOCK 
                //    || Common.GetLength(strReaderStatus) != Global.MAX_ACU_READER) return ;

                //m_lstReaderVer.ResetContent();

                int i = 0;
                for (i = 0; i < Global.MAX_ACU_PARTITION; i++)
                {
                    Control[] ctrl = this.Controls.Find(string.Format("txtPartition{0}", i + 1), false);

                    switch (szPartition[i])
                    {
                        case 48: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_DISARM); break;
                        case 49: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ARM); break;
                        case 50: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ALARM); break;
                        default: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE); break; // 값이 없을 경우
                    }
                }

                for (i = 0; i < Global.MAX_ACU_ZONE; i++)
                {
                    Control[] ctrl = this.Controls.Find(string.Format("txtZone{0}", i + 1), false);
                    switch (szZone[i])
                    {
                        case 48: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL); break;
                        case 49: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OPEN); break;
                        case 50: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_TROUBLE); break;
                        default: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE); break;
                    }

                }

                for (i = 0; i < Global.MAX_ACU_LOCK; i++)
                {
                    Control[] ctrl = this.Controls.Find(string.Format("txtLock{0}", i + 1), false);
                    switch (szLock[i])
                    {
                        case 48: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_CLOSE); break;
                        case 49: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OPEN); break;
                        default: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE); break;// 값이 없을 경우
                    }
                }

                lsbVersion.Items.Clear();
                for (i = 0; i < Global.MAX_ACU_READER; i++)
                {
                    Control[] ctrl = this.Controls.Find(string.Format("txtReader{0}", i + 1), false);
                    switch (szReader[i])
                    {
                        case 48: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OK); break;
                        case 49: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_ERROR); break;
                        case 50: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE); break;
                        default: ((ColorButton)ctrl[0]).ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE); break;// 값이 없을 경우
                    }

                    string strVersion = Common.GetString(szReaderVer[i], 0, BitConverter.ToInt32(l_szReaderVer[i], 0));
                    lsbVersion.Items.Add(strVersion);

                }

            }
            else
            {
                log.Error("[R:iACUInfo] : Fail to Read ACUInfo"); 
            }
        }

        private void timer_sync_Tick(object sender, EventArgs e)
        {
            LoadStatus();
        }

        private void ctmLock1_open_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 0, 1);
        }

        private void ctmLock1_unlock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 1, 1);
        }

        private void ctmLock1_lock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 2, 1);
        }

        private void ctmLock2_open_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 0, 2);
        }

        private void ctmLock2_unlock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 1, 2);
        }

        private void ctmLock2_lock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 2, 2);
        }

        private void ctmLock3_open_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 0, 3);
        }

        private void ctmLock3_unlock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 1, 3);
        }

        private void ctmLock3_lock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 2, 3);
        }

        private void ctmLock4_open_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 0, 4);
        }

        private void ctmLock4_unlock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 1, 4);
        }

        private void ctmLock4_lock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(m_terminalID, SystemConfig.LogonInfo.uid, 2, 4);
        }



    }
}
