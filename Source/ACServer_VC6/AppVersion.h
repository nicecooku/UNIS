#ifndef APPLICATION_VERSION_H_HEADER
#define APPLICATION_VERSION_H_HEADER

// 프로그램 버전 셋팅(커스터마이징시 이곳에 사이트 정보를 입력)
// 최대 SIZE_APP_VERSION(64 byte) 임
#ifdef _SHOPRITE_ACCESS
	#define DEF_APP_VERSION		"Shoprite_Access v3.2.9.2"
#else
	#define DEF_APP_VERSION		"Standard v3.8.0.2"
#endif	

#endif