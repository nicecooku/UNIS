using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Resources;
using unis.common;
using unis.datamodel;
using unis.controls;

namespace unis.presentation
{
    public class CalanderYoilPanel : TableLayoutPanel
    {
        private ResourceManager m_ResourceManager = new ResourceManager("union.ipc.manager.Properties.Resources", System.Reflection.Assembly.GetExecutingAssembly()); // 참고: http://msdn.microsoft.com/ko-kr/library/system.globalization.cultureinfo(VS.80).aspx        

        public List<CalanderYoilButton> lblList = new List<CalanderYoilButton>();

        public void setRowColumns(int columns)
        {
            ColumnCount = columns;
            RowCount = 1;
            for (int i = 0; i < RowCount; i++) RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            for (int i = 0; i < ColumnCount; i++) ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            int cnt = 0;
            for (int i = 0; i < RowCount; i++)
            {
                for (int j = 0; j < ColumnCount; j++)
                {
                    CalanderYoilButton lbl = new CalanderYoilButton();
                    //lbl.Enabled = false;
                    lbl.Margin = new Padding(0); // 간격
                    lbl.Dock = DockStyle.Fill;
                    //lbl.BackColor = System.Drawing.Color.Gainsboro;
                    //lbl.BackColor1 = System.Drawing.Color.WhiteSmoke;
                    //lbl.BackColor2 = System.Drawing.Color.WhiteSmoke;

                    lblList.Add(lbl);
                    Controls.Add(lblList[cnt++], j, i);
                }
            }
        }

        public void setText()
        {
            string strPlace = null;
            int cWith = (lblList[0].Size.Width / 2) / 2 / 2 - 5;
            for (int i = 0; i < cWith; i++)
            {
                strPlace += " ";
            }
            //lblList[0].Enabled = true;
            lblList[0].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN);// "Sunday";
            //lblList[1].Enabled = true;
            lblList[1].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON);// 
            //lblList[2].Enabled = true;
            lblList[2].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE);//
            //lblList[3].Enabled = true;
            lblList[3].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED);//
            //lblList[4].Enabled = true;
            lblList[4].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU);// 
            //lblList[5].Enabled = true;
            lblList[5].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI);// 
            //lblList[6].Enabled = true;
            lblList[6].ButtonText = strPlace + MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT);//
        }

        public void clearDay()
        {
            foreach (CalanderYoilButton var in lblList)
            {
                var.Enabled = false;
                //var.Text = string.Empty;
            }


        }
    }

}
