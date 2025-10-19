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

namespace unis.presentation.view.menu.wiegand
{
    public partial class WiegandFormatFm : BasicStyle3Fm
    {
        ucWiegandOut wOut;
        ucWiegandIn wIn;

        public WiegandFormatFm()
        {
            InitializeComponent();

            Rectangle rc = Screen.GetWorkingArea(this);
            if (rc.Size.Width >= 1280)
                this.Size = new System.Drawing.Size(900, 790);

            wOut = new ucWiegandOut();
            wOut.Dock = DockStyle.Fill;
            wIn = new ucWiegandIn();
            wIn.Dock = DockStyle.Fill;

            customTabControl1.Items.Add(wOut);
            customTabControl1.Items.Add(wIn);
            customTabControl1.SelectedIndex = 0; // 초기탭
        }

        private void WiegandFormatFm_Load(object sender, EventArgs e)
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_WIEGAND);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_WIEGAND);

            wOut.InitData();
            wIn.InitData();

        }

        public override void InitControlText()
        {
            base.InitControlText();

            wOut.InitControlText();
            wIn.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();

            wOut.InitFont(this.Font);
            wIn.InitFont(this.Font);
        }

        private void WiegandFormatFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            wOut.Destroy();
            wIn.Destroy();
        }

        private void customTabControl1_onClickTab(int index, string name)
        {
            if (index == 0)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_WIEGAND_OUT);
            }
            else if (index == 1)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_WIEGAND_IN);
            }
        }




    }
}
