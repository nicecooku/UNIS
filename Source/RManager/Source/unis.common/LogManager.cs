using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using unis.datamodel;

namespace unis.common
{
    public enum LogType
    {
        /// <summary>
        /// 원격 관리자 로그
        /// </summary>
        Manager,
        /// <summary>
        /// 데이터베이스 소켓 로그
        /// </summary>
        Database,
        /// <summary>
        /// 인증 소켓 로그
        /// </summary>
        Socket,
        /// <summary>
        /// Quick Enroll 관리자 로그
        /// </summary>
        QEManager,
        /// <summary>
        /// Biometrics Enroll Manager
        /// </summary>
        BEManager,
    }

    public class LogManager
    {

        file_IO.FileManager fileManager = new file_IO.FileManager();

        string m_filePath;

        int m_logLevel;

        public LogManager() : this(LogType.Manager, Global.StartupPath) { }
        public LogManager(LogType type) : this(type, Global.StartupPath) { }
        //public LogManager(string fullPath)
        //{
        //    m_filePath = fullPath;
        //}

        public LogManager(LogType type, string path)
        {
            //Directory.CreateDirectory(string.Format("{0}\\config", Global.StartupPath));

            //if (string.IsNullOrEmpty(path))
            //    path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            //if (!Directory.Exists(path))
            //{
            //    Directory.CreateDirectory(path);
            //}
            //if (!Directory.Exists(string.Format("{0}\\log", path)))
            //{
            //    Directory.CreateDirectory(string.Format("{0}\\log", path));
            //}

            //DirectorySecurity securityRules = new DirectorySecurity();
            //securityRules.AddAccessRule(new FileSystemAccessRule("Everyone", FileSystemRights.Read, AccessControlType.Allow));
            //securityRules.AddAccessRule(new FileSystemAccessRule("Everyone", FileSystemRights.FullControl, AccessControlType.Allow));

            //if (!Directory.Exists(path))
            //{
            //    DirectoryInfo di = Directory.CreateDirectory(path, securityRules);
            //}
            //if (!Directory.Exists(string.Format("{0}\\log", path)))
            //{
            //    Directory.CreateDirectory(string.Format("{0}\\log", path), securityRules);
            //}

            //path = @"C:\test";
            //DirectorySecurity ds = Directory.GetAccessControl(path);
            //ds.AddAccessRule(new FileSystemAccessRule("Everyone", FileSystemRights.FullControl, AccessControlType.Allow));
            //Directory.SetAccessControl(path, ds);

            if (string.IsNullOrEmpty(path))
            {
                path = @"C:\";
            }

            switch (type)
            {
                case LogType.Manager:
                    m_filePath = string.Format(@"{0}\log\UNIS_RManager_{1}.log", path, DateTime.Now.ToString("yyyy-MM-dd"));
                    break;
                case LogType.Database:
                    m_filePath = string.Format(@"{0}\log\UNIS_RManager(DB)_{1}.log", path, DateTime.Now.ToString("yyyy-MM-dd"));
                    break;
                case LogType.Socket:
                    m_filePath = string.Format(@"{0}\log\UNIS_RManager(socket)_{1}.log", path, DateTime.Now.ToString("yyyy-MM-dd"));
                    break;
                case LogType.QEManager:
                    m_filePath = string.Format(@"{0}\log\QEManager_{1}.log", path, DateTime.Now.ToString("yyyy-MM-dd"));
                    break;
                case LogType.BEManager:
                    m_filePath = string.Format(@"{0}\log\BEManager_{1}.log", path, DateTime.Now.ToString("yyyy-MM-dd"));
                    break;
                default:
                    m_filePath = string.Format(@"{0}\log\UNIS_RManager_{1}.log", path, DateTime.Now.ToString("yyyy-MM-dd"));
                    break;
            }
        }

        public void Debug(string str)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            if (SystemConfig.RemoteConfig.General.LogLevel.ToUpper() != "DEBUG") return;

            string msg = string.Format("{0} [DEBUG ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), str);
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

        public void Info(string str)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            if (SystemConfig.RemoteConfig.General.LogLevel.ToUpper() != "INFO" && SystemConfig.RemoteConfig.General.LogLevel.ToUpper() != "DEBUG") return;

            string msg = string.Format("{0} [INFO ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), str);
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

        public void Info(Exception ex)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            if (SystemConfig.RemoteConfig.General.LogLevel.ToUpper() != "INFO" && SystemConfig.RemoteConfig.General.LogLevel.ToUpper() != "DEBUG") return;

            string strEx = Common.ExtractExceptionMsg(ex);
            string msg = string.Format("{0} [INFO ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), strEx);
            Info(msg);
        }

        public void Error(string str)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            
            string msg = string.Format("{0} [ERROR ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), str);
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

        public void Error(Exception ex)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            
            string strEx = Common.ExtractExceptionMsg(ex);
            string msg = string.Format("{0} [ERROR ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), strEx);
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

        public void Error(string str, StackTrace st)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            
            string msg = string.Format("{0} [ERROR ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), str);

            int nTrace = 0;
            StringBuilder sb = new StringBuilder();
            foreach (var frame in st.GetFrames())
            {
                sb.Append(string.Format("-> FileName:{0}, Method:{1}, Line:{2}", frame.GetFileName(), frame.GetMethod(), frame.GetFileLineNumber()));
                sb.Append(Environment.NewLine);

                if (nTrace > 5)
                    break;
                nTrace++;
            }
            msg += Environment.NewLine;
            msg += sb.ToString();
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

        public void Error(Exception ex, StackTrace st)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;
            
            string strEx = Common.ExtractExceptionMsg(ex);
            string msg = string.Format("{0} [ERROR ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), strEx);

            int nTrace = 0;
            StringBuilder sb = new StringBuilder();
            foreach (var frame in st.GetFrames())
            {
                sb.Append(string.Format("-> FileName:{0}, Method:{1}, Line:{2}", frame.GetFileName(), frame.GetMethod(), frame.GetFileLineNumber()));
                sb.Append(Environment.NewLine);
                if (nTrace > 5)
                    break;
                nTrace++;
            }
            msg += Environment.NewLine;
            msg += sb.ToString();
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

        public void Error(string title, Exception ex, StackTrace st)
        {
            if (SystemConfig.RemoteConfig == null || SystemConfig.RemoteConfig.General.LogLevel == null) return;

            string strEx = Common.ExtractExceptionMsg(ex);
            string msg = string.Format("{0} [ERROR ] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), strEx);

            int nTrace = 0;
            StringBuilder sb = new StringBuilder();
            sb.Append(title);
            sb.Append(Environment.NewLine);
            foreach (var frame in st.GetFrames())
            {
                sb.Append(string.Format("-> FileName:{0}, Method:{1}, Line:{2}", frame.GetFileName(), frame.GetMethod(), frame.GetFileLineNumber()));
                sb.Append(Environment.NewLine);
                if (nTrace > 5)
                    break;
                nTrace++;
            }
            msg += Environment.NewLine;
            msg += sb.ToString();
            fileManager.WriteLIne(m_filePath, msg, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.Write);
        }

    }
}
