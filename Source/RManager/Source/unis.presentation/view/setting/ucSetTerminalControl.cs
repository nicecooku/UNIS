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

namespace unis.presentation.view.setting
{
    public partial class ucSetTerminalControl : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private EmergencyConfig m_config;
        public EmergencyConfig Config
        {
            set
            {
                m_config = value;

                cbbFireRange.SelectedIndex = m_config.fireRange;
                chkFireOpen.Checked = m_config.fireOpen == 0 ? false : true;
                chkFireAlarm.Checked = m_config.fireAlarm == 0 ? false : true;
                chkFireFinish.Checked = m_config.fireFinish == 0 ? false : true;
                cbbPanicRange.SelectedIndex = m_config.panicRange;
                chkPanicOpen.Checked = m_config.panicOpen == 0 ? false : true;
                chkPanicAlarm.Checked = m_config.panicAlarm == 0 ? false : true;
                chkPanicFinish.Checked = m_config.panicFinish == 0 ? false : true;
                cbbCrisisRange.SelectedIndex = m_config.crisisRange;
                chkCrisisOpen.Checked = m_config.crisisOpen == 0 ? false : true;
                chkCrisisAlarm.Checked = m_config.crisisAlarm == 0 ? false : true;
                chkCrisisFinish.Checked = m_config.crisisFinish == 0 ? false : true;

            }
            get { return m_config; }
        }


        public ucSetTerminalControl()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            cbbFireRange.Items.Clear();
            cbbFireRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE0));
            cbbFireRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE1));
            cbbFireRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE2));
            cbbPanicRange.Items.Clear();
            cbbPanicRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE0));
            cbbPanicRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE1));
            cbbPanicRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE2));
            cbbCrisisRange.Items.Clear();
            cbbCrisisRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE0));
            cbbCrisisRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE1));
            cbbCrisisRange.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE2));

            grbSetFire.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SET_FIRE);
            lblFireRange.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE);
            chkFireOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN);
            chkFireAlarm.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_ON);
            chkFireFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EMERENCY_FINISH);

            grbSetPanic.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PANIC);
            lblPanicRange.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE);
            chkPanicOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN);
            chkPanicAlarm.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_ON);
            chkPanicFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EMERENCY_FINISH);

            grbSetCrisis.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SET_CRISIS);
            lblCrisisRange.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTROL_RANGE);
            chkCrisisOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN);
            chkCrisisAlarm.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_ON);
            chkCrisisFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EMERENCY_FINISH);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            grbSetFire.Font = font;
            grbSetPanic.Font = font;
            grbSetCrisis.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void cbbFireRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.fireRange = cbbFireRange.SelectedIndex;
            UpdateConfigValue();
        }

        private void chkFireOpen_CheckedChanged(object sender, EventArgs e)
        {
            m_config.fireOpen = chkFireOpen.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkFireAlarm_CheckedChanged(object sender, EventArgs e)
        {
            m_config.fireAlarm = chkFireAlarm.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkFireFinish_CheckedChanged(object sender, EventArgs e)
        {
            m_config.fireFinish = chkFireFinish.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void cbbPanicRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.panicRange = cbbPanicRange.SelectedIndex;
            UpdateConfigValue();
        }

        private void chkPanicOpen_CheckedChanged(object sender, EventArgs e)
        {
            m_config.panicOpen = chkPanicOpen.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkPanicAlarm_CheckedChanged(object sender, EventArgs e)
        {
            m_config.panicAlarm = chkPanicAlarm.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkPanicFinish_CheckedChanged(object sender, EventArgs e)
        {
            m_config.panicFinish = chkPanicFinish.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void cbbCrisisRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.crisisRange = cbbCrisisRange.SelectedIndex;
            UpdateConfigValue();
        }

        private void chkCrisisOpen_CheckedChanged(object sender, EventArgs e)
        {
            m_config.crisisOpen = chkCrisisOpen.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkCrisisAlarm_CheckedChanged(object sender, EventArgs e)
        {
            m_config.crisisAlarm = chkCrisisAlarm.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkCrisisFinish_CheckedChanged(object sender, EventArgs e)
        {
            m_config.crisisFinish = chkCrisisFinish.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.ServerConfig.Emergency.fireRange != m_config.fireRange || SystemConfig.ServerConfig.Emergency.fireOpen != m_config.fireOpen || SystemConfig.ServerConfig.Emergency.fireAlarm != m_config.fireAlarm || SystemConfig.ServerConfig.Emergency.fireFinish != m_config.fireFinish
                || SystemConfig.ServerConfig.Emergency.panicRange != m_config.panicRange || SystemConfig.ServerConfig.Emergency.panicOpen != m_config.panicOpen || SystemConfig.ServerConfig.Emergency.panicAlarm != m_config.panicAlarm || SystemConfig.ServerConfig.Emergency.panicFinish != m_config.panicFinish
                || SystemConfig.ServerConfig.Emergency.crisisRange != m_config.crisisRange || SystemConfig.ServerConfig.Emergency.crisisOpen != m_config.crisisOpen || SystemConfig.ServerConfig.Emergency.crisisAlarm != m_config.crisisAlarm || SystemConfig.ServerConfig.Emergency.crisisFinish != m_config.crisisFinish)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void cbbFireRange_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FIRERANGE);
        }

        private void chkFireOpen_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FIREOPENDOOR);
        }

        private void chkFireAlarm_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FIREALARM);
        }

        private void chkFireFinish_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FIREFINISH);
        }

        private void cbbPanicRange_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PANICRANGE);
        }

        private void chkPanicOpen_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PANICOPENDOOR);
        }

        private void chkPanicAlarm_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PANICALARM);
        }

        private void chkPanicFinish_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PANICFINISH);
        }

        private void cbbCrisisRange_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CRISISRANGE);
        }

        private void chkCrisisOpen_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CRISISOPENDOOR);
        }

        private void chkCrisisAlarm_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CRISISALARM);
        }

        private void chkCrisisFinish_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CRISISFINISH);
        }

        private void ucSetTerminalControl_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }
    }
}
