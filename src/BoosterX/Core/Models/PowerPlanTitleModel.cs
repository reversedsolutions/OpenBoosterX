namespace BoosterX.Core;

internal sealed class PowerPlanTitleModel
{
	private PowerPlanTitleKind _powerPlanTitleKind = (PowerPlanTitleKind)4;

	private PowerPlanTitleKind2 _powerPlanTitleKind2 = (PowerPlanTitleKind2)4;

	private ReasonKind2 _reasonKind2;

	private LocalizedText _localizedText;

	private LocalizedText _localizedText2;

	private LocalizedText _localizedText3;

	private LocalizedText _localizedText4;

	public LocalizedText PowerPlanTitle { get; set; }

	public LocalizedText PowerPlanDetail { get; set; }

	public LocalizedText RecommendationTitle { get; set; }

	public LocalizedText RecommendationDetail { get; set; }

	public PowerPlanTitleKind GetPowerPlanTitleKind()
	{
		return _powerPlanTitleKind;
	}

	public void SetPowerPlanTitleKind(PowerPlanTitleKind powerPlanTitleKind)
	{
		_powerPlanTitleKind = powerPlanTitleKind;
	}

	public PowerPlanTitleKind2 GetPowerPlanTitleKind2()
	{
		return _powerPlanTitleKind2;
	}

	public void SetPowerPlanTitleKind2(PowerPlanTitleKind2 powerPlanTitleKind2)
	{
		_powerPlanTitleKind2 = powerPlanTitleKind2;
	}

	public ReasonKind2 GetReasonKind2()
	{
		return _reasonKind2;
	}

	public void SetReasonKind2(ReasonKind2 reasonKind2)
	{
		_reasonKind2 = reasonKind2;
	}

	public LocalizedText GetLocalizedText()
	{
		return _localizedText;
	}

	public void SetLocalizedText(LocalizedText localizedText)
	{
		_localizedText = localizedText;
	}

	public LocalizedText GetLocalizedText2()
	{
		return _localizedText2;
	}

	public void SetLocalizedText2(LocalizedText localizedText)
	{
		_localizedText2 = localizedText;
	}

	public LocalizedText GetLocalizedText3()
	{
		return _localizedText3;
	}

	public void SetLocalizedText3(LocalizedText localizedText)
	{
		_localizedText3 = localizedText;
	}

	public LocalizedText GetLocalizedText4()
	{
		return _localizedText4;
	}

	public void SetLocalizedText4(LocalizedText localizedText)
	{
		_localizedText4 = localizedText;
	}
}
