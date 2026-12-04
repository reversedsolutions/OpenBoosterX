using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Microsoft.Win32.TaskScheduler;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessXService4 : IProcessX
{
	internal sealed class ValueItem
	{
		private readonly bool _flag;

		public string Value { get; }

		public ValueItem(bool enabled, string text)
		{
			_flag = enabled;
			Value = text ?? string.Empty;
		}

		public bool GetFlag()
		{
			return _flag;
		}
	}

	public bool Validate(IEnumerable<string> items)
	{
		List<ValueItem> list = ResolveValueItem(items);
		try
		{
			if (list.Count == 0)
			{
				CleanupResources();
				return true;
			}
			if (list.Any((ValueItem valueItem3) => valueItem3 == null || !valueItem3.GetFlag()))
			{
				CleanupResources();
				return false;
			}
			RunAction();
			if (Validate2())
			{
				using (TaskService taskService = new TaskService())
				{
					TaskFolder taskFolder = ResolveTaskFolder(taskService, flag: true);
					if (taskFolder == null)
					{
						CleanupResources();
						return false;
					}
					CleanupResourcesTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Start_");
					CleanupResourcesTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Stop_");
					ApplyTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Start");
					ApplyTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Stop");
					foreach (ValueItem item in list)
					{
						string text = FormatText(item, flag: true);
						string text2 = FormatText(item, flag: false);
						string text3 = FormatText2("BoosterX_ProcessX_Watchdog_Start_", item.Value);
						string text4 = FormatText2("BoosterX_ProcessX_Watchdog_Stop_", item.Value);
						if (!IsValidTaskFolder(taskFolder, text3, text) || !IsValidTaskFolder(taskFolder, text4, text2))
						{
							CleanupResources();
							return false;
						}
					}
					return true;
				}
			}
			CleanupResources();
			return false;
		}
		catch
		{
			CleanupResources();
			return false;
		}
	}

	bool IProcessX.Validate(IEnumerable<string> items)
	{

		return this.Validate(items);
	}

	public void CleanupResources()
	{
		try
		{
			TaskService taskService = new TaskService();
			try
			{
				TaskFolder taskFolder = ResolveTaskFolder(taskService, flag: false);
				CleanupResourcesTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Start_");
				CleanupResourcesTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Stop_");
				ApplyTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Start");
				ApplyTaskFolder(taskFolder, "BoosterX_ProcessX_Watchdog_Stop");
			}
			finally
			{
				((IDisposable)taskService).Dispose();
			}
		}
		catch
		{
		}
		finally
		{
			RunAction2();
		}
	}

	void IProcessX.CleanupResources()
	{

		this.CleanupResources();
	}

	private static List<ValueItem> ResolveValueItem(IEnumerable<string> items)
	{
		List<ValueItem> list = new List<ValueItem>();
		if (items == null)
		{
			return list;
		}
		foreach (string item in items)
		{
			ValueItem valueItem5 = ResolveValueItemString(item);
			if (valueItem5 != null)
			{
				list.Add(valueItem5);
			}
		}
		return list.GroupBy((ValueItem valueItem4) => (valueItem4.GetFlag() ? "P:" : "N:") + valueItem4.Value, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, ValueItem> grouping5) => grouping5.First()).ToList();
	}

	private static ValueItem ResolveValueItemString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = value.Trim();
		text = text.Trim().Trim('"');
		text = Environment.ExpandEnvironmentVariables(text).Trim().Trim('"');
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		if (text.IndexOf('\\') >= 0 || text.IndexOf('/') >= 0 || text.IndexOf(':') >= 0)
		{
			text = text.Replace('/', '\\').Trim();
			return new ValueItem(enabled: true, text);
		}
		text = Path.GetFileName(text).Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return new ValueItem(enabled: false, text);
	}

	private static TaskFolder ResolveTaskFolder(TaskService taskService, bool flag)
	{
		try
		{
			TaskFolder folder = taskService.GetFolder("\\BoosterX");
			if (folder == null && flag)
			{
				folder = taskService.RootFolder;
				folder.CreateFolder("BoosterX");
				folder = taskService.GetFolder("\\BoosterX");
			}
			return folder;
		}
		catch
		{
			if (!flag)
			{
				throw;
			}
			string[] array = "\\BoosterX".Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
			TaskFolder taskFolder = taskService.RootFolder;
			string text = string.Empty;
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				text = text + "\\" + text2;
				try
				{
					taskFolder = taskService.GetFolder(text);
				}
				catch
				{
					taskFolder = taskFolder.CreateFolder(text2);
				}
			}
			return taskFolder;
		}
	}

	private static void ApplyTaskFolder(TaskFolder taskFolder, string text)
	{
		try
		{
			taskFolder.DeleteTask(text, exceptionOnNotExists: false);
		}
		catch
		{
		}
	}

	private static void CleanupResourcesTaskFolder(TaskFolder taskFolder, string text)
	{
		if (taskFolder == null || string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			foreach (Task task in taskFolder.GetTasks())
			{
				if (task != null && task.Name.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					ApplyTaskFolder(taskFolder, task.Name);
				}
			}
		}
		catch
		{
		}
	}

	private static bool IsValidTaskFolder(TaskFolder taskFolder, string text, string text2)
	{
		try
		{
			Task task = taskFolder.RegisterTask(text, text2, TaskCreation.CreateOrUpdate, "SYSTEM", null, TaskLogonType.ServiceAccount);
			task.Enabled = true;
			task.RegisterChanges();
			return true;
		}
		catch (Exception exception)
		{
			AppLogger.LogException(exception);
			return false;
		}
	}

	private static string FormatText(ValueItem valueItem, bool flag)
	{
		string text = (flag ? "NewProcessName" : "ProcessName");
		string text2 = (flag ? "processxstart" : "processxexit");
		string text3 = (flag ? "4688" : "4689");
		string text4 = "Data[@Name='" + text + "']";
		string text5 = "*[System[(EventID=" + text3 + ")]] and *[EventData[" + text4 + "=" + BuildText2(valueItem.Value) + "]]";
		string text6 = SecurityElement.Escape("<QueryList><Query Id=\"0\" Path=\"Security\"><Select Path=\"Security\">" + text5 + "</Select></Query></QueryList>");
		string text7 = "\r\n      <EventTrigger>\r\n        <Enabled>true</Enabled>\r\n        <Subscription>" + text6 + "</Subscription>\r\n      </EventTrigger>";
		string text8 = GetText();
		string text9 = FormatTextValueItem(valueItem);
		string str = "-" + text2 + " \"" + text9 + "\"";
		string text10 = "<Exec>\r\n        <Command>" + SecurityElement.Escape(text8) + "</Command>\r\n        <Arguments>" + SecurityElement.Escape(str) + "</Arguments>\r\n      </Exec>";
		return "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n<Task version=\"1.4\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n  <RegistrationInfo>\r\n    <Description>BoosterX ProcessX watcher (" + (flag ? "start" : "stop") + ")</Description>\r\n  </RegistrationInfo>\r\n  <Triggers>\r\n    " + text7 + "\r\n  </Triggers>\r\n  <Principals>\r\n    <Principal id=\"Author\">\r\n      <UserId>S-1-5-18</UserId>\r\n      <RunLevel>HighestAvailable</RunLevel>\r\n    </Principal>\r\n  </Principals>\r\n  <Settings>\r\n    <MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy>\r\n    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n    <AllowHardTerminate>true</AllowHardTerminate>\r\n    <StartWhenAvailable>true</StartWhenAvailable>\r\n    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>\r\n    <IdleSettings>\r\n      <StopOnIdleEnd>false</StopOnIdleEnd>\r\n      <RestartOnIdle>false</RestartOnIdle>\r\n    </IdleSettings>\r\n    <AllowStartOnDemand>true</AllowStartOnDemand>\r\n    <Enabled>true</Enabled>\r\n    <Hidden>true</Hidden>\r\n    <RunOnlyIfIdle>false</RunOnlyIfIdle>\r\n    <WakeToRun>false</WakeToRun>\r\n    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\r\n    <Priority>7</Priority>\r\n  </Settings>\r\n  <Actions Context=\"Author\">\r\n    " + text10 + "\r\n  </Actions>\r\n</Task>";
	}

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text52, "ProcessX.exe");
	}

	private static string FormatTextValueItem(ValueItem valueItem)
	{
		if (valueItem == null)
		{
			return string.Empty;
		}
		return FormatTextString(Path.GetFileName(valueItem.Value));
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return value + ".exe";
		}
		return value;
	}

	private static string FormatText2(string value, string text)
	{
		string text2 = BuildText(Path.GetFileName(text));
		string text3 = BuildTextString(text);
		return value + text2 + "_" + text3;
	}

	private static string BuildText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "process";
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			if (IsAlphanumeric(c))
			{
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.Append('_');
			}
		}
		string text = stringBuilder.ToString().Trim('_');
		if (text.Length == 0)
		{
			text = "process";
		}
		if (text.Length > 32)
		{
			text = text.Substring(0, 32);
		}
		return text;
	}

	private static bool IsAlphanumeric(char ch)
	{
		if (ch > '\u007f')
		{
			return false;
		}
		if (!char.IsLetterOrDigit(ch) && ch != '_' && ch != '-')
		{
			return ch == '.';
		}
		return true;
	}

	private static string BuildTextString(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		using SHA1 sHA = SHA1.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(value.ToLowerInvariant());
		byte[] array = sHA.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder(8);
		for (int i = 0; i < 4 && i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static string BuildText2(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		if (!value.Contains("'"))
		{
			return "'" + value + "'";
		}
		string[] array = value.Split('\'');
		StringBuilder stringBuilder = new StringBuilder("concat(");
		for (int i = 0; i < array.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(",\"'\",");
			}
			stringBuilder.Append('\'').Append(array[i]).Append('\'');
		}
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	private static bool Validate2()
	{
		try
		{
			return IsValidGuid(PManagerX.AuditSubcategory_ProcessCreation) && IsValidGuid(PManagerX.AuditSubcategory_ProcessTermination);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsValidGuid(Guid id)
	{
		IntPtr ppAuditPolicy = IntPtr.Zero;
		try
		{
			if (PManagerX.AuditQuerySystemPolicy(new Guid[1] { id }, 1u, out ppAuditPolicy) && !(ppAuditPolicy == IntPtr.Zero))
			{
				return (Marshal.PtrToStructure<PManagerX.AUDIT_POLICY_INFORMATION>(ppAuditPolicy).AuditingInformation & 1) != 0;
			}
			return false;
		}
		finally
		{
			if (ppAuditPolicy != IntPtr.Zero)
			{
				PManagerX.AuditFree(ppAuditPolicy);
			}
		}
	}

	private static void RunAction()
	{
		try
		{
			ProcessUtilsHelper.LaunchProcess3("auditpol /set /subcategory:{0CCE922B-69AE-11D9-BED3-505054503030} /success:enable /failure:disable");
			ProcessUtilsHelper.LaunchProcess3("auditpol /set /subcategory:{0CCE922C-69AE-11D9-BED3-505054503030} /success:enable /failure:disable");
		}
		catch
		{
		}
	}

	private static void RunAction2()
	{
		try
		{
			ProcessUtilsHelper.LaunchProcess3("auditpol /set /subcategory:{0CCE922B-69AE-11D9-BED3-505054503030} /success:disable /failure:disable");
			ProcessUtilsHelper.LaunchProcess3("auditpol /set /subcategory:{0CCE922C-69AE-11D9-BED3-505054503030} /success:disable /failure:disable");
		}
		catch
		{
		}
	}
}
