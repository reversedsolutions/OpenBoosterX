namespace BoosterX.Core;

internal interface IXml : NodeTypeModel2
{
	IValueModel IValueModel { get; }

	NodeTypeModel2 CreateNodeTypeModel2(string value);

	NodeTypeModel2 CreateNodeTypeModel22(string value);

	NodeTypeModel2 CreateNodeTypeModel23(string value);

	NodeTypeModel2 CreateNodeTypeModel24(string value);

	NodeTypeModel2 CreateNodeTypeModel25(string value);

	NodeTypeModel2 CreateNodeTypeModel26(string value, string text, string text2);

	NodeTypeModel2 CreateNodeTypeModel27(string value, string text, string text2, string text3);

	NodeTypeModel2 CreateNodeTypeModel28(string value, string text);

	IValueModel CreateIValueModel(string value);

	IValueModel CreateIValueModel2(string value, string text);

	NodeTypeModel2 CreateNodeTypeModel29(string value, string text);

	NodeTypeModel2 CreateNodeTypeModel210(string value, string text, string text2);
}
