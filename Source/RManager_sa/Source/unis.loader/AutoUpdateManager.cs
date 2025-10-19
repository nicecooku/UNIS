using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Windows.Forms;
using unis.common.converter;
using System.Threading;
using unis.common;
using unis.datamodel;

namespace unis.loader
{
    internal class AutoUpdateManager
    {
        private string UPDATE_SERVER_URL = "http://127.0.0.1/";
        private string UPDATE_FILE_URL = null; // "filelist.txt";
        private string PROCESS_NAME = null; //"Remote Manager.exe";

        private WebClient m_updateServerObject;       // 업데이트 서버 
        //private Uri m_updateServerURL;                   // 업데이트 서버 주소
        private Uri m_updateFileURL;                       // 업데이트 정보가 포함된 파일 주소
        private Stream m_stream;                           // 스트림
        private bool m_isUpdateList = false;

        private AutoResetEvent autoReset = new AutoResetEvent(false);

        public AutoUpdateManager()
        {

            //ReadINIFile();            
            UPDATE_SERVER_URL = SystemConfig.RemoteConfig.AutoUpdate.UpdateAddress;
            UPDATE_FILE_URL = SystemConfig.RemoteConfig.AutoUpdate.UpdateList;
            PROCESS_NAME = SystemConfig.RemoteConfig.AutoUpdate.AfterExeFile;

            // 초기화
            m_updateServerObject = new WebClient();
            //서버연결 성공 이벤트
            m_updateServerObject.OpenReadCompleted += new OpenReadCompletedEventHandler(m_updateServerObject_OpenReadCompleted);

            //m_updateServerURL = new Uri(UPDATE_SERVER_URL);
            m_updateFileURL = new Uri(UPDATE_SERVER_URL + UPDATE_FILE_URL);

        }

        private void ReadINIFile()
        {
            try
            {
                FileStream fs = new FileStream(Application.StartupPath + @"\config\SmartAutoUpdater.ini", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                UPDATE_SERVER_URL = sr.ReadLine();
                UPDATE_FILE_URL = sr.ReadLine();
                PROCESS_NAME = sr.ReadLine();

                sr.Close();
                fs.Close();
            }
            catch
            {
                MessageBox.Show("Failed to read a INI file!");
            }
        }

        public bool CheckUpdateList()
        {
            ConnectToUpdateServer();
            autoReset.WaitOne(5000);

            // 업데이트 서버를 해제한다.
            if (m_updateServerObject != null)
                m_updateServerObject.Dispose();
            if (m_stream != null)
                m_stream.Close();

            return m_isUpdateList;
        }

        /// <summary>
        /// 업데이트 서버와 연결을 시도한다.
        /// </summary>
        private void ConnectToUpdateServer()
        {
            try
            {
                m_updateServerObject.OpenReadAsync(m_updateFileURL);
            }
            catch
            {
                MessageBox.Show("Please check yout network connection is reachable.");
            }
        }

        /// <summary>
        /// 비동기적으로 업데이트 서버로부터 스트림을 읽어오는 작업의 완료 이벤트를 처리한다.        
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void m_updateServerObject_OpenReadCompleted(object sender, OpenReadCompletedEventArgs e)
        {
            try
            {
                // 읽어온 스트림을 체크한다.
                m_stream = e.Result;

                // 업데이트 정보를 확인한다.
                if (m_stream != null)
                    CheckUpdateInfo();

            }
            catch
            {
                MessageBox.Show("Failed to connect the update server.");

                m_isUpdateList = false;
                autoReset.Set();
                //Application.Exit();
            }
        }

        /// <summary>
        /// 서버로부터 업데이트 정보를 확인한다.
        /// </summary>
        private void CheckUpdateInfo()
        {
            try
            {

                UpdateList previousUpList = new UpdateList();
                previousUpList = XmlManager.XMLDeserialize(string.Format(@"{0}\update log\LastUpdateList.txt", Global.StartupPath), typeof(UpdateList)) as UpdateList;

                UpdateList serverUpList = new UpdateList();
                serverUpList = XmlManager.XMLDeserialize(m_stream, typeof(UpdateList)) as UpdateList;

                //StreamReader sr = new StreamReader(m_stream);
                //m_downloadFileList = new List<string>();

                //// 모든 스트림을 읽는다.
                //while (!sr.EndOfStream)
                //{
                //    string serverUpdateFileName = sr.ReadLine().Trim();
                //    Uri updateFileURL = new Uri(UPDATE_SERVER_URL + serverUpdateFileName);

                //    WebRequest webReq = WebRequest.Create(updateFileURL);
                //    WebResponse webRep = webReq.GetResponse();
                //    webRep.Close();

                //    m_downloadFileList.Add(serverUpdateFileName);
                //    //m_downloadFileList.Add(sr.ReadLine().Trim());
                //}

                //sr.Close();

                if (serverUpList == null || !serverUpList.IsUsed || serverUpList.Contents == null)
                {
                    // 업데이트 안함
                    m_isUpdateList = false;
                    return;
                }

                if ((previousUpList == null || previousUpList.Contents == null || previousUpList.Contents.Length < 0) && serverUpList.IsUsed && serverUpList.Contents != null)
                {
                    // 기존 업데이트 이력이 없고 서버 업데이트할 항목이 있다면
                    m_isUpdateList = true;
                    return;
                }

                foreach (Contents sitem in serverUpList.Contents)
                {
                    foreach (Contents pitem in previousUpList.Contents)
                    {
                        if (sitem.FileName == pitem.FileName)
                        {
                            if (Convert.ToDateTime(sitem.UpdateDateTime) > Convert.ToDateTime(pitem.UpdateDateTime)
                                || Convert.ToInt32(sitem.Version.Replace(".", "")) > Convert.ToInt32(pitem.Version.Replace(".", "")))
                            {
                                m_isUpdateList = true;
                                return;
                            }
                        }
                    }
                }


            }
            catch
            {
                MessageBox.Show("Failed to check the update information.");
                m_isUpdateList = false;
                return;
            }
            finally
            {
                autoReset.Set();
            }

        }

    }
}
