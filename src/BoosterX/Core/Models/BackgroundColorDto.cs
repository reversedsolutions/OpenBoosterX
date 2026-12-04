using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class BackgroundColorDto
{
	[JsonProperty("BackgroundColor")]
	public string BackgroundColor { get; set; }

	[JsonProperty("Caption")]
	public string Caption { get; set; }

	[JsonProperty("FileSizeInBytes")]
	public long FileSizeInBytes { get; set; }

	[JsonProperty("ForegroundColor")]
	public string ForegroundColor { get; set; }

	[JsonProperty("Height")]
	public long Height { get; set; }

	[JsonProperty("ImagePositionInfo")]
	public string ImagePositionInfo { get; set; }

	[JsonProperty("ImagePurpose")]
	public string ImagePurpose { get; set; }

	[JsonProperty("UnscaledImageSHA256Hash")]
	public string UnscaledImageSHA256Hash { get; set; }

	[JsonProperty("Uri")]
	public string Uri { get; set; }

	[JsonProperty("Width")]
	public long Width { get; set; }
}
