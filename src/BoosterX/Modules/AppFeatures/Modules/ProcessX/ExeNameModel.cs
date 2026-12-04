using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ExeNameModel : RegistryStorageService
{
	private readonly string _exeName;

	private readonly string _name;

	private readonly AppMode _appMode;

	private readonly string _text;

	public string ExeName
	{
		get
		{
			string text = BoosterX.Core.RegistryHelper.ReadRegistryValue(_exeName, "ExeName");
			if (string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(_name))
			{
				text = BoosterX.Core.RegistryHelper.ReadRegistryValue(_name, "ExeName");
				if (!string.IsNullOrWhiteSpace(text))
				{
					BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "ExeName", text);
				}
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return GetText();
		}
		set
		{
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "ExeName", value);
		}
	}

	public string ExecutablePath
	{
		get
		{
			return FormatText("ExecutablePath") ?? string.Empty;
		}
		set
		{
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "ExecutablePath", value);
		}
	}

	public bool Enabled
	{
		get
		{
			return Matches("Enabled");
		}
		set
		{
			RunAction4("Enabled", value);
		}
	}

	public bool ClearRamCache
	{
		get
		{
			return Matches("ClearRamCache");
		}
		set
		{
			RunAction4("ClearRamCache", value);
		}
	}

	public string PowerPlanOnStart
	{
		get
		{
			return FormatText("PowerPlanOnStart") ?? string.Empty;
		}
		set
		{
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "PowerPlanOnStart", value);
		}
	}

	public string PowerPlanOnExit
	{
		get
		{
			return FormatText("PowerPlanOnExit") ?? string.Empty;
		}
		set
		{
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "PowerPlanOnExit", value);
		}
	}

	public string AffinityPreset
	{
		get
		{
			return FormatText("AffinityPreset");
		}
		set
		{
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "AffinityPreset", value);
		}
	}

	public int AffinityDelaySeconds
	{
		get
		{
			if (int.TryParse(FormatText("AffinityDelaySeconds"), out var result) && result > 0)
			{
				return result;
			}
			return 0;
		}
		set
		{
			int num = Math.Max(0, Math.Min(value, 60));
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "AffinityDelaySeconds", (num > 0) ? num.ToString() : null);
		}
	}

	public ExeNameModel(string value, AppMode appMode = AppMode.Game, string text2 = null)
	{
		_text = value;
		_appMode = appMode;
		_exeName = "ProcessX\\" + value;
		_name = null;
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return FormatText("GameName") ?? string.Empty;
	}

	public void RunAction(string value)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "GameName", value);
	}

	public AppMode GetAppMode()
	{
		string text = RegistryStorageService.ReadString("ProcessType", _exeName);
		if (string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(_name))
		{
			text = BoosterX.Core.RegistryHelper.ReadRegistryValue(_name, "ProcessType");
			if (!string.IsNullOrWhiteSpace(text))
			{
				BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "ProcessType", text);
			}
		}
		if (Enum.TryParse<AppMode>(text, ignoreCase: true, out var result))
		{
			return result;
		}
		return _appMode;
	}

	public void ApplyAppMode(AppMode appMode)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "ProcessType", appMode.ToString());
	}

	public bool Validate()
	{
		return Matches("EfficiencyMode");
	}

	public void RunActionBoolean(bool enabled)
	{
		RunAction4("EfficiencyMode", enabled);
	}

	public string GetText3()
	{
		return FormatText("CpuPriority");
	}

	public void RunActionString(string value)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "CpuPriority", value);
	}

	public string GetText4()
	{
		return FormatText("IoPriority");
	}

	public void RunAction2(string value)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "IoPriority", value);
	}

	public string GetText5()
	{
		return FormatText("PagePriority");
	}

	public void RunAction3(string value)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "PagePriority", value);
	}

	public ulong? GetUInt64()
	{
		string text = FormatText("AffinityMask");
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		if (ulong.TryParse(text, out var result))
		{
			return result;
		}
		if (ulong.TryParse(text.TrimStart('0', 'x', 'X'), NumberStyles.HexNumber, null, out result))
		{
			return result;
		}
		return null;
	}

	public void ApplyUInt64(ulong? value)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, "AffinityMask", value.HasValue ? value.Value.ToString() : null);
	}

	public List<ExeNameDto> GetExeNameDto()
	{
		return ResolveExeNameDto("StartActions");
	}

	public void ApplyExeNameDto(List<ExeNameDto> items)
	{
		RunAction5("StartActions", items);
	}

	public List<ExeNameDto> GetExeNameDto2()
	{
		return ResolveExeNameDto("ExitActions");
	}

	public void ApplyExeNameDto2(List<ExeNameDto> items)
	{
		RunAction5("ExitActions", items);
	}

	private string FormatText(string value)
	{
		string text = BoosterX.Core.RegistryHelper.ReadRegistryValue(_exeName, value);
		if (string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(_name))
		{
			text = BoosterX.Core.RegistryHelper.ReadRegistryValue(_name, value);
			if (!string.IsNullOrWhiteSpace(text))
			{
				BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, value, text);
			}
		}
		return text;
	}

	private bool Matches(string value)
	{
		string text = FormatText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (!text.Equals("1", StringComparison.OrdinalIgnoreCase))
		{
			return text.Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void RunAction4(string value, bool flag)
	{
		BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, value, flag ? "1" : "0");
	}

	private List<ExeNameDto> ResolveExeNameDto(string value)
	{
		string value2 = FormatText(value);
		if (string.IsNullOrWhiteSpace(value2))
		{
			return new List<ExeNameDto>();
		}
		try
		{
			return JsonConvert.DeserializeObject<List<ExeNameDto>>(value2) ?? new List<ExeNameDto>();
		}
		catch
		{
			return new List<ExeNameDto>();
		}
	}

	private void RunAction5(string value, IEnumerable<ExeNameDto> items)
	{
		try
		{
			List<ExeNameDto> list;
			if (items != null)
			{
				list = items.ToList();
				if (list != null)
				{
					goto IL_0015;
				}
			}
			list = new List<ExeNameDto>();
			goto IL_0015;
			IL_0015:
			string text = JsonConvert.SerializeObject2(list);
			BoosterX.Core.RegistryHelper.WriteRegistryValue(_exeName, value, text);
		}
		catch
		{
		}
	}

	public void DeleteRegistryEntry()
	{
		try
		{
			Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\\\BoosterX\\\\" + _exeName, throwOnMissingSubKey: false);
		}
		catch
		{
		}
	}
}
