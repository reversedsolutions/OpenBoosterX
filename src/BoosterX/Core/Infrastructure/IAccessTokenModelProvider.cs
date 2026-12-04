using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IAccessTokenModelProvider
{
	Task<AccessTokenModel> GetAccessTokenModelAsync();

	Task<AccessTokenModel> ResolveAccessTokenModelAsync(AccessTokenModel accessTokenModel);
}
