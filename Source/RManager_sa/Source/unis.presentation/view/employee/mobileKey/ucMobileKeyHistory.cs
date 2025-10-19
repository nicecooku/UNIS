using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.datamodel;
using unis.common.converter;
using unis.common;
using unis.socket.client;
using System.Runtime.InteropServices;

namespace unis.presentation.view.employee.mobileKey
{
    public partial class ucMobileKeyHistory : UserControl, IBasicStyle
    {
        int m_nSelectIndex;
        string m_userID;
        string m_userName;
        string m_userPhone;

        enum IDX_MKEY
        {
            //LOG_MARK,
            
            LOG_ID,
            LOG_NAME,
            LOG_PHONE,
            LOG_PERIOD,
            LOG_EMAIL,
            LOG_STATUS,
            LOG_UUID
        }

        public ucMobileKeyHistory()
        {
            InitializeComponent();

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;
        }

        public void InitControlText()
        {
            lblCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblPhone.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnIssueHistory.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ISSUE_HISTORY_SEARCH);

   //         col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_period.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_pheon.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER);
            col_email.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
            col_uuid.Text = "UUID";	//숨김처리

            txtPhone.MaxLength = SIZE.MOBILEPHONE;
            txtName.MaxLength = SIZE.NAME;

            m_nSelectIndex = -1;
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {

        }

        public void Destroy()
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        void Client_onSocketReceive(object sender, datamodel.SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (int)unis.socket.SocketManager.CMD.MOBILEKEY_ISSUE_LOG)
            {
                this.SafeInvoke(s => IssueLog(e));
            }
        }

        private void IssueLog(datamodel.SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            if(ph.Command == (byte)SocketManager.CMD.MOBILEKEY_ISSUE_LOG)
            {
                MobileKeyIssueLog[] imkeyIssueLog = new MobileKeyIssueLog[ph.Param1];                
                

                string strAction;
                for (int i = 0; i < ph.Param1; i++ )
                {

                    int nIssueLogSize = Marshal.SizeOf(new MobileKeyIssueLog());
                    if (imkeyIssueLog[i] == null)
                        imkeyIssueLog[i] = new MobileKeyIssueLog();

                    byte[] tmpArr = new byte[nIssueLogSize];
                    Common.memcpy(tmpArr, 0, e.ExtraData, i * nIssueLogSize, nIssueLogSize);
                    DataManager.ByteToStruct(tmpArr, imkeyIssueLog[i]);

                    ListViewItem lvi = new ListViewItem(imkeyIssueLog[i].uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                   // lvi.SubItems.Add(m_userID);	//ID				
                    lvi.SubItems.Add(m_userName);	//Name
                    lvi.SubItems.Add(m_userPhone);	//Phone
                    lvi.SubItems.Add(Common.GetString(imkeyIssueLog[i].eventdt));	//Peroid 나중에 저장			
                    lvi.SubItems.Add(Common.GetString(imkeyIssueLog[i].email));   //관리자 EMail                                      
                    
                    switch (Convert.ToChar(imkeyIssueLog[i].action[0]))
                    {
                        case 'C':		//발급
                            strAction = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_ISSUED);
                            break;
                        case 'U':		//변경
                            strAction = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
                            break;
                        case 'D':		//폐기
                            strAction = MultiLanguage.GetText(MultiLanUnique.TDC_DISCARD);
                            break;
                        default:		//기타
                            strAction = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
                            break;
                    }

                    lvi.SubItems.Add(strAction);  
                    lsvLog.Items.Add(lvi);
                }

                lblstatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), lsvLog.Items.Count);

                //string strPeriod = Common.GetString(imkeyIssueLog[i].eventdt);
                //lsvLog.Items[e.PacketHeader.Param2].SubItems[(int)IDX_MKEY.LOG_PERIOD].Text = strPeriod;
                //lsvLog.Items[e.PacketHeader.Param2].SubItems[(int)IDX_MKEY.LOG_STATUS].Text = strAction;

                //if (e.PacketHeader.Param1 > e.PacketHeader.Param2 + 1)
                //{
                //    RequestImkeyLog(e.PacketHeader.Param2 + 1);
                //}
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lsvLog.Items.Clear();

            string strQ = "On (a.L_ID = b.L_UID) where 1=1 and b.B_UUID is not null";

            if (!string.IsNullOrEmpty(txtPhone.Text))
            {
                strQ += string.Format(" and b.C_MobilePhone like '{0}{1}{2}'", "%", txtPhone.Text, "%");
            }

            if (!string.IsNullOrEmpty(txtName.Text))
            {
                strQ += string.Format(" and a.C_Name like '{0}{1}{2}'", "%", txtName.Text, "%");
            }

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            byte[] d_phone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_phone = new byte[4];
            byte[] d_uuid = new byte[SIZE.UUID]; byte[] l_uuid = new byte[4];

            byte[] auth_ex = new byte[2];
            //USER_PROPERTY up;
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();

            //char sTemp[1024];
            //char tFormat[30];

            byte retVal = SocketManager.UDBClient.dbFetchRead("tUser a left outer join iUserMobileKey b", 5, strQ,
                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
                "b.C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_phone, d_phone.Length, l_phone,
                "b.B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length, l_uuid);

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //memset(&d_name, 0x00, sizeof(d_name));
                //memset(&d_phone, 0x00, sizeof(d_phone));
                //memset(&d_uuid, 0x00, sizeof(d_uuid));
                //memset(&sUUID, 0x00, sizeof(sUUID));

                //memset(&auth_ex, 0x00, sizeof(auth_ex));
                //memset(&up, 0x00, sizeof(USER_PROPERTY));	
                //memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));

                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int nID = BitConverter.ToInt32(d_id, 0);
                    string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    int nAuthValue = BitConverter.ToInt32(d_authvalue, 0);
                    string strPhone = Common.GetString(d_phone, 0, BitConverter.ToInt32(l_phone, 0));
                    int nUUID = BitConverter.ToInt32(d_uuid, 0);
                    
                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                        strName = Common.GetString(tmpArr);
                        strName = strName.Replace("\0", "");
                    }

                    Common.memcpy(auth_ex, 0, nAuthValue);
                    up_ex.SetByte(auth_ex[1]);

                    if (up_ex.mobilekey)
                    {
                        ListViewItem lvi = new ListViewItem(nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));                        	
                        //lvi.SubItems.Add(nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));	//ID				
                        lvi.SubItems.Add(strName);	//Name
                        lvi.SubItems.Add(strPhone);	//Phone
                        lvi.SubItems.Add("");	//Peroid 나중에 저장	
                        lvi.SubItems.Add("");   //관리자
                        lvi.SubItems.Add("");   //Status

                        byte[] sUUID = new byte[SIZE.UUID * 2 + 1];
                        Common.HexToStr(sUUID, d_uuid, SIZE.UUID);
                        lvi.SubItems.Add(Common.GetString(sUUID));


                        lsvLog.Items.Add(lvi);
                    }
                }
            }

            SocketManager.UDBClient.dbFetchEnd();

            lblstatus.Text = string.Format("{0} {1}",MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), lsvLog.Items.Count);

            //if (lsvLog.Items.Count > 0)
            //{
            //    RequestImkeyLog(0);
            //}
        }

        private void RequestImkeyLog(int nIdx)
        {
            int nTotalCount = lsvLog.Items.Count;
            string strUUID = lsvLog.Items[nIdx].SubItems[(int)IDX_MKEY.LOG_UUID].Text;

            m_userID = lsvLog.Items[nIdx].SubItems[(int)IDX_MKEY.LOG_ID].Text;
            m_userName = lsvLog.Items[nIdx].SubItems[(int)IDX_MKEY.LOG_NAME].Text;
            m_userPhone = lsvLog.Items[nIdx].SubItems[(int)IDX_MKEY.LOG_PHONE].Text;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_ISSUE_LOG;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = nTotalCount;
            ph.Param2 = nIdx;
            ph.ExtraDataLen = (ushort)Common.GetLength(strUUID);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(Common.GetBytes(strUUID));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), Common.GetBytes(strUUID), false);

            lsvLog.Items.Clear();
        }

        private void btnIssueHistory_Click(object sender, EventArgs e)
        {
            if(m_nSelectIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            RequestImkeyLog(m_nSelectIndex);

            m_nSelectIndex = -1;
        }

        private void lsvLog_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvLog.SelectedItems.Count < 0) return;

            m_nSelectIndex = lsvLog.SelectedItems[0].Index;
        }
    }
}
