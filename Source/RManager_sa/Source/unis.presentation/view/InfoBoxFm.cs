using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace unis.presentation.view
{
    public partial class InfoBoxFm : BasicStyleFm
    {
        public InfoBoxFm()
        {
            InitializeComponent();

        }

        public void Add(string msg)
        {
            textBox1.Text += msg + Environment.NewLine;
        }

        public void Clear()
        {
            textBox1.Text = "";
        }
    }
}
