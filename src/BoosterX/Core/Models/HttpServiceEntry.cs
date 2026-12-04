using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class HttpServiceEntry
{
	private readonly HttpService2 _httpService2;

	private readonly IAccessTokenModelProvider _accessTokenModelProvider;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public HttpServiceEntry(IAccessTokenModelProvider accessTokenModelProvider, HttpService2 httpService2)
	{
		_accessTokenModelProvider = accessTokenModelProvider ?? throw new ArgumentNullException("tokenStore");
		_httpService2 = httpService2 ?? throw new ArgumentNullException("twitchClient");
	}

	public async Task<AccessTokenModel> RunSynchronizedAsync()
	{
		AccessTokenModel accessTokenModel = await _accessTokenModelProvider.GetAccessTokenModelAsync();
		if (accessTokenModel != null && !accessTokenModel.Validate())
		{
			return accessTokenModel;
		}
		await _semaphore.WaitAsync();
		try
		{
			accessTokenModel = await _accessTokenModelProvider.GetAccessTokenModelAsync();
			if (accessTokenModel != null && !accessTokenModel.Validate())
			{
				return accessTokenModel;
			}
			return await GetAccessTokenModelAsync();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public async Task<AccessTokenModel> RunSynchronizedAsync2()
	{
		await _semaphore.WaitAsync();
		try
		{
			return await GetAccessTokenModelAsync();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private async Task<AccessTokenModel> GetAccessTokenModelAsync()
	{
		AccessTokenModel accessTokenModel = await _httpService2.SendHttpRequestAsync();
		accessTokenModel.TokenAcquiredAt = DateTimeOffset.UtcNow;
		return await _accessTokenModelProvider.ResolveAccessTokenModelAsync(accessTokenModel);
	}
}
