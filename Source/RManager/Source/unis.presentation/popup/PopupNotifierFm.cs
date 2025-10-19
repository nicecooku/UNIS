using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.popup
{
    public partial class PopupNotifierFm : Form
    {
        private bool mouseOnClose = false;
        private bool mouseOnLink = false;
        private bool mouseOnOptions = false;
        private int heightOfTitle;
        private bool mouseinside = false;
        public bool painting_require = false;

        public event EventHandler CloseClick;

        #region GDI objects

        private bool gdiInitialized = false;
        private Rectangle rcBody;
        private Rectangle rcHeader;
        private Rectangle rcForm;
        private Rectangle RectClose1;
        private LinearGradientBrush brushBody;
        private LinearGradientBrush brushHeader;
        private Brush brushButtonHover;
        private Pen penButtonBorder;
        private Pen penContent;
        private Pen penBorder;
        private Brush brushForeColor;
        private Brush brushLinkHover;
        private Brush brushContent;
        private Brush brushTitle;
        public Boolean paintreq = false;

        Dictionary<string, string> _item = new Dictionary<string, string>();
        //  public List<string> _item = new List<string>();
        public int cont_post;
        public int frm_hight = 70;
        public int frm_wide = 1280;
        int spacing = 50;
        public List<long> timelist_data = new List<long>();
        public List<string> message_type_show = new List<string>();
        public List<string> message_cont_show = new List<string>();
        public List<Image> message_image_show = new List<Image>();

        #endregion

        private bool disposed = false;

        private bool isAppearing = true;
        private bool mouseIsOn = false;
        private int maxPosition;
        private double maxOpacity;
        private int posStart;
        private int posStop;
        private double opacityStart;
        private double opacityStop;
        private System.Diagnostics.Stopwatch sw;
        public List<long> timelist = new List<long>();

        public List<long> timelist_wait = new List<long>();

        public List<string> message_type = new List<string>();
        public List<string> message_cont = new List<string>();
        public List<Image> message_image = new List<Image>();

        public List<string> message_type_wait = new List<string>();
        public List<string> message_cont_wait = new List<string>();
        public List<Image> message_image_wait = new List<Image>();


        const int w_t = 280; //280;
        const int h_t = 50;

        private int posCurrent = 0;
        bool animation_working = false;

        #region Properties

        [Category("Header"), DefaultValue(typeof(Color), "ControlDark")]
        [Description("Color of the window header.")]
        public Color HeaderColor { get; set; }

        [Category("Appearance"), DefaultValue(typeof(Color), "Control")]
        [Description("Color of the window background.")]
        public Color BodyColor { get; set; }

        [Category("Title"), DefaultValue(typeof(Color), "Gray")]
        [Description("Color of the title text.")]
        public Color TitleColor { get; set; }

        [Category("Content"), DefaultValue(typeof(Color), "ControlText")]
        [Description("Color of the content text.")]
        public Color ContentColor { get; set; }

        [Category("Appearance"), DefaultValue(typeof(Color), "WindowFrame")]
        [Description("Color of the window border.")]
        public Color BorderColor { get; set; }

        [Category("Buttons"), DefaultValue(typeof(Color), "WindowFrame")]
        [Description("Border color of the close and options buttons when the mouse is over them.")]
        public Color ButtonBorderColor { get; set; }

        [Category("Buttons"), DefaultValue(typeof(Color), "Highlight")]
        [Description("Background color of the close and options buttons when the mouse is over them.")]
        public Color ButtonHoverColor { get; set; }

        [Category("Content"), DefaultValue(typeof(Color), "HotTrack")]
        [Description("Color of the content text when the mouse is hovering over it.")]
        public Color ContentHoverColor { get; set; }

        [Category("Appearance"), DefaultValue(50)]
        [Description("Gradient of window background color.")]
        public int GradientPower { get; set; }

        [Category("Content")]
        [Description("Font of the content text.")]
        public Font ContentFont { get; set; }

        [Category("Header")]
        [Description("Font of the title.")]
        public Font HeaderFont { get; set; }


        [Category("Title")]
        [Description("Font of the title.")]
        public Font TitleFont { get; set; }

        [Category("Image")]
        [Description("Size of the icon image.")]
        public Size ImageSize
        {
            get
            {
                if (imageSize.Width == 0)
                {
                    if (Image != null)
                    {
                        return Image.Size;
                    }
                    else
                    {
                        return new Size(0, 0);
                    }
                }
                else
                {
                    return imageSize;
                }
            }
            set { imageSize = value; }
        }

        public void ResetImageSize()
        {
            imageSize = Size.Empty;
        }

        private bool ShouldSerializeImageSize()
        {
            return (!imageSize.Equals(Size.Empty));
        }

        private Size imageSize = new Size(0, 0);

        [Category("Image")]
        [Description("Icon image to display.")]
        public Image Image { get; set; }

        [Category("Header"), DefaultValue(true)]
        [Description("Whether to show a 'grip' image within the window header.")]
        public bool ShowGripText { get; set; }

        [Category("Header")]
        [Description("Title text to display.")]
        public string HeaderText { get; set; }


        [Category("Header")]
        [Description("Padding of title text.")]
        public Padding HeaderPadding { get; set; }

        [Category("Behavior"), DefaultValue(true)]
        [Description("Whether to scroll the window or only fade it.")]
        public bool Scroll { get; set; }

        [Category("Content")]
        [Description("Content text to display.")]
        public string ContentText { get; set; }

        [Category("Title")]
        [Description("Title text to display.")]
        public string TitleText { get; set; }



        [Category("Title")]
        [Description("Padding of title text.")]
        public Padding TitlePadding { get; set; }

        private void ResetTitlePadding()
        {
            TitlePadding = Padding.Empty;
        }

        private bool ShouldSerializeTitlePadding()
        {
            return (!TitlePadding.Equals(Padding.Empty));
        }

        [Category("Content")]
        [Description("Padding of content text.")]
        public Padding ContentPadding { get; set; }

        private void ResetContentPadding()
        {
            ContentPadding = Padding.Empty;
        }

        private bool ShouldSerializeContentPadding()
        {
            return (!ContentPadding.Equals(Padding.Empty));
        }

        [Category("Image")]
        [Description("Padding of icon image.")]
        public Padding ImagePadding { get; set; }

        private void ResetImagePadding()
        {
            ImagePadding = Padding.Empty;
        }

        private bool ShouldSerializeImagePadding()
        {
            return (!ImagePadding.Equals(Padding.Empty));
        }

        [Category("Header"), DefaultValue(9)]
        [Description("Height of window header.")]
        public int HeaderHeight { get; set; }

        [Category("Buttons"), DefaultValue(true)]
        [Description("Whether to show the close button.")]
        public bool ShowCloseButton { get; set; }

        [Category("Buttons"), DefaultValue(false)]
        [Description("Whether to show the options button.")]
        public bool ShowOptionsButton { get; set; }

        [Category("Behavior")]
        [Description("Context menu to open when clicking on the options button.")]
        public ContextMenuStrip OptionsMenu { get; set; }

        [Category("Behavior"), DefaultValue(3000)]
        [Description("Time in milliseconds the window is displayed.")]
        public int Delay { get; set; }

        [Category("Behavior"), DefaultValue(1000)]
        [Description("Time in milliseconds needed to make the window appear or disappear.")]
        public int AnimationDuration { get; set; }

        [Category("Behavior"), DefaultValue(10)]
        [Description("Interval in milliseconds used to draw the animation.")]
        public int AnimationInterval { get; set; }

        [Category("Appearance")]
        [Description("Size of the window.")]
        public Size Size { get; set; }

        #endregion
        public PopupNotifierFm()
        {
            InitializeComponent();

            HeaderColor = SystemColors.ControlDark;
            BodyColor = SystemColors.Control;
            TitleColor = System.Drawing.Color.Gray;
            ContentColor = SystemColors.ControlText;
            BorderColor = SystemColors.WindowFrame;
            ButtonBorderColor = SystemColors.WindowFrame;
            ButtonHoverColor = SystemColors.Highlight;
            ContentHoverColor = SystemColors.HotTrack;
            GradientPower = 50;
            ContentFont = SystemFonts.DialogFont;
            TitleFont = SystemFonts.CaptionFont;
            ShowGripText = true;
            Scroll = true;
            TitlePadding = new Padding(0);
            ContentPadding = new Padding(0);
            ImagePadding = new Padding(0);
            HeaderHeight = 9;
            ShowCloseButton = true;
            ShowOptionsButton = false;
            Delay = 3000;
            AnimationInterval = 20;
            AnimationDuration = 1000;
            //Size = new Size(400, 100);
             
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
        }

        public void InitFornt(Font font)
        {
            HeaderText = "UNIS " + MultiLanguage.GetText(MultiLanUnique.TDS_NOTIFICATION);
        }
        /// <summary>
        /// Gets the rectangle of the options button.
        /// </summary>
        private Rectangle RectOptions
        {
            get { return new Rectangle(this.Size.Width - 5 - 16, HeaderHeight + 3 + 16 + 5, 16, 16); }
        }

        private void PopupNotifierFm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                mouseOnClose = false;
                mouseOnLink = false;
                mouseOnOptions = false;
            }
        }

        private void PopupNotifierFm_MouseEnter(object sender, EventArgs e)
        {
            mouseinside = true;
            Invalidate();

            if (isAppearing)
            {
                timer1.Stop();
            }
        }

        private void PopupNotifierFm_MouseLeave(object sender, EventArgs e)
        {
            mouseinside = false;
            Invalidate();

            if (this.Visible)
            {
                timer1.Start();
            }
        }

        private void PopupNotifierFm_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.ShowCloseButton)
            {
                mouseOnClose = RectClose1.Contains(e.X, e.Y);
            }
            if (this.ShowOptionsButton)
            {
                mouseOnOptions = RectOptions.Contains(e.X, e.Y);
            }
            mouseOnLink = RectContentText.Contains(e.X, e.Y);
            Invalidate();
        }

        private void PopupNotifierFm_MouseUp(object sender, MouseEventArgs e)
        {
 
        }

        private void PopupNotifierFm_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.X > this.Size.Width - 5 - 16 & e.X < this.Size.Width - 5 & e.Y > 2 & e.Y < 18)
            {
                _Hide();
            }
        }

        private void PopupNotifierFm_Paint(object sender, PaintEventArgs e)
        {
            if (true == painting_require)
            {

                // draw window
                if (cont_post == 1)
                {
                    rcBody = new Rectangle(0, 0, this.Size.Width+1, frm_hight);
                    rcHeader = new Rectangle(0, 0, this.Size.Width+1, HeaderHeight);
                    RectClose1 = new Rectangle(this.Size.Width - 5 - 16, 2, 16, 16);

                }
                else
                {
                    rcBody = new Rectangle(0, 0, this.Size.Width+1, ((cont_post) * 75));
                    rcHeader = new Rectangle(0, 0, this.Size.Width+1, HeaderHeight);
                    RectClose1 = new Rectangle(this.Size.Width - 5 - 16, 2, 16, 16);

                }

                Brush brushBody = new SolidBrush(BodyColor);
                Brush brushHeader = new SolidBrush(HeaderColor);
                e.Graphics.FillRectangle(brushBody, rcBody);
                e.Graphics.FillRectangle(brushHeader, rcHeader);

                //   System.Diagnostics.Debug.WriteLine("paint called");
                for (int i = 0; i < cont_post; i++)
                {
                    ShowContent(e, _item, i);
                }
            }
        }

        public void IncreaseHight(int current_heightvalue)
        {
            this.Height = Screen.PrimaryScreen.WorkingArea.Bottom - current_heightvalue;
        }

        bool paint_once = true;

        private void ShowContent(PaintEventArgs e, Dictionary<string, string> _item, int cont_position)
        {

            brushButtonHover = new SolidBrush(ButtonHoverColor);
            penButtonBorder = new Pen(ButtonBorderColor);
            penContent = new Pen(ContentColor, 2);
            penBorder = new Pen(BorderColor);
            brushForeColor = new SolidBrush(ForeColor);
            brushLinkHover = new SolidBrush(ContentHoverColor);
            brushContent = new SolidBrush(ContentColor);
            brushTitle = new SolidBrush(TitleColor);
            Pen pen_divde = new Pen(Color.White);
            gdiInitialized = true;


            //Dispatcher Test
            if (ShowGripText)
            {
                e.Graphics.DrawString(HeaderText, HeaderFont, brushTitle, (int)((rcHeader.X)), (int)(rcHeader.Y) + 2);
            }


            //paint of close button
            if (ShowCloseButton)
            {
                if (mouseOnClose)
                {
                    e.Graphics.FillRectangle(brushButtonHover, RectClose1);
                    e.Graphics.DrawRectangle(penButtonBorder, RectClose1);
                }
                if (mouseinside == true)
                {
                    e.Graphics.DrawLine(penContent, RectClose1.Left + 4, RectClose1.Top + 4, RectClose1.Right - 4, RectClose1.Bottom - 4);
                    e.Graphics.DrawLine(penContent, RectClose1.Left + 4, RectClose1.Bottom - 4, RectClose1.Right - 4, RectClose1.Top + 4);
                }
            }

            // draw icon
            if (Image != null)
            {
                e.Graphics.DrawImage(message_image_show[cont_position], ImagePadding.Left, HeaderHeight + ImagePadding.Top + (spacing * cont_position), ImageSize.Width, ImageSize.Height);

            }

            // calculate height of title
            heightOfTitle = (int)e.Graphics.MeasureString("A", TitleFont).Height;
            int titleX = TitlePadding.Left;
            if (Image != null)
            {
                titleX += ImagePadding.Left + ImageSize.Width + ImagePadding.Right;
            }

            // draw message type

            e.Graphics.DrawString(message_type_show[cont_position], TitleFont, brushTitle, titleX + 5, HeaderHeight + TitlePadding.Top + (spacing * cont_position));
            //draw message detail;

            int maxChar = 40;
            byte [] bArry = Common.GetBytes(message_cont_show[cont_position]);

            string str1="";
            string str2="";
            if(bArry.Length <= maxChar)
            {
                str1 = Common.GetString(bArry, 0, bArry.Length);
                e.Graphics.DrawString(str1, ContentFont, brushContent, titleX + 5, HeaderHeight + 18 + TitlePadding.Top + (spacing * cont_position));
            }
            else 
            {
                str1 = Common.GetString(bArry, 0, maxChar);
                if (str1.Substring(str1.Length-1).IndexOf('?') >= 0)
                {
                    maxChar ++;
                    if (bArry.Length > maxChar) str1 = Common.GetString(bArry, 0, maxChar); // 한글인경우 마지막 글자가 깨지 않도록 한다.
                }
                e.Graphics.DrawString(str1, ContentFont, brushContent, titleX + 5, HeaderHeight + 18 + TitlePadding.Top + (spacing * cont_position));
                str2 = Common.GetString(bArry, maxChar, bArry.Length-maxChar);
                if(str2.Length > 0) e.Graphics.DrawString(str2, ContentFont, brushContent, titleX + 5, HeaderHeight + 28 + TitlePadding.Top + (spacing * cont_position)+3);
            }

            /*
            int temp_string_length = message_cont_show[cont_position].Length;

            string tmp = message_cont_show[cont_position].Substring(0, maxChar);

            if (temp_string_length <= maxChar)
            {
                e.Graphics.DrawString(message_cont_show[cont_position].Substring(0, temp_string_length), ContentFont, brushContent, titleX + 5, HeaderHeight + 18 + TitlePadding.Top + (spacing * cont_position));
            }
            else
            {
                string str = message_cont_show[cont_position];
                int next_string_length = temp_string_length - maxChar;
                int idx = str.Substring(maxChar, next_string_length).IndexOf(' ');

                if (idx > 3 || idx == -1)
                {
                    str = message_cont_show[cont_position].Substring(0, maxChar) + "-";
                    idx = 0;
                }
                else
                {
                    str = message_cont_show[cont_position].Substring(0, maxChar + idx);
                    next_string_length -= idx;
                }

                e.Graphics.DrawString(str, ContentFont, brushContent, titleX + 5, HeaderHeight + 18 + TitlePadding.Top + (spacing * cont_position));

                if (next_string_length > 0)
                {
                    str = message_cont_show[cont_position].Substring(maxChar + idx).Trim();
                    e.Graphics.DrawString(str, ContentFont, brushContent, titleX + 5, HeaderHeight + 28 + TitlePadding.Top + (spacing * cont_position));
                }
            }
            */
            //   e.Graphics.DrawString(ContentText, ContentFont, brushContent, RectContentText);
            if (cont_position > 0)
            {
                Point start_point = new Point(ImagePadding.Left, 19 + (50 * cont_position));
                Point end_point = new Point(ImagePadding.Left + 260, 19 + (50 * cont_position));
                e.Graphics.DrawLine(pen_divde, start_point, end_point);
            }
        }


        private int AddValueMax255(int input, int add)
        {
            return (input + add < 256) ? input + add : 255;
        }

        /// <summary>
        /// Subtract two values but do not returns a value below 0.
        /// </summary>
        /// <param name="input">first value</param>
        /// <param name="ded">value to subtract</param>
        /// <returns>first value minus second value</returns>
        private int DedValueMin0(int input, int ded)
        {
            return (input - ded > 0) ? input - ded : 0;
        }

        /// <summary>
        /// Returns a color which is darker than the given color.
        /// </summary>
        /// <param name="color">Color</param>
        /// <returns>darker color</returns>
        private Color GetDarkerColor(Color color)
        {
            return System.Drawing.Color.FromArgb(255, DedValueMin0((int)color.R, GradientPower), DedValueMin0((int)color.G, GradientPower), DedValueMin0((int)color.B, GradientPower));
        }

        /// <summary>
        /// Returns a color which is lighter than the given color.
        /// </summary>
        /// <param name="color">Color</param>
        /// <returns>lighter color</returns>
        private Color GetLighterColor(Color color)
        {
            return System.Drawing.Color.FromArgb(255, AddValueMax255((int)color.R, GradientPower), AddValueMax255((int)color.G, GradientPower), AddValueMax255((int)color.B, GradientPower));
        }

        /// <summary>
        /// Gets the rectangle of the content text.
        /// </summary>
        private RectangleF RectContentText
        {
            get
            {
                if (Image != null)
                {
                    return new RectangleF(
                        ImagePadding.Left + ImageSize.Width + ImagePadding.Right + ContentPadding.Left,
                        HeaderHeight + TitlePadding.Top + heightOfTitle + TitlePadding.Bottom + ContentPadding.Top,
                        this.Size.Width - ImagePadding.Left - ImageSize.Width - ImagePadding.Right - ContentPadding.Left - ContentPadding.Right - 16 - 5,
                        this.Size.Height - HeaderHeight - TitlePadding.Top - heightOfTitle - TitlePadding.Bottom - ContentPadding.Top - ContentPadding.Bottom - 1);
                }
                else
                {
                    return new RectangleF(
                        ContentPadding.Left,
                        HeaderHeight + TitlePadding.Top + heightOfTitle + TitlePadding.Bottom + ContentPadding.Top,
                        this.Size.Width - ContentPadding.Left - ContentPadding.Right - 16 - 5,
                        this.Size.Height - HeaderHeight - TitlePadding.Top - heightOfTitle - TitlePadding.Bottom - ContentPadding.Top - ContentPadding.Bottom - 1);
                }
            }
        }

        /// <summary>
        /// gets the rectangle of the close button.
        /// </summary>
        private Rectangle RectClose
        {
            get { return new Rectangle(this.Size.Width - 5 - 16, HeaderHeight + 3, 16, 16); }
        }

        private void PopupNotifierFm_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
        /// <summary>
        /// Free all GDI objects.
        /// </summary>
        private void DisposeGDIObjects()
        {
            if (gdiInitialized)
            {
                brushBody.Dispose();
                brushHeader.Dispose();
                brushButtonHover.Dispose();
                penButtonBorder.Dispose();
                penContent.Dispose();
                penBorder.Dispose();
                brushForeColor.Dispose();
                brushLinkHover.Dispose();
                brushContent.Dispose();
                brushTitle.Dispose();
            }
        }

        private long getcurrenttime()
        {
            return (DateTime.Now.ToFileTime() / 10000000);
        }

        /// <summary>
        /// Show the notification window if it is not already visible.
        /// If the window is currently disappearing, it is shown again.
        /// </summary>
        int fresh_count = 0;
        int pop_show_time = 10;   //sec
        bool do_once = true;
        private Object thisLock = new Object();
        List<Image> image_type = new List<Image>();

        public void Show(string strTitle, string strContent, int nTimeToShow, int nTimeToStay, int nTimeToHide, int notify, Image imageshow)
        {
            if (!SystemConfig.RemoteConfig.General.SystemSyncMonitor) return;

            System.Diagnostics.Debug.WriteLine("New message to show");

            isAppearing = true;
            do_once = true; // Show 할때마다 타이머 초기화 하기위한 임시 코드
            if (do_once == true)
            {
                timer1.Enabled = false;
                this.Opacity = 1;
                this.Show();
                do_once = false;
                animation_working = false;

            }

            //       tmrAnimation.Stop();

            if (timelist.Count > 4)
            {
                timelist_wait.Add(getcurrenttime());
                message_cont_wait.Add(strTitle);
                message_type_wait.Add(strContent);
                message_image_wait.Add(imageshow);
            }
            else
            {
                timelist.Add(pop_show_time + getcurrenttime());
                message_type.Add(strTitle);
                message_cont.Add(strContent);
                message_image.Add(imageshow);

            }



            this.cont_post = timelist.Count;
            this.timelist_data = timelist;
            this.message_cont_show = message_cont;
            this.message_type_show = message_type;
            this.message_image_show = message_image;


            if (timer1.Enabled == false)
            {
                timer1.Enabled = true;
                //timer1.Interval = pop_show_time * (1000);  //milisecond
                timer1.Interval = nTimeToShow * (1000);  //milisecond

            }


            if (timelist_wait.Count == 0)
            {
                RefreshForm(true);
            }


        }

        private void RefreshForm(bool anim)
        {

            //   tmrAnimation.Stop();

            Size = new Size(w_t, 20 + (h_t * timelist.Count));

            System.Diagnostics.Debug.WriteLine(timelist.Count);
            if (anim == false)
            {
                //while going down content need to be refreshed first then and then displayed on screen 
                this.Refresh();
                this.Size = Size;
            }
            else
            {
                //while animation is on form size refresh not require 
                this.Size = Size;
            }

            this.painting_require = false;

            if (Scroll == true & anim == true)
            {
                if (animation_working == true)
                {
                    posStart = posCurrent;
                    System.Diagnostics.Debug.WriteLine("Postion start ");
                    System.Diagnostics.Debug.WriteLine(posStart);

                    posStop = Screen.PrimaryScreen.WorkingArea.Bottom - (this.Size.Height);

                }
                else
                {
                    posStart = Screen.PrimaryScreen.WorkingArea.Bottom - (h_t * (timelist.Count - 1) + 20);
                    posStop = Screen.PrimaryScreen.WorkingArea.Bottom - (this.Size.Height);
                }
            }
            else
            {
                posStart = Screen.PrimaryScreen.WorkingArea.Bottom - (this.Size.Height);
                posStop = Screen.PrimaryScreen.WorkingArea.Bottom - (this.Size.Height);
            }

            opacityStart = 1;
            opacityStop = 1;

            this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Right - this.Size.Width - 1, posStart);
            System.Diagnostics.Debug.WriteLine("value at refresh");
            System.Diagnostics.Debug.WriteLine(this.Location.Y.ToString());



            if (anim == true)
            {
                animation_working = true;
                this.Opacity = 1;
                tmrAnimation.Interval = AnimationInterval;
                tmrAnimation.Start();
                sw = System.Diagnostics.Stopwatch.StartNew();
                System.Diagnostics.Debug.WriteLine("Animation started.");
            }
            else
            {
                this.Opacity = 1;
            }

            this.painting_require = true;
            // referesh require to fill netw
        }


        private Object timerLock = new Object();

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;


            if (timelist.Count > 0)
            {

                for (int i = 0; i < timelist.Count; i++)
                {
                    if (timelist[i] <= getcurrenttime())
                    {

                        timelist.RemoveAt(i);
                        message_cont.RemoveAt(i);
                        message_type.RemoveAt(i);
                        message_image.RemoveAt(i);


                        i--;
                    }
                }
                System.Diagnostics.Debug.WriteLine("Current timeout removed list count" + timelist.Count);
                int temp_count = 5 - timelist.Count;
                for (int j = 0; j < temp_count; j++)
                {
                    if (timelist_wait.Count > 0)
                    {

                        timelist.Add(getcurrenttime() + pop_show_time);
                        message_type.Add(message_cont_wait[0]);
                        message_cont.Add(message_type_wait[0]);
                        message_image.Add(message_image_wait[0]);

                        System.Diagnostics.Debug.WriteLine("waiting list count" + timelist_wait.Count);
                        System.Diagnostics.Debug.WriteLine(message_cont_wait[0]);
                        timelist_wait.RemoveAt(0);
                        message_cont_wait.RemoveAt(0);
                        message_type_wait.RemoveAt(0);
                        message_image_wait.RemoveAt(0);

                    }
                    else
                    {
                        break;
                    }

                }

                if (timelist.Count > 0)
                {

                    System.Diagnostics.Debug.WriteLine("showing list count" + timelist.Count);
                    int temp = (int)(timelist[0] - getcurrenttime()); ;

                    //if (temp > 0)
                    if (message_cont_wait.Count < 1)
                    {
                        System.Diagnostics.Debug.WriteLine("Next timeout of list update system" + temp);
                        timer1.Interval = (temp * 1000);
                        timer1.Enabled = true;
                    }

                    else
                    {
                        timer1.Interval = 1;
                        timer1.Enabled = true;
                    }


                }

                else
                {

                    //none

                }



            }

            else
            {
                //none
            }

            this.cont_post = timelist.Count;
            this.timelist_data = timelist;
            this.message_cont_show = message_cont;
            this.message_type_show = message_type;
            this.message_image_show = message_image;

            System.Diagnostics.Debug.WriteLine("refresh from function called" + timelist.Count);

            RefreshForm(false);
            // while coming down downpart is cut and then bought down cause flicks

            // Clearing form
            //  this.Show();
            if (timelist.Count == 0)
            {

                animation_working = false;
                sw.Reset();
                tmrAnimation.Stop();
                do_once = true;
                this.Hide();
                System.Diagnostics.Debug.WriteLine("from hide call");
                isAppearing = false;
            }



            //  listBox1.DataSource = null;

            //   listBox1.DataSource = timelist;
        }
        public void _Hide()
        {
            this.painting_require = false;
            //      System.Diagnostics.Debug.WriteLine("Animation stopped.");
            //     System.Diagnostics.Debug.WriteLine("Wait timer stopped.");

            tmrWait.Stop();

            animation_working = false;
            sw.Reset();
            tmrAnimation.Stop();
            do_once = true;
            this.Hide();
            //    System.Diagnostics.Debug.WriteLine("from hide call");
            isAppearing = false;
            this.cont_post = 0;
            this.timelist_data.Clear();
            this.message_cont_show.Clear();
            this.message_type_show.Clear();
            timelist.Clear(); ;
            timelist_wait.Clear();

            message_type.Clear();
            message_cont.Clear();
            message_image.Clear();

            message_type_wait.Clear();
            message_cont_wait.Clear();
            message_image_wait.Clear();
        }
        private void tmrAnimation_Tick(object sender, EventArgs e)
        {
            this.painting_require = false;

            long elapsed = sw.ElapsedMilliseconds;

            posCurrent = (int)(posStart + ((posStop - posStart) * elapsed / AnimationDuration));
            bool neg = (posStop - posStart) < 0;
            if ((neg && posCurrent < posStop) ||
                (!neg && posCurrent > posStop))
            {
                posCurrent = posStop;
            }



            this.IncreaseHight(posCurrent);
            this.Top = posCurrent;
            this.painting_require = true;

            //        System.Diagnostics.Debug.WriteLine(this.Top);


            if (elapsed > AnimationDuration)
            {

                animation_working = false;
                sw.Reset();
                tmrAnimation.Stop();
                //     System.Diagnostics.Debug.WriteLine("Animation stopped.");

            }
        }

        private void tmrWait_Tick(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Wait timer elapsed.");
            tmrWait.Stop();
            tmrAnimation.Interval = AnimationInterval;
            tmrAnimation.Start();
            sw.Stop();
            sw.Start();
            System.Diagnostics.Debug.WriteLine("Animation started.");
        }
            
        /*
        protected override void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing && this != null)
                {
                    this.Dispose();
                }
                disposed = true;
            }
            base.Dispose(disposing);
        }
        */
    }
}
