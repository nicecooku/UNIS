using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.employee.mobileKey
{
    public partial class MobileKeyMgrFm : BasicStyle3Fm
    {
        ucMobileKeyBatch m_batch;
        ucMobileKeyHistory m_history;

        public MobileKeyMgrFm()
        {
            InitializeComponent();

            m_batch = new ucMobileKeyBatch();
            customTabControl1.Items.Add(m_batch);
            m_history = new ucMobileKeyHistory();
            customTabControl1.Items.Add(m_history);
            customTabControl1.SelectedIndex = 0; // 초기탭
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_MANAGEMENT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MOBILEKEY_MANAGEMENT);

            tab_batch.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_BATCH);
            tab_history.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_ISSUE_HISTORY);

            m_batch.InitControlText();
            m_history.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();

            m_batch.InitFont(this.Font);
            m_history.InitFont(this.Font);
        }

        private void MobileKeyMgrFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_batch.Destroy();
            m_history.Destroy();
        }

    }
}
