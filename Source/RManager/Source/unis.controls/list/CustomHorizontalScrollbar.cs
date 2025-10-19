using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;


namespace unis.controls
{

    [Designer(typeof(ScrollbarControlDesigner))]
    public class CustomHorizontalScrollbar : UserControl
    {

        protected Color moChannelColor = Color.Empty;
        protected Image moRightArrowImage = null;
        protected Image moLeftArrowImage = null;
        //protected Image moThumbArrowImage = null;
        //protected Image moThumbTopImage = null;
        //protected Image moThumbTopSpanImage = null;
        //protected Image moThumbBottomImage = null;
        //protected Image moThumbBottomSpanImage = null;
        protected Image moThumbMiddleImage = null;
        protected Image moThumbHighlightMiddleImage = null;
        private bool mouseScrollDown = false;

        protected int moLargeChange = 10;
        protected int moSmallChange = 1;
        protected int moMinimum = 0;
        protected int moMaximum = 100;
        protected int moValue = 0;
        private int nClickPoint;

        protected int moThumbLeft = 0;

        protected bool moAutoSize = false;

        private bool moThumbDown = false;
        private bool moThumbDragging = false;

        public new event EventHandler Scroll = null;
        public event EventHandler ValueChanged = null;

        const int m_nLeftArrowHeight = 15;
        const int m_nLeftArrowWidth = 15;
        const int m_nRightArrowHeight = 15;
        const int m_nRightArrowWidth = 15;

        private int GetThumbWidth()
        {
            int nTrackWidth = (this.Width - (m_nRightArrowWidth + m_nLeftArrowWidth));
            float fThumbWidth = ((float)LargeChange / (float)Maximum) * nTrackWidth;
            int nThumbWidth = (int)fThumbWidth;

            if (nThumbWidth > nTrackWidth)
            {
                nThumbWidth = nTrackWidth;
                fThumbWidth = nTrackWidth;
            }
            if (nThumbWidth < 56)
            {
                nThumbWidth = 56;
                fThumbWidth = 56;
            }

            return nThumbWidth;
        }

        public CustomHorizontalScrollbar()
        {
            InitializeComponent();

            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, true);

            moChannelColor = Color.FromArgb(51, 166, 3);
            RightArrowImage = Resource.vscroll_uparrow;
            LeftArrowImage = Resource.vscroll_downarrow;
            ThumbMiddleImage = Resource.vscroll_ThumbMiddle;
            ThumbHighlightMiddleImage = Resource.vscroll_ThumbMiddle;


            if (RightArrowImage == null)
                this.Height = 10;
            else
                this.Height = m_nRightArrowHeight;

            if (RightArrowImage == null || LeftArrowImage == null)
                base.MinimumSize = new Size(10, 10);
            else
                base.MinimumSize = new Size(m_nLeftArrowWidth + m_nRightArrowWidth + GetThumbWidth(), m_nRightArrowHeight);

        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Behavior"), Description("LargeChange")]
        public int LargeChange
        {
            get { return moLargeChange; }
            set
            {
                moLargeChange = value;
                Invalidate();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Behavior"), Description("SmallChange")]
        public int SmallChange
        {
            get { return moSmallChange; }
            set
            {
                moSmallChange = value;
                Invalidate();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Behavior"), Description("Minimum")]
        public int Minimum
        {
            get { return moMinimum; }
            set
            {
                moMinimum = value;
                Invalidate();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Behavior"), Description("Maximum")]
        public int Maximum
        {
            get { return moMaximum; }
            set
            {
                moMaximum = value;
                Invalidate();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Behavior"), Description("Value")]
        public int Value
        {
            get { return moValue; }
            set
            {
                moValue = value;

                int nTrackWidth = (this.Width - (m_nRightArrowWidth + m_nLeftArrowWidth));
                float fThumbWidth = ((float)LargeChange / (float)Maximum) * nTrackWidth;
                int nThumbWidth = (int)fThumbWidth;

                if (nThumbWidth > nTrackWidth)
                {
                    nThumbWidth = nTrackWidth;
                    fThumbWidth = nTrackWidth;
                }
                if (nThumbWidth < 56)
                {
                    nThumbWidth = 56;
                    fThumbWidth = 56;
                }

                //figure out value
                int nPixelRange = nTrackWidth - nThumbWidth;
                int nRealRange = (Maximum - Minimum) - LargeChange;
                float fPerc = 0.0f;
                if (nRealRange != 0)
                {
                    fPerc = (float)moValue / (float)nRealRange;

                }

                float fTop = fPerc * nPixelRange;
                moThumbLeft = (int)fTop;


                Invalidate();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Skin"), Description("Channel Color")]
        public Color ChannelColor
        {
            get { return moChannelColor; }
            set { moChannelColor = value; }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Skin"), Description("Up Arrow Graphic")]
        public Image RightArrowImage
        {
            get { return moRightArrowImage; }
            set { moRightArrowImage = value; }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Skin"), Description("Up Arrow Graphic")]
        public Image LeftArrowImage
        {
            get { return moLeftArrowImage; }
            set { moLeftArrowImage = value; }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Skin"), Description("Up Arrow Graphic")]
        public Image ThumbMiddleImage
        {
            get { return moThumbMiddleImage; }
            set { moThumbMiddleImage = value; }
        }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), Category("Skin"), Description("Up Arrow Graphic")]
        public Image ThumbHighlightMiddleImage
        {
            get { return moThumbHighlightMiddleImage; }
            set { moThumbHighlightMiddleImage = value; }
        }

        //public bool GrabScroll { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

            e.Graphics.DrawImage(LeftArrowImage, new Rectangle(new Point(0, 0), new Size(m_nLeftArrowWidth, this.Height)));
            e.Graphics.DrawImage(RightArrowImage, new Rectangle(new Point(this.Width - m_nRightArrowWidth, 0), new Size(m_nRightArrowWidth, this.Height)));

            Brush oBrush = new SolidBrush(moChannelColor);
            //Brush oWhiteBrush = new SolidBrush(Color.FromArgb(255, 255, 255));
            Brush oWhiteBrush = new SolidBrush(Color.FromArgb(33, 32, 40));

            //draw channel
            e.Graphics.FillRectangle(oBrush, new Rectangle(m_nLeftArrowWidth, 1, this.Width - m_nLeftArrowWidth - m_nRightArrowWidth, this.Height - 1));

            //draw middle            

            int nTrackWidth = (this.Width - (RightArrowImage.Width + LeftArrowImage.Width));
            float fThumbWidth = ((float)LargeChange / (float)Maximum) * nTrackWidth;
            int nMiddleWidth = (int)fThumbWidth;

            if (nMiddleWidth > nTrackWidth)
            {
                nMiddleWidth = nTrackWidth;
            }
            if (nMiddleWidth < 56)
            {
                nMiddleWidth = 56;
            }

            int nLeft = moThumbLeft;
            nLeft += LeftArrowImage.Width;

            if (mouseScrollDown)
                e.Graphics.DrawImage(ThumbHighlightMiddleImage, new Rectangle(nLeft, 1, nMiddleWidth /*56 / ThumbMiddleImage.Width*/, this.Height - 2));
            else
                e.Graphics.DrawImage(ThumbMiddleImage, new Rectangle(nLeft, 1, nMiddleWidth /*56 / ThumbMiddleImage.Width*/, this.Height - 2));

            //draw channel top and bottom border colors
            e.Graphics.FillRectangle(oWhiteBrush, new Rectangle(0, 0, this.Width, 1));
            e.Graphics.FillRectangle(oWhiteBrush, new Rectangle(0, this.Height - 1, this.Width, 1));

        }

        public override bool AutoSize
        {
            get
            {
                return base.AutoSize;
            }
            set
            {
                base.AutoSize = value;
                if (base.AutoSize)
                {
                    this.Width = moLeftArrowImage.Width;
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CustomScrollbar
            // 
            this.Name = "CustomScrollbar";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.CustomScrollbar_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.CustomScrollbar_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.CustomScrollbar_MouseUp);
            this.MouseEnter += CustomHorizontalScrollbar_MouseEnter;
            this.MouseLeave += CustomHorizontalScrollbar_MouseLeave;
            this.ResumeLayout(false);

        }
               
        private void CustomScrollbar_MouseDown(object sender, MouseEventArgs e)
        {
            Point ptPoint = this.PointToClient(Cursor.Position);
            int nTrackWidth = (this.Width - (m_nRightArrowWidth + m_nLeftArrowWidth));
            float fThumbWidth = ((float)LargeChange / (float)Maximum) * nTrackWidth;
            int nThumbWidth = (int)fThumbWidth;

            if (nThumbWidth > nTrackWidth)
            {
                nThumbWidth = nTrackWidth;
                fThumbWidth = nTrackWidth;
            }
            if (nThumbWidth < 56)
            {
                nThumbWidth = 56;
                fThumbWidth = 56;
            }

            int nLeft = moThumbLeft;
            nLeft += m_nLeftArrowWidth;


            Rectangle thumbrect = new Rectangle(new Point(nLeft, 1), new Size(nThumbWidth, this.Height - 2));
            if (thumbrect.Contains(ptPoint))
            {
                //GrabScroll = true; // 스크롤을 잡고 있는지

                //hit the thumb
                nClickPoint = (ptPoint.X - nLeft);
                //MessageBoxEx.Show(Convert.ToString((ptPoint.Y - nTop)));
                this.moThumbDown = true;
            }

            Rectangle uparrowrect = new Rectangle(new Point(m_nRightArrowWidth + nTrackWidth, 1), new Size(m_nRightArrowWidth, this.Height - 2));
            if (uparrowrect.Contains(ptPoint))
            {
                int nRealRange = (Maximum - Minimum) - LargeChange;
                int nPixelRange = (nTrackWidth - nThumbWidth);
                if (nRealRange > 0)
                {
                    if (nPixelRange > 0)
                    {
                        if ((moThumbLeft + SmallChange) > nPixelRange)
                            moThumbLeft = nPixelRange;
                        else
                            moThumbLeft += SmallChange;

                        //figure out value
                        float fPerc = (float)moThumbLeft / (float)nPixelRange;
                        float fValue = fPerc * (Maximum - LargeChange);

                        moValue = (int)fValue;
                        Debug.WriteLine(moValue.ToString());

                        //GrabScroll = true; // 스크롤을 잡고 있는지
                        if (ValueChanged != null)
                            ValueChanged(this, new EventArgs());

                        if (Scroll != null)
                            Scroll(this, new EventArgs());

                        Invalidate();
                    }
                }
            }

            Rectangle downarrowrect = new Rectangle(new Point(0, 1), new Size(m_nLeftArrowWidth, this.Height - 2));
            if (downarrowrect.Contains(ptPoint))
            {
                int nRealRange = (Maximum - Minimum) - LargeChange;
                int nPixelRange = (nTrackWidth - nThumbWidth);
                if (nRealRange > 0)
                {
                    if (nPixelRange > 0)
                    {
                        if ((moThumbLeft - SmallChange) < 0)
                            moThumbLeft = 0;
                        else
                            moThumbLeft -= SmallChange;

                        //figure out value
                        float fPerc = (float)moThumbLeft / (float)nPixelRange;
                        float fValue = fPerc * (Maximum - LargeChange);

                        moValue = (int)fValue;
                        Debug.WriteLine(moValue.ToString());

                        //GrabScroll = true; // 스크롤을 잡고 있는지
                        if (ValueChanged != null)
                            ValueChanged(this, new EventArgs());

                        if (Scroll != null)
                            Scroll(this, new EventArgs());

                        Invalidate();
                    }
                }

            }
        }
                
        private void CustomScrollbar_MouseUp(object sender, MouseEventArgs e)
        {        
            this.moThumbDown = false;
            this.moThumbDragging = false;

            //GrabScroll = false; // 스크롤을 띄었는지

            if (Scroll != null)
                Scroll(this, new EventArgs());

        }

        void CustomHorizontalScrollbar_MouseLeave(object sender, EventArgs e)
        {
            mouseScrollDown = false;
            this.Refresh();
        }

        void CustomHorizontalScrollbar_MouseEnter(object sender, EventArgs e)
        {
            mouseScrollDown = true;
            this.Refresh();
        }

        private void MoveThumb(int x)
        {
            int nRealRange = Maximum - Minimum;
            int nTrackWidth = (this.Width - (m_nRightArrowWidth + m_nLeftArrowWidth));
            float fThumbWidth = ((float)LargeChange / (float)Maximum) * nTrackWidth;
            int nThumbWidth = (int)fThumbWidth;

            if (nThumbWidth > nTrackWidth)
            {
                nThumbWidth = nTrackWidth;
                fThumbWidth = nTrackWidth;
            }
            if (nThumbWidth < 56)
            {
                nThumbWidth = 56;
                fThumbWidth = 56;
            }

            int nSpot = nClickPoint;

            int nPixelRange = (nTrackWidth - nThumbWidth);
            if (moThumbDown && nRealRange > 0)
            {
                if (nPixelRange > 0)
                {
                    int nNewThumbTop = x - (m_nRightArrowWidth + nSpot);

                    if (nNewThumbTop < 0)
                    {
                        moThumbLeft = nNewThumbTop = 0;
                    }
                    else if (nNewThumbTop > nPixelRange)
                    {
                        moThumbLeft = nNewThumbTop = nPixelRange;
                    }
                    else
                    {
                        moThumbLeft = x - (m_nRightArrowWidth + nSpot);
                    }

                    //figure out value
                    float fPerc = (float)moThumbLeft / (float)nPixelRange;
                    float fValue = fPerc * (Maximum - LargeChange);
                    moValue = (int)fValue;
                    Debug.WriteLine(moValue.ToString());

                    Application.DoEvents();

                    Invalidate();
                }
            }
        }

        private void CustomScrollbar_MouseMove(object sender, MouseEventArgs e)
        {
            if (moThumbDown == true)
            {
                this.moThumbDragging = true;
            }

            if (this.moThumbDragging)
            {
                MoveThumb(e.X);

                if (ValueChanged != null)
                    ValueChanged(this, new EventArgs());

                if (Scroll != null)
                    Scroll(this, new EventArgs());

                //GrabScroll = true; // 스크롤을 잡고 있는지
            }
        }

        public void SetKeyValue(int x)
        {
            MoveThumb(x);

            //ValueChanged(this, new EventArgs());
            Scroll(this, new EventArgs());
        }

    }

    internal class VerticalScrollbarControlDesigner : System.Windows.Forms.Design.ControlDesigner
    {
        public override SelectionRules SelectionRules
        {
            get
            {
                SelectionRules selectionRules = base.SelectionRules;
                PropertyDescriptor propDescriptor = TypeDescriptor.GetProperties(this.Component)["AutoSize"];
                if (propDescriptor != null)
                {
                    bool autoSize = (bool)propDescriptor.GetValue(this.Component);
                    if (autoSize)
                    {
                        selectionRules = SelectionRules.Visible | SelectionRules.Moveable | SelectionRules.BottomSizeable | SelectionRules.TopSizeable;
                    }
                    else
                    {
                        selectionRules = SelectionRules.Visible | SelectionRules.AllSizeable | SelectionRules.Moveable;
                    }
                }
                return selectionRules;
            }
        }
    }
}