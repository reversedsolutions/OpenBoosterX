using System.Collections.Generic;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public interface SourceModel4
{
	CustomSettingsMode Source { get; }

	NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPE(uint value);

	string FormatText(uint value);

	string FormatText2(uint value);

	string FormatText3(uint value);

	uint? ResolveUInt32(uint value);

	ulong? ResolveUInt64(uint value);

	string FormatText4(uint value);

	byte[] ResolveByte(uint value);

	List<BoosterX.Core.ValueModel2<string>> ResolveValueModel2(uint value);

	List<BoosterX.Core.ValueModel2<uint>> ResolveValueModel22(uint value);

	List<BoosterX.Core.ValueModel2<ulong>> ResolveValueModel23(uint value);

	List<BoosterX.Core.ValueModel2<byte[]>> ResolveValueModel24(uint value);

	List<uint> GetUInt32();
}
