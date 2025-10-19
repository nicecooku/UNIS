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
using System.Runtime.InteropServices;

namespace unis.presentation.view.employee
{
#if _UNIS_BASIC
    public partial class RegFaceFm : BasicStyle3Fm_Basic
#else
    public partial class RegFaceFm : BasicStyle3Fm
#endif
    {
        int m_nStepNum;		// 총 등록 단계 개수
        int m_nCurrStep;	// 현재 진행 스텝

        FACE_DATA m_fd;
        public byte[] m_pFaceData = new byte[SIZE.FACE];
        public int m_faceLen = 0;

        bool m_isFaceRegisting = false;

        SocketFunction m_sockFunc;

        public RegFaceFm()
        {
            InitializeComponent();
            //InitControlText();

            btnStart.Enabled = true;
            btnCancel.Enabled = false;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

            byte retVal;
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_AuthValue = new byte[4]; byte[] l_AuthValue = new byte[4];

            string strQ = "order by L_ID"; //= "where L_AuthType > 3 and L_AuthType < 8 order by L_ID";

            /*
            if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자                    
                strQ = string.Format("Where L_AuthType > 3 and L_AuthType < 8 and C_Office = '{0}' order by L_ID", SystemConfig.LogonInfo.cOffice);
            else
                strQ = "where L_AuthType > 3 and L_AuthType < 8 order by L_ID";
            */
            if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자                    
                strQ = string.Format("Where C_Office = '{0}' order by L_ID", SystemConfig.LogonInfo.cOffice);

            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("tTerminal", 3, strQ,
                        "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                        "L_AuthType", UDBClient.DefColType.COL_LONG, d_AuthValue, d_AuthValue.Length, l_AuthValue);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Array.Clear(d_id, 0, d_id.Length);
                    Array.Clear(d_name, 0, d_name.Length);

                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        TERMINAL_AUTHPROPERTY tAuthType = new TERMINAL_AUTHPROPERTY();
                        ushort AuthValue = (ushort)BitConverter.ToUInt16(d_AuthValue, 0);
                        tAuthType.SetShort(AuthValue); // 단말기가 지원하는 인증 타입

                        if(tAuthType.bFace)
                        {
                            int TerminalID = BitConverter.ToInt32(d_id, 0);
                            string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                            string strTN = string.Format("{0} : {1}", TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                            cbbTerminal.Items.Add(strTN);
                            if (TerminalID == SystemConfig.RemoteConfig.General.FaceRegTerminal)
                                cbbTerminal.Text = string.Format("{0} : {1}", TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);

                        }

                    }
                }
                if (SystemConfig.RemoteConfig.General.FaceRegTerminal == 0)
                    cbbTerminal.SelectedIndex = 0;
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            /* 메모리DB 사용 방식
            cbbTerminal.Sorted = true; // 왜 메모리DB가 sorting 이 안되어 있을까? 이재우
            string strName = "";
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                if (t.AuthType > 3 && t.AuthType < 8)
                {
                    string strTN = string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
                    cbbTerminal.Items.Add(strTN);
                    if (t.ID == SystemConfig.RemoteConfig.General.FaceRegTerminal)
                        strName = t.Name;
                        //cbbTerminal.Text = string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
                }
            }
            if (SystemConfig.RemoteConfig.General.FaceRegTerminal == 0)
                cbbTerminal.SelectedIndex = 0;
            else
                cbbTerminal.Text = string.Format("{0} : {1}", SystemConfig.RemoteConfig.General.FaceRegTerminal.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
            */

        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.SEND_FACE_REG)
            {
                this.SafeInvoke(s => timer_sync.Stop());
                if (e.PacketHeader.ErrorCode[0] != '0')
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                    this.SafeInvoke(s => btnStart.Enabled = true);
                    return;
                }

                if (e.PacketHeader.Param3[1] == 1)   //cancel
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_REG_CANCELED));
                    this.SafeInvoke(s => btnStart.Enabled = true);
                    this.SafeInvoke(s => btnCancel.Enabled = false);
                    m_isFaceRegisting = false;
                    return;
                }
                else if (e.PacketHeader.Param3[1] == 2)  //다른 작업중
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_REGFACE_FAIL_START));
                    this.SafeInvoke(s => btnStart.Enabled = true);
                    this.SafeInvoke(s => btnCancel.Enabled = false);
                    m_isFaceRegisting = false;
                    return;
                }

                m_nStepNum = e.PacketHeader.Param1;
                m_nCurrStep = e.PacketHeader.Param2;

                this.SafeInvoke(l => progressBar1.Maximum = m_nStepNum);

                if (m_nCurrStep == 0)
                {
                    // 시작
                    this.SafeInvoke(l => progressBar1.Value = m_nCurrStep);

                    m_fd = new FACE_DATA();
                    m_fd.Length = Marshal.SizeOf(m_fd);
                    m_fd.FaceInfo = new FACE_BLOCK[m_nStepNum];
                    m_fd.FaceNumber = 0;
                }
                if (e.ExtraData.Length > 0 && e.ExtraData[0] == 0x08)
                {
                    // Face
                    int len = 0;

                    byte[] bArr = new byte[2];
                    bArr[0] = e.ExtraData[1];
                    bArr[1] = e.ExtraData[2];
                    len = BitConverter.ToInt16(bArr, 0);


                    m_fd.FaceInfo[m_nCurrStep] = new FACE_BLOCK();
                    m_fd.FaceInfo[m_nCurrStep].Data = new byte[len];
                    m_fd.FaceInfo[m_nCurrStep].Length = len;

                    bArr = new byte[len];
                    Common.memcpy(bArr, 0, e.ExtraData, 3, len);
                    m_fd.FaceInfo[m_nCurrStep].Data = (byte[])bArr.Clone();
                    //unis.common.converter.DataManager.ByteToStruct(bArr, m_fd.FaceInfo[m_nCurrStep].Data);
                    m_fd.FaceNumber++;

                    this.SafeInvoke(l => progressBar1.Value = m_fd.FaceNumber);

                    if (m_nStepNum == 3)
                    {
                        // 간편 등록
                        switch (m_nCurrStep)
                        {
                            case 0: pcbFace.Image = unis.presentation.Properties.Resources.face_uup; break;
                            case 1: pcbFace.Image = unis.presentation.Properties.Resources.face_ddown; break;
                            //case 2 : m_stFaceImage.SetBitmap((HBITMAP)m_img_ddown); break;
                        }
                    }
                    else
                    {
                        // 일반 등록
                        switch (m_nCurrStep)
                        {
                            case 0: pcbFace.Image = unis.presentation.Properties.Resources.face_up; break;
                            case 1: pcbFace.Image = unis.presentation.Properties.Resources.face_uup; break;
                            case 2: pcbFace.Image = unis.presentation.Properties.Resources.face_down; break;
                            case 3: pcbFace.Image = unis.presentation.Properties.Resources.face_ddown; break;
                            //case 4 : m_stFaceImage.SetBitmap((HBITMAP)m_img_ddown); break;
                        }
                    }

                }
                if (m_nCurrStep == m_nStepNum - 1)
                {
                    // 완료
                    int idx = 4;

                    Common.memcpy(m_pFaceData, idx, m_fd.FaceType, 0, 4); idx += 4;
                    Common.memcpy(m_pFaceData, idx, m_fd.FaceNumber, 0, 4); idx += 4;
                    for (int i = 0; i < m_fd.FaceNumber; i++)
                    {
                        Common.memcpy(m_pFaceData, idx, m_fd.FaceInfo[i].Length, 0, 4); idx += 4;
                        idx += 4; // Reserved
                        Common.memcpy(m_pFaceData, idx, m_fd.FaceInfo[i].Data, 0, m_fd.FaceInfo[i].Length); idx += m_fd.FaceInfo[i].Length;

                        if (i != 0 && !chkAllowSimilarFace.Checked)
                            m_sockFunc.SendRequestDuplicateFaceCheck((byte[])m_fd.FaceInfo[i].Data.Clone(), m_fd.FaceInfo[i].Length);
                    }
                    Common.memcpy(m_pFaceData, 0, idx, 0, 4);
                    m_faceLen = idx;

                    InitFaceData(m_fd);
                    this.SafeInvoke(l =>
                    {
                        btnStart.Enabled = true;
                        btnCancel.Enabled = false;

                        btnStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RETRY);
                        btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OK);

                        MessageBoxEx.Show(this, MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    });


                    m_isFaceRegisting = false;
                }
                return;

            }
            else if (e.PacketHeader.Command == (byte)SocketManager.CMD.REQUEST_DUPLICATE_FACE)
            {
                if (e.PacketHeader.Param2 > 0)
                { // 중복  
                    DBFunction dbFunc = new DBFunction();
                    User usr = dbFunc.GetUser(e.PacketHeader.Param2);
                    //User usr = SystemConfig.UserInfo.GetUser(e.PacketHeader.Param2);
                    if (usr != null)
                    {
                        string str = string.Format("{0}! ID:{1}, Name:{2}", MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_REG_FACE), usr.ID, usr.Name);
                        //MessageBoxEx.Show(this, str, "", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        this.SafeInvoke(l =>
                        {
                            lblMsg.Text = str;
                            btnStart.Enabled = true;
                            btnCancel.Enabled = true;
                            btnClose.Enabled = false;
                            btnStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RETRY);
                            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

                            m_faceLen = 0;
                            m_pFaceData = null;
                        });
                    }
                }

            }

        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REGFACE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_REGFACE);

            chkRegFaceCount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_5FACE);
            chkAllowSimilarFace.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALLOW_SIMILAR_FACE);

            btnStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_START);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

        }

        public override void InitFont()
        {
#if _UNIS_BASIC
            // [시작]
            btnStart.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnStart.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnStart.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnStart.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
#endif
            base.InitFont();
        }

        void InitFaceData(FACE_DATA fd)
        {
            m_nStepNum = 0;
            m_nCurrStep = 0;

            if (fd != null && fd.FaceInfo != null)
            {
                for (int i = 0; i < fd.FaceNumber; i++)
                {
                    if (fd.FaceInfo[i].Data != null)
                    {
                        //delete[] fd.FaceInfo[i].Data;
                        m_fd.FaceInfo[i].Data = null;
                    }
                }
                //delete[] fd->FaceInfo;
                fd.FaceInfo = null;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string strTerminal = cbbTerminal.Text.Split(new char[] { ':' })[0];
            if (string.IsNullOrEmpty(strTerminal)) return;
            int nTerminal = Convert.ToInt32(strTerminal);
            if (nTerminal < 1) return;

            btnStart.Enabled = false;
            btnCancel.Enabled = true;

            //m_stFaceImage.SetBitmap((HBITMAP)m_img_start);

            m_nCurrStep = 0;
            m_nStepNum = 0;
            m_faceLen = 0;
            m_pFaceData = new byte[SIZE.FACE];
            progressBar1.Value = 0;

            //WritePrivateProfileString("Client Config", "FaceRegTerminal", szTerminal, theApp.m_szINIPath);
            SystemConfig.RemoteConfig.General.FaceRegTerminal = nTerminal;

            if (m_sockFunc == null) m_sockFunc = new SocketFunction();

            m_sockFunc.SendRegFace(nTerminal, 0x00, chkRegFaceCount.Checked ? (byte)1 : (byte)0);
            //PACKET_HEADER ph = new PACKET_HEADER();
            //ph.Start = SocketManager.START_MARK; //0x21;
            //ph.Command = (byte)SocketManager.CMD.SEND_FACE_REG;
            //ph.ClientID = SystemConfig.CID;
            //ph.TerminalID = nTerminal;
            //ph.Param1 = 0;
            //ph.Param2 = 0;
            //ph.Param3[0] = 0x00; // Registration Type (N/A)
            //ph.Param3[1] = 0x00; // Start
            //ph.Param3[3] = chkRegFaceCount.Checked ? (byte)1 : (byte)0; // 0:얼굴3개등록, 1:얼굴5개등록
            //ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
            //ph.HeaderCheckSum = unis.common.converter.DataManager.GetHeaderCheckSum(unis.common.converter.DataManager.StructToByte(ph));
            //ph.ExtraCheckSum = 0;
            //SocketManager.Client.SendMessage(unis.common.converter.DataManager.StructToByte(ph), false);


            btnStart.Enabled = false;
            m_isFaceRegisting = true;

            //timer_sync.Start();  by cider

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            timer_sync.Stop();

            btnStart.Enabled = true;
            btnCancel.Enabled = false;
            btnClose.Enabled = true;

            // 진행중이던 작업이 있는 경우 메모리 초기화
            InitFaceData(m_fd);

            m_nCurrStep = 0;
            progressBar1.Value = 0;

            FaceRegCancel();

            m_faceLen = 0;
            m_pFaceData = null;
        }

        private void FaceRegCancel()
        {
            if (!m_isFaceRegisting) return;

            string strTerminal = cbbTerminal.Text.Split(new char[] { ':' })[0];
            if (string.IsNullOrEmpty(strTerminal)) return;
            int nTerminal = Convert.ToInt32(strTerminal);
            if (nTerminal < 1) return;

            //PACKET_HEADER ph = new PACKET_HEADER();
            //ph.Start = SocketManager.START_MARK; //0x21;
            //ph.Command = (byte)SocketManager.CMD.SEND_FACE_REG;
            //ph.ClientID = SystemConfig.CID;
            //ph.TerminalID = nTerminal;
            //ph.Param1 = 0;
            //ph.Param2 = 0;
            //ph.Param3[0] = 0x00; // Registration Type (N/A)
            //ph.Param3[1] = 0x01; // Cancel
            //ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
            //ph.HeaderCheckSum = unis.common.converter.DataManager.GetHeaderCheckSum(unis.common.converter.DataManager.StructToByte(ph));
            //ph.ExtraCheckSum = 0;
            //SocketManager.Client.SendMessage(unis.common.converter.DataManager.StructToByte(ph), false);
            m_sockFunc.SendRegFace(nTerminal, 0x01, chkRegFaceCount.Checked ? (byte)1 : (byte)0);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void timer_sync_Tick(object sender, EventArgs e)
        {
            string strTerminal = cbbTerminal.Text.Split(new char[] { ':' })[0];
            if (string.IsNullOrEmpty(strTerminal)) return;
            int nTerminal = Convert.ToInt32(strTerminal);
            if (nTerminal < 1) return;

            timer_sync.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_FACE_REG;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = nTerminal;
            ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT); // Server Response TimeOut
            ph.ExtraDataLen = 0;
            Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
        }

        private void RegFaceFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            FaceRegCancel();

            if (timer_sync != null)
                timer_sync.Stop();

            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }




    }
}
