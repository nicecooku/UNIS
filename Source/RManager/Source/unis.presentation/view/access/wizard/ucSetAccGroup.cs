using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.common;
using unis.socket.client;
using unis.datamodel;

namespace unis.presentation.view.access.wizard
{
    public partial class ucSetAccGroup : UserControl, IBasicStyle
    {
        private string m_accTimeCode;
        public string m_accGroupCode;

        public ucSetAccGroup()
        {
            InitializeComponent();
        }

        public void InitControlText()
        {
            lblAccName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ACCGROUPNAME);
            lblAccTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME);
            lblAccArea.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSAREA);
            lblAccGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            txtAccName.Text = "";
            txtAccTime.Text = "";
            txtAccArea.Text = "";
            txtAccGroup.Text = "";
        }

        public void Destroy()
        {

        }

        public bool SetAccInfo(AccGroup ag, int count)
        {
            bool isDefault = true;
            if (ag.AccTime.Sun != "0000") isDefault = false;
            if (ag.AccTime.Mon != "0000") isDefault = false;
            if (ag.AccTime.Tue != "0000") isDefault = false;
            if (ag.AccTime.Wed != "0000") isDefault = false;
            if (ag.AccTime.Thu != "0000") isDefault = false;
            if (ag.AccTime.Fri != "0000") isDefault = false;
            if (ag.AccTime.Sat != "0000") isDefault = false;
            if (ag.AccTime.HolGroup != unis.common.Global.NONE_DEFINED) isDefault = false;
            if (ag.AccTime.Hol != "0000") isDefault = false;

            if (isDefault)
                m_accTimeCode = "0000";
            else
                m_accTimeCode = "";

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string strQ = "where c_code like 'W%' order by c_code desc";
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessGroup", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                int nCode = Convert.ToInt32(strCode.Replace("W", ""));
                nCode = nCode + count;
                if (nCode > 999)
                {
                    MessageBoxEx.Show("You have exceeded the maximum number of wizard generated.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                m_accGroupCode = string.Format("{0:000}", nCode);
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                m_accGroupCode = string.Format("{0:000}", count);// "001";
            }

            return true;
        }

        private void txtAccName_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAccName.Text)) return;

            txtAccTime.Text = m_accTimeCode == "0000" ? string.Format("{0} - {1}", m_accTimeCode, txtAccName.Text) : string.Format("W{0} - {1}", m_accGroupCode, txtAccName.Text);
            txtAccArea.Text = string.Format("W{0} - {1}", m_accGroupCode, txtAccName.Text);
            txtAccGroup.Text = string.Format("W{0} - {1}", m_accGroupCode, txtAccName.Text);
        }


    }
}
