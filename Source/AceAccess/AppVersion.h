#ifndef APPLICATION_VERSION_H_HEADER
#define APPLICATION_VERSION_H_HEADER

// 제품 출시 버전(2자리 표시, 정식 출시시만 버전업함) <-- 예전 방식

/******************************************************************************************/
// 버전 관리 방법 by 이재우
// Product Version : major.minor.small changed. bugfix
// App Version : major.minor.small changed. bugfix (Resource의 Version을 사용한다.)
// 정식 릴리즈는 major 또는 minor 변경 시 한다.
/******************************************************************************************/

#define DEF_PRODUCT_VERSION		"UNIS Ver 3.4.0.0"

// 프로그램 버전 셋팅(커스터마이징시 이곳에 사이트 정보를 입력)
// 최대 SIZE_APP_VERSION(64 byte) 임

#ifdef _SHOPRITE_ACCESS
	#define DEF_APP_VERSION		"Shoprite_Access v3.2.9.2"
#else
	#define DEF_APP_VERSION		"Standard v3.6.0.0"
#endif

#endif