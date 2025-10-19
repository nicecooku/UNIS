using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class ErrorInfo
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
    }

    public class ErrorInfos
    {
        private List<ErrorInfo> Members = new List<ErrorInfo>();

        public bool Contains(int id)
        {
            foreach (ErrorInfo member in Members)
            {
                if (member.ID == id)
                    return true;
            }
            return false;
        }

        public void Add(ErrorInfo info)
        {
            if (!Contains(info.ID))
                Members.Add(info);
        }

        public void Add(int id, string msg)
        {
            ErrorInfo member = new ErrorInfo();
            member.ID = id;
            member.Message = msg;

            Add(member);
        }        

        public void Update(ErrorInfo info)
        {
            Remove(info.ID);
            Add(info);
        }

        public List<ErrorInfo> Gets()
        {
            return Members;
        }

        public ErrorInfo Get(int id)
        {
            foreach (ErrorInfo member in Members)
            {
                if (member.ID == id)
                    return member;
            }
            return null;
        }

        public int Count()
        {
            return Members.Count;
        }

        public bool Remove(int id)
        {
            foreach (ErrorInfo item in Members)
            {
                if (item.ID == id)
                {
                    return Members.Remove(item);
                }
            }
            return false;
        }

        public void Clear()
        {
            Members.Clear();
        }
    }
}
