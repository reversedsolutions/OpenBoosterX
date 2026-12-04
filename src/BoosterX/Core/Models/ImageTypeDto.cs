using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ImageTypeDto
{
	[JsonProperty("imageType")]
	public string ImageType { get; set; }

	[JsonProperty("url")]
	public string Url { get; set; }

	[JsonProperty("caption")]
	public string Caption { get; set; }

	[JsonProperty("height")]
	public int Height { get; set; }

	[JsonProperty("width")]
	public int Width { get; set; }

	[JsonProperty("backgroundColor")]
	public string BackgroundColor { get; set; }

	[JsonProperty("foregroundColor")]
	public string ForegroundColor { get; set; }

	[JsonProperty("imagePositionInfo")]
	public string ImagePositionInfo { get; set; }
}
