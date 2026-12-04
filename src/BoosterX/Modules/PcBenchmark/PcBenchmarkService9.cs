using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService9 : IPcBenchmark, IPcBenchmark3, IPcBenchmark4, IPcBenchmark5, IPcBenchmark6
{
	private sealed class ParticipantIdItem
	{
		[JsonProperty("participantId")]
		public Guid ParticipantId { get; set; }

		[JsonProperty("secret")]
		public string Secret { get; set; }
	}

	internal static readonly IReadOnlyDictionary<string, string> _readOnlyDictionary = new Dictionary<string, string> { ["X-Benchmark-Read-Protocol"] = "1" };

	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(30.0);

	private static readonly BoosterXOptionKind9Manager _boosterXOptionKind9Manager = new BoosterXOptionKind9Manager((BoosterXOptionKind9)2, (PcBenchmarkOption2)1, (PcBenchmarkOption)1, _duration, HttpCompletionOption.ResponseContentRead, _readOnlyDictionary);

	private static readonly BoosterXOptionKind9Manager _boosterXOptionKind9Manager2 = new BoosterXOptionKind9Manager((BoosterXOptionKind9)2, (PcBenchmarkOption2)2, (PcBenchmarkOption)1, _duration);

	private static readonly BoosterXOptionKind9Manager _boosterXOptionKind9Manager3 = new BoosterXOptionKind9Manager((BoosterXOptionKind9)2, (PcBenchmarkOption2)0, (PcBenchmarkOption)1, _duration);

	private readonly IPcBenchmark2 _pcBenchmark2;

	private readonly CryptoServiceManager2 _cryptoServiceManager2;

	private readonly CryptoService _cryptoService;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	internal PcBenchmarkService9(IPcBenchmark2 pcBenchmark2 = null, CryptoServiceManager2 cryptoServiceManager2 = null)
	{
		_pcBenchmark2 = pcBenchmark2 ?? BoosterXApiClient.GetIPcBenchmark2();
		_cryptoServiceManager2 = cryptoServiceManager2 ?? new CryptoServiceManager2();
		_cryptoService = _cryptoServiceManager2.GetCryptoService() ?? new CryptoService();
	}

	[SpecialName]
	public bool CanExecute()
	{
		return true;
	}

	bool IPcBenchmark4.CanExecute()
	{

		return this.CanExecute();
	}

	public async Task<ProtocolVersionDto3> ResolveProtocolVersionDto3Async(BuildIdDto buildIdDto, CancellationToken cancellationToken)
	{
		string text = CryptoHelper4.FormatText(buildIdDto);
		if (new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetByteCount(text) > _cryptoServiceManager2.GetNumber())
		{
			AppLogger.InfoInternal($"[PCBenchmark][WebX] submit.reject reason=compact_payload_too_large; limit_bytes={_cryptoServiceManager2.GetNumber()}.");
			throw new InvalidDataException($"Compact benchmark submission exceeds the {_cryptoServiceManager2.GetNumber()}-byte limit.");
		}
		ProtocolVersionDto3 obj = await LoadAsync<ProtocolVersionDto3>(HttpMethod.Post, "api/benchmark/submissions", text, _boosterXOptionKind9Manager2, cancellationToken, flag5: true).ConfigureAwait(continueOnCapturedContext: false);
		RunAction(obj?.ProtocolVersion, "pcbx-submission-response-v1");
		return obj;
	}

	Task<ProtocolVersionDto3> IPcBenchmark4.ResolveProtocolVersionDto3Async(BuildIdDto buildIdDto, CancellationToken cancellationToken)
	{

		return this.ResolveProtocolVersionDto3Async(buildIdDto, cancellationToken);
	}

	public async Task<ProtocolVersionDto4> ResolveProtocolVersionDto4Async(string value, CancellationToken cancellationToken)
	{
		ProtocolVersionDto4 obj = await LoadAsync<ProtocolVersionDto4>(HttpMethod.Get, "api/benchmark/submissions/" + FormatText(value) + "/status", null, _boosterXOptionKind9Manager, cancellationToken, flag5: true).ConfigureAwait(continueOnCapturedContext: false);
		RunAction(obj?.ProtocolVersion, "pcbx-submission-response-v1");
		return obj;
	}

	Task<ProtocolVersionDto4> IPcBenchmark3.ResolveProtocolVersionDto4Async(string value, CancellationToken cancellationToken)
	{

		return this.ResolveProtocolVersionDto4Async(value, cancellationToken);
	}

	public async Task<FilteredDto> ResolveFilteredDtoAsync(ScopeModel2 scopeModel2, CancellationToken cancellationToken)
	{
		if (scopeModel2 == null)
		{
			scopeModel2 = new ScopeModel2();
		}
		int num = Math.Min(100, Math.Max(1, (scopeModel2.GetNumber2() == 0) ? _cryptoServiceManager2.GetNumber2() : scopeModel2.GetNumber2()));
		string text = string.Format(CultureInfo.InvariantCulture, "api/benchmark/leaderboard?scope={0}&ranking_class={1}&page={2}&page_size={3}&generation={4}", Uri.EscapeDataString(scopeModel2.Scope.ToString()), Uri.EscapeDataString(scopeModel2.GetCandidateMode().ToString()), Math.Max(1, scopeModel2.GetNumber()), num, Uri.EscapeDataString(scopeModel2.GetText2()));
		if (!string.IsNullOrEmpty(scopeModel2.GetText()))
		{
			text = text + "&measurement_profile_id=" + Uri.EscapeDataString(scopeModel2.GetText());
		}
		BoosterXOptionKind9Manager boosterXOptionKind9Manager = ((scopeModel2.Scope != 0) ? _boosterXOptionKind9Manager : (await RunSynchronizedAsync(_boosterXOptionKind9Manager, cancellationToken, flag2: false).ConfigureAwait(continueOnCapturedContext: false)));
		BoosterXOptionKind9Manager boosterXOptionKind9Manager2 = boosterXOptionKind9Manager;
		FilteredDto obj = await LoadAsync<FilteredDto>(HttpMethod.Get, text, null, boosterXOptionKind9Manager2, cancellationToken, scopeModel2.Scope != GlobalMode.Global).ConfigureAwait(continueOnCapturedContext: false);
		RunAction(obj?.ProtocolVersion, "pcbx-leaderboard-response-v1");
		return obj;
	}

	Task<FilteredDto> IPcBenchmark3.ResolveFilteredDtoAsync(ScopeModel2 scopeModel2, CancellationToken cancellationToken)
	{

		return this.ResolveFilteredDtoAsync(scopeModel2, cancellationToken);
	}

	public async Task<ProtocolVersionDto2> ResolveProtocolVersionDto2Async(string value, CancellationToken cancellationToken)
	{
		ProtocolVersionDto2 obj = await LoadAsync<ProtocolVersionDto2>(HttpMethod.Get, "api/benchmark/leaderboard/" + FormatText(value) + "/details", null, _boosterXOptionKind9Manager, cancellationToken, flag5: false).ConfigureAwait(continueOnCapturedContext: false);
		RunAction(obj?.ProtocolVersion, "pcbx-leaderboard-response-v1");
		return obj;
	}

	Task<ProtocolVersionDto2> IPcBenchmark.ResolveProtocolVersionDto2Async(string value, CancellationToken cancellationToken)
	{

		return this.ResolveProtocolVersionDto2Async(value, cancellationToken);
	}

	public async Task<ProtocolVersionDto> ResolveProtocolVersionDtoAsync(BoosterX.Core.CandidateMode candidateMode, CancellationToken cancellationToken, string text2 = "Current")
	{
		return await ResolveProtocolVersionDtoAsyncCandidateMode(candidateMode, cancellationToken, text2, null).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<ProtocolVersionDto> IPcBenchmark3.ResolveProtocolVersionDtoAsync(BoosterX.Core.CandidateMode candidateMode, CancellationToken cancellationToken, string text2 = "Current")
	{

		return this.ResolveProtocolVersionDtoAsync(candidateMode, cancellationToken, text2);
	}

	internal Task<List<LabelDto>> ResolveListAsync(CancellationToken cancellationToken)
	{
		return LoadAsync<List<LabelDto>>(HttpMethod.Get, "api/benchmark/policy/cohorts", null, _boosterXOptionKind9Manager, cancellationToken, flag5: false);
	}

	internal async Task<ProtocolVersionDto> ResolveProtocolVersionDtoAsyncCandidateMode(BoosterX.Core.CandidateMode candidateMode, CancellationToken cancellationToken, string text2, string text3)
	{
		ProtocolVersionDto obj = await LoadAsync<ProtocolVersionDto>(HttpMethod.Get, "api/benchmark/me/rank?ranking_class=" + Uri.EscapeDataString(candidateMode.ToString()) + "&generation=" + Uri.EscapeDataString(text2) + (string.IsNullOrEmpty(text3) ? string.Empty : ("&measurement_profile_id=" + Uri.EscapeDataString(text3))), null, _boosterXOptionKind9Manager, cancellationToken, flag5: true).ConfigureAwait(continueOnCapturedContext: false);
		RunAction(obj?.ProtocolVersion, "pcbx-leaderboard-response-v1");
		return obj;
	}

	public async Task<CustomFilteredDto> ResolveCustomFilteredDtoAsync(int value, int count, BoosterX.Core.CandidateMode candidateMode, CancellationToken cancellationToken)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "api/benchmark/similar?ranking_class={0}&page={1}&page_size={2}&generation=Current", Uri.EscapeDataString(candidateMode.ToString()), Math.Max(1, value), Math.Min(100, Math.Max(1, count)));
		CustomFilteredDto obj = await LoadAsync<CustomFilteredDto>(HttpMethod.Get, text, null, _boosterXOptionKind9Manager, cancellationToken, flag5: true).ConfigureAwait(continueOnCapturedContext: false);
		RunAction(obj?.ProtocolVersion, "pcbx-leaderboard-response-v1");
		return obj;
	}

	Task<CustomFilteredDto> IPcBenchmark3.ResolveCustomFilteredDtoAsync(int value, int count, BoosterX.Core.CandidateMode candidateMode, CancellationToken cancellationToken)
	{

		return this.ResolveCustomFilteredDtoAsync(value, count, candidateMode, cancellationToken);
	}

	public Task<StatusDto> ResolveStatusDtoAsync(string value, ReasonDto reasonDto, CancellationToken cancellationToken)
	{
		return LoadAsync<StatusDto>(HttpMethod.Post, "api/benchmark/submissions/" + FormatText(value) + "/reports", JsonConvert.SerializeObject2(reasonDto ?? throw new ArgumentNullException("request")), _boosterXOptionKind9Manager3, cancellationToken, flag5: true);
	}

	Task<StatusDto> IPcBenchmark3.ResolveStatusDtoAsync(string value, ReasonDto reasonDto, CancellationToken cancellationToken)
	{

		return this.ResolveStatusDtoAsync(value, reasonDto, cancellationToken);
	}

	public Task<SubmissionIdDto2> ResolveSubmissionIdDto2Async(string value, ConsentDto consentDto, CancellationToken cancellationToken)
	{
		return LoadAsync<SubmissionIdDto2>(HttpMethod.Post, "api/benchmark/submissions/" + FormatText(value) + "/raw-upload-ticket", JsonConvert.SerializeObject2(consentDto ?? throw new ArgumentNullException("request")), _boosterXOptionKind9Manager2, cancellationToken, flag5: true);
	}

	Task<SubmissionIdDto2> IPcBenchmark3.ResolveSubmissionIdDto2Async(string value, ConsentDto consentDto, CancellationToken cancellationToken)
	{

		return this.ResolveSubmissionIdDto2Async(value, consentDto, cancellationToken);
	}

	public async Task UpdateAsync(string value, NameDto3 nameDto3, CancellationToken cancellationToken)
	{
		BoosterXOptionKind9Manager boosterXOptionKind9Manager = await RunSynchronizedAsync(_boosterXOptionKind9Manager2, cancellationToken, flag2: true).ConfigureAwait(continueOnCapturedContext: false);
		using HttpResponseMessage httpResponseMessage = await _pcBenchmark2.ResolveHttpResponseMessageAsync(HttpMethod.Post, "api/benchmark/submissions/" + FormatText(value) + "/raw-upload-complete", JsonConvert.SerializeObject2(nameDto3 ?? throw new ArgumentNullException("request")), boosterXOptionKind9Manager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await FormatTextAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task IPcBenchmark3.UpdateAsync(string value, NameDto3 nameDto3, CancellationToken cancellationToken)
	{

		return this.UpdateAsync(value, nameDto3, cancellationToken);
	}

	public async Task<IReadOnlyList<SubmissionIdDto>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		return (await LoadAsync<SubmissionIdDto[]>(HttpMethod.Get, "api/benchmark/me/publications", null, _boosterXOptionKind9Manager, cancellationToken, flag5: true).ConfigureAwait(continueOnCapturedContext: false)) ?? Array.Empty<SubmissionIdDto>();
	}

	Task<IReadOnlyList<SubmissionIdDto>> IPcBenchmark6.ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(cancellationToken);
	}

	public async Task UpdateAsync2(string value, CancellationToken cancellationToken)
	{
		string licenseKey = LicenseManager.LicenseKey;
		JObject jObject = new JObject
		{
			["key"] = licenseKey ?? string.Empty,
			["hwid"] = (string.IsNullOrWhiteSpace(licenseKey) ? string.Empty : WmiQueryService2.QueryWmi())
		};
		IPcBenchmark2 pcBenchmark = _pcBenchmark2;
		HttpMethod post = HttpMethod.Post;
		string text = "api/benchmark/submissions/" + FormatText(value) + "/publish";
		string text2 = jObject.FormatText((JsonSerializerResult3)0);
		using HttpResponseMessage httpResponseMessage = await pcBenchmark.ResolveHttpResponseMessageAsync(post, text, text2, await RunSynchronizedAsync(_boosterXOptionKind9Manager2, cancellationToken, flag2: true).ConfigureAwait(continueOnCapturedContext: false), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await FormatTextAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task IPcBenchmark6.UpdateAsync2(string value, CancellationToken cancellationToken)
	{

		return this.UpdateAsync2(value, cancellationToken);
	}

	public Task<AllowedDto> CreateAllowedDtoAsync(string value, CancellationToken cancellationToken)
	{
		return LoadAsync<AllowedDto>(HttpMethod.Post, "api/benchmark/nickname/check", JsonConvert.SerializeObject2(new NicknameDto
		{
			Nickname = value
		}), _boosterXOptionKind9Manager2, cancellationToken, flag5: false);
	}

	Task<AllowedDto> IPcBenchmark5.CreateAllowedDtoAsync(string value, CancellationToken cancellationToken)
	{

		return this.CreateAllowedDtoAsync(value, cancellationToken);
	}

	private async Task<T> LoadAsync<T>(HttpMethod httpMethod, string text, string text2, BoosterXOptionKind9Manager boosterXOptionKind9Manager, CancellationToken cancellationToken, bool flag5)
	{
		BoosterXOptionKind9Manager boosterXOptionKind9Manager2 = ((flag5 && boosterXOptionKind9Manager.GetBoosterXOptionKind9() == (BoosterXOptionKind9)2) ? (await RunSynchronizedAsync(boosterXOptionKind9Manager, cancellationToken, flag2: true).ConfigureAwait(continueOnCapturedContext: false)) : boosterXOptionKind9Manager);
		BoosterXOptionKind9Manager boosterXOptionKind9Manager3 = boosterXOptionKind9Manager2;
		using HttpResponseMessage httpResponseMessage = await _pcBenchmark2.ResolveHttpResponseMessageAsync(httpMethod, text, text2, boosterXOptionKind9Manager3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		T val = JsonConvert.DeserializeObject<T>(await FormatTextAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false));
		if (val == null)
		{
			throw new InvalidDataException("The benchmark API returned an empty JSON document.");
		}
		return val;
	}

	private async Task<BoosterXOptionKind9Manager> RunSynchronizedAsync(BoosterXOptionKind9Manager boosterXOptionKind9Manager, CancellationToken cancellationToken, bool flag2)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			CryptoService.ParticipantIdItem participantIdItem = _cryptoService.ReadFile();
			if (participantIdItem == null && !flag2)
			{
				return boosterXOptionKind9Manager;
			}
			if (participantIdItem == null)
			{
				using HttpResponseMessage httpResponseMessage = await _pcBenchmark2.ResolveHttpResponseMessageAsync(HttpMethod.Post, "api/benchmark/participants", null, _boosterXOptionKind9Manager2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				ParticipantIdItem participantIdItem2 = JsonConvert.DeserializeObject<ParticipantIdItem>(await FormatTextAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false));
				if (participantIdItem2 == null || participantIdItem2.ParticipantId == Guid.Empty || string.IsNullOrWhiteSpace(participantIdItem2.Secret))
				{
					throw new InvalidDataException("The benchmark participant registration response is invalid.");
				}
				_cryptoService.WriteFile(participantIdItem2.ParticipantId, participantIdItem2.Secret);
				participantIdItem = new CryptoService.ParticipantIdItem
				{
					ParticipantId = participantIdItem2.ParticipantId,
					Secret = participantIdItem2.Secret
				};
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				["X-Benchmark-Participant"] = participantIdItem.ParticipantId.ToString("D"),
				["X-Benchmark-Secret"] = participantIdItem.Secret
			};
			if (boosterXOptionKind9Manager.GetReadOnlyDictionary() != null)
			{
				foreach (KeyValuePair<string, string> item in boosterXOptionKind9Manager.GetReadOnlyDictionary())
				{
					if (!dictionary.ContainsKey(item.Key))
					{
						dictionary.Add(item.Key, item.Value);
					}
				}
			}
			return new BoosterXOptionKind9Manager(boosterXOptionKind9Manager.GetBoosterXOptionKind9(), boosterXOptionKind9Manager.GetPcBenchmarkOption2(), boosterXOptionKind9Manager.GetPcBenchmarkOption(), boosterXOptionKind9Manager.GetNullable(), boosterXOptionKind9Manager.GetHttpCompletionOption(), dictionary);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private static async Task<string> FormatTextAsync(HttpResponseMessage httpResponseMessage)
	{
		if (httpResponseMessage == null)
		{
			throw new HttpRequestException("The benchmark API returned no response.");
		}
		string text = ((httpResponseMessage.Content != null) ? (await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false)) : string.Empty);
		string text2 = text;
		if (httpResponseMessage.IsSuccessStatusCode)
		{
			return text2;
		}
		string[] obj = new string[7]
		{
			$"[PCBenchmark][WebX] response.failed status={(int)httpResponseMessage.StatusCode}; ",
			"path=",
			null,
			null,
			null,
			null,
			null
		};
		HttpRequestMessage requestMessage = httpResponseMessage.RequestMessage;
		object obj2;
		if (requestMessage != null)
		{
			Uri requestUri = requestMessage.RequestUri;
			if ((object)requestUri != null)
			{
				obj2 = requestUri.AbsolutePath;
				if (obj2 != null)
				{
					goto IL_010d;
				}
			}
		}
		obj2 = "unknown";
		goto IL_010d;
		IL_010d:
		obj[2] = (string)obj2;
		obj[3] = "; ";
		obj[4] = $"body_bytes={new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetByteCount(text2)}.";
		obj[5] = Environment.NewLine;
		obj[6] = NormalizeText(text2);
		AppLogger.InfoInternal(string.Concat(obj));
		throw new BoosterXException10(httpResponseMessage.StatusCode, text2, $"Benchmark API request failed with HTTP {(int)httpResponseMessage.StatusCode}.", CalculateValue(httpResponseMessage));
	}

	private static int CalculateValue(HttpResponseMessage httpResponseMessage)
	{
		RetryConditionHeaderValue retryAfter = httpResponseMessage.Headers.RetryAfter;
		double a = retryAfter?.Delta?.TotalSeconds ?? ((retryAfter == null || !retryAfter.Date.HasValue) ? 0.0 : (retryAfter.Date.Value - DateTimeOffset.UtcNow).TotalSeconds);
		return (int)Math.Max(0.0, Math.Min(86400.0, Math.Ceiling(a)));
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "response_body=<empty>";
		}
		string text = Regex.Replace(value, "(\\\"(?:secret|token|authorization|password)\\\"\\s*:\\s*\\\")[^\\\"]*(\\\")", "$1<redacted>$2", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		if (text.Length > 4096)
		{
			return "response_body=" + text.Substring(0, 4096) + "...<truncated>";
		}
		return "response_body=" + text;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("A server submission identifier is required.", "value");
		}
		return Uri.EscapeDataString(value.Trim());
	}

	private static void RunAction(string value, string text)
	{
		if (!string.Equals(value, text, StringComparison.Ordinal))
		{
			AppLogger.InfoInternal("[PCBenchmark][WebX] response.protocol_mismatch actual=" + (value ?? "<null>") + "; expected=" + text + ".");
			throw new InvalidDataException("The benchmark API returned an unsupported protocol version.");
		}
		AppLogger.InfoInternal("[PCBenchmark][WebX] response.protocol_ok version=" + value + ".");
	}
}
