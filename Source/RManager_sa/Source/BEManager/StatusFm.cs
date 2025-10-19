using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.presentation.view;

namespace BEManager
{
    public partial class StatusFm : BasicStyleFm
    {  
        /// <summary>
        /// 비동기 리스트 갱신을 위한 델리게이트
        /// </summary>
        public delegate void SetListDelegate();

        PingOptions m_po;
        byte[] m_data;

        private static int result = 0;

        /// <summary>
        /// timeout 발생 시간
        /// </summary>
        private static int TIMEOUT = 3000;

        private static int ttl = 10;

        public StatusFm()
        {
            InitializeComponent();

            lblVersion.Text = string.Format("Standard v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
        }

        private void StatusFm_Load(object sender, EventArgs e)
        {
            if (SystemConfig.isUDBSvrConnected && SystemConfig.isSvrConnected)
            {
                this.picDB.BackgroundImage = global::BEManager.Properties.Resources.icon_green_light;
                this.picServer.BackgroundImage = global::BEManager.Properties.Resources.icon_green_light;
            }
            else
            {
                if (!SystemConfig.isUDBSvrConnected )
                {
                    this.picDB.BackgroundImage = global::BEManager.Properties.Resources.icon_red_light;
                }
                else if ( !SystemConfig.isSvrConnected)
                {
                    this.picServer.BackgroundImage = global::BEManager.Properties.Resources.icon_red_light;
                }
            }
        }

        private void btnPing_Click(object sender, EventArgs e)
        {
            //SetListDelegate setEmpListDelegate = new SetListDelegate(NetworkMonitor);
            //IAsyncResult aResult = setEmpListDelegate.BeginInvoke(null, null);

            m_po = new PingOptions(ttl, true);
            System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
            m_data = enc.GetBytes("abcdefghijklmnopqrstuvwxyz0123456789");

            Ping p = new Ping();

            // 인증 서버
            PingReply pr = p.Send(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, TIMEOUT, m_data, m_po);
            if (pr.Status == IPStatus.Success)
                txtServer.Text = string.Format("{0} ms", pr.RoundtripTime);
            else
                txtServer.Text = string.Format("{0}", pr.Status);
            // DB 서버
            pr = p.Send(SystemConfig.RemoteConfig.Connection.UDBServerIP, TIMEOUT, m_data, m_po);
            if (pr.Status == IPStatus.Success)
                txtUDBServer.Text = string.Format("{0} ms", pr.RoundtripTime);
            else
                txtUDBServer.Text = string.Format("{0}", pr.Status);

            p.Dispose();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (SystemConfig.isUDBSvrConnected && SystemConfig.isSvrConnected)
            {
                this.picDB.BackgroundImage = global::BEManager.Properties.Resources.icon_green_light;
                this.picServer.BackgroundImage = global::BEManager.Properties.Resources.icon_green_light;
            }
            else
            {
                if (!SystemConfig.isUDBSvrConnected)
                {
                    this.picDB.BackgroundImage = global::BEManager.Properties.Resources.icon_red_light;
                }
                else if (!SystemConfig.isSvrConnected)
                {
                    this.picServer.BackgroundImage = global::BEManager.Properties.Resources.icon_red_light;
                }
            }
        }

        //private void NetworkMonitor()
        //{
        //    Ping p = new Ping();

        //    // 인증 서버
        //    this.SafeInvoke(l => txtServer.Text = "Testing..");
        //    PingReply pr = p.Send(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, timeOut, m_data, m_po);
        //    if (pr.Status == IPStatus.Success)
        //        this.SafeInvoke(l => txtServer.Text = string.Format("{0} ms", pr.RoundtripTime));
        //    else
        //        this.SafeInvoke(l => txtServer.Text = string.Format("{0}", pr.Status));
        //    // DB 서버
        //    this.SafeInvoke(l => txtUDBServer.Text = "Testing..");
        //    pr = p.Send(SystemConfig.RemoteConfig.Connection.UDBServerIP, timeOut, m_data, m_po);
        //    if (pr.Status == IPStatus.Success)
        //        this.SafeInvoke(l => txtUDBServer.Text = string.Format("{0} ms", pr.RoundtripTime));
        //    else
        //        this.SafeInvoke(l => txtUDBServer.Text = string.Format("{0}", pr.Status));

        //    p.Dispose();
        //}
    }
}
