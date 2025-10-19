using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    [DefaultEvent("Click")]
    public partial class ColorButton : UserControl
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

        //[Category("SubButton")]
        //[Description("Text Length")]
        //public Font ButtonTextFont
        //{
        //    get { return lblText.Font; }
        //    set
        //    {
        //        base.Font = value;
        //        lblText.Font = value;
        //    }
        //}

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

        public ColorButton()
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
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                OnClick(e);
            }
        }

        private void lblText_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != System.Windows.Forms.MouseButtons.Left) return;

            lblText.ForeColor = ButtonTextDownColor;// Color.FromArgb(162, 231, 16);
            this.BackColor = ButtonDownColor;

        }

        private void lblText_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != System.Windows.Forms.MouseButtons.Left) return;

            lblText.ForeColor = ButtonTextColor;
            this.BackColor = ButtonColor;

        }

        private void ColorButton_Paint(object sender, PaintEventArgs e)
        {
            Brush bottomBrush1 = new SolidBrush(Color.FromArgb(143, 143, 143));
            Brush bottomBrush2 = new SolidBrush(Color.FromArgb(201, 201, 201));
            e.Graphics.FillRectangle(bottomBrush1, new Rectangle(0, this.Height - 2, this.Width, this.Height - 1));
            e.Graphics.FillRectangle(bottomBrush2, new Rectangle(0, this.Height - 1, this.Width, this.Height));

        }


    }
}
