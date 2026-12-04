using System;
using System.IO;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;
using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal abstract class AbsolutePathManager2
{
	private AbsolutePath _absolutePath;

	protected internal AbsolutePathManager2()
	{
	}

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public AbsolutePath GetAbsolutePath2()
	{
		return GetAbsolutePath().CreateAbsolutePathString("drive_c");
	}

	public AbsolutePath GetAbsolutePath3()
	{
		return GetAbsolutePath().CreateAbsolutePathString("system.reg");
	}

	public AbsolutePath GetAbsolutePath4()
	{
		return GetAbsolutePath().CreateAbsolutePathString("user.reg");
	}

	protected internal virtual string GetText()
	{
		return Environment.GetEnvironmentVariable("USER", EnvironmentVariableTarget.Process) ?? throw new PlatformNotSupportedException();
	}

	public ICoreItem34Provider ResolveICoreItem34Provider(ICoreItem34Provider coreItem34Provider)
	{
		AbsolutePath absolutePath = GetAbsolutePath2();
		AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePathString("users").CreateAbsolutePathString(GetText());
		var (items, items2) = ValueTupleHelper.ResolveValueTuple(coreItem34Provider, absolutePath, absolutePath2);
		return coreItem34Provider.GetICoreItem34Provider(items, items2, flag2: true);
	}

	public IBoosterXService ResolveIBoosterXService(ICoreItem34Provider coreItem34Provider)
	{
		DictionaryEntry6 dictionaryEntry = new DictionaryEntry6();
		AbsolutePath absolutePath = GetAbsolutePath3();
		if (!coreItem34Provider.IsValidAbsolutePath2(absolutePath))
		{
			return dictionaryEntry;
		}
		using Stream stream = coreItem34Provider.ResolveStream(absolutePath);
		StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		try
		{
			RegistryHiveManager registryHiveManager = null;
			while (true)
			{
				string text = streamReader.ReadLine();
				if (text == null)
				{
					break;
				}
				if (string.IsNullOrWhiteSpace(text) || text.StartsWith("WINE REGISTRY VERSION", StringComparison.OrdinalIgnoreCase) || text.StartsWith(";;", StringComparison.OrdinalIgnoreCase) || text.StartsWith("#", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (text.StartsWith("[", StringComparison.OrdinalIgnoreCase))
				{
					int num = text.IndexOf(']');
					string text2 = text.Substring(1, num - 1);
					registryHiveManager = dictionaryEntry.ResolveRegistryHiveManager(RegistryHive.LocalMachine, text2);
					continue;
				}
				if (text.StartsWith("@=", StringComparison.OrdinalIgnoreCase))
				{
					if (registryHiveManager == null)
					{
						throw new BoosterXException15();
					}
					if (text[2] == '"')
					{
						int num2 = text.LastIndexOf('"');
						string target = text.Substring(3, num2 - 3);
						registryHiveManager.GetRegistryHiveManager().AddEntry(registryHiveManager.GetText2(), target);
						continue;
					}
				}
				if (text.StartsWith("\"", StringComparison.OrdinalIgnoreCase))
				{
					if (registryHiveManager == null)
					{
						throw new BoosterXException15();
					}
					int num3 = text.IndexOf("\"=\"", StringComparison.OrdinalIgnoreCase);
					if (num3 != -1)
					{
						string value = text.Substring(1, num3 - 1);
						string target2 = text.Substring(num3 + 3, text.Length - num3 - 4);
						registryHiveManager.AddEntry(value, target2);
					}
				}
			}
			return dictionaryEntry;
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}
}
