using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IBoosterXService10
{
	Task ApplyProgressAsync(IProgress<CoreController37> progress, CancellationToken cancellationToken);

	Task ApplyProgressAsync2(IProgress<CoreController37> progress);

	bool GetFlag();
}
