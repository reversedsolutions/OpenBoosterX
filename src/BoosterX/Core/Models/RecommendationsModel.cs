using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX;

namespace BoosterX.Core;

internal sealed class RecommendationsModel : ObservableViewModelBase
{
	private bool _hasProblem;

	public ObservableCollection<GameReadyXService> Recommendations { get; } = new ObservableCollection<GameReadyXService>();


	public bool HasProblem
	{
		get
		{
			return _hasProblem;
		}
		private set
		{
			SetProperty(ref _hasProblem, value, "HasProblem", null, new string[2] { "AttentionVisibility", "AllGoodVisibility" });
		}
	}

	public Visibility AttentionVisibility
	{
		get
		{
			if (!HasProblem)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility AllGoodVisibility
	{
		get
		{
			if (!HasProblem)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public async Task ResetStateAsync()
	{
		IReadOnlyList<IdModel2> readOnlyList = await Task.Run(() => GameReadyXHelper.GetIdModel2());
		Recommendations.Clear();
		foreach (IdModel2 item in readOnlyList)
		{
			Recommendations.Add(new GameReadyXService(item, ResetStateAsync));
		}
		HasProblem = readOnlyList.Any((IdModel2 idModel24) => idModel24.Validate());
	}
}
