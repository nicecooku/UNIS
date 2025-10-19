#ifndef N_IMAGE_INFO_HPP_INCLUDED
#define N_IMAGE_INFO_HPP_INCLUDED

#include <NObject.hpp>
namespace Neurotec { namespace Images
{
using ::Neurotec::IO::HNStream;
using ::Neurotec::IO::NFileAccess;
using ::Neurotec::IO::HNBuffer;
#include <NImageInfo.h>
}}

namespace Neurotec { namespace Images
{

class N_CLASS(NImageFormat);

class N_CLASS(NImageInfo) : public N_CLASS(NObject)
{
	N_DECLARE_OBJECT_CLASS(NImageInfo, NObject)

protected:
	N_CLASS(NImageInfo)(HNObject handle, bool claimHandle)
		: N_CLASS(NObject)(handle, claimHandle)
	{
	}

public:
	N_CLASS(NImageFormat) * GetFormat() const;
};

}}

#include <NImageFormat.hpp>

namespace Neurotec { namespace Images
{

inline N_CLASS(NImageFormat) * N_CLASS(NImageInfo)::GetFormat() const
{
	return GetObject<HandleType, N_CLASS(NImageFormat)>(NImageInfoGetFormatEx, true, true);
}

}}

#endif // !N_IMAGE_INFO_HPP_INCLUDED
