using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ByteHandler2
{
	public static byte[] ResolveByte<T>(T item, Encoding encoding)
	{
		string s = JsonConvert.FormatText13(item, (JsonSerializerResult3)0);
		return encoding.GetBytes(s).ResolveByte();
	}

	public static T Compute<T>(byte[] bytes, Encoding encoding)
	{
		byte[] bytes2 = bytes.ResolveByte2();
		return JsonConvert.DeserializeObject<T>(encoding.GetString(bytes2));
	}
}
