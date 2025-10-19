using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using unis.datamodel;
using System.Drawing.Drawing2D;
using unis.common;
using unis.socket;
using System.Runtime.InteropServices;
using unis.socket.client;

namespace unis.presentation.popup
{
    public partial class PicturePopupFm : Form
    {
        /// <summary>
        /// 폼의 좌표를 저장할 변수
        /// </summary>
        private Point mouse_offset;
        //private Point m_loc;
        //private int m_theWidth;
        //private int m_pright;
        //private int m_pbottom;

        public delegate void CloseDelegate(PicturePopupFm obj);
        public event CloseDelegate onClose;

        public int TID { get; set; }
        public int UID { get; set; }
        public new string Name { get; set; }
        public new string Unique { get; set; }
        public new string UserMessage { get; set; }
        public string EventTime { get; set; }
        public byte[] DataBuff { get; set; }

        /// <summary>
        /// 폼 위치 지정
        /// </summary>
        public Point PopLocation;
        /// <summary>
        /// 폼 사이즈 지정
        /// </summary>
        public Size PopSize;

        int nStartInterval = 0;


        Color m_latestPopupColor = Color.FromArgb(156, 67, 173);
        Color m_lastPopupColor = Color.FromArgb(109, 90, 123);
        Color m_PopupColor;

        bool showWithoutActivation = false;
        protected override bool ShowWithoutActivation
        {
            get
            {
                return showWithoutActivation;
            }
        }

        public PicturePopupFm()
        {
            InitializeComponent();

#if USC_Univ
            lblTID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblUID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MESSAGE);
#else
            lblTID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            lblUID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
#endif

            closeTimer.Start();
        }

        //public void Show(bool activate)
        //{
        //    ShowWithoutActivation = !activate;
        //}

#if USC_Univ
        public PicturePopupFm(string name, string empID, string usrMsg, string date, byte[] dataBuff)
        {
            InitializeComponent();

            lblTID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblUID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MESSAGE);


            Name = name;
            Unique = empID;
            UserMessage = usrMsg;
            EventTime = date;
            DataBuff = dataBuff;

            //if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 1)
            //    this.Size = new Size(375, 450);

            closeTimer.Start();

            showWithoutActivation = true;
        }
#else
        public PicturePopupFm(int tid, int uid, string name, string date, byte[] dataBuff)
        {
            InitializeComponent();

            lblTID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            lblUID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);


            TID = tid;
            UID = uid;
            Name = name;
            EventTime = date;
            DataBuff = dataBuff;

            //if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 1)
            //    this.Size = new Size(375, 450);

            closeTimer.Start();

            showWithoutActivation = true;
        }
#endif




        private void PicturePopupFm_Load(object sender, EventArgs e)
        {
            Font font;
            if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 1)
                font = new Font(SystemConfig.RemoteConfig.General.FontName, 10, FontStyle.Bold);
            else if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 2)
                font = new Font(SystemConfig.RemoteConfig.General.FontName, 12, FontStyle.Bold);
            else // 기본 0 값
                font = new Font(SystemConfig.RemoteConfig.General.FontName, 8, FontStyle.Bold);

            //this.Font = new Font(SystemConfig.RemoteConfig.General.FontName, Font.Size, FontStyle.Regular);
            //panel1.Font = Font;
            //lblTitle.Font = Font;
            //lblDate.Font = Font;

            lblTID.Font = font;
            txtTID.Font = font;
            lblUID.Font = font;
            txtUID.Font = font;
            lblName.Font = font;
            txtName.Font = font;
            btnClose.Font = font;

            m_PopupColor = m_latestPopupColor;
            //if (SystemConfig.RemoteConfig.PicturePopup.AutoPostion)
            //    this.Location = new Point(0, 0);
            //else
            //    this.Location = new Point(SystemConfig.RemoteConfig.PicturePopup.PosX, SystemConfig.RemoteConfig.PicturePopup.PosY);

            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);

            this.Location = PopLocation;
            this.Size = PopSize;

            // 단말기에서 넘어오는 사진          
            byte[] bArrLen = new byte[4];
            int nLen;
            byte[] bimgArr;
            int i = 0;
            if (DataBuff != null)
            {
                for (i = 0; i < 4; i++)
                {
                    bArrLen[i] = DataBuff[i + 4];
                }
                nLen = BitConverter.ToInt32(bArrLen, 0);
                //byte[] bimgArr = new byte[up.Picture.Length - 8];
                bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = DataBuff[i + 8];
                }
                try
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap nimg = new Bitmap(ms);
                    if (SystemConfig.RemoteConfig.PicturePopup.RegPictureMain)
                        pictureBox2.Image = nimg;
                    else
                        picLogPicture.Image = nimg;
                }
                catch { }
            }

            // 등록된 사용자 이미지
            //if (SystemConfig.UserPictureInfo != null)
            //{
            //UserPicture usrPicture = SystemConfig.UserPictureInfo.GetUserPicture(UID);
            DBFunction dbFunction = new DBFunction();
            UserPicture usrPicture = dbFunction.GetUserPictuer(UID);
            if (usrPicture != null)
            {
                i = 0;
                bArrLen = new byte[4];
                for (i = 0; i < 4; i++)
                {
                    bArrLen[i] = usrPicture.Picture[i + 4];
                }
                nLen = BitConverter.ToInt32(bArrLen, 0);
                //byte[] bimgArr = new byte[up.Picture.Length - 8];
                bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = usrPicture.Picture[i + 8];
                }
                try
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap nimg = new Bitmap(ms);
                    if (SystemConfig.RemoteConfig.PicturePopup.RegPictureMain)
                    {
                        ////Bitmap newImage = new Bitmap(320, 240);
                        //Bitmap newImage = new Bitmap(350, 250);
                        //using (Graphics gr = Graphics.FromImage(newImage))
                        //{
                        //    gr.SmoothingMode = SmoothingMode.HighQuality;
                        //    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        //    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        //    //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                        //    gr.DrawImage(nimg, new Rectangle(0, 0, 350, 250));
                        //}
                        picLogPicture.Image = nimg;// newImage;
                    }
                    else
                        pictureBox2.Image = nimg;
                }
                catch { }
            }
            else
            {// 등록된 사진 없음 

            }
            //}

#if USC_Univ            
            txtTID.Text = Name;
            User usr = SystemConfig.UserInfo.GetUser(UID);
            if (usr != null)
            {
                txtUID.Text = Unique == null ? usr.Unique : Unique;
                txtName.Text = UserMessage == null ? usr.UserMessage : UserMessage;
            }
            else
            {
                txtUID.Text = "";
                txtName.Text = "";
            }

            txtTID.Location = new Point(120, txtTID.Location.Y);
            txtUID.Location = new Point(120, txtUID.Location.Y);
            txtName.Location = new Point(120, txtName.Location.Y);

#else
            txtTID.Text = TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            txtUID.Text = UID < 1 ? "****" : UID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            if (string.IsNullOrEmpty(Name))
            {
                User usr = SystemConfig.UserInfo.GetUser(UID);
                if (usr != null)
                    txtName.Text = usr.Name;
                else
                    txtName.Text = "";
            }
            else
                txtName.Text = Name;
#endif

            lblDate.Text = EventTime;
            lblTitle.Text = EventTime;

        }

        public void UpdateInfo()
        {
            byte[] bArrLen = new byte[4];
            int nLen;
            byte[] bimgArr;
            int i = 0;

            picLogPicture.Image = null;
            pictureBox2.Image = null;

            //UserPicture usrPicture = SystemConfig.UserPictureInfo.GetUserPicture(UID);
            DBFunction dbFunction = new DBFunction();
            UserPicture usrPicture = dbFunction.GetUserPictuer(UID);
            if (usrPicture != null)
            {
                i = 0;
                bArrLen = new byte[4];
                for (i = 0; i < 4; i++)
                {
                    bArrLen[i] = usrPicture.Picture[i + 4];
                }
                nLen = BitConverter.ToInt32(bArrLen, 0);
                bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = usrPicture.Picture[i + 8];
                }
                try
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap nimg = new Bitmap(ms);
                    if (SystemConfig.RemoteConfig.PicturePopup.RegPictureMain)
                    {
                        picLogPicture.Image = nimg;// newImage;
                    }
                    else
                        pictureBox2.Image = nimg;
                }
                catch { }
            }
            else
            {// 등록된 사진 없음 
                if (SystemConfig.RemoteConfig.PicturePopup.RegPictureMain)
                {
                    picLogPicture.Image = null;// newImage;
                }
                else
                    pictureBox2.Image = null;
            }

#if USC_Univ            
            txtTID.Text = Name;
            User usr = SystemConfig.UserInfo.GetUser(UID);
            if (usr != null)
            {
                txtUID.Text = Unique == null ? usr.Unique : Unique;
                txtName.Text = UserMessage == null ? usr.UserMessage : UserMessage;
            }
            else
            {
                txtUID.Text = "";
                txtName.Text = "";
            }

#else
            txtTID.Text = TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            txtUID.Text = UID < 1 ? "****" : UID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            if (string.IsNullOrEmpty(Name))
            {
                User usr = SystemConfig.UserInfo.GetUser(UID);
                if (usr != null)
                    txtName.Text = usr.Name;
                else
                    txtName.Text = "";
            }
            else
                txtName.Text = Name;
#endif

            lblDate.Text = EventTime;
            lblTitle.Text = EventTime;

        }

        public void UpdatePicture(byte[] dataBuff)
        {
            if (dataBuff == null) return;

            DataBuff = dataBuff;
            // 단말기에서 넘어오는 사진          
            byte[] bArrLen = new byte[4];
            int nLen;
            byte[] bimgArr;
            int i = 0;
            if (DataBuff != null)
            {
                for (i = 0; i < 4; i++)
                {
                    bArrLen[i] = DataBuff[i + 4];
                }
                nLen = BitConverter.ToInt32(bArrLen, 0);
                //byte[] bimgArr = new byte[up.Picture.Length - 8];
                bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = DataBuff[i + 8];
                }
                try
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap nimg = new Bitmap(ms);
                    if (SystemConfig.RemoteConfig.PicturePopup.RegPictureMain)
                        pictureBox2.Image = nimg;
                    else
                        picLogPicture.Image = nimg;
                }
                catch { }
            }
        }

        public void UpdateColor(bool isLatest)
        {
            if (isLatest)
                m_PopupColor = m_latestPopupColor;
            else
                m_PopupColor = m_lastPopupColor;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PicturePopupFm_FormClosed(object sender, FormClosedEventArgs e)
        {
            closeTimer.Stop();

            if (onClose != null)
                onClose(this);
        }

        private void closeTimer_Tick(object sender, EventArgs e)
        {
            nStartInterval++;

            if (nStartInterval > SystemConfig.RemoteConfig.PicturePopup.CloseTime)
                this.Close();
        }

        //private void PicturePopupFm_Paint(object sender, PaintEventArgs e)
        //{
        //    Brush lineBrush = new SolidBrush(m_PopupColor);
        //    e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, this.Width, 3));
        //    e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, 3, this.Height));
        //    e.Graphics.FillRectangle(lineBrush, new Rectangle(0, this.Height - 3, this.Width, this.Height));
        //    e.Graphics.FillRectangle(lineBrush, new Rectangle(this.Width - 3, 0, this.Width, this.Height));

        //}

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
            //e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, pnlLeft.Width, 4));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlLeft.Height - 4, pnlLeft.Width, pnlLeft.Height));
        }

        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(m_PopupColor);
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlBottom.Height - 4, pnlBottom.Width, pnlBottom.Height));
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(m_PopupColor);
            e.Graphics.FillRectangle(lineBrush, new Rectangle(pnlRight.Width - 4, 0, pnlRight.Width, pnlRight.Height));
            //e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, pnlRight.Width, 4));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlRight.Height - 4, pnlRight.Width, pnlRight.Height));
        }


        private void PicturePopupFm_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);

        }

        private void PicturePopupFm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }

        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X - picLogPicture.Location.X - 1, -e.Y - picLogPicture.Location.Y - 1);
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X - panel1.Location.X - 1, -e.Y - panel1.Location.Y - 1);
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X - pictureBox2.Location.X - 1, -e.Y - pictureBox2.Location.Y - 1);
        }

        private void ctmRegPicture_Click(object sender, EventArgs e)
        {
            byte[] d_picture;
            int l_picture;

            if (picLogPicture.Image != null && UID > 0)
            {
                byte[] imgArr;
                MemoryStream ms = new MemoryStream();
                picLogPicture.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                imgArr = ms.ToArray();

                if (imgArr.Length <= SIZE.PICTURE)
                {
                    // DB에 저장할 데이타 생성
                    d_picture = new byte[SIZE.PICTURE_BUFF];
                    Buffer.BlockCopy(Encoding.Default.GetBytes("JPG"), 0, d_picture, 0, 3);
                    Buffer.BlockCopy(BitConverter.GetBytes(imgArr.Length), 0, d_picture, 4, 4);
                    Buffer.BlockCopy(imgArr, 0, d_picture, 8, imgArr.Length);
                    l_picture = imgArr.Length + Marshal.SizeOf(new Picture_header());
                }
                else
                {
                    // 이미지 줄이기
                    Bitmap nimg = new Bitmap((Image)picLogPicture.Image.Clone());
                    //Bitmap newImage = new Bitmap(320, 240);
                    Bitmap newImage = new Bitmap(160, 120);
                    using (Graphics gr = Graphics.FromImage(newImage))
                    {
                        gr.SmoothingMode = SmoothingMode.HighQuality;
                        gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                        gr.DrawImage(nimg, new Rectangle(0, 0, 160, 120));
                    }
                    picLogPicture.Image = newImage;
                    picLogPicture.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    imgArr = ms.ToArray();

                    //if (imgArr.Length <= SIZE.PICTURE)
                    //{  // DB에 저장할 데이타 생성
                    d_picture = new byte[SIZE.PICTURE_BUFF];
                    Buffer.BlockCopy(Encoding.Default.GetBytes("JPG"), 0, d_picture, 0, 3);
                    Buffer.BlockCopy(BitConverter.GetBytes(imgArr.Length), 0, d_picture, 4, 4);
                    Buffer.BlockCopy(imgArr, 0, d_picture, 8, imgArr.Length);
                    l_picture = imgArr.Length + Marshal.SizeOf(new Picture_header());
                    //}

                }

                DBFunction dbFunc = new DBFunction();
                UserPicture up = dbFunc.GetUserPictuer(UID);
                if (up == null)
                {
                    int longSize = 4;
                    byte retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                                "L_UID", UDBClient.DefColType.COL_LONG, UID, longSize,
                                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, l_picture);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show("[W:iUserPicture] Fail to Regist Employe");
                    }
                }
                else
                {
                    string strQ = string.Format("Where L_UID={0}", UID);
                    int longSize = 4;
                    byte retVal = SocketManager.UDBClient.dbRecordUpdate("iUserPicture", 1, strQ,
                                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, l_picture);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show("[W:iUserPicture] Fail to Regist Employe");
                    }
                }
            }
        }




    }

    public class PicturePopup
    {
        /// <summary>
        /// 실시간 인증 사진 팝업
        /// </summary>
        public static RealTimePicture RealTime { get; set; }

        /// <summary>
        /// 인증로그 클릭 사진 팝업
        /// </summary>
        public static ListClickPicture ListClick { get; set; }

        /// <summary>
        /// 0: RealTime , 1: Click
        /// </summary>
        public static int LastPopup { get; set; }

    }

    /// <summary>
    /// 실시간 인증 사진 팝업
    /// </summary>
    public class RealTimePicture
    {
        /// <summary>
        /// 실시간 인증 사진 알람 리스트
        /// </summary>
        private static List<PicturePopupFm> PopupList = new List<PicturePopupFm>();

        public void Insert(PicturePopupFm dlg)
        {
            PopupList.Insert(0, dlg);
        }

#if USC_Univ
        public void Insert(int tid, int uid, string name, string unique, string msg, string eventtime, byte[] buff)
        {
            PicturePopupFm picPopupDlg = new PicturePopupFm();
            picPopupDlg.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
            picPopupDlg.TID = tid;
            picPopupDlg.UID = uid;
            picPopupDlg.Name = name;
            picPopupDlg.Unique = unique;
            picPopupDlg.UserMessage = msg;

            picPopupDlg.EventTime = eventtime; ;
            picPopupDlg.DataBuff = buff;
            PopupList.Insert(0, picPopupDlg);
        }
#else
        public void Insert(int tid, int uid, string name, string eventtime, byte[] buff)
        {
            PicturePopupFm picPopupDlg = new PicturePopupFm();
            picPopupDlg.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
            picPopupDlg.TID = tid;
            picPopupDlg.UID = uid;
            picPopupDlg.Name = name;
            picPopupDlg.EventTime = eventtime; ;
            picPopupDlg.DataBuff = buff;
            PopupList.Insert(0, picPopupDlg);
        }
#endif


        public void Show()
        {
            Show(0);
        }

        private void Show(int index)
        {
            PicturePopupFm picPoup = PopupList[0];
            // 폼 위치 지정
            if (SystemConfig.RemoteConfig.PicturePopup.AutoPostion)
                picPoup.PopLocation = new Point(0, 0);
            else
                picPoup.PopLocation = new Point(SystemConfig.RemoteConfig.PicturePopup.PosX, SystemConfig.RemoteConfig.PicturePopup.PosY);

            // 폼 사이즈 지정 
            if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 1)
                picPoup.PopSize = new Size(310, 375);
            else if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 2)
                //picPoup.PopSize = new Size(340, 395); //400, 440
                picPoup.PopSize = new Size((int)(285 * 1.5), (int)(355 * 1.5));
            else // 기본 0 값
                picPoup.PopSize = new Size(285, 355);

            if (SystemConfig.RemoteConfig.PicturePopup.TopMost)
                picPoup.TopMost = true;

            picPoup.Show();


            SetAutoLocation();
        }

        private static void SetAutoLocation()
        {
            if (SystemConfig.RemoteConfig.PicturePopup.AutoPostion)
            {
                int nWidth = 0;
                int nHeight = 0;
                if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 1)
                {
                    //nWidth = 310;
                    //nHeight = 375;

                    nWidth = (int)(285 * 1.2);
                    nHeight = (int)(355 * 1.2);
                }
                else if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 2)
                {
                    //nWidth = 340; //400
                    //nHeight = 395; //440

                    nWidth = (int)(285 * 1.5); //400
                    nHeight = (int)(355 * 1.5); //440

                }
                else // 기본 0 값
                {
                    nWidth = 285;
                    nHeight = 355;
                }

                int nScreenWidth = Screen.PrimaryScreen.Bounds.Width;

                int nXPos = 0;
                int nYPos = 0;
                for (int i = 0; i < PopupList.Count; i++)
                {
                    PicturePopupFm picPoup = PopupList[i];
                    picPoup.Size = new Size(nWidth, nHeight);

                    if (i == 0)
                        nXPos = 0;
                    else
                    {
                        nXPos += nWidth;
                        picPoup.UpdateColor(false);
                    }
                    if (nScreenWidth < nXPos + nWidth)
                    {
                        nXPos = 0;
                        nYPos += nHeight;
                    }

                    picPoup.Location = new Point(nXPos, nYPos);

                }
            }
        }

        public PicturePopupFm Get(int index)
        {
            if (PopupList.Count > 0)
                return PopupList[index];
            return null;
        }

        public PicturePopupFm Get(string eventTime)
        {
            foreach (PicturePopupFm item in PopupList)
            {
                if (item.EventTime == eventTime)
                    return item;
            }
            return null;
        }

        public void Close(int index)
        {
            PopupList[index].Dispose();
            PopupList[index].Close();
            PopupList.RemoveAt(index);
        }

        void picPopupDlg_onClose(PicturePopupFm obj)
        {
            PopupList.Remove(obj);

            SetAutoLocation();
        }

        public void Remove(PicturePopupFm obj)
        {
            PopupList.Remove(obj);
        }

        public bool Contains(string eventTime)
        {
            foreach (PicturePopupFm item in PopupList)
            {
                if (item.EventTime == eventTime)
                    return true;
            }
            return false;
        }

        public int Count
        {
            get { return PopupList.Count; }
        }
    }

    // ----------------------------------------------------------------------------------------------------------------------------------------//

    /// <summary>
    /// 리스트 클릭 시 사진 팝업
    /// </summary>
    public class ListClickPicture
    {
        private PicturePopupFm ClickPicPopup;

        private int IncreasingCount;
        public int TID { get; set; }
        public int UID { get; set; }
        public string Name { get; set; }
        public string EventTime { get; set; }
        public byte[] DataBuff { get; set; }

        public void Update(int tid, int uid, string name, string eventtime, byte[] buff)
        {
            if (ClickPicPopup == null || IncreasingCount > 10)
            {
                IncreasingCount = 0;

                if (ClickPicPopup != null)
                    ClickPicPopup.Close();
                ClickPicPopup = new PicturePopupFm();
                //ClickPicPopup.TopMost = true;
                ClickPicPopup.onClose += new PicturePopupFm.CloseDelegate(ClickPicPopup_onClose);
            }

            IncreasingCount++;

            ClickPicPopup.TID = TID = tid;
            ClickPicPopup.UID = UID = uid;
            ClickPicPopup.Name = Name = name;
            ClickPicPopup.EventTime = EventTime = eventtime;
            ClickPicPopup.DataBuff = buff;
            ClickPicPopup.UpdateInfo();
        }

        void ClickPicPopup_onClose(PicturePopupFm obj)
        {
            TID = 0;
            UID = 0;
            Name = "";
            EventTime = "";
            DataBuff = null;
            ClickPicPopup = null;
        }

        public void Show()
        {
            ClickPicPopup.UpdatePicture(DataBuff);

            if (ClickPicPopup != null)
            {
                if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 1)
                    ClickPicPopup.PopSize = new Size(325, 395);
                else if (SystemConfig.RemoteConfig.PicturePopup.PopupSize == 2)
                    //ClickPicPopup.PopSize = new Size(355, 415);
                    ClickPicPopup.PopSize = new Size((int)(285 * 1.5), (int)(355 * 1.5));
                else
                    ClickPicPopup.PopSize = new Size(285, 355);

                int nScreenWidth = Screen.PrimaryScreen.Bounds.Width;
                int nXPos = Global.MainFormLocation.X;
                //ClickPicPopup.PopLocation = new Point(nXPos + Global.MainFormSize.Width - 300, Global.MainFormLocation.Y + 90);
                ClickPicPopup.PopLocation = new Point(nXPos + Global.MainFormSize.Width - ClickPicPopup.PopSize.Width, Global.MainFormLocation.Y + 90);
                //PicturePopup.ClickPicPopup.Location = new Point(Global.MainFormLocation.X , Global.MainFormLocation.Y  + 50);

                ClickPicPopup.TopMost = true;

                ClickPicPopup.Show();
            }

            /*
            int nScreenWidth = Screen.PrimaryScreen.Bounds.Width;
            int nXPos = Global.MainFormLocation.X;
            PicturePopup.ClickPicPopup.PopLocation = new Point(nScreenWidth - this.Width, Global.MainFormLocation.Y + 50);
            //PicturePopup.ClickPicPopup.Location = new Point(Global.MainFormLocation.X , Global.MainFormLocation.Y  + 50);
            PicturePopup.ClickPicPopup.Show();
            */
        }
    }
}
