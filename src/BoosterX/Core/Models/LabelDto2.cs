using System;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class LabelDto2
{
	private string _label;

	private string _url;

	[JsonProperty("label")]
	public string Label
	{
		get
		{
			return _label;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _label, flag2: true, 31, Encoding.UTF8))
			{
				throw new BoosterXException12(31);
			}
		}
	}

	[JsonProperty("url")]
	public string Url
	{
		get
		{
			return _url;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _url, flag2: false, 512, null))
			{
				throw new BoosterXException12(512);
			}
			if (!DetailsModel.ValidateString(_url))
			{
				throw new ArgumentException("Url must be a valid URI");
			}
		}
	}
}
