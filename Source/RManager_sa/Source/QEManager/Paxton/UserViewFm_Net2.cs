using PaxtonInterlock;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.presentation.view;
using unis.presentation.view.menu;
using unis.presentation.view.terminal;
using unis.socket;
using unis.socket.client;

namespace QEManager
{
    public partial class UserViewFm_Net2 : BasicStyleFm
    {
        private LogManager log = new LogManager(LogType.QEManager, Application.StartupPath);

        public UserInfo[] Users;
        public string Msg;

        public UserViewFm_Net2()
        {
            InitializeComponent();
        }

        private void UserFm_Net2_Load(object sender, EventArgs e)
        {
            LoadUsers(null);
        }

        private void LoadUsers(string filter)
        {
            try
            {
                lsvUsers.Items.Clear();

                if (Users.Length < 1)
                {
                    MessageBox.Show(string.Format("No user, LastErrorMessage:{0}", Msg));
                    return;
                }

                foreach (UserInfo user in Users)
                {
                    ListViewItem itm = new ListViewItem(user.UserId.ToString());// lsvUsers.Items.Add(user.UserId.ToString());
                    itm.SubItems.Add(user.FirstName);
                    itm.SubItems.Add(user.Surname);
                    itm.SubItems.Add(user.Department);
                    itm.SubItems.Add(user.AccessLevel);

                    lsvUsers.Items.Add(itm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


    }
}
