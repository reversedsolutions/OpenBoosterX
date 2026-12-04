using System;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal sealed class ExpiryLeftModel
{
	private TimeSpan _expiryLeft;

	private string _discordNick = "";

	private string _key = "";

	private string _token = "";

	public TimeSpan ExpiryLeft
	{
		[CompilerGenerated]
		get
		{
			return _expiryLeft;
		}
		[CompilerGenerated]
		set
		{
			_expiryLeft = value;
		}
	}

	public string DiscordNick
	{
		[CompilerGenerated]
		get
		{
			return _discordNick;
		}
		[CompilerGenerated]
		set
		{
			_discordNick = value;
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return _key;
		}
		[CompilerGenerated]
		set
		{
			_key = value;
		}
	}

	public string Token
	{
		[CompilerGenerated]
		get
		{
			return _token;
		}
		[CompilerGenerated]
		set
		{
			_token = value;
		}
	}
}
