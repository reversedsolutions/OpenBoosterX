using System;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ScreenPassedService
{
	private readonly AmdAutoCoSearchPolicyService __value;

	internal ScreenPassedService(AmdAutoCoSearchPolicyService input = null)
	{
		__value = input ?? new AmdAutoCoSearchPolicyService();
		__value.RunAction();
	}

	internal RecommendedValueModel ResolveRecommendedValueModel(NormalizedCoreIndexModel normalizedCoreIndexModel)
	{
		if (normalizedCoreIndexModel == null)
		{
			throw new ArgumentNullException("core");
		}
		RecommendedValueModel recommendedValueModel = new RecommendedValueModel();
		recommendedValueModel.SetNumber(normalizedCoreIndexModel.NormalizedCoreIndex);
		recommendedValueModel.SetInt32(normalizedCoreIndexModel.CcdIndex);
		recommendedValueModel.SetInt322(normalizedCoreIndexModel.CoreIndexWithinCcd);
		recommendedValueModel.SetInt323(normalizedCoreIndexModel.SmuCoreSelector);
		return recommendedValueModel;
	}

	internal void ApplyRecommendedValueModel(RecommendedValueModel recommendedValueModel, int count)
	{
		if (recommendedValueModel == null)
		{
			throw new ArgumentNullException("core");
		}
		if (__value.GetBoosterXOptionKind33() == (BoosterXOptionKind33)1)
		{
			recommendedValueModel.SetNullable3(count);
		}
		recommendedValueModel.State = NotStartedMode2.Searching;
	}

	internal void ApplyRecommendedValueModel2(RecommendedValueModel recommendedValueModel, ValidationTierModel validationTierModel)
	{
		recommendedValueModel.SetNullable2(validationTierModel.Candidate);
		AddEntry(recommendedValueModel, validationTierModel);
		if (validationTierModel.Classification == PassedMode.Passed && !recommendedValueModel.GetFlag6())
		{
			recommendedValueModel.SetNullable3(validationTierModel.Candidate);
			recommendedValueModel.SetNullable2(null);
			recommendedValueModel.State = NotStartedMode2.Searching;
			recommendedValueModel.SetCandidateMode2(CandidateMode2.ScreenPassed);
			recommendedValueModel.GetList().Single((CandidateModeManager candidateModeM9) => candidateModeM9.GetNumber() == validationTierModel.Candidate).SetCandidateMode2(CandidateMode2.ScreenPassed);
		}
	}

	internal int CalculateValue(int value)
	{
		return Math.Min(__value.GetNumber9(), value + Math.Max(__value.GetNumber4(), __value.GetNumber2() / __value.GetNumber4() * __value.GetNumber4()));
	}

	internal int CalculateValueRecommendedValueModel(RecommendedValueModel recommendedValueModel, Zen3Mode zen3Mode)
	{
		return Math.Max(CalculateValueZen3ModeManager(CcdIndexHelper.ResolveZen3ModeManager(zen3Mode)), Math.Min(__value.GetNumber9(), recommendedValueModel.GetNullable2() ?? __value.GetNumber()));
	}

	private int CalculateValueZen3ModeManager(Zen3ModeManager zen3ModeManager)
	{
		return Math.Max(__value.GetNullable2() ?? zen3ModeManager.GetNumber(), __value.GetNullable().GetValueOrDefault(int.MinValue));
	}

	internal int? ResolveInt32(RecommendedValueModel recommendedValueModel, Zen3Mode zen3Mode)
	{
		if (recommendedValueModel == null)
		{
			throw new ArgumentNullException("core");
		}
		NotStartedMode2 state = recommendedValueModel.State;
		if ((uint)(state - 5) <= 1u)
		{
			return null;
		}
		if (recommendedValueModel.State == NotStartedMode2.BaselineRequired)
		{
			return null;
		}
		if (recommendedValueModel.GetList().Count >= __value.GetNumber7() && !recommendedValueModel.GetNullable6().HasValue)
		{
			if (__value.GetFlag() && recommendedValueModel.GetNullable7().HasValue && !recommendedValueModel.GetNullable6().HasValue)
			{
				ApplyRecommendedValueModel3(recommendedValueModel, recommendedValueModel.GetNullable7().Value);
				return null;
			}
			recommendedValueModel.State = NotStartedMode2.Aborted;
			return null;
		}
		Zen3ModeManager zen3ModeManager = CcdIndexHelper.ResolveZen3ModeManager(zen3Mode);
		int num = CalculateValueZen3ModeManager(zen3ModeManager);
		if (__value.GetBoosterXOptionKind33() == (BoosterXOptionKind33)1)
		{
			return ResolveInt32RecommendedValueModel(recommendedValueModel, zen3ModeManager);
		}
		int num2;
		if (recommendedValueModel.GetNullable6().HasValue)
		{
			num2 = recommendedValueModel.GetNullable6().Value;
		}
		else if (!recommendedValueModel.GetNullable7().HasValue && !recommendedValueModel.GetNullable8().HasValue)
		{
			num2 = Math.Max(num, Math.Min(__value.GetNumber9(), recommendedValueModel.GetNullable2() ?? __value.GetNumber()));
		}
		else if (recommendedValueModel.GetNullable7().HasValue && !recommendedValueModel.GetNullable8().HasValue)
		{
			num2 = ((__value.GetBoosterXOptionKind33() != (BoosterXOptionKind33)2) ? Math.Max(num, recommendedValueModel.GetNullable7().Value - Math.Max(__value.GetNumber4(), __value.GetNumber2())) : (recommendedValueModel.GetFlag3() ? num : (num + (recommendedValueModel.GetNullable7().Value - num) / (2 * __value.GetNumber4()) * __value.GetNumber4())));
			recommendedValueModel.SetFlag2(enabled: true);
			if (num2 == recommendedValueModel.GetNullable7())
			{
				recommendedValueModel.SetFlag(recommendedValueModel.GetNullable7() == num);
				ApplyRecommendedValueModel3(recommendedValueModel, recommendedValueModel.GetNullable7().Value);
				return null;
			}
		}
		else if (!recommendedValueModel.GetNullable7().HasValue)
		{
			num2 = Math.Min(__value.GetNumber9(), CalculateValueInt32(recommendedValueModel.GetNullable8().Value));
			if (num2 == recommendedValueModel.GetNullable8() || num2 > __value.GetNumber9())
			{
				recommendedValueModel.State = NotStartedMode2.Aborted;
				return null;
			}
		}
		else
		{
			int num3 = Math.Abs(recommendedValueModel.GetNullable8().Value - recommendedValueModel.GetNullable7().Value);
			if (num3 <= Math.Max(__value.GetNumber4(), __value.GetNumber3()))
			{
				ApplyRecommendedValueModel3(recommendedValueModel, recommendedValueModel.GetNullable7().Value);
				return null;
			}
			int num4 = ((__value.GetBoosterXOptionKind33() == (BoosterXOptionKind33)2) ? Math.Max(__value.GetNumber4(), num3 / (2 * __value.GetNumber4()) * __value.GetNumber4()) : Math.Max(__value.GetNumber4(), (num3 > 2 * __value.GetNumber4()) ? (2 * __value.GetNumber4()) : __value.GetNumber4()));
			num2 = recommendedValueModel.GetNullable7().Value - num4;
			if (num2 == recommendedValueModel.GetNullable7() || num2 == recommendedValueModel.GetNullable8())
			{
				ApplyRecommendedValueModel3(recommendedValueModel, recommendedValueModel.GetNullable7().Value);
				return null;
			}
		}
		num2 = num + (num2 - num) / __value.GetNumber4() * __value.GetNumber4();
		recommendedValueModel.SetCandidateMode2(CandidateMode2.Candidate);
		recommendedValueModel.SetNullable2(num2);
		recommendedValueModel.State = NotStartedMode2.CandidatePending;
		return num2;
	}

	internal void AddEntry(RecommendedValueModel recommendedValueModel, ValidationTierModel validationTierModel)
	{
		if (recommendedValueModel != null && validationTierModel != null)
		{
			if (recommendedValueModel.GetNullable6() != validationTierModel.Candidate)
			{
				throw new InvalidOperationException("Evidence does not match the pending candidate.");
			}
			CandidateModeManager candidateModeManager = recommendedValueModel.GetList().FirstOrDefault((CandidateModeManager candidateModeM6) => candidateModeM6.GetNumber() == validationTierModel.Candidate);
			if (candidateModeManager == null)
			{
				CandidateModeManager candidateModeManager2 = new CandidateModeManager();
				candidateModeManager2.SetNumber(validationTierModel.Candidate);
				candidateModeManager = candidateModeManager2;
				recommendedValueModel.GetList().Add(candidateModeManager);
			}
			candidateModeManager.SetNoRegressionDetectedMode(validationTierModel.PerformanceComparison);
			candidateModeManager.SetTextString(validationTierModel.Applied?.VectorFingerprint);
			candidateModeManager.SetUnavailableMode(validationTierModel.Applied?.VectorSource ?? BoosterX.UI.UnavailableMode.Unavailable);
			candidateModeManager.SetText2(validationTierModel.Applied?.WorkloadSignature);
			candidateModeManager.SetCandidateMode2((validationTierModel.Classification != 0) ? ((validationTierModel.Classification == PassedMode.CandidateInstability) ? CandidateMode2.Failed : CandidateMode2.Inconclusive) : CandidateMode2.Candidate);
			if (validationTierModel.Classification != 0)
			{
				candidateModeManager.SetText(validationTierModel.Reason);
			}
			switch (validationTierModel.Classification)
			{
			case PassedMode.Passed:
			{
				CandidateModeManager candidateModeManager6 = candidateModeManager;
				int number = candidateModeManager6.GetNumber2();
				candidateModeManager6.SetNumberInt32(number + 1);
				if (candidateModeManager.GetNumber3() <= 0 && (!recommendedValueModel.GetNullable8().HasValue || validationTierModel.Candidate > recommendedValueModel.GetNullable8().Value))
				{
					if (candidateModeManager.GetNumber2() >= __value.GetNumber5())
					{
						candidateModeManager.SetCandidateMode2(CandidateMode2.ScreenPassed);
						recommendedValueModel.SetNullable(recommendedValueModel.GetNullable7());
						recommendedValueModel.SetNullable3(CreateInt322(recommendedValueModel.GetNullable7(), validationTierModel.Candidate));
						recommendedValueModel.SetNullable2(null);
						recommendedValueModel.State = NotStartedMode2.Searching;
					}
				}
				else
				{
					recommendedValueModel.SetFlag5(enabled: true);
					candidateModeManager.SetCandidateMode2(CandidateMode2.Inconclusive);
					CandidateModeManager candidateModeManager7 = candidateModeManager;
					number = candidateModeManager7.GetNumber4();
					candidateModeManager7.SetNumber3(number + 1);
					recommendedValueModel.SetNullable4(CreateInt32(recommendedValueModel.GetNullable8(), validationTierModel.Candidate));
					recommendedValueModel.State = ((candidateModeManager.GetNumber4() >= __value.GetNumber8()) ? NotStartedMode2.Aborted : NotStartedMode2.CandidatePending);
				}
				break;
			}
			case PassedMode.CandidateInstability:
			{
				CandidateModeManager candidateModeManager5 = candidateModeManager;
				int number = candidateModeManager5.GetNumber3();
				candidateModeManager5.SetNumber2(number + 1);
				recommendedValueModel.SetFlag5(recommendedValueModel.GetFlag6() | (candidateModeManager.GetNumber2() > 0));
				recommendedValueModel.SetNullable4(CreateInt32(recommendedValueModel.GetNullable8(), validationTierModel.Candidate));
				if (recommendedValueModel.GetNullable7() <= validationTierModel.Candidate)
				{
					recommendedValueModel.SetNullable3(recommendedValueModel.GetList().Where((CandidateModeManager candidateModeM7) => candidateModeM7.GetNumber() > validationTierModel.Candidate && candidateModeM7.GetNumber2() >= __value.GetNumber5() && candidateModeM7.GetNumber3() == 0).Select((Func<CandidateModeManager, int?>)((CandidateModeManager candidateModeM3) => candidateModeM3.GetNumber()))
						.OrderBy((int? value4) => value4)
						.FirstOrDefault());
				}
				recommendedValueModel.SetNullable2(null);
				recommendedValueModel.State = NotStartedMode2.Searching;
				break;
			}
			case PassedMode.SystemInstabilityAmbiguous:
			{
				CandidateModeManager candidateModeManager8 = candidateModeManager;
				int number = candidateModeManager8.GetNumber4();
				candidateModeManager8.SetNumber3(number + 1);
				recommendedValueModel.SetFlag5(enabled: true);
				recommendedValueModel.State = ((candidateModeManager.GetNumber4() >= __value.GetNumber8()) ? NotStartedMode2.Aborted : NotStartedMode2.CandidatePending);
				break;
			}
			case PassedMode.InfrastructureFailure:
			{
				CandidateModeManager candidateModeManager4 = candidateModeManager;
				int number = candidateModeManager4.GetNumber5();
				candidateModeManager4.SetNumber4(number + 1);
				recommendedValueModel.State = ((candidateModeManager.GetNumber5() >= __value.GetNumber8()) ? NotStartedMode2.Aborted : NotStartedMode2.CandidatePending);
				break;
			}
			case PassedMode.EnvironmentalAbort:
			{
				CandidateModeManager candidateModeManager3 = candidateModeManager;
				int number = candidateModeManager3.GetNumber6();
				candidateModeManager3.SetNumber5(number + 1);
				recommendedValueModel.State = NotStartedMode2.Aborted;
				break;
			}
			case PassedMode.Cancelled:
				recommendedValueModel.State = NotStartedMode2.Aborted;
				break;
			}
			if (recommendedValueModel.State == NotStartedMode2.Aborted)
			{
				recommendedValueModel.SetCandidateMode2(CandidateMode2.Inconclusive);
			}
			return;
		}
		throw new ArgumentNullException((recommendedValueModel == null) ? "core" : "evidence");
	}

	private void ApplyRecommendedValueModel3(RecommendedValueModel recommendedValueModel, int count)
	{
		recommendedValueModel.State = NotStartedMode2.BoundaryFound;
		recommendedValueModel.RecommendedValue = count;
		recommendedValueModel.SetNullable5(Math.Min(__value.GetNumber9(), count + __value.GetNumber6()));
		recommendedValueModel.SetNullable5(recommendedValueModel.GetNullable9() - (recommendedValueModel.GetNullable9().Value - __value.GetNullable().GetValueOrDefault(count)) % __value.GetNumber4());
		recommendedValueModel.SetTextString(recommendedValueModel.GetFlag() ? "BoundaryCensoredAtLowerBound" : "ScreenPassed");
		recommendedValueModel.SetCandidateMode2(CandidateMode2.ScreenPassed);
		recommendedValueModel.State = NotStartedMode2.CoreQualified;
	}

	private int? ResolveInt32RecommendedValueModel(RecommendedValueModel recommendedValueModel, Zen3ModeManager zen3ModeManager)
	{
		int valueOrDefault = recommendedValueModel.GetNullable7().GetValueOrDefault();
		int num = recommendedValueModel.GetNullable8() ?? CalculateValueZen3ModeManager(zen3ModeManager);
		int num2 = Math.Abs(valueOrDefault);
		int num3 = Math.Abs(num);
		if (num3 > num2 && num3 - num2 > __value.GetNumber3())
		{
			int num4 = -((num2 + num3) / 2);
			if (num4 != valueOrDefault && num4 != num)
			{
				recommendedValueModel.SetNullable2(num4);
				recommendedValueModel.State = NotStartedMode2.CandidatePending;
				return num4;
			}
			ApplyRecommendedValueModel3(recommendedValueModel, valueOrDefault);
			return null;
		}
		ApplyRecommendedValueModel3(recommendedValueModel, valueOrDefault);
		return null;
	}

	private static int CalculateValueInt32(int value)
	{
		if (value >= -1)
		{
			return 0;
		}
		return (int)Math.Ceiling((double)value / 2.0);
	}

	private static int? CreateInt32(int? value, int count)
	{
		if (value.HasValue && count <= value.Value)
		{
			return value;
		}
		return count;
	}

	private static int? CreateInt322(int? value, int count)
	{
		if (value.HasValue && count >= value.Value)
		{
			return value;
		}
		return count;
	}
}
