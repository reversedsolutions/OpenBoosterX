using System;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
public sealed class EncodingHandler
{
	[JsonIgnore]
	public string Text;

	private string _join;

	[JsonProperty("join", NullValueHandling = (NullValueHandling)1)]
	public string Join
	{
		get
		{
			return _join;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _join, flag2: false, 128, null))
			{
				throw new BoosterXException12(128);
			}
		}
	}

	[Obsolete("Property name is redundant and replaced with Join.")]
	[JsonIgnore]
	public string Name
	{
		get
		{
			return Join;
		}
		set
		{
			Join = value;
		}
	}

	[Obsolete("Spectating is no longer supported by Discord.")]
	[JsonIgnore]
	public string Name2 { get; set; }

	public static Encoding GetEncoding()
	{
		return Encoding.UTF8;
	}

	public static string FormatText(Random random, int count)
	{
		if (count < 1 || count > 128)
		{
			throw new ArgumentOutOfRangeException("count", "Secret length must be between 1 and 128 characters.");
		}
		byte[] array = new byte[count];
		random.NextBytes(array);
		return GetEncoding().GetString(array);
	}

	public static string BuildText(Random random, int count)
	{
		if (count >= 1 && count <= 128)
		{
			string text = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < count; i++)
			{
				stringBuilder.Append(text[random.Next(text.Length)]);
			}
			return stringBuilder.ToString();
		}
		throw new ArgumentOutOfRangeException("count", "Secret length must be between 1 and 128 characters.");
	}
}
