using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class SystemJsonService2 : BoosterX.Core.EqualityComparerHandler<ValueRecordManager, ValueRecord2>
{
	private static readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true,
		AllowTrailingCommas = true,
		NumberHandling = JsonNumberHandling.Strict
	};

	private readonly ICoreItem34Provider _coreItem34Provider;

	private readonly ISystemManager2 _systemManager2;

	private IgnoreMode _ignoreMode = IgnoreMode.Warn;

	public override IEqualityComparer<ValueRecord2> Items => StringComparisonEntry.StringComparisonEntry2;

	public SystemJsonService2(ICoreItem34Provider coreItem34Provider, ISystemManager2 systemManager2)
	{
		_coreItem34Provider = coreItem34Provider;
		_systemManager2 = systemManager2;
	}

	public IgnoreMode GetIgnoreMode()
	{
		return _ignoreMode;
	}

	public void SetIgnoreMode(IgnoreMode ignoreMode)
	{
		_ignoreMode = ignoreMode;
	}

	[SpecialName]
	public override Func<ValueRecordManager, ValueRecord2> CreateDisplayNameModel14()
	{
		return (ValueRecordManager valueRecordMan20) => valueRecordMan20.GetValueRecord2();
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<ValueRecordManager, ErrorMessage>> GetOneOf()
	{
		AbsolutePath absolutePath = ResolveAbsolutePath(_coreItem34Provider);
		if (!_coreItem34Provider.IsValidAbsolutePath(absolutePath))
		{
			yield return new ErrorMessage($"Data folder {absolutePath} does not exist!");
			yield break;
		}
		AbsolutePath absolutePath2 = ResolveAbsolutePath2(absolutePath);
		if (!_coreItem34Provider.IsValidAbsolutePath2(absolutePath2))
		{
			yield return new ErrorMessage("File does not exist: " + absolutePath2.GetText3());
			yield break;
		}
		BoosterX.Modules.Common.Utils.GameFinder.OneOf<string, ErrorMessage> oneOf = ResolveOneOf(_coreItem34Provider, absolutePath2, _systemManager2);
		if (oneOf.TryGetValueOneOf(out var errorMessage))
		{
			yield return errorMessage;
			yield break;
		}
		string value = oneOf.Compute();
		foreach (BoosterX.Modules.Common.Utils.GameFinder.OneOf<ValueRecordManager, ErrorMessage> item in ResolveOneOfString(value, absolutePath2, GetIgnoreMode()))
		{
			yield return item;
		}
	}

	internal static AbsolutePath ResolveAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.CommonApplicationDataDirectory).CreateAbsolutePathString("EA Desktop");
	}

	internal static AbsolutePath ResolveAbsolutePath2(AbsolutePath absolutePath)
	{
		return absolutePath.CreateAbsolutePathString("530c11479fe252fc5aabc24935b9776d4900eb3ba58fdc271e0d6229413ad40e").CreateAbsolutePathString("IS");
	}

	internal static BoosterX.Modules.Common.Utils.GameFinder.OneOf<string, ErrorMessage> ResolveOneOf(ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath, ISystemManager2 systemManager2)
	{
		try
		{
			using Stream stream = coreItem34Provider.ResolveStream(absolutePath);
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			byte[] bytes = CryptoHelper7.ResolveByte(systemManager2);
			byte[] @byte = CryptoHelper7.GetByte();
			return CryptoHelper7.FormatText(array, bytes, @byte);
		}
		catch (Exception exception)
		{
			return new ErrorMessage(exception, "Exception while decrypting file " + absolutePath.GetText3());
		}
	}

	internal IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<ValueRecordManager, ErrorMessage>> ResolveOneOfString(string value, AbsolutePath absolutePath, IgnoreMode ignoreMode)
	{
		try
		{
			return CreateOneOfString(value, absolutePath, ignoreMode);
		}
		catch (Exception exception)
		{
			return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<ValueRecordManager, ErrorMessage>[1]
			{
				new ErrorMessage(exception, "Exception while parsing InstallInfoFile " + absolutePath.GetText3())
			};
		}
	}

	private IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<ValueRecordManager, ErrorMessage>> CreateOneOfString(string value, AbsolutePath absolutePath, IgnoreMode ignoreMode)
	{
		InstallInfosModel installInfosModel = JsonSerializer.Deserialize<InstallInfosModel>(value, _jsonSerializerOptions);
		if ((object)installInfosModel == null)
		{
			yield return new ErrorMessage("Unable to deserialize InstallInfoFile " + absolutePath.GetText3());
			yield break;
		}
		int? num = installInfosModel.Schema?.Version;
		if (!num.HasValue)
		{
			yield return new ErrorMessage("InstallInfoFile " + absolutePath.GetText3() + " does not have a schema version!");
			yield break;
		}
		int value2 = num.Value;
		var (text, flag) = ResolveValueTuple(ignoreMode, value2, absolutePath);
		if (text != null)
		{
			yield return new ErrorMessage(text);
			if (flag)
			{
				yield break;
			}
		}
		List<BaseInstallPathModel> installInfos = installInfosModel.InstallInfos;
		if (installInfos != null && installInfos.Count != 0)
		{
			for (int i = 0; i < installInfos.Count; i++)
			{
				yield return ResolveOneOfICoreItem34Provider(_coreItem34Provider, installInfos[i], i, absolutePath);
			}
		}
		else
		{
			yield return new ErrorMessage("InstallInfoFile " + absolutePath.GetText3() + " does not have any infos!");
		}
	}

	internal static (string, bool) ResolveValueTuple(IgnoreMode ignoreMode, int count, AbsolutePath absolutePath)
	{
		if (count == 21)
		{
			return (null, false);
		}
		return ignoreMode switch
		{
			IgnoreMode.Ignore => (null, false), 
			IgnoreMode.Warn => ($"InstallInfoFile {absolutePath} has a schema version " + count.ToString(CultureInfo.InvariantCulture) + " but this library only supports schema version " + 21.ToString(CultureInfo.InvariantCulture) + ". This message is a WARNING because the consumer of this library has set SchemaPolicy to Warn", false), 
			IgnoreMode.Error => ($"InstallInfoFile {absolutePath} has a schema version " + count.ToString(CultureInfo.InvariantCulture) + " but this library only supports schema version " + 21.ToString(CultureInfo.InvariantCulture) + ". This is an ERROR because the consumer of this library has set SchemaPolicy to Error", true), 
			_ => throw new ArgumentOutOfRangeException("schemaPolicy", ignoreMode, null), 
		};
	}

	internal static BoosterX.Modules.Common.Utils.GameFinder.OneOf<ValueRecordManager, ErrorMessage> ResolveOneOfICoreItem34Provider(ICoreItem34Provider coreItem34Provider, BaseInstallPathModel baseInstallPathModel, int count2, AbsolutePath absolutePath)
	{
		string text = count2.ToString(CultureInfo.InvariantCulture);
		if (string.IsNullOrEmpty(baseInstallPathModel.SoftwareId))
		{
			return new ErrorMessage("InstallInfo #" + text + " does not have the value \"softwareId\"");
		}
		string softwareId = baseInstallPathModel.SoftwareId;
		if (string.IsNullOrEmpty(baseInstallPathModel.BaseSlug))
		{
			return new ErrorMessage("InstallInfo #" + text + " for " + softwareId + " does not have the value \"baseSlug\"");
		}
		string baseSlug = baseInstallPathModel.BaseSlug;
		if (string.IsNullOrEmpty(baseInstallPathModel.BaseInstallPath))
		{
			return new ErrorMessage("InstallInfo #" + text + " for " + softwareId + " (" + baseSlug + ") does not have the value \"baseInstallPath\"");
		}
		string baseInstallPath = baseInstallPathModel.BaseInstallPath;
		return new ValueRecordManager(ValueRecord2.Create(softwareId), baseSlug, coreItem34Provider.CreateAbsolutePath(baseInstallPath));
	}
}
