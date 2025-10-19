#include <NObject.hpp>

#ifndef N_CORE_HPP_INCLUDED
#define N_CORE_HPP_INCLUDED

#include <NTypes.hpp>
#include <NError.hpp>
#include <NMemory.hpp>
#include <NObject.hpp>
#include <NModule.hpp>
#include <NLibraryInfo.hpp>
#include <NTimeSpan.hpp>
#include <NDateTime.hpp>
namespace Neurotec
{
#include <NCore.h>
}

namespace Neurotec
{

class NAutoUnrefPointer
{
private:
	const void * ptr;

public:
	explicit NAutoUnrefPointer(const void * ptr = NULL)
		: ptr(ptr)
	{
	}

	NAutoUnrefPointer(NAutoUnrefPointer & value)
		: ptr(value.Release())
	{
	}

	~NAutoUnrefPointer()
	{
		Reset();
	}

	NAutoUnrefPointer & operator=(NAutoUnrefPointer & value)
	{
		Reset(value.Release());
		return (*this);
	}

	const void * Get() const
	{
		return ptr;
	}

	void * GetNC() const
	{
		return const_cast<void *>(ptr);
	}

	const void * Release()
	{
		const void * ptr = this->ptr;
		this->ptr = NULL;
		return ptr;
	}

	void Reset(const void * ptr = NULL);
};

#include <NNoDeprecate.h>
class N_CLASS(NCore)
{
public:
	struct CallbackParam
	{
		NInt refCount;
		N_CLASS(NObject) * pObject;
		void * pCallback;
		void * pParam;

		CallbackParam(N_CLASS(NObject) * pObject, void * pCallback, void * pParam)
			: refCount(0), pObject(pObject), pCallback(pCallback), pParam(pParam)
		{
		}

		operator size_t() const
		{
			return pCallback ? (size_t)pCallback ^ (size_t)pParam: (size_t)pObject;
		}

		bool operator==(const CallbackParam & other) const
		{
			return this->pObject == other.pObject && this->pCallback == other.pCallback && this->pParam == other.pParam;
		}
	};

private:
	static ::Neurotec::Threading::NMonitorType cppLock;
	static N_HASH_MAP<CallbackParam, CallbackParam *> cp2cppMap;
	static N_HASH_SET<CallbackParam *> cppSet;


	static NResult N_API OnErrorSuppressed(NResult error, HNError hError, void * pParam)
	{
		NResult result = N_OK;
		try
		{
			CallbackParam * p = reinterpret_cast<CallbackParam *>(pParam);
			::std::auto_ptr<N_CLASS(NException)> exception(N_CLASS(NException)::Get(error, hError));
			reinterpret_cast<ErrorSuppressedCallback>(p->pCallback)(exception.get(), p->pParam);
		}
		N_EXCEPTION_CATCH_AND_SET_LAST(result);
		return result;
	}

	static void RefPointerRaw(CallbackParam * pParam);
	static void UnrefPointerRaw(N_HASH_SET<CallbackParam *>::iterator i);
	static NResult N_API OnPointerRef(const void * ptr, void * pParam);
	static NResult N_API OnPointerUnref(const void * ptr, void * pParam);

	static NResult N_API OnPointerFree(void * ptr, void * pParam)
	{
		NResult result = N_OK;
		try
		{
			CallbackParam * p = reinterpret_cast<CallbackParam *>(pParam);
			reinterpret_cast<N_CLASS(NTypes)::PointerFreeProc>(p->pCallback)(ptr, p->pParam);
		}
		N_EXCEPTION_CATCH_AND_SET_LAST(result);
		return result;
	}

	static struct Initializer
	{
		Initializer()
		{
			NCheck(NCoreAddPointerRefCallback(OnPointerRef, NULL));
			NCheck(NCoreAddPointerUnrefCallback(OnPointerUnref, NULL));
		}

		~Initializer()
		{
			NCheck(NCoreRemovePointerRefCallback(OnPointerRef, NULL));
			NCheck(NCoreRemovePointerUnrefCallback(OnPointerUnref, NULL));
		}
	} initializer;

	N_CLASS(NCore)()
	{
	}

public:
	typedef void (* ErrorSuppressedCallback)(N_CLASS(NException) * pError, void * pParam);
	typedef void (* PointerCallback)(const void * ptr, void * pParam);

	N_DEPRECATED("method is deprecated, use N_NATIVE_MODULE_OF(NCore) instead")
	static void GetInfo(NLibraryInfo * pValue)
	{
		NCheck(NCoreGetInfo(pValue));
	}

	static void OnStart()
	{
		NCheck(NCoreOnStart());
	}

	static void OnThreadStart()
	{
		NCheck(NCoreOnThreadStart());
	}

	static void OnThreadExit()
	{
		NCheck(NCoreOnThreadExit());
	}

	static void OnExit(bool isProcessTermination)
	{
		NCheck(NCoreOnExitEx(isProcessTermination ? NTrue : NFalse));
	}

	template<typename T> static const void * RefPointer(N_CLASS(NObject) * pObject, T pCallback, void * pParam);

	static void RefPointer(const void * ptr);
	static void UnrefPointer(const void * ptr);
	static CallbackParam * GetCallbackParamFromPointer(const void * ptr);

	static void AddErrorSuppressedCallback(ErrorSuppressedCallback pCallback, void * pParam)
	{
		NAutoUnrefPointer p(RefPointer(NULL, pCallback, pParam));
		NCheck(NCoreAddErrorSuppressedCallback(OnErrorSuppressed, p.GetNC()));
	}

	static void RemoveErrorSuppressedCallback(ErrorSuppressedCallback pCallback, void * pParam)
	{
		NAutoUnrefPointer p(RefPointer(NULL, pCallback, pParam));
		NCheck(NCoreRemoveErrorSuppressedCallback(OnErrorSuppressed, p.GetNC()));
	}

	static void AddPointerRefCallback(PointerCallback pCallback, void * pParam)
	{
		NAutoUnrefPointer p(RefPointer(NULL, pCallback, pParam));
		NCheck(NCoreAddPointerRefCallback(OnPointerRef, p.GetNC()));
	}

	static void RemovePointerRefCallback(PointerCallback pCallback, void * pParam)
	{
		NAutoUnrefPointer p(RefPointer(NULL, pCallback, pParam));
		NCheck(NCoreRemovePointerRefCallback(OnPointerRef, p.GetNC()));
	}

	static void AddPointerUnrefCallback(PointerCallback pCallback, void * pParam)
	{
		NAutoUnrefPointer p(RefPointer(NULL, pCallback, pParam));
		NCheck(NCoreAddPointerUnrefCallback(OnPointerUnref, p.GetNC()));
	}

	static void RemovePointerUnrefCallback(PointerCallback pCallback, void * pParam)
	{
		NAutoUnrefPointer p(RefPointer(NULL, pCallback, pParam));
		NCheck(NCoreRemovePointerUnrefCallback(OnPointerUnref, p.GetNC()));
	}

	N_DECLARE_MODULE_CLASS(NCore)

	friend class N_CLASS(NValue);
	friend class N_CLASS(NArray);
	friend class IO::N_CLASS(NBuffer);
};
#include <NReDeprecate.h>

inline void NAutoUnrefPointer::Reset(const void * ptr)
{
	if (ptr != this->ptr)
	{
		if (this->ptr != NULL)
		{
			N_CLASS(NCore)::UnrefPointer(this->ptr);
		}
		this->ptr = ptr;
	}
}

} // namespace Neurotec

#ifdef N_NEED_HASH
	N_HASH_NAMESPACE_BEGIN
		template<> struct hash< ::Neurotec::N_CLASS(NCore)::CallbackParam>
		{
			size_t operator()(::Neurotec::N_CLASS(NCore)::CallbackParam const & k) const
			{
				return (size_t)k;
			}
		};
	N_HASH_NAMESPACE_END
#endif

namespace Neurotec
{

inline void N_CLASS(NCore)::RefPointerRaw(CallbackParam * pParam)
{
	if (pParam->refCount == N_INT_MAX) NThrowInvalidOperationException(N_T("Can not increment reference count of callback param as it has already maximal possible value"));
	pParam->refCount++;
}

inline void N_CLASS(NCore)::UnrefPointerRaw(N_HASH_SET<CallbackParam *>::iterator i)
{
	if ((*i)->refCount == 0) NThrowInvalidOperationException(N_T("Can not decrement reference count of callback param as it already zero"));
	if (!--(*i)->refCount)
	{
		CallbackParam * pParam = *i;
		cp2cppMap.erase(*pParam);
		cppSet.erase(i);
		delete pParam;
	}
}

inline NResult N_API N_CLASS(NCore)::OnPointerRef(const void * ptr, void * pParam)
{
	NResult result = N_OK;
	try
	{
		if (!pParam)
		{
			::Neurotec::Threading::NMonitorLockerType cppLocker(N_MONITOR_LOCKER_ARGS(cppLock));
			CallbackParam * pParam = reinterpret_cast<CallbackParam *>(const_cast<void *>(ptr));
			N_HASH_SET<CallbackParam *>::iterator i = cppSet.find(pParam);
			if (i != cppSet.end())
			{
				RefPointerRaw(pParam);
			}
		}
		else
		{
			CallbackParam * p = reinterpret_cast<CallbackParam *>(pParam);
			reinterpret_cast<PointerCallback>(p->pCallback)(ptr, p->pParam);
		}
	}
	N_EXCEPTION_CATCH_AND_SET_LAST(result);
	return result;
}

inline NResult N_API N_CLASS(NCore)::OnPointerUnref(const void * ptr, void * pParam)
{
	NResult result = N_OK;
	try
	{
		if (!pParam)
		{
			::Neurotec::Threading::NMonitorLockerType cppLocker(N_MONITOR_LOCKER_ARGS(cppLock));
			CallbackParam * pParam = reinterpret_cast<CallbackParam *>(const_cast<void *>(ptr));
			N_HASH_SET<CallbackParam *>::iterator i = cppSet.find(pParam);
			if (i != cppSet.end())
			{
				UnrefPointerRaw(i);
			}
		}
		else
		{
			CallbackParam * p = reinterpret_cast<CallbackParam *>(pParam);
			reinterpret_cast<PointerCallback>(p->pCallback)(ptr, p->pParam);
		}
	}
	N_EXCEPTION_CATCH_AND_SET_LAST(result);
	return result;
}

template<typename T> inline const void * N_CLASS(NCore)::RefPointer(N_CLASS(NObject) * pObject, T pCallback, void * pParam)
{
	::Neurotec::Threading::NMonitorLockerType cppLocker(N_MONITOR_LOCKER_ARGS(cppLock));
	CallbackParam param(pObject, reinterpret_cast<void *>(pCallback), pParam);
	N_HASH_MAP<CallbackParam, CallbackParam *>::iterator i = cp2cppMap.find(param);
	N_HASH_SET<CallbackParam *>::iterator j;
	CallbackParam * p = NULL;
	bool free = false;
	bool removeCP = false;
	bool removeCpp = false;
	try
	{
		if (i == cp2cppMap.end())
		{
			p = new CallbackParam(pObject, reinterpret_cast<void *>(pCallback), pParam); free = true;
			i = cp2cppMap.insert(::std::pair<CallbackParam, CallbackParam *>(param, p)).first; removeCP = true;
			j = cppSet.insert(p).first; removeCpp = true;
		}
		else
		{
			p = i->second;
		}
		RefPointerRaw(p);
		return p;
	}
	catch (...)
	{
		if (removeCpp) cppSet.erase(j);
		if (removeCP) cp2cppMap.erase(i);
		if (free) delete p;
		throw;
	}
}

inline void N_CLASS(NCore)::RefPointer(const void * ptr)
{
	if (ptr)
	{
		::Neurotec::Threading::NMonitorLockerType cppLocker(N_MONITOR_LOCKER_ARGS(cppLock));
		CallbackParam * pParam = reinterpret_cast<CallbackParam *>(const_cast<void *>(ptr));
		N_HASH_SET<CallbackParam *>::iterator i = cppSet.find(pParam);
		if (i != cppSet.end())
		{
			RefPointerRaw(pParam);
		}
		else NCheck(NPointerRef(ptr));
	}
}

inline void N_CLASS(NCore)::UnrefPointer(const void * ptr)
{
	if (ptr)
	{
		::Neurotec::Threading::NMonitorLockerType cppLocker(N_MONITOR_LOCKER_ARGS(cppLock));
		CallbackParam * pParam = reinterpret_cast<CallbackParam *>(const_cast<void *>(ptr));
		N_HASH_SET<CallbackParam *>::iterator i = cppSet.find(pParam);
		if (i != cppSet.end())
		{
			UnrefPointerRaw(i);
		}
		else NCheck(NPointerUnref(ptr));
	}
}

inline N_CLASS(NCore)::CallbackParam * N_CLASS(NCore)::GetCallbackParamFromPointer(const void * ptr)
{
	if (!ptr) return NULL;
	::Neurotec::Threading::NMonitorLockerType cppLocker(N_MONITOR_LOCKER_ARGS(cppLock));
	CallbackParam * pParam = reinterpret_cast<CallbackParam *>(const_cast<void *>(ptr));
	N_HASH_SET<CallbackParam *>::iterator i = cppSet.find(pParam);
	if (i == cppSet.end()) return NULL;
	return *i;
}

}

#include <NCollections.hpp>
#include <NProcessorInfo.hpp>

#endif // !N_CORE_HPP_INCLUDED
