using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace BoosterX.Core;

public sealed class SpeedTestService
{
	internal sealed class SubEntry : HttpContent
	{
		private readonly byte[] _buffer;

		private readonly CancellationToken _cancellationToken;

		private readonly Action<int> _callback;

		public SubEntry(byte[] bytes, CancellationToken cancellationToken, Action<int> callback)
		{
			_buffer = bytes ?? throw new ArgumentNullException("bytes");
			_cancellationToken = cancellationToken;
			_callback = callback ?? throw new ArgumentNullException("callback");
			base.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
		}

		protected override async Task SerializeToStreamAsync(Stream stream, TransportContext transportContext)
		{
			for (int i = 0; i < _buffer.Length; i += 65536)
			{
				_cancellationToken.ThrowIfCancellationRequested();
				int num = Math.Min(65536, _buffer.Length - i);
				await stream.WriteAsync(_buffer, i, num).ConfigureAwait(continueOnCapturedContext: false);
				_callback(num);
			}
		}

		protected override bool TryComputeLength(out long value)
		{
			value = _buffer.Length;
			return true;
		}
	}

	private EventHandler<double> _eventHandler;

	private string _text = FormatText("77.110.116.81", 81, "downloading");

	private string _text2 = FormatText("77.110.116.81", 81, "upload");

	private readonly object _syncRoot = new object();

	public void Subscribe(EventHandler<double> eventHandler)
	{
		EventHandler<double> eventHandler2 = _eventHandler;
		EventHandler<double> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<double> value = (EventHandler<double>)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void Unsubscribe(EventHandler<double> eventHandler)
	{
		EventHandler<double> eventHandler2 = _eventHandler;
		EventHandler<double> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<double> value = (EventHandler<double>)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void ApplyCityModel(CityModel cityModel)
	{
		CityModel cityModel2 = cityModel ?? CityModelHelper.GetCityModel();
		string value = (string.IsNullOrWhiteSpace(cityModel2.GetText2()) ? "77.110.116.81" : cityModel2.GetText2().Trim());
		int number = cityModel2.GetNumber();
		int count = ((number > 0 && number <= 65535) ? cityModel2.GetNumber() : 81);
		_text = FormatText(value, count, "downloading");
		_text2 = FormatText(value, count, "upload");
	}

	private static string FormatText(string value, int count, string text2)
	{
		string arg = (string.IsNullOrWhiteSpace(value) ? "77.110.116.81" : value.Trim());
		string arg2 = text2?.TrimStart('/') ?? string.Empty;
		return $"http://{arg}:{count}/{arg2}";
	}

	public async Task<double> CancelOperationAsync(CancellationToken cancellationToken, TimeSpan timeout, int count2)
	{
		long[] int64Array = new long[count2];
		Exception exception = null;
		CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		try
		{
			cts.CancelAfter(timeout);
			Stopwatch stopwatch = Stopwatch.StartNew();
			System.Timers.Timer timer = new System.Timers.Timer(20.0)
			{
				AutoReset = true
			};
			timer.Elapsed += delegate
			{
				long num3;
				lock (_syncRoot)
				{
					num3 = int64Array.Sum();
				}
				double num4 = (double)stopwatch.ElapsedMilliseconds / 1000.0;
				if (num4 > 0.0)
				{
					double num5 = (double)num3 * 8.0 / 1024.0 / 1024.0 / num4;
					if (num5 > 10.0)
					{
						_eventHandler?.Invoke(this, num5);
					}
				}
			};
			timer.Start();
			Task[] array = new Task[count2];
			for (int i = 0; i < count2; i++)
			{
				int count3 = i;
				array[i] = Task.Run(async delegate
				{
					using HttpClient httpClient = new HttpClient
					{
						Timeout = Timeout.InfiniteTimeSpan
					};
					while (!cts.Token.IsCancellationRequested)
					{
						try
						{
							using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(_text, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
							httpResponseMessage.EnsureSuccessStatusCode();
							using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
							byte[] array2 = new byte[65536];
							int num2;
							while ((num2 = await stream.ReadAsync(array2, 0, array2.Length, cts.Token).ConfigureAwait(continueOnCapturedContext: false)) > 0)
							{
								lock (_syncRoot)
								{
									int64Array[count3] += num2;
								}
							}
						}
						catch (OperationCanceledException)
						{
							break;
						}
						catch (Exception value13)
						{
							Interlocked.CompareExchange(ref exception, value13, null);
							break;
						}
					}
				}, cts.Token);
			}
			try
			{
				await Task.WhenAll(array);
			}
			catch (OperationCanceledException)
			{
			}
			timer.Stop();
			timer.Dispose();
			stopwatch.Stop();
			long num = int64Array.Sum();
			if (num == 0L && exception != null)
			{
				throw new HttpRequestException("OpenSpeedTest download request failed.", exception);
			}
			return (double)num * 8.0 / 1024.0 / 1024.0 / ((double)stopwatch.ElapsedMilliseconds / 1000.0);
		}
		finally
		{
			if (cts != null)
			{
				((IDisposable)cts).Dispose();
			}
		}
	}

	public async Task<double> CancelOperationAsyncCancellationToken(CancellationToken cancellationToken, TimeSpan timeout, int count2)
	{
		long[] int64Array = new long[count2];
		Exception exception = null;
		CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		try
		{
			cts.CancelAfter(timeout);
			Stopwatch stopwatch = Stopwatch.StartNew();
			System.Timers.Timer timer = new System.Timers.Timer(20.0)
			{
				AutoReset = true
			};
			timer.Elapsed += delegate
			{
				long num4;
				lock (_syncRoot)
				{
					num4 = int64Array.Sum();
				}
				double num5 = (double)stopwatch.ElapsedMilliseconds / 1000.0;
				if (num5 > 0.0)
				{
					double num6 = (double)num4 * 8.0 / 1024.0 / 1024.0 / num5;
					if (num6 > 10.0)
					{
						_eventHandler?.Invoke(this, num6);
					}
				}
			};
			timer.Start();
			byte[] buffer = new byte[36700160];
			new Random().NextBytes(buffer);
			Task[] array = new Task[count2];
			int count4 = 0;
			for (int i = 0; i < count2; i++)
			{
				int count3 = i;
				array[i] = Task.Run(async delegate
				{
					using HttpClient httpClient = new HttpClient
					{
						Timeout = Timeout.InfiniteTimeSpan
					};
					while (!cts.Token.IsCancellationRequested)
					{
						long length = 0L;
						try
						{
							int num3 = Interlocked.Increment(ref count4);
							AppLogger.Info($"[SpeedTest][Upload] START worker={count3} request={num3} payload={buffer.Length} url={_text2}");
							using HttpContent content = new SubEntry(buffer, cts.Token, delegate(int value16)
							{
								Interlocked.Add(ref length, value16);
								lock (_syncRoot)
								{
									int64Array[count3] += value16;
								}
							});
							using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, _text2);
							httpRequestMessage.Content = content;
							using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
							httpResponseMessage.EnsureSuccessStatusCode();
							AppLogger.Info($"[SpeedTest][Upload] RESPONSE worker={count3} request={num3} status={(int)httpResponseMessage.StatusCode} sent={length}");
						}
						catch (OperationCanceledException)
						{
							AppLogger.Info($"[SpeedTest][Upload] CANCELED worker={count3} sent={length}");
							break;
						}
						catch (Exception ex3)
						{
							AppLogger.WarnString($"[SpeedTest][Upload] FAILED worker={count3} sent={length}", ex3);
							Interlocked.CompareExchange(ref exception, ex3, null);
							break;
						}
					}
				}, cts.Token);
			}
			try
			{
				await Task.WhenAll(array);
			}
			catch (OperationCanceledException)
			{
			}
			timer.Stop();
			timer.Dispose();
			stopwatch.Stop();
			long num = int64Array.Sum();
			if (num == 0L && exception != null)
			{
				throw new HttpRequestException("OpenSpeedTest upload request failed.", exception);
			}
			double num2 = (double)num * 8.0 / 1024.0 / 1024.0 / ((double)stopwatch.ElapsedMilliseconds / 1000.0);
			AppLogger.Info(string.Format("[SpeedTest][Upload] SUMMARY bytes={0} durationMs={1} speedMbps={2:F2} error={3}", num, stopwatch.ElapsedMilliseconds, num2, (exception == null) ? "none" : exception.GetType().Name));
			return num2;
		}
		finally
		{
			if (cts != null)
			{
				((IDisposable)cts).Dispose();
			}
		}
	}
}
