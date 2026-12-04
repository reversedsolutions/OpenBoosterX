using System;

namespace BoosterX.Core;

public sealed class AccessTokenModel
{
	public string AccessToken { get; set; }

	public string RefreshToken { get; set; }

	public double ExpiresIn { get; set; }

	public string[] Scope { get; set; }

	public string TokenType { get; set; }

	public DateTimeOffset TokenAcquiredAt { get; set; }

	public bool Validate()
	{
		if (string.IsNullOrWhiteSpace(AccessToken))
		{
			return true;
		}
		double num = ((ExpiresIn <= 0.0) ? 0.0 : ExpiresIn);
		return (DateTimeOffset.UtcNow - TokenAcquiredAt).TotalSeconds >= num - 30.0;
	}
}
