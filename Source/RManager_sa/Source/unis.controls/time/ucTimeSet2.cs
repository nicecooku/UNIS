using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class ucTimeSet2 : UserControl
    {
        public delegate void EventHandler(object sender, EventArgs e);
        public event EventHandler TimeValueChanged;

        int m_H1, m_H2, m_m1, m_m2;

        DivType m_class;
        enum DivType
        {
            Yesterday,
            Today,
            Tomorrow
        }

        MyEnum m_curNum;
        enum MyEnum
        {
            H1,
            H2,
            m1,
            m2
        }

        [Category("TimeSet")]
        [Description("ContextMenuStrip")]
        public ContextMenuStrip ContextMenuStrip
        {
            set { this.picDiv.ContextMenuStrip = value; }
        }

        [Category("TimeSet")]
        [Description("TimeDivImage")]
        public Image TimeDivImage
        {
            set { picDiv.Image = value; }
        }




        public ucTimeSet2()
        {
            InitializeComponent();

            //ctmEve.Text = "Eve";
            //ctmDay.Text = "Today";
            //ctmNext.Text = "Next";
            ctm_0.Text = "0";
            ctm_1.Text = "1";
            ctm_2.Text = "2";
            ctm_3.Text = "3";
            ctm_4.Text = "4";
            ctm_5.Text = "5";
            ctm_6.Text = "6";
            ctm_7.Text = "7";
            ctm_8.Text = "8";
            ctm_9.Text = "9";

            Time = "00:00";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idx">0:Eve, 1:Today, 2:Overnight</param>
        /// <param name="text"></param>
        /// <param name="img"></param>
        public void SetDivContext(int idx , string text, Image img)
        {
            if(idx ==0)
            {
                ctmEve.Text = text;
                ctmEve.Image = img;
            }
            else if (idx == 1)
            {
                ctmToday.Text = text;
                ctmToday.Image = img;
            }
            else if (idx == 2)
            {
                ctmOvernight.Text = text;
                ctmOvernight.Image = img;
            }
        }


        public string Time
        {
            get
            {
                string strDiv = "";
                if (m_class == DivType.Yesterday)
                    strDiv = "-";
                else if (m_class == DivType.Today)
                    strDiv = " ";
                else if (m_class == DivType.Tomorrow)
                    strDiv = "+";
                string strTime = string.Format("{0}{1}{2}:{3}{4}", strDiv, m_H1, m_H2, m_m1, m_m2);
                try
                {
                    DateTime dt = new DateTime(2001, 1, 1, m_H1, m_H2, m_m1, m_m2);
                    return strTime;
                }
                catch
                { throw new InvalidTimeZoneException("Wrong time"); }

            }
            set
            {
                bool isChange = false;
                char[] strArr = value.ToCharArray();
                if (strArr[0] == '-')
                {
                    //picDiv.Image = global::unis.controls.Resource.num_minus;
                    if (m_class != DivType.Yesterday)
                    {
                        m_class = DivType.Yesterday;
                        isChange = true;
                    }
                }
                else if (strArr[0] == '+')
                {
                    //picDiv.Image = global::unis.controls.Resource.num_plus;
                    if (m_class != DivType.Tomorrow)
                    {
                        m_class = DivType.Tomorrow;
                        isChange = true;
                    }
                }
                else
                {
                    //picDiv.Image = global::unis.controls.Resource.num_none;
                    if (m_class != DivType.Today)
                    {
                        m_class = DivType.Today;
                        isChange = true;
                    }
                }

                if (strArr.Length == 5)
                {
                    SetH1(strArr[0]);
                    SetH2(strArr[1]);
                    SetM1(strArr[3]);
                    SetM2(strArr[4]);

                    int nTime = Convert.ToInt32(strArr[0].ToString());
                    if (m_H1 == nTime) isChange = true;
                    m_H1 = Convert.ToInt32(strArr[0].ToString());
                    nTime = Convert.ToInt32(strArr[1].ToString());
                    if (m_H2 == nTime) isChange = true;
                    m_H2 = Convert.ToInt32(strArr[1].ToString());
                    nTime = Convert.ToInt32(strArr[3].ToString());
                    if (m_m1 == nTime) isChange = true;
                    m_m1 = Convert.ToInt32(strArr[3].ToString());
                    nTime = Convert.ToInt32(strArr[4].ToString());
                    if (m_m2 == nTime) isChange = true;
                    m_m2 = Convert.ToInt32(strArr[4].ToString());
                }
                else if (strArr.Length == 6)
                {
                    SetH1(strArr[1]);
                    SetH2(strArr[2]);
                    SetM1(strArr[4]);
                    SetM2(strArr[5]);

                    int nTime = Convert.ToInt32(strArr[1].ToString());
                    if (m_H1 == nTime) isChange = true;
                    m_H1 = Convert.ToInt32(strArr[1].ToString());
                    nTime = Convert.ToInt32(strArr[2].ToString());
                    if (m_H2 == nTime) isChange = true;
                    m_H2 = Convert.ToInt32(strArr[2].ToString());
                    nTime = Convert.ToInt32(strArr[4].ToString());
                    if (m_m1 == nTime) isChange = true;
                    m_m1 = Convert.ToInt32(strArr[4].ToString());
                    nTime = Convert.ToInt32(strArr[5].ToString());
                    if (m_m2 == nTime) isChange = true;
                    m_m2 = Convert.ToInt32(strArr[5].ToString());
                }
                else
                    throw new InvalidTimeZoneException("Wrong time");


                if (TimeValueChanged != null && isChange) TimeValueChanged(m_class, new EventArgs());
            }
        }

        public int Hour
        {
            get
            {
                string str = string.Format("{0}{1}", m_H1, m_H2);
                return Convert.ToInt32(str);
            }
        }

        public int Minute
        {
            get
            {
                string str = string.Format("{0}{1}", m_m1, m_m2);
                return Convert.ToInt32(str);
            }
        }


        private void ctmEve_Click(object sender, EventArgs e)
        {
            if (m_class != DivType.Yesterday)
            {
                m_class = DivType.Yesterday;
                if (TimeValueChanged != null) TimeValueChanged(m_class, new EventArgs());
            }

            m_class = DivType.Yesterday;
            picDiv.Image = ctmEve.Image;

        }

        private void ctmDay_Click(object sender, EventArgs e)
        {
            if (m_class != DivType.Today)
            {
                m_class = DivType.Today;
                if (TimeValueChanged != null) TimeValueChanged(m_class, new EventArgs());
            }

            m_class = DivType.Today;
            picDiv.Image = ctmToday.Image; // global::unis.controls.Resource.btn_day1_2;
        }

        private void ctmNext_Click(object sender, EventArgs e)
        {
            if (m_class != DivType.Tomorrow)
            {
                m_class = DivType.Tomorrow;
                if (TimeValueChanged != null) TimeValueChanged(m_class, new EventArgs());
            }

            m_class = DivType.Tomorrow;
            picDiv.Image = ctmOvernight.Image; // global::unis.controls.Resource.btn_day1_3;
        }


        public int SelectedDivIndex
        {
            set
            {
                if (value == 0)
                {
                    if (m_class != DivType.Yesterday)
                    {
                        m_class = DivType.Yesterday;
                        if (TimeValueChanged != null) TimeValueChanged(m_class, new EventArgs());
                    }

                    m_class = DivType.Yesterday;
                }
                else if (value == 1)
                {
                    if (m_class != DivType.Today)
                    {
                        m_class = DivType.Today;
                        if (TimeValueChanged != null) TimeValueChanged(m_class, new EventArgs());
                    }

                    m_class = DivType.Today;
                }
                else if (value == 2)
                {
                    if (m_class != DivType.Tomorrow)
                    {
                        m_class = DivType.Tomorrow;
                        if (TimeValueChanged != null) TimeValueChanged(m_class, new EventArgs());
                    }

                    m_class = DivType.Tomorrow;
                }
            }
        }

        private void ctm_0_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    {
                        pic_H1.Image = global::unis.controls.Resource.num2_0;
                        if (m_H1 != 0)
                        {
                            m_H1 = 0;
                            if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                        }
                    }
                    break;
                case MyEnum.H2:
                    {
                        pic_H2.Image = global::unis.controls.Resource.num2_0;
                        if (m_H2 != 0)
                        {
                            m_H2 = 0;
                            if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                        }
                    }
                    break;
                case MyEnum.m1:
                    {
                        pic_m1.Image = global::unis.controls.Resource.num2_0;
                        if (m_m1 != 0)
                        {
                            m_m1 = 0;
                            if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                        }
                    }
                    break;
                case MyEnum.m2:
                    {
                        pic_m2.Image = global::unis.controls.Resource.num2_0;
                        if (m_m2 != 0)
                        {
                            m_m2 = 0;
                            if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                        }
                    }
                    break;
            }
        }

        private void ctm_1_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_1;
                    if (m_H1 != 1)
                    {
                        m_H1 = 1;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_1;
                    if (m_H2 != 1)
                    {
                        m_H2 = 1;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_1;
                    if (m_m1 != 1)
                    {
                        m_m1 = 1;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_1;
                    if (m_m2 != 1)
                    {
                        m_m2 = 1;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_2_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_2;
                    if (m_H1 != 2)
                    {
                        m_H1 = 2;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_2;
                    if (m_H2 != 2)
                    {
                        m_H2 = 2;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_2;
                    if (m_m1 != 2)
                    {
                        m_m1 = 2;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_2;
                    if (m_m2 != 2)
                    {
                        m_m2 = 2;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_3_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_3;
                    if (m_H1 != 3)
                    {
                        m_H1 = 3;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_3;
                    if (m_H2 != 3)
                    {
                        m_H2 = 3;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_3;
                    if (m_m1 != 3)
                    {
                        m_m1 = 3;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_3;
                    if (m_m2 != 3)
                    {
                        m_m2 = 3;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_4_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_4;
                    if (m_H1 != 4)
                    {
                        m_H1 = 4;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_4;
                    if (m_H2 != 4)
                    {
                        m_H2 = 4;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_4;
                    if (m_m1 != 4)
                    {
                        m_m1 = 4;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_4;
                    if (m_m2 != 4)
                    {
                        m_m2 = 4;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_5_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_5;
                    if (m_H1 != 5)
                    {
                        m_H1 = 5;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_5;
                    if (m_H2 != 5)
                    {
                        m_H2 = 5;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_5;
                    if (m_m1 != 5)
                    {
                        m_m1 = 5;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_5;
                    if (m_m2 != 5)
                    {
                        m_m2 = 5;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_6_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_6;
                    if (m_H1 != 6)
                    {
                        m_H1 = 6;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_6;
                    if (m_H2 != 6)
                    {
                        m_H2 = 6;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_6;
                    if (m_m1 != 6)
                    {
                        m_m1 = 6;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_6;
                    if (m_m2 != 6)
                    {
                        m_m2 = 6;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_7_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_7;
                    if (m_H1 != 7)
                    {
                        m_H1 = 7;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_7;
                    if (m_H2 != 7)
                    {
                        m_H2 = 7;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_7;
                    if (m_m1 != 7)
                    {
                        m_m1 = 7;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_7;
                    if (m_m2 != 7)
                    {
                        m_m2 = 7;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_8_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_8;
                    if (m_H1 != 8)
                    {
                        m_H1 = 8;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_8;
                    if (m_H2 != 8)
                    {
                        m_H2 = 8;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_8;
                    if (m_m1 != 8)
                    {
                        m_m1 = 8;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_8;
                    if (m_m2 != 8)
                    {
                        m_m2 = 8;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void ctm_9_Click(object sender, EventArgs e)
        {
            switch (m_curNum)
            {
                case MyEnum.H1:
                    pic_H1.Image = global::unis.controls.Resource.num2_9;
                    if (m_H1 != 9)
                    {
                        m_H1 = 9;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.H2:
                    pic_H2.Image = global::unis.controls.Resource.num2_9;
                    if (m_H2 != 9)
                    {
                        m_H2 = 9;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m1:
                    pic_m1.Image = global::unis.controls.Resource.num2_9;
                    if (m_m1 != 9)
                    {
                        m_m1 = 9;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
                case MyEnum.m2:
                    pic_m2.Image = global::unis.controls.Resource.num2_9;
                    if (m_m2 != 9)
                    {
                        m_m2 = 9;
                        if (TimeValueChanged != null) TimeValueChanged(m_curNum, new EventArgs());
                    } break;
            }
        }

        private void SetH1(char strH1)
        {
            switch (strH1)
            {
                case '0':
                    pic_H1.Image = global::unis.controls.Resource.num2_0;
                    break;
                case '1':
                    pic_H1.Image = global::unis.controls.Resource.num2_1;
                    break;
                case '2':
                    pic_H1.Image = global::unis.controls.Resource.num2_2;
                    break;
                case '3':
                    pic_H1.Image = global::unis.controls.Resource.num2_3;
                    break;
                case '4':
                    pic_H1.Image = global::unis.controls.Resource.num2_4;
                    break;
                case '5':
                    pic_H1.Image = global::unis.controls.Resource.num2_5;
                    break;
                case '6':
                    pic_H1.Image = global::unis.controls.Resource.num2_6;
                    break;
                case '7':
                    pic_H1.Image = global::unis.controls.Resource.num2_7;
                    break;
                case '8':
                    pic_H1.Image = global::unis.controls.Resource.num2_8;
                    break;
                case '9':
                    pic_H1.Image = global::unis.controls.Resource.num2_9;
                    break;
            }
        }

        private void SetH2(char strH2)
        {
            switch (strH2)
            {
                case '0':
                    pic_H2.Image = global::unis.controls.Resource.num2_0;
                    break;
                case '1':
                    pic_H2.Image = global::unis.controls.Resource.num2_1;
                    break;
                case '2':
                    pic_H2.Image = global::unis.controls.Resource.num2_2;
                    break;
                case '3':
                    pic_H2.Image = global::unis.controls.Resource.num2_3;
                    break;
                case '4':
                    pic_H2.Image = global::unis.controls.Resource.num2_4;
                    break;
                case '5':
                    pic_H2.Image = global::unis.controls.Resource.num2_5;
                    break;
                case '6':
                    pic_H2.Image = global::unis.controls.Resource.num2_6;
                    break;
                case '7':
                    pic_H2.Image = global::unis.controls.Resource.num2_7;
                    break;
                case '8':
                    pic_H2.Image = global::unis.controls.Resource.num2_8;
                    break;
                case '9':
                    pic_H2.Image = global::unis.controls.Resource.num2_9;
                    break;
            }
        }

        private void SetM1(char strm1)
        {
            switch (strm1)
            {
                case '0':
                    pic_m1.Image = global::unis.controls.Resource.num2_0;
                    break;
                case '1':
                    pic_m1.Image = global::unis.controls.Resource.num2_1;
                    break;
                case '2':
                    pic_m1.Image = global::unis.controls.Resource.num2_2;
                    break;
                case '3':
                    pic_m1.Image = global::unis.controls.Resource.num2_3;
                    break;
                case '4':
                    pic_m1.Image = global::unis.controls.Resource.num2_4;
                    break;
                case '5':
                    pic_m1.Image = global::unis.controls.Resource.num2_5;
                    break;
                case '6':
                    pic_m1.Image = global::unis.controls.Resource.num2_6;
                    break;
                case '7':
                    pic_m1.Image = global::unis.controls.Resource.num2_7;
                    break;
                case '8':
                    pic_m1.Image = global::unis.controls.Resource.num2_8;
                    break;
                case '9':
                    pic_m1.Image = global::unis.controls.Resource.num2_9;
                    break;
            }
        }

        private void SetM2(char strm2)
        {
            switch (strm2)
            {
                case '0':
                    pic_m2.Image = global::unis.controls.Resource.num2_0;
                    break;
                case '1':
                    pic_m2.Image = global::unis.controls.Resource.num2_1;
                    break;
                case '2':
                    pic_m2.Image = global::unis.controls.Resource.num2_2;
                    break;
                case '3':
                    pic_m2.Image = global::unis.controls.Resource.num2_3;
                    break;
                case '4':
                    pic_m2.Image = global::unis.controls.Resource.num2_4;
                    break;
                case '5':
                    pic_m2.Image = global::unis.controls.Resource.num2_5;
                    break;
                case '6':
                    pic_m2.Image = global::unis.controls.Resource.num2_6;
                    break;
                case '7':
                    pic_m2.Image = global::unis.controls.Resource.num2_7;
                    break;
                case '8':
                    pic_m2.Image = global::unis.controls.Resource.num2_8;
                    break;
                case '9':
                    pic_m2.Image = global::unis.controls.Resource.num2_9;
                    break;
            }
        }

        private void picDiv_Click(object sender, EventArgs e)
        {
            //ctmDiv.Show(this, 0, this.picDiv.Height);
            picDiv.ContextMenuStrip.Show(this, 0, this.picDiv.Height);
        }

        private void pic_H1_Click(object sender, EventArgs e)
        {
            m_curNum = MyEnum.H1;
            ctm_0.Visible = true;
            ctm_1.Visible = true;
            ctm_2.Visible = true;
            ctm_3.Visible = false;
            ctm_4.Visible = false;
            ctm_5.Visible = false;
            ctm_6.Visible = false;
            ctm_7.Visible = false;
            ctm_8.Visible = false;
            ctm_9.Visible = false;

            ctmNum.Show(pic_H1, 0, this.pic_H1.Height);
        }

        private void pic_H2_Click(object sender, EventArgs e)
        {
            m_curNum = MyEnum.H2;
            ctm_0.Visible = true;
            ctm_1.Visible = true;
            ctm_2.Visible = true;
            ctm_3.Visible = true;
            ctm_4.Visible = true;
            ctm_5.Visible = true;
            ctm_6.Visible = true;
            ctm_7.Visible = true;
            ctm_8.Visible = true;
            ctm_9.Visible = true;
            ctmNum.Show(pic_H2, 0, this.pic_H2.Height);
        }

        private void pic_m1_Click(object sender, EventArgs e)
        {
            m_curNum = MyEnum.m1;
            ctm_0.Visible = true;
            ctm_1.Visible = true;
            ctm_2.Visible = true;
            ctm_3.Visible = true;
            ctm_4.Visible = true;
            ctm_5.Visible = true;
            ctm_6.Visible = false;
            ctm_7.Visible = false;
            ctm_8.Visible = false;
            ctm_9.Visible = false;
            ctmNum.Show(pic_m1, 0, this.pic_m1.Height);
        }

        private void pic_m2_Click(object sender, EventArgs e)
        {
            m_curNum = MyEnum.m2;
            ctm_0.Visible = true;
            ctm_1.Visible = true;
            ctm_2.Visible = true;
            ctm_3.Visible = true;
            ctm_4.Visible = true;
            ctm_5.Visible = true;
            ctm_6.Visible = true;
            ctm_7.Visible = true;
            ctm_8.Visible = true;
            ctm_9.Visible = true;
            ctmNum.Show(pic_m2, 0, this.pic_m2.Height);
        }

        private void ucTimeSet_Resize(object sender, EventArgs e)
        {
            //int nWidth = this.Width / 5;

            //picDiv.Width = (nWidth / 2) - 2;
            //picDiv.Height = this.Height - 2;

            //pic_H1.Width = nWidth - 2;
            //pic_H1.Height = this.Height - 2;

            //pic_H2.Width = nWidth - 2;
            //pic_H2.Height = this.Height - 2;

            //pic_sep.Width = (nWidth / 2) - 2;
            //pic_sep.Height = this.Height - 2;

            //pic_m1.Width = nWidth - 2;
            //pic_m1.Height = this.Height - 2;

            //pic_m2.Width = nWidth - 2;
            //pic_m2.Height = this.Height - 2;

            //picDiv.Location = new Point(1, 1);
            //pic_H1.Location = new Point(picDiv.Width + 2, 1);
            //pic_H2.Location = new Point(pic_H1.Location.X + pic_H1.Width + 2, 1);
            //pic_sep.Location = new Point(pic_H2.Location.X + pic_H2.Width + 2, 1);
            //pic_m1.Location = new Point(pic_sep.Location.X + pic_sep.Width + 2, 1);
            //pic_m2.Location = new Point(pic_m1.Location.X + pic_m1.Width + 2, 1);
        }


    }
}
