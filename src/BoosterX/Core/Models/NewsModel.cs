using System;

namespace BoosterX.Core;

public sealed class NewsModel
{
	public Uri News2;

	public string News => News2?.ToString() + "News/Get";

	public NewsModel(Uri uri)
	{
		News2 = new Uri(uri, "api/");
	}

	public string GetText()
	{
		return News2?.ToString() + "Users/Auth";
	}

	public string GetText2()
	{
		return News2?.ToString() + "Users/GetUsersAndVer";
	}

	public string GetText3()
	{
		return News2?.ToString() + "ClientConfig/Sync";
	}

	public string GetText4()
	{
		return News2?.ToString() + "Pro";
	}

	public string GetText5()
	{
		return News2?.ToString() + "Trial";
	}

	public string GetText6()
	{
		return News2?.ToString() + "Trial/Get";
	}

	public string GetText7()
	{
		return News2?.ToString() + "DiscordRole";
	}

	public string GetText8()
	{
		return News2?.ToString() + "GameCover/Get";
	}

	public string GetText9()
	{
		return News2?.ToString() + "Support/Check";
	}

	public string GetText10()
	{
		return News2?.ToString() + "Support/Unhwid";
	}

	public string GetText11()
	{
		return News2?.ToString() + "Support/ResendOD";
	}

	public string GetText12()
	{
		return News2?.ToString() + "ProBackUp/GetList";
	}

	public string GetText13()
	{
		return News2?.ToString() + "ProBackUp/Get";
	}

	public string GetText14()
	{
		return News2?.ToString() + "ProBackUp/Add";
	}

	public string GetText15()
	{
		return News2?.ToString() + "ProBackUp/Delete";
	}

	public string GetText16()
	{
		return News2?.ToString() + "Tweak/Get";
	}

	public string GetText17()
	{
		return News2?.ToString() + "Tweak/Add";
	}

	public string GetText18()
	{
		return News2?.ToString() + "Tweak/Delete";
	}

	public string GetText19()
	{
		return News2?.ToString() + "Tweak/Update";
	}

	public string GetText20()
	{
		return News2?.ToString() + "Tweak/Check";
	}

	public string GetText21()
	{
		return News2?.ToString() + "ITServers/Get";
	}

	public string GetText22()
	{
		return News2?.ToString() + "OSTServers/Get";
	}

	public string GetText23()
	{
		return News2?.ToString() + "VectorDB/Search";
	}

	public string GetText24()
	{
		return News2?.ToString() + "AiModels/Get";
	}

	public string GetText25()
	{
		return News2?.ToString() + "TweaX/Stream";
	}

	public string GetText26()
	{
		return News2?.ToString() + "TweaX/Complete";
	}

	public string GetText27()
	{
		return News2?.ToString() + "ClientLog/Error";
	}
}
