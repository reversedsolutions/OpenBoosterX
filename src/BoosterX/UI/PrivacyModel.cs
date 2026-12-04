using System;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
public sealed class PrivacyModel
{
	public enum Kind
	{

	}

	private string _iD;

	[JsonProperty("id", NullValueHandling = (NullValueHandling)1)]
	public string ID
	{
		get
		{
			return _iD;
		}
		set
		{
			_iD = StringExtensions4.FormatText(value);
		}
	}

	[JsonIgnore]
	public int Count { get; set; }

	[JsonIgnore]
	public int Count2 { get; set; }

	[JsonProperty("privacy", NullValueHandling = (NullValueHandling)0, DefaultValueHandling = (JsonSerializerKind7)0)]
	public Kind Privacy { get; set; }

	[JsonProperty("size", NullValueHandling = (NullValueHandling)1)]
	private int[] Size
	{
		get
		{
			int num = Math.Max(1, Count);
			return new int[2]
			{
				num,
				Math.Max(num, Count2)
			};
		}
		set
		{
			if (value.Length != 2)
			{
				Count = 0;
				Count2 = 0;
			}
			else
			{
				Count = value[0];
				Count2 = value[1];
			}
		}
	}
}
