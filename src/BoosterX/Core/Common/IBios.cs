using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IBios
{
	Task<IsSupportedModel> ResolveIsSupportedModelAsync(CancellationToken cancellationToken);

	Task<ErrorMessageModel2> ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken);

	Task<ErrorMessageModel3> ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken);

	Task<ErrorMessageModel4> ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken);
}
