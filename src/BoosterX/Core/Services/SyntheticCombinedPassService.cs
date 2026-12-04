using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class SyntheticCombinedPassService
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public CoreModel2 CoreModel2;

		public SyntheticCombinedPassService _value;

		internal string FormatText(int value9)
		{
			return value9 + "=" + CoreModel2.GetReadOnlyDictionary2()[value9];
		}

		internal bool IsValidDoubleHandler7(DoubleHandler7 doubleHandler710)
		{
			return doubleHandler710.IsValidReadOnlyDictionary(CoreModel2.GetReadOnlyDictionary3());
		}

		internal int CalculateValue(int value11)
		{
			if (CoreModel2.GetReadOnlyDictionary2() != null && CoreModel2.GetReadOnlyDictionary2().TryGetValue(value11, out var value12))
			{
				return value12;
			}
			return CoreModel2.GetNumber3();
		}

		internal bool Validate(int value12)
		{
			return CalculateValue(value12) < 0;
		}

		internal bool ValidateInt32(int value13)
		{
			int num = CalculateValue(value13);
			if (_value._dictionaryManager5.GetDictionary().TryGetValue(value13, out var value14))
			{
				return num >= value14;
			}
			return false;
		}
	}

	private readonly DictionaryManager5 _dictionaryManager5;

	private readonly Dictionary<string, int> _cache = new Dictionary<string, int>();

	private bool _isEnabled;

	private int _number;

	private int _number2;

	private int _number3;

	internal SyntheticCombinedPassService(DictionaryManager5 dictionaryManager5)
	{
		_dictionaryManager5 = dictionaryManager5 ?? throw new ArgumentNullException("scenario");
	}

	internal int GetNumber()
	{
		return _number;
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	internal int GetNumber2()
	{
		return _number2;
	}

	private void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	internal int GetNumber3()
	{
		return _number3;
	}

	private void SetNumber2(int value)
	{
		_number3 = value;
	}

	internal BootIdentityModel2 GetBootIdentityModel2()
	{
		int number = GetNumber3();
		SetNumber2(number + 1);
		return new BootIdentityModel2
		{
			PendingTransaction = _isEnabled,
			Values = new Dictionary<string, int>(_cache),
			Source = BoosterX.UI.UnavailableMode.Simulation
		};
	}

	internal void ResetState()
	{
		_cache.Clear();
		_isEnabled = false;
		SetNumber(0);
		SetNumberInt32(0);
		SetNumber2(0);
	}

	internal void CleanupResources(IReadOnlyDictionary<string, int> map)
	{
		foreach (KeyValuePair<string, int> item in map ?? new Dictionary<string, int>())
		{
			_cache[item.Key] = item.Value;
		}
	}

	internal void RunAction()
	{
		_isEnabled = true;
	}

	internal Task<GuidManager> ResolveGuidManagerAsync(IReadOnlyList<ControlModel> items, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		int number = GetNumber();
		SetNumber(number + 1);
		IReadOnlyList<ControlModel> items2 = items ?? Array.Empty<ControlModel>();
		TargetWheaMode targetWheaMode = ResolveTargetWheaMode(items2);
		object result = targetWheaMode switch
		{
			TargetWheaMode.ApplyRejected => ResolveGuidManager(items2), 
			TargetWheaMode.AmbiguousWrite => GetGuidManager(), 
			_ => ResolveGuidManagerControlModel(items2, targetWheaMode != TargetWheaMode.AppliedVectorMismatch), 
		};
		if (targetWheaMode != TargetWheaMode.AmbiguousWrite)
		{
			_isEnabled = false;
		}
		return Task.FromResult((GuidManager)result);
	}

	internal Task<ClassificationModel> ResolveClassificationModelAsync(CoreModel2 coreModel2, CancellationToken cancellationToken)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.CoreModel2 = coreModel2;
		closure0._value = this;
		cancellationToken.ThrowIfCancellationRequested();
		int number = GetNumber2();
		SetNumberInt32(number + 1);
		int normalizedCoreIndex = closure0.CoreModel2.Core.NormalizedCoreIndex;
		string text = string.Join(",", closure0.CoreModel2.GetReadOnlyList().OrderBy((int value3) => value3));
		string text2 = ((closure0.CoreModel2.GetReadOnlyDictionary2() == null) ? closure0.CoreModel2.GetNumber3().ToString() : string.Join(",", closure0.CoreModel2.GetReadOnlyList().OrderBy((int value4) => value4).Select((int value9) => value9 + "=" + closure0.CoreModel2.GetReadOnlyDictionary2()[value9])));
		string key = (closure0.CoreModel2.Baseline ? $"baseline:{normalizedCoreIndex}" : (closure0.CoreModel2.GetFlag2() ? "combined" : ((closure0.CoreModel2.GetLegacyMode() == LegacyMode.GlobalSanity) ? "global" : ((closure0.CoreModel2.GetReadOnlyList().Count > 0) ? ("group:" + text + "@" + text2) : $"{normalizedCoreIndex}:{closure0.CoreModel2.GetNumber3()}"))));
		Queue<TargetWheaMode> value14;
		TargetWheaMode targetWheaMode = ((_dictionaryManager5.GetDictionary2().TryGetValue(key, out value14) && value14.Count > 0) ? value14.Dequeue() : TargetWheaMode.None);
		if (targetWheaMode != 0)
		{
			return Task.FromResult(ResolveClassificationModel(targetWheaMode));
		}
		bool flag2;
		bool flag;
		if (flag2 = !(flag = _dictionaryManager5.GetList().Any((DoubleHandler7 doubleHandler710) => doubleHandler710.IsValidReadOnlyDictionary(closure0.CoreModel2.GetReadOnlyDictionary3()))))
		{
			bool flag3;
			if (!(flag3 = closure0.CoreModel2.Baseline || closure0.CoreModel2.GetFlag2() || closure0.CoreModel2.GetLegacyMode() == LegacyMode.GlobalSanity))
			{
				LegacyMode legacyMode = closure0.CoreModel2.GetLegacyMode();
				bool flag4 = (uint)(legacyMode - 10) <= 4u;
				flag3 = flag4;
			}
			flag2 = flag3;
		}
		double num;
		if (flag2)
		{
			if (closure0.CoreModel2.Baseline)
			{
				IReadOnlyDictionary<int, int> readOnlyDictionary = closure0.CoreModel2.GetReadOnlyDictionary2();
				if (readOnlyDictionary != null && readOnlyDictionary.Count > 0)
				{
					num = closure0.CoreModel2.GetReadOnlyDictionary2().Values.Average();
					goto IL_0283;
				}
			}
			num = 0.0;
			goto IL_0283;
		}
		IReadOnlyList<int> readOnlyList2;
		if (closure0.CoreModel2.GetReadOnlyList().Count <= 0)
		{
			IReadOnlyList<int> readOnlyList = new BoosterX.Core.SingleItemReadOnlyList<int>(normalizedCoreIndex);
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = closure0.CoreModel2.GetReadOnlyList();
		}
		IReadOnlyList<int> readOnlyList3 = readOnlyList2;
		bool flag5;
		bool flag6 = !(flag5 = flag || (readOnlyList3.Count > 1 && readOnlyList3.Any((int value12) => closure0.CalculateValue(value12) < 0) && _dictionaryManager5.GetHashSet().Contains(string.Join(",", readOnlyList3.OrderBy((int value5) => value5))))) && readOnlyList3.All(delegate(int value13)
		{
			int num6 = closure0.CalculateValue(value13);
			int value16;
			return closure0._value._dictionaryManager5.GetDictionary().TryGetValue(value13, out value16) && num6 >= value16;
		});
		int value15;
		double num2 = readOnlyList3.Average((int value11) => (closure0.CoreModel2.GetReadOnlyDictionary2() != null && closure0.CoreModel2.GetReadOnlyDictionary2().TryGetValue(value11, out value15)) ? value15 : closure0.CoreModel2.GetNumber3());
		double num3 = (_dictionaryManager5.GetNullable().HasValue ? Math.Max(num2, _dictionaryManager5.GetNullable().Value) : num2);
		return Task.FromResult(new ClassificationModel
		{
			Classification = ((!flag6) ? PassedMode.CandidateInstability : PassedMode.Passed),
			Status = ((!flag6) ? PassedMode2.CalculationMismatch : PassedMode2.Passed),
			Reason = (flag6 ? "SyntheticPass" : (flag5 ? "SyntheticGroupInteractionFailure" : "SyntheticBoundaryFailure")),
			Synthetic = true,
			WorkloadStage = "SyntheticCandidate",
			Performance = new StagesModel
			{
				RepeatedSamples = 2,
				TargetClockMhz = 4800.0 - num3 * 0.5,
				BlocksPerSecond = 100000.0 - num3 * _dictionaryManager5.GetAmount(),
				MaximumTemperatureCelsius = 70f,
				CalculationMismatches = ((!flag6) ? 1 : 0)
			}
		});
		IL_0283:
		double num4 = num;
		double num5 = (_dictionaryManager5.GetNullable().HasValue ? Math.Max(num4, _dictionaryManager5.GetNullable().Value) : num4);
		return Task.FromResult(new ClassificationModel
		{
			Classification = PassedMode.Passed,
			Status = PassedMode2.Passed,
			Reason = (closure0.CoreModel2.Baseline ? "SyntheticBaselinePass" : "SyntheticCombinedPass"),
			Synthetic = true,
			WorkloadStage = (closure0.CoreModel2.Baseline ? "SyntheticBaseline" : "SyntheticCombined"),
			Performance = new StagesModel
			{
				RepeatedSamples = 2,
				TargetClockMhz = 4800.0 - num5 * 0.5,
				BlocksPerSecond = 100000.0 - num5 * _dictionaryManager5.GetAmount(),
				MaximumTemperatureCelsius = 70f
			}
		});
	}

	private TargetWheaMode ResolveTargetWheaMode(IReadOnlyList<ControlModel> items)
	{
		if (items.Count == 0)
		{
			return TargetWheaMode.None;
		}
		ControlModel controlModel = items[0];
		string key = $"{controlModel.NormalizedCoreIndex}:{controlModel.Margin}";
		if (_dictionaryManager5.GetDictionary3().TryGetValue(key, out var value) && value.Count > 0)
		{
			return value.Dequeue();
		}
		return TargetWheaMode.None;
	}

	private GuidManager GetGuidManager()
	{
		_isEnabled = true;
		GuidManager guidManager = new GuidManager();
		guidManager.SetGuid(Guid.NewGuid());
		StatusModel2 statusModel = new StatusModel2();
		statusModel.Status = BoosterX.UI.BlockedMode.Failed;
		statusModel.SetText("SyntheticAmbiguousWrite");
		guidManager.SetStatusModel2(new BoosterX.Core.SingleItemReadOnlyList<StatusModel2>(statusModel));
		guidManager.SetFlag(enabled: true);
		return guidManager;
	}

	private static GuidManager ResolveGuidManager(IReadOnlyList<ControlModel> items)
	{
		GuidManager guidManager = new GuidManager();
		guidManager.SetGuid(Guid.NewGuid());
		guidManager.SetStatusModel2(items.Select(delegate(ControlModel controlModel6)
		{
			StatusModel2 statusModel = new StatusModel2();
			statusModel.SetControlModel(controlModel6);
			statusModel.Status = BoosterX.UI.BlockedMode.Blocked;
			statusModel.SetText("SyntheticApplyRejected");
			return statusModel;
		}).ToArray());
		guidManager.SetFlag(enabled: false);
		return guidManager;
	}

	private GuidManager ResolveGuidManagerControlModel(IReadOnlyList<ControlModel> items, bool flag)
	{
		if (flag)
		{
			foreach (ControlModel item in items)
			{
				_cache[FormatText(item)] = item.Margin;
			}
		}
		GuidManager guidManager = new GuidManager();
		guidManager.SetGuid(Guid.NewGuid());
		guidManager.SetStatusModel2(items.Select(delegate(ControlModel controlModel7)
		{
			StatusModel2 statusModel = new StatusModel2();
			statusModel.SetControlModel(controlModel7);
			statusModel.Status = BoosterX.UI.BlockedMode.Accepted;
			return statusModel;
		}).ToArray());
		guidManager.SetFlag(enabled: false);
		return guidManager;
	}

	private static string FormatText(ControlModel controlModel)
	{
		if (controlModel.Control != 0)
		{
			return BootIdentityModel2.FormatTextInt32(controlModel.CcdIndex, controlModel.CoreWithinCcd);
		}
		return "all";
	}

	private static ClassificationModel ResolveClassificationModel(TargetWheaMode targetWheaMode)
	{
		ClassificationModel classificationModel = new ClassificationModel();
		ClassificationModel classificationModel2 = classificationModel;
		PassedMode classification;
		switch (targetWheaMode)
		{
		case TargetWheaMode.OtherCoreWhea:
			classification = PassedMode.SystemInstabilityAmbiguous;
			break;
		case TargetWheaMode.TargetWhea:
		case TargetWheaMode.CalculationMismatch:
		case TargetWheaMode.Reboot:
			classification = PassedMode.CandidateInstability;
			break;
		case TargetWheaMode.TelemetryFailure:
			classification = PassedMode.InfrastructureFailure;
			break;
		case TargetWheaMode.ThermalAbort:
			classification = PassedMode.EnvironmentalAbort;
			break;
		case TargetWheaMode.Cancellation:
			classification = PassedMode.Cancelled;
			break;
		default:
			classification = PassedMode.InfrastructureFailure;
			break;
		case TargetWheaMode.UnknownBaseline:
			classification = PassedMode.InfrastructureFailure;
			break;
		case TargetWheaMode.ContradictoryPass:
		case TargetWheaMode.PerformanceRegression:
		case TargetWheaMode.ThermalRegression:
		case TargetWheaMode.InsufficientPerformanceEvidence:
			classification = PassedMode.Passed;
			break;
		}
		classificationModel2.Classification = classification;
		ClassificationModel classificationModel3 = classificationModel;
		PassedMode2 value;
		switch (targetWheaMode)
		{
		case TargetWheaMode.TargetWhea:
		case TargetWheaMode.OtherCoreWhea:
			value = PassedMode2.WheaError;
			break;
		case TargetWheaMode.CalculationMismatch:
			value = PassedMode2.CalculationMismatch;
			break;
		case TargetWheaMode.Reboot:
			value = PassedMode2.InterruptedByReboot;
			break;
		case TargetWheaMode.ThermalAbort:
			value = PassedMode2.ThermalAbort;
			break;
		case TargetWheaMode.Cancellation:
			value = PassedMode2.Cancelled;
			break;
		default:
			value = PassedMode2.EvidenceInsufficient;
			break;
		case TargetWheaMode.TelemetryFailure:
		case TargetWheaMode.UnknownBaseline:
			value = PassedMode2.TelemetryInsufficient;
			break;
		case TargetWheaMode.ContradictoryPass:
		case TargetWheaMode.PerformanceRegression:
		case TargetWheaMode.ThermalRegression:
		case TargetWheaMode.InsufficientPerformanceEvidence:
			value = PassedMode2.Passed;
			break;
		}
		classificationModel3.Status = value;
		classificationModel.Reason = "Synthetic" + targetWheaMode;
		classificationModel.Synthetic = true;
		classificationModel.WorkloadStage = "Synthetic" + targetWheaMode;
		ClassificationModel classificationModel4 = classificationModel;
		classificationModel4.Performance = targetWheaMode switch
		{
			TargetWheaMode.PerformanceRegression => new StagesModel
			{
				RepeatedSamples = 2,
				TargetClockMhz = 4200.0,
				BlocksPerSecond = 82000.0,
				MaximumTemperatureCelsius = 70f
			}, 
			TargetWheaMode.ThermalRegression => new StagesModel
			{
				RepeatedSamples = 2,
				TargetClockMhz = 4800.0,
				BlocksPerSecond = 100000.0,
				MaximumTemperatureCelsius = 82f
			}, 
			TargetWheaMode.InsufficientPerformanceEvidence => new StagesModel
			{
				RepeatedSamples = 1,
				MaximumTemperatureCelsius = 70f
			}, 
			_ => null, 
		};
		return classificationModel;
	}
}
