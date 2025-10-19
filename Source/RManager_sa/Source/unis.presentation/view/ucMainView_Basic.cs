using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.controls;
using System.IO;

namespace unis.presentation.view
{
    public partial class ucMainView_Basic : UserControl, IBasicStyle
    {
        private readonly object _noticeSyncLock = new object();

        Dictionary<string, string> m_Msg = new Dictionary<string, string>();

        public ucMainView_Basic()
        {
            InitializeComponent();

#if _UNIS_BASIC
            m_monitor.Type = MainClassType.Monitor;
            m_terminal.Type = MainClassType.Terminal;
            m_user.Type = MainClassType.Employee;
            m_visitor.Type = MainClassType.Visitor;
            m_access.Type = MainClassType.Access;
            m_tna.Type = MainClassType.TimeAndAttendance;
            m_meal.Type = MainClassType.Meal;
            m_blacklist.Hide();
            m_location.Hide();

            if (!SystemConfig.LogonInfo.auth.MonitorMgr)
                m_monitor.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                m_terminal.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
                m_user.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.VisitorMgr)
                m_visitor.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.AccessMgr)
                m_access.Enabled = false;
            if (!SystemConfig.bUnisWork || !SystemConfig.LogonInfo.auth.TNAMgr)
                m_tna.Enabled = false;
            if (!SystemConfig.bUnisMeal || !SystemConfig.LogonInfo.auth.MealMgr)
                m_meal.Enabled = false;
#else
            m_monitor.Type = MainClassType.Monitor;
            m_terminal.Type = MainClassType.Terminal;
            m_user.Type = MainClassType.Employee;
            m_visitor.Type = MainClassType.Visitor;
            m_blacklist.Type = MainClassType.Blacklist;
            m_access.Type = MainClassType.Access;
            m_location.Type = MainClassType.Location;
            m_tna.Type = MainClassType.TimeAndAttendance;
            m_meal.Type = MainClassType.Meal;
            
            if (!SystemConfig.LogonInfo.auth.MonitorMgr)
                m_monitor.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                m_terminal.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
                m_user.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.VisitorMgr)
                m_visitor.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.BlacklistMgr)
                m_blacklist.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.AccessMgr)
                m_access.Enabled = false;
            if (!SystemConfig.LogonInfo.auth.MapMgr)
                m_location.Enabled = false;
            if (!SystemConfig.bUnisWork || !SystemConfig.LogonInfo.auth.TNAMgr)
                m_tna.Enabled = false;
            if (!SystemConfig.bUnisMeal || !SystemConfig.LogonInfo.auth.MealMgr)
                m_meal.Enabled = false;
#endif

            if (SystemConfig.LogonInfo.uid == 0)
                lblAccUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
            else
            {
                lblAccUser.Text = SystemConfig.LogonInfo.sName;

                try // 사진 불러오기
                {
                    unis.socket.DBFunction dbFunc = new unis.socket.DBFunction();
                    UserPicture usrPic = dbFunc.GetUserPictuer(SystemConfig.LogonInfo.uid);
                    if (usrPic != null)
                    {
                        int i = 0;
                        byte[] bArrLen = new byte[4];
                        for (i = 0; i < 4; i++)
                        {
                            bArrLen[i] = usrPic.Picture[i + 4];
                        }
                        int nLen = BitConverter.ToInt32(bArrLen, 0);
                        //byte[] bimgArr = new byte[up.Picture.Length - 8];
                        byte[] bimgArr = new byte[nLen];

                        for (i = 0; i < bimgArr.Length; i++)
                        {
                            bimgArr[i] = usrPic.Picture[i + 8];
                        }
                        if (bimgArr.Length > 0)
                        {
                            MemoryStream ms = new MemoryStream(bimgArr);
                            Bitmap nimg = new Bitmap(ms);
                            picLoginUser.Image = nimg;
                        }
                    }
                }
                catch { }

            }
            //txtFind.Transparency = true;
        }

        #region IBasicStyle 멤버
        public void InitControlText()
        {
            //lblMonitor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_MONITOR);

            m_monitor.InitControlText();
            m_terminal.InitControlText();
            m_user.InitControlText();
            m_visitor.InitControlText();
            m_access.InitControlText();
            m_tna.InitControlText();
            m_meal.InitControlText();

#if !_UNIS_BASIC
            m_blacklist.InitControlText();
            m_location.InitControlText();
#endif
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlMsg.Font = font;

            m_monitor.InitFont(font);
            m_terminal.InitFont(font);
            m_user.InitFont(font);
            m_visitor.InitFont(font);
            m_blacklist.InitFont(font);
            m_access.InitFont(font);
            m_location.InitFont(font);
            m_tna.InitFont(font);
            m_meal.InitFont(font);

            if (SystemConfig.LogonInfo.uid == 0)
                lblAccUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);

        }

        public void InitData()
        {
            if (SystemConfig.ServerConfig.Gerneral.GetLogoImage() == null)
                this.picLog.BackgroundImage = global::unis.presentation.Properties.Resources.img_callman;
            else
                picLog.BackgroundImage = SystemConfig.ServerConfig.Gerneral.GetLogoImage();

        }

        public void Destroy()
        {

        }
        #endregion

        void mb_onClick(MainClassType type)
        {
            MainControl.ChangeView(type, 0);
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainControl.PreView, 0);
        }

        private void ucMainView_Resize(object sender, EventArgs e)
        {
            if (this.Width < 1024 + 500 || this.Height < 768 + 150)
            {
                pnlMainBtn.Size = new Size(744, 372);

                int nX = (this.Width / 2) - (pnlMainBtn.Width / 2);
                int nY = (this.Height / 2) - (pnlMainBtn.Height / 2);
                pnlMainBtn.Location = new Point(nX, nY);

                m_monitor.Size = new Size(124, 124);

#if _UNIS_BASIC
                m_terminal.Size = new Size(124, 124);
                m_terminal.Location = new Point(248, 124);

                m_user.Size = new Size(124, 124);
                m_user.Location = new Point(372, 124);
                m_visitor.Size = new Size(124, 124);
                m_visitor.Location = new Point(496, 124);
                m_access.Size = new Size(124, 124);
                m_access.Location = new Point(620, 124);

                m_tna.Size = new Size(124, 124);
                m_tna.Location = new Point(248, 248);
                m_meal.Size = new Size(124, 124);
                m_meal.Location = new Point(372, 248);

                picUnisText.Size = new Size(400, 100);
                picUnisText.Location = new Point(((m_monitor.Location.X + m_monitor.Width) + (m_monitor.Location.X + m_monitor.Width)) + 10, 0);
                picUnisText.BackgroundImageLayout = ImageLayout.Stretch;
#else
                m_terminal.Size = new Size(124, 124);
                m_terminal.Location = new Point(124, 0);

                m_user.Size = new Size(124, 124);
                m_user.Location = new Point(248, 124);
                m_visitor.Size = new Size(124, 124);
                m_visitor.Location = new Point(372, 124);
                m_blacklist.Size = new Size(124, 124);
                m_blacklist.Location = new Point(496, 124);
                m_access.Size = new Size(124, 124);
                m_access.Location = new Point(620, 124);

                m_location.Size = new Size(124, 124);
                m_location.Location = new Point(0, 248);
                m_tna.Size = new Size(124, 124);
                m_tna.Location = new Point(248, 248);
                m_meal.Size = new Size(124, 124);
                m_meal.Location = new Point(372, 248);

                //picUnisText.Size = new Size(496, 124);                
                picUnisText.Size = new Size(485, 99);
                //picUnisText.Location = new Point(248, 0);
                picUnisText.Location = new Point(m_terminal.Location.X + m_terminal.Width + 10, 0);
                picUnisText.BackgroundImageLayout = ImageLayout.Stretch;

#endif
                picLog.Size = new Size(248, 124);
                picLog.Location = new Point(0, 124);
            }
            else
            {
                int nSize = 30;
                pnlMainBtn.Size = new Size(744 + (nSize * 6), 372 + (nSize * 6));

                int nX = (this.Width / 2) - (pnlMainBtn.Width / 2);
                int nY = (this.Height / 2) - (pnlMainBtn.Height / 2);
                pnlMainBtn.Location = new Point(nX, nY);

                m_monitor.Size = new Size(124 + nSize, 124 + nSize);

#if _UNIS_BASIC
                m_terminal.Size = new Size(124 + nSize, 124 + nSize);
                m_terminal.Location = new Point(248 + (nSize * 2), 124 + nSize);

                m_user.Size = new Size(124 + nSize, 124 + nSize);
                m_user.Location = new Point(372 + (nSize * 3), 124 + nSize);
                m_visitor.Size = new Size(124 + nSize, 124 + nSize);
                m_visitor.Location = new Point(496 + (nSize * 4), 124 + nSize);
                m_access.Size = new Size(124 + nSize, 124 + nSize);
                m_access.Location = new Point(620 + (nSize * 5), 124 + nSize);

                m_tna.Size = new Size(124 + nSize, 124 + nSize);
                m_tna.Location = new Point(248 + (nSize * 2), 248 + (nSize * 2));
                m_meal.Size = new Size(124 + nSize, 124 + nSize);
                m_meal.Location = new Point(372 + (nSize * 3), 248 + (nSize * 2));

                picUnisText.Size = new Size(496 + (nSize * 4), 124 + nSize);
                picUnisText.Location = new Point((m_monitor.Location.X + m_monitor.Width + 10) + (nSize * 2), 0);
                picUnisText.BackgroundImageLayout = ImageLayout.Center;
#else
                m_terminal.Size = new Size(124 + nSize, 124 + nSize);
                m_terminal.Location = new Point(124 + (nSize * 1), 0);

                m_user.Size = new Size(124 + nSize, 124 + nSize);
                m_user.Location = new Point(248 + (nSize * 2), 124 + nSize);
                m_visitor.Size = new Size(124 + nSize, 124 + nSize);
                m_visitor.Location = new Point(372 + (nSize * 3), 124 + nSize);
                m_blacklist.Size = new Size(124 + nSize, 124 + nSize);
                m_blacklist.Location = new Point(496 + (nSize * 4), 124 + nSize);
                m_access.Size = new Size(124 + nSize, 124 + nSize);
                m_access.Location = new Point(620 + (nSize * 5), 124 + nSize);

                m_location.Size = new Size(124 + nSize, 124 + nSize);
                m_location.Location = new Point(0, 248 + (nSize * 2));
                m_tna.Size = new Size(124 + nSize, 124 + nSize);
                m_tna.Location = new Point(248 + (nSize * 2), 248 + (nSize * 2));
                m_meal.Size = new Size(124 + nSize, 124 + nSize);
                m_meal.Location = new Point(372 + (nSize * 3), 248 + (nSize * 2));

                picUnisText.Size = new Size(496 + (nSize * 4), 124 + nSize);
                picUnisText.Location = new Point(248 + (nSize * 2), 0);
                picUnisText.BackgroundImageLayout = ImageLayout.Center;

#endif
                picLog.Size = new Size(248 + (nSize * 2), 124 + nSize);
                picLog.Location = new Point(0, 124 + nSize);
            }

            pnlLogin.Location = new Point(this.Width - (this.Width / 10) - pnlLogin.Width, 0);

        }

        private void button_onEnter(string name)
        {
            //switch (name)
            //{
            //    case m_monitor.Name:
            //        break;
            //    case m_monitor.Name:
            //        break;
            //    case m_monitor.Name:
            //        break;
            //    case m_monitor.Name:
            //        break;
            //    case m_monitor.Name:
            //        break;
            //    case m_monitor.Name:
            //        break;
            //    case m_monitor.Name:
            //        break;
            //    default:
            //        break;
            //}
            m_monitor.InitControl();
            m_terminal.InitControl();
            m_user.InitControl();
            m_visitor.InitControl();
            m_blacklist.InitControl();
            m_access.InitControl();
            m_location.InitControl();
            m_tna.InitControl();
            m_meal.InitControl();
        }

        private void button_onEnter(object sender, EventArgs e)
        {
            m_monitor.InitControl();
            m_terminal.InitControl();
            m_user.InitControl();
            m_visitor.InitControl();
            m_blacklist.InitControl();
            m_access.InitControl();
            m_location.InitControl();
            m_tna.InitControl();
            m_meal.InitControl();
        }

        /// <summary>
        /// 메인 화면 전광판 메시지
        /// </summary>
        /// <param name="msg"></param>
        public void Msg(string key, string msg)
        {
            lock (_noticeSyncLock)
            {
                if (string.IsNullOrEmpty(msg))
                {
                    m_Msg.Remove(key);
                }
                else
                {
                    if (!m_Msg.ContainsKey(key))
                        m_Msg.Add(key, msg);
                    else
                        m_Msg[key] = msg;
                }
            }
        }

        private void timer_msg_Tick(object sender, EventArgs e)
        {
            if (m_Msg.Count > 0)
            {
                lblNotice.Visible = true;

                string strMsg = "";

                lock (_noticeSyncLock)
                {
                    foreach (string item in m_Msg.Values)
                    {
                        strMsg += item + Environment.NewLine;
                    }
                }

                lblNotice.Text = strMsg;

                if (lblNotice.Location.Y > 1)
                {
                    lblNotice.Location = new Point(lblNotice.Location.X, lblNotice.Location.Y - 1);
                }
            }
            else
            {
                lblNotice.Visible = false;
                lblNotice.Location = new Point(8, 82);
            }
        }
    }
}
