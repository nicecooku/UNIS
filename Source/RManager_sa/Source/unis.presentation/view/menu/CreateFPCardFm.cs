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
using unis.socket.client;
using unis.socket;
using UNIONCOMM.SDK.UCBioBSP;

namespace unis.presentation.view.menu
{
    public partial class CreateFPCardFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public CreateFPCardFm()
        {
            InitializeComponent();
            //InitControlText();

            if (!DisplayFpCardLayout())
            {
                btnCreate.Enabled = false;
            }
            else
            {
                btnCreate.Enabled = true;
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_ISSUECARD);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ISSUEFPCARD);

            grbCardLayout.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CARDLAYOUT);
            grbCardList.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CARDLIST);
            btnCreate.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ISSUE_CARD);
            btcClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_sector.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECTOR);
            col_block.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BLOCK);
            col_keyType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYTYPE);
            col_keyValue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYVALUE);

            col_cardSerial.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDSERIAL);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private bool DisplayFpCardLayout()
        {
            byte[] d_cardsize = new byte[4]; byte[] l_cardsize = new byte[4];
            byte[] d_cardtype = new byte[4]; byte[] l_cardtype = new byte[4];
            byte[] d_readtype = new byte[4]; byte[] l_readtype = new byte[4];
            byte[] d_templatesize = new byte[4]; byte[] l_templatesize = new byte[4];
            byte[] d_templatecount = new byte[4]; byte[] l_templatecount = new byte[4];
            byte[] d_index = new byte[4]; byte[] l_index = new byte[4];
            byte[] d_sector = new byte[4]; byte[] l_sector = new byte[4];
            byte[] d_block = new byte[4]; byte[] l_block = new byte[4];
            byte[] d_start = new byte[4]; byte[] l_start = new byte[4];
            byte[] d_length = new byte[4]; byte[] l_length = new byte[4];
            byte[] d_keytype = new byte[4]; byte[] l_keytype = new byte[4];
            byte[] d_keyvalue = new byte[20]; byte[] l_keyvalue = new byte[4];

            // 기존 설정된 지문카드 레이아웃 정보 리스트 디스플레이
            byte retVal = SocketManager.UDBClient.dbRecordRead("iCardInfo", 5, "",
                    "L_CardSize", UDBClient.DefColType.COL_LONG, d_cardsize, 4, l_cardsize,
                    "L_CardType", UDBClient.DefColType.COL_LONG, d_cardtype, 4, l_cardtype,
                    "L_ReadType", UDBClient.DefColType.COL_LONG, d_readtype, 4, l_readtype,
                    "L_TemplateSize", UDBClient.DefColType.COL_LONG, d_templatesize, 4, l_templatesize,
                    "L_TemplateCount", UDBClient.DefColType.COL_LONG, d_templatecount, 4, l_templatecount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) // Error
            {
                log.Error("[R:iFpCardLayout] Fail to Get CardInfo");
                return false;
            }
            int nCardType = BitConverter.ToInt32(d_cardtype, 0);
            if (nCardType != 1)  // 지문카드 아님
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_FPCARDLAYOUT));
                return false;
            }

            // CardLayout 정보 DB에서 불러오기
            string str;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iCardLayout", 4, "",
                            "L_Sector", UDBClient.DefColType.COL_LONG, d_sector, d_sector.Length, l_sector,
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, d_keytype.Length, l_keytype,
                            "C_KeyValue", UDBClient.DefColType.COL_CHAR, d_keyvalue, d_keyvalue.Length, l_keyvalue,
                            "L_Block", UDBClient.DefColType.COL_LONG, d_block, d_block.Length, l_block
                            );
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nSector = BitConverter.ToInt32(d_sector, 0);
                        int nKeyType = BitConverter.ToInt32(d_keytype, 0);
                        int nBlock = BitConverter.ToInt32(d_block, 0);
                        string strKeyvalue = Common.GetString(d_keyvalue, 0, BitConverter.ToInt32(d_keyvalue, 0));

                        str = string.Format("{0:d3}", nSector);
                        ListViewItem lvi = new ListViewItem(str);
                        lvi.SubItems.Add(nBlock.ToString());
                        if (nKeyType == 0x60)
                            lvi.SubItems.Add("A");
                        else
                            lvi.SubItems.Add("B");

                        //str = string.Format("{0:d2} {1:d2} {2:d2} {3:d2} {4:d2} {5:d2}", d_keyvalue[0], d_keyvalue[2], d_keyvalue[4], d_keyvalue[6], d_keyvalue[8], d_keyvalue[10]);
                        //lvi.SubItems.Add(Common.GetString(d_keyvalue));
                        lvi.SubItems.Add(string.Format("{0} {1} {2} {3} {4} {5}", strKeyvalue.Substring(0, 2), strKeyvalue.Substring(2, 2), strKeyvalue.Substring(3, 2), strKeyvalue.Substring(4, 2), strKeyvalue.Substring(6, 2), strKeyvalue.Substring(8, 2)));
                        lsvCardLayout.Items.Add(lvi);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[FR:iFpCardSector] Fail to get Card Layout.!!!");
            }

            if (lsvCardLayout.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_FPCARDLAYOUT));
                return false;
            }
            else
                return true;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            timer_issue.Start();
        }

        private void btcClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer_issue_Tick(object sender, EventArgs e)
        {
            timer_issue.Stop();

            // 카드 발행 시작 알림
            try
            {
                System.Media.SoundPlayer player1 = new System.Media.SoundPlayer(string.Format("{0}\\CARD_1.wav", Global.StartupPath));
                player1.Play();
            }
            catch { }

            // 카드 시리얼 받아두자
            try
            {
                byte[] cSerialNumber = new byte[128];
                byte[] buff = new byte[SIZE.CARDNUM];
                byte len;

                uint err = Global.ucBioAPI.OpenDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
                if (err != UCBioAPI.Error.NONE)
                {
                    BSPErrorMsg(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTDEVICE), err);
                    return;
                }

                UNIONCOMM.SDK.UCBioBSP.UCBioAPI.SmartCard smartCard = new UCBioAPI.SmartCard(Global.ucBioAPI);

                err = smartCard.ReadSerial(out buff);
                len = (byte)buff.Length;
                if (err == UCBioAPI.Error.NONE)
                {
                    byte[] temp = new byte[SIZE.CARDNUM];
                    // 정상 처리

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

                    ListViewItem lvi = new ListViewItem(Common.GetString(cSerialNumber));
                    lvi.SubItems.Add("");
                    lsvCardList.Items.Insert(0, lvi);
                }
                else if (err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_DEVICE || err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_FIRMWARE)
                {
                    // 장비 점검
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_CARDREADER));
                    return;
                }
                else if (err == UCBioAPI.Error.FUNCTION_FAIL)
                {
                    // 시간 초과
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_TIMEOVER_CARDREAD));
                    return;
                }
                else
                {
                    // 기타 에러 상황
                    BSPErrorMsg("Failed to get Card Serial Number!", err);
                    return;
                }

                err = smartCard.RFPowerOn();
                byte[] newAccBitA = new byte[4] { 0xFF, 0x07, 0x80, 0x69 };
                byte[] newAccBitB = new byte[4] { 0x0F, 0x00, 0xFF, 0x00 };
                byte[] newAccBit = new byte[4];
                byte[] keyValue = new byte[20];
                byte[] newKeyA = new byte[6], newKeyB = new byte[6];

                bool bResult = true;
                //string str, sKeyType;
                int nCount = lsvCardLayout.Items.Count;
                for (int i = 0; i < nCount; i++)
                {
                    // Layout 값 얻기
                    byte byteSector = Convert.ToByte(lsvCardLayout.Items[i].SubItems[0].Text);   // Sector Number
                    byte byteBlock = Convert.ToByte(lsvCardLayout.Items[i].SubItems[1].Text);   // Block Number
                    string strKeyType = lsvCardLayout.Items[i].SubItems[2].Text; // Key Type
                    string strkeyValue = lsvCardLayout.Items[i].SubItems[3].Text; // Key Value			
                    byte[] tmpKeyValue = Common.GetBytes(strkeyValue.Replace(" " , ""));
                    Common.memcpy(keyValue, 0, tmpKeyValue, 0, tmpKeyValue.Length);
                    if (strKeyType == "A")
                    {
                        Common.memcpy(newAccBit, 0, newAccBitA, 0, 4);             	// A Key Access Bit
                        Common.StrToHex(keyValue, ref newKeyA, 12);	                        // A Key Setting
                        newKeyB = new byte[6] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };	    // B Key 0xFF
                    }
                    else
                    {
                        Common.memcpy(newAccBit, 0, newAccBitB, 0, 4);	                // B Key Access Bit
                        newKeyA = new byte[6] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };		// A Key 0xFF
                        Common.StrToHex(keyValue, ref newKeyB, 12);	                        // B Key Setting
                    }
                    keyValue[0] = 0xFF; keyValue[1] = 0xFF; keyValue[2] = 0xFF; keyValue[3] = 0xFF; keyValue[4] = 0xFF; keyValue[5] = 0xFF;	// Access 할 Key Setting(DEFAULT)

                    err = smartCard.WriteSectorTrailer(byteSector, byteBlock, newAccBit, newKeyA, newKeyB, keyValue, UCBioAPI.SmartCard.AUTH_MODE.KEYA, UCBioAPI.SmartCard.LED_MODE.TOGGLE);
                    if (err == UCBioAPI.Error.NONE)
                    {
                        lsvCardList.Items[0].SubItems[1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                    }
                    else if (err == UCBioAPI.Error.SMARTCARD_FUNCTION_FAILED) // 시간초과
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_CREATEFPCARD));
                        bResult = false;
                        break;
                    }
                    else if (err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_DEVICE || err == UCBioAPI.Error.SMARTCARD_NOT_SUPPORTED_FIRMWARE)
                    {
                        // 장비 점검 
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_CARDREADER));
                        bResult = false;
                        break;
                    }
                    else // 기타상황
                    {
                        // 기타 에러 상황
                        BSPErrorMsg("Failed to get Card Serial Number!", err);
                        bResult = false;
                        break;
                    }
                }

                if (!bResult)
                {
                    // 에러 발생 알림
                    lsvCardList.Items[0].SubItems[1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                    err = smartCard.RFPowerOff();
                    return;
                }

                // 카드 발행 성공 ==> 리스트에 기록
                try
                {
                    System.Media.SoundPlayer player2 = new System.Media.SoundPlayer(string.Format("{0}\\CARD_2.wav", Global.StartupPath));
                    player2.Play();
                }
                catch { }

                timer_issue.Start();
            }
            catch { }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }

        void BSPErrorMsg(string szMsg, uint err)
        {
            string szFormat = string.Format("{0} (Error : 0x{1})", szMsg, err);
            MessageBoxEx.Show(szFormat);
        }

        private void CreateFPCardFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer_issue.Stop();
        }

    }
}
