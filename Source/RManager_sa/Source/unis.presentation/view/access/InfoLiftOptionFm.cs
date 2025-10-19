using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;
using System.Collections;

namespace unis.presentation.view.access
{
#if _UNIS_BASIC
    public partial class InfoLiftOptionFm : BasicStyle3Fm_Basic
#else
    public partial class InfoLiftOptionFm : BasicStyle3Fm
#endif
    {
        public string strAccessGroupCode = "";        
        byte[] d_LiftFloor = new byte[8]; byte[] l_LiftFloor = new byte[4];

        CheckBox[] chkBox;

        public InfoLiftOptionFm()
        {
            InitializeComponent();
        }

        private void InfoLiftOptionFm_Load(object sender, EventArgs e)
        {
            GetFloorText();

            //chk_1to16_CheckAll.Visible = true;
            //chk_1to16_UnCheckAll.Visible = true;

            //if(chkBox.Length > 16)
            //{
            //    chk_17to32_CheckAll.Visible = true;
            //    chk_17to32_UnCheckAll.Visible = true;
            //}

            //if(chkBox.Length > 32)
            //{
            //    chk_33to48_CheckAll.Visible = true;
            //    chk_33to47_UnCheckAll.Visible = true;
            //}

            //if(chkBox.Length > 49)
            //{
            //    chk_49to64_CheckAll.Visible = true;
            //    chk_49to64_UnCheckAll.Visible = true;
            //}

            GetLoadLiftInfo();
        }

        #region IBasicStyle 멤버
        public override void InitControlText()
        {
            base.InitControlText();

            //this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSGROUP);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ELEVATOR_INFO);
            btnOK.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
        }
        #endregion

        [Flags]
        public enum BitFlags
        {
            Flag1 = 1,
            Flag2 = 2,
            Flag3 = 4,
            Flag4 = 8,
            Flag5 = 16,
            Flag6 = 32
        }

        private void GetFloorText()
        {
            int i = 0;
            int nBaseLeft = 30;
            int nControlWidth = 50;
            int nTotalFloor = SystemConfig.ServerConfig.Gerneral.BasementFloorCount + SystemConfig.ServerConfig.Gerneral.GroundFloorCount;
            chkBox = new CheckBox[nTotalFloor];

            for (i = 0; i < SystemConfig.ServerConfig.Gerneral.BasementFloorCount; i++)
            {
                chkBox[i] = new CheckBox();

                //기본 옵션 설정
                chkBox[i].Name = "chk_B" + (SystemConfig.ServerConfig.Gerneral.BasementFloorCount - i).ToString();
                chkBox[i].Text = "B" + (SystemConfig.ServerConfig.Gerneral.BasementFloorCount - i).ToString();
                chkBox[i].Left = nBaseLeft + (i % 16) * nControlWidth;
                chkBox[i].Top = 20;
                chkBox[i].Width = nControlWidth;
                gbFloor1.Controls.Add(chkBox[i]);
            }

            //16
            for (i = SystemConfig.ServerConfig.Gerneral.BasementFloorCount; i < Math.Min(16, nTotalFloor); i++)
            {
                chkBox[i] = new CheckBox();

                chkBox[i].Name = "chk_G" + (i - (SystemConfig.ServerConfig.Gerneral.BasementFloorCount - 1)).ToString();
                chkBox[i].Text = "G" + (i - (SystemConfig.ServerConfig.Gerneral.BasementFloorCount - 1)).ToString();
                chkBox[i].Left = nBaseLeft + (i % 16) * nControlWidth;
                chkBox[i].Top = 20;
                chkBox[i].Width = nControlWidth;

                gbFloor1.Controls.Add(chkBox[i]);
            }


            //~32
            for (; nTotalFloor > 16 && i < nTotalFloor ; i++)
            {
                chkBox[i] = new CheckBox();

                chkBox[i].Name = "chk_G" + (i - SystemConfig.ServerConfig.Gerneral.BasementFloorCount + 1).ToString();
                chkBox[i].Text = "G" + (i - SystemConfig.ServerConfig.Gerneral.BasementFloorCount + 1).ToString();
                chkBox[i].Left = nBaseLeft + (i % 16) * nControlWidth;
                chkBox[i].Top = 20;
                chkBox[i].Width = nControlWidth;

                switch (i / 16) //16
                {
                    case 0:
                        gbFloor1.Controls.Add(chkBox[i]);
                        break;
                    case 1:
                        gbFloor2.Controls.Add(chkBox[i]);
                        break;
                    case 2:
                        gbFloor3.Controls.Add(chkBox[i]);
                        break;
                    case 3:
                        gbFloor4.Controls.Add(chkBox[i]);
                        break;
                }
            }           
                      
        }

        private void SetPosition(CheckBox chkBox, int Left, int Top)
        {
            chkBox.Left = Left;
            chkBox.Top = Top;
            chkBox.Width = 50;
        }


        private void GetLoadLiftInfo()
        {
            byte[] d_LiftFloor = new byte[8];
            byte[] l_LiftFloor = new byte[4];

            string strQ = "";
            strQ = string.Format("where C_Code = '{0}'", strAccessGroupCode);                      

            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessLiftOption", 1, strQ,
                            "B_LiftFloor", UDBClient.DefColType.COL_LVBINARY, d_LiftFloor, d_LiftFloor.Length, l_LiftFloor);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                int j = 0;
                for(int i = 0; i < chkBox.Length; i++)
                {
                    BitArray myBA = new BitArray(BitConverter.GetBytes(d_LiftFloor[i / 8]).ToArray());

     
               //     this.Invoke(new MethodInvoker(
               //     delegate()
               //     {
                        chkBox[i].Checked = myBA[j];
                        j++;
                        j %= 8;
                //    }));
                }
            }
            else if(retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[R:cLiftOption] Fail to Get LiftOption");
            }

            int a = 0;
        }

        public String ConvertInt32ToBinaryString(Int32 value)
        {
            String pout = "";
            int mask = 1 << 31;

            for (int n = 1; n <= 32; n++)
            {
                pout += (value & mask) == 0 ? "0" : "1";
                value <<= 1;
                if (n % 4 == 0)
                { pout += " "; }
            }

            return pout;
        }


        private byte[] BitArrayToByteArray(BitArray bits)
        {
            // Who knows, might change
            const int BITSPERBYTE = 8;

            // Get the size of bytes needed to store all bytes
            int bytesize = bits.Length / BITSPERBYTE;
            // Any bit left over another byte is necessary
            if (bits.Length % BITSPERBYTE > 0)
            {
                bytesize++;
            }

            // For the result
            byte[] bytes = new byte[bytesize];

            // Must init to good value, all zero bit byte has value zero
            // Lowest significant bit has a place value of 1, each position to
            // to the left doubles the value
            byte value = 0;
            byte significance = 1;

            // Remember where in the input/output arrays
            int bytepos = 0;
            int bitpos = 0;

            while (bitpos < bits.Length)
            {
                // If the bit is set add its value to the byte
                if (true == bits[bitpos])
                {
                    value += significance;
                }
                bitpos++;
                if (0 == bitpos % BITSPERBYTE)
                {
                    // A full byte has been processed, store it
                    // increase output buffer index and reset work values
                    bytes[bytepos] = value;
                    bytepos++;
                    value = 0;
                    significance = 1;
                }
                else
                {
                    // Another bit processed, next has doubled value
                    significance *= 2;
                }
            }
            return bytes;
        }

        private void btnOK_Click(object sender, EventArgs e)  
        {
            byte[] d_Code = Common.GetBytes(strAccessGroupCode);

            byte[] d_LiftFloor = new byte[8];
            byte[] l_LiftFloor = new byte[4];

            int j = 0;
            BitArray myBA = new BitArray(8);

            for(int i = 0; i < chkBox.Length; i++)
            {
                myBA[j] = chkBox[i].Checked;
                j++;
                if(j % 8 == 0)
                {                    
                    j %= 8;
                    myBA.CopyTo(d_LiftFloor, i / 8);
                    myBA.SetAll(false);     //초기화 2019.02.19
                }
                else if(i + 1 == chkBox.Length)
                {
                    myBA.CopyTo(d_LiftFloor, i / 8);
                    myBA.SetAll(false);
                }
                
            }



            string strQ = "";
            strQ = string.Format("where C_Code = '{0}'", strAccessGroupCode);

            bool bResult = true;
            
            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            byte retVal = SocketManager.UDBClient.dbRecordDelete("cAccessLiftOption", strQ);
            if(retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessLiftOption", 2,
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_Code, d_Code.Length,
                    "B_LiftFloor", UDBClient.DefColType.COL_LVBINARY, d_LiftFloor, d_LiftFloor.Length);

                if(retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_COMMIT);
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                }
                else
                {
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_ROLLBACK);
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                    bResult = false;
                }
            }       
            else
            {
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                bResult = false;
            }   


            if(!bResult)
            {
                MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING));
            }
            else
            {
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chk_1to16_CheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Math.Min(16, chkBox.Length); i++)
            {
                chkBox[i].Checked = true;
            }
        }

        private void chk_1to16_UnCheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Math.Min(16, chkBox.Length); i++)
            {
                chkBox[i].Checked = false;
            }
        }

        private void chk_17to32_CheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 16; i < Math.Min(32, chkBox.Length); i++)
            {
                chkBox[i].Checked = true;
            }
        }

        private void chk_17to32_UnCheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 16; i < Math.Min(32, chkBox.Length); i++)
            {
                chkBox[i].Checked = false;
            }
        }

        private void chk_33to48_CheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 32; i < Math.Min(48, chkBox.Length); i++)
            {
                chkBox[i].Checked = true;
            }
        }

        private void chk_33to47_UnCheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 32; i < Math.Min(48, chkBox.Length); i++)
            {
                chkBox[i].Checked = false;
            }
        }

        private void chk_49to64_CheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 48; i < Math.Min(64, chkBox.Length); i++)
            {
                chkBox[i].Checked = true;
            }
        }

        private void chk_49to64_UnCheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 48; i < Math.Min(64, chkBox.Length); i++)
            {
                chkBox[i].Checked = false;
            }
        }
    }
}
