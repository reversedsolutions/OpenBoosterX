using System;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class CapabilityUnavailableHelper
{
	internal static CoreModel ResolveCoreModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, int count2, CoreController41 coreController41)
	{
		if (coreController41 == null)
		{
			coreController41 = new CoreController41();
		}
		NormalizedCoreIndexModel normalizedCoreIndexModel = null;
		ControlModelManager controlModelManager = null;
		try
		{
			CoreItem10 coreItem = new CoreItem10();
			coreItem.SetNumber(coreController41.GetNumber());
			CommandModel3 commandModel = AmdSingleCoreQualificationHelper.ResolveCommandModel3(cpuNameModel, input1, count2, coreItem);
			normalizedCoreIndexModel = commandModel.Core;
			controlModelManager = commandModel.Command;
		}
		catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			return ResolveCoreModelCpuNameModel(cpuNameModel, input1, normalizedCoreIndexModel, controlModelManager, coreController41, "PlanRejected:" + ex.GetType().Name);
		}
		string text = FormatText(cpuNameModel, input1, normalizedCoreIndexModel, controlModelManager, coreController41.GetNumber());
		CoreModel coreModel = new CoreModel();
		coreModel.SetGuid(Guid.NewGuid());
		coreModel.SetCpuNameModel(cpuNameModel);
		coreModel.SetNormalizedCoreIndexModelManager(input1);
		coreModel.Core = normalizedCoreIndexModel;
		coreModel.Command = controlModelManager;
		coreModel.SetCoreController41(coreController41);
		coreModel.SetText(text);
		coreModel.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[7] { "Exact Raphael 19h/61h/package0/AM5_V1/SMU 0x04540400 scope", "Proven Windows LP/APIC/CCD/core/SMU selector", "Immutable preview and explicit final confirmation", "Durable marker before exactly one 0x06 command", "No fallback mailbox, no retry and no alternative opcode", "Reboot before any further CO attempt in the same boot", "Post-write validation stays outside this bridge and cannot be replaced by a readback" }));
		return coreModel;
	}

	internal static bool IsValidCoreModel(CoreModel coreModel)
	{
		if (coreModel != null)
		{
			return FormatText(coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), coreModel.Core, coreModel.Command, coreModel.GetCoreController41()?.GetNumber() ?? 0) == null;
		}
		return false;
	}

	internal static string FormatText(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, NormalizedCoreIndexModel normalizedCoreIndexModel, ControlModelManager controlModelManager, int count4)
	{
		if (cpuNameModel == null)
		{
			return "CapabilityUnavailable";
		}
		if (input1 == null)
		{
			return "TopologyUnavailable";
		}
		if (cpuNameModel.GetNullable().GetValueOrDefault() != 25)
		{
			return "UnsupportedFamily";
		}
		if (cpuNameModel.GetNullable2().GetValueOrDefault() != 97)
		{
			return "UnsupportedModel";
		}
		int? nullable = cpuNameModel.GetNullable4();
		if (!((nullable.GetValueOrDefault() == 0) & nullable.HasValue))
		{
			return "UnsupportedPackageType";
		}
		if (cpuNameModel.GetMatisseMode() != MatisseMode.Raphael)
		{
			return "UnsupportedCodeName";
		}
		if (cpuNameModel.GetAm4V2Mode() != Am4V2Mode.Am5V1)
		{
			return "UnsupportedProtocolGroup";
		}
		BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
		if (uInt32Manager == null || uInt32Manager.GetNullable6().GetValueOrDefault() != 72614912)
		{
			return "UnsupportedSmuVersion";
		}
		if (!input1.GetFlag())
		{
			return "ApicMappingIncomplete";
		}
		if (normalizedCoreIndexModel == null)
		{
			return "PhysicalCoreNotFound";
		}
		if (normalizedCoreIndexModel.CcdIndex.HasValue && normalizedCoreIndexModel.CoreIndexWithinCcd.HasValue && normalizedCoreIndexModel.SmuCoreSelector.HasValue)
		{
			if (normalizedCoreIndexModel.SelectorEvidence == FullCcdContiguousMode.None)
			{
				return "SelectorEvidenceMissing";
			}
			if (controlModelManager != null && controlModelManager.GetFlag() && controlModelManager.GetCommandModel4() != null)
			{
				CommandModel4 commandModel = controlModelManager.GetCommandModel4();
				if (commandModel.GetZen3ModeManager().GetZen3Mode() != Zen3Mode.Zen4)
				{
					return "UnexpectedProtocolFamily";
				}
				if (commandModel.GetMarginKind() != (MarginKind)1)
				{
					return "UnexpectedCoControl";
				}
				if (commandModel.GetMp1Mode() != Mp1Mode.Rsmu)
				{
					return "UnexpectedMailbox";
				}
				if (commandModel.Command != 6)
				{
					return "UnexpectedCommand";
				}
				if (commandModel.GetNumber() == 1 && commandModel.GetReadOnlyList().Count == 1)
				{
					uint num = UInt32Helper3.CalculateValue(normalizedCoreIndexModel.CcdIndex.Value, normalizedCoreIndexModel.SmuCoreSelector.Value);
					if (commandModel.GetUInt32() != num)
					{
						return "SelectorReconstructionMismatch";
					}
					ControlModel controlModel = controlModelManager.GetControlModel();
					if (controlModel == null || controlModel.Margin != count4)
					{
						return "CandidateMarginMismatch";
					}
					return null;
				}
				return "UnexpectedArgumentCount";
			}
			return "CommandPlanInvalid";
		}
		return "CoreSelectorIncomplete";
	}

	private static CoreModel ResolveCoreModelCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, NormalizedCoreIndexModel normalizedCoreIndexModel, ControlModelManager controlModelManager, CoreController41 coreController41, string text5)
	{
		CoreModel coreModel = new CoreModel();
		coreModel.SetGuid(Guid.NewGuid());
		coreModel.SetCpuNameModel(cpuNameModel);
		coreModel.SetNormalizedCoreIndexModelManager(input1);
		coreModel.Core = normalizedCoreIndexModel;
		coreModel.Command = controlModelManager;
		coreModel.SetCoreController41(coreController41);
		coreModel.SetText(text5);
		coreModel.SetString(new BoosterX.Core.SingleItemReadOnlyList<string>("Blocked before any marker or command was written"));
		return coreModel;
	}
}
