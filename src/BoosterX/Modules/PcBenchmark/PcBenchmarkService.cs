using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.PcBenchmark.Domain;
using PcBenchmark.Policy;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService
{
	private static readonly PcBenchmarkService _pcBenchmarkService = new PcBenchmarkService();

	private readonly IPcBenchmark2 _pcBenchmark2;

	private readonly string _name;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private DateTime _timestamp;

	private Int64Handler3 _int64Handler3;

	private bool _flag;

	private readonly object _syncRoot = new object();

	private bool _isEnabled;

	internal PcBenchmarkService(IPcBenchmark2 pcBenchmark2 = null, string text = null)
	{
		_pcBenchmark2 = pcBenchmark2 ?? BoosterXApiClient.GetIPcBenchmark2();
		_name = text ?? Path.Combine(HistoryHelper.GetString(), "Policies");
	}

	internal static PcBenchmarkService GetInstance()
	{
		return _pcBenchmarkService;
	}

	internal Int64Handler3 GetInt64Handler3()
	{
		return _int64Handler3;
	}

	private void SetInt64Handler3(Int64Handler3 int64Handler3)
	{
		_int64Handler3 = int64Handler3;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal BenchmarkPolicyDocument CreateBenchmarkPolicyDocument()
	{
		Int64Handler3 int64Handler = GetInt64Handler3();
		BenchmarkPolicyDocument benchmarkPolicyDocument;
		if (int64Handler != null)
		{
			benchmarkPolicyDocument = int64Handler.GetBenchmarkPolicyDocument();
			if (benchmarkPolicyDocument != null)
			{
				goto IL_001b;
			}
		}
		benchmarkPolicyDocument = new BenchmarkPolicyDocument();
		goto IL_001b;
		IL_001b:
		return benchmarkPolicyDocument;
	}

	internal Int64Handler3 GetInt64Handler32()
	{
		lock (_syncRoot)
		{
			if (_isEnabled)
			{
				return GetInt64Handler3();
			}
			try
			{
				string text = Path.Combine(_name, "current.json");
				if (File.Exists(text))
				{
					SetInt64Handler3(Int64Handler3.ReadFile(text));
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3 || ex is ArgumentException) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[PCBenchmark] Invalid cached policy; using built-in defaults.", ex);
			}
			SetFlag(GetInt64Handler3() != null);
			_isEnabled = true;
			return GetInt64Handler3();
		}
	}

	internal string FormatText(string value, PcBenchmarkExecutionProfileKind input1)
	{
		if (!(value != "score-model-configurable-v1") && input1 != PcBenchmarkExecutionProfileKind.Custom)
		{
			Int64Handler3 int64Handler = GetInt64Handler32();
			if (int64Handler == null)
			{
				return null;
			}
			if (!int64Handler.CreateBenchmarkMeasurementProfile(input1.ToString().ToLowerInvariant()).Enabled)
			{
				throw new InvalidDataException("This benchmark profile is disabled by the published policy.");
			}
			return FormatTextInt64Handler3(int64Handler);
		}
		return null;
	}

	internal async Task UpdateAsync()
	{
		try
		{
			if (await BoosterXApiClient.RunSynchronizedAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				await Task.WhenAll(RunSynchronizedAsync(CancellationToken.None), new CryptoServiceManager().RunSynchronizedAsync(CancellationToken.None, flag: false)).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Startup preload unavailable; page refresh remains available.", exception);
		}
	}

	internal async Task<Int64Handler3> RunSynchronizedAsync(CancellationToken cancellationToken)
	{
		GetInt64Handler32();
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (DateTime.UtcNow - _timestamp < TimeSpan.FromMinutes(1.0))
			{
				return GetInt64Handler3();
			}
			SetFlag(GetInt64Handler3() != null);
			try
			{
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
				cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(8.0));
				BoosterXOptionKind9Manager boosterXOptionKind9Manager = new BoosterXOptionKind9Manager((BoosterXOptionKind9)2, (PcBenchmarkOption2)1, (PcBenchmarkOption)1, TimeSpan.FromSeconds(8.0), HttpCompletionOption.ResponseHeadersRead, PcBenchmarkService9._readOnlyDictionary);
				using HttpResponseMessage httpResponseMessage = await _pcBenchmark2.ResolveHttpResponseMessageAsync(HttpMethod.Get, "api/benchmark/policy", null, boosterXOptionKind9Manager, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (httpResponseMessage.StatusCode == HttpStatusCode.NoContent)
				{
					_timestamp = DateTime.UtcNow;
					return GetInt64Handler3();
				}
				httpResponseMessage.EnsureSuccessStatusCode();
				if (httpResponseMessage.Content.Headers.ContentLength > 65536L)
				{
					throw new InvalidDataException("Policy response too large.");
				}
				using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
				using MemoryStream memoryStream = new MemoryStream();
				byte[] array = new byte[4096];
				int num;
				while ((num = await stream.ReadAsync(array, 0, array.Length, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false)) > 0)
				{
					if (memoryStream.Length + num <= 65536L)
					{
						memoryStream.Write(array, 0, num);
						continue;
					}
					throw new InvalidDataException("Policy response too large.");
				}
				Int64Handler3 int64Handler = Int64Handler3.Create(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(memoryStream.ToArray()), null);
				if (GetInt64Handler3() != null && (int64Handler.GetNumber() < GetInt64Handler3().GetNumber() || (int64Handler.GetNumber() == GetInt64Handler3().GetNumber() && int64Handler.GetText2() != GetInt64Handler3().GetText2())))
				{
					throw new InvalidDataException("Benchmark policy revision rollback or collision.");
				}
				ApplyInt64Handler3(int64Handler);
				SetInt64Handler3(int64Handler);
				SetFlag(enabled: false);
				_timestamp = DateTime.UtcNow;
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{

				bool flag = default(bool);
				if (flag = !cancellationToken.IsCancellationRequested)
				{
					flag = ((ex is HttpRequestException || ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3 || ex is ArgumentException || ex is OperationCanceledException) ? true : false);
				}
				return flag;
			}).Invoke())
			{
				AppLogger.WarnString("[PCBenchmark] Policy refresh failed; retaining verified snapshot.", ex);
			}
			cancellationToken.ThrowIfCancellationRequested();
			return GetInt64Handler3();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal string FormatTextInt64Handler3(Int64Handler3 int64Handler3)
	{
		CryptoHelper9.EnsureDirectory(_name);
		string text = Path.Combine(_name, int64Handler3.GetText2() + ".json");
		if (!File.Exists(text))
		{
			WriteFile(text, int64Handler3.GetText());
		}
		if (Int64Handler3.ReadFile(text).GetText2() != int64Handler3.GetText2())
		{
			throw new InvalidDataException("Pinned policy mismatch.");
		}
		return text;
	}

	private void ApplyInt64Handler3(Int64Handler3 int64Handler3)
	{
		FormatTextInt64Handler3(int64Handler3);
		WriteFile(Path.Combine(_name, "current.json"), int64Handler3.GetText());
	}

	private static void WriteFile(string value, string text)
	{
		string text2 = value + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllText(text2, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			if (File.Exists(value))
			{
				File.Replace(text2, value, null);
			}
			else
			{
				File.Move(text2, value);
			}
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}
}
