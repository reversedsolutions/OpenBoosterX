using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class IsSupportedModelHandler : IBios
{
	private readonly string _name;

	public IsSupportedModelHandler(string value)
	{
		_name = value;
	}

	public Task<IsSupportedModel> ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{
		IsSupportedModel isSupportedModel = new IsSupportedModel();
		isSupportedModel.IsSupported = false;
		isSupportedModel.SetText("UNKNOWN");
		isSupportedModel.Reason = _name;
		isSupportedModel.SetNotSupportedVendorMode(NotSupportedVendorMode.NotSupportedVendor);
		return Task.FromResult(isSupportedModel);
	}

	Task<IsSupportedModel> IBios.ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{

		return this.ResolveIsSupportedModelAsync(cancellationToken);
	}

	public Task<ErrorMessageModel2> ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken)
	{
		ErrorMessageModel2 errorMessageModel = new ErrorMessageModel2();
		errorMessageModel.SetFlag(enabled: false);
		errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.NotSupportedVendor);
		errorMessageModel.ErrorMessage = _name;
		return Task.FromResult(errorMessageModel);
	}

	Task<ErrorMessageModel2> IBios.ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken);
	}

	public Task<ErrorMessageModel3> ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{
		ErrorMessageModel3 errorMessageModel = new ErrorMessageModel3();
		errorMessageModel.SetFlag(enabled: false);
		errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.NotSupportedVendor);
		errorMessageModel.ErrorMessage = _name;
		return Task.FromResult(errorMessageModel);
	}

	Task<ErrorMessageModel3> IBios.ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel3Async(actionManager2, cancellationToken);
	}

	public Task<ErrorMessageModel4> ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{
		ErrorMessageModel4 errorMessageModel = new ErrorMessageModel4();
		errorMessageModel.SetFlag(enabled: false);
		errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.NotSupportedVendor);
		errorMessageModel.ErrorMessage = _name;
		return Task.FromResult(errorMessageModel);
	}

	Task<ErrorMessageModel4> IBios.ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel4Async(actionManager2, cancellationToken);
	}
}
