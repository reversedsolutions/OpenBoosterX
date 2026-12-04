using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal static class ExeNameModelHelper
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public IReadOnlyList<ProfileModel2> List;

		public HashSet<string> _set;

		public List<SubEntry> List2;

		public string Text;

		internal void AddEntry(Func<ProfileModel2, bool> selector2, ExeNameKind exeNameKind2P1)
		{
			foreach (ProfileModel2 item2 in List.Where(selector2))
			{
				if (!string.IsNullOrWhiteSpace(item2?.Exe))
				{
					string item = item2.Profile + "\n" + item2.Exe;
					if (_set.Add(item))
					{
						List2.Add(new SubEntry(item2.Exe, exeNameKind2P1));
					}
				}
			}
		}

		internal bool Matches(ProfileModel2 profileModel23)
		{
			return string.Equals(profileModel23.Profile, Text, StringComparison.OrdinalIgnoreCase);
		}
	}

	internal sealed class SubEntry
	{
		private readonly string _text;

		private readonly ExeNameKind _exeNameKind;

		public SubEntry(string value, ExeNameKind exeNameKind)
		{
			_text = value;
			_exeNameKind = exeNameKind;
		}

		public string GetText()
		{
			return _text;
		}

		public ExeNameKind GetExeNameKind()
		{
			return _exeNameKind;
		}
	}

	public static IReadOnlyList<ExeNameModel> ResolveExeNameModel(string value, string text, IReadOnlyList<ProfileModel2> items)
	{
		List<ExeNameModel> list = new List<ExeNameModel>();
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
		{
			List<SubEntry> list2 = ResolveSubEntry(value, items);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			{
				foreach (SubEntry item in list2)
				{
					if (TryGetValue(text, item.GetText(), out var text2, out var text3) && hashSet.Add(text2))
					{
						list.Add(new ExeNameModel(text2, text3, item.GetExeNameKind(), 100));
					}
				}
				return list;
			}
		}
		return list;
	}

	private static List<SubEntry> ResolveSubEntry(string value, IReadOnlyList<ProfileModel2> items)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.List = items;
		closure0.Text = value;
		closure0.List2 = new List<SubEntry>();
		if (closure0.List != null && closure0.List.Count != 0)
		{
			closure0._set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			closure0.AddEntry((ProfileModel2 profileModel23) => string.Equals(profileModel23.Profile, closure0.Text, StringComparison.OrdinalIgnoreCase), (ExeNameKind)0);
			return closure0.List2;
		}
		return closure0.List2;
	}

	private static bool TryGetValue(string value, string text, out string text2, out string text3)
	{
		text2 = string.Empty;
		text3 = string.Empty;
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			if (!Directory.Exists(value))
			{
				return false;
			}
			string text5 = text.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
			text3 = Path.GetFileName(text5);
			if (string.IsNullOrWhiteSpace(text3))
			{
				return false;
			}
			string text4 = text5.TrimStart(Path.DirectorySeparatorChar);
			bool flag = text4.IndexOf('*') >= 0 || text4.IndexOf('?') >= 0;
			string text6 = Path.Combine(value, text4);
			if (!flag && File.Exists(text6))
			{
				text2 = text6;
				return true;
			}
			try
			{
				string[] files = Directory.GetFiles(value, text3, SearchOption.AllDirectories);
				if (files.Length == 0)
				{
					return false;
				}
				if (flag)
				{
					text2 = files[0];
					return true;
				}
				string text7 = files.FirstOrDefault((string value5) => value5.IndexOf(text4, StringComparison.OrdinalIgnoreCase) >= 0);
				text2 = text7 ?? files[0];
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}
}
