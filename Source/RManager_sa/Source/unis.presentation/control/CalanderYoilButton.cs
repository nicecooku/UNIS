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
    public partial class CalanderYoilButton : UserControl
    {
        public CalanderYoilButton()
        {
            InitializeComponent();

        }

        public string ButtonText
        {
            get { return lblText.Text; }
            set { lblText.Text = value; }
        }

        private void ucTabButton_Paint(object sender, PaintEventArgs e)
        {
            Brush topBrush = new SolidBrush(Color.FromArgb(75, 73, 86));
            Brush BottomBrush = new SolidBrush(Color.FromArgb(41, 38, 49));
            e.Graphics.FillRectangle(topBrush, new Rectangle(0, 0, this.Width, 1));
            e.Graphics.FillRectangle(BottomBrush, new Rectangle(0, this.Height - 1, this.Width, this.Height));

        }

    }
}
