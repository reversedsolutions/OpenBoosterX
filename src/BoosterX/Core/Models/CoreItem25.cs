using System.IO;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public class CoreItem25
{
	public T ReadFile<T>(string value)
	{
		return JsonConvert.DeserializeObject<T>(File.ReadAllText(value));
	}

	public void WriteFile<T>(string value, T item2)
	{
		string contents = JsonConvert.FormatText13(item2, (JsonSerializerResult3)1);
		File.WriteAllText(value, contents);
	}

	public T Compute<T>(string value)
	{
		return JsonConvert.DeserializeObject<T>(CoreItem45.FormatText(value));
	}
}
