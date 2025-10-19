using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.common;
using unis.datamodel;
using System.IO;
using unis.common.converter;

namespace unis.presentation.view.terminal
{
    public partial class FirmwareUpgradeFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public string m_filePath;
        int m_FileSize, m_ResizePacket,/* m_ProcessCount,*/ m_TerminalCheckedIndex, m_ProcessingCount, m_TerminalID;
        string m_fileName;
        //int m_SkipCount;

        int pcount;
        private int m_ProcessCount
        {
            get { return pcount; }
            set { pcount = value; }
        }

        public FirmwareUpgradeFm(string filePath)
        {
            InitializeComponent();


            m_filePath = filePath;

            System.IO.FileInfo finfo = new System.IO.FileInfo(filePath);
            m_FileSize = (int)finfo.Length;
            m_fileName = finfo.Name;

            //if (m_FileSize > 1024 * 1024)
            //    m_ResizePacket = 4;
            //else
            //    m_ResizePacket = 1;

            //if (m_FileSize % (1024 * m_ResizePacket) == 0)
            //    m_ProcessCount = (m_FileSize / (1024 * m_ResizePacket));
            //else
            //    m_ProcessCount = (m_FileSize / (1024 * m_ResizePacket)) + 1;

            //// 펌웨어 속도개선
            //if (m_FileSize > 32768 * 32768)
            //    m_ResizePacket = 4;
            //else
            //    m_ResizePacket = 1;

            //if (m_FileSize % (32768 * m_ResizePacket) == 0)
            //    m_ProcessCount = (m_FileSize / (32768 * m_ResizePacket));
            //else
            //    m_ProcessCount = (m_FileSize / (32768 * m_ResizePacket)) + 1;

            SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);

            //InitControlText();
            SetTerminalToList();
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_FIRMWARE_UPGRADE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_FIRMWARE);

            grbTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_TERMINAL);
            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID_OR_NAME);

            btnSend.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            //btnReTry.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RETRY);

            this.lsvTerminal.Columns.Clear();
            ColumnHeader column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            column.Width = 30;
            column.TextAlign = HorizontalAlignment.Center;
            this.lsvTerminal.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            column.Width = 100;
            column.TextAlign = HorizontalAlignment.Center;
            this.lsvTerminal.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            column.Width = 100;
            column.TextAlign = HorizontalAlignment.Center;
            this.lsvTerminal.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VERSION);
            column.Width = 200;
            column.TextAlign = HorizontalAlignment.Center;
            this.lsvTerminal.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
            column.Width = 50;
            column.TextAlign = HorizontalAlignment.Center;
            this.lsvTerminal.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            column.Width = 100;
            column.TextAlign = HorizontalAlignment.Center;
            this.lsvTerminal.Columns.Add(column);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbTerminal.Font = base.Font;

        }

        private void SetTerminalToList()
        {
            SystemConfig.TerminalInfo.GetTerminals().Sort();
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                ListViewItem item = new ListViewItem();
                item.SubItems.Add(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                item.SubItems.Add(t.Name);
                item.SubItems.Add(t.Version);
                //item.SubItems.Add(row.GetColumn("C_IPAddress").value.ToString());
                //item.SubItems.Add(row.GetColumn("L_Type").value.ToString());
                bool isConnect = t.Status == 0 ? false : true;
                item.Checked = isConnect;
                item.SubItems.Add(isConnect.ToString());
                item.SubItems.Add("");
                lsvTerminal.Items.Add(item);
            }
        }

        void Client_onSocketReceive(object sender, unis.datamodel.SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command != (byte)SocketManager.CMD.SEND_FW)
                return;


            this.SafeInvoke(l => timer_sync.Stop());

            PACKET_HEADER ph = new PACKET_HEADER();
            ph = e.PacketHeader;
            byte[] blockData = new byte[SocketManager.BufferSize];  //new byte[Global.EXTRA_DATASIZE];
            int blockLen = 0;
            int offset = 0;
            // 펌웨어 전송 속도 관련 - MCP040 지원안함
            int nType = 0;
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(m_TerminalID);
            nType = t.Type;

            if (e.PacketHeader.ErrorCode[0] == '0')
            {
                if (e.PacketHeader.Param3[0] == 0x01) // Start
                {
                    if(nType == 0)
                    {
                        m_ProcessingCount = 0;
                        offset = m_ProcessingCount * (SocketManager.PacketDataSize * m_ResizePacket);
                        blockLen = m_FileSize - offset;
                        if (blockLen > (SocketManager.PacketDataSize * m_ResizePacket)) blockLen = SocketManager.PacketDataSize * m_ResizePacket;
                    }
                    else
                    {
                        m_ProcessingCount = 0;
                        offset = m_ProcessingCount * (SocketManager.PacketDataSize_MCP040 * m_ResizePacket);
                        blockLen = m_FileSize - offset;
                        if (blockLen > (SocketManager.PacketDataSize_MCP040 * m_ResizePacket)) blockLen = SocketManager.PacketDataSize_MCP040 * m_ResizePacket;
                    }
                    try
                    {
                        FileStream fs = new FileStream(m_filePath, FileMode.OpenOrCreate, FileAccess.Read);
                        fs.Seek(offset, SeekOrigin.Begin);
                        fs.Read(blockData, 0, blockLen);
                        fs.Close();
                    }
                    catch
                    {
                        this.SafeInvoke(l =>
                            {
                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed;
                                btnSend.Enabled = true;
                            });
                        return;
                    }


                    string strStatus;
                    strStatus = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = strStatus);
                    ph.ClientID = SystemConfig.CID;
                    ph.Param1 = m_ProcessCount;
                    ph.Param2 = m_ProcessingCount;
                    ph.Param3[0] = 0x02; // Data
                    ph.ExtraDataLen = (ushort)blockLen;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = 0;
                    ph.ExtraCheckSum += DataManager.GetExtraCheckSum(blockData, blockLen);
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), blockData, blockLen, false);
                    this.SafeInvoke(l => timer_sync.Start());

                }
                else if (e.PacketHeader.Param3[0] == 0x02) // Data
                {
                    if (e.PacketHeader.Param2 == 0) // End
                    {
                        this.SafeInvoke(l =>
                            {
                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.LightSkyBlue;

                                DBFunction dbFunc = new DBFunction();
                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_FIRMWARE, LOG.PROC_SEND, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), m_fileName);

                                SendFirmwareData();
                            });
                    }
                    else // Continue
                    {
                        if (nType == 0)
                        {
                            m_ProcessingCount = e.PacketHeader.Param2;
                            offset = m_ProcessingCount * (SocketManager.PacketDataSize * m_ResizePacket);
                            blockLen = m_FileSize - offset;
                            if (blockLen > (SocketManager.PacketDataSize * m_ResizePacket)) blockLen = SocketManager.PacketDataSize * m_ResizePacket;

                        }
                        else        // MCP040 속도 지원 안함 
                        {
                            m_ProcessingCount = e.PacketHeader.Param2;
                            offset = m_ProcessingCount * (SocketManager.PacketDataSize_MCP040 * m_ResizePacket);
                            blockLen = m_FileSize - offset;
                            if (blockLen > (SocketManager.PacketDataSize_MCP040 * m_ResizePacket)) blockLen = SocketManager.PacketDataSize_MCP040 * m_ResizePacket;
                        }
                        
                        try
                        {
                            FileStream fs = new FileStream(m_filePath, FileMode.OpenOrCreate, FileAccess.Read);
                            fs.Seek(offset, SeekOrigin.Begin);
                            fs.Read(blockData, 0, blockLen);
                            fs.Close();
                        }
                        catch
                        {
                            this.SafeInvoke(l =>
                           {
                               lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                               lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed;
                               btnSend.Enabled = true;
                           });
                            return;
                        }

                        string strStatus;
                        strStatus = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = strStatus);

                        ph.ClientID = SystemConfig.CID;
                        ph.TerminalID = m_TerminalID;
                        ph.Param1 = m_ProcessCount;
                        ph.Param2 = m_ProcessingCount;
                        ph.Param3[0] = 0x02; // Data
                        ph.ExtraDataLen = (ushort)blockLen;
                        ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                        ph.ExtraCheckSum = 0;
                        ph.ExtraCheckSum += DataManager.GetExtraCheckSum(blockData, blockLen);
                        SocketManager.Client.SendMessage(DataManager.StructToByte(ph), blockData, blockLen, false);

                        this.SafeInvoke(l => timer_sync.Start());
                    }
                }
            }
            else
            {
                this.SafeInvoke(l =>
                {
                    if (Common.IsErrorCode(ph.ErrorCode, (int)ERR.VERSION_ERROR))
                        lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = "Version Error";
                    else
                    {
                        lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = string.Format("Failed(Error:{0})", Common.GetString(e.PacketHeader.ErrorCode));
                        lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed;

                    }

                    bool isExist = false;
                    for (int i = m_TerminalCheckedIndex + 1; i < lsvTerminal.Items.Count; i++)
                    {
                        if (lsvTerminal.Items[i].Checked)
                        {
                            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text);
                            isExist = true;
                            m_TerminalCheckedIndex = i;
                            break;
                        }
                    }
                    if (!isExist)
                    {
                        btnSend.Enabled = true;
                        return;
                    }

                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)SocketManager.CMD.SEND_FW;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = m_TerminalID;
                    ph.Param1 = m_ProcessCount;
                    ph.Param2 = m_FileSize;
                    ph.Param3[0] = 0x01; // Start
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = 0;
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                    timer_sync.Start();


                    lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = Global.strProcessing;
                    lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.LightSkyBlue;

                });

            }

        }

        void SendFirmwareData()
        {
            try
            {
                bool isExist = false;
                for (int i = m_TerminalCheckedIndex + 1; i < lsvTerminal.Items.Count; i++)
                {
                    if (lsvTerminal.Items[i].Checked)
                    {
                        this.SafeInvoke(l => m_TerminalID = Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text));
                        this.SafeInvoke(l => lsvTerminal.Items[i == 0 ? i : i - 1].EnsureVisible());

                        isExist = true;
                        m_TerminalCheckedIndex = i;
                        break;
                    }
                }
                if (!isExist)
                {
                    btnSend.Enabled = true;
                    return;
                }

                Terminal T = SystemConfig.TerminalInfo.GetTerminal(m_TerminalID);
                int nType = T.Type;

                //// MCP040은 펌웨어 전송속도 지원 하지 않음 
                if (nType == 0)
                {
                    // 펌웨어 속도개선
                    if (m_FileSize > 32768 * 32768)
                        m_ResizePacket = 4;
                    else
                        m_ResizePacket = 1;

                    if (m_FileSize % (32768 * m_ResizePacket) == 0)
                        m_ProcessCount = (m_FileSize / (32768 * m_ResizePacket));
                    else
                        m_ProcessCount = (m_FileSize / (32768 * m_ResizePacket)) + 1;
                }
                else
                {
                    if (m_FileSize > 1024 * 1024)
                        m_ResizePacket = 4;
                    else
                        m_ResizePacket = 1;

                    if (m_FileSize % (1024 * m_ResizePacket) == 0)
                        m_ProcessCount = (m_FileSize / (1024 * m_ResizePacket));
                    else
                        m_ProcessCount = (m_FileSize / (1024 * m_ResizePacket)) + 1;
                }

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)unis.socket.SocketManager.CMD.SEND_FW;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = m_TerminalID;
                ph.Param1 = m_ProcessCount;
                ph.Param2 = m_FileSize;
                ph.Param3[0] = 0x01; // Start
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                this.SafeInvoke(l =>
                {
                    lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = Global.strProcessing;
                    lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].BackColor = Color.White;
                }
                );

                timer_sync.Start();
            }
            catch { }
        }

        private void timer_sync_Tick(object sender, EventArgs e)
        {
            timer_sync.Stop();

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
            lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed;
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_FW;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (m_FileSize == 0)
            {
                MessageBoxEx.Show("File size", "File Size = 0");
                return;
            }

            m_TerminalCheckedIndex = -1;
            m_ProcessingCount = 0;
            //m_SkipCount = 0;

            int nCount = 0;
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                lsvTerminal.Items[i].SubItems[5].Text = "";
                if (lsvTerminal.Items[i].Checked)
                    nCount++;

            }

            if (nCount == 0)
            {
                MessageBoxEx.Show("No select", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));// "선택된 단말기가 없습니다");
                return;
            }

            btnSend.Enabled = false;

            SendFirmwareData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            timer_sync.Stop();
            this.Close();
        }

        private void FirmwareUpgradeFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

    }
}
