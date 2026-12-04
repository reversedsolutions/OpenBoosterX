using System.IO;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class MarkerHelper
{
	internal static MarkerService2 CreateMarkerService2()
	{
		string path = Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner");
		return new MarkerService2(Path.Combine(path, "co-allcore-firstwrite.marker.json"), Path.Combine(path, "co-allcore-firstwrite-evidence.jsonl"));
	}
}
