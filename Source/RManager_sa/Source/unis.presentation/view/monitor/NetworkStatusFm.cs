using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.monitor
{
    public partial class NetworkStatusFm : BasicStyleFm
    {
        private static List<Ping> pingers = new List<Ping>();
        private static int instances = 0;

        //private static object @lock = new object();

        private static int result = 0;
        private static int timeOut = 250;

        private static int ttl = 10;


        PingOptions m_po;
        byte[] m_data;

        /// <summary>
        /// 비동기 리스트 갱신을 위한 델리게이트
        /// </summary>
        public delegate void SetListDelegate();

        public NetworkStatusFm()
        {
            InitializeComponent();
        }

        private void NetworkStatusFm_Load(object sender, EventArgs e)
        {
            m_po = new PingOptions(ttl, true);
            System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
            m_data = enc.GetBytes("abcdefghijklmnopqrstuvwxyz0123456789");

            Ping p = new Ping();

            // 인증 서버
            PingReply pr = p.Send(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, timeOut, m_data, m_po);
            if (pr.Status == IPStatus.Success)
                lblServer.Text = string.Format("{0} ms", pr.RoundtripTime);
            else
                lblServer.Text = string.Format("{0}", pr.Status);
            // DB 서버
            pr = p.Send(SystemConfig.RemoteConfig.Connection.UDBServerIP, timeOut, m_data, m_po);
            if (pr.Status == IPStatus.Success)
                lblDBServer.Text = string.Format("{0} ms", pr.RoundtripTime);
            else
                lblDBServer.Text = string.Format("{0}", pr.Status);

            p.Dispose();

        }

        private void picRefresh_Click(object sender, EventArgs e)
        {
            SetListDelegate setEmpListDelegate = new SetListDelegate(NetworkMonitor);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(null, null);
        }

        private void NetworkMonitor()
        {
            Ping p = new Ping();

            // 인증 서버
            this.SafeInvoke(l => lblServer.Text = "Testing..");
            PingReply pr = p.Send(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, timeOut, m_data, m_po);
            if (pr.Status == IPStatus.Success)
                this.SafeInvoke(l => lblServer.Text = string.Format("{0} ms", pr.RoundtripTime));
            else
                this.SafeInvoke(l => lblServer.Text = string.Format("{0}", pr.Status));
            // DB 서버
            this.SafeInvoke(l => lblDBServer.Text = "Testing..");
            pr = p.Send(SystemConfig.RemoteConfig.Connection.UDBServerIP, timeOut, m_data, m_po);
            if (pr.Status == IPStatus.Success)
                this.SafeInvoke(l => lblDBServer.Text = string.Format("{0} ms", pr.RoundtripTime));
            else
                this.SafeInvoke(l => lblDBServer.Text = string.Format("{0}", pr.Status));

            p.Dispose();
        }

    }
}
