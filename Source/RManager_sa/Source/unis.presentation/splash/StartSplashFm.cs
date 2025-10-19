using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace unis.presentation.splash
{
    public partial class StartSplashFm : Form, ISplash
    {
        private bool m_close;

        public StartSplashFm()
        {
            InitializeComponent();

            this.Opacity = .00;
            timer.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            //waitbar.BeginWait();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            //waitbar.EndWait();
        }

        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();

            base.OnClosed(e);
        }


        #region ISplashForm 멤버

        public void SetStatusInfo(string newStatusInfo)
        {
            lblMessage.Text = newStatusInfo;
            //waitbar.Properties.Text = NewStatusInfo;
        }

        public void SplashClose()
        {
            m_close = true;
        }

        public new void Show()
        {
            this.Visible= true;
        }

        public new void Hide()
        {
            this.Visible = false;
        }

        #endregion

        private void timer_Tick(object sender, EventArgs e)
        {
            if (!m_close)
            {
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.1;
                }
            }
            else
            {
                //this.TopMost = false;
                if (this.Opacity > 0)
                {
                    this.Opacity -= 0.2;
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void timerMsgDot_Tick(object sender, EventArgs e)
        {
            lblMessage.Text = lblMessage.Text + ".";
        }  
    }
}
