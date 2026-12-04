using System;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdSingleCoreQualificationHelper
{
	internal static CommandModel3 ResolveCommandModel3(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, int count2, CoreItem10 coreItem10)
	{
		if (coreItem10 == null)
		{
			coreItem10 = new CoreItem10();
		}
		NormalizedCoreIndexModel normalizedCoreIndexModel = input1?.GetReadOnlyList().FirstOrDefault((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.NormalizedCoreIndex == count2);
		CSummitCPUModeManager cSummitCPUModeManager = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input1, null).First((CSummitCPUModeManager cSummitCPUMode3) => cSummitCPUMode3.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore);
		ControlModelManager controlModelManager = ((normalizedCoreIndexModel == null) ? null : MixedCoVectorHelper.ResolveControlModelManagerControlModel(new ControlModel
		{
			Control = (MarginKind)1,
			Family = ResolveZen3Mode(cpuNameModel?.GetNullable5()),
			NormalizedCoreIndex = normalizedCoreIndexModel.NormalizedCoreIndex,
			CcdIndex = normalizedCoreIndexModel.CcdIndex,
			CoreWithinCcd = normalizedCoreIndexModel.CoreIndexWithinCcd,
			SmuCoreSelector = normalizedCoreIndexModel.SmuCoreSelector,
			Margin = coreItem10.GetNumber(),
			Source = "SingleCoreQualification",
			SessionId = Guid.NewGuid()
		}, cSummitCPUModeManager));
		int num;
		if (cpuNameModel != null && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97)
		{
			int? nullable = cpuNameModel.GetNullable4();
			if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael && cpuNameModel.GetAm4V2Mode() == Am4V2Mode.Am5V1)
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
				if (uInt32Manager != null && uInt32Manager.GetNullable6() == 72614912 && input1 != null && input1.GetFlag())
				{
					num = ((normalizedCoreIndexModel?.SmuCoreSelector.HasValue ?? false) ? 1 : 0);
					goto IL_01a1;
				}
			}
		}
		num = 0;
		goto IL_01a1;
		IL_01a1:
		bool flag = (byte)num != 0;
		CommandModel3 commandModel = new CommandModel3();
		commandModel.Command = controlModelManager;
		commandModel.Core = normalizedCoreIndexModel;
		commandModel.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[7] { "Fresh read-only baseline", "Exact Raphael/AM5_V1/SMU 0x04540400 gate", "Proven Windows LP/APIC/CCD/core/SMU selector", "Explicit final confirmation", "Durable marker before exactly one command", "Bounded Windows validator", "Reboot before another attempt" }));
		commandModel.SetFlag(flag && (controlModelManager?.GetFlag() ?? false));
		return commandModel;
	}

	internal static Zen3Mode ResolveZen3Mode(int? value)
	{
		return value switch
		{
			3 => Zen3Mode.Zen3, 
			4 => Zen3Mode.Zen4, 
			5 => Zen3Mode.Zen5, 
			_ => throw new InvalidOperationException("Unsupported or unknown Zen generation"), 
		};
	}
}
