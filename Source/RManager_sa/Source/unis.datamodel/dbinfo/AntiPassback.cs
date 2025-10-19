using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class AntiPassback
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int ZoneOut { get; set; }
        public string Remark { get; set; }
    }

    public class AntiPassbacks
    {
        private List<AntiPassback> Members = new List<AntiPassback>();

        public bool Contains(string code)
        {
            foreach (AntiPassback member in Members)
            {
                if (member.Code == code)
                    return true;
            }
            return false;
        }

        public void Add(AntiPassback passback)
        {
            if (string.IsNullOrEmpty(passback.Code))
                return;

            if (!Contains(passback.Code))
                Members.Add(passback);
        }

        public void Add(string code, string name)
        {
            AntiPassback member = new AntiPassback();
            member.Code = code;
            member.Name = name;

            Add(member);
        }

        public void Update(AntiPassback passback)
        {
            Remove(passback.Code);
            Add(passback);
        }

        public List<AntiPassback> GetAntiPassbacks()
        {
            return Members;
        }

        public AntiPassback GetAntiPassback(string code)
        {
            foreach (AntiPassback member in Members)
            {
                if (member.Code == code)
                    return member;
            }
            return null;
        }

        public int Count()
        {
            return Members.Count;
        }

        public bool Remove(string code)
        {
            foreach (AntiPassback item in Members)
            {
                if (item.Code == code)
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
