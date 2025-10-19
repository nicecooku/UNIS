using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.presentation.view;

namespace BEManager
{
    public partial class EnvironmentFm : BasicStyleFm
    {
        public EnvironmentFm()
        {
            InitializeComponent();
        }

        private void EnvironmentFm_Load(object sender, EventArgs e)
        {
            txtUDBIP.Text = string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UDBServerIP) ? "127.0.0.1" : SystemConfig.RemoteConfig.Connection.UDBServerIP;
            txtUDBPort.Text = SystemConfig.RemoteConfig.Connection.UDBServerPort.ToString();
            txtServerIP.Text = string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP) ? "127.0.0.1" : SystemConfig.RemoteConfig.Connection.UNIS_ServerIP;
            txtServerPort.Text = SystemConfig.RemoteConfig.Connection.UNIS_ServerPort.ToString();


            // 일단 고정
            SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile = @"cert\avobiometric.cer";
            SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile_PFX = @"cert\avobiometric.loc.pfx";
            SystemConfig.RemoteConfig.Other.Avigilon.CertificateFilePwd = "4E5965D32D28662A96415AFB662804DE";
            SystemConfig.RemoteConfig.Other.Avigilon.UseSSL = true;
            //

            expando_avigilon.Visible = true;
            txtWebAddress.Text = SystemConfig.RemoteConfig.Other.Avigilon.Address;
            txtWebPort.Text = SystemConfig.RemoteConfig.Other.Avigilon.Port.ToString();
            txtWebCertFile.Text = SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile_PFX;

            byte[] tmpArr = new byte[65];
            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, SystemConfig.RemoteConfig.Other.Avigilon.CertificateFilePwd);
            string decCertPwd = Common.GetString(tmpArr);
            txtWebCertPwd.Text = decCertPwd;
            chkUseSSL.Checked = SystemConfig.RemoteConfig.Other.Avigilon.UseSSL;


        }

        private void btnCertFind_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "PFX Cert File|*.pfx";
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtWebCertFile.Text = dlg.FileName;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            SystemConfig.RemoteConfig.Connection.UDBServerIP = txtUDBIP.Text;
            SystemConfig.RemoteConfig.Connection.UDBServerPort = Convert.ToInt32(txtUDBPort.Text);
            SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = txtServerIP.Text;
            SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = Convert.ToInt32(txtServerPort.Text);


            //SystemConfig.RemoteConfig.Other.Avigilon = new AvigilonConfig();
            SystemConfig.RemoteConfig.Other.Avigilon.Address = txtWebAddress.Text;
            SystemConfig.RemoteConfig.Other.Avigilon.Port = Convert.ToInt32(txtWebPort.Text);
            //SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile = txtWebCertFile.Text;
            SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile_PFX = txtWebCertFile.Text;
            // 인증서 비번 암호화      
            byte[] tmpArr = new byte[65];
            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, txtWebCertPwd.Text);
            string encPwd = Common.GetString(tmpArr);
            //SystemConfig.RemoteConfig.Other.Avigilon.CertificateFilePwd = txtWebCertPwd.Text;
            SystemConfig.RemoteConfig.Other.Avigilon.CertificateFilePwd = encPwd;
            SystemConfig.RemoteConfig.Other.Avigilon.UseSSL = chkUseSSL.Checked;


            XmlManager.XMLSerialize(string.Format(@"{0}\config\BEManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }




    }
}
