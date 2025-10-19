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
    public partial class ucTerminalMCPOption_System : UserControl, IBasicStyle
    {
        public MCP_SystemOptions m_option;

        public ucTerminalMCPOption_System()
        {
            InitializeComponent();


        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //grbFPLevel.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_FR_FPLEVEL);
            chkForceArm.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_FORCEARM);
            chkTimeSync.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_TIMESYNC);
            chkEndOfLineReg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_RESISTORS);
            chkInsideOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_INSIDEOPENLOG);
            lblTerminalID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            lblLineTestTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_LINETESTTIME);
            chkServerPassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SERVER_PASSBACK);
            lblAuthMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHENTICATION_MODE);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            cbbAuthMode.Items.Clear();
            cbbAuthMode.Items.Add("NS");
            cbbAuthMode.Items.Add("SN");
            cbbAuthMode.Items.Add("NO");
            cbbAuthMode.Items.Add("SO");




        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void UpdateTab()
        {
            chkForceArm.Checked = m_option.ForceArm == 0 ? false : true;
            chkEndOfLineReg.Checked = m_option.zoneEOL == 0 ? false : true;
            chkTimeSync.Checked = m_option.time_sync == 0 ? false : true;
            chkInsideOpen.Checked = m_option.insoplog == 0 ? false : true;
            chkServerPassback.Checked = m_option.passbackmode == 0 ? false : true;
            txtTerminalID.Text = m_option.term_id.ToString();
            cbbAuthMode.SelectedIndex = m_option.connectmode;
            txtLineTestTime.Text = m_option.LineTestTime.ToString();

            chkDoorInterlocking.Checked = m_option.doorInterlocking == 0 ? false : true;

            //m_tabCtrl.m_tab7->m_forceArm = m_appConfig.sysOpt.ForceArm;
            //m_tabCtrl.m_tab7->m_timeSync = m_appConfig.sysOpt.time_sync;
            //m_tabCtrl.m_tab7->m_zoneReg = m_appConfig.sysOpt.zoneEOL;
            //m_tabCtrl.m_tab7->m_insoplog = m_appConfig.sysOpt.insoplog;
            //m_tabCtrl.m_tab7->m_tid = m_appConfig.sysOpt.term_id;
            //m_tabCtrl.m_tab7->m_lineTime = m_appConfig.sysOpt.LineTestTime;
            //m_tabCtrl.m_tab7->m_ConnectMode = m_appConfig.sysOpt.connectmode;
            //m_tabCtrl.m_tab7->m_serverPassback = m_appConfig.sysOpt.passbackmode;
        }

        public MCP_SystemOptions GetValue()
        {
            //MCP_SystemOptions sysOption = new MCP_SystemOptions(); // 2015.01.19 이재우 수정. sysOption.ForceArm 만 설정 후 return하여 다른 값 초기화됨.

            m_option.ForceArm = chkForceArm.Checked ? (byte)1 : (byte)0;
            m_option.zoneEOL = chkEndOfLineReg.Checked ? (byte)1 : (byte)0;
            m_option.time_sync = chkTimeSync.Checked ? (byte)1 : (byte)0;
            m_option.insoplog = chkInsideOpen.Checked ? (byte)1 : (byte)0;
            m_option.passbackmode = chkServerPassback.Checked ? (byte)1 : (byte)0;
            m_option.term_id = int.Parse(txtTerminalID.Text);
            m_option.connectmode = (byte)cbbAuthMode.SelectedIndex;
            m_option.LineTestTime = (byte)int.Parse(txtLineTestTime.Text);

            m_option.doorInterlocking = chkDoorInterlocking.Checked ? (byte)1 : (byte)0; 

            return m_option;
        }

    }
}
