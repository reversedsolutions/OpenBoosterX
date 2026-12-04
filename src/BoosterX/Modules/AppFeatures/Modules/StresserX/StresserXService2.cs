using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Modules.AppFeatures.Modules.StresserX;

internal sealed class StresserXService2
{
	private readonly BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService2 _stresserXService2;

	private readonly Func<DevelopmentUnsignedService> _selector;

	private readonly Func<bool> _factory2;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly string _name;

	private int _count;

	internal StresserXService2(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService2 stresserXService2 = null, Func<DevelopmentUnsignedService> selector = null, Func<bool> selector2 = null, ExceptionHandler exceptionHandler = null, string text4 = null)
	{
		_stresserXService2 = stresserXService2 ?? new BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService2();
		_selector = selector;
		_factory2 = selector2 ?? ((Func<bool>)(() => true));
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		_name = text4;
	}

	internal DevelopmentUnsignedService GetDevelopmentUnsignedService()
	{
		DevelopmentUnsignedService developmentUnsignedService = ((_selector != null) ? _selector() : _stresserXService2.GetDevelopmentUnsignedService());
		if (developmentUnsignedService != null && developmentUnsignedService.Validate() && !string.Equals(developmentUnsignedService.GetKernelSet(), "ks3", StringComparison.Ordinal))
		{
			DevelopmentUnsignedService developmentUnsignedService2 = new DevelopmentUnsignedService();
			developmentUnsignedService2.SetAvailableMode2(AvailableMode2.ContractMismatch);
			developmentUnsignedService2.SetText("StresserX kernel-set mismatch: expected ks3, packaged " + (developmentUnsignedService.GetKernelSet() ?? "unknown") + ". Import a matching signed worker.");
			developmentUnsignedService2.SetTextString(developmentUnsignedService.GetText());
			developmentUnsignedService2.SetText2(developmentUnsignedService.GetText2());
			developmentUnsignedService2.SetText3(developmentUnsignedService.GetSha256());
			developmentUnsignedService2.SetText4(developmentUnsignedService.GetText3());
			developmentUnsignedService2.SetText5(developmentUnsignedService.GetKernelSet());
			developmentUnsignedService2.SetText6(developmentUnsignedService.GetText4());
			developmentUnsignedService2.SetText7(developmentUnsignedService.GetText5());
			developmentUnsignedService2.SetText8(developmentUnsignedService.GetText6());
			return developmentUnsignedService2;
		}
		return developmentUnsignedService;
	}

	internal CancellationTokenSourceManager ResolveCancellationTokenSourceManager(IReadOnlyList<GroupModel> items, TimeSpanManager timeSpanManager, CancellationToken cancellationToken)
	{
		if (timeSpanManager == null)
		{
			throw new ArgumentNullException("policy");
		}
		DevelopmentUnsignedService developmentUnsignedService = GetDevelopmentUnsignedService();
		if (!developmentUnsignedService.Validate())
		{
			_exceptionHandler.RunActionString("[StresserX] the native backend is unavailable: " + developmentUnsignedService.GetPayload() + "; reason=" + developmentUnsignedService.GetReason(), null);
			throw new CustomBoosterXException2("The native StresserX backend is unavailable (" + developmentUnsignedService.GetPayload() + "): " + developmentUnsignedService.GetReason());
		}
		CoreController31 coreController31 = timeSpanManager.GetCoreController31() ?? TimeSpanHelper.ResolveCoreController31(timeSpanManager.GetIntegerMode(), _factory2());
		string text = BuildText(developmentUnsignedService, coreController31, items, timeSpanManager);
		_exceptionHandler.RunAction("[StresserX] launching stage=" + timeSpanManager.GetText() + "; workload=" + timeSpanManager.GetIntegerMode().ToString() + "; kernel=" + coreController31.GetText() + "; isa=" + coreController31.GetText2() + "; mode=" + coreController31.GetText3() + "; duration_ms=" + timeSpanManager.GetTimeSpan().TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture) + "; targets=" + items.Count.ToString(CultureInfo.InvariantCulture) + "; payload=" + developmentUnsignedService.GetPayload() + "; worker_version=" + developmentUnsignedService.GetText3() + "; kernel_set=" + developmentUnsignedService.GetKernelSet() + "; sha256=" + developmentUnsignedService.GetSha256() + "; path=" + developmentUnsignedService.GetText() + "; workload_signature=" + text);
		BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService stresserXService;
		try
		{
			DevelopmentUnsignedService developmentUnsignedService2 = developmentUnsignedService;
			IReadOnlyList<GroupModel> items2 = items;
			IntegerMode integerMode = timeSpanManager.GetIntegerMode();
			TimeSpanManager timeSpanManager2 = timeSpanManager;
			bool flag = _factory2();
			ExceptionHandler exceptionHandler = _exceptionHandler;
			string name = _name;
			stresserXService = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService.Create(developmentUnsignedService2, items2, integerMode, timeSpanManager2, cancellationToken, flag, exceptionHandler, null, null, name);
		}
		catch (BoosterXException ex)
		{
			_exceptionHandler.RunActionString("[StresserX] stage could not start: " + ex.GetType().Name + ": " + ex.Message, ex);
			throw;
		}
		catch (Exception ex2)
		{
			_exceptionHandler.RunActionString("[StresserX] unexpected failure while starting the worker: " + ex2.GetType().FullName + ": " + ex2.Message, ex2);
			throw new CustomBoosterXException6("Starting the StresserX worker failed unexpectedly: " + ex2.GetType().FullName + ": " + ex2.Message, ex2);
		}
		try
		{
			return new CancellationTokenSourceManager(stresserXService.CalculateValue(), () => stresserXService.Validate(), delegate(TimeSpan timeout6)
			{
				bool result;
				try
				{
					result = stresserXService.CancelOperation(timeout6);
				}
				finally
				{
					stresserXService.Dispose();
				}
				_exceptionHandler.RunAction("[StresserX] stage released kernel=" + coreController31.GetText() + "; terminal_status=" + (stresserXService.GetText() ?? "-") + "; worker_reason=" + (stresserXService.GetText3() ?? "-") + "; failure_category=" + (stresserXService.GetText2() ?? "-") + "; verified=" + stresserXService.CalculateValue2() + "; attempted=" + stresserXService.CalculateValue3() + "; errors=" + stresserXService.CalculateValue4() + "; clean_exit=" + result);
				return result;
			}, () => ResolveException(stresserXService), () => stresserXService.CalculateValue2(), () => stresserXService.CalculateValue4(), () => stresserXService.GetWorkerIndexModel(), () => stresserXService.CalculateValue5(), () => stresserXService.CalculateValue6(), () => stresserXService.CalculateValue7(), () => stresserXService.GetText() == "Passed" && stresserXService.GetException() == null, () => ResolveStageModel2(developmentUnsignedService, coreController31, items, timeSpanManager, stresserXService.GetJObject()), () => stresserXService.GetGroupModel());
		}
		catch (Exception ex3)
		{
			_exceptionHandler.RunActionString("[StresserX] unexpected failure while binding the workload session: " + ex3.GetType().FullName + ": " + ex3.Message, ex3);
			try
			{
				stresserXService.Dispose();
			}
			catch (Exception)
			{
			}
			throw;
		}
	}

	private Exception ResolveException(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService stresserXService)
	{
		Exception exception = stresserXService.GetException();
		if (exception != null && Interlocked.Exchange(ref _count, 1) == 0)
		{
			_exceptionHandler.RunActionString("[StresserX] worker reported a failure: " + exception.GetType().FullName + ": " + exception.Message, exception);
		}
		return exception;
	}

	internal static string BuildText(DevelopmentUnsignedService developmentUnsignedService, CoreController31 coreController31, IReadOnlyList<GroupModel> items, TimeSpanManager timeSpanManager)
	{
		StringBuilder stringBuilder = new StringBuilder("worker=");
		stringBuilder.Append(developmentUnsignedService.GetText3() ?? "unknown");
		stringBuilder.Append(";kernel_set=").Append(developmentUnsignedService.GetKernelSet() ?? "ks3");
		stringBuilder.Append(";plan=").Append("plan6-cache-aware-coverage");
		stringBuilder.Append(";protocol=").Append(1);
		stringBuilder.Append(";kernel=").Append(coreController31.GetKernel());
		stringBuilder.Append(";payload=").Append(developmentUnsignedService.GetPayload());
		stringBuilder.Append(";sha256=").Append(developmentUnsignedService.GetSha256());
		if (timeSpanManager != null)
		{
			stringBuilder.Append(";seed=").Append((uint)timeSpanManager.GetSeed());
			stringBuilder.Append(";duration_ms=").Append(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService.CalculateValueTimeSpan(timeSpanManager.GetTimeSpan(), timeSpanManager.GetNullable3()));
			stringBuilder.Append(";budget=").Append(5000000000L);
			stringBuilder.Append(";working_set_kib=").Append(timeSpanManager.GetWorkingSetKib());
			stringBuilder.Append(";affinity=").Append(timeSpanManager.GetFlag() ? "scheduler_group" : "pinned");
			stringBuilder.Append(";burst_ticks=").Append(timeSpanManager.GetTimeSpan4().Ticks);
			stringBuilder.Append(";idle_load_ticks=").Append(timeSpanManager.GetTimeSpan5().Ticks);
			stringBuilder.Append(";idle_pause_ticks=").Append(timeSpanManager.GetTimeSpan6().Ticks);
		}
		stringBuilder.Append(";targets=");
		for (int i = 0; i < items.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(items[i].Label);
		}
		return stringBuilder.ToString();
	}

	internal static StageModel2 ResolveStageModel2(DevelopmentUnsignedService developmentUnsignedService, CoreController31 coreController31, IReadOnlyList<GroupModel> items, TimeSpanManager timeSpanManager, JObject jObject)
	{
		if (jObject != null && !string.IsNullOrWhiteSpace(developmentUnsignedService.GetText3()) && !string.IsNullOrWhiteSpace(developmentUnsignedService.GetKernelSet()) && !string.IsNullOrWhiteSpace(developmentUnsignedService.GetSha256()) && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService.FormatTextJObject(jObject, items, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService.CalculateValueTimeSpan(timeSpanManager.GetTimeSpan(), timeSpanManager.GetNullable3())) == null && ((int?)jObject["v"]).GetValueOrDefault() == 1 && !((string)jObject["kernel"] != coreController31.GetText()) && !((string)jObject["isa"] != coreController31.GetText2()) && !((string)jObject["mode"] != coreController31.GetText3()) && !((string)jObject["kernel_set"] != developmentUnsignedService.GetKernelSet()) && (long?)jObject["seed"] == (uint)timeSpanManager.GetSeed() && (long?)jObject["working_set_kib"] == timeSpanManager.GetWorkingSetKib() && ((long?)jObject["budget_blocks"]).GetValueOrDefault() == 5000000000L)
		{
			ParentModel parentModel19 = jObject["targets"];
			JArray jArray = parentModel19 as JArray;
			if (jArray != null && jArray.Count == items.Count && !items.Any((GroupModel groupModel20) => jArray.Count((ParentModel parentModel18) => (int?)parentModel18["processor_group"] == groupModel20.Group && (int?)parentModel18["logical_processor"] == groupModel20.Index) != 1))
			{
				return new StageModel2
				{
					Stage = timeSpanManager.GetText(),
					Continuous = (coreController31.GetText3() == "continuous"),
					WorkloadSignature = BuildText(developmentUnsignedService, coreController31, items, timeSpanManager),
					VerifiedBlocks = (long)jObject["total_verified"],
					ElapsedMilliseconds = (long)jObject["elapsed_ms"]
				};
			}
		}
		return null;
	}
}
