using System.Globalization;

namespace BoosterX.Core;

internal sealed class DictionaryEntry3Handler : IBoosterXService9
{
	private int _count;

	private BoosterX.Core.DictionaryEntry3<string, object> ResolveDictionaryEntry3(object value)
	{
		ErrorModelEntry errorModelEntry = value as ErrorModelEntry;
		if (errorModelEntry == null)
		{
			if (!(value is JsonSerializerInternalJsonSerializer jsonSerializerInternalJsonSerializer))
			{
				throw new BoosterXException3("The DefaultReferenceResolver can only be used internally.");
			}
			errorModelEntry = jsonSerializerInternalJsonSerializer.GetErrorModelEntry();
		}
		return errorModelEntry.CreateDictionaryEntry3();
	}

	public object Compute(object value, string text)
	{
		ResolveDictionaryEntry3(value).TryGetValue(text, out var item);
		return item;
	}

	object IBoosterXService9.Compute(object value, string text)
	{

		return this.Compute(value, text);
	}

	public string FormatText(object value, object target)
	{
		BoosterX.Core.DictionaryEntry3<string, object> dictionaryEntry = ResolveDictionaryEntry3(value);
		if (!dictionaryEntry.TryGetValue2(target, out var item))
		{
			_count++;
			item = _count.ToString(CultureInfo.InvariantCulture);
			dictionaryEntry.AddEntry(item, target);
		}
		return item;
	}

	string IBoosterXService9.FormatText(object value, object target)
	{

		return this.FormatText(value, target);
	}

	public void RunAction(object value, string text, object obj2)
	{
		ResolveDictionaryEntry3(value).AddEntry(text, obj2);
	}

	void IBoosterXService9.RunAction(object value, string text, object obj2)
	{

		this.RunAction(value, text, obj2);
	}

	public bool Validate(object value, object target)
	{
		string item;
		return ResolveDictionaryEntry3(value).TryGetValue2(target, out item);
	}

	bool IBoosterXService9.Validate(object value, object target)
	{

		return this.Validate(value, target);
	}
}
