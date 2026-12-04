using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdAllCoreQualificationHelper
{
	private static readonly IReadOnlyDictionary<string, int> _readOnlyDictionary = new Dictionary<string, int>(StringComparer.Ordinal);

	internal static CommandModel ResolveCommandModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, CpuIdentityModel cpuIdentityModel, DateTime? timestamp, CoreController32 coreController32)
	{
		if (coreController32 == null)
		{
			coreController32 = new CoreController32();
		}
		Guid guid = Guid.NewGuid();
		DateTime timestamp2 = timestamp ?? DateTime.UtcNow;
		string text = FormatText(cpuNameModel, input1);
		if (text == null)
		{
			text = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, cpuNameModel, input1, cpuIdentityModel?.BootIdentity, timestamp2);
		}
		IReadOnlyDictionary<string, int> readOnlyDictionary = _readOnlyDictionary;
		int? @int = null;
		if (text == null)
		{
			readOnlyDictionary = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel);
			text = (TryGetValue(readOnlyDictionary.Values, coreController32, out var count) ? null : "NoSafeDerivedCandidate");
			if (text == null)
			{
				@int = count;
			}
		}
		ControlModelManager controlModelManager = null;
		if (text == null)
		{
			try
			{
				ControlModel controlModel = new ControlModel
				{
					Control = (MarginKind)0,
					Family = AmdSingleCoreQualificationHelper.ResolveZen3Mode(cpuNameModel.GetNullable5()),
					Margin = @int.Value,
					Source = "AllCoreQualification",
					SessionId = guid
				};
				MarginModel marginModel = new MarginModel();
				marginModel.SetZen3Mode(controlModel.Family);
				marginModel.SetMarginKind(controlModel.Control);
				marginModel.Margin = controlModel.Margin;
				CommandModel4 commandModel = CcdIndexHelper.ResolveCommandModel4(marginModel);
				ControlModelManager controlModelManager2 = new ControlModelManager();
				controlModelManager2.SetControlModel(controlModel);
				controlModelManager2.SetCommandModel4(commandModel);
				controlModelManager2.SetFlag(commandModel.Command == 7 && commandModel.GetMarginKind() == (MarginKind)0 && commandModel.GetMp1Mode() == Mp1Mode.Rsmu && commandModel.GetUInt32() == 0 && commandModel.GetNumber() == 1 && commandModel.GetReadOnlyList().Count == 1 && commandModel.GetReadOnlyList()[0] == (uint)(short)@int.Value);
				controlModelManager2.SetFlagBoolean(enabled: true);
				controlModelManager = controlModelManager2;
				if (!controlModelManager.GetFlag())
				{
					text = "AllCoreCommandEncodingMismatch";
				}
			}
			catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException) ? 1 : 0) != 0)
			{
				text = "PlanRejected:" + ex.GetType().Name;
			}
		}
		if (text == null && (controlModelManager == null || !controlModelManager.GetFlag()))
		{
			text = "AllCoreCommandPlanInvalid";
		}
		CommandModel6 commandModel2 = new CommandModel6();
		commandModel2.Command = controlModelManager;
		commandModel2.Baseline = cpuIdentityModel;
		commandModel2.SetReadOnlyDictionary(readOnlyDictionary);
		commandModel2.SetInt32(@int);
		commandModel2.SetText(text);
		commandModel2.SetFlag(text == null && (controlModelManager?.GetFlag() ?? false));
		commandModel2.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[8] { "Exact Raphael 19h/61h/stepping2/package0/7800X3D/AM5_V1/SMU 0x04540400 scope", "Proven Windows LP/APIC/one-CCD/eight-core/SMU selector topology", "Fresh read-only D5 full-vector baseline", "Candidate derived from the current vector; zero is never guessed", "Immutable all-core preview and explicit final confirmation", "Durable all-core marker before exactly one RSMU 0x07 command", "No fallback mailbox, no retry and no alternative opcode", "Direct full-vector D5 verification followed by reboot recovery" }));
		CommandModel6 commandModel3 = commandModel2;
		CommandModel commandModel4 = new CommandModel();
		commandModel4.SetGuid(guid);
		commandModel4.SetCpuNameModel(cpuNameModel);
		commandModel4.SetNormalizedCoreIndexModelManager(input1);
		commandModel4.SetCommandModel6(commandModel3);
		commandModel4.SetCoreController32(coreController32);
		return commandModel4;
	}

	internal static bool IsValidCommandModel(CommandModel commandModel)
	{
		if (commandModel != null && commandModel.Validate() && FormatText(commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager()) == null)
		{
			ControlModelManager command = commandModel.Command;
			if (command != null)
			{
				MarginKind? marginKind = command.GetControlModel()?.Control;
				if ((marginKind.GetValueOrDefault() == (MarginKind)0) & marginKind.HasValue)
				{
					CommandModel4 commandModel2 = commandModel.Command.GetCommandModel4();
					if (commandModel2 != null && (commandModel2.GetZen3ModeManager()?.GetZen3Mode()).GetValueOrDefault() == Zen3Mode.Zen4 && commandModel.Command.GetCommandModel4().GetMp1Mode() == Mp1Mode.Rsmu && commandModel.Command.GetCommandModel4().Command == 7 && commandModel.Command.GetCommandModel4().GetUInt32() == 0 && commandModel.Command.GetCommandModel4().GetNumber() == 1 && commandModel.Command.GetCommandModel4().GetReadOnlyList().Count == 1 && commandModel.Command.GetControlModel().Margin == commandModel.GetCommandModel6().GetNullable())
					{
						return commandModel.GetCommandModel6().Baseline != null;
					}
				}
			}
		}
		return false;
	}

	internal static string FormatText(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		if (cpuNameModel == null)
		{
			return "CapabilityUnavailable";
		}
		if (cpuNameModel.GetFlag() && cpuNameModel.GetFlag2() && cpuNameModel.GetFlag3())
		{
			if (cpuNameModel.GetNullable().GetValueOrDefault() != 25)
			{
				return "UnsupportedFamily";
			}
			if (cpuNameModel.GetNullable2().GetValueOrDefault() != 97)
			{
				return "UnsupportedModel";
			}
			if (cpuNameModel.GetNullable3().GetValueOrDefault() != 2)
			{
				return "UnsupportedStepping";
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
			if ((cpuNameModel.CpuName ?? string.Empty).IndexOf("7800X3D", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return "UnsupportedCpuName";
			}
			if (cpuNameModel.GetAm4V2Mode() != Am4V2Mode.Am5V1)
			{
				return "UnsupportedProtocolGroup";
			}
			if (cpuNameModel.GetNullable5().GetValueOrDefault() != 4)
			{
				return "UnsupportedZenGeneration";
			}
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
			if (uInt32Manager != null && uInt32Manager.GetNullable3().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable4().GetValueOrDefault())
			{
				if (cpuNameModel.GetUInt32Manager().GetNullable6().GetValueOrDefault() != 72614912)
				{
					return "UnsupportedSmuVersion";
				}
				if (input1 == null)
				{
					return "TopologyUnavailable";
				}
				if (!input1.GetFlag())
				{
					return "ApicMappingIncomplete";
				}
				IReadOnlyList<NormalizedCoreIndexModel> readOnlyList = input1.GetReadOnlyList();
				if (readOnlyList == null || readOnlyList.Count != 8)
				{
					return "UnsupportedPhysicalCoreCount";
				}
				if (input1.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.CcdIndex).Distinct()
					.Count() != 1)
				{
					return "UnsupportedCcdTopology";
				}
				if (input1.GetReadOnlyList().Any(delegate(NormalizedCoreIndexModel normalizedCore6)
				{
					int? ccdIndex = normalizedCore6.CcdIndex;
					int num = 0;
					if ((ccdIndex.GetValueOrDefault() == 0) & ccdIndex.HasValue)
					{
						ccdIndex = normalizedCore6.CcxIndex;
						num = 0;
						if (((ccdIndex.GetValueOrDefault() == 0) & ccdIndex.HasValue) && normalizedCore6.CoreIndexWithinCcd.HasValue && normalizedCore6.SmuCoreSelector.HasValue && normalizedCore6.CoreIndexWithinCcd == normalizedCore6.NormalizedCoreIndex && normalizedCore6.SmuCoreSelector == normalizedCore6.CoreIndexWithinCcd && normalizedCore6.SelectorEvidence != 0)
						{
							IReadOnlyList<GroupModel> logicalProcessors = normalizedCore6.LogicalProcessors;
							if (logicalProcessors == null)
							{
								return true;
							}
							return logicalProcessors.Count != 2;
						}
					}
					return true;
				}))
				{
					return "TopologySelectorEvidenceIncomplete";
				}
				if (input1.CreateGroupModel().Count != 16)
				{
					return "UnsupportedLogicalProcessorCount";
				}
				if (input1.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore7) => normalizedCore7.NormalizedCoreIndex).Distinct()
					.Count() != 8)
				{
					return "TopologyCoreIdentityIncomplete";
				}
				return null;
			}
			return "SmuPreflightIncomplete";
		}
		return "CpuQualificationEvidenceMissing";
	}

	private static bool TryGetValue(IEnumerable<int> items, CoreController32 coreController32, out int count2)
	{
		count2 = 0;
		if (items != null && coreController32 != null && coreController32.GetNumber() > 0 && coreController32.GetNumber3() <= coreController32.GetNumber4())
		{
			int[] array = items.ToArray();
			if (array.Length == 0)
			{
				return false;
			}
			long num = (long)array.Max() + (long)coreController32.GetNumber();
			if (num >= coreController32.GetNumber3() && num <= coreController32.GetNumber4() && num <= coreController32.GetNumber2() && num < 0L)
			{
				int count3 = (int)num;
				count2 = count3;
				return array.All((int value2) => value2 < count3);
			}
			return false;
		}
		return false;
	}
}
