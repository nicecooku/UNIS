using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.socket;
using unis.common;

namespace unis.presentation.view
{
#if _UNIS_BASIC
    public partial class DeleteConfirmFm : BasicStyle3Fm_Basic
#else
    public partial class DeleteConfirmFm : BasicStyle3Fm
#endif
    {
        public delegate void DeleteDelegate(int id, bool isSucces);
        public event DeleteDelegate onDelete;

        MainClassType m_type;
        CodeNames m_codes;

        bool isCancel = false;

        DBFunction dbFunction = new DBFunction();

        public DeleteConfirmFm(MainClassType type, CodeNames codes)
        {
            InitializeComponent();

            m_type = type;
            m_codes = codes;

            //InitControlText();

            SetDataView();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //int cCount = 0;
            this.lsvDelete.Columns.Clear();
            ColumnHeader column;
            switch (m_type)
            {
                case MainClassType.Terminal:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_DELETE_TERMINAL) + string.Format(" ({0}: {1})", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), m_codes.Count); //"단말기 삭제";
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_DELETE);// "선택된 단말기 리스트를 삭제합니다.";
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);

                    break;
                case MainClassType.Employee:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_DELETE_USER)+ string.Format(" ({0}: {1})", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), m_codes.Count);; //"사원 삭제";
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_DELETE);// "선택된 사원 리스트를 삭제합니다.";
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
                    column.Width = 70;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);

                    break;
                case MainClassType.Visitor:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_DELETE_VISITOR)+ string.Format(" ({0}: {1})", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), m_codes.Count);; //"사원 삭제";
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_VISITOR_DELETE);

                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_COMPANY);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_INFO);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);

                    break;
                case MainClassType.Blacklist:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_DELETE_BLACKLIST)+ string.Format(" ({0}: {1})", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), m_codes.Count);;
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_BLACKLIST_DELETE);

                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDC_UNIQUE_NUMBER);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
                    column.Width = 60;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    break;
                case MainClassType.Access:
                    break;
                case MainClassType.Location:
                    break;
                case MainClassType.TimeAndAttendance:
                    break;
                case MainClassType.Meal:
                    break;
                default:
                    this.Text = string.Format(" ({0}: {1})", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), m_codes.Count);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE);

                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                    column.Width = 80;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    column = new ColumnHeader();
                    column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                    column.Width = 200;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    this.lsvDelete.Columns.Add(column);
                    break;
            }

            btnDelete.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnCancel.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnDelete.Font = Font;
            btnCancel.Font = Font;
        }


        private void SetDataView()
        {
            switch (m_type)
            {
                case MainClassType.Terminal:
                    foreach (CodeName cn in m_codes.GetCodeNames())
                    {
                        Terminal t = SystemConfig.TerminalInfo.GetTerminal(Convert.ToInt32(cn.Code));
                        ListViewItem lvi = new ListViewItem(cn.Code);
                        lvi.SubItems.Add(t.Name);
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office));
                        if (t.InstallType == 0)
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FIXED));
                        else
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_PORTABLE));
                        lvi.SubItems.Add(t.Place);
                        lvi.SubItems.Add("");
                        lsvDelete.Items.Add(lvi);
                    }
                    break;
                case MainClassType.Employee:
                    foreach (CodeName cn in m_codes.GetCodeNames())
                    {
                        User usr = SystemConfig.UserInfo.GetUser(Convert.ToInt32(cn.Code));
                        Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(cn.Code));
                        ListViewItem lvi = new ListViewItem(cn.Code);
                        if (usr == null)
                        {
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add("");
                        }
                        else
                        {
                            lvi.SubItems.Add(usr.Name);
                            lvi.SubItems.Add(usr.Unique);
                        }
                        if (emp == null)
                        {
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add("");
                        }
                        else
                        {
                            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
                            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
                            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff));
                        }

                        lvi.SubItems.Add("");
                        lsvDelete.Items.Add(lvi);
                    }
                    break;
                case MainClassType.Visitor:
                    foreach (CodeName cn in m_codes.GetCodeNames())
                    {
                        User usr = SystemConfig.UserInfo.GetUser(Convert.ToInt32(cn.Code));
                        Visitor visitor = SystemConfig.VisitorInfo.GetVisitor(usr.ID);

                        ListViewItem lvi = new ListViewItem(cn.Code);
                        lvi.SubItems.Add(usr.Name);
                        lvi.SubItems.Add(usr.Unique);
                        lvi.SubItems.Add(visitor.Company);
                        lvi.SubItems.Add(visitor.Info);
                        lvi.SubItems.Add("");
                        lsvDelete.Items.Add(lvi);
                    }
                    break;
                case MainClassType.Blacklist:
                    foreach (CodeName cn in m_codes.GetCodeNames())
                    {
                        User usr = SystemConfig.UserInfo.GetUser(Convert.ToInt32(cn.Code));
                        ListViewItem lvi = new ListViewItem(cn.Code);
                        lvi.SubItems.Add(usr.Name);
                        lvi.SubItems.Add(usr.Unique);
                        if (usr.Type == Global.USER_EMPLOYE)
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
                        else if (usr.Type == Global.USER_VISITOR)
                            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
                        else
                            lvi.SubItems.Add("");
                        string strRegDate = string.Format("{0}-{1}-{2} {3}:{4}:{5}", usr.RegDate.Remove(4), usr.RegDate.Remove(6).Remove(0, 4), usr.RegDate.Remove(8).Remove(0, 6),
                                                    usr.RegDate.Remove(10).Remove(0, 8), usr.RegDate.Remove(12).Remove(0, 10), usr.RegDate.Remove(0, 12));
                        lvi.SubItems.Add(strRegDate);
                        lvi.SubItems.Add("");
                        lsvDelete.Items.Add(lvi);
                    }
                    break;
                case MainClassType.Access:
                    break;
                case MainClassType.Location:
                    break;
                case MainClassType.TimeAndAttendance:
                    break;
                case MainClassType.Meal:
                    break;
                default:
                    foreach (CodeName cn in m_codes.GetCodeNames())
                    {
                        ListViewItem lvi = new ListViewItem(cn.Code);
                        lvi.SubItems.Add(cn.Name);
                        //lvi.SubItems.Add("");
                        lsvDelete.Items.Add(lvi);
                    }
                    break;
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            btnDelete.Enabled = false;

            bool isPefect = true;

            switch (m_type)
            {
                case MainClassType.Terminal:
                    for (int i = 0; i < lsvDelete.Items.Count; i++)
                    {
                        if (isCancel)
                            break;
                        try
                        {
                            int tid = Convert.ToInt32(lsvDelete.Items[i].SubItems[0].Text);
                            bool isSuccess = dbFunction.DBDeleteTerminal(tid);
                            if (isSuccess)
                            {
                                SystemConfig.TerminalInfo.Remove(tid);

                                lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                lsvDelete.Items[i].BackColor = Color.LightSkyBlue;
                                if (onDelete != null)
                                    onDelete(tid, isSuccess);
                            }
                            else
                            {
                                lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                lsvDelete.Items[i].BackColor = Color.OrangeRed;
                                isPefect = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL) + ex.Message;
                            lsvDelete.Items[i].BackColor = Color.OrangeRed;
                            isPefect = false;
                        }

                        //if (i % 100 == 0)
                            Application.DoEvents();
                    }
                    break;
                case MainClassType.Employee:
                    for (int i = 0; i < lsvDelete.Items.Count; i++)
                    {
                        if (isCancel)
                            break;
                        try
                        {
                            int uid = Convert.ToInt32(lsvDelete.Items[i].SubItems[0].Text);
                            bool isSuccess = dbFunction.DBDeleteEmploye(uid);
                            if (isSuccess)
                            {
                                User usr = SystemConfig.UserInfo.GetUser(uid);
                                SystemConfig.UserInfo.Remove(uid);
                                SystemConfig.EmployeeInfo.Remove(uid);
                                //SystemConfig.UserCardInfo.Remove(uid);
                                //SystemConfig.UserFingerInfo.Remove(uid);
                                //SystemConfig.UserPictureInfo.Remove(uid);
                                //SystemConfig.UserFaceInfo.Remove(uid);                                

                                DBFunction dbFunc = new DBFunction();
                                dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, uid, usr.AccessGroup, "");

                                lsvDelete.Items[i].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                lsvDelete.Items[i].BackColor = Color.LightSkyBlue;
                                if (onDelete != null)
                                    onDelete(uid, isSuccess);
                            }
                            else
                            {
                                lsvDelete.Items[i].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                lsvDelete.Items[i].BackColor = Color.OrangeRed;
                                isPefect = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            lsvDelete.Items[i].SubItems[6].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL) + ex.Message;
                            lsvDelete.Items[i].BackColor = Color.OrangeRed;
                            isPefect = false;
                        }

                        lsvDelete.Items[i].Selected = true;
                        lsvDelete.Items[i].EnsureVisible();
                        Application.DoEvents();
                    }
                    break;
                case MainClassType.Visitor:
                    for (int i = 0; i < lsvDelete.Items.Count; i++)
                    {
                        if (isCancel)
                            break;
                        try
                        {
                            int uid = Convert.ToInt32(lsvDelete.Items[i].SubItems[0].Text);
                            bool isSuccess = dbFunction.DBDeleteVisitor(uid);
                            if (isSuccess)
                            {
                                SystemConfig.UserInfo.Remove(uid);
                                SystemConfig.VisitorInfo.Remove(uid);
                                //SystemConfig.UserCardInfo.Remove(uid);
                                //SystemConfig.UserFingerInfo.Remove(uid);
                                //SystemConfig.UserPictureInfo.Remove(uid);
                                //SystemConfig.UserFaceInfo.Remove(uid);            

                                lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                lsvDelete.Items[i].BackColor = Color.LightSkyBlue;
                                if (onDelete != null)
                                {
                                    onDelete(uid, isSuccess);
                                }
                            }
                            else
                            {
                                lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                lsvDelete.Items[i].BackColor = Color.OrangeRed;
                                isPefect = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL) + ex.Message;
                            lsvDelete.Items[i].BackColor = Color.OrangeRed;
                            isPefect = false;
                        }

                        lsvDelete.Items[i].Selected = true;
                        lsvDelete.Items[i].EnsureVisible();
                        Application.DoEvents();
                    }
                    break;
                case MainClassType.Blacklist:
                    for (int i = 0; i < lsvDelete.Items.Count; i++)
                    {
                        if (isCancel)
                            break;
                        try
                        {
                            int uid = Convert.ToInt32(lsvDelete.Items[i].SubItems[0].Text);
                            if (lsvDelete.Items[i].SubItems[3].Text == MultiLanguage.GetText(MultiLanUnique.TDS_USER))
                            {
                                bool isSuccess = dbFunction.DBDeleteEmploye(uid);
                                if (isSuccess)
                                {
                                    SystemConfig.UserInfo.Remove(uid);
                                    SystemConfig.EmployeeInfo.Remove(uid);
                                    //SystemConfig.UserCardInfo.Remove(uid);
                                    //SystemConfig.UserFingerInfo.Remove(uid);
                                    //SystemConfig.UserPictureInfo.Remove(uid);
                                    //SystemConfig.UserFaceInfo.Remove(uid);

                                    DBFunction dbFunc = new DBFunction();   
                                    dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, uid, "", ""); // 블랙리스트에서 사용자 삭제 시 단말기 삭제 되도록 수정 180502 otk

                                    lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                    lsvDelete.Items[i].BackColor = Color.LightSkyBlue;
                                    if (onDelete != null)
                                        onDelete(uid, isSuccess);
                                }
                                else
                                {
                                    lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                    lsvDelete.Items[i].BackColor = Color.OrangeRed;
                                    isPefect = false;
                                }
                            }
                            else if (lsvDelete.Items[i].SubItems[3].Text == MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR))
                            {
                                bool isSuccess = dbFunction.DBDeleteVisitor(uid);
                                if (isSuccess)
                                {
                                    SystemConfig.UserInfo.Remove(uid);
                                    SystemConfig.VisitorInfo.Remove(uid);
                                    //SystemConfig.UserCardInfo.Remove(uid);
                                    //SystemConfig.UserFingerInfo.Remove(uid);
                                    //SystemConfig.UserPictureInfo.Remove(uid);
                                    //SystemConfig.UserFaceInfo.Remove(uid);          

                                    lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                    lsvDelete.Items[i].BackColor = Color.LightSkyBlue;
                                    if (onDelete != null)
                                        onDelete(uid, isSuccess);
                                }
                                else
                                {
                                    lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                    lsvDelete.Items[i].BackColor = Color.OrangeRed;
                                    isPefect = false;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            lsvDelete.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL) + ex.Message;
                            lsvDelete.Items[i].BackColor = Color.OrangeRed;
                            isPefect = false;
                        }

                        //if (i % 100 == 0)
                            Application.DoEvents();
                    }
                    break;
                case MainClassType.Access:
                    break;
                case MainClassType.Location:
                    break;
                case MainClassType.TimeAndAttendance:
                    break;
                case MainClassType.Meal:
                    break;
                default:
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    break;
            }

            btnDelete.Visible = false;
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);

            if (isPefect)
            {
                this.Close();
            }

            btnDelete.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            isCancel = true;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.Close();
        }

    }
}
