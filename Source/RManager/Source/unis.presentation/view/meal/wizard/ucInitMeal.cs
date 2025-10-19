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

namespace unis.presentation.view.meal
{
    public partial class ucInitMeal : UserControl, IBasicStyle
    {
        public ucInitMeal()
        {
            InitializeComponent();

            InitControlText();
        }



        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblQustion.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ISINITMEALCODE);
            rdbInit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITMEALCODE);
            rdbNotInit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_KEEPMEALCODE);
        }

        public void InitFont(Font font)
        {
            
        }

        public void InitData()
        {
            throw new NotImplementedException();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
