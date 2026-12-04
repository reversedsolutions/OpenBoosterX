using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Community;

namespace BoosterX.Core;

internal sealed class CryptoServiceManager
{
	private readonly Func<string, JObject, Task<ParentModel>> _selector;

	private readonly IPcBenchmark2 _pcBenchmark2;

	private readonly CryptoService _cryptoService;

	private static readonly JsonSerializer _jsonSerializer;

	private static readonly BoosterXOptionKind9Manager _boosterXOptionKind9Manager;

	private static readonly SemaphoreSlim _semaphore;

	private static CommunityState _communityState;

	private static DateTime _timestamp;

	internal CryptoServiceManager(Func<string, JObject, Task<ParentModel>> selector = null, IPcBenchmark2 pcBenchmark2 = null, CryptoService cryptoService = null)
	{
		_selector = selector;
		_pcBenchmark2 = pcBenchmark2;
		_cryptoService = cryptoService ?? new CryptoService();
	}

	static CryptoServiceManager()
	{
		ErrorModel3 errorModel = new ErrorModel3();
		errorModel.SetJsonContractProvider(new JsonContractHandler());
		_jsonSerializer = JsonSerializer.Create(errorModel);
		_boosterXOptionKind9Manager = new BoosterXOptionKind9Manager((BoosterXOptionKind9)2, (PcBenchmarkOption2)1, (PcBenchmarkOption)1, TimeSpan.FromSeconds(12.0), HttpCompletionOption.ResponseContentRead, PcBenchmarkService9._readOnlyDictionary);
		_semaphore = new SemaphoreSlim(1, 1);
	}

	internal async Task<CommunityState> RunSynchronizedAsync(CancellationToken cancellationToken, bool flag)
	{
		if (_pcBenchmark2 == null)
		{
			await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				if (!flag && _communityState != null && DateTime.UtcNow - _timestamp < TimeSpan.FromMinutes(1.0))
				{
					return _communityState;
				}
				CommunityState communityState = await LoadAsync<CommunityState>(string.Empty, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (communityState.Settings == null || communityState.Badges == null || communityState.Badges.Length > 64 || string.IsNullOrEmpty(communityState.Revision))
				{
					throw new InvalidDataException("Invalid community configuration.");
				}
				_communityState = communityState;
				_timestamp = DateTime.UtcNow;
				return communityState;
			}
			finally
			{
				_semaphore.Release();
			}
		}
		return await LoadAsync<CommunityState>(string.Empty, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal async Task<T> LoadAsync<T>(string value, CancellationToken cancellationToken)
	{
		using HttpResponseMessage httpResponseMessage = await (_pcBenchmark2 ?? BoosterXApiClient.GetIPcBenchmark2()).ResolveHttpResponseMessageAsync(HttpMethod.Get, "api/benchmark/community" + value, null, _boosterXOptionKind9Manager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new BoosterXException10(httpResponseMessage.StatusCode, string.Empty, "Community read failed.");
		}
		string obj = await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (obj.Length > 131072)
		{
			throw new InvalidDataException("Community response too large.");
		}
		T val = JsonConvert.DeserializeObject<T>(obj);
		if (val == null)
		{
			throw new InvalidDataException("Empty community response.");
		}
		return val;
	}

	internal async Task<T> LoadAsyncString<T>(string value, JObject jObject)
	{
		if (_selector == null)
		{
			string text = Guid.NewGuid().ToString("N");
			JObject jObject2 = ResolveJObject(value, jObject);
			jObject2["operation"] = value;
			jObject2["nonce"] = text;
			jObject2["key"] = LicenseManager.LicenseKey;
			jObject2["hwid"] = WmiQueryService2.QueryWmi();
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BenchmarkCommunity", jObject2).ConfigureAwait(continueOnCapturedContext: false);
			JObject jObject3;
			try
			{
				jObject3 = JObject.CreateString(successModel.Message ?? string.Empty);
			}
			catch (BoosterXException3)
			{
				throw new InvalidDataException("CommunityUnavailable");
			}
			if ((string)jObject3["nonce"] != text)
			{
				throw new InvalidDataException("CommunityUnavailable");
			}
			if (!successModel.Success)
			{
				throw new InvalidDataException(((string)jObject3["code"]) ?? "CommunityUnavailable");
			}
			return jObject3["value"].Compute3<T>();
		}
		return (await _selector(value, jObject).ConfigureAwait(continueOnCapturedContext: false)).Compute3<T>();
	}

	internal JObject ResolveJObject(string value, JObject jObject)
	{
		JObject jObject2 = ((jObject == null) ? new JObject() : ((JObject)jObject.GetParentModel5()));
		jObject2.Remove("participantId");
		jObject2.Remove("participantSecret");
		bool flag;
		switch (value)
		{
		default:
			flag = false;
			break;
		case "status":
		case "apply":
		case "hideContacts":
			flag = true;
			break;
		}
		if (flag)
		{
			CryptoService.ParticipantIdItem participantIdItem = _cryptoService.ReadFile();
			if (participantIdItem != null)
			{
				jObject2["participantId"] = participantIdItem.ParticipantId.ToString("D");
				jObject2["participantSecret"] = participantIdItem.Secret;
			}
		}
		return jObject2;
	}

	internal static JObject ResolveJObject2(object value)
	{
		return JObject.Create4(value, _jsonSerializer);
	}
}
