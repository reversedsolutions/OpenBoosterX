using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class OptionsModel2 : TypeModel5
{
	private CustomValueModel3 _customValueModel3;

	public CustomValueModel3 Options { get; set; }

	public override NumberMode Type => NumberMode.Regex;

	public OptionsModel2(string value, string text)
	{
		SetCustomValueModel3(new CustomValueModel3(value, flag: false));
		Options = new CustomValueModel3(text, flag: false);
	}

	public CustomValueModel3 GetCustomValueModel3()
	{
		return _customValueModel3;
	}

	public void SetCustomValueModel3(CustomValueModel3 customValueModel3)
	{
		_customValueModel3 = customValueModel3;
	}
}
