using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class Global
    {
        public static string StartupPath { get; set; }
        public static string LocalIpAddress { get; set; }
        public static DateTime StartupTime { get; set; }
        public static string Version { get; set; }

        public static string ServerVersion { get; set; }

        public const string DB_Name = "UNIS";
        public const string DB_User = "unisuser";
        public const string DB_Pwd = "unisamho";

        public const string NONE_DEFINED = "****";

        // Define User(0:사원, 1:방문객)
        public const int USER_EMPLOYE = 0;
        public const int USER_VISITOR = 1;

    }
}
