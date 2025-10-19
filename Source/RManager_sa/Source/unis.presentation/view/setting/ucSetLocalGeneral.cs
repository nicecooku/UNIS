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
    public partial class ucSetLocalGeneral : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private GeneralConfig m_config;
        public GeneralConfig Config
        {
            set
            {
                m_config = value;

                cbbLanguage.SelectedIndex = m_config.Language;
                txtFont.Text = string.Format("Name:{0}, Size:{1}, Bold:{2}, Color:{3}", m_config.FontName, m_config.FontSize, m_config.FontBold, m_config.FontColor);
                chkMapDisplayName.Checked = m_config.MapDisplayName;
                cbbRemoteCtrl.SelectedIndex = m_config.DoorRemoteCtrol;
                txtMonitorLstMaxCnt.Text = m_config.MonitorLstMaxCnt.ToString();
                txtSearchLstMaxCnt.Text = m_config.SearchLstMaxCnt.ToString();

                chkClientMonitor.Checked = m_config.ClientMonitor;
                chkTerminalMonitor.Checked = m_config.TerminalMonitor;
                chkMemSyncMonitor.Checked = m_config.SystemSyncMonitor;

                txtInitMonitorLstCount.Text = m_config.InitMonitorLstViewCnt.ToString();
                chkAutoUpdate.Checked = m_config.AutoUpdate == 0 ? false : true;
                if (chkAutoUpdate.Visible && chkAutoUpdate.Checked)
                {
                    grbAutoUpInfo.Visible = true;
//                    grbGeneral.Size = new Size(690, 258 + 100);
                    grbGeneral.Location = new Point(10, 10 + 100);
                    grbLimit.Location = new Point(10, 274 + 100);
                    grbMonitor.Location = new Point(10, 406 + 100);
                }
                else
                {
                    grbAutoUpInfo.Visible = false;
//                    grbGeneral.Size = new Size(690, 258);
                    grbGeneral.Location = new Point(10, 10);
                    grbLimit.Location = new Point(10, 274);
                    grbMonitor.Location = new Point(10, 406);
                }


                cbbFailLstColor.SelectedColor = Common.GetColor(m_config.AuthFailListColor);
                cbbNoAuthLstColor.SelectedColor = Common.GetColor(m_config.NoAuthUserListColor);

                //txtMainLogoPath.Text = m_config.MainLogoPath;
                cbbEncoding.Text = m_config.Encoding;

                chkMenuCollapsed.Checked = m_config.MenuCollapsed;
            }
            get { return m_config; }
        }

        private AutoUpdateConfig m_autoUpConfig;
        public AutoUpdateConfig AutoUpConfig
        {
            get { return m_autoUpConfig; }
            set
            {
                m_autoUpConfig = value;
                txtUpIpAddress.Text = value.UpdateAddress;
                txtUpList.Text = value.UpdateList;
                txtUpExeFile.Text = value.AfterExeFile;
            }
        }


        public ucSetLocalGeneral()
        {
            InitializeComponent();

            //cbbLanguage.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ENGLISH));
            //cbbLanguage.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_KOREAN));
            //cbbLanguage.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_JAPENESS));

            List<string> columns = MultiLanguage.GetColumnText();
            foreach (string item in columns)
            {
                cbbLanguage.Items.Add(item);
            }

            cbbEncoding.Items.Add(Encoding.Default.EncodingName);
            cbbEncoding.Items.Add(Encoding.ASCII.EncodingName);
            cbbEncoding.Items.Add(Encoding.UTF7.EncodingName);
            cbbEncoding.Items.Add(Encoding.UTF8.EncodingName);
            cbbEncoding.Items.Add(Encoding.UTF32.EncodingName);
            cbbEncoding.Items.Add(Encoding.Unicode.EncodingName);
            cbbEncoding.Items.Add(Encoding.BigEndianUnicode.EncodingName);
            //cbbEncoding.SelectedIndex = 0;


        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbGeneral.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_SET_BASIC);
            lblLanguage.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LANGUAGE);
            lblFont.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FONT);
            //btnSetFont.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SETTINGS);
            chkAutoUpdate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_UPDATE);
            lblEncoding.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ENCODING);
            chkMapDisplayName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAP_DISPLAYNAME);
            lblFailLstColor.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTHFAILLISTCOLOR);
            lblNoAuthLstColor.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NOAUTHUSERLISTCOLOR);
            chkMenuCollapsed.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MENU_COLLAPSED);

            lblInitMonitorLstCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INIT_MONITORLIST_COUNT);
            cbbRemoteCtrl.Items.Clear();
            cbbRemoteCtrl.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL0));
            cbbRemoteCtrl.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL1));
            cbbRemoteCtrl.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL2));

            grbLimit.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_RESTRICTION);
            lblRemoteCtrl.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_CTRL);
            lblMonitorLstMaxCnt.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MAX_MONITERING);
            lblSearchLstMaxCtn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MAX_SEARCH);

            grbMonitor.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MONITORING_ITEM);
            chkTerminalMonitor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MONITOR_TERMINAL);
            chkClientMonitor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MONITOR_CLIENT);
            chkMemSyncMonitor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MONITOR_SYSTEM_SYNC);

            //lblMainLogoPath.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAINLOGOPATH);
            //btnSetMainLogoPath.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SETTINGS);

            grbAutoUpInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPDATE_INFO);
            lblIpAddre.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPDATE_ADDRESS);
            lblUpdateList.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPDATE_LIST);
            lblExeFile.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPDATE_AFTEREXEFILE);


        }

        public void InitFont(Font font)
        {
            this.Font = font;
            grbGeneral.Font = font;
            grbLimit.Font = font;
            grbMonitor.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion


        #region Contents changed event
        private void cbbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.Language = cbbLanguage.SelectedIndex;
            UpdateConfigValue();
        }

        private void btnSetFont_Click(object sender, EventArgs e)
        {
            Font font = new Font(string.IsNullOrEmpty(SystemConfig.RemoteConfig.General.FontName) ? this.Font.Name : SystemConfig.RemoteConfig.General.FontName,
                SystemConfig.RemoteConfig.General.FontSize < 8 ? 8 : SystemConfig.RemoteConfig.General.FontSize,
                SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular);

            FontDialog fd = new FontDialog();
            fd.ShowColor = true;
            fd.Font = font;
            fd.Color = Color.FromName(SystemConfig.RemoteConfig.General.FontColor);

            //fd.Name = m_config.FontName;
            //fd.Size = m_config.FontSize;
            //fd.Color.Name = m_config.FontColor;
            //fd.Bold = m_config.FontBold;

            //fd.Color = Color.Black;
            fd.ShowApply = true;   // ColorDialog does not provide this option!!!
            if (fd.ShowDialog(this) != System.Windows.Forms.DialogResult.Cancel)
                ChangeFont(fd.Font, fd.Color);
        }

        //private void btnSetMainLogoPath_Click(object sender, EventArgs e)
        //{
        //    OpenFileDialog dlg = new OpenFileDialog();
        //    dlg.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|EMF-Plus (*.emf)|*.emf|EMF-Dual (*.emf)|*.emf|EMF (*.emf)|*.emf|PNG (*.png)|*.png|GIF (*.gif)|*.gif|TIFF (*.tif)|*.tif |All file(*.*)|*.*";
        //    dlg.FilterIndex = 2;

        //    if (dlg.ShowDialog(this) == DialogResult.OK)
        //    {
        //        txtMainLogoPath.Text = dlg.FileName;
        //        m_config.MainLogoPath = dlg.FileName;
        //        UpdateConfigValue();
        //    }
        //}
        //private void txtMainLogoPath_TextChanged(object sender, EventArgs e)
        //{
        //    m_config.MainLogoPath = txtMainLogoPath.Text;
        //    UpdateConfigValue();
        //}



        private void txtFont_Click(object sender, EventArgs e)
        {
            btnSetFont.PerformClick();
        }

        private void txtInitMonitorLstCount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtInitMonitorLstCount.Text))
            {
                m_config.InitMonitorLstViewCnt = Convert.ToInt32(txtInitMonitorLstCount.Text);
                UpdateConfigValue();
            }
        }

        private void chkMapDisplayName_CheckedChanged(object sender, EventArgs e)
        {
            m_config.MapDisplayName = chkMapDisplayName.Checked;
            UpdateConfigValue();
        }

        private void cbbRemoteCtrl_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.DoorRemoteCtrol = cbbRemoteCtrl.SelectedIndex;
            UpdateConfigValue();
        }

        private void chkAutoUpdate_CheckedChanged(object sender, EventArgs e)
        {
            m_config.AutoUpdate = chkAutoUpdate.Checked ? 1 : 0;
            if (chkAutoUpdate.Checked)
            {
                grbAutoUpInfo.Visible = true;
//                grbGeneral.Size = new Size(690, 258 + 100);
                grbGeneral.Location = new Point(10, 10 + 100);
                grbLimit.Location = new Point(10, 274 + 100);
                grbMonitor.Location = new Point(10, 406 + 100);
            }
            else
            {
                grbAutoUpInfo.Visible = false;
//                grbGeneral.Size = new Size(690, 258);
                grbGeneral.Location = new Point(10, 10);
                grbLimit.Location = new Point(10, 274);
                grbMonitor.Location = new Point(10, 406);
            }

            UpdateAutoUpConfigValue();
        }

        private void txtUpIpAddress_TextChanged(object sender, EventArgs e)
        {
            m_autoUpConfig.UpdateAddress = txtUpIpAddress.Text;
            UpdateAutoUpConfigValue();
        }

        private void txtUpList_TextChanged(object sender, EventArgs e)
        {
            m_autoUpConfig.UpdateList = txtUpList.Text;
            UpdateAutoUpConfigValue();
        }

        private void txtUpExeFile_TextChanged(object sender, EventArgs e)
        {
            m_autoUpConfig.AfterExeFile = txtUpExeFile.Text;
            UpdateAutoUpConfigValue();
        }

        private void txtMonitorLstMaxCnt_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMonitorLstMaxCnt.Text))
            {
                m_config.MonitorLstMaxCnt = 0;
                txtMonitorLstMaxCnt.Text = "0";
                UpdateConfigValue();
            }
            else
            {
                m_config.MonitorLstMaxCnt = Convert.ToInt32(txtMonitorLstMaxCnt.Text);
                UpdateConfigValue();
            }
        }

        private void txtSearchLstMaxCnt_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearchLstMaxCnt.Text))
            {
                m_config.SearchLstMaxCnt = 0;
                txtSearchLstMaxCnt.Text = "0";
                UpdateConfigValue();
            }
            else
            {
                m_config.SearchLstMaxCnt = Convert.ToInt32(txtSearchLstMaxCnt.Text);
                UpdateConfigValue();
            }
        }

        private void chkClientMonitor_CheckedChanged(object sender, EventArgs e)
        {
            m_config.ClientMonitor = chkClientMonitor.Checked;
            UpdateConfigValue();
        }

        private void chkTerminalMonitor_CheckedChanged(object sender, EventArgs e)
        {
            m_config.TerminalMonitor = chkTerminalMonitor.Checked;
            UpdateConfigValue();
        }

        private void chkMemSyncMonitor_CheckedChanged(object sender, EventArgs e)
        {
            m_config.SystemSyncMonitor = chkMemSyncMonitor.Checked;
            UpdateConfigValue();
        }

        private void ChangeFont(Font ft, Color color)
        {
            m_config.FontName = ft.Name;
            m_config.FontSize = ft.Size;
            m_config.FontColor = color.Name;
            m_config.FontBold = ft.Bold;


            txtFont.Text = string.Format("Name:{0}, Size:{1}, Bold:{2}, Color:{3}", m_config.FontName, m_config.FontSize, m_config.FontBold, m_config.FontColor);

            UpdateConfigValue();
        }

        private void cbbFailLstColor_ColorChanged(object sender, unis.controls.ColorChangeArgs e)
        {
            m_config.AuthFailListColor = string.Format("{0},{1},{2}", cbbFailLstColor.SelectedColor.R, cbbFailLstColor.SelectedColor.G, cbbFailLstColor.SelectedColor.B);
            UpdateConfigValue();
        }

        private void cbbNoAuthLstColor_ColorChanged(object sender, unis.controls.ColorChangeArgs e)
        {
            m_config.NoAuthUserListColor = string.Format("{0},{1},{2}", cbbNoAuthLstColor.SelectedColor.R, cbbNoAuthLstColor.SelectedColor.G, cbbNoAuthLstColor.SelectedColor.B);
            UpdateConfigValue();
        }

        private void cbbEncoding_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.Encoding = cbbEncoding.Text;
            UpdateConfigValue();
        }

        private void chkMenuCollapsed_CheckedChanged(object sender, EventArgs e)
        {
            m_config.MenuCollapsed = chkMenuCollapsed.Checked;
            UpdateConfigValue();
        }



        private void UpdateConfigValue()
        {
            if (SystemConfig.RemoteConfig.General.Language != m_config.Language
                || SystemConfig.RemoteConfig.General.FontName != m_config.FontName || SystemConfig.RemoteConfig.General.FontColor != m_config.FontColor
                || SystemConfig.RemoteConfig.General.FontSize != m_config.FontSize || SystemConfig.RemoteConfig.General.FontBold != m_config.FontBold
                || SystemConfig.RemoteConfig.General.MapDisplayName != m_config.MapDisplayName
                || SystemConfig.RemoteConfig.General.DoorRemoteCtrol != m_config.DoorRemoteCtrol || SystemConfig.RemoteConfig.General.MonitorLstMaxCnt != m_config.MonitorLstMaxCnt || SystemConfig.RemoteConfig.General.SearchLstMaxCnt != m_config.SearchLstMaxCnt
                || SystemConfig.RemoteConfig.General.TerminalMonitor != m_config.TerminalMonitor || SystemConfig.RemoteConfig.General.ClientMonitor != m_config.ClientMonitor || SystemConfig.RemoteConfig.General.SystemSyncMonitor != m_config.SystemSyncMonitor
                || SystemConfig.RemoteConfig.General.InitMonitorLstViewCnt != m_config.InitMonitorLstViewCnt || SystemConfig.RemoteConfig.General.Encoding != m_config.Encoding
                || SystemConfig.RemoteConfig.General.AuthFailListColor != m_config.AuthFailListColor || SystemConfig.RemoteConfig.General.NoAuthUserListColor != m_config.NoAuthUserListColor
                || SystemConfig.RemoteConfig.General.MainLogoPath != m_config.MainLogoPath || SystemConfig.RemoteConfig.General.AutoUpdate != m_config.AutoUpdate
                || SystemConfig.RemoteConfig.General.MenuCollapsed != m_config.MenuCollapsed
                )
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void UpdateAutoUpConfigValue()
        {
            if (SystemConfig.RemoteConfig.AutoUpdate.UpdateAddress != m_autoUpConfig.UpdateAddress || SystemConfig.RemoteConfig.AutoUpdate.UpdateList != m_autoUpConfig.UpdateAddress
                || SystemConfig.RemoteConfig.AutoUpdate.AfterExeFile != m_autoUpConfig.AfterExeFile
                )
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }
        #endregion

        #region Mouse enter event
        private void cbbLanguage_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_LANGUAGE);
        }

        private void txtFont_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FONT);
        }

        private void chkMapDisplayName_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAPDISPLAYNAME);
        }

        private void chkAutoUpdate_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTOUPDATE);
        }

        private void txtInitMonitorLstCount_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INITMONITORLSTCOUNT);
        }

        private void cbbFailLstColor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTHFAILLSTCOLOR);
        }

        private void cbbNoAuthLstColor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NOAUTHUSERLSTCOLOR);
        }

        private void cbbRemoteCtrl_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_REMOTECTRL);
        }

        private void txtMonitorLstMaxCnt_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MONITORLSTMAXCNT);
        }

        private void txtSearchLstMaxCnt_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SEARCHLSTMAXCNT);
        }

        private void chkClientMonitor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CLIENTMONITOR);
        }

        private void chkTerminalMonitor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_TERMINALMONITOR);
        }

        private void chkMemSyncMonitor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SYSTEMSYNCMONITOR);
        }

        private void txtMainLogoPath_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MAINLOGPIC);
        }

        private void cbbEncoding_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ENCODING);
        }

        private void chkMenuCollapsed_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MENUCOLLAPSED);
        }

        #endregion

        private void ucSetLocalGeneral_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

       

      
     





























    }
}
