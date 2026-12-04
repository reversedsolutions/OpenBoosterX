using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

internal sealed class EventXTraceProvider
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct ClosureScope_1_0
	{
		public RegistryView registryView;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct ClosureScope_2_0
	{
		public RegistryHive registryHive;
	}

	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public CancellationToken CancellationToken;

		public EventXTraceProvider EventXTraceProvider;

		public ServersModel ServersModel;

		public string Text;

		public Func<string, bool> Factory;

		internal string FormatText(string value2, string text2P1, ref ClosureScope_2_0 input22P2, ref ClosureScope_1_0 input32P3, ref ClosureScope_3_0 input42P4)
		{
			CancellationToken.ThrowIfCancellationRequested();
			try
			{
				string text = EventXTraceProvider._registry.ReadRegistryValue(input22P2.registryHive, input32P3.registryView, value2, text2P1);
				List<SourceModel6> list = ServersModel.GetList();
				SourceModel6 sourceModel = new SourceModel6();
				sourceModel.Source = input42P4.text + value2 + " → " + ((text2P1.Length == 0) ? "(Default)" : text2P1);
				sourceModel.Value = text;
				sourceModel.SetText((text == null) ? "EventXTraceMissing" : null);
				list.Add(sourceModel);
				return text;
			}
			catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? 1 : 0) != 0)
			{
				List<SourceModel6> list2 = ServersModel.GetList();
				SourceModel6 sourceModel2 = new SourceModel6();
				sourceModel2.Source = input42P4.text + value2;
				sourceModel2.SetText("EventXTraceDenied");
				list2.Add(sourceModel2);
				return null;
			}
		}

		internal void AddEntry(string value3, bool flag3P1, ref ClosureScope_2_0 input23P2, ref ClosureScope_1_0 input33P3, ref ClosureScope_3_0 input43P4)
		{
			string text = "Software\\Classes\\CLSID\\" + value3;
			string text2 = FormatText(text, string.Empty, ref input23P2, ref input33P3, ref input43P4);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				ServersModel.GetList2().Add(text2);
			}
			string[] array = new string[2] { "LocalServer32", "InprocServer32" };
			foreach (string text3 in array)
			{
				string text4 = FormatText(text + "\\" + text3, string.Empty, ref input23P2, ref input33P3, ref input43P4);
				if (!string.IsNullOrWhiteSpace(text4))
				{
					ServersModel.Servers.Add(text3 + ": " + text4);
				}
			}
			string text5 = EventXTraceProvider.FormatText(FormatText(text, "AppID", ref input23P2, ref input33P3, ref input43P4));
			if (!flag3P1 && text5 != null && text5 != Text)
			{
				AddEntryString(text5, ref input23P2, ref input33P3, ref input43P4);
			}
		}

		internal void AddEntryString(string value4, ref ClosureScope_2_0 input14P1, ref ClosureScope_1_0 input24P2, ref ClosureScope_3_0 input34P3)
		{
			string value5 = "Software\\Classes\\AppID\\" + value4;
			string text = FormatText(value5, string.Empty, ref input14P1, ref input24P2, ref input34P3);
			if (!string.IsNullOrWhiteSpace(text))
			{
				ServersModel.GetList2().Add(text);
			}
			FormatText(value5, "RunAs", ref input14P1, ref input24P2, ref input34P3);
			FormatText(value5, "DllSurrogate", ref input14P1, ref input24P2, ref input34P3);
			string text2 = FormatText(value5, "LocalService", ref input14P1, ref input24P2, ref input34P3);
			if (string.IsNullOrWhiteSpace(text2) || text2.IndexOfAny(new char[2] { '\\', '/' }) >= 0)
			{
				return;
			}
			ServersModel.GetList2().Add(text2);
			string text3 = "SYSTEM\\CurrentControlSet\\Services\\" + text2;
			string[] array = new string[3] { "ImagePath", "DisplayName", "Parameters\\ServiceDll" };
			foreach (string text4 in array)
			{
				string text5 = (text4.StartsWith("Parameters", StringComparison.Ordinal) ? (text3 + "\\Parameters") : text3);
				string text6 = (text4.StartsWith("Parameters", StringComparison.Ordinal) ? "ServiceDll" : text4);
				try
				{
					string text7 = EventXTraceProvider._registry.ReadRegistryValue(RegistryHive.LocalMachine, input24P2.registryView, text5, text6);
					List<SourceModel6> list = ServersModel.GetList();
					SourceModel6 sourceModel = new SourceModel6();
					sourceModel.Source = "HKLM\\" + text5 + " → " + text6;
					sourceModel.Value = text7;
					sourceModel.SetText((text7 == null) ? "EventXTraceMissing" : null);
					list.Add(sourceModel);
					if (text7 != null && text6 != "DisplayName")
					{
						ServersModel.Servers.Add(text6 + ": " + text7);
					}
				}
				catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? 1 : 0) != 0)
				{
					List<SourceModel6> list2 = ServersModel.GetList();
					SourceModel6 sourceModel2 = new SourceModel6();
					sourceModel2.Source = "HKLM\\" + text5;
					sourceModel2.SetText("EventXTraceDenied");
					list2.Add(sourceModel2);
				}
			}
		}

		internal bool Validate(string value5)
		{
			return value5.StartsWith(Text + "|", StringComparison.OrdinalIgnoreCase);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct ClosureScope_3_0
	{
		public string text;
	}

	private readonly IRegistry _registry;

	private readonly Dictionary<string, string[]> _cache = new Dictionary<string, string[]>();

	private readonly Dictionary<string, ServersModel> _cache2 = new Dictionary<string, ServersModel>();

	internal EventXTraceProvider(IRegistry registry = null)
	{
		_registry = registry ?? new RegistryService6();
	}

	internal static string FormatText(string value)
	{
		if (Guid.TryParse(value, out var result) && result != Guid.Empty)
		{
			return result.ToString("B").ToUpperInvariant();
		}
		return null;
	}

	internal ServersModel ResolveServersModel(string value, string text, CancellationToken cancellationToken)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.CancellationToken = cancellationToken;
		closure0.EventXTraceProvider = this;
		closure0.Text = text;
		closure0.CancellationToken.ThrowIfCancellationRequested();
		value = FormatText(value);
		closure0.Text = FormatText(closure0.Text);
		string key = value + "|" + closure0.Text;
		if (_cache2.TryGetValue(key, out var value6))
		{
			return value6;
		}
		closure0.ServersModel = new ServersModel();
		if (value == null && closure0.Text == null)
		{
			List<SourceModel6> list = closure0.ServersModel.GetList();
			SourceModel6 sourceModel = new SourceModel6();
			sourceModel.SetText("EventXTraceNoGuid");
			list.Add(sourceModel);
			return closure0.ServersModel;
		}
		RegistryHive[] array = new RegistryHive[2]
		{
			RegistryHive.CurrentUser,
			RegistryHive.LocalMachine
		};
		ClosureScope_2_0 input23P = default(ClosureScope_2_0);
		ClosureScope_1_0 input33P = default(ClosureScope_1_0);
		ClosureScope_3_0 input43P = default(ClosureScope_3_0);
		for (int i = 0; i < array.Length; i++)
		{
			input23P.registryHive = array[i];
			RegistryView[] array2 = new RegistryView[2]
			{
				RegistryView.Registry64,
				RegistryView.Registry32
			};
			for (int j = 0; j < array2.Length; j++)
			{
				input33P.registryView = array2[j];
				closure0.CancellationToken.ThrowIfCancellationRequested();
				input43P.text = ((input23P.registryHive == RegistryHive.CurrentUser) ? "HKCU" : "HKLM") + " [" + input33P.registryView.ToString() + "]\\";
				if (value != null)
				{
					closure0.AddEntry(value, flag3P1: false, ref input23P, ref input33P, ref input43P);
				}
				if (closure0.Text == null)
				{
					continue;
				}
				closure0.AddEntryString(closure0.Text, ref input23P, ref input33P, ref input43P);
				if (value != null)
				{
					continue;
				}
				string key2 = input23P.registryHive.ToString() + "|" + input33P.registryView;
				try
				{
					if (!_cache.TryGetValue(key2, out var value7))
					{
						List<string> list2 = new List<string>();
						string[] array3 = _registry.ReadRegistryValue2(input23P.registryHive, input33P.registryView, "Software\\Classes\\CLSID");
						foreach (string text2 in array3)
						{
							closure0.CancellationToken.ThrowIfCancellationRequested();
							if (FormatText(text2) == null)
							{
								continue;
							}
							try
							{
								string text3 = FormatText(_registry.ReadRegistryValue(input23P.registryHive, input33P.registryView, "Software\\Classes\\CLSID\\" + text2, "AppID"));
								if (text3 != null)
								{
									list2.Add(text3 + "|" + text2);
								}
							}
							catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? 1 : 0) != 0)
							{
								List<SourceModel6> list3 = closure0.ServersModel.GetList();
								SourceModel6 sourceModel2 = new SourceModel6();
								sourceModel2.Source = input43P.text + "Software\\Classes\\CLSID\\" + text2;
								sourceModel2.SetText("EventXTraceDenied");
								list3.Add(sourceModel2);
							}
						}
						value7 = list2.ToArray();
						_cache[key2] = value7;
					}
					foreach (string item in value7.Where((string value5) => value5.StartsWith(closure0.Text + "|", StringComparison.OrdinalIgnoreCase)))
					{
						List<SourceModel6> list4 = closure0.ServersModel.GetList();
						SourceModel6 sourceModel3 = new SourceModel6();
						sourceModel3.Source = "AppID " + closure0.Text + " → CLSID " + item.Split('|')[1];
						sourceModel3.SetText("EventXTraceReverse");
						list4.Add(sourceModel3);
						closure0.AddEntry(item.Split('|')[1], flag3P1: true, ref input23P, ref input33P, ref input43P);
					}
				}
				catch (Exception ex2) when (((ex2 is UnauthorizedAccessException || ex2 is SecurityException || ex2 is IOException) ? 1 : 0) != 0)
				{
					List<SourceModel6> list5 = closure0.ServersModel.GetList();
					SourceModel6 sourceModel4 = new SourceModel6();
					sourceModel4.Source = input43P.text + "Software\\Classes\\CLSID";
					sourceModel4.SetText("EventXTraceDenied");
					list5.Add(sourceModel4);
				}
			}
		}
		_cache2[key] = closure0.ServersModel;
		return closure0.ServersModel;
	}
}
