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
    public partial class ucTerminalMCPOption_LockSetting : UserControl, IBasicStyle
    {
        int m_doorIndex;
        public MCP_DoorOption[] m_door = new MCP_DoorOption[4];

        public ucTerminalMCPOption_LockSetting()
        {
            InitializeComponent();

            m_doorIndex = 0;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //grbFPLevel.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_FR_FPLEVEL);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            lblLockSetting.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_DOORNUMBER);
            //GetDlgItem(IDC_FR_DOOR)->MultiLanguage.GetText(MultiLanUnique.TDS_DOOR));
            lblMonitor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONEDOOR_MONITOR);
            //GetDlgItem(IDC_ST_DOOR_OPTION)->MultiLanguage.GetText(MultiLanUnique.TDS_OPTION));
            lblOpenWarning.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_DOOROPEN);	//#Open to long warning
            chkForcedEnabled.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_DOOROPTION);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            cbbDoor.Items.Clear();
            for (int i = 1; i < Global.MAX_ACU_DOOR + 1; i++)
            {
                cbbDoor.Items.Add(i.ToString());
            }
            cbbDoor.SelectedIndex = 0;

            cbbMonitor.Items.Clear();
            cbbMonitor.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
            for (int j = 1; j < Global.MAX_ACU_ZONE + 1; j++)
            {
                cbbMonitor.Items.Add(j.ToString());
            }
            cbbMonitor.SelectedIndex = 0;

            txtOpenWarning.MaxLength = 3;

        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void UpdateTab()
        {
            cbbDoor_SelectedIndexChanged(this, new EventArgs());
        }

        private void cbbDoor_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_doorIndex = cbbDoor.SelectedIndex;
            if (m_door[m_doorIndex].zone == 0xff)
                cbbMonitor.SelectedIndex = 0;
            else
                cbbMonitor.SelectedIndex = m_door[m_doorIndex].zone + 1;

            chkForcedEnabled.Checked = m_door[m_doorIndex].option == 0 ? false : true;
            txtOpenWarning.Text = m_door[m_doorIndex].otlwarn.ToString();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (cbbMonitor.SelectedIndex == 0)
                m_door[m_doorIndex].zone = 0xff;
            else
                m_door[m_doorIndex].zone = (byte)(cbbMonitor.SelectedIndex - 1);

            m_door[m_doorIndex].option = chkForcedEnabled.Checked ? (byte)1 : (byte)0;
            m_door[m_doorIndex].otlwarn = Convert.ToByte(txtOpenWarning.Text);
        }


    }
}
