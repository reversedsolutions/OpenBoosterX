using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXWARNService6 : IStoreXWARN2
{
	private static readonly TimeSpan _duration = TimeSpan.FromDays(7.0);

	private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
	{
		MaxConnectionsPerServer = 6
	})
	{
		Timeout = TimeSpan.FromSeconds(20.0)
	};

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(6, 6);

	private readonly ConcurrentDictionary<string, byte> _cache = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, WeakReference<BitmapImage>> _cache2 = new ConcurrentDictionary<string, WeakReference<BitmapImage>>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, SemaphoreSlim> _cache3 = new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);

	public StoreXWARNService6()
	{
		Task.Run((Action)DeletePath2);
	}

	public async Task<BitmapImage> ResolveBitmapImageAsync(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = FormatTextString(value);
		if (_cache2.TryGetValue(text, out var value13) && value13.TryGetTarget(out var target))
		{
			return target;
		}
		SemaphoreSlim orAdd = _cache3.GetOrAdd(text, (string value12) => new SemaphoreSlim(1, 1));
		await orAdd.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (_cache2.TryGetValue(text, out value13) && value13.TryGetTarget(out target))
			{
				return target;
			}
			string text2 = FormatText(text);
			BitmapImage bitmapImage = await DeletePathAsync(text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (bitmapImage != null)
			{
				_cache2[text] = new WeakReference<BitmapImage>(bitmapImage);
				if (File.GetLastWriteTimeUtc(text2) <= DateTime.UtcNow - _duration && _cache.TryAdd(text, 0))
				{
					UpdateAsync(text, text2);
				}
				return bitmapImage;
			}
			BitmapImage bitmapImage2 = await DownloadAndCacheAsync(text, text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (bitmapImage2 != null)
			{
				_cache2[text] = new WeakReference<BitmapImage>(bitmapImage2);
				return bitmapImage2;
			}
			BitmapImage bitmapImage3 = await DeletePathAsync(text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (bitmapImage3 != null)
			{
				_cache2[text] = new WeakReference<BitmapImage>(bitmapImage3);
				return bitmapImage3;
			}
			return null;
		}
		finally
		{
			orAdd.Release();
		}
	}

	Task<BitmapImage> IStoreXWARN2.ResolveBitmapImageAsync(string value, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ResolveBitmapImageAsync(value, cancellationToken);
	}

	private async Task UpdateAsync(string value, string text)
	{
		try
		{
			BitmapImage bitmapImage = await DownloadAndCacheAsync(value, text, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			if (bitmapImage != null)
			{
				_cache2[value] = new WeakReference<BitmapImage>(bitmapImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Icon refresh failed", exception);
		}
		finally
		{
			_cache.TryRemove(value, out var _);
		}
	}

	public void DeletePath(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		string text = FormatTextString(value);
		_cache2.TryRemove(text, out var _);
		try
		{
			string path = FormatText(text);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to invalidate icon cache for " + text, exception);
		}
	}

	void IStoreXWARN2.DeletePath(string value)
	{

		this.DeletePath(value);
	}

	public void DeletePath2()
	{
		try
		{
			EnsureDirectory();
			DateTime dateTime = DateTime.UtcNow - TimeSpan.FromDays(90.0);
			string[] files = Directory.GetFiles(DisabledDevicesService.Text23, "*.img");
			foreach (string text in files)
			{
				try
				{
					if (File.GetLastWriteTimeUtc(text) <= dateTime)
					{
						File.Delete(text);
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[StoreX-WARN] Failed to clear expired icon cache file " + text, exception);
				}
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[StoreX-WARN] ClearExpired failed", exception2);
		}
	}

	void IStoreXWARN2.DeletePath2()
	{

		this.DeletePath2();
	}

	private static void EnsureDirectory()
	{
		Directory.CreateDirectory(DisabledDevicesService.Text25);
		Directory.CreateDirectory(DisabledDevicesService.Text23);
	}

	private static async Task<BitmapImage> DownloadAndCacheAsync(string value, string text, CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(20.0));
			using HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync(value, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			httpResponseMessage.EnsureSuccessStatusCode();
			using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
			using MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[16384];
			byte[] buffer;
			BitmapImage bitmapImage;
			while (true)
			{
				int num;
				if ((num = await stream.ReadAsync(array, 0, array.Length, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false)) > 0)
				{
					if (memoryStream.Length + num <= 8388608L)
					{
						memoryStream.Write(array, 0, num);
						continue;
					}
					throw new InvalidDataException("Store icon is too large.");
				}
				buffer = memoryStream.ToArray();
				cancellationToken.ThrowIfCancellationRequested();
				bitmapImage = await Task.Run(() => CreateBitmapFromBytes(buffer), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (bitmapImage != null)
				{
					break;
				}
				return null;
			}
			EnsureDirectory();
			await Task.Run(delegate
			{
				File.WriteAllBytes(text, buffer);
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return bitmapImage;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] DownloadAndCacheAsync failed for " + value, exception);
			return null;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private static async Task<BitmapImage> DeletePathAsync(string value, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!File.Exists(value))
		{
			return null;
		}
		try
		{
			BitmapImage bitmapImage = await Task.Run(() => CreateBitmapFromBytes(File.ReadAllBytes(value)), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			cancellationToken.ThrowIfCancellationRequested();
			if (bitmapImage != null)
			{
				return bitmapImage;
			}
			File.Delete(value);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to load cached icon " + value, exception);
		}
		return null;
	}

	private static BitmapImage CreateBitmapFromBytes(byte[] bytes)
	{
		try
		{
			MemoryStream memoryStream = new MemoryStream(bytes);
			try
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.StreamSource = memoryStream;
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.DecodePixelWidth = 256;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] CreateBitmapFromBytes failed", exception);
			return null;
		}
	}

	private static string FormatText(string value)
	{
		string text = BuildText(value);
		return Path.Combine(DisabledDevicesService.Text23, text + ".img");
	}

	private static string BuildText(string value)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		byte[] array = sHA.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static string FormatTextString(string value)
	{
		string text = value.Trim();
		if (text.StartsWith("//", StringComparison.Ordinal))
		{
			return "https:" + text;
		}
		if (!text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return "https://" + text.TrimStart('/');
		}
		return text;
	}
}
