using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class ColumnInfos
    {
        List<ColumnInfo> Info = new List<ColumnInfo>();

        public void Set(string colString)
        {
            Set(colString.Split(','));
        }

        public void Set(string[] colList)
        {
            Info.Clear();
            for (int i = 0; i < colList.Length; i++)
            {
                if (string.IsNullOrEmpty(colList[i])) break;

                string[] strArr = colList[i].Split('/');
                string name = strArr[0];
                int size = Convert.ToInt32(strArr[1]);
                bool visible = strArr[2].ToUpper() == "TRUE" ? true : false;

                Info.Add(new ColumnInfo() { Name = name, Size = size, Visible = visible });
            }
        }

        public List<ColumnInfo> Gets()
        {
            return Info;
        }

        public ColumnInfo Get(string name)
        {
            for (int i = 0; i < Info.Count; i++)
            {
                if (Info[i].Name == name)
                    return Info[i];
            }

            return null;

            /*
            ColumnInfo[] collection = (from usr in Info where usr.Name == name select usr).ToArray();
            ColumnInfo[] usrArr = (ColumnInfo[])collection.Clone();
            foreach (ColumnInfo item in usrArr)
            {
                return item;
            }
            return null;
             * */
        }

        public bool Contains(string name)
        {
            //int nCount1 = Members.Count;
            //for (int i = 0; i < nCount1; i++)
            //{
            //    if (Members[i].ID == id)
            //        return true;
            //}

            int nCount = (from usr in Info where usr.Name == name select usr).Count();
            if (nCount > 0) return true;
            return false;
        }

        public bool Visible(string name)
        {
            for (int i = 0; i < Info.Count; i++)
            {
                if (Info[i].Name == name)
                    return Info[i].Visible;
            }

            return false;
        }

        public int IndexOf(string name)
        {
            for (int i = 0; i < Info.Count; i++)
            {
                if (Info[i].Name == name)
                    return i;
            }

            return -1;
        }

        public int Count { get { return Info.Count; } }
    }

    public class ColumnInfo
    {
        public string Name { get; set; }
        public int Size { get; set; }
        public bool Visible { get; set; }
    }
}
