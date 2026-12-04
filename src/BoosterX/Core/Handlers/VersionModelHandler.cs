using System;
using System.IO;
using System.Threading;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class VersionModelHandler
{
	private sealed class DisposableScope : IDisposable
	{
		private readonly FileStream _fileStream;

		private int _count;

		internal DisposableScope(FileStream fileStream)
		{
			_fileStream = fileStream;
		}

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _count, 1) != 0)
			{
				return;
			}
			try
			{
				_fileStream.Dispose();
			}
			catch (IOException)
			{
			}
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}
	}

	private readonly string _text;

	private readonly string _name;

	internal VersionModelHandler(string value = null)
	{
		_text = value ?? new StartupProfileService().GetText3();
		_name = _text + ".lock";
	}

	internal string GetText()
	{
		return _text;
	}

	internal VersionModel10 GetVersionModel10()
	{
		return AmdJournalHelper.ReadFile<VersionModel10>(_text, 1, flag2: false);
	}

	internal void ApplyVersionModel10(VersionModel10 versionModel10)
	{
		if (versionModel10 == null)
		{
			throw new ArgumentNullException("entry");
		}
		AmdJournalHelper.DeletePath(_text, JsonConvert.FormatText13(versionModel10, (JsonSerializerResult3)1), null);
	}

	internal void DeletePath()
	{
		if (File.Exists(_text))
		{
			File.Delete(_text);
		}
	}

	internal IDisposable EnsureDirectory()
	{
		string directoryName = Path.GetDirectoryName(_text);
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		try
		{
			return new DisposableScope(new FileStream(_name, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None));
		}
		catch (IOException)
		{
			return null;
		}
	}
}
