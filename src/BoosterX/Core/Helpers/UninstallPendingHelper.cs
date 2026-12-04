using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BoosterX.Core;

internal static class UninstallPendingHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public Func<bool> Factory;
	}

	internal static List<ChangeModel> CreateChangeModel(IEnumerable<EnableModel> items, string text)
	{
		return items.Select((EnableModel enableModel2) => new ChangeModel
		{
			Change = enableModel2,
			Outcome = FailedMode.Skipped,
			Error = text,
			RetryOffered = true
		}).ToList();
	}

	internal static List<EnableModel> ResolveEnableModel(IEnumerable<EnableModel> items)
	{
		List<EnableModel> list = new List<EnableModel>();
		foreach (IGrouping<string, EnableModel> item in items.GroupBy((EnableModel enableModel17) => enableModel17.PackageName + "\0" + enableModel17.Name, StringComparer.OrdinalIgnoreCase))
		{
			EnableModel enableModel32 = item.First();
			RunAction(enableModel32.Name);
			if (enableModel32.PackageName != null)
			{
				RunAction(enableModel32.PackageName);
			}
			if (!item.Any((EnableModel enableModel31) => enableModel31.Enable != enableModel32.Enable))
			{
				list.Add(enableModel32);
				continue;
			}
			throw new InvalidOperationException("Conflicting feature targets: " + enableModel32.Name);
		}
		return list;
	}

	internal static FailedMode ResolveFailedMode(bool enabled, string text)
	{
		if (text == (enabled ? "InstallPending" : "UninstallPending"))
		{
			return FailedMode.Pending;
		}
		bool flag;
		if (enabled)
		{
			flag = text == "Installed";
		}
		else
		{
			bool flag2;
			switch (text)
			{
			default:
				flag2 = false;
				break;
			case "Staged":
			case "Removed":
			case "NotPresent":
				flag2 = true;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			return FailedMode.Applied;
		}
		return FailedMode.Failed;
	}

	internal static string FormatText(IReadOnlyList<EnableModel> items)
	{
		if (items.Count == 0)
		{
			throw new ArgumentException("Empty feature batch.");
		}
		ResolveEnableModel(items);
		EnableModel enableModel30 = items[0];
		if (items.Any((EnableModel enableModel29) => enableModel29.Enable != enableModel30.Enable || !string.Equals(enableModel29.PackageName, enableModel30.PackageName, StringComparison.OrdinalIgnoreCase)))
		{
			throw new ArgumentException("A batch must have one package and direction.");
		}
		return string.Join(";", items.Select((EnableModel enableModel18) => enableModel18.Name));
	}

	internal static List<ChangeModel> ResolveChangeModel(IEnumerable<EnableModel> items, Func<string, IReadOnlyDictionary<string, string>> selector, Action<bool> callback, Func<IReadOnlyList<EnableModel>, int> selector2, Action<IReadOnlyList<ChangeModel>> callback2, Action<IReadOnlyList<EnableModel>> callback3, Func<bool> selector3)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.Factory = selector3;
		List<ChangeModel> list = ResolveEnableModel(items).Select((EnableModel enableModel19) => new ChangeModel
		{
			Change = enableModel19
		}).ToList();
		if (list.Count == 0)
		{
			return list;
		}
		callback2(list);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (!IsValidLocalClosure(ref localClosure))
			{
				callback(obj: false);
			}
			bool flag = false;
			foreach (IGrouping<string, ChangeModel> item in list.GroupBy((ChangeModel changeModel20) => changeModel20.Change.PackageName, StringComparer.OrdinalIgnoreCase))
			{
				if (IsValidLocalClosure(ref localClosure))
				{
					break;
				}
				IReadOnlyDictionary<string, string> readOnlyDictionary = selector(item.Key);
				hashSet.Add(item.Key);
				foreach (ChangeModel item2 in item)
				{
					readOnlyDictionary.TryGetValue(item2.Change.Name, out var value);
					item2.State = value;
					item2.Outcome = ResolveFailedMode(item2.Change.Enable, value);
				}
				bool[] array = new bool[2] { false, true };
				foreach (bool isEnabled in array)
				{
					if (IsValidLocalClosure(ref localClosure))
					{
						break;
					}
					List<ChangeModel> source = item.Where((ChangeModel changeModel4) => changeModel4.Change.Enable == isEnabled && !changeModel4.Accepted).ToList();
					foreach (ChangeModel item3 in source.Where((ChangeModel changeModel21) => changeModel21.State == null || changeModel21.State.EndsWith("Pending", StringComparison.Ordinal)))
					{
						item3.Error = ((item3.State == null) ? "Feature not found in package." : "Reboot required before changing target.");
					}
					foreach (ChangeModel item4 in source.Where((ChangeModel changeModel5) => !isEnabled && changeModel5.Change.Name.Equals("NetFx4-AdvSrvs", StringComparison.OrdinalIgnoreCase)))
					{
						item4.Error = "Disabling the application's .NET Framework component is blocked.";
					}
					source = source.Where((ChangeModel changeModel22) => changeModel22.Error == null).ToList();
					if (source.Count == 0)
					{
						continue;
					}
					if (isEnabled && !flag && source.Any(delegate(ChangeModel changeModel23)
					{
						string state = changeModel23.State;
						return (state == "Removed" || state == "NotPresent") ? true : false;
					}))
					{
						callback(obj: true);
						flag = true;
					}
					foreach (List<ChangeModel> item5 in CreateList(source))
					{
						if (IsValidLocalClosure(ref localClosure))
						{
							break;
						}
						List<EnableModel> list2 = item5.Select((ChangeModel changeModel24) => changeModel24.Change).ToList();
						callback3?.Invoke(list2);
						int num = selector2(list2);
						readOnlyDictionary = selector(item.Key);
						foreach (ChangeModel item6 in item5)
						{
							readOnlyDictionary.TryGetValue(item6.Change.Name, out var value2);
							item6.State = value2;
							item6.ExitCode = num;
							item6.Outcome = ResolveFailedMode(item6.Change.Enable, value2);
							if (!item6.Accepted)
							{
								item6.Error = string.Format("DISM exit={0}; target state not confirmed; state={1}.", num, value2 ?? "missing");
							}
						}
						callback2(list);
					}
				}
			}
			foreach (IGrouping<string, ChangeModel> item7 in list.GroupBy((ChangeModel changeModel25) => changeModel25.Change.PackageName, StringComparer.OrdinalIgnoreCase))
			{
				if (!hashSet.Contains(item7.Key))
				{
					continue;
				}
				IReadOnlyDictionary<string, string> readOnlyDictionary2 = selector(item7.Key);
				foreach (ChangeModel item8 in item7)
				{
					readOnlyDictionary2.TryGetValue(item8.Change.Name, out var value3);
					item8.State = value3;
					item8.Outcome = ResolveFailedMode(item8.Change.Enable, value3);
					if (!item8.Accepted)
					{
						ChangeModel changeModel27 = item8;
						if (changeModel27.Error == null)
						{
							changeModel27.Error = "Final feature state does not match the requested target.";
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			foreach (ChangeModel item9 in list)
			{
				item9.Outcome = FailedMode.Failed;
				ChangeModel changeModel27 = item9;
				if (changeModel27.Error == null)
				{
					changeModel27.Error = ex.Message;
				}
			}
		}
		if (IsValidLocalClosure(ref localClosure))
		{
			foreach (ChangeModel item10 in list.Where((ChangeModel changeModel26) => !changeModel26.Accepted))
			{
				item10.Outcome = FailedMode.Skipped;
				item10.Error = "FeaturesSkippedTimeout";
				item10.RetryOffered = true;
			}
		}
		callback2(list);
		return list;
	}

	private static IEnumerable<List<ChangeModel>> CreateList(List<ChangeModel> items)
	{
		List<ChangeModel> list = new List<ChangeModel>();
		int num = 1024;
		foreach (ChangeModel item in items)
		{
			int num2 = item.Change.Name.Length + 20;
			if (num + num2 > 24000 && list.Count > 0)
			{
				yield return list;
				list = new List<ChangeModel>();
				num = 1024;
			}
			list.Add(item);
			num += num2;
		}
		if (list.Count > 0)
		{
			yield return list;
		}
	}

	private static void RunAction(string value)
	{
		if (string.IsNullOrWhiteSpace(value) || value.Length > 1024 || value.Any(delegate(char ch27)
		{
			bool flag;
			if (!(flag = char.IsLetterOrDigit(ch27)))
			{
				bool flag2;
				switch (ch27)
				{
				default:
					flag2 = false;
					break;
				case '-':
				case '.':
				case '_':
				case '~':
					flag2 = true;
					break;
				}
				flag = flag2;
			}
			return !flag;
		}))
		{
			throw new ArgumentException("Invalid DISM feature or package name.");
		}
	}

	internal static bool IsValidLocalClosure(ref LocalClosure localClosure)
	{
		return localClosure.Factory?.Invoke() ?? false;
	}
}
