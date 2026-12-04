using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Management.Automation;
using System.Threading;

namespace BoosterX.Core;

public sealed class PowerShellService2 : IDisposable
{
	private static readonly Lazy<PowerShellService2> _lazy = new Lazy<PowerShellService2>(() => new PowerShellService2(), LazyThreadSafetyMode.ExecutionAndPublication);

	private PowerShell _powerShell;

	private readonly object _syncRoot = new object();

	private PowerShellService2()
	{
		_powerShell = PowerShell.Create();
		_powerShell.AddScript("Write-Verbose 'Initialized'");
		_powerShell.Invoke();
		_powerShell.Commands.Clear();
	}

	public static PowerShellService2 GetInstance()
	{
		return _lazy.Value;
	}

	public Collection<PSObject> ResolveCollection(string value)
	{
		lock (_syncRoot)
		{
			try
			{
				_powerShell.Commands.Clear();
				_powerShell.AddScript(value);
				Collection<PSObject> result = _powerShell.Invoke();
				if (_powerShell.Streams.Error.Count > 0)
				{
					string text = string.Join(Environment.NewLine, _powerShell.Streams.Error.Select((System.Management.Automation.ErrorRecord errorRecord3) => errorRecord3.ToString()));
					_powerShell.Streams.Error.Clear();
					throw new InvalidOperationException("PowerShell errors occurred: " + text);
				}
				return result;
			}
			catch (Exception exception)
			{
				AppLogger.LogError(exception);
			}
			return null;
		}
	}

	public void Dispose()
	{
		lock (_syncRoot)
		{
			_powerShell?.Dispose();
			_powerShell = null;
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
