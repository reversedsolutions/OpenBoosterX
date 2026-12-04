using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IBios4
{
	Task<FileStreamManager> ResolveFileStreamManagerAsync(CancellationToken cancellationToken);

	Task DeletePathAsync(FileStreamManager fileStreamManager);
}
