using System;
using System.IO;
using System.Runtime.CompilerServices;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class MarkerService2 : IMarker
{
	private readonly string _name;

	private readonly string _name2;

	internal MarkerService2(string value = null, string text = null)
	{
		string path = Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner");
		_name = value ?? Path.Combine(path, "co-firstwrite.marker.json");
		_name2 = text ?? Path.Combine(path, "co-firstwrite-evidence.jsonl");
	}

	[SpecialName]
	public string GetText()
	{
		return _name;
	}

	string IMarker.GetText()
	{

		return this.GetText();
	}

	public VersionModel12 GetVersionModel12()
	{
		return AmdJournalHelper.ReadFile<VersionModel12>(_name, 1, flag2: false);
	}

	VersionModel12 IMarker.GetVersionModel12()
	{

		return this.GetVersionModel12();
	}

	public void EnsureDirectory(VersionModel12 versionModel12)
	{
		if (versionModel12 == null)
		{
			throw new ArgumentNullException("marker");
		}
		Directory.CreateDirectory(Path.GetDirectoryName(_name));
		AmdJournalHelper.DeletePath(_name, JsonConvert.FormatText13(versionModel12, (JsonSerializerResult3)1), null);
	}

	void IMarker.EnsureDirectory(VersionModel12 versionModel12)
	{

		this.EnsureDirectory(versionModel12);
	}

	public void EnsureDirectory2(object value)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_name2));
		CleanupResources(_name2, JsonConvert.SerializeObject2(value) + Environment.NewLine, FileMode.Append);
	}

	void IMarker.EnsureDirectory2(object value)
	{

		this.EnsureDirectory2(value);
	}

	public void DeletePath()
	{
		File.Delete(_name);
	}

	void IMarker.DeletePath()
	{

		this.DeletePath();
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
