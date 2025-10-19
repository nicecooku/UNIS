using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.map
{
    public partial class ucZoneLocation : UserControl, IBasicStyle
    {
        public Size ParentSize { get; set; }

        /// <summary>
        /// 맵 이미지 늘리고 줄일 수 있음
        /// </summary>
        private bool IsReSize;

        public ucZoneLocation()
        {
            InitializeComponent();

            IsReSize = false;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblZoneLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_DRAWINGLIST);
        }

        public void InitFont(Font font)
        {
            this.Font = base.Font;
        }

        public void InitData()
        { }

        public void Destroy()
        { }
        #endregion

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            if (IsReSize)
            {
                Size size = this.Size;

                if (e.Delta > 0)
                {
                    size.Height = size.Height + 20;
                    size.Width = size.Width + 20;
                    this.Size = size;
                }
                if (e.Delta < 0)
                {
                    size.Height = size.Height - 20;
                    size.Width = size.Width - 20;
                    if (ParentSize.Height <= size.Height && ParentSize.Width <= size.Width)
                        this.Size = size;
                    else
                        this.Size = ParentSize;
                }
            }
        }

        private Point MouseDownLocation;
        private void ucZoneLocation_MouseDown(object sender, MouseEventArgs e)
        {
            if (IsReSize)
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    MouseDownLocation = e.Location;
                    this.Cursor = System.Windows.Forms.Cursors.SizeAll;
                }
            }
        }

        private void ucZoneLocation_MouseMove(object sender, MouseEventArgs e)
        {
            if (IsReSize)
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    if (e.X + this.Left - MouseDownLocation.X < 0)
                    {
                        if (ParentSize.Width - this.Size.Width < e.X + this.Left - MouseDownLocation.X)
                            this.Left = e.X + this.Left - MouseDownLocation.X;
                    }
                    else
                        this.Left = 0;

                    if (e.Y + this.Top - MouseDownLocation.Y < 0)
                    {
                        if (ParentSize.Height - this.Size.Height < e.Y + this.Top - MouseDownLocation.Y)
                            this.Top = e.Y + this.Top - MouseDownLocation.Y;
                    }
                    else
                        this.Top = 0;
                }
            }
        }

        private void ucZoneLocation_MouseUp(object sender, MouseEventArgs e)
        {
            if (IsReSize)
            {
                this.Cursor = System.Windows.Forms.Cursors.Default;
            }
        }

        private void ucZoneLocation_Resize(object sender, EventArgs e)
        {
            foreach (Control item in this.pnlMain.Controls)
            {
                if (item as ucMapZone != null)
                {
                    MapImage map = SystemConfig.MapImgs.GetMapImage(((ucMapZone)item).Code);
                    int xPoint = this.Size.Width * map.PosX / 640;
                    int yPoint = this.Size.Height * map.PosY / 480;
                    item.Location = new Point(xPoint, yPoint);
                }
            }
        }
    }
}
