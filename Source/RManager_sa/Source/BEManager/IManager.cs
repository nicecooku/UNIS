using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEManager
{
    public interface IManager
    {
        bool Start();
        bool Dispose();

        void ShowUser();

        event EventHandler<EnrollEventArgs> OnRegUser;
        event EventHandler<LogEventArgs> OnLogMessage;
    }

    public class EnrollEventArgs: EventArgs
    {
        public int UID { get; set; }
        public string Name { get; set; }
        public string Unique { get; set; }

        public EnrollEventArgs(int uid, string name, string unique)
        {
            UID = uid;
            Name = name;
            Unique = unique;
        }

    }

    public class LogEventArgs : EventArgs
    {        
        public string Type { get; set; }
        public string Message { get; set; }

        public LogEventArgs(string type, string msg)
        {
            Type = type;
            Message = msg;            
        }

    }
}
