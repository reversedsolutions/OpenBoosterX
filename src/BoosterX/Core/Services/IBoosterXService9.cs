namespace BoosterX.Core;

public interface IBoosterXService9
{
	object Compute(object value, string text);

	string FormatText(object value, object target);

	bool Validate(object value, object target);

	void RunAction(object value, string text, object obj2);
}
