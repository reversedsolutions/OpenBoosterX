using System;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

internal sealed class TitleModel
{
	private readonly CategoryModel _title;

	public string Title => LocalizationService.GetString(_title.TitleKey);

	public string Summary => LocalizationService.GetString(_title.SummaryKey);

	public string Causes => LocalizationService.GetString(_title.CausesKey);

	public string Checks => LocalizationService.GetString(_title.ChecksKey);

	public string Cautions => LocalizationService.GetString(_title.CautionsKey);

	public string Applicability => LocalizationService.GetString(_title.ApplicabilityKey);

	public string Sources => string.Join(Environment.NewLine, _title.SourceUrls);

	public string Status => LocalizationService.GetString((_title.Rule != null) ? "EventXKbRuleReady" : ((_title.Verification == "manualOnly") ? "EventXKbManualOnly" : "EventXKbReferenceOnly"));

	internal TitleModel(CategoryModel categoryModel)
	{
		_title = categoryModel ?? throw new ArgumentNullException("entry");
	}

	internal bool Validate(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		return string.Join(" ", Title, Summary, Causes, Checks, _title.Id, (_title.Rule == null) ? string.Empty : string.Join(" ", _title.Rule.Providers)).IndexOf(value.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0;
	}
}
