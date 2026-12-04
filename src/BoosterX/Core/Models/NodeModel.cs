namespace BoosterX.Core;

public sealed class NodeModel
{
	public ParentIdModel Node { get; set; }

	public string Title { get; set; } = string.Empty;


	public bool IsCurrent { get; set; }

	public bool IsClickable { get; set; }

	public bool ShowSeparator { get; set; }
}
