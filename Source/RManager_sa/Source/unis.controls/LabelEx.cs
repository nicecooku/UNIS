using System;
using System.Collections.Generic;

using System.Text;
using System.ComponentModel;
using System.Drawing;

namespace unis.controls
{
    public class LabelEx : System.Windows.Forms.Label
    {
        [Category("SubButton")]
        [Description("Text Color")]
        public Color TextColor { get; set; }

        [Category("SubButton")]
        [Description("Text Enter Color")]
        public Color TextEnterColor { get; set; }

        [Category("SubButton")]
        [Description("Text Down Color")]
        public Color TextDownColor { get; set; }

        [Category("SubButton")]
        [Description("Text Length")]
        public float TextLength
        {
            get { return this.Font.Size; }
            set
            {
                //this.Font = new System.Drawing.Font(this.Font.Name, value, this.Font.Style, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            }
        }

        public LabelEx()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LabelEx
            // 
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LabelEx_MouseDown);
            this.MouseEnter += new System.EventHandler(this.LabelEx_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.LabelEx_MouseLeave);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.LabelEx_MouseUp);
            this.ResumeLayout(false);

        }

        public void PerformClick()
        {
            OnClick(new EventArgs());
        }

        private void LabelEx_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (TextDownColor != null)
                this.ForeColor = TextDownColor;// Color.FromArgb(162, 231, 16);
        }

        private void LabelEx_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            this.ForeColor = TextColor;
        }

        private void LabelEx_MouseLeave(object sender, EventArgs e)
        {
            this.ForeColor = TextColor;
        }

        private void LabelEx_MouseEnter(object sender, EventArgs e)
        {
            if (TextEnterColor != null)
                this.ForeColor = TextEnterColor;
        }
    }
}
