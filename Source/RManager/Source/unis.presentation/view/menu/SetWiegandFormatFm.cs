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
using unis.common.converter;
using unis.common.file_IO;
using System.Runtime.InteropServices;

namespace unis.presentation.view.menu
{
    public partial class SetWiegandFormatFm : BasicStyle3Fm
    {
        string m_fileName;

        public SetWiegandFormatFm()
        {
            InitializeComponent();
            //InitControlText();

            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
            }
            //cbbTerminal.SelectedIndex = 0;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_WIEGAND);
            //BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_WIEGAND);

            //btnWiegandFormat.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN);
            //lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);
            //grbOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WIEGAND_OUT);
            //grbIn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WIEGAND_IN);

            //btnOutFromTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_READFROMTERMINAL);
            //btnOutToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SENDTOTERMINAL);

            //btnInFromTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_READFROMTERMINAL);
            //btnInToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SENDTOTERMINAL);

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnWiegandFormat_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.ProcessStartInfo run = new System.Diagnostics.ProcessStartInfo();
                run.FileName = string.Format("{0}\\WiegandFormat.exe", Global.StartupPath);
                System.Diagnostics.Process.Start(run);
            }
            catch { }
        }

        private void btnOutFromTerminal_Click(object sender, EventArgs e)
        {
            string strTerminal = Common.GetCode(cbbTerminal.Text);
            strTerminal = strTerminal.Replace("****", "");
            int nTerminal = string.IsNullOrEmpty(strTerminal) ? 0 : Convert.ToInt32(strTerminal);
            if (nTerminal == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOSET_TERMINAL));
                cbbTerminal.Focus();
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Wiegand File(*.wgd)|*.wgd";
            sfd.FileName = string.Format("Wiegand_Out-{0}", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;
            m_fileName = sfd.FileName;
                        
            // 단말기에서 Wiegand 정보 얻음
            grbIn.Enabled = false;
            grbOut.Enabled = false;

            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK;
            bh.Command = (byte)SocketManager.CMD.WIEGAND_FORMAT; //0x41;
            bh.ClientID = SystemConfig.CID;
            bh.TerminalID = nTerminal;
            bh.Param3[0] = 0x00; // Get
            bh.Param3[1] = 0x01; // Wiegand OUT
            bh.ExtraDataLen = 0; // Get ==> 0
            bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
            bh.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

            //bWaitResponse = true;
            timer_event.Start();

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

        }

        private void btnOutToTerminal_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Wiegand File(*.wgd)|*.wgd";
            ofd.FileName = string.Format("Wiegand_Out-{0}", DateTime.Now.ToString("yyyyMMdd"));
            if (ofd.ShowDialog(this) == DialogResult.Cancel) return;

            FileManager fileMgr = new FileManager();
            byte[] woBuff = fileMgr.ReadByteArray(ofd.FileName, System.IO.FileAccess.Read);

            btnOutFromTerminal.Enabled = false;
            btnOutToTerminal.Enabled = false;

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            // 전문 생성
            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK;
            bh.Command = (byte)unis.socket.SocketManager.CMD.WIEGAND_FORMAT;
            bh.ClientID = SystemConfig.CID;
            bh.TerminalID = 0;
            bh.Param3[0] = 0x01; // Set Info
            bh.Param3[1] = 0x01; // Wiegand OUT
            bh.ExtraDataLen = (ushort)woBuff.Length; // (short)Marshal.SizeOf(new stWiegandOut());
            bh.ExtraCheckSum = DataManager.GetExtraCheckSum(woBuff, bh.ExtraDataLen);

            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_pHeader = bh;
            dlg.m_pExtraData = woBuff;
            dlg.m_SendType = unis.socket.SocketManager.CMD.WIEGAND_FORMAT;
            dlg.ShowDialog();

            btnOutFromTerminal.Enabled = true;
            btnOutToTerminal.Enabled = true;
        }

        private void btnInFromTerminal_Click(object sender, EventArgs e)
        {
            string strTerminal = Common.GetCode(cbbTerminal.Text);
            strTerminal = strTerminal.Replace("****", "");
            int nTerminal = string.IsNullOrEmpty(strTerminal) ? 0 : Convert.ToInt32(strTerminal);
            if (nTerminal == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOSET_TERMINAL));
                cbbTerminal.Focus();
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Wiegand File(*.wgd)|*.wgd";
            sfd.FileName = string.Format("Wiegand_In-{0}", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;
            m_fileName = sfd.FileName;
            
            // 단말기에서 Wiegand 정보 얻음
            grbIn.Enabled = false;
            grbOut.Enabled = false;

            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK;
            bh.Command = (byte)SocketManager.CMD.WIEGAND_FORMAT; //0x41;
            bh.ClientID = SystemConfig.CID;
            bh.TerminalID = nTerminal;
            bh.Param3[0] = 0x00; // Get
            bh.Param3[1] = 0x02; // Wiegand IN
            bh.ExtraDataLen = 0; // Get ==> 0
            bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
            bh.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

            //bWaitResponse = true;
            timer_event.Start();

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
        }

        private void btnInToTerminal_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Wiegand File(*.wgd)|*.wgd";
            ofd.FileName = string.Format("Wiegand_In-{0}", DateTime.Now.ToString("yyyyMMdd"));
            if (ofd.ShowDialog(this) == DialogResult.Cancel) return;

            FileManager fileMgr = new FileManager();
            byte[] woBuff = fileMgr.ReadByteArray(ofd.FileName, System.IO.FileAccess.Read);

            btnOutFromTerminal.Enabled = false;
            btnOutToTerminal.Enabled = false;

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            // 전문 생성
            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK;
            bh.Command = (byte)unis.socket.SocketManager.CMD.WIEGAND_FORMAT;
            bh.ClientID = SystemConfig.CID;
            bh.TerminalID = 0;
            bh.Param3[0] = 0x01; // Set Info
            bh.Param3[1] = 0x02; // Wiegand IN
            bh.ExtraDataLen = (ushort)woBuff.Length; // (short)Marshal.SizeOf(new stWiegandOut());
            bh.ExtraCheckSum = DataManager.GetExtraCheckSum(woBuff, bh.ExtraDataLen);

            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_pHeader = bh;
            dlg.m_pExtraData = woBuff;
            dlg.m_SendType = unis.socket.SocketManager.CMD.WIEGAND_FORMAT;
            dlg.ShowDialog();

            btnOutFromTerminal.Enabled = true;
            btnOutToTerminal.Enabled = true;
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.WIEGAND_FORMAT)
            {
                this.SafeInvoke(l => timer_event.Stop());

                if (e.PacketHeader.Param3[0] == 0x00 && e.PacketHeader.Param3[1] == 0x01)
                {
                    this.SafeInvoke(l =>
                    {
                        grbIn.Enabled = true;
                        grbOut.Enabled = true;
                    });

                    if (e.PacketHeader.ErrorCode[0] == '0')
                    {
                        this.SafeInvoke(l => lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
                        //stWiegandOut wo = new stWiegandOut();
                        //DataManager.ByteToStruct(e.ExtraData, wo);
                        FileManager fileMgr = new FileManager();
                        fileMgr.WriteByteArray(m_fileName, e.ExtraData);
                    }
                    else
                    {
                        this.SafeInvoke(l => lblStatus.Text = MultiLanguage.GetText(string.Format("{0}{1}", MultiLanUnique.TDF_ERR_PROCESS, BitConverter.ToInt32(e.PacketHeader.ErrorCode, 0))));
                    }
                }
                if (e.PacketHeader.Param3[0] == 0x00 && e.PacketHeader.Param3[1] == 0x02)
                {
                    //bWaitResponse = false;

                    this.SafeInvoke(l =>
                           {
                               grbIn.Enabled = true;
                               grbOut.Enabled = true;
                           });
                    if (e.PacketHeader.ErrorCode[0] == '0')
                    {
                        // 성공
                        this.SafeInvoke(l => lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
                        FileManager fileMgr = new FileManager();
                        fileMgr.WriteByteArray(m_fileName, e.ExtraData);
                    }
                    else // 실패
                    {   // 에러
                        this.SafeInvoke(l => lblStatus.Text = MultiLanguage.GetText(string.Format("{0}{1}", MultiLanUnique.TDF_ERR_PROCESS, BitConverter.ToInt32(e.PacketHeader.ErrorCode, 0))));
                    }
                }
            }
        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), "1010"); // 작업중 타임아웃(Code:1010)

            //bWaitResponse = false;
            grbIn.Enabled = true;
            grbOut.Enabled = true;
        }

       



    }
}
