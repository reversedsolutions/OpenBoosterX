using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX;

internal sealed class IdModel : IdModel5
{
	public string Id => "gamereadyx";

	public IEnumerable<TitleModel11> Check(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		return GameReadyXHelper.GetChecksModel().Checks.Where((IdModel2 idModel23) => idModel23.GetFlag3() && idModel23.Validate2()).Select(ResolveTitleModel11).ToArray();
	}

	IEnumerable<TitleModel11> IdModel5.Check(CancellationToken cancellationToken)
	{

		return this.Check(cancellationToken);
	}

	private static TitleModel11 ResolveTitleModel11(IdModel2 idModel2)
	{
		return new TitleModel11(idModel2.Id, CoreUtility18.UpdateUi(idModel2.GetText4()), CoreUtility18.FormatText(idModel2.GetCoreItem37()), ResolveMaterialIconKind(idModel2.Id), CoreUtility18.UpdateUi(idModel2.GetText5()), idModel2.GetFunc() ?? new Func<Task>(UpdateAsync), idModel2.GetFunc() != null);
	}

	private static MaterialIconKind ResolveMaterialIconKind(string value)
	{
		return value switch
		{
			"mpo" => MaterialIconKind.Monitor,
			"power-throttling" => MaterialIconKind.Leaf,
			"bam-disabled" => MaterialIconKind.Leaf,
			"monitor" => MaterialIconKind.Monitor,
			"pagefile" => MaterialIconKind.Harddisk,
			_ => MaterialIconKind.AlertCircleOutline,
		};
	}

	private static Task UpdateAsync()
	{
		AppSettings.Stored.SetLastOpenedApp("GameReadyX");
		InternetTestService.RunAction3();
		NavigationService.GetInstance().Navigate<SAPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		return Task.CompletedTask;
	}
}
