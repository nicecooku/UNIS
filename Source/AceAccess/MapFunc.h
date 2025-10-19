
#ifndef _MAP_FUNC_H_
#define _MAP_FUNC_H_

#define	MAPITEM_DRAWING		0
#define	MAPITEM_TERMINAL	1

#define MAPITEM_DRAWING_CX		40
#define MAPITEM_DRAWING_CY		30
#define MAPITEM_TERMINAL_CX		40
#define MAPITEM_TERMINAL_CY		30

#define MIN_ROUNDPIXEL			5
#define SELECTMARKSIZE			3
#define	MIN_MOVEDISTANCE		5

// Define Current JOB
#define JOB_Ready				0
#define JOB_SelectItem			1
#define JOB_AddRectItem			2
#define JOB_AddLineItem			4
#define JOB_MoveItem			5
#define JOB_SizingBoardRight		10
#define JOB_SizingBoardRightBottom	11
#define JOB_SizingBoardBottom		12
#define JOB_SizingChildLeft			13
#define JOB_SizingChildLeftTop		14
#define JOB_SizingChildTop			15
#define JOB_SizingChildRightTop		16
#define JOB_SizingChildRight		17
#define JOB_SizingChildRightBottom	18
#define JOB_SizingChildBottom		19
#define JOB_SizingChildLeftBottom	20

// Define Cursor Position
#define POS_OutSide					0   // Item OutSide
#define POS_InSide					1   // Item InSide
#define POS_MarkChildLeft			2	// Child Rect Mark Left
#define POS_MarkChildLeftTop		3	// Child Rect Mark LeftTop
#define POS_MarkChildTop			4	// Child Rect Mark Top
#define POS_MarkChildRightTop		5	// Child Rect Mark RightTop
#define POS_MarkChildRight			6	// Child Rect Mark Right
#define POS_MarkChildRightBottom	7	// Child Rect Mark RightBottom
#define POS_MarkChildBottom			8	// Child Rect Mark Bottom
#define POS_MarkChildLeftBottom		9	// Child Rect Mark LeftBottom

#define BIT_CONNECT		0
#define BIT_LOCK		1
#define BIT_DOOR		2
#define BIT_COVER		3
#define BIT_EXT1		4
#define BIT_EXT2		5
#define BIT_EXT3		6

struct StTerminalStatus
{
	BYTE	connect		:1; // Error 贸府
	BYTE	lock		:1; // Worn 贸府
	BYTE	door		:1; // Worn 贸府
	BYTE	cover		:1; // Error 贸府
	BYTE	ext1		:1; // Error 贸府(烹惑 拳犁皑瘤)
	BYTE    ext2		:1; // Worn 贸府(烹惑 焊救汲沥)
	BYTE    ext3		:1; // Worn 贸府(扁鸥)
	BYTE	dummy		:1;
};

struct MapItemSt
{
	BYTE	itemClass;				// 0:Drawing, 1:Terminal
	char	itemCode[SIZE_CODE4+1];	// Drawing ==> Code
	long	itemID;					// Terminal ==> ID
	BYTE	itemType;				// Terminal Type ==> 0:Access, 1:Work, 2:Meal, 3:School
	POINT	pt;						// Center Point
	RECT	rc;						// Item Poistion RECT
	int		mode;					// Sign Mode
};

POINT MakePoint(LONG lParam);
void DrawSelectMark(CDC* pDC, MapItemSt* pMapItem);
void GetFocusMarkRectAtPoint(RECT *pRC, int x, int y);
MapItemSt* GetMapItemInPoint(CPtrList& itemList, POINT pt);
void DrawFocusSelectItem(CDC *pDC, MapItemSt* pSelectItem, int diffX, int diffY);
void MoveSelectItemPositon(MapItemSt* pSelectItem, int diffX, int diffY);
BYTE GetCursorPosOnSelect(MapItemSt* pSelectItem, POINT pt);
void DrawTransBitmap(CDC* pDC, CBitmap& bmp, RECT rc, COLORREF color, bool resize=true);
MapItemSt* FindItemInList(long id, CPtrList& itemList);
MapItemSt* FindItemInList(LPCSTR code, CPtrList& itemList);
long GetDrawingMapIcon(CPtrList& itemList);
int GetMapEventString(long logClass, long logDetail, CString& strClass, CString& strDetail, CString strSource);
void GetMapEventCode(LPCSTR strClass, LPCSTR strDetail, long& codeClass, long& codeDetail);

#endif
