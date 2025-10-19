using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.map
{
    public partial class InfoTerminalMap : BasicStyleFm
    {
        public InfoTerminalMap(int tid)
        {
            InitializeComponent();



            foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
            {
                cbbOffice.Items.Add(Common.GetCodeNameString(cn));
            }
            foreach (CodeName passback in SystemConfig.AntiPassbackInfo.GetCodeNames())
            {
                cbbAreaIn.Items.Add(string.Format("{0} : {1}", passback.Code, passback.Name));
                cbbAreaOut.Items.Add(string.Format("{0} : {1}", passback.Code, passback.Name));
            }

            SetDataToView(tid);
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_INFO);
            // Text 변경
            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblOffice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblPlace.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            lblRemark.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
            lblRegDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);
            lblAreaIn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_ENTER);
            lblAreaOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_EXIT);
            chkWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE);
            chkMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
            chkSchool.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL);

            grbBasic.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO);
            grbAntiPassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK);
            grbFunction.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);//TDS_TERMINAL_FUNCTION));

            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            
            btnClose.Font = font;
        }

        public void InitData()
        { 
        }

        public void Destroy()
        { }
        #endregion

        private void SetDataToView(int tid)
        {
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null) return;

            txtID.Text = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            txtName.Text = t.Name;
            if (t.FnWork == 1)
                chkWork.Checked = true;
            if (t.FnMeal == 1)
                chkMeal.Checked = true;
            if (t.FnSchool == 1)
                chkSchool.Checked = true;

            string strRegDate = t.RegDate.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "-").Insert(4, "-"); ;
            dtpRegDate.Text = strRegDate;
            cbbOffice.SelectedIndex = cbbOffice.FindString(t.Office);
            cbbAreaIn.SelectedIndex = cbbAreaIn.FindString(t.AreaIn);
            cbbAreaOut.SelectedIndex = cbbAreaOut.FindString(t.AreaOut);
            cbbAreaIn.Text = t.AreaIn;
            cbbAreaOut.Text = t.AreaOut;
            txtRemark.Text = t.Remark;
            txtPlace.Text = t.Place;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
