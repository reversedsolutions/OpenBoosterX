namespace BoosterX.Core;

internal static class PerformanceRegressionHelper
{
	internal static ClassificationModel ResolveClassificationModel(ClassificationModel classificationModel, StagesModel stagesModel, NoRegressionDetectedMode noRegressionDetectedMode, VersionModel15 versionModel15)
	{
		if (classificationModel == null)
		{
			return null;
		}
		if (classificationModel.Classification != 0)
		{
			return classificationModel;
		}
		switch (noRegressionDetectedMode)
		{
		case NoRegressionDetectedMode.RegressionSuspected:
			return ResolveClassificationModel2(classificationModel, PassedMode.CandidateInstability, "PerformanceRegression");
		case NoRegressionDetectedMode.EvidenceInsufficient:
			if (versionModel15.GetFlag())
			{
				return ResolveClassificationModel2(classificationModel, PassedMode.InfrastructureFailure, "PerformanceEvidenceInsufficient");
			}
			break;
		}
		if (IsValidStagesModel(stagesModel, classificationModel.Performance, versionModel15))
		{
			return ResolveClassificationModel2(classificationModel, PassedMode.EnvironmentalAbort, "ThermalRegression");
		}
		return classificationModel;
	}

	private static bool IsValidStagesModel(StagesModel stagesModel, StagesModel stagesModel2, VersionModel15 versionModel15)
	{
		float? num = stagesModel?.MaximumTemperatureCelsius;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			num = stagesModel2?.MaximumTemperatureCelsius;
			if (num.HasValue)
			{
				float valueOrDefault2 = num.GetValueOrDefault();
				return valueOrDefault2 - valueOrDefault > versionModel15.GetSingle();
			}
			return false;
		}
		return false;
	}

	private static ClassificationModel ResolveClassificationModel2(ClassificationModel classificationModel, PassedMode passedMode, string text2)
	{
		return new ClassificationModel
		{
			Classification = passedMode,
			Status = classificationModel.Status,
			Reason = text2 + ": " + (classificationModel.Reason ?? classificationModel.Classification.ToString()),
			Performance = classificationModel.Performance,
			Synthetic = classificationModel.Synthetic,
			WorkloadStage = classificationModel.WorkloadStage
		};
	}
}
