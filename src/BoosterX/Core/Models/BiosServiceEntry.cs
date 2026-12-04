using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class BiosServiceEntry : IBios
{
	private readonly BiosService8 _biosService8;

	private IBios _bios;

	public BiosServiceEntry()
	{
		_biosService8 = new BiosService8();
		_bios = new IsSupportedModelHandler("Provider was not initialized.");
	}

	public async Task<IsSupportedModel> ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{
		IsSupportedModel isSupportedModel = await _biosService8.ResolveIsSupportedModelAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (isSupportedModel.IsSupported)
		{
			_bios = _biosService8;
			return isSupportedModel;
		}
		_bios = new IsSupportedModelHandler(isSupportedModel.Reason);
		return isSupportedModel;
	}

	Task<IsSupportedModel> IBios.ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{

		return this.ResolveIsSupportedModelAsync(cancellationToken);
	}

	public async Task<ErrorMessageModel2> ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken)
	{
		await ApplyCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return await _bios.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<ErrorMessageModel2> IBios.ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken);
	}

	public async Task<ErrorMessageModel3> ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{
		await ApplyCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return await _bios.ResolveErrorMessageModel3Async(actionManager2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<ErrorMessageModel3> IBios.ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel3Async(actionManager2, cancellationToken);
	}

	public async Task<ErrorMessageModel4> ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{
		await ApplyCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return await _bios.ResolveErrorMessageModel4Async(actionManager2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<ErrorMessageModel4> IBios.ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel4Async(actionManager2, cancellationToken);
	}

	private async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (_bios is IsSupportedModelHandler)
		{
			await ResolveIsSupportedModelAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
