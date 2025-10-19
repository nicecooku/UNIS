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
using System.Media;
using unis.socket;

namespace unis.presentation.popup
{
    public partial class AlarmPopupFm : Form
    {
        public delegate void CloseDelegate(AlarmPopupFm obj);
        public event CloseDelegate onClose;

        /// <summary>
        /// 폼의 좌표를 저장할 변수
        /// </summary>
        private Point mouse_offset;

        int nStartInterval = 0;

        MP3Player m_mp3Player;
        SoundPlayer m_wavePlayer;

        Color m_latestPopupColor = Color.FromArgb(255, 0, 0);
        Color m_lastPopupColor = Color.FromArgb(205, 40, 40);
        Color m_PopupColor;
        
        public AlarmPopupFm(int tid, int uid, string strEventTime, string strEvent, string strEtc)
        {
            InitializeComponent();

            lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_INFO);
            if(uid > 0)
                lblUserInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER_INFO);
            else
                lblUserInfo.Text = "";

            if (SystemConfig.RemoteConfig.AlarmPopup.PopupSize == 1)
                this.Font = new Font(SystemConfig.RemoteConfig.General.FontName, 12, FontStyle.Bold);
            else if (SystemConfig.RemoteConfig.AlarmPopup.PopupSize == 2)
                this.Font = new Font(SystemConfig.RemoteConfig.General.FontName, 14, FontStyle.Bold);
            else // 기본 0 값
                this.Font = new Font(SystemConfig.RemoteConfig.General.FontName, 9, FontStyle.Bold);

            lblID.Font = this.Font;
            lblName.Font = this.Font;
            lblTime.Font = this.Font;
            //lblEvent.Font = this.Font;
            lblRemark.Font = this.Font;
            lblUserID.Font = this.Font;
            lblUserName.Font = this.Font;
            lblBranch.Font = this.Font;

            lblEvent.Text = strEvent;
            lblTime.Text = strEventTime;
            lblRemark.Text = strEtc;
            lblID.Text = "";
            lblName.Text = "";
            lblUserID.Text = "";// MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE);
            lblUserName.Text = "";// MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE);
            lblBranch.Text = "";// MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE);

            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t != null)
            {
                lblID.Text = string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID), tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lblName.Text = t.Name;
            }

            //if (strEvent != MultiLanguage.GetText(MultiLanUnique.TDS_DURESS_FINGER)
            //    || strEvent != MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)) return;

            User usr = SystemConfig.UserInfo.GetUser(uid);
            if (usr != null)
            {
                lblUserID.Text = string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_USERID), uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lblUserName.Text = usr.Name;
                //lblUserID.Text = string.Format("{0}:{1}", uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), usr.Name);
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);
                if (emp != null)
                    lblBranch.Text = Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office);
                    //lblBranch.Text =string.Format("{0}:{1}", MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH), Common.GetCodeNameString(SystemConfig.BranchInfo, Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office)));
                UserPicture usrPicture = new DBFunction().GetUserPictuer(uid);
                if (usrPicture != null)
                    picUser.Image = usrPicture.GetImage();

            }           

        }

        private void AlarmPopupFm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALARM);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);

            m_PopupColor = m_latestPopupColor;

            this.Location = new Point(0, 0);

            if (SystemConfig.RemoteConfig.AlarmPopup.SoundType == 1)
                WinAPI.Beep(640, 300);
            else if (SystemConfig.RemoteConfig.AlarmPopup.SoundType == 2)
            {
                if (!string.IsNullOrEmpty(SystemConfig.RemoteConfig.AlarmPopup.SoundFile))
                    if (SystemConfig.RemoteConfig.AlarmPopup.SoundFile.Remove(0, SystemConfig.RemoteConfig.AlarmPopup.SoundFile.Length - 3).ToUpper() == "MP3")
                    {
                        try
                        {
                            m_mp3Player = new MP3Player();
                            m_mp3Player.Open(SystemConfig.RemoteConfig.AlarmPopup.SoundFile);
                            //m_mp3Player.VolumeAll = m_configinfo.alarm.VolumeValue;
                            m_mp3Player.Looping = true;
                            m_mp3Player.Play();
                        }
                        catch { }
                    }
                    else
                    {
                        m_wavePlayer = new SoundPlayer();
                        m_wavePlayer.SoundLocation = SystemConfig.RemoteConfig.AlarmPopup.SoundFile;

                        m_wavePlayer.LoadAsync();
                        m_wavePlayer.PlayLooping();

                        //m_wavePlayer.Play();
                    }
            }

            closeTimer.Start();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AlarmPopupFm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (SystemConfig.RemoteConfig.AlarmPopup.SoundType == 2)
            {
                if (!string.IsNullOrEmpty(SystemConfig.RemoteConfig.AlarmPopup.SoundFile))
                    if (SystemConfig.RemoteConfig.AlarmPopup.SoundFile.Remove(0, SystemConfig.RemoteConfig.AlarmPopup.SoundFile.Length - 3).ToUpper() == "MP3")
                        m_mp3Player.Stop();
                    else
                        m_wavePlayer.Stop();
            }

            if (onClose != null)
                onClose(this);
        }

        public void UpdateColor(bool isLatest)
        {
            if (isLatest)
                m_PopupColor = m_latestPopupColor;
            else
                m_PopupColor = m_lastPopupColor;
        }

        private void AlarmPopupFm_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);
        }

        private void AlarmPopupFm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }
        }

        private void closeTimer_Tick(object sender, EventArgs e)
        {
            nStartInterval++;

            if (nStartInterval > SystemConfig.RemoteConfig.AlarmPopup.PopupTime)
                this.Close();
        }

        private void pnlTitle_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(m_PopupColor);
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, pnlTitle.Width, 4));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, 4, pnlTitle.Height));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(pnlTitle.Width - 4, 0, pnlTitle.Width, pnlTitle.Height));

        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(m_PopupColor);
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, 4, pnlLeft.Height));
            //e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlLeft.Height - 4, pnlLeft.Width, pnlLeft.Height));
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(m_PopupColor);
            e.Graphics.FillRectangle(lineBrush, new Rectangle(pnlRight.Width - 4, 0, pnlRight.Width, pnlRight.Height));
            //e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlRight.Height - 4, pnlRight.Width, pnlRight.Height));
        }

        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(m_PopupColor);
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlBottom.Height - 4, pnlBottom.Width, pnlBottom.Height));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, 4, pnlLeft.Height));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(pnlBottom.Width - 4, 0, pnlRight.Width, pnlRight.Height));
        }




    }

    public class AlarmPopup
    {
        /// <summary>
        /// 알람 리스트
        /// </summary>
        private static List<AlarmPopupFm> PopupList = new List<AlarmPopupFm>();

        public static void Insert(AlarmPopupFm dlg)
        {
            PopupList.Insert(0, dlg);
        }

        public static void Insert(int tid,int uid, string strTime, string strEvent, string strEtc)
        {
            AlarmPopupFm dlg = new AlarmPopupFm(tid, uid, strTime, strEvent, strEtc);
            PopupList.Insert(0, dlg);
        }


        public static void Show()
        {
            Show(0);
        }

        private static void Show(int index)
        {
            AlarmPopupFm picPoup = PopupList[0];
            picPoup.Show();

            SetAutoLocation();
        }

        public static void SetAutoLocation()
        {
            int nWidth = 0;
            int nHeight = 0;
            if (SystemConfig.RemoteConfig.AlarmPopup.PopupSize == 1)
            {
                nWidth = 380;
                nHeight = 315;
            }
            else if (SystemConfig.RemoteConfig.AlarmPopup.PopupSize == 2)
            {
                nWidth = 450;
                nHeight = 330;
            }
            else // 기본 0 값
            {
                nWidth = 333;
                nHeight = 309;
            }

            int nScreenWidth = Screen.PrimaryScreen.Bounds.Width;

            int nXPos = 0;
            int nYPos = 0;
            for (int i = 0; i < PopupList.Count; i++)
            {
                AlarmPopupFm alarmPop = PopupList[i];
                alarmPop.Size = new Size(nWidth, nHeight);
                if (i == 0)
                    nXPos = 0;
                else
                {
                    nXPos += nWidth;
                    alarmPop.UpdateColor(false);
                }
                if (nScreenWidth < nXPos + nWidth)
                {
                    nXPos = 0;
                    nYPos += nHeight;
                }

                alarmPop.Location = new Point(nXPos, nYPos);

            }

        }

        public static AlarmPopupFm Get(int index)
        {
            return PopupList[index];
        }

        public static void Close(int index)
        {
            PopupList[index].Dispose();
            PopupList[index].Close();
            PopupList.RemoveAt(index);
        }

        public static void Remove(AlarmPopupFm obj)
        {
            PopupList.Remove(obj);
        }

        //public static bool Contains(string eventTime)
        //{
        //    foreach (AlarmPopupFm item in PopupList)
        //    {
        //        if (item.EventTime == eventTime)
        //            return true;
        //    }
        //    return false;
        //}

        public static int Count
        {
            get { return PopupList.Count; }
        }

        //public static void StartAlarmProcess(string strID, string strTName, string strTime, string strEvent, string strEtc)
        //{
        //    if (AlarmPopup.PopupList.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
        //    {
        //        AlarmPopup.PopupList[SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1].Dispose();
        //        AlarmPopup.PopupList[SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1].Close();
        //        AlarmPopup.PopupList.RemoveAt(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);
        //    }
        //    AlarmPopupFm alarmPopupDlg = new AlarmPopupFm(strID, strTName, strTime, strEvent, strEtc);
        //    alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
        //    AlarmPopup.PopupList.Insert(0, alarmPopupDlg);
        //    alarmPopupDlg.Show();

        //}

        //static void alarmPopupDlg_onClose(AlarmPopupFm obj)
        //{
        //    AlarmPopup.PopupList.Remove(obj);
        //}
    }
}
