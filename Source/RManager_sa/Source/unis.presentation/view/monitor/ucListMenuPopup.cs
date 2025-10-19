using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.monitor
{
    public partial class ucListMenuPopup : UserControl
    {
        public delegate void ClickEvent(ClickType type);
        public event ClickEvent onClick;

        public ucListMenuPopup()
        {
            InitializeComponent();          
        }

        private void ucListMenuPopup_Load(object sender, EventArgs e)
        {
            btnClear.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_LISTCLEAR);
            btnSetColumns.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (onClick != null) onClick(ClickType.Clear);
        }

        private void btnSetColumns_Click(object sender, EventArgs e)
        {
            if (onClick != null) onClick(ClickType.SetColumns);
        }

      
    }

    public enum ClickType
    {
        Clear,
        SetColumns,
    }
}
