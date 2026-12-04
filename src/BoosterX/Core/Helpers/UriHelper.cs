using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace BoosterX.Core;

public static class UriHelper
{
	public static async Task<byte[]> SendHttpRequestAsync(Uri uri, string text, bool flag2)
	{
		string text2 = CryptoHelper11.BuildText(uri.ToString());
		if (!(flag2 | !File.Exists(text + "\\" + text2)))
		{
			FileStream fileStream = new FileStream(text + "\\" + text2, FileMode.Open);
			byte[] cachedBytes = new byte[fileStream.Length];
			await fileStream.ReadAsync(cachedBytes, 0, cachedBytes.Length);
			return cachedBytes;
		}
		using HttpResponseMessage httpResponseMessage = await new HttpClient().GetAsync(uri);
		httpResponseMessage.EnsureSuccessStatusCode();
		byte[] array = await httpResponseMessage.Content.ReadAsByteArrayAsync();
		await new FileStream(text + "\\" + text2, FileMode.Create).WriteAsync(array, 0, array.Length);
		return array;
	}
}
