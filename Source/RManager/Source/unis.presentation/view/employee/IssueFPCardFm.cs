using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common;
using System.Runtime.InteropServices;
using unis.socket;
using unis.socket.client;
using unis.common.converter;

namespace unis.presentation.view.employee
{
    public partial class IssueFPCardFm : BasicStyleFm
    {
        public int m_cardSize { get; set; }
        public int m_cardType { get; set; }
        public FpCard_Header pUD { get; set; }

        public UCBioAPI.Type.FIR_TEXTENCODE m_curFIR { get; set; }


        /// <summary>
        /// 발급 완료시 얻은 카드 시리얼
        /// </summary>
        public string CardSerial { get; set; }
        /// <summary>
        /// 발급 시작시 얻은 카드 시리얼
        /// </summary>
        string tempSerial;

        byte[] WriteData = new byte[8192];  // 최대 8K

        int DataLen;
        int m_nTotLen;
        int m_nSector;
        int WriteIndex;

        public IssueFPCardFm()
        {
            InitializeComponent();
        }

        private void IssueFPCardFm_Load(object sender, EventArgs e)
        {

            CardSerial = ""; // 시리얼번호 초기화(발급성공시 시리얼번호 획득)

            bool bResult = true;
            // 카드 발급 Data 획득(예 400-->256)
            uint err;

            UCBioAPI.Type.INPUT_FIR inFIR = new UCBioAPI.Type.INPUT_FIR();
            inFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
            inFIR.InputFIR.TextFIR = m_curFIR;

            UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();

            UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
            err = export.FIRToTemplate(inFIR, out exportData, (UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE)pUD.TemplateSize);// UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);	


            if (err == UCBioAPI.Error.NONE)
            {
            }
            else
            {
                BSPErrorMsg("Failed to ready Card Reader.!", err);
                bResult = false;
            }

            // 카드 발급 Data 생성
            if (bResult)
            {
                DataLen = 0;
                byte[] tmpArr = DataManager.StructToByte(pUD);
                Common.memcpy(WriteData, DataLen, tmpArr, 0, Marshal.SizeOf(new FpCard_Header()));
                DataLen += Marshal.SizeOf(new FpCard_Header());

                for (int i = 0; i < pUD.TemplateCount; i++) // 지문 갯수만큼
                {
                    //Common.memcpy(WriteData[DataLen], exportData.FingerInfo[i].Template.Data, pUD.TemplateSize);
                    Common.memcpy(WriteData, DataLen, exportData.FingerInfo[i].Template[0].Data, 0, pUD.TemplateSize);
                    DataLen += pUD.TemplateSize;
#if _DEBUG
			FILE* fp = fopen("d:\\Card.min", "wb");
			if(fp) fwrite(ExportData.FingerInfo[i].TemplateInfo->Data, 1, pUD->TemplateSize,fp); fclose(fp);
#endif
                }
            }
            //err = UCBioAPI_FreeExportData(&ExportData);

            // 결과 진행
            if (bResult)
            {
                btnIssue.Enabled = true;
                m_nSector = DataLen / 48; // 필요한 섹터 수
                if (m_nTotLen % 48 != 0) m_nSector += 1;
                lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD1);
            }
            else
            {
                btnIssue.Enabled = false;
                lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_CREATEFPDATA);
            }

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_ISSUEFPCARD);

            btnIssue.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ISSUE_CARD);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        void BSPErrorMsg(string szMsg, uint err)
        {
            string szFormat = string.Format("{0} (Error : 0x{1:x})", szMsg, err);
            MessageBoxEx.Show(szFormat);
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {

            // 먼저 카드 시리얼 번호 읽어 두자(나중에 최종시리얼과 체크함)
            bool bResult = true;
            try
            {
                //m_ProgCtrl.SetRange(0, m_nSector+1);  //시작시, 종료시 시리얼 읽어서 확인단계 2더함
                progressBar1.Maximum = m_nSector;  //시작시, 종료시 시리얼 읽어서 확인단계 2더함
                progressBar1.Value = 1;
                //m_ProgCtrl.SetPos(1);
                lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD2);

                tempSerial = ReadSerial();
                if (string.IsNullOrEmpty(tempSerial))
                {
                    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD5);

                    return;
                }

                // 카드리더기 전원넣고
                UNIONCOMM.SDK.UCBioBSP.UCBioAPI.SmartCard smartCard = new UCBioAPI.SmartCard(Global.ucBioAPI);
                uint err = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                err = smartCard.RFPowerOn();
                if (err != UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Error.NONE)
                {
                    BSPErrorMsg("Failed to ready Card Reader.!", err);
                    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD5);
                    return;
                }

                lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD3);

                byte[] keyvalue = new byte[6];
                byte[] d_sector = new byte[4]; byte[] l_sector = new byte[4];
                byte[] d_keytype = new byte[4]; byte[] l_keytype = new byte[4];
                byte[] d_keyvalue = new byte[20]; byte[] l_keyvalue = new byte[4];
                byte retVal;
                WriteIndex = 0;
                // Card Layout 에 따라 Sector순으로 카드 Write하자
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("iCardLayout", 3, "order by L_Sector",
                            "L_Sector", UDBClient.DefColType.COL_LONG, d_sector, 4, l_sector,
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, 4, l_keytype,
                            "C_KeyValue", UDBClient.DefColType.COL_CHAR, d_keyvalue, d_keyvalue.Length, l_keyvalue);
                    //	memset(WriteData, 0 , sizeof(WriteData));
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            Common.StrToHex(d_keyvalue,ref keyvalue, 12); // site키값 생성
                            byte[] tmpArr = new byte[8196];
                            //Common.memcpy(tmpArr, 0, WriteData, WriteIndex, WriteData.Length - WriteIndex);
                            Common.memcpy(tmpArr, 0, WriteData, WriteIndex, 48);
                            err = smartCard.WriteSector((byte)BitConverter.ToInt16(d_sector, 0), tmpArr, keyvalue, BitConverter.ToInt32(d_keytype, 0) == 96 ? UCBioAPI.SmartCard.AUTH_MODE.KEYA : UCBioAPI.SmartCard.AUTH_MODE.KEYB, UCBioAPI.SmartCard.LED_MODE.TOGGLE);//, d_sector, keyvalue, &WriteData[WriteIndex], UCBioAPI_SC_LED_TOGGLE);
                            if (err == UCBioAPI.Error.NONE)
                            {
                                WriteIndex += 48; // 1Sector당 48씩 Write함(16*3)
                                progressBar1.Value = progressBar1.Maximum <= progressBar1.Value + 1 ? progressBar1.Maximum : progressBar1.Value + 1;
                                if (WriteIndex >= DataLen) break; //발급완료
                            }
                            else
                            {
                                // 기타 에러 상황
                                BSPErrorMsg("Failed to get Card Data!", err);
                                bResult = false;
                                break;
                            }
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBoxEx.Show("[R:iCardLayout] Fail to Issue Card");
                        bResult = false;
                    }
                }
                finally
                { retVal = SocketManager.UDBClient.dbFetchEnd(); }
                err = smartCard.RFPowerOff();

                if (!bResult)
                {
                    // 발급 실패
                    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD5);
                    return;
                }

                // 최종 시리얼번호 확인
                if (ReadSerial() == tempSerial)
                {
                    CardSerial = tempSerial;
                    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD4);
                    // 카드 발급완료 ==> Close
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD4));
                    btnClose.PerformClick();
                }
                else
                {
                    // 시리얼번호 미스매치(중간에 카드바뀜)
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONT_CHANGECARD));
                    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_FPCARD5);
                }
            }
            catch { }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private string ReadSerial()
        {
            string strSerialNumber = "";

            try
            {
                byte[] cSerialNumber = new byte[128];
                byte[] buff = new byte[SIZE.CARDNUM];
                byte len;

                uint err = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                if (err != UCBioAPI.Error.NONE)
                {
                    BSPErrorMsg(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), err);
                    strSerialNumber = "";
                    return strSerialNumber;
                }

                UNIONCOMM.SDK.UCBioBSP.UCBioAPI.SmartCard smartCard = new UCBioAPI.SmartCard(Global.ucBioAPI);

                err = smartCard.ReadSerial(out buff);
                len = (byte)buff.Length;
                if (err == UCBioAPI.Error.NONE)
                {
                    byte[] temp = new byte[SIZE.CARDNUM];
                    // 정상 처리
#if _ACURA_TOC
		
		for(int i = 0; i < len; i ++)
		{
			temp[i] = buff[len-i-1];
		}
		Common.HexToStr((byte[])cSerialNumber, (byte[])temp, len);
#else
                    if (SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum > 0)
                    {
                        for (int i = 0; i < SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum; i++)
                        {
                            temp[i] = buff[SystemConfig.RemoteConfig.CardSerialFormat.GetByteIndex()[i]];
                        }
                        Common.HexToStr((byte[])cSerialNumber, (byte[])temp, SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum);
                    }
                    else
                    {
                        Common.HexToStr((byte[])cSerialNumber, (byte[])buff, len);
                    }

#endif
                    strSerialNumber = Common.GetString(cSerialNumber);
                }
                else if (err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_DEVICE || err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_FIRMWARE)
                {
                    // 장비 점검
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_CARDREADER));
                    strSerialNumber = "";
                }
                else if (err == UCBioAPI.Error.FUNCTION_FAIL)
                {
                    // 시간 초과
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_TIMEOVER_CARDREAD));
                    strSerialNumber = "";
                }
                else
                {
                    // 기타 에러 상황
                    BSPErrorMsg("Failed to get Card Serial Number!", err);
                    strSerialNumber = "";
                }
            }
            catch { }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }

            return strSerialNumber;
        }



    }
}
