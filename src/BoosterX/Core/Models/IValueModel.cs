namespace BoosterX.Core;

internal interface IValueModel : NodeTypeModel2
{
	void AddEntry(NodeTypeModel2 nodeTypeModel2);

	string FormatText(string value);

	bool Validate();
}
