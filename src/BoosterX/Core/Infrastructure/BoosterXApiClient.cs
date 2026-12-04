using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark;

namespace BoosterX.Core;

internal sealed class BoosterXApiClient
{

	public static string Text = "";

	public static string Text2 = "";

	public static bool IsEnabled = false;

	private static bool _isEnabled = false;

	public static string Text3 = "";

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static HttpClient _httpClient = CreateHttpClient();

	private static readonly IPcBenchmark2 _pcBenchmark2 = new PcBenchmarkService8(() => _httpClient, RunSynchronizedAsync, ValidateAsync, () => Text);

	internal static IPcBenchmark2 GetIPcBenchmark2()
	{
		return _pcBenchmark2;
	}

	public static async Task<bool> RunSynchronizedAsync()
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (IsEnabled)
			{
				if (ResendODService.GetBoolean())
				{
					return true;
				}
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(5000);
				bool num = await ResendODService.CancelOperationAsync(_httpClient, AppSettings.Stored.GetLanguage(), cancellationTokenSource.Token, 250, 2500, flag5: false).ConfigureAwait(continueOnCapturedContext: false);
				_isEnabled = !num;
				return num;
			}
			if (WmiQueryService5.QueryWmi4())
			{
				return false;
			}
			return await SendHttpRequestAsync2(JsonConvert.SerializeObject2(PinCryptoService.Encrypt(await WmiQueryService2.BuildTextAsync2().ConfigureAwait(continueOnCapturedContext: false))), CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			_isEnabled = true;
			AppLogger.LogException(exception, flag: false);
			return false;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task<SuccessModel> SendHttpRequestAsync(string value, object target)
	{
		string value2;
		try
		{
			value2 = ((target == null) ? "Try me bitch" : JsonConvert.SerializeObject2(target));
		}
		catch (Exception exception)
		{
			AppLogger.LogException(exception, flag: false);
			return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
		}
		int num = ((!Validate(value)) ? 1 : 2);
		int num2 = 0;
		while (true)
		{
			Uri uri;
			Uri uri2;
			if (num2 < num)
			{
				if (await RunSynchronizedAsync().ConfigureAwait(continueOnCapturedContext: false))
				{
					string text;
					try
					{
						text = JsonConvert.SerializeObject2(AesCryptoHelper.FormatText(value2));
					}
					catch (Exception exception2)
					{
						AppLogger.LogException(exception2, flag: false);
						return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
					}
					bool flag;
					if (flag = !ResendODService.TryGetValue(value, out uri, out uri2))
					{
						flag = !(await RunSynchronizedAsync().ConfigureAwait(continueOnCapturedContext: false)) || !ResendODService.TryGetValue(value, out uri, out uri2);
					}
					if (!flag)
					{
						if (value == "BenchmarkCommunity" && uri.Scheme != Uri.UriSchemeHttps && !uri.IsLoopback)
						{
							break;
						}
						try
						{
							using HttpRequestMessage request = ResolveHttpRequestMessage(uri, text);
							using HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
							if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
							{
								if (!(await ValidateAsync().ConfigureAwait(continueOnCapturedContext: false)) || num2 + 1 >= num)
								{
									return GetSuccessModel();
								}
							}
							else
							{
								if (!IsValidHttpStatusCode(httpResponseMessage.StatusCode))
								{
									if (!httpResponseMessage.IsSuccessStatusCode)
									{
										return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
									}
									SuccessModel result = JsonConvert.DeserializeObject<SuccessModel>(AesCryptoHelper.FormatTextString(await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false))) ?? throw new PathModel3("API returned an empty response envelope.");
									_isEnabled = false;
									return result;
								}
								await RunSynchronizedAsyncUri(uri2, $"HTTP {(int)httpResponseMessage.StatusCode}").ConfigureAwait(continueOnCapturedContext: false);
								if (num2 + 1 >= num)
								{
									return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
								}
							}
						}
						catch (Exception ex)
						{
							AppLogger.WarnString("API request failed: host=" + uri2.Host + "; route=" + value, ex);
							await RunSynchronizedAsyncUri(uri2, ex.GetType().Name).ConfigureAwait(continueOnCapturedContext: false);
							if (num2 + 1 >= num)
							{
								return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
							}
							goto IL_0107;
						}
						goto IL_011c;
					}
					AppLogger.Warn("API route is unknown: " + value);
					return new SuccessModel(enabled: false, LocalizationService.GetString("Fail Uri"), string.Empty);
				}
				return GetSuccessModel();
			}
			return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
			IL_011c:
			num2++;
			continue;
			IL_0107:
			uri = null;
			uri2 = null;
			goto IL_011c;
		}
		return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
	}

	public static async Task<HttpResponseMessage> SendHttpRequestAsyncString(string value, object target, HttpCompletionOption httpCompletionOption, CancellationToken cancellationToken, string text4)
	{
		if (!(await RunSynchronizedAsync().ConfigureAwait(continueOnCapturedContext: false)))
		{
			return new HttpResponseMessage(HttpStatusCode.Unauthorized);
		}
		Uri uri;
		Uri uri2;
		bool flag = !ResendODService.TryGetValue(value, out uri, out uri2);
		if (flag)
		{
			flag = !(await RunSynchronizedAsync().ConfigureAwait(continueOnCapturedContext: false)) || !ResendODService.TryGetValue(value, out uri, out uri2);
		}
		if (flag)
		{
			return new HttpResponseMessage(HttpStatusCode.BadRequest);
		}
		string text5 = JsonConvert.SerializeObject2(AesCryptoHelper.FormatText((target == null) ? "Try me bitch" : JsonConvert.SerializeObject2(target)));
		using HttpRequestMessage httpRequestMessage = ResolveHttpRequestMessage(uri, text5);
		if (!string.IsNullOrWhiteSpace(text4))
		{
			httpRequestMessage.Headers.TryAddWithoutValidation("X-TweaX-Stream-Protocol", text4);
		}
		try
		{
			HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(httpRequestMessage, httpCompletionOption, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
			{
				await ValidateAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (IsValidHttpStatusCode(httpResponseMessage.StatusCode))
			{
				await RunSynchronizedAsyncUri(uri2, $"HTTP {(int)httpResponseMessage.StatusCode}").ConfigureAwait(continueOnCapturedContext: false);
			}
			return httpResponseMessage;
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception ex2)
		{
			await RunSynchronizedAsyncUri(uri2, ex2.GetType().Name).ConfigureAwait(continueOnCapturedContext: false);
			throw;
		}
	}

	internal static bool Validate(string value)
	{
		switch (value)
		{
		case "GetOpenSpeedServers":
		case "Auth":
		case "News":
		case "BackUpGet":
		case "GameCover":
		case "TweaksGet":
		case "GetServers":
		case "UnhwidCheck":
		case "UsersAndVer":
		case "TweaksCheck":
		case "VectorSearch":
		case "BackUpGetList":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsValidHttpStatusCode(HttpStatusCode httpStatusCode)
	{
		return (httpStatusCode == HttpStatusCode.RequestTimeout || (httpStatusCode >= HttpStatusCode.BadGateway && httpStatusCode <= HttpStatusCode.GatewayTimeout) || (httpStatusCode >= (HttpStatusCode)520 && httpStatusCode <= (HttpStatusCode)527)) ? true : false;
	}

	internal static async Task RunSynchronizedAsyncUri(Uri uri, string text)
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			ResendODService.AddEntry(uri, text);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal static Task ApplyHttpResponseMessageAsync(HttpResponseMessage httpResponseMessage, string text)
	{
		Uri uri = httpResponseMessage?.RequestMessage?.RequestUri;
		if (!(uri == null))
		{
			return RunSynchronizedAsyncUri(uri, text);
		}
		return Task.CompletedTask;
	}

	internal static async Task<bool> RunSynchronizedAsyncString(string value, CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await SendHttpRequestAsync2(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal static void ApplyHttpClient(HttpClient httpClient)
	{
		_httpClient = httpClient ?? throw new ArgumentNullException("httpClient");
		ApplyHttpClient2(_httpClient);
	}

	internal static void RunAction()
	{
		Text = "";
		Text2 = "";
		bool isEnabled = false;
		IsEnabled = isEnabled;
		bool isEnabled2 = false;
		_isEnabled = isEnabled2;
		ResendODService.RunAction();
		_httpClient = CreateHttpClient();
	}

	private static async Task<bool> SendHttpRequestAsync2(string value, CancellationToken cancellationToken)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(5000);
		for (int i = 0; i < 2 && !cancellationTokenSource.IsCancellationRequested; i++)
		{
			bool flag = !ResendODService.GetBoolean();
			if (flag)
			{
				flag = !(await ResendODService.CancelOperationAsync(_httpClient, AppSettings.Stored.GetLanguage(), cancellationTokenSource.Token, 250, 2500, flag5: false).ConfigureAwait(continueOnCapturedContext: false));
			}
			if (flag)
			{
				bool isEnabled = true;
				_isEnabled = isEnabled;
				return false;
			}
			if (!ResendODService.TryGetValue("Auth", out var uri, out var uri2))
			{
				bool isEnabled2 = true;
				_isEnabled = isEnabled2;
				return false;
			}
			try
			{
				using HttpRequestMessage request = ResolveHttpRequestMessage(uri, value);
				using HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
				{
					RunAction2();
					bool isEnabled3 = false;
					_isEnabled = isEnabled3;
					return false;
				}
				if (IsValidHttpStatusCode(httpResponseMessage.StatusCode))
				{
					ResendODService.AddEntry(uri2, $"Auth HTTP {(int)httpResponseMessage.StatusCode}");
					continue;
				}
				if (!httpResponseMessage.IsSuccessStatusCode)
				{
					bool isEnabled4 = false;
					_isEnabled = isEnabled4;
					return false;
				}
				SuccessModel successModel = JsonConvert.DeserializeObject<SuccessModel>(PinCryptoService.Decrypt(await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false)));
				if (successModel == null)
				{
					throw new PathModel3("Auth returned an empty response envelope.");
				}
				if (!successModel.Success || string.IsNullOrWhiteSpace(successModel.Message))
				{
					bool isEnabled5 = false;
					_isEnabled = isEnabled5;
					return false;
				}
				string message = successModel.Message;
				Text = message;
				_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Text);
				CryptoService2.ComputeHash(Text);
				bool isEnabled6 = true;
				IsEnabled = isEnabled6;
				bool isEnabled7 = false;
				_isEnabled = isEnabled7;
				return true;
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				return false;
			}
			catch (Exception ex2)
			{
				AppLogger.WarnString("Authentication failed: host=" + uri2.Host, ex2);
				ResendODService.AddEntry(uri2, "Auth " + ex2.GetType().Name);
				goto IL_040e;
			}
			IL_040e:
			uri2 = null;
		}
		bool isEnabled8 = true;
		_isEnabled = isEnabled8;
		return false;
	}

	private static async Task<bool> ValidateAsync()
	{
		await RunSynchronizedAsync2().ConfigureAwait(continueOnCapturedContext: false);
		return await RunSynchronizedAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task RunSynchronizedAsync2()
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			RunAction2();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private static void RunAction2()
	{
		Text = "";
		Text2 = "";
		bool isEnabled = false;
		IsEnabled = isEnabled;
		_httpClient.DefaultRequestHeaders.Authorization = null;
	}

	private static SuccessModel GetSuccessModel()
	{
		if (WmiQueryService5.QueryWmi4())
		{
			return new SuccessModel(enabled: false, LocalizationService.GetString("SafeModeWarn"), string.Empty);
		}
		if (!_isEnabled)
		{
			return new SuccessModel(enabled: false, LocalizationService.GetString("NotAuth"), string.Empty);
		}
		return new SuccessModel(enabled: false, LocalizationService.GetString("noconnection"), string.Empty);
	}

	private static HttpRequestMessage ResolveHttpRequestMessage(Uri uri, string text)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);
		httpRequestMessage.Content = new StringContent(text, Encoding.UTF8, "application/json");
		httpRequestMessage.Headers.CacheControl = new CacheControlHeaderValue
		{
			NoCache = true
		};
		return httpRequestMessage;
	}

	private static HttpClient CreateHttpClient()
	{
		HttpClient httpClient = new HttpClient();
		ApplyHttpClient2(httpClient);
		return httpClient;
	}

	private static void ApplyHttpClient2(HttpClient httpClient)
	{
		httpClient.DefaultRequestHeaders.ExpectContinue = false;
		if (!httpClient.DefaultRequestHeaders.UserAgent.Any())
		{
			httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
		}
		if (!httpClient.DefaultRequestHeaders.Accept.Any())
		{
			httpClient.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
		}
	}
}
