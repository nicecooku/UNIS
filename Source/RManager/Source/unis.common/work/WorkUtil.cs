using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using unis.datamodel;

namespace unis.common.work
{
    /// <summary>
    /// 근태 관리 유틸리티
    /// </summary>
    public class WorkUtil
    {
        public string ConvDHHMMfromMinute(int tm)
        {
            string str = "";

            char date;
            if (tm < 0 || tm >= 4320)
            {
                return str = "#--:--";
            }

            if (tm < 1440)
            {
                date = '-';
            }
            else if (tm < 2880)
            {
                date = ' ';
                tm = tm - 1440;
            }
            else
            {
                date = '+';
                tm = tm - 2880;
            }
            int hh = tm / 60;
            int mm = tm % 60;
            str = string.Format("{0}{1:00}:{2:00}", date, hh, mm);
            return str;
        }

        public int ConvDHHMMtoMinute(string sTime)
        {
            char[] str = sTime.ToCharArray();
            int length = str.Length;
            if (length > 10) return -1;

            char dayMark = ' ';
            char[] hh = new char[11];
            char[] mm = new char[11];
            int hi = 0, mi = 0;

            bool bColon = false;

            for (int i = 0; i < length; i++)
            {
                if (!Common.IsNumeric(str[i].ToString()))
                {
                    if (str[i] == ':')
                    {
                        if (bColon) return -1; // ':' 또나왔음
                        else
                        {
                            if (hi == 0) return -1; // 시값 없음
                            bColon = true;
                        }
                    }
                    else if (str[i] == '-')
                    {
                        if (hi > 0) return -1; // 시값 이후 문자 Error
                        if (dayMark == ' ') dayMark = '-';
                        else return -1;
                    }
                    else if (str[i] == '+')
                    {
                        if (hi > 0) return -1; // 시값 이후 문자 Error
                        if (dayMark == ' ') dayMark = '+';
                        else return -1;
                    }
                    else if (str[i] == ' ')
                    {
                        if (hi > 0) return -1; // 시값 이후 문자 Error
                        if (dayMark == ' ') dayMark = ' ';
                        else return -1;
                    }
                    else return -1;
                }
                else
                {
                    if (!bColon) hh[hi++] = str[i];
                    else mm[mi++] = str[i];
                }
            }

            if (hi == 3 && mi == 0) // 숫자 3개만 입력 ==> 숫자 4개 입력을 진행중
            {
                mm[0] = hh[2]; hh[2] = ' ';
                mm[1] = '0';
                hi = 2; mi = 1;
            }
            else if (hi == 4 && mi == 0) // 숫자4개만 입력시 ==> 시2:분2 로 인정
            {
                mm[0] = hh[2]; hh[2] = ' ';
                mm[1] = hh[3]; hh[3] = ' ';
                hi = 2; mi = 2;
            }


            try
            {
                //Common.GetString(hh);
                string strTemp;
                strTemp = new string(hh);
                strTemp = strTemp.Replace("\0", "");
                int h = string.IsNullOrEmpty(strTemp) ? 0 : Convert.ToInt32(strTemp);
                strTemp = new string(mm);
                strTemp = strTemp.Replace("\0", "");
                int m = string.IsNullOrEmpty(strTemp) ? 0 : Convert.ToInt32(strTemp);

                if (h > 23 || m > 59) return -1; // 시값, 분값 정상치 초과
                int hm = (h * 60) + m;

                if (dayMark == '-') return (hm);
                else if (dayMark == '+') return (2880 + hm);
                else return (1440 + hm);
            }
            catch
            { return -1; }
        }

        // 분단위(mmmm) 혹은 시간(hhhh:mm)을 분단위 처리
        public int ConvHHMMtoMinute(string s)
        {
            int length = s.Length;
            if (length > 10) return -1;

            char[] str = s.ToCharArray();

            char dayMark = ' ';
            char[] hh = new char[11];
            char[] mm = new char[11];

            int hi = 0, mi = 0;

            bool bColon = false;

            for (int i = 0; i < length; i++)
            {
                if (!Common.IsNumeric(str[i].ToString()))
                {
                    if (str[i] == ':')
                    {
                        if (bColon) return -1; // ':' 또나왔음
                        else
                        {
                            if (hi == 0) return -1; // 시값 없음
                            bColon = true;
                        }
                    }
                    else if (str[i] == ' ')
                    {
                        if (hi > 0) return -1; // 시값 이후 문자 Error
                        if (dayMark == 0x00 || dayMark == ' ') dayMark = ' ';
                        else return -1;
                    }
                    else return -1;
                }
                else
                {
                    if (!bColon) hh[hi++] = str[i];
                    else mm[mi++] = str[i];
                }
            }

            if (!bColon && mi == 0) // ':'없으면서 분값이 없음
            {
                if (hi == 4) // 숫자4개 입력시 ==> 시2:분2 로 인정
                {
                    mm[0] = hh[2];
                    //hh[2] = 0x00;
                    mm[1] = hh[3];
                    //hh[3] = 0x00;
                    hi = 2;
                    mi = 2;
                }
                else // 시간값 모두 분처리
                {
                    mi = hi;
                    //memcpy(mm, hh, mi);
                    Buffer.BlockCopy(hh, 0, mm, 0, mi);

                    hh = new char[11];
                    hi = 0;
                }
            }
            string strTemp;
            strTemp = new string(hh);
            strTemp = strTemp.Replace("\0", "");
            int h = string.IsNullOrEmpty(strTemp) ? 0 : Convert.ToInt32(strTemp);
            strTemp = new string(mm);
            strTemp = strTemp.Replace("\0", "");
            int m = string.IsNullOrEmpty(strTemp) ? 0 : Convert.ToInt32(strTemp);
            if (bColon && m > 59) return -1; // 분값 정상치 초과
            return ((h * 60) + m);
        }


        public string ConvHHMMfromMinute(int tm) { return ConvHHMMfromMinute(tm, 0); }
        public string ConvHHMMfromMinute(int tm, int minuteDigit)
        {
            string str = "";
            long hh = tm / 60;
            long mm = tm % 60;

            if (minuteDigit == 0) // 시분형태 표시
            {
                if (tm < 0)
                {
                    return "--:--";
                }
                else
                {
                    return string.Format("{0:00}:{1:00}", hh, mm);
                }
            }
            else // 숫자형태 표시
            {
                if (tm < 0)
                {
                    return "--.--";
                }
                else
                {
                    //str = (tm / 60.0).ToString();
                    return (tm / 60.0).ToString(string.Format("N{0}", minuteDigit));
                }
            }
        }

        public string GetDayofWeekString(int yoil)
        {
            switch (yoil)
            {
                case 0:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0);
                case 1:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK1);
                case 2:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK2);
                case 3:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK3);
                case 4:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK4);
                case 5:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK5);
                case 6:
                    return MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK6);
            }
            return "";
        }

        public int GetTimeUnitValueFromString(string strTimeUnit)
        {
            int valTimeUnit;

            if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1)) valTimeUnit = 1;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2)) valTimeUnit = 2;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3)) valTimeUnit = 3;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4)) valTimeUnit = 4;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5)) valTimeUnit = 5;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6)) valTimeUnit = 6;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7)) valTimeUnit = 7;
            else if (strTimeUnit == MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8)) valTimeUnit = 8;
            else valTimeUnit = 0;

            return valTimeUnit;
        }

        public string GetTimeUnitStringFromValue(int valTimeUnit)
        {
            string strTimeUnit = "";

            if (valTimeUnit == 1) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1);
            else if (valTimeUnit == 2) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2);
            else if (valTimeUnit == 3) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3);
            else if (valTimeUnit == 4) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4);
            else if (valTimeUnit == 5) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5);
            else if (valTimeUnit == 6) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6);
            else if (valTimeUnit == 7) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7);
            else if (valTimeUnit == 8) strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8);
            else strTimeUnit = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0);

            return strTimeUnit;
        }

        // week : 1주차(1), 2주차(2)..5주차(5),   yoil:일(1), 월(2) .. 토(7)
        public DateTime GetDateWithDayOfWeek(int yy, int mm, int week, int yoil)
        {
            int firstWeekDate;
            DateTime tm = new DateTime(yy, mm, 1);

            int ww = (int)tm.DayOfWeek; ww += 1; // 기존 3대는 1부터 나감  // 1=Sun, 2=Mon, ..., 7=Sat
            firstWeekDate = yoil - ww;
            if (firstWeekDate < 0) firstWeekDate += 8; // 지정요일이 1일보다 앞섬
            else firstWeekDate += 1;

            tm = new DateTime(yy, mm, firstWeekDate); // 해당 주 첫째일자
            //TimeSpan tSpan(7 * (week - 1), 0, 0, 0);
            int nAddDay = (7 * (week - 1));
            tm = tm.AddDays(nAddDay);
            return tm;
        }

        public int GetDayOfWeek(string sDate)
        {
            string str = sDate;
            DateTime tm;
            tm = new DateTime(Convert.ToInt32(str.Substring(0, 4)), Convert.ToInt32(str.Substring(4, 2)), Convert.ToInt32(str.Substring(6, 2)));
            return (int)tm.DayOfWeek;
        }

    }
}
