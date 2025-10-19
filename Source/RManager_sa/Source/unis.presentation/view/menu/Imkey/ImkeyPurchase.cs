using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

//using SHDocVw;
using System.Threading;

namespace unis.presentation.view.menu
{
    public partial class ImkeyPurchase : Form
    {
       // string m_sitecode;
        string m_adminID;
        string m_adminPW;
        public ImkeyPurchase(string id, string pw)
        {
            InitializeComponent();

         //   m_sitecode = sitecode;
            m_adminID = id;
            m_adminPW = pw;
        }

        private void ImkeyPurchase_Load(object sender, EventArgs e)
        {
#if false
            //string strURL = "http://test.mobilekeyservice.com/web/enduser/login.do";
            //string strURL2 = "http://test.mobilekeyservice.com/web/com/index.do";

            //string striExplorePath = System.Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\Internet Explorer\\iexplore.exe";
            //System.Diagnostics.Process p = new System.Diagnostics.Process();
            //p.StartInfo.FileName = striExplorePath;
            //p.StartInfo.Arguments = strURL;
            //p.StartInfo.CreateNoWindow = true;
            //p.Start();

            //Thread.Sleep(2000);

            //SHDocVw.WebBrowser wb = FindIE(strURL2);

            //if(wb != null)
            //{
            //    string strPostData = string.Format("j_username={0}&j_password={1}", m_adminID, m_adminPW);
            //    byte[] postData = Encoding.UTF8.GetBytes(strPostData);
            //    wb.Navigate(strURL, null, postData,"Content-Type: application/x-www-form-urlencoded");
            //}

            InternetExplorer IEControl = new InternetExplorer();
            IWebBrowserApp IE = (IWebBrowserApp)IEControl;
            IE.Visible = true;

            string strURL = "http://test.mobilekeyservice.com/web/enduser/login.do";
            string strPostData = string.Format("j_username={0}&j_password={1}", m_adminID, m_adminPW);
            byte[] postData = Encoding.Default.GetBytes(strPostData);
            IE.Navigate(strURL, null, null, postData, "Content-Type: application/x-www-form-urlencoded");


#else
            string strURL = "http://test.mobilekeyservice.com/web/enduser/login.do";
            //string strURL = "http://192.168.1.35:8080/web/enduser/regForm.do";
            //string strPostData = string.Format("sitecode={0}&email={1}&passwd={2}", m_sitecode, m_adminID, m_adminPW);
            //string strPostData = string.Format("sitecode={0}", m_sitecode);
            string strPostData = string.Format("j_username={0}&j_password={1}", m_adminID, m_adminPW);
            byte[] postData = Encoding.Default.GetBytes(strPostData);
            webBrowser1.Navigate(strURL, null, postData, "Content-Type: application/x-www-form-urlencoded");
#endif
        }

        //static SHDocVw.WebBrowser FindIE(string url)
        //{
        //    Uri uri = new Uri(url);
        //    var shellWindows = new SHDocVw.ShellWindows();
        //    foreach(SHDocVw.WebBrowser wb in shellWindows)
        //    {                
        //        if(!string.IsNullOrEmpty(wb.LocationURL))
        //        {
        //            Uri wbUri = new Uri(wb.LocationURL);
        //            if(wbUri.Equals(uri))
        //            {
        //                return wb;
        //            }
        //        }
        //    }
        //    return null;
        //}
    }
}
