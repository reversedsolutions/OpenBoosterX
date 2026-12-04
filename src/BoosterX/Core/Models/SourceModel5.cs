using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class SourceModel5
{
	private uint? _nullable;

	private bool _flag;

	private string _text;

	public DeclaredMode Source { get; set; }

	public uint? Minimum { get; set; }

	public uint? Maximum { get; set; }

	public uint Step { get; set; } = 1u;


	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	internal bool IsValidUInt32(uint value)
	{
		if (GetFlag() && Minimum.HasValue && Maximum.HasValue && value >= Minimum.Value && value <= Maximum.Value && Step != 0)
		{
			return (value - Minimum.Value) % Step == 0;
		}
		return false;
	}

	internal static SourceModel5 Create(uint value, uint count, uint count2, string text3)
	{
		SourceModel5 sourceModel = new SourceModel5();
		sourceModel.Source = DeclaredMode.Declared;
		sourceModel.Minimum = value;
		sourceModel.Maximum = count;
		sourceModel.Step = count2;
		sourceModel.SetFlag(enabled: true);
		sourceModel.SetText(text3);
		return sourceModel;
	}

	internal static SourceModel5 CreateUInt32(uint value, string text)
	{
		SourceModel5 sourceModel = new SourceModel5();
		sourceModel.Source = DeclaredMode.AodDescriptor;
		sourceModel.SetUInt32(value);
		sourceModel.SetFlag(enabled: false);
		sourceModel.SetText(text);
		return sourceModel;
	}

	internal static SourceModel5 CreateString(string value)
	{
		SourceModel5 sourceModel = new SourceModel5();
		sourceModel.Source = DeclaredMode.FirmwareDerived;
		sourceModel.SetFlag(enabled: false);
		sourceModel.SetText(value);
		return sourceModel;
	}

	internal static SourceModel5 Create2(string value)
	{
		SourceModel5 sourceModel = new SourceModel5();
		sourceModel.Source = DeclaredMode.Unasserted;
		sourceModel.SetFlag(enabled: false);
		sourceModel.SetText(value);
		return sourceModel;
	}
}
