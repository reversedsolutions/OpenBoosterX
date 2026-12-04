using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface StateModel12
{
	State10 State { get; }

	void Subscribe(Action<State10> callback);

	void Unsubscribe(Action<State10> callback);

	ReasonModel18 GetReasonModel18();

	Task<ReasonModel18> ResolveReasonModel18Async(CancellationToken cancellationToken);

	Task<ReasonModel15> ResolveReasonModel15Async(CancellationToken cancellationToken);

	Task<StateModel2> ResolveStateModel2Async(KindModelManager kindModelManager, CancellationToken cancellationToken);

	void CancelOperation();

	IReadOnlyList<CapturePolicyRevisionModel> GetCapturePolicyRevisionModel();

	Task<SummaryModel> ResolveSummaryModelAsync(CapturePolicyRevisionModel capturePolicyRevisionModel, CancellationToken cancellationToken);

	Task ApplyCapturePolicyRevisionModelAsync(CapturePolicyRevisionModel capturePolicyRevisionModel, CancellationToken cancellationToken);

	Task<IReadOnlyList<CapturePolicyRevisionModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken);

	MetricsModel ResolveMetricsModel(SummaryModel summaryModel, SummaryModel summaryModel2);
}
