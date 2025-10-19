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
    public partial class ucTerminalMCPOption_Partition : UserControl, IBasicStyle
    {
        int m_partitionIndex;
        public MCP_Partition[] m_partition = new MCP_Partition[4];


        public ucTerminalMCPOption_Partition()
        {
            InitializeComponent();

            m_partitionIndex = 0;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);

            lblPartition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            chkEnable.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENABLE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblAccount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCOUNT);
            lblEntryDelay1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENTRYDELAY1);
            lblEntryDelay2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENTRYDELAY2);
            lblExitDelay1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXITDELAY1);
            lblExitDelay2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXITDELAY2);
            lblSirenTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SIRENTIME);
            lblAlarmCount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALARMCOUNT);
            chkChime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CHIME);
            chkUnlockOnDisarm.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNLOCK_ON_DISARM);

        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            cbbPartition.Items.Clear();
            for (int i = 0; i < Global.MAX_ACU_PARTITION; i++)
            {
                cbbPartition.Items.Add((i + 1).ToString());
            }
            cbbPartition.SelectedIndex = 0;

            txtName.MaxLength = 16;
            txtAccount.MaxLength = 4;
        }

        public void Destroy()
        {

        }

        #endregion

        public void UpdateTab()
        {
            cbbPartition_SelectedIndexChanged(this, new EventArgs());
        }

        private void cbbPartition_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_partitionIndex = cbbPartition.SelectedIndex;
            chkEnable.Checked = m_partition[m_partitionIndex].Enable == 0 ? false : true;

            //txtAccount.Text = string.Format("{0:d4", Encoding.ASCII.GetString(m_partition[m_partitionIndex].Account));
            //txtName.Text = string.Format("{0:d16", Encoding.ASCII.GetString(m_partition[m_partitionIndex].name));
            txtAccount.Text = Encoding.ASCII.GetString(m_partition[m_partitionIndex].Account);
            txtName.Text = Encoding.ASCII.GetString(m_partition[m_partitionIndex].name);

            txtEntryDelay1.Text = m_partition[m_partitionIndex].Part_EntryDelay1.ToString();
            txtEntryDelay2.Text = m_partition[m_partitionIndex].Part_EntryDelay2.ToString();
            txtExitDelay1.Text = m_partition[m_partitionIndex].Part_ExitDelay1.ToString();
            txtExitDelay2.Text = m_partition[m_partitionIndex].Part_ExitDelay2.ToString();
            txtAlarmCount.Text = m_partition[m_partitionIndex].alarmCount.ToString();
            txtSirenTime.Text = m_partition[m_partitionIndex].sirenTime.ToString();

            //chkChime.Checked = m_partition[m_partitionIndex].options == 0 ? false:true;
            byte nOption = m_partition[m_partitionIndex].options;
            chkChime.Checked = false;
            chkUnlockOnDisarm.Checked = false;
            if (nOption > 2 || nOption == 2)
            {
                nOption -= 2;
                chkUnlockOnDisarm.Checked = true;
            }
            if (nOption > 0)
            {
                chkChime.Checked = true;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            m_partition[m_partitionIndex].Enable = chkEnable.Checked ? (byte)1 : (byte)0;

            Encoding.ASCII.GetBytes(txtName.Text, 0, Common.GetLength(txtName.Text) >16? 16:Common.GetLength(txtName.Text), m_partition[m_partitionIndex].name, 0);
            Encoding.ASCII.GetBytes(txtAccount.Text, 0, Common.GetLength(txtAccount.Text) > 4 ? 4 : Common.GetLength(txtAccount.Text), m_partition[m_partitionIndex].Account, 0);

            m_partition[m_partitionIndex].Part_EntryDelay1 = Convert.ToByte(txtEntryDelay1.Text);
            m_partition[m_partitionIndex].Part_EntryDelay2 = Convert.ToByte(txtEntryDelay2.Text);
            m_partition[m_partitionIndex].Part_ExitDelay1 = Convert.ToByte(txtExitDelay1.Text);
            m_partition[m_partitionIndex].Part_ExitDelay2 = Convert.ToByte(txtExitDelay2.Text);
            m_partition[m_partitionIndex].alarmCount = Convert.ToByte(txtAlarmCount.Text);
            m_partition[m_partitionIndex].sirenTime = Convert.ToByte(txtSirenTime.Text);
            byte nOptions;
            nOptions = 0;
            if (chkUnlockOnDisarm.Checked)
            {
                nOptions += 0x02;
            }
            if (chkChime.Checked)
            {
                nOptions += 0x01;
            }
            m_partition[m_partitionIndex].options = nOptions;
        }


    }
}
