using System;
using System.IO;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class ActiveSessionService
{
	private readonly string _text;

	private readonly string _name;

	private readonly bool _flag;

	private static readonly ActiveSessionService _activeSessionService = new ActiveSessionService(null, null, flag2: false);

	internal ActiveSessionService(string value = null, string text = null, bool flag2 = true)
	{
		string path = Path.Combine(DisabledDevicesService.Text9, "AmdCpuStability");
		_text = value ?? Path.Combine(path, "active-session.json");
		_name = text ?? Path.Combine(path, "evidence.jsonl");
		_flag = flag2;
	}

	internal static ActiveSessionService GetInstance()
	{
		return _activeSessionService;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal string GetText()
	{
		return _text;
	}

	internal VersionModel8 GetVersionModel8()
	{
		if (!_flag)
		{
			return null;
		}
		return AmdJournalHelper.ReadFile<VersionModel8>(_text, 1, flag2: true);
	}

	internal void ApplyVersionModel8(VersionModel8 versionModel8)
	{
		if (_flag)
		{
			if (versionModel8 == null || !versionModel8.Active)
			{
				throw new ArgumentException("An active stability journal entry is required.", "entry");
			}
			if (File.Exists(_text))
			{
				throw new InvalidOperationException("An unfinished stability session already exists.");
			}
			CopyFile(_text, JsonConvert.FormatText13(versionModel8, (JsonSerializerResult3)1));
		}
	}

	internal void ApplyWorkloadPerformanceModel(WorkloadPerformanceModel workloadPerformanceModel)
	{
		if (_flag)
		{
			if (workloadPerformanceModel == null)
			{
				throw new ArgumentNullException("result");
			}
			EnsureDirectory(new
			{
				CompletedUtc = workloadPerformanceModel.FinishedUtc,
				SessionId = workloadPerformanceModel.SessionId,
				Status = workloadPerformanceModel.Status.ToString(),
				WorkloadStage = workloadPerformanceModel.WorkloadStage,
				FirstFailingStage = workloadPerformanceModel.FirstFailingStage,
				CalculationBlocksCompleted = workloadPerformanceModel.CalculationBlocksCompleted,
				CalculationErrorCount = workloadPerformanceModel.CalculationErrorCount,
				TransitionCount = workloadPerformanceModel.TransitionCount,
				LoadPhaseCount = workloadPerformanceModel.LoadPhaseCount,
				IdlePhaseCount = workloadPerformanceModel.IdlePhaseCount,
				ProfileSessionId = workloadPerformanceModel.ProfileSessionId,
				ValidationProfile = workloadPerformanceModel.ValidationProfile,
				ValidationEnvironment = workloadPerformanceModel.ValidationEnvironment,
				ValidationScope = workloadPerformanceModel.ValidationScope,
				AppliedCurveOptimizer = workloadPerformanceModel.AppliedCurveOptimizer,
				Telemetry = workloadPerformanceModel.Telemetry,
				WheaEventCount = workloadPerformanceModel.WheaEvents.Count,
				TargetCoreEvidence = workloadPerformanceModel.TargetCoreEvidence,
				TargetedLogicalProcessors = workloadPerformanceModel.TargetedLogicalProcessors,
				HardwareWrites = 0
			});
			DeletePath();
		}
	}

	internal void ApplyCoresModel2(CoresModel2 coresModel2)
	{
		if (_flag)
		{
			if (coresModel2 == null)
			{
				throw new ArgumentNullException("result");
			}
			EnsureDirectory(new
			{
				EvidenceType = "StockBaselineValidation",
				CompletedUtc = coresModel2.GetDateTime2(),
				SessionId = coresModel2.GetGuid(),
				Profile = coresModel2.GetText(),
				ValidationEnvironment = coresModel2.GetText2(),
				ValidationScope = coresModel2.GetText3(),
				Status = coresModel2.Status.ToString(),
				AppliedCurveOptimizer = coresModel2.GetNullable(),
				HistoricalProcessorWheaCount = coresModel2.GetNumber(),
				EnvironmentEvidence = coresModel2.GetValidationEnvironmentModel(),
				Cores = coresModel2.Cores,
				WheaObservations = coresModel2.GetReadOnlyList(),
				HardwareWrites = 0
			});
		}
	}

	internal void ApplyRecoveredUtcModel(RecoveredUtcModel recoveredUtcModel)
	{
		if (_flag)
		{
			EnsureDirectory(recoveredUtcModel);
		}
	}

	internal void DeletePath()
	{
		if (_flag)
		{
			File.Delete(_text);
		}
	}

	private void EnsureDirectory(object value)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_name));
		FileStream fileStream = new FileStream(_name, FileMode.Append, FileAccess.Write, FileShare.Read);
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			try
			{
				streamWriter.Write(JsonConvert.SerializeObject2(value));
				streamWriter.Write(Environment.NewLine);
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

	private static void CopyFile(string value, string text)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(value));
		string text2 = value + ".tmp";
		FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.None);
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
		if (File.Exists(value))
		{
			File.Replace(text2, value, null);
		}
		else
		{
			File.Move(text2, value);
		}
	}
}
