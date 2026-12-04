using System;
using System.IO;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class CoRuntimeSessionService
{
	private readonly string _name;

	internal CoRuntimeSessionService(string value = null)
	{
		_name = value ?? Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "co-runtime-session.json");
	}

	internal BoosterX.Core.ReasonModel6<SessionIdModel> ReadFile()
	{
		string value;
		try
		{
			value = File.ReadAllText(_name);
		}
		catch (Exception ex) when (((ex is FileNotFoundException || ex is DirectoryNotFoundException) ? 1 : 0) != 0)
		{
			BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel = new BoosterX.Core.ReasonModel6<SessionIdModel>();
			reasonModel.Status = CurrentMode.Current;
			reasonModel.SetNumber(1);
			reasonModel.Reason = "JournalMissing";
			return reasonModel;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel2 = new BoosterX.Core.ReasonModel6<SessionIdModel>();
			reasonModel2.Status = CurrentMode.Corrupt;
			reasonModel2.SetNumber(1);
			reasonModel2.Reason = "JournalReadFailed:" + ex2.GetType().Name;
			return reasonModel2;
		}
		return ReasonModel6Helper2.CreateReasonModel6(value);
	}

	internal SessionIdModel GetSessionIdModel()
	{
		BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel = ReadFile();
		if (!reasonModel.Validate())
		{
			return null;
		}
		return reasonModel.Value;
	}

	internal void ApplySessionIdModel(SessionIdModel sessionIdModel)
	{
		if (sessionIdModel == null)
		{
			throw new ArgumentNullException("state");
		}
		if (sessionIdModel.Version != 1)
		{
			throw new BoosterXException2(_name, CurrentMode.SchemaUnknown, "RefusingToWriteLegacySchemaVersion");
		}
		BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel = ReadFile();
		if (!reasonModel.Validate())
		{
			throw new BoosterXException2(_name, reasonModel.Status, reasonModel.Reason);
		}
		AmdJournalHelper.DeletePath(_name, JsonConvert.FormatText13(sessionIdModel, (JsonSerializerResult3)1), null);
	}

	internal string GetText()
	{
		return _name + ".evidence.jsonl";
	}

	internal void EnsureDirectory(object value)
	{
		string directoryName = Path.GetDirectoryName(GetText());
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		FileStream fileStream = new FileStream(GetText(), System.IO.FileMode.Append, FileAccess.Write, FileShare.Read);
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
		EnsureDirectory(value);
		DeletePath();
	}

	internal void DeletePath()
	{
		File.Delete(_name);
	}
}
