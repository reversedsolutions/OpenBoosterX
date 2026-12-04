using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IAmdFirmwareSave
{
	bool CanExecute();

	Task<ReasonModel19> ResolveReasonModel19Async(CoreController19 coreController19, CancellationToken cancellationToken);

	Task<SuccessModel2> ResolveSuccessModel2Async(ActionManager actionManager, CancellationToken cancellationToken);
}
