using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BEManager
{
    public partial class ucColorButton : Label
    {
        [Category("SubButton")]
        [Description("Button Down Color")]
        public Color MouseEnterColor { get; set; }

        [Category("SubButton")]
        [Description("Button Down Color")]
        public Color MouseLeaveColor { get; set; }

        [Category("SubButton")]
        [Description("Button Down Color")]
        public Color MouseDownColor { get; set; }

        //[Category("SubButton")]
        //[Description("Text Color")]
        //public Color ButtonTextColor { get; set; }

        //[Category("SubButton")]
        //[Description("Text Down Color")]
        //public Color ButtonTextDownColor { get; set; }

        public ucColorButton()
        {
            InitializeComponent();

            this.BackColor = MouseLeaveColor;
            TextAlign = ContentAlignment.MiddleCenter;
        }

        private void ucColorButton_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = MouseEnterColor;
        }

        private void ucColorButton_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = MouseLeaveColor;
        }

        private void ucColorButton_MouseDown(object sender, MouseEventArgs e)
        {
            this.BackColor = MouseDownColor;
        }
    }
}
