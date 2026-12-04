using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class AccessTokenModelHandler : IAccessTokenModelProvider
{
	private static AccessTokenModel _accessTokenModel;

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public async Task<AccessTokenModel> ResolveAccessTokenModelAsync(AccessTokenModel accessTokenModel)
	{
		await _semaphore.WaitAsync();
		try
		{
			_accessTokenModel = accessTokenModel;
			return accessTokenModel;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	Task<AccessTokenModel> IAccessTokenModelProvider.ResolveAccessTokenModelAsync(AccessTokenModel accessTokenModel)
	{

		return this.ResolveAccessTokenModelAsync(accessTokenModel);
	}

	public async Task<AccessTokenModel> GetAccessTokenModelAsync()
	{
		await _semaphore.WaitAsync();
		try
		{
			return _accessTokenModel;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	Task<AccessTokenModel> IAccessTokenModelProvider.GetAccessTokenModelAsync()
	{

		return this.GetAccessTokenModelAsync();
	}
}
