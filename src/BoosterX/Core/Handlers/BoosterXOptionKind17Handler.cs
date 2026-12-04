using System;
using System.Collections.Generic;
using System.IO;
using Gameloop.Vdf;
using Gameloop.Vdf.Linq;

namespace BoosterX.Core;

internal sealed class BoosterXOptionKind17Handler
{
	private BoosterXOptionKind17Handler()
	{
	}

	public static BoosterXOptionKind17Handler Create(BoosterXOptionKind17 boosterXOptionKind17)
	{
		return new BoosterXOptionKind17Handler();
	}

	public ChildrenModel CreateChildrenModel(Stream stream, CoreController12 coreController12)
	{
		StreamReader streamReader = new StreamReader(stream);
		try
		{
			return CreateChildrenModelVProperty(VdfConvert.Deserialize(streamReader));
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}

	private static ChildrenModel CreateChildrenModelVProperty(VProperty vProperty)
	{
		return new ChildrenModel(vProperty.Key, ResolveFormatProviderHandler(vProperty.Value), CreateChildrenModelVToken(vProperty.Value));
	}

	private static ChildrenModel CreateChildrenModelKeyValuePair(KeyValuePair<string, VToken> keyValuePair)
	{
		return new ChildrenModel(keyValuePair.Key, ResolveFormatProviderHandler(keyValuePair.Value), CreateChildrenModelVToken(keyValuePair.Value));
	}

	private static FormatProviderHandler ResolveFormatProviderHandler(VToken vToken)
	{
		if (!(vToken is VValue vValue))
		{
			if (!(vToken is VObject))
			{
				return new FormatProviderHandler(vToken.ToString());
			}
			return new FormatProviderHandler(null);
		}
		return new FormatProviderHandler(vValue.Value);
	}

	private static IEnumerable<ChildrenModel> CreateChildrenModelVToken(VToken vToken)
	{
		if (!(vToken is VObject vObject))
		{
			yield break;
		}
		foreach (KeyValuePair<string, VToken> item in vObject)
		{
			yield return CreateChildrenModelKeyValuePair(item);
		}
	}
}
