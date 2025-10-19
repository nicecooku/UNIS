using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using XProtect_AdminPlugin.Admin;

namespace XProtect_Demo
{
    public partial class AdminPluginFm : Form
    {
        private XProtect_AdminPlugin.Admin.XProtect_AdminPluginUserControl xProtect_AdminPluginUserControl1;

        public AdminPluginFm()
        {
            this.xProtect_AdminPluginUserControl1 = new XProtect_AdminPlugin.Admin.XProtect_AdminPluginUserControl();
            // 
            // xProtect_AdminPluginUserControl1
            // 
            this.xProtect_AdminPluginUserControl1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.xProtect_AdminPluginUserControl1.Location = new System.Drawing.Point(12, 12);
            this.xProtect_AdminPluginUserControl1.Name = "xProtect_AdminPluginUserControl1";
            this.xProtect_AdminPluginUserControl1.Size = new System.Drawing.Size(838, 493);
            this.xProtect_AdminPluginUserControl1.TabIndex = 0;

            InitializeComponent();

            this.Controls.Add(this.xProtect_AdminPluginUserControl1);




        }

        private void AdminPluginFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            xProtect_AdminPluginUserControl1 = null;
        }

    }
}
