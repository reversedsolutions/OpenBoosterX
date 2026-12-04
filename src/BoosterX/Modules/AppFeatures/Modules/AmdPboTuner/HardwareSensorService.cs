using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class HardwareSensorService
{
	private readonly AmdPboRuntimeService2 _amdPboRuntimeService2;

	internal HardwareSensorService(AmdPboRuntimeService2 amdPboRuntimeService2 = null)
	{
		_amdPboRuntimeService2 = amdPboRuntimeService2 ?? new AmdPboRuntimeService2(null, null, null, null, null, null, AmdRuntimeHelper.IsValidCpuNameModel);
	}

	internal GuidEntry ResolveGuidEntry(CpuNameModel cpuNameModel, IReadOnlyList<CSummitCPUModeManager> items, IEnumerable<ValueModel3> items2)
	{
		Dictionary<AmdPboControl, CSummitCPUModeManager> dictionary = (items ?? Array.Empty<CSummitCPUModeManager>()).ToDictionary((CSummitCPUModeManager cSummitCPUMode5) => cSummitCPUMode5.GetAmdPboControl());
		uint count = cpuNameModel?.GetReasonModel14()?.GetNullable8() ?? (cpuNameModel?.GetUInt32Manager()?.GetNullable13()).GetValueOrDefault();
		List<ValueModel5> list = new List<ValueModel5>();
		ValueModel3[] array = (items2 ?? Array.Empty<ValueModel3>()).ToArray();
		HashSet<AmdPboControl> hashSet = array.GroupBy((ValueModel3 valueModel36) => valueModel36.GetAmdPboControl()).Where((IGrouping<AmdPboControl, ValueModel3> grouping7) => grouping7.Count() > 1).Select((IGrouping<AmdPboControl, ValueModel3> grouping8) => grouping8.Key)
			.ToHashSet();
		ValueModel3[] array2 = array;
		foreach (ValueModel3 valueModel37 in array2)
		{
			dictionary.TryGetValue(valueModel37.GetAmdPboControl(), out var value);
			bool flag = !hashSet.Contains(valueModel37.GetAmdPboControl()) && BoosterX.Core.CpuNameModelHelper2.CreateBoolean(cpuNameModel, valueModel37.GetAmdPboControl(), valueModel37.Value, count);
			RyzenSmuCommandRequest ryzenSmuCommandRequest = null;
			bool flag2 = flag && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCpuNameModel(cpuNameModel, valueModel37.GetAmdPboControl(), valueModel37.Value, count, out ryzenSmuCommandRequest);
			ValueModel5 valueModel38 = new ValueModel5();
			valueModel38.SetAmdPboControl(valueModel37.GetAmdPboControl());
			valueModel38.Value = valueModel37.Value;
			valueModel38.SetFlag(flag2);
			valueModel38.SetFlagBoolean(flag2 && (value?.GetFlag6() ?? false));
			valueModel38.SetText((!flag) ? "AmdPboProductBlockValueOutOfRange" : ((!flag2) ? "AmdPboProductBlockEncodingFailed" : value?.GetText2()));
			valueModel38.SetRsmuMode(value?.GetRsmuMode() ?? RsmuMode.Unknown);
			valueModel38.SetUInt32(value?.GetNullable2());
			valueModel38.SetUInt322(flag2 ? ryzenSmuCommandRequest.Arguments.ToArray() : Array.Empty<uint>());
			list.Add(valueModel38);
		}
		GuidEntry guidEntry = new GuidEntry();
		guidEntry.SetValueModel5(list);
		return guidEntry;
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> ResolveReasonModel4Async(CpuNameModel cpuNameModel, GuidEntry guidEntry, CancellationToken cancellationToken)
	{
		if (guidEntry == null || !guidEntry.Validate())
		{
			return new BoosterX.Modules.Common.Utils.Hardware.ReasonModel4
			{
				Status = BlockedMode3.Blocked
			};
		}
		return await _amdPboRuntimeService2.ResolveReasonModel4Async2(cpuNameModel, guidEntry.GetReadOnlyList().ToDictionary((ValueModel5 valueModel59) => valueModel59.GetAmdPboControl(), (ValueModel5 valueModel510) => valueModel510.Value), cancellationToken);
	}
}
