using System;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
public sealed class CoreController
{
	private string _largeImage;

	private string _largeText;

	private string _largeUrl;

	private string _smallImage;

	private string _smallText;

	private string _smallUrl;

	[JsonProperty("large_image", NullValueHandling = (NullValueHandling)1)]
	public string LargeImage
	{
		get
		{
			return _largeImage;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _largeImage, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
			Name = null;
		}
	}

	[JsonProperty("large_text", NullValueHandling = (NullValueHandling)1)]
	public string LargeText
	{
		get
		{
			return _largeText;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _largeText, flag2: false, 128, null))
			{
				throw new BoosterXException12(128);
			}
		}
	}

	[JsonProperty("large_url", NullValueHandling = (NullValueHandling)1)]
	public string LargeUrl
	{
		get
		{
			return _largeUrl;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _largeUrl, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
			if (!DetailsModel.ValidateString(_largeUrl))
			{
				throw new ArgumentException("Url must be a valid URI");
			}
		}
	}

	[JsonIgnore]
	public string Name { get; private set; }

	[JsonIgnore]
	public bool IsEnabled { get; private set; }

	[JsonProperty("small_image", NullValueHandling = (NullValueHandling)1)]
	public string SmallImage
	{
		get
		{
			return _smallImage;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _smallImage, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
			Name2 = null;
		}
	}

	[JsonProperty("small_text", NullValueHandling = (NullValueHandling)1)]
	public string SmallText
	{
		get
		{
			return _smallText;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _smallText, flag2: false, 128, null))
			{
				throw new BoosterXException12(128);
			}
		}
	}

	[JsonProperty("small_url", NullValueHandling = (NullValueHandling)1)]
	public string SmallUrl
	{
		get
		{
			return _smallUrl;
		}
		set
		{
			if (!DetailsModel.TryGetValue(value, out _smallUrl, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
			if (!DetailsModel.ValidateString(_smallUrl))
			{
				throw new ArgumentException("Url must be a valid URI");
			}
		}
	}

	[JsonIgnore]
	public string Name2 { get; private set; }

	[JsonIgnore]
	public bool IsEnabled2 { get; private set; }

	internal void ApplyCoreController(CoreController coreController)
	{
		if (coreController == null)
		{
			_smallText = null;
			_smallUrl = null;
			_largeText = null;
			_largeUrl = null;
			_largeImage = null;
			_smallImage = null;
			Name = null;
			Name2 = null;
			IsEnabled = false;
			IsEnabled2 = false;
			return;
		}
		_smallText = coreController._smallText;
		_smallUrl = coreController._smallUrl;
		_largeText = coreController._largeText;
		_largeUrl = coreController._largeUrl;
		string text = coreController._largeImage ?? string.Empty;
		ulong result;
		if (text.StartsWith("mp:external"))
		{
			IsEnabled = true;
			Name = text;
		}
		else if (ulong.TryParse(text, out result))
		{
			IsEnabled = false;
			Name = text;
		}
		else
		{
			IsEnabled = false;
			Name = null;
			_largeImage = text;
		}
		string text2 = coreController._smallImage ?? string.Empty;
		if (text2.StartsWith("mp:external"))
		{
			IsEnabled2 = true;
			Name2 = text2;
		}
		else if (ulong.TryParse(text2, out result))
		{
			IsEnabled2 = false;
			Name2 = text2;
		}
		else
		{
			IsEnabled2 = false;
			Name2 = null;
			_smallImage = text2;
		}
	}
}
