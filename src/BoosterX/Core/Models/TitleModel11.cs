using System;
using System.Threading.Tasks;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class TitleModel11
{
	private readonly Func<Task> _selector;

	private readonly bool _flag;

	public string Id { get; }

	public string Title { get; }

	public string Description { get; }

	public MaterialIconKind Icon { get; }

	public string ActionText { get; }

	public TitleModel11(string value, string text, string text2, MaterialIconKind materialIconKind, string text4 = null, Func<Task> selector = null, bool flag6 = false)
	{
		Id = value;
		Title = text;
		Description = text2;
		Icon = materialIconKind;
		ActionText = text4;
		_selector = selector;
		_flag = flag6;
	}

	public Func<Task> GetFunc()
	{
		return _selector;
	}

	public bool GetFlag()
	{
		return _flag;
	}
}
