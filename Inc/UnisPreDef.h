#ifndef _UNIS_PREDEF_H_
#define _UNIS_PREDEF_H_

typedef struct AuthorityItem
{
	// Mgr Config
	long	setServer;
	long	setLocal;
	long	regAuth;
	long	regInfo;
	// Mgr Access
	long	mgrTerminal;
	long	regEmploye;
	long	modEmploye;
	long	outEmploye;
	long	regVisitor;
	long	outVisitor;
	// Mgr Control
	long	regControl;
	long	setControl;
	// Mgr Work
	long	regMoney;
	long	regWork;
	long	setWork;
	long	modWork;
	long	outWork;
	// Mgr Meal
	long	regMeal;
	long	setMeal;
	long	modMeal;
	long	outMeal;
	// Mgr Database
	long	delEmploye;
	long	delVisitor;
	long	delWork;
	long	delMeal;
	long	dataBackup;
	long	dataTrans;
	// Mgr Scope
	long	mgrScope; // 0:부서, 1:사업장, 2:전체
}AUTHORITYITEM;


inline CString Val2Str(long val, BYTE cipher)
{
	char fmt[10];
	sprintf(fmt, "%%0%dd", cipher);
	CString str;
	str.Format(fmt, val);
	return str;
};

#endif // _UNIS_PREDEF_H_