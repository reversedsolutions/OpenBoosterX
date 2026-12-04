using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ReasonModel15
{
	private string _text;

	private StatusDto3 _statusDto3;

	public SupportedMode Status { get; set; }

	public string Reason { get; set; }

	public ErrorSchemaVersionDto Error { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public StatusDto3 GetStatusDto3()
	{
		return _statusDto3;
	}

	public void SetStatusDto3(StatusDto3 statusDto3)
	{
		_statusDto3 = statusDto3;
	}

	public bool Validate()
	{
		return Status == SupportedMode.Supported;
	}
}
