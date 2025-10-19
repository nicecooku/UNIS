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
    public partial class ucSetPasswordOption : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private PasswordConfig m_config;
        public PasswordConfig Config
        {
            set
            {
                m_config = value;

                txtDayLimit.Text = m_config.nDayLimit.ToString();
                txtWrongLimit.Text = m_config.nWrongLimit.ToString();
                chkFirstChange.Checked = m_config.szFirstChgPW == "Y" ? true : false;
                chkSameUpperLower.Checked = m_config.szUpperLowerSame == "Y" ? true : false;
                cbbInitMethod.SelectedIndex = m_config.nInitValue;
                txtInitPwd.Text = m_config.szInitPwd;

                chkNotAllowOldPwd.Checked = m_config.szNotAllowOldPW == "Y" ? true : false;
                chkNotAllowDuplPwd.Checked = m_config.szNotAllowDupChar == "Y" ? true : false;
                chkNotAllowSameID.Checked = m_config.szNotAllowSameID == "Y" ? true : false;
                txtMinLength.Text = m_config.nLengthMin.ToString();
                txtMaxLength.Text = m_config.nLengthMax.ToString();

                chkCharOption.Checked = m_config.szCreateOpt == "Y" ? true : false;
                chkIncludeUpper.Checked = m_config.szOptUpper == "Y" ? true : false;
                chkIncludeLower.Checked = m_config.szOptLower == "Y" ? true : false;
                chkIncludeNumber.Checked = m_config.szOptNumber == "Y" ? true : false;
                chkIncludeSymbol.Checked = m_config.szOptSymbol == "Y" ? true : false;

                chkCharOption_CheckedChanged(this, new EventArgs());

            }
            get { return m_config; }
        }

        public ucSetPasswordOption()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_SET_PWD_SECURITY)); // Title
          

            grbUseOption.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_USE_OPTION);
            lblDayLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_DAY_LIMIT);
            lblWrongLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_WRONG_LIMIT);
            chkFirstChange.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_FIRST_CHANGE);

            grbInitOption.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_INIT_PWD);
            lblInitMethod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_INIT_METHOD);
            lblInitPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_INIT_PWD);

            grbCreateOption.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_CREATE_OPTION);
            chkNotAllowOldPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_NA_OLD_PWD);
            chkNotAllowDuplPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_NA_DUP_CHAR);
            chkSameUpperLower.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_STRICMP);
            chkNotAllowSameID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_NA_SAME_ID);
            lblLengthLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_LENGTH_LIMIT);
            lblFromTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);


            //GetDlgItem(IDC_FR_CHAR_OPTION)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_PWD_CHAR_LIMIT)); 
            chkCharOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_USE_CHAR_LIMIT);
            chkIncludeUpper.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_OPT_UPPER);
            chkIncludeLower.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_OPT_LOWER);
            chkIncludeNumber.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_OPT_NUMERIC);
            chkIncludeSymbol.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PWD_OPT_SYMBOL);


            cbbInitMethod.Items.Clear();
            cbbInitMethod.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PWD_SPECIFIC_VALUE));
            cbbInitMethod.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID));
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            grbUseOption.Font = font;
            grbInitOption.Font = font;
            grbCreateOption.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void txtDayLimit_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDayLimit.Text))
            {
                m_config.nDayLimit = 0;
            }
            else
            {
                m_config.nDayLimit = Convert.ToInt32(txtDayLimit.Text);
            }
            UpdateConfigValue();
        }

        private void txtWrongLimit_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtWrongLimit.Text))
            {
                m_config.nWrongLimit = 0;
            }
            else
            {
                m_config.nWrongLimit = Convert.ToInt32(txtWrongLimit.Text);
            }
            UpdateConfigValue();
        }

        private void chkFirstChange_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szFirstChgPW = chkFirstChange.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkSameUpperLower_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szUpperLowerSame = chkSameUpperLower.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void cbbInitMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.nInitValue = cbbInitMethod.SelectedIndex;
            UpdateConfigValue();
        }

        private void txtInitPwd_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInitPwd.Text))
            {
                txtInitPwd.Text = "";
                m_config.szInitPwd = "";
            }
            else
            {
                m_config.szInitPwd = txtInitPwd.Text;
            }
            UpdateConfigValue();
        }

        private void chkNotAllowOldPwd_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szNotAllowOldPW = chkNotAllowOldPwd.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkNotAllowDuplPwd_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szNotAllowDupChar = chkNotAllowDuplPwd.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkNotAllowSameID_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szNotAllowSameID = chkNotAllowSameID.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void txtMinLength_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMinLength.Text))
            {
                m_config.nLengthMin = 0;
            }
            else
            {
                int nMin = Convert.ToInt32(txtMinLength.Text);
                if (nMin > m_config.nLengthMax )
                    nMin = 0;
                m_config.nLengthMin = nMin;
                txtMinLength.Text = nMin.ToString();
            }
            UpdateConfigValue();
        }

        private void txtMaxLength_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaxLength.Text))
            {
                m_config.nLengthMax = 0;
            }
            else
            {
                m_config.nLengthMax = Convert.ToInt32(txtMaxLength.Text);
            }

            UpdateConfigValue();
        }

        private void chkCharOption_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCharOption.Checked)
            {
                grbCharOption.Enabled = true;
            }
            else
            {
                grbCharOption.Enabled = false;
            }

            m_config.szCreateOpt = chkCharOption.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkIncludeUpper_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szOptUpper = chkIncludeUpper.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkIncludeLower_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szOptLower = chkIncludeLower.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkIncludeNumber_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szOptNumber = chkIncludeNumber.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void chkIncludeSymbol_CheckedChanged(object sender, EventArgs e)
        {
            m_config.szOptSymbol = chkIncludeSymbol.Checked ? "Y" : "N";
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.PwdConfig.nDayLimit != m_config.nDayLimit || SystemConfig.PwdConfig.nWrongLimit != m_config.nWrongLimit
                || SystemConfig.PwdConfig.szFirstChgPW != m_config.szFirstChgPW || SystemConfig.PwdConfig.szUpperLowerSame != m_config.szUpperLowerSame
                || SystemConfig.PwdConfig.nInitValue != m_config.nInitValue || SystemConfig.PwdConfig.szInitPwd != m_config.szInitPwd
                || SystemConfig.PwdConfig.szNotAllowOldPW != m_config.szNotAllowOldPW || SystemConfig.PwdConfig.szNotAllowDupChar != m_config.szNotAllowDupChar
                || SystemConfig.PwdConfig.szNotAllowSameID != m_config.szNotAllowSameID || SystemConfig.PwdConfig.nLengthMin != m_config.nLengthMin
                || SystemConfig.PwdConfig.nLengthMax != m_config.nLengthMax || SystemConfig.PwdConfig.szCreateOpt != m_config.szCreateOpt
                || SystemConfig.PwdConfig.szOptUpper != m_config.szOptUpper || SystemConfig.PwdConfig.szOptLower != m_config.szOptLower
                || SystemConfig.PwdConfig.szOptNumber != m_config.szOptNumber || SystemConfig.PwdConfig.szOptSymbol != m_config.szOptSymbol)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void txtDayLimit_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DAYLIMITPWD);
        }

        private void txtWrongLimit_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WRONGLIMITPWD);
        }

        private void chkFirstChange_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CHANGEPWDFIRSTLOGON);
        }

        private void chkSameUpperLower_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NODIVUPPERLOWER);
        }

        private void cbbInitMethod_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INITPWDMETHOD);
        }

        private void txtInitPwd_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INITPWD);
        }

        private void chkNotAllowOldPwd_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NOTALLOWOLDPWD);
        }

        private void chkNotAllowDuplPwd_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NOTALLOWDUPPWD);
        }

        private void chkNotAllowSameID_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NOTALLOWSAMEID);
        }

        private void lblLengthLimit_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PWDLENTHLIMIT);
        }

        private void chkCharOption_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PWDCHAROPTION);
        }

        private void chkIncludeUpper_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INCLUDEUPPERPWD);
        }

        private void chkIncludeLower_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INCLUDELOWERPWD);
        }

        private void chkIncludeNumber_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INCLUDENUMBERPWD);
        }

        private void chkIncludeSymbol_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INCLUDESYMBOLPWD);
        }

        private void ucSetPasswordOption_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }
    }
}
