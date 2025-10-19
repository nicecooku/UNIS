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
    public partial class RegIrisFm : BasicStyle3Fm_Basic
#else
    public partial class RegIrisFm : BasicStyle3Fm
#endif
    {
        int m_nStepNum;		// 총 등록 단계 개수(홍채는 기본 1개 사용)
        int m_nCurrStep;	// 현재 진행 스텝

        IRIS_DATA m_irisd;
        public byte[] m_pIrisData = new byte[SIZE.IRIS];
        public int m_irisLen = 0;

        bool m_isIrisRegisting = false;

        SocketFunction m_sockFunc;

        public RegIrisFm()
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
                    Array.Clear(d_AuthValue, 0, d_AuthValue.Length);

                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        TERMINAL_AUTHPROPERTY tAuthType = new TERMINAL_AUTHPROPERTY();
                        ushort AuthValue = (ushort)BitConverter.ToUInt16(d_AuthValue, 0);
                        tAuthType.SetShort(AuthValue); // 단말기가 지원하는 인증 타입

                        if(tAuthType.bIris)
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
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.SEND_IRIS_REG)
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
                    m_isIrisRegisting = false;
                    return;
                }
                else if (e.PacketHeader.Param3[1] == 2)  //다른 작업중
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_REGFACE_FAIL_START));
                    this.SafeInvoke(s => btnStart.Enabled = true);
                    this.SafeInvoke(s => btnCancel.Enabled = false);
                    m_isIrisRegisting = false;
                    return;
                }

                m_nStepNum = e.PacketHeader.Param1;
                m_nCurrStep = e.PacketHeader.Param2;

                this.SafeInvoke(l => progressBar1.Maximum = m_nStepNum);

                if (m_nCurrStep == 0)
                {
                    // 시작
                    this.SafeInvoke(l => progressBar1.Value = m_nCurrStep);

                    m_irisd = new IRIS_DATA();
                    m_irisd.Length = Marshal.SizeOf(m_irisd);
                    m_irisd.IrisInfo = new IRIS_BLOCK[m_nStepNum];
                    m_irisd.IrisNumber = 0;
                }
                if (e.ExtraData.Length > 0 && e.ExtraData[0] == 0x0A)
                {
                    // Iris
                    int DataType;
                    int Index = 0;
                    int Pos = 0;
                    while (e.ExtraData.Length > Index)
                    {
                        int len = 0;
                        DataType = e.ExtraData[Pos]; Pos++;
                        byte[] bArr = new byte[2];
                        bArr[0] = e.ExtraData[Pos]; Pos++;
                        bArr[1] = e.ExtraData[Pos]; Pos++;
                        len = BitConverter.ToInt16(bArr, 0);

                        m_irisd.IrisInfo[m_irisd.IrisNumber] = new IRIS_BLOCK();
                        m_irisd.IrisInfo[m_irisd.IrisNumber].Data = new byte[len];
                        m_irisd.IrisInfo[m_irisd.IrisNumber].Length = len;

                        bArr = new byte[len];
                        Common.memcpy(bArr, 0, e.ExtraData, Pos, len); Pos += len;
                        m_irisd.IrisInfo[m_irisd.IrisNumber].Data = (byte[])bArr.Clone();
                        //unis.common.converter.DataManager.ByteToStruct(bArr, m_irisd.IrisInfo[m_nCurrStep].Data);
                        m_irisd.IrisNumber++;

                        this.SafeInvoke(l => progressBar1.Value = m_irisd.IrisNumber);
                        Index += Pos;
                    }


                }
                if (m_irisd.IrisNumber == m_nStepNum)
                {
                    // 완료
                    int idx = 4;

                    // Record Format = Total Length(4) + Iris Type(4) + Iris Count(4) + Data(n)
                    // Data Format = Length(4) + Reserved(4) + Iris Data(n)

                    Common.memcpy(m_pIrisData, idx, m_irisd.IrisType, 0, 4); idx += 4;
                    Common.memcpy(m_pIrisData, idx, m_irisd.IrisNumber, 0, 4); idx += 4;
                    for (int i = 0; i < m_irisd.IrisNumber; i++)
                    {
                        Common.memcpy(m_pIrisData, idx, m_irisd.IrisInfo[i].Length, 0, 4); idx += 4;
                        idx += 4; // Reserved
                        Common.memcpy(m_pIrisData, idx, m_irisd.IrisInfo[i].Data, 0, m_irisd.IrisInfo[i].Length); idx += m_irisd.IrisInfo[i].Length;

                        if (i != 0 && !chkAllowSimilarIris.Checked)
                            m_sockFunc.SendRequestDuplicateFaceCheck((byte[])m_irisd.IrisInfo[i].Data.Clone(), m_irisd.IrisInfo[i].Length);
                    }
                    Common.memcpy(m_pIrisData, 0, idx, 0, 4);
                    m_irisLen = idx;

                    InitIrisData(m_irisd);
                    this.SafeInvoke(l =>
                    {
                        btnStart.Enabled = true;
                        btnCancel.Enabled = false;

                        btnStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RETRY);
                        btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OK);

                        MessageBoxEx.Show(this, MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    });


                    m_isIrisRegisting = false;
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
                        string str = string.Format("{0}! ID:{1}, Name:{2}", MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_REG_IRIS), usr.ID, usr.Name);
                        //MessageBoxEx.Show(this, str, "", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        this.SafeInvoke(l =>
                        {
                            lblMsg.Text = str;
                            btnStart.Enabled = true;
                            btnCancel.Enabled = true;
                            btnClose.Enabled = false;
                            btnStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RETRY);
                            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

                            m_irisLen = 0;
                            m_pIrisData = null;
                        });
                    }
                }

            }

        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REGIRIS);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_REGIRIS);

            //chkRegIrisCount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_5FACE);
            chkAllowSimilarIris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALLOW_SIMILAR_IRIS);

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

        void InitIrisData(IRIS_DATA fd)
        {
            m_nStepNum = 0;
            m_nCurrStep = 0;

            if (fd != null && fd.IrisInfo != null)
            {
                for (int i = 0; i < fd.IrisNumber; i++)
                {
                    if (fd.IrisInfo[i].Data != null)
                    {
                        //delete[] fd.IrisInfo[i].Data;
                        m_irisd.IrisInfo[i].Data = null;
                    }
                }
                //delete[] fd->IrisInfo;
                fd.IrisInfo = null;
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
            m_irisLen = 0;
            m_pIrisData = new byte[SIZE.FACE];
            progressBar1.Value = 0;

            //WritePrivateProfileString("Client Config", "FaceRegTerminal", szTerminal, theApp.m_szINIPath);
            SystemConfig.RemoteConfig.General.FaceRegTerminal = nTerminal;

            if (m_sockFunc == null) m_sockFunc = new SocketFunction();

            m_sockFunc.SendRegIris(nTerminal, 0x00, 1);
              btnStart.Enabled = false;
            m_isIrisRegisting = true;

            //timer_sync.Start();  by cider
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            timer_sync.Stop();

            btnStart.Enabled = true;
            btnCancel.Enabled = false;
            btnClose.Enabled = true;

            // 진행중이던 작업이 있는 경우 메모리 초기화
            InitIrisData(m_irisd);

            m_nCurrStep = 0;
            progressBar1.Value = 0;

            IrisRegCancel();

            m_irisLen = 0;
            m_pIrisData = null;
        }

        private void IrisRegCancel()
        {
            if (!m_isIrisRegisting) return;

            string strTerminal = cbbTerminal.Text.Split(new char[] { ':' })[0];
            if (string.IsNullOrEmpty(strTerminal)) return;
            int nTerminal = Convert.ToInt32(strTerminal);
            if (nTerminal < 1) return;

            m_sockFunc.SendRegIris(nTerminal, 0x01, 1);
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
            ph.Command = (byte)SocketManager.CMD.SEND_IRIS_REG;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = nTerminal;
            ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT); // Server Response TimeOut
            ph.ExtraDataLen = 0;
            Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
        }

        private void RegIrisFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            IrisRegCancel();

            if (timer_sync != null)
                timer_sync.Stop();

            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }




    }
}
