using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService8 : IPcBenchmark2
{

	private Func<HttpClient> _factory;

	private Func<Task<bool>> _factory2;

	private Func<Task<bool>> _factory3;

	private Func<string> _factory4;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	internal PcBenchmarkService8(Func<HttpClient> selector, Func<Task<bool>> selector2, Func<Task<bool>> selector3, Func<string> selector4)
	{
		CtorInitHelper_1(selector, selector2, selector3, selector4);
	}

	public async Task<HttpResponseMessage> ResolveHttpResponseMessageAsync(HttpMethod httpMethod, string text, string text2, BoosterXOptionKind9Manager boosterXOptionKind9Manager, CancellationToken cancellationToken)
	{
		if (httpMethod == null)
		{
			throw new ArgumentNullException("method");
		}
		if (boosterXOptionKind9Manager == null)
		{
			throw new ArgumentNullException("options");
		}
		using CancellationTokenSource cancellationTokenSource = (boosterXOptionKind9Manager.GetNullable().HasValue ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken) : null);
		cancellationTokenSource?.CancelAfter(boosterXOptionKind9Manager.GetNullable().Value);
		CancellationToken cancellationToken2 = cancellationTokenSource?.Token ?? cancellationToken;
		string text3 = FormatText(text);
		bool flag = Validate(text3);
		Stopwatch stopwatch = (flag ? Stopwatch.StartNew() : null);
		bool flag2 = Matches(httpMethod, boosterXOptionKind9Manager.GetPcBenchmarkOption2());
		bool flag3 = false;
		bool flag4 = false;
		Uri uri;
		while (true)
		{
			cancellationToken2.ThrowIfCancellationRequested();
			bool flag5 = boosterXOptionKind9Manager.GetBoosterXOptionKind9() != (BoosterXOptionKind9)0;
			if (flag5)
			{
				flag5 = await _factory2().ConfigureAwait(continueOnCapturedContext: false);
			}
			bool flag6 = flag5;
			cancellationToken2.ThrowIfCancellationRequested();
			if (!flag6 && boosterXOptionKind9Manager.GetBoosterXOptionKind9() == (BoosterXOptionKind9)2)
			{
				RunAction(flag, stopwatch, httpMethod, text3, "unauthorized_before_send", null, null);
				return new HttpResponseMessage(HttpStatusCode.Unauthorized);
			}
			uri = ResendODService.GetUri();
			flag5 = uri == null && boosterXOptionKind9Manager.GetBoosterXOptionKind9() != (BoosterXOptionKind9)2;
			if (flag5)
			{
				flag5 = await RunSynchronizedAsync(cancellationToken2, boosterXOptionKind9Manager.GetPcBenchmarkOption()).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (flag5)
			{
				uri = ResendODService.GetUri();
			}
			if (uri == null)
			{
				RunAction(flag, stopwatch, httpMethod, text3, "endpoint_unavailable", null, null);
				return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
			}
			if (!MatchesUri(uri, boosterXOptionKind9Manager.GetPcBenchmarkOption()))
			{
				RunAction(flag, stopwatch, httpMethod, text3, "transport_reselecting", uri, null);
				bool num = await RunSynchronizedAsync(cancellationToken2, boosterXOptionKind9Manager.GetPcBenchmarkOption()).ConfigureAwait(continueOnCapturedContext: false);
				cancellationToken2.ThrowIfCancellationRequested();
				uri = ResendODService.GetUri();
				if (!num || uri == null || !MatchesUri(uri, boosterXOptionKind9Manager.GetPcBenchmarkOption()))
				{
					break;
				}
			}
			string text4 = (flag6 ? _factory4() : string.Empty);
			using HttpRequestMessage request = ResolveHttpRequestMessage(httpMethod, uri, text3, text2, text4, boosterXOptionKind9Manager.GetReadOnlyDictionary());
			HttpResponseMessage httpResponseMessage;
			try
			{
				httpResponseMessage = await _factory().SendAsync(request, boosterXOptionKind9Manager.GetHttpCompletionOption(), cancellationToken2).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				RunActionBoolean(flag, stopwatch, httpMethod, text3, "caller_cancelled", null);
				throw;
			}
			catch (OperationCanceledException) when (cancellationToken2.IsCancellationRequested)
			{
				RunActionBoolean(flag, stopwatch, httpMethod, text3, "timeout", null);
				throw new TimeoutException("The WebX JSON request exceeded its configured timeout.");
			}
			catch (Exception ex3)
			{
				RunActionBoolean(flag, stopwatch, httpMethod, text3, "transport_exception", ex3);
				await BoosterXApiClient.RunSynchronizedAsyncUri(uri, ex3.GetType().Name).ConfigureAwait(continueOnCapturedContext: false);
				if (!flag2 || flag4)
				{
					throw;
				}
				flag4 = true;
				goto end_IL_04ed;
			}
			flag5 = httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized && !flag3 && !string.IsNullOrWhiteSpace(text4);
			if (flag5)
			{
				bool flag7 = !flag;
				if (!flag7)
				{
					flag7 = !(await IsValidHttpResponseMessageAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false));
				}
				flag5 = flag7;
			}
			if (!flag5)
			{
				goto IL_08cd;
			}
			bool num2 = await _factory3().ConfigureAwait(continueOnCapturedContext: false);
			cancellationToken2.ThrowIfCancellationRequested();
			if (!(num2 && flag2))
			{
				goto IL_08cd;
			}
			if (flag)
			{
				AppLogger.InfoInternal("[PCBenchmark][WebX] request.retry reason=reauthenticated; method=" + httpMethod.Method + "; path=" + text3 + ".");
			}
			httpResponseMessage.Dispose();
			flag3 = true;
			goto end_IL_04ed;
			IL_08cd:
			if (!IsValidHttpStatusCode(httpResponseMessage.StatusCode))
			{
				goto IL_09db;
			}
			await BoosterXApiClient.RunSynchronizedAsyncUri(uri, $"HTTP {(int)httpResponseMessage.StatusCode}").ConfigureAwait(continueOnCapturedContext: false);
			if (!flag2 || flag4)
			{
				goto IL_09db;
			}
			if (flag)
			{
				AppLogger.InfoInternal("[PCBenchmark][WebX] request.retry reason=failover_status; method=" + httpMethod.Method + "; " + $"path={text3}; status={(int)httpResponseMessage.StatusCode}.");
			}
			httpResponseMessage.Dispose();
			flag4 = true;
			goto end_IL_04ed;
			IL_09db:
			RunAction(flag, stopwatch, httpMethod, text3, "response", uri, httpResponseMessage.StatusCode);
			return httpResponseMessage;
			end_IL_04ed:;
		}
		RunAction(flag, stopwatch, httpMethod, text3, "secure_endpoint_unavailable", uri, null);
		return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
	}

	Task<HttpResponseMessage> IPcBenchmark2.ResolveHttpResponseMessageAsync(HttpMethod httpMethod, string text, string text2, BoosterXOptionKind9Manager boosterXOptionKind9Manager, CancellationToken cancellationToken)
	{

		return this.ResolveHttpResponseMessageAsync(httpMethod, text, text2, boosterXOptionKind9Manager, cancellationToken);
	}

	private static async Task<bool> IsValidHttpResponseMessageAsync(HttpResponseMessage httpResponseMessage)
	{
		if (httpResponseMessage.Content == null)
		{
			return false;
		}
		string value = await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			ParentModel parentModel = JObject.CreateString(value)["code"];
			return parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.String && (string)parentModel == "BenchmarkParticipantRequired";
		}
		catch (BoosterXException3)
		{
			return false;
		}
	}

	private static bool Validate(string value)
	{
		return value.StartsWith("api/benchmark", StringComparison.OrdinalIgnoreCase);
	}

	private static void RunAction(bool enabled, Stopwatch stopwatch, HttpMethod httpMethod, string text3, string text4, Uri uri, HttpStatusCode? httpStatusCode)
	{
		if (!enabled)
		{
			return;
		}
		string[] obj = new string[10]
		{
			"[PCBenchmark][WebX] request.end method=",
			httpMethod.Method,
			"; path=",
			text3,
			"; outcome=",
			text4,
			"; status=",
			httpStatusCode.HasValue ? ((int)httpStatusCode.Value).ToString() : "none",
			"; ",
			null
		};
		object obj2;
		if ((object)uri != null)
		{
			obj2 = uri.ToString();
			if (obj2 != null)
			{
				goto IL_0086;
			}
		}
		obj2 = "none";
		goto IL_0086;
		IL_0086:
		obj[9] = $"endpoint={obj2}; elapsed_ms={stopwatch?.Elapsed.TotalMilliseconds:0.0}.";
		AppLogger.InfoInternal(string.Concat(obj));
	}

	private static void RunActionBoolean(bool enabled, Stopwatch stopwatch, HttpMethod httpMethod, string text3, string text4, Exception exception)
	{
		if (enabled)
		{
			AppLogger.InfoInternal("[PCBenchmark][WebX] request.end method=" + httpMethod.Method + "; path=" + text3 + "; outcome=" + text4 + "; " + $"elapsed_ms={stopwatch?.Elapsed.TotalMilliseconds:0.0}." + ((exception == null) ? string.Empty : (Environment.NewLine + exception)));
		}
	}

	internal static bool Matches(HttpMethod httpMethod, PcBenchmarkOption2 pcBenchmarkOption2)
	{
		switch (pcBenchmarkOption2)
		{
		case (PcBenchmarkOption2)1:
			if (!string.Equals(httpMethod.Method, HttpMethod.Get.Method, StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(httpMethod.Method, HttpMethod.Head.Method, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		default:
			return false;
		case (PcBenchmarkOption2)2:
			return true;
		}
	}

	internal static bool IsValidHttpStatusCode(HttpStatusCode httpStatusCode)
	{
		int result;
		switch (httpStatusCode)
		{
		default:
			result = 0;
			break;
		case HttpStatusCode.RequestTimeout:
		case HttpStatusCode.BadGateway:
		case HttpStatusCode.GatewayTimeout:
		case (HttpStatusCode)520:
		case (HttpStatusCode)521:
		case (HttpStatusCode)522:
		case (HttpStatusCode)523:
		case (HttpStatusCode)524:
		case (HttpStatusCode)525:
		case (HttpStatusCode)526:
		case (HttpStatusCode)527:
			result = 1;
			break;
		}
		return (byte)result != 0;
	}

	internal static bool MatchesUri(Uri uri, PcBenchmarkOption pcBenchmarkOption)
	{
		if (pcBenchmarkOption != (PcBenchmarkOption)1)
		{
			return true;
		}
		if (string.Equals(uri?.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static HttpRequestMessage ResolveHttpRequestMessage(HttpMethod httpMethod, Uri uri, string text2, string text3, string text4, IReadOnlyDictionary<string, string> map)
	{
		Uri uri2 = new Uri(uri, text2);
		if (!string.Equals(uri2.Scheme, uri.Scheme, StringComparison.OrdinalIgnoreCase) || !string.Equals(uri2.Host, uri.Host, StringComparison.OrdinalIgnoreCase) || uri2.Port != uri.Port)
		{
			throw new ArgumentException("The WebX request path must stay on the selected endpoint.", "text2");
		}
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(httpMethod, uri2);
		httpRequestMessage.Headers.CacheControl = new CacheControlHeaderValue
		{
			NoCache = true
		};
		if (!string.IsNullOrWhiteSpace(text4))
		{
			httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", text4);
		}
		if (map != null)
		{
			foreach (KeyValuePair<string, string> item in map)
			{
				if (!string.IsNullOrWhiteSpace(item.Key) && !string.IsNullOrWhiteSpace(item.Value))
				{
					httpRequestMessage.Headers.TryAddWithoutValidation(item.Key, item.Value);
				}
			}
		}
		if (text3 != null)
		{
			httpRequestMessage.Content = new StringContent(text3, Encoding.UTF8, "application/json");
		}
		return httpRequestMessage;
	}

	private async Task<bool> RunSynchronizedAsync(CancellationToken cancellationToken, PcBenchmarkOption pcBenchmarkOption)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			Uri uri = ResendODService.GetUri();
			bool flag = uri != null && MatchesUri(uri, pcBenchmarkOption);
			if (!flag)
			{
				flag = await ResendODService.CancelOperationAsync(_factory(), AppSettings.Stored.GetLanguage(), cancellationToken, 250, 2500, pcBenchmarkOption == (PcBenchmarkOption)1).ConfigureAwait(continueOnCapturedContext: false);
			}
			return flag;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private static string FormatText(string value)
	{
		string text = value?.Trim();
		if (!string.IsNullOrWhiteSpace(text) && !text.StartsWith("//", StringComparison.Ordinal) && !text.StartsWith("\\", StringComparison.Ordinal) && !Uri.TryCreate(text, UriKind.Absolute, out var _))
		{
			text = text.TrimStart('/');
			string[] array = text.Split('?', '#')[0].Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == "..")
				{
					throw new ArgumentException("The WebX API path cannot navigate outside the selected endpoint.", "value");
				}
			}
			return text;
		}
		throw new ArgumentException("A relative WebX API path is required.", "value");
	}

	private void CtorInitHelper_1(Func<HttpClient> selector, Func<Task<bool>> selector2, Func<Task<bool>> selector3, Func<string> selector4)
	{
		_factory = selector ?? throw new ArgumentNullException("value");
		_factory2 = selector2 ?? throw new ArgumentNullException("value");
		_factory3 = selector3 ?? throw new ArgumentNullException("value");
		_factory4 = selector4 ?? throw new ArgumentNullException("value");
	}
}
