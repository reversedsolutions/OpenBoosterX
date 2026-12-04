using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class HttpService4 : IDisposable
{
	public delegate bool Int64Handler(long? value, long count);

	private readonly string _name;

	private readonly string _name2;

	private bool _flag;

	private HttpClient _httpClient;

	private Int64Handler _int64Handler;

	public HttpService4(string value, string text)
	{
		_name = value;
		_name2 = text;
	}

	private bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public void Subscribe(Int64Handler int64Handler)
	{
		Int64Handler int64Handler2 = _int64Handler;
		Int64Handler int64Handler3;
		do
		{
			int64Handler3 = int64Handler2;
			Int64Handler value = (Int64Handler)Delegate.Combine(int64Handler3, int64Handler);
			int64Handler2 = Interlocked.CompareExchange(ref _int64Handler, value, int64Handler3);
		}
		while ((object)int64Handler2 != int64Handler3);
	}

	public void Unsubscribe(Int64Handler int64Handler)
	{
		Int64Handler int64Handler2 = _int64Handler;
		Int64Handler int64Handler3;
		do
		{
			int64Handler3 = int64Handler2;
			Int64Handler value = (Int64Handler)Delegate.Remove(int64Handler3, int64Handler);
			int64Handler2 = Interlocked.CompareExchange(ref _int64Handler, value, int64Handler3);
		}
		while ((object)int64Handler2 != int64Handler3);
	}

	public Task UpdateAsync()
	{
		return SendHttpRequestAsync(CancellationToken.None);
	}

	public async Task SendHttpRequestAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		_httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromDays(1.0)
		};
		using HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync(_name, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
		await CleanupResourcesAsync(httpResponseMessage, cancellationToken);
	}

	private async Task CleanupResourcesAsync(HttpResponseMessage httpResponseMessage, CancellationToken cancellationToken)
	{
		httpResponseMessage.EnsureSuccessStatusCode();
		long? contentLength = httpResponseMessage.Content.Headers.ContentLength;
		cancellationToken.ThrowIfCancellationRequested();
		using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync();
		cancellationToken.ThrowIfCancellationRequested();
		await CleanupResourcesAsyncInt64(contentLength, stream, cancellationToken);
	}

	private async Task CleanupResourcesAsyncInt64(long? value, Stream stream, CancellationToken cancellationToken)
	{
		long num = 0L;
		long num2 = 0L;
		byte[] array = new byte[8192];
		bool flag = true;
		using FileStream fileStream = new FileStream(_name2, FileMode.Create, FileAccess.Write, FileShare.None, 8192, useAsync: true);
		do
		{
			int num3 = await stream.ReadAsync(array, 0, array.Length, cancellationToken);
			if (num3 != 0)
			{
				await fileStream.WriteAsync(array, 0, num3, cancellationToken);
				num += num3;
				num2++;
				if (num2 % 100L == 0L && (_int64Handler?.Invoke(value, num) ?? false))
				{
					throw new OperationCanceledException();
				}
			}
			else
			{
				flag = false;
				if (_int64Handler?.Invoke(value, num) ?? false)
				{
					throw new OperationCanceledException();
				}
			}
		}
		while (flag);
	}

	public void Dispose()
	{
		_httpClient?.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
