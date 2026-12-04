namespace BoosterX.Core;

public sealed class DisplayNameModel9
{
	private readonly ContextMenuEditorKind _contextMenuEditorKind;

	public string DisplayName { get; }

	public DisplayNameModel9(ContextMenuEditorKind contextMenuEditorKind, string text)
	{
		_contextMenuEditorKind = contextMenuEditorKind;
		DisplayName = text ?? string.Empty;
	}

	public ContextMenuEditorKind GetContextMenuEditorKind()
	{
		return _contextMenuEditorKind;
	}
}
