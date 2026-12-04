using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

public sealed class StoreXWARNService
{
	private readonly HttpService _httpService;

	private readonly StoreXWARNKind _storeXWARNKind;

	private readonly USModeManager _uSModeManager;

	private HttpClient _httpClient;

	private bool _isEnabled;

	private DateTime _timestamp = DateTime.MinValue;

	private readonly TimeSpan _duration = TimeSpan.FromMinutes(5.0);

	private readonly object _syncRoot = new object();

	public StoreXWARNService(StoreXWARNKind storeXWARNKind, USModeManager uSModeManager)
	{
		_httpService = new HttpService
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
		_storeXWARNKind = storeXWARNKind;
		_uSModeManager = uSModeManager;
	}

	public static StoreXWARNService GetInstance()
	{
		return new StoreXWARNService((StoreXWARNKind)0, new USModeManager(USMode.US, ivMode.en, flag2: true));
	}

	public async Task<IList<UriEntry>> ResolveListAsync(LastModifiedDateDto2 lastModifiedDateDto2, string text, CancellationToken cancellationToken)
	{
		IList<UriEntry> list = await ResolveListAsyncLastModifiedDateDto2(lastModifiedDateDto2, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await CleanupResourcesAsync(list, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return list;
	}

	public async Task<IList<UriEntry>> ResolveListAsyncLastModifiedDateDto2(LastModifiedDateDto2 lastModifiedDateDto2, string text, CancellationToken cancellationToken)
	{
		string value11 = lastModifiedDateDto2?.DisplaySkuAvailabilities?.Select((SkuDto skuDto9) => skuDto9?.Sku?.Properties?.FulfillmentData?.WuCategoryId).FirstOrDefault((string value10) => !string.IsNullOrWhiteSpace(value10));
		if (string.IsNullOrWhiteSpace(value11))
		{
			return new List<UriEntry>();
		}
		return await XmlHelper.ResolveListAsyncString(await XmlHelper.FormatTextAsync(value11, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task CleanupResourcesAsync(IList<UriEntry> items, string text, CancellationToken cancellationToken)
	{
		if (items == null || items.Count == 0)
		{
			return;
		}
		SemaphoreSlim semaphore = new SemaphoreSlim(2, 2);
		try
		{
			await Task.WhenAll(((IEnumerable<UriEntry>)items).Select((Func<UriEntry, Task>)async delegate(UriEntry uriEntry12)
			{
				await semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					uriEntry12.Uri = await XmlHelper.ResolveUriAsync(uriEntry12.Text2, uriEntry12.Text3, text, cancellationToken, uriEntry12.Text4).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					semaphore.Release();
				}
			})).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			if (semaphore != null)
			{
				((IDisposable)semaphore).Dispose();
			}
		}
	}

	public async Task<ProductDto> ResolveProductDtoAsync(string value, StoreXWARNOption storeXWARNOption, string text2, CancellationToken cancellationToken)
	{
		Uri uri = UriHelper3.ResolveUri(_storeXWARNKind, value, storeXWARNOption, _uSModeManager);
		using HttpResponseMessage httpResponseMessage = await ResolveHttpResponseMessageAsync(uri, HttpMethod.Get, text2, cancellationToken);
		return ProductDto.Create(await httpResponseMessage.Content.ReadAsStringAsync());
	}

	public async Task<ApproximateSizeInBytesDto> ResolveApproximateSizeInBytesDtoAsync(string value, CancellationToken cancellationToken)
	{
		string text = _uSModeManager.GetText2() + "-" + _uSModeManager.GetText();
		string uriString = "https://apps.microsoft.com/api/pages/pdp?productId=" + value + "&market=" + _uSModeManager.GetText() + "&locale=" + text;
		using HttpResponseMessage httpResponseMessage = await ResolveHttpResponseMessageAsync(new Uri(uriString), HttpMethod.Get, null, cancellationToken);
		return JsonConvert.DeserializeObject<ApproximateSizeInBytesDto>(await httpResponseMessage.Content.ReadAsStringAsync());
	}

	public async Task<ResultsDto> ResolveResultsDtoAsync(string value, DesktopMode desktopMode, CancellationToken cancellationToken)
	{
		Uri uri = UriHelper3.ResolveUriStoreXWARNKind(_storeXWARNKind, desktopMode, _uSModeManager, value);
		using HttpResponseMessage httpResponseMessage = await ResolveHttpResponseMessageAsync(uri, HttpMethod.Get, null, cancellationToken);
		return ResultsDto.Create(await httpResponseMessage.Content.ReadAsStringAsync());
	}

	public async Task<TitleDto> ResolveTitleDtoAsync(string value, CancellationToken cancellationToken)
	{
		Uri uri = UriHelper3.ResolveUriUSModeManager(_uSModeManager, value);
		using HttpResponseMessage httpResponseMessage = await ResolveHttpResponseMessageAsync(uri, HttpMethod.Get, null, cancellationToken);
		return TitleDto.Create(await httpResponseMessage.Content.ReadAsStringAsync());
	}

	private async Task<HttpResponseMessage> ResolveHttpResponseMessageAsync(Uri uri, HttpMethod httpMethod, string text2, CancellationToken cancellationToken)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(httpMethod, uri);
		if (!string.IsNullOrEmpty(text2))
		{
			httpRequestMessage.Headers.TryAddWithoutValidation("Authentication", text2);
		}
		HttpClient httpClient = GetHttpClient();
		HttpResponseMessage httpResponseMessage;
		using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(3.0)))
		{
			using CancellationTokenSource cancellationTokenSource2 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cancellationTokenSource.Token);
			try
			{
				httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, cancellationTokenSource2.Token);
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (OperationCanceledException exception) when (cancellationTokenSource.IsCancellationRequested)
			{
				lock (_syncRoot)
				{
					_isEnabled = true;
					_timestamp = DateTime.Now;
				}
				AppLogger.WarnString("[StoreX-WARN] Request timeout, enabling proxy for " + uri, exception);
				throw new CustomCustomBoosterXException52(uri.ToString(), 0, null);
			}
			catch (Exception ex2)
			{
				AppLogger.WarnString("[StoreX-WARN] Request failed for " + uri, ex2);
				throw new ApplicationException("Request failed", ex2);
			}
		}
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
		{
			string value = uri.ToString();
			int statusCode = (int)httpResponseMessage.StatusCode;
			throw new CustomCustomBoosterXException5(value, statusCode, await httpResponseMessage.Content.ReadAsStringAsync());
		}
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			string value = uri.ToString();
			int statusCode = (int)httpResponseMessage.StatusCode;
			throw new CustomCustomBoosterXException5(value, statusCode, await httpResponseMessage.Content.ReadAsStringAsync());
		}
		return httpResponseMessage;
	}

	private HttpClient GetHttpClient()
	{
		if (_isEnabled)
		{
			lock (_syncRoot)
			{
				if (DateTime.Now - _timestamp > _duration)
				{
					_isEnabled = false;
					return _httpService;
				}
				if (_httpClient == null)
				{
					HttpClientHandler handler = new HttpClientHandler
					{
						UseProxy = true,
						Proxy = new WebProxy("http://147.45.114.104:3128")
						{
							Credentials = new NetworkCredential("boosterx", "boosterxx")
						}
					};
					_httpClient = new HttpClient(handler);
				}
				return _httpClient;
			}
		}
		return _httpService;
	}
}
