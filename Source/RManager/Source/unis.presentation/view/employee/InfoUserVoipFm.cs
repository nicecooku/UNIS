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

namespace unis.presentation.view.employee
{
    public partial class InfoUserVoipFm : BasicStyle3Fm
    {
        public UserVoipInfo VoipInfo { get; set; }

        public delegate void UpdateDelegate(UserVoipInfo voip);
        public event UpdateDelegate onUpdate;

        public InfoUserVoipFm()
        {
            InitializeComponent();

            //InitControlText();
        }

        private void InfoUserVoipFm_Load(object sender, EventArgs e)
        {
            GetVoipData();
        }


        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_VOIP_CONFIG);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_VOIP);
                       
            chkUsed.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_USE);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            //	GetDlgItem(IDC_FR_VOIPINFO).Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_INFORMATION));
            grbPermission.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_PERMISSION);
            chkDoorOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_DOOROPEN);
            chkAutoAnswer.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_AUTOANSWER);
            grbSipAddr1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_SIPADDR1);
            grbSIpAddr2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_SIPADDR2);
            lblRingCount1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_RINGCOUNT);
            lblRingCount2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VOIP_RINGCOUNT);

            cbbSIpAddr1.Items.Add("sip.unioncomm.co.kr:9060");
            cbbSIpAddr2.Items.Add("sip.unioncomm.co.kr:9060");


            //20150717 UI 변경
            grbSIpAddr2.Hide();            
            txtLoginId2.Hide();
            cbbSIpAddr2.Hide();
            lblRingCount2.Hide();
            nudRingCount2.Hide();

            nudRingCount1.Hide();
            cbbSIpAddr1.Hide();
            lblRingCount1.Hide();
            grbSipAddr1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PHONE);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        void GetVoipData()
        {
            if (VoipInfo != null)
            {
                if (VoipInfo.Voipused != 0)
                    chkUsed.Checked = true;
                if (VoipInfo.Dooropen != 0)
                    chkDoorOpen.Checked = true;
                if (VoipInfo.Autoanswer != 0)
                    chkAutoAnswer.Checked = true;
                txtLoginID1.Text = VoipInfo.Loginid1;
                txtLoginId2.Text = VoipInfo.Loginid2;
                cbbSIpAddr1.Text = VoipInfo.Sipaddr1;
                cbbSIpAddr2.Text = VoipInfo.Sipaddr2;
                nudRingCount1.Value = VoipInfo.Ringcount1;
                nudRingCount2.Value = VoipInfo.Ringcount2;
            }
            else
            { 
                chkUsed.Checked = false; 
            }
            chkUsed_CheckedChanged(this, new EventArgs());            
        }
        void SaveVoipData()
        {
            if (VoipInfo == null) VoipInfo = new UserVoipInfo();

            VoipInfo.Voipused = chkUsed.Checked ? 1 : 0;
            VoipInfo.Dooropen = chkDoorOpen.Checked ? 1 : 0;
            VoipInfo.Autoanswer = chkAutoAnswer.Checked ? 1 : 0;
            VoipInfo.Loginid1 = txtLoginID1.Text;
            VoipInfo.Loginid2 = txtLoginId2.Text;
            VoipInfo.Sipaddr1 = cbbSIpAddr1.Text;
            VoipInfo.Sipaddr2 = cbbSIpAddr2.Text;
            VoipInfo.EnableMeta1 = 1;
            VoipInfo.EnableMeta2 = 2;
            VoipInfo.Ringcount1 = (int)nudRingCount1.Value;
            VoipInfo.Ringcount2 = (int)nudRingCount2.Value;

            if (onUpdate != null)
                onUpdate(VoipInfo);
        }

        void CheckID(int nType, string sID)
        {
            // TODO: Add your control notification handler code here
            /*
	        string	strTemp;
	        int	dwServiceType;
	        string	strAddress, strServerName, strObject;
	        INTERNET_PORT	nPort;
        	
	        if(nType == 0)
		       strAddress=cbbSIpAddr1.Text;
	        else
		       strAddress = cbbSIpAddr2.Text;

            Uri parseUri=new Uri("http://" + strAddress);

	        if(!AfxParseURL("http://" + strAddress, dwServiceType, strServerName, strObject, nPort) || dwServiceType != INTERNET_SERVICE_HTTP)
	        {
		        GetDlgItem(IDC_ST_MESSAGE).Text = "Fail to Parse URL.!!!");
		        return;
	        }
            
            
        	
	        HINTERNET hOpen = NULL, hConnect = NULL, hRequest = NULL;
	        hOpen = InternetOpen(NULL, INTERNET_OPEN_TYPE_PRECONFIG, NULL, NULL, 0);
	        if(hOpen == NULL)
	        {
		        GetDlgItem(IDC_ST_MESSAGE).Text = "Fail to Open Internet.!!!");
		        return ;
	        }

	        hConnect = InternetConnect( hOpen, strServerName, INTERNET_DEFAULT_HTTP_PORT, NULL, NULL, INTERNET_SERVICE_HTTP, 0, 0);
	        if(hConnect == NULL)
	        {
		        InternetCloseHandle(hOpen);
		        GetDlgItem(IDC_ST_MESSAGE).Text = "Fail to Connect Internet.!!!");
		        return ;
	        }
        	
	        strObject += "duplicate.asp";
	        strTemp.Format("?id=%s&pw=1111", sID);
	        strObject += strTemp;

	        DWORD dwFlags = INTERNET_FLAG_RELOAD | INTERNET_FLAG_NO_CACHE_WRITE | INTERNET_FLAG_NO_COOKIES;

	        DWORD Size;
	        char buf[10000];
	        char buf2[10000] = {0,};
	        DWORD dwRead;
	        hRequest = HttpOpenRequest(hConnect, "GET", strObject, NULL, NULL, NULL, 0, 0);
	        HttpSendRequest(hRequest, NULL, 0, NULL, 0);
	        do
	        {
		        InternetQueryDataAvailable(hRequest, &Size, 0, 0);
		        InternetReadFile(hRequest, buf, Size, &dwRead);
		        buf[dwRead] = 0;
		        strcat(buf2,buf);
	        }while(dwRead != 0);

	        InternetCloseHandle(hRequest);
	        InternetCloseHandle(hConnect);
	        InternetCloseHandle(hOpen);	
           

	        if(strcmp(buf2, "1111") == 0)
	        {
		        lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_AVAILABLE);
	        }
	        else
	        {
		        lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOT_AVAILABLE);
	        }
             * 
             *  */

            Uri myUri = new Uri("http://server:8080/func2/SubFunc2?query=somevalue");

            // Get host part (host name or address and port). Returns "server:8080".
            string hostpart = myUri.Authority;

            // Get path and query string parts. Returns "/func2/SubFunc2?query=somevalue".
            string pathpart = myUri.PathAndQuery;

            // Get path components. Trailing separators. Returns { "/", "func2/", "sunFunc2" }.
            string[] pathsegments = myUri.Segments;

            // Get query string. Returns "?query=somevalue".
            string querystring = myUri.Query;



        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            SaveVoipData();
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkUsed_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUsed.Checked)
            {
                grbPermission.Enabled = true;
                grbSipAddr1.Enabled = true;
                grbSIpAddr2.Enabled = true;
            }
            else
            {
                grbPermission.Enabled = false;
                grbSipAddr1.Enabled = false;
                grbSIpAddr2.Enabled = false;
            }
        }







    }
}
