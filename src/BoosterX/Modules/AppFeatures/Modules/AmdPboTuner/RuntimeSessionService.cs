using System;
using System.IO;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class RuntimeSessionService
{
	private readonly string _text;

	private readonly Action<string> _callback;

	internal RuntimeSessionService(string value = null, Action<string> callback = null)
	{
		_text = value ?? Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "runtime-session.json");
		_callback = callback;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text + ".evidence.jsonl";
	}

	internal IDisposable EnsureDirectory()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_text));
		return new FileStream(_text + ".apply.lock", System.IO.FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
	}

	internal VersionModel9 GetVersionModel9()
	{
		BoosterX.Core.ReasonModel6<VersionModel9> reasonModel = ReadFile();
		if (!reasonModel.Validate())
		{
			return null;
		}
		return reasonModel.Value;
	}

	internal RuntimeSessionResult GetRuntimeSessionResult()
	{
		BoosterX.Core.ReasonModel6<VersionModel9> reasonModel = ReadFile();
		if (!reasonModel.Validate())
		{
			return (RuntimeSessionResult)1;
		}
		VersionModel9 value = reasonModel.Value;
		if (value == null)
		{
			return (RuntimeSessionResult)0;
		}
		if (!value.ResumeRequired && value.PendingValues != null && value.PendingValues.Count <= 0)
		{
			if (value.LastResult == "Applied")
			{
				return (RuntimeSessionResult)2;
			}
			if (!(value.LastResult == "FailedBeforeDispatch") && !(value.LastResult == "Cancelled"))
			{
				return (RuntimeSessionResult)1;
			}
			return (RuntimeSessionResult)3;
		}
		return (RuntimeSessionResult)1;
	}

	internal BoosterX.Core.ReasonModel6<VersionModel9> ReadFile()
	{
		string value;
		try
		{
			value = File.ReadAllText(_text);
		}
		catch (Exception ex) when (((ex is FileNotFoundException || ex is DirectoryNotFoundException) ? 1 : 0) != 0)
		{
			BoosterX.Core.ReasonModel6<VersionModel9> reasonModel = new BoosterX.Core.ReasonModel6<VersionModel9>();
			reasonModel.Status = CurrentMode.Current;
			reasonModel.SetNumber(2);
			reasonModel.Reason = "JournalMissing";
			return reasonModel;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			BoosterX.Core.ReasonModel6<VersionModel9> reasonModel2 = new BoosterX.Core.ReasonModel6<VersionModel9>();
			reasonModel2.Status = CurrentMode.Corrupt;
			reasonModel2.SetNumber(2);
			reasonModel2.Reason = "JournalReadFailed:" + ex2.GetType().Name;
			return reasonModel2;
		}
		return LastAcceptedValuesHelper.CreateReasonModel6(value);
	}

	internal void EnsureDirectoryVersionModel9(VersionModel9 versionModel9)
	{
		if (versionModel9 == null)
		{
			throw new ArgumentNullException("state");
		}
		if (versionModel9.Version != 2)
		{
			throw new BoosterXException2(_text, CurrentMode.SchemaUnknown, "RefusingToWriteLegacySchemaVersion");
		}
		BoosterX.Core.ReasonModel6<VersionModel9> reasonModel = ReadFile();
		if (!reasonModel.Validate())
		{
			throw new BoosterXException2(_text, reasonModel.Status, reasonModel.Reason);
		}
		string directoryName = Path.GetDirectoryName(_text);
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = ((versionModel9.LastResult == "Pending") ? "Pending" : "Result");
		_callback?.Invoke(text + "BeforeSerialization");
		string text2 = JsonConvert.FormatText13(versionModel9, (JsonSerializerResult3)1);
		_callback?.Invoke(text + "Serialized");
		AmdJournalHelper.DeletePath(_text, text2, delegate(string value2)
		{
			_callback?.Invoke(text + value2);
		});
	}

	internal void EnsureDirectory2(object value)
	{
		string directoryName = Path.GetDirectoryName(GetText2());
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		FileStream fileStream = new FileStream(GetText2(), System.IO.FileMode.Append, FileAccess.Write, FileShare.Read);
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

	internal void RunAction(object value)
	{
		EnsureDirectory2(value);
		DeletePath();
	}

	internal void DeletePath()
	{
		File.Delete(_text);
	}
}
