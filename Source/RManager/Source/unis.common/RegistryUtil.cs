using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.common
{
    public class RegistryUtil
    {
        string m_keyName;

        public RegistryUtil(string keyName)
        {
            m_keyName = keyName;
        }

        //HKEY_LOCAL_MACHINE 레지스트리 정보 가져오기
        public string ReadRegistry(string str)
        {
            RegistryKey reg = Registry.CurrentUser;
            reg = reg.OpenSubKey(m_keyName, true);

            if (reg == null) return "";
            else return Convert.ToString(reg.GetValue(str));
        }



        //HKEY_LOCAL_MACHINE 레지스트레에 정보 쓰기
        public void WriteRegistry(string rKey, string rVal)
        {
            RegistryKey reg = Registry.CurrentUser;
            reg = reg.CreateSubKey(m_keyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
            reg.SetValue(rKey, rVal);
            reg.Close();
        }

    }
}
