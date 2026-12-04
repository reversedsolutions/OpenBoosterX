using System.Runtime.CompilerServices;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ValueModel2<T> : IValueModel2
{
	public CustomSettingsMode CustomSettingsMode;

	private int _number;

	private string _text;

	private T __value;

	public T Value
	{
		[CompilerGenerated]
		get
		{
			return __value;
		}
		[CompilerGenerated]
		set
		{
			__value = value;
		}
	}

	public ValueModel2(CustomSettingsMode customSettingsMode)
	{
		CustomSettingsMode = customSettingsMode;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	[SpecialName]
	[CompilerGenerated]
	public string GetText()
	{
		return _text;
	}

	string IValueModel2.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetText(string value)
	{
		_text = value;
	}

	void IValueModel2.SetText(string value)
	{

		this.SetText(value);
	}

	public string GetText2()
	{
		return LocalizationService.GetString(GetText());
	}

	public object Compute()
	{
		return Value;
	}

	object IValueModel2.Compute()
	{

		return this.Compute();
	}

	public override string ToString()
	{
		if (typeof(T) == typeof(uint))
		{
			return $"Value=0x{Value:X8}; ValueName={GetText()}; Source={CustomSettingsMode};";
		}
		return $"Value={Value}; ValueName={GetText()};";
	}
}
