using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using IGDB.Serialization;

namespace BoosterX.Modules.Common.Utils.IGDB;

public sealed class HttpService
{
	public static class SubEntry
	{
	}

	private readonly string _name;

	private readonly HttpClient _httpClient;

	private readonly HttpServiceEntry _httpServiceEntry;

	public static ErrorModel3 ErrorModel3;

	public HttpService(string value, string text)
		: this(value, text, new AccessTokenModelHandler())
	{
	}

	public HttpService(string value, string text, IAccessTokenModelProvider accessTokenModelProvider)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentNullException("clientId");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentNullException("clientSecret");
		}
		if (accessTokenModelProvider == null)
		{
			throw new ArgumentNullException("tokenStore");
		}
		_name = value;
		_httpServiceEntry = new HttpServiceEntry(accessTokenModelProvider, new HttpService2(value, text));
		_httpClient = new HttpClient
		{
			BaseAddress = new Uri("https://api.igdb.com/v4/")
		};
	}

	static HttpService()
	{
		ErrorModel3 errorModel = new ErrorModel3();
		errorModel.Items = new List<JsonConverter3>
		{
			new IdentityConverter(),
			new CustomJsonConverter10()
		};
		errorModel.SetJsonContractProvider(new ShouldSerializeService
		{
			CoreController18 = new CustomCoreController183()
		});
		ErrorModel3 = errorModel;
	}

	public async Task<T[]> LoadAsync<T>(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentNullException("endpoint");
		}
		string value2 = await (await SendHttpRequestAsync(value, text ?? string.Empty)).Content.ReadAsStringAsync();
		if (string.IsNullOrWhiteSpace(value2))
		{
			return Array.Empty<T>();
		}
		return JsonConvert.Compute6<T[]>(value2, ErrorModel3) ?? Array.Empty<T>();
	}

	private async Task<HttpResponseMessage> SendHttpRequestAsync(string value, string text)
	{
		HttpRequestMessage request = await ResolveHttpRequestMessageAsync(value, text);
		HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(request);
		if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
		{
			await _httpServiceEntry.RunSynchronizedAsync2();
			request = await ResolveHttpRequestMessageAsync(value, text);
			httpResponseMessage = await _httpClient.SendAsync(request);
		}
		httpResponseMessage.EnsureSuccessStatusCode();
		return httpResponseMessage;
	}

	private async Task<HttpRequestMessage> ResolveHttpRequestMessageAsync(string value, string text)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, value)
		{
			Content = new StringContent(text ?? string.Empty, Encoding.UTF8, "text/plain"),
			Headers =
			{
				Accept =
				{
					new MediaTypeWithQualityHeaderValue("application/json")
				}
			}
		};
		AccessTokenModel accessTokenModel = await _httpServiceEntry.RunSynchronizedAsync();
		if (string.IsNullOrEmpty(accessTokenModel?.AccessToken))
		{
			throw new InvalidOperationException("Unable to acquire Twitch access token for IGDB.");
		}
		httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessTokenModel.AccessToken);
		httpRequestMessage.Headers.TryAddWithoutValidation("Client-ID", _name);
		return httpRequestMessage;
	}
}
