using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum LOG : int
    {
        //--------------Section-----------------//
        SECTION_MONITORING = 0,
        SECTION_TERMINAL = 1,
        SECTION_EMPLOYEE = 2,
        SECTION_VISITOR = 3,
        SECTION_BLACKLIST = 4,
        SECTION_ACCESS = 5,
        SECTION_LOCATION = 6,
        SECTION_TNA = 7,
        SECTION_MEAL = 8,
        SECTION_SYSTEM = 9,
        SECTION_LOG = 10,
        //SECTION_DATA = 11,
        SECTION_TERMINAL_CONTROL = 12,
        SECTION_MANAGEMENT = 13,
        SECTION_SETTING = 14,
        SECTION_ENVIRONMENT = 15,


        //---------------Detail----------------//
        DETAIL_INFOMATION = 0,
        // Terminal        
        DETAIL_FIRMWARE = 1,
        DETAIL_TERMINAL_OPTION = 2,
        DETAIL_MCP_OPTION = 3,
        DETAIL_ASSIGN_ADMIN = 4,
        DETAIL_USERFILE = 5,
        // Employee
        DETAIL_SEND_TERMINAL = 10,
        DETAIL_TERMINAL_USER,
        DETAIL_MOBILECARD,
        DETAIL_EXPORTUSER_USB,
        DETAIL_IMPORTUSER_FILE,
        DETAIL_ACCESSGROUP_CHANGE,
        DETAIL_SCHEDULE_CHANGE,
        DETAIL_MEALCODE_CHANGE,
        // Access 
        DETAIL_TIMEZONE = 20,
        DETAIL_ACCESSTIME,
        DETAIL_ACCESSAREA,
        DETAIL_ACCESSGROUP,
        // Location
        DETAIL_TERMINALPOSITION = 30,
        DETAIL_DRAWINGPOSITION,
        // TNA
        DETAIL_SHIFTCONFIG = 40,
        DETAIL_SET_SCHEDULE,
        DETAIL_APPLY_SCHEDULE,
        DETAIL_RATEOFPAY,
        DETAIL_SET_SPECIAL_SHIFT,        
        DETAIL_PROC_EMPLOYEE,
        DETAIL_PROC_SUMMARY,
        // Meal        
        DETAIL_MEAL_CODE1 = 50,
        DETAIL_MEAL_CODE2,
        DETAIL_SET_MEAL_COST,
        DETAIL_PROC_MEAL_MANUALLY,
        // SYSTEM
        DETAIL_CHANGE_MASTER_PWD = 60,
        DETAIL_SERVICE_MANAGER,
        // LOG
        DETAIL_ACCESS_LOG = 70,
        DETAIL_TERMINAL_AUDIT_LOG,
        DETAIL_ADMINLOGON_AUDIT_LOG,
        DETAIL_TERMINAL_EVENT_LOG,
        DETAIL_TEMP_RECORD,
        DETAIL_TERMINAL_COMMAND,
        DETAIL_CREATE_LOGFILE,
        DETAIL_MERGE_LOGFILE,
        DETAIL_IMPORTLOG_FILE,
        // Terminal Control
        DETAIL_RESET_EMERGENCY = 80,
        DETAIL_LOCKDOWN,
        DETAIL_REREASE_LOCKDOWN,
        DETAIL_OPEN,
        DETAIL_UNLOCK,// 해정
        DETAIL_LOCK,// 시정
        DETAIL_SEND_NOTICE,
        // Management
        DETAIL_COMPANY_BRANCH = 90,
        DETAIL_COMPANY_DEPARTMENT,
        DETAIL_COMPANY_TITLE,
        DETAIL_HOLIDAY,
        DETAIL_AUTHORITY,
        DETAIL_ANTIPASSBACK,
        // Setting
        DETAIL_SET_WIEGAND_FORMAT = 100,
        DETAIL_SET_CARD_LAYOUT,
        //DETAIL_ISSUE_SMARDCARD,
        DETAIL_SET_ACCESSGROUP_SHIFT,
        DETAIL_SET_MOBILECARD,
        DETAIL_SET_DVR_CONFIG,
        // Environment
        DETAIL_LOCAL_GENERAL = 110,
        DETAIL_LOCAL_CONNECT,
        DETAIL_LOCAL_ALARM,
        DETAIL_LOCAL_PICTURE,
        DETAIL_SERVER_GENERAL,
        DETAIL_SERVER_FINGERPRINT,
        DETAIL_SERVER_EMERGENCY,
        DETAIL_SERVER_NECESSARYCONTENTS,
        DETAIL_SERVER_MAIL,
        DETAIL_SERVER_PWD_SECURITY,
        DETAIL_SERVER_TNA,
        DETAIL_SERVER_OTHERMODULE,
        DETAIL_ELSE,


        //---------------Process----------------//
        PROC_READY = 0,
        PROC_SEARCH,
        PROC_INSERT,
        PROC_MODIFY,
        PROC_DELETE,
        PROC_SEND,
        PROC_APPLY,
        PROC_BLACKLIST,
        PROC_BLACKLIST_RELEASE,
        PROC_AUTODOWNLOAD,





    }
}
