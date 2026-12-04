using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace BoosterX.Core;

internal sealed class AnimationOpacityModel2
{
	private readonly Action<string> _callback;

	private readonly bool _isEnabled;

	private readonly bool _isEnabled2;

	private readonly double _amount;

	private readonly double _amount2;

	private readonly double _amount3;

	private readonly int _count;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly object _syncRoot = new object();

	private CancellationTokenSource _cts;

	private int _count2;

	private double _animationOpacity;

	private Visibility _animationVisibility;

	private double _mainOpacity;

	private Visibility _mainVisibility;

	public double AnimationOpacity => _animationOpacity;

	public Visibility AnimationVisibility => _animationVisibility;

	public double MainOpacity => _mainOpacity;

	public Visibility MainVisibility => _mainVisibility;

	public AnimationOpacityModel2(Action<string> callback, bool flag = true, bool flag2 = false, double amount3 = 2.0 / 15.0, double amount4 = 0.1, double amount5 = 2.0 / 15.0, int count6 = 10)
	{
		_callback = callback ?? throw new ArgumentNullException("callback");
		_isEnabled = flag;
		_isEnabled2 = flag2;
		_amount = amount3;
		_amount2 = amount4;
		_amount3 = amount5;
		_count = count6;
		_animationOpacity = 0.0;
		_animationVisibility = Visibility.Collapsed;
		_mainOpacity = ((!flag) ? 1 : 0);
		_mainVisibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
	}

	public void RunAction()
	{
		ApplyCancellationTokenAsync(default(CancellationToken)).ApplyTask(flag: false);
	}

	public async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		await RunSynchronizedAsync(ApplyCancellationTokenAsync2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public void RunAction2()
	{
		ApplyCancellationTokenAsyncCancellationToken(default(CancellationToken)).ApplyTask(flag: false);
	}

	public async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		await RunSynchronizedAsync(ApplyCancellationTokenAsync3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public void RunAction3()
	{
		CancelOperation2();
		RunAction4();
		ApplyVisibility3(Visibility.Visible);
		ApplyDouble3(1.0);
	}

	private async Task RunSynchronizedAsync(Func<CancellationToken, int, Task> selector, CancellationToken cancellationToken)
	{
		int count;
		CancellationTokenSource cancellationTokenSource = CancelOperation(cancellationToken, out count);
		CancellationToken token = cancellationTokenSource.Token;
		bool flag = false;
		try
		{
			await _semaphore.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			flag = true;
			ApplyCancellationTokenSource(cancellationTokenSource, count, token);
			await selector(token, count).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (flag)
			{
				_semaphore.Release();
			}
			CleanupResources(cancellationTokenSource);
		}
	}

	private CancellationTokenSource CancelOperation(CancellationToken cancellationToken, out int count)
	{
		lock (_syncRoot)
		{
			CancellationTokenSource cts = _cts;
			CancellationTokenSource result = (_cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken));
			count = ++_count2;
			cts?.Cancel();
			return result;
		}
	}

	private void CancelOperation2()
	{
		lock (_syncRoot)
		{
			_count2++;
			_cts?.Cancel();
		}
	}

	private void CleanupResources(CancellationTokenSource cancellationTokenSource)
	{
		lock (_syncRoot)
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
		}
		cancellationTokenSource.Dispose();
	}

	private void ApplyCancellationTokenSource(CancellationTokenSource cancellationTokenSource, int count, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		lock (_syncRoot)
		{
			if (_cts != cancellationTokenSource || _count2 != count)
			{
				throw new OperationCanceledException(cancellationToken);
			}
		}
	}

	private async Task ApplyDoubleAsync(double value, double amount, CancellationToken cancellationToken, Func<double> selector, Action<double> callback)
	{
		value = CalculateValue(value);
		amount = Math.Abs(amount);
		if (amount < 0.0001)
		{
			callback(value);
			return;
		}
		double num = selector();
		while (Math.Abs(num - value) > 0.0001)
		{
			cancellationToken.ThrowIfCancellationRequested();
			double num2 = ((value > num) ? 1 : (-1));
			double num3 = num + num2 * amount;
			if ((num2 > 0.0 && num3 > value) || (num2 < 0.0 && num3 < value))
			{
				num3 = value;
			}
			callback(num3);
			num = num3;
			if (!(Math.Abs(num - value) <= 0.0001))
			{
				await Task.Delay(_count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		callback(value);
	}

	private void RunAction4()
	{
		if (_isEnabled)
		{
			ApplyDouble4(0.0);
		}
		if (_isEnabled2)
		{
			ApplyVisibility4(Visibility.Collapsed);
		}
	}

	private void RunAction5()
	{
		if (_isEnabled2)
		{
			ApplyVisibility4(Visibility.Visible);
		}
	}

	private void RunActionInt32(int value, CancellationToken cancellationToken)
	{
		if (_isEnabled)
		{
			ApplyDouble2(0.0, value, cancellationToken);
		}
		if (_isEnabled2)
		{
			ApplyVisibility2(Visibility.Collapsed, value, cancellationToken);
		}
	}

	private void RunAction6(int value, CancellationToken cancellationToken)
	{
		if (_isEnabled2)
		{
			ApplyVisibility2(Visibility.Visible, value, cancellationToken);
		}
	}

	private void ApplyDouble(double value, int count, CancellationToken cancellationToken)
	{
		RunAction7(count, cancellationToken, delegate
		{
			ApplyDouble3(value);
		});
	}

	private void ApplyVisibility(Visibility visibility, int count, CancellationToken cancellationToken)
	{
		RunAction7(count, cancellationToken, delegate
		{
			ApplyVisibility3(visibility);
		});
	}

	private void ApplyDouble2(double value, int count, CancellationToken cancellationToken)
	{
		RunAction7(count, cancellationToken, delegate
		{
			ApplyDouble4(value);
		});
	}

	private void ApplyVisibility2(Visibility visibility, int count, CancellationToken cancellationToken)
	{
		RunAction7(count, cancellationToken, delegate
		{
			ApplyVisibility4(visibility);
		});
	}

	private void RunAction7(int value, CancellationToken cancellationToken, Action callback)
	{
		lock (_syncRoot)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (_count2 != value)
			{
				throw new OperationCanceledException(cancellationToken);
			}
			callback();
		}
	}

	private void ApplyDouble3(double value)
	{
		value = CalculateValue(value);
		if (!(Math.Abs(_animationOpacity - value) < 0.0001))
		{
			_animationOpacity = value;
			_callback("AnimationOpacity");
		}
	}

	private void ApplyVisibility3(Visibility visibility)
	{
		if (_animationVisibility != visibility)
		{
			_animationVisibility = visibility;
			_callback("AnimationVisibility");
		}
	}

	private void ApplyDouble4(double value)
	{
		value = CalculateValue(value);
		if (!(Math.Abs(_mainOpacity - value) < 0.0001))
		{
			_mainOpacity = value;
			_callback("MainOpacity");
		}
	}

	private void ApplyVisibility4(Visibility visibility)
	{
		if (_mainVisibility != visibility)
		{
			_mainVisibility = visibility;
			_callback("MainVisibility");
		}
	}

	private static double CalculateValue(double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value > 1.0)
		{
			return 1.0;
		}
		return value;
	}

	private async Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken, int count)
	{
		RunActionInt32(count, cancellationToken);
		ApplyVisibility(Visibility.Visible, count, cancellationToken);
		await ApplyDoubleAsync(1.0, _amount, cancellationToken, GetAmount, delegate(double value18)
		{
			ApplyDouble(value18, count, cancellationToken);
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	private double GetAmount()
	{
		return _animationOpacity;
	}

	private async Task ApplyCancellationTokenAsync3(CancellationToken cancellationToken, int count)
	{
		await ApplyDoubleAsync(0.0, _amount2, cancellationToken, GetAmount2, delegate(double value24)
		{
			ApplyDouble(value24, count, cancellationToken);
		}).ConfigureAwait(continueOnCapturedContext: false);
		ApplyVisibility(Visibility.Collapsed, count, cancellationToken);
		RunAction6(count, cancellationToken);
		if (_isEnabled)
		{
			await ApplyDoubleAsync(1.0, _amount3, cancellationToken, GetAmount3, delegate(double value25)
			{
				ApplyDouble2(value25, count, cancellationToken);
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private double GetAmount2()
	{
		return _animationOpacity;
	}

	private double GetAmount3()
	{
		return _mainOpacity;
	}
}
