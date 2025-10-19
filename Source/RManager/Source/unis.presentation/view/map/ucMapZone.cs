using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.map
{
    public partial class ucMapZone : UserControl
    {
        public delegate void ControlMoveDelegate(string code, int x, int y);
        public event ControlMoveDelegate onMoving;

        public delegate void UpdateDelegate(JOB type, string code);
        public event UpdateDelegate onUpdate;

        private bool mousing_left = false;
        private int startX_left;
        private int startY_left;

        private string m_strCode;
        private string m_strName;
        public string Code { get { return m_strCode; } }
        //public string Name { get { return m_strName; } }

        public bool IsActice = false;

        public ucMapZone(string code, string name)
        {
            InitializeComponent();

            m_strCode = code;
            m_strName = name;

            if (SystemConfig.RemoteConfig.General.MapDisplayName)
            {
                txtText.Text = m_strName;
            }
            else
            {
                txtText.Text = m_strCode;
            }

            Bitmap newImage = new Bitmap(this.Size.Width, this.Size.Height > 30 ? this.Size.Height - 12 : this.Size.Height);
            using (Graphics gr = Graphics.FromImage(newImage))
            {
                gr.SmoothingMode = SmoothingMode.HighQuality;
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                gr.DrawImage(unis.presentation.Properties.Resources.mapZone, new Rectangle(0, 0, this.Size.Width, this.Size.Height > 30 ? this.Size.Height - 12 : this.Size.Height));
            }
            this.BackgroundImage = newImage;

            this.toolTip1.SetToolTip(this, string.Format("{0} - {1}", code, name));
            this.toolTip1.SetToolTip(picIcon, string.Format("{0} - {1}", code, name));
            this.toolTip1.SetToolTip(txtText, string.Format("{0} - {1}", code, name));
            

            txtText.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    txtText.Font.Size, FontStyle.Regular);
        }

        public void UpdateZoneStatus()
        {
            bool isWarning = false;
            foreach (MapTerminal map in SystemConfig.MapTerminals.GetMapTerminals(m_strCode))
            {
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(map.TID);
                if (t.Status == 0)
                {
                    UpdateZoneStatus(0);
                    return;
                }
                else if (t.Status == 2)
                {
                    isWarning = true;
                    if (t.TerminalStatus.cover == 1 || t.TerminalStatus.crisis == 1 || t.TerminalStatus.dopt == 1 || t.TerminalStatus.fire == 1 || t.TerminalStatus.panic == 1)
                    {
                        UpdateZoneStatus(0);
                        return;
                    }
                }
            }
            if (isWarning)
                UpdateZoneStatus(2);
            UpdateZoneStatus(1);
        }

        public void UpdateZoneStatus(int status)
        {
            this.SafeInvoke(l => picIcon.Image = imageList1.Images[status]);

        }


        private void ucMapZone_MouseDown(object sender, MouseEventArgs e)
        {
            mousing_left = true;
            startX_left = e.X;
            startY_left = e.Y;

        }

        private void ucMapZone_MouseMove(object sender, MouseEventArgs e)
        {
            if (mousing_left)
            {
                int changeX = e.X - startX_left;
                int changeY = e.Y - startY_left;


                this.Location = new Point(this.Location.X + changeX, this.Location.Y + changeY);
                //if (this.Location.X < 0 || this.Location.Y < 0)
                //{
                this.Left = this.Left < 0 ? 0 : this.Left;
                this.Top = this.Top < 0 ? 0 : this.Top;
                //}
                //else if (this.Parent.Size.Width < this.Location.X + this.Width || this.Parent.Size.Height < this.Location.Y + this.Height)
                //{
                this.Left = this.Parent.Size.Width < this.Left + this.Width ? this.Parent.Size.Width - this.Width : this.Left;
                this.Top = this.Parent.Size.Height < this.Top + this.Height ? this.Parent.Size.Height - this.Height : this.Top;
                //}

                if (onMoving != null)
                {
                    onMoving(m_strCode, this.Location.X, this.Location.Y);
                }
                this.Refresh();
            }
        }

        private void ucMapZone_MouseUp(object sender, MouseEventArgs e)
        {
            mousing_left = false;
        }

        private void ucMapZone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (onUpdate != null)
                    onUpdate(JOB.PROC_DELETE, m_strCode);
            }
        }

        private void ucMapZone_Paint(object sender, PaintEventArgs e)
        {
            if (IsActice)
            {
                Pen pen = new Pen(Color.Red, 2);
                e.Graphics.DrawRectangle(pen, 0, 0, this.Size.Width, this.Size.Height);
            }
        }

        private void picIcon_MouseClick(object sender, MouseEventArgs e)
        {
            OnMouseClick(e);
        }

        private void picIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            OnMouseDoubleClick(e);
        }


    }
}
