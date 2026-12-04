using System;
using System.Threading;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class NameModel : IDisposable
{
	private readonly EventWaitHandle _eventWaitHandle;

	private bool _isEnabled;

	internal string Name { get; }

	internal NameModel()
	{
		Name = "Local\\PCBenchmarkX.BoosterX." + Guid.NewGuid().ToString("N");
		_eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, Name);
	}

	internal void RunAction()
	{
		if (!_isEnabled)
		{
			_eventWaitHandle.Set();
		}
	}

	public void Dispose()
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			_eventWaitHandle.Dispose();
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
