using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.CleanUp;

namespace BoosterX.Core;

internal sealed class AnimationOpacityModelHandler
{
	private static readonly object _syncRoot = new object();

	private static readonly object _syncRoot2 = new object();

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static bool _isEnabled = false;

	private static Task _task = Task.CompletedTask;

	private static CancellationTokenSource _cts;

	private static bool _isEnabled2;

	public static AnimationOpacityModel AnimationOpacityModel = UpdateUi();

	public static AnimationOpacityModel ResolveAnimationOpacityModel(bool enabled)
	{
		lock (_syncRoot)
		{
			if (!_isEnabled || enabled)
			{
				_isEnabled = true;
				_task = RunSynchronizedAsync();
			}
		}
		return AnimationOpacityModel;
	}

	private static async Task RunSynchronizedAsync()
	{
		await _semaphore.WaitAsync();
		await UpdateUiAsync(AnimationOpacityModel.RunAction2);
		try
		{
			TweakQueueManager.GetInstance().RemoveEntry2<CleanUpService2>();
			await UpdateUiAsync(AnimationOpacityModel.ResetState);
			await ParseViewModelAsync();
			CancelOperation2();
		}
		finally
		{
			await UpdateUiAsync(AnimationOpacityModel.RunAction3);
			_semaphore.Release();
		}
	}

	private static AnimationOpacityModel UpdateUi()
	{
		Application current = Application.Current;
		if (current != null && !current.Dispatcher.CheckAccess())
		{
			return current.Dispatcher.Invoke(() => new AnimationOpacityModel());
		}
		return new AnimationOpacityModel();
	}

	private static async Task UpdateUiAsync(Action callback)
	{
		Application current = Application.Current;
		if (current == null || current.Dispatcher.CheckAccess())
		{
			callback();
		}
		else
		{
			await current.Dispatcher.InvokeAsync(callback);
		}
	}

	private static async Task ParseViewModelAsync()
	{
		try
		{
			await Task.Run(delegate
			{
				List<NameDto2> list2 = GetNameDto2();
				Application.Current.Dispatcher.Invoke(delegate
				{
					AnimationOpacityModel.ApplyNameDto2(list2);
					AnimationOpacityModel.RegistryCleanModel = new DescriptionModel();
				});
				UpdateUiNameDto2(list2);
				try
				{
					foreach (ManufacturerModel2 manufacturerModel2 in PnpUtilsService.GetManufacturerModel2())
					{
						try
						{
							if (!manufacturerModel2.Name.StartsWith("WAN Miniport") && !manufacturerModel2.Name.IsNullOrEmptyOrLiteralNull())
							{
								Application.Current.Dispatcher.Invoke(delegate
								{
									AnimationOpacityModel.DisconnectedDevicesModels.Add(new IconModel4(manufacturerModel2));
								});
							}
						}
						catch (Exception exception2)
						{
							AppLogger.WarnString("Failed to add disconnected device to cleanup list", exception2);
						}
					}
				}
				catch (Exception exception3)
				{
					AppLogger.WarnString("Failed to get disconnected devices for cleanup", exception3);
				}
				try
				{
					TaskManager.GetInstance().RunAction(enabled: false);
					if (!TaskManager.GetInstance().Validate2())
					{
						AppLogger.Warn("AppxPackageManager returned empty package list - skipping orphan folder detection");
					}
					else
					{
						HashSet<string> @string = TaskManager.GetInstance().GetString();
						List<string> list3;
						try
						{
							list3 = Directory.GetDirectories("C:\\Program Files\\WindowsApps").ToList();
						}
						catch (Exception exception4)
						{
							AppLogger.WarnString("Failed to access WindowsApps directory", exception4);
							list3 = new List<string>();
						}
						List<string> list4 = new List<string>();
						foreach (string item in list3)
						{
							try
							{
								string[] array = item.Split('\\');
								if (array.Length == 0)
								{
									AppLogger.Warn("Skipping directory with empty path parts: " + item);
								}
								else
								{
									string text3 = array.Last();
									bool flag = false;
									foreach (string item2 in BoosterXService.List10)
									{
										if (text3 == item2)
										{
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										list4.Add(text3);
									}
								}
							}
							catch (Exception exception5)
							{
								AppLogger.WarnString("Failed to filter directory: " + item, exception5);
							}
						}
						if (list4.Count > 0)
						{
							Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
							foreach (string item3 in list4)
							{
								try
								{
									string[] array2 = item3.Split('_');
									if (array2.Length < 2)
									{
										AppLogger.Warn("Skipping directory with insufficient underscore parts: " + item3);
									}
									else
									{
										string key = array2[0];
										if (!dictionary.ContainsKey(key))
										{
											dictionary[key] = new List<string>();
										}
										dictionary[key].Add(item3);
									}
								}
								catch (Exception exception6)
								{
									AppLogger.WarnString("Failed to group directory: " + item3, exception6);
								}
							}
							{
								foreach (KeyValuePair<string, List<string>> item4 in dictionary)
								{
									try
									{
										string text = item4.Key;
										List<string> value27 = item4.Value;
										if (!@string.Contains(text) && !value27.Any(delegate(string value25)
										{
											string[] array4 = value25.Split('_');
											if (array4.Length >= 2)
											{
												string value28 = array4[0] + "_" + array4[1];
												return TaskManager.GetInstance().Validate3(value28);
											}
											return false;
										}))
										{
											List<string> list = value27.Select((string value26) => Path.Combine("C:\\Program Files\\WindowsApps", value26)).ToList();
											string[] array3 = value27[0].Split('_');
											string text2 = ((array3.Length >= 2) ? (array3[0] + "_" + array3[1]) : text);
											Application.Current.Dispatcher.Invoke(delegate
											{
												SizeModel sizeModel = new SizeModel
												{
													Name = text2,
													PackageName = text,
													InstallLocations = list
												};
												AnimationOpacityModel.DeletedUwpCleanModels.Add(sizeModel);
												sizeModel.UpdateAsync3().ApplyTask(flag: false);
											});
										}
									}
									catch (Exception exception7)
									{
										AppLogger.WarnString("Failed to process package group: " + item4.Key, exception7);
									}
								}
								return;
							}
						}
					}
				}
				catch (Exception exception8)
				{
					AppLogger.WarnString("Failed to process WindowsApps for cleanup", exception8);
				}
			});
		}
		catch (Exception exception)
		{
			AppLogger.Error("ParseViewModelAsync failed", exception);
		}
	}

	public static ObservableCollection<PathDetailsModel> ResolvePathDetailsModel(bool enabled)
	{
		ObservableCollection<PathDetailsModel> result = UpdateUiNameDto2(GetNameDto2());
		if (enabled)
		{
			CancelOperation2();
		}
		return result;
	}

	private static ObservableCollection<PathDetailsModel> UpdateUiNameDto2(IEnumerable<NameDto2> items)
	{
		foreach (NameDto2 nameDto228 in items.Where((NameDto2 nameDto227) => string.IsNullOrWhiteSpace(nameDto227.Type) || nameDto227.Type == "Files"))
		{
			if (NameDtoHelper.IsValidNameDto2(nameDto228))
			{
				Application.Current.Dispatcher.Invoke(delegate
				{
					AnimationOpacityModel.CleanUpModels.Add(new PathDetailsModel(nameDto228));
				});
			}
		}
		return AnimationOpacityModel.CleanUpModels;
	}

	public static void RunAction()
	{
		lock (_syncRoot2)
		{
			_isEnabled2 = true;
		}
		CancelOperation2();
	}

	public static void CancelOperation()
	{
		lock (_syncRoot2)
		{
			_isEnabled2 = false;
			_cts?.Cancel();
		}
	}

	private static void CancelOperation2()
	{
		CancellationTokenSource cancellationTokenSource;
		PathDetailsModel[] items;
		lock (_syncRoot2)
		{
			if (!_isEnabled2)
			{
				return;
			}
			_cts?.Cancel();
			cancellationTokenSource = (_cts = new CancellationTokenSource());
			items = AnimationOpacityModel.CleanUpModels.Where((PathDetailsModel pathDetailsMod28) => !pathDetailsMod28.ToDelete).ToArray();
		}
		CleanupResourcesAsync(items, cancellationTokenSource).ApplyTask(flag: false);
	}

	private static async Task CleanupResourcesAsync(IEnumerable<PathDetailsModel> items, CancellationTokenSource cancellationTokenSource)
	{
		try
		{
			await Task.WhenAll(items.Select((PathDetailsModel pathDetailsMod39) => pathDetailsMod39.UpdateUiAsync(cancellationTokenSource.Token)));
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
		}
		finally
		{
			lock (_syncRoot2)
			{
				if (_cts == cancellationTokenSource)
				{
					_cts = null;
				}
			}
			cancellationTokenSource.Dispose();
		}
	}

	private static List<NameDto2> GetNameDto2()
	{
		List<NameDto2> list = new CoreItem25().Compute<List<NameDto2>>(TweaksResourceLoader.List.First((TweaksResourceLoader.DataContextItem dataContextIte29) => dataContextIte29.Type == typeof(CleanupPage)).JsonPath);
		if (list == null)
		{
			AppLogger.Warn("ReadDefinitions: embedded CleanUp resource returned null");
			return new List<NameDto2>();
		}
		return list;
	}

	public static async Task CleanupResourcesAsync2()
	{
		await UpdateAsync2();
		if (AnimationOpacityModel.RegistryCleanModel != null)
		{
			AnimationOpacityModel.RegistryCleanModel.ToDelete = true;
		}
		foreach (PathDetailsModel cleanUpModel in AnimationOpacityModel.CleanUpModels)
		{
			cleanUpModel.ToDelete = true;
		}
		AnimationOpacityModel.UwpGroup.ToDelete = true;
		AnimationOpacityModel.DevicesGroup.ToDelete = true;
	}

	public static async Task CleanupResourcesAsync3()
	{
		await UpdateAsync2();
		if (AnimationOpacityModel.RegistryCleanModel != null)
		{
			AnimationOpacityModel.RegistryCleanModel.ToDelete = true;
		}
		foreach (PathDetailsModel cleanUpModel in AnimationOpacityModel.CleanUpModels)
		{
			cleanUpModel.ToDelete = cleanUpModel.Validate2();
		}
		AnimationOpacityModel.UwpGroup.ToDelete = true;
		AnimationOpacityModel.DevicesGroup.ToDelete = true;
	}

	public static async Task UpdateAsync()
	{
		Task task;
		lock (_syncRoot)
		{
			task = _task;
		}
		await task;
	}

	internal static async Task CleanupResourcesAsync4()
	{
		await UpdateAsync2();
		foreach (IconModel4 disconnectedDevicesModel in AnimationOpacityModel.DisconnectedDevicesModels)
		{
			disconnectedDevicesModel.ToDelete = true;
		}
	}

	internal static async Task CleanupResourcesAsync5()
	{
		await UpdateAsync2();
		foreach (SizeModel deletedUwpCleanModel in AnimationOpacityModel.DeletedUwpCleanModels)
		{
			deletedUwpCleanModel.ToDelete = true;
		}
	}

	internal static async Task CleanupResourcesAsyncString(string value)
	{
		await UpdateAsync2();
		foreach (PathDetailsModel item in AnimationOpacityModel.CleanUpModels.Where((PathDetailsModel pathDetailsMod31) => string.IsNullOrWhiteSpace(value) || pathDetailsMod31.HeaderKey == value))
		{
			item.ToDelete = true;
		}
	}

	private static async Task UpdateAsync2()
	{
		ResolveAnimationOpacityModel(enabled: false);
		await UpdateAsync();
	}
}
