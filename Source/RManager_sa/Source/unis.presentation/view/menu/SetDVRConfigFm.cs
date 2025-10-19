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

namespace unis.presentation.view.menu
{
    public partial class SetDVRConfigFm : BasicStyleFm
    {
        public SetDVRConfigFm()
        {
            InitializeComponent();

            for (int i = 1; i <= SystemConfig.UnisMaxDVR; i++)
            {
                cbbDvrID.Items.Add(string.Format("{0}", i));
            }
            cbbDvrID.SelectedIndex = 0;

            ReadData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_DVR);
            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_ID);
            lblIP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_IP);
            lblPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_PORT);
            lblLoginID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_LOGINID);
            lblPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_LOGINPW);
            lblPreTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_PREV_PLAYTIME);

            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_No.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_ID);
            col_IpAddress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_IP);
            col_PortNo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_PORT);
            col_LogID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_LOGINID);
            col_LogPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_LOGINPW);
            col_PlayTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DVR_PREV_PLAYTIME);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int nDvrID = cbbDvrID.SelectedIndex + 1;

            if (!CheckListExist(nDvrID))
            {
                return;
            }

            if (!CheckValidate())
            {
                return;
            }

            byte retVal = SocketManager.UDBClient.dbRecordWrite("iDVRInfo", 6,
                "L_DVRID", UDBClient.DefColType.COL_LONG, nDvrID, 4,
                "C_DVRIP", UDBClient.DefColType.COL_VCHAR, txtDvrIP.Text, Common.GetLength(txtDvrIP.Text),
                "L_DVRPort", UDBClient.DefColType.COL_LONG, Convert.ToInt32(txtDvrPort.Text), 4,
                "C_DVRLoginID", UDBClient.DefColType.COL_VCHAR, txtDvrLogID.Text, Common.GetLength(txtDvrLogID.Text),
                "C_DVRLoginPW", UDBClient.DefColType.COL_VCHAR, txtDvrPwd.Text, Common.GetLength(txtDvrPwd.Text),
                "L_PrevTime", UDBClient.DefColType.COL_LONG, txtPrevTime.Value, 4);

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("iDVRInfo Write Fail");
            }
            else
            {

                ListViewItem lvi = new ListViewItem(nDvrID.ToString());
                lvi.Name = nDvrID.ToString();
                lvi.SubItems.Add(txtDvrIP.Text);
                lvi.SubItems.Add(txtDvrPort.Text);
                lvi.SubItems.Add(txtDvrLogID.Text);
                lvi.SubItems.Add(txtDvrPwd.Text);
                lvi.SubItems.Add(txtPrevTime.Value.ToString());
                lsvDVR.Items.Add(lvi);

                DvrInfo pDVRInfo = new DvrInfo();
                pDVRInfo.dvrID = nDvrID;
                pDVRInfo.dvrIP = txtDvrIP.Text;
                pDVRInfo.dvrPort = Convert.ToInt32(txtDvrPort.Text);
                pDVRInfo.dvrLoginID = txtDvrLogID.Text;
                pDVRInfo.dvrLoginPW = txtDvrPwd.Text;
                pDVRInfo.prevTime = (int)txtPrevTime.Value;

                SystemConfig.m_mapDVRInfo.Add(nDvrID, pDVRInfo);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_DVR_CONFIG, LOG.PROC_INSERT, nDvrID.ToString());

            }

            //m_nSelectIndex = -1;
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (cbbDvrID.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            if (!CheckValidate())
            {
                return;
            }

            int nDvrID = cbbDvrID.SelectedIndex + 1;

            string strQ = string.Format("where L_DVRID = {0}", nDvrID);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("iDVRInfo", 5, strQ,
                "C_DVRIP", UDBClient.DefColType.COL_VCHAR, txtDvrIP.Text, Common.GetLength(txtDvrIP.Text),
                "L_DVRPort", UDBClient.DefColType.COL_LONG, Convert.ToInt32(txtDvrPort.Text), 4,
                "C_DVRLoginID", UDBClient.DefColType.COL_VCHAR, txtDvrLogID.Text, Common.GetLength(txtDvrLogID.Text),
                "C_DVRLoginPW", UDBClient.DefColType.COL_VCHAR, txtDvrPwd.Text, Common.GetLength(txtDvrPwd.Text),
                "L_PrevTime", UDBClient.DefColType.COL_LONG, txtPrevTime.Value, 4);

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("iDVRInfo DB Update Fail");
            }
            else
            {
                ListViewItem[] lvis = lsvDVR.Items.Find(nDvrID.ToString(), false);
                if (lvis != null && lvis.Length > 0)
                {
                    lvis[0].SubItems[1].Text = txtDvrIP.Text;
                    lvis[0].SubItems[2].Text = txtDvrPort.Text;
                    lvis[0].SubItems[3].Text = txtDvrLogID.Text;
                    lvis[0].SubItems[4].Text = txtDvrPwd.Text;
                    lvis[0].SubItems[5].Text = txtPrevTime.Value.ToString();

                    if (SystemConfig.m_mapDVRInfo.ContainsKey(nDvrID))
                    {
                        DvrInfo pDVRInfo = new DvrInfo();
                        pDVRInfo.dvrID = nDvrID;
                        pDVRInfo.dvrIP = txtDvrIP.Text;
                        pDVRInfo.dvrPort = Convert.ToInt32(txtDvrPort.Text);
                        pDVRInfo.dvrLoginID = txtDvrLogID.Text;
                        pDVRInfo.dvrLoginPW = txtDvrPwd.Text;
                        pDVRInfo.prevTime = (int)txtPrevTime.Value;
                        SystemConfig.m_mapDVRInfo[nDvrID] = pDVRInfo;
                    }
                }

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_DVR_CONFIG, LOG.PROC_MODIFY, nDvrID.ToString());
            }

            //m_nSelectIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cbbDvrID.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            int nDvrID = cbbDvrID.SelectedIndex + 1;

            string strQ = string.Format("where L_DVRID = {0}", nDvrID);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("iDVRInfo", strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvDVR.Items.RemoveByKey(nDvrID.ToString());

                if (SystemConfig.m_mapDVRInfo.ContainsKey(nDvrID))
                    SystemConfig.m_mapDVRInfo.Remove(nDvrID);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_DVR_CONFIG, LOG.PROC_DELETE, nDvrID.ToString());
            }
            else
            {
                MessageBoxEx.Show("iDVRInfo DB Delete Fail");
            }

            //m_nSelectIndex = -1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool CheckValidate()
        {
            if (txtDvrIP.Text.Length <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_IPADDRESS));
                return false;
            }

            if (txtDvrLogID.Text.Length <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID));
                return false;
            }

            return true;
        }

        private void ReadData()
        {
            lsvDVR.Items.Clear();

            long nRow = 0;
            string str;

            byte[] d_dvrID = new byte[4]; byte[] l_dvrID = new byte[4];
            byte[] d_dvrIP = new byte[100 + 1]; byte[] l_dvrIP = new byte[4];
            byte[] d_dvrPort = new byte[4]; byte[] l_dvrPort = new byte[4];
            byte[] d_dvrLoginID = new byte[100 + 1]; byte[] l_dvrLoginID = new byte[4];
            byte[] d_dvrLoginPW = new byte[100 + 1]; byte[] l_dvrLoginPW = new byte[4];
            byte[] d_prevTime = new byte[4]; byte[] l_prevTime = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iDVRInfo", 6, " order by L_DVRID",
                "L_DVRID", UDBClient.DefColType.COL_LONG, d_dvrID, d_dvrID.Length, l_dvrID,
                "C_DVRIP", UDBClient.DefColType.COL_VCHAR, d_dvrIP, d_dvrIP.Length, l_dvrIP,
                "L_DVRPort", UDBClient.DefColType.COL_LONG, d_dvrPort, d_dvrPort.Length, l_dvrPort,
                "C_DVRLoginID", UDBClient.DefColType.COL_VCHAR, d_dvrLoginID, d_dvrLoginID.Length, l_dvrLoginID,
                "C_DVRLoginPW", UDBClient.DefColType.COL_VCHAR, d_dvrLoginPW, d_dvrLoginPW.Length, l_dvrLoginPW,
                "L_PrevTime", UDBClient.DefColType.COL_LONG, d_prevTime, d_prevTime.Length, l_prevTime);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nID = BitConverter.ToInt32(d_dvrID, 0);
                        string strDvrIp = Common.GetString(d_dvrIP, 0, BitConverter.ToInt32(l_dvrIP, 0));
                        int nPort = BitConverter.ToInt32(d_dvrPort, 0);
                        string strLoginID = Common.GetString(d_dvrLoginID, 0, BitConverter.ToInt32(l_dvrLoginID, 0));
                        string strLoginPwd = Common.GetString(d_dvrLoginPW, 0, BitConverter.ToInt32(l_dvrLoginPW, 0));
                        int nPrevTime = BitConverter.ToInt32(d_prevTime, 0);

                        ListViewItem lvi = new ListViewItem(nID.ToString());
                        lvi.Name = nID.ToString();
                        lvi.SubItems.Add(strDvrIp);
                        lvi.SubItems.Add(nPort.ToString());
                        lvi.SubItems.Add(strLoginID);
                        lvi.SubItems.Add(strLoginPwd);
                        lvi.SubItems.Add(nPrevTime.ToString());
                        lsvDVR.Items.Add(lvi);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private bool CheckListExist(int dvrID)
        {
            string strID;
            int nCount = lsvDVR.Items.Count;

            for (int i = 0; i < nCount; i++)
            {
                strID = lsvDVR.Items[i].SubItems[0].Text;
                if (Convert.ToInt32(strID) == dvrID)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_ID));
                    return false;
                }
            }
            return true;
        }

        private void lsvDVR_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDVR.SelectedItems.Count < 1) return;

            cbbDvrID.Text = lsvDVR.SelectedItems[0].SubItems[0].Text;
            txtDvrIP.Text = lsvDVR.SelectedItems[0].SubItems[1].Text;
            txtDvrPort.Text = lsvDVR.SelectedItems[0].SubItems[2].Text;
            txtDvrLogID.Text = lsvDVR.SelectedItems[0].SubItems[3].Text;
            txtDvrPwd.Text = lsvDVR.SelectedItems[0].SubItems[4].Text;
            txtPrevTime.Value = Convert.ToInt32(lsvDVR.SelectedItems[0].SubItems[5].Text);
        }
    }
}
