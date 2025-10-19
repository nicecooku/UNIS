using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.setting
{
    public partial class ucSetPicturePopup : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private PicturePopupConfig m_config;
        public PicturePopupConfig Config
        {
            set
            {
                m_config = value;

                txtMaxCount.Text = m_config.MaxPopup.ToString();
                txtWndSize.Text = m_config.PopupSize.ToString();
                txtCloseTime.Text = m_config.CloseTime.ToString();
                chkRegPictureMain.Checked = m_config.RegPictureMain;
                chkTopMost.Checked = m_config.TopMost;
                chkAutoPosition.Checked = m_config.AutoPostion; SetEnablePos(chkAutoPosition.Checked);
                txtPosX.Text = m_config.PosX.ToString();
                txtPosY.Text = m_config.PosY.ToString();
                chkOnlySuccess.Checked = m_config.OnlySuccess;

                if (!string.IsNullOrEmpty(m_config.TerminalList))
                {
                    string[] strArr = m_config.TerminalList.Split(',');
                    for (int i = 0; i < strArr.Length; i++)
                    {
                        int idx = GetListViewItemIndex(Convert.ToInt32(strArr[i]));
                        if (idx >= 0)
                            lsvTerminalList.Items[idx].Checked = true;
                    }

                }

            }
            get { return m_config; }
        }

        public ucSetPicturePopup()
        {
            InitializeComponent();
        }

        private void ucSetPicturePopup_Load(object sender, EventArgs e)
        {
            //SystemConfig.TerminalInfo.Sort();
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                ListViewItem lvi = new ListViewItem();
                lvi.SubItems.Add(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lvi.SubItems.Add(t.Name);
                lsvTerminalList.Items.Add(lvi);
            }

        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblMaxCount.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MAX_POPUP);
            lblWndSize.Text = MultiLanguage.GetText(MultiLanUnique.TDS_POPUPSIZE);
            lblCloseTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_POPUPTIME);
            grbTerminalList.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);
            chkRegPictureMain.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REGPICTUREINMAIN);
            chkTopMost.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TOPMOST);
            chkAutoPosition.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_POSITION);
            grbPopLocation.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_POPUP_LOCATION);
            lblPosX.Text = MultiLanguage.GetText(MultiLanUnique.TDC_POS_X);
            lblPosY.Text = MultiLanguage.GetText(MultiLanUnique.TDC_POS_Y);
            chkOnlySuccess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ONLYSUCCESSPOPUP);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALNAME);

        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        { }
        #endregion

        private int GetListViewItemIndex(int tid)
        {
            int nCount = lsvTerminalList.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (lsvTerminalList.Items[i].SubItems[1].Text == tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'))
                    return i;
            }

            return -1;
        }

        private void txtMaxCount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMaxCount.Text))
            {
                m_config.MaxPopup = Convert.ToInt32(txtMaxCount.Text);
                if (m_config.MaxPopup < 0)
                {
                    m_config.MaxPopup = 0;
                    txtMaxCount.Text = m_config.MaxPopup.ToString();
                }
                if (m_config.MaxPopup > 50)
                {
                    m_config.MaxPopup = 50;
                    txtMaxCount.Text = m_config.MaxPopup.ToString();
                }
                UpdateConfigValue();
            }
        }

        private void txtWndSize_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtWndSize.Text))
            {
                m_config.PopupSize = Convert.ToInt32(txtWndSize.Text);
                if (m_config.PopupSize < 0)
                {
                    m_config.PopupSize = 0;
                    txtWndSize.Text = m_config.PopupSize.ToString();
                }
                if (m_config.PopupSize > 2)
                {
                    m_config.PopupSize = 2;
                    txtWndSize.Text = m_config.PopupSize.ToString();
                }
                UpdateConfigValue();
            }
        }

        private void txtCloseTime_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCloseTime.Text))
            {
                m_config.CloseTime = Convert.ToInt32(txtCloseTime.Text);
                if (m_config.CloseTime < 0)
                {
                    m_config.CloseTime = 0;
                    txtCloseTime.Text = m_config.CloseTime.ToString();
                }
                if (m_config.CloseTime > 500)
                {
                    m_config.CloseTime = 500;
                    txtCloseTime.Text = m_config.CloseTime.ToString();
                }
                UpdateConfigValue();
            }
        }

        private void chkRegPictureMain_CheckedChanged(object sender, EventArgs e)
        {
            m_config.RegPictureMain = chkRegPictureMain.Checked;
            UpdateConfigValue();
        }

        private void chkTopMost_CheckedChanged(object sender, EventArgs e)
        {
            m_config.TopMost = chkTopMost.Checked;
            UpdateConfigValue();
        }


        private void chkAutoPosition_CheckedChanged(object sender, EventArgs e)
        {
            m_config.AutoPostion = chkAutoPosition.Checked;
            SetEnablePos(chkAutoPosition.Checked);
         
            UpdateConfigValue();
        }

        private void SetEnablePos(bool isEnable)
        {
            txtPosX.Enabled = !isEnable;
            txtPosY.Enabled = !isEnable;
        }

        private void txtPosX_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPosX.Text))
            {
                m_config.PosX = Convert.ToInt32(txtPosX.Text);
                UpdateConfigValue();
            }
        }

        private void txtPosY_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPosY.Text))
            {
                m_config.PosY = Convert.ToInt32(txtPosY.Text);
                UpdateConfigValue();
            }
        }

        private void lsvTerminalList_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            string str = string.Empty;

            int nCount = lsvTerminalList.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (lsvTerminalList.Items[i].Checked)
                {
                    if (string.IsNullOrEmpty(str))
                        str = lsvTerminalList.Items[i].SubItems[1].Text;
                    else
                        str += "," + lsvTerminalList.Items[i].SubItems[1].Text;
                }
            }
            if (m_config != null)
            {
                m_config.TerminalList = str;
                UpdateConfigValue();
            }
        }

        private void chkOnlySuccess_CheckedChanged(object sender, EventArgs e)
        {
            m_config.OnlySuccess = chkOnlySuccess.Checked;
            UpdateConfigValue();
        }


        private void UpdateConfigValue()
        {
            if (SystemConfig.RemoteConfig.PicturePopup.MaxPopup != m_config.MaxPopup || SystemConfig.RemoteConfig.PicturePopup.PopupSize != m_config.PopupSize
                || SystemConfig.RemoteConfig.PicturePopup.CloseTime != m_config.CloseTime 
                || SystemConfig.RemoteConfig.PicturePopup.RegPictureMain != m_config.RegPictureMain || SystemConfig.RemoteConfig.PicturePopup.TopMost != m_config.TopMost
                || SystemConfig.RemoteConfig.PicturePopup.AutoPostion != m_config.AutoPostion || SystemConfig.RemoteConfig.PicturePopup.PosX != m_config.PosX || SystemConfig.RemoteConfig.PicturePopup.PosY != m_config.PosY
                || SystemConfig.RemoteConfig.PicturePopup.TerminalList != m_config.TerminalList || SystemConfig.RemoteConfig.PicturePopup.OnlySuccess != m_config.OnlySuccess)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void txtMaxCount_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAXPOPUP);
        }

        private void txtWndSize_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPSIZE);
        }

        private void txtCloseTime_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPDELAYTIME);
        }

        private void chkRegPictureMain_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_REGPICTUREMAIN);
        }

        private void chkTopMost_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPTOPMOST);
        }

        private void chkAutoPosition_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPAUTOLOCATION);
        }

        private void txtPosX_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPXPOS);
        }

        private void txtPosY_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPYPOS);
        }

        private void lsvTerminalList_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_POPUPTERMINAL);
        }

        private void ucSetPicturePopup_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

       
 

      






    }
}
