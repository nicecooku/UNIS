#ifndef NS_RECORD_HPP_INCLUDED
#define NS_RECORD_HPP_INCLUDED

#include <NCore.hpp>
namespace Neurotec { namespace Biometrics
{
#include <NSRecord.h>
}}

namespace Neurotec { namespace Biometrics
{

class N_CLASS(NSRecord) : public N_CLASS(NObject)
{
	N_DECLARE_OBJECT_CLASS(NSRecord, NObject)

private:
	static HNSRecord Create(NUInt flags)
	{
		HNSRecord handle;
		NCheck(NSRecordCreate(flags, &handle));
		return handle;
	}

	static HNSRecord Create(::Neurotec::IO::N_CLASS(NBuffer) * pBuffer, NUInt flags, NSizeType * pSize)
	{
		if (!pBuffer) NThrowArgumentNullException(N_T("pBuffer"));
		HNSRecord handle;
		NCheck(NSRecordCreateFromMemoryN(pBuffer->GetHandle(), flags, pSize, &handle));
		return handle;
	}

	static HNSRecord Create(const void *pBuffer, NSizeType bufferSize, NUInt flags, NSizeType * pSize)
	{
		HNSRecord handle;
		NCheck(NSRecordCreateFromMemory(pBuffer, bufferSize, flags, pSize, &handle));
		return handle;
	}

	N_CLASS(NSRecord)(HNObject handle, bool claimHandle)
		: N_CLASS(NObject)(handle, claimHandle)
	{
	}

public:
	using N_CLASS(NObject)::GetSize;

	static NSizeType GetSize(::Neurotec::IO::N_CLASS(NBuffer) * pBuffer)
	{
		if (!pBuffer) NThrowArgumentNullException(N_T("pBuffer"));
		NSizeType value;
		NCheck(NSRecordGetSizeMemN(pBuffer->GetHandle(), &value));
		return value;
	}

	static NSizeType GetSize(const void * pBuffer, NSizeType bufferSize)
	{
		NSizeType value;
		NCheck(NSRecordGetSizeMem(pBuffer, bufferSize, &value));
		return value;
	}

	static NInt GetPhraseId(::Neurotec::IO::N_CLASS(NBuffer) * pBuffer)
	{
		if (!pBuffer) NThrowArgumentNullException(N_T("pBuffer"));
		NInt value;
		NCheck(NSRecordGetPhraseIdMemN(pBuffer->GetHandle(), &value));
		return value;
	}

	static NInt GetPhraseId(const void *pBuffer, NSizeType bufferSize)
	{
		NInt value;
		NCheck(NSRecordGetPhraseIdMem(pBuffer, bufferSize, &value));
		return value;
	}

	static NUShort GetCbeffProductType(::Neurotec::IO::N_CLASS(NBuffer) * pBuffer)
	{
		if (!pBuffer) NThrowArgumentNullException(N_T("pBuffer"));
		NUShort value;
		NCheck(NSRecordGetCbeffProductTypeMemN(pBuffer->GetHandle(), &value));
		return value;
	}

	static NUShort GetCbeffProductType(const void *pBuffer, NSizeType bufferSize)
	{
		NUShort value;
		NCheck(NSRecordGetCbeffProductTypeMem(pBuffer, bufferSize, &value));
		return value;
	}

	static void Check(::Neurotec::IO::N_CLASS(NBuffer) * pBuffer)
	{
		if (!pBuffer) NThrowArgumentNullException(N_T("pBuffer"));
		NCheck(NSRecordCheckN(pBuffer->GetHandle()));
	}

	static void Check(const void *pBuffer, NSizeType bufferSize)
	{
		NCheck(NSRecordCheck(pBuffer, bufferSize));
	}

	explicit N_CLASS(NSRecord)(NUInt flags = 0)
		: N_CLASS(NObject)(Create(flags), true)
	{
	}

	explicit N_CLASS(NSRecord)(::Neurotec::IO::N_CLASS(NBuffer) * pBuffer, NUInt flags = 0, NSizeType * pSize = NULL)
		: N_CLASS(NObject)(Create(pBuffer, flags, pSize), true)
	{
	}

	N_CLASS(NSRecord)(const void *pBuffer, NSizeType bufferSize, NUInt flags = 0, NSizeType * pSize = NULL)
		: N_CLASS(NObject)(Create(pBuffer, bufferSize, flags, pSize), true)
	{
	}

	NInt GetPhraseId() const
	{
		NInt value;
		NCheck(NSRecordGetPhraseId((HNSRecord)GetHandle(), &value));
		return value;
	}

	void SetPhraseId(NInt value)
	{
		NCheck(NSRecordSetPhraseId((HNSRecord)GetHandle(), value));
	}

	NUShort GetCbeffProductType() const
	{
		NUShort value;
		NCheck(NSRecordGetCbeffProductType((HNSRecord)GetHandle(), &value));
		return value;
	}

	void SetCbeffProductType(NUShort value)
	{
		NCheck(NSRecordSetCbeffProductType((HNSRecord)GetHandle(), value));
	}
};

}}

#endif // !NS_RECORD_HPP_INCLUDED
