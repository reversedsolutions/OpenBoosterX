using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class BiosService6
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly CoreItem25 _coreItem25;

	private readonly BiosService _biosService;

	public BiosService6(BiosService biosService = null, CoreItem25 coreItem25 = null)
	{
		_coreItem25 = coreItem25 ?? new CoreItem25();
		_biosService = biosService ?? BiosServiceHelper.CreateBiosService();
	}

	public IReadOnlyList<DisplayNameModel13> GetDisplayNameModel13()
	{
		try
		{
			return (_coreItem25.Compute<List<DisplayNameModel13>>("BoosterX.Resources.Data.Json.BiosSafeTweaks.json") ?? new List<DisplayNameModel13>()).Where((DisplayNameModel13 displayNameMod5) => displayNameMod5 != null && displayNameMod5.Enabled && string.Equals(displayNameMod5.Vendor, "AMI", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to load BIOS safe tweaks allowlist: " + ex.Message);
			return Array.Empty<DisplayNameModel13>();
		}
	}

	public DisplayNameModel13 ResolveDisplayNameModel13(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		return GetDisplayNameModel13().FirstOrDefault((DisplayNameModel13 displayNameMod7) => string.Equals(displayNameMod7.Id, value, StringComparison.OrdinalIgnoreCase));
	}

	public bool TryGetValue(IdModel idModel, out string text)
	{
		text = string.Empty;
		if (idModel == null)
		{
			text = "Request is null.";
			return false;
		}
		DisplayNameModel13 displayNameModel = ResolveDisplayNameModel13(idModel.Id);
		if (displayNameModel == null)
		{
			text = "Allowlist setting '" + idModel.Id + "' not found.";
			return false;
		}
		if (!string.Equals(displayNameModel.BiosKey, idModel.GetText(), StringComparison.OrdinalIgnoreCase))
		{
			text = "Setting key mismatch for '" + idModel.Id + "'.";
			return false;
		}
		if (!IsValidDisplayNameModel13(displayNameModel, idModel.GetText2()))
		{
			text = "Value '" + idModel.GetText2() + "' is not allowed for '" + idModel.Id + "'.";
			return false;
		}
		return true;
	}

	internal static bool IsValidDisplayNameModel13(DisplayNameModel13 displayNameModel13, string text)
	{
		if (displayNameModel13 != null && !string.IsNullOrWhiteSpace(text))
		{
			return displayNameModel13.AllowedValues.Any((string value2) => string.Equals(value2, text, StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	public async Task<ErrorMessageModel3> RunSynchronizedAsync(IdModel idModel, CancellationToken cancellationToken)
	{
		if (!TryGetValue(idModel, out var text))
		{
			ErrorMessageModel3 errorMessageModel = new ErrorMessageModel3();
			errorMessageModel.SetFlag(enabled: false);
			errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.ImportBuildFailed);
			errorMessageModel.ErrorMessage = text;
			return errorMessageModel;
		}
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await _biosService.ResolveErrorMessageModel3AsyncString(idModel.GetText(), idModel.GetText2(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_semaphore.Release();
		}
	}
}
