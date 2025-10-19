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
    public partial class ucSetFPOption : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private FingerPrintConfig m_config;
        public FingerPrintConfig Config
        {
            set
            {
                m_config = value;

                chkRegSameFP.Checked = m_config.regSameFp == 0 ? false : true;
                chkFillMaxRegFP.Checked = m_config.fillFingerEmploye == 0 ? false : true;
                chkFindUserFromFP.Checked = m_config.FindUserByFP == 0 ? false : true;

                cbbTemplateFormat.SelectedIndex = m_config.TemplateFormat;
                cbbFPRegCount.SelectedIndex = m_config.regFpNum - 1;
                cbbDownFPMaxCount.SelectedIndex = m_config.downFpNum - 1;

                chkSaveUnAuthorizedFPImg.Checked = m_config.IsUnAuthorizedFingerSave == 0 ? false : true;
                chkSaveAuthorizedFPImg.Checked = m_config.IsAuthorizedFingerSave == 0 ? false : true;
                txtFPSavePath.Text = m_config.FingerPath;

                cbbLFDLevel.SelectedIndex = m_config.LiveDetectLevel;

            }
            get { return m_config; }
        }

        public ucSetFPOption()
        {
            InitializeComponent();

            for (int i = 1; i <= 10; i++)
            {
                cbbFPRegCount.Items.Add(string.Format("{0} EA", i));
                cbbDownFPMaxCount.Items.Add(string.Format("{0} EA", i));
            }

            for (int j = 0; j <= 100; j++)
            {
                cbbCaptureQulity.Items.Add(j.ToString());
            }
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnSetFPRank.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_FINGER_ORDER);

            chkRegSameFP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_SIMILAR_FP);
            lblFPRegCount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FPCOUNT);
            lblTemplateFormat.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TEMPLATE_FORMAT);
            chkSaveAuthorizedFPImg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVE_AUTHORIZED_FP);
            chkSaveUnAuthorizedFPImg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVE_UNAUTHORIZED_FP);
            lblFPImgSavePath.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FINGERPRINT_PATH);
            chkFillMaxRegFP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILL_FINGER_EMPLOYE);
            lblDownFPMaxCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DOWN_FPNUM);
            chkFindUserFromFP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FINDUSERFROMFP);
            lblLFDLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LIVE_DETECT_LEVEL);

        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void btnSetFPRank_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(m_config.fingerOrder.Trim()) || m_config.fingerOrder.Length != 10) 
                m_config.fingerOrder = Global.DEF_FINGER_ORDER;
            string strPreFO = m_config.fingerOrder;

            SetFingerOrderFm dlg = new SetFingerOrderFm(m_config.fingerOrder);
            if (dlg.ShowDialog() == DialogResult.OK)
                m_config.fingerOrder = dlg.FingerOrder;

            if (m_config.fingerOrder.Length != 10) m_config.fingerOrder = Global.DEF_FINGER_ORDER;

            if (strPreFO != m_config.fingerOrder)
                UpdateConfigValue();
        }

        private void chkRegSameFP_CheckedChanged(object sender, EventArgs e)
        {
            m_config.regSameFp = chkRegSameFP.Checked ? 1 : 0;
            if (chkRegSameFP.Checked)
            {
                chkFindUserFromFP.Enabled = false;
                chkFindUserFromFP.Checked = false;
                m_config.InitFastSearch = false;

                m_config.FindUserByFP = chkFindUserFromFP.Checked == false ? 0 : 1;
            }
            else
            {
                chkFindUserFromFP.Enabled = true;
                chkFindUserFromFP.Checked = true;
                m_config.InitFastSearch = true;

                m_config.FindUserByFP = chkFindUserFromFP.Checked == false ? 0 : 1;
            }
            UpdateConfigValue();
        }

        private void chkFillMaxRegFP_CheckedChanged(object sender, EventArgs e)
        {
            m_config.fillFingerEmploye = chkFillMaxRegFP.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void cbbTemplateFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.TemplateFormat = cbbTemplateFormat.SelectedIndex;
            UpdateConfigValue();
        }

        private void cbbFPRegCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.regFpNum = cbbFPRegCount.SelectedIndex + 1;
            UpdateConfigValue();
        }

        private void cbbDownFPMaxCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.downFpNum = cbbDownFPMaxCount.SelectedIndex + 1;
            UpdateConfigValue();
        }

        private void chkFindUserFromFP_CheckedChanged(object sender, EventArgs e)
        {
            m_config.FindUserByFP = chkFindUserFromFP.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkSaveUnAuthorizedFPImg_CheckedChanged(object sender, EventArgs e)
        {
            m_config.IsUnAuthorizedFingerSave = chkSaveUnAuthorizedFPImg.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void chkSaveAuthorizedFPImg_CheckedChanged(object sender, EventArgs e)
        {
            m_config.IsAuthorizedFingerSave = chkSaveAuthorizedFPImg.Checked == false ? 0 : 1;
            UpdateConfigValue();
        }

        private void btnSetFPSavePath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fb = new FolderBrowserDialog();
            fb.SelectedPath = m_config.FingerPath;

            if (fb.ShowDialog(this) == DialogResult.OK)
            {
                txtFPSavePath.Text = fb.SelectedPath;
                m_config.FingerPath = fb.SelectedPath;
                UpdateConfigValue();
            }
            /*
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtFPSavePath.Text = ofd.FileName;
                m_config.FingerPath = ofd.FileName;
                UpdateConfigValue();
            }
            */
        }

        private void cbbLFDLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.LiveDetectLevel = cbbLFDLevel.SelectedIndex;
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.ServerConfig.FingerPrint.regSameFp != m_config.regSameFp || SystemConfig.ServerConfig.FingerPrint.fillFingerEmploye != m_config.fillFingerEmploye
                || SystemConfig.ServerConfig.FingerPrint.TemplateFormat != m_config.TemplateFormat
                || SystemConfig.ServerConfig.FingerPrint.regFpNum != m_config.regFpNum || SystemConfig.ServerConfig.FingerPrint.downFpNum != m_config.downFpNum
                || SystemConfig.ServerConfig.FingerPrint.IsAuthorizedFingerSave != m_config.IsAuthorizedFingerSave || SystemConfig.ServerConfig.FingerPrint.IsUnAuthorizedFingerSave != m_config.IsUnAuthorizedFingerSave
                || SystemConfig.ServerConfig.FingerPrint.FingerPath != m_config.FingerPath || SystemConfig.ServerConfig.FingerPrint.FindUserByFP != m_config.FindUserByFP
                || SystemConfig.ServerConfig.FingerPrint.fingerOrder != m_config.fingerOrder || SystemConfig.ServerConfig.FingerPrint.LiveDetectLevel != m_config.LiveDetectLevel)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void btnSetFPRank_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPRANK);
        }

        private void chkRegSameFP_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ALLOWSAMEFP);
        }

        private void chkFillMaxRegFP_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FILLMAXREGFP);
        }

        private void cbbTemplateFormat_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPTEMPLATEFORMAT);
        }

        private void cbbFPRegCount_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPREGCOUNT);
        }

        private void cbbDownFPMaxCount_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DOWNFPMAXCOUNT);
        }

        private void chkSaveUnAuthorizedFPImg_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SAVEUNAUTHFPIMG);
        }

        private void chkSaveAuthorizedFPImg_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SAVEAUTHFPIMG);
        }

        private void txtFPSavePath_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPIMGPATH);
        }

        private void cbbCaptureQulity_MouseEnter(object sender, EventArgs e)
        {
            //lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPRANK);
        }

        private void txtDeviceID_MouseEnter(object sender, EventArgs e)
        {
            //lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPRANK);
        }

        private void chkFindUserFromFP_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FINDUSERBYFP);
        }

        private void ucSetFPOption_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        


    }
}
