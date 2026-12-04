using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules;

namespace BoosterX.Core;

internal sealed class ListHandler
{
	public static List<string> List = new List<string>();

	public static async Task<string> FormatTextAsync(string value)
	{
		string text = value.ToLower();
		IEnumerable<string> source = BoosterXService.List14.Where((string value6) => Regex.IsMatch(text, "(^|\\s)" + value6, RegexOptions.IgnoreCase));
		if (source.Count() == 0)
		{
			return string.Empty;
		}
		if (List.Count == 0)
		{
			await GetListAsync();
		}
		List<string> list = new List<string>();
		foreach (string text2 in List)
		{
			if (source.Where((string value2) => Regex.IsMatch(text2, "(^|\\s)" + value2, RegexOptions.IgnoreCase)).Count() > 0)
			{
				list.Add(text2);
			}
		}
		List<string> list2 = list.Distinct().ToList();
		if (list2.Count == 0)
		{
			return string.Empty;
		}
		string text3 = string.Join(" | ", list2);
		if (text3.Length > 2000)
		{
			text3 = text3.Substring(0, 2000);
		}
		return text3;
	}

	public static async Task<List<string>> GetListAsync()
	{
		if (List.Count() > 0)
		{
			return List;
		}
		foreach (NameBModel item in await TweaksResourceLoader.UpdateUiAsync(typeof(TelemetryPage), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("Privacy") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item.GetText2() + " * " + item.Description);
		}
		foreach (NameBModel item2 in await TweaksResourceLoader.UpdateUiAsync(typeof(PlaceboPage), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("Depreciated") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item2.GetText2() + " * " + item2.Description);
		}
		foreach (NameBModel item3 in await TweaksResourceLoader.UpdateUiAsync(typeof(SecurityPage), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("Security") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item3.GetText2() + " * " + item3.Description);
		}
		foreach (NameBModel item4 in await TweaksResourceLoader.UpdateUiAsync(typeof(RegistryTweaksPage), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("registrytweaksexp") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item4.GetText2() + " * " + item4.Description);
		}
		foreach (NameBModel item5 in await TweaksResourceLoader.UpdateUiAsync(typeof(BasicSettings), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("settingsexp") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item5.GetText2() + " * " + item5.Description);
		}
		foreach (NameBModel item6 in await TweaksResourceLoader.UpdateUiAsync(typeof(PowerSettings), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("powermgmtexp") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item6.GetText2() + " * " + item6.Description);
		}
		foreach (NameBModel item7 in await TweaksResourceLoader.UpdateUiAsync(typeof(TasksPage), flag: false))
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("Tasks") + "\" (" + LocalizationService.GetString("Vkladka2") + "): " + item7.GetText2() + " * " + item7.Description);
		}
		List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("powermgmtexp") + "\" " + LocalizationService.GetString("PowerAddition"));
		List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("uwpappsexp") + "\" " + LocalizationService.GetString("DebloadAddition"));
		BoosterXService.List13.ForEach(delegate(string value11)
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("servicesexp") + "\" (" + LocalizationService.GetString("Vkladka3") + "): " + LocalizationService.GetString(value11) + " * " + LocalizationService.GetString(value11 + "Desc"));
		});
		List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("uwpappsexp") + "\" " + LocalizationService.GetString("ServisesAdditon"));
		AnimationOpacityModelHandler.ResolvePathDetailsModel(enabled: false).ToList().ForEach(delegate(PathDetailsModel pathDetailsMod12)
		{
			List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("cleanupexp") + "\" (" + LocalizationService.GetString("Vkladka3") + "): " + pathDetailsMod12.Name + " * " + pathDetailsMod12.Description);
		});
		List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("affinityexp") + "\" " + LocalizationService.GetString("InterruptAddition"));
		List.Add(LocalizationService.GetString("Vkladka") + " \"" + LocalizationService.GetString("autorunsexp") + "\" " + LocalizationService.GetString("AutorunsAddition"));
		return List;
	}
}
