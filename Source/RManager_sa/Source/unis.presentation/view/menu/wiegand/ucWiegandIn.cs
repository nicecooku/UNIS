using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.common.converter;
using unis.socket.client;
using System.Runtime.InteropServices;

namespace unis.presentation.view.menu.wiegand
{
    public partial class ucWiegandIn : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        ucWgSetField[] m_setField = new ucWgSetField[128];
        ucWgSetField[] m_setParity = new ucWgSetField[128];
        ucWgSetField[] pItemMenu = new ucWgSetField[9];

        stWiegandParity[] parityData = new stWiegandParity[128];

        ucWgSetField.WgFieldType m_selectedType;

        stWiegandIn m_wi;

        bool bWaitResponse = false;

        const int NONE_SELECT = -1;
        const string TITLE_NONE = "";
        int m_nCountItem;
        //int m_nSelectMenu;
        int m_nSelectField;
        int m_nSelectParity;

        public ucWiegandIn()
        {
            InitializeComponent();

            m_wi = new stWiegandIn();
            m_selectedType = ucWgSetField.WgFieldType.None;

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;
        }

        private void ucWiegandIn_Load(object sender, EventArgs e)
        {
            int nFieldWidth = 19;// (grbSetField.Width - 32) / 18;
            int nFieldHeight = 19;// (grbSetField.Height - 16) / 9;

            int nCount = -1;
            int nHorizontal = 40, nVertical = 20;
            for (int i = 0; i < m_setField.Length; i++)
            {
                m_setField[i] = new ucWgSetField();
                m_setField[i].ClassType = ucWgSetField.WgClassType.Field;
                m_setField[i].Width = nFieldWidth;
                m_setField[i].Height = nFieldHeight;
                m_setField[i].FieldIndex = i;
                m_setField[i].Enabled = false;
                m_setField[i].onClick += this.setField_onClick;

                m_setParity[i] = new ucWgSetField();
                m_setParity[i].ClassType = ucWgSetField.WgClassType.Parity;
                m_setParity[i].Width = nFieldWidth;
                m_setParity[i].Height = nFieldHeight;
                m_setParity[i].FieldIndex = i;
                m_setParity[i].Enabled = false;
                m_setParity[i].onClick += this.setParity_onClick;

                nCount++;
                if (i != 0 && nCount % 8 == 0 && (i % 16 != 0))
                {
                    nHorizontal += nFieldWidth + 20;
                    nCount = 0;
                }
                else if (i != 0 && i % 16 == 0)
                {
                    nHorizontal = 40;
                    nVertical = nVertical + nFieldHeight + 2;
                }
                else
                {
                    if (i != 0)
                        nHorizontal += nFieldWidth + 2;
                }

                m_setField[i].Location = new Point(nHorizontal, nVertical);
                m_setParity[i].Location = new Point(nHorizontal, nVertical);

                grbSetField.Controls.Add(m_setField[i]);
                grbSetParity.Controls.Add(m_setParity[i]);
            }

            for (int i = 1; i < 129; i++)
            {
                cbbCustomSize.Items.Add(i.ToString());
            }
            cbbCustomSize.SelectedIndex = 0;

            pItemMenu[0] = btnFieldSiteUnused;
            pItemMenu[1] = btnFieldCard1;
            pItemMenu[2] = btnFieldCard2;
            pItemMenu[3] = btnFieldCard3;
            pItemMenu[4] = btnFieldCard4;
            pItemMenu[5] = btnFieldCard5;
            pItemMenu[6] = btnFieldOddParity;
            pItemMenu[7] = btnFieldEventParity;
            pItemMenu[8] = btnFieldNone;

            cbbBitLen.SelectedIndex = 0;
            cbbPortStat.SelectedIndex = 0;
            //cbbSendFail.SelectedIndex = 0;
            //cbbOutType.SelectedIndex = 0;
            cbbSendFail.Text = "";
            cbbOutType.Text = "";
            txtSiteCode.Text = "";
            txtFailData.Text = "";
            EnableCardDataControl(false);
        }

        public void InitControlText()
        {
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnReadFromTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_READFROMTERMINAL);
            btnWriteToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SENDTOTERMINAL);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        {
            cbbTerminal.Items.Clear();
            //SystemConfig.TerminalInfo.Sort();
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
            }

            byte[] code = new byte[SIZE.CODE4 + 1];
            byte[] name = new byte[SIZE.NAME + 1];
            byte[] codeLen = new byte[4];
            byte[] nameLen = new byte[4];
            byte[] wiBuff = new byte[Marshal.SizeOf(new stWiegandIn())];
            byte[] woLen = new byte[4];

            byte retVal = SocketManager.UDBClient.dbFetchRead("tWiegand", 3, "where L_Type = 2 order by C_Code",
                "c_code", UDBClient.DefColType.COL_VCHAR, code, code.Length, codeLen,
                "c_name", UDBClient.DefColType.COL_VCHAR, name, name.Length, nameLen,
                "B_FormatData", UDBClient.DefColType.COL_VBINARY, wiBuff, wiBuff.Length, woLen
                );

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strCode = Common.GetString(code, 0, BitConverter.ToInt32(codeLen, 0));
                    string strName = Common.GetString(name, 0, BitConverter.ToInt32(nameLen, 0));
                    ListViewItem lvi = new ListViewItem(strCode);
                    lvi.Name = strCode;
                    //stWiegandIn wo = new stWiegandIn();
                    //DataManager.ByteToStruct(woBuff, wo);
                    lvi.Tag = (byte[])wiBuff.Clone();
                    lvi.SubItems.Add(strName);
                    lsvData.Items.Add(lvi);
                }
            }
            SocketManager.UDBClient.dbFetchEnd();

            cbbCardType.SelectedIndex = 0;
            txtDigitSize.Text = "0";
            cbbBitOrder.SelectedIndex = 0;

        }

        public void Destroy()
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            byte retVal;

            if (txtCode.Text.Length != 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }

            if (txtName.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                return;
            }

            if (lsvData.Items.ContainsKey(txtCode.Text))             // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            if (!GetWiegandFormatData()) return;

            // 정보 저장
            int d_type = 2; // 1:Out, 2: In
            int l_type = 4;
            byte[] wiBuff = DataManager.StructToByte(m_wi);
            int l_wi = Marshal.SizeOf(new stWiegandIn());
            retVal = SocketManager.UDBClient.dbRecordWrite("tWiegand", 4,
                    "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                    "L_Type", UDBClient.DefColType.COL_LONG, d_type, l_type,
                    "B_FormatData", UDBClient.DefColType.COL_LVBINARY, wiBuff, l_wi);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.Name = txtCode.Text;
                lvi.Tag = wiBuff;
                lvi.SubItems.Add(txtName.Text);
                lsvData.Items.Add(lvi);
                
                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_INSERT, txtCode.Text, "In");
            }
            else
            {
                log.Error("[W:tWiegand] Fail to Regist Wiegand Format.!!!");
                return;
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Length != 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }

            if (txtName.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                return;
            }

            if (!GetWiegandFormatData()) return;

            int idx = lsvData.Items.IndexOfKey(txtCode.Text);
            if (idx < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_MODIFY), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string strQ = string.Format("where C_Code = '{0}' and L_Type = 2", txtCode.Text);

            int l_name = Common.GetLength(txtName.Text);
            byte[] wiBuff = DataManager.StructToByte(m_wi);
            int l_wi = Marshal.SizeOf(new stWiegandIn());

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tWiegand", 2, strQ,
                            "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, l_name,
                            "B_FormatData", UDBClient.DefColType.COL_LVBINARY, wiBuff, l_wi);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items[idx].Tag = wiBuff;
                lsvData.Items[idx].SubItems[1].Text = txtName.Text;

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_MODIFY, txtCode.Text, "In");
            }
            else
            {
                log.Error("[U:tWiegand] Fail to Modify Wiegand Data.!!!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Length != 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }

            int nIdx = lsvData.Items.IndexOfKey(txtCode.Text);
            if (nIdx < 0) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                txtCode.Focus();
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string strQ = string.Format("where C_Code = '{0}' and L_Type = 2", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("tWiegand", strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.RemoveAt(nIdx);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_DELETE, txtCode.Text, "In");
            }
            else
            {
                log.Error("[D:tWiegand] Fail to Delete Wiegand Data.!!!");
            }
        }

        private void btnReadFromTerminal_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbTerminal.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOSET_TERMINAL));
                cbbTerminal.Focus();
                return;
            }

            int nTerminalID = Convert.ToInt32(Common.GetCode(cbbTerminal.Text));

            // 단말기에서 Wiegand 정보 얻음
            btnReadFromTerminal.Enabled = false;
            btnWriteToTerminal.Enabled = false;

            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK;
            bh.Command = 0x41;
            bh.TerminalID = nTerminalID;
            bh.Param3[0] = 0x00; // Get
            bh.Param3[1] = 0x02; // Wiegand IN
            bh.ExtraDataLen = 0; // Get ==> 0
            bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
            //bh.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(wo), bh.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

            bWaitResponse = true;
            timer_event.Start();

            lblStauts.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);
        }

        private void btnWriteToTerminal_Click(object sender, EventArgs e)
        {
            if (!GetWiegandFormatData()) return;

            btnReadFromTerminal.Enabled = false;
            btnWriteToTerminal.Enabled = false;

            //lblStauts.Text =MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            // 전문 생성
            PACKET_HEADER bh = new PACKET_HEADER();
            bh.Start = SocketManager.START_MARK;
            bh.Command = (byte)unis.socket.SocketManager.CMD.WIEGAND_FORMAT;
            bh.TerminalID = 0;
            bh.Param3[0] = 0x01; // Set Info
            bh.Param3[1] = 0x02; // Wiegand OUT
            bh.ExtraDataLen = (ushort)Marshal.SizeOf(new stWiegandIn());
            bh.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(m_wi), bh.ExtraDataLen);
            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WIEGAND_IN);
            dlg.m_pHeader = bh;
            dlg.m_pExtraData = DataManager.StructToByte(m_wi);
            dlg.m_SendType = unis.socket.SocketManager.CMD.WIEGAND_FORMAT;
            dlg.ShowDialog();

            btnReadFromTerminal.Enabled = true;
            btnWriteToTerminal.Enabled = true;
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (!bWaitResponse) return; // 응답 대기 체크
            PACKET_HEADER bh = e.PacketHeader;

            switch (bh.Command)
            {
                case 0x41:
                    if (bh.Param3[0] == 0x00 && bh.Param3[1] == 0x02)
                    {
                        this.SafeInvoke(s =>
                        {
                            timer_event.Stop();
                            bWaitResponse = false;

                            btnReadFromTerminal.Enabled = true;
                            btnWriteToTerminal.Enabled = true;
                            if (bh.ErrorCode[0] == '0')
                            {
                                // 성공
                                lblStauts.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
                                DataManager.ByteToStruct(e.ExtraData, m_wi);
                                SetWiegandFormatData();
                            }
                            else // 실패
                            {
                                // 에러
                                string strMsg = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));
                                lblStauts.Text = strMsg;
                            }
                        });
                    }
                    break;
            }
            return;
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count == 0) return;

            string strCode = lsvData.SelectedItems[0].SubItems[0].Text;
            string strName = lsvData.SelectedItems[0].SubItems[1].Text;
            stWiegandIn wi = null;
            if (lsvData.SelectedItems[0].Tag != null)
            {
                byte[] wiBuff = (byte[])lsvData.SelectedItems[0].Tag;
                wi = new stWiegandIn();
                DataManager.ByteToStruct(wiBuff, wi);
                m_wi = wi;
            }

            SetWiegandFormatData(strCode, strName, wi);

        }

        private void SetWiegandFormatData(string code, string name, stWiegandIn wi)
        {

            txtCode.Text = code;
            txtName.Text = name;

            // Basic Info 
            cbbPortStat.SelectedIndex = wi.portState;
            //txtSiteCode.Text = wo.siteCode.ToString();
            //cbbSendFail.SelectedIndex = wo.sendFail;
            //txtFailData.Text = wo.failID.ToString();
            //cbbOutType.SelectedIndex = wo.byPass;
            txtInterval.Text = wi.tpi.ToString();
            txtWidhTime.Text = wi.tpw.ToString();

            int i;
            // Select 모두 해제
            //if (m_nSelectMenu != NONE_SELECT)
            //{
            //    pItemMenu[m_nSelectMenu]->fSelect = false;
            //    m_nSelectMenu = NONE_SELECT;
            //}
            if (m_nSelectField != NONE_SELECT)
            {
                m_setField[m_nSelectField].IsSelected = false;
                m_setField[m_nSelectField].Refresh();
                m_nSelectField = NONE_SELECT;
            }
            //if (m_nSelectParity != NONE_SELECT)
            //{
            //    m_setParity[m_nSelectParity]->fSelect = false;
            //    m_nSelectParity = NONE_SELECT;
            //}

            // 모든 필드 아이템 초기화
            for (i = 0; i < 128; i++)
            {
                m_setField[i].FieldType = ucWgSetField.WgFieldType.None;//.Text = "";
                m_setField[i].Enabled = false;
            }

            // 기본정보 셋팅
            if (wi.bitLen == 0)  // Unused
            {
                cbbBitLen.SelectedIndex = 0;
                cbbCustomSize.Enabled = false;
                cbbCustomSize.SelectedIndex = 0;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);

            }
            else if (wi.bitLen == 0x81)  // 표준 26
            {
                cbbBitLen.SelectedIndex = 1;
                cbbCustomSize.SelectedIndex = 0;
                cbbCustomSize.Enabled = false;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    if (i == 0) // EVEN Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[i].Text = TITLE_EVEN;
                        //m_setField[i].BackColor = btnFieldOddParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else if (i == 25) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[i].Text = TITLE_ODD;
                        //m_setField[i].BackColor = btnFieldEventParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                        //m_setField[i].Text = TITLE_NONE;
                        //m_setField[i].BackColor = clrUndefined;
                    }
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else if (wi.bitLen == 0x82)  // 표준 34
            {
                cbbBitLen.SelectedIndex = 2;
                cbbCustomSize.SelectedIndex = 0;
                cbbCustomSize.Enabled = false;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    if (i == 0) // EVEN Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[i].Text = TITLE_EVEN;
                        //m_setField[i].BackColor = btnFieldOddParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else if (i == 33) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[i].Text = TITLE_ODD;
                        //m_setField[i].BackColor = btnFieldEventParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                        //m_setField[i].Text = TITLE_NONE;
                        //m_setField[i].BackColor = clrUndefined;
                    }
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else // Customize
            {
                cbbBitLen.SelectedIndex = 3;
                cbbCustomSize.SelectedIndex = wi.bitLen;
                cbbCustomSize.Text = wi.bitLen.ToString();
                cbbCustomSize.Enabled = true;
                // 메뉴 아이템 Setting
                EnableItemMenu(true);

                // Card Data 1
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wi.ci[0].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData1;
                    }
                }
                // Card Data 2
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wi.ci[1].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData2;
                    }
                }
                // Card Data 3
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wi.ci[2].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData3;
                    }
                }
                // Card Data 4
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wi.ci[3].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData4;
                    }
                }
                // Card Data 5
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wi.ci[4].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData5;
                    }
                }
                // Parity
                for (i = 0; i < wi.parityBitCnt; i++)
                {
                    if (wi.pi[i].type == 1) // ODD Parity
                    {
                        m_setField[wi.pi[i].position].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[wo.pi[i].position].Text = TITLE_ODD;
                        //m_setField[wo.pi[i].position].BackColor = btnFieldOddParity.BackColor;
                        //memcpy(&m_setParity[wo.pi[i].position], &wo.pi[i], sizeof(stWiegandParity));
                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = wi.pi[i].bitMask;
                        wp.position = wi.pi[i].position;
                        wp.reserved = wi.pi[i].reserved;
                        wp.type = wi.pi[i].type;
                        parityData[wi.pi[i].position] = wp;
                    }
                    else if (wi.pi[i].type == 2) // EVEN Parity
                    {
                        m_setField[wi.pi[i].position].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[wo.pi[i].position].Text = TITLE_EVEN;
                        //m_setField[wo.pi[i].position].BackColor = btnFieldEventParity.BackColor;
                        //memcpy(&m_setParity[wo.pi[i].position], &wo.pi[i], sizeof(stWiegandParity));
                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = wi.pi[i].bitMask;
                        wp.position = wi.pi[i].position;
                        wp.reserved = wi.pi[i].reserved;
                        wp.type = wi.pi[i].type;
                        parityData[wi.pi[i].position] = wp;
                    }
                }

                // Field Item Enable
                for (i = 0; i < 128; i++)
                {
                    if (i < m_nCountItem)
                        m_setField[i].Enabled = true;
                    else
                        m_setField[i].Enabled = false;
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Disable
                EnableParityControl(false);
            }
            //UpdateData(false);

            OnSelchangeCbSendFail();
        }

        private void SetFieldItemFormat(int idxItem)
        {
            ucWgSetField.WgFieldType strItem = m_setField[idxItem].FieldType;

            if (strItem == ucWgSetField.WgFieldType.CardData1)
            {
                SetCardInfoData(m_wi.ci[0]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData2)
            {
                SetCardInfoData(m_wi.ci[1]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData3)
            {
                SetCardInfoData(m_wi.ci[2]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData4)
            {
                SetCardInfoData(m_wi.ci[3]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData5)
            {
                SetCardInfoData(m_wi.ci[4]);
            }
            else if (strItem == ucWgSetField.WgFieldType.OddParity)
            {
                parityData[idxItem].type = 0x01; // ODD Parity
                parityData[idxItem].position = (byte)idxItem;
                SetBitMask(parityData[idxItem].bitMask);

            }
            else if (strItem == ucWgSetField.WgFieldType.EventParity)
            {
                parityData[idxItem].type = 0x02; // EVEN Parity
                parityData[idxItem].position = (byte)idxItem;
                SetBitMask(parityData[idxItem].bitMask);
            }
            else // Unused
            {
            }

        }

        void GetBitMask(byte[] pBitMask)
        {
            for (int idx = 0; idx < m_nCountItem; idx++)
            {
                if (m_setParity[idx].IsChecked) // Checked
                {
                    SetBitMaskValue(pBitMask, idx, true);
                }
                else // UnChecked
                {
                    SetBitMaskValue(pBitMask, idx, false);
                }
            }
        }

        void SetBitMask(byte[] pBitMask)
        {
            for (int idx = 0; idx < m_nCountItem; idx++)
            {
                if (GetBitMaskValue(pBitMask, idx))
                {
                    m_setParity[idx].IsChecked = true;
                    //m_setParity[idx].Text = TITLE_CHECK;
                }
                else
                {
                    m_setParity[idx].IsChecked = false;
                    //m_setParity[idx].Text = TITLE_NONE;
                }
                m_setParity[idx].Refresh();
            }
        }

        private void EnableParityControl(bool bFlag)
        {
            for (int i = 0; i < 128; i++)
            {
                if (bFlag)
                {
                    if (i < m_nCountItem) // Enable까지만 Enable
                    {
                        if (m_setParity[i].Enabled == false)
                        {
                            m_setParity[i].Enabled = true;
                            //m_setParity[i]->Invalidate();
                        }
                    }
                    else
                    {
                        if (m_setParity[i].Enabled == true)
                        {
                            m_setParity[i].IsChecked = false;
                            m_setParity[i].Enabled = false;
                            m_setParity[i].Text = TITLE_NONE;
                            //m_setParity[i]->Invalidate();
                        }
                    }
                }
                else // 모두 Disable
                {
                    if (m_setParity[i].Enabled == true)
                    {
                        m_setParity[i].IsChecked = false;
                        m_setParity[i].Enabled = false;
                        m_setParity[i].Text = TITLE_NONE;
                        //m_setParity[i]->Invalidate();
                    }
                }
            }
        }

        void SetBitMaskValue(byte[] pBitMask, int idx, bool bValue)
        {
            if (bValue) pBitMask[idx / 8] |= (byte)(0x80 >> (idx % 8));
            else pBitMask[idx / 8] &= (byte)(~(0x80 >> (idx % 8)));
        }

        bool GetBitMaskValue(byte[] pBitMask, int idx)
        {
            if ((pBitMask[idx / 8] & (0x80 >> (idx % 8))) > 0) return true;
            else return false;
        }

        void OnSelchangeCbSendFail()
        {
            //UpdateData(TRUE);

            if (cbbSendFail.SelectedIndex == 1)
            {
                txtFailData.Enabled = true;
            }
            else
            {
                txtFailData.Enabled = false;
            }
            //UpdateData(FALSE);
        }

        private bool GetWiegandFormatData()
        {
            // 최종 작업 자료 얻기
            if (m_nSelectField != NONE_SELECT) GetFieldItemFormat(m_nSelectField);

            // 기본값 초기화
            m_wi.parityBitCnt = 0;

            // 각 Mask Clear
            //m_wi.maskSiteCode = new byte[16];
            //m_wi.maskUserID = new byte[16];
            //m_wi.maskValue0 = new byte[16];
            //m_wi.maskValue1 = new byte[16];

            // 전체 포멧 자료 얻기
            if (cbbBitLen.SelectedIndex == 0) m_wi.bitLen = 0; // Unused
            else if (cbbBitLen.SelectedIndex == 1) m_wi.bitLen = 0x81;  // 표준 26
            else if (cbbBitLen.SelectedIndex == 2) m_wi.bitLen = 0x82; // 표준 34
            else // Customize
            {
                m_wi.bitLen = Convert.ToByte(cbbCustomSize.Text);
            }
            m_wi.portState = (byte)cbbPortStat.SelectedIndex;
            //m_wi.siteCode = Convert.ToInt32(txtSiteCode.Text);
            //m_wi.sendFail = (byte)cbbSendFail.SelectedIndex;
            //m_wi.failID = Convert.ToInt32(txtFailData.Text);
            //m_wi.byPass = (byte)cbbOutType.SelectedIndex;
            m_wi.tpi = Convert.ToInt32(txtInterval.Text);
            m_wi.tpw = Convert.ToInt32(txtWidhTime.Text);

            int idx;
            // Card Data Mask Clear
            for (idx = 0; idx < 5; idx++)
            {
                if (m_wi.ci[idx].bitMask == null)
                    m_wi.ci[idx].bitMask = new byte[16];
                else
                    Array.Clear(m_wi.ci[idx].bitMask, 0x00, 16);
            }

            for (idx = 0; idx < m_nCountItem; idx++)
            {
                ucWgSetField.WgFieldType type = m_setField[idx].FieldType;

                if (type == ucWgSetField.WgFieldType.CardData1)
                {
                    SetBitMaskValue(m_wi.ci[0].bitMask, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.CardData2)
                {
                    SetBitMaskValue(m_wi.ci[1].bitMask, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.CardData3)
                {
                    SetBitMaskValue(m_wi.ci[2].bitMask, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.CardData4)
                {
                    SetBitMaskValue(m_wi.ci[3].bitMask, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.CardData5)
                {
                    SetBitMaskValue(m_wi.ci[4].bitMask, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.OddParity)
                {
                    if (m_wi.parityBitCnt > 9)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVERCOUNT_PARITY));
                        return false;
                    }
                    //memcpy(&m_wi.pi[m_wi.parityBitCnt], &parityData[idx], sizeof(stWiegandParity));
                    m_wi.pi[m_wi.parityBitCnt] = parityData[idx];

                    m_wi.parityBitCnt++;
                }
                else if (type == ucWgSetField.WgFieldType.EventParity)
                {
                    if (m_wi.parityBitCnt > 9)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVERCOUNT_PARITY));
                        return false;
                    }
                    //memcpy(&m_wi.pi[m_wi.parityBitCnt], &parityData[idx], sizeof(stWiegandParity));
                    m_wi.pi[m_wi.parityBitCnt] = parityData[idx];

                    m_wi.parityBitCnt++;
                }
                else
                {
                }
            }

            return true;
        }

        private void GetFieldItemFormat(int idxItem)
        {
            ucWgSetField.WgFieldType strItem = m_setField[idxItem].FieldType;
            if (strItem == ucWgSetField.WgFieldType.CardData1)
            {
                GetCardInfoData(m_wi.ci[0]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData2)
            {
                GetCardInfoData(m_wi.ci[1]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData3)
            {
                GetCardInfoData(m_wi.ci[2]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData4)
            {
                GetCardInfoData(m_wi.ci[3]);
            }
            else if (strItem == ucWgSetField.WgFieldType.CardData5)
            {
                GetCardInfoData(m_wi.ci[4]);
            }
            else if (strItem == ucWgSetField.WgFieldType.OddParity)
            {
                //memset(&parityData[idxItem], 0x00, sizeof(stWiegandParity));                
                parityData[idxItem] = new stWiegandParity();

                parityData[idxItem].type = 1; //Odd Parity
                parityData[idxItem].position = (byte)idxItem;
                if (parityData[idxItem].bitMask == null)
                    parityData[idxItem].bitMask = new byte[16];
                GetBitMask(parityData[idxItem].bitMask);
            }
            else if (strItem == ucWgSetField.WgFieldType.EventParity)
            {
                //memset(&parityData[idxItem], 0x00, sizeof(stWiegandParity));
                parityData[idxItem] = new stWiegandParity();

                parityData[idxItem].type = 2; //Even Parity
                parityData[idxItem].position = (byte)idxItem;
                if (parityData[idxItem].bitMask == null)
                    parityData[idxItem].bitMask = new byte[16];
                GetBitMask(parityData[idxItem].bitMask);
            }
            else // Unused
            {
            }

        }

        private void SetWiegandFormatData()
        {
            // Basic Info
            cbbPortStat.SelectedIndex = m_wi.portState;
            //txtSiteCode.Text = m_wi.siteCode.ToString();
            //cbbSendFail.SelectedIndex = m_wi.sendFail;
            //txtFailData.Text = m_wi.failID.ToString();
            //cbbOutType.SelectedIndex = m_wi.byPass;
            txtInterval.Text = m_wi.tpi.ToString();
            txtWidhTime.Text = m_wi.tpw.ToString();

            int i;
            // Select 모두 해제
            //if (m_nSelectMenu != NONE_SELECT)
            //{
            //    //pItemMenu[m_nSelectMenu]->fSelect = false;
            //    m_nSelectMenu = NONE_SELECT;
            //}

            if (m_nSelectField != NONE_SELECT)
            {
                m_setField[m_nSelectField].IsSelected = false;
                m_setField[m_nSelectField].Refresh();
                m_nSelectField = NONE_SELECT;
            }
            if (m_nSelectParity != NONE_SELECT)
            {
                //pItemParity[m_nSelectParity]->fSelect = false;
                m_nSelectParity = NONE_SELECT;
            }

            // 모든 필드 아이템 초기화
            for (i = 0; i < 128; i++)
            {
                m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                //m_setField[i].Text = TITLE_NONE;
                //m_setField[i].BackColor = clrUndefined;
            }

            // 기본정보 셋팅
            if (m_wi.bitLen == 0)  // Unused
            {
                cbbBitLen.SelectedIndex = 0;
                cbbCustomSize.Enabled = false;
                m_nCountItem = 0;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);
            }
            else if (m_wi.bitLen == 0x81)  // 표준 26
            {
                cbbBitLen.SelectedIndex = 1;
                m_nCountItem = 0;
                cbbCustomSize.Enabled = false;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    if (i == 0) // EVEN Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[i].Text = TITLE_EVEN;
                        //m_setField[i].BackColor = btnFieldOddParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else if (i == 25) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[i].Text = TITLE_ODD;
                        //m_setField[i].BackColor = btnFieldEventParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                        //m_setField[i].Text = TITLE_NONE;
                        //m_setField[i].BackColor = clrUndefined;
                    }
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else if (m_wi.bitLen == 0x82)  // 표준 34
            {
                cbbBitLen.SelectedIndex = 2;
                m_nCountItem = 0;
                cbbCustomSize.Enabled = false;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    if (i == 0) // EVEN Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[i].Text = TITLE_EVEN;
                        //m_setField[i].BackColor = btnFieldOddParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else if (i == 33) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[i].Text = TITLE_ODD;
                        //m_setField[i].BackColor = btnFieldEventParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                        //m_setField[i].Text = TITLE_NONE;
                        //m_setField[i].BackColor = clrUndefined;
                    }
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else // Customize
            {
                cbbBitLen.SelectedIndex = 3;
                m_nCountItem = m_wi.bitLen;
                cbbCustomSize.Text = m_wi.bitLen.ToString();
                cbbCustomSize.Enabled = true; ;
                // 메뉴 아이템 Setting
                EnableItemMenu(true);

                // Card Data 1
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wi.ci[0].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData1;
                    }
                }
                // Card Data 2
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wi.ci[1].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData2;
                    }
                }
                // Card Data 3
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wi.ci[2].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData3;
                    }
                }
                // Card Data 4
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wi.ci[3].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData4;
                    }
                }
                // Card Data 5
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wi.ci[4].bitMask, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.CardData5;
                    }
                }
                // Parity
                for (i = 0; i < m_wi.parityBitCnt; i++)
                {
                    if (m_wi.pi[i].type == 1) // ODD Parity
                    {
                        m_setField[m_wi.pi[i].position].FieldType = ucWgSetField.WgFieldType.OddParity;

                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = m_wi.pi[i].bitMask;
                        wp.position = m_wi.pi[i].position;
                        wp.reserved = m_wi.pi[i].reserved;
                        wp.type = m_wi.pi[i].type;
                        parityData[m_wi.pi[i].position] = wp;

                    }
                    else if (m_wi.pi[i].type == 2) // EVEN Parity
                    {
                        m_setField[m_wi.pi[i].position].FieldType = ucWgSetField.WgFieldType.EventParity;

                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = m_wi.pi[i].bitMask;
                        wp.position = m_wi.pi[i].position;
                        wp.reserved = m_wi.pi[i].reserved;
                        wp.type = m_wi.pi[i].type;
                        parityData[m_wi.pi[i].position] = wp;
                    }
                }

                // Field Item Enable
                for (i = 0; i < 128; i++)
                {
                    if (i < m_nCountItem)
                        m_setField[i].Enabled = true;
                    else
                        m_setField[i].Enabled = false;

                }
                // Parity Item Disable
                EnableParityControl(false);
            }

            OnSelchangeCbSendFail();
        }

        /// <summary>
        /// 메뉴 아이템 활성화 여부
        /// </summary>
        /// <param name="bFlag"></param>
        /// <returns></returns>
        private void EnableItemMenu(bool bFlag)
        {
            for (int i = 0; i < 9; i++)
            {
                pItemMenu[i].Enabled = bFlag;
                //pItemMenu[i]->Invalidate();
            }
        }

        private void cbbBitLen_SelectedIndexChanged(object sender, EventArgs e)
        {
            OnSelchangeCbBitLength();
        }

        void OnSelchangeCbBitLength()
        {

            int i;
            // Select 모두 해제
            //if (m_nSelectMenu != NONE_SELECT)
            //{
            //    //pItemMenu[m_nSelectMenu]->fSelect = false;
            //    m_nSelectMenu = NONE_SELECT;
            //}

            if (m_nSelectField != NONE_SELECT)
            {
                m_setField[m_nSelectField].IsSelected = false;
                m_setField[m_nSelectField].Refresh();
                m_nSelectField = NONE_SELECT;
            }
            if (m_nSelectParity != NONE_SELECT)
            {
                //pItemParity[m_nSelectParity]->fSelect = false;
                m_nSelectParity = NONE_SELECT;
            }

            if (cbbBitLen.SelectedIndex == 1) // 표준 26
            {
                cbbCustomSize.Enabled = false;
                m_nCountItem = 0;

                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    if (i == 0) // EVEN Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[i].Text = TITLE_EVEN;
                        //m_setField[i].BackColor = btnFieldOddParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else if (i == 25) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[i].Text = TITLE_ODD;
                        //m_setField[i].BackColor = btnFieldEventParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                        //m_setField[i].Text = TITLE_NONE;
                        //m_setField[i].BackColor = clrUndefined;
                    }
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else if (cbbBitLen.SelectedIndex == 2)// 표준 34
            {
                cbbCustomSize.Enabled = false;
                m_nCountItem = 0;

                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    if (i == 0) // EVEN Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.EventParity;
                        //m_setField[i].Text = TITLE_EVEN;
                        //m_setField[i].BackColor = btnFieldOddParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else if (i == 33) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        //m_setField[i].Text = TITLE_ODD;
                        //m_setField[i].BackColor = btnFieldEventParity.BackColor;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                        //m_setField[i].Text = TITLE_NONE;
                        //m_setField[i].BackColor = clrUndefined;
                    }
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else if (cbbBitLen.SelectedIndex == 3)
            {
                cbbCustomSize.Enabled = true;
                // 메뉴 아이템 Setting
                EnableItemMenu(true);

                OnSelchangeCbCustom();
            }
            else // No Use
            {
                cbbCustomSize.Enabled = false;
                m_nCountItem = 0;

                // 메뉴 아이템 Setting
                EnableItemMenu(false);

                // 필드 아이템 Setting
                for (i = 0; i < 128; i++)
                {
                    m_setField[i].Enabled = false;
                    m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    //m_setField[i].Text = TITLE_NONE;
                    //m_setField[i].BackColor = clrUndefined;
                    //m_setField[i]->Invalidate();
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
        }

        private void cbbCustomSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            OnSelchangeCbCustom();
        }

        private void OnSelchangeCbCustom()
        {
            m_nCountItem = cbbCustomSize.SelectedIndex + 1;

            int i;
            // Select 모두 해제
            //if (m_nSelectMenu != NONE_SELECT)
            //{
            //    //pItemMenu[m_nSelectMenu]->fSelect = false;
            //    m_nSelectMenu = NONE_SELECT;
            //}

            if (m_nSelectField != NONE_SELECT)
            {
                m_setField[m_nSelectField].IsSelected = false;
                m_setField[m_nSelectField].Refresh();
                m_nSelectField = NONE_SELECT;
            }
            if (m_nSelectParity != NONE_SELECT)
            {
                //pItemParity[m_nSelectParity]->fSelect = false;
                m_nSelectParity = NONE_SELECT;
            }

            for (i = 0; i < 128; i++)
            {
                if (i < m_nCountItem) // Enable
                {
                    m_setField[i].Enabled = true;
                    m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    //m_setField[i].Text = TITLE_NONE;
                    //m_setField[i].BackColor = clrUndefined;
                }
                else // Disable
                {
                    m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    //m_setField[i].Text = TITLE_NONE;
                    //m_setField[i].BackColor = clrUndefined;
                    m_setField[i].Enabled = false;
                }
                //m_setField[i]->Invalidate();
            }
            // Parity Item Setting
            EnableParityControl(false);

        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();
            string strMsg = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), "1010"); // 작업중 타임아웃(Code:1010)
            //MessageBoxEx.Show(strMsg);
            lblStauts.Text = strMsg;

            bWaitResponse = false;
            btnReadFromTerminal.Enabled = true;
            btnWriteToTerminal.Enabled = true;
        }

        void setField_onClick(ucWgSetField.WgFieldType type, int idx)
        {
            //m_selectedSetField = idx;

            for (int i = 0; i < 128; i++)
            {
                if (i < cbbCustomSize.SelectedIndex + 1) // Enable까지만 Enable
                {
                    if (m_setField[i].IsSelected == true && i != idx)
                    {
                        m_setField[i].IsSelected = false;
                        m_setField[i].Refresh();
                        GetFieldItemFormat(i);
                    }
                }
            }

            if (m_selectedType == ucWgSetField.WgFieldType.None)
            {
                if (type == ucWgSetField.WgFieldType.CardData1 || type == ucWgSetField.WgFieldType.CardData2 || type == ucWgSetField.WgFieldType.CardData3 || type == ucWgSetField.WgFieldType.CardData4 || type == ucWgSetField.WgFieldType.CardData5)
                {
                    m_nSelectField = idx;

                    //EnableCardDataControl(true);
                    EnableParityControl(false);
                    SetCardData(((byte)type) - ((byte)ucWgSetField.WgFieldType.CardData1));
                }
                else if (type == ucWgSetField.WgFieldType.OddParity || type == ucWgSetField.WgFieldType.EventParity)
                {
                    m_nSelectField = idx;

                    //EnableCardDataControl(false);
                    EnableParityControl(true);
                    SetCardData(-1);

                    for (int i = 0; i < 128; i++)
                    {
                        if (i < cbbCustomSize.SelectedIndex + 1) // Enable까지만 Enable
                        {
                            m_setParity[i].Enabled = true;
                            if (m_setField[idx].ParityBuff != null && m_setField[idx].ParityBuff.Length > i && m_setField[idx].ParityBuff[i] > 0)
                            {
                                m_setParity[i].IsChecked = true;
                                m_setParity[i].Refresh();
                            }
                        }
                        else
                            m_setParity[i].Enabled = false;
                    }

                    SetFieldItemFormat(idx);
                }
                else
                {
                    //EnableCardDataControl(false);
                    EnableParityControl(true);

                    m_nSelectField = NONE_SELECT;
                    for (int i = 0; i < 128; i++)
                    {
                        if (m_setParity[i].Enabled)
                        {
                            m_setParity[i].IsChecked = false;
                            m_setParity[i].Enabled = false;
                            m_setParity[i].Refresh();
                        }
                    }
                }

            }
            else
            {
                m_setField[idx].FieldType = m_selectedType;
                SetFieldItemFormat(idx);
            }

        }

        void setParity_onClick(ucWgSetField.WgFieldType type, int idx)
        {
            for (int i = 0; i < 128; i++)
            {
                if (m_setParity[i].IsSelected == true && i != idx)
                {
                    m_setParity[i].IsSelected = false;
                    m_setParity[i].Refresh();
                }
            }

            m_setParity[idx].IsChecked = !m_setParity[idx].IsChecked;
            m_setParity[idx].Refresh();
        }

        private void btnFieldItemMenu_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 9; i++)
            {
                if (pItemMenu[i].IsSelected)
                {
                    pItemMenu[i].IsSelected = false;
                    pItemMenu[i].Refresh();
                }
            }

            switch (((ucWgSetField)sender).FieldType)
            {
                case ucWgSetField.WgFieldType.Unused:
                    m_selectedType = ucWgSetField.WgFieldType.Unused;
                    pItemMenu[0].IsSelected = true;
                    pItemMenu[0].Refresh();
                    EnableCardDataControl(false);
                    SetCardData(-1);
                    break;
                case ucWgSetField.WgFieldType.CardData1:
                    m_selectedType = ucWgSetField.WgFieldType.CardData1;
                    pItemMenu[1].IsSelected = true;
                    pItemMenu[1].Refresh();
                    EnableCardDataControl(true);
                    SetCardData(0);
                    break;
                case ucWgSetField.WgFieldType.CardData2:
                    m_selectedType = ucWgSetField.WgFieldType.CardData2;
                    pItemMenu[2].IsSelected = true;
                    pItemMenu[2].Refresh();
                    EnableCardDataControl(true);
                    SetCardData(1);
                    break;
                case ucWgSetField.WgFieldType.CardData3:
                    m_selectedType = ucWgSetField.WgFieldType.CardData3;
                    pItemMenu[3].IsSelected = true;
                    pItemMenu[3].Refresh();
                    EnableCardDataControl(true);
                    SetCardData(2);
                    break;
                case ucWgSetField.WgFieldType.CardData4:
                    m_selectedType = ucWgSetField.WgFieldType.CardData4;
                    pItemMenu[4].IsSelected = true;
                    pItemMenu[4].Refresh();
                    EnableCardDataControl(true);
                    SetCardData(3);
                    break;
                case ucWgSetField.WgFieldType.CardData5:
                    m_selectedType = ucWgSetField.WgFieldType.CardData5;
                    pItemMenu[5].IsSelected = true;
                    pItemMenu[5].Refresh();
                    EnableCardDataControl(true);
                    SetCardData(4);
                    break;
                case ucWgSetField.WgFieldType.OddParity:
                    m_selectedType = ucWgSetField.WgFieldType.OddParity;
                    pItemMenu[6].IsSelected = true;
                    pItemMenu[6].Refresh();
                    EnableCardDataControl(false);
                    SetCardData(-1);
                    break;
                case ucWgSetField.WgFieldType.EventParity:
                    m_selectedType = ucWgSetField.WgFieldType.EventParity;
                    pItemMenu[7].IsSelected = true;
                    pItemMenu[7].Refresh();
                    EnableCardDataControl(false);
                    SetCardData(-1);
                    break;
                default:
                    m_selectedType = ucWgSetField.WgFieldType.None;
                    pItemMenu[8].IsSelected = true;
                    pItemMenu[8].Refresh();
                    EnableCardDataControl(false);
                    SetCardData(-1);
                    break;
            }
        }

        void GetCardInfoData(stWiegandCardInfo pCI)
        {
            pCI.type = (byte)cbbCardType.SelectedIndex;
            pCI.digit = Convert.ToByte(txtDigitSize.Text);
            pCI.endian = (byte)cbbBitOrder.SelectedIndex;
        }

        void SetCardInfoData(stWiegandCardInfo pCI)
        {
            cbbCardType.SelectedIndex = pCI.type;
            txtDigitSize.Text = pCI.digit.ToString();
            cbbBitOrder.SelectedIndex = pCI.endian;
        }

        void EnableCardDataControl(bool bFlag)
        {
            cbbCardType.Enabled = bFlag;
            if (!bFlag) cbbCardType.SelectedIndex = 0;

            txtDigitSize.Enabled = bFlag;
            if (!bFlag) txtDigitSize.Text = "0";

            cbbBitOrder.Enabled = bFlag;
            if (!bFlag) cbbBitOrder.SelectedIndex = 0;
        }

        private void cbbCardType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (m_selectedType)
            {
                case ucWgSetField.WgFieldType.CardData1:
                    m_wi.ci[0].type = (byte)cbbCardType.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData2:
                    m_wi.ci[1].type = (byte)cbbCardType.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData3:
                    m_wi.ci[2].type = (byte)cbbCardType.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData4:
                    m_wi.ci[3].type = (byte)cbbCardType.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData5:
                    m_wi.ci[4].type = (byte)cbbCardType.SelectedIndex;
                    break;
                default:
                    break;
            }
            
        }

        private void txtDigitSize_TextChanged(object sender, EventArgs e)
        {            
            byte nSize = 0;
            if (!string.IsNullOrEmpty(txtDigitSize.Text))
                nSize = Convert.ToByte(txtDigitSize.Text);

            switch (m_selectedType)
            {
                case ucWgSetField.WgFieldType.CardData1:
                    m_wi.ci[0].digit = nSize;
                    break;
                case ucWgSetField.WgFieldType.CardData2:
                    m_wi.ci[1].digit = nSize;
                    break;
                case ucWgSetField.WgFieldType.CardData3:
                    m_wi.ci[2].digit = nSize;
                    break;
                case ucWgSetField.WgFieldType.CardData4:
                    m_wi.ci[3].digit = nSize;
                    break;
                case ucWgSetField.WgFieldType.CardData5:
                    m_wi.ci[4].digit = nSize;
                    break;
                default:
                    break;
            }
        }

        private void cbbBitOrder_SelectedIndexChanged(object sender, EventArgs e)
        {            
            switch (m_selectedType)
            {
                case ucWgSetField.WgFieldType.CardData1:
                    m_wi.ci[0].endian = (byte)cbbBitOrder.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData2:
                    m_wi.ci[1].endian = (byte)cbbBitOrder.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData3:
                    m_wi.ci[2].endian = (byte)cbbBitOrder.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData4:
                    m_wi.ci[3].endian = (byte)cbbBitOrder.SelectedIndex;
                    break;
                case ucWgSetField.WgFieldType.CardData5:
                    m_wi.ci[4].endian = (byte)cbbBitOrder.SelectedIndex;
                    break;
                default:
                    break;
            }
            
        }

        private void SetCardData(int idx)
        {
            if (idx >= 0 && idx < 5)
            {
                cbbCardType.SelectedIndex = m_wi.ci[idx].type;
                txtDigitSize.Text = m_wi.ci[idx].digit.ToString();
                cbbBitOrder.SelectedIndex = m_wi.ci[idx].endian;
            }
            else
            {
                cbbCardType.SelectedIndex = 0;
                txtDigitSize.Text = "0";
                cbbBitOrder.SelectedIndex = 0;
            }
        }

    }
}
