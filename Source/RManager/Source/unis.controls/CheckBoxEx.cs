using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class CheckBoxEx : UserControl
    {
        //public delegate void UpdateDelegate(object sender, EventArgs e);
        //public event UpdateDelegate CheckedChanged;

        public event EventHandler CheckedChanged;


        [Category("CheckBoxEx")]
        [Description("Button Up Image")]
        public Image CheckedImg { get; set; }

        [Category("CheckBoxEx")]
        [Description("Button Up Image")]
        public Image NotCheckedImg { get; set; }

        [Category("CheckBoxEx")]
        [Description("Text")]
        public string CheckText
        {
            get { return lblText.Text; }
            set
            {
                base.Text = value;
                lblText.Text = value;
            }
        }
        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
                lblText.Text = value;

                using (Graphics g = this.CreateGraphics())
                {
                    // Measure string.
                    SizeF stringSize = g.MeasureString(lblText.Text, lblText.Font);
                    this.Width = picImg.Width + (int)stringSize.Width + 2;
                }
                //this.Width = picImg.Width + lblText.Width + 1;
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
                using (Graphics g = this.CreateGraphics())
                {
                    // Measure string.
                    SizeF stringSize = g.MeasureString(lblText.Text, lblText.Font);
                    this.Width = picImg.Width + (int)stringSize.Width + 2;
                }
            }
        }

        bool isChecked = false;
        [Category("CheckBoxEx")]
        [Description("Checked")]
        public bool Checked
        {
            get { return isChecked; }
            set
            {
                isChecked = value;
                if (isChecked)
                {
                    if (NotCheckedImg == null)
                        this.picImg.BackgroundImage = global::unis.controls.Resource.bt_checkbox_click;
                    else
                        this.picImg.BackgroundImage = CheckedImg;


                }
                else
                {
                    if (NotCheckedImg == null)
                        this.picImg.BackgroundImage = global::unis.controls.Resource.bt_checkbox;
                    else
                        this.picImg.BackgroundImage = NotCheckedImg;

                }
            }
        }

        public CheckBoxEx()
        {
            InitializeComponent();
        }

        private void CheckBoxEx_Load(object sender, EventArgs e)
        {
            //if (NotCheckedImg == null)
            //    this.picImg.BackgroundImage = global::unis.controls.Resource.bt_checkbox;
            //else
            //    this.picImg.BackgroundImage = NotCheckedImg;

        }



        private void CheckBoxEx_Click(object sender, EventArgs e)
        {
            //OnCheck();
        }

        private void picImg_MouseClick(object sender, MouseEventArgs e)
        {
            OnCheck();
        }

        private void lblText_MouseClick(object sender, MouseEventArgs e)
        {
            OnCheck();
        }

        private void OnCheck()
        {
            if (isChecked)
            {
                isChecked = false;
                if (NotCheckedImg == null)
                    this.picImg.BackgroundImage = global::unis.controls.Resource.bt_checkbox;
                else
                    this.picImg.BackgroundImage = NotCheckedImg;


            }
            else
            {
                isChecked = true;
                if (NotCheckedImg == null)
                    this.picImg.BackgroundImage = global::unis.controls.Resource.bt_checkbox_click;
                else
                    this.picImg.BackgroundImage = CheckedImg;

            }

            if (CheckedChanged != null)
                CheckedChanged(this, new EventArgs());
        }


    }
}
