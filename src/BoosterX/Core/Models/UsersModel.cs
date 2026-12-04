namespace BoosterX.Core;

internal sealed class UsersModel
{
	public string Users { get; set; }

	public string Version { get; set; }

	public string NewVersionLink { get; set; }

	public string[] NewVersionLinks { get; set; }

	public string NewVersionSha256 { get; set; }
}
