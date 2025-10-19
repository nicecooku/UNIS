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

namespace unis.presentation.view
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
            btnRefresh.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSetColumns.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            btnFind.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSave.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
        }

        private void ucListMenuPopup_Paint(object sender, PaintEventArgs e)
        {
            //Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(227, 227, 227));
            //Pen pen = new Pen(oSeparation1Brush);

            //e.Graphics.DrawLine(pen, 100, 0, 100, this.Height);
            //e.Graphics.DrawLine(pen, 200, 0, 200, this.Height);
            //e.Graphics.DrawLine(pen, 300, 0, 300, this.Height);

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (onClick != null) onClick(ClickType.Find);
        }

        private void btnSetColumns_Click(object sender, EventArgs e)
        {
            if (onClick != null) onClick(ClickType.SetColumns);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (onClick != null) onClick(ClickType.Refresh);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (onClick != null) onClick(ClickType.Save);
        }

        
    }

    public enum ClickType
    {
        Find,
        SetColumns,
        Refresh,                
        Save
    }
}
