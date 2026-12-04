using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;

namespace BoosterX.Core;

internal sealed class AlgorithmVersionModel
{
	internal static readonly TimeSpan _duration = TimeSpan.FromHours(24.0);

	public string AlgorithmVersion { get; set; } = "AdaptiveVectorDescent-2";


	[JsonIgnore]
	public int Count => 6;

	[JsonIgnore]
	public int Count2 => Math.Min(8, CandidateSeconds);

	[JsonIgnore]
	public int Count3 => 2;

	[JsonIgnore]
	public int Count4
	{
		get
		{
			if (Mode != 0)
			{
				return Math.Max(8, FinalPerCoreSeconds);
			}
			return 4;
		}
	}

	[JsonIgnore]
	public int Count5
	{
		get
		{
			if (Mode != AmdAutoCoPreset.Thorough)
			{
				return 1;
			}
			return 3;
		}
	}

	[JsonIgnore]
	public int Count6
	{
		get
		{
			if (Mode != 0)
			{
				if (Mode != AmdAutoCoPreset.Thorough)
				{
					return 300;
				}
				return 900;
			}
			return 60;
		}
	}

	[JsonIgnore]
	public int Count7 => 1;

	[JsonIgnore]
	public int Count8 => ConfirmationRounds;

	[JsonIgnore]
	public int Count9
	{
		get
		{
			if (Mode != AmdAutoCoPreset.Thorough)
			{
				return (Mode != AmdAutoCoPreset.Fast) ? 1 : 0;
			}
			return 4;
		}
	}

	[JsonIgnore]
	public int Count10
	{
		get
		{
			if (Mode != 0)
			{
				if (Mode != AmdAutoCoPreset.Thorough)
				{
					return 16;
				}
				return 24;
			}
			return 3;
		}
	}

	[JsonIgnore]
	public int Count11
	{
		get
		{
			if (Mode != AmdAutoCoPreset.Thorough)
			{
				return (Mode != AmdAutoCoPreset.Fast) ? 1 : 0;
			}
			return 3;
		}
	}

	[JsonIgnore]
	public double Amount => 1.0;

	[JsonIgnore]
	public float Amount2 => 15f;

	public int Version { get; set; } = 1;


	public AmdAutoCoPreset Mode { get; set; } = AmdAutoCoPreset.Recommended;


	public AmdOptimizationObjective Objective { get; set; }

	public AmdAutoCoStartStrategy StartStrategy { get; set; }

	public IReadOnlyDictionary<string, int> PreviousValidatedVector { get; set; }

	public int? BackendMinimumCo { get; set; }

	public int? BackendMaximumCo { get; set; }

	public int BackendStep { get; set; } = 1;


	public int MinimumCo { get; set; } = -30;


	public int MaximumCo { get; set; }

	public int InitialCo { get; set; } = -10;


	public int InitialStep { get; set; } = 5;


	public int RefinementStep { get; set; } = 1;


	public int SafetyMargin { get; set; } = 3;


	public int ConfirmationRounds { get; set; } = 2;


	public int CandidateSeconds { get; set; } = 6;


	public int FinalPerCoreSeconds { get; set; } = 15;


	public int CombinedSeconds { get; set; } = 30;


	public int CombinedRounds { get; set; } = 1;


	public bool IncludeMixed { get; set; }

	public bool IncludeHeavy { get; set; }

	public int? MaximumTemperatureCelsius { get; set; }

	public bool ConservativeRepeat { get; set; }

	[JsonIgnore]
	public int Count12 => 24;

	[JsonIgnore]
	public TimeSpan Duration
	{
		get
		{
			AmdAutoCoPreset mode = Mode;
			bool flag = (uint)(mode - 2) <= 1u;
			return TimeSpan.FromHours(flag ? 4 : 2);
		}
	}

	[JsonIgnore]
	public int Count13 => 512;

	[JsonIgnore]
	public string Name
	{
		get
		{
			using SHA256 sHA = SHA256.Create();
			return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject2(this) + "|validation=" + 7))).Replace("-", string.Empty).ToLowerInvariant();
		}
	}

	internal string GetText()
	{
		if (Version == 1 && !(AlgorithmVersion != "AdaptiveVectorDescent-2") && Enum.IsDefined(typeof(AmdAutoCoPreset), Mode))
		{
			if (!Enum.IsDefined(typeof(AmdOptimizationObjective), Objective))
			{
				return "AmdAutoConfigObjective";
			}
			if (MinimumCo >= (BackendMinimumCo ?? CcdIndexHelper.ResolveZen3ModeManager(Zen3Mode.Zen5).GetNumber()) && MinimumCo < MaximumCo && MaximumCo <= 0 && InitialCo >= MinimumCo && InitialCo <= MaximumCo && InitialCo < 0 && BackendStep >= 1 && (!BackendMinimumCo.HasValue || (MinimumCo >= BackendMinimumCo.Value && !(MaximumCo > BackendMaximumCo) && (MinimumCo - BackendMinimumCo.Value) % BackendStep == 0 && (MaximumCo - BackendMinimumCo.Value) % BackendStep == 0 && (InitialCo - BackendMinimumCo.Value) % BackendStep == 0)))
			{
				if (Enum.IsDefined(typeof(AmdAutoCoStartStrategy), StartStrategy) && (StartStrategy != AmdAutoCoStartStrategy.PreviousValidated || (PreviousValidatedVector != null && PreviousValidatedVector.Count != 0 && !PreviousValidatedVector.Values.Any(Validate))))
				{
					if (InitialStep >= 1 && InitialStep <= 10 && RefinementStep >= 1 && RefinementStep <= InitialStep && SafetyMargin >= 0 && SafetyMargin <= 10)
					{
						if (CandidateSeconds >= 4 && CandidateSeconds <= 60 && FinalPerCoreSeconds >= 15 && FinalPerCoreSeconds <= 120 && CombinedSeconds >= 30 && CombinedSeconds <= 300)
						{
							if (ConfirmationRounds >= 1 && ConfirmationRounds <= 4 && CombinedRounds >= 1 && CombinedRounds <= 4)
							{
								bool flag;
								switch (MaximumTemperatureCelsius)
								{
								default:
									flag = true;
									break;
								case null:
								case 60:
								case 61:
								case 62:
								case 63:
								case 64:
								case 65:
								case 66:
								case 67:
								case 68:
								case 69:
								case 70:
								case 71:
								case 72:
								case 73:
								case 74:
								case 75:
								case 76:
								case 77:
								case 78:
								case 79:
								case 80:
								case 81:
								case 82:
								case 83:
								case 84:
								case 85:
								case 86:
								case 87:
								case 88:
								case 89:
								case 90:
								case 91:
								case 92:
								case 93:
								case 94:
								case 95:
									flag = false;
									break;
								}
								if (flag)
								{
									return "AmdAutoConfigTemperature";
								}
								return null;
							}
							return "AmdAutoConfigRounds";
						}
						return "AmdAutoConfigDuration";
					}
					return "AmdAutoConfigSearch";
				}
				return "AmdAutoConfigStartStrategy";
			}
			return "AmdAutoConfigBackendRange";
		}
		return "AmdAutoConfigVersion";
	}

	internal AlgorithmVersionModel ResolveAlgorithmVersionModel(MinimumModel2 minimumModel2, AmdAutoCoStartStrategy amdAutoCoStartStrategy, bool flag2, IReadOnlyDictionary<string, int> map)
	{
		if (minimumModel2 != null && minimumModel2.Minimum < 0L && minimumModel2.Maximum >= 0L && minimumModel2.Step >= 1L && minimumModel2.Minimum >= -2147483648L && minimumModel2.Maximum <= 2147483647L && minimumModel2.Step <= 2147483647L)
		{
			if (amdAutoCoStartStrategy == AmdAutoCoStartStrategy.Accelerated && !flag2)
			{
				throw new ArgumentException("AmdAutoConfigStartStrategy");
			}
			JObject jObject = JObject.Create3(this);
			jObject["BackendMinimumCo"] = minimumModel2.Minimum;
			jObject["BackendMaximumCo"] = Math.Min(0L, minimumModel2.Maximum);
			jObject["BackendStep"] = minimumModel2.Step;
			jObject["StartStrategy"] = (int)amdAutoCoStartStrategy;
			if (Mode != AmdAutoCoPreset.Custom)
			{
				jObject["MinimumCo"] = minimumModel2.Minimum;
				jObject["MaximumCo"] = 0;
			}
			int num = jObject["MinimumCo"].Value<int>();
			int val = jObject["MaximumCo"].Value<int>();
			int val2 = ((amdAutoCoStartStrategy == AmdAutoCoStartStrategy.Accelerated) ? (-20) : ((Mode == AmdAutoCoPreset.Custom) ? InitialCo : (-10)));
			if (Mode != AmdAutoCoPreset.Custom || amdAutoCoStartStrategy == AmdAutoCoStartStrategy.Accelerated)
			{
				val2 = Math.Max(num, Math.Min(val, val2));
				val2 = num + (val2 - num) / (int)minimumModel2.Step * (int)minimumModel2.Step;
				jObject["InitialCo"] = val2;
			}
			jObject["PreviousValidatedVector"] = ((map == null) ? null : JObject.Create3(new SortedDictionary<string, int>(map.ToDictionary((KeyValuePair<string, int> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<string, int> keyValuePair4) => keyValuePair4.Value))));
			AlgorithmVersionModel algorithmVersionModel = jObject.Compute3<AlgorithmVersionModel>();
			algorithmVersionModel.RunAction();
			return algorithmVersionModel;
		}
		throw new ArgumentException("AmdAutoConfigBackendRange");
	}

	internal void RunAction()
	{
		string text = GetText();
		if (text != null)
		{
			throw new ArgumentException(text);
		}
	}

	internal AmdAutoCoSearchPolicyService ResolveAmdAutoCoSearchPolicyService(bool enabled)
	{
		RunAction();
		AmdAutoCoSearchPolicyService amdAutoCoSearchPolicyService = new AmdAutoCoSearchPolicyService();
		amdAutoCoSearchPolicyService.SetInt32(MinimumCo);
		amdAutoCoSearchPolicyService.SetNumber8(MaximumCo);
		amdAutoCoSearchPolicyService.SetNumber(InitialCo);
		amdAutoCoSearchPolicyService.SetInt322(BackendMinimumCo);
		amdAutoCoSearchPolicyService.SetNumberInt32(InitialStep);
		amdAutoCoSearchPolicyService.SetNumber2(RefinementStep);
		amdAutoCoSearchPolicyService.SetNumber5(SafetyMargin);
		amdAutoCoSearchPolicyService.SetNumber3(BackendStep);
		amdAutoCoSearchPolicyService.SetBoosterXOptionKind33((BoosterXOptionKind33)2);
		amdAutoCoSearchPolicyService.SetNumber4(1);
		amdAutoCoSearchPolicyService.SetNumber6(enabled ? 2 : Count12);
		amdAutoCoSearchPolicyService.SetFlag(enabled);
		return amdAutoCoSearchPolicyService;
	}

	internal TimeSpanManager4 GetTimeSpanManager4()
	{
		TimeSpanManager4 timeSpanManager = new TimeSpanManager4();
		timeSpanManager.SetTimeSpan4(TimeSpan.FromSeconds(CandidateSeconds));
		timeSpanManager.SetTimeSpan5(TimeSpan.FromSeconds(CandidateSeconds));
		timeSpanManager.SetTimeSpan6(TimeSpan.FromSeconds(CandidateSeconds));
		timeSpanManager.SetTimeSpan7(TimeSpan.FromSeconds(FinalPerCoreSeconds));
		timeSpanManager.SetTimeSpan8(TimeSpan.FromSeconds(CombinedSeconds));
		return timeSpanManager;
	}

	internal double CalculateValue(int? value, int? count)
	{
		double num = Math.Max(BackendStep, RefinementStep);
		double val = ((!value.HasValue || !count.HasValue) ? (2.0 + Math.Log(1.0 + (double)Math.Max(0, (value ?? InitialCo) - MinimumCo) / num, 2.0) + (double)Math.Max(0, MaximumCo - (value ?? InitialCo)) / (double)Math.Max(BackendStep, InitialStep)) : Math.Max(1.0, Math.Ceiling(Math.Log(Math.Max(1.0, (double)Math.Abs(value.Value - count.Value) / num), 2.0))));
		return Math.Min(Count12, val);
	}

	internal TimeSpan ResolveTimeSpan(int value, NormalizedCoreIndexModelManager input1)
	{
		TimeSpan timeSpan = TimeSpan.FromMinutes(Math.Max(Duration.TotalMinutes, Math.Ceiling(Math.Max(ResolveValueTuple(value, input1).Item2, CalculateValueInt32(value, input1)) * 1.5 + 5.0)));
		if (timeSpan > _duration)
		{
			throw new ArgumentException("AmdAutoConfigSessionDuration");
		}
		return timeSpan;
	}

	internal (double, double) ResolveValueTuple(int value, NormalizedCoreIndexModelManager input1)
	{
		RunAction();
		input1 = HighBoostHelper.ResolveNormalizedCoreIndexModelManager(value, input1);
		int count = input1.GetReadOnlyList().Count;
		double num = HighBoostHelper.CalculateValue(input1, this, flag2: false);
		double num2 = HighBoostHelper.CalculateValue(input1, this, flag2: true) * (double)Count8;
		double num3 = (double)(2 * Count2 + count * 4 * CandidateSeconds) + 2.0 * num + (double)(count * ConfirmationRounds * 2 * CandidateSeconds) + 4.0 * num + HighBoostHelper.CalculateValue3(input1, this);
		return ((num3 + num2) / 60.0, (num3 + CalculateValueNormalizedCoreIndexModelManager(input1, count, null, null)) / 60.0);
	}

	internal double CalculateValueNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input, int count, int? count2, int? count3)
	{
		if (count <= 0)
		{
			return 0.0;
		}
		double num;
		if (StartStrategy == AmdAutoCoStartStrategy.PreviousValidated)
		{
			IReadOnlyDictionary<string, int> previousValidatedVector = PreviousValidatedVector;
			if (previousValidatedVector != null && previousValidatedVector.Count > 0 && !count2.HasValue)
			{
				num = PreviousValidatedVector.Values.Max((Func<int, double>)CreateDouble);
				goto IL_005e;
			}
		}
		num = CalculateValue(count2, count3);
		goto IL_005e;
		IL_005e:
		double num2 = Math.Ceiling(Math.Log(Math.Max(1, count), 2.0));
		double num3 = HighBoostHelper.CalculateValue(input, this, flag2: false);
		double num4 = HighBoostHelper.CalculateValue(input, this, flag2: true) * (double)Count8;
		return (num + 2.0 * num2 + (double)Count9) * 2.0 * num3 + Math.Max(1.0, num2) * num4;
	}

	private double CalculateValueInt32(int value, NormalizedCoreIndexModelManager input1)
	{
		RunAction();
		input1 = HighBoostHelper.ResolveNormalizedCoreIndexModelManager(value, input1);
		int count = input1.GetReadOnlyList().Count;
		double num = HighBoostHelper.CalculateValue3(input1, this);
		double num2 = 2 * Count2 + count * 4 * CandidateSeconds;
		double num3;
		if (StartStrategy == AmdAutoCoStartStrategy.PreviousValidated)
		{
			IReadOnlyDictionary<string, int> previousValidatedVector = PreviousValidatedVector;
			if (previousValidatedVector != null && previousValidatedVector.Count == count)
			{
				num3 = PreviousValidatedVector.Values.Sum((Func<int, double>)CreateDoubleInt32);
				goto IL_0090;
			}
		}
		num3 = (double)count * CalculateValue(null, null);
		goto IL_0090;
		IL_0090:
		double num4 = num3;
		double num5 = 5 * CandidateSeconds * Count8;
		double num6 = count * ConfirmationRounds * 2 * CandidateSeconds + 8 * CandidateSeconds;
		return (num2 + num4 * ((double)(4 * CandidateSeconds) + num5) + num + num6) / 60.0;
	}

	private bool Validate(int value)
	{
		if (value >= MinimumCo && value <= MaximumCo)
		{
			return (value - MinimumCo) % BackendStep != 0;
		}
		return true;
	}

	private double CreateDouble(int value)
	{
		return CalculateValue(value, null);
	}

	private double CreateDoubleInt32(int value)
	{
		return CalculateValue(value, null);
	}
}
