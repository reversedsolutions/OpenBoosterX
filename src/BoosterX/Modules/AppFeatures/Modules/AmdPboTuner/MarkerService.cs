using System;
using System.IO;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal class MarkerService
{
	private readonly string _text;

	private readonly string _name;

	internal MarkerService(string value = null, string text = null)
	{
		string path = Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner");
		_text = value ?? Path.Combine(path, "phase3.marker.json");
		_name = text ?? Path.Combine(path, "phase3-evidence.jsonl");
	}

	internal string GetText()
	{
		return _text;
	}

	internal VersionModel2 GetVersionModel2()
	{
		return AmdJournalHelper.ReadFile<VersionModel2>(_text, 3, flag2: false);
	}

	internal virtual void EnsureDirectory(VersionModel2 versionModel2)
	{
		if (versionModel2 == null)
		{
			throw new ArgumentNullException("marker");
		}
		Directory.CreateDirectory(Path.GetDirectoryName(_text));
		AmdJournalHelper.DeletePath(_text, JsonConvert.FormatText13(versionModel2, (JsonSerializerResult3)1), null);
	}

	internal void EnsureDirectory2(object value)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_name));
		CleanupResources(_name, JsonConvert.SerializeObject2(value) + Environment.NewLine, FileMode.Append);
	}

	internal void DeletePath()
	{
		File.Delete(_text);
	}

	private static void CleanupResources(string value, string text, FileMode fileMode)
	{
		FileStream fileStream = new FileStream(value, fileMode, FileAccess.Write, FileShare.Read);
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			try
			{
				streamWriter.Write(text);
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)streamWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}
}
