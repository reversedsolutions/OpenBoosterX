using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class HttpService2
{
	private readonly string _name;

	private readonly string _name2;

	private readonly HttpClient _httpClient;

	private readonly ErrorModel3 _errorModel3;

	public HttpService2(string value, string text, HttpClient httpClient = null)
	{
		ErrorModel3 errorModel = new ErrorModel3();
		errorModel.SetJsonContractProvider(new ShouldSerializeService
		{
			CoreController18 = new CustomCoreController183()
		});
		_errorModel3 = errorModel;
		_name = value ?? throw new ArgumentNullException("value");
		_name2 = text ?? throw new ArgumentNullException("text");
		_httpClient = httpClient ?? new HttpClient
		{
			BaseAddress = new Uri("https://id.twitch.tv")
		};
	}

	public async Task<AccessTokenModel> SendHttpRequestAsync()
	{
		Dictionary<string, string> nameValueCollection = new Dictionary<string, string>
		{
			{ "client_id", _name },
			{ "client_secret", _name2 },
			{ "grant_type", "client_credentials" }
		};
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "/oauth2/token");
		httpRequestMessage.Content = new FormUrlEncodedContent(nameValueCollection);
		httpRequestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		HttpResponseMessage obj = await _httpClient.SendAsync(httpRequestMessage);
		obj.EnsureSuccessStatusCode();
		AccessTokenModel obj2 = JsonConvert.Compute6<AccessTokenModel>(await obj.Content.ReadAsStringAsync(), _errorModel3) ?? throw new InvalidOperationException("Failed to deserialize Twitch OAuth token response.");
		obj2.TokenAcquiredAt = DateTimeOffset.UtcNow;
		return obj2;
	}
}
