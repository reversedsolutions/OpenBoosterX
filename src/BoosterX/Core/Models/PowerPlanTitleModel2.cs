using System;

namespace BoosterX.Core;

internal sealed class PowerPlanTitleModel2
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly string _text4;

	public string PowerPlanTitle { get; }

	public string PowerPlanDetail { get; }

	public string RecommendationTitle { get; }

	public string RecommendationDetail { get; }

	public string ContextLine => LocalizedText.Create("CpuStackContextLineFormat", new object[4]
	{
		LocalizedText.Create("CpuStackSummaryControlLabel", Array.Empty<object>()).GetText3(),
		GetText(),
		LocalizedText.Create("CpuStackSummaryBehaviorLabel", Array.Empty<object>()).GetText3(),
		GetText3()
	}).GetText3();

	public PowerPlanTitleModel2(PowerPlanTitleModel powerPlanTitleModel)
	{
		if (powerPlanTitleModel == null)
		{
			PowerPlanTitleModel powerPlanTitleModel2 = new PowerPlanTitleModel();
			powerPlanTitleModel2.SetLocalizedText(LocalizedText.Create("CpuStackSummaryNotTested", Array.Empty<object>()));
			powerPlanTitleModel2.SetLocalizedText2(LocalizedText.Create("CpuStackSummaryControlUnknownDetail", Array.Empty<object>()));
			powerPlanTitleModel2.SetLocalizedText3(LocalizedText.Create("CpuStackSummaryNotTested", Array.Empty<object>()));
			powerPlanTitleModel2.SetLocalizedText4(LocalizedText.Create("CpuStackSummaryBehaviorNotTestedDetail", Array.Empty<object>()));
			powerPlanTitleModel2.PowerPlanTitle = LocalizedText.Create("CpuStackSummaryNotTested", Array.Empty<object>());
			powerPlanTitleModel2.PowerPlanDetail = LocalizedText.Create("CpuStackSummaryPowerPlanDetail", Array.Empty<object>());
			powerPlanTitleModel2.RecommendationTitle = LocalizedText.Create("CpuStackSummaryRecommendationWait", Array.Empty<object>());
			powerPlanTitleModel2.RecommendationDetail = LocalizedText.Create("CpuStackSummaryRecommendationWaitDetail", Array.Empty<object>());
			powerPlanTitleModel = powerPlanTitleModel2;
		}
		_text = powerPlanTitleModel.GetLocalizedText().GetText3();
		_text2 = powerPlanTitleModel.GetLocalizedText2().GetText3();
		_text3 = powerPlanTitleModel.GetLocalizedText3().GetText3();
		_text4 = powerPlanTitleModel.GetLocalizedText4().GetText3();
		PowerPlanTitle = powerPlanTitleModel.PowerPlanTitle.GetText3();
		PowerPlanDetail = powerPlanTitleModel.PowerPlanDetail.GetText3();
		RecommendationTitle = powerPlanTitleModel.RecommendationTitle.GetText3();
		RecommendationDetail = powerPlanTitleModel.RecommendationDetail.GetText3();
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}

	public string GetText3()
	{
		return _text3;
	}

	public string GetText4()
	{
		return _text4;
	}

	public static PowerPlanTitleModel2 GetInstance()
	{
		return new PowerPlanTitleModel2(null);
	}
}
