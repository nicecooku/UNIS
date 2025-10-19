#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapFunc.h"

#include "../Common/UCMultiLang/UCMultiLang.h"

POINT MakePoint(LONG lParam)
{
	POINT pt;
	pt.x = (short)LOWORD(lParam);
	pt.y = (short)HIWORD(lParam);
	
	return pt;
}

void DrawSelectMark(CDC* pDC, MapItemSt* pMapItem)
{
	if(pMapItem == NULL) return;

	RECT	rc, rcItem;

	rcItem.left = pMapItem->rc.left;
	rcItem.top = pMapItem->rc.top;
	rcItem.right = pMapItem->rc.right;
	rcItem.bottom = pMapItem->rc.bottom;

	CBrush	selectBrush;
	selectBrush.CreateSolidBrush(RGB(255, 0, 0));

	GetFocusMarkRectAtPoint(&rc, rcItem.left, rcItem.top);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, (rcItem.left+rcItem.right)/2, rcItem.top);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, rcItem.right, rcItem.top);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, rcItem.left, (rcItem.top+rcItem.bottom)/2);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, rcItem.right, (rcItem.top+rcItem.bottom)/2);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, rcItem.left, rcItem.bottom);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, (rcItem.left+rcItem.right)/2, rcItem.bottom);
	pDC->FillRect(&rc, &selectBrush);
	GetFocusMarkRectAtPoint(&rc, rcItem.right, rcItem.bottom);
	pDC->FillRect(&rc, &selectBrush);

	selectBrush.DeleteObject();
}

void GetFocusMarkRectAtPoint(RECT *pRC, int x, int y)
{
	pRC->left = x - SELECTMARKSIZE;
	pRC->top = y - SELECTMARKSIZE;
	pRC->right = x + SELECTMARKSIZE;
	pRC->bottom = y + SELECTMARKSIZE;
}

MapItemSt* GetMapItemInPoint(CPtrList& itemList, POINT pt)
{
	MapItemSt	*pItem = NULL;
	POSITION	pos;

	for(pos=itemList.GetHeadPosition(); pos != NULL; )
	{
		pItem = (MapItemSt*)itemList.GetAt(pos);
		if(PtInRect(&pItem->rc, pt)) break;
		itemList.GetNext(pos);
	}
	if(pos == NULL) return NULL;
	else return pItem;
}

void DrawFocusSelectItem(CDC *pDC, MapItemSt* pSelectItem, int diffX, int diffY)
{
	CRect	rc;

	rc = pSelectItem->rc;
	rc.left += diffX; rc.right += diffX;
	rc.top += diffY; rc.bottom += diffY;
	pDC->DrawFocusRect(&rc);
}

void MoveSelectItemPositon(MapItemSt* pSelectItem, int diffX, int diffY)
{
	pSelectItem->rc.left += diffX;
	pSelectItem->rc.top += diffY;
	pSelectItem->rc.right += diffX;
	pSelectItem->rc.bottom += diffY;
}

BYTE GetCursorPosOnSelect(MapItemSt* pSelectItem, POINT pt)
{
	if(pSelectItem == NULL) return(POS_OutSide);
	else
	{
		if(PtInRect(&pSelectItem->rc, pt)) return(POS_InSide);
		else return(POS_OutSide);
	}
}

void DrawTransBitmap(CDC* pDC, CBitmap& bmp, RECT rc, COLORREF color, bool resize)
{
	int sw, sh, dw, dh;

	CSize sz = bmp.GetBitmapDimension();

	sw = sz.cx;
	sh = sz.cy;
	dw = rc.right - rc.left;
	dh = rc.bottom - rc.top;

	if(resize == false)
	{
		if(sw < dw) dw = sw;
		else sw = dw;
		
		if(sh < dh) dh = sw;
		else sh = dh;
	}

	HDC memDC = CreateCompatibleDC(pDC->m_hDC);
	SelectObject(memDC, bmp);
	TransparentBlt(pDC->m_hDC, rc.left, rc.top, dw, dh, memDC, 0, 0, sw, sh, color);
	DeleteDC(memDC);
}

long GetDrawingMapIcon(CPtrList& itemList)
{
	long nMapIcon = MAP_ICON_NORMAL;

	MapItemSt	*pItem=NULL;
	POSITION	pos;
	for(pos=itemList.GetHeadPosition(); pos != NULL; )
	{
		pItem = (MapItemSt*)itemList.GetAt(pos);
		switch(pItem->mode)
		{
			// Normal
			case LED_MODE_CONNECT :		// 연결
			case LED_MODE_OPEN :		// 열림
			case LED_MODE_CLOSE	:		// 닫힘
				nMapIcon = max(nMapIcon, MAP_ICON_NORMAL);
				break;
			// Wornning
			case LED_MODE_TLOCK	:		// 잠김
			case LED_MODE_SHUTDOWN:		// 폐쇄
			case LED_MODE_UNLOCK :		// 해정
			case LED_MODE_CHECK :		// 신호
				nMapIcon = max(nMapIcon, MAP_ICON_WORN);
				break;
			// Error
			case LED_MODE_DISCONNECT :	// 단절
			case LED_MODE_NOTCLOSE :	// 방치
			case LED_MODE_DOORPICK :	// 침입
			case LED_MODE_LOCKERROR :	// 장애
			case LED_MODE_COVER :		// 분리
			case LED_MODE_FIRE :		// 화재
			case LED_MODE_PANIC :		// 패닉
			case LED_MODE_CRISIS :		// 비상
			default :
				nMapIcon = max(nMapIcon, MAP_ICON_ERROR);
				break;
		}
		itemList.GetNext(pos);
	}
	return nMapIcon;
}

MapItemSt* FindItemInList(long id, CPtrList& itemList)
{
	MapItemSt	*pItem=NULL;
	POSITION	pos;
	for(pos=itemList.GetHeadPosition(); pos != NULL; )
	{
		pItem = (MapItemSt*)itemList.GetAt(pos);
		if(id == pItem->itemID) break;

		itemList.GetNext(pos);
	}
	if(pos == NULL) return NULL;
	else return pItem;
}

MapItemSt* FindItemInList(LPCSTR code, CPtrList& itemList)
{
	MapItemSt	*pItem=NULL;
	POSITION	pos;
	for(pos=itemList.GetHeadPosition(); pos != NULL; )
	{
		pItem = (MapItemSt*)itemList.GetAt(pos);
		if(!strcmp(code, pItem->itemCode)) break;

		itemList.GetNext(pos);
	}
	if(pos == NULL) return NULL;
	else return pItem;
}

int GetMapEventString(long logClass, long logDetail, CString& strClass, CString& strDetail, CString strSource)
{
	int nIcon = ALARM_CLASS_UNKNOWN;
	strClass = strDetail = _T("");
	ALARM_DATA data;
	ParsingACUAlarmString(strSource, &data);
	
	switch (logClass)
	{
		case 1: // 단말기 상태
			strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS1); nIcon = ALARM_CLASS_TERMINAL; 
			break;
		case 2: // 출입문 상태
			strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS2); nIcon = ALARM_CLASS_DOOR; 
			break;
		case 3: // 사용자 조작
			strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3); nIcon = ALARM_CLASS_USER; 
			break;
		case 4: // 비상 
		{
			strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS4); 
			switch(logDetail)
			{
				case 39: nIcon = ALARM_CLASS_BURFLAR; break;
				case 41: nIcon = ALARM_CLASS_FIRE; break;
				case 42: nIcon = ALARM_CLASS_FIRE; break;
				case 43: nIcon = ALARM_CLASS_PANIC; break;
				case 44: nIcon = ALARM_CLASS_PANIC; break;
				case 48: nIcon = ALARM_CLASS_PANIC; break;
			}
			break;
		}
		case 5: // 외부 신호
			strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS5); 
			nIcon = ALARM_CLASS_GENERAL; 
			break;
		case 6: // 피플카운트 센서 이상
			strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS6); 
			nIcon = ALARM_CLASS_GENERAL; 
			break;
		case 100: // ACU Alarm 이벤트 // Medical Alarm 
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_MEDICAL; break;
		case 110: // ACU Alarm 이벤트 // Fire Alarm
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_FIRE; break;
		case 120: // ACU Alarm 이벤트 // Panic Alarm
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_PANIC; break;
		case 130: // ACU Alarm 이벤트 // Burglar Alarm
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_BURFLAR; break;
		case 140: // ACU Alarm 이벤트 // General Alarm
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_GENERAL; break;
		case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_NONBURGLARY; break;
		case 200: // ACU Alarm 이벤트 // Fire Supervisory
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_FIRE_SUPER; break;
		case 300: // ACU Alarm 이벤트 // System Trouble
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_SYSTEM_TROUBLE; break;
		case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_SOUNDER_TROUBLE; break;
		case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_PERIPHERAL_TROUBLE; break;
		case 350: // ACU Alarm 이벤트 // Communication Troubles
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_COMMUNICAION_TROUBLE; break;
		case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_PROTECTION_TROUBLE; break;
		case 380: // ACU Alarm 이벤트 // Sensor Trouble
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_SENSOR_TROUBLE; break;
		case 400: // ACU Alarm 이벤트 // Open/Close
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_OPEN_CLOSE; break;
		case 410: // ACU Alarm 이벤트 // Remote Access
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_REMOTE_ACCESS; break;
		case 420: // ACU Alarm 이벤트 // Access Control
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_ACCESS_CONTROL; break;
		case 500: // ACU Alarm 이벤트 // System Disable
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_SYSTEM_DISABLE; break;
		case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_SOUNDER_DISABLE; break;
		case 530: // ACU Alarm 이벤트 // System Peripheral Disable
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_PERIPHERAL_DISABLE; break;
		case 550: // ACU Alarm 이벤트 // Communication Disable
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_COMMUNICATION_DISABLE; break;
		case 570: // ACU Alarm 이벤트 // Bypass
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_BYPASS; break;
		case 600: // ACU Alarm 이벤트 // Test/Misc.
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_TEST_MISC; break;
		case 700: // ACU Alarm 이벤트 // Expansion
			strClass = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logClass); nIcon = ALARM_CLASS_EXPANSION; break;
			break;
	}

	long SensorNo = 0;

	if(logClass == 6) 
	{
		SensorNo = LOBYTE(logDetail);
		logDetail = HIBYTE(logDetail);
	}


	switch (logDetail)
	{
		case 11: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL11); break;
		case 12: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL12); break;
		case 13: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL13); break;
		case 14: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL14); break;
		case 15: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL15); break;
		case 16: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL16); break;
		case 17: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL17); break;
		case 21: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL21); break;
		case 22: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL22); break;
		case 23: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL23); break;
		case 24: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL24); break;
		case 25: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL25); break;
		case 26: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL26); break;
		case 27: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL27); break;
		case 28: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL28); break;
		case 29: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL29); break;
		case 31: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL31); break;
		case 32: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL32); break;
		case 33: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL33); break;
		case 34: strDetail = theApp.multiLang->GetTextItem(TDS_ARM); break;
		case 35: strDetail = theApp.multiLang->GetTextItem(TDS_DISARM); break;
		case 39: strDetail = theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT); break;
		case 41: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL41); break;
		case 42: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL42); break;
		case 43: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL43); break;
		case 44: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL44); break;
		case 45: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL45); break;
		case 46: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL46); break;
		case 48: strDetail = theApp.multiLang->GetTextItem(TDS_DURESS_FINGER); break;
		case 49: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL49); break;
		case 51: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL51); break;
		case 52: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL52); break;
		case 53: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL53); break;
		case 54: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL54); break;
		case 55: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL55); break;
		case 56: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL56); break;
		case 57: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL57); break;
		case 58: strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL58); break;
		case 70: strDetail = theApp.multiLang->GetTextItem(TDS_COUNTER_ERROR); break;
		case 71: strDetail = theApp.multiLang->GetTextItem(TDS_COUNTER_RECOVERY); break;
		case 401: // open/close by user
		case 403: // open/close by auto
		case 407: // open/close by remote
		case 409: // open/close by keyswitch
			if(data.Qualifier == 1) strDetail.Format("%s %s",theApp.multiLang->GetTextItem(TDS_OPEN), theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail));
			else if(data.Qualifier == 3) strDetail.Format("%s %s",theApp.multiLang->GetTextItem(TDS_CLOSE), theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail));
			else strDetail.Format("%s %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail));
			break;
		default : strDetail = theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL00); break;
	}

	if(logDetail >= 100 && logDetail < 800)
	{
		switch(logDetail) 
		{
			case 401: // open/close by user
			case 403: // open/close by auto
			case 407: // open/close by remote
			case 409: // open/close by keyswitch
				break;
			default:
				strDetail = theApp.multiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail);
		}
		
	}

	return nIcon;
}

void GetMapEventCode(LPCSTR strClass, LPCSTR strDetail, long& codeClass, long& codeDetail)
{
	if(!strcmp(strClass, theApp.multiLang->GetTextItem(TDC_TLOG_CLASS1)))
	{
		codeClass = 1;
		if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL11))) codeDetail = 11;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL12))) codeDetail = 12;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL13))) codeDetail = 13;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL14))) codeDetail = 14;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL15))) codeDetail = 15;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL16))) codeDetail = 16;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL17))) codeDetail = 17;
		else codeDetail = 0;
	}
	else if(!strcmp(strClass, theApp.multiLang->GetTextItem(TDC_TLOG_CLASS2)))
	{
		codeClass = 2;
		if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL21))) codeDetail = 21;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL22))) codeDetail = 22;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL23))) codeDetail = 23;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL24))) codeDetail = 24;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL25))) codeDetail = 25;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL26))) codeDetail = 26;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL27))) codeDetail = 27;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL28))) codeDetail = 28;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL29))) codeDetail = 29;
		else codeDetail = 0;
	}
	else if(!strcmp(strClass, theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3)))
	{
		codeClass = 3;
		if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL31))) codeDetail = 31;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL32))) codeDetail = 32;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL33))) codeDetail = 33;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT))) codeDetail = 39;
		else codeDetail = 0;
	}
	else if(!strcmp(strClass, theApp.multiLang->GetTextItem(TDC_TLOG_CLASS4)))
	{
		codeClass = 4;
		if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL41))) codeDetail = 41;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL42))) codeDetail = 42;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL43))) codeDetail = 43;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL44))) codeDetail = 44;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL45))) codeDetail = 45;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL46))) codeDetail = 46;
		else codeDetail = 0;
	}
	else if(!strcmp(strClass, theApp.multiLang->GetTextItem(TDC_TLOG_CLASS5)))
	{
		codeClass = 5;
		if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL51))) codeDetail = 51;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL52))) codeDetail = 52;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL53))) codeDetail = 53;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL54))) codeDetail = 54;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL55))) codeDetail = 55;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL56))) codeDetail = 56;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL57))) codeDetail = 57;
		else if(!strcmp(strDetail, theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL58))) codeDetail = 58;
		else codeDetail = 0;
	}
	else
	{
		codeClass = 0;
		codeDetail = 0;
	}
}

