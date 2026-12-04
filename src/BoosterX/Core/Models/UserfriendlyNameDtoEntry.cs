using System.Collections.Generic;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonObject]
public sealed class UserfriendlyNameDtoEntry
{
	[JsonProperty("Settings")]
	public List<UserfriendlyNameDto2> List = new List<UserfriendlyNameDto2>();

	public void WriteFile(string value)
	{
		byte[] bytes = ByteHandler2.ResolveByte(this, Encoding.UTF8);
		File.WriteAllBytes(value, bytes);
	}

	public static UserfriendlyNameDtoEntry Create(string value)
	{
		return JsonConvert.DeserializeObject<UserfriendlyNameDtoEntry>(value);
	}
}
