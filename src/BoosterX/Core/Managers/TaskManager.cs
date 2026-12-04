using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class TaskManager
{
	private static readonly TaskManager _taskManager = new TaskManager();

	private List<PowerShellUtilsHelper.NameItem> _list = new List<PowerShellUtilsHelper.NameItem>();

	private List<PowerShellUtilsHelper.NameItem> _list2 = new List<PowerShellUtilsHelper.NameItem>();

	private readonly object _syncRoot = new object();

	private readonly object _syncRoot2 = new object();

	private readonly object _syncRoot3 = new object();

	private Task _task;

	private DateTime _timestamp;

	private TaskManager()
	{
	}

	public static TaskManager GetInstance()
	{
		return _taskManager;
	}

	public bool Validate()
	{
		lock (_syncRoot)
		{
			return _timestamp != default(DateTime);
		}
	}

	public Task UpdateAsync(bool enabled)
	{
		lock (_syncRoot3)
		{
			if (_task != null && !_task.IsCompleted)
			{
				return _task;
			}
			lock (_syncRoot)
			{
				if (!enabled && DateTime.UtcNow - _timestamp < TimeSpan.FromMinutes(1.0))
				{
					return Task.CompletedTask;
				}
			}
			return _task = Task.Run((Action)RunAction2);
		}
	}

	public void RunAction(bool enabled)
	{
		lock (_syncRoot2)
		{
			List<PowerShellUtilsHelper.NameItem> list = PowerShellUtilsHelper.ResolveNameItem(enabled);
			lock (_syncRoot)
			{
				if (enabled)
				{
					_list2 = list;
					_timestamp = DateTime.UtcNow;
				}
				else
				{
					_list = list;
				}
			}
		}
	}

	public bool Validate2()
	{
		return _list.Count > 0;
	}

	public bool ValidateString(string value, bool flag)
	{
		if (flag)
		{
			return _list.Any((PowerShellUtilsHelper.NameItem nameItem2) => nameItem2.DisplayName == value);
		}
		return _list.Any((PowerShellUtilsHelper.NameItem nameItem3) => nameItem3.GetText3() == value);
	}

	public bool Validate3(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		return _list.Any(delegate(PowerShellUtilsHelper.NameItem nameItem13)
		{
			if (string.IsNullOrEmpty(nameItem13.GetText3()))
			{
				return false;
			}
			string[] array = nameItem13.GetText3().Split('_');
			return array.Length >= 2 && array[0] + "_" + array[1] == value;
		});
	}

	public HashSet<string> GetString()
	{
		return _list.Where((PowerShellUtilsHelper.NameItem nameItem8) => nameItem8.GetFlag() && !string.IsNullOrEmpty(nameItem8.Name)).Select((PowerShellUtilsHelper.NameItem nameItem9) => nameItem9.Name).ToHashSet();
	}

	public bool Validate4(string value, string text, string text2)
	{
		lock (_syncRoot)
		{
			return _list.Any((PowerShellUtilsHelper.NameItem nameItem15) => string.Equals(nameItem15.Name, value, StringComparison.OrdinalIgnoreCase) && string.Equals(nameItem15.Version, text, StringComparison.OrdinalIgnoreCase) && string.Equals(nameItem15.GetText(), text2, StringComparison.OrdinalIgnoreCase));
		}
	}

	public bool TryGetValue(string value, string text, out string text2, out string text3)
	{
		lock (_syncRoot)
		{
			PowerShellUtilsHelper.NameItem nameItem12 = GetNameItem().Where((PowerShellUtilsHelper.NameItem nameItem10) => !nameItem10.GetFlag() && !nameItem10.GetFlag2()).Where(delegate(PowerShellUtilsHelper.NameItem nameItem5)
			{
				if (!string.IsNullOrWhiteSpace(value) && string.Equals(nameItem5.Name, value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return !string.IsNullOrWhiteSpace(text) && string.Equals(nameItem5.GetText4(), text, StringComparison.OrdinalIgnoreCase);
			}).OrderByDescending((PowerShellUtilsHelper.NameItem nameItem11) => CreateVersion(nameItem11.Version))
				.FirstOrDefault();
			text2 = nameItem12?.Version;
			text3 = nameItem12?.GetText();
			return nameItem12 != null;
		}
	}

	public bool Validate5(string value, string text, string text2)
	{
		if (!Version.TryParse(text, out var version))
		{
			return false;
		}
		lock (_syncRoot)
		{
			return GetNameItem().Any((PowerShellUtilsHelper.NameItem nameItem17) => string.Equals(nameItem17.Name, value, StringComparison.OrdinalIgnoreCase) && Matches(nameItem17.GetText(), text2) && CreateVersion(nameItem17.Version) >= version);
		}
	}

	private static bool Matches(string value, string text)
	{
		if (!string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(value, "neutral", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private IEnumerable<PowerShellUtilsHelper.NameItem> GetNameItem()
	{
		if (!(_timestamp != default(DateTime)))
		{
			return _list;
		}
		return _list2;
	}

	private static Version CreateVersion(string value)
	{
		if (!Version.TryParse(value, out var result))
		{
			return new Version(0, 0, 0, 0);
		}
		return result;
	}

	public List<PowerShellUtilsHelper.NameItem> GetNameItem2()
	{
		RunAction(enabled: false);
		return _list;
	}

	public List<PowerShellUtilsHelper.NameItem> GetNameItem3()
	{
		lock (_syncRoot)
		{
			return _list2.ToList();
		}
	}

	private void RunAction2()
	{
		RunAction(enabled: true);
	}
}
