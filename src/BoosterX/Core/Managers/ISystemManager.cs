using System.Threading;

namespace BoosterX.Core;

public interface ISystemManager
{
	ErrorModel4 ResolveErrorModel4(DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken);
}
