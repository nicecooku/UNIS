using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace unis.presentation.control
{
    public partial class TrackControl : UserControl
    {
        public delegate void DoubleClickDelegate(int tid);
        public event DoubleClickDelegate onDoubleClick;

        public int TID { get; set; }

        public TrackControl(int nResult)
        {
            InitializeComponent();

            //m_isSuccess = bResult;

            switch (nResult)
            {
                case 0: this.BackColor = Color.ForestGreen; break;
                case 32: this.BackColor = Color.DarkOrange; break; // Softpassback
                case 33: this.BackColor = Color.IndianRed; break; // Duress
                default: this.BackColor = Color.ForestGreen; break;
            }
        }

        public string EventTime
        {
            get { return lblEventTime.Text; }
            set { lblEventTime.Text = value; }
        }
        public string Zone
        {
            get { return lblZone.Text; }
            set { lblZone.Text = value; }
        }
        public string Terminal
        {
            get { return lblTerminal.Text; }
            set { lblTerminal.Text = value; }
        }


        public void SetInfo(string evTime, string zoneinfo, string tinfo)
        {
            lblEventTime.Text = evTime;
            lblZone.Text = string.Format("(Z) {0}", zoneinfo);
            lblTerminal.Text = string.Format("(T) {0}", tinfo);

            //this.Width = lblEventTime.Width + 6;
        }

        private void TrackControl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (onDoubleClick != null)
                onDoubleClick(TID);
        }


    }
}
