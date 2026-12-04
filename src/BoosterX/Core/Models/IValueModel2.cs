namespace BoosterX.Core;

public interface IValueModel2
{
	object Compute();

	string GetText();

	void SetText(string value);
}
