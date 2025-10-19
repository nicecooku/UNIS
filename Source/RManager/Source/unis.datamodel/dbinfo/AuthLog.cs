using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class AuthLog
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public int TID { get; set; }
        public int UID { get; set; }
        public string Name { get; set; }
        public string Unique { get; set; }
        public string Card { get; set; }
        public int UserType { get; set; }
        public int Mode { get; set; }
        public int MatchingType { get; set; }
        public int Result { get; set; }
        public string Property { get; set; }
        public int JobCode { get; set; }
        public int IsPicture { get; set; }
        public int Etc { get; set; }
        public int Device { get; set; }
    }   
}

