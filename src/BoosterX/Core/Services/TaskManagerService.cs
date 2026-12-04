using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.TaskScheduler;

namespace BoosterX.Core;

internal sealed class TaskManagerService
{
	public sealed class PathItem
	{
		public string Path { get; set; }

		public string Name { get; set; }

		public bool IsDisabled { get; set; }
	}

	public sealed class PathItem2
	{
		private string _text;

		public string Path { get; set; }

		public string Name { get; set; }

		public string Description { get; set; }

		public bool IsEnabled { get; set; }

		public string Command { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}
	}

	private static readonly object _syncRoot = new object();

	private static TaskService _taskService;

	internal static void RunAction(string value)
	{
		if (value.StartsWith("\\"))
		{
			ProcessHelper3.Validate("schtasks /Change /TN \"" + value + "\" /Enable", flag: false);
		}
		else
		{
			ProcessHelper3.Validate("schtasks /Change /TN \"\\" + value + "\" /Enable", flag: false);
		}
	}

	internal static void RunActionString(string value)
	{
		if (value.StartsWith("\\"))
		{
			ProcessHelper3.Validate("schtasks /Change /TN \"" + value + "\" /Disable", flag: false);
		}
		else
		{
			ProcessHelper3.Validate("schtasks /Change /TN \"\\" + value + "\" /Disable", flag: false);
		}
	}

	public static List<PathItem2> GetPathItem2()
	{
		lock (_syncRoot)
		{
			return GetPathItem22();
		}
	}

	private static List<PathItem2> GetPathItem22()
	{
		RunAction2();
		List<PathItem2> list = new List<PathItem2>();
		TaskFolder rootFolder = _taskService.RootFolder;
		try
		{
			foreach (Task allTask in rootFolder.AllTasks)
			{
				try
				{
					if (allTask.Path.StartsWith("\\Microsoft\\Windows") || allTask.Path.StartsWith("Microsoft\\Windows"))
					{
						continue;
					}
					string[] array = allTask.Xml.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
					string command = string.Empty;
					string description = string.Empty;
					string[] array2 = array;
					foreach (string text in array2)
					{
						if (text.Contains("Command"))
						{
							command = text.Split('>')[1].Replace("</Command", string.Empty);
						}
						if (text.Contains("Description"))
						{
							description = text.Split('>')[1].Replace("</Description", string.Empty);
						}
					}
					string name = allTask.Name;
					if (!name.IsNullOrEmptyOrLiteralNull())
					{
						string path = allTask.Path;
						bool isEnabled = !allTask.Enabled;
						PathItem2 pathItem = new PathItem2();
						pathItem.Path = path;
						pathItem.Name = name;
						pathItem.Description = description;
						pathItem.IsEnabled = isEnabled;
						pathItem.Command = command;
						pathItem.SetText(allTask.Definition.Actions.ToString());
						list.Add(pathItem);
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to process individual task in enumeration", exception);
				}
			}
		}
		catch (COMException)
		{
		}
		catch
		{
		}
		return list;
	}

	public static List<PathItem> ResolvePathItem(string value)
	{
		lock (_syncRoot)
		{
			return ResolvePathItemString(value);
		}
	}

	private static List<PathItem> ResolvePathItemString(string value)
	{
		RunAction2();
		List<PathItem> list = new List<PathItem>();
		if (string.IsNullOrEmpty(value))
		{
			return list;
		}
		TaskFolder rootFolder = _taskService.RootFolder;
		try
		{
			foreach (Task allTask in rootFolder.AllTasks)
			{
				try
				{
					if (!allTask.Path.StartsWith("\\Microsoft\\Windows") && !allTask.Path.StartsWith("Microsoft\\Windows"))
					{
						string name = allTask.Name;
						if (!name.IsNullOrEmptyOrLiteralNull() && name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							list.Add(new PathItem
							{
								Path = allTask.Path,
								Name = name,
								IsDisabled = !allTask.Enabled
							});
						}
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to process individual task in lite enumeration", exception);
				}
			}
		}
		catch (COMException exception2)
		{
			AppLogger.WarnString("COM exception while enumerating tasks lite", exception2);
		}
		catch (Exception exception3)
		{
			AppLogger.WarnString("[TaskManager] Failed to enumerate tasks lite during task list retrieval", exception3);
		}
		return list;
	}

	public static bool Validate(string value)
	{
		lock (_syncRoot)
		{
			RunAction2();
			try
			{
				return _taskService.GetTask(value) != null;
			}
			catch
			{
				return false;
			}
		}
	}

	public static bool ValidateString(string value)
	{
		return ResolveBoolean(value).GetValueOrDefault();
	}

	internal static bool? ResolveBoolean(string value)
	{
		if (!TryGetValue(value, out var flag))
		{
			return null;
		}
		return flag;
	}

	internal static bool TryGetValue(string value, out bool? flag)
	{
		lock (_syncRoot)
		{
			try
			{
				RunAction2();
				flag = _taskService.GetTask(value)?.Enabled;
				return true;
			}
			catch (FileNotFoundException)
			{
				flag = null;
				return true;
			}
			catch (COMException ex2) when (ex2.HResult == -2147024894 || ex2.HResult == -2147024893)
			{
				flag = null;
				return true;
			}
			catch (COMException exception)
			{
				AppLogger.WarnString("Failed to check if task is enabled: " + value, exception);
				flag = null;
				return false;
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to check if task is enabled: " + value, exception2);
				flag = null;
				return false;
			}
		}
	}

	private static void RunAction2()
	{
		if (_taskService == null)
		{
			_taskService = new TaskService();
		}
	}
}
