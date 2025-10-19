
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

using VideoOS.Platform;
using VideoOS.Platform.Admin;
using VideoOS.Platform.UI;

namespace XProtect_AdminPlugin.Admin
{
    /// <summary>
    /// This UserControl only contains a configuration of the Name for the Item.
    /// The methods and properties are used by the ItemManager, and can be changed as you see fit.
    /// </summary>
    public partial class XProtect_AdminPluginUserControl : UserControl
    {
        internal event EventHandler ConfigurationChangedByUser;
        
        public XProtect_AdminPluginUserControl()
        {
            InitializeComponent();


        }

        internal String DisplayName
        {
            //get { return textBoxName.Text; }
            //set { textBoxName.Text = value; }

            get { return ""; }
            set { this.Text = value; }


        }

        /// <summary>
        /// Ensure that all user entries will call this method to enable the Save button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        internal void OnUserChange(object sender, EventArgs e)
        {
            if (ConfigurationChangedByUser != null)
                ConfigurationChangedByUser(this, new EventArgs());
        }

        internal void FillContent(Item item)
        {
            //textBoxName.Text = item.Name;
        }

        internal void UpdateItem(Item item)
        {
          
        }

        internal void ClearContent()
        {

        }

        public void Close()
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // exe ½ÇÇà
        }














    }
}
