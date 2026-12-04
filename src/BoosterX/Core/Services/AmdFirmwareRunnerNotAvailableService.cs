using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class AmdFirmwareRunnerNotAvailableService : IAmdFirmwareSave
{
	private static readonly AmdFirmwareRunnerNotAvailableService __value = new AmdFirmwareRunnerNotAvailableService();

	internal static AmdFirmwareRunnerNotAvailableService GetInstance()
	{
		return __value;
	}

	[SpecialName]
	public bool CanExecute()
	{
		return false;
	}

	bool IAmdFirmwareSave.CanExecute()
	{

		return this.CanExecute();
	}

	public Task<ReasonModel19> ResolveReasonModel19Async(CoreController19 coreController19, CancellationToken cancellationToken)
	{
		return Task.FromResult(ReasonModel19.Create("AmdFirmwareRunnerNotAvailable"));
	}

	Task<ReasonModel19> IAmdFirmwareSave.ResolveReasonModel19Async(CoreController19 coreController19, CancellationToken cancellationToken)
	{

		return this.ResolveReasonModel19Async(coreController19, cancellationToken);
	}

	public Task<SuccessModel2> ResolveSuccessModel2Async(ActionManager actionManager, CancellationToken cancellationToken)
	{
		throw new NotSupportedException("AmdFirmwareRunnerNotAvailable");
	}

	Task<SuccessModel2> IAmdFirmwareSave.ResolveSuccessModel2Async(ActionManager actionManager, CancellationToken cancellationToken)
	{

		return this.ResolveSuccessModel2Async(actionManager, cancellationToken);
	}
}
