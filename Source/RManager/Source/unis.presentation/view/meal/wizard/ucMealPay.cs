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
using unis.socket.client;
using unis.socket;

namespace unis.presentation.view.meal.wizard
{
    public partial class ucMealPay : UserControl, IBasicStyle
    {
        public ucMealPay()
        {
            InitializeComponent();

            InitControlText();
        }


        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblBreakfast.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST);
            lblLunch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH);
            lblDinner.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER);
            lblLateSnack.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK);
            lblSnack.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK);

            //btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            //btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblSinglePay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ONE_MEALPAY);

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

        public void RefreshData(bool isInit)
        {
            if (isInit)
            {
                txtBreakfast1.Text = "0"; txtBreakfast2.Text = "0"; txtBreakfast3.Text = "0"; txtBreakfast4.Text = "0";
                txtLunch1.Text = "0"; txtLunch2.Text = "0"; txtLunch3.Text = "0"; txtLunch4.Text = "0";
                txtDinner1.Text = "0"; txtDinner2.Text = "0"; txtDinner3.Text = "0"; txtDinner4.Text = "0";
                txtLateSnack1.Text = "0"; txtLateSnack2.Text = "0"; txtLateSnack3.Text = "0"; txtLateSnack4.Text = "0";
                txtSnack1.Text = "0"; txtSnack2.Text = "0"; txtSnack3.Text = "0"; txtSnack4.Text = "0";
                return;
            }

            string sWhere;
            byte[] d_mealtype = new byte[4];
            byte[] d_menu1 = new byte[4];
            byte[] d_menu2 = new byte[4];
            byte[] d_menu3 = new byte[4];
            byte[] d_menu4 = new byte[4];
            byte[] lnglen = new byte[4];
            byte retVal = 0;

            sWhere = "order by L_MealType";
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iMealPay", 5, sWhere,
                        "L_MealType", UDBClient.DefColType.COL_LONG, d_mealtype, 4, lnglen,
                        "L_Menu1", UDBClient.DefColType.COL_LONG, d_menu1, 4, lnglen,
                        "L_Menu2", UDBClient.DefColType.COL_LONG, d_menu2, 4, lnglen,
                        "L_Menu3", UDBClient.DefColType.COL_LONG, d_menu3, 4, lnglen,
                        "L_Menu4", UDBClient.DefColType.COL_LONG, d_menu4, 4, lnglen);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nMealType = BitConverter.ToInt32(d_mealtype, 0);
                        int nMenu1 = BitConverter.ToInt32(d_menu1, 0);
                        int nMenu2 = BitConverter.ToInt32(d_menu2, 0);
                        int nMenu3 = BitConverter.ToInt32(d_menu3, 0);
                        int nMenu4 = BitConverter.ToInt32(d_menu4, 0);

                        switch (nMealType)
                        {
                            case 0:
                                txtBreakfast1.Text = nMenu1.ToString();
                                txtBreakfast2.Text = nMenu2.ToString();
                                txtBreakfast3.Text = nMenu3.ToString();
                                txtBreakfast4.Text = nMenu4.ToString();
                                break;

                            case 1:
                                txtLunch1.Text = nMenu1.ToString();
                                txtLunch2.Text = nMenu2.ToString();
                                txtLunch3.Text = nMenu3.ToString();
                                txtLunch4.Text = nMenu4.ToString();
                                break;
                            case 2:
                                txtDinner1.Text = nMenu1.ToString();
                                txtDinner2.Text = nMenu2.ToString();
                                txtDinner3.Text = nMenu3.ToString();
                                txtDinner4.Text = nMenu4.ToString();
                                break;
                            case 3:
                                txtLateSnack1.Text = nMenu1.ToString();
                                txtLateSnack2.Text = nMenu2.ToString();
                                txtLateSnack3.Text = nMenu3.ToString();
                                txtLateSnack4.Text = nMenu4.ToString();
                                break;
                            case 4:
                                txtSnack1.Text = nMenu1.ToString();
                                txtSnack2.Text = nMenu2.ToString();
                                txtSnack3.Text = nMenu3.ToString();
                                txtSnack4.Text = nMenu4.ToString();
                                break;
                        }

                        Array.Clear(d_menu1, 0, d_menu1.Length);
                        Array.Clear(d_menu2, 0, d_menu2.Length);
                        Array.Clear(d_menu3, 0, d_menu3.Length);
                        Array.Clear(d_menu4, 0, d_menu4.Length);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void chkBreakfast_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBreakfast.Checked)
            {
                txtBreakfast2.Text = txtBreakfast1.Text;
                txtBreakfast3.Text = txtBreakfast1.Text;
                txtBreakfast4.Text = txtBreakfast1.Text;

                txtBreakfast2.Enabled = false;
                txtBreakfast3.Enabled = false;
                txtBreakfast4.Enabled = false;
            }
            else
            {
                txtBreakfast2.Enabled = true;
                txtBreakfast3.Enabled = true;
                txtBreakfast4.Enabled = true;
            }
        }

        private void chkLunch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLunch.Checked)
            {
                txtLunch2.Text = txtLunch1.Text;
                txtLunch3.Text = txtLunch1.Text;
                txtLunch4.Text = txtLunch1.Text;

                txtLunch2.Enabled = false;
                txtLunch3.Enabled = false;
                txtLunch4.Enabled = false;
            }
            else
            {
                txtLunch2.Enabled = true;
                txtLunch3.Enabled = true;
                txtLunch4.Enabled = true;
            }
        }

        private void chkDinner_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDinner.Checked)
            {
                txtDinner2.Text = txtDinner1.Text;
                txtDinner3.Text = txtDinner1.Text;
                txtDinner4.Text = txtDinner1.Text;

                txtDinner2.Enabled = false;
                txtDinner3.Enabled = false;
                txtDinner4.Enabled = false;
            }
            else
            {
                txtDinner2.Enabled = true;
                txtDinner3.Enabled = true;
                txtDinner4.Enabled = true;
            }
        }

        private void chkLateSnack_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLateSnack.Checked)
            {
                txtLateSnack2.Text = txtLateSnack1.Text;
                txtLateSnack3.Text = txtLateSnack1.Text;
                txtLateSnack4.Text = txtLateSnack1.Text;

                txtLateSnack2.Enabled = false;
                txtLateSnack3.Enabled = false;
                txtLateSnack4.Enabled = false;
            }
            else
            {
                txtLateSnack2.Enabled = true;
                txtLateSnack3.Enabled = true;
                txtLateSnack4.Enabled = true;
            }
        }

        private void chkSnack_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSnack.Checked)
            {
                txtSnack2.Text = txtSnack1.Text;
                txtSnack3.Text = txtSnack1.Text;
                txtSnack4.Text = txtSnack1.Text;

                txtSnack2.Enabled = false;
                txtSnack3.Enabled = false;
                txtSnack4.Enabled = false;
            }
            else
            {
                txtSnack2.Enabled = true;
                txtSnack3.Enabled = true;
                txtSnack4.Enabled = true;
            }
        }

        private void txtBreakfast1_TextChanged(object sender, EventArgs e)
        {
            if (chkBreakfast.Checked)
            {
                txtBreakfast2.Text = txtBreakfast1.Text;
                txtBreakfast3.Text = txtBreakfast1.Text;
                txtBreakfast4.Text = txtBreakfast1.Text;
            }
        }

        private void txtLunch1_TextChanged(object sender, EventArgs e)
        {
            if (chkLunch.Checked)
            {
                txtLunch2.Text = txtLunch1.Text;
                txtLunch3.Text = txtLunch1.Text;
                txtLunch4.Text = txtLunch1.Text;
            }
        }

        private void txtDinner1_TextChanged(object sender, EventArgs e)
        {
            if (chkDinner.Checked)
            {
                txtDinner2.Text = txtDinner1.Text;
                txtDinner3.Text = txtDinner1.Text;
                txtDinner4.Text = txtDinner1.Text;
            }
        }

        private void txtLateSnack1_TextChanged(object sender, EventArgs e)
        {
            if (chkLateSnack.Checked)
            {
                txtLateSnack2.Text = txtLateSnack1.Text;
                txtLateSnack3.Text = txtLateSnack1.Text;
                txtLateSnack4.Text = txtLateSnack1.Text;
            }
        }

        private void txtSnack1_TextChanged(object sender, EventArgs e)
        {
            if (chkSnack.Checked)
            {
                txtSnack2.Text = txtSnack1.Text;
                txtSnack3.Text = txtSnack1.Text;
                txtSnack4.Text = txtSnack1.Text;
            }
        }








    }
}
