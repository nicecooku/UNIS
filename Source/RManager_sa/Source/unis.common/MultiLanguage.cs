using System;
using System.Collections.Generic;
using unis.datamodel;


namespace unis.common
{
    public class MultiLanguage
    {
        private static List<string> m_columnsinfo = new List<string>();
        private static List<Languageinfo> m_laninfo = new List<Languageinfo>();
        private static object _syncLock = new object();

        public static string GetColumnText(int idx)
        {
            return m_columnsinfo[idx];
        }

        public static List<string> GetColumnText()
        {
            return m_columnsinfo;
        }

        /// <summary>
        /// 문화권에 해당된 언어를 가져 옵니다.
        /// </summary>
        /// <param name="unique">비교값</param>
        /// <returns>해당된 Unique가 없다면 빈값("")이 반환됩니다.</returns>
        public static String GetText(MultiLanUnique unique)
        {
            return GetString(unique.ToString());
        }

        public static String GetText(string unique)
        {
            return GetString(unique);
        }



        public static void SetColumnText(string enLan, string KoLan, string JaLan, string addLan)
        {
            m_columnsinfo.Add(enLan.Split(' ')[0]);
            m_columnsinfo.Add(KoLan.Split(' ')[0]);
            m_columnsinfo.Add(JaLan.Split(' ')[0]);
            m_columnsinfo.Add(addLan.Split(' ')[0]);
        }


        /// <summary>
        /// 문화권에 해당된 언어를 가져 옵니다.
        /// </summary>
        /// <param name="id">비교값</param>
        /// <returns>해당된 ID가 없다면 빈값("")이 반환됩니다.</returns>
        //public static String GetText(int id)
        //{
        //    return GetString(id);
        //}

        /// <summary>
        /// Unique에 해당된 다국어를 추가합니다.
        /// </summary>        
        /// <param name="length">길이</param>
        /// <param name="unique">키값</param>
        /// <param name="basicLan">언어 설명</param>
        /// <param name="enLan">영어</param>
        /// <param name="KoLan">한국어</param>
        /// <param name="JaLan">일본어</param>
        public static void SetText(/*int id,*/ string unique, string basicLan, string enLan, string KoLan, string JaLan, string AddLan)
        {
            string str = GetInitString(unique);
            if (!string.IsNullOrEmpty(str) && str != "No Language")
                return;

            Languageinfo info = new Languageinfo();
            //info.ID = id;
            info.Unique = unique;
            info.BasicLanguage = basicLan;
            info.EnglishLanguage = enLan;
            info.KoereanLanguage = KoLan;
            info.JapaneseLanguage = JaLan;
            info.AdditionLanguage = AddLan;

            m_laninfo.Add(info);
        }

        private static string GetInitString(string unique)
        {
            lock (_syncLock)
            {
                foreach (Languageinfo info in m_laninfo)
                {
                    if (info.Unique.Trim().ToUpper() == unique.Trim().ToUpper())
                    {
                        if (SystemConfig.RemoteConfig.General.Language == 0)
                            return info.EnglishLanguage;
                        else if (SystemConfig.RemoteConfig.General.Language == 1)
                            return info.KoereanLanguage;
                        else if (SystemConfig.RemoteConfig.General.Language == 2)
                            return info.JapaneseLanguage;
                        else if (SystemConfig.RemoteConfig.General.Language == 3)
                            return info.AdditionLanguage;
                        else
                            return info.BasicLanguage;
                    }
                }

                return "No Language";
            }
        }

        private static string GetString(string unique)
        {
            lock (_syncLock)
            {
                foreach (Languageinfo info in m_laninfo)
                {
                    if (info.Unique.Trim().ToUpper() == unique.Trim().ToUpper())
                    {
                        if (SystemConfig.RemoteConfig.General.Language == 0)
                            return info.EnglishLanguage;
                        else if (SystemConfig.RemoteConfig.General.Language == 1)
                            return info.KoereanLanguage;
                        else if (SystemConfig.RemoteConfig.General.Language == 2)
                            return info.JapaneseLanguage;
                        else if (SystemConfig.RemoteConfig.General.Language == 3)
                            return info.AdditionLanguage;
                        else
                            return info.BasicLanguage;
                    }
                }
                if (string.IsNullOrEmpty(unique)) return "No Language";
                return unique;
            }
        }

        //private static string GetString(int id)
        //{
        //    foreach (Languageinfo info in m_laninfo)
        //    {
        //        if (info.ID == id)
        //        {
        //            if (SystemConfig.RemoteConfig.General.Language == 0)
        //                return info.EnglishLanguage;
        //            else if (SystemConfig.RemoteConfig.General.Language == 1)
        //                return info.KoereanLanguage;
        //            else if (SystemConfig.RemoteConfig.General.Language == 2)
        //                return info.JapaneseLanguage;
        //            else
        //                return info.BasicLanguage;
        //        }
        //    }
        //    return "No Language";
        //}


    }
}
