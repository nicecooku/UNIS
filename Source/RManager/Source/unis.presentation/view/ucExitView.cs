using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;

namespace unis.presentation.view
{
    public partial class ucExitView : UserControl, IBasicStyle
    {
        public delegate void ExitHandler();
        public event ExitHandler onExit;

        public ucExitView()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //MultiLanguage.GetText(MultiLanUnique.TDS_MSG_CONFIRM_EXIT
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        public void SetMsg()
        {
            //TimeSpan ts=  DateTime.Now - Global.StartupTime;
            //lblExitMsg.Text = string.Format("Total running time: {0}days {1}hours {2}minutes {3}seconds", ts.Days, ts.Hours, ts.Minutes, ts.Seconds);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (onExit != null)
                onExit();
        }

        private void ucExitView_Resize(object sender, EventArgs e)
        {
            btnExit.Location = new Point((this.Width / 2) - (btnExit.Width / 2), (this.Height / 2) - (btnExit.Height / 2));
        }
    }
}
