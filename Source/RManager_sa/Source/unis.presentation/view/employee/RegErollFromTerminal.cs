using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.employee
{
    public partial class RegErollFromTerminal : BasicStyleFm
    {
        int m_ImageWidth = 304;//256;
        int m_ImageHeight = 344;// 292;

        int m_TerminalID;
        int m_EnrollStep;
        /// <summary>
        /// 현재 등록중인 지문 위치 번호
        /// </summary>
        int m_nFingerNumber;
        int m_nFingerCount;
        bool m_isProcessing; // 등록 중인지

        int m_imgSize;
        int m_recvSize;

        byte[][] m_fpimage1 = new byte[10][], m_fpimage2 = new byte[10][];

        public UCBioAPI.Export.EXPORT_AUDIT_DATA m_ExportAuditData;
        //UCBioAPI_FIR_HANDLE m_hAuditFIR;
        public UCBioAPI.Type.HFIR m_hAuditFIR;
        public UCBioAPI.Export.EXPORT_DATA m_pExportData;

        //UCBioAPI_EXPORT_DATA_PTR m_pExportTemp; // 유사지문 체크용

        public uint m_ErrorCode;


        public struct BMPIMAGE
        {
            public byte[] images;	// image bits (dword right aligned)
            public WinAPI.BITMAPINFO bi;
            public WinAPI.RGBQUAD[] rgb; // = new byte[255];
        }

        BMPIMAGE[] BmpImage = new BMPIMAGE[10 /*MAX_ENROLL_FINGER*//*sc.regFpNum*/];


        public RegErollFromTerminal()
        {
            InitializeComponent();

            m_EnrollStep = 0;
            //m_hAuditFIR = 0;
            m_nFingerNumber = 0;
            m_nFingerCount = 0;
            m_ErrorCode = UCBioAPI.Error.NONE;

            //memset(&m_ExportAuditData, 0, sizeof(UCBioAPI_EXPORT_AUDIT_DATA));

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;

            btnEnroll.Enabled = true;
            btnRemove.Enabled = false;
            btnBack.Enabled = false;
            btnNext.Enabled = false;
            btnFinish.Enabled = false;
            btnCancel.Enabled = true;
            lblMsg.Text = string.Format("Finger {0} : Fingerprint registration", m_nFingerNumber + 1);

            m_isProcessing = false;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);
            btnEnroll.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ENROLL);
            btnRemove.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnBack.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PREV);
            btnNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NEXT);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);

            txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDT_SEARCH_TERMINAL);
        }

        public override void InitFont()
        {
#if _UNIS_BASIC
            // [등록]
            btnEnroll.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnEnroll.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnEnroll.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnEnroll.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [삭제]
            btnRemove.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnRemove.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnRemove.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnRemove.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [이전]
            btnBack.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnBack.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnBack.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnBack.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [다음]
            btnNext.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnNext.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnNext.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnNext.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [완료]
            btnFinish.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnFinish.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnFinish.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnFinish.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
#endif
            base.InitFont();
        }

        private void RegErollFromTerminal_Load(object sender, EventArgs e)
        {
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                if (t.Type != 2 && t.Status > 0)
                {
                    cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));

                    if (SystemConfig.RemoteConfig.General.FPRegTerminal == t.ID)
                        cbbTerminal.Text = string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
                }
            }

            if (SystemConfig.RemoteConfig.General.FPRegTerminal == 0)
                cbbTerminal.SelectedIndex = 0;
        }

        void Client_onSocketReceive(object sender, datamodel.SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command != 0x22) return;

            if (!m_isProcessing) return;
            if (m_TerminalID != e.PacketHeader.TerminalID) return;

            if (e.PacketHeader.ErrorCode[0] != '0')
            {
                this.SafeInvoke(s => lblMsg.Text = "Fingerprint Registration Failed!");
                //RemoveFpInfo();
                return;
            }

            this.SafeInvoke(s => ReceiveTerminalData(e.PacketHeader, e.ExtraData, e.PacketHeader.ExtraDataLen));
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (cbbTerminal.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECTTERMINAL)); // Please select terminal to register a fingerprint
                return;
            }

            this.Text = string.Format("Enroll from terminal id {0} ", m_TerminalID);

            SystemConfig.RemoteConfig.General.FPRegTerminal = m_TerminalID;

            cbbTerminal.Enabled = false;

            ClearEnrollWindow();
            GetLiveImageExFromTerminal();
            m_isProcessing = true;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveFpInfo();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (m_nFingerNumber > 0)
                m_nFingerNumber--;
            lblMsg.Text = string.Format("Finger {0} : Fingerprint registration", m_nFingerNumber + 1);

            if ((m_fpimage1[m_nFingerNumber] != null && m_fpimage1[m_nFingerNumber].Length > 0) && (m_fpimage2[m_nFingerNumber] != null && m_fpimage2[m_nFingerNumber].Length > 0))
            {
                LoadRAW(m_fpimage1[m_nFingerNumber], ref BmpImage[m_nFingerNumber], m_ImageWidth, m_ImageHeight);
                DrawBMP(ptfpimage1, BmpImage[m_nFingerNumber], 0, 0, m_ImageWidth, m_ImageHeight, 0);
                LoadRAW(m_fpimage2[m_nFingerNumber], ref BmpImage[m_nFingerNumber], m_ImageWidth, m_ImageHeight);
                DrawBMP(ptfpimage2, BmpImage[m_nFingerNumber], 0, 0, m_ImageWidth, m_ImageHeight, 0);
                btnEnroll.Enabled = false;
                btnRemove.Enabled = true;
            }
            else
            {
                ClearEnrollWindow();
                btnEnroll.Enabled = true;
                btnRemove.Enabled = false;
            }

            if (m_nFingerNumber == 0)
                btnBack.Enabled = false;
            else
                btnBack.Enabled = true;
            if (m_nFingerNumber >= /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum - 1)
                btnNext.Enabled = false;
            else
                btnNext.Enabled = true;
            btnFinish.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (m_fpimage1[m_nFingerNumber] != null && m_nFingerNumber < /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum - 1)
                m_nFingerNumber++;
            lblMsg.Text = string.Format("Finger {0} : Fingerprint registration", m_nFingerNumber + 1);

            if ((m_fpimage1[m_nFingerNumber] != null && m_fpimage1[m_nFingerNumber].Length > 0) && (m_fpimage2[m_nFingerNumber] != null && m_fpimage2[m_nFingerNumber].Length > 0))
            {
                LoadRAW(m_fpimage1[m_nFingerNumber], ref BmpImage[m_nFingerNumber], m_ImageWidth, m_ImageHeight);
                DrawBMP(ptfpimage1, BmpImage[m_nFingerNumber], 0, 0, m_ImageWidth, m_ImageHeight, 0);
                LoadRAW(m_fpimage2[m_nFingerNumber], ref BmpImage[m_nFingerNumber], m_ImageWidth, m_ImageHeight);
                DrawBMP(ptfpimage2, BmpImage[m_nFingerNumber], 0, 0, m_ImageWidth, m_ImageHeight, 0);
                btnEnroll.Enabled = false;
                btnRemove.Enabled = true;
            }
            else
            {
                ClearEnrollWindow();
                btnEnroll.Enabled = true;
                btnRemove.Enabled = false;
            }

            if (m_nFingerNumber == 0)
                btnBack.Enabled = false;
            else
                btnBack.Enabled = true;
            if (m_nFingerNumber >= /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum - 1)
                btnNext.Enabled = false;
            else
                btnNext.Enabled = true;
            btnFinish.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            AllocExportAuditData();

            // kyc
            //UCBioAPI_RETURN ret = g_pUCBioAPIMain->UCBioLIB_ImageToAuditFIR(&m_ExportAuditData, &m_hAuditFIR);
            UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
            uint ret = export.ImageToAuditFIR(m_ExportAuditData, out m_hAuditFIR);

            if (ret == UCBioAPI.Error.NONE)
            {
                UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
                inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                //inputFIR.InputFIR.FIR = m_hAuditFIR;
                inputFIR.InputFIR.FIRinBSP = m_hAuditFIR;

                UCBioAPI.Type.HFIR hFIR;
                // kyc
                //ret = UCBioAPI_Process(sc.hUCBioAPI, &inputFIR, &hFIR);
                Global.ucBioAPI.Process(inputFIR, out hFIR);
                inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                inputFIR.InputFIR.FIRinBSP = hFIR;
                // kyc                
                //ret = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inputFIR, m_pExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);                
                uint dwRet = export.FIRToTemplate(inputFIR, out m_pExportData, UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);

                //UCBioAPI_FreeFIRHandle(m_hAuditFIR);                

                if (ret == UCBioAPI.Error.NONE)
                    m_ErrorCode = UCBioAPI.Error.NONE;
                else
                    // kyc
                    //m_ErrorCode = UCSAPIERR_FUNCTION_FAIL;
                    m_ErrorCode = UCBioAPI.Error.STRUCTTYPE_NOT_MATCHED;

            }
            RemoveAllFpInfo();
            FreeExportAuditData();

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            m_ErrorCode = UCBioAPI.Error.DATA_PROCESS_FAIL;

            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        void GetLiveImageExFromTerminal()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = 0x22;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = 0x02;
            ph.Param2 = 0x00;
            ph.Param3[0] = 0x01;
            ph.ErrorCode = new byte[] { 0x30, 0x30, 0x30, 0x30 };
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            // kyc
            //UCSAPI_RETURN ret = g_TerminalPool.SendDataToTerminal(m_TerminalID, (UCSAPI_UINT8*)&ph, LEN_HEADER);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);


            btnEnroll.Enabled = false;
            btnRemove.Enabled = false;
            btnBack.Enabled = false;
            btnNext.Enabled = false;
            btnFinish.Enabled = false;
            btnCancel.Enabled = true;

            timer_event.Start();
        }

        private void cbbTerminal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cbbTerminal.Text))
            {
                m_TerminalID = Convert.ToInt32(Common.GetCode(cbbTerminal.Text));
            }
        }

        void ReceiveTerminalData(PACKET_HEADER ph, byte[] exData, int recvLen)
        {
            timer_event.Stop();

            int dwOffset = 0, dwBlock = 0;

            switch (ph.Param3[0])
            {
                case 0x01:
                    dwBlock = 0;
                    dwOffset = 0;
                    m_imgSize = ph.Param2;
                    m_recvSize = 0;
                    if (m_imgSize == 304 * 344) // FOS02
                    {
                        m_ImageWidth = 304;
                        m_ImageHeight = 344;
                    }
                    else if (m_imgSize == 256 * 292) // 
                    {
                        m_ImageWidth = 256;
                        m_ImageHeight = 292;
                    }
                    else if (m_imgSize == 400 * 400) // FOS04
                    {
                        m_ImageWidth = 400;
                        m_ImageHeight = 400;
                    }
                    else if (m_imgSize == 260 * 300) // OPP 06 Sensor
                    {
                        m_ImageWidth = 260;
                        m_ImageHeight = 300;
                    }
                    else if (m_imgSize == 316 * 412) // 이재우 추가 2019.11.11
                    {
                        m_ImageWidth = 316;
                        m_ImageHeight = 412;
                    }                    

                    if (m_EnrollStep == 0)
                        m_fpimage1[m_nFingerNumber] = new byte[m_imgSize];
                    else
                        m_fpimage2[m_nFingerNumber] = new byte[m_imgSize];

                    break;

                case 0x02:

                    dwBlock = ph.Param2;
                    dwOffset = dwBlock * 1024;
                    m_recvSize += ph.ExtraDataLen;

                    //if(ph.Param2 == ph.Param1)
                    if (m_recvSize == m_imgSize)
                    {
                        // last block
                        if (m_EnrollStep == 0)
                        {
                            //CopyMemory(&m_fpimage1[m_nFingerNumber].GetData()[dwOffset], &recvData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
                            Common.memcpy(m_fpimage1[m_nFingerNumber], dwOffset, exData, 0, ph.ExtraDataLen);
                            dwBlock++;

                            m_EnrollStep = 1;
                            dwOffset = 0;
                            dwBlock = 0;
                            LoadRAW(m_fpimage1[m_nFingerNumber], ref BmpImage[m_nFingerNumber], m_ImageWidth, m_ImageHeight);
                            DrawBMP(ptfpimage1, BmpImage[m_nFingerNumber], 0, 0, m_ImageWidth, m_ImageHeight, 0);
                            lblMsg.Text = "Remove your finger on ther sensor.";
                            Thread.Sleep(500);
                            lblMsg.Text = "Place your finger on the sensor.";
                            GetLiveImageExFromTerminal();
                            return;
                        }
                        else
                        {
                            //CopyMemory(&m_fpimage2[m_nFingerNumber].GetData()[dwOffset], &recvData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
                            Common.memcpy(m_fpimage2[m_nFingerNumber], dwOffset, exData, 0, ph.ExtraDataLen);
                            dwBlock++;

                            m_EnrollStep = 0;
                            dwOffset = 0;
                            dwBlock = 0;

                            LoadRAW(m_fpimage2[m_nFingerNumber], ref BmpImage[m_nFingerNumber], m_ImageWidth, m_ImageHeight);
                            DrawBMP(ptfpimage2, BmpImage[m_nFingerNumber], 0, 0, m_ImageWidth, m_ImageHeight, 0);

                            UCBioAPI.Export.EXPORT_AUDIT_DATA[] ExportAuditData = new UCBioAPI.Export.EXPORT_AUDIT_DATA[2];
                            UCBioAPI.Type.INPUT_FIR[] inputFIR = new UCBioAPI.Type.INPUT_FIR[2];
                            //UCBioAPI.FIR_HANDLE hFIR[2];
                            UCBioAPI.Type.HFIR[] hFIR = new UCBioAPI.Type.HFIR[2];
                            //UCBioAPI.FIR_HANDLE hAuditFIR[2];
                            UCBioAPI.Type.HFIR[] hAuditFIR = new UCBioAPI.Type.HFIR[2];
                            for (int i = 0; i < 2; i++)
                            {
                                ExportAuditData[i] = new UCBioAPI.Export.EXPORT_AUDIT_DATA();// , 0, sizeof(UCBioAPI_EXPORT_AUDIT_DATA));
                                //ExportAuditData[i].Length = sizeof(UCBioAPI_EXPORT_AUDIT_DATA);
                                ExportAuditData[i].FingerNum = 1;
                                ExportAuditData[i].SamplesPerFinger = 1;
                                ExportAuditData[i].ImageWidth = (uint)m_ImageWidth;
                                ExportAuditData[i].ImageHeight = (uint)m_ImageHeight;
                                ExportAuditData[i].AuditData = new UCBioAPI.Export.AUDIT_DATA[ExportAuditData[i].FingerNum];
                                for (int j = 0; j < ExportAuditData[0].FingerNum; j++)
                                {
                                    //ExportAuditData[i].AuditData->Length = sizeof(UCBioAPI_AUDIT_DATA);
                                    ExportAuditData[i].AuditData[j].FingerID = (byte)(i + 1);
                                    ExportAuditData[i].AuditData[j].Image = new UCBioAPI.Export.IMAGE_DATA[ExportAuditData[i].SamplesPerFinger];
                                    ExportAuditData[i].AuditData[j].Image[0] = new UCBioAPI.Export.IMAGE_DATA();
                                    //ExportAuditData[i].AuditData[j].Image[0].Length = ExportAuditData[i].ImageWidth * ExportAuditData[i].ImageHeight;
                                    ExportAuditData[i].AuditData[j].Image[0].Data = new byte[ExportAuditData[i].ImageWidth * ExportAuditData[i].ImageHeight];
                                    if (i == 0)
                                        Common.memcpy(ExportAuditData[i].AuditData[j].Image[0].Data, 0, m_fpimage1[m_nFingerNumber], 0, ExportAuditData[i].AuditData[j].Image[0].Data.Length);
                                    else
                                        Common.memcpy(ExportAuditData[i].AuditData[j].Image[0].Data, 0, m_fpimage2[m_nFingerNumber], 0, ExportAuditData[i].AuditData[j].Image[0].Data.Length);
                                    //m_ExportAuditData.AuditData[i].Image[1].Length = m_ExportAuditData.ImageWidth * m_ExportAuditData.ImageHeight;
                                    //m_ExportAuditData.AuditData[i].Image[1].Data = new UCBioAPI_UINT8 [m_ExportAuditData.AuditData[i].Image[1].Length];
                                    //memcpy(m_ExportAuditData.AuditData[i].Image[1].Data, m_fpimage2[m_nFingerNumber].GetData(), m_ExportAuditData.AuditData[i].Image[1].Length);
                                }
                                // kyc
                                //UCBioAPI_RETURN ret = g_pUCBioAPIMain->UCBioLIB_ImageToAuditFIR(&ExportAuditData[i], &hAuditFIR[i]);
                                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                                uint ret = export.ImageToAuditFIR(ExportAuditData[i], out hAuditFIR[i]);
                                if (ret == UCBioAPI.Error.NONE)
                                {
                                    inputFIR[i] = new UCBioAPI.Type.INPUT_FIR();
                                    inputFIR[i].Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                                    //inputFIR[i].InputFIR.FIR = hAuditFIR[i];
                                    inputFIR[i].InputFIR.FIRinBSP = hAuditFIR[i];  // 원래 FIR 이였는데 HFIR로? 맞나..

                                    // kyc							
                                    //ret = UCBioAPI_Process(sc.hUCBioAPI, &inputFIR[i], &hFIR[i]);                            
                                    Global.ucBioAPI.Process(inputFIR[i], out hFIR[i]);

                                }
                            }

                            for (int i = 0; i < 2; i++)
                            {
                                inputFIR[i].Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                                inputFIR[i].InputFIR.FIRinBSP = hFIR[i];
                            }
                            bool bResult = false;
                            uint retBioValue = UCBioAPI.Error.NONE;

                            // kyc
                            //g_pUCBioAPIMain->UCBioLIB_VerifyMatch(&inputFIR[0], &inputFIR[1], &bResult, NULL);
                            //UCBioAPI_VerifyMatch(sc.hUCBioAPI, &inputFIR[0], &inputFIR[1], &bResult, null);
                            Global.ucBioAPI.VerifyMatch(inputFIR[0], inputFIR[1], out bResult, null);
                            if (bResult)
                            {
                                //유사지문 체크
                                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true && SystemConfig.ServerConfig.FingerPrint.regSameFp == 0)
                                {
                                    SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;
                                    //UCBioAPIINPUT_FIR inFIR;
                                    UCBioAPI.Type.INPUT_FIR inFIR = new UCBioAPI.Type.INPUT_FIR();
                                    inFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;// UCBioAPI_FIR_FORM_HANDLE;
                                    inFIR.InputFIR.FIRinBSP = hFIR[0];
                                    // 패스트 매칭

                                    //UCBioAPI_FASTSEARCH_FP_INFO	fpInfo;
                                    UCBioAPI.FastSearch.FP_INFO fpInfo;
                                    UCBioAPI.FastSearch.CALLBACK_INFO_0 callinfo = new UCBioAPI.FastSearch.CALLBACK_INFO_0();

                                    //UCBioAPI_RETURN err = UCBioAPI_IdentifyFIRFromFastSearchDB(sc.hUCBioAPI, &inFIR, SystemConfig.ServerConfig.FingerPrint.levelSameFp, &fpInfo, NULL);
                                    if (Global.BioAPI_fastSearch == null)
                                        Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                                    uint err = Global.BioAPI_fastSearch.Identify(inFIR, (uint)SystemConfig.ServerConfig.FingerPrint.levelSameFp, out fpInfo, callinfo);

                                    if (err == UCBioAPI.Error.NONE) // 인증 성공
                                    {
                                        if (SystemConfig.ServerConfig.FingerPrint.EnrollUserID != fpInfo.ID) // 자신 ID 아님 ==> 유사지문 or 블랙리스트 지문 체크
                                        {
                                            string str;

                                            // 유사지문자 정보 얻기
                                            str = string.Format("where L_ID = {0}", fpInfo.ID);
                                            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
                                            byte[] d_blacklist = new byte[4]; byte[] l_blacklist = new byte[4];
                                            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 2, str,
                                                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                                                "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4, l_blacklist);

                                            string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                                            if (SystemConfig.ServerConfig.Gerneral.blacklist != 0 && BitConverter.ToInt32(d_blacklist, 0) == 1) // 블랙리스트 지문
                                            {
                                                str = MultiLanguage.GetText(MultiLanUnique.TDF_BLACKLIST_FPINFO) +
                                                    fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0') + strName + Common.GetFingerName((int)fpInfo.FingerID);
                                                str = "\n" + str;
                                                str = MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_FP) + str;
                                                //AfxMessageBox(str);
                                                lblMsg.Text = str;
                                                retBioValue = 1;
                                            }
                                            else if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0) // 유사지문 체크
                                            {
                                                str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_SAMEFP_INFO) , fpInfo.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0') , strName , Common.GetFingerName((int)fpInfo.FingerID));
                                                str = "\n" + str;
                                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_EXISTSAMEFP) + str;
                                                //AfxMessageBox(str);
                                                lblMsg.Text = str;
                                                retBioValue = 1;
                                            }
                                        }
                                    }
                                    else if (err == UCBioAPI.Error.FASTSEARCH_IDENTIFY_FAIL) // 인증 실패
                                    {
                                        retBioValue = UCBioAPI.Error.NONE;
                                    }
                                    else // 인증 에러
                                    {
                                        BSPErrorMsg("Failed to identify FastSearch !", err);
                                        retBioValue = 1;
                                    }
                                }

                                if (retBioValue == UCBioAPI.Error.NONE)
                                {
                                    m_EnrollStep = 0;
                                    SendBeep(0x03); // 성공
                                    lblMsg.Text = "Fingerprint Enrollment Successfully completed!";
                                    btnEnroll.Enabled = false;
                                    btnRemove.Enabled = true;
                                    if (m_nFingerNumber == 0)
                                        btnBack.Enabled = false;
                                    else
                                        btnBack.Enabled = true;
                                    if (m_nFingerNumber >= /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum - 1)
                                        btnNext.Enabled = false;
                                    else
                                        btnNext.Enabled = true;
                                    btnFinish.Enabled = true;
                                    btnCancel.Enabled = true;
                                }
                                else
                                {
                                    RemoveFpInfo();
                                    SendBeep(0x04); // 실패
                                }

                                // sam

                                m_isProcessing = false;
                            }
                            else
                            {
                                RemoveFpInfo();
                                SendBeep(0x04); // 실패
                                lblMsg.Text = "Fingerprint Matching Failed!";

                                m_isProcessing = false;
                            }

                            for (int k = 0; k < 2; k++)
                            {
                                if (ExportAuditData[k].AuditData != null)
                                {
                                    for (int i = 0; i < ExportAuditData[k].FingerNum; i++)
                                    {
                                        if (ExportAuditData[k].AuditData[i].Image != null)
                                        {
                                            for (int j = 0; j < ExportAuditData[k].SamplesPerFinger; j++)
                                            {
                                                if (ExportAuditData[k].AuditData[i].Image[j].Data != null)
                                                {
                                                    ExportAuditData[k].AuditData[i].Image[j].Data = null;
                                                }
                                            }
                                            ExportAuditData[k].AuditData[i].Image = null;
                                        }
                                    }
                                    ExportAuditData[k].AuditData = null;
                                }

                                // kyc						
                                //UCBioAPI_FreeFIRHandle( hAuditFIR[k]);
                                //UCBioAPI_FreeFIRHandle( hFIR[k]);
                            }

                            /*
                            AllocExportAuditData();

                            UCBioAPI_RETURN ret = UCBioAPI_ImageToAuditFIR(g_hUCBioAPI, &m_ExportAuditData, &m_hAuditFIR);
                            if(ret == UCBioAPIERROR_NONE)
                            {
                                UCBioAPI_INPUT_FIR inputFIR;
                                inputFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
                                inputFIR.InputFIR.FIR = &m_hAuditFIR;
                                UCBioAPI_FIR_HANDLE hFIR;
                                ret = UCBioAPI_Process(g_hUCBioAPI, &inputFIR, &hFIR);
                                memset(&m_ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
                                inputFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
                                inputFIR.InputFIR.FIRinBSP = &hFIR;
                                ret = UCBioAPI_FIRToTemplate(g_hUCBioAPI, &inputFIR, &m_ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
                                UCBioAPI_FreeFIRHandle(m_hAuditFIR);

                                if(ret == UCBioAPIERROR_NONE)
                                {
                                    m_EnrollStep = 0;
                                    SendBeep(0x03);
                                    lblMsg.Text = ("Fingerprint Enrollment Successfully completed!");
                                    RemoveFpInfo();
                                    FreeExportAuditData();
                                    return;
                                }
						
                            }
                            SendBeep(0x04);
                            lblMsg.Text = ("Fingerprint Registration Failed!");
                            RemoveFpInfo();
                            FreeExportAuditData();
                            */
                            return;

                            /*
                            //m_fpdata.SetSize(800);
                            //FPMGetMinutiae(m_fpimage2.GetData(), &m_fpdata.GetData()[400]);
                            //DWORD dwError = FPMMatchForRegister(m_fpdata.GetData(), &m_fpdata.GetData()[400], m_rlevel+1);
                            DWORD dwError = UCBioAPIERROR_NONE;
                            if(dwError == UCBioAPIERROR_NONE)
                            {
                                // 등록 성공
                                SendBeep(0x03);
                                lblMsg.Text = ("Fingerprint enroll completion.");
                                m_EnrollStep = 0;
                                //CopyMemory(m_pFpimage, m_fpimage2.GetData(), m_fpimage2.GetSize());
                                //CopyMemory(m_pFpdata, m_fpdata.GetData(), m_fpdata.GetSize());
                                OnOK();
                            }
                            else if (dwError == ERROR_MOVEMENT_FINGERPRINT)
                            {
                                // FP #1 과 FP #2 가 동일 지문
                                // FP #2 Retry
                                AfxMessageBox(TXT_MSG_RETOUCH);
                                SendBeep(0x01);
                                m_EnrollStep = 1;
                                m_fpdata.SetSize(400);
                                Sleep(1000);
                                FPMGetLiveImageExFromTerminal();
                                return;
                            }
                            else
                            {
                                // 등록 실패
                                SendBeep(0x04);
                                m_ctlmsg.SetWindowText(TXT_MSG_FPREG_FAIL);
                                RemoveFpInfo();
                                return;
                            }
                            */
                        }
                    }
                    else
                    {
                        if (m_EnrollStep == 0)
                        {
                            //CopyMemory(&m_fpimage1[m_nFingerNumber].GetData()[dwOffset], &recvData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
                            Common.memcpy(m_fpimage1[m_nFingerNumber], dwOffset, exData, 0, ph.ExtraDataLen);
                        }
                        else
                        {
                            //CopyMemory(&m_fpimage2[m_nFingerNumber].GetData()[dwOffset], &recvData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
                            Common.memcpy(m_fpimage2[m_nFingerNumber], dwOffset, exData, 0, ph.ExtraDataLen);
                        }

                        dwBlock++;
                    }

                    break;

            }

            ph.Command = 0x22;
            ph.Param1 = 0x02;
            ph.Param2 = dwBlock;
            ph.Param3[0] = 0x02;
            ph.ErrorCode = new byte[4] { 0x30, 0x30, 0x30, 0x30 };
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            // kyc
            //UCSAPI_RETURN ret = g_TerminalPool.SendDataToTerminal(m_TerminalID, (BYTE*)&ph, LEN_HEADER);
            //theApp.pSocket->SendPacket(ph);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph));


            //SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
            timer_event.Start();

        }

        void LoadRAW(byte[] buffer, ref BMPIMAGE pBmpImage, int w, int h)
        { // https://www.experts-exchange.com/questions/21828526/Display-image-from-a-byte-array-quickly.html
            int i;
            int pitch;
            int size = w * h;

            if ((w % 4) > 0)
            {
                size = (w + w % 4) * h;
            }

            if (pBmpImage.images != null)
            {
                //free(pBmpImage.images);
                pBmpImage.images = null;
            }

            //	pimage.images = (BYTE*)malloc(size);

            pBmpImage.bi.bmiHeader.biSize = (uint)Marshal.SizeOf(new WinAPI.BITMAPINFOHEADER()); //(uint)(Marshal.SizeOf(typeof(WinAPI.BITMAPINFO)) - Marshal.SizeOf(typeof(Int32))); 
            pBmpImage.bi.bmiHeader.biHeight = h;
            pBmpImage.bi.bmiHeader.biWidth = w;
            pBmpImage.bi.bmiHeader.biPlanes = 1;
            pBmpImage.bi.bmiHeader.biBitCount = 8;
            pBmpImage.bi.bmiHeader.biCompression = 0;
            pBmpImage.bi.bmiHeader.biSizeImage = (uint)size;
            pBmpImage.bi.bmiHeader.biXPelsPerMeter = 0;
            pBmpImage.bi.bmiHeader.biYPelsPerMeter = 0;
            pBmpImage.bi.bmiHeader.biClrUsed = 256;
            pBmpImage.bi.bmiHeader.biClrImportant = 0;

            pitch = pBmpImage.bi.bmiHeader.biWidth + (w % 4);

            if (pBmpImage.bi.bmiHeader.biClrUsed == 0)
                pBmpImage.bi.bmiHeader.biClrUsed = (uint)(0x01 << pBmpImage.bi.bmiHeader.biBitCount);

            if (pBmpImage.bi.bmiHeader.biBitCount <= 8)
            {
                pBmpImage.rgb = new WinAPI.RGBQUAD[256];
                for (i = 0; i < 256; i++)
                {
                    WinAPI.RGBQUAD rgb = new WinAPI.RGBQUAD();
                    rgb.rgbRed = (byte)i;
                    rgb.rgbGreen = (byte)i;
                    rgb.rgbBlue = (byte)i;
                    //rgb.rgbReserved = (byte)i;

                    pBmpImage.rgb[i] = rgb;

                    //pBmpImage.bi.bmiColors.rgbRed = (byte)i;
                    //pBmpImage.bi.bmiColors.rgbGreen = (byte)i;
                    //pBmpImage.bi.bmiColors.rgbBlue = (byte)i;
                }

                pBmpImage.bi.bmiColors = pBmpImage.rgb[0];
            }

            /*
            if(pimage.images != NULL)	
            {
                free(pimage.images);
                pimage.images = NULL;
            }
            */

            pBmpImage.images = new byte[pBmpImage.bi.bmiHeader.biSizeImage];

            for (i = 0; i < pBmpImage.bi.bmiHeader.biHeight; i++)
            {
                /*
                for(int j=0; j<pimage.bi.bmiHeader.biWidth; j++)
                {
                    // 좌우를 뒤집는다
                    pimage.images[(pimage.bi.bmiHeader.biHeight-i-1)*pitch+j] = buffer[i*w+(pimage.bi.bmiHeader.biWidth-j-1)];
                }
                */

                //memcpy(&pBmpImage.images[(pBmpImage.bi.bmiHeader.biHeight - i - 1) * pitch], &buffer[i * pitch], w);
                Common.memcpy(pBmpImage.images, (pBmpImage.bi.bmiHeader.biHeight - i - 1) * pitch, buffer, i * pitch, w);
            }
        }

        void DrawBMP(PictureBox picBox, BMPIMAGE pBmpImage, int x, int y, int w, int h, byte flag)
        {
            if (pBmpImage.images == null || picBox == null) return;
            if (pBmpImage.images == null) return;

            picBox.Image = ConvertBitmap(pBmpImage.images, pBmpImage.bi.bmiHeader.biWidth, pBmpImage.bi.bmiHeader.biHeight);
            return;

            /* // WinAPI 방식 이용
            int width, height;
            //IntPtr hDC = WinAPI.GetDC(hWnd);
            IntPtr hDC = picBox.CreateGraphics().GetHdc();
            if (hDC != null)
            {
                //::GetClientRect(hWnd, &clientRect);
                Rectangle clientRect = new Rectangle(0, 0, picBox.Width, picBox.Height);
                // now blast it to the CDC passed in.
                // lines returns the number of lines actually displayed

                if (w == -1) width = pBmpImage.bi.bmiHeader.biWidth;
                else width = w;

                if (h == -1) height = pBmpImage.bi.bmiHeader.biHeight;
                else height = h;

                int oldStretchMode = WinAPI.SetStretchBltMode(hDC, (int)WinAPI.COLORONCOLOR);

                int lines = WinAPI.StretchDIBits(hDC,
                            x, y,
                            clientRect.Right, clientRect.Bottom,
                            0, 0,
                            pBmpImage.bi.bmiHeader.biWidth,
                            pBmpImage.bi.bmiHeader.biHeight,
                            pBmpImage.images,
                            ref pBmpImage.bi,
                            WinAPI.DIB_RGB_COLORS,
                            WinAPI.SRCCOPY);

                //WinAPI.SetStretchBltMode(hDC, oldStretchMode);

                WinAPI.ReleaseDC(picBox.Handle, hDC);
            }

            //free(pBmpImage.images);
            pBmpImage.images = null;
            */
        }

        private Bitmap ConvertBitmap(byte[] frame, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppRgb);

            //BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly,PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);



            System.Runtime.InteropServices.Marshal.Copy(frame, 0, data.Scan0, frame.Length);

            bmp.UnlockBits(data);


            //RectangleF destinationRect = new RectangleF(150, 20, 1.3f * width, 1.3f * height);

            //// Draw a portion of the image. Scale that portion of the image
            //// so that it fills the destination rectangle.
            //RectangleF sourceRect = new RectangleF(0, 0, .75f * width, .75f * height);
            //Graphics g = ptfpimage1.CreateGraphics();
            //g.DrawImage(bmp, destinationRect, sourceRect, GraphicsUnit.Pixel);

            Rectangle cropRect = new Rectangle(0, 0, bmp.Width / 4, bmp.Height / 4);
            Bitmap src = bmp;
            Bitmap target = new Bitmap(cropRect.Width, cropRect.Height);

            using (Graphics g = Graphics.FromImage(target))
            {
                g.DrawImage(src, new Rectangle(0, 0, target.Width, target.Height),
                                 cropRect,
                                 GraphicsUnit.Pixel);
            }

            target.RotateFlip(RotateFlipType.Rotate180FlipX);

            Bitmap newImage = new Bitmap(ptfpimage1.Width, ptfpimage1.Height);
            using (Graphics gr = Graphics.FromImage(newImage))
            {
                gr.SmoothingMode = SmoothingMode.HighQuality;
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                gr.DrawImage(target, new Rectangle(0, 0, ptfpimage1.Width, ptfpimage1.Height));
            }

            //return bmp;
            return newImage;

        }



        //public void DrawImage(byte[] pixels, Graphics g)
        //{
        //    // Create a BITMAPINFO object representing the image to be drawn
        //    // Image is 512 x 512, 8bpp
        //    unis.common.WinAPI.BITMAPINFO bmi = new unis.common.WinAPI.BITMAPINFO();

        //    bmi.biWidth = 512;
        //    bmi.biHeight = 512;
        //    bmi.biPlanes = 1;
        //    bmi.biBitCount = 8;
        //    bmi.biSizeImage = pixels.Length;

        //    // Draw the image using the graphics object
        //    WinAPI.StretchDIBits(g.GetHdc(), 0, 0, 512, 512, 0, 0, 512, 512, pixels, ref bmi, WinAPI.DIB_RGB_COLORS, WinAPI.SRCCOPY);

        //}


        void RemoveFpInfo()
        {
            m_fpimage1[m_nFingerNumber] = null;
            m_fpimage2[m_nFingerNumber] = null;
            //m_fpimage1[m_nFingerNumber].SetSize(0);
            //m_fpimage2[m_nFingerNumber].SetSize(0);

            m_EnrollStep = 0;

            /*
            if(m_fpimage1[m_nFingerNumber].GetSize() > 0)
            {
                LoadRAW((char*)m_fpimage1[m_nFingerNumber].GetData(), &BmpImage[m_nFingerNumber], g_ImageWidth, g_ImageHeight);
                DrawBMP(m_ptfpimage1.m_hWnd, &BmpImage[m_nFingerNumber], 0, 0, g_ImageWidth, g_ImageHeight, 0);
            }

            if(m_fpimage2[m_nFingerNumber].GetSize() > 0)
            {
                LoadRAW((char*)m_fpimage2[m_nFingerNumber].GetData(), &BmpImage[m_nFingerNumber], g_ImageWidth, g_ImageHeight);
                DrawBMP(m_ptfpimage2.m_hWnd, &BmpImage[m_nFingerNumber], 0, 0, g_ImageWidth, g_ImageHeight, 0);
            }
            */
            ClearEnrollWindow();
            //	m_DibCtl->DisplayImage(this, &m_ptfpimage1, m_fpimage1);	
            //	m_DibCtl->DisplayImage(this, &m_ptfpimage2, m_fpimage2);

            btnEnroll.Enabled = true;
            btnRemove.Enabled = false;
            if (m_nFingerNumber == 0)
                btnBack.Enabled = false;
            else
                btnBack.Enabled = true;
            if (m_nFingerNumber >= /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum - 1)
                btnNext.Enabled = false;
            else
                btnNext.Enabled = true;
            btnFinish.Enabled = false;
            btnCancel.Enabled = true;

        }

        void AllocExportAuditData()
        {
            m_nFingerCount = 0;

            for (int i = 0; i < /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum; i++)
            {
                if (m_fpimage1[i] != null && m_fpimage1[i].Length > 0)
                    m_nFingerCount++;
            }
            m_ExportAuditData = new UCBioAPI.Export.EXPORT_AUDIT_DATA();
            //m_ExportAuditData.Length = sizeof(UCBioAPI_EXPORT_AUDIT_DATA);
            m_ExportAuditData.FingerNum = (byte)m_nFingerCount;
            m_ExportAuditData.SamplesPerFinger = 2;
            m_ExportAuditData.ImageWidth = (uint)m_ImageWidth;
            m_ExportAuditData.ImageHeight = (uint)m_ImageHeight;
            m_ExportAuditData.AuditData = new UCBioAPI.Export.AUDIT_DATA[m_ExportAuditData.FingerNum];
            for (int i = 0; i < m_ExportAuditData.FingerNum; i++)
            {
                m_ExportAuditData.AuditData[i] = new UCBioAPI.Export.AUDIT_DATA();
                //m_ExportAuditData.AuditData[i].Length = sizeof(UCBioAPI_AUDIT_DATA);
                m_ExportAuditData.AuditData[i].FingerID = (byte)(i + 1);
                m_ExportAuditData.AuditData[i].Image = new UCBioAPI.Export.IMAGE_DATA[m_ExportAuditData.SamplesPerFinger];

                int nlength = (int)(m_ExportAuditData.ImageWidth * m_ExportAuditData.ImageHeight);
                //m_ExportAuditData.AuditData[i].Image[0].Length = m_ExportAuditData.ImageWidth * m_ExportAuditData.ImageHeight;
                m_ExportAuditData.AuditData[i].Image[0].Data = new byte[nlength];
                Common.memcpy(m_ExportAuditData.AuditData[i].Image[0].Data, 0, m_fpimage1[i], 0, nlength);

                //m_ExportAuditData.AuditData[i].Image[1].Length = m_ExportAuditData.ImageWidth * m_ExportAuditData.ImageHeight;
                m_ExportAuditData.AuditData[i].Image[1].Data = new byte[nlength];
                Common.memcpy(m_ExportAuditData.AuditData[i].Image[1].Data, 0, m_fpimage2[i], 0, nlength);
            }
        }

        void ClearEnrollWindow()
        {
            ptfpimage1.Image = null;
            ptfpimage2.Image = null;
        }

        void SendBeep(byte bBeep)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = 0x0f;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0x00;
            ph.Param1 = 0x03;
            ph.Param2 = bBeep;
            ph.ErrorCode = new byte[4] { 0x30, 0x30, 0x30, 0x30 };
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            // kyc
            //UCSAPI_RETURN ret = g_TerminalPool.SendDataToTerminal(m_TerminalID,(BYTE*)&ph, sizeof(PACKET_HEADER));
            //theApp.pSocket->SendPacket(ph);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph));

        }

        void RemoveAllFpInfo()
        {
            for (int i = 0; i < /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum; i++)
            {
                m_fpimage1[i] = null;
                m_fpimage2[i] = null;
                //m_fpimage1[i].SetSize(0);
                //m_fpimage2[i].SetSize(0);
            }
        }

        void FreeExportAuditData()
        {
            if (m_ExportAuditData.AuditData != null)
            {
                for (byte i = 0; i < m_ExportAuditData.FingerNum; i++)
                {
                    if (m_ExportAuditData.AuditData[i].Image != null)
                    {
                        for (byte j = 0; j < m_ExportAuditData.SamplesPerFinger; j++)
                        {
                            if (m_ExportAuditData.AuditData[i].Image[j].Data != null)
                            {
                                m_ExportAuditData.AuditData[i].Image[j].Data = null;
                            }
                        }
                        m_ExportAuditData.AuditData[i].Image = null;
                    }
                }
                m_ExportAuditData.AuditData = null;
            }

            m_ExportAuditData = new UCBioAPI.Export.EXPORT_AUDIT_DATA();

        }

        private void BSPErrorMsg(string msg, uint err)
        {
            string szFormat = string.Format("{0} (Error : {1})", msg, err);
            MessageBoxEx.Show(szFormat, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            lblMsg.Text = "Fingerprint registration fail!";
            btnEnroll.Enabled = true;
            btnRemove.Enabled = false;
            if (m_nFingerNumber == 0)
                btnBack.Enabled = false;
            else
                btnBack.Enabled = true;
            if (m_nFingerNumber >= /*MAX_ENROLL_FINGER*/SystemConfig.ServerConfig.FingerPrint.regFpNum - 1)
                btnNext.Enabled = false;
            else
                btnNext.Enabled = true;
            btnFinish.Enabled = true;
            btnCancel.Enabled = true;

        }

        private void RegErollFromTerminal_FormClosing(object sender, FormClosingEventArgs e)
        {
            RemoveAllFpInfo();
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < cbbTerminal.Items.Count; i++)
            {
                if (cbbTerminal.Items[i].ToString().Contains(txtFind.Text))
                {
                    cbbTerminal.SelectedIndex = i;
                    return;
                }
            }
        }


        private bool IsSameFingerInFIR(UCBioAPI.Export.EXPORT_DATA ExportData, UCBioAPI.Type.TEMPLATE_TYPE templateType)
        {
            // 한손가락씩 모두 매칭하여 체크함(0,1,2인경우 0:1, 0:2, 1:2)
            bool bSameFP = false;
            byte[] templateBuff = new byte[SIZE.FINGER + 1];
            uint templateSize;

            UCBioAPI.Type.INPUT_FIR sourFIR = new UCBioAPI.Type.INPUT_FIR();
            UCBioAPI.Type.HFIR hTemplateSour = null;
            UCBioAPI.Type.INPUT_FIR destFIR = new UCBioAPI.Type.INPUT_FIR();
            UCBioAPI.Type.HFIR hTemplateDest = null;

            int i = 0;
            while (bSameFP == false && i < (ExportData.FingerNum - 1)) // 중복 입력 손가락 찾을때 까지만
            {
                templateSize = 0;

                Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[i].Template[0].Data, 0, (int)templateType);
                templateSize += (uint)templateType;
                Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[i].Template[1].Data, 0, (int)templateType);
                templateSize += (uint)templateType;

                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);

                uint err = export.TemplateToFIREx(
                    templateBuff,
                    templateSize, // 2 개씩 있음(2*templateType)
                    templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
                    // UCBioAPI_TEMPLATE_TYPE_SIZE400,
                    UCBioAPI.Type.FIR_PURPOSE.VERIFY,
                    out hTemplateSour);

                sourFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                sourFIR.InputFIR.FIRinBSP = hTemplateSour;

                int j = i + 1;
                while (bSameFP == false && j < ExportData.FingerNum) // 중복 입력 손가락 찾을때 까지만
                {
                    templateSize = 0;
                    Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[j].Template[0].Data, 0, (int)templateType);
                    templateSize += (uint)templateType;
                    Common.memcpy(templateBuff, (int)templateSize, ExportData.FingerInfo[j].Template[1].Data, 0, (int)templateType);
                    templateSize += (uint)templateType;

                    err = export.TemplateToFIREx(
                        templateBuff,
                        templateSize, // 2 개씩 있음(2*templateType)
                        templateType, // One TemplateSize(UCBioAPI_TEMPLATE_TYPE_SIZE400),
                        // UCBioAPI_TEMPLATE_TYPE_SIZE400,
                        UCBioAPI.Type.FIR_PURPOSE.VERIFY,
                        out hTemplateDest);

                    destFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                    destFIR.InputFIR.FIRinBSP = hTemplateDest;

                    bool bRET;
                    try
                    {
                        err = Global.ucBioAPI.VerifyMatch(sourFIR, destFIR, out bRET, null);
                    }
                    catch (Exception ex)
                    {
                        bRET = false;
                    }
                    if (bRET)
                    {
                        // 인증 성공 ==> 동일 손가락 입력되어 있음
                        bSameFP = true;
                        string str;
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE_ENROLL_FINGER);
                        str += "\r\n";
                        str += "[";
                        str += Common.GetFingerName(ExportData.FingerInfo[i].FingerID);
                        str += " , ";
                        str += Common.GetFingerName(ExportData.FingerInfo[j].FingerID);
                        str += "]";
                        MessageBoxEx.Show(str);
                    }
                    else
                    {
                        // 인증 실패 ==> 모두 다른 손가락들 입력되었음
                    }
                    //UCBioAPI_FreeFIRHandle(hTemplateDest);
                    j++;
                }
                //UCBioAPI_FreeFIRHandle(hTemplateSour);
                i++;
            }
            return bSameFP;
        }



    }
}
