using System;
using System.Globalization;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class SubmissionIdModel : ObservableViewModelBase
{
	private bool _isActive;

	private readonly Func<string, string> _score;

	private readonly SubmissionIdDto _submissionIdDto;

	public string SubmissionId => GetSubmissionIdDto().SubmissionId;

	public string RunId => GetSubmissionIdDto().RunId;

	public string Score => PcBenchmarkWarningBatterySaverHelper.FormatText(GetSubmissionIdDto().Score, _score);

	public string Hardware => string.Join(" • ", GetSubmissionIdDto().Cpu, GetSubmissionIdDto().Gpu);

	public string Date => GetSubmissionIdDto().PublishedUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		internal set
		{
			SetProperty(ref _isActive, value, "IsActive", null, new string[1] { "Status" });
		}
	}

	public string Status
	{
		get
		{
			if (!IsActive)
			{
				return _score("PcBenchmarkPublicationInactive");
			}
			return _score("PcBenchmarkPublicationActive");
		}
	}

	internal SubmissionIdModel(SubmissionIdDto submissionIdDto, Func<string, string> selector)
	{
		_submissionIdDto = submissionIdDto ?? throw new ArgumentNullException("item");
		_score = selector ?? throw new ArgumentNullException("text");
		_isActive = submissionIdDto.IsActive;
	}

	internal SubmissionIdDto GetSubmissionIdDto()
	{
		return _submissionIdDto;
	}
}
