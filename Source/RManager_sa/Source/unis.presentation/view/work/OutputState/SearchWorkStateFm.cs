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

namespace unis.presentation.view.work
{
    public partial class SearchWorkStateFm : BasicStyle3Fm
    {
        ucOutputStateInOut m_inout;
        ucOutputStateLate m_late;
        ucOutputStateLack m_lack;
        ucOutputStateAbsent m_absent;

        public SearchWorkStateFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));


            m_inout = new ucOutputStateInOut();
            m_inout.Dock = DockStyle.Fill;
            tabMain.Items.Add(m_inout);

            m_late = new ucOutputStateLate();
            m_late.Dock = DockStyle.Fill;
            tabMain.Items.Add(m_late);

            m_lack = new ucOutputStateLack();
            m_lack.Dock = DockStyle.Fill;
            tabMain.Items.Add(m_lack);

            m_absent = new ucOutputStateAbsent();
            m_absent.Dock = DockStyle.Fill;
            tabMain.Items.Add(m_absent);

            tabMain.SelectedIndex = 0; //초기값
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_WORK_OUTPUT_STATE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_OUTWORKSTATE);

            tab_inout.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_STATE_INOUT);
            tab_late.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_STATE_LATE);
            tab_lack.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_STATE_LACK);
            tab_absent.TabButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_STATE_ABSENT);

            m_inout.InitControlText();
            m_late.InitControlText();
            m_lack.InitControlText();
            m_absent.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();

            tabMain.Font = Font;

            m_inout.InitFont(Font);
            m_late.InitFont(Font);
            m_lack.InitFont(Font);
            m_absent.InitFont(Font);
        }

        

    }
}
