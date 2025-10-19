using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.menu
{
    public partial class SearchLogDataFm : BasicStyle3Fm
    {
        #region Win32

        //const int AW_HIDE = 0X10000;
        //const int AW_ACTIVATE = 0X20000;
        ////const int AW_HOR_POSITIVE = 0X1;
        ////const int AW_HOR_NEGATIVE = 0X2;
        //const int AW_HOR_POSITIVE = 0X10;
        //const int AW_HOR_NEGATIVE = 0X10;
        //const int AW_SLIDE = 0X40000;
        //const int AW_BLEND = 0X80000;

        //[DllImport("user32.dll", CharSet = CharSet.Auto)]
        //private static extern int AnimateWindow
        //(IntPtr hwand, int dwTime, int dwFlags);

        #endregion

        #region Variables

        //private bool _UseSlideAnimation;

        #endregion

        ucLogAuthResult m_logAccess = null;
        ucLogAuditServer m_logAuditServer = null;
        ucLogAuditTerminal m_logAuditTerminal = null;
        ucLogAdminLogon m_logAdminLogon = null;
        ucLogTerminalEvent m_logEvent = null;
        ucLogTempRecord m_logTempRecord = null;
        ucLogTerminalCmd m_logTerminalCmd = null;

        public SearchLogDataFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
            //_UseSlideAnimation = true;// useSlideAnimation;

            // 인증기록 조회
            m_logAccess = new ucLogAuthResult();
            m_logAccess.onTabLock += m_logAccess_onTabLock;
            m_logAccess.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logAccess);
            
            // 서버 작업 내역 조회
            m_logAuditServer = new ucLogAuditServer();
            m_logAuditServer.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logAuditServer);

            // 단말기 작업 내역 조회
            m_logAuditTerminal = new ucLogAuditTerminal();
            m_logAuditTerminal.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logAuditTerminal);

            // 관리자 로그온 기록 조회
            m_logAdminLogon = new ucLogAdminLogon();
            m_logAdminLogon.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logAdminLogon);

            // 이벤트 로그 조회
            m_logEvent = new ucLogTerminalEvent();
            m_logEvent.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logEvent);

            // 임시 디비 조회
            m_logTempRecord = new ucLogTempRecord();
            m_logTempRecord.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logTempRecord);

            // 단말기 명령 조회
            m_logTerminalCmd = new ucLogTerminalCmd();
            m_logTerminalCmd.onTabLock += m_logAccess_onTabLock;
            m_logTerminalCmd.Dock = DockStyle.Fill;
            customTabControl1.Items.Add(m_logTerminalCmd);
            
            //this.PointToScreen(Global.ParentDlgPoint);
            //Global.ParentDlgPoint = this.Location;
            //Global.ParentDlgSize = this.Size;

            //InitControlText();
        }

        public void SelectTabIndex(int idx)
        {
            customTabControl1.SelectedIndex = idx;
            
        }

        void m_logAccess_onTabLock(bool isLock)
        {
            this.SafeInvoke(s => customTabControl1.Enabled = !isLock);
        }

        /// <summary>
        /// Raises the <see cref="E:System.Windows.Forms.Form.Load"/> event.
        /// </summary>
        /// <param name="e">An <see cref="T:System.EventArgs"/> that contains the event data.</param>
        //protected override void OnLoad(EventArgs e)
        //{
        //    base.OnLoad(e);
        //    AnimateWindow(this.Handle, 300, AW_ACTIVATE | (_UseSlideAnimation ? AW_HOR_POSITIVE | AW_SLIDE : AW_BLEND));
        //}

        /// <summary>
        /// Raises the <see cref="E:System.Windows.Forms.Form.Closing"/> event.
        /// </summary>
        /// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs"/> that contains the event data.</param>
        //protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        //{
        //    base.OnClosing(e);
        //    if (e.Cancel == false)
        //    {
        //        AnimateWindow(this.Handle, 200, AW_HIDE | (_UseSlideAnimation ? AW_HOR_NEGATIVE | AW_SLIDE : AW_BLEND));
        //    }
        //}

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_SEARCH);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUTHRESULT);

            tab_authResult.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG);
            tab_auditServer.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITSERVER);
            tab_auditTerminal.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL);
            tab_adminLogon.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CLIENTLOG);
            tab_terminalEvent.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_MAP_EVENT_LOG);
            tab_tempRecord.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TEMP_RECORD);
            tab_terminalCmd.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TERMINAL_COMMAND);

            //tab_access1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG);
            //tab_auditServer1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITSERVER);
            //tab_auditTerminal1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL);
            //tab_adminLogon1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CLIENTLOG);
            //tab_event1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAP_EVENT_LOG);
            //tab_tempRecord1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TEMP_RECORD);
            //tab_terminalCmd1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TERMINAL_COMMAND);

            m_logAccess.InitControlText();
            m_logAuditServer.InitControlText();
            m_logAuditTerminal.InitControlText();
            m_logAdminLogon.InitControlText();
            m_logEvent.InitControlText();
            m_logTempRecord.InitControlText();
            m_logTerminalCmd.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();
            m_logAccess.InitFont(base.Font);
            m_logAuditServer.InitFont(base.Font);
            m_logAuditTerminal.InitFont(base.Font);
            m_logAdminLogon.InitFont(base.Font);
            m_logEvent.InitFont(base.Font);
            m_logTempRecord.InitFont(base.Font);
            m_logTerminalCmd.InitFont(base.Font);
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (tabControl1.SelectedIndex == 0)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUTHRESULT);
        //    }
        //    else if (tabControl1.SelectedIndex == 1)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUDITSERVER);
        //    }
        //    else if (tabControl1.SelectedIndex == 2)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUDITTERMINAL);
        //    }
        //    else if (tabControl1.SelectedIndex == 3)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_ADMINLOGON);
        //    }
        //    else if (tabControl1.SelectedIndex == 4)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_TERMINALEVENT);
        //    }
        //    else if (tabControl1.SelectedIndex == 5)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_TEMPRECORD);
        //    }
        //    else if (tabControl1.SelectedIndex == 6)
        //    {
        //        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_TERMINACMD);
        //    }
        //}

        private void customTabControl1_onClickTab(int index, string name)
        {
            if (index == 0)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUTHRESULT);
            }
            else if (index == 1)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUDITSERVER);
            }
            else if (index == 2)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_AUDITTERMINAL);
            }
            else if (index == 3)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_ADMINLOGON);
            }
            else if (index == 4)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_TERMINALEVENT);
            }
            else if (index == 5)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_TEMPRECORD);
            }
            else if (index == 6)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_TERMINACMD);
            }
        }
        private void SearchLogDataFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

        private void SearchLogDataFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SearchLogDataFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_logAccess.Destroy();
            m_logTerminalCmd.Destroy();
            m_logTempRecord.Destroy();
            m_logAuditServer.Destroy();
            m_logAuditTerminal.Destroy();
            m_logAdminLogon.Destroy();
            m_logEvent.Destroy();
        }

    }
}
