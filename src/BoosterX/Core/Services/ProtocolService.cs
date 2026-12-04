using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using BoosterX.Modules.MainWindow;

namespace BoosterX.Core;

internal sealed class ProtocolService : IDisposable
{
	private readonly Dispatcher _dispatcher;

	private readonly DispatcherTimer _timer;

	private readonly ProtocolService2 _protocolService2;

	private CancellationTokenSource _cancellationTokenSource;

	private string _text;

	private bool _isEnabled;

	private bool _isEnabled2;

	internal ProtocolService(Dispatcher dispatcher)
	{
		ProtocolService protocolService = this;
		_dispatcher = dispatcher;
		_timer = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, RunAction2, dispatcher);
		_timer.Stop();
		_protocolService2 = new ProtocolService2(ProtocolService2.GetText(), delegate(string value6)
		{
			dispatcher.BeginInvoke((Action)delegate
			{
				protocolService.CancelOperation(value6);
			});
		});
	}

	internal bool Validate()
	{
		return _protocolService2.GetFlag();
	}

	internal void CancelOperation(string value)
	{
		_dispatcher.VerifyAccess();
		if (!_isEnabled2)
		{
			_text = value;
			_cancellationTokenSource?.Cancel();
			RunAction();
			_timer.Start();
		}
	}

	private static MainWindow GetMainWindow()
	{
		return Application.Current?.Windows.OfType<MainWindow>().FirstOrDefault();
	}

	private static void RunAction()
	{
		MainWindow mainWindow = GetMainWindow();
		if (mainWindow != null)
		{
			if (mainWindow.WindowState == WindowState.Minimized)
			{
				mainWindow.WindowState = WindowState.Normal;
			}
			mainWindow.Show();
			mainWindow.Activate();
		}
	}

	private async void RunAction2(object sender, EventArgs e)
	{
		if (_isEnabled2 || _isEnabled)
		{
			return;
		}
		if (_text == null)
		{
			_timer.Stop();
			return;
		}
		MainWindow mainWindow = GetMainWindow();
		if (mainWindow == null || !mainWindow.IsLoaded)
		{
			return;
		}
		BoosterXOptionKind2Entry boosterXOptionKind2Entry;
		bool flag = BoosterXOptionKind2Entry.TryGetValue(_text, out boosterXOptionKind2Entry);
		if ((boosterXOptionKind2Entry == null || boosterXOptionKind2Entry.GetBoosterXOptionKind2() != 0) && !mainWindow.Validate2())
		{
			return;
		}
		_text = null;
		_isEnabled = true;
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		_cancellationTokenSource = cancellationTokenSource;
		try
		{
			RunAction();
			BoosterXOptionKind5 boosterXOptionKind = ((!flag) ? ((BoosterXOptionKind5)1) : (await AutoUpdateHelper.ResolveBoosterXOptionKind5Async(mainWindow, boosterXOptionKind2Entry, cancellationTokenSource.Token)));
			BoosterXOptionKind5 boosterXOptionKind2 = boosterXOptionKind;
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			if (boosterXOptionKind2 != 0 && mainWindow.Validate2())
			{
				MessageBox.Show(mainWindow, LocalizationService.GetString((boosterXOptionKind2 == (BoosterXOptionKind5)1) ? "ProtocolLinkNotFound" : "ProtocolLinkUnavailable"), "BoosterX", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.Error("[Protocol] Could not open the link target.", exception);
			if (!_isEnabled2 && !cancellationTokenSource.IsCancellationRequested && mainWindow.Validate2())
			{
				MessageBox.Show(mainWindow, LocalizationService.GetString("ProtocolLinkUnavailable"), "BoosterX", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		finally
		{
			_cancellationTokenSource = null;
			_isEnabled = false;
			if (_text == null)
			{
				_timer.Stop();
			}
		}
	}

	public void Dispose()
	{
		_dispatcher.VerifyAccess();
		if (!_isEnabled2)
		{
			_isEnabled2 = true;
			_timer.Stop();
			_timer.Tick -= RunAction2;
			_text = null;
			_cancellationTokenSource?.Cancel();
			_protocolService2.Dispose();
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
