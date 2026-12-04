using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class BiosService
{
	private readonly IBios _bios;

	private readonly IBios4 _bios4;

	private readonly IBios2 _bios2;

	private readonly IBios3 _bios3;

	public BiosService(IBios bios, IBios4 bios4, IBios2 bios2, IBios3 bios3)
	{
		_bios = bios ?? throw new ArgumentNullException("provider");
		_bios4 = bios4 ?? throw new ArgumentNullException("runtime");
		_bios2 = bios2 ?? throw new ArgumentNullException("backupService");
		_bios3 = bios3 ?? throw new ArgumentNullException("profileService");
	}

	public Task<IsSupportedModel> ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{
		return _bios.ResolveIsSupportedModelAsync(cancellationToken);
	}

	public async Task<SettingsModel4> ResolveSettingsModel4Async(string value, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("BIOS export path is required.", "exportedBiosPath");
		}
		if (!File.Exists(value))
		{
			throw new FileNotFoundException("BIOS export file was not found.", value);
		}
		string value2 = await FormatTextAsync(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		SettingsModel4 settingsModel = await _bios3.ResolveSettingsModel4Async(value2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AppLogger.Info($"[BIOS] Imported BIOS export profile from {value} ({settingsModel.Settings.Count} settings).");
		return settingsModel;
	}

	public async Task<SettingsModel4> ResolveSettingsModel4AsyncString(string value, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("BIOS file path is required.", "biosFilePath");
		}
		if (!File.Exists(value))
		{
			throw new FileNotFoundException("BIOS file was not found.", value);
		}
		SettingsModel4 settingsModel = await _bios3.ResolveSettingsModel4Async(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AppLogger.Info($"[BIOS] Built BIOS profile from direct file {value} ({settingsModel.Settings.Count} settings).");
		return settingsModel;
	}

	public async Task<string> DeletePathAsync(DictionaryEntry5 dictionaryEntry5, string text, CancellationToken cancellationToken)
	{
		if (dictionaryEntry5 == null)
		{
			throw new ArgumentNullException("delta");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("Output file path is required.", "outputFilePath");
		}
		string directoryName = Path.GetDirectoryName(text);
		if (string.IsNullOrWhiteSpace(directoryName))
		{
			throw new InvalidOperationException("Unable to resolve output directory for '" + text + "'.");
		}
		Directory.CreateDirectory(directoryName);
		string text2 = await _bios3.FormatTextAsync(dictionaryEntry5, directoryName, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
		{
			await EnsureDirectoryAsync(text2, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				File.Delete(text2);
			}
			catch (Exception ex)
			{
				AppLogger.Warn("[BIOS] Failed to remove temporary import file '" + text2 + "': " + ex.Message);
			}
		}
		return text;
	}

	public async Task<ErrorMessageModel> ResolveErrorMessageModelAsync(CancellationToken cancellationToken)
	{
		FileStreamManager fileStreamManager = await _bios4.ResolveFileStreamManagerAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ErrorMessageModel result;
		try
		{
			IsSupportedModel isSupportedModel = await _bios.ResolveIsSupportedModelAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!isSupportedModel.IsSupported)
			{
				ErrorMessageModel errorMessageModel = new ErrorMessageModel();
				errorMessageModel.SetFlag(enabled: false);
				errorMessageModel.SetNotSupportedVendorMode(isSupportedModel.GetNotSupportedVendorMode());
				errorMessageModel.ErrorMessage = isSupportedModel.Reason;
				result = errorMessageModel;
			}
			else
			{
				ErrorMessageModel2 errorMessageModel2 = await _bios.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (!errorMessageModel2.GetFlag())
				{
					ErrorMessageModel errorMessageModel3 = new ErrorMessageModel();
					errorMessageModel3.SetFlag(enabled: false);
					errorMessageModel3.SetNotSupportedVendorMode(errorMessageModel2.GetNotSupportedVendorMode());
					errorMessageModel3.ErrorMessage = errorMessageModel2.ErrorMessage;
					errorMessageModel3.SetText2(errorMessageModel2.GetText2());
					errorMessageModel3.SetNullable(errorMessageModel2.GetNullable());
					result = errorMessageModel3;
				}
				else
				{
					string text = await FormatTextAsync(errorMessageModel2.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					SettingsModel4 settingsModel = await _bios3.ResolveSettingsModel4Async(text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					ErrorMessageModel errorMessageModel4 = new ErrorMessageModel();
					errorMessageModel4.SetFlag(enabled: true);
					errorMessageModel4.SetSettingsModel4(settingsModel);
					errorMessageModel4.SetText(text);
					errorMessageModel4.SetTextString(string.Empty);
					errorMessageModel4.SetText2(errorMessageModel2.GetText2());
					errorMessageModel4.SetNullable(errorMessageModel2.GetNullable());
					errorMessageModel4.SetNotSupportedVendorMode(NotSupportedVendorMode.None);
					result = errorMessageModel4;
				}
			}
		}
		finally
		{
			await _bios4.DeletePathAsync(fileStreamManager).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	public async Task<ErrorMessageModel> ResolveErrorMessageModelAsyncCancellationToken(CancellationToken cancellationToken)
	{
		IsSupportedModel isSupportedModel = await _bios.ResolveIsSupportedModelAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!isSupportedModel.IsSupported)
		{
			AppLogger.Info("[BIOS] Transient export skipped: " + isSupportedModel.Reason);
			return null;
		}
		FileStreamManager fileStreamManager = await _bios4.ResolveFileStreamManagerAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ErrorMessageModel result;
		try
		{
			ErrorMessageModel2 errorMessageModel = await _bios.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!errorMessageModel.GetFlag())
			{
				throw new InvalidOperationException(errorMessageModel.ErrorMessage);
			}
			SettingsModel4 settingsModel = ((_bios3 is BiosService5 biosService) ? (await biosService.ResolveSettingsModel4AsyncString(errorMessageModel.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : (await _bios3.ResolveSettingsModel4Async(errorMessageModel.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
			SettingsModel4 settingsModel2 = settingsModel;
			ErrorMessageModel errorMessageModel2 = new ErrorMessageModel();
			errorMessageModel2.SetFlag(enabled: true);
			errorMessageModel2.SetSettingsModel4(settingsModel2);
			errorMessageModel2.SetText(string.Empty);
			errorMessageModel2.SetTextString(string.Empty);
			errorMessageModel2.SetText2(errorMessageModel.GetText2());
			errorMessageModel2.SetNullable(errorMessageModel.GetNullable());
			errorMessageModel2.SetNotSupportedVendorMode(NotSupportedVendorMode.None);
			result = errorMessageModel2;
		}
		finally
		{
			await _bios4.DeletePathAsync(fileStreamManager).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	public async Task<ErrorMessageModel3> ResolveErrorMessageModel3Async(DictionaryEntry5 dictionaryEntry5, CancellationToken cancellationToken)
	{
		if (dictionaryEntry5 == null)
		{
			throw new ArgumentNullException("delta");
		}
		if (dictionaryEntry5.GetDictionary() == null || dictionaryEntry5.GetDictionary().Count == 0)
		{
			ErrorMessageModel3 errorMessageModel = new ErrorMessageModel3();
			errorMessageModel.SetFlag(enabled: true);
			errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.None);
			return errorMessageModel;
		}
		FileStreamManager fileStreamManager = await _bios4.ResolveFileStreamManagerAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ErrorMessageModel3 result;
		try
		{
			IsSupportedModel isSupportedModel = await _bios.ResolveIsSupportedModelAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!isSupportedModel.IsSupported)
			{
				ErrorMessageModel3 errorMessageModel2 = new ErrorMessageModel3();
				errorMessageModel2.SetFlag(enabled: false);
				errorMessageModel2.SetNotSupportedVendorMode(isSupportedModel.GetNotSupportedVendorMode());
				errorMessageModel2.ErrorMessage = isSupportedModel.Reason;
				result = errorMessageModel2;
			}
			else if (string.IsNullOrWhiteSpace(dictionaryEntry5.GetText()) || !File.Exists(dictionaryEntry5.GetText()))
			{
				ErrorMessageModel3 errorMessageModel3 = new ErrorMessageModel3();
				errorMessageModel3.SetFlag(enabled: false);
				errorMessageModel3.SetNotSupportedVendorMode(NotSupportedVendorMode.ApplyFailed);
				errorMessageModel3.ErrorMessage = "Source BIOS profile for backup was not found.";
				result = errorMessageModel3;
			}
			else
			{
				try
				{
					await _bios2.FormatTextAsync(dictionaryEntry5.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex)
				{
					AppLogger.Error("[BIOS] Failed to create BIOS backup before apply.", ex);
					ErrorMessageModel3 errorMessageModel4 = new ErrorMessageModel3();
					errorMessageModel4.SetFlag(enabled: false);
					errorMessageModel4.SetNotSupportedVendorMode(NotSupportedVendorMode.ApplyFailed);
					errorMessageModel4.ErrorMessage = "Failed to create backup before apply: " + ex.Message;
					result = errorMessageModel4;
					goto end_IL_0134;
				}
				string text = await _bios3.FormatTextAsync(dictionaryEntry5, fileStreamManager.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				await EnsureDirectoryAsync(text, ParsedProfileDebugHelper.GetText3(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				IBios bios = _bios;
				ActionManager2 actionManager = new ActionManager2();
				actionManager.SetText(text);
				actionManager.SetFileStreamManager(fileStreamManager);
				actionManager.SetFlag(enabled: true);
				ErrorMessageModel3 errorMessageModel5 = await bios.ResolveErrorMessageModel3Async(actionManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (!errorMessageModel5.GetFlag())
				{
					result = errorMessageModel5;
				}
				else
				{
					ErrorMessageModel2 errorMessageModel6 = await _bios.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					errorMessageModel5.SetText3(errorMessageModel6.GetFlag() ? errorMessageModel6.GetText() : string.Empty);
					if (errorMessageModel6.GetFlag())
					{
						await EnsureDirectoryAsync(errorMessageModel6.GetText(), ParsedProfileDebugHelper.GetText4(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						errorMessageModel5.SetText3(ParsedProfileDebugHelper.GetText4());
					}
					if (!errorMessageModel6.GetFlag())
					{
						errorMessageModel5.SetFlag(enabled: false);
						errorMessageModel5.SetNotSupportedVendorMode(NotSupportedVendorMode.ValidationMismatch);
						errorMessageModel5.ErrorMessage = errorMessageModel6.ErrorMessage;
						AppLogger.Warn("[BIOS] BIOS apply finished but validation export failed.");
					}
					result = errorMessageModel5;
				}
			}
			end_IL_0134:;
		}
		finally
		{
			await _bios4.DeletePathAsync(fileStreamManager).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	public async Task<ErrorMessageModel4> CopyFileAsync(string value, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value) || !File.Exists(value))
		{
			ErrorMessageModel4 errorMessageModel = new ErrorMessageModel4();
			errorMessageModel.SetFlag(enabled: false);
			errorMessageModel.SetText(value ?? string.Empty);
			errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.RestoreFailed);
			errorMessageModel.ErrorMessage = "Backup file not found.";
			return errorMessageModel;
		}
		FileStreamManager fileStreamManager = await _bios4.ResolveFileStreamManagerAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ErrorMessageModel4 result;
		try
		{
			string text = Path.Combine(fileStreamManager.GetText(), Path.GetFileName(value));
			File.Copy(value, text, overwrite: true);
			IBios bios = _bios;
			ActionManager2 actionManager = new ActionManager2();
			actionManager.SetText(text);
			actionManager.SetFileStreamManager(fileStreamManager);
			actionManager.SetFlag(enabled: false);
			ErrorMessageModel4 errorMessageModel2 = await bios.ResolveErrorMessageModel4Async(actionManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (errorMessageModel2.GetFlag())
			{
				errorMessageModel2.SetText(value);
			}
			result = errorMessageModel2;
		}
		finally
		{
			await _bios4.DeletePathAsync(fileStreamManager).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	public async Task<ErrorMessageModel3> ResolveErrorMessageModel3AsyncString(string value, string text, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("BIOS key is required.", "biosKey");
		}
		FileStreamManager fileStreamManager = await _bios4.ResolveFileStreamManagerAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ErrorMessageModel3 result;
		try
		{
			ErrorMessageModel2 errorMessageModel = await _bios.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!errorMessageModel.GetFlag())
			{
				ErrorMessageModel3 errorMessageModel2 = new ErrorMessageModel3();
				errorMessageModel2.SetFlag(enabled: false);
				errorMessageModel2.SetNotSupportedVendorMode(errorMessageModel.GetNotSupportedVendorMode());
				errorMessageModel2.ErrorMessage = errorMessageModel.ErrorMessage;
				errorMessageModel2.SetText4(errorMessageModel.GetText2());
				result = errorMessageModel2;
			}
			else
			{
				await _bios2.FormatTextAsync(errorMessageModel.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				DictionaryEntry5 dictionaryEntry = new DictionaryEntry5();
				dictionaryEntry.SetText(errorMessageModel.GetText());
				dictionaryEntry.SetDictionary(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { [value] = text });
				DictionaryEntry5 dictionaryEntry2 = dictionaryEntry;
				string text2 = await _bios3.FormatTextAsync(dictionaryEntry2, fileStreamManager.GetText(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				await EnsureDirectoryAsync(text2, ParsedProfileDebugHelper.GetText3(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				IBios bios = _bios;
				ActionManager2 actionManager = new ActionManager2();
				actionManager.SetText(text2);
				actionManager.SetFileStreamManager(fileStreamManager);
				actionManager.SetFlag(enabled: false);
				result = await bios.ResolveErrorMessageModel3Async(actionManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		finally
		{
			await _bios4.DeletePathAsync(fileStreamManager).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	public Task<IReadOnlyList<BackupPathModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		return _bios2.ResolveReadOnlyListAsync(cancellationToken);
	}

	private async Task<string> FormatTextAsync(string value, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value) || !File.Exists(value))
		{
			throw new FileNotFoundException("BIOS export file not found for caching.", value);
		}
		string text = await EnsureDirectoryAsync(value, ParsedProfileDebugHelper.GetText2(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AppLogger.Info("[BIOS] Stored BIOS export cache at " + text);
		return text;
	}

	private static async Task<string> EnsureDirectoryAsync(string value, string text, CancellationToken cancellationToken)
	{
		if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
		{
			ParsedProfileDebugHelper.EnsureDirectory();
			string directoryName = Path.GetDirectoryName(text);
			if (!string.IsNullOrWhiteSpace(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			await Task.Run(delegate
			{
				cancellationToken.ThrowIfCancellationRequested();
				File.Copy(value, text, overwrite: true);
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return text;
		}
		throw new FileNotFoundException("Source file for BIOS cache copy was not found.", value);
	}
}
