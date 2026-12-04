using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules;

namespace BoosterX.Core;

internal sealed class FontCacheService
{
	internal sealed class SubEntry
	{
		public int Count;

		public int Count2;
	}

	private static readonly IReadOnlyList<string> _list = new string[34]
	{
		"FontCache", "WpnService", "TrkWks", "RmSvc", "Spooler", "NcbService", "Beep", "tcpipreg", "Fax", "XboxNetApiSvc",
		"IKEEXT", "PolicyAgent", "lmhosts", "iphlpsvc", "WinHttpAutoProxySvc", "LanmanServer", "CDPSvc", "DPS", "WdiServiceHost", "MSDTC",
		"upnphost", "SSDPSRV", "wmiApSrv", "GpuEnergyDrv", "ShellHWDetection", "SharedAccess", "PcaSvc", "WPDBusEnum", "DusmSvc", "BFE",
		"mpssvc", "TokenBroker", "VSS", "Themes"
	};

	public static Task<OptimizationLevelModel> CreateOptimizationLevelModelAsync()
	{
		return Task.Run((Func<Task<OptimizationLevelModel>>)GetOptimizationLevelModelAsync);
	}

	private static async Task<OptimizationLevelModel> GetOptimizationLevelModelAsync()
	{
		using (AppLogger.LogErrorString("Analysis.Preliminary"))
		{
			OptimizationLevelModel optimizationLevelModel = new OptimizationLevelModel();
			Task<double> doubleAsync = BackEndService.GetDoubleAsync();
			Task<List<JsonTweakModel>> task = TweaksResourceLoader.ResolveListAsync(enabled: false);
			CoreController40 coreController2;
			using (AppLogger.LogErrorString("Analysis.Bottleneck"))
			{
				CoreController11 coreController = new CoreController11();
				coreController.SetText(FastHWUtilsService.ReadRegistryValue());
				coreController.SetTextString(FastHWUtilsService.ReadRegistryValue2());
				coreController.SetText2(FastHWUtilsService.QueryWmi2());
				coreController2 = CoreController11Handler.ResolveCoreController40(coreController);
			}
			if (coreController2 == null)
			{
				optimizationLevelModel.SetFlag(enabled: true);
			}
			else
			{
				optimizationLevelModel.SetNumber(coreController2.GetNumber());
				optimizationLevelModel.SetText(coreController2.GetText());
				optimizationLevelModel.SetNumberInt32(coreController2.GetNumber2());
				optimizationLevelModel.SetTextString(coreController2.GetText2());
				optimizationLevelModel.SetText2(coreController2.GetText3());
			}
			await Task.WhenAll(doubleAsync, task).ConfigureAwait(continueOnCapturedContext: false);
			List<JsonTweakModel> items = await task.ConfigureAwait(continueOnCapturedContext: false);
			double num = await doubleAsync.ConfigureAwait(continueOnCapturedContext: false);
			optimizationLevelModel.OptimizationLevel = (int)num;
			optimizationLevelModel.SetText3((coreController2 == null) ? LocalizationService.GetString("CanNotBeCalculated") : BoosterXCanNotCalculateBnHelper.FormatText(coreController2));
			optimizationLevelModel.SetNumber2(CalculateValueCoreController40(coreController2, num));
			optimizationLevelModel.BoostEstimateComment = FormatText(coreController2, optimizationLevelModel.GetNumber3(), num);
			optimizationLevelModel.PrivacyPercent = CalculateValueJsonTweakModel(items);
			OptimizationLevelModel optimizationLevelModel2 = optimizationLevelModel;
			optimizationLevelModel2.FutureProofPercent = await ResolveInt32Async(items).ConfigureAwait(continueOnCapturedContext: false);
			optimizationLevelModel.SetNumber3(CalculateValue(items));
			return optimizationLevelModel;
		}
	}

	private static int CalculateValue(IReadOnlyList<JsonTweakModel> items)
	{
		using (AppLogger.LogErrorString("Analysis.RamEstimate"))
		{
			int num = items.Sum((JsonTweakModel jsonTweakModel7) => jsonTweakModel7.CalculateValue2());
			int num2 = _list.Count((string value8) => TweakCheckerService.ReadRegistryValue12(value8) == "DEFAULT");
			return num + num2 * 2;
		}
	}

	private static async Task<int> ResolveInt32Async(IReadOnlyList<JsonTweakModel> items)
	{
		SubEntry subEntry2 = new SubEntry();
		using (AppLogger.LogErrorString("Analysis.FutureProof"))
		{
			subEntry2.Count = 0;
			subEntry2.Count2 = 0;
			foreach (JsonTweakModel item in items)
			{
				if (item.ContainsItem3() && !item.Validate() && item.Validate2())
				{
					subEntry2.Count++;
					if (item.FormatText(enabled: false) == "BEST")
					{
						subEntry2.Count2++;
					}
				}
			}
			using (List<AutoRunsControllerService.TypeItem>.Enumerator enumerator2 = (await AutoRunsControllerService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false)).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					SubEntry subEntry = subEntry2;
					AutoRunsControllerService.TypeItem typeItem = enumerator2.Current;
					bool isEnabled = false;
					if (string.IsNullOrEmpty(typeItem.Name))
					{
						continue;
					}
					BoosterXService.List7.ForEach(delegate(string value11)
					{
						if (typeItem.Name.ToLower().Contains(value11))
						{
							isEnabled = true;
						}
					});
					if (isEnabled)
					{
						continue;
					}
					BoosterXService.List6.ForEach(delegate(string value4)
					{
						if (typeItem.Name.ToLower().Contains(value4))
						{
							subEntry.Count += 2;
							if (typeItem.Status.GetValueOrDefault())
							{
								subEntry.Count2 += 2;
							}
						}
					});
				}
			}
			if (subEntry2.Count == 0)
			{
				return 0;
			}
			return (int)Math.Round((double)subEntry2.Count2 / (double)subEntry2.Count * 100.0);
		}
	}

	private static int CalculateValueJsonTweakModel(IReadOnlyList<JsonTweakModel> items)
	{
		using (AppLogger.LogErrorString("Analysis.Privacy"))
		{
			IEnumerable<JsonTweakModel> enumerable = items.Where((JsonTweakModel jsonTweakModel9) => jsonTweakModel9.GetType() == typeof(TelemetryPage));
			int num = 0;
			int num2 = 0;
			foreach (JsonTweakModel item in enumerable)
			{
				if (!item.Validate() && item.Validate2())
				{
					num++;
					if (item.FormatText(enabled: false) == "BEST")
					{
						num2++;
					}
				}
			}
			if (num == 0)
			{
				return 0;
			}
			return (int)Math.Round((double)num2 / (double)num * 100.0);
		}
	}

	private static string FormatText(CoreController40 coreController40, int count, double amount2)
	{
		if (coreController40 == null)
		{
			return LocalizationService.GetString("CanNotBeCalculated");
		}
		if (amount2 >= 90.0)
		{
			return LocalizationService.GetString("BoostFullyOptimized2");
		}
		if (count <= 5)
		{
			return LocalizationService.GetString("BoostProbVeryUnlikely2");
		}
		if (count <= 15)
		{
			return LocalizationService.GetString("BoostProbUnlikely2");
		}
		if (count <= 30)
		{
			return LocalizationService.GetString("BoostProbPossible2");
		}
		if (count <= 50)
		{
			return LocalizationService.GetString("BoostProbLikely2");
		}
		if (count <= 80)
		{
			return LocalizationService.GetString("BoostProbVeryLikely2");
		}
		return LocalizationService.GetString("BoostProbAlmostCertain2");
	}

	private static int CalculateValueCoreController40(CoreController40 coreController40, double amount)
	{
		if (coreController40 == null)
		{
			return 0;
		}
		if (!(amount < 0.0) && !(amount >= 100.0) && coreController40.GetNumber2() <= 0)
		{
			int num = coreController40.GetNumber();
			if (num == 0)
			{
				num = 1;
			}
			double num2 = ((num < 1) ? 0.05 : ((num >= 15) ? 1.0 : (0.05 + (double)(num - 1) * (19.0 / 280.0))));
			double num3 = ((amount < 30.0) ? 1.0 : ((!(amount > 90.0)) ? ((90.0 - amount) / 60.0) : 0.0));
			double val = num2 * num3 * 100.0;
			val = Math.Max(0.0, Math.Min(100.0, val));
			return (int)val;
		}
		return 0;
	}
}
