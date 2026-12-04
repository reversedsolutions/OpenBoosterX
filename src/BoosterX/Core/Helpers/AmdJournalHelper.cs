using System;
using System.IO;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class AmdJournalHelper
{
	internal static T ReadFile<T>(string value, int count, bool flag2) where T : class
	{
		string value2;
		try
		{
			value2 = File.ReadAllText(value);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			return null;
		}
		BoosterX.Core.ReasonModel6<T> reasonModel = ReasonModel6Helper.ResolveReasonModel6(value2, count, (JObject jObject3) => jObject3.Compute3<T>(), Path.GetFileName(value));
		if (reasonModel.Validate() && ((!reasonModel.GetInt32().HasValue && !flag2) || reasonModel.GetInt32() < 1))
		{
			throw new BoosterXException2(value, CurrentMode.SchemaUnknown, "ExplicitSchemaVersionRequired");
		}
		if (!reasonModel.Validate() || reasonModel.Value == null)
		{
			throw new BoosterXException2(value, reasonModel.Status, reasonModel.Reason);
		}
		return reasonModel.Value;
	}

	internal static void DeletePath(string value, string text, Action<string> callback)
	{
		string directoryName = Path.GetDirectoryName(value);
		if (string.IsNullOrWhiteSpace(directoryName))
		{
			throw new ArgumentException("A storage path with a directory is required.", "value");
		}
		Directory.CreateDirectory(directoryName);
		string text2 = value + "." + Guid.NewGuid().ToString("N") + ".tmp";
		callback?.Invoke("BeforeTempWrite");
		FileStream fileStream = new FileStream(text2, System.IO.FileMode.CreateNew, FileAccess.Write, FileShare.None);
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
		callback?.Invoke("TempFlushed");
		callback?.Invoke("BeforePublish");
		if (File.Exists(value))
		{
			string text3 = value + "." + Guid.NewGuid().ToString("N") + ".bak";
			File.Replace(text2, value, text3, ignoreMetadataErrors: true);
			try
			{
				File.Delete(text3);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[AmdJournal] committed backup cleanup failed", ex);
			}
		}
		else
		{
			File.Move(text2, value);
		}
		callback?.Invoke("Published");
	}
}
