using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using unis.datamodel;
using System.Runtime.InteropServices;
using unis.common.converter;
using System.IO;
using System.Drawing;
using UNIONCOMM.SDK.UCBioBSP;

namespace unis.common
{
    public class Common
    {
        /// <summary>
        /// Inner exception까지 모드 찍기 위한 메소드
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string ExtractExceptionMsg(Exception ex)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(ex.Message);
                sb.Append(Environment.NewLine);

                for (Exception exp = ex.InnerException; exp != null; exp = exp.InnerException == null ? null : exp.InnerException)
                {
                    sb.Append("-> InnerException : ");
                    sb.Append(exp.Message);
                    sb.Append(Environment.NewLine);
                }
                sb.Append("-> StackTrace : ");
                sb.Append(ex.StackTrace);

                return sb.ToString();
            }
            catch { return null; }
        }


        public static string GetipAddress()
        {
            System.Net.NetworkInformation.NetworkInterface[] nics = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
            foreach (System.Net.NetworkInformation.NetworkInterface adapter in nics)
            {
                foreach (var x in adapter.GetIPProperties().UnicastAddresses)
                {
                    if (x.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && x.IsDnsEligible)
                    {
                        Console.WriteLine(" IPAddress ........ : {0:x}", x.Address.ToString());
                        return x.Address.ToString();
                    }
                }
            }

            return "127.0.0.1";

            System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
    .SelectMany(adapter => adapter.GetIPProperties().UnicastAddresses)
    .Where(adr => adr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && adr.IsDnsEligible)
    .Select(adr => adr.Address.ToString());



            string strLocalIpAddr = null;
            //return System.Configuration.ConfigurationManager.AppSettings["ServerIP"];

            //IPHostEntry host = Dns.Resolve(Dns.GetHostName());
            //string myip = host.AddressList[0].ToString();

            //string strHostName = "";
            //IPHostEntry hostInfo = Dns.GetHostEntry(strHostName);
            //IPAddress ipAddr = Dns.GetHostEntry(strHostName).AddressList[0];
            //return ipAddr.ToString();

            System.Net.IPHostEntry host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            for (int i = 0; i < host.AddressList.Length; i++)
            {
                if (host.AddressList[i].AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return host.AddressList[i].ToString();
                }
            }
            return strLocalIpAddr;


        }

        public static int ParsingACUAlarmString(byte[] pszData, int pszLen, Alarm_data pData)
        {
            if (pszData == null || pszLen == 0) return 0;
            //string strEvent = Common.GetString(pszData, 0, SIZE.ACU_ALARM_DATA);
            string strEvent = Common.GetString(pszData, 0, pszLen - 1);
            //char szEvent[SIZE_ACU_ALARM_DATA+1]={0,}; 
            //memcpy(szEvent, pszData, SIZE_ACU_ALARM_DATA);

            //strEvent.Remove(0, 15);
            //strEvent.Replace('/0', '\0');
            if (strEvent.Length == SIZE.ACU_ALARM_DATA)
            {
                //CString str(szEvent);
                pData.Account = Convert.ToInt32(strEvent.Remove(4));
                pData.Qualifier = Convert.ToInt32(strEvent.Substring(6, 1));
                pData.Event = Convert.ToInt32(strEvent.Substring(7, 3));
                pData.Partition = Convert.ToInt32(strEvent.Substring(10, 2));
                pData.TargetID = Convert.ToInt32(strEvent.Substring(12, 3));
                //memcpy(pData->Source, pszData, SIZE_ACU_ALARM_DATA);
            }
            else
            {
                // Invalid data
                //memset(pData, 0, sizeof(ALARM_DATA));
            }


            return 1; // true
        }

        // 문자열로 된 Hex값을 1/2Byte의 순수한 Hex값으로 변환한다.
        // ex1) "34AB" --> 0x34,0xab
        // ex2) "34A"  --> 0x03,0x4a
        public static int StrToHex(byte[] sour, ref byte[] dest, int sLen)
        {
            int i, j;
            byte ch;
            int result;

            j = (int)(sLen / 2);
            if ((sLen % 2) == 1)	// 홀수이면
                j++;
            result = j;			// Return Length;
            //memset(dest, 0x00, (j+1));
            //dest = new byte[j];
            Array.Resize(ref dest, j);

            j--;
            for (i = (sLen - 1); i >= 0; i--)
            {
                if (sour[i] >= '0' && sour[i] <= '9')
                    ch = (byte)(sour[i] - 0x30);
                else if (sour[i] >= 'a' && sour[i] <= 'f')
                    ch = (byte)(sour[i] - 0x57);
                else if (sour[i] >= 'A' && sour[i] <= 'F')
                    ch = (byte)(sour[i] - 0x37);
                else
                    ch = 0x00;
                if (i % 2 == 0) 	// 홀수 Byte 변환
                {
                    if (sLen % 2 == 1)
                        dest[j] = (byte)(ch & 0x0f);
                    else
                    {
                        dest[j] |= (byte)((ch << 4) & 0xf0);
                        j--;
                    }
                }
                else 			// 짝수 Byte 변환
                {
                    if (sLen % 2 == 1)
                    {
                        dest[j] |= (byte)((ch << 4) & 0xf0);
                        j--;
                    }
                    else
                        dest[j] = (byte)(ch & 0x0f);
                }
            }
            return (result);
        }

        public static bool HexToStr(byte[] target, byte[] source, byte length)
        {
            uint i, index;

            index = 0;
            for (i = 0; i < length; i++)
            {
                Conv1To2(source[i], target, (int)index);
                index = index + 2;
            }
            return (true);
        }

        // 0x12, 0x34 ==> 0x1234
        public static int HexToVal(byte[] str, int startidx, byte length)
        {
            byte[] strArr = new byte[length];
            Buffer.BlockCopy(str, startidx, strArr, 0, length);
            return HexToVal(strArr, length);
        }
        public static int HexToVal(byte[] str, byte length)
        {
            int value, inc;
            byte i, j, temp;

            value = 0;
            for (i = 0; i < length; i++)
            {
                temp = str[length - i - 1];
                inc = 1;
                for (j = 0; j < i; j++)
                {
                    inc = inc * 0x100;
                }
                value = value + temp * inc;
            }
            return (value);
        }

        // "15A7", 16 --> 0x15A7  "637",10  -> 637
        public static int StrToVal(byte[] str, byte length, byte bas)
        {
            int value, inc;
            byte i, j, temp;

            value = 0;
            for (i = 0; i < length; i++)
            {
                temp = CharToByte(str[length - i - 1]);
                inc = 1;
                for (j = 0; j < i; j++)
                {
                    inc = inc * bas;
                }
                value = value + temp * inc;
            }
            return (value);
        }

        // '4'->0x04,   'A|a'-> 0x0a
        public static byte CharToByte(byte chr)
        {
            byte retVal;

            if (chr >= '0' && chr <= '9') retVal = (byte)(chr - '0');
            else if (chr >= 'a' && chr <= 'f') retVal = (byte)(chr - 'a' + 10);
            else if (chr >= 'A' && chr <= 'F') retVal = (byte)(chr - 'A' + 10);
            else retVal = 0;
            return (retVal);
        }

        public static void Conv1To2(byte ch, byte[] Temp, int idx)
        {
            byte ch1;

            ch1 = ch;
            ch &= 0x0f;
            ch |= 0x30;
            if (ch > 0x39)
                //		ch += 0x27; // 소문자로 변경
                ch += 0x07; // 대문자로 변경

            Temp[idx + 1] = ch;
            ch1 >>= 4;
            ch1 &= 0x0f;
            ch1 |= 0x30;
            if (ch1 > 0x39)
                //		ch1 += 0x27; // 소문자로 변경
                ch1 += 0x07; // 대문자로 변경
            Temp[idx] = ch1;
        }


        public static short MAKEWORD(byte a, byte b)
        {
            return ((short)(((byte)(a & 0xff)) | ((short)((byte)(b & 0xff))) << 8));
        }

        public static byte LOBYTE(short a)
        {
            return ((byte)(a & 0xff));
        }

        public static byte HIBYTE(short a)
        {
            return ((byte)(a >> 8));
        }

        public static int HIWORD(int Number)
        {
            return (Number >> 16) & 0xffff;
        }

        public static int LOWORD(int Number)
        {
            return Number & 0xffff;
        }


        //public int MakeLong(short lowPart, short highPart)
        //{
        //    return (int)(((ushort)lowPart) | (uint)(highPart << 16));
        //}
        public static int MAKELONG(ushort a, ushort b)
        {
            return (((int)(a & 0xffff)) | (((int)(b & 0xffff)) << 16));
        }


        public static int HiByte(int b)
        {
            return (b >> 8) & 0xff;
        }

        public static int LoByte(int b)
        {
            return b & 0xff;
        }
        //byte lowByte = (byte)(value & 0xff);
        //byte highByte = (byte)((value >> 8) & 0xff);

        public static string GetCodeNameString(CodeName cn)
        {
            if (cn != null && !string.IsNullOrEmpty(cn.Code) && cn.Code != Global.NONE_DEFINED)
                return string.Format("{0} : {1}", cn.Code, cn.Name);
            return string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
        }

        public static string GetCodeNameString(CodeNames destList, string code)
        {
            string str = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));

            foreach (CodeName item in destList.GetCodeNames())
            {
                if (item.Code == code)
                {
                    str = string.Format("{0} : {1}", code, item.Name);
                    break;
                }
            }
            return str;
        }

        public static int GetCodeSize(string sCodeName)
        {
            string str;
            str = sCodeName;
            int codeLen = str.IndexOf(" : ");
            if (codeLen < 0) codeLen = str.Length; // 전체가 모두 코드임
            return codeLen;
        }

        public static string GetCode(string sCodeName)
        {
            string retStr;
            if (string.IsNullOrEmpty(sCodeName))
            {
                retStr = Global.NONE_DEFINED;
            }
            else
            {
                int codeLen = sCodeName.Contains(':') ? sCodeName.IndexOf(" : ") : sCodeName.IndexOf(" - ");
                if (codeLen < 0)
                    retStr = sCodeName; // 전체가 모두 코드임
                else
                    retStr = sCodeName.Remove(codeLen);
            }
            return retStr;
        }

        public static bool IsValidPicture(byte[] pPictureData, int PictureLen)
        {
            try
            {
                Picture_header picHead = new Picture_header();
                if (PictureLen <= Marshal.SizeOf(picHead)) return false;

                //PICTURE_HEADER ph; memcpy(&ph, pPictureData, sizeof(PICTURE_HEADER));
                DataManager.ByteToStruct(pPictureData, picHead);

                //if(ph.Size > 7*1024) return false;
                if (Common.GetString(picHead.Type, 0, 3).ToUpper() == "JPG") return true;
                return false;
            }
            catch { return false; }
        }


        /*
        /// <summary>
        /// Null 검사 무시
        /// 사용법 : txtTest.Text = SafeField(() => data.test.variables.text);
        /// </summary>
        /// <param name="func"></param>
        /// <returns></returns>
        private dynamic SafeField(Func<dynamic> func)
        {
            try
            {
                return func();
            }
            catch (System.NullReferenceException ex)
            {
                return "(Not set)";
            }
            catch (System.InvalidOperationException ex)
            {
                //LINQ 시퀀스에 요소가 없습니다.
                //if(ex.Message == "시퀀스에 요소가 없습니다.") .... todo?
                return "(Not data)";
            }
            catch (System.Exception ex)
            {
                return null;
            }
        }
         * */
        public static bool IsNumeric(string sText) //<--- textbox 컨트롤로 받던지, 지금처럼 문자열로 받던지 하시면 됨
        {
            try
            {
                double retNum;

                if (double.TryParse(sText, System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum))
                {
                    return true;
                }
            }
            catch { }
            return false;

            /*
           * if (e.KeyChar >= 48 && e.KeyChar <= 57)
             {
             }
             else
             {
                  e.Handled = true;
             }
         */
        }

        /// <summary>
        /// isalnum: 영어 대문자와 소문자, 숫자를 판별하는 함수
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public static bool isalnum(char c)
        {
            return ((0x60 < c && 0x7b > c) || (0x40 < c && 0x5b > c) || (0x2f < c && 0x3a > c)) ? true : false;   // ref : http://blog.naver.com/PostView.nhn?blogId=holyruby&logNo=40056224803
        }


        public static bool IsRightCode(string code, int len)
        {
            if (len > 0)
            {
                if (code.Length != len)
                    return false;
                char[] cArr = code.ToCharArray();
                for (int i = 0; i < len; i++)
                {
                    if (!isalnum(cArr[i]))
                        return false;
                }
            }
            else
            {
                int nStrLen = code.Length;
                if (nStrLen > 30)
                    return false;
                char[] cArr = code.ToCharArray();
                for (int i = 0; i < nStrLen; i++)
                {
                    if (!isalnum(cArr[i]))
                        return false;
                }
            }
            return true;
        }

        //public static bool CreateFingerDataList(UserFinger[] userFingers)
        public static bool CreateFastSearchData(UserFinger[] userFingers)
        {
            // 유사지문 체크 안할때는 메모리 풀 안만듦 ==> 로딩 시간 단축위해 by kks
            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == false) return false;  // 유사지문 등록허용 함 ==> FastSearch Engine 사용안함
            //stFingerData	*pFD;

            Global.BioAPI_fastSearch.ClearDB();

            UserFinger[] usrFingerArr = userFingers;
            for (int i = 0; i < usrFingerArr.Length; i++)
            {
                UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                tFir.IsWideChar = usrFingerArr[i].IsWideChar == 0 ? false : true;
                tFir.TextFIR = usrFingerArr[i].strTextFIR;//Common.GetString(usrFingerArr[i].TextFIR, 0, usrFingerArr[i].TextFirSize);
                UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFir.InputFIR.TextFIR = tFir;
                
                //UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                //UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                //export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);

                UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usrFingerArr[i].ID, out sampleInfo);


                //UCBioAPI_FIR_TEXTENCODE tFIR;
                //tFIR.IsWideChar = d_iswidechar;
                //tFIR.TextFIR = (char*)d_textfir;
                //UCBioAPI_INPUT_FIR inFIR;
                //inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
                //inFIR.InputFIR.TextFIR = &tFIR;

                //UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);

#if _MAKE_TEMPLATE

			// 템프릿을 추출하여 저장
			CreateDirectoryWithFullPath("c:\\Template");

			CString strFile;
			// Text FIR을 따로 저장 by kks
			strFile.Format("c:\\Template\\%08d.fir", d_id);
			FILE* fp = fopen(strFile, "wb");
			if(fp)
			{
				fwrite(d_textfir, 1, l_textfir, fp); 
				fclose(fp);
			}

			UCBioAPI_EXPORT_DATA ExportData; memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));

			if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
			else // 기본 UNION Type
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400); 

			int nIndex = 0;
			for(int i =0; i < ExportData.FingerNum; i ++)
			{
				strFile.Format("c:\\Template\\%08d_%d_0.min", d_id, nIndex);
				FILE* fp = fopen(strFile, "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[0].Data, 1, ExportData.FingerInfo[i].TemplateInfo[0].Length,fp); 
					fclose(fp);
				}
				strFile.Format("c:\\Template\\%08d_%d_1.min", d_id, nIndex);
				fp = fopen(strFile, "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[1].Data, 1, ExportData.FingerInfo[i].TemplateInfo[1].Length,fp); 
					fclose(fp);
				}
				nIndex ++;
			}
			UCBioAPI_FreeExportData(&ExportData);

#endif // _MAKE_TEMPLATE


            }
            return true;
        }



        public static byte[] ConvertErrorCode(int ErrorCode)
        {
            string strTemp = string.Format("{0:d4}", ErrorCode);
            char[] cArr = strTemp.ToCharArray();
            byte[] szErrorCode = new byte[cArr.Length];
            for (int i = 0; i < cArr.Length; i++)
            {
                szErrorCode[i] = Convert.ToByte(cArr[i]);
            }
            return szErrorCode;
        }

        public static bool IsErrorCode(byte[] pErrorCode, int ErrorCode)
        {
            string szErrorCode;
            szErrorCode = ErrorCode.ToString().PadLeft(4, '0');
            string sErrorCode = Common.GetString(pErrorCode);
            if (sErrorCode == szErrorCode) return true;
            else return false;
        }

        /// <summary>
        /// Image -> byte[]
        /// </summary>
        /// <param name="imageIn"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static byte[] ImageToByteArray(System.Drawing.Image imageIn, string format)
        {
            System.Drawing.Imaging.ImageFormat imgFormat;
            switch (format.ToLower())
            {
                case "jpg":
                    imgFormat = System.Drawing.Imaging.ImageFormat.Jpeg;
                    break;
                case "bmp":
                    imgFormat = System.Drawing.Imaging.ImageFormat.Bmp;
                    break;
                case "gif":
                    imgFormat = System.Drawing.Imaging.ImageFormat.Gif;
                    break;
                case "png":
                    imgFormat = System.Drawing.Imaging.ImageFormat.Png;
                    break;
                case "tif":
                    imgFormat = System.Drawing.Imaging.ImageFormat.Tiff;
                    break;
                default:
                    imgFormat = System.Drawing.Imaging.ImageFormat.Bmp;
                    break;
            }

            return ImageToByteArray(imageIn, imgFormat);
        }

        public static byte[] ImageToByteArray(System.Drawing.Image imageIn, System.Drawing.Imaging.ImageFormat format)
        {
            if (imageIn == null)
                return new byte[0];
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, imageIn.RawFormat);
            return ms.ToArray();

            //ImageConverter converter = new ImageConverter();
            //return (byte[])converter.ConvertTo(imageIn, typeof(byte[]));
        }

        /// <summary>
        /// Byte[] -> byte[]
        /// </summary>
        /// <param name="byteArrayIn"></param>
        /// <returns></returns>
        public static Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

        // 해당일 요일 산출(0:일, 1:월, 2:화.. 6:토)
        public static int GetDayOfWeek(string sDate)
        {
            DateTime tTime;
            tTime = new DateTime(Convert.ToInt32(sDate.Substring(0, 4)), Convert.ToInt32(sDate.Substring(4, 2)), Convert.ToInt32(sDate.Substring(6, 2)), 0, 0, 0);
            return (int)tTime.DayOfWeek;
        }

        public static string GetDiffDate(string sDate, int diff)
        {
            DateTime tTime1, tTime2;
            tTime1 = new DateTime(Convert.ToInt32(sDate.Substring(0, 4)), Convert.ToInt32(sDate.Substring(4, 2)), Convert.ToInt32(sDate.Substring(6, 2)), 0, 0, 0);
            tTime2 = tTime1.AddDays(diff);
            return tTime2.ToString("yyyyMMdd");
        }

        // eDate - sDate 날수
        public static int GetDiffDays(string sDate, string eDate)
        {
            DateTime tTime1, tTime2;
            tTime1 = new DateTime(Convert.ToInt32(sDate.Substring(0, 4)), Convert.ToInt32(sDate.Substring(4, 2)), Convert.ToInt32(sDate.Substring(6, 2)), 0, 0, 0);
            tTime2 = new DateTime(Convert.ToInt32(eDate.Substring(0, 4)), Convert.ToInt32(eDate.Substring(4, 2)), Convert.ToInt32(eDate.Substring(6, 2)), 0, 0, 0);
            TimeSpan tSpan = tTime2 - tTime1;
            return tSpan.Days;
        }

        public static string GetMonthStr(int nMonth)
        {
            switch (nMonth)
            {
                case 1:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_JANUARY);
                case 2:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_FEBRUARY);
                case 3:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_MARCH);
                case 4:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_APRIL);
                case 5:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_MAY);
                case 6:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_JUNE);
                case 7:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_JULY);
                case 8:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_AUGUST);
                case 9:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_SEPTEMBER);
                case 10:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_OCTOBER);
                case 11:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_NOVEMBER);
                case 12:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_DECEMBER);
            }
            return "";
        }

        public static int GetMonthInt(string strMonth)
        {
            if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_JANUARY))
                return 1;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_FEBRUARY))
                return 2;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_MARCH))
                return 3;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_APRIL))
                return 4;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_MAY))
                return 5;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_JUNE))
                return 6;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_JULY))
                return 7;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_AUGUST))
                return 8;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_SEPTEMBER))
                return 9;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_OCTOBER))
                return 10;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_NOVEMBER))
                return 11;
            else if (strMonth == MultiLanguage.GetText(MultiLanUnique.TDS_DECEMBER))
                return 12;
            else return 0;
        }

        public static Color GetColor(string rgb)
        {
            string[] str = rgb.Split(',');
            if (str.Length == 1)
                return Color.FromName(rgb);
            else if (str.Length > 1)
                return Color.FromArgb(Convert.ToInt32(str[0]), Convert.ToInt32(str[1]), Convert.ToInt32(str[2]));
            else
                return Color.Yellow;
        }






















        // http://blog.naver.com/PostView.nhn?blogId=gudejrdl102&logNo=150149274371

        /// <summary>
        /// 문자열 -> HTML 정식 유니코드
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string getStringToUnicodeHTML(string str)
        {
            StringBuilder ret = new StringBuilder();

            string input = str;
            // 유니코드 문자 배열을 생성합니다.
            char[] values = input.ToCharArray();

            foreach (char _char in values)
            {
                if (char.GetUnicodeCategory(_char) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    // 유니코드 문자 코드
                    int value = Convert.ToInt32(_char);
                    //ret.Append(("&#" + value));
                    ret.Append("&#" + value);
                }
                else
                {
                    ret.Append(_char);
                }
            }
            return ret.ToString();
        }



        /// <summary>
        /// 문자열 -> 유니코드
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string getStringToUnicode(string str)
        {
            StringBuilder ret = new StringBuilder();
            string input = str;

            // 유니코드 문자 배열을 생성한다.
            char[] values = input.ToCharArray();

            foreach (char _char in values)
            {
                // 한글 필터링
                if (char.GetUnicodeCategory(_char) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    // 유니코드 문자 코드
                    int value = Convert.ToInt32(_char);
                    // 유니코드 16진수 변환
                    string hex = String.Format("{0:X}", value);
                    //ret.Append(("\\u" + hex));
                    ret.Append((@"\u" + hex));
                }
                else
                {
                    ret.Append(_char);
                }
            }
            return ret.ToString();
        }

        // Unicode 값 이라고 하는 것을 대입을 하면, 그에 맞는 문자를 불러와 주는 기능이다. codePage 라고 하는 것은 해당 Unicode가 소속된 국가나 지역을 의미한다. 
        // 자신이 불러와야 하는 언어가 어느 나라. 어디 지역인지 코드 페이지를 모른다면, UTF-8 codePage 인 65001을 넘겨주면 된다
        // 예) UnicodeToString("\u0041", 65001); //'A' 출력 
        public static string UnicodeToString(string str, int codePage)
        {
            //str = "\uAC15";

            Encoding targetEncoding;
            byte[] encodedChars;
            // Gets the encoding for the specified code page.     
            targetEncoding = Encoding.GetEncoding(codePage);
            // Gets the byte representation of the specified string.       
            encodedChars = targetEncoding.GetBytes(str);
            //str = targetEncoding.GetString(encodedChars);
            return str;

            // 또다른 방법 getUnicodeToString()
            // 유니코드 -> 문자열
            ////str = "\uAC15";
            //string ret = "";
            //Encoding target = Encoding.UTF8;
            //byte[] bytes = target.GetBytes(str);
            //ret = target.GetString(bytes);
            //return ret;
        }

        #region Encoding
        public static string GetString(byte[] bytes)
        {
            return GetString(bytes, 0, bytes.Length);
        }

        public static string GetString(byte[] bytes, int index, int count)
        {
            if (count > bytes.Length)
                count = bytes.Length;
            string strRetValue = "";
            int nullIdx = Array.IndexOf(bytes, (byte)0, index);
            if (nullIdx >= 0) // null 값 검색하여 그 이전 길이만큼만 문자열 가져옴
            {
                count = nullIdx - index;
            }

            if (SystemConfig.RemoteConfig.General.Encoding == null)
            {
                strRetValue = Encoding.Default.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.Default.EncodingName)
            {
                strRetValue = Encoding.Default.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.ASCII.EncodingName)
            {
                strRetValue = Encoding.ASCII.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.UTF7.EncodingName)
            {
                strRetValue = Encoding.UTF7.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.UTF8.EncodingName)
            {
                strRetValue = Encoding.UTF8.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.UTF32.EncodingName)
            {
                strRetValue = Encoding.UTF32.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.Unicode.EncodingName)
            {
                strRetValue = Encoding.Unicode.GetString(bytes, index, count);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.BigEndianUnicode.EncodingName)
            {
                strRetValue = Encoding.BigEndianUnicode.GetString(bytes, index, count);
            }
            else
            {
                strRetValue = Encoding.Default.GetString(bytes, index, count);
            }

            return strRetValue;
        }

        public static byte[] GetBytes(string str)
        {
            byte[] retValue;
            
            if (SystemConfig.RemoteConfig.General.Encoding == null)
            {
                retValue = Encoding.Default.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.Default.EncodingName)
            {
                retValue = Encoding.Default.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.ASCII.EncodingName)
            {
                retValue = Encoding.ASCII.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.UTF7.EncodingName)
            {
                retValue = Encoding.UTF7.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.UTF8.EncodingName)
            {
                retValue = Encoding.UTF8.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.UTF32.EncodingName)
            {
                retValue = Encoding.UTF32.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.Unicode.EncodingName)
            {
                retValue = Encoding.Unicode.GetBytes(str);
            }
            else if (SystemConfig.RemoteConfig.General.Encoding == Encoding.BigEndianUnicode.EncodingName)
            {
                retValue = Encoding.BigEndianUnicode.GetBytes(str);
            }
            else
            {
                retValue = Encoding.Default.GetBytes(str);
            }

            return retValue;
        }
        #endregion

        public static int GetLength(object obj)
        {
            byte[] target = null;

            if (obj is string)
            {
                target = Common.GetBytes((string)obj);
            }
            else if (obj is char)
            {
                return 1;
            }
            else if (obj is Array)
            {
                target = (byte[])obj;
            }
            else if (obj is int)
            {
                return sizeof(int);
            }
            else if (obj is Int16)
            {
                return sizeof(Int16);
            }
            else if (obj is Int64)
            {
                return sizeof(Int64);
            }

            return target.Length;
        }

        public static string GetFingerName(int fingerID)
        {
            string fingerName = "";

            switch (fingerID)
            {
                case 1:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_1);
                    break;
                case 2:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_2);
                    break;
                case 3:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_3);
                    break;
                case 4:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_4);
                    break;
                case 5:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_5);
                    break;
                case 6:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_6);
                    break;
                case 7:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_7);
                    break;
                case 8:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_8);
                    break;
                case 9:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_9);
                    break;
                default:
                    fingerName = MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_10);
                    break;
            }
            return fingerName;
        }

        public static int GetFingerIndex(string fingerString)
        {
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_1))
                return 1;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_2))
                return 2;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_3))
                return 3;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_4))
                return 4;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_5))
                return 5;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_6))
                return 6;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_7))
                return 7;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_8))
                return 8;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_9))
                return 9;
            if (fingerString == MultiLanguage.GetText(MultiLanUnique.TDS_FINGER_10))
                return 0;

            return 0;
        }

        public static byte[] ConvertDateLimit(byte[] pDateLimit, int idx)
        {
            byte[] pDate = new byte[4];
            byte[] szTemp = new byte[5];
            short sYear;
            string str;

            try
            {
                memcpy(szTemp, 0, pDateLimit, idx + 0, 4);
                str = Common.GetString(szTemp, 0, 4);
                sYear = Convert.ToInt16(str);
                Marshal.WriteInt16(pDate, 0, sYear);

                szTemp = new byte[2];
                memcpy(szTemp, 0, pDateLimit, idx + 4, 2);
                str = Common.GetString(szTemp, 0, 2);
                str = str.Replace("\0\0", "0");
                pDate[2] = Convert.ToByte(str);

                szTemp = new byte[2];
                memcpy(szTemp, 0, pDateLimit, idx + 6, 2);
                str = Common.GetString(szTemp, 0, 2);
                str = str.Replace("\0\0", "0");
                pDate[3] = Convert.ToByte(str);

                return pDate;
            }
            catch
            {
                return pDate;
            }
        }



        // byte arrary --> byte arrary
        public static void memcpy(byte[] dest, int destIdx, byte[] source, int sourceIdx, int len)
        {
            try
            {
                if (len > source.Length)
                    len = source.Length;
                if (len > dest.Length)
                    len = dest.Length;
                Buffer.BlockCopy(source, sourceIdx, dest, destIdx, len);
            }
            catch
            {
                throw new InvalidDataException(string.Format("Index range error (dest:{0}, destIdx:{1}, source:{2}={3}, sourceIdx:{4}, len:{5})", dest.Length, destIdx, source.Length, GetString(source), sourceIdx, len));
            }
        }

        public static void memcpy(char[] dest, int destIdx, byte[] source, int sourceIdx, int len)
        {
            try
            {
                if (len > source.Length)
                    len = source.Length;
                if (len > dest.Length)
                    len = dest.Length;
                Buffer.BlockCopy(source, sourceIdx, dest, destIdx, len);
            }
            catch
            {
                throw new InvalidDataException(string.Format("Index range error (dest:{0}, destIdx:{1}, source:{2}={3}, sourceIdx:{4}, len:{5})", dest.Length, destIdx, source.Length, GetString(source), sourceIdx, len));
            }
        }

        // byte arrary --> int16
        public static void memcpy(ref short dest, byte[] source, int idx)
        {
            if (source.Length > 2)
            {
                byte[] tempArr = new byte[2];
                Buffer.BlockCopy(source, idx, tempArr, 0, 2);
                dest = BitConverter.ToInt16(tempArr, 0);
            }
            else
                dest = BitConverter.ToInt16(source, idx);
        }

        public static void memcpy(ref ushort dest, byte[] source, int idx)
        {
            if (source.Length > 2)
            {
                byte[] tempArr = new byte[2];
                Buffer.BlockCopy(source, idx, tempArr, 0, 2);
                dest = BitConverter.ToUInt16(tempArr, 0);
            }
            else
                dest = BitConverter.ToUInt16(source, idx);
        }

        // byte arrary --> int32
        public static void memcpy(ref int dest, byte[] source, int idx)
        {
            dest = (int)BitConverter.ToInt32(source, idx);
        }

        // byte arrary --> int64
        public static void memcpy(ref double dest, byte[] source, int idx)
        {
            dest = (int)BitConverter.ToInt64(source, idx);
        }

        // Int --> byte arrary
        public static void memcpy(byte[] dest, int idx, int source)
        {
            IntPtr tmp = (IntPtr)source;
            Marshal.WriteIntPtr(dest, idx, tmp);
        }

        public static void memcpy(byte[] dest, int idx, double source)
        {
            IntPtr tmp = (IntPtr)source;
            Marshal.WriteIntPtr(dest, idx, tmp);
        }

        public static void memcpy(byte[] dest, int idx, object source)
        {
            IntPtr tmp = (IntPtr)source;
            Marshal.WriteIntPtr(dest, idx, tmp);
        }



        public static void memcpy(byte[] dest, int dstIdx, object src, int srcIdx, int len)
        {
            if (src is string)
            {
                byte[] temp = Common.GetBytes((string)src);
                Buffer.BlockCopy(temp, 0, dest, dstIdx, temp.Length);
            }
            else if (src is int)
            {
                IntPtr tmp = (IntPtr)(int)src;
                Marshal.WriteIntPtr(dest, dstIdx, tmp);
            }
            else if (src is long)
            {
                IntPtr tmp = (IntPtr)(long)src;
                Marshal.WriteIntPtr(dest, dstIdx, tmp);
            }
            else if (src is Array)
            {
                Buffer.BlockCopy((byte[])src, srcIdx, dest, dstIdx, len);
            }
            else if (src is short || src is ushort)
            {
                //byte[] byteArr = new byte[2];
                //byteArr[1] = (byte)((short)src >> 8);
                //byteArr[0] = (byte)((short)src & 255);
                byte[] byteArr = new byte[len];
                if (src is short)
                {
                    //byteArr = BitConverter.GetBytes((short)src);
                    Common.memcpy(byteArr, 0, BitConverter.GetBytes((short)src), 0, 2);
                }
                if (src is ushort)
                {
                    //byteArr = BitConverter.GetBytes((ushort)src);
                    Common.memcpy(byteArr, 0, BitConverter.GetBytes((ushort)src), 0, 2);
                }
                Buffer.BlockCopy(byteArr, srcIdx, dest, dstIdx, len);
            }
            else if (src is byte)
            {
                IntPtr tmp = (IntPtr)(byte)src;
                Marshal.WriteIntPtr(dest, dstIdx, tmp);

            }
            else if (src is double)
            {
                byte[] tmpArr = BitConverter.GetBytes((double)src);
                Buffer.BlockCopy(tmpArr, srcIdx, dest, dstIdx, len);
            }
        }

        public static void GetUserPropertyFromAuthTypeEx(PK_USER_INFO pUserInfo)
        {
            /*
            // New 인증 타입 정의(AC7000)
            #define AUTHTYPE_14_FA					"FA"
            #define AUTHTYPE_15_FA_OR_PW			"FA or PW"
            #define AUTHTYPE_16_CD_OR_FA			"Card or FA"
            #define AUTHTYPE_17_FP_OR_FA			"FP or FA"
            #define AUTHTYPE_18_CD_OR_FP_OR_FA		"Card or FP or FA"
            #define AUTHTYPE_19_CD_AND_FA			"Card & FA"
            #define AUTHTYPE_20_ID_FA_OR_CD_FA		"(ID or Card) and FA"
            #define AUTHTYPE_21_FP_AND_FA			"FP & FA"
            #define AUTHTYPE_22_FA_AND_PW			"FA & PW"
            #define AUTHTYPE_23_CD_AND_FP_AND_FA	"Card & FP & FA"
            #define AUTHTYPE_24_CD_AND_FA_AND_PW	"Card & FA & PW"
            #define AUTHTYPE_25_FP_AND_FA_AND_PW	"FP & FA & PW"
            #define AUTHTYPE_26_CD_AND_FP_AND_FA_PW	"Card & FP & FA & PW"
            */
            if (pUserInfo.AuthTypeEx > 0)
            {
                USER_PROPERTY usrProperty = pUserInfo.User_Property();

                usrProperty.operation = false;
                usrProperty.card = false;
                usrProperty.finger = false;
                usrProperty.password = false;

                switch (pUserInfo.AuthTypeEx)
                {
                    case 15: // AUTHTYPE_15_FA_OR_PW
                        usrProperty.password = true;
                        break;
                    case 16: // AUTHTYPE_16_CD_OR_FA 
                        usrProperty.card = true;
                        break;
                    case 17: // AUTHTYPE_17_FP_OR_FA
                        usrProperty.finger = true;
                        break;
                    case 18: // AUTHTYPE_18_CD_OR_FP_OR_FA
                        usrProperty.card = true;
                        usrProperty.finger = true;
                        break;
                    case 19: // AUTHTYPE_19_CD_AND_FA
                        usrProperty.card = true;
                        usrProperty.operation = true;
                        break;
                    case 20: // AUTHTYPE_20_ID_FA_OR_CD_FA
                        usrProperty.card = true;
                        break;
                    case 21: // AUTHTYPE_21_FP_AND_FA
                        usrProperty.finger = true;
                        usrProperty.operation = true;
                        break;
                    case 22: // AUTHTYPE_22_FA_AND_PW
                        usrProperty.password = true;
                        usrProperty.operation = true;
                        break;
                    case 23: // AUTHTYPE_23_CD_AND_FP_AND_FA
                        usrProperty.operation = true;
                        usrProperty.card = true;
                        usrProperty.finger = true;
                        break;
                    case 24: // AUTHTYPE_24_CD_AND_FA_AND_PW
                        usrProperty.operation = true;
                        usrProperty.card = true;
                        usrProperty.password = true;
                        break;
                    case 25: // AUTHTYPE_25_FP_AND_FA_AND_PW
                        usrProperty.operation = true;
                        usrProperty.finger = true;
                        usrProperty.password = true;
                        break;
                    case 26: // AUTHTYPE_26_CD_AND_FP_AND_FA_PW
                        usrProperty.operation = true;
                        usrProperty.card = true;
                        usrProperty.finger = true;
                        usrProperty.password = true;
                        break;
                }
                //pUserInfo->AuthTypeEx = 0;

                pUserInfo.User_Property(usrProperty);
            }
        }

        public static bool CheckACUAlarmAuthority(int log_class)
        {
            if (log_class < 100) return true;

            bool ret = true;

            switch (log_class) // 권한 체크
            {
                case 100: // ACU Alarm 이벤트 // Medical Alarm 
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Medical; break;
                case 110: // ACU Alarm 이벤트 // Fire Alarm
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.FireAlarms; break;
                case 120: // ACU Alarm 이벤트 // Panic Alarm
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.PanicAlarms; break;
                case 130: // ACU Alarm 이벤트 // Burglar Alarm
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.BurglarAlarms; break;
                case 140: // ACU Alarm 이벤트 // General Alarm
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.GeneralAlarms; break;
                case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.HourNonBurglary; break;
                case 200: // ACU Alarm 이벤트 // Fire Supervisory
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.FireSupervisory; break;
                case 300: // ACU Alarm 이벤트 // System Trouble
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemTroubles; break;
                case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SounderRelayTroubles; break;
                case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemPeripheralTroubles; break;
                case 350: // ACU Alarm 이벤트 // Communication Troubles
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.CommunicationTroubles; break;
                case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.ProtectionLoop; break;
                case 380: // ACU Alarm 이벤트 // Sensor Trouble
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Sensor; break;
                case 400: // ACU Alarm 이벤트 // Open/Close
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.OpenClose; break;
                case 411: // ACU Alarm 이벤트 // Remote Access
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.RemoteAccess; break;
                case 421: // ACU Alarm 이벤트 // Access Control
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.AccessControl; break;
                case 501: // ACU Alarm 이벤트 // System Disable
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemDisables; break;
                case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SounderRelayDisables; break;
                case 531: // ACU Alarm 이벤트 // System Peripheral Disable
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SystemPeripheralDisables; break;
                case 551: // ACU Alarm 이벤트 // Communication Disable
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.CommunicationDisables; break;
                case 570: // ACU Alarm 이벤트 // Bypass
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Bypasses; break;
                case 601: // ACU Alarm 이벤트 // Test/Misc.
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.TestMisc; break;
                case 621: // ACU Alarm 이벤트 // Event Log.
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.EventLog; break;
                case 630: // ACU Alarm 이벤트 // Scheduling.
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Scheduling; break;
                case 641: // ACU Alarm 이벤트 // Personnel Monitoring.
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.PersonnelMonitoring; break;
                case 651: // ACU Alarm 이벤트 // Special Codes.
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SpecialCodes; break;
                case 654: // ACU Alarm 이벤트 // Miscellaneous.
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.SpecialCodes; break;
                case 700: // Epand
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Expand; break;
                case 999: // OTher
                    ret = SystemConfig.RemoteConfig.AlarmPopup.ACUAlarm.Other; break;
            }

            return ret;
        }

        public static string GetAuthResultText(int Result)
        {
            string strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
            switch (Result)
            {
                case 0x00: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS); break;
                case 0x01: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER); break;
                case 0x02: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED); break;
                case 0x03: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION); break;
                case 0x04: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED); break;
                case 0x05: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE); break;
                case 0x06: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK); break;
                case 0x09: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION); break;
                case 0x0a: strResult = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT); break;
                case 0x0b: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY); break;
                case 0x0d: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE); break;
                case 0x0e: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD); break;
                case 0x0f: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT); break;
                case 0x10: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT); break;
                case 0x11: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT); break;
                case 0x20: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS); break;
                case 0x21: strResult = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS); break;
                default:
                    strResult = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL); break;
            }
            return strResult;
        }

        public static string GetMkeyErrorCode(int err)
        {
            switch (err)
            {
                case 0:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS); // strMsg = "성공";
                case 1:
                case 2:
                case 3:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_ADMIN_LOGON);
                case 4:
                case 5:
                case 6:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_REQ_FAILED);  //요청이 실패하였습니다.
                case 10:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG010); //"타임존 형식이 틀렸습니다(GMT+HH:MM)";
                case 20:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG020);  //"입력값을 확인하시기 바랍니다"
                case 30:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG030);  //"이메일을 이미 발송하였습니다(5분 이후 재발송 요청)
                case 101:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101); //"사용자가 존재하지 않습니다";
                case 102:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG102); //"비밀번호가 일치하지 않습니다";
                case 103:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG103); //"사용자 계정 또는 비밀번호가 일치하지 않습니다";
                case 201:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG201); //"사용자 등록이 실패했습니다";
                case 202:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG202); //"이미 등록된 사용자입니다";
                case 203:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG203); //"사용자 수정이 실패했습니다";
                case 204:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101); //"사용자가 존재하지 않습니다";
                case 205:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG205); // "등록되지 않은 고객사입니다";
                case 206:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG206); //"비밀번호는 필수 입력입니다";
                case 207:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG207);  //"이메일 형식이 맞지 않습니다"
                case 208:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG208);  //"이미 등록된 전화번호 입니다"
                case 209:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG209);  //"등록 가능한 관리자 수를 초과하였습니다"
                case 210:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG210);   //시이얼 번호에 해당하는 정보가 존재하지 않습니다.
                case 211:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG211);   //사이트 코드 또는 고객사명을 입력하세요.
                case 301:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG301); // "단말기 등록이 실패했습니다";
                case 302:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG302); // "이미 등록된 단말기입니다";
                case 303:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG303); // "단말기 수정이 실패했습니다";
                case 304:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG304); //"단말기가 존재하지 않습니다";
                case 401:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG401); //"키 등록이 실패했습니다";
                case 402:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG402); //"등록되지 않은 단말기입니다";
                case 403:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG403); // "키 유효기간을 확인하세요";
                case 404:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG404); //"키가 존재하지 않습니다";
                case 405:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG405); // "키 유효기간이 만료되었습니다";
                case 406:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG406); //"폐기된 키입니다";
                case 407:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG407); // "이미 발급된 모바일키입니다";
                case 408:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG408); // "잘못된 인증번호입니다";
                case 409:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG409); //"갱신은 종료일 기준으로 1개월 전부터 가능합니다";
                case 410:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG410); //"임시키는 허용되지 않습니다"
                case 411:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG411); //"모바일카드 발급이 초과되었습니다.
                case 501:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG501); //"유효하지 않은 token입니다";
                case 502:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG502); //"만료된 token 입니다";
                case 503:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG503); //"client 정보 오류";
                case 504:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG504); //"사용자 정보 오류";
                case 505:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG505); //"grant type 오류";
                case 506:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG506); //"사용정지된 사용자";
                case 507:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG507); //"재발급 5회 초과 시도";
                case 508:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG508);  //"권한이 없는 사용자입니다"
                case 599:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG509); //"기타 인증오류";
                default:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_OTHER_ERROR); // "기타 오류";

            }

        }

        public unsafe static T ByteArraytoStruct<T>(Byte[] Val) where T : new()
        {
            T ret = new T();

            if (Val == null)
                return ret;

            fixed (byte* pBuf = Val)
                ret = (T)Marshal.PtrToStructure((IntPtr)pBuf, ret.GetType());

            return ret;
        }

        public static Byte[] StructureToByte<T>(T msg) where T : struct
        {
            int objsize = Marshal.SizeOf(typeof(T));
            Byte[] ret = new Byte[objsize];
            IntPtr buff = Marshal.AllocHGlobal(objsize);
            Marshal.StructureToPtr(msg, buff, true);
            Marshal.Copy(buff, ret, 0, objsize);
            Marshal.FreeHGlobal(buff);
            return ret;
        }

        public static IntPtr IntPtrAlloc<T>(T param)
        {
            IntPtr retval = Marshal.AllocHGlobal(Marshal.SizeOf(param));
            Marshal.StructureToPtr(param, retval, false);
            return (retval);
        }
    }
}


/*
컨트롤 이름으로 컨트롤 접근 // 변수로 컨트롤 찾기  
public static class Class1
    {        
        public static T FindByName<T>(this object targetClass, string name) where T : class
        {
            System.Reflection.FieldInfo fi = targetClass.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return fi.GetValue(targetClass) as T;
        }
        
        public static T FindByName<T>(this string name, object targetClass) where T : class
        {
            System.Reflection.FieldInfo fi = targetClass.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return fi.GetValue(targetClass) as T;
        }
    }

사용방법 

 private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 5; i++)
            {
                //use 1
                string myControl = "label" + i.ToString();
                myControl.FindByName<Label>(this).Text = "1111";
                

                //use 2
                Label tmp = myControl.FindByName<Label>(this);
                tmp.Text = "1111";

                //use 3
                this.FindByName<Label>("label" + i).Text = "1111";

                //use 4
                ("label" + i).FindByName<Label>(this).Text = "1111";
            }           
        } 

*/