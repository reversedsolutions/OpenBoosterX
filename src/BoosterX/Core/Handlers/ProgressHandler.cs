using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

public sealed class ProgressHandler : IBoosterXService10
{
	private bool _isEnabled;

	[SpecialName]
	public bool GetFlag()
	{
		return _isEnabled;
	}

	bool IBoosterXService10.GetFlag()
	{

		return this.GetFlag();
	}

	public Task ApplyProgressAsync(IProgress<CoreController37> progress = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.Run(delegate
		{
			if (_isEnabled)
			{
				StoreXWARNService5.Create().RevertStoreXEnabledServices(progress);
			}
			StoreXWARNService5.Create().ConfigureWindowsService();
			cancellationToken.ThrowIfCancellationRequested();
			_isEnabled = true;
			StoreXWARNService5.Create().ResetState(progress, cancellationToken);
		});
	}

	Task IBoosterXService10.ApplyProgressAsync(IProgress<CoreController37> progress = null, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ApplyProgressAsync(progress, cancellationToken);
	}

	public Task ApplyProgressAsync2(IProgress<CoreController37> progress = null)
	{
		return Task.Run(delegate
		{
			if (_isEnabled)
			{
				StoreXWARNService5.Create().RevertStoreXEnabledServices(progress);
				_isEnabled = false;
			}
		});
	}

	Task IBoosterXService10.ApplyProgressAsync2(IProgress<CoreController37> progress = null)
	{

		return this.ApplyProgressAsync2(progress);
	}
}
