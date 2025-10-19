using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VideoOS.Platform.AccessControl.Plugin;

namespace XProtect_AccesControl.Plugin
{
    internal class Util
    {
        public static string GetPropertyValue(IEnumerable<ACProperty> properties, string propertyKey, string defaultValue)
        {
            foreach (ACProperty property in properties)
            {
                if (property.Key == propertyKey)
                {
                    return property.Value;
                }
            }
            return defaultValue;
        }

        public static Guid IntToGuid(int value)
        {
            byte[] bytes = new byte[16];
            BitConverter.GetBytes(value).CopyTo(bytes, 0);
            return new Guid(bytes);
        }

        public static int GuidToInt(Guid value)
        {
            byte[] b = value.ToByteArray();
            int bint = BitConverter.ToInt32(b, 0);
            return bint;
        }
    }
}
