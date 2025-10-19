using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.Diagnostics;

namespace SmartAutoUpdater
{
    public partial class UpdateFm : Form
    {
        private string UPDATE_SERVER_URL = "http://127.0.0.1/";
        private string UPDATE_FILE_URL = null; // "filelist.txt";
        private string PROCESS_NAME = null; //"Remote Manager.exe";

        RManager m_remoteConfig;

        private List<string> m_downloadFileList;         // 서버로부터 다운로드 받을 파일들
        private WebClient m_updateServerObject;       // 업데이트 서버 
        private Uri m_updateServerURL;                   // 업데이트 서버 주소
        private Uri m_updateFileURL;                       // 업데이트 정보가 포함된 파일 주소
        private Stream m_stream;                           // 스트림
        private DirectoryInfo m_programDirectory;       // 프로그램 디렉토리        
        private int m_nDownloadFileIndex = 0;           // 다운로드 파일 인덱스
        private UpdateList m_lastUpList;              // 마지막 업데이트 목록
        private bool m_bCanceld = false;

        public UpdateFm()
        {
            InitializeComponent();

            //ReadINIFile();
            GetLocalConfig();

            // 초기화
            m_updateServerObject = new WebClient();
            //서버연결 성공 이벤트
            m_updateServerObject.OpenReadCompleted += new OpenReadCompletedEventHandler(m_updateServerObject_OpenReadCompleted);
            //다운로드 프로그래스바 값 변경 이벤트
            m_updateServerObject.DownloadProgressChanged += new DownloadProgressChangedEventHandler(m_updateServerObject_DownloadProgressChanged);
            //파일 다운로드 완료
            m_updateServerObject.DownloadFileCompleted += new AsyncCompletedEventHandler(m_updateServerObject_DownloadFileCompleted);

            m_updateServerURL = new Uri(UPDATE_SERVER_URL);
            m_updateFileURL = new Uri(UPDATE_SERVER_URL + UPDATE_FILE_URL);

            // 프로그램 설치 경로에 다운로드
            m_programDirectory = new DirectoryInfo(Application.StartupPath);

            TotalDownloadProgressBar.Value = 0;
            PartialDownloadProgressBar.Value = 0;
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

        private void GetLocalConfig()
        {
            //MessageBox.Show("loader 1");
            if (File.Exists(string.Format(@"{0}\config\RManager.xml", Application.StartupPath)))
                m_remoteConfig = XmlManager.XMLDeserialize(string.Format(@"{0}\config\RManager.xml", Application.StartupPath), typeof(RManager)) as RManager;

            if (m_remoteConfig == null)
                m_remoteConfig = new RManager();

           
            // 업데이트 정보
            if (m_remoteConfig.AutoUpdate == null)
            {
                m_remoteConfig.AutoUpdate = new AutoUpdateConfig();
                m_remoteConfig.AutoUpdate.UpdateAddress = "http://127.0.0.1/";
                m_remoteConfig.AutoUpdate.UpdateList = "UnisUpdateList.txt";
                m_remoteConfig.AutoUpdate.AfterExeFile = "UNIS_RManager.exe";
            }

            UPDATE_SERVER_URL = m_remoteConfig.AutoUpdate.UpdateAddress;
            UPDATE_FILE_URL = m_remoteConfig.AutoUpdate.UpdateList;
            PROCESS_NAME = m_remoteConfig.AutoUpdate.AfterExeFile;
     
        }



        /// <summary>
        /// 업데이트 서버와 연결을 시도한다.
        /// </summary>
        private void ConnectToUpdateServer()
        {
            try
            {
                SetStatus(0);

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

                Application.Exit();
            }
        }

        /// <summary>
        /// 서버로부터 업데이트 정보를 확인한다.
        /// </summary>
        private void CheckUpdateInfo()
        {
            try
            {
                m_lastUpList = new UpdateList();
                m_lastUpList = XmlManager.XMLDeserialize(string.Format(@"{0}\update log\LastUpdateList.txt", Application.StartupPath), typeof(UpdateList)) as UpdateList;
            }
            catch
            {
                m_lastUpList = null;
            }
            try
            {
                SetStatus(1);
             
                UpdateList serverUpList = new UpdateList();
                serverUpList = XmlManager.XMLDeserialize(m_stream, typeof(UpdateList)) as UpdateList;


                m_downloadFileList = new List<string>();

                if (m_lastUpList == null || m_lastUpList.Contents == null || m_lastUpList.Contents.Count < 1)
                {
                    // 마지막 업데이트 정보 추가
                    if (m_lastUpList == null)
                        m_lastUpList = new UpdateList();
                    if (m_lastUpList.Contents == null)
                        m_lastUpList.Contents = new List<Contents>();

                    m_lastUpList.Contents = serverUpList.Contents;

                    foreach (Contents sitem in serverUpList.Contents)
                    {
                        string serverUpdateFileName = sitem.FileName.Trim();
                        Uri updateFileURL = new Uri(UPDATE_SERVER_URL + serverUpdateFileName);

                        WebRequest webReq = WebRequest.Create(updateFileURL);
                        WebResponse webRep = webReq.GetResponse();
                        webRep.Close();

                        m_downloadFileList.Add(serverUpdateFileName);
                        //m_downloadFileList.Add(sr.ReadLine().Trim());
                    }
                }
                else
                {
                    bool isExistContents = false;
                    foreach (Contents sitem in serverUpList.Contents)
                    {
                        isExistContents = false;
                        foreach (Contents pitem in m_lastUpList.Contents)
                        {
                            if (sitem.FileName == pitem.FileName)
                            {
                                isExistContents = true;

                                if (Convert.ToDateTime(sitem.UpdateDateTime) > Convert.ToDateTime(pitem.UpdateDateTime)
                                    || Convert.ToInt32(sitem.Version.Replace(".", "")) > Convert.ToInt32(pitem.Version.Replace(".", "")))
                                {
                                    // 마지막 업데이트 정보 수정
                                    pitem.FileName = sitem.FileName;
                                    pitem.Version = sitem.Version;
                                    pitem.UpdateDateTime = sitem.UpdateDateTime;
                                    //


                                    string serverUpdateFileName = sitem.FileName.Trim();
                                    Uri updateFileURL = new Uri(UPDATE_SERVER_URL + serverUpdateFileName);

                                    WebRequest webReq = WebRequest.Create(updateFileURL);
                                    WebResponse webRep = webReq.GetResponse();
                                    webRep.Close();

                                    m_downloadFileList.Add(serverUpdateFileName);
                                    //m_downloadFileList.Add(sr.ReadLine().Trim());
                                }
                            }
                        }

                        if (!isExistContents) // 기존 업데이트 목록에 존재하지 않는다면
                        {// 파일 업데이트

                            // 마지막 업데이트 정보에 업데이트 항목 추가
                            Contents contents = new Contents();
                            contents.FileName = sitem.FileName;
                            contents.Version = sitem.Version;
                            contents.UpdateDateTime = sitem.UpdateDateTime;
                            m_lastUpList.Contents.Add(contents);
                            //


                            string serverUpdateFileName = sitem.FileName.Trim();
                            Uri updateFileURL = new Uri(UPDATE_SERVER_URL + serverUpdateFileName);

                            WebRequest webReq = WebRequest.Create(updateFileURL);
                            WebResponse webRep = webReq.GetResponse();
                            webRep.Close();

                            m_downloadFileList.Add(serverUpdateFileName);
                        }
                    }
                }





                /*
                StreamReader sr = new StreamReader(m_stream);
                m_downloadFileList = new List<string>();

                // 모든 스트림을 읽는다.
                while (!sr.EndOfStream)
                {
                    string serverUpdateFileName = sr.ReadLine().Trim();
                    Uri updateFileURL = new Uri(UPDATE_SERVER_URL + serverUpdateFileName);

                    WebRequest webReq = WebRequest.Create(updateFileURL);
                    WebResponse webRep = webReq.GetResponse();
                    webRep.Close();

                    m_downloadFileList.Add(serverUpdateFileName);
                    //m_downloadFileList.Add(sr.ReadLine().Trim());
                }

                sr.Close();
                */

                DownloadUpdateFile();
            }
            catch
            {
                MessageBox.Show("Failed to check the update information.");

                Application.Exit();
            }
        }

        /// <summary>
        /// 업데이트 파일들을 다운로드 받는다.
        /// </summary>
        private void DownloadUpdateFile()
        {
            try
            {
                SetStatus(2);

                TotalDownloadProgressBar.Step = (int)(100 / m_downloadFileList.Count);

                Uri updateFileURL = new Uri(UPDATE_SERVER_URL + m_downloadFileList[m_nDownloadFileIndex]);

                m_updateServerObject.DownloadFileAsync(updateFileURL, m_programDirectory + "\\" + Path.GetFileName(m_downloadFileList[m_nDownloadFileIndex]));

                LbFileName.Text = "File name: " + Path.GetFileName(m_downloadFileList[m_nDownloadFileIndex]);
                LbStatus.Text = "Overall: " + (m_nDownloadFileIndex + 1).ToString() + "/" +
                    m_downloadFileList.Count;
            }
            catch
            {
                MessageBox.Show("Failed to download the files.");
                Application.Exit();
            }
        }

        /// <summary>
        /// 프로그램의 다운로드 진행 상황을 프로그레스 바에 업데이트 한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void m_updateServerObject_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            try
            {
                PartialDownloadProgressBar.Value = e.ProgressPercentage;
                LbFileTransfer.Text = "Downloading: " + e.BytesReceived.ToString() + " bytes /" +
                    e.TotalBytesToReceive.ToString() + " bytes";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// 파일 전송을 완료하였다면..
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void m_updateServerObject_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (!e.Cancelled)
            {
                m_nDownloadFileIndex++;

                if (m_nDownloadFileIndex < m_downloadFileList.Count)
                {
                    TotalDownloadProgressBar.PerformStep();

                    PartialDownloadProgressBar.Value = 0;

                    Uri updateFileURL = new Uri(UPDATE_SERVER_URL + m_downloadFileList[m_nDownloadFileIndex]);

                    LbFileName.Text = "File name: " + Path.GetFileName(m_downloadFileList[m_nDownloadFileIndex]);
                    LbStatus.Text = "Overall: " + (m_nDownloadFileIndex + 1).ToString() + "/" +
                        m_downloadFileList.Count;

                    //m_updateServerObject.DownloadFileAsync(updateFileURL, m_programDirectory + "\\" + Path.GetFileName(m_downloadFileList[m_nDownloadFileIndex]));
                    m_updateServerObject.DownloadFileAsync(updateFileURL, m_programDirectory + "\\" + m_downloadFileList[m_nDownloadFileIndex].Replace("/UnisUpdateFile/", ""));
                }
                else
                {
                    //TotalDownloadProgressBar.PerformStep();
                    TotalDownloadProgressBar.Value = TotalDownloadProgressBar.Maximum;
                    LbStatus.Text = "Overall: " + m_nDownloadFileIndex.ToString() + "/" +
                        m_downloadFileList.Count;

                    SetStatus(3);
                    BtnCancel.Visible = false;
                    BtnExit.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show("Failed to update completely.");

                m_bCanceld = true;
                BtnExit.Enabled = true;
            }
        }

        // 로그 파일을 생성한다.
        private string GenerateLogFile()
        {
            FileStream fs = null;
            try
            {
                DirectoryInfo dinfo = Directory.CreateDirectory(string.Format(@"{0}\update log", m_programDirectory)); //by cider
                dinfo.CreateSubdirectory("logs");                

                fs = new FileStream(string.Format(@"{0}\update log\logs\UpdateLog_{1}.txt", m_programDirectory, DateTime.Now.ToString(@"yyyy-MM-dd HHmmss")), FileMode.OpenOrCreate, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine("Update info:");
                sw.WriteLine("Update date: {0}", DateTime.Today.ToLongDateString());
                sw.WriteLine("Update files:");

                for (int i = 0; i < m_downloadFileList.Count; i++)
                    sw.WriteLine("{0}", m_downloadFileList[i]);

                sw.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create the log file.");

                return null;
            }

            return fs.Name;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            ConnectToUpdateServer();
        }

        /// <summary>
        /// 폼이 닫히기 전에 이벤트를 처리한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Exit();
        }

        /// <summary>
        /// 진행 상황에 따라 업데이트 표시
        /// </summary>
        /// <param name="option">0: 연결, 1: 버전 확인, 2: 다운로드, 3: 완료</param>
        private void SetStatus(int option)
        {
            switch (option)
            {
                case 0:
                    LbConnecting.Enabled = true;
                    LbChecking.Enabled = false;
                    LbDownloading.Enabled = false;
                    LbComplete.Enabled = false;
                    break;
                case 1:
                    LbConnecting.Enabled = false;
                    LbChecking.Enabled = true;
                    LbDownloading.Enabled = false;
                    LbComplete.Enabled = false;
                    break;
                case 2:
                    LbConnecting.Enabled = false;
                    LbChecking.Enabled = false;
                    LbDownloading.Enabled = true;
                    LbComplete.Enabled = false;
                    break;
                default:
                    LbConnecting.Enabled = false;
                    LbChecking.Enabled = false;
                    LbDownloading.Enabled = false;
                    LbComplete.Enabled = true;
                    BtnExit.Text = "Finish";
                    break;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            m_updateServerObject.CancelAsync();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Exit()
        {
            // 업데이트 서버로부터 데이터를 읽어오던 스트림을 닫는다.
            if (m_stream != null)
                m_stream.Close();

            // 업데이트 서버를 해제한다.
            m_updateServerObject.Dispose();

            // 마지막 업데이트 목록 저장
            Directory.CreateDirectory(string.Format(@"{0}\update log\", Application.StartupPath)); //by cider
            XmlManager.XMLSerialize(string.Format(@"{0}\update log\LastUpdateList.txt", Application.StartupPath), m_lastUpList, typeof(UpdateList));


            // 업데이트 정보를 읽는다.
            if (chkShowUpgradeInfo.Checked)
            {
                string filePath = GenerateLogFile();
                if (filePath != null)
                {
                    ProcessStartInfo pInfo = new ProcessStartInfo(filePath);

                    pInfo.Verb = "open";

                    Process.Start(pInfo);
                }
            }

            // 취소되지 않았다면.!!
            if (!m_bCanceld)
            {
                if (chkAutoProgramStart.Checked)
                    Process.Start(m_programDirectory + @"\" + PROCESS_NAME);
            }

            //Application.Exit();

        }
             
    }
}