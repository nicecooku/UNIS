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

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_Voip : UserControl, IBasicStyle
    {
        byte[] proxy_addr = new byte[256];
        byte[] account_id = new byte[32];
        byte[] account_pw = new byte[32];

        public ucTerminalOption_Voip()
        {
            InitializeComponent();
        }

        #region IBasicS tyle 멤버

        public void InitControlText()
        {
            grbProxy1.Text = string.Format("{0} 1", MultiLanguage.GetText(MultiLanUnique.TDS_ACCOUNT));
            grbProxy2.Text = string.Format("{0} 2", MultiLanguage.GetText(MultiLanUnique.TDS_ACCOUNT));
            grbSetServer.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_SERVER_CONFIG);
            grbSetDepartment.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ORGANIZATION_SETTING);

            lblIp1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_SERVER);
            lblUserName1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_ACCOUNTID);
            lblPwd1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_ACCOUNTPW);
            lblIp2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_SERVER);
            lblUserName2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_ACCOUNTID);
            lblPwd2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_ACCOUNTPW);
            btnAdd1.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            btnAdd2.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            lblPostList.Text = MultiLanguage.GetText(MultiLanUnique.TDS_POSTLIST);
            lblPostTree.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ORGANIZATION_CHART);

        }

        public void InitFont(Font font)
        {
           
        }

        public void InitData()
        {
            cbbIp1.Items.Add("sip.unioncomm.co.kr:9060");
            cbbIp2.Items.Add("sip.unioncomm.co.kr:9060");

            trvPost1.Nodes.Clear();

            foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
            {
                if (cn.Code == Global.NONE_DEFINED) continue;
                TreeNode node = new TreeNode(string.Format("{0} : {1}", cn.Code, cn.Name));
                trvPost1.Nodes.Add(node);

            }
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void GetExtraData(byte[] extraData, int nExtraLen, byte nCmd)
        {
            if (nCmd == 0x00)
            {
                Common.memcpy(proxy_addr, 0, extraData, 0, 256);
                Common.memcpy(account_id, 0, extraData, 256, 32);
                Common.memcpy(account_pw, 0, extraData, 256 + 32, 32);

                string strAddr = Common.GetString(proxy_addr, 0, 256);
                string strId = Common.GetString(account_id, 0, 32);
                string strPw = Common.GetString(account_pw, 0, 32);

                this.SafeInvoke(l => txtIP1.Text = strAddr);
                this.SafeInvoke(l => txtUserName1.Text = strId);
                this.SafeInvoke(l => txtPwd1.Text = strPw);
            }
        }

        public void SaveConfiguration(byte[] extraData)
        {
            string strAddr = "";
            string strId = "";
            string strPw = "";

            System.Array.Clear(proxy_addr, 0, 256);
            System.Array.Clear(account_id, 0, 32);
            System.Array.Clear(account_pw, 0, 32);

            strAddr = txtIP1.Text;
            strId = txtUserName1.Text;
            strPw = txtPwd1.Text;

            byte[] tmpAddr = System.Text.Encoding.ASCII.GetBytes(strAddr);
            Common.memcpy(proxy_addr, 0, tmpAddr, 0, tmpAddr.Length);
            byte[] tmpID = System.Text.Encoding.ASCII.GetBytes(strId);
            Common.memcpy(account_id, 0, tmpID, 0, tmpID.Length);
            byte[] tmpPW = System.Text.Encoding.ASCII.GetBytes(strPw);
            Common.memcpy(account_pw, 0, tmpPW, 0, tmpPW.Length);

            Common.memcpy(extraData, 0, proxy_addr, 0, 256);
            Common.memcpy(extraData, 256, account_id, 0, 32);
            Common.memcpy(extraData, 256 + 32, account_pw, 0, 32);
        }

        private void ucTerminalOption_Voip_Load(object sender, EventArgs e)
        {
            //기존 UI가 변경(AC7000 때문) 으로 인하여 숨김처리함.
            grbProxy2.Hide();
            lblIp2.Hide();
            lblPwd2.Hide();
            cbbIp2.Hide();
            txtUserName2.Hide();
            txtPwd2.Hide();
            btnAdd2.Hide();

            btnAdd1.Hide();
            cbbIp1.Hide();

            grbSetDepartment.Hide();
            lblPostList.Hide();
            lblPostTree.Hide();
            trvPost1.Hide();
            trvPost2.Hide();



        }
    }
}
