namespace BoosterX.Core;

internal sealed class NumberModel4
{
	public string Number { get; }

	public string Label { get; }

	public string Description { get; }

	public string BaselineDelta { get; }

	public string BaselineCumulative { get; }

	public string BaselineStatistics { get; }

	public string LoadedDelta { get; }

	public string LoadedCumulative { get; }

	public string LoadedStatistics { get; }

	internal NumberModel4(NumberModel3 numberModel3, NumberModel3 numberModel32)
	{
		NumberModel3 numberModel33 = numberModel3 ?? numberModel32;
		string text;
		if (numberModel33 != null)
		{
			text = numberModel33.Number;
			if (text != null)
			{
				goto IL_0023;
			}
		}
		text = string.Empty;
		goto IL_0023;
		IL_0059:
		string text2;
		Description = (string)text2;
		string text3;
		if (numberModel3 != null)
		{
			text3 = numberModel3.Delta;
			if (text3 != null)
			{
				goto IL_0074;
			}
		}
		text3 = string.Empty;
		goto IL_0074;
		IL_00aa:
		string text4;
		BaselineStatistics = (string)text4;
		string text5;
		if (numberModel32 != null)
		{
			text5 = numberModel32.Delta;
			if (text5 != null)
			{
				goto IL_00c5;
			}
		}
		text5 = string.Empty;
		goto IL_00c5;
		IL_00c5:
		LoadedDelta = text5;
		string text6;
		if (numberModel32 != null)
		{
			text6 = numberModel32.GetText();
			if (text6 != null)
			{
				goto IL_00e0;
			}
		}
		text6 = string.Empty;
		goto IL_00e0;
		IL_00fb:
		string text7;
		LoadedStatistics = (string)text7;
		return;
		IL_0023:
		Number = text;
		string text8;
		if (numberModel33 != null)
		{
			text8 = numberModel33.Label;
			if (text8 != null)
			{
				goto IL_003e;
			}
		}
		text8 = string.Empty;
		goto IL_003e;
		IL_00e0:
		LoadedCumulative = text6;
		if (numberModel32 != null)
		{
			text7 = numberModel32.GetText2();
			if (text7 != null)
			{
				goto IL_00fb;
			}
		}
		text7 = string.Empty;
		goto IL_00fb;
		IL_0074:
		BaselineDelta = text3;
		string text9;
		if (numberModel3 != null)
		{
			text9 = numberModel3.GetText();
			if (text9 != null)
			{
				goto IL_008f;
			}
		}
		text9 = string.Empty;
		goto IL_008f;
		IL_003e:
		Label = text8;
		if (numberModel33 != null)
		{
			text2 = numberModel33.Description;
			if (text2 != null)
			{
				goto IL_0059;
			}
		}
		text2 = string.Empty;
		goto IL_0059;
		IL_008f:
		BaselineCumulative = text9;
		if (numberModel3 != null)
		{
			text4 = numberModel3.GetText2();
			if (text4 != null)
			{
				goto IL_00aa;
			}
		}
		text4 = string.Empty;
		goto IL_00aa;
	}
}
