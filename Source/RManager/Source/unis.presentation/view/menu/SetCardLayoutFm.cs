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

namespace unis.presentation.view.menu
{
    public partial class SetCardLayoutFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public SetCardLayoutFm()
        {
            InitializeComponent();
            //InitControlText();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDLAYOUT_INFO); // Title		
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_CARDLAYOUT);

            lblCardCapacity.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_CAPACITY);
            lblCardSector.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_SECTOR);
            lblCardType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_TYPE);
            rdbType0.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_TYPE0);
            rdbType1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_TYPE1);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            grbCardInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_INFO);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnSendToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEND_TO_TERMINAL);

            tab_data.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_TYPE0);
            tab_fingerprint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARD_TYPE1);

            cbbCardCapacity.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDF_EMT_CARDSIZE1K));
            cbbCardCapacity.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDF_EMT_CARDSIZE4K));
            cbbCardCapacity.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDF_EMT_CARDSIZE8K));
            cbbCardCapacity.SelectedIndex = 0;

            // 일반 카드
            #region 일반카드 언어 초기화
            grbDT_ReadType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            grbDT_SerialType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SERIAL_TYPE);

            grbDT_SectorInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FR_SECTORINFO);
            lblDT_Sector.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECTOR);
            lblDT_Block.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BLOCK);
            lblDT_DataStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_START);
            lblDT_DataLength.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LENGTH);
            lblDT_KeyType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYTYPE);
            lblDT_KeyValue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYVALUE);
            lblDT_CardSize.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CARDSIZE);
            rdbDT_ReadType0.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READ_TYPE0);
            rdbDT_ReadType1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READ_TYPE1);
            btnDT_Add.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDT_Delete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnDT_Init.Text = MultiLanguage.GetText(MultiLanUnique.TDM_INITIALIZATION);

            col_dataSector.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECTOR);
            col_dataBlock.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BLOCK);
            col_dataStart.Text = MultiLanguage.GetText(MultiLanUnique.TDS_START);
            col_dataLength.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LENGTH);
            col_dataKeyType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYTYPE);
            col_dataKeyValue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYVALUE);
            col_dataAIDCode.Text = "AID Code";
            #endregion

            // 지문 카드
            #region 지문 카드 언어 초기화
            grbFPInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FP_INFO);
            lblFP_TemplateSize.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TEMPLATESIZE);
            lblFP_TemplateCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TEMPLATECOUNT);
            lblFP_MinSector.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MINSECTOR);
            grbFP_SectorInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FR_SECTORINFO);
            lblFP_SectorNum.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SECTORNUM);
            lblFP_SectorCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SECTORCOUNT);
            lblFP_KeyType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYTYPE);
            lblFP_KeyValue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYVALUE);
            btnFP_Add.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnFP_Delete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnFP_Init.Text = MultiLanguage.GetText(MultiLanUnique.TDM_INITIALIZATION);

            col_sector.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECTOR);
            col_keytype.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYTYPE);
            col_keyvalue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEYVALUE);

            cbbFP_TemplateSize.Items.Add("256");
            cbbFP_TemplateSize.Items.Add("320");
            cbbFP_TemplateSize.Items.Add("400");
            cbbFP_TemplateSize.Items.Add("800");
            cbbFP_TemplateCount.Items.Add("1");
            cbbFP_TemplateCount.Items.Add("2");
            cbbFP_TemplateCount.Items.Add("3");
            cbbFP_TemplateCount.Items.Add("4");
            cbbFP_TemplateCount.Items.Add("5");
            #endregion
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void CardLayoutFm_Load(object sender, EventArgs e)
        {
            // 저장된 값 DB에서 불러오기
            byte[] d_cardsize = new byte[4];
            byte[] d_cardtype = new byte[4];
            byte[] d_readtype = new byte[4];
            byte[] d_templatesize = new byte[4];
            byte[] d_templatecount = new byte[4];
            byte[] dwLen = new byte[4];
            int nCardSize = 1;
            int nCardType = 0;
            int nReadType = 0;
            int nTemplateSize = 0;
            int nTemplateCount = 0;

            byte retVal = SocketManager.UDBClient.dbRecordRead("iCardInfo", 5, "",
                    "L_CardSize", UDBClient.DefColType.COL_LONG, d_cardsize, 4, dwLen,
                    "L_CardType", UDBClient.DefColType.COL_LONG, d_cardtype, 4, dwLen,
                    "L_ReadType", UDBClient.DefColType.COL_LONG, d_readtype, 4, dwLen,
                    "L_TemplateSize", UDBClient.DefColType.COL_LONG, d_templatesize, 4, dwLen,
                    "L_TemplateCount", UDBClient.DefColType.COL_LONG, d_templatecount, 4, dwLen);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // Error
            {
                nCardSize = BitConverter.ToInt32(d_cardsize, 0);
                nCardType = BitConverter.ToInt32(d_cardtype, 0);
                nReadType = BitConverter.ToInt32(d_readtype, 0);
                nTemplateSize = BitConverter.ToInt32(d_templatesize, 0);
                nTemplateCount = BitConverter.ToInt32(d_templatecount, 0);
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[R:iFpCardLayout] Fail to Get FpCard");
                this.Close();
            }

            cbbCardCapacity.Text = string.Format("{0} K", nCardSize);
            if (nCardType == 0)
                rdbType0.Checked = true;
            else
                rdbType1.Checked = true;
            txtCardSector.Text = (nCardSize * 16).ToString();

            #region 일반 카드
            cbbDT_Block.Items.Add("0");
            cbbDT_Block.Items.Add("1");
            cbbDT_Block.Items.Add("2");

            rdbDT_KeyType0.Checked = true;
            txtDT_CardDataSize.Text = "0";

            if (tabControl1.SelectedIndex == 0) // 일반카드
            {
                LoadCardLayout_Data();
            }
            else // DB 자료 없음 ==> 기본값 셋팅
            {
                rdbDT_ReadType0.Checked = false; // 시리얼번호
                rdbDT_SerialType0.Checked = false; // Default
                cbbDT_Block.SelectedIndex = 0;
            }

            if (nReadType == 0)
                rdbDT_ReadType0.Checked = true;
            else if (nReadType == 1)
                rdbDT_ReadType1.Checked = true;
            else if (nReadType == 2)
                rdbDT_ReadType2.Checked = true;

            if (nTemplateSize == 0)
                rdbDT_SerialType0.Checked = true;
            else if (nTemplateSize == 1)
                rdbDT_SerialType1.Checked = true;
            else if (nTemplateSize == 2)
                rdbDT_SerialType2.Checked = true;
            else if (nTemplateSize == 3)
                rdbDT_SerialType3.Checked = true;

            //OnRbReadType();
            //OnSelchangeCbSector();
            #endregion

            #region 지문 카드
            txtFP_SectorCount.Text = "0";
            rdbFP_KeyType0.Checked = true;
            if (nCardType == 1)
            {
                cbbFP_TemplateSize.Text = nTemplateSize.ToString();
                cbbFP_TemplateCount.Text = nTemplateCount.ToString();
                LoadCardLayout_FP();
            }
            else
            {
                // 초기화
                cbbFP_TemplateSize.Text = "256";
                cbbFP_TemplateCount.Text = "1";
            }

            CalculateMinimumSector();

            #endregion

            InitializeSectorNumber_Data();
            InitializeSectorNumber_FP();
        }

        private void cbbCardCapacity_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCardSector.Text = (Convert.ToInt32(cbbCardCapacity.Text.Replace("K", "")) * 16).ToString();

            lsvData.Items.Clear();
            lsvFP.Items.Clear();

            InitializeSectorNumber_Data();
            InitializeSectorNumber_FP();
        }

        private void rdbType0_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbType0.Checked)
                tabControl1.SelectedIndex = 0;
        }

        private void rdbType1_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbType1.Checked)
                tabControl1.SelectedIndex = 1;
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0 && !rdbType0.Checked)
                rdbType0.Checked = true;
            else if (tabControl1.SelectedIndex == 1 && !rdbType1.Checked)
                rdbType1.Checked = true;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (cbbCardCapacity.SelectedIndex < 0)
            {
                MessageBoxEx.Show("Please select the card capacity.");
                return;
            }

            if (rdbType0.Checked)
                SaveDataCardLayout();
            else
                SaveFpCardLayout();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSendToTerminal_Click(object sender, EventArgs e)
        {
            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_SendType = SocketManager.CMD.SEND_CARDLAYOUT;
            dlg.ShowDialog();
        }

        private void SaveDataCardLayout()
        {

            if (Convert.ToInt32(txtDT_CardDataSize.Text) > SIZE.CARDNUM)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVER_CARDDATA));
                return;
            }

            // DB 에 등록합시다.(기존값 삭제 ==> 새로 등록)
            bool bResult = true;
            byte retVal;
            SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            retVal = SocketManager.UDBClient.dbRecordDelete("iCardInfo", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iCardInfo] Fail to Set DataCard");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iCardLayout", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iCardLayout] Fail to Set DataCard");
                bResult = false;
            }
            // 저장할 값 지정
            int nCardSize = Convert.ToInt32(cbbCardCapacity.Text.Replace("K", ""));
            int nCardType = rdbType0.Checked ? 0 : 1;

            int nReadType = 0;
            if (rdbDT_ReadType0.Checked)
                nReadType = 0;
            else if (rdbDT_ReadType1.Checked)
                nReadType = 1;
            else if (rdbDT_ReadType2.Checked)
                nReadType = 2;

            int nTemplateSize = 0;
            if (nReadType == 0) // 시리얼 번호 정보 입력
            {
                if (rdbDT_SerialType0.Checked)
                    nTemplateSize = 0;
                if (rdbDT_SerialType1.Checked)
                    nTemplateSize = 1;
                if (rdbDT_SerialType2.Checked)
                    nTemplateSize = 2;
                if (rdbDT_SerialType3.Checked)
                    nTemplateSize = 3;
            }
            int nTemplatecount = 0;

            retVal = SocketManager.UDBClient.dbRecordWrite("iCardInfo", 5,
                            "L_CardSize", UDBClient.DefColType.COL_LONG, nCardSize, 4,
                            "L_CardType", UDBClient.DefColType.COL_LONG, nCardType, 4,
                            "L_ReadType", UDBClient.DefColType.COL_LONG, nReadType, 4,
                            "L_TemplateSize", UDBClient.DefColType.COL_LONG, nTemplateSize, 4,
                            "L_TemplateCount", UDBClient.DefColType.COL_LONG, nTemplatecount, 4);

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:iCardInfo] Fail to Set DataCard");
                bResult = false;
            }

            //string str;
            int nItem = 0;
            int nIndex = 0, nSector = 0, nBlock = 0, nStart = 0, nLength = 0, nKeyType = 0;
            string strKeyValue, strAIDCode;
            int nCount = lsvData.Items.Count;
            while (bResult && nItem < nCount)
            {
                nIndex = nItem;
                nSector = Convert.ToInt32(lsvData.Items[nItem].SubItems[0].Text);
                nBlock = Convert.ToInt32(lsvData.Items[nItem].SubItems[1].Text);
                nStart = Convert.ToInt32(lsvData.Items[nItem].SubItems[2].Text);
                nLength = Convert.ToInt32(lsvData.Items[nItem].SubItems[3].Text);
                nKeyType = lsvData.Items[nItem].SubItems[4].Text == "A" ? 0x60 : 0x61;
                strKeyValue = lsvData.Items[nItem].SubItems[5].Text;
                strKeyValue = strKeyValue.Replace(" ", "");
                if (rdbDT_ReadType2.Checked)
                    strAIDCode = lsvData.Items[nItem].SubItems[6].Text;
                else
                    strAIDCode = "ffff";

                retVal = SocketManager.UDBClient.dbRecordWrite("iCardLayout", 8,
                            "L_Index", UDBClient.DefColType.COL_LONG, nIndex, 4,
                            "L_Sector", UDBClient.DefColType.COL_LONG, nSector, 4,
                            "L_Block", UDBClient.DefColType.COL_LONG, nBlock, 4,
                            "L_Start", UDBClient.DefColType.COL_LONG, nStart, 4,
                            "L_Length", UDBClient.DefColType.COL_LONG, nLength, 4,
                            "L_KeyType", UDBClient.DefColType.COL_LONG, nKeyType, 4,
                            "C_KeyValue", UDBClient.DefColType.COL_CHAR, strKeyValue, Common.GetLength(strKeyValue),
                            "C_AIDCode", UDBClient.DefColType.COL_VCHAR, strAIDCode, Common.GetLength(strAIDCode));

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iCardLayout] Fail to Set DataCard");
                    bResult = false;
                }
                nItem++;
            }
            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_CARD_LAYOUT, LOG.PROC_APPLY, "Standard Card");

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CARDLAYOUT_SETOK));
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CARDLAYOUT_SETNG));
            }
            
        }

        private void SaveFpCardLayout()
        {
            if (lsvFP.Items.Count < Convert.ToInt32(txtFP_MinSector.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_LACK_SECTOR));
                return;
            }

            // DB 에 등록합시다.(기존값 삭제 ==> 새로 등록)
            bool bResult = true;
            byte retVal;

            SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            
            retVal = SocketManager.UDBClient.dbRecordDelete("iCardInfo", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iCardInfo] Fail to Set FpCard");
                bResult = false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("iCardLayout", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iCardLayout] Fail to Set FpCard");
                bResult = false;
            }
            // 저장할 값 지정
            int nCardsize = Convert.ToInt32(cbbCardCapacity.Text.Replace("K", ""));
            int nCardtype = rdbType0.Checked ? 0 : 1;
            int nReadtype = 0;
            int nTemplatesize = Convert.ToInt32(cbbFP_TemplateSize.Text);
            int nTemplatecount = Convert.ToInt32(cbbFP_TemplateCount.Text);

            retVal = SocketManager.UDBClient.dbRecordWrite("iCardInfo", 5,
                            "L_CardSize", UDBClient.DefColType.COL_LONG, nCardsize, 4,
                            "L_CardType", UDBClient.DefColType.COL_LONG, nCardtype, 4,
                            "L_ReadType", UDBClient.DefColType.COL_LONG, nReadtype, 4,
                            "L_TemplateSize", UDBClient.DefColType.COL_LONG, nTemplatesize, 4,
                            "L_TemplateCount", UDBClient.DefColType.COL_LONG, nTemplatecount, 4);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:iCardInfo] Fail to Set FpCard");
                bResult = false;
            }

            //string str;
            int nItem = 0;
            int nSector = 0, nBlock = 0, nStart = 0, nLength = 0, nKeyType = 0;
            string strKeyValue;

            int nCount = lsvFP.Items.Count;
            while (bResult && nItem < nCount)
            {
                nSector = Convert.ToInt32(lsvFP.Items[nItem].SubItems[0].Text);
                if (lsvFP.Items[nItem].SubItems[1].Text == "A")
                    nKeyType = 0x60;
                else
                    nKeyType = 0x61;
                strKeyValue = lsvFP.Items[nItem].SubItems[2].Text;
                strKeyValue = strKeyValue.Replace(" ", "");

                nBlock = 0;
                nStart = 0;
                nLength = 0;

                retVal = SocketManager.UDBClient.dbRecordWrite("iCardLayout", 6,
                            "L_Sector", UDBClient.DefColType.COL_LONG, nSector, 4,
                            "L_Block", UDBClient.DefColType.COL_LONG, nBlock, 4,
                            "L_Start", UDBClient.DefColType.COL_LONG, nStart, 4,
                            "L_Length", UDBClient.DefColType.COL_LONG, nLength, 4,
                            "L_KeyType", UDBClient.DefColType.COL_LONG, nKeyType, 4,
                            "C_KeyValue", UDBClient.DefColType.COL_CHAR, strKeyValue, Common.GetLength(strKeyValue));

                /*
                retVal = SocketManager.UDBClient.dbRecordWrite("iCardLayout", 6,
                            "L_Sector", COL_LONG, &d_sector, &l_sector,
                            "L_Block", COL_LONG, &d_block, l_block,
                            "L_Start", COL_LONG, &d_start, l_start,
                            "L_Length", COL_LONG, &d_length, l_length,
                            "L_KeyType", COL_LONG, &d_keytype, l_keytype,
                            "C_KeyValue", COL_CHAR, &d_keyvalue, l_keyvalue);
                */
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iCardLayout] Fail to Set FpCard");
                    bResult = false;
                }
                nItem++;
            }
            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_CARD_LAYOUT, LOG.PROC_APPLY, "FP Card");

                MessageBoxEx.Show((MultiLanguage.GetText(MultiLanUnique.TDS_CARDLAYOUT_SETOK)));
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show((MultiLanguage.GetText(MultiLanUnique.TDS_CARDLAYOUT_SETNG)));
            }
            
        }


        #region 일반 카드

        private bool LoadCardLayout_Data()
        {
            // Info 정보는 부모에서 받자(시리얼 정보도 부모에서 받음)
            //m_nReadType = ((CSetCardLayoutDlg*)pDlg)->d_readtype;
            //m_nSerialType = ((CSetCardLayoutDlg*)pDlg)->d_templatesize;

            // CardLayout 정보 DB에서 불러오기
            //int nItem = 0;
            bool bResult = true;

            byte[] d_sector = new byte[4];
            byte[] d_block = new byte[4];
            byte[] d_start = new byte[4];
            byte[] d_length = new byte[4];
            byte[] d_keytype = new byte[4];
            byte[] d_keyvalue = new byte[20]; byte[] l_keyvalue = new byte[4];
            byte[] d_AIDCode = new byte[17]; byte[] l_AIDCode = new byte[4];
            byte[] dwLen = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iCardLayout", 7, "order by L_Index",
                            "L_Sector", UDBClient.DefColType.COL_LONG, d_sector, d_sector.Length, dwLen,
                            "L_Block", UDBClient.DefColType.COL_LONG, d_block, d_block.Length, dwLen,
                            "L_Start", UDBClient.DefColType.COL_LONG, d_start, d_start.Length, dwLen,
                            "L_Length", UDBClient.DefColType.COL_LONG, d_length, d_length.Length, dwLen,
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, d_keytype.Length, dwLen,
                            "C_KeyValue", UDBClient.DefColType.COL_CHAR, d_keyvalue, d_keyvalue.Length, l_keyvalue,
                            "C_AIDCode", UDBClient.DefColType.COL_VCHAR, d_AIDCode, d_AIDCode.Length, l_AIDCode);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nSector = BitConverter.ToInt32(d_sector, 0);
                        int nBlock = BitConverter.ToInt32(d_block, 0);
                        int nStart = BitConverter.ToInt32(d_start, 0);
                        int nLength = BitConverter.ToInt32(d_length, 0);
                        int nKeytype = BitConverter.ToInt32(d_keytype, 0);
                        string strKeyvalue = Common.GetString(d_keyvalue, 0, BitConverter.ToInt32(d_keyvalue, 0));
                        string strAIDCode = Common.GetString(d_AIDCode, 0, BitConverter.ToInt32(d_AIDCode, 0));

                        ListViewItem lvi = new ListViewItem(nSector.ToString().PadLeft(3, '0'));
                        lvi.Name = nSector.ToString().PadLeft(3, '0');
                        lvi.SubItems.Add(nBlock.ToString());
                        lvi.SubItems.Add(nStart.ToString());
                        lvi.SubItems.Add(nLength.ToString());
                        if (nKeytype == 0x60)
                            lvi.SubItems.Add("A");
                        else
                            lvi.SubItems.Add("B");

                        //str.Format("%.2s %.2s %.2s %.2s %.2s %.2s",
                        //    &d_keyvalue[0], &d_keyvalue[2], &d_keyvalue[4], &d_keyvalue[6], &d_keyvalue[8], &d_keyvalue[10]);
                        //m_lclist.SetItemText(nItem, 5, str);
                        //str.Format("%.2s %.2s", &d_AIDCode[0], &d_AIDCode[2]);
                        //m_lclist.SetItemText(nItem, 6, str);
                        //lvi.SubItems.Add(strKeyvalue);
                        lvi.SubItems.Add(string.Format("{0} {1} {2} {3} {4} {5}", strKeyvalue.Substring(0, 2), strKeyvalue.Substring(2, 2), strKeyvalue.Substring(4, 2), strKeyvalue.Substring(6, 2), strKeyvalue.Substring(8, 2), strKeyvalue.Substring(10, 2)));
                        lvi.SubItems.Add(strAIDCode);
                        lsvData.Items.Add(lvi);
                        txtDT_CardDataSize.Text = (Convert.ToInt32(txtDT_CardDataSize.Text) + nLength).ToString();

                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:iFpCardSector] Fail to get FpCardSector.!!!");
                    bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
            return bResult;
        }

        private void btnDT_Add_Click(object sender, EventArgs e)
        {
            //if (cbbFP_SectorNum.Text == "")
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SECTOR));
            //    return;
            //}

            if (txtDT_KeyValue1.Text.Length != 2 ||
                txtDT_KeyValue2.Text.Length != 2 ||
                txtDT_KeyValue3.Text.Length != 2 ||
                txtDT_KeyValue4.Text.Length != 2 ||
                txtDT_KeyValue5.Text.Length != 2 ||
                txtDT_KeyValue6.Text.Length != 2)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_KEYVALUE));
                return;
            }
            if (Convert.ToInt32(txtDT_DataStart.Text) >= 16)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATASTART));
                return;
            }
            if (Convert.ToInt32(txtDT_DataStart.Text) + Convert.ToInt32(txtDT_DataLength.Text) > 16)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                return;
            }
            if (rdbDT_ReadType2.Checked) // MAD
            {
                if (txtDT_AidCode1.Text.Length != 2 ||
                   txtDT_AidCode2.Text.Length != 2)
                {
                    MessageBoxEx.Show("Please input AID code value");
                    return;
                }
            }

            // 추가하자
            ListViewItem lvi = new ListViewItem(cbbDT_Sector.Text.PadLeft(3, '0'));
            lvi.Name = cbbDT_Sector.Text.PadLeft(3, '0');
            lvi.SubItems.Add(cbbDT_Block.SelectedIndex.ToString());
            lvi.SubItems.Add(txtDT_DataStart.Text);
            lvi.SubItems.Add(txtDT_DataLength.Text);
            if (rdbDT_KeyType0.Checked)
                lvi.SubItems.Add("A");
            else
                lvi.SubItems.Add("B");
            lvi.SubItems.Add(string.Format("{0} {1} {2} {3} {4} {5}", txtDT_KeyValue1.Text, txtDT_KeyValue2.Text, txtDT_KeyValue3.Text, txtDT_KeyValue4.Text, txtDT_KeyValue5.Text, txtDT_KeyValue6.Text));


            if (rdbDT_ReadType2.Checked) // MAD
            {
                lvi.SubItems.Add(string.Format("{0} {1}", txtDT_AidCode1.Text, txtDT_AidCode2.Text));
            }

            lsvData.Items.Add(lvi);

            txtDT_CardDataSize.Text = (Convert.ToInt32(txtDT_CardDataSize.Text) + Convert.ToInt32(txtDT_DataLength)).ToString();

        }

        private void btnDT_Delete_Click(object sender, EventArgs e)
        {
            // 선택된 리스트 삭제            
            if (lsvData.SelectedItems.Count < 1) // No Select
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
            }
            else
            {
                txtDT_CardDataSize.Text = (Convert.ToInt32(txtDT_CardDataSize.Text) - Convert.ToInt32(lsvData.SelectedItems[0].SubItems[3].Text)).ToString();
                lsvData.Items.Remove(lsvData.SelectedItems[0]);
            }
        }

        private void btnDT_Init_Click(object sender, EventArgs e)
        {
            txtDT_CardDataSize.Text = "0";
            lsvData.Items.Clear();
        }

        private void rdbDT_ReadType0_CheckedChanged(object sender, EventArgs e)
        {// 시리얼
            grbDT_SerialType.Enabled = true;
            rdbDT_SerialType0.Enabled = true;
            rdbDT_SerialType1.Enabled = true;
            rdbDT_SerialType2.Enabled = true;
            rdbDT_SerialType3.Enabled = true;

            grbDT_SectorInfo.Enabled = false;
            lblDT_Sector.Enabled = false;
            lblDT_CardSize.Enabled = false;
            lblDT_DataStart.Enabled = false;
            lblDT_Block.Enabled = false;
            lblDT_DataLength.Enabled = false;
            lblDT_KeyType.Enabled = false;
            lblDT_KeyValue.Enabled = false;
            lblDT_AppCode.Enabled = false;
            txtDT_CardDataSize.Enabled = false;
            lsvData.Enabled = false;

            cbbDT_Sector.Enabled = false;
            cbbDT_Block.Enabled = false;
            txtDT_DataStart.Enabled = false;
            txtDT_DataLength.Enabled = false;
            rdbDT_KeyType0.Enabled = false;
            rdbDT_KeyType1.Enabled = false;
            txtDT_KeyValue1.Enabled = false;
            txtDT_KeyValue2.Enabled = false;
            txtDT_KeyValue3.Enabled = false;
            txtDT_KeyValue4.Enabled = false;
            txtDT_KeyValue5.Enabled = false;
            txtDT_KeyValue6.Enabled = false;

            btnDT_Init.Enabled = false;
            btnDT_Add.Enabled = false;
            btnDT_Delete.Enabled = false;
            lblDT_AppCode.Visible = false;
            txtDT_AidCode1.Visible = false;
            txtDT_AidCode2.Visible = false;
        }

        private void rdbDT_ReadType1_CheckedChanged(object sender, EventArgs e)
        {// 데이타 사용            
            grbDT_SerialType.Enabled = false;
            rdbDT_SerialType0.Enabled = false;
            rdbDT_SerialType1.Enabled = false;
            rdbDT_SerialType2.Enabled = false;
            rdbDT_SerialType3.Enabled = false;

            InitializeSectorNumber_Data();

            grbDT_SectorInfo.Enabled = true;
            lblDT_Sector.Enabled = true;
            lblDT_CardSize.Enabled = true;
            lblDT_DataStart.Enabled = true;
            lblDT_Block.Enabled = true;
            lblDT_DataLength.Enabled = true;
            lblDT_KeyType.Enabled = true;
            lblDT_KeyValue.Enabled = true;
            lblDT_AppCode.Enabled = true;
            txtDT_CardDataSize.Enabled = true;
            lsvData.Enabled = true;

            cbbDT_Sector.Enabled = true;
            cbbDT_Block.Enabled = true;
            txtDT_DataStart.Enabled = true;
            txtDT_DataLength.Enabled = true;
            rdbDT_KeyType0.Enabled = true;
            rdbDT_KeyType1.Enabled = true;
            txtDT_KeyValue1.Enabled = true;
            txtDT_KeyValue2.Enabled = true;
            txtDT_KeyValue3.Enabled = true;
            txtDT_KeyValue4.Enabled = true;
            txtDT_KeyValue5.Enabled = true;
            txtDT_KeyValue6.Enabled = true;

            btnDT_Init.Enabled = true;
            btnDT_Add.Enabled = true;
            btnDT_Delete.Enabled = true;
            lblDT_AppCode.Visible = false;
            txtDT_AidCode1.Visible = false;
            txtDT_AidCode2.Visible = false;
        }

        private void rdbDT_ReadType2_CheckedChanged(object sender, EventArgs e)
        {// MAD
            grbDT_SerialType.Enabled = false;
            rdbDT_SerialType0.Enabled = false;
            rdbDT_SerialType1.Enabled = false;
            rdbDT_SerialType2.Enabled = false;
            rdbDT_SerialType3.Enabled = false;

            InitializeSectorNumber_Data();

            grbDT_SectorInfo.Enabled = true;
            lblDT_Sector.Enabled = true;
            lblDT_CardSize.Enabled = true;
            lblDT_DataStart.Enabled = true;
            lblDT_Block.Enabled = true;
            lblDT_DataLength.Enabled = true;
            lblDT_KeyType.Enabled = true;
            lblDT_KeyValue.Enabled = true;
            lblDT_AppCode.Enabled = true;
            txtDT_CardDataSize.Enabled = true;
            lsvData.Enabled = true;

            cbbDT_Sector.Enabled = true;
            cbbDT_Block.Enabled = true;
            txtDT_DataStart.Enabled = true;
            txtDT_DataLength.Enabled = true;
            rdbDT_KeyType0.Enabled = true;
            rdbDT_KeyType1.Enabled = true;
            txtDT_KeyValue1.Enabled = true;
            txtDT_KeyValue2.Enabled = true;
            txtDT_KeyValue3.Enabled = true;
            txtDT_KeyValue4.Enabled = true;
            txtDT_KeyValue5.Enabled = true;
            txtDT_KeyValue6.Enabled = true;

            btnDT_Add.Enabled = true;
            btnDT_Delete.Enabled = true;
            lblDT_AppCode.Visible = true;
            txtDT_AidCode1.Visible = true;
            txtDT_AidCode2.Visible = true;

            // AID  값은 0 번섹터 에서만 의미있음
            string str = cbbDT_Sector.Text;
            if ((str.Length > 0 ? Convert.ToInt32(str) : 0) == 0 && str.Length > 0)
            {
                lblDT_AppCode.Visible = true;
                txtDT_AidCode1.Visible = true;
                txtDT_AidCode2.Visible = true;
            }
            else
            {
                txtDT_AidCode1.Text = "ff";
                txtDT_AidCode2.Text = "ff";
                lblDT_AppCode.Visible = false;
                txtDT_AidCode1.Visible = false;
                txtDT_AidCode2.Visible = false;
            }
        }

        private void InitializeSectorNumber_Data()
        {
            cbbDT_Sector.Items.Clear();

            int nTotalSector = Convert.ToInt32(txtCardSector.Text);
            for (int i = 0; i < nTotalSector; i++)
            {
                string str = string.Format("{0:d3}", i);
                cbbDT_Sector.Items.Add(str);
            }
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count > 0)
            {
                cbbDT_Sector.Text = lsvData.SelectedItems[0].SubItems[0].Text;
                cbbDT_Block.Text = lsvData.SelectedItems[0].SubItems[1].Text;
                txtDT_DataStart.Text = lsvData.SelectedItems[0].SubItems[2].Text;
                txtDT_DataLength.Text = lsvData.SelectedItems[0].SubItems[3].Text;
                if (lsvData.SelectedItems[0].SubItems[4].Text == "A")
                    rdbDT_KeyType0.Checked = true;
                else
                    rdbDT_KeyType1.Checked = true;
                string[] strArr = lsvData.SelectedItems[0].SubItems[5].Text.Split(' ');
                txtDT_KeyValue1.Text = strArr[0];
                txtDT_KeyValue2.Text = strArr[1];
                txtDT_KeyValue3.Text = strArr[2];
                txtDT_KeyValue4.Text = strArr[3];
                txtDT_KeyValue5.Text = strArr[4];
                txtDT_KeyValue6.Text = strArr[5];
            }
        }

        private void cbbDT_Sector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdbDT_ReadType2.Checked) // MAD
            {
                string str = cbbDT_Sector.Text;
                if (Convert.ToInt32(str) == 0 && str.Length > 0)
                {
                    lblDT_AppCode.Visible = true;
                    txtDT_AidCode1.Visible = true;
                    txtDT_AidCode2.Visible = true;
                }
                else
                {
                    txtDT_AidCode1.Text = "ff";
                    txtDT_AidCode2.Text = "ff";
                    lblDT_AppCode.Visible = false;
                    txtDT_AidCode1.Visible = false;
                    txtDT_AidCode2.Visible = false;
                }
            }
        }
        #endregion

        #region 지문 카드
        private bool LoadCardLayout_FP()
        {
            //int nItem = 0;
            bool bResult = true;

            byte[] d_sector = new byte[4];
            byte[] d_keytype = new byte[4];
            byte[] d_keyvalue = new byte[20]; byte[] l_keyvalue = new byte[4];
            byte[] dwLen = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iCardLayout", 3, "",
                            "L_Sector", UDBClient.DefColType.COL_LONG, d_sector, d_sector.Length, dwLen,
                            "L_KeyType", UDBClient.DefColType.COL_LONG, d_keytype, d_keytype.Length, dwLen,
                            "C_KeyValue", UDBClient.DefColType.COL_CHAR, d_keyvalue, d_keyvalue.Length, l_keyvalue);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nSector = BitConverter.ToInt32(d_sector, 0);
                        int nKeytype = BitConverter.ToInt32(d_keytype, 0);
                        string strKeyvalue = Common.GetString(d_keyvalue, 0, BitConverter.ToInt32(l_keyvalue, 0));

                        ListViewItem lvi = new ListViewItem(nSector.ToString().PadLeft(3, '0'));
                        lvi.Name = nSector.ToString().PadLeft(3, '0');
                        if (nKeytype == 0x60)
                            lvi.SubItems.Add("A");
                        else
                            lvi.SubItems.Add("B");
                        lvi.SubItems.Add(string.Format("{0} {1} {2} {3} {4} {5}", strKeyvalue.Substring(0, 2), strKeyvalue.Substring(2, 2), strKeyvalue.Substring(3, 2), strKeyvalue.Substring(4, 2), strKeyvalue.Substring(6, 2), strKeyvalue.Substring(8, 2)));
                        lsvFP.Items.Add(lvi);
                        txtFP_SectorCount.Text = (Convert.ToInt32(txtFP_SectorCount.Text) + 1).ToString(); ;

                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:iFpCardSector] Fail to get FpCardSector.!!!");
                    bResult = false;
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
            return bResult;
        }

        private void CalculateMinimumSector()
        {
            int templateCount, templateSize;
            templateSize = Convert.ToInt32(cbbFP_TemplateSize.Text);
            templateCount = string.IsNullOrEmpty(cbbFP_TemplateCount.Text) ? 0 : Convert.ToInt32(cbbFP_TemplateCount.Text);

            int bufferSize = Marshal.SizeOf(new FpCard_Header()) + (templateCount * templateSize); // Header 24
            txtFP_MinSector.Text = (bufferSize / 48).ToString(); // 1Sector = 3Block = 48 byte
            //if(m_nNeedSector < bufferSize * 48) m_nNeedSector += 1; // Ceiling
            if (bufferSize % 48 > 0)
                txtFP_MinSector.Text = (Convert.ToInt32(txtFP_MinSector.Text) + 1).ToString(); // Ceiling
        }

        private void btnFP_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbFP_SectorNum.Text))
            {
                MessageBoxEx.Show((MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SECTOR)));
                return;
            }

            if (txtFP_KeyValue1.Text.Length != 2 ||
                txtFP_KeyValue2.Text.Length != 2 ||
                txtFP_KeyValue3.Text.Length != 2 ||
                txtFP_KeyValue4.Text.Length != 2 ||
                txtFP_KeyValue5.Text.Length != 2 ||
                txtFP_KeyValue6.Text.Length != 2)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_KEYVALUE));
                return;
            }

            string str = string.Format("{0:d3}", Convert.ToInt32(cbbFP_SectorNum.Text));
            // 기존 등록 리스트 찾기

            if (!lsvFP.Items.ContainsKey(str)) // None
            {
                ListViewItem lvi = new ListViewItem(str);
                lvi.Name = str;
                if (rdbDT_KeyType0.Checked)
                    lvi.SubItems.Add("A");
                else
                    lvi.SubItems.Add("B");
                lvi.SubItems.Add(string.Format("{0} {1} {2} {3} {4} {5}", txtFP_KeyValue1.Text, txtFP_KeyValue2.Text, txtFP_KeyValue3.Text, txtFP_KeyValue4.Text, txtFP_KeyValue5.Text, txtFP_KeyValue6.Text));
                lsvFP.Items.Add(lvi);

                txtFP_SectorCount.Text = (Convert.ToInt32(txtFP_SectorCount.Text) + 1).ToString();
            }
            else // 이미 등록되어 있음
            {
                MessageBoxEx.Show((MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_SECTOR)));
            }
        }

        private void btnFP_Delete_Click(object sender, EventArgs e)
        {
            // 선택된 리스트 삭제
            if (lsvFP.SelectedItems.Count < 0) // No Select
            {
                MessageBoxEx.Show((MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD)));
            }
            else
            {
                lsvFP.Items.Remove(lsvFP.SelectedItems[0]);
                txtFP_SectorCount.Text = (Convert.ToInt32(txtFP_SectorCount.Text) - 1).ToString();
            }
        }

        private void btnFP_Init_Click(object sender, EventArgs e)
        {
            lsvFP.Items.Clear();
            txtFP_SectorCount.Text = "0";
        }

        private void cbbFP_TemplateSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateMinimumSector();
        }

        private void cbbFP_TemplateCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateMinimumSector();
        }

        private void lsvFP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvFP.SelectedItems.Count > 0)
            {
                cbbFP_SectorNum.Text = lsvFP.SelectedItems[0].SubItems[0].Text;
                if (lsvFP.SelectedItems[0].SubItems[1].Text == "A")
                    rdbFP_KeyType0.Checked = true;
                else
                    rdbFP_KeyType1.Checked = true;
                string[] strArr = lsvFP.SelectedItems[0].SubItems[2].Text.Split(' ');
                txtFP_KeyValue1.Text = strArr[0];
                txtFP_KeyValue2.Text = strArr[1];
                txtFP_KeyValue3.Text = strArr[2];
                txtFP_KeyValue4.Text = strArr[3];
                txtFP_KeyValue5.Text = strArr[4];
                txtFP_KeyValue6.Text = strArr[5];
            }
        }

        private void InitializeSectorNumber_FP()
        {
            cbbFP_SectorNum.Items.Clear();
            for (int i = 0; i < Convert.ToInt32(txtCardSector.Text) - 1; i++)
            {
                string str = string.Format("{0:d3}", i + 1);
                cbbFP_SectorNum.Items.Add(str);
            }
        }
        #endregion


    }
}
