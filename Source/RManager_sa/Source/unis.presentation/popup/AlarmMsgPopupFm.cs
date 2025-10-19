using System;
using System.Collections.Generic;
using System.ComponentModel;

using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

using unis.common;
using unis.datamodel;


namespace unis.presentation.popup
{
    /// <summary>
    /// Provides MS Outlook styled dynamic notification window
    /// </summary>
    public partial class AlarmMsgPopupFm : Form
    {
        private static int m_nShowTime = 30; //show time in ms
        private static int m_nHideTime = 50; //hide time in ms

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
        int nLeftRect, // x-coordinate of upper-left corner
        int nTopRect, // y-coordinate of upper-left corner
        int nRightRect, // x-coordinate of lower-right corner
        int nBottomRect, // y-coordinate of lower-right corner
        int nWidthEllipse, // height of ellipse
        int nHeightEllipse // width of ellipse
        );

        /// <summary>
        /// Initializes a new instance of the <see cref="KNotifio"/> class.
        /// </summary>
        public AlarmMsgPopupFm(string msg)
        {
            InitializeComponent();
            tmrHide.Interval = m_nHideTime;
            tmrShow.Interval = m_nShowTime;
            try
            {
                Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 5, 5));
                lblMsg.Text = msg;
            }
            catch { }
            Location = new Point(Screen.PrimaryScreen.Bounds.Width - this.Width, Screen.PrimaryScreen.Bounds.Height - this.Height - 50);

            this.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                        Font.Size, FontStyle.Regular);
            lblMsg.Font = Font;
        }

        private static AlarmMsgPopupFm g_Fio = null;
        private static string m_strPreviousMessage = "";

        /// <summary>
        /// Shows the specified STR message.
        /// </summary>
        /// <param name="strMessage">The STR message.</param>
        public static void Show(string strMessage)
        {
            try
            {
                if (m_strPreviousMessage == strMessage)
                    return;


                if (g_Fio == null)
                {
                    AlarmMsgPopupFm theNotifio = new AlarmMsgPopupFm(strMessage);
                    g_Fio = theNotifio;
                    theNotifio.lblMsg.Text = strMessage;
                    theNotifio.Show();
                }
                else
                {
                    g_Fio.lblMsg.Text = string.Format("{0}\r{1}", m_strPreviousMessage, strMessage);
                    g_Fio.Opacity = 1;
                }

                m_strPreviousMessage = strMessage;


                //theNotifio.panel1.Focus();
            }
            catch
            {
            }

        }

        /// <summary>
        /// Shows the specified STR message.
        /// </summary>
        /// <param name="strMessage">The STR message.</param>
        /// <param name="nShowTime">The n show time.</param>
        /// <param name="nHideTime">The n hide time.</param>
        public static void Show(string strMessage, int nShowTime, int nHideTime)
        {
            m_nShowTime = nShowTime - 5;
            m_nHideTime = nHideTime;

            Show(strMessage);
        }

        /// <summary>
        /// Handles the Tick event of the tmrHide control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tmrHide_Tick(object sender, EventArgs e)
        {
            if (this.Opacity > 0.00)
            {
                this.Opacity -= 0.01;
                // this.Location = new Point(this.Location.X - 1, this.Location.Y-1);
            }
            else
            {
                tmrHide.Stop();
                CloseWnd();
                //this.Close();
            }
        }

        /// <summary>
        /// Handles the Tick event of the tmrShow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tmrShow_Tick(object sender, EventArgs e)
        {
            if (this.Opacity <= 0.99)
            {
                this.Opacity += 0.01;
                //   this.Location = new Point(this.Location.X + 1, this.Location.Y+1);

            }
            else
            {
                tmrShow.Stop();
                //System.Threading.Thread.Sleep(m_nWaitTime);
                tmrHide.Start();
            }
        }

        /// <summary>
        /// Handles the Click event of the label2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void label2_Click(object sender, EventArgs e)
        {
            CloseWnd();
        }

        //private bool m_bFirst = false;

        /// <summary>
        /// Handles the MouseEnter event of the panel1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void panel1_MouseEnter(object sender, EventArgs e)
        {
            //if (!m_bFirst)
            {
                //m_bFirst = true;
                this.Opacity = 0.99;
            }
        }

        /// <summary>
        /// Handles the MouseClick event of the panel1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            CloseWnd();
        }

        /// <summary>
        /// Closes the WND.
        /// </summary>
        private void CloseWnd()
        {
            try
            {
                g_Fio.tmrHide.Stop();
                g_Fio.tmrShow.Stop();
                g_Fio.Close();
                g_Fio = null;
                m_strPreviousMessage = string.Empty;
                //g_Fio.Dispose();
                this.Close();
            }
            catch { }
        }

        private void txtMessage_TextChanged(object sender, EventArgs e)
        {
            //CloseWnd();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            CloseWnd();
        }

        private void lblMsg_MouseEnter(object sender, EventArgs e)
        {
            //m_bFirst = true;
            this.Opacity = 0.99;
        }

        private void AlarmMsgPopupFm_MouseEnter(object sender, EventArgs e)
        {
            //m_bFirst = true;
            this.Opacity = 0.99;
        }
    }



    /// <summary>
    /// 오른쪽 하단 메시지 박스 표시
    /// </summary>
    public class AlarmMsgPopup
    {
        private delegate void MessageBoxDelegate(string msg);

        public static void Show(string msg)
        {
            AlarmMsgPopup alarmPop = new AlarmMsgPopup();
            MessageBoxDelegate s = new MessageBoxDelegate(alarmPop.ShowMessageBox);
            s.BeginInvoke(msg, null, null);
        }

        private void ShowMessageBox(string msg)
        {
            AlarmMsgPopupFm alarmPop = new AlarmMsgPopupFm(msg);
            alarmPop.SafeInvoke(l => alarmPop.Show());

        }
    }

}