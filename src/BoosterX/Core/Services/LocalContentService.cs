using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class LocalContentService : BoosterX.Core.EqualityComparerHandler<IdModel4, ValueRecord>
{
	private readonly ICoreItem34Provider _coreItem34Provider;

	public override IEqualityComparer<ValueRecord> Items => StringComparisonEntry2.StringComparisonEntry22;

	public LocalContentService(ICoreItem34Provider coreItem34Provider)
	{
		_coreItem34Provider = coreItem34Provider;
	}

	internal static AbsolutePath ResolveAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.CommonApplicationDataDirectory).CreateAbsolutePathString("Origin").CreateAbsolutePathString("LocalContent");
	}

	[SpecialName]
	public override Func<IdModel4, ValueRecord> CreateDisplayNameModel14()
	{
		return (IdModel4 idModel43) => idModel43.Id;
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<IdModel4, ErrorMessage>> GetOneOf()
	{
		AbsolutePath absolutePath = ResolveAbsolutePath(_coreItem34Provider);
		if (!_coreItem34Provider.IsValidAbsolutePath(absolutePath))
		{
			yield return new ErrorMessage($"Manifest folder {absolutePath} does not exist!");
			yield break;
		}
		List<AbsolutePath> list = _coreItem34Provider.CreateAbsolutePath2(absolutePath, "*.mfst", flag2: false).ToList();
		if (list.Count == 0)
		{
			yield return new ErrorMessage($"Manifest folder {absolutePath} does not contain any .mfst files");
			yield break;
		}
		foreach (AbsolutePath item in list)
		{
			BoosterX.Core.ByteData<IdModel4, ErrorMessage, bool> byteData = ResolveByteData(item);
			if (!byteData.Validate3())
			{
				if (byteData.Validate2())
				{
					yield return byteData.Compute2();
				}
				else
				{
					yield return byteData.Compute();
				}
			}
		}
	}

	private BoosterX.Core.ByteData<IdModel4, ErrorMessage, bool> ResolveByteData(AbsolutePath absolutePath)
	{
		try
		{
			using Stream stream = _coreItem34Provider.ResolveStream(absolutePath);
			StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			try
			{
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(streamReader.ReadToEnd(), Encoding.UTF8);
				string[] values = nameValueCollection.GetValues("id");
				if (values != null && values.Length != 0)
				{
					string text = values[0];
					if (text.EndsWith("@steam", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					string[] values2 = nameValueCollection.GetValues("dipInstallPath");
					if (values2 != null && values2.Length != 0)
					{
						string value5 = values2.OrderByDescending((string value4) => value4.Length).First();
						return new IdModel4(ValueRecord.Create(text), _coreItem34Provider.CreateAbsolutePath(value5));
					}
					return new ErrorMessage($"Manifest {absolutePath} does not have a value \"dipInstallPath\"");
				}
				return new ErrorMessage($"Manifest {absolutePath} does not have a value \"id\"");
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		catch (Exception exception)
		{
			return new ErrorMessage(exception, $"Exception while parsing {absolutePath}");
		}
	}
}
