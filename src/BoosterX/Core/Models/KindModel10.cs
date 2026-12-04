using System;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindModel10
{
	private Func<KindDto> _selector;

	private Func<CancellationToken, Task<KindDto>> _func2;

	private TimeSpan? _timeout;

	public WindowsMode Kind { get; set; }

	public string Name { get; set; } = string.Empty;


	public bool IsEnabled { get; set; } = true;


	public Func<KindDto> GetFunc()
	{
		return _selector;
	}

	public void SetFunc(Func<KindDto> selector)
	{
		_selector = selector;
	}

	public Func<CancellationToken, Task<KindDto>> GetFunc2()
	{
		return _func2;
	}

	public void SetFuncCancellationToken(Func<CancellationToken, Task<KindDto>> selector)
	{
		_func2 = selector;
	}

	public TimeSpan? GetNullable()
	{
		return _timeout;
	}

	public void SetNullable(TimeSpan? timeout)
	{
		_timeout = timeout;
	}
}
