using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    [Serializable]
    public class AthenticationLog
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public int TID { get; set; }
        public int UID { get; set; }
        public string Name { get; set; }
        public string Unique { get; set; }
        public string Office { get; set; }
        public string Post { get; set; }
        public string Card { get; set; }
        public int UserType { get; set; }
        public int Mode { get; set; }
        public int MatchingType { get; set; }
        public int Result { get; set; }
        public int Device { get; set; }     // Device 추가 190827 otk
        public int Etc { get; set; }
    }

    [Serializable]
    public class AthenticationLogs
    {
        public List<AthenticationLog> Members = new List<AthenticationLog>();

        public bool Contains(AthenticationLog log)
        {
            foreach (AthenticationLog member in Members)
            {
                if (member.Date == log.Date && member.Time == log.Time && member.TID == log.TID && member.UID == log.UID)
                    return true;
            }
            return false;
        }

        public void Add(AthenticationLog CodeName)
        {
            if (!Contains(CodeName))
                Members.Add(CodeName);
        }       
       
        public List<AthenticationLog> GetCodeNames()
        {
            return Members;
        }

        //public AthenticationLog GetCodeName(string code)
        //{
        //    foreach (AthenticationLog member in Members)
        //    {
        //        if (member.Code == code)
        //            return member;
        //    }
        //    return null;
        //}

        public int Count()
        {
            return Members.Count;
        }

        //public bool Remove(string code)
        //{
        //    foreach (AthenticationLog item in Members)
        //    {
        //        if (item.Code == code)
        //        {
        //            return Members.Remove(item);
        //        }
        //    }
        //    return false;
        //}

        public void Clear()
        {
            Members.Clear();
        }
    }
}
