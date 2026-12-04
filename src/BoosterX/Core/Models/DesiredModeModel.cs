using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class DesiredModeModel
{
	private DeviceIdModel _deviceIdModel;

	private string _text;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary;

	private bool _flag;

	public MsiXMode DesiredMode { get; set; }

	public int DesiredPriority { get; set; }

	public DeviceIdModel GetDeviceIdModel()
	{
		return _deviceIdModel;
	}

	public void SetDeviceIdModel(DeviceIdModel deviceIdModel)
	{
		_deviceIdModel = deviceIdModel;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public IReadOnlyDictionary<string, string> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, string> map)
	{
		_readOnlyDictionary = map;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
