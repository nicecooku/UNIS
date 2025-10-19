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

namespace unis.presentation.view.work
{
    public partial class SelectShiftFm : BasicStyleFm
    {
        public SelectShiftFm()
        {
            InitializeComponent();
        }

        private void SelectShiftFm_Load(object sender, EventArgs e)
        {
            lsvData.Items.Clear();
            foreach (CodeName cn in SystemConfig.WorkShiftInfo.GetCodeNames())
            {
                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lsvData.Items.Add(lvi);
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_SHIFT);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CODE2);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void lsvData_MouseClick(object sender, MouseEventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1) return;


        }


    }
}
