using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;

namespace BoosterX.Core;

internal static class AlgorithmVersionModelHelper
{
	internal static AlgorithmVersionModel ResolveAlgorithmVersionModel(AmdAutoCoPreset amdAutoCoPreset)
	{
		return amdAutoCoPreset switch
		{
			AmdAutoCoPreset.Fast => new AlgorithmVersionModel
			{
				Mode = amdAutoCoPreset,
				SafetyMargin = 5,
				ConfirmationRounds = 1,
				CandidateSeconds = 4
			}, 
			AmdAutoCoPreset.Recommended => new AlgorithmVersionModel(), 
			AmdAutoCoPreset.Thorough => new AlgorithmVersionModel
			{
				Mode = amdAutoCoPreset,
				CandidateSeconds = 6,
				ConfirmationRounds = 3,
				IncludeMixed = true,
				IncludeHeavy = true,
				ConservativeRepeat = true,
				FinalPerCoreSeconds = 30,
				CombinedSeconds = 60,
				CombinedRounds = 2
			}, 
			_ => throw new ArgumentOutOfRangeException("preset"), 
		};
	}
}
