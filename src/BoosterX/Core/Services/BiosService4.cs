using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class BiosService4 : IBios2
{
	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(15.0);

	private readonly string _name;

	private readonly object _syncRoot = new object();

	private IReadOnlyList<BackupPathModel> _list;

	private DateTime _timestamp;

	public BiosService4(string value = null)
	{
		ParsedProfileDebugHelper.EnsureDirectory();
		_name = value ?? ParsedProfileDebugHelper.GetString5();
	}

	public async Task<string> FormatTextAsync(string value, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Export path is required.", "exportedBiosPath");
		}
		if (!File.Exists(value))
		{
			throw new FileNotFoundException("Export file for backup not found.", value);
		}
		Directory.CreateDirectory(_name);
		DateTime timestamp = DateTime.UtcNow;
		string text2 = Path.Combine(_name, $"bios_{timestamp:yyyyMMdd_HHmmss}.txt");
		string text3 = text2 + ".meta.json";
		await Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			File.Copy(value, text2, overwrite: true);
			string contents = JsonConvert.FormatText13(new BackupPathModel
			{
				BackupPath = text2,
				MetadataPath = text3,
				SourceExportPath = value,
				CreatedUtc = timestamp
			}, (JsonSerializerResult3)1);
			File.WriteAllText(text3, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AppLogger.Info("[BIOS] Created BIOS backup " + text2);
		RunAction();
		return text2;
	}

	Task<string> IBios2.FormatTextAsync(string value, CancellationToken cancellationToken)
	{

		return this.FormatTextAsync(value, cancellationToken);
	}

	public async Task<IReadOnlyList<BackupPathModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		if (!Directory.Exists(_name))
		{
			return Array.Empty<BackupPathModel>();
		}
		if (TryGetValue(out var items))
		{
			return items;
		}
		IReadOnlyList<BackupPathModel> items2 = await Task.Run((Func<IReadOnlyList<BackupPathModel>>)delegate
		{
			List<BackupPathModel> list = new List<BackupPathModel>();
			string[] files = Directory.GetFiles(_name, "*.meta.json", SearchOption.TopDirectoryOnly);
			foreach (string text in files)
			{
				cancellationToken.ThrowIfCancellationRequested();
				try
				{
					BackupPathModel backupPathModel = JsonConvert.DeserializeObject<BackupPathModel>(File.ReadAllText(text, Encoding.UTF8));
					if (backupPathModel != null)
					{
						if (string.IsNullOrWhiteSpace(backupPathModel.MetadataPath))
						{
							backupPathModel.MetadataPath = text;
						}
						list.Add(backupPathModel);
					}
				}
				catch (Exception ex)
				{
					AppLogger.Warn("[BIOS] Failed to parse BIOS backup metadata " + text + ": " + ex.Message);
				}
			}
			return list.OrderByDescending((BackupPathModel backupPathMode5) => backupPathMode5.CreatedUtc).ToList();
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ApplyBackupPathModel(items2);
		return ResolveBackupPathModel(items2);
	}

	Task<IReadOnlyList<BackupPathModel>> IBios2.ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(cancellationToken);
	}

	private bool TryGetValue(out IReadOnlyList<BackupPathModel> items)
	{
		lock (_syncRoot)
		{
			if (_list != null && DateTime.UtcNow - _timestamp <= _duration)
			{
				items = ResolveBackupPathModel(_list);
				return true;
			}
		}
		items = Array.Empty<BackupPathModel>();
		return false;
	}

	private void ApplyBackupPathModel(IReadOnlyList<BackupPathModel> items)
	{
		lock (_syncRoot)
		{
			_list = ResolveBackupPathModel(items);
			_timestamp = DateTime.UtcNow;
		}
	}

	private void RunAction()
	{
		lock (_syncRoot)
		{
			_list = null;
			_timestamp = default(DateTime);
		}
	}

	private static IReadOnlyList<BackupPathModel> ResolveBackupPathModel(IReadOnlyList<BackupPathModel> items)
	{
		if (items != null && items.Count != 0)
		{
			return items.Select((BackupPathModel backupPathMode6) => new BackupPathModel
			{
				BackupPath = backupPathMode6.BackupPath,
				MetadataPath = backupPathMode6.MetadataPath,
				SourceExportPath = backupPathMode6.SourceExportPath,
				CreatedUtc = backupPathMode6.CreatedUtc
			}).ToList();
		}
		return Array.Empty<BackupPathModel>();
	}
}
