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
using System.IO;
using unis.common.converter;
using System.Runtime.InteropServices;

namespace unis.presentation.view.terminal
{
    public partial class SendUserFileToTerminalFm : BasicStyle3Fm
    {
        Size m_orSize = new System.Drawing.Size(616, 235);
        Size m_exSize = new System.Drawing.Size(616, 686);

        public string m_filePath, m_FileName;
        int m_FileSize, m_ResizePacket, m_ProcessCount, m_TerminalCheckedIndex, /*m_SkipCount,*/ m_ProcessingCount, m_TerminalID;
        int m_nTypeIndex;

        public SendUserFileToTerminalFm()
        {
            InitializeComponent();

            this.ClientSize = m_orSize;


            //InitControlText();

            //======================================
            // 위치변경 191108 otk
            //======================================
            // png, gif 파일 추가 요청 191108 otk
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TEXT_DEFINED_FILE));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BACKGROUND_FILE));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BACKGROUND_FILE_PNG));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BACKGROUND_FILE_GIF));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SUCCESS_VOICE_FILE));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FAIL_VOICE_FILE));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MOVIE_FILE));
            cbbType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ALL_FILE));
            //======================================

            cbbType.SelectedIndex = 0;
            m_nTypeIndex = 0;

            txtFile.WaterMarkContensText = "Select user file";

            SetTerminalToList();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_USERFILE_DOWNLOAD);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_DOWNLOADFILE);

            // Text 변경
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            lblType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILE_TYPE);
            lblFile.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILE_PATH);
            btnOk.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);

            grbTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_TERMINAL);
            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID_OR_NAME);
            btnSend.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbFind.Font = base.Font;
            grbTerminal.Font = base.Font;

            this.btnOk.Font = Font;
            this.btnClose.Font = Font;
            this.btnFind.Font = new Font(SystemConfig.RemoteConfig.General.FontName, 9, FontStyle.Regular);
        }

        private void cbbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cbbType.SelectedIndex == 0)
            //{
            //    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_DEFINEDTEXT);
            //}
            //else if (cbbType.SelectedIndex == 1)
            //{
            //    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_BACKIMG);
            //}
            //else if (cbbType.SelectedIndex == 2)
            //{
            //    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_SUCCESSVOICE);
            //}
            //else if (cbbType.SelectedIndex == 3)
            //{
            //    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_FILEVOICE);
            //}
            //else if (cbbType.SelectedIndex == 4)
            //{
            //    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_MOVIEFILE);
            //}
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string strDefExt, strFilter;
            //string strFiles;
            if (cbbType.SelectedIndex == 0)
            {
                m_nTypeIndex = 0;
                strDefExt = "CSV";
                //strFiles = "*.csv";
                strFilter = "Text files (*.csv)|*.csv|All files (*.*)|*.*";
            }
            else if (cbbType.SelectedIndex == 1)
            {
                m_nTypeIndex = 1;
                strDefExt = "JPG";
                //strFiles = "*.jpg";
                strFilter = "Image files (*.jpg)|*.jpg";
            }

            // png, gif 파일 추가 요청 191108 otk
            else if (cbbType.SelectedIndex == 2)
            {
                m_nTypeIndex = 6;
                strDefExt = "PNG";
                strFilter = "Image files (*.png)|*.png";
            }
            else if (cbbType.SelectedIndex == 3)
            {
                m_nTypeIndex = 7;
                strDefExt = "GIF";
                strFilter = "Image files (*.gif)|*.gif";
            }
            else if (cbbType.SelectedIndex == 4)
            {
                m_nTypeIndex = 2;
                strDefExt = "WAV";
                //strFiles = "*.wav";
                strFilter = "Sound files (*.wav)|*.wav";
            }
            else if (cbbType.SelectedIndex == 5)
            {
                m_nTypeIndex = 3;
                strDefExt = "WAV";
                //strFiles = "*.wav";
                strFilter = "Sound files (*.wav)|*.wav";
            }
            else if (cbbType.SelectedIndex == 6)
            {
                m_nTypeIndex = 4;
                strDefExt = "MP4";
                //strFiles = "*.mp4";
                strFilter = "Movie files (*.mp4)|*.mp4";
            }
            else if (cbbType.SelectedIndex == 7)
            {
                m_nTypeIndex = 5;
                strDefExt = "All files";
                //strFiles = "*.mp4";
                strFilter = "All files (*.*)|*.*";
            }
            else
                return;

            OpenFileDialog openFileDlg = new OpenFileDialog();
            openFileDlg.RestoreDirectory = true;
            openFileDlg.Title = strDefExt;
            //openFileDlg.InitialDirectory = @"C:\";
            openFileDlg.Filter = strFilter;// "bin file(*.bin)|*.bin|All File(*.*)|*.*";
            openFileDlg.FilterIndex = 1;
            openFileDlg.Multiselect = false;
            openFileDlg.RestoreDirectory = true;
            if (openFileDlg.ShowDialog(this) == DialogResult.OK)
            {
                txtFile.Text = openFileDlg.FileName;
                m_FileName = openFileDlg.SafeFileName.ToLower();
            }
        }

        private void SetTerminalToList()
        {
            SystemConfig.TerminalInfo.Sort();
            List<Terminal> tList = SystemConfig.TerminalInfo.GetTerminals();
            for (int i = 0; i < tList.Count; i++)
            {
                ListViewItem item = new ListViewItem();
                item.SubItems.Add(tList[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                item.SubItems.Add(tList[i].Name);
                bool isConnect = tList[i].Status == 0 ? false : true;
                item.Checked = isConnect;
                //item.SubItems.Add(isConnect.ToString());
                item.SubItems.Add("");
                lsvTerminal.Items.Add(item);
            }
        }

        private void SendUserFileToTerminalFm_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Pen clear_flight_line_pen = new System.Drawing.Pen(System.Drawing.Color.LightGray, (float)1);
            //System.Drawing.Graphics formGraphics;
            //formGraphics = this.CreateGraphics();
            e.Graphics.DrawLine(clear_flight_line_pen, 0, 177, this.Width, 177); //heading_last
            //formGraphics.DrawLine(clear_flight_line_pen, 0, 2, pnlTitle.Width, 2); //heading_last
            clear_flight_line_pen.Dispose();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string fileName = txtFile.Text.ToLower();
            if (string.IsNullOrEmpty(fileName)) return;
            //if (cbbType.SelectedIndex == 0 && (fileName.Remove(0, fileName.Length - 4) != ".csv" || fileName.Remove(0, fileName.Length - 4) != ".xml"))
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
            //    return;
            //}
            //else 
             if (m_nTypeIndex == 1 && fileName.Remove(0, fileName.Length - 4) != ".jpg")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
                return;
            }
            else if (m_nTypeIndex == 2 && fileName.Remove(0, fileName.Length - 4) != ".wav")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
                return;
            }
            else if (m_nTypeIndex == 3 && fileName.Remove(0, fileName.Length - 4) != ".wav")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
                return;
            }
            else if (m_nTypeIndex == 4 && fileName.Remove(0, fileName.Length - 4) != ".mp4")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
                return;
            }
            // png, gif 파일 추가 요청 191108 otk
            else if (m_nTypeIndex == 6 && fileName.Remove(0, fileName.Length - 4) != ".png")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
                return;
            }
            else if (m_nTypeIndex == 7 && fileName.Remove(0, fileName.Length - 4) != ".gif")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_TYPE));
                return;
            }

            m_filePath = txtFile.Text;


            System.IO.FileInfo finfo = new System.IO.FileInfo(txtFile.Text);
            m_FileSize = (int)finfo.Length;

            m_ResizePacket = 1;

            //if (m_FileSize % (1024 * m_ResizePacket) == 0)
            //    m_ProcessCount = (m_FileSize / (1024 * m_ResizePacket));
            //else
            //    m_ProcessCount = (m_FileSize / (1024 * m_ResizePacket)) + 1;

            if (m_FileSize % (32768 * m_ResizePacket) == 0)
                m_ProcessCount = (m_FileSize / (32768 * m_ResizePacket));
            else
                m_ProcessCount = (m_FileSize / (32768 * m_ResizePacket)) + 1;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

            grbFind.Enabled = false;
            btnOk.Visible = false;
            this.ClientSize = m_exSize;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            this.Close();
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
                lsvTerminal.Items[i].SubItems[3].Text = "";
                if (lsvTerminal.Items[i].Checked)
                    nCount++;

            }

            if (nCount == 0)
            {
                MessageBoxEx.Show("No select", "There is no selected terminal.");
                return;
            }

            SendUserFileData();
        }

        void SendUserFileData()
        {
            try
            {
                // 다음 단말기 찾기
                bool isExist = false;
                for (int i = m_TerminalCheckedIndex + 1; i < lsvTerminal.Items.Count; i++)
                {
                    if (lsvTerminal.Items[i].Checked)
                    {
                        m_TerminalID = Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text);
                        lsvTerminal.Items[i == 0 ? i : i - 1].EnsureVisible();

                        isExist = true;
                        m_TerminalCheckedIndex = i;
                        break;
                    }
                }
                if (!isExist) return;

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)SocketManager.CMD.USER_FILE_DOWNLOAD;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = m_TerminalID;
                ph.Param1 = m_ProcessCount;
                ph.Param2 = m_FileSize;
                ph.Param3[0] = 0x01; // Start
                ph.ExtraDataLen = 20; // type(4)+filename(15)+NULL(1)
                byte[] extData = new byte[20];
                //memcpy(&extData[0], &m_nFileType, 4);                
                //=====================================
                // Index 처리 변경 191108 otk
                //=====================================
                //IntPtr tmp = (IntPtr)(cbbType.SelectedIndex + 1);
                IntPtr tmp = (IntPtr)(m_nTypeIndex + 1);
                //=====================================
                Marshal.WriteIntPtr(extData, 0, tmp);
                //memcpy(&extData[4], m_szFileName, SIZE_FILENAME); // 15
                byte[] tmpArr = Encoding.Default.GetBytes(m_FileName);
                Buffer.BlockCopy(tmpArr, 0, extData, 4, tmpArr.Length < SIZE.FILENAME ? tmpArr.Length : SIZE.FILENAME);  // 기존 코드에는 ?로 15바이트 초기화 되어 있음

                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(extData, ph.ExtraDataLen);
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), extData, ph.ExtraDataLen, false);

                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = Global.strProcessing;

                timer1.Start();
            }
            catch { }
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command != (byte)SocketManager.CMD.USER_FILE_DOWNLOAD)
                return;

            timer1.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph = e.PacketHeader;
            byte[] blockData = new byte[SocketManager.BufferSize];  //new byte[Global.EXTRA_DATASIZE];
            int blockLen = 0;
            int offset = 0;

            if (e.PacketHeader.ErrorCode[0] == '0')
            {
                if (e.PacketHeader.Param3[0] == 0x01) // Start
                {
                    m_ProcessingCount = 0;
                    //m_SkipCount = 0;
                    offset = m_ProcessingCount * (SocketManager.PacketDataSize * m_ResizePacket);
                    blockLen = m_FileSize - offset;
                    if (blockLen > (SocketManager.PacketDataSize * m_ResizePacket))
                        blockLen = SocketManager.PacketDataSize * m_ResizePacket;

                    //blockData = new byte[blockLen+1];
                    //fseek(fp_firmware, offset, SEEK_SET);
                    //if (!fread(blockData, 1, blockLen, fp_firmware))
                    //{
                    //    if (fp_firmware) fclose(fp_firmware);
                    //    fp_firmware = NULL;
                    //    m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, MultiLanguage.GetText(MultiLanUnique.LAN_FAIL));
                    //    return 0L;
                    //}

                    try
                    {
                        FileStream fs = new FileStream(m_filePath, FileMode.OpenOrCreate, FileAccess.Read);
                        fs.Seek(offset, SeekOrigin.Begin);
                        if (fs.Read(blockData, 0, blockLen) < 1)
                        {
                            fs.Close();
                            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = string.Format("{0}(Error:{1}", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), ERR.FILE_ERROR));
                            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed);
                            return;
                        }
                        fs.Close();
                    }
                    catch
                    {
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed);
                        return;
                    }

                    string strStatus;
                    strStatus = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = strStatus);

                    ph.ClientID = SystemConfig.CID;
                    //ph.TerminalID = m_gateId;
                    ph.Param1 = m_ProcessCount;
                    ph.Param2 = m_ProcessingCount;
                    ph.Param3[0] = 0x02; // Data
                    ph.ExtraDataLen = (ushort)blockLen;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = 0;
                    ph.ExtraCheckSum += DataManager.GetExtraCheckSum(blockData, blockLen);
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), blockData, blockLen, false);
                    timer1.Start();
                }
                else if (e.PacketHeader.Param3[0] == 0x02) // Data
                {
                    if (e.PacketHeader.Param2 == 0) // End
                    {
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.LightSkyBlue);

                        DBFunction dbFunc = new DBFunction();
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL, LOG.DETAIL_USERFILE, LOG.PROC_SEND, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), m_FileName);

                        this.SafeInvoke(s => SendUserFileData());
                    }
                    else // Continue
                    {
                        m_ProcessingCount = ph.Param2;
                        offset = m_ProcessingCount * (SocketManager.PacketDataSize * m_ResizePacket);
                        blockLen = m_FileSize - offset;
                        if (blockLen > (SocketManager.PacketDataSize * m_ResizePacket)) blockLen = SocketManager.PacketDataSize * m_ResizePacket;

                        try
                        {
                            FileStream fs = new FileStream(m_filePath, FileMode.OpenOrCreate, FileAccess.Read);
                            fs.Seek(offset, SeekOrigin.Begin);
                            if (fs.Read(blockData, 0, blockLen) < 1)
                            {
                                fs.Close();
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = string.Format("{0}(Error:{1}", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), ERR.FILE_ERROR));
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed);
                                return;
                            }
                            fs.Close();
                        }
                        catch
                        {
                            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed);
                            return;
                        }

                        string strStatus;
                        strStatus = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = strStatus);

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
                        timer1.Start();
                    }
                }
            }
            else
            {
                if (Common.IsErrorCode(ph.ErrorCode, (int)ERR.VERSION_ERROR))
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = "Version Error");
                else
                {
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = string.Format("Failed(Error:{0})", Common.GetString(e.PacketHeader.ErrorCode)));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed);

                }

                this.SafeInvoke(s => SendUserFileData());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
            lsvTerminal.Items[m_TerminalCheckedIndex].BackColor = Color.OrangeRed;

            bool isExist = false;
            for (int i = m_TerminalCheckedIndex + 1; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].Checked)
                {
                    m_TerminalID = Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text);
                    lsvTerminal.Items[i - 1].EnsureVisible();

                    isExist = true;
                    m_TerminalCheckedIndex = i;
                    break;
                }
            }
            if (!isExist) return;

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = Global.strProcessing;
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.USER_FILE_DOWNLOAD;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            //ph.Param1 = m_ProcessCount;
            //ph.Param2 = m_FileSize;
            //ph.Param3[0] = 0x01; // Start
            IntPtr tmp = (IntPtr)((int)ERR.RESPONSE_TIMEOUT);
            Marshal.WriteIntPtr(ph.ErrorCode, 0, tmp);
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            //ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
            timer1.Start();
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                for (int i = 0; i < lsvTerminal.Items.Count; i++)
                {
                    if (lsvTerminal.Items[i].SubItems[1].Text == txtFind.Text || lsvTerminal.Items[i].SubItems[2].Text == txtFind.Text)
                    {
                        lsvTerminal.Items[i].EnsureVisible();
                        lsvTerminal.Items[i].Selected = true;
                        lsvTerminal.Items[i].Focused = true;
                    }
                }

            }
        }

        private void SendUserFileToTerminalFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

    }
}
