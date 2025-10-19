using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VideoOS.Platform.Client;

namespace XProtect_AdminPlugin.Client
{
    public class XProtect_AdminPluginWorkSpaceViewItemManager : ViewItemManager
    {
        public XProtect_AdminPluginWorkSpaceViewItemManager()
            : base("XProtect_AdminPluginWorkSpaceViewItemManager")
        {
        }

        public override ViewItemUserControl GenerateViewItemUserControl()
        {
            return new XProtect_AdminPluginWorkSpaceViewItemUserControl();
        }

        public override PropertiesUserControl GeneratePropertiesUserControl()
        {
            return new PropertiesUserControl(); //no special properties
        }

    }
}
