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

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalMCPOption_Zone : UserControl, IBasicStyle
    {
        int m_zoneIndex;
        public MCP_Zone[] m_zone = new MCP_Zone[8];

        public ucTerminalMCPOption_Zone()
        {
            InitializeComponent();

            m_zoneIndex = 0;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            //GetDlgItem(IDC_FR_ZONE)->MultiLanguage.GetText(MultiLanUnique.TDS_ZONE));

            lblZone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE);
            lblNumber.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NUMBER);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            chkResponse.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESPONSE);
            chkDouble.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DOUBLE);
            lblPartition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            cbbZone.Items.Clear();
            for (int i = 0; i < Global.MAX_ACU_ZONE; i++)
            {
                cbbZone.Items.Add((i + 1).ToString());
            }
            cbbZone.SelectedIndex = 0;

            cbbType.Items.Clear();
            cbbType.Items.Add("UNUSED");
            cbbType.Items.Add("EXIT1");
            cbbType.Items.Add("EXIT2");
            cbbType.Items.Add("INSTANT");
            cbbType.Items.Add("INTERIOR");
            cbbType.Items.Add("EMERGENCY24");
            cbbType.Items.Add("SILENTPANIC");
            cbbType.Items.Add("WATER");
            cbbType.Items.Add("GAS");
            cbbType.Items.Add("FIRE");
            // 	cbbType.Items.Add("ENTRYEXIT");
            // 	cbbType.Items.Add("EASALARM");
            // 	cbbType.Items.Add("EASACLOSS");
            // 	cbbType.Items.Add("EASFIRE");
            //	cbbType.Items.Add("ATM");
            cbbType.Items.Add("ARMDIS");
            //	cbbType.Items.Add("ENDNOTYPE");
            cbbType.SelectedIndex = 0;

            // 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_RESP))->AddString("fast");
            // 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_RESP))->AddString("slow");
            //	m_cbZoneResp.SetCurSel(0);
            // 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_DBLE))->AddString("enable");
            // 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_DBLE))->AddString("disable");
            //	m_cbZoneDble.SetCurSel(0);
            //for (i = 0; i < MAX_ACU_PARTITION; i++)
            //{
            //    strTemp.Format("%d", i);
            //    //((CComboBox*)GetDlgItem(IDC_CB_ZONE_PARTITION))->AddString(strTemp);		
            //}
            //((CComboBox*)GetDlgItem(IDC_CB_ZONE_PARTITION))->SetCurSel(0);

            txtName.MaxLength = 10;



        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void UpdateTab()
        {
            cbbZone_SelectedIndexChanged(this, new EventArgs());
        }

        private void cbbZone_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_zoneIndex = cbbZone.SelectedIndex;

            txtNumber.Text = m_zone[m_zoneIndex].num.ToString();
            txtName.Text = Encoding.ASCII.GetString(m_zone[m_zoneIndex].name);
            cbbType.SelectedIndex = m_zone[m_zoneIndex].type;
            chkResponse.Checked = m_zone[m_zoneIndex].resp == 0 ? false : true;
            chkDouble.Checked = m_zone[m_zoneIndex].dble == 0 ? false : true;

            byte nPartition = m_zone[m_zoneIndex].partition;
            chkPartition1.Checked = false;
            chkPartition2.Checked = false;
            chkPartition3.Checked = false;
            chkPartition4.Checked = false;

            if (nPartition > 8 || nPartition == 8)
            {
                nPartition -= 8;
                chkPartition4.Checked = true;
            }
            if (nPartition > 4 || nPartition == 4)
            {
                nPartition -= 4;
                chkPartition3.Checked = true;
            }
            if (nPartition > 2 || nPartition == 2)
            {
                nPartition -= 2;
                chkPartition2.Checked = true;
            }
            if (nPartition > 0)
            {
                //nPartition-=2;
                chkPartition1.Checked = true;
            }
            //	m_znPartition=m_appConfig.zone[m_zoneIndex].partition > 0 ? - 1: 0;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            //m_appConfig.zone[m_zoneIndex].dble = m_znEnable;
            m_zone[m_zoneIndex].num = Convert.ToByte(txtNumber.Text);
            //m_appConfig.zone[m_zoneIndex].name = m_znName;
            Encoding.ASCII.GetBytes(txtName.Text, 0, Common.GetLength(txtName.Text) > 10 ? 10 : Common.GetLength(txtName.Text), m_zone[m_zoneIndex].name, 0);

            m_zone[m_zoneIndex].type = (byte)cbbType.SelectedIndex;
            m_zone[m_zoneIndex].resp = chkResponse.Checked ? (byte)1 : (byte)0;
            m_zone[m_zoneIndex].dble = chkDouble.Checked ? (byte)1 : (byte)0;
            byte nPartition;
            nPartition = 0;
            if (chkPartition1.Checked)
            {
                nPartition = 1;
            }
            if (chkPartition2.Checked)
            {
                nPartition += 2;
            }
            if (chkPartition3.Checked)
            {
                nPartition += 4;
            }
            if (chkPartition4.Checked)
            {
                nPartition += 8;
            }
            m_zone[m_zoneIndex].partition = nPartition;
        }


    }
}
