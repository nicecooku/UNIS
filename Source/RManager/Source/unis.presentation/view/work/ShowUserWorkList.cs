using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.work
{
    public partial class ShowUserWorkList : BasicStyleFm
    {
        // Declare a Hashtable array in which to store the groups.
        private Hashtable[] groupTables;



        public ShowUserWorkList(int workState, DateTime dt)
        {
            InitializeComponent();

            SetList(workState, dt);


            groupTables = new Hashtable[lsvUsers.Columns.Count];
            for (int column = 0; column < lsvUsers.Columns.Count; column++)
            {
                // Create a hash table containing all the groups 
                // needed for a single column.
                groupTables[column] = CreateGroupsTable(column);
            }

            // Start with the groups created for the Title column.
            //SetGroups(3);
        }

        public override void InitControlText()
        {
            base.InitControlText();

            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLOSE);

            rdbNone.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE);
            rdbID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            rdbName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            rdbUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            rdbDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_dept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);

            lblPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE);


        }

        private void SetList(int workState, DateTime dt)
        {
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_name = new byte[30+1];    byte[] l_name = new byte[4];       // 190319 otk
            byte[] d_unique = new byte[30+1]; byte[] l_unique = new byte[4];      // 190319 otk
            byte[] d_officecd = new byte[30 + 1]; byte[] l_officecd = new byte[4];  // 190319 otk
            byte[] d_officenm = new byte[30 + 1]; byte[] l_officenm = new byte[4];  // 190319 otk
            byte[] d_workState = new byte[4]; byte[] l_workState = new byte[4];
            byte[] d_late = new byte[4]; byte[] l_late = new byte[4];

            //string wq = string.Format("where C_WorkDate = '{0}' and L_Complete=1 group by l_uid, l_mode", dt.ToString("yyyyMMdd"));
            string wq = string.Format("where C_WorkDate = '{0}' and L_Complete=1 and L_WorkState <> 0", dt.ToString("yyyyMMdd"));

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 6, wq,                 // 3 -> 6 변경 190319 otk
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "L_WorkState", UDBClient.DefColType.COL_LONG, d_workState, d_workState.Length, l_workState,
                            "L_LateTime", UDBClient.DefColType.COL_LONG, d_late, d_late.Length, l_late,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                            "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, d_officecd, d_officecd.Length, l_officecd
                            );
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        int nWorkState = BitConverter.ToInt32(d_workState, 0);
                        int nLateTime = BitConverter.ToInt32(d_late, 0);
                        //190319 otk 삭제된 사용자 예외처리 추가
                        string strname = "", strunique = "", strofficecd = "", strofficename = "";
                        strname = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        strunique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        strofficecd = Common.GetString(d_officecd, 0, BitConverter.ToInt32(l_officecd, 0));

                        User usr = SystemConfig.UserInfo.GetUser(nUid);

                        //190319 otk 삭제된 사용자 예외처리 추가
                        if(usr == null)
                        {
                            if (workState == 1 && nWorkState == 1) // 출근
                            {
                                ListViewItem lvi = new ListViewItem(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                lvi.SubItems.Add(strname);
                                lvi.SubItems.Add(strunique);
                                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(strofficecd)));
                                lsvUsers.Items.Add(lvi);
                            }
                            else if (workState == 2 && nWorkState == 2) // 결근 
                            {
                                ListViewItem lvi = new ListViewItem(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                lvi.SubItems.Add(strname);
                                lvi.SubItems.Add(strunique);
                                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(strofficecd)));
                                lsvUsers.Items.Add(lvi);
                            }
                            if (workState == 3 && nLateTime > 0) // 지각
                            {
                                ListViewItem lvi = new ListViewItem(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                lvi.SubItems.Add(strname);
                                lvi.SubItems.Add(strunique);
                                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(strofficecd)));
                                lsvUsers.Items.Add(lvi);
                            }
                        }
                        else
                        {
                            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(nUid);

                            if (workState == 1 && nWorkState == 1) // 출근
                            {
                                ListViewItem lvi = new ListViewItem(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                lvi.SubItems.Add(usr.Name);
                                lvi.SubItems.Add(usr.Unique);
                                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post)));
                                lsvUsers.Items.Add(lvi);
                            }
                            else if (workState == 2 && nWorkState == 2) // 결근 
                            {
                                ListViewItem lvi = new ListViewItem(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                lvi.SubItems.Add(usr.Name);
                                lvi.SubItems.Add(usr.Unique);
                                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post)));
                                lsvUsers.Items.Add(lvi);
                            }
                            if (workState == 3 && nLateTime > 0) // 지각
                            {
                                ListViewItem lvi = new ListViewItem(nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                lvi.SubItems.Add(usr.Name);
                                lvi.SubItems.Add(usr.Unique);
                                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post)));
                                lsvUsers.Items.Add(lvi);
                            }
                        }

                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        //bResult = false;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    //bResult = false;
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();

                string str = "";
                if (workState == 1)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);
                else if (workState == 2)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_ABSENTEEISM);
                else if (workState == 3)
                    str = MultiLanguage.GetText(MultiLanUnique.TDS_LATE);

                this.Text = string.Format("{0},  User Count:{1}", str, lsvUsers.Items.Count);
            }
        }

        private void lsvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvUsers.SelectedItems.Count < 1) return;

            int nUID = Convert.ToInt32(lsvUsers.SelectedItems[0].SubItems[0].Text);
            DBFunction dbFunc = new DBFunction();
            UserPicture up = dbFunc.GetUserPictuer(nUID);

            if (up == null)
                picUser.Image = null;
            else
                picUser.Image = up.GetImage();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        // Creates a Hashtable object with one entry for each unique
        // subitem value (or initial letter for the parent item)
        // in the specified column.
        private Hashtable CreateGroupsTable(int column)
        {
            // Create a Hashtable object.
            Hashtable groups = new Hashtable();

            // Iterate through the items in myListView.
            foreach (ListViewItem item in lsvUsers.Items)
            {
                // Retrieve the text value for the column.
                string subItemText = item.SubItems[column].Text;

                // Use the initial letter instead if it is the first column.
                //if (column == 0)
                //{
                //================================================================
                // 출근/결근/지각 시 더블클릭 시 죽는 현상 (사원번호 없으면 죽음)
                // 180518 otk
                //================================================================
                if(subItemText.CompareTo("") != 0)
                    subItemText = subItemText.Substring(0, 1);
                //================================================================
                //}

                // If the groups table does not already contain a group
                // for the subItemText value, add a new group using the 
                // subItemText value for the group header and Hashtable key.
                if (!groups.Contains(subItemText))
                {
                    groups.Add(subItemText, new ListViewGroup(subItemText,
                        HorizontalAlignment.Left));
                }
            }

            // Return the Hashtable object.
            return groups;
        }

        // Sets myListView to the groups created for the specified column.
        private void SetGroups(int column)
        {
            // Remove the current groups.
            lsvUsers.Groups.Clear();

            // Retrieve the hash table corresponding to the column.
            Hashtable groups = (Hashtable)groupTables[column];

            // Copy the groups for the column to an array.
            ListViewGroup[] groupsArray = new ListViewGroup[groups.Count];
            groups.Values.CopyTo(groupsArray, 0);

            // Sort the groups and add them to myListView.
            //Array.Sort(groupsArray, new ListViewGroupSorter(lsvUsers.Sorting));
            Array.Sort(groupsArray, new ListViewGroupSorter(SortOrder.Descending));
            lsvUsers.Groups.AddRange(groupsArray);

            // Iterate through the items in myListView, assigning each 
            // one to the appropriate group.
            foreach (ListViewItem item in lsvUsers.Items)
            {
                // Retrieve the subitem text corresponding to the column.
                string subItemText = item.SubItems[column].Text;

                // For the Title column, use only the first letter.
                //if (column == 0)
                //{
                subItemText = subItemText.Substring(0, 1);
                //}

                // Assign the item to the matching group.
                item.Group = (ListViewGroup)groups[subItemText];
            }
        }

        // Sorts ListViewGroup objects by header value.
        private class ListViewGroupSorter : IComparer
        {
            private SortOrder order;

            // Stores the sort order.
            public ListViewGroupSorter(SortOrder theOrder)
            {
                order = theOrder;
            }

            // Compares the groups by header value, using the saved sort
            // order to return the correct value.
            public int Compare(object x, object y)
            {
                int result = String.Compare(
                    ((ListViewGroup)x).Header,
                    ((ListViewGroup)y).Header
                );
                //if (order == SortOrder.Ascending)
                if (order == SortOrder.Descending)
                {
                    return result;
                }
                else
                {
                    return -result;
                }
            }
        }

        private void rdbGroupBy_Click(object sender, EventArgs e)
        {
            if (rdbNone.Checked)
            {
                lsvUsers.Groups.Clear();
                lsvUsers.GridLines = true;
            }
            else if (rdbID.Checked)
            {
                SetGroups(0);
                lsvUsers.GridLines = false;
            }
            else if (rdbName.Checked)
            {
                SetGroups(1);
                lsvUsers.GridLines = false;
            }
            else if (rdbUnique.Checked)
            {
                SetGroups(2);
                lsvUsers.GridLines = false;
            }
            else if (rdbDept.Checked)
            {
                SetGroups(3);
                lsvUsers.GridLines = false;
            }
        }



    }
}
