using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class ActionHelper
{
	internal sealed class EnabledItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private DisplayNameOption _displayNameOption;

		private ulong? _nullable;

		private List<ExeNameDto> _list = new List<ExeNameDto>();

		private List<ExeNameDto> _list2 = new List<ExeNameDto>();

		public bool Enabled { get; set; }

		public bool ClearRamCache { get; set; }

		public bool DisableFullscreenOptimizations { get; set; }

		public bool HighDpiAware { get; set; }

		public DisableHyperThreadingMode AffinityPreset { get; set; }

		public int AffinityDelaySeconds { get; set; }

		public string PowerPlanOnStart { get; set; } = string.Empty;


		public string PowerPlanOnExit { get; set; } = string.Empty;


		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public DisplayNameOption GetDisplayNameOption()
		{
			return _displayNameOption;
		}

		public void SetDisplayNameOption(DisplayNameOption displayNameOption)
		{
			_displayNameOption = displayNameOption;
		}

		public ulong? GetNullable()
		{
			return _nullable;
		}

		public void SetUInt64(ulong? value)
		{
			_nullable = value;
		}

		public List<ExeNameDto> GetList()
		{
			return _list;
		}

		public void SetExeNameDto(List<ExeNameDto> items)
		{
			_list = items;
		}

		public List<ExeNameDto> GetList2()
		{
			return _list2;
		}

		public void SetExeNameDto2(List<ExeNameDto> items)
		{
			_list2 = items;
		}

		public EnabledItem GetEnabledItem()
		{
			EnabledItem enabledItem = new EnabledItem();
			enabledItem.Enabled = Enabled;
			enabledItem.ClearRamCache = ClearRamCache;
			enabledItem.DisableFullscreenOptimizations = DisableFullscreenOptimizations;
			enabledItem.HighDpiAware = HighDpiAware;
			enabledItem.SetText(GetText());
			enabledItem.SetTextString(GetText2());
			enabledItem.SetText2(GetText3());
			enabledItem.SetDisplayNameOption(GetDisplayNameOption());
			enabledItem.AffinityPreset = AffinityPreset;
			enabledItem.SetUInt64(GetNullable());
			enabledItem.AffinityDelaySeconds = AffinityDelaySeconds;
			enabledItem.PowerPlanOnStart = PowerPlanOnStart;
			enabledItem.PowerPlanOnExit = PowerPlanOnExit;
			enabledItem.SetExeNameDto(ResolveExeNameDto(GetList()));
			enabledItem.SetExeNameDto2(ResolveExeNameDto(GetList2()));
			return enabledItem;
		}
	}

	internal sealed class AffinityPresetItem
	{
		private ulong? _nullable;

		public DisableHyperThreadingMode AffinityPreset { get; set; }

		public int AffinityDelaySeconds { get; set; }

		public ulong? GetNullable()
		{
			return _nullable;
		}

		public void SetUInt64(ulong? value)
		{
			_nullable = value;
		}

		public AffinityPresetItem CreateAffinityPresetItem()
		{
			AffinityPresetItem affinityPresetItem = new AffinityPresetItem();
			affinityPresetItem.AffinityPreset = AffinityPreset;
			affinityPresetItem.SetUInt64(GetNullable());
			affinityPresetItem.AffinityDelaySeconds = AffinityDelaySeconds;
			return affinityPresetItem;
		}
	}

	internal sealed class SubEntry
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private DisplayNameOption _displayNameOption;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public DisplayNameOption GetDisplayNameOption()
		{
			return _displayNameOption;
		}

		public void SetDisplayNameOption(DisplayNameOption displayNameOption)
		{
			_displayNameOption = displayNameOption;
		}

		public SubEntry GetSubEntry()
		{
			SubEntry subEntry = new SubEntry();
			subEntry.SetText(GetText());
			subEntry.SetTextString(GetText2());
			subEntry.SetText2(GetText3());
			subEntry.SetDisplayNameOption(GetDisplayNameOption());
			return subEntry;
		}
	}

	private static EnabledItem _enabledItem;

	private static SubEntry _subEntry;

	private static AffinityPresetItem _affinityPresetItem;

	private static List<ExeNameDto> _list;

	private static List<ExeNameDto> _list2;

	private static Action _callback;

	public static void Subscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Unsubscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	public static bool Validate()
	{
		return _enabledItem != null;
	}

	public static bool Validate2()
	{
		return _subEntry != null;
	}

	public static bool Validate3()
	{
		return _affinityPresetItem != null;
	}

	public static bool Validate4()
	{
		return _list != null;
	}

	public static bool Validate5()
	{
		return _list2 != null;
	}

	public static void ApplyEnabledItem(EnabledItem enabledItem)
	{
		_enabledItem = enabledItem?.GetEnabledItem();
		RunAction6();
	}

	public static bool TryGetValue(out EnabledItem enabledItem)
	{
		enabledItem = _enabledItem?.GetEnabledItem();
		return enabledItem != null;
	}

	public static void RunAction()
	{
		_enabledItem = null;
		RunAction6();
	}

	public static void ApplySubEntry(SubEntry subEntry)
	{
		_subEntry = subEntry?.GetSubEntry();
		RunAction6();
	}

	public static bool TryGetValueSubEntry(out SubEntry subEntry)
	{
		subEntry = _subEntry?.GetSubEntry();
		return subEntry != null;
	}

	public static void RunAction2()
	{
		_subEntry = null;
		RunAction6();
	}

	public static void ApplyAffinityPresetItem(AffinityPresetItem affinityPresetItem)
	{
		_affinityPresetItem = affinityPresetItem?.CreateAffinityPresetItem();
		RunAction6();
	}

	public static bool TryGetValueAffinityPresetItem(out AffinityPresetItem affinityPresetItem)
	{
		affinityPresetItem = _affinityPresetItem?.CreateAffinityPresetItem();
		return affinityPresetItem != null;
	}

	public static void RunAction3()
	{
		_affinityPresetItem = null;
		RunAction6();
	}

	public static void ApplyExeNameDto(IEnumerable<ExeNameDto> items)
	{
		_list = ResolveExeNameDto(items);
		RunAction6();
	}

	public static bool TryGetValueExeNameDto(out List<ExeNameDto> items)
	{
		items = ResolveExeNameDto(_list);
		return items != null;
	}

	public static void RunAction4()
	{
		_list = null;
		RunAction6();
	}

	public static void ApplyExeNameDto2(IEnumerable<ExeNameDto> items)
	{
		_list2 = ResolveExeNameDto(items);
		RunAction6();
	}

	public static bool TryGetValue2(out List<ExeNameDto> items)
	{
		items = ResolveExeNameDto(_list2);
		return items != null;
	}

	public static void RunAction5()
	{
		_list2 = null;
		RunAction6();
	}

	private static List<ExeNameDto> ResolveExeNameDto(IEnumerable<ExeNameDto> items)
	{
		return items?.Select((ExeNameDto exeNameDto3) => new ExeNameDto
		{
			ExeName = exeNameDto3.ExeName,
			ProcessPath = exeNameDto3.ProcessPath,
			CloseProcess = exeNameDto3.CloseProcess,
			ChangePriority = exeNameDto3.ChangePriority,
			CpuPriority = exeNameDto3.CpuPriority,
			IoPriority = exeNameDto3.IoPriority,
			PagePriority = exeNameDto3.PagePriority,
			ChangeAffinity = exeNameDto3.ChangeAffinity,
			AffinityPreset = exeNameDto3.AffinityPreset,
			StartProcess = exeNameDto3.StartProcess,
			UseManualInput = exeNameDto3.UseManualInput,
			ActionKind = exeNameDto3.ActionKind,
			TimeoutSeconds = exeNameDto3.TimeoutSeconds,
			EfficiencyMode = exeNameDto3.EfficiencyMode,
			AffinityMask = exeNameDto3.AffinityMask,
			StartMinimized = exeNameDto3.StartMinimized,
			StartArguments = exeNameDto3.StartArguments
		}).ToList();
	}

	private static void RunAction6()
	{
		_callback?.Invoke();
	}
}
