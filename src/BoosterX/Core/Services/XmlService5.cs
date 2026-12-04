using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class XmlService5 : BoosterX.Core.EqualityComparerHandler<DisplayNameModel4, ValueRecord3>
{
	private readonly ICoreItem34Provider _coreItem34Provider;

	public override IEqualityComparer<ValueRecord3> Items => StringComparisonEntry3.StringComparisonEntry32;

	public XmlService5(ICoreItem34Provider coreItem34Provider)
	{
		_coreItem34Provider = coreItem34Provider;
	}

	[SpecialName]
	public override Func<DisplayNameModel4, ValueRecord3> CreateDisplayNameModel14()
	{
		return (DisplayNameModel4 displayNameMod13) => displayNameMod13.Id;
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<DisplayNameModel4, ErrorMessage>> GetOneOf()
	{
		var (list, list2) = ResolveValueTuple(_coreItem34Provider);
		foreach (ErrorMessage item2 in list2)
		{
			yield return item2;
		}
		if (list.Count == 0)
		{
			yield return new ErrorMessage("Unable to find any app folders!");
		}
		foreach (AbsolutePath item3 in list)
		{
			if (!_coreItem34Provider.IsValidAbsolutePath(item3))
			{
				continue;
			}
			AbsolutePath[] array = _coreItem34Provider.CreateAbsolutePath3(item3, "*", flag2: false).ToArray();
			if (array.Length != 0)
			{
				AbsolutePath[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					AbsolutePath absolutePath = array2[i];
					AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePathString("appxmanifest.xml");
					if (!_coreItem34Provider.IsValidAbsolutePath2(absolutePath2))
					{
						AbsolutePath absolutePath3 = absolutePath.CreateAbsolutePathString("Content");
						if (!_coreItem34Provider.IsValidAbsolutePath(absolutePath3))
						{
							yield return new ErrorMessage($"Manifest file does not exist at {absolutePath2} and there is no Content folder at {absolutePath3}");
							continue;
						}
						absolutePath2 = absolutePath3.CreateAbsolutePathString("appxmanifest.xml");
						if (!_coreItem34Provider.IsValidAbsolutePath2(absolutePath2))
						{
							yield return new ErrorMessage($"Manifest file does not exist at {absolutePath2}");
							continue;
						}
					}
					BoosterX.Modules.Common.Utils.GameFinder.OneOf<DisplayNameModel4, ErrorMessage> oneOf = ResolveOneOf(_coreItem34Provider, absolutePath2);
					if (ValueTupleHelper3.TryGetValue(oneOf, out var item))
					{
						yield return item;
					}
					else
					{
						yield return oneOf.ResolveErrorMessage();
					}
				}
			}
			else
			{
				yield return new ErrorMessage($"App folder {item3} does not contain any sub directories!");
			}
		}
	}

	internal static (List<AbsolutePath>, List<ErrorMessage>) ResolveValueTuple(ICoreItem34Provider coreItem34Provider)
	{
		List<AbsolutePath> list = new List<AbsolutePath>();
		List<ErrorMessage> list2 = new List<ErrorMessage>();
		AbsolutePath[] array = coreItem34Provider.GetAbsolutePath().ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			AbsolutePath absolutePath = array[i];
			if (!coreItem34Provider.IsValidAbsolutePath(absolutePath))
			{
				continue;
			}
			AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePathString("Program Files").CreateAbsolutePathString("ModifiableWindowsApps");
			AbsolutePath absolutePath3 = absolutePath.CreateAbsolutePathString(".GamingRoot");
			bool num = coreItem34Provider.IsValidAbsolutePath(absolutePath2);
			bool flag = coreItem34Provider.IsValidAbsolutePath2(absolutePath3);
			if (num)
			{
				list.Add(absolutePath2);
			}
			if (!num && !flag)
			{
				list2.Add($"Neither {absolutePath2} nor {absolutePath3} exist on the current drive.");
			}
			else if (flag)
			{
				BuildText(coreItem34Provider, absolutePath3).RunAction(delegate(List<AbsolutePath> items15)
				{
					list.AddRange(items15);
				}, delegate(ErrorMessage errorMessage16)
				{
					list2.Add(errorMessage16);
				});
			}
		}
		return (list, list2);
	}

	internal static BoosterX.Modules.Common.Utils.GameFinder.OneOf<DisplayNameModel4, ErrorMessage> ResolveOneOf(ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath)
	{
		try
		{
			using Stream input = coreItem34Provider.ResolveStream(absolutePath);
			using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				IgnoreComments = true,
				IgnoreWhitespace = true,
				ValidationFlags = XmlSchemaValidationFlags.AllowXmlAttributes
			});
			object obj = new XmlSerializer(typeof(NameModelEntry)).Deserialize(xmlReader);
			if (obj == null)
			{
				return new ErrorMessage($"Unable to deserialize file {absolutePath}");
			}
			if (!(obj is NameModelEntry nameModelEntry))
			{
				return new ErrorMessage($"Deserialization of {absolutePath} failed: resulting object is not of type {typeof(NameModelEntry)} but {obj.GetType()}");
			}
			string displayName = nameModelEntry.DisplayNameModel8.DisplayName;
			return new DisplayNameModel4(ValueRecord3.Create(nameModelEntry.NameModel14.Name), displayName, absolutePath.CreateAbsolutePath2());
		}
		catch (Exception exception)
		{
			return new ErrorMessage(exception, $"Unable to parse manifest file {absolutePath}");
		}
	}

	internal static BoosterX.Modules.Common.Utils.GameFinder.OneOf<List<AbsolutePath>, ErrorMessage> BuildText(ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath)
	{
		try
		{
			using Stream input = coreItem34Provider.ResolveStream(absolutePath);
			BinaryReader binaryReader = new BinaryReader(input, Encoding.Unicode);
			try
			{
				uint num = binaryReader.ReadUInt32();
				if (num != 1480738642)
				{
					return new ErrorMessage(string.Format("Unable to parse {0}, file magic does not match: expected {1} got {2}", absolutePath, 1480738642u.ToString("x8", NumberFormatInfo.InvariantInfo), num.ToString("x8", NumberFormatInfo.InvariantInfo)));
				}
				uint num2 = binaryReader.ReadUInt32();
				if (num2 >= 255)
				{
					return new ErrorMessage($"Folder count exceeds the limit: {num2}");
				}
				AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePath2();
				List<AbsolutePath> list = new List<AbsolutePath>((int)num2);
				for (int i = 0; i < num2; i++)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (char c = binaryReader.ReadChar(); c != 0; c = binaryReader.ReadChar())
					{
						stringBuilder.Append(c);
					}
					ValueRecord4 valueRecord = ValueRecord4.CreateString(stringBuilder.ToString());
					list.Add(absolutePath2.CreateAbsolutePath(valueRecord));
				}
				return list;
			}
			finally
			{
				((IDisposable)binaryReader).Dispose();
			}
		}
		catch (Exception exception)
		{
			return new ErrorMessage(exception, $"Unable to parse gaming root file {absolutePath}");
		}
	}
}
