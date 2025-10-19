#if !defined(AFX_CONVERTSTRING_H__3A4EB5CE_3100_434E_93EE_36814A903509__INCLUDED_)
#define AFX_CONVERTSTRING_H__3A4EB5CE_3100_434E_93EE_36814A903509__INCLUDED_

int UTF8toASCII(
    char                *arg_AsciiString,
    int                 arg_MaxAsciiStringSize,
    BYTE				*arg_Utf8String);

int ASCIItoUTF8(
	BYTE			*arg_Utf8String,
    int             arg_MaxUtf8StringSize,
    const char      *arg_AsciiString);

int UTF8toWSTR(
    LPWSTR			arg_WString,
    int				arg_MaxWStringSize,
    BYTE			*arg_Utf8String);

int WSTRtoUTF8(
    BYTE			*arg_Utf8String,
    int             arg_MaxUtf8StringSize,
    const LPWSTR    arg_WString);

bool ConvertItemToString(char* sItem, char *strItem, long strLen);
long GetOneItemString(BYTE* pDest, BYTE* pSour, long lenSour, BYTE chMark);

#endif // !defined(AFX_CONVERTSTRING_H__3A4EB5CE_3100_434E_93EE_36814A903509__INCLUDED_)
