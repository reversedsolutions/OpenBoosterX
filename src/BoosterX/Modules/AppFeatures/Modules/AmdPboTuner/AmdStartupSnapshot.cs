using System;
using System.IO;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdStartupSnapshot
{
	private readonly string _text;

	internal AmdStartupSnapshot(string value = null)
	{
		_text = value ?? new StartupProfileService().GetText2();
	}

	internal string GetText()
	{
		return _text;
	}

	internal void ApplyVersionModel20(VersionModel20 versionModel20)
	{
		if (versionModel20 == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		HashModel value = new HashModel
		{
			Hash = CryptoHelper2.BuildText(versionModel20),
			Snapshot = versionModel20
		};
		AmdJournalHelper.DeletePath(_text, JsonConvert.FormatText13(value, (JsonSerializerResult3)1), null);
	}

	internal VersionModelManager3 ReadFile()
	{
		if (!File.Exists(_text))
		{
			return CreateVersionModelManager3("AmdPboProductStartupNotOptedIn");
		}
		try
		{
			HashModel hashModel = JsonConvert.DeserializeObject<HashModel>(File.ReadAllText(_text));
			if (hashModel?.Snapshot == null)
			{
				return CreateVersionModelManager3("AmdPboProductStartupSnapshotUnreadable");
			}
			if (hashModel.Snapshot.Version == 1 && string.Equals(hashModel.Snapshot.PolicyVersion, "startup-apply-v1", StringComparison.Ordinal))
			{
				if (!string.Equals(hashModel.Hash, CryptoHelper2.BuildText(hashModel.Snapshot), StringComparison.Ordinal))
				{
					return CreateVersionModelManager3("AmdPboProductStartupSnapshotTampered");
				}
				if (!hashModel.Snapshot.ExplicitUserOptIn)
				{
					return CreateVersionModelManager3("AmdPboProductStartupNotOptedIn");
				}
				VersionModelManager3 versionModelManager = new VersionModelManager3();
				versionModelManager.SetFlag(enabled: true);
				versionModelManager.SetVersionModel20(hashModel.Snapshot);
				return versionModelManager;
			}
			return CreateVersionModelManager3("AmdPboProductStartupSnapshotVersionUnsupported");
		}
		catch (Exception)
		{
			return CreateVersionModelManager3("AmdPboProductStartupSnapshotUnreadable");
		}
	}

	internal void DeletePath()
	{
		if (File.Exists(_text))
		{
			File.Delete(_text);
		}
	}

	private static VersionModelManager3 CreateVersionModelManager3(string value)
	{
		VersionModelManager3 versionModelManager = new VersionModelManager3();
		versionModelManager.SetText(value);
		return versionModelManager;
	}
}
