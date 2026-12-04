using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StatusModel2
{
	private ControlModel _controlModel;

	private string _text;

	public BoosterX.UI.BlockedMode Status { get; set; }

	public ControlModel GetControlModel()
	{
		return _controlModel;
	}

	public void SetControlModel(ControlModel controlModel)
	{
		_controlModel = controlModel;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
