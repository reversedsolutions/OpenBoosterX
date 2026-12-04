namespace BoosterX.Core;

public sealed class IconModel
{
	public string Id { get; set; } = string.Empty;


	public string Icon { get; set; } = string.Empty;


	public int? Priority { get; set; }

	public CategoryPathsModel2 When { get; set; } = new CategoryPathsModel2();

}
