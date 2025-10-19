using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class MapTerminal
    {
        public string MapCode { get; set; }
        public int TID { get; set; }
        public int Type { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public int Size { get; set; }

        public MapTerminal Clone()
        {
            MapTerminal m = new MapTerminal();
            m.MapCode = MapCode;
            m.TID = TID;
            m.Type = Type;
            m.PosX = PosX;
            m.PosY = PosY;
            return m;
        }
    }

    public class MapTerminals
    {
        private List<MapTerminal> Members = new List<MapTerminal>();

        public bool Contains(string code)
        {
            foreach (MapTerminal member in Members)
            {
                if (member.MapCode == code)
                    return true;
            }
            return false;
        }

        public bool Contains(int tid)
        {
            foreach (MapTerminal member in Members)
            {
                if (member.TID == tid)
                    return true;
            }
            return false;
        }

        public void Add(MapTerminal mapTerminal)
        {
            if (string.IsNullOrEmpty(mapTerminal.MapCode))
                return;

            if (!Contains(mapTerminal.TID))
                Members.Add(mapTerminal);
        }

        public void Add(string code, string name)
        {
            MapTerminal member = new MapTerminal();
            member.MapCode = code;
            member.MapCode = name;

            Add(member);
        }

        public void Update(MapTerminal mapTerminal)
        {
            Remove(mapTerminal.TID);
            Add(mapTerminal);
        }

        public MapTerminal GetMapTerminal(int tid)
        {
            foreach (MapTerminal member in Members)
            {
                if (member.TID == tid)
                    return member;
            }
            return null;
        }

        public List<MapTerminal> GetMapTerminals()
        {
            return Members;
        }

        public List<MapTerminal> GetMapTerminals(string code)
        {
            List<MapTerminal> maplist = new List<MapTerminal>();

            foreach (MapTerminal item in GetMapTerminals())
            {
                if (item.MapCode.Trim() == code)
                    maplist.Add(item);
            }

            return maplist;
        }

        public int Count
        {
            get { return Members.Count; }
        }

        public bool Remove(int tid)
        {
            foreach (MapTerminal item in Members)
            {
                if (item.TID == tid)
                {
                    return Members.Remove(item);
                }
            }
            return false;
        }

        /// <summary>
        /// 해당된 코드 관련 단말기 모두 삭제
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool Remove(string code)
        {
            List<MapTerminal> tempMap = GetMapTerminals(code);
            foreach (MapTerminal item in tempMap)
            {
                Remove(item.TID);
            }
            return false;
        }

        public void Clear()
        {
            Members.Clear();
        }
    }

}
