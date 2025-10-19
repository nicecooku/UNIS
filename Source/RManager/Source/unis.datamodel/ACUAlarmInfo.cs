using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections;

namespace unis.datamodel
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "2.0.50727.3038")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public class ACUAlarmInfo : ICloneable
    {
        /// AdemcoContactID.pdf 참조 할것. 이재우

        BitArray bit0;
        int value = 0;
        byte[] array = new byte[4];
        bool[] field = new bool[32];

        public ACUAlarmInfo()
        {
            //Array.Clear(array, 0, array.Length);
            bit0 = new BitArray(array);
            value = 0;
        }

        public bool Medical { get { return bit0.Get(0); } set { bit0.Set(0, value); } }
        public bool FireAlarms { get { return bit0.Get(1); } set { bit0.Set(1, value); } }
        public bool PanicAlarms { get { return bit0.Get(2); } set { bit0.Set(2, value); } }
        public bool BurglarAlarms { get { return bit0.Get(3); } set { bit0.Set(3, value); } }
        public bool GeneralAlarms { get { return bit0.Get(4); } set { bit0.Set(4, value); } }
        public bool HourNonBurglary { get { return bit0.Get(5); } set { bit0.Set(5, value); } }
        public bool FireSupervisory { get { return bit0.Get(6); } set { bit0.Set(6, value); } }
        public bool SystemTroubles { get { return bit0.Get(7); } set { bit0.Set(7, value); } }
        public bool SounderRelayTroubles { get { return bit0.Get(8); } set { bit0.Set(8, value); } }
        public bool SystemPeripheralTroubles { get { return bit0.Get(9); } set { bit0.Set(9, value); } }
        public bool CommunicationTroubles { get { return bit0.Get(10); } set { bit0.Set(10, value); } }
        public bool ProtectionLoop { get { return bit0.Get(11); } set { bit0.Set(11, value); } }
        public bool Sensor { get { return bit0.Get(12); } set { bit0.Set(12, value); } }
        public bool OpenClose { get { return bit0.Get(13); } set { bit0.Set(13, value); } }
        public bool RemoteAccess { get { return bit0.Get(14); } set { bit0.Set(14, value); } }
        public bool AccessControl { get { return bit0.Get(15); } set { bit0.Set(15, value); } }
        public bool SystemDisables { get { return bit0.Get(16); } set { bit0.Set(16, value); } }
        public bool SounderRelayDisables { get { return bit0.Get(17); } set { bit0.Set(17, value); } }
        public bool SystemPeripheralDisables { get { return bit0.Get(17); } set { bit0.Set(18, value); } }
        public bool CommunicationDisables { get { return bit0.Get(19); } set { bit0.Set(19, value); } }
        public bool Bypasses { get { return bit0.Get(20); } set { bit0.Set(20, value); } }
        public bool TestMisc { get { return bit0.Get(21); } set { bit0.Set(21, value); } }
        public bool EventLog { get { return bit0.Get(22); } set { bit0.Set(22, value); } }
        public bool Scheduling { get { return bit0.Get(23); } set { bit0.Set(23, value); } }
        public bool PersonnelMonitoring { get { return bit0.Get(24); } set { bit0.Set(24, value); } }
        public bool SpecialCodes { get { return bit0.Get(25); } set { bit0.Set(25, value); } }
        public bool Miscellaneous { get { return bit0.Get(26); } set { bit0.Set(26, value); } }
        public bool Expand { get { return bit0.Get(27); } set { bit0.Set(27, value); } }
        public bool Other { get { return bit0.Get(28); } set { bit0.Set(28, value); } }

        #region ICloneable Members
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        #endregion

        public void SetBits(int acuValue)
        {
            
            // int ---> byte[4] arrary
            Array.Clear(array, 0, array.Length);
            IntPtr tmp = (IntPtr)acuValue;
            Marshal.WriteIntPtr(array, 0, tmp);

            bit0 = new BitArray(array);

            Medical = bit0.Get(0);
            FireAlarms = bit0.Get(1);
            PanicAlarms = bit0.Get(2);
            BurglarAlarms = bit0.Get(3);
            GeneralAlarms = bit0.Get(4);
            HourNonBurglary = bit0.Get(5);
            FireSupervisory = bit0.Get(6);
            SystemTroubles = bit0.Get(7);

            SounderRelayTroubles = bit0.Get(8);
            SystemPeripheralTroubles = bit0.Get(9);
            CommunicationTroubles = bit0.Get(10);
            ProtectionLoop = bit0.Get(11);
            Sensor = bit0.Get(12);
            OpenClose = bit0.Get(13);
            RemoteAccess = bit0.Get(14);
            AccessControl = bit0.Get(15);

            SystemDisables = bit0.Get(16);
            SounderRelayDisables = bit0.Get(17);
            SystemPeripheralDisables = bit0.Get(18);
            CommunicationDisables = bit0.Get(19);
            Bypasses = bit0.Get(20);
            TestMisc = bit0.Get(21);
            EventLog = bit0.Get(22);
            Scheduling = bit0.Get(23);

            PersonnelMonitoring = bit0.Get(24);
            SpecialCodes = bit0.Get(25);
            Miscellaneous = bit0.Get(26);
            Expand = bit0.Get(27);
            Other = bit0.Get(28);

            value = acuValue;
        }

        public int GetValue()
        {

            byte[] array = new byte[4];
            int ret = 0;
            bit0.CopyTo(array, 0);
            ret = (int)BitConverter.ToInt32(array, 0); // byte[4] ---> int
            return ret;

            /*
            if (bit0 != null)
            {
                bit0.CopyTo(array, 0);
                ret = (int)BitConverter.ToInt32(array, 0); // byte[4] ---> int
            }
            else
            {
                bit0 = new BitArray(array);

                bit0.Set(0, Medical);
                bit0.Set(1, FireAlarms);
                bit0.Set(2, PanicAlarms);
                bit0.Set(3, BurglarAlarms);
                bit0.Set(4, GeneralAlarms);
                bit0.Set(5, HourNonBurglary);
                bit0.Set(6, FireSupervisory);
                bit0.Set(7, SystemTroubles);

                bit0.Set(8, SounderRelayTroubles);
                bit0.Set(9, SystemPeripheralTroubles);
                bit0.Set(10, CommunicationTroubles);
                bit0.Set(11, ProtectionLoop);
                bit0.Set(12, Sensor);
                bit0.Set(13, OpenClose);
                bit0.Set(14, RemoteAccess);
                bit0.Set(15, AccessControl);

                bit0.Set(16, SystemDisables);
                bit0.Set(17, SounderRelayDisables);
                bit0.Set(18, SystemPeripheralDisables);
                bit0.Set(19, CommunicationDisables);
                bit0.Set(20, Bypasses);
                bit0.Set(21, TestMisc);
                bit0.Set(22, EventLog);
                bit0.Set(23, Scheduling);

                bit0.Set(24, PersonnelMonitoring);
                bit0.Set(25, SpecialCodes);
                bit0.Set(26, Miscellaneous);
                bit0.Set(27, Other);

                bit0.CopyTo(array, 0);
                ret = (int)BitConverter.ToInt32(array, 0); // byte[4] ---> int
            }
            */
            value = ret;
            return ret;

        }
    }
}
