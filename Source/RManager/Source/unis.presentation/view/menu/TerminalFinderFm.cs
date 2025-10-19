using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class TerminalFinderFm : BasicStyleFm
    {
        private UDPSocketClient client;

        public TerminalFinderFm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            /*
            lsvTerminal.Items.Clear();

            client = new UDPSocketClient(txtServerIP.Text);

            client.OnConnect += new UDPSocketClient.OnConnectEventHandler(client_OnConnect);
            client.OnSend += new UDPSocketClient.OnSendEventHandler(client_OnSend);
            client.OnReceive += new UDPSocketClient.OnReceiveEventHandler(client_OnReceive);
            client.OnDisconnect += new UDPSocketClient.OnDisconnectEventHandler(client_OnDisconnect);

            string sendData = "Content";// txtContent.Text;
            client.StartClient(sendData);
            */


        }

        private void btnApply_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void client_OnDisconnect(UDPSocketClient sender)
        {
            UpdateUIListBoxInfo("Disconnected");
        }
        
        private void client_OnReceive(string receiveData)
        {
            string content = string.Format("receiveData : {0}", receiveData);
            UpdateUIListBoxInfo(content);
            UpdateUIListBoxInfo("");
        }

        private void client_OnSend(UDPSocketClient sender, int bytesSent)
        {
            string content = string.Format("Sent {0} bytes to server.", bytesSent);
            UpdateUIListBoxInfo(content);
        }
        
        private void client_OnConnect(UDPSocketClient sender, bool connected)
        {
            if (connected)
            {
                UpdateUIListBoxInfo("Connection Accepted.....");
            }
        }

        public void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (client.Connected)
            //    client.Close();

            //Application.Exit();
        }

        private void UpdateUIListBoxInfo(string content)
        {

            //if (listBox1.InvokeRequired)

            //{

            //    listBox1.BeginInvoke(new MethodInvoker(delegate

            //    {

            //        listBox1.Items.Add(content);

            //    }));

            //}

            //else

            //    listBox1.Items.Add(content);

        }






    }
}
