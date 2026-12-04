using System;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

internal interface StateModel15
{
	NotSubmittedMode State { get; }

	void Subscribe(Action<NotSubmittedMode> callback);

	void Unsubscribe(Action<NotSubmittedMode> callback);

	Task<ProtocolVersionDto3> ResolveProtocolVersionDto3Async(CapturePolicyRevisionModel capturePolicyRevisionModel, PublicAliasModel publicAliasModel, CancellationToken cancellationToken);

	CoreController39 ResolveCoreController39(BuildIdDto buildIdDto);

	RunIdDto ResolveRunIdDto(string value);

	void RunAction(string value, ProtocolVersionDto4 protocolVersionDto4);

	void RunAction2(string value, bool flag, SubmissionIdDto2 submissionIdDto2);
}
