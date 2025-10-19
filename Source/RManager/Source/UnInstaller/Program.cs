using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UnInstaller
{
    class Program
    {
        static void Main(string[] args)
        {
            Remove("msiexec.exe", "/x {98ACEF8C-7DCC-4C4C-9017-08BB4D3E1CCF}");
        }


        private static void Remove(string procName, string args)
        {
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc.StartInfo.FileName = procName;
            proc.StartInfo.Arguments = args;
            proc.Start();
        }




    }
}
