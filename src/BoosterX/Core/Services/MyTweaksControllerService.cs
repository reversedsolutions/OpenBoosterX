using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class MyTweaksControllerService
{
	private static TweaksModel _tweaksModel = new TweaksModel();

	public static TweaksModel ResolveTweaksModel(bool enabled)
	{
		if (enabled)
		{
			_tweaksModel.ReadFileAsync().ApplyTask(flag: false);
		}
		return _tweaksModel;
	}

	internal static Task UpdateAsync()
	{
		return _tweaksModel.ReadFileAsync();
	}

	public static async Task<string> FormatTextAsync(IsEditableDto isEditableDto)
	{
		_ = isEditableDto.Id;
		var target = new { isEditableDto.Id };
		if ((await BoosterXApiClient.SendHttpRequestAsync("TweaksCheck", target)).Success)
		{
			return LocalizationService.GetString("TweakAlreadyExists");
		}
		isEditableDto.Id = Guid.NewGuid();
		var anon = new
		{
			Key = AppSettings.Stored.Key,
			Id = isEditableDto.Id,
			Json = JsonConvert.SerializeObject2(isEditableDto)
		};
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("TweaksAdd", anon);
		if (!successModel.Success)
		{
			return LocalizationService.GetString(successModel.Message);
		}
		FileUtilsService.RunSynchronized(Path.Combine(DisabledDevicesService.Text14, anon.Id.ToString()), PinCryptoService.Encrypt(anon.Json), null);
		ResolveTweaksModel(enabled: true);
		return LocalizationService.GetString("success");
	}

	public static async Task<string> DeletePathAsync(IsEditableDto isEditableDto)
	{
		var target = new { isEditableDto.Id };
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("TweaksDelete", target);
		try
		{
			File.Delete(Path.Combine(DisabledDevicesService.Text14, isEditableDto.Id.ToString()));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[MyTweaksController] Failed to delete custom tweak file from disk", exception);
		}
		ResolveTweaksModel(enabled: true);
		if (!successModel.Success)
		{
			return LocalizationService.GetString(successModel.Message);
		}
		return LocalizationService.GetString("success");
	}

	public static async Task<string> FormatTextAsyncIsEditableDto(IsEditableDto isEditableDto)
	{
		_ = isEditableDto.Id;
		if (!(isEditableDto.Id == Guid.Empty))
		{
			var anon = new
			{
				Id = isEditableDto.Id,
				Json = JsonConvert.SerializeObject2(isEditableDto)
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("TweaksUpdate", anon);
			if (!successModel.Success)
			{
				return LocalizationService.GetString(successModel.Message);
			}
			FileUtilsService.CleanupResourcesString(Path.Combine(DisabledDevicesService.Text14, anon.Id.ToString()), PinCryptoService.Encrypt(anon.Json), null);
			ResolveTweaksModel(enabled: true);
			return LocalizationService.GetString("success");
		}
		return await FormatTextAsync(isEditableDto);
	}

	internal static void RunAction()
	{
		_tweaksModel.RunAction2();
	}

	internal static void RunAction2()
	{
		_tweaksModel.RunAction3();
	}

	internal static List<string> GetString()
	{
		List<string> list = new List<string>();
		foreach (NameBModel tweak in _tweaksModel.Tweaks)
		{
			list.Add(tweak.GetText2());
		}
		return list;
	}
}
