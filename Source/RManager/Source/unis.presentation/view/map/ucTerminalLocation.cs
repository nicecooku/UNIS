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
    public partial class ucTerminalLocation : UserControl, IBasicStyle
    {
        public string Code { get; set; }

        public Size ParentSize { get; set; }

        public ucTerminalLocation()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTerminalLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TERMINALIMAGE);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        //protected override void OnControlAdded(ControlEventArgs e)
        //{
        //    base.OnControlAdded(e);
        //    if (e.Control is ucMapTerminal)
        //    {
        //        ((ucMapTerminal)e.Control).onUpdate += new ucMapTerminal.UpdateDelegate(ucTerminalLocation_onUpdate);
        //    }
        //}

        //void ucTerminalLocation_onUpdate(JOB type, int tid)
        //{
        //    Control.MousePosition.X
        //}

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            Size size = this.Size;

            if (e.Delta > 0)
            {
                size.Height = size.Height + 30;
                size.Width = size.Width + 30;
                this.Size = size;
            }
            if (e.Delta < 0)
            {
                size.Height = size.Height - 30;
                size.Width = size.Width - 30;
                if (ParentSize.Height <= size.Height  && ParentSize.Width <= size.Width )
                    this.Size = size;
                else
                    this.Size = ParentSize;
            }
        }
        
        private Point MouseDownLocation;
        private void ucTerminalLocation_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                MouseDownLocation = e.Location;
                this.Cursor = System.Windows.Forms.Cursors.SizeAll;
            }
        }

        private void ucTerminalLocation_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (e.X + this.Left - MouseDownLocation.X < 10)
                {
                    if (ParentSize.Width - this.Size.Width < e.X + this.Left - MouseDownLocation.X)
                        this.Left = e.X + this.Left - MouseDownLocation.X;
                }
                else
                    this.Left = 10;

                if (e.Y + this.Top - MouseDownLocation.Y < 15)
                {
                    if (ParentSize.Height - this.Size.Height < e.Y + this.Top - MouseDownLocation.Y)
                        this.Top = e.Y + this.Top - MouseDownLocation.Y;
                }
                else
                    this.Top = 15;
            }
        }

        private void ucTerminalLocation_MouseUp(object sender, MouseEventArgs e)
        {
            this.Cursor = System.Windows.Forms.Cursors.Default;
        }

        private void ucTerminalLocation_Resize(object sender, EventArgs e)
        {
            MapReLocation();
        }

        private void MapReLocation()
        {
            foreach (Control item in this.pnlMain.Controls)
            {
                if (item as ucMapTerminal != null)
                {
                    MapTerminal map = SystemConfig.MapTerminals.GetMapTerminal(((ucMapTerminal)item).TID);
                    int xPoint = this.Size.Width * map.PosX / 640;
                    int yPoint = this.Size.Height * map.PosY / 480;
                    item.Location = new Point(xPoint, yPoint);
                }
            }
        }

        private void pnlMain_MouseClick(object sender, MouseEventArgs e)
        {
            OnMouseClick(e);
            this.Focus();
        }      

    }
}
