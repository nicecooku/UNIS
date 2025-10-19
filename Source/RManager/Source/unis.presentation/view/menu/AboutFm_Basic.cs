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

namespace unis.presentation.view.menu
{
    public partial class AboutFm_Basic : BasicStyleFm
    {
        public AboutFm_Basic()
        {
            InitializeComponent();
        }

        private void AboutFm_Load(object sender, EventArgs e)
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDM_PROGRAM_INFO);

            lblProductVer.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REMOTEMANAGER);
            lblClientVer.Text = Global.Version;
            lblServerVer.Text = Global.ServerVersion;
            lblUDBVer.Text = Global.UDBVersion;
            lblUCBioBSPVer.Text = Global.UCBioBSPVersion;
        }


        public override void InitControlText()
        {
            base.InitControlText();


        }

    }
}
