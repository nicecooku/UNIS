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
using unis.socket.client;
using System.Runtime.InteropServices;
using unis.common.converter;

namespace unis.presentation.view.menu.wiegand
{
    public partial class ucWiegandOut : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        const int NONE_SELECT = -1;
        const string TITLE_NONE = "";
        const string TITLE_CHECK = "V";

        int m_nCountItem;
        int m_nSelectField;
        int m_nSelectParity;

        ucWgSetField[] m_setField = new ucWgSetField[128];
        ucWgSetField[] m_setParity = new ucWgSetField[128];
        ucWgSetField[] pItemMenu = new ucWgSetField[7];

        stWiegandParity[] parityData = new stWiegandParity[128];

        ucWgSetField.WgFieldType m_selectedType;

        stWiegandOut m_wo;

        bool bWaitResponse = false;

        public ucWiegandOut()
        {
            InitializeComponent();

            m_wo = new stWiegandOut();
            m_selectedType = ucWgSetField.WgFieldType.None;

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;


        }

        private void ucWiegandOut_Load(object sender, EventArgs e)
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

            pItemMenu[0] = btnFieldSiteCode;
            pItemMenu[1] = btnFieldData;
            pItemMenu[2] = btnFieldFixed0;
            pItemMenu[3] = btnFieldFixed1;
            pItemMenu[4] = btnFieldOddParity;
            pItemMenu[5] = btnFieldEventParity;
            pItemMenu[6] = btnFieldNone;

            cbbBitLen.SelectedIndex = 0;
            cbbPortStat.SelectedIndex = 0;
            cbbSendFail.SelectedIndex = 0;
            cbbOutType.SelectedIndex = 0;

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
            byte[] woBuff = new byte[Marshal.SizeOf(new stWiegandOut())];
            byte[] woLen = new byte[4];

            byte retVal = SocketManager.UDBClient.dbFetchRead("tWiegand", 3, "where L_Type = 1 order by C_Code",
                "c_code", UDBClient.DefColType.COL_VCHAR, code, code.Length, codeLen,
                "c_name", UDBClient.DefColType.COL_VCHAR, name, name.Length, nameLen,
                "B_FormatData", UDBClient.DefColType.COL_VBINARY, woBuff, woBuff.Length, woLen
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
                    //stWiegandOut wo = new stWiegandOut();
                    //DataManager.ByteToStruct(woBuff, wo);
                    lvi.Tag = (byte[])woBuff.Clone();
                    lvi.SubItems.Add(strName);
                    lsvData.Items.Add(lvi);
                }
            }
            SocketManager.UDBClient.dbFetchEnd();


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
            int d_type = 1; // 1:Out, 2: In
            int l_type = 4;
            byte[] woBuff = DataManager.StructToByte(m_wo);
            int l_wo = Marshal.SizeOf(new stWiegandOut());
            retVal = SocketManager.UDBClient.dbRecordWrite("tWiegand", 4,
                    "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                    "L_Type", UDBClient.DefColType.COL_LONG, d_type, l_type,
                    "B_FormatData", UDBClient.DefColType.COL_LVBINARY, woBuff, l_wo);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.Name = txtCode.Text;
                lvi.Tag = woBuff;
                lvi.SubItems.Add(txtName.Text);
                lsvData.Items.Add(lvi);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_INSERT, txtCode.Text, "Out");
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

            string strQ = string.Format("where C_Code = '{0}' and L_Type = 1", txtCode.Text);

            int l_name = Common.GetLength(txtName.Text);
            byte[] woBuff = DataManager.StructToByte(m_wo);
            int l_wo = Marshal.SizeOf(new stWiegandOut());

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tWiegand", 2, strQ,
                            "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, l_name,
                            "B_FormatData", UDBClient.DefColType.COL_LVBINARY, woBuff, l_wo);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items[idx].Tag = woBuff;
                lsvData.Items[idx].SubItems[1].Text = txtName.Text;

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_MODIFY, txtCode.Text, "Out");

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

            string strQ = string.Format("where C_Code = '{0}' and L_Type = 1", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("tWiegand", strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.RemoveAt(nIdx);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_DELETE, txtCode.Text, "Out");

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
            bh.Param3[1] = 0x01; // Wiegand OUT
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
            bh.Param3[1] = 0x01; // Wiegand OUT
            bh.ExtraDataLen = (ushort)Marshal.SizeOf(new stWiegandOut());
            bh.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(m_wo), bh.ExtraDataLen);
            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WIEGAND_OUT);
            dlg.m_pHeader = bh;
            dlg.m_pExtraData = DataManager.StructToByte(m_wo);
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
                    if (bh.Param3[0] == 0x00 && bh.Param3[1] == 0x01)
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
                                DataManager.ByteToStruct(e.ExtraData, m_wo);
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

            stWiegandOut wo = null;
            if (lsvData.SelectedItems[0].Tag != null)
            {
                byte[] woBuff = (byte[])lsvData.SelectedItems[0].Tag;
                wo = new stWiegandOut();
                DataManager.ByteToStruct(woBuff, wo);
                m_wo = wo;
            }
            SetWiegandFormatData(strCode, strName, wo);

        }

        private void SetWiegandFormatData(string code, string name, stWiegandOut wo)
        {

            txtCode.Text = code;
            txtName.Text = name;

            // Basic Info 
            cbbPortStat.SelectedIndex = wo.portState;
            txtSiteCode.Text = wo.siteCode.ToString();
            cbbSendFail.SelectedIndex = wo.sendFail;
            txtFailData.Text = wo.failID.ToString();
            cbbOutType.SelectedIndex = wo.byPass;
            txtInterval.Text = wo.tpi.ToString();
            txtWidhTime.Text = wo.tpw.ToString();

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
                m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                m_setField[i].Enabled = false;
            }

            // 기본정보 셋팅
            if (wo.bitLen == 0)  // Unused
            {
                cbbBitLen.SelectedIndex = 0;
                cbbCustomSize.Enabled = false;
                cbbCustomSize.SelectedIndex = 0;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);

            }
            else if (wo.bitLen == 0x81)  // 표준 26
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
                        SetFieldItemFormat(i);
                    }
                    else if (i == 25) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    }
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else if (wo.bitLen == 0x82)  // 표준 34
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
                        SetFieldItemFormat(i);
                    }
                    else if (i == 33) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    }
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else // Customize
            {
                cbbBitLen.SelectedIndex = 3;
                cbbCustomSize.SelectedIndex = wo.bitLen;
                cbbCustomSize.Text = wo.bitLen.ToString();
                cbbCustomSize.Enabled = true;
                // 메뉴 아이템 Setting
                EnableItemMenu(true);

                // Site
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wo.maskSiteCode, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.SiteCode;
                    }
                }
                // Data
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wo.maskUserID, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.Data;
                    }
                }
                // FIX 0
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wo.maskValue0, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.Fixed0;
                    }
                }
                // FIX 1
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(wo.maskValue1, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.Fixed1;
                    }
                }
                // Parity
                for (i = 0; i < wo.parityBitCnt; i++)
                {
                    if (wo.pi[i].type == 1) // ODD Parity
                    {
                        m_setField[wo.pi[i].position].FieldType = ucWgSetField.WgFieldType.OddParity;
                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = wo.pi[i].bitMask;
                        wp.position = wo.pi[i].position;
                        wp.reserved = wo.pi[i].reserved;
                        wp.type = wo.pi[i].type;
                        parityData[wo.pi[i].position] = wp;
                    }
                    else if (wo.pi[i].type == 2) // EVEN Parity
                    {
                        m_setField[wo.pi[i].position].FieldType = ucWgSetField.WgFieldType.EventParity;
                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = wo.pi[i].bitMask;
                        wp.position = wo.pi[i].position;
                        wp.reserved = wo.pi[i].reserved;
                        wp.type = wo.pi[i].type;
                        parityData[wo.pi[i].position] = wp;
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

        private void SetFieldItemFormat(int idxItem)
        {
            ucWgSetField.WgFieldType strItem = m_setField[idxItem].FieldType;

            if (strItem == ucWgSetField.WgFieldType.SiteCode)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.Data)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.Fixed0)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.Fixed1)
            {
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
            string strTitle;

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
                }
                else
                {
                    m_setParity[idx].IsChecked = false;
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
                        }
                    }
                    else
                    {
                        if (m_setParity[i].Enabled == true)
                        {
                            m_setParity[i].IsChecked = false;
                            m_setParity[i].Enabled = false;
                            m_setParity[i].Text = TITLE_NONE;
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
            if (cbbSendFail.SelectedIndex == 1)
            {
                txtFailData.Enabled = true;
            }
            else
            {
                txtFailData.Enabled = false;
            }
        }

        private bool GetWiegandFormatData()
        {
            // 최종 작업 자료 얻기
            if (m_nSelectField != NONE_SELECT) GetFieldItemFormat(m_nSelectField);

            // 기본값 초기화
            m_wo.parityBitCnt = 0;

            // 각 Mask Clear
            m_wo.maskSiteCode = new byte[16];
            m_wo.maskUserID = new byte[16];
            m_wo.maskValue0 = new byte[16];
            m_wo.maskValue1 = new byte[16];

            // 전체 포멧 자료 얻기
            if (cbbBitLen.SelectedIndex == 0) m_wo.bitLen = 0; // Unused
            else if (cbbBitLen.SelectedIndex == 1) m_wo.bitLen = 0x81;  // 표준 26
            else if (cbbBitLen.SelectedIndex == 2) m_wo.bitLen = 0x82; // 표준 34
            else // Customize
            {
                m_wo.bitLen = Convert.ToByte(cbbCustomSize.Text);
            }
            m_wo.portState = (byte)cbbPortStat.SelectedIndex;
            m_wo.siteCode = Convert.ToInt32(txtSiteCode.Text);
            m_wo.sendFail = (byte)cbbSendFail.SelectedIndex;
            m_wo.failID = Convert.ToInt32(txtFailData.Text);
            m_wo.byPass = (byte)cbbOutType.SelectedIndex;
            m_wo.tpi = Convert.ToInt32(txtInterval.Text);
            m_wo.tpw = Convert.ToInt32(txtWidhTime.Text);

            int idx;
            for (idx = 0; idx < m_nCountItem; idx++)
            {
                unis.presentation.view.menu.wiegand.ucWgSetField.WgFieldType type = m_setField[idx].FieldType;
                if (type == ucWgSetField.WgFieldType.None)
                {
                    string strTemp;
                    strTemp = string.Format("[{0}] Field is not defined.!!!", idx + 1);
                    MessageBoxEx.Show(strTemp);
                    return false;
                }
                else if (type == ucWgSetField.WgFieldType.SiteCode)
                {
                    SetBitMaskValue(m_wo.maskSiteCode, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.Data)
                {
                    SetBitMaskValue(m_wo.maskUserID, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.Fixed0)
                {
                    SetBitMaskValue(m_wo.maskValue0, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.Fixed1)
                {
                    SetBitMaskValue(m_wo.maskValue1, idx, true);
                }
                else if (type == ucWgSetField.WgFieldType.OddParity)
                {
                    if (m_wo.parityBitCnt > 9)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVERCOUNT_PARITY));
                        return false;
                    }
                    stWiegandParity wp = new stWiegandParity();
                    wp.bitMask = parityData[idx].bitMask;
                    wp.position = parityData[idx].position;
                    wp.reserved = parityData[idx].reserved;
                    wp.type = parityData[idx].type;
                    m_wo.pi[m_wo.parityBitCnt] = wp;

                    m_wo.parityBitCnt++;
                }
                else if (type == ucWgSetField.WgFieldType.EventParity)
                {
                    if (m_wo.parityBitCnt > 9)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_OVERCOUNT_PARITY));
                        return false;
                    }
                    stWiegandParity wp = new stWiegandParity();
                    wp.bitMask = parityData[idx].bitMask;
                    wp.position = parityData[idx].position;
                    wp.reserved = parityData[idx].reserved;
                    wp.type = parityData[idx].type;
                    m_wo.pi[m_wo.parityBitCnt] = wp;

                    m_wo.parityBitCnt++;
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
            if (strItem == ucWgSetField.WgFieldType.SiteCode)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.Data)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.Fixed0)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.Fixed1)
            {
            }
            else if (strItem == ucWgSetField.WgFieldType.OddParity)
            {
                parityData[idxItem] = new stWiegandParity();

                parityData[idxItem].type = 1; //Odd Parity
                parityData[idxItem].position = (byte)idxItem;
                if (parityData[idxItem].bitMask == null)
                    parityData[idxItem].bitMask = new byte[16];
                GetBitMask(parityData[idxItem].bitMask);
            }
            else if (strItem == ucWgSetField.WgFieldType.EventParity)
            {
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
            cbbPortStat.SelectedIndex = m_wo.portState;
            txtSiteCode.Text = m_wo.siteCode.ToString();
            cbbSendFail.SelectedIndex = m_wo.sendFail;
            txtFailData.Text = m_wo.failID.ToString();
            cbbOutType.SelectedIndex = m_wo.byPass;
            txtInterval.Text = m_wo.tpi.ToString();
            txtWidhTime.Text = m_wo.tpw.ToString();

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
            if (m_wo.bitLen == 0)  // Unused
            {
                cbbBitLen.SelectedIndex = 0;
                cbbCustomSize.Enabled = false;
                m_nCountItem = 0;
                // 메뉴 아이템 Setting
                EnableItemMenu(false);
            }
            else if (m_wo.bitLen == 0x81)  // 표준 26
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
                        SetFieldItemFormat(i);
                    }
                    else if (i == 25) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    }
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else if (m_wo.bitLen == 0x82)  // 표준 34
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
                        SetFieldItemFormat(i);
                    }
                    else if (i == 33) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    }
                }
                // Parity Item Setting
                EnableParityControl(false);
            }
            else // Customize
            {
                cbbBitLen.SelectedIndex = 3;
                m_nCountItem = m_wo.bitLen;
                cbbCustomSize.Text = m_wo.bitLen.ToString();
                cbbCustomSize.Enabled = true; ;
                // 메뉴 아이템 Setting
                EnableItemMenu(true);

                // Site
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wo.maskSiteCode, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.SiteCode;
                    }
                }
                // Data
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wo.maskUserID, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.Data;
                    }
                }
                // FIX 0
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wo.maskValue0, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.Fixed0;
                    }
                }
                // FIX 1
                for (i = 0; i < 128; i++)
                {
                    if (GetBitMaskValue(m_wo.maskValue1, i))
                    {
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.Fixed1;
                    }
                }
                // Parity
                for (i = 0; i < m_wo.parityBitCnt; i++)
                {
                    if (m_wo.pi[i].type == 1) // ODD Parity
                    {
                        m_setField[m_wo.pi[i].position].FieldType = ucWgSetField.WgFieldType.OddParity;

                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = m_wo.pi[i].bitMask;
                        wp.position = m_wo.pi[i].position;
                        wp.reserved = m_wo.pi[i].reserved;
                        wp.type = m_wo.pi[i].type;
                        parityData[m_wo.pi[i].position] = wp;

                    }
                    else if (m_wo.pi[i].type == 2) // EVEN Parity
                    {
                        m_setField[m_wo.pi[i].position].FieldType = ucWgSetField.WgFieldType.EventParity;

                        stWiegandParity wp = new stWiegandParity();
                        wp.bitMask = m_wo.pi[i].bitMask;
                        wp.position = m_wo.pi[i].position;
                        wp.reserved = m_wo.pi[i].reserved;
                        wp.type = m_wo.pi[i].type;
                        parityData[m_wo.pi[i].position] = wp;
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
            for (int i = 0; i < 7; i++)
            {
                pItemMenu[i].Enabled = bFlag;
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
                        SetFieldItemFormat(i);
                    }
                    else if (i == 25) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    }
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
                        SetFieldItemFormat(i);
                    }
                    else if (i == 33) // ODD Parity
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.OddParity;
                        SetFieldItemFormat(i);
                    }
                    else // Disable
                    {
                        m_setField[i].Enabled = false;
                        m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    }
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
                }
                else // Disable
                {
                    m_setField[i].FieldType = ucWgSetField.WgFieldType.None;
                    m_setField[i].Enabled = false;
                }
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
                if (type == ucWgSetField.WgFieldType.OddParity || type == ucWgSetField.WgFieldType.EventParity)
                {
                    m_nSelectField = idx;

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
            for (int i = 0; i < 7; i++)
            {
                if (pItemMenu[i].IsSelected)
                {
                    pItemMenu[i].IsSelected = false;
                    pItemMenu[i].Refresh();
                }
            }

            switch (((ucWgSetField)sender).Text)
            {
                case "S":
                    m_selectedType = ucWgSetField.WgFieldType.SiteCode;
                    pItemMenu[0].IsSelected = true;
                    pItemMenu[0].Refresh();
                    break;
                case "D":
                    m_selectedType = ucWgSetField.WgFieldType.Data;
                    pItemMenu[1].IsSelected = true;
                    pItemMenu[1].Refresh();
                    break;
                case "0":
                    m_selectedType = ucWgSetField.WgFieldType.Fixed0;
                    pItemMenu[2].IsSelected = true;
                    pItemMenu[2].Refresh();
                    break;
                case "1":
                    m_selectedType = ucWgSetField.WgFieldType.Fixed1;
                    pItemMenu[3].IsSelected = true;
                    pItemMenu[3].Refresh();
                    break;
                case "O":
                    m_selectedType = ucWgSetField.WgFieldType.OddParity;
                    pItemMenu[4].IsSelected = true;
                    pItemMenu[4].Refresh();
                    break;
                case "E":
                    m_selectedType = ucWgSetField.WgFieldType.EventParity;
                    pItemMenu[5].IsSelected = true;
                    pItemMenu[5].Refresh();
                    break;
                default:
                    m_selectedType = ucWgSetField.WgFieldType.None;
                    pItemMenu[6].IsSelected = true;
                    pItemMenu[6].Refresh();
                    break;
            }


        }











    }
}
