using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace unis.presentation
{
    public partial class ucSubBtn : UserControl
    {
        //[Category("SubButton")]
        //[Description("Button Color")]
        public Color ButtonColor { get; set; }

        [Category("SubButton")]
        [Description("Button Down Color")]
        public Color ButtonDownColor { get; set; }

        [Category("SubButton")]
        [Description("Text Color")]
        public Color ButtonTextColor { get; set; }

        [Category("SubButton")]
        [Description("Text Down Color")]
        public Color ButtonTextDownColor { get; set; }

        
        //[Category("SubButton")]
        //[Description("Text Length")]
        //public float ButtonTextLength
        //{
        //    get { return lblText.Font.Size; }
        //    set
        //    {
        //        lblText.Font = new System.Drawing.Font(lblText.Font.Name, value, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        //    }
        //}

        [Category("SubButton")]
        [Description("Text")]
        public string ButtonText
        {
            get { return this.Text; }
            set
            {
                lblText.Text = value;
                this.Text = value;
            }
        }

        [Category("SubButton")]
        [Description("Text Length")]
        public Font ButtonTextFont
        {
            get { return lblText.Font; }
            set
            {
                lblText.Font = value;
            }
        }

        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                lblText.Font = value;
            }
        }

        public ucSubBtn()
        {
            InitializeComponent();
        }

        private void ucSubBtn_Load(object sender, EventArgs e)
        {
            lblText.ForeColor = ButtonTextColor;
            ButtonColor = this.BackColor;
        }

        //public override string Text
        //{
        //    get
        //    {
        //        return base.Text;
        //    }
        //    set
        //    {
        //        base.Text = value;
        //        lblText.Text = value;
        //    }
        //}

        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                lblText.Text = value;
            }
        }

        public void PerformClick()
        {
            OnClick(new EventArgs());
        }

        private void lblText_MouseClick(object sender, MouseEventArgs e)
        {
            OnClick(e);
        }

        private void lblText_MouseDown(object sender, MouseEventArgs e)
        {
            lblText.ForeColor = ButtonTextDownColor;// Color.FromArgb(162, 231, 16);
            this.BackColor = ButtonDownColor;
        }

        private void lblText_MouseUp(object sender, MouseEventArgs e)
        {
            lblText.ForeColor = ButtonTextColor;
            this.BackColor = ButtonColor;
        }


    }
}
