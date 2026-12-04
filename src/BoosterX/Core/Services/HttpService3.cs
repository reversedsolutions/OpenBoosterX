using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class HttpService3
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly HttpClient _httpClient = new HttpClient();

	public static async Task<string> WriteFileAsync(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = FormatText(value);
		string text2 = Path.Combine(DisabledDevicesService.Text26, text + ".png");
		if (!File.Exists(text2))
		{
			try
			{
				await _semaphore.WaitAsync();
				if (File.Exists(text2))
				{
					return text2;
				}
				SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("GameCover", value);
				if (!successModel.Success || !Uri.TryCreate(successModel.Message, UriKind.Absolute, out var result) || result.Scheme != Uri.UriSchemeHttps || !string.Equals(result.Host, "images.igdb.com", StringComparison.OrdinalIgnoreCase))
				{
					return null;
				}
				File.WriteAllBytes(text2, await _httpClient.GetByteArrayAsync(result));
				return text2;
			}
			catch
			{
				return null;
			}
			finally
			{
				_semaphore.Release();
			}
		}
		return text2;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "unknown";
		}
		char[] chars = Path.GetInvalidFileNameChars();
		return new string(value.Select((char ch2) => (!chars.Contains(ch2)) ? ch2 : '_').ToArray());
	}
}
