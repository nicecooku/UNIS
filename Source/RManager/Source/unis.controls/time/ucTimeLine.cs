// 2015-01-02 created by kyc
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

namespace unis.controls
{
    public partial class ucTimeLine : UserControl
    {
        /// <summary>
        /// Time Value
        /// </summary>
        /// <param name="index">time index</param>
        /// <param name="value">HH:mm~HH:mm</param>
        public delegate bool ChangedValueDelegate(int index1, int index2, string value);
        public event ChangedValueDelegate onChangedValue;


        int m_nInterval = 1;
        int m_rectCount = 1;

        /// <summary>
        /// Time Count (Max 12)
        /// </summary>
        //Rectangle[] m_rect;

        [Category("TimeLine")]
        [Description("Allow Setting line")]
        public bool IsSetAllow { get; set; }

        [Category("TimeLine")]
        [Description("Time line value")]
        public LineValue[] LineValues { get; set; }

        [Category("TimeLine")]
        [Description("Unit of time (Min Minute 1)")]
        public int UnitTime
        {
            get { return m_nInterval; }
            set
            {
                if (value > 0 || value < 1433)
                    m_nInterval = value;
                else
                    m_nInterval = 1;
            }
        }

        [Category("TimeLine")]
        [Description("Interval Display")]
        public bool IntervalDisplay { get; set; }

        [Category("TimeLine")]
        [Description("Time Display")]
        public bool TimeDisplay { get; set; }

        [Category("TimeLine")]
        [Description("OutLine Display")]
        public bool OutLineDisplay { get; set; }


        [Category("TimeLine")]
        [Description("Split Corlor")]
        public Color SplitColor { get; set; }

        [Category("TimeLine")]
        [Description("Rectangle Color")]
        public Color RectColor { get; set; }

        //[Category("TimeLine")]
        //[Description("Rectangle Color")]
        //public Color SelRectColor { get; set; }

        //[Category("TimeLine")]
        //[Description("Gradient Start Color")]
        //public Color GradientStartColor { get; set; }

        //[Category("TimeLine")]
        //[Description("Gradient Endr Color")]
        //public Color GradientEndColor { get; set; }

        //[Category("TimeLine")]
        //[Description("Gradient Mode")]
        //public LinearGradientMode GradientMode { get; set; }

        [Category("TimeLine")]
        [Description("Rectangle Color")]
        public GradientModeLineColor[] LineColors { get; set; }

        [Category("TimeLine")]
        [Description("Time Count (Max 12)")]
        public virtual int TimeCount
        {
            get { return m_rectCount; }
            set
            {
                if (value < 1 || value > 12)
                    m_rectCount = 1;
                else
                    m_rectCount = value;
            }
        }
               
        [Category("TimeLine")]
        [Description("Show Context Menu")]
        public bool ShowContextMenu
        {
            get
            {
                return this.ContextMenuStrip == null ? false : true;
            }
            set
            {
                if (value)
                    this.ContextMenuStrip = this.contextMenuStrip1;
                else
                    this.ContextMenuStrip = null;
            }
        }



        public ucTimeLine()
        {
            InitializeComponent();

            //LineValues = new LineValue[0];


            //m_rect = new Rectangle[12];
            //for (int i = 0; i < 12; i++)
            //{
            //    m_rect[i].X = -1;
            //}


        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ctmTimeDisplay.Checked = TimeDisplay;
            ctmIntervalDisplay.Checked = IntervalDisplay;
            ctmOutlineDisplay.Checked = OutLineDisplay;

            if (LineValues != null)
            {
                int nLIneCount = LineValues.Length;
                for (int i = 0; i < nLIneCount; i++)
                {
                    if (LineValues[i] == null)
                    {
                        LineValues[i] = new LineValue();
                    }
                    if (LineValues[i].Rect == null)
                    {
                        LineValues[i].Rect = new RectangleF[TimeCount];
                    }
                }
            }
        }

        public string[][] GetValue()
        {
            string[][] strArr = new string[LineValues.Length][];

            for (int i = 0; i < LineValues.Length; i++)
            {
                strArr[i] = new string[TimeCount];

                for (int j = 0; j < TimeCount; j++)
                {
                    //int nInverval = 1440 / m_nInterval;
                    double dMinSize = (double)(this.Width - 2) / 1440;
                    double nStartMin = LineValues[i].Rect[j].X < 0 ? 0 : LineValues[i].Rect[j].X / dMinSize;
                    double nEndMin = ((LineValues[i].Rect[j].X < 0 ? 0 : LineValues[i].Rect[j].X) + (LineValues[i].Rect[j].Width < 0 ? 0 : LineValues[i].Rect[j].Width)) / dMinSize;

                    int nSHour = (int)nStartMin / 60;
                    int nSMin = (int)Math.Round(nStartMin % 60);
                    int nEHour = (int)nEndMin / 60;
                    int nEMin = (int)Math.Round(nEndMin % 60);

                    strArr[i][j] = string.Format("{0:d2}:{1:d2}~{2:d2}:{3:d2}", nSHour, nSMin, nEHour, nEMin);
                }

            }

            return strArr;
        }

        public bool SetValue(int idx, int sHour, int sMinute, int eHour, int eMinute)
        {
            string strErr;
            return SetValue(idx, sHour, sMinute, eHour, eMinute, out strErr);
        }
        /// <summary>
        /// Set Value
        /// </summary>
        /// <param name="idx">LineValues index</param>
        /// <param name="sHour">start hour</param>
        /// <param name="sMinute">start minute</param>
        /// <param name="eHour">end hour</param>
        /// <param name="eMinute">end minute</param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        public bool SetValue(int idx, int sHour, int sMinute, int eHour, int eMinute, out string errMsg)
        {
            if (LineValues.Length < idx + 1)
            {
                errMsg = "Not allocated.";
                return false;
            }

            int nStart = sHour * 60 + sMinute;
            int nEnd = eHour * 60 + eMinute;

            if (nStart > nEnd)
            {
                errMsg = "The start time is greater than the end time.";
                return false;
            }

            double dMinSize = (double)(this.Width - 2) / 1440;

            float nStartMin = (float)(nStart * dMinSize);
            float nEndMin = (float)(nEnd * dMinSize);

            for (int i = 0; i < TimeCount; i++)
            {
                if (LineValues[idx].Rect[i].X <= nStartMin && nEndMin <= LineValues[idx].Rect[i].X + LineValues[idx].Rect[i].Width)
                {
                    errMsg = "Already exists in that time.";
                    return false;
                }
            }

            for (int i = 0; i < TimeCount; i++)
            {
                if (LineValues[idx].Rect[i].Width <= 0)
                {
                    if (TimeDisplay)
                        LineValues[idx].Rect[i] = new RectangleF(nStartMin, 2, nEndMin - nStartMin, this.Height - (float)(this.Font.Size * 2) - 2);
                    else
                        LineValues[idx].Rect[i] = new RectangleF(nStartMin, 2, nEndMin - nStartMin, this.Height - 2);

                    //if (onChangedValue != null)
                    //{
                    //    double dMinSize = (double)(this.Width - 2) / 1440;
                    //    int nStartMin = (int)(m_rect[i].X / dMinSize);
                    //    int nEndMin = (int)((m_rect[i].X + m_rect[i].Width) / dMinSize);

                    //    if (nStartMin < nEndMin)
                    //    {
                    //        int nSHour = nStartMin / 60;
                    //        int nSMin = nStartMin % 60;
                    //        int nEHour = nEndMin / 60;
                    //        int nEMin = nEndMin % 60;
                    //        onChangedValue(i, string.Format("{0:d2}:{1:d2}~{2:d2}:{3:d2}", nSHour, nSMin, nEHour, nEMin));
                    //    }
                    //    else
                    //        onChangedValue(i, "00:00~00:00");
                    //}

                    break;
                }

            }
            errMsg = "OK";
            return true;
        }

        /// <summary>
        /// Set Value
        /// </summary>
        /// <param name="idx">LineValues index</param>
        /// <param name="idx">Rectangle index</param>
        /// <param name="sHour">start hour</param>
        /// <param name="sMinute">start minute</param>
        /// <param name="eHour">end hour</param>
        /// <param name="eMinute">end minute</param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        public bool SetValue(int idx, int recIdx, int sHour, int sMinute, int eHour, int eMinute, out string errMsg)
        {
            if (LineValues.Length < idx + 1)
            {
                errMsg = "Not allocated.";
                return false;
            }

            int nStart = sHour * 60 + sMinute;
            int nEnd = eHour * 60 + eMinute;

            if (nStart > nEnd)
            {
                errMsg = "The start time is greater than the end time.";
                return false;
            }

            double dMinSize = (double)(this.Width - 2) / 1440;

            int nStartMin = (int)(nStart * dMinSize);
            int nEndMin = (int)(nEnd * dMinSize);

            //for (int i = 0; i < TimeCount; i++)
            //{
            //    if (nStartMin == 0 && nEndMin == 0) break;
            //    if (recIdx != i)
            //        //if (LineValues[idx].Rect[i].X <= nStartMin && nEndMin <= LineValues[idx].Rect[i].X + LineValues[idx].Rect[i].Width)
            //        if ((LineValues[idx].Rect[i].X <= nStartMin && LineValues[idx].Rect[i].X + LineValues[idx].Rect[i].Width >= nStartMin)
            //            || (LineValues[idx].Rect[i].X <= nStartMin && nEndMin <= LineValues[idx].Rect[i].X + LineValues[idx].Rect[i].Width)
            //            || (LineValues[idx].Rect[i].X <= nEndMin && nEndMin <= LineValues[idx].Rect[i].X + LineValues[idx].Rect[i].Width)
            //            )
            //        {
            //            errMsg = "Already exists in that time.";
            //            return false;
            //        }
            //}

            if (TimeDisplay)
                LineValues[idx].Rect[recIdx] = new RectangleF(nStartMin, 2, nEndMin - nStartMin, this.Height - (float)(this.Font.Size * 2) - 2);
            else
                LineValues[idx].Rect[recIdx] = new RectangleF(nStartMin, 2, nEndMin - nStartMin, this.Height - 2);

            errMsg = "OK";
            return true;
        }

        public bool ChangeValue(int lineIdx, int rectIdx, int sHour, int sMinute, int eHour, int eMinute, out string errMsg)
        {
            if (LineValues.Length < lineIdx + 1)
            {
                errMsg = "Not allocated.";
                return false;
            }

            int nStart = sHour * 60 + sMinute;
            int nEnd = eHour * 60 + eMinute;

            if (nStart > nEnd)
            {
                errMsg = "The start time is greater than the end time.";
                return false;
            }

            double dMinSize = (double)(this.Width - 2) / 1440;

            int nStartMin = (int)(nStart * dMinSize);
            int nEndMin = (int)(nEnd * dMinSize);

            //for (int i = 0; i < TimeCount; i++)
            //{
            //if (LineValues[lineIdx].Rect[rectIdx].X <= nStartMin && nEndMin <= LineValues[lineIdx].Rect[rectIdx].X + LineValues[lineIdx].Rect[rectIdx].Width)
            //{
            //    errMsg = "Already exists in that time.";
            //    return false;
            //}
            //}

            //for (int i = 0; i < TimeCount; i++)
            //{
            //if (LineValues[lineIdx].Rect[rectIdx].Width <= 0)
            //{
            if (TimeDisplay)
                LineValues[lineIdx].Rect[rectIdx] = new RectangleF(nStartMin, 2, nEndMin - nStartMin, this.Height - (float)(this.Font.Size * 2) - 2);
            else
                LineValues[lineIdx].Rect[rectIdx] = new Rectangle(nStartMin, 2, nEndMin - nStartMin, this.Height - 2);

            //if (onChangedValue != null)
            //{
            //    double dMinSize = (double)(this.Width - 2) / 1440;
            //    int nStartMin = (int)(m_rect[i].X / dMinSize);
            //    int nEndMin = (int)((m_rect[i].X + m_rect[i].Width) / dMinSize);

            //    if (nStartMin < nEndMin)
            //    {
            //        int nSHour = nStartMin / 60;
            //        int nSMin = nStartMin % 60;
            //        int nEHour = nEndMin / 60;
            //        int nEMin = nEndMin % 60;
            //        onChangedValue(i, string.Format("{0:d2}:{1:d2}~{2:d2}:{3:d2}", nSHour, nSMin, nEHour, nEMin));
            //    }
            //    else
            //        onChangedValue(i, "00:00~00:00");
            //}

            //break;
            //}
            //}
            errMsg = "OK";
            return true;
        }

        public void Clear()
        {
            for (int i = 0; i < LineValues.Length; i++)
            {
                for (int j = 0; j < TimeCount; j++)
                {
                    LineValues[i].Rect[j].X = -1;
                    LineValues[i].Rect[j].Width = -1;

                    if (onChangedValue != null)
                    {
                        onChangedValue(i, j, "00:00~00:00");
                    }
                }
            }

            Invalidate();
        }

        private void ucTimeLine_Paint(object sender, PaintEventArgs e)
        {
            if (TimeDisplay)
            {
                double dHourSize = (double)(this.Width - 2) / 24;

                for (int i = 1; i < 24; i++)
                {
                    e.Graphics.DrawString(string.Format("{0}", i), this.Font, new SolidBrush(this.ForeColor), i < 10 ? (int)Math.Round(dHourSize * i) - this.Font.Size / 2 : (int)Math.Round(dHourSize * i) - this.Font.Size, Height - (this.Font.Size + 4));
                }

                using (Pen p = new Pen(SplitColor))
                {
                    e.Graphics.DrawLine(p, 0, this.Height - (this.Font.Size * 2), this.Width - 2, this.Height - (this.Font.Size * 2));
                }
                RectangleF[] rect = new RectangleF[1];
                rect[0] = new RectangleF(0, 0, this.Width - 2, this.Height - (float)this.Font.Size * 2);
                e.Graphics.FillRectangles(new SolidBrush(RectColor), rect);

            }
            else
            {
                using (Pen p = new Pen(SplitColor))
                {
                    e.Graphics.DrawLine(p, 0, this.Height - 1, this.Width - 2, this.Height - 1);
                }
                Rectangle[] rect = new Rectangle[1];
                rect[0] = new Rectangle(0, 0, this.Width - 2, this.Height);
                e.Graphics.FillRectangles(new SolidBrush(RectColor), rect);
            }

            //http://msdn.microsoft.com/ko-kr/library/ms754083(v=vs.110).aspx
            /*
             Rectangle gradiRect = new Rectangle(0, 0, this.Width - 2, this.Height);
             LinearGradientBrush myLinearGradientBrush = new LinearGradientBrush(gradiRect, GradientStartColor, GradientEndColor, GradientMode);
             //LinearGradientBrush myLinearGradientBrush = new LinearGradientBrush(new Point(0, 0), new Point(0, this.Height), GradientStartColor, GradientEndColor);
             e.Graphics.FillRectangles(myLinearGradientBrush, m_rect);
             //e.Graphics.FillRectangles(new SolidBrush(SelRectColor), m_rect);
             myLinearGradientBrush.Dispose();
             */

            if (LineValues != null)
            {
                for (int i = 0; i < LineValues.Length; i++)
                {
                    LineValue lineValue = LineValues[i];
                    if (lineValue == null) continue;

                    GradientModeLineColor lineColor;
                    if (LineColors == null || LineColors.Length - 1 < lineValue.ColorIndex)
                    {
                        lineColor = new GradientModeLineColor();
                        lineColor.GradientEndColor = Color.White;
                        lineColor.GradientStartColor = Color.White;
                        lineColor.GradientMode = LinearGradientMode.Horizontal;
                    }
                    else
                    {
                        lineColor = LineColors[lineValue.ColorIndex];
                    }

                    Rectangle gradiRect = new Rectangle(0, 0, this.Width - 2, this.Height);
                    LinearGradientBrush myLinearGradientBrush = new LinearGradientBrush(gradiRect, lineColor.GradientStartColor, lineColor.GradientEndColor, lineColor.GradientMode);
                    //LinearGradientBrush myLinearGradientBrush = new LinearGradientBrush(new Point(0, 0), new Point(0, this.Height), GradientStartColor, GradientEndColor);
                    if (lineValue.Rect != null)
                        e.Graphics.FillRectangles(myLinearGradientBrush, lineValue.Rect);
                    //e.Graphics.FillRectangles(new SolidBrush(SelRectColor), m_rect);
                    myLinearGradientBrush.Dispose();
                }
            }



            //// Create a path that consists of a single ellipse.
            //GraphicsPath path = new GraphicsPath();
            //path.AddLine(0, 0, this.Width-2, this.Height);

            //// Use the path to construct a brush.
            //PathGradientBrush pthGrBrush = new PathGradientBrush(path);

            //// Set the color at the center of the path to blue.
            //pthGrBrush.CenterColor = Color.FromArgb(255, 0, 0, 255);

            //// Set the color along the entire boundary 
            //// of the path to aqua.
            //Color[] colors = { Color.FromArgb(255, 0, 255, 255) };
            //pthGrBrush.SurroundColors = colors;
            //e.Graphics.FillRectangles(pthGrBrush, m_rect);

            if (OutLineDisplay)
            {
                using (Pen p = new Pen(Color.Silver))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
                }
            }


            if (IntervalDisplay)
            {
                int nInverval = 1440 / m_nInterval;
                double dMinSize = (double)(this.Width - 2) / nInverval;

                int nHeight;
                if (TimeDisplay)
                    nHeight = this.Height - (int)(this.Font.Size * 2);
                else
                    nHeight = this.Height;
                using (Pen p = new Pen(SplitColor))
                {
                    for (int i = 1; i < nInverval; i++)
                    {
                        e.Graphics.DrawLine(p, (int)Math.Round(dMinSize * i), i % 3 == 0 ? nHeight - 8 : nHeight - 5, (int)Math.Round(dMinSize * i), nHeight);
                    }
                }
            }
        }


        int nSelectRect1 = -1;
        int nSelectRect2 = -1;
        bool bIsStart;
        private void ucTimeLine_MouseMove(object sender, MouseEventArgs e)
        {
            if (!IsSetAllow)
            {
                this.Cursor = System.Windows.Forms.Cursors.Default;
                return;
            }

            if (nSelectRect1 > -1 && nSelectRect2 > -1 && bIsActive)
            {
                float nOrgX = LineValues[nSelectRect1].Rect[nSelectRect2].X;
                float nOrgWidth = LineValues[nSelectRect1].Rect[nSelectRect2].Width;

                if (bIsStart)
                {
                    int eX = e.X;
                    if (eX < 0)
                    {
                        eX = 0;
                    }

                    if (LineValues[nSelectRect1].Rect[nSelectRect2].X > eX)
                    {
                        float val = LineValues[nSelectRect1].Rect[nSelectRect2].X - eX;
                        LineValues[nSelectRect1].Rect[nSelectRect2].X = eX;
                        LineValues[nSelectRect1].Rect[nSelectRect2].Width += val;
                    }
                    else if (LineValues[nSelectRect1].Rect[nSelectRect2].X < eX)
                    {
                        float val = eX - LineValues[nSelectRect1].Rect[nSelectRect2].X;
                        LineValues[nSelectRect1].Rect[nSelectRect2].X = eX;
                        LineValues[nSelectRect1].Rect[nSelectRect2].Width -= val;
                    }
                    else
                        LineValues[nSelectRect1].Rect[nSelectRect2].X = eX;
                }
                else
                {
                    int eX = e.X;
                    if (eX > this.Width - 2)
                    {
                        eX = this.Width - 2;
                    }

                    float endP = LineValues[nSelectRect1].Rect[nSelectRect2].X + LineValues[nSelectRect1].Rect[nSelectRect2].Width;

                    if (endP > eX)
                    {
                        float val = eX - LineValues[nSelectRect1].Rect[nSelectRect2].X;
                        LineValues[nSelectRect1].Rect[nSelectRect2].Width = val;
                    }
                    else if (endP < eX)
                    {
                        float val = eX - endP;
                        LineValues[nSelectRect1].Rect[nSelectRect2].Width += val;
                    }

                }

                if (onChangedValue != null)
                {
                    //int nInverval = 1440 / m_nInterval;
                    double dMinSize = (double)(this.Width - 2) / 1440;
                    int nStartMin = (int)(LineValues[nSelectRect1].Rect[nSelectRect2].X / dMinSize);
                    int nEndMin = (int)((LineValues[nSelectRect1].Rect[nSelectRect2].X + LineValues[nSelectRect1].Rect[nSelectRect2].Width) / dMinSize);

                    if (nStartMin < nEndMin)
                    {
                        int nSHour = nStartMin / 60;
                        int nSMin = nStartMin % 60;
                        int nEHour = nEndMin / 60;
                        int nEMin = nEndMin % 60;
                        if (nEHour == 24 && nEMin == 00)
                        {
                            nEHour = 23;
                            nEMin = 59;
                        }
                        bool bRet = onChangedValue(nSelectRect1, nSelectRect2, string.Format("{0:d2}:{1:d2}~{2:d2}:{3:d2}", nSHour, nSMin, nEHour, nEMin));
                        if (!bRet)
                        {
                            LineValues[nSelectRect1].Rect[nSelectRect2].X = nOrgX;
                            LineValues[nSelectRect1].Rect[nSelectRect2].Width = nOrgWidth;
                        }
                    }
                    else
                        onChangedValue(nSelectRect1, nSelectRect2, "00:00~00:00");
                }
            }

            if (LineValues != null)
            {
                for (int i = 0; i < LineValues.Length; i++)
                {
                    if (LineValues[i].Rect == null) continue;
                    for (int j = 0; j < m_rectCount; j++)
                    {
                        if (LineValues[i].Rect[j] == null) continue;

                        if (e.X == LineValues[i].Rect[j].X)
                        {
                            this.Cursor = System.Windows.Forms.Cursors.VSplit;
                            nSelectRect1 = i;
                            nSelectRect2 = j;
                            bIsStart = true;
                            Invalidate();
                            return;
                        }
                        else if (e.X == LineValues[i].Rect[j].X + LineValues[i].Rect[j].Width)
                        {
                            this.Cursor = System.Windows.Forms.Cursors.VSplit;
                            nSelectRect1 = i;
                            nSelectRect2 = j;
                            bIsStart = false;
                            Invalidate();
                            return;
                        }
                        else
                        {
                            this.Cursor = System.Windows.Forms.Cursors.Default;
                            nSelectRect1 = -1;
                            nSelectRect2 = -1;
                        }
                    }
                }
            }

            Invalidate();
        }

        bool bIsActive = false;
        private void ucTimeLine_MouseDown(object sender, MouseEventArgs e)
        {
            if (nSelectRect1 > -1 && nSelectRect2 > -1)
            {
                bIsActive = true;
            }
        }

        private void ucTimeLine_MouseUp(object sender, MouseEventArgs e)
        {
            if (nSelectRect1 > -1 && nSelectRect2 > -1 && bIsActive)
            {
                int eX = e.X;

                float x = LineValues[nSelectRect1].Rect[nSelectRect2].X;
                float width = LineValues[nSelectRect1].Rect[nSelectRect2].Width;

                if (eX > x)
                {
                }
                else if (eX < x)
                {
                    LineValues[nSelectRect1].Rect[nSelectRect2].X = eX;
                }

                if (LineValues[nSelectRect1].Rect[nSelectRect2].Width < 1)
                {
                    LineValues[nSelectRect1].Rect[nSelectRect2].X = -1;
                    LineValues[nSelectRect1].Rect[nSelectRect2].Width = 0;
                }

            }

            bIsActive = false;
            nSelectRect1 = -1;
            nSelectRect2 = -1;
        }

        private void ucTimeLine_MouseClick(object sender, MouseEventArgs e)
        {
            if (LineValues == null || !IsSetAllow) return;

            if (nSelectRect1 > -1 && nSelectRect2 > -1 && bIsActive)
                return;
            if (e.Button == MouseButtons.Right)
                return;

            bool isExist = false;

            for (int i = 0; i < LineValues.Length; i++)
            {
                for (int j = 0; j < TimeCount; j++)
                {
                    if (LineValues[i].Rect[j].X <= e.X && e.X <= LineValues[i].Rect[j].X + LineValues[i].Rect[j].Width)
                    {
                        isExist = true;
                        break;
                    }
                }
            }
            if (!isExist) // 존재하지 않는다면
            {
                // 첫번째만
                for (int j = 0; j < TimeCount; j++)
                {
                    if (LineValues[0].Rect[j].Width <= 0)
                    {
                        if (TimeDisplay)
                            LineValues[0].Rect[j] = new RectangleF(e.X, 2, 10, this.Height - (float)(this.Font.Size * 2) - 2);
                        else
                            LineValues[0].Rect[j] = new Rectangle(e.X, 2, 10, this.Height - 2);

                        if (onChangedValue != null)
                        {
                            double dMinSize = (double)(this.Width - 2) / 1440;
                            int nStartMin = (int)(LineValues[0].Rect[j].X / dMinSize);
                            int nEndMin = (int)((LineValues[0].Rect[j].X + LineValues[0].Rect[j].Width) / dMinSize);

                            if (nStartMin < nEndMin)
                            {
                                int nSHour = nStartMin / 60;
                                int nSMin = nStartMin % 60;
                                int nEHour = nEndMin / 60;
                                int nEMin = nEndMin % 60;
                                bool bRet = onChangedValue(0, j, string.Format("{0:d2}:{1:d2}~{2:d2}:{3:d2}", nSHour, nSMin, nEHour, nEMin));
                                if (!bRet)
                                {
                                    LineValues[0].Rect[j] = new Rectangle();
                                    onChangedValue(0, j, "00:00~00:00");
                                }
                            }
                            else
                                onChangedValue(0, j, "00:00~00:00");
                        }

                        break;
                    }
                }

                //for (int i = 0; i < LineValues.Length; i++)
                //{
                //    for (int j = 0; j < TimeCount; j++)
                //    {
                //        if (LineValues[i].Rect[j].Width <= 0)
                //        {
                //            if (TimeDisplay)
                //                LineValues[i].Rect[j] = new Rectangle(e.X, 2, 30, this.Height - (int)(this.Font.Size * 2) - 2);
                //            else
                //                LineValues[i].Rect[j] = new Rectangle(e.X, 2, 30, this.Height - 2);

                //            if (onChangedValue != null)
                //            {
                //                double dMinSize = (double)(this.Width - 2) / 1440;
                //                int nStartMin = (int)(LineValues[i].Rect[j].X / dMinSize);
                //                int nEndMin = (int)((LineValues[i].Rect[j].X + LineValues[i].Rect[j].Width) / dMinSize);

                //                if (nStartMin < nEndMin)
                //                {
                //                    int nSHour = nStartMin / 60;
                //                    int nSMin = nStartMin % 60;
                //                    int nEHour = nEndMin / 60;
                //                    int nEMin = nEndMin % 60;
                //                    onChangedValue(i, j, string.Format("{0:d2}:{1:d2}~{2:d2}:{3:d2}", nSHour, nSMin, nEHour, nEMin));
                //                }
                //                else
                //                    onChangedValue(i, j, "00:00~00:00");
                //            }

                //            break;
                //        }
                //    }
                //}
            }
        }

        private void ucTimeLine_Resize(object sender, EventArgs e)
        {
            if (LineValues == null) return;

            for (int i = 0; i < LineValues.Length; i++)
            {
                if (LineValues[i].Rect == null) continue;
                for (int j = 0; j < m_rectCount; j++)
                {
                    if (TimeDisplay)
                        LineValues[i].Rect[j].Height = this.Height - (float)(this.Font.Size * 2) - 2;
                    else
                        LineValues[i].Rect[j].Height = this.Height - 2;
                }
            }
        }

        private void ctmInit_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void ctmShowValue_Click(object sender, EventArgs e)
        {
            string[][] strArr = GetValue();
            string str = "";
            for (int i = 0; i < strArr.Length; i++)
            {
                for (int j = 0; j < TimeCount; j++)
                {
                    str += string.Format("{0}th Time : {1}\r", j, strArr[i][j]);
                }
                str += "\r";
            }
            MessageBox.Show(str, "Set Time");
        }

        private void ctmTimeDisplay_Click(object sender, EventArgs e)
        {
            if (ctmTimeDisplay.Checked)
            {
                ctmTimeDisplay.Checked = false;
                TimeDisplay = false;
            }
            else
            {
                ctmTimeDisplay.Checked = true;
                TimeDisplay = true;
            }
            Invalidate();
        }

        private void ctmIntervalDisplay_Click(object sender, EventArgs e)
        {
            if (ctmIntervalDisplay.Checked)
            {
                ctmIntervalDisplay.Checked = false;
                IntervalDisplay = false;
            }
            else
            {
                ctmIntervalDisplay.Checked = true;
                IntervalDisplay = true;
            }
            Invalidate();
        }

        private void ctmOutlineDisplay_Click(object sender, EventArgs e)
        {
            if (ctmOutlineDisplay.Checked)
            {
                ctmOutlineDisplay.Checked = false;
                OutLineDisplay = false;
            }
            else
            {
                ctmOutlineDisplay.Checked = true;
                OutLineDisplay = true;
            }
            Invalidate();
        }


    }

    public class GradientModeLineColor
    {
        public string Name { get; set; }

        public Color GradientStartColor { get; set; }

        public Color GradientEndColor { get; set; }

        public LinearGradientMode GradientMode { get; set; }
    }


    public class LineValue
    {
        public RectangleF[] Rect { get; set; }

        public int ColorIndex { get; set; }
    }



}
