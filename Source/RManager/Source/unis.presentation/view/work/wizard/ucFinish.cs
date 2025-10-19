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
using System.Collections.Specialized;
using unis.common.work;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.work.wizard
{
    public partial class ucFinish : UserControl, IBasicStyle
    {
        //public delegate void UpdateDelegate(string code, string name);
        //public event UpdateDelegate onRegistry;

        public ucFinish()
        {
            InitializeComponent();

        }

        public void InitControlText()
        {
            lblWorkName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WORKNAME);
            lblWorkCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WORKCODE);

            //btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADD_NEW);
            //btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            //col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            //col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            chkSetEmp.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_EMPLOYE_WORK);
            chkRegPay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_PAYMONEY);
        }

        public void InitFont(Font font)
        {
        }

        public void InitData()
        {
            SetWorkInfo();
        }

        public void Destroy()
        {
        }

        public void SetWorkInfo()
        {
            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string strQ = "where c_code like 'W%' order by c_code desc";
            byte retVal = SocketManager.UDBClient.dbRecordRead("tWorkType", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                int nCode = Convert.ToInt32(strCode.Replace("W", ""));
                nCode = nCode + 1;
                if (nCode > 999)
                {
                    MessageBoxEx.Show("You have exceeded the maximum number of wizard generated.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                txtCode.Text = string.Format("W{0:000}", nCode);
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                txtCode.Text = "W001";
            }

        }


    }
}
