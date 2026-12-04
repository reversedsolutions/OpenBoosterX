using System.Text;

namespace BoosterX.Core;

internal static class CoreUtility20
{
	public static string BuildText(ISystemManager2 systemManager2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = systemManager2.GetText2();
		string text2 = systemManager2.GetText3();
		string text3 = systemManager2.GetText4();
		string text4 = systemManager2.GetText5();
		string text5 = systemManager2.GetText();
		string text6 = systemManager2.GetText6();
		string text7 = systemManager2.GetText7();
		string text8 = systemManager2.GetText8();
		string text9 = systemManager2.GetText9();
		stringBuilder.Append(text);
		stringBuilder.Append(';');
		stringBuilder.Append(text2);
		stringBuilder.Append(';');
		stringBuilder.Append(text3);
		stringBuilder.Append(';');
		stringBuilder.Append(text4);
		stringBuilder.Append(';');
		stringBuilder.Append(text5);
		stringBuilder.Append(';');
		stringBuilder.Append(text6);
		stringBuilder.Append(';');
		stringBuilder.Append(text7);
		stringBuilder.Append(';');
		stringBuilder.Append(text8);
		stringBuilder.Append(';');
		stringBuilder.Append(text9);
		stringBuilder.Append(';');
		return stringBuilder.ToString();
	}
}
