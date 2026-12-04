using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class MixedCoVectorHelper
{
	internal static IReadOnlyList<ControlModelManager> ResolveControlModelManager(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, IReadOnlyDictionary<string, int> map)
	{
		if (map != null && map.Count != 0)
		{
			if (cpuNameModel != null && cpuNameModel.GetFlag4() && cpuNameModel.State == NotAmdMode.ReadyForValidatedRuntimeTuning)
			{
				bool isEnabled = map.ContainsKey("all");
				CSummitCPUModeManager cSummitCPUModeManager = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input1, null).First((CSummitCPUModeManager cSummitCPUMode5) => cSummitCPUMode5.GetAmdPboControl() == (AmdPboControl)(isEnabled ? 6 : 7));
				if (isEnabled && map.Count != 1)
				{
					return new BoosterX.Core.SingleItemReadOnlyList<ControlModelManager>(CreateControlModelManager(new ControlModel(), "MixedCoVector"));
				}
				List<ControlModelManager> list = new List<ControlModelManager>();
				{
					foreach (KeyValuePair<string, int> item in map.OrderBy((KeyValuePair<string, int> keyValuePair3) => keyValuePair3.Key, StringComparer.Ordinal))
					{
						NormalizedCoreIndexModel normalizedCoreIndexModel = AmdTopologyHelper.ResolveNormalizedCoreIndexModel(input1, item.Key);
						if (isEnabled || normalizedCoreIndexModel != null)
						{
							if (isEnabled)
							{
								list.Add(ResolveControlModelManagerControlModel(new ControlModel
								{
									Control = (MarginKind)0,
									Family = AmdSingleCoreQualificationHelper.ResolveZen3Mode(CSummitCPUModeManager4Helper.CalculateValue(cpuNameModel.GetCSummitCPUMode2())),
									Margin = item.Value,
									Source = "ReviewedDesiredProfile"
								}, cSummitCPUModeManager));
							}
							else
							{
								if (!AmdTopologyHelper.TryGetValue(normalizedCoreIndexModel, item.Value, out var controlModel, out var text))
								{
									return new BoosterX.Core.SingleItemReadOnlyList<ControlModelManager>(CreateControlModelManager(new ControlModel(), text));
								}
								list.Add(ResolveControlModelManagerControlModel(controlModel, cSummitCPUModeManager));
							}
							continue;
						}
						return new BoosterX.Core.SingleItemReadOnlyList<ControlModelManager>(CreateControlModelManager(new ControlModel(), "UnknownCoSelector"));
					}
					return list;
				}
			}
			return new BoosterX.Core.SingleItemReadOnlyList<ControlModelManager>(CreateControlModelManager(new ControlModel(), "AmdPboProductBlockRuntimeUnqualified"));
		}
		return Array.Empty<ControlModelManager>();
	}

	internal static ControlModelManager ResolveControlModelManagerControlModel(ControlModel controlModel, CSummitCPUModeManager cSummitCPUModeManager)
	{
		if (controlModel == null)
		{
			throw new ArgumentNullException("request");
		}
		if (controlModel.Control == (MarginKind)1 && (!controlModel.CcdIndex.HasValue || !controlModel.CoreWithinCcd.HasValue || !controlModel.SmuCoreSelector.HasValue))
		{
			return CreateControlModelManager(controlModel, "AmdPboProductBlockTopologyUnknown");
		}
		try
		{
			CommandModel4 commandModel;
			if (cSummitCPUModeManager != null && cSummitCPUModeManager.GetNullable().HasValue)
			{
				CSummitCPUMode? nullable = cSummitCPUModeManager.GetNullable();
				if (!((nullable.GetValueOrDefault() == CSummitCPUMode.Unknown) & nullable.HasValue))
				{
					if (cSummitCPUModeManager.GetFlag2())
					{
						SourceModel5 sourceModel = cSummitCPUModeManager.GetSourceModel5();
						if (sourceModel == null || !sourceModel.GetFlag())
						{
							goto IL_00fd;
						}
					}
					if (!CcdIndexHelper.TryGetValue(cSummitCPUModeManager.GetNullable().Value, controlModel.Control, controlModel.Margin, controlModel.CcdIndex.GetValueOrDefault(), controlModel.SmuCoreSelector.GetValueOrDefault(), cSummitCPUModeManager.GetSourceModel5(), out commandModel))
					{
						return CreateControlModelManager(controlModel, "AmdPboProductBlockRangeUnknown");
					}
					goto IL_0151;
				}
			}
			goto IL_00fd;
			IL_00fd:
			MarginModel marginModel = new MarginModel();
			marginModel.SetZen3Mode(controlModel.Family);
			marginModel.SetMarginKind(controlModel.Control);
			marginModel.Margin = controlModel.Margin;
			marginModel.SetInt32(controlModel.CcdIndex);
			marginModel.SetInt322(0);
			marginModel.SetInt323(controlModel.SmuCoreSelector);
			commandModel = CcdIndexHelper.ResolveCommandModel4(marginModel);
			goto IL_0151;
			IL_0151:
			bool flag = ((cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag2()) || (cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag4())) && cSummitCPUModeManager.GetFlag6() && (controlModel.Control != (MarginKind)1 || cSummitCPUModeManager.GetFlag10());
			ControlModelManager controlModelManager = new ControlModelManager();
			controlModelManager.SetControlModel(controlModel);
			controlModelManager.SetCommandModel4(commandModel);
			controlModelManager.SetFlag(enabled: true);
			controlModelManager.SetFlagBoolean(flag);
			object obj;
			if (!flag)
			{
				if (cSummitCPUModeManager != null)
				{
					obj = cSummitCPUModeManager.GetText2();
					if (obj != null)
					{
						goto IL_01c7;
					}
				}
				obj = "AmdPboProductCoRuntimeUnqualified";
			}
			else
			{
				obj = null;
			}
			goto IL_01c7;
			IL_01c7:
			controlModelManager.SetText((string)obj);
			return controlModelManager;
		}
		catch (Exception ex) when (((ex is ArgumentException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			return CreateControlModelManager(controlModel, ex.Message);
		}
	}

	private static ControlModelManager CreateControlModelManager(ControlModel controlModel, string text)
	{
		ControlModelManager controlModelManager = new ControlModelManager();
		controlModelManager.SetControlModel(controlModel);
		controlModelManager.SetText(text);
		return controlModelManager;
	}
}
