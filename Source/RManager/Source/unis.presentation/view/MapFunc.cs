using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using unis.common;
using unis.datamodel;

namespace unis.presentation
{
    public class MapFunc
    {
        public int GetMapEventString(int logClass, int logDetail, ref string strClass, ref string strDetail, byte[] strSource, int srcLen)
        {
            int nIcon = Global.ALARM_CLASS_UNKNOWN;
            strClass = strDetail = "";
            Alarm_data data = new Alarm_data();
            Common.ParsingACUAlarmString(strSource, srcLen, data);

            switch (logClass)
            {
                case 1: // 단말기 상태
                    strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS1); nIcon = Global.ALARM_CLASS_TERMINAL;
                    break;
                case 2: // 출입문 상태
                    strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS2); nIcon = Global.ALARM_CLASS_DOOR;
                    break;
                case 3: // 사용자 조작
                    strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS3); nIcon = Global.ALARM_CLASS_USER;
                    break;
                case 4: // 비상 
                    {
                        strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS4);
                        switch (logDetail)
                        {
                            case 39: nIcon = Global.ALARM_CLASS_BURFLAR; break;
                            case 41: nIcon = Global.ALARM_CLASS_FIRE; break;
                            case 42: nIcon = Global.ALARM_CLASS_FIRE; break;
                            case 43: nIcon = Global.ALARM_CLASS_PANIC; break;
                            case 44: nIcon = Global.ALARM_CLASS_PANIC; break;
                            case 48: nIcon = Global.ALARM_CLASS_PANIC; break;
                        }
                        break;
                    }
                case 5: // 외부 신호
                    strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS5);
                    nIcon = Global.ALARM_CLASS_GENERAL;
                    break;
                case 6: // 피플카운트 센서 이상
                    strClass = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS6);
                    nIcon = Global.ALARM_CLASS_GENERAL;
                    break;
                case 100: // ACU Alarm 이벤트 // Medical Alarm 
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_MEDICAL; break;
                case 110: // ACU Alarm 이벤트 // Fire Alarm
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_FIRE; break;
                case 120: // ACU Alarm 이벤트 // Panic Alarm
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_PANIC; break;
                case 130: // ACU Alarm 이벤트 // Burglar Alarm
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_BURFLAR; break;
                case 140: // ACU Alarm 이벤트 // General Alarm
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_GENERAL; break;
                case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_NONBURGLARY; break;
                case 200: // ACU Alarm 이벤트 // Fire Supervisory
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_FIRE_SUPER; break;
                case 300: // ACU Alarm 이벤트 // System Trouble
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SYSTEM_TROUBLE; break;
                case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SOUNDER_TROUBLE; break;
                case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_PERIPHERAL_TROUBLE; break;
                case 350: // ACU Alarm 이벤트 // Communication Troubles
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_COMMUNICAION_TROUBLE; break;
                case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_PROTECTION_TROUBLE; break;
                case 380: // ACU Alarm 이벤트 // Sensor Trouble
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SENSOR_TROUBLE; break;
                case 400: // ACU Alarm 이벤트 // Open/Close
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_OPEN_CLOSE; break;
                case 411: // ACU Alarm 이벤트 // Remote Access
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_REMOTE_ACCESS; break;
                case 421: // ACU Alarm 이벤트 // Access Control
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_ACCESS_CONTROL; break;
                case 501: // ACU Alarm 이벤트 // System Disable
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SYSTEM_DISABLE; break;
                case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SOUNDER_DISABLE; break;
                case 531: // ACU Alarm 이벤트 // System Peripheral Disable
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_PERIPHERAL_DISABLE; break;
                case 551: // ACU Alarm 이벤트 // Communication Disable
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_COMMUNICATION_DISABLE; break;
                case 570: // ACU Alarm 이벤트 // Bypass
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_BYPASS; break;
                case 601: // ACU Alarm 이벤트 // Test/Misc.
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_TEST_MISC; break;
                case 621: // ACU Alarm 이벤트 // Event Log.
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_EVENT_LOG; break;
                case 630: // ACU Alarm 이벤트 // SCSEDULING.
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SCHEDULING; break;
                case 641: // ACU Alarm 이벤트 // Personnel Monitoring.
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_PERSONNEL_MONITORING; break;
                case 651: // ACU Alarm 이벤트 // Special Codes.
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_SPECIAL_CODES; break;
                case 654: // ACU Alarm 이벤트 // Miscellaneous.
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_MISCELLANEOUS; break;
                case 700: // ACU Alarm 이벤트 // Expansion
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_EXPANSION; break;
                case 999: // ACU Alarm 이벤트 // Expansion
                    strClass = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARMCLASS_{0}", logClass)); nIcon = Global.ALARM_CLASS_OTHER; break;
            }

            long SensorNo = 0;

            if (logClass == 6)
            {
                SensorNo = Common.LoByte(logDetail);
                logDetail = Common.HiByte(logDetail);
            }


            switch (logDetail)
            {
                case 11: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL11); break;
                case 12: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL12); break;
                case 13: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL13); break;
                case 14: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL14); break;
                case 15: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL15); break;
                case 16: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL16); break;
                case 17: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL17); break;
                case 21: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21); break;
                case 22: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22); break;
                case 23: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL23); break;
                case 24: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL24); break;
                case 25: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25); break;
                case 26: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26); break;
                case 27: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL27); break;
                case 28: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28); break;
                case 29: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL29); break;
                case 31: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL31); break;
                case 32: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL32); break;
                case 33: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL33); break;
                case 34: strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_ARM); break;
                case 35: strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_DISARM); break;
                case 39: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT); break;
                case 41: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL41); break;
                case 42: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL42); break;
                case 43: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL43); break;
                case 44: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL44); break;
                case 45: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL45); break;
                case 46: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL46); break;
                case 48: strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS); break;
                case 49: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL49); break;
                case 51: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL51); break;
                case 52: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL52); break;
                case 53: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL53); break;
                case 54: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL54); break;
                case 55: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL55); break;
                case 56: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL56); break;
                case 57: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL57); break;
                case 58: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL58); break;
                case 70: strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_ERROR); break;
                case 71: strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_RECOVERY); break;
                case 401: // open/close by user
                case 403: // open/close by auto
                case 407: // open/close by remote
                case 409: // open/close by keyswitch
                    if (data.Qualifier == 1)
                        strDetail = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_OPEN), MultiLanguage.GetText(string.Format("TDS_MCP040_ALARM_{0}", logDetail)));
                    else if (data.Qualifier == 3)
                        strDetail = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_CLOSE), MultiLanguage.GetText(string.Format("TDS_MCP040_ALARM_{0}", logDetail)));
                    else
                        strDetail = string.Format("{0} {1}", Global.NONE_DEFINED, MultiLanguage.GetText(string.Format("TDS_MCP040_ALARM_{0}", logDetail)));
                    break;
                default: strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL00); break;
            }

            if (logDetail >= 100 && logDetail < 800)
            {
                switch (logDetail)
                {
                    case 401: // open/close by user
                    case 403: // open/close by auto
                    case 407: // open/close by remote
                    case 409: // open/close by keyswitch
                        break;
                    default:
                        strDetail = MultiLanguage.GetText(string.Format("TDS_MCP040_ALARM_{0}", logDetail));
                        if (strDetail == "No Language")
                        {
                            strDetail += string.Format(" [TDS_MCP040_ALARM_{0}]", logDetail);
                        }
                        break;
                }

            }

            return nIcon;
        }

        public void GetMapEventCode(string strClass, string strDetail, ref int codeClass, ref int codeDetail)
        {
            if (strClass == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS1))
            {
                codeClass = 1;
                if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL11)) codeDetail = 11;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL12)) codeDetail = 12;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL13)) codeDetail = 13;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL14)) codeDetail = 14;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL15)) codeDetail = 15;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL16)) codeDetail = 16;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL17)) codeDetail = 17;
                else codeDetail = 0;
            }
            else if (strClass == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS2))
            {
                codeClass = 2;
                if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21)) codeDetail = 21;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22)) codeDetail = 22;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL23)) codeDetail = 23;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL24)) codeDetail = 24;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25)) codeDetail = 25;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26)) codeDetail = 26;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL27)) codeDetail = 27;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28)) codeDetail = 28;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL29)) codeDetail = 29;
                else codeDetail = 0;
            }
            else if (strClass == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS3))
            {
                codeClass = 3;
                if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL31)) codeDetail = 31;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL32)) codeDetail = 32;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL33)) codeDetail = 33;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)) codeDetail = 39;
                else codeDetail = 0;
            }
            else if (strClass == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS4))
            {
                codeClass = 4;
                if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL41)) codeDetail = 41;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL42)) codeDetail = 42;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL43)) codeDetail = 43;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL44)) codeDetail = 44;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL45)) codeDetail = 45;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL46)) codeDetail = 46;
                else codeDetail = 0;
            }
            else if (strClass == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_CLASS5))
            {
                codeClass = 5;
                if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL51)) codeDetail = 51;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL52)) codeDetail = 52;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL53)) codeDetail = 53;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL54)) codeDetail = 54;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL55)) codeDetail = 55;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL56)) codeDetail = 56;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL57)) codeDetail = 57;
                else if (strDetail == MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL58)) codeDetail = 58;
                else codeDetail = 0;
            }
            else
            {
                codeClass = 0;
                codeDetail = 0;
            }
        }
    }
}
