using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class UsernameDto
{
	public enum Kind
	{

	}

	public enum Kind2
	{

	}

	public enum Kind3
	{

	}

	public enum Kind4
	{
		PNG,
		JPEG,
		WebP,
		GIF
	}

	public struct AssetEntry
	{
		[JsonProperty("asset")]
		public string Asset { get; private set; }

		[JsonProperty("skuId")]
		public string SkuId { get; private set; }
	}

	[JsonProperty("id")]
	public ulong ID { get; private set; }

	[JsonProperty("username")]
	public string Username { get; private set; }

	[Obsolete("Discord no longer uses discriminators.")]
	[JsonProperty("discriminator")]
	public int Discriminator { get; private set; }

	[JsonProperty("global_name")]
	public string DisplayName { get; private set; }

	[JsonProperty("avatar")]
	public string Avatar { get; private set; }

	public bool IsAvatarAnimated
	{
		get
		{
			if (Avatar != null)
			{
				return Avatar.StartsWith("a_");
			}
			return false;
		}
	}

	[JsonProperty("avatar_decoration_data")]
	public AssetEntry? AvatarDecorationData { get; private set; }

	[JsonProperty("bot")]
	public bool Bot { get; private set; }

	[JsonProperty("flags", NullValueHandling = (NullValueHandling)1)]
	public Kind Flags { get; private set; }

	[JsonProperty("premium_type", NullValueHandling = (NullValueHandling)1)]
	public Kind3 PremiumType { get; private set; }

	public string CdnEndpoint { get; private set; }

	internal UsernameDto()
	{
		CdnEndpoint = "cdn.discordapp.com";
	}

	internal void SetCdnEndpoint(ApiEndpointDto apiEndpointDto)
	{
		CdnEndpoint = apiEndpointDto.CdnHost;
	}

	public string GetText()
	{
		return FormatTextKind4(Kind4.PNG, (Kind2)128);
	}

	public string FormatText(Kind4 kind4)
	{
		return FormatTextKind4(kind4, (Kind2)128);
	}

	public string FormatTextKind4(Kind4 kind4, Kind2 kind2)
	{
		string text = $"/avatars/{ID}/{Avatar}";
		if (string.IsNullOrEmpty(Avatar))
		{
			if (kind4 != 0)
			{
				throw new BadImageFormatException("The user has no avatar and the requested format " + kind4.ToString() + " is not supported. (Only supports PNG).");
			}
			int num = (int)((ID >> 22) % 6L);
			if (Discriminator > 0)
			{
				num = Discriminator % 5;
			}
			text = $"/embed/avatars/{num}";
		}
		return $"https://{CdnEndpoint}{text}{FormatText3(kind4)}?size={(int)kind2}&animated=true";
	}

	public string GetText2()
	{
		return FormatText2(Kind4.PNG);
	}

	public string FormatText2(Kind4 kind4)
	{
		if (!AvatarDecorationData.HasValue)
		{
			return null;
		}
		string arg = "/avatar-decoration-presets/" + AvatarDecorationData.Value.Asset;
		return $"https://{CdnEndpoint}{arg}{FormatText3(kind4)}";
	}

	public string FormatText3(Kind4 kind4)
	{
		return "." + kind4.ToString().ToLowerInvariant();
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(DisplayName))
		{
			return DisplayName;
		}
		if (Discriminator != 0)
		{
			return Username + "#" + Discriminator.ToString("D4");
		}
		return Username;
	}
}
