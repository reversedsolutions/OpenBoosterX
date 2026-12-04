using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainPage;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.Audio;
using BoosterX.Modules.Tweaking.Modules.Autoruns;
using BoosterX.Modules.Tweaking.Modules.Backgroundprocesses;
using BoosterX.Modules.Tweaking.Modules.CleanUp;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.Modules.Tweaking.Modules.Devices;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.Modules.Tweaking.Modules.Networkadapter;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.Modules.Tweaking.Modules.Winfeatures;
using BoosterX.Modules.Tweaking.Modules.WinServices;
using BoosterX.Modules.Tweax.Windows;

namespace BoosterX.Core;

internal sealed class NavigationService
{
	private readonly object _syncRoot = new object();

	private readonly List<Page> _list = new List<Page>();

	private readonly FrameRecordEntry _frameRecordEntry = new FrameRecordEntry();

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly IReadOnlyList<Type> _readOnlyList;

	private static readonly NavigationService _navigationService = new NavigationService();

	private Type _type;

	private Frame _frame;

	private MainPage _mainPage;

	private MainWindow _mainWindow;

	private Frame _frame2;

	private Frame _frame3;

	private NavigationService()
	{
		_readOnlyList = new ReadOnlyCollection<Type>(new List<Type>
		{
			typeof(NvidiaPage),
			typeof(BasicSettings),
			typeof(InterruptsPage),
			typeof(PowerSettings),
			typeof(DebloatPage),
			typeof(WinServices),
			typeof(CleanupPage),
			typeof(AutorunsPage),
			typeof(BackgroundprocessesPage),
			typeof(RegistryTweaksPage),
			typeof(TelemetryPage),
			typeof(DevicesPage),
			typeof(TasksPage),
			typeof(CustomizationPage),
			typeof(FeaturesPage),
			typeof(SecurityPage),
			typeof(PlaceboPage),
			typeof(NetworkAdapterPage),
			typeof(AudioPage)
		});
	}

	public static NavigationService GetInstance()
	{
		return _navigationService;
	}

	public IReadOnlyList<Type> GetReadOnlyList()
	{
		return _readOnlyList;
	}

	public IList<Page> GetList()
	{
		return _list;
	}

	public new Type GetType()
	{
		return _type;
	}

	private void SetType(Type type)
	{
		_type = type;
	}

	public Frame GetFrame()
	{
		return _frame;
	}

	public void SetFrame(Frame frame)
	{
		_frame = frame;
	}

	public MainPage GetMainPage()
	{
		return _mainPage;
	}

	public void SetMainPage(MainPage mainPage)
	{
		_mainPage = mainPage;
	}

	public MainWindow GetMainWindow()
	{
		return _mainWindow;
	}

	public void SetMainWindow(MainWindow mainWindow)
	{
		_mainWindow = mainWindow;
	}

	public Frame GetFrame2()
	{
		return _frame2;
	}

	public void SetFrame2(Frame frame)
	{
		_frame2 = frame;
	}

	public Frame GetFrame3()
	{
		return _frame3;
	}

	public void SetFrame3(Frame frame)
	{
		_frame3 = frame;
	}

	public async Task<object> UpdateUiAsync(Type type)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("pageType");
		}
		return await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			lock (_syncRoot)
			{
				return _list.FirstOrDefault((Page page7) => page7.GetType() == type)?.DataContext;
			}
		});
	}

	public async Task<object> UpdateUiAsyncType(Type type)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("pageType");
		}
		return await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			lock (_syncRoot)
			{
				Page page21 = _list.FirstOrDefault((Page page20) => page20.GetType() == type);
				if (page21 == null)
				{
					page21 = (Page)Activator.CreateInstance(type);
					_list.Add(page21);
				}
				return page21;
			}
		});
	}

	public bool CreateBoolean(Type type)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("type");
		}
		return GetType() == type;
	}

	public async Task UpdateUiAsync2(Type type)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("pageType");
		}
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			lock (_syncRoot)
			{
				Page page18 = _list.FirstOrDefault((Page page17) => page17.GetType() == type);
				if (page18 != null)
				{
					_list.Remove(page18);
				}
				_list.Add((Page)Activator.CreateInstance(type));
			}
		});
	}

	public void Navigate<TPage>(Frame frame, bool flag) where TPage : Page, new()
	{
		NavigateAsync<TPage>(frame, flag);
	}

	public async Task NavigateAsync<TPage>(Frame frame, bool flag) where TPage : Page, new()
	{
		await NavigateToViewAsync(typeof(TPage), frame, flag, default(CancellationToken), null);
	}

	internal async Task NavigateToViewAsync(Type type, Frame frame, bool flag2, CancellationToken cancellationToken, Func<bool> selector)
	{
		if (!(type == null) && typeof(Page).IsAssignableFrom(type) && !type.IsAbstract)
		{
			if (frame == null)
			{
				throw new ArgumentNullException("frame");
			}
			if (!ClientConfigManifestService.GetInstance().IsValidType(type))
			{
				return;
			}
			await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: true);
			try
			{
				cancellationToken.ThrowIfCancellationRequested();
				if ((selector != null && !selector()) || (!flag2 && frame.Content?.GetType() == type))
				{
					return;
				}
				await VisualUtils.GoDark(frame, 50).ConfigureAwait(continueOnCapturedContext: true);
				try
				{
					try
					{
						cancellationToken.ThrowIfCancellationRequested();
						if ((selector != null && !selector()) || !ClientConfigManifestService.GetInstance().IsValidType(type))
						{
							return;
						}
						FlowDirection flowDirection = LocalizationManager.GetInstance().GetFlowDirection();
						Type type2 = (frame.Content as Page)?.GetType();
						Page page16;
						lock (_syncRoot)
						{
							Page page15 = _list.FirstOrDefault((Page page14) => page14.GetType() == type);
							if (page15 != null && !flag2)
							{
								page16 = page15;
							}
							else
							{
								if (page15 != null)
								{
									_list.Remove(page15);
								}
								page16 = (Page)Activator.CreateInstance(type);
								_list.Add(page16);
							}
						}
						page16.FlowDirection = flowDirection;
						if ((frame.NavigationService ?? throw new InvalidOperationException("Frame has no NavigationService.")).Navigate(page16))
						{
							_frameRecordEntry.ResetState(frame, type2);
							if (frame == GetFrame3())
							{
								SetType(type);
							}
						}
						return;
					}
					catch (OperationCanceledException)
					{
						throw;
					}
					catch (Exception exception)
					{
						AppLogger.LogError(exception);
						goto end_IL_0236;
					}
					end_IL_0236:;
				}
				finally
				{
					await VisualUtils.GoVisible(frame, 50).ConfigureAwait(continueOnCapturedContext: true);
				}
				return;
			}
			finally
			{
				_semaphore.Release();
			}
		}
		throw new ArgumentException("A concrete WPF page type is required.", "pageType");
	}

	public void RunAction()
	{
		NavigateToViewAsyncBoolean(enabled: false);
	}

	public void RunAction2()
	{
		NavigateToViewAsyncBoolean(enabled: true);
	}

	private async Task NavigateToViewAsyncBoolean(bool enabled)
	{
		Frame frame = null;
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: true);
		try
		{
			try
			{
				if (!_frameRecordEntry.TryGetValue(enabled, out var frameRecord) || frameRecord.Frame == null)
				{
					return;
				}
				frame = frameRecord.Frame;
				Page page32;
				lock (_syncRoot)
				{
					page32 = _list.FirstOrDefault((Page page31) => page31.GetType() == frameRecord.GetType());
				}
				if (page32 == null || !ClientConfigManifestService.GetInstance().IsValidType(frameRecord.GetType()))
				{
					goto end_IL_00a7;
				}
				System.Windows.Navigation.NavigationService navigationService = frame.NavigationService;
				if (navigationService == null)
				{
					goto end_IL_00a7;
				}
				await VisualUtils.GoDark(frame).ConfigureAwait(continueOnCapturedContext: true);
				Type type = (frame.Content as Page)?.GetType();
				page32.FlowDirection = LocalizationManager.GetInstance().GetFlowDirection();
				if (!navigationService.Navigate(page32))
				{
					goto end_IL_00a7;
				}
				_frameRecordEntry.Validate(enabled, frameRecord, frame, type);
				if (frame == GetFrame3())
				{
					SetType(frameRecord.GetType());
				}
				return;
				end_IL_00a7:;
			}
			catch (Exception exception)
			{
				AppLogger.LogError(exception);
				goto end_IL_00a0;
			}
			end_IL_00a0:;
		}
		finally
		{
			try
			{
				if (frame != null)
				{
					await VisualUtils.GoVisible(frame).ConfigureAwait(continueOnCapturedContext: true);
				}
			}
			finally
			{
				_semaphore.Release();
			}
		}
	}

	public void RunAction3()
	{
		new CustomWindow().Show();
	}

	public Window UpdateUi(Type type)
	{
		if ((object)type == null)
		{
			throw new ArgumentNullException("type");
		}
		return Application.Current.Dispatcher.Invoke(() => Application.Current.Windows.Cast<Window>().FirstOrDefault((Window window10) => window10.GetType() == type));
	}

	public MainWindow UpdateUi2()
	{
		return Application.Current.Dispatcher.Invoke((Func<MainWindow>)GetMainWindow2);
	}

	public async Task UpdateUiAsync3()
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: true);
		try
		{
			await Application.Current.Dispatcher.InvokeAsync(ResetState);
		}
		finally
		{
			_semaphore.Release();
		}
		await Task.Run(delegate
		{
			try
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
			catch
			{
			}
			SystemManagerService8.CleanupResources();
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	private MainWindow GetMainWindow2()
	{
		if (GetMainWindow() != null)
		{
			return GetMainWindow();
		}
		if (GetFrame() == null)
		{
			return null;
		}
		SetMainWindow(Window.GetWindow(GetFrame()) as MainWindow);
		return GetMainWindow();
	}

	private void ResetState()
	{
		lock (_syncRoot)
		{
			_list.Clear();
			SetType(null);
		}
		_frameRecordEntry.ResetState2();
	}
}
