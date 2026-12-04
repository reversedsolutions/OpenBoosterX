using System;
using System.IO;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class SessionService
{
	private readonly string _text;

	private readonly string _text2;

	internal SessionService(string value = null, string text = null)
	{
		string path = Path.Combine(DisabledDevicesService.Text9, "AmdAutoCo");
		_text = value ?? Path.Combine(path, "session.json");
		_text2 = text ?? Path.Combine(path, "evidence.jsonl");
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal VerifiedComputationFailuModel GetVerifiedComputationFailuModel()
	{
		return AmdJournalHelper.ReadFile<VerifiedComputationFailuModel>(_text, 10, flag2: false);
	}

	internal void ApplyVerifiedComputationFailuModel(VerifiedComputationFailuModel input)
	{
		AmdJournalHelper.DeletePath(_text, JsonConvert.FormatText13(input, (JsonSerializerResult3)1), null);
	}

	internal void EnsureDirectory(object value)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_text2));
		FileStream fileStream = new FileStream(_text2, FileMode.Append, FileAccess.Write, FileShare.Read);
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			try
			{
				streamWriter.WriteLine(JsonConvert.SerializeObject2(value));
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

	internal void DeletePath()
	{
		File.Delete(_text);
	}
}
