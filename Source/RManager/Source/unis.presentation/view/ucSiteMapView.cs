using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view
{
    public partial class ucSiteMapView : UserControl, IBasicStyle
    {
        List<string> m_searchControlList;

        public ucSiteMapView()
        {
            InitializeComponent();

            pnlSearch.Visible = false;
            pnlSiteMap.Visible = true;

            pnlSearch.Location = new Point(3, 53);


        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MENUTREE);
            btnMonitor.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR);

            btnTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL);
            btnTerminal_add.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL);
            btnTerminal_del.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL);
            btnTerminal_sendFirm.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPGRADE_FIRMWARE);
            btnTerminal_setOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL);
            btnTerminal_setAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_ADMIN);
            btnTerminal_sendFile.Text = MultiLanguage.GetText(MultiLanUnique.TDC_USERFILE_DOWNLOAD);

            btnEmployee.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER);
            btnEmp_add.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER);
            btnEmp_del.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER);
            btnEmp_sendTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL);
            btnEmp_userMngr.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR);
            btnEmp_mobileIssueKey.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_MANAGEMENT);
            btnEmp_searchType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_EMPLOYE);

            btnVisitor.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR);
            btnVisit_add.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_VISITOR);
            btnVisit_del.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_VISITOR);
            btnVisit_searchType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_EMPLOYE);

            btnBlacklist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST);
            btnBlacklist_del.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DELETE);
            btnBlacklist_download.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DOWNLOAD);

            btnAccess.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS);
            btnAccess_addTimeZone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_TIMEZONE);
            btnAccess_addAccessTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSTIME);
            btnAccess_addArea.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSAREA);
            btnAccess_addGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSGROUP);
            btnAccess_sendTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL);
            btnAccess_wizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);

            btnMap.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION);
            btnMap_wizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnMap_setTerminalLoc.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETTERMINAL);
            btnMap_setMapLoc.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETDRAWING);

            btnTNA.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA);
            btnTNA_specialShift.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT);
            btnTNA_workState.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE);
            btnTNA_exceptResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD);
            btnTNA_SendResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT);
            btnTNA_ProcEmpWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_PROCESS);
            btnTNA_ModWorkResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_RESULT);
            btnTNA_SearchPeriodResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT);
            btnTNA_SearchPersonResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_RESULT);
            btnTNA_ProcWorkSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_SUMMARY);
            btnTNA_ModWorkSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_SUMMARY);
            btnTNA_SearchPeriodSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY);
            btnTNA_SearchPersonSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_SUMMARY);            
            btnTNA_Wizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnTNA_RegWorkShift.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_SHIFT);
            btnTNA_RegWorkType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_TYPE);
            btnTNA_SetEmployeeWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_EMPLOYE_WORK);
            btnTNA_RegPayMoney.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_PAYMONEY);

            btnMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL);
            btnMeal_searchHistory.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY);
            btnMeal_searchDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST);
            btnMeal_searchPerson.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON);
            btnMeal_wizard.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);
            btnMeal_setCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE);
            btnMeal_regMealsCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE);
            btnMeal_mealPay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlMain.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            pnlTop.Invalidate();
        }

        public void InitData()
        {
            m_searchControlList = new List<string>();
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UPGRADE_FIRMWARE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_ADMIN));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_USERFILE_DOWNLOAD));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_MANAGEMENT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_EMPLOYE));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_VISITOR));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_VISITOR));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_EMPLOYE));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DELETE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DOWNLOAD));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_TIMEZONE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSTIME));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSAREA));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSGROUP));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETTERMINAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETDRAWING));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_PROCESS));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_RESULT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_RESULT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_SUMMARY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_SUMMARY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_SUMMARY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_SHIFT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_TYPE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SET_EMPLOYE_WORK));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_REG_PAYMONEY));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY));

            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_CHANGE_MASTERPWD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DB_BACKUP));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SERVICE_MANAGER));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_CREATE_LOG));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MERGE_LOG));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH_DATA));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_USER));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_LOG));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_EMGCY_STATUS));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_LOCKDOWN));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_RELEASE_LOCKDOWN));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOOROPEN));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOORUNLOCK));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOORLOCK));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SEND_NOTICE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_COMPANY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_HOLIDAY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_AUTHORITY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_ANTIPASSBACK));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_USERBATCH));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_REG_WORKTIME));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_REG_ATTENDANCE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ATTENDANCE));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_REG_RATEOFPAY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ENVIRENMENT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_CARDLAYOUT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_MOBILEKEY));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_ISSUE_CARD));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_DVR));
            m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_INFO));



            pnlSearch.Controls.Clear();
            foreach (string item in m_searchControlList)
            {
                unis.controls.LabelEx lbl = new controls.LabelEx();
                lbl.AutoSize = true;
                lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(132)))), ((int)(((byte)(33)))));
                //lbl.ForeColor = System.Drawing.Color.White;
                lbl.Location = new System.Drawing.Point(100, 100);
                lbl.Name = item;
                lbl.Size = new System.Drawing.Size(47, 15);
                lbl.TabIndex = 0;
                lbl.TabStop = true;
                lbl.Text = item;
                lbl.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(132)))), ((int)(((byte)(33)))));
                lbl.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(115)))), ((int)(((byte)(181)))));
                lbl.TextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(142)))), ((int)(((byte)(43)))));
                //lbl.TextColor = System.Drawing.Color.White;
                //lbl.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(115)))), ((int)(((byte)(181)))));
                //lbl.TextEnterColor = System.Drawing.Color.DarkCyan;

                lbl.TextLength = 12F;
                lbl.Visible = false;
                lbl.Click += lblFind_Click;

                pnlSearch.Controls.Add(lbl);
            }                   

            Label lblByCK = new Label();
            lblByCK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            lblByCK.AutoSize = true;
            lblByCK.ForeColor = System.Drawing.Color.Black;
            lblByCK.Location = new System.Drawing.Point(pnlSearch.Width - 60, pnlSearch.Height - 20);
            lblByCK.Name = "label1";
            lblByCK.Size = new System.Drawing.Size(36, 12);
            lblByCK.TabIndex = 0;
            lblByCK.Text = "by ck";
            pnlSearch.Controls.Add(lblByCK);

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void Destroy()
        {
        }
        #endregion

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                pnlSearch.Visible = false;
                pnlSiteMap.Visible = true;
            }
            else
            {
                pnlSearch.Visible = true;
                pnlSiteMap.Visible = false;
            }
        }

        #region Find
            
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            string str = txtSearch.Text.ToUpper();
            if (string.IsNullOrEmpty(str)) return;

            int xP = 20, yP = 10;

            //foreach (Control item in pnlSearch.Controls)
            for (int i = 0; i < pnlSearch.Controls.Count; i++)
            {
                Control item = pnlSearch.Controls[i];
                if (item is unis.controls.LabelEx)
                {
                    if (item.Text.ToUpper().IndexOf(str) > -1)
                    {
                        item.Visible = true;
                        item.Location = new Point(xP, yP);

                        yP += 30;
                        if (pnlSearch.Height < yP + 50)
                        {
                            xP += 300;
                            yP = 30;
                        }
                    }
                    else
                    {
                        item.Visible = false;
                    }
                }
            }        

            //InitData();

            //if (e.KeyChar == 13)
            //{
            //    string str = txtSearch.Text.ToUpper();
            //    int nIdx = 1;
            //    foreach (string item in m_searchControlList)
            //    {
            //        if (item.ToUpper().IndexOf(str) > -1)
            //        {
            //            unis.controls.LabelEx lbl = (unis.controls.LabelEx)pnlSearch.Controls[item];
            //            if (lbl != null)
            //            {
            //                lbl.Visible = true;
            //                lbl.Location = new Point(10, nIdx * 30);

            //                nIdx++;
            //            }
            //        }  
            //    }
            //}

        }

        void lblFind_Click(object sender, EventArgs e)
        {
            unis.controls.LabelEx lbl = (unis.controls.LabelEx)sender;
            if (lbl == null) return;


            if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR))
                btnMonitor.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL))
                btnTerminal.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL))
                btnTerminal_add.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL))
                btnTerminal_del.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_UPGRADE_FIRMWARE))
                btnTerminal_sendFirm.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL))
                btnTerminal_setOption.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_ADMIN))
                btnTerminal_setAdmin.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_USERFILE_DOWNLOAD))
                btnTerminal_sendFile.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER))
                btnEmployee.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER))
                btnEmp_add.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER))
                btnEmp_del.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL))
                btnEmp_sendTerminal.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR))
                btnEmp_userMngr.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_MANAGEMENT))
                btnEmp_mobileIssueKey.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_EMPLOYE))
                btnEmp_searchType.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR))
                btnVisitor.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_VISITOR))
                btnVisit_add.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_VISITOR))
                btnVisit_del.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_VISITOR))
                btnVisit_searchType.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST))
                btnBlacklist.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DELETE))
                btnBlacklist_del.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DOWNLOAD))
                btnBlacklist_download.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS))
                btnAccess.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_TIMEZONE))
                btnAccess_addTimeZone.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSTIME))
                btnAccess_addAccessTime.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSAREA))
                btnAccess_addArea.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSGROUP))
                btnAccess_addGroup.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL))
                btnAccess_sendTerminal.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD))
                btnAccess_wizard.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION))
                btnMap.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD))
                btnMap_wizard.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETTERMINAL))
                btnMap_setTerminalLoc.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETDRAWING))
                btnMap_setMapLoc.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA))
                btnTNA.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT))
                btnTNA_specialShift.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE))
                btnTNA_workState.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD))
                btnTNA_exceptResult.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT))
                btnTNA_SendResult.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_PROCESS))
                btnTNA_ProcEmpWork.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_RESULT))
                btnTNA_ModWorkResult.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT))
                btnTNA_SearchPeriodResult.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_RESULT))
                btnTNA_SearchPersonResult.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_EXEC_WORK_SUMMARY))
                btnTNA_ProcWorkSummary.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_SUMMARY))
                btnTNA_ModWorkSummary.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY))
                btnTNA_SearchPeriodSummary.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERSON_SUMMARY))
                btnTNA_SearchPersonSummary.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD))
                btnTNA_Wizard.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_SHIFT))
                btnTNA_RegWorkShift.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_REG_WORK_TYPE))
                btnTNA_RegWorkType.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SET_EMPLOYE_WORK))
                btnTNA_SetEmployeeWork.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_REG_PAYMONEY))
                btnTNA_RegPayMoney.PerformClick();

            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL))
                btnMeal.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY))
                btnMeal_searchHistory.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST))
                btnMeal_searchDept.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON))
                btnMeal_searchPerson.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL) + MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD))
                btnMeal_wizard.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE))
                btnMeal_setCode.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE))
                btnMeal_regMealsCode.PerformClick();
            else if (lbl.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY))
                btnMeal_mealPay.PerformClick();
            else
                SubMenu(lbl.Text);

            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_CHANGE_MASTERPWD));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DB_BACKUP));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SERVICE_MANAGER));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_CREATE_LOG));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MERGE_LOG));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH_DATA));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_USER));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_LOG));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_EMGCY_STATUS));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_LOCKDOWN));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_RELEASE_LOCKDOWN));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOOROPEN));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOORUNLOCK));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOORLOCK));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SEND_NOTICE));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DATAQUERY));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_COMPANY));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_HOLIDAY));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_AUTHORITY));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_ANTIPASSBACK));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_USERBATCH));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_REG_WORKTIME));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_REG_ATTENDANCE));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ATTENDANCE));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_REG_RATEOFPAY));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ENVIRENMENT));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_CARDLAYOUT));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_MOBILEKEY));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_ISSUE_CARD));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_DVR));
            //m_searchControlList.Add(MultiLanguage.GetText(MultiLanUnique.TDM_INFO));

        }

        private void SubMenu(string text)
        {
            if (text == MultiLanguage.GetText(MultiLanUnique.TDM_CHANGE_MASTERPWD.ToString())) // 마스터 비밀번호 변경
            {
                if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    return;
                }

                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ChangeMasterPwd);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_DB_BACKUP.ToString())) // 데이터베이스 백업 (MDB 파일만 적용)
            {
                if (!SystemConfig.LogonInfo.auth.DataBackup)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DATA_BACKUP));
                    return;
                }

                if (SocketManager.UDBClient.dbType != 1)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ONLYMDBBACKUP), MultiLanguage.GetText(MultiLanUnique.TDS_DATA_BACKUP));
                    return;
                }

                byte dwError = SocketManager.UDBClient.dbBackup("");
                if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.dbConnect(SocketManager.ODBC_UNISNAME, SocketManager.ODBC_UNISUSER, SocketManager.ODBC_UNISPSWD);
                    MessageBoxEx.Show("Database backup is completed !!!");
                }
                else
                {
                    //log.Error("[MDB_Backup] Database backup is failed !!!");
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                }
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SERVICE_MANAGER.ToString()))
            {
                if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    return;
                }

                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ServerControl);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG.ToString())) // 로그 조회
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchLogData);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_CREATE_LOG.ToString())) // 인증 로그 생성
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ExportAthenLog);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_MERGE_LOG.ToString())) // 인증 로그 병합
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportAthenLog);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH_DATA.ToString())) // 데이터 검색
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchUserData);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_USER.ToString())) // 사용자 가져오기
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportUser);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_LOG.ToString())) // 인증 기록 가져오기
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportLog);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD.ToString())) // In/Out Board
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.InOutBoard);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH_TERMINAL_DATA.ToString()))
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH_TERMINAL_DATA));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchTerminalData);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_RESET_EMGCY_STATUS.ToString())) // 단말기 상황 해제
            {
                if (SystemConfig.LogonInfo.auth.mgrScope != 2)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_SCOPE));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ResetEmergency);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_LOCKDOWN.ToString())) // 단말기 폐쇄 설정
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SetLockdown);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_RELEASE_LOCKDOWN.ToString())) // 단말기 폐쇄 해제
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ReleaseLockdown);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_DOOROPEN.ToString())) // 출입문 잠시 개방
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DoorOpen);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_DOORUNLOCK.ToString())) // 출입문 개방
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DoorUnlock);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_DOORLOCK.ToString())) // 출입문 잠금
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DoorLock);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SEND_NOTICE.ToString())) // 공지사항 전송
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SendToNotice);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_COMPANY.ToString())) // 회사 정보 관리
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.CompanyInfo);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_HOLIDAY.ToString())) // 공휴일 관리
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.HolidayInfo);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_AUTHORITY.ToString())) // 관리 권한 관리
            {
                if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.RegAuthority);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_ANTIPASSBACK.ToString())) // 안티패스백 관리
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.AntiPassbackInfo);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_USERBATCH.ToString())) // 사용자 작업 코드 일괄 배치 작업
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.UserBatch);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN.ToString())) // 위겐드 설정
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.WiegandFormat);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_CARDLAYOUT.ToString())) // 카드 레이아웃 설정
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.CardLayout);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_ISSUE_CARD.ToString()))  //스마트 카드 발행
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.CardIssue);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT.ToString())) // 출입그룹 shift 설정
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.AccessGroupSchedule);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_DVR.ToString()))
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DVRSetting);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_MOBILEKEY.ToString()))
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.MobileKey);
            }
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_PROGRAM_INFO.ToString())) // 정보
            {
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.Info);
            }
            //프로그램 도움말은 doc 파일로 제공 할것. 이재우
            else if (text == MultiLanguage.GetText(MultiLanUnique.TDM_PROGRAM_HELP.ToString())) // 도움말
            {
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.Help);
            }
        }

        #endregion

        #region SiteMap
        private void btnMonitor_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.MonitorMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Monitor, SubClassType.None);
        }

        private void btnTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.None);
        }

        private void btnTerminal_Add_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_add && SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.Add);
        }

        private void btnTerminal_del_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_del && SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.Delete);
        }

        private void btnTerminal_sendFirm_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_upgrade && SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.SendFirmware);
        }

        private void btnTerminal_setOption_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_option && SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.TerminalOption);
        }

        private void btnTerminal_setAdmin_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_admin && SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.TerminalAdmin);
        }

        private void btnTerminal_sendFile_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Terminal_sendfile && SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Terminal, SubClassType.SendUserFile);
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.None);
        }

        private void btnEmp_add_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_add && SystemConfig.LogonInfo.auth.EmployeeMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.Add);
        }

        private void btnEmp_del_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_del && SystemConfig.LogonInfo.auth.EmployeeMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.Delete);
        }

        private void btnEmp_sendTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_send && SystemConfig.LogonInfo.auth.EmployeeMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.SendUserToTerminal);
        }

        private void btnEmp_userMngr_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_terminalMgm && SystemConfig.LogonInfo.auth.EmployeeMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.TerminalUserMgr);
        }

        private void btnEmp_mobileKeyIssueMgr_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.MobileKeyIssueManagements);
        }

        private void btnEmp_searchType_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.SearchUserAuthType);
        }

        private void btnVisitor_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.VisitorMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.None);
        }

        private void btnVisit_add_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Visitor_add && SystemConfig.LogonInfo.auth.VisitorMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.Add);
        }

        private void btnVisit_del_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Visitor_del && SystemConfig.LogonInfo.auth.VisitorMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.Delete);
        }

        private void btnVisit_searchType_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.SearchUserAuthType);
        }

        private void btnBlacklist_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.BlacklistMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Blacklist, SubClassType.None);
        }

        private void btnBlacklist_del_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Blacklist_del && SystemConfig.LogonInfo.auth.BlacklistMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Blacklist, SubClassType.Delete);
        }

        private void btnBlacklist_download_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.BlacklistMgr && SystemConfig.LogonInfo.auth.BlacklistMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Blacklist, SubClassType.BlacklistDownload);
        }

        private void btnAccess_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, 0);
        }

        private void btnAccess_addTimeZone_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.TimeZone);
        }

        private void btnAccess_addAccessTime_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.AccessTime);
        }

        private void btnAccess_addArea_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.AccessArea);
        }

        private void btnAccess_addGroup_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.AccessGroup);
        }

        private void btnAccess_del_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.Delete);
        }

        private void btnAccess_sendTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.SendAccessToTerminal);
        }

        private void btnAccess_wizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Access_set && SystemConfig.LogonInfo.auth.AccessMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Access, SubClassType.AccessWizard);
        }

        private void btnMap_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.MapMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Location, SubClassType.None);
        }

        private void btnMap_searchLog_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.MapMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Location, SubClassType.SearchEventLog);
        }

        private void btnMap_setTerminalLoc_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Map_set && SystemConfig.LogonInfo.auth.MapMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Location, SubClassType.TerminalLocation);
        }

        private void btnMap_setMapLoc_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Map_set && SystemConfig.LogonInfo.auth.MapMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Location, SubClassType.WizardMap);
        }

        private void btnTNA_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.None);
        }

        private void btnTNA_specialShift_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_special && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.SpecialShift);
        }

        private void btnTNA_ProcEmpWork_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.ProcEmpWork);
        }

        private void btnTNA_ModWorkResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.ModWorkResult);
        }

        private void btnTNA_SearchPeriodResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.SearchPeriodResult);
        }

        private void btnTNA_SearchPersonResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.SearchPersonResult);
        }

        private void btnTNA_workState_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_outWorkState && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.WorkState);
        }

        private void btnTNA_exceptResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_outExceptRecord && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.ExceptResult);
        }

        private void btnTNA_ProcWorkSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.ProcWorkSummary);
        }

        private void btnTNA_ModWorkSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.ModWorkSummary);
        }

        private void btnTNA_SearchPeriodSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.SearchPeriodSummary);
        }

        private void btnTNA_SearchPersonSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.SearchPersonSummary);
        }

        private void btnTNA_SendResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_sendResult && SystemConfig.LogonInfo.auth.TNAMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.TimeAndAttendance, SubClassType.SendResult);
        }
        private void btnTNA_Wizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.WizardWork);
        }

        private void btnTNA_RegWorkShift_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.RegWorkShift);
        }

        private void btnTNA_RegWorkType_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.RegWorkType);
        }

        private void btnTNA_SetEmployeeWork_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.SetEmployeeWork);
        }

        private void btnTNA_RegPayMoney_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(MainClassType.TimeAndAttendance, SubClassType.RegPayMoney);
        }


        private void btnMeal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.None);
        }

        private void btnMeal_searchHistory_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_outRecord && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.SearchMealHistory);
        }

        private void btnMeal_searchDept_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_outDept && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.SearchDeptMeal);
        }

        private void btnMeal_searchPerson_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_outPerson && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.SearchPersonMeal);
        }

        private void btnMeal_wizard_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.WizardMeal);
        }

        private void btnMeal_setCode_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.SetMealCode);
        }

        private void btnMeal_regMealsCode_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.SetMealsCode);
        }

        private void btnMeal_mealPay_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Meal_set && SystemConfig.LogonInfo.auth.MealMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            MainControl.ChangeView(unis.datamodel.MainClassType.Meal, SubClassType.SetMealPay);
        }

        #endregion

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));

        }

        private void ucSiteMapView_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Height - pnlTop.Height);

            pnlSiteMap.Size = new Size(pnlMain.Width - 20, pnlMain.Height - 70);
            pnlSearch.Size = new Size(pnlMain.Width - 20, pnlMain.Height - 70);
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
            //Pen pen = new Pen(Color.FromArgb(2, 115, 181));//0, 173, 239));
            //e.Graphics.DrawLine(pen, new Point(btnMonitor.Location.X - 30, btnMonitor.Location.Y - 20), new Point(btnMonitor.Location.X - 5, btnMonitor.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnTerminal.Location.X - 30, btnTerminal.Location.Y - 20), new Point(btnTerminal.Location.X - 5, btnTerminal.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnEmployee.Location.X - 30, btnEmployee.Location.Y - 20), new Point(btnEmployee.Location.X - 5, btnEmployee.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnVisitor.Location.X - 30, btnVisitor.Location.Y - 20), new Point(btnVisitor.Location.X - 5, btnVisitor.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnBlacklist.Location.X - 30, btnBlacklist.Location.Y - 20), new Point(btnBlacklist.Location.X - 5, btnBlacklist.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnAccess.Location.X - 30, btnAccess.Location.Y - 20), new Point(btnAccess.Location.X - 5, btnAccess.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnMap.Location.X - 30, btnMap.Location.Y - 20), new Point(btnMap.Location.X - 5, btnMap.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnTNA.Location.X - 30, btnTNA.Location.Y - 20), new Point(btnTNA.Location.X - 5, btnTNA.Location.Y - 5));
            //e.Graphics.DrawLine(pen, new Point(btnMeal.Location.X - 30, btnMeal.Location.Y - 20), new Point(btnMeal.Location.X - 5, btnMeal.Location.Y - 5));

        }

        private void pnlSiteMap_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.FromArgb(2, 115, 181));//0, 173, 239));
            e.Graphics.DrawLine(pen, new Point(btnMonitor.Location.X - 30, btnMonitor.Location.Y - 20), new Point(btnMonitor.Location.X - 5, btnMonitor.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnTerminal.Location.X - 30, btnTerminal.Location.Y - 20), new Point(btnTerminal.Location.X - 5, btnTerminal.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnEmployee.Location.X - 30, btnEmployee.Location.Y - 20), new Point(btnEmployee.Location.X - 5, btnEmployee.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnVisitor.Location.X - 30, btnVisitor.Location.Y - 20), new Point(btnVisitor.Location.X - 5, btnVisitor.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnBlacklist.Location.X - 30, btnBlacklist.Location.Y - 20), new Point(btnBlacklist.Location.X - 5, btnBlacklist.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnAccess.Location.X - 30, btnAccess.Location.Y - 20), new Point(btnAccess.Location.X - 5, btnAccess.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnMap.Location.X - 30, btnMap.Location.Y - 20), new Point(btnMap.Location.X - 5, btnMap.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnTNA.Location.X - 30, btnTNA.Location.Y - 20), new Point(btnTNA.Location.X - 5, btnTNA.Location.Y - 5));
            e.Graphics.DrawLine(pen, new Point(btnMeal.Location.X - 30, btnMeal.Location.Y - 20), new Point(btnMeal.Location.X - 5, btnMeal.Location.Y - 5));

        }

        private void picEnter_MouseClick(object sender, MouseEventArgs e)
        {
            txtSearch_KeyPress(this, new KeyPressEventArgs((char)13));
        }





















    }
}
