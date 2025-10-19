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

namespace unis.presentation.view.monitor
{
    public partial class ShowACUWebBrowserFm : BasicStyle3Fm
    {
        private bool m_canBack;
        private bool m_canForward;

        public string Uri { get; set; }


        public ShowACUWebBrowserFm()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
        }
        
        private void ShowACUWebBrowserFm_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Uri)) return;
            
            txtUri.Text = Uri;
            webBrowser1.Navigate(Uri);
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ACU_WEBBROWSER);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACU_WEBBROWSER);
        }

        public override void InitFont()
        {
            base.InitFont();
        }
        
 

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoBack) webBrowser1.GoBack();
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoForward) webBrowser1.GoForward();
        }

        private void txtUri_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                webBrowser1.Navigate(txtUri.Text);
            }
        }

        private void webBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            txtUri.Text = webBrowser1.Url.AbsoluteUri;

            if (webBrowser1.CanGoBack)
            {
                this.btnBack.ButtonDown = global::unis.presentation.Properties.Resources.web_left;
                this.btnBack.ButtonEnter = global::unis.presentation.Properties.Resources.web_left;
                this.btnBack.ButtonLeave = global::unis.presentation.Properties.Resources.web_left;
                this.btnBack.Image = global::unis.presentation.Properties.Resources.web_left;
                this.btnBack.Enabled = true;
            }
            else
            {
                this.btnBack.ButtonDown = global::unis.presentation.Properties.Resources.web_left_dis;
                this.btnBack.ButtonEnter = global::unis.presentation.Properties.Resources.web_left_dis;
                this.btnBack.ButtonLeave = global::unis.presentation.Properties.Resources.web_left_dis;
                this.btnBack.Image = global::unis.presentation.Properties.Resources.web_left_dis;
                this.btnBack.Enabled = false;
            }

            if (webBrowser1.CanGoForward)
            {
                this.btnForward.ButtonDown = global::unis.presentation.Properties.Resources.web_right;
                this.btnForward.ButtonEnter = global::unis.presentation.Properties.Resources.web_right;
                this.btnForward.ButtonLeave = global::unis.presentation.Properties.Resources.web_right;
                this.btnForward.Image = global::unis.presentation.Properties.Resources.web_right;
                this.btnForward.Enabled = true;
            }
            else
            {
                this.btnForward.ButtonDown = global::unis.presentation.Properties.Resources.web_right_dis;
                this.btnForward.ButtonEnter = global::unis.presentation.Properties.Resources.web_right_dis;
                this.btnForward.ButtonLeave = global::unis.presentation.Properties.Resources.web_right_dis;
                this.btnForward.Image = global::unis.presentation.Properties.Resources.web_right_dis;
                this.btnForward.Enabled = false;
            }

        }

    }
}
