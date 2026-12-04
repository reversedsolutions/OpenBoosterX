using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class AutoRunsControllerService
{
	public enum Kind
	{
		File,
		Registry,
		Appx,
		Task,
		Service
	}

	public sealed class AllAutorunsItem : ObservableViewModelBase
	{
		private readonly AnimationOpacityModel2 _animationOpacity;

		private BoosterX.UI.FileMode? _fileMode;

		public ObservableCollection<AutorunVMService> AllAutoruns { get; } = new ObservableCollection<AutorunVMService>();


		public ListCollectionView AutorunsView { get; }

		public double AnimationOpacity => _animationOpacity.AnimationOpacity;

		public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

		public double MainOpacity => _animationOpacity.MainOpacity;

		public AllAutorunsItem()
		{
			_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged);
			AutorunsView = new ListCollectionView(AllAutoruns);
			AutorunsView.Filter = Validate2;
		}

		private bool Validate2(object value)
		{
			if (value is AutorunVMService autorunVMService && autorunVMService.SearchVisibility == Visibility.Visible)
			{
				if (_fileMode.HasValue)
				{
					return autorunVMService.Type == _fileMode.Value;
				}
				return true;
			}
			return false;
		}

		public void ApplyFileMode(BoosterX.UI.FileMode? fileMode)
		{
			_fileMode = fileMode;
			RunAction2();
		}

		public void RunAction2()
		{
			AutorunsView.Refresh();
			AddEntry();
		}

		public IReadOnlyList<AutorunVMService> GetAutorunVMService()
		{
			return AutorunsView.Cast<AutorunVMService>().ToList();
		}

		private void AddEntry()
		{
			foreach (AutorunVMService allAutorun in AllAutoruns)
			{
				allAutorun.CategoryHeader = string.Empty;
			}
			HashSet<BoosterX.UI.FileMode> hashSet = new HashSet<BoosterX.UI.FileMode>();
			foreach (AutorunVMService item in AutorunsView.Cast<AutorunVMService>())
			{
				if (hashSet.Add(item.Type))
				{
					item.CategoryHeader = item.CategoryTitle;
				}
			}
		}

		public void ResetState()
		{
			AllAutoruns.Clear();
		}

		public void RunAction3()
		{
			_animationOpacity.RunAction();
		}

		public void RunAction4()
		{
			_animationOpacity.RunAction2();
		}
	}

	public sealed class TypeItem
	{
		private Kind _kind;

		private bool _flag;

		public BoosterX.UI.FileMode Type { get; set; }

		public string Name { get; set; }

		public string ARPath { get; set; }

		public string Description { get; set; }

		public string Runs { get; set; }

		public string IconSource { get; set; }

		public bool? Status { get; set; }

		public Kind GetKind()
		{
			return _kind;
		}

		public void SetKind(Kind kind)
		{
			_kind = kind;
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

	private static AllAutorunsItem _allAutorunsItem;

	private static readonly object _syncRoot = new object();

	private static List<TypeItem> _list = new List<TypeItem>();

	private static List<TypeItem> _list2 = new List<TypeItem>();

	private static Task<List<TypeItem>> _task;

	private static Task<List<TypeItem>> _task2;

	private static bool _isEnabled = false;

	private static bool _isEnabled2 = false;

	private static bool _isEnabled3 = false;

	private static bool _isEnabled4 = false;

	public static void RemoveEntry(AutorunVMService autorunVMService)
	{
		AllAutorunsItem allAutorunsItem = UpdateUi();
		allAutorunsItem.AllAutoruns.Remove(autorunVMService);
		allAutorunsItem.RunAction2();
	}

	public static AllAutorunsItem ResolveAllAutorunsItem(bool enabled)
	{
		AllAutorunsItem result = UpdateUi();
		if (!_isEnabled || enabled)
		{
			_isEnabled = true;
			_isEnabled2 = false;
			TweakQueueManager.GetInstance().RemoveEntry2<AutorunsTweakService>();
			lock (_syncRoot)
			{
				_isEnabled3 = false;
				_isEnabled4 = false;
			}
			RunAction();
		}
		return result;
	}

	private static AllAutorunsItem UpdateUi()
	{
		if (_allAutorunsItem != null)
		{
			return _allAutorunsItem;
		}
		Application application = Application.Current ?? throw new InvalidOperationException("The Autoruns view model cannot be created before WPF application startup.");
		if (!application.Dispatcher.CheckAccess())
		{
			return application.Dispatcher.Invoke((Func<AllAutorunsItem>)UpdateUi);
		}
		return _allAutorunsItem ?? (_allAutorunsItem = new AllAutorunsItem());
	}

	public static async Task<List<TypeItem>> ResolveListAsync(bool enabled)
	{
		Task<List<TypeItem>> task;
		lock (_syncRoot)
		{
			if (enabled && _isEnabled3)
			{
				_isEnabled3 = false;
			}
			if (!enabled && _isEnabled3)
			{
				return new List<TypeItem>(_list);
			}
			if (_task == null)
			{
				_task = Task.Run(() => ReadRegistryValue(enabled: true));
			}
			task = _task;
		}
		return await ResolveListAsyncList(task).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<List<TypeItem>> GetListAsync()
	{
		Task<List<TypeItem>> task;
		lock (_syncRoot)
		{
			if (_isEnabled3)
			{
				return new List<TypeItem>(_list);
			}
			if (_isEnabled4)
			{
				return new List<TypeItem>(_list2);
			}
			if (_task2 == null)
			{
				_task2 = Task.Run(() => ReadRegistryValue(enabled: false));
			}
			task = _task2;
		}
		return await ResolveListAsync2(task).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static void RunAction()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private static async Task UpdateUiAsync()
	{
		try
		{
			_allAutorunsItem.RunAction3();
			List<TypeItem> list = await ResolveListAsync(enabled: false);
			Application.Current.Dispatcher.Invoke(delegate
			{
				_allAutorunsItem.ResetState();
				foreach (TypeItem item in list)
				{
					AddEntry(item);
				}
				_allAutorunsItem.RunAction2();
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AutoRunsController] Failed to load autoruns view model", exception);
		}
		finally
		{
			_isEnabled2 = true;
			_allAutorunsItem.RunAction4();
		}
	}

	private static async Task<List<TypeItem>> ResolveListAsyncList(Task<List<TypeItem>> task)
	{
		try
		{
			List<TypeItem> list = await task.ConfigureAwait(continueOnCapturedContext: false);
			lock (_syncRoot)
			{
				_list = list;
				_list2 = list;
				_isEnabled3 = true;
				_isEnabled4 = true;
				if (_task == task)
				{
					_task = null;
				}
				return new List<TypeItem>(_list);
			}
		}
		finally
		{
			lock (_syncRoot)
			{
				if (_task == task)
				{
					_task = null;
				}
			}
		}
	}

	private static async Task<List<TypeItem>> ResolveListAsync2(Task<List<TypeItem>> task)
	{
		try
		{
			List<TypeItem> list = await task.ConfigureAwait(continueOnCapturedContext: false);
			lock (_syncRoot)
			{
				if (!_isEnabled3)
				{
					_list2 = list;
					_isEnabled4 = true;
				}
				if (_task2 == task)
				{
					_task2 = null;
				}
				return _isEnabled3 ? new List<TypeItem>(_list) : new List<TypeItem>(_list2);
			}
		}
		finally
		{
			lock (_syncRoot)
			{
				if (_task2 == task)
				{
					_task2 = null;
				}
			}
		}
	}

	private static void AddEntry(TypeItem typeItem)
	{
		AutorunVMService item = new AutorunVMService
		{
			IconSource = typeItem.IconSource,
			Type = typeItem.Type,
			Name = typeItem.Name,
			Runs = typeItem.Runs,
			Description = typeItem.Description,
			ARPath = typeItem.ARPath,
			NewStatus = typeItem.Status,
			StartupApprovedDisabled = typeItem.GetFlag()
		};
		_allAutorunsItem.AllAutoruns.Add(item);
	}

	private static List<TypeItem> ReadRegistryValue(bool enabled)
	{
		List<TypeItem> list = new List<TypeItem>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		string text2 = (enabled ? "Full" : "FutureProof");
		AppLogger.Info("[AutoRunsController] LoadEntriesCore." + text2 + ".Registry started");
		foreach (RegistryKey item in DisabledDevicesService.List)
		{
			try
			{
				if (item == null)
				{
					continue;
				}
				string text3 = item.ToString();
				string[] valueNames = item.GetValueNames();
				foreach (string text4 in valueNames)
				{
					if (!text4.IsNullOrEmptyOrLiteralNull())
					{
						string text5 = item.GetValue(text4)?.ToString();
						if (text5 != null)
						{
							bool flag;
							bool flag2 = !(flag = text3.EndsWith("AutorunsDisabled", StringComparison.OrdinalIgnoreCase)) && StartupApprovedServiceHelper.ReadRegistryValue(BoosterX.UI.FileMode.Registry, text3, text4);
							TypeItem typeItem = new TypeItem();
							typeItem.SetKind(Kind.Registry);
							typeItem.IconSource = text5;
							typeItem.Type = BoosterX.UI.FileMode.Registry;
							typeItem.Name = text4;
							typeItem.Runs = text5;
							typeItem.Description = text4;
							typeItem.ARPath = text3;
							typeItem.Status = flag || flag2;
							typeItem.SetFlag(flag2);
							list.Add(typeItem);
						}
					}
				}
			}
			catch
			{
			}
		}
		AppLogger.Info($"[AutoRunsController] LoadEntriesCore.{text2}.Registry completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list.Count}");
		stopwatch.Restart();
		AppLogger.Info("[AutoRunsController] LoadEntriesCore." + text2 + ".Appx started");
		try
		{
			IReadOnlyList<PowerShellUtilsHelper.NameItem> readOnlyList2;
			if (!enabled)
			{
				IReadOnlyList<PowerShellUtilsHelper.NameItem> readOnlyList = Array.Empty<PowerShellUtilsHelper.NameItem>();
				readOnlyList2 = readOnlyList;
			}
			else
			{
				readOnlyList2 = GetNameItem();
			}
			IReadOnlyList<PowerShellUtilsHelper.NameItem> items = readOnlyList2;
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\SystemAppData");
			if (registryKey != null)
			{
				string[] valueNames = registryKey.GetSubKeyNames();
				foreach (string text6 in valueNames)
				{
					try
					{
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text6);
						if (registryKey2 != null)
						{
							int? num = ReadRegistryValueRegistryKey(registryKey2);
							if (num.HasValue)
							{
								string text7 = ReadRegistryValue2(registryKey2);
								PowerShellUtilsHelper.NameItem nameItem = ResolveNameItem(items, text7, text6);
								string text8 = FormatText(nameItem, text7, text6);
								string iconSource = FormatTextNameItem(nameItem);
								string aRPath = registryKey2.ToString();
								bool value26 = Validate(num.Value);
								TypeItem typeItem2 = new TypeItem();
								typeItem2.SetKind(Kind.Appx);
								typeItem2.IconSource = iconSource;
								typeItem2.Type = BoosterX.UI.FileMode.Registry;
								typeItem2.Name = text8;
								typeItem2.Runs = text6;
								typeItem2.Description = (text7.IsNullOrEmptyOrLiteralNull() ? text8 : text7);
								typeItem2.ARPath = aRPath;
								typeItem2.Status = value26;
								list.Add(typeItem2);
							}
						}
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		AppLogger.Info($"[AutoRunsController] LoadEntriesCore.{text2}.Appx completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list.Count}");
		stopwatch.Restart();
		AppLogger.Info("[AutoRunsController] LoadEntriesCore." + text2 + ".Files started");
		foreach (string item2 in CoreItem11.List)
		{
			if (!Directory.Exists(item2))
			{
				continue;
			}
			string[] valueNames = Directory.GetFiles(item2);
			foreach (string text9 in valueNames)
			{
				if (text9.Contains("desktop.ini"))
				{
					continue;
				}
				try
				{
					FileInfo fileInfo = new FileInfo(text9);
					string fullPath = Path.GetFullPath(item2);
					if (!fileInfo.Name.IsNullOrEmptyOrLiteralNull())
					{
						string text10 = FileUtilsService.FormatText5(text9);
						bool flag3;
						bool flag4 = !(flag3 = fullPath.EndsWith("AutorunsDisabled", StringComparison.OrdinalIgnoreCase)) && StartupApprovedServiceHelper.ReadRegistryValue(BoosterX.UI.FileMode.File, fullPath, fileInfo.Name);
						TypeItem typeItem3 = new TypeItem();
						typeItem3.SetKind(Kind.File);
						typeItem3.IconSource = text10;
						typeItem3.Type = BoosterX.UI.FileMode.File;
						typeItem3.Name = fileInfo.Name;
						typeItem3.Runs = text10;
						typeItem3.Description = fileInfo.FullName;
						typeItem3.ARPath = fullPath;
						typeItem3.Status = flag3 || flag4;
						typeItem3.SetFlag(flag4);
						list.Add(typeItem3);
					}
				}
				catch
				{
				}
			}
		}
		AppLogger.Info($"[AutoRunsController] LoadEntriesCore.{text2}.Files completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list.Count}");
		stopwatch.Restart();
		AppLogger.Info("[AutoRunsController] LoadEntriesCore." + text2 + ".Tasks started");
		foreach (TaskManagerService.PathItem2 item3 in TaskManagerService.GetPathItem2())
		{
			try
			{
				string name = item3.Name;
				if (name == null || !name.StartsWith("BoosterX_", StringComparison.OrdinalIgnoreCase))
				{
					TypeItem typeItem4 = new TypeItem();
					typeItem4.SetKind(Kind.Task);
					typeItem4.IconSource = item3.Command;
					typeItem4.Type = BoosterX.UI.FileMode.Task;
					typeItem4.Name = item3.Name;
					typeItem4.Runs = item3.Command;
					typeItem4.Description = item3.Description;
					typeItem4.ARPath = item3.Path;
					typeItem4.Status = item3.IsEnabled;
					list.Add(typeItem4);
				}
			}
			catch
			{
			}
		}
		AppLogger.Info($"[AutoRunsController] LoadEntriesCore.{text2}.Tasks completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list.Count}");
		stopwatch.Restart();
		AppLogger.Info("[AutoRunsController] LoadEntriesCore." + text2 + ".Services started");
		try
		{
			using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
			string[] array;
			if (registryKey3 != null)
			{
				array = registryKey3.GetSubKeyNames();
				if (array != null)
				{
					goto IL_05c9;
				}
			}
			array = Array.Empty<string>();
			goto IL_05c9;
			IL_05c9:
			string[] valueNames = array;
			foreach (string text in valueNames)
			{
				try
				{
					if (text.IsNullOrEmptyOrLiteralNull() || BoosterXService.List5.Any((string value25) => value25.Contains(text)))
					{
						continue;
					}
					using RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text);
					if (registryKey4 == null || !registryKey4.GetValueNames().Any((string value21) => value21.ToString() == "ImagePath"))
					{
						continue;
					}
					string text11 = registryKey4.GetValue("ImagePath")?.ToString();
					if (text11 != null)
					{
						string text12 = text11.ToLower();
						if (!text12.Contains("system32") && !text12.Contains("c:\\windows"))
						{
							bool value27 = registryKey4.GetValue("Start")?.ToString() == "4";
							string description = registryKey4.GetValue("Description")?.ToString();
							TypeItem typeItem5 = new TypeItem();
							typeItem5.SetKind(Kind.Service);
							typeItem5.IconSource = text11;
							typeItem5.Type = BoosterX.UI.FileMode.Service;
							typeItem5.Name = text;
							typeItem5.Runs = text11;
							typeItem5.Description = description;
							typeItem5.ARPath = registryKey4.ToString();
							typeItem5.Status = value27;
							list.Add(typeItem5);
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		AppLogger.Info($"[AutoRunsController] LoadEntriesCore.{text2}.Services completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list.Count}");
		return list;
	}

	private static IReadOnlyList<PowerShellUtilsHelper.NameItem> GetNameItem()
	{
		try
		{
			return TaskManager.GetInstance().GetNameItem2();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AutoRunsController] Failed to load AppX package metadata", exception);
			return Array.Empty<PowerShellUtilsHelper.NameItem>();
		}
	}

	private static PowerShellUtilsHelper.NameItem ResolveNameItem(IReadOnlyList<PowerShellUtilsHelper.NameItem> items, string text, string text2)
	{
		return CoreUtility8.ResolveNameItem(items, text, text2, null);
	}

	private static string FormatText(PowerShellUtilsHelper.NameItem nameItem, string text, string text2)
	{
		string text3 = (text.IsNullOrEmptyOrLiteralNull() ? text2 : text);
		return CoreUtility8.FormatText(nameItem, text3);
	}

	private static string FormatTextNameItem(PowerShellUtilsHelper.NameItem nameItem)
	{
		return CoreUtility8.FormatTextNameItem(nameItem);
	}

	private static string FormatTextString(string value)
	{
		if (value.IsNullOrEmptyOrLiteralNull())
		{
			return string.Empty;
		}
		int num = value.IndexOf('_');
		if (num <= 0)
		{
			return value;
		}
		return value.Substring(0, num);
	}

	private static bool Validate(int value)
	{
		if (value != 0 && value != 1)
		{
			return value == 3;
		}
		return true;
	}

	private static int? ReadRegistryValueRegistryKey(RegistryKey registryKey)
	{
		try
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				if (text == null)
				{
					continue;
				}
				RegistryKey registryKey2 = registryKey.OpenSubKey(text);
				if (registryKey2 != null)
				{
					int? result = ResolveInt32(registryKey2.GetValue("State"));
					if (result.HasValue)
					{
						return result;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string ReadRegistryValue2(RegistryKey registryKey)
	{
		try
		{
			string text = registryKey.GetValue("PackageFullName") as string;
			if (!text.IsNullOrEmptyOrLiteralNull())
			{
				return text;
			}
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Schemas");
			if (registryKey2 == null)
			{
				return null;
			}
			string text2 = registryKey2.GetValue("PackageFullName") as string;
			if (!text2.IsNullOrEmptyOrLiteralNull())
			{
				return text2;
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				using RegistryKey registryKey3 = registryKey2.OpenSubKey(name);
				if (registryKey3 != null)
				{
					string text3 = registryKey3.GetValue("PackageFullName") as string;
					if (!text3.IsNullOrEmptyOrLiteralNull())
					{
						return text3;
					}
					string text4 = registryKey3.GetValue(string.Empty) as string;
					if (!text4.IsNullOrEmptyOrLiteralNull())
					{
						return text4;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static int? ResolveInt32(object value)
	{
		if (value == null)
		{
			return null;
		}
		try
		{
			return Convert.ToInt32(value);
		}
		catch
		{
			return null;
		}
	}

	public static async Task CleanupResourcesAsync()
	{
		if (!_isEnabled)
		{
			ResolveAllAutorunsItem(enabled: false);
		}
		await UpdateAsync();
		foreach (AutorunVMService item in _allAutorunsItem.GetAutorunVMService())
		{
			item.NewStatus = false;
		}
	}

	internal static async Task CleanupResourcesAsync2()
	{
		if (!LicenseStateStore.IsProActive())
		{
			return;
		}
		if (!_isEnabled)
		{
			ResolveAllAutorunsItem(enabled: false);
		}
		await UpdateAsync();
		foreach (AutorunVMService autorunVMService in _allAutorunsItem.GetAutorunVMService())
		{
			bool isEnabled = false;
			BoosterXService.List7.ForEach(delegate(string value31)
			{
				if (autorunVMService.Name.ToLower().Contains(value31))
				{
					isEnabled = true;
				}
			});
			if (isEnabled)
			{
				continue;
			}
			BoosterXService.List6.ForEach(delegate(string value23)
			{
				if (autorunVMService.Name.ToLower().Contains(value23))
				{
					autorunVMService.NewStatus = true;
				}
			});
		}
	}

	public static async Task CleanupResourcesAsync3()
	{
		if (!_isEnabled)
		{
			ResolveAllAutorunsItem(enabled: false);
		}
		await UpdateAsync();
		foreach (AutorunVMService item in _allAutorunsItem.GetAutorunVMService())
		{
			item.NewStatus = true;
		}
	}

	public static async Task UpdateAsync()
	{
		int num = 0;
		while (!_isEnabled2)
		{
			await Task.Delay(20);
			if (num <= 500)
			{
				num++;
				continue;
			}
			break;
		}
	}

	public static async Task<List<TypeDto2>> GetListAsync2()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		try
		{
			foreach (TypeItem item in await ResolveListAsync(enabled: false))
			{
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.Autoruns,
					Name = (item.Name ?? string.Empty).StripGuidSuffix(),
					State = item.Status.ToString()
				});
			}
		}
		catch
		{
		}
		return list;
	}
}
