// ConvertString.cpp : implementation file
//

#include "stdafx.h"
#include "ConvertString.h"


int UTF8toASCII(
    char                *arg_AsciiString,
    int                 arg_MaxAsciiStringSize,
    BYTE				*arg_Utf8String)
{
    int rc = 0;

    // Returns the required size of the intermediate buffer.
    if (arg_AsciiString == NULL) 
	{
        return MultiByteToWideChar(CP_UTF8, 0, (char*)arg_Utf8String, -1, NULL, 0);
    }

    // wide characters take twice the space of ACSII char
    WCHAR *p = new WCHAR [arg_MaxAsciiStringSize];
    if (!p)
        return 0;
    
    // Performs the conversion from UTF-8 to wchar
    if (MultiByteToWideChar(CP_UTF8, 0, (char*)arg_Utf8String, -1, p, arg_MaxAsciiStringSize))
    {
        // Performs the conversion from wchar to ascii
        rc = WideCharToMultiByte(CP_ACP, 0, p, -1, arg_AsciiString, arg_MaxAsciiStringSize, NULL, NULL);
    };
    
    delete[] p;
    return rc;
}

int ASCIItoUTF8(
	BYTE			*arg_Utf8String,
    int             arg_MaxUtf8StringSize,
    const char      *arg_AsciiString)
{
    int rc = 0;

    // Returns the required size of the intermediate buffer.
    if (arg_Utf8String == NULL) 
    {
        int cchWStr = MultiByteToWideChar(CP_ACP, 0, arg_AsciiString, -1, NULL, 0);
        if (!cchWStr)
            return 0;

        WCHAR *p = new WCHAR[cchWStr];
        if (!p)
            return 0;

        if (MultiByteToWideChar(CP_ACP, 0, arg_AsciiString, -1, p, cchWStr))
        {
            // Performs the conversion from wchar to UTF-8.
            rc = WideCharToMultiByte(CP_UTF8, 0, p, -1, NULL, 0, NULL, NULL);
        }

        delete[] p;
        return rc;
    }
    
    WCHAR *p = new WCHAR[arg_MaxUtf8StringSize];
    if (!p)
        return 0;

    // Performs the conversion from ascii to wchar
    if (MultiByteToWideChar(CP_ACP, 0, arg_AsciiString, -1, p, arg_MaxUtf8StringSize))
    {
        // Performs the conversion from wchar to UTF-8.
        rc = WideCharToMultiByte(CP_UTF8, 0, p, -1, (char*) arg_Utf8String, arg_MaxUtf8StringSize, NULL, NULL);
    }

    delete[] p;
    return rc;

}

int UTF8toWSTR(
    LPWSTR			arg_WString,
    int				arg_MaxWStringSize,
    BYTE			*arg_Utf8String)
{
    // Returns the required size of the intermediate buffer.


    if (arg_WString == NULL) 
        return 2 * MultiByteToWideChar(CP_UTF8, 0, (char*)arg_Utf8String, -1, NULL, 0);

    // Performs the conversion from UTF-8 to wchar
    return MultiByteToWideChar(CP_UTF8, 0, (char*)arg_Utf8String, -1, arg_WString, arg_MaxWStringSize/2);
}

int WSTRtoUTF8(
    BYTE			*arg_Utf8String,
    int             arg_MaxUtf8StringSize,
    const LPWSTR    arg_WString)
{
    int rc = 0;
    // Returns the required size of the intermediate buffer.
    if (arg_Utf8String == NULL) 
        return WideCharToMultiByte(CP_UTF8, 0, arg_WString, -1, NULL, 0, NULL, NULL);
    else
        return WideCharToMultiByte(CP_UTF8, 0, arg_WString, -1, (LPSTR)arg_Utf8String, arg_MaxUtf8StringSize, NULL, NULL);
}


bool ConvertItemToString(char* sItem, char *strItem, long strLen)
{
	// " + string + " ==> ""마크 제거
	if(strLen > 2) 
	{
		memcpy(sItem, &strItem[1], strLen-2);
		sItem[strLen-2] = 0x00;
	}
	else // ""
	{
		sItem[0] = 0x00;
	}
	return true;
}

long GetOneItemString(BYTE* pDest, BYTE* pSour, long lenSour, BYTE chMark)
{
	long sIdx = 0;
	long dIdx = 0;

	while(dIdx < lenSour)
	{
		if(pSour[sIdx] == chMark) // 구분자
		{
			break;
		}
		else
		{
			pDest[dIdx++] = pSour[sIdx++];
		}
	}
	return dIdx;
}

